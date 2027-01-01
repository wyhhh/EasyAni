using EasyAniLib;

partial class AniCore
{
    // 对于merge的实现，我们需要检查两条链是否在运行，如果有一条在运行
    // 需要stop，那么那看是否busy来判定：
    internal bool MergeChain(AniCore chain, float relativeOrDelay, bool delay, bool stopIfRunning)
    {
        // 这里我们就是需要先判断两个是否能停止或不需要停止：
        if (!CanStopChain(stopIfRunning, nameof(MergeChain), out bool thisNeedStop, out var thisSessionHeader)
            || !chain.CanStopChain(stopIfRunning, nameof(MergeChain), out bool chainNeedStop, out var chainSessionHeader))
            return false;

        // 在能够停止的情况同时需要停止就停止：
        if (thisNeedStop) thisSessionHeader.Cmd_StopChain(true,false);
        if (chainNeedStop) chainSessionHeader.Cmd_StopChain(true,false);

        MergeChainImpl(chain, relativeOrDelay, delay);
        return true;
    }

    // 到这里两个链都检查完毕，可以正式开始merge了：
    void MergeChainImpl(AniCore chain, float relativeOrDelay, bool delay)
    {
        // 当前一定是header：
        Assert.That(isHeader);
        // 先rebuild前面的，获得最后一个元素：
        var last = RebuildFront();

        // 然后把上一个的节点初始化下：
        last.nextNode.Init(chain, relativeOrDelay, delay);

        chain.RebuildChain(header, _headerCommon.nodeList.Count);
    }
}