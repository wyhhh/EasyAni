using EasyAniLib;

partial class AniCore
{
    // 首先我们需要检查是否在运行，如果有任意一个在运行，
    // 我们根据参数选择是否先停止或直接return：
    // 返回是否操作成功：
    internal bool SplitChain(bool stopIfRunning)
    {
        if (!TryStopChain(stopIfRunning, nameof(SplitChain))) return false;

        SplitChainImpl();
        return true;
    }

    // 尝试停止当前 Chain。
    // 返回 false 表示不能停（正在运行且不允许停）。
    // 返回 true 表示已经停止，可以继续操作：
    bool TryStopChain(bool stopIfRunning, string method)
    {
        if (CanStopChain(stopIfRunning, method, out var needStop, out var sessionHeader))
        {
            // 如果需要的话，再停止：
            if (needStop) sessionHeader.Cmd_StopChain(true,false);
            return true;
        }

        return false;
    }
    
    // 返回是否能够停止，但是能停不代表需要停：
    bool CanStopChain(bool stopIfRunning, string method, out bool needStop, out AniCore sessionHeader)
    {
        needStop = true;
        // 情况 1：自己在链中运行
        if (runningInChain)
        {
            sessionHeader = this.sessionHeader;
            return !CheckCantStop(stopIfRunning, sessionHeader, method);
        }

        // 情况 2：自己没运行，但子链在运行
        if (TryGetRunningSubHeader(out sessionHeader))
            return !CheckCantStop(stopIfRunning, sessionHeader, method);

        // 情况 3：完全没运行，不需要 stop
        needStop = false;
        return true;
    }

    // 挨个检查两个条件，如果有一个条件不满足，那么return true，阻止后续行为：
    bool CheckCantStop(bool stopIfRunning, AniCore sessionHeader, string method)
    {
        if (!stopIfRunning)
        {
            WarningAnyRunningInChain(method, sessionHeader);
            return true;
        }

        if (Scheduler.isBusy)
        {
            WarningCantStopChain(method);
            return true;
        }

        return false;
    }

    void SplitChainImpl()
    {
        // 此时session header一定为null：
        Assert.That(sessionHeader == null);

        RebuildFront();
        RebuildChain(this, 0);
    }

    // 从前面的Chain开始重置：
    // 返回最后一个节点：
    AniCore RebuildFront()
    {
        // 我们最获得上一个元素：
        var last = GetLastNode();
        // 我们对于header可以直接设置即可：
        // 此时访问的是header的nodelist，要注意：
        nodeList.Count = _nodeData.index;

        // 注意这里是用node list遍历，设置好count后就会遍历到当前元素之前：
        foreach (var core in nodeList)
        {
            Assert.That(core.sessionHeaders_asWithElm.Count == 0);

            core.ClearCLoop();
        }

        // 然后我们清空最后个的下一个节点：
        last!.nextNode.Clear();
        return last;
    }

    // 清空当前cloop数据：
    internal void ClearCLoop() => _nodeData.cLoopData.Reset();

    // 从当前元素的链开始向下重置：
    // 注意这个主调者和header不一定是同一个，如果是就不需要把header单独做成
    // 参数了：
    void RebuildChain(AniCore header, int from)
    {
        // 此时这个list一定为0：
        Assert.That(_headerCommon.nodeList.Count == 0);

        // 对每个节点遍历操作：
        foreach (var node in ChainNodes())
        {
            // 首先设置header：
            node.header = header;
            // 然后才能设置这个：
            nodeList.Add(node);

            // 同时这个count一定为0：
            Assert.That(node.sessionHeaders_asWithElm.Count == 0 && node.sessionHeader == null);

            // 重置下标：
            node._nodeData.index = from++;
            // 清空下cloop的数据：
            node.ClearCLoop();
        }
    }

    AniCore GetLastNode()
    {
        // 当前元素一定不是第一个：
        Assert.That(_nodeData.index > 0);
        return nodeList[_nodeData.index - 1];
    }

    // 警告下任意的header在运行中：
    void WarningAnyRunningInChain(string method, AniCore sessionHeader) =>
        Log.Warning($"Ani \"{name}\" 在调用 {method} 时，Session Header \"{sessionHeader.name}\" 正在运行，无法继续操作，已忽略");
}