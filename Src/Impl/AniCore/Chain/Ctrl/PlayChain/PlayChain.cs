using System;
using EasyAniLib;

partial class AniCore
{
    // 这里所谓的sub chain，是指当前链中存在子元素正在播放或暂停，或者
    // 本身元素正在链中运行：
    internal void PlayChain(bool chainActiveReplay, bool chainPausedReplay
        , bool subchainActiveReplay, bool subChainPausedReplay, bool includeWiths)
    {
        // play with在一开始调用时就set了：
        // 对于chain比较特殊，所以需要在这里就started：
        ResetAndGetStartedAll();

        // 这里不用去重置complete stopped为init，因为本质是操作chain，一般不会去
        // 以root ani状态为标准去看：
        // 现在统一都是要么busy send 要么直接跑：
        if (Scheduler.isBusy) Scheduler.SendPlayChainCmd(this, chainActiveReplay, chainPausedReplay, subchainActiveReplay, subChainPausedReplay, includeWiths);
        else Cmd_PlayChain(chainActiveReplay, chainPausedReplay, subchainActiveReplay, subChainPausedReplay, includeWiths);
    }

    internal void Cmd_PlayChain(bool chainActiveReplay, bool chainPausedReplay
        , bool subchainActiveReplay, bool subChainPausedReplay, bool playWiths)
    {
#if UNITY_EDITOR
        CheckInactivesNotRunning();
#endif

        // 对于play chain的实现，我们需要先判断当前元素是否有
        // header，表明正在运行中，先停止原先的链：
        // 这里有两种情况，一是当前元素本来就是header；二是是从子元素开始的
        // 如果是header那么只需要停止对应的元素再正常启动即可；就是说这个会话
        // 可以不用清，如果是子元素那么需要停止整个链，清空Play会话：
        // 如果不是include chain playing，那又分两种情况：
        if (runningInChain)
        {
            // 1. 当前元素为Header运行：
            // O - O - O，当前从头开始运行：
            // ^........
            if (isSessionHeader) PlayChainFromOriginHeader(this, chainActiveReplay, chainPausedReplay, playWiths);
            // 2. 当前元素为子元素运行：
            // H - O - O，当前元素是至少第二个，但是已经在运行了：
            // ....^.....
            else PlayChainFromOriginHeader(sessionHeader, subchainActiveReplay, subChainPausedReplay, playWiths);
        }
        else
        {
            // 3. 当前元素没有运行，但是子链在运行：
            // X - O - O，当前元素没有运行，但是子链正在运行：
            // ^........
            if (TryGetRunningSubHeader(out var sessionHeader))
                PlayChainFromOriginHeader(sessionHeader, subchainActiveReplay, subChainPausedReplay, playWiths);
            // 4. 当前元素没有运行，但是子链在运行：
            // X - X - X，从当前元素开始，所有链上元素都没有运行：
            // ^........
            else StartPlayChain(playWiths);
        }
    }

    // 当前没有在播放状态，那么必然没有playing或paused，所以那两个参数可以不要了：
    void StartPlayChain(bool playWiths)
    {
        // 所以只有这三种情况：
        Assert.That(_chainSession_.state is ChainState.Unstarted);

        // 这里是必要的，下面是选择的：
        ResetChainSessions(playWiths);
        ResetCLoopData();

        // 直接把header启动即可：
        Cmd_PlayNode(playWiths);
    }

    void CheckInactivesNotRunning()
    {
        // 这里就是说如果遍历全部的元素，包括没有激活的，那么必然是没有运行的：
        foreach (var node in ChainNodes())
            if (!node.chainActive)
                Assert.That(!node.runningInChain);
    }

    // 即当前元素没有在chain中运行，但是后续元素有：
    bool TryGetRunningSubHeader(out AniCore subSessionHeader)
    {
        // a当查找后续第一个运行的元素时，同样是直到inActive的，因为Play
        // 本来就只会到Inactive的元素，就是说如果没有active，必然不会运行：
        foreach (var node in ChainNodes(true))
            if (node.runningInChain)
            {
                subSessionHeader = node;
                return true;
            }

        subSessionHeader = null;
        return false;
    }

    void ResetAndGetStartedAll()
    {
        // 当play chain后，全部的激活的元素都设置为started，即不能再编译了：
        // 这里不应该只到inactive的，因为可能是在比如BtnEvent中Chain好，但是
        // 有一个Inactive了，此时应该全部mute掉，防止下次对于它的设置再次生效：
        foreach (var node in ChainNodes(true))
        {
            // 这里把每个元素都设置好play with，这样在后续的访问中也快一点：
            node.ResetStates();
        }
    }

    internal bool ChainInactive(string method)
    {
        if (!chainActive)
        {
            Log.Warning($"当前Ani \"{name}\" 没有激活 Chain 功能，所以调用 {method} 时跳过");
            return true;
        }

        return false;
    }

    // 所谓origin header就是说正在运行的header是：
    void PlayChainFromOriginHeader(AniCore originHeader, bool chainActiveReplay,
        bool chainPausedReplay, bool startWiths)
    {
        switch (originHeader.curChainState)
        {
            case ChainState.Playing:
                // 如果没有开启replay，那么直接返回即可：
                if (!chainActiveReplay) return;

                // 否则我们先直接停止整条链，也不太好像单个ani一样直接replay
                // 因为不知道哪个在运行，而且链的运行生命周期也得从开头开始：
                break;
            case ChainState.Paused:
                // 同样的，如果没有开启这里我们直接resume即可：
                if (!chainPausedReplay)
                {
                    originHeader.Cmd_ResumeChain(startWiths, false);
                    return;
                }

                break;
            // 此时一定没有这个状态：
            default: throw new Exception("unexpected path");
        }

        // 然后二者公有的都是先停止再启动chain：
        StopAndPlayChain(originHeader, startWiths);
    }

    // 参数是需要停止的session header是？
    void StopAndPlayChain(AniCore stopSessionHeader, bool startWiths)
    {
        Assert.That(stopSessionHeader != null);

        stopSessionHeader!.Cmd_StopChain(startWiths, false);
        // 然后都是start当前的header：即可：
        StartPlayChain(startWiths);
    }

    // 一个impl，一个play chain，非impl的就是多了一些分发的操作：
    internal void Cmd_PlayNode(bool playWiths)
    {
#if UNITY_EDITOR
        // 这里给一个友好的提示：
        if (isStarted) Log.Info($"当前Chain节点 {name} 已经启动：{coreState}（Session Header = {sessionHeader.name}），将重新播放");
#endif

        // 这里好像replay的两个bool没关系，但实际上可能在已经在运行了
        // 虽然整个链没有启动，但单独的运行还是可以的
        // 所以这里强制是两个true，这样可以覆盖掉原有的状态，而Play这个控制是
        // 完备的，即可以覆盖全部Play状态：
        // 或者说这这里的replay和单个replay不是一个概念，这是指整个的replay策略： 
        PlayImpl(true, true, playWiths, PlayFrom.Node);
    }
}