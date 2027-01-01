using EasyAniLib;
using Object = UnityEngine.Object;

partial class AniCore
{
    internal void Stop(bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendStopCmd(this, includeWiths);
        else Cmd_Stop(includeWiths);
    }

    // checkRunningInChain：当前是否需要检查chain playing？
    internal void Cmd_Stop(bool includeWiths)
    {
        // 当playing时直接返回：
        if (CheckRunningInChain(nameof(Ani.Stop))) return;

        StopSelfAndWiths(true, includeWiths);
    }

    internal void StopSelfAndWiths(bool warning, bool includeWiths)
    {
        StopSelf(warning);

        if (includeWiths) StopWiths();
    }

    void StopSelf(bool warning)
    {
        switch (coreState)
        {
            // delaying和playing都属于play：
            case CoreState.First: RemoveOnReady(); break;
            case CoreState.Delaying: RemoveOnDelaying(); break;
            case CoreState.Playing: RemoveOnPlaying(); break;
            case CoreState.Paused: RemoveOnPaused(); break;
            // 其他状态直接return：
            default:
                // 这里只有在check时才需要检查：
                if (warning) WarningCantCtrl(nameof(Ani.Stop));
                // 这里是return：
                return;
        }

        SetStop();
    }

    // 这里我们正常调用该调的元素的stop即可，因为后续的每个元素的，整条链的
    // 以及和with元素配合的on end收尾工作调用stop后都会正确被执行的：
    void StopWiths()
    {
        if (!withActive) return;

        foreach (ref var elm in WithElms(nameof(StopWiths)))
        {
            elm.delayCarrier.SafeDispose(false);
            elm.ctrl.StopCtrl();
        }
    }

    // 这个OnEnd是指在stop和complete时公有的部分
    // 只有stop或complete两种情况：
    void OnEnd(bool stop)
    {
        // 最好放到开头，因为后面可能会清理数据：
        // 这里统一加上这个guard，因为在停止当前core时不应该继续
        // 启动未启动的with或next chain元素了，至于剩下的资源该
        // 怎么清理，在合适的位置自然会清理的：
        // 同时不是在最后一个元素完成chain中：
        if (!stop && runningInChain && !LastNodeCompletingChain())
            PlayChainNext_OnEnd();

        PlayWiths_OnEnd();

        // 这里加guard，因为在dispose中是无条件hide：
        if (cold.config.hideOnEnd) HideGo();

        // 应该先on complete，再on end，因为on end更通用：
        // 更能表示全部结束的场景兜底的行为
        if (stop) InvokeOnStopped();
        else InvokeOnComplete();

        // on end可以在这里调用，上面设置了也没事：
        InvokeOnEnd();

        // 这里都在后面调用，因为让这些事件在上面的事件之后完成
        // 它们理论上是群体事件：
        // -------------------------------------------
        // 注意此时当前元素状态已经是Stopped：
        // 只有RunningInChain的才需要清算：
        if (runningInChain) ChainOnEnd(stop);
        // 此时是作为一个普通元素在on end时需要调用的
        // 主要就是with元素需要调用header的指定方法：
        else NormalAniOnEnd(stop);

        // 最后调用，防止上面事件调用时清空数据：
        OnInterruptCommon();
        ReturnsOnEnd();
    }

    // 在ready时只需要从调度中删除即可：
    void RemoveOnReady() => Scheduler.Remove(this);

    // 我们分离paused的数据就行了：
    void RemoveOnPaused() => RemoveFromList_OnPaused();

    // 直接删除即可：
    void RemoveOnPlaying()
    {
        Scheduler.Remove(this);

        // 注意这里有ready to complete的from fixed可能要清：
        if (playSession.readyToComplete)
            Revert_ReadyToEndIfFromFixed();
    }

    void RemoveOnDelaying()
    {
        Scheduler.Remove(this);
        Revert_DelayIfFromFixed();
    }

    // 除开detach的部分：
    void SetStop()
    {
        curStage.Stop();
        SetStopData();

        OnEnd(true);
    }

    void SetStopData() => coreState = CoreState.Stopped;

    // 这里会在比如Stop，Complete，ReplayOnPaused，ReplayOnPlaying中调用
    // 这样保证状态一致：
    // 所谓interrupt，就是指包括正常结束，重新播放，Stop等等公有的逻辑：
    void OnInterruptCommon()
    {
        // 这里全部恢复，保持游戏对象的状态一致：
        initState.RecoverAll(this);

        // 别忘了停止动画，因为可以设置为show on end，
        // 那么动画也需要同步停止：
        // 这里只有在开启后才设置：
        if (cold.config.stopAnimOnEnd) StopAnim();

        ClearStats();
    }

    // 清除某些属性：
    void ClearStats()
    {
        ClearHideOnStage();
        // 假如在进入这个状态后立马stop掉，那么这里就是保险
        playSession.readyToComplete = false;
        // 只要在on end时，无条件置为false，保证只会生效一次
        // 除非再次设置：
        completing = false;

        // 这里不管是哪个节点的数据，统一设为false即可：
        // chain的不能在单个元素的设置，应该在ChainOnEnd等
        // chain结束后再设置：
        // _nodeData.completingChain = false;

        // 同时无条件设置为1，而不检测是否有阶段开启了延迟，
        // 因为这样需要再维护一个bool，而且没必要：
        // 这里好像不需要强制设为1，因为play时为0，正常delay完就是1：
        // curDelayProgress = 1;
    }

    void ClearHideOnStage()
    {
        foreach (var stage in this)
        {
            // 那么我们在on end中清空这个bool，如果设置了once
            // 那么这个hide下次就为false了
            if (stage.cold.config.hideOnce)
                stage.cold.config.hideOnStage = false;
        }
    }

    // 同时处理好这两个事件：
    void ReturnsOnEnd()
    {
        // 这里就是说如果启用了on end destroy，那么生命周期一定只能是owned或one shot类型的：
        // 因为其他生命周期本质是和在on end销毁冲突的，比如Cache的就是为了复用，你需要删除就
        // 调用对应方法就好；Pool也是类似，虽然每个元素的Go都是实例化出来的，但是本质还是会
        // 复用对象池；Global也是，复用为主；Chain就更不用说了，不能只对单个元素进行操作，否则
        // 其他元素还在时下次操作它不就崩了：
        Assert.That(!cold.config.destroyGoOnFinal || lifetime == Lifetime.Owned || lifetime == Lifetime.OneShot);

        switch (lifetime)
        {
            // 所以pool本质也是one shot，即终止后回收到pool：
            case Lifetime.Pool:
                ReturnPoolMgr();
                return;

            // 所以在stop和complete后once的都会被回收：
            case Lifetime.OneShot:
                // 必须在开启后：
                if (destroyGoOnFinal) DestroyGo();

                // 注意这里是无条件Release：
                ReturnToPool();
                return;
            case Lifetime.Owned:
                if (destroyGoOnFinal)
                {
                    // 必须要先destroy go，因为不然会go 为null：
                    DestroyGo();
                    // 只要你开启了这个，不管有没有go，都直接release过期：
                    ReturnToPool();
                }

                break;
        }
    }

    void InvokeOnFinal()
    {
        events.onFinal.Invoke(CurAni(), nameof(Ani.OnFinal));
    }

    void DestroyGo()
    {
        // 如果没有或者go为null，直接return：
        if (go == null) return;

        Object.Destroy(go);
    }

    void ReturnPoolMgr()
    {
        ReturnCommon(true);

        // 这里要后置，因为内部还要改它的状态：
        poolMgr.Return(this);
    }

    void InvokeOnStopped() => coldEvents?.onStop.Invoke(CurAni(), nameof(Ani.OnStop));

    void InvokeOnEnd()
    {
        events.onEnd.Invoke(CurAni(), nameof(Ani.OnEnd));

        // 如果不是在 on end return，那么调用on final：
        if (!onEndReturn) InvokeOnFinal();
    }
}