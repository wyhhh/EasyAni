using System;
using EasyAniLib;

partial class AniCore
{
    // 准备chain loop的数据：
    void ResetCLoopData()
    {
        if (!curUseCLoop) return;

        // 当前运行的必定是session header，所以直接从_chainLoopData开始访问：
        Assert.That(sessionHeader.Equals(this));

        // 确定tail已经初始化：
        EnsureChainLoopsTail();

        // 重置cloop会话数据：
        _cLoopSession_.ResetOnPlay(ref headerCLoops, ref nodeList);

        // 同时assert当前元素一定是cloop的第一个元素
        Assert.That(nodeIdx == _cLoopSession_.curCLoop.begin);
    }

    void EnsureChainLoopsTail() => sessionHeader._nodeData.cLoopData.EnsureTail(ref nodeList);

    // 返回是否需要上层调用者设置提前跳出SkipNode：
    // 同时返回是否下一个元素
    // breakOk：是否跳出顺利？
    bool UpdateCLoopNextNode(out bool wrapNext, out bool transitionLoop)
    {
        wrapNext = false;
        transitionLoop = false;

        // 如果当前节点不是一轮的最后一个节点，那么下一个节点设置成nextNodeCore即可：
        if (!IsLastNodeOfRound())
        {
            resolvedNext = nextNodeCore;
            // 不需要结束接下来全部的判断是否启动下一个节点，即需要判断是否
            // 启动下一个节点：
            return false;
        }

        // 是一轮中的最后一个阶段 → 判断是否最后一轮，那么有两种选择，一是是否是
        // 最后一轮了，那么直接返回true，当前节点不用再启动下一个；否则
        // 需要设置下一个Loop：
        if (headerCLoopSession is { overMaxRounds: true, curCLoop: { infinite: false } } || headerCompletingChain)
            return UpdateNextCLoop_OrComplete(out wrapNext, out transitionLoop);

        // 无限循环 或 不是最后一轮 → 进入下一轮
        resolvedNext = headerCLoopSession.UpdateNextRound(ref nodeList);

        wrapNext = true;
        return false;
    }

    bool IsLastNodeOfRound() => headerCLoopSession.isLastNodeOfRound(this);

    bool DoBreakCLoop()
    {
        if (!headerCurCLoop.breakLoop) return false;

        // 清理字段：
        if (headerCurCLoop.once)
        {
            headerCurCLoop.breakLoop = false;
            headerCLoops[headerCLoopSession.curCLoopIdx].breakLoop = false;
        }

        return true;
    }

    // 返回是否调用后返回true：
    bool InvokeCLoopUntil()
    {
        if (!headerCurCLoop.useUntil) return false;

        // 如果当前的timeout模块尝试update成功则返回true：
        if (headerCurCLoop.timer.TryUpdate(this)) return true;

        try
        {
            // 这里的ani是session header：
            if (headerCurCLoop.until.Invoke(sessionHeader))
                return true;
        }
        catch (Exception e)
        {
            Log.AniCallbackError(sessionHeader, "ChainLoopUntil", e);
            return true;
        }

        return false;
    }

    bool UpdateNextCLoop_OrComplete(out bool wrapNext, out bool transitionLoop)
    {
        transitionLoop = false;
        // 严格来讲这里不算是一个cloop的完成，需要等到这个元素OnEnd
        // 时才算，但是只是这里的判断刚好能够满足需求，同时这个元素
        // 启动时必定会OnEnd（正常情况下），所以提前计算了，问题不大：
        OnOneCLoopCompleteAdvanced();

        // 最后一个 loop → 完成
        if (IsLastCLoop())
        {
            // 当然这里写不写无所谓，因为不会再启动下一个元素了：
            wrapNext = false;
            return true;
        }

        // 不是最后 loop → 前进 loop
        resolvedNext = headerCLoopSession.UpdateNextLoop(ref headerCLoops, ref nodeList);
        // 这里是否需要取决于下一个是不是当前元素的后续节点，不过
        // 分两种情况又有点奇怪了，所以先统一wrapNext
        wrapNext = true;
        transitionLoop = true;
        // 这里其实可以返回true，那么可以省一个forceStart的判断，但为了
        // 逻辑的完成性，还是这样：
        return false;
    }

    bool IsLastCLoop() => headerCLoopSession.isLastCLoop(headerCLoopTotCnt);

    // 这里加了Advanced，表示提前了
    void OnOneCLoopCompleteAdvanced() => headerCLoopCompletes++;
}