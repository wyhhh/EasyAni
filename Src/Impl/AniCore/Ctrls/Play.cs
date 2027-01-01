using System;
using EasyAniLib;
using UnityEngine;

// 当前播放的上下文是？就是指是从哪里开始播放的：
enum PlayFrom
{
	Normal, // 正常播放
    Node, // Chain 的节点
    Group, // 从Group开始播放
}

// 这些控制指令都可能是异步的，当调度器正在忙时，那么便直接发送
// 指令，异步调用实现，就是虽然调用了，但真正生效需要等到末尾的
// 时候：
partial class AniCore
{
    // 其实play的有锁版本可以像stop的一样，直接把无锁的逻辑放到
    // cmd中做即可，只是刚开始写的时候不知道可以这样，但是这个版本
    // 算是一种优化版本（虽然可能有优化不了多少甚至无优化）：
    // play chain：当前的调用是否要开启play chain？
    // self就是当前的ani：
    internal void Play(bool activeReplay, bool pausedReplay, bool includeWiths, PlayFrom playFrom = PlayFrom.Normal)
    {
        ResetStates();
        
        if (Scheduler.isBusy) Scheduler.SendPlayCmd(this, activeReplay, pausedReplay, includeWiths, playFrom);
        else Cmd_Play(activeReplay, pausedReplay, includeWiths, playFrom);
    }

    // 同时在play chain时先把元素全部stop掉：
    // start withs: 是否在启动的同时也启动with元素？
    internal void Cmd_Play(bool activeReplay, bool pausedReplay, bool includeWiths, PlayFrom playFrom)
    {
        // 这里就是说当需要播放normal时，已经在Chain Play中了
        // 那么此次播放将无效：
        // 这里同时需要检查作为with元素是否运行在chain中，如果是，那么也不能单独播放
        // 此时：
        if (CheckSelfOrWithElmRunningInChain(nameof(Ani.Play))) return;
     
        PlayImpl(activeReplay, pausedReplay, includeWiths, playFrom);
    }

    // 对于play paused的功能不能加在这里，因为这里是给chain用的，那么语义上讲
    // 当chain running in chain后，是不能被外界正常的pause的，所以先不要放到这里：
    void PlayImpl(bool activeReplay, bool pausedReplay, bool startWiths, PlayFrom playFrom)
    {
        // 每次启动前设置下：
        this.startWiths = startWiths;
        this.playFrom = playFrom;
        
        switch (coreState)
        {
            /* 静态状态只需要发送即可： */
            case CoreState.Ready:
            case CoreState.Stopped:
            case CoreState.Complete: SendTask(); break;
            
            /* 运行中，需要先清理： */
            case CoreState.First:
            case CoreState.Delaying:
            case CoreState.Playing: Cmd_PlayOnActive(activeReplay); break;
            
            case CoreState.Paused: Cmd_PlayOnPaused(pausedReplay, startWiths); break;
            
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    // 比如Play().OnComplete(...) 这里不设置就可能不过关，还是之前的
    // Complete状态，但一般而言，这么用就是说重开一个新的Play会话，所以
    // 还是需要重置下的：
    void ResetPlayState()
    {
        // 注意这里只有这两个状态需要设置，不能把正在播放比如Playing设置
        // 成Init，那么便不会先移除元素从调度中了：
        if (coreState is CoreState.Stopped or CoreState.Complete)
            coreState = CoreState.Ready;
        
        // 同样的道理，对于Stage的这些末尾状态也应该被重置，因为用户可能依赖它们：
        // 这些搞法相当于把延迟执行Play的坏处给清掉了，至少是最重要的状态能及时同步：
        foreach (var cur in stages)
            if (cur.stageState is StageState.Stopped or StageState.Complete)
                cur.stageState = StageState.Ready;
    }

    void SendTask()
    {
        Scheduler.Add(this);

        // 然后设置为Ready状态，因为可能是从比如Paused中调用的：
        coreState = CoreState.First;
    }

    // 我们同时需要在这里检查custom tween是否设置了setter或getter：
    void ResetStates()
    {
        ResetPlayState();
        cold.coldState.started = true;
    }
    
    // 同时检查两个是否正在running in chain：
    bool CheckSelfOrWithElmRunningInChain(string method) => CheckRunningInChain(method) || 
                                                            CheckWithElmRunningInChain(method);

    bool CheckWithElmRunningInChain(string method)
    {
        if (withElmRunningInChain)
        {
            Log.Warning($"当前Ani \"{name}\" 正在作为 with 元素运行 Chain Play 中，继续调用 {method} 将被忽略");
            return true;
        }

        return false;
    }

   

    // 注意这个方法是在Cmd中调用的:
    bool CheckRunningInChain(string method)
    {
        if (runningInChain)
        {
            Log.Warning($"当前 Ani \"{name}\" 正在 Chain Play 中，继续调用 {method} 将被忽略");
            return true;
        }

        return false;
    }

    // 那么和初始的不是一个阶段的，那么最简单的做法
    // 就是先detach，再重启：
    void Cmd_PlayOnActive(bool activeReplay)
    {
        if (activeReplay) ReplayOnActive();
        // 如果不需要重新播放，直接跳过
    }

    void ReplayOnActive()
    {
        RemoveOnActive();
        SendTask();
    }

    // 因为playing时delay from fixed一定为false，
    // 所以直接用这个保证兼容二者：
    void RemoveOnActive()
    {
        Scheduler.Remove(this);

        // 别忘了这个：
        OnInterruptCommon();

        RevertStates_OnRunningFromFixed();
    }

    void RevertStates_OnRunningFromFixed()
    {
        // 在running状态，可能是ready to end或者delay，所以需要判断下
        if (playSession.readyToComplete) Revert_ReadyToEndIfFromFixed();
        else Revert_DelayIfFromFixed();
    }

    void Revert_ReadyToEndIfFromFixed()
    {
        if (fixedState.readyToCompleteFromFixed)
            RevertReadyToEndFromFixed();
    }

    void Revert_DelayIfFromFixed()
    {
        if (fixedState.delayFromFixed)
            RevertDelayFromFixed();
    }

    void Cmd_PlayOnPaused(bool pausedReplay, bool startWiths)
    {
        // 如果不需要重新播放，直接resume即可：
        if (!pausedReplay)
        {
            // 因为此时是在cmd play中调用，那么一定是非Busy的
            // 那么不需要再发送到cmd
            // 这里可以不warning，因为已经是paused了：
            // 这里是否包含withs取决于start withs：
            ResumeSelfAndWiths(startWiths,false);
            return;
        }

        ReplayOnPaused();
    }

    // replay就是先把元素从列表中删除，再start play即可：
    void ReplayOnPaused()
    {
        RemoveFromList_OnPaused();
        OnInterruptCommon();

        // Send即可：
        SendTask();
    }
}