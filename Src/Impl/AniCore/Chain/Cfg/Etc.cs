using EasyAniLib;

partial class AniCore
{
    internal float GetChainProgress()
    {
        if (!runningInChain) return 0;

        var sum = 0f;

        foreach (var node in sessionHeader.ChainNodes(true))
        {
            var totProgress = node.GetTotProgress();
            // 如果有一个－1的，那么返回－1：
            if (totProgress == -1) return -1;
            
            sum += totProgress;
        }

        // 然后用sum除以个数即可：
        return sum / headerCLinearSession.linearNodeCnt;
    }

    internal Ani GetChainLast(bool untilInactive)
    {
        // 当前一定是chain的元素，那么header一定不为null：
        // 同时元素长度至少为2：
        Assert.That(header != null && nodeList.Count >= 2);

        // 如果不是到未激活的元素，那么直接就是O(1)，通过数组访问即可：
        if (!untilInactive) return nodeList[^1];

        // 先初始化一个null的ani如果找不到，那么直接返回这个：
        AniCore ret = null;

        // 然后开始遍历：
        foreach (var node in ChainNodes(true))
            ret = node;

        return ret;
    }

}