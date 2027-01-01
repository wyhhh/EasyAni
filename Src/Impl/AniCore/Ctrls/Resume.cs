using System;
using EasyAniLib;

partial class AniCore
{
    // 原本这里有的，但是对于指令，哪个阶段发的无所谓，所以从Ani到
    // AniCore的Resume是不需要传这个Ani的，直接用Root的就行：
    internal void Resume(bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendResumeCmd(this, includeWiths);
        else Cmd_Resume(includeWiths);
    }

    // 选择性的发送resume，即可能是chain的no check版本：
    void SendResumeCmdChosen()
    {
        if (runningInChain)
        {
            // 这里include withs取决于session header start withs时保存的：
            Scheduler.SendResumeNoCheckCmd(this,sessionHeader.startWiths);
            // 同时需要恢复状态，别的代码倒暂时没发现：
            curChainState = ChainState.Playing;
        }
        else Scheduler.SendResumeCmd(this, startWiths);
    }

    // 可能不是在update中调用的，并重启后动画
    // 重新开始就是从这帧开始算的，因为在当前的阶段中动画已经恢复速度了：
    // 3个类型的resume都在这里：
    // 真正的实现：
    internal void Cmd_Resume(bool includeWiths)
    {
        if (CheckRunningInChain(nameof(Ani.Resume))) return;

        ResumeSelfAndWiths(includeWiths, true);
    }

    // warning = false就是no check版本：
    internal void ResumeSelfAndWiths(bool includeWiths, bool warning)
    {
        ResumeSelf(warning);

        if (includeWiths) ResumeWiths();
    }

    void ResumeSelf(bool warning)
    {
        // 只有paused可以resume：
        if (WarningCantResume(warning)) return;

        RecoverListOnPaused();

        curStage.Resume();
        RecoverPauseStates();

        // 现在不管什么时候调用resume，都需要启动事件
        // 比如在pause duration完后，这本身也算是resume：
        InvokeOnResume();
    }

    void ResumeWiths()
    {
        if (!withActive) return;

        foreach (ref var elm in WithElms(nameof(ResumeWiths)))
        {
            elm.delayCarrier.SafeResume();
            elm.ctrl.ResumeCtrl();
        }
    }

    bool WarningCantResume(bool warning)
    {
        if (!canResume)
        {
            if (warning) WarningCantCtrl(nameof(Ani.Resume));
            return true;
        }

        return false;
    }

    // 所谓恢复列表就是指根据情况把元素从列表中恢复和删除：
    void RecoverListOnPaused()
    {
        switch (pauseState.pauseType)
        {
            case PauseType.Infinite:
                // 清除pause的，然后重新入列
                RecoverListInfinite();
                break;

            case PauseType.Duration:
                RecoverListLimitCommon();
                break;

            case PauseType.Until:
                RecoverListUntil();
                break;

#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    void RecoverListUntil()
    {
        RecoverListLimitCommon();
        pauseState.until = default;
    }

    void RecoverListLimitCommon()
    {
        if (fixedState.pauseLimitFromFixed)
        {
            RevertList_FixedLimit();
            RevertConditionalPause_FromFixed(); // 别忘了这个
        }
    }

    void RevertConditionalPause_FromFixed()
    {
        Assert.That(fixedState.pauseLimitFromFixed && curStageUpdate == UpdateType.Update);

        curStageUpdate = UpdateType.Fixed;
        fixedState.pauseLimitFromFixed = false;
    }

    void RevertList_FixedLimit()
    {
        // 在fixed limit时必定为update调度：
        Assert.That(curStage.updateType == UpdateType.Update);

        // 此时一定不是busy：
        Assert.That(!Scheduler.isBusy);

        // 从update删除，再发送到fixed即可：
        Scheduler.RemoveUpdate(this);
        Scheduler.AddFixed(this);
    }

    void RecoverListInfinite()
    {
        Scheduler.RemovePaused(this);
        Scheduler.Add(this);
    }

    void InvokeOnResume() => coldEvents?.onResume.Invoke(CurAni(), nameof(Ani.OnResume));

    // 三种pause都是这个设置
    void RecoverPauseStates() => coreState = pauseState.pauseFrom;
}