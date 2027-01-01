using EasyAniLib;

partial class AniCore
{
    internal void RewindChain(bool pause, bool includeWiths)
    {
        ResetNodes_WithoutRunningInChain();

        if (Scheduler.isBusy) Scheduler.SendRewindChainCmd(this, pause, includeWiths);
        else Cmd_RewindChain(pause, includeWiths);
    }

    internal void Cmd_RewindChain(bool pause, bool includeWiths)
    {
        RewindPrepare_RewindWiths(pause, includeWiths);
        Cmd_PlayChain(true, true, true, true, false);

        // 整体流程和complete一样，只是当replay为false时需要pause chain，而不是
        // 只pause Header，至少这样更稳妥：
        if (pause) Cmd_PauseChain(-1, default, false, includeWiths, true);

        InvokeOnChainRewinds();
    }

    void InvokeOnChainRewinds()
    {
        foreach (var node in ChainNodes(true))
            node.InvokeOnChainRewind();
    }

    void InvokeOnChainRewind() => coldEvents?.onChainRewind.Invoke(CurAni(), nameof(Ani.OnChainRewind));

    // 同时设置 + Rewind Withs：
    void RewindPrepare_RewindWiths(bool pause, bool includeWiths)
    {
        foreach (var node in ChainNodes(true))
        {
            // 直接dispose：
            node.delayCarrier.SafeDispose(false);

            node.RewindPrepare();
            if (includeWiths) node.RewindWiths(pause);
        }
    }
}