using EasyAniLib;

partial class AniCore
{
    internal void StopChain(bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendStopChainCmd(this, includeWiths);
        else Cmd_StopChain(includeWiths, true);
    }

    internal void Cmd_StopChain(bool includeWiths, bool warning)
    {
        switch (curChainState)
        {
            // 这里可以直接把两种状态的逻辑都让渡到普通的pause实现：
            case ChainState.Playing:
            case ChainState.Paused: StopChainOnRunning(includeWiths); break;
            default:
                if (warning) WarningCantCtrlChain(nameof(StopChain));
                return;
        }

        // 如果当前任意一个元素还没有调用这个方法，那么在这里补上：
        // 大概率都是没有调用的，需要在这里手动补的，因为能调用的刚好
        // 是停止时是线性的或cloop最后一个loop的最后一个元素了
        if (!curInvokedChainOnEndImpl)
            _FinishChainEnd(true);

        // 然后变成未开始即可：
        curChainState = ChainState.Unstarted;
        // 我们对于cLinear的chain，只要全部stop后一定可以正确的
        // 调用最后的on end impl方法，但是cloop的不一定：
    }

    void StopChainOnRunning(bool includeWiths)
    {
        foreach (var node in ChainNodes(true))
        {
            node.delayCarrier.SafeDispose(false);

            // 这里只先stop self,然后停止withs放到下面：
            node.StopSelf(true);
            node.StopWithsAndClear(this, includeWiths);
        }
    }

    // 清除chain在开始时添加的对应的session header的引用，因为此时已经不需要
    // 这个数据了：
    void StopWithsAndClear(AniCore header, bool includeWiths)
    {
        // 如果没有include，那么return：
        if (!withActive || !includeWiths) return;

        // 我们需要先对这个节点进行遍历，取出每个with entry：
        foreach (ref var elm in WithElms(nameof(StopChain)))
        {
            // 能到这里一定是包含withs：
            elm.ctrl.StopCtrl(true);

            elm.ctrl.ForEachImpl(static c =>
            {
                var cnt = c.ani.core.sessionHeaders_asWithElm.Count;

                // 这个方法实际上一般只有一个元素或者干脆没有元素
                // 极少时有多个元素，即当前的with元素被with到同一个parent和不同
                // 的父级多次：
                while (cnt > 0)
                {
                    // 这里用dequeue是因为一开始就获取了它的长度，就是至少能出队这么
                    // 多次：
                    var core = c.ani.core.sessionHeaders_asWithElm.Dequeue();

                    // 如果当前元素不等于header，那么再次放回去即可：
                    if (!core.Equals(c.arg)) c.ani.core.sessionHeaders_asWithElm.Enqueue(core);

                    cnt--;
                }
            }, header);
        }
    }
}