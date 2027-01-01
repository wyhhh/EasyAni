using EasyAniLib;

partial class AniCore
{
    internal void ResumeChain(bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendResumeChainCmd(this,includeWiths);
        else Cmd_ResumeChain(includeWiths,true);
    }

    internal void Cmd_ResumeChain(bool includeWiths, bool warning)
    {
        // 二次检查：
        if (WarningCantResumeChain(warning)) return;

        foreach (var node in ChainNodes(true))
        {
            node.delayCarrier.SafeResume(false);
            
            node.ResumeSelfAndWiths(includeWiths,false);
        }

        // 然后切换到playing即可：
        curChainState = ChainState.Playing;

        // 最后统一调用：
        foreach (var node in ChainNodes(true))
            node.InvokeOnChainResume();
    }

    void InvokeOnChainResume() => coldEvents?.onChainResume.Invoke(CurAni(), nameof(Ani.OnChainResume));

    bool WarningCantResumeChain(bool warning)
    {
        if (!canResumeChain)
        {
            if (warning)
                WarningCantCtrlChain(nameof(Ani.ResumeChain));
            return true;
        }

        return false;
    }
}