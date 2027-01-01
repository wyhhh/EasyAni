using System;
using EasyAniLib;

partial class AniCore
{
    internal void Dispose(bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendDisposeCmd(this, includeWiths);
        else Cmd_Dispose(includeWiths);
    }

    // 对于dispose withs，我们是不提前++version的，因为
    // 对于当前Ani本身是可以没dispose的，那么它还可以再
    // 加with元素，那此时有些+了version，有些没+，就不对了：
    internal void includeWiths(bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendDisposeWithsCmd(this, includeWiths);
        else Cmd_includeWiths(includeWiths);
    }

    // 我们需要先dispose withs，再dispose自己，因为这样数据不会清空：
    // 注意只有在dispose时是这样的 其它都是先操作自身：
    internal void Cmd_Dispose(bool includeWiths)
    {
        // 只要设置dispose withs，那么就是递归的调用完：
        if (includeWiths) Cmd_includeWiths(true);

        DisposeSelf();
    }

    internal void Cmd_includeWiths(bool includeWiths)
    {
        foreach (ref var elm in WithElms(nameof(includeWiths)))
        {
            // 同时这这个dispose了：
            elm.delayCarrier.SafeDispose(false);
            elm.ctrl.DisposeCtrl(includeWiths);
        }

        // 然后别忘了把整个列表清空即可：
        ClearWiths();
    }

    void DisposeSelf()
    {
        // 这里要先调用这个，因为后面状态都清空了：
        InvokeOnDispose();

        // 记得恢复这个：
        initState.RecoverAll(this);

        // 我们先从调度列表中remove：
        RemoveFromScheduler();
        ClearAndReturn();
    }

    void InvokeOnDispose() => coldEvents?.onDispose.Invoke(CurAni(), nameof(Ani.OnDispose));

    void ClearAndReturn()
    {
        switch (lifetime)
        {
            case Lifetime.Cache: RemoveCacheImpl(); break;
            case Lifetime.Global: RemoveGlobalRaw(); break;
        }

        // 这里一定不是pool，但是有可能是Chain，因为DisposeChain时会
        // 单独调用Dispose的：
        Assert.That(lifetime is not Lifetime.Pool);

        if (destroyGoOnFinal)
        {
            // 如果设置了这个，只能是这两个生命周期：
            Assert.That(lifetime is Lifetime.Owned or Lifetime.OneShot);

            DestroyGo();
        }

        ReturnToPool();
    }

    void RemoveFromScheduler()
    {
        switch (coreState)
        {
            // 只需要删除下面四种：
            case CoreState.First:
            case CoreState.Delaying:
            case CoreState.Playing: Scheduler.Remove(this); break;

            case CoreState.Paused:
                // 这里还需要再分一下：
                switch (pauseState.pauseType)
                {
                    case PauseType.Infinite: Scheduler.RemovePaused(this); break;
                    case PauseType.Duration:
                    case PauseType.Until: Scheduler.Remove(this); break;
#if UNITY_EDITOR
                    default: throw new ArgumentOutOfRangeException();
#endif
                }

                break;
            default: return;
        }
    }
}