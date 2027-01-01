using EasyAniLib;

partial class AniCore
{
    internal void SetBreakCLoop(int cLoopIdx, bool @break, bool once)
    {
        // 能调用到这里这个core一定是Chain Lifetime，同时已经设置了loop：
        Assert.That(lifetime == Lifetime.Chain && curCLoopCnt != 0);

        // 这里先不管raw不raw，同步设置原始的数据Loop先：
        ref var loop = ref curCLoops[cLoopIdx];
        SetBreakCLoopImpl(ref loop, @break, once);

        // 如果是raw同时running in chain同时当前cloop的下标等于需要跳出的下标
        // 我们同步修改即可，至于running in chain时不相等的，因为我们已经设置了
        // 原始数据，那么等时机到了自然会set的；还有这里如果不是raw，那么一定没有
        // 启动，自然不需要管当前的cloop：
        if (runningInChain && headerCLoopSession.curCLoopIdx == cLoopIdx)
            SetBreakCLoopImpl(ref headerCLoopSession.curCLoop, @break, once);
    }

    static void SetBreakCLoopImpl(ref CLoop loop, bool @break, bool once)
    {
        loop.breakLoop = @break;
        loop.once = once;
    }

    internal void SetUntilCLoop(int cLoopIdx, CondCb until, float timeout)
    {
        Assert.That(lifetime == Lifetime.Chain && curCLoopCnt != 0);
        Assert.That(timeout is -1 or >= 0);

        ref var loop = ref curCLoops[cLoopIdx];
        SetUntilCLoopImpl(ref loop, until, timeout);

        // 这里可以不用分started和running，虽然有点多余，但是多赋值一次没问题：
        if (runningInChain && headerCLoopSession.curCLoopIdx == cLoopIdx)
            SetUntilCLoopImpl(ref headerCLoopSession.curCLoop, until, timeout);
    }

    static void SetUntilCLoopImpl(ref CLoop cLoop, CondCb until, float timeout)
    {
        cLoop.until = until;
        cLoop.timer.Init(timeout);
    }
}