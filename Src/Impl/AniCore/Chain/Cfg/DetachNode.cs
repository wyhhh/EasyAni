using EasyAniLib;

partial class AniCore
{
    // 返回前边和后边的链：
    internal bool DetachNode(out Ani front, out Ani back, bool stopIfRunning)
    {
        front = default;
        back = default;
        if (!TryStopChain(stopIfRunning, nameof(DetachNode))) return false;

        DetachChainImpl(out front, out back);
        return true;
    }


    void DetachChainImpl(out Ani front, out Ani back)
    {
        // 此时一定没有running：
        Assert.That(!runningInChain);

        // 我们首先要分清结构：
        // 1. 单元素，即只有一个元素的链，我们直接设置好必要的属性即可：
        if (nodeCnt == 1)
        {
            SingleNodeToOwned();
            // 必定是两个default：
            front = default;
            back = default;
        }
        // 如果是2个元素的：
        else if (nodeCnt == 2)
        {
            // 如果是首位：
            if (nodeIdx == 0) DetachHeaderInTwo(out front, out back);
            // 如果是第二个元素：
            else DetachTailInTwo(out front, out back);
        }
        else DetachMiddle(out front, out back);
    }

    // 分离中间元素：
    void DetachMiddle(out Ani front, out Ani back)
    {
        var header = this.header;

        /* Rebuild前边： */
        var last = RebuildFront();

        /* 处理当前元素： */
        var next = MiddleNodeToOwned();

        last.nextNodeCore = next;

        /* Rebuild后边： */
        // 第二个参数直接通过header访问，不走ref header打头的，因为多此一举：
        next.RebuildChain(header, header._headerCommon.nodeList.Count);

        // 最后set即可：
        front = header;
        back = next;
    }

    // 再把中间元素 也就是当前元素变成Owned：
    AniCore MiddleNodeToOwned()
    {
        // 这里就是last node to owned + 下一个节点数据的clear即可：
        LastNodeToOwned();

        // 然后再清除前获得下next：
        return GetNextBeforeClear();
    }

    void DetachTailInTwo(out Ani front, out Ani back)
    {
        // 此时front为header，提前设置，防止后面清空：
        // 当然这里可以写在最后，因为没有清空，但还是这么
        // 写保险点：
        front = header;
        // 先rebuild前边的链：
        RebuildFront();
        LastNodeToOwned();

        back = default;
    }

    void DetachHeaderInTwo(out Ani front, out Ani back)
    {
        var next = HeaderNodeToOwned();

        // 然后从这里开始重新build：
        next.RebuildChain(next, 0);

        // 因为前面的已经是要分离的元素了，所以是Default：
        front = default;
        back = next;
    }

    // 非header最后一个节点to owned：
    void LastNodeToOwned()
    {
        ClearCLoop();
        SetLifetime(Lifetime.Owned);

        // 此时下一个元素一定没有值：
        Assert.That(!nextNode.hasVal);
    }

    // header的to owned：
    AniCore HeaderNodeToOwned()
    {
        SingleNodeToOwned();
        return GetNextBeforeClear();
    }

    AniCore GetNextBeforeClear()
    {
        // 先缓存下next，再return出去：
        var next = nextNodeCore;
        // 同时需要把节点数据清空：
        nextNode.Clear();

        return next;
    }

    void SingleNodeToOwned()
    {
        // 必然自己是header：
        Assert.That(isHeader);
        // 首先清除cloop，不管有没有使用：
        ClearCLoop();
        // 清空node list：
        nodeList.Clear();
        // header倒不用set null，因为下次会覆盖，它属于次级的判断标准：

        // 最后直接设置为owned生命周期：
        SetLifetime(Lifetime.Owned);
    }

    void WarningCantStopChain(string method) => Log.Warning($"Ani \"{name}\" 在调用 {method} 时调度器处于 Busy 状态，此时不能先停止已经在运行的链，请不要在 Ani 的类 “Playing” 事件回调中使用此方法");
}