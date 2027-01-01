using EasyAniLib;

partial class AniCore
{
    internal void PauseChain(float duration, CondCb until, bool repause, bool includeWiths)
    {
        if (Scheduler.isBusy) Scheduler.SendPauseChainCmd(this, duration, until, repause, includeWiths);
        else Cmd_PauseChain(duration, until, repause, includeWiths, true);
    }

    internal void Cmd_PauseChain(float duration, CondCb until,
        bool repause, bool includeWiths, bool warning)
    {
        switch (curChainState)
        {
            // 这里可以直接把两种状态的逻辑都让渡到普通的pause实现：
            case ChainState.Playing:
                PauseOnChainRunning(duration, until, repause, includeWiths);
                // 这里设置paused即可：
                curChainState = ChainState.Paused;
                break;
            case ChainState.Paused:
                PauseOnChainRunning(duration, until, repause, includeWiths); break;
            // unstarted的不能pause：
            default:
                // 这里和pause no check的一样，都需要传入是否warning，因为这也可能被chain调用，比如
                // 当前元素是一个with的header：
                if (warning) WarningCantCtrlChain(nameof(PauseChain));
                return;
        }
    }

    void InvokeOnChainPause() => coldEvents?.onChainPause.Invoke(CurAni(), nameof(Ani.OnChainPause));

    void PauseOnChainRunning(float duration, CondCb until, bool repause, bool includeWiths)
    {
        // 然后我们对每个元素都调用这个pause实现即可：
        foreach (var node in ChainNodes(true))
        {
            node.delayCarrier.SafePauseInternal(duration, until, repause, false);

            node.PauseSelfAndWiths(duration, until, repause, includeWiths);
        }

        // 这里我们重新再来一轮，因为需要等所有的元素都真正pause完之后再调用，保证
        // 事件是最后完成的，才有它的意义：
        foreach (var node in ChainNodes(true))
            node.InvokeOnChainPause();
    }

    void WarningCantCtrlChain(string method)
    {
        // 那么能到这里的不一定是session header，因为可能在没启动时调用：
        Log.Warning($"在Ani \"{name}\" 的当前状态  {curChainState}  时调用 {method} 无效，已忽略");
    }
}