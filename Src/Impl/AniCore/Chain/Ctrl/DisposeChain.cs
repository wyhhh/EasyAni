using EasyAniLib;

partial class AniCore
{
    internal void DisposeChain(bool includeWiths = true)
    {
        if (Scheduler.isBusy) Scheduler.SendDisposeChainCmd(this, includeWiths);
        else Cmd_DisposeChain(includeWiths);
    }

    internal void Cmd_DisposeChain(bool includeWiths)
    {
        foreach (var node in ChainNodes())
        {
            node.delayCarrier.SafeDispose(false);
            node.Cmd_Dispose(includeWiths);
        }

        // 得全部完成后再调用事件：
        foreach (var node in ChainNodes())
            node.InvokeOnChainDispose();
    }

    void InvokeOnChainDispose() => coldEvents?.onChainDispose.Invoke(CurAni(), nameof(Ani.OnChainDispose));
}