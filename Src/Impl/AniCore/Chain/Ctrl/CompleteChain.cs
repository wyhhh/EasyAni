partial class AniCore
{
    internal void CompleteChain(bool hideGo, bool includeWiths)
    {
        ResetNodes_WithoutRunningInChain();

        if (Scheduler.isBusy) Scheduler.SendCompleteChainCmd(this, hideGo, includeWiths);
        else Cmd_CompleteChain(hideGo, includeWiths);
    }

    internal void Cmd_CompleteChain(bool hideGo, bool includeWiths)
    {
        CompletePrepare_AndCompleteWiths(hideGo, includeWiths);
        // 这里不play withs：
        Cmd_PlayChain(false, false, true, true, false);

        // 然后设置好当前的选项，然后在使用时再使用header版即可：
        _nodeData.completingChain = true;
    }

    void CompletePrepare_AndCompleteWiths(bool hideGo, bool includeWiths)
    {
        // 这里和单个设置类似，因为每个元素运行并不是先来后到的
        // 所以得判断状态：
        foreach (var node in ChainNodes(true))
        {
            // 直接dispose即可：
            node.delayCarrier.SafeDispose(false);

            node.CompletePrepare(hideGo);
            // 同时complete withs：
            if (includeWiths) node.CompleteWiths(hideGo);
        }
    }

    // 这里排除了正在运行的元素，因为completing中需要原来的状态作为
    // 参考，那么如果已经running in chain了，自然也不需要设置started：
    void ResetNodes_WithoutRunningInChain()
    {
        foreach (var node in ChainNodes(true))
            if (!node.runningInChain)
                node.ResetStates();
    }
}