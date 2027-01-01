using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    // repause表示在pause是否重新pause次：
    internal void Pause(float duration, CondCb until, bool repause, bool includeWiths)
    {
       
        if (Scheduler.isBusy) Scheduler.SendPauseCmd(this, duration, until, repause, includeWiths);
        else Cmd_Pause(duration, until, repause, includeWiths);
    }

    internal void Cmd_Pause(float duration, CondCb until, bool repause, bool includeWiths)
    {
        // 如果是单个的Pause，我们放到这里判断，因为完全可以发送时不是Chain
        // 后面加上Chain，所以应该在这里才是对的：
        if (CheckRunningInChain(nameof(Ani.Pause))) return;

        PauseSelfAndWiths(duration, until, repause, includeWiths);
    }

    void PauseSelfAndWiths(float duration, CondCb until, bool repause, bool includeWiths)
    {
        PauseSelf(duration, until, repause);
        
        if (includeWiths)
            PauseWiths(duration, until, repause);
    }

    void PauseSelf(float duration, CondCb until, bool repause)
    {
        switch (coreState)
        {
            // 这里ready和playing算上Fixed的PauseLimit处理是一样的，
            // 因为都是一加一减，注意Ready时Fixed哪怕需要Delay还没有移动
            // 到Update：
            case CoreState.First:
            case CoreState.Delaying:
            case CoreState.Playing: PauseOnActive(duration, until); break;
            case CoreState.Paused: PauseOnPaused(duration, until, repause); break;

            // 其他情况返回false
            default:
                WarningCantCtrl(nameof(Ani.Pause));
                // 注意这里也会调用下面的withs：
                break;
        }
    }


    void PauseWiths(float duration, CondCb until, bool repause)
    {
        // 然后我们遍历with元素，进行同样的操作：
        if (!withActive) return;

        foreach (ref var elm in WithElms(nameof(PauseWiths)))
        {
            // 如果是pause，我们需要先把delay carrier safe pause了：
            // safe的好处就是不管是否过期、是否存在和能够pause：
            elm.delayCarrier.SafePauseInternal(duration, until, repause, false);

            // 这里调这个底层方法因为更通用：
            elm.ctrl.PauseCtrlImpl(duration, until, repause, true);
        }
    }

    void WarningCantCtrl(string method)
    {
        // 只有在打开下才能显示：
        if (!EasyAni.hideCantCtrl) Log.Warning($"Ani \"{name}\" 不能在当前状态 {coreState} 下使用 {method}，已忽略。如果想关掉此提示可以设置 {nameof(EasyAni)}.{nameof(EasyAni.hideCantCtrl)} ");
    }

    void PauseOnActive(float duration, CondCb until)
    {
        // 我们首先set下pause type：
        pauseState.SetPauseType(duration, until, this);
        // 我们在running时把列表调度下：
        PauseSchedule();
        InitPause();
    }

    void PauseSchedule()
    {
        // 只有infinite才需要添加：
        if (pauseState.pauseType == PauseType.Infinite)
            ScheduleInfinite(); // 然后添加到pause list即可，不论什么update类型
        // 其他两种pause类型当是fixed是要单独处理：
        else if (curStage.updateType == UpdateType.Fixed)
        {
            // 既然是fixed，那么必定只有ready或playing，
            // 因为fixed的delaying在update中：
            Assert.That(coreState is CoreState.First or CoreState.Playing);

            ScheduleFixedLimit();
            SetConditionalPause_FromFixed();
        }

        // 其余的不用管：
        // 这里有update是Update的fixed的，那么在pause limit时该减dt减dt，
        // 该判断的判断即可，比如说resume duration后，还是在update中，
        // 那么你正常delay完（因为这里的update的fixed必定是delay），然后
        // 恢复到fixed列表使用的是delayFromFixed，和上面的pauseLimitFromFixed
        // 没关系，相当于栈式的先恢复pause，再恢复delay的bool。
    }

    void SetConditionalPause_FromFixed()
    {
        curStageUpdate = UpdateType.Update;
        fixedState.pauseLimitFromFixed = true;
    }

    void InitPause()
    {
        curStage.Pause();

        SetPauseStates();
        InvokeOnPause();
    }

    internal void StopAnim() => SetAnimatorSpeed(0);

    internal void SetAnimatorSpeed(float speed)
    {
        // 这里是any use，意思是只要有一个使用，那么就需要同步这个
        // realtimeSpeed：
        if (anyUseAnimator) animator.speed = speed;
    }

    void InvokeOnPause() => coldEvents?.onPause.Invoke(CurAni(), nameof(Ani.OnPause));

    void SetPauseStates()
    {
        pauseState.pauseFrom = coreState;
        coreState = CoreState.Paused; // 最后再设置
    }

    // 一删一加即可：
    void ScheduleFixedLimit()
    {
        Scheduler.RemoveFixed(this);
        Scheduler.AddUpdate(this);
    }

    void ScheduleInfinite()
    {
        // 先无脑的添加到list
        Scheduler.AddPaused(this);
        // 再删除即可：
        Scheduler.Remove(this);
    }

    void PauseOnPaused(float duration, CondCb until, bool repause)
    {
        // 如果不需要，那么直接返回：
        if (!repause) return;

        // 如果需要，我们根据是否和当前pause type一致来做不同的处理：
        var newType = GetPauseType(duration, until);

        if (pauseState.pauseType == newType)
        {
            // 如果是无限暂停，那么我们不需要覆盖：
            if (newType == PauseType.Infinite) return;

            Repause_OnPauseDurationOrUntil(duration, until);
        }
        // 如果不相等，那我们需要重新设置下：
        else Repause_OnUnequal(duration, until);
    }

    void Repause_OnPauseDurationOrUntil(float duration, CondCb until)
    {
        // 那么这里意味着都是duration或until，
        // 我们只需要重置下必要的状态即可：
        pauseState.SetPauseType(duration, until, this);
        InvokeOnPause();
    }

    void Repause_OnUnequal(float duration, CondCb until)
    {
        RepauseSchedule();
        // 这也要设置
        pauseState.SetPauseType(duration, until, this);
        // 我们需要重新设置下moment和调用下事件，其他的不用做：
        InvokeOnPause();
    }

    // 所谓repause，本质是替换当前的pause类型，需要处理好fixed的状态切换：
    // 同时最初一定是从playing或者delay来的：
    void RepauseSchedule()
    {
        // 我们先分离原来的pause：
        // 我们需要知道一点就是pause最开始一定
        // 是从running状态来的：
        switch (pauseState.pauseType)
        {
            // 关于from fixed状态的问题，如果上一个是infinite，
            // 那么一定是恢复了的，哪怕是从duration -> infinite，
            // 因为下面已经做了，所以放心的设置它现有的update到list：
            case PauseType.Infinite: InfiniteToConditionalPause(); break;
            // 如果之前就是pause limit，同时新的又是infinite（因为不相同）
            // 我们需要先删除，再放，和上面是个反的
            case PauseType.Duration:
            case PauseType.Until: ConditionalToInfinitePause(); break;
            default: throw new ArgumentOutOfRangeException();
        }
    }

    // limit： duration or until
    void ConditionalToInfinitePause()
    {
        Scheduler.AddPaused(this);
        Scheduler.Remove(this);
        // 别忘记这个：
        // 这里只用恢复pause的from fixed，至于delay
        // 或play的恢复这里不用管：
        RevertConditionalPause_IfFromFixed();
    }

    void InfiniteToConditionalPause()
    {
        Scheduler.RemovePaused(this);

        if (curStage.updateType == UpdateType.Fixed)
        {
            SetConditionalPause_FromFixed();
            // 因为必然是update，所以这里直接去，优化下：
            Scheduler.AddUpdate(this);
        }
        else Scheduler.Add(this);
    }

    void RevertConditionalPause_IfFromFixed()
    {
        // 如果是fixed并pause limit，那么恢复即可：
        if (fixedState.pauseLimitFromFixed)
            RevertConditionalPause_FromFixed();
    }

    // 这里改为统一优先判断duration：
    static PauseType GetPauseType(float duration, CondCb until)
    {
        if (duration != -1) return PauseType.Duration;

        return !until.isNull ? PauseType.Until : PauseType.Infinite;
    }

    void RemoveFromList_OnPaused()
    {
        switch (pauseState.pauseType)
        {
            case PauseType.Infinite:
                // 从pause中删除：
                Scheduler.RemovePaused(this);
                break;

            case PauseType.Duration:
            case PauseType.Until:
                // 从列表中删除：
                Scheduler.Remove(this);
                RevertConditionalPause_IfFromFixed();
                break;

#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }
}