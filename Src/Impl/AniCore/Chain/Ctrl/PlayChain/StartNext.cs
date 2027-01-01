using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    void PlayNext_OnReady()
    {
        ResolveNext();
        // 如果下一个元素不合法，那么直接跳过：
        // 这里就是第一次尝试设置下node是否需要跳过：
        // 这里加上wrapNext就是在Resolve中会设置好这个值
        // 如果已经是wrap了，那么后续必定不需要执行，因为
        // 目前wrap就是在OnEnd时执行：
        if (skipNext || forceStartOnEnd) return;

        switch (nextNode.type)
        {
            case StartType.Delay: PlayChainNext_ByDelayImpl(); break;
            case StartType.Start: PlayChainNext_OnBeginImpl(); break;
            // 这里是Impl，因为没有加Guard，而Guard在上面：
            case StartType.Progress: PlayChainNext_ByProgressImpl(); break;
        }
    }

    // 返回是否需要提前跳出：
    // 同步返下一个元素：
    // out返回是否在当前强制启动元素？
    void ResolveNext()
    {
        // 首先初始化以下变量：
        skipNext = true;
        // 是否回到第一个元素？
        forceStartOnEnd = false;
        transitionLoop = false;

        // 首先这个元素必须是Chain的生命周期，这是基本的，不然就是普通的元素，跳过；
        // 其次需要开启这个会话；第三是必须有下一个元素：
        if (!runningInChain || !chainActive) return;

        // 能进来一定是chain：
        Assert.That(lifetime == Lifetime.Chain);

        // 再分情况处理下是否使用chain loop：
        if (headerUseCLoop)
        {
            // 这里需要加上没有在完成chain时，这里只是Send，然后该干嘛
            // 干嘛，至于正确的状态维护，放到cmd中执行：
            if (!headerCompletingChain && TrySendBreakCLoop()) return;

            // 这里会直接设置好next：
            // 这里同时会设置wrapNext：
            if (UpdateCLoopNextNode(out forceStartOnEnd, out transitionLoop)) return;

            // 注意这里给的提示和下面linear不完全一样：
            // 而且需要在上面SetCLoopNext返回false后，即没有到达最后一个元素时
            // 判断，因为当前元素一定不是没有激活的：
            if (!resolvedNext.chainActive)
            {
                Log.Info($"当Ani \"{name}\" 启动 {nameof(Ani.PlayChain)} 时，下一个元素 {resolvedNext.name} 未激活 Chain，那么整个 Chain Loop 将会中断");
                // 并且标记此时为true：
                headerCLoopSession.interrupted = true;
                return;
            }
        }
        else
        {
            if (!hasNext) return;

            // 因为是Chain Scope，那么下一个必然是Chain生命周期：
            // 因为如果能进到PlayChain，必然是设置好每个元素为LifeTime了的
            // 同时session header不为null时scope必定为chain：
            Assert.That(nextNodeCore.lifetime == Lifetime.Chain);

            // 别忘了这里set next，即是普通线性遍历时next就是下一个元素：
            resolvedNext = nextNodeCore;

            // 这里使用resolved，因为上面设置过了对应的引用：
            if (!resolvedNext.chainActive)
            {
                Log.Info($"当Ani \"{name}\" 启动 {nameof(Ani.PlayChain)} 时，下一个元素 {resolvedNext.name} 未激活 Chain 功能，已忽略");
                // 那么需要跳过当前后续的Chain调度了：
                return;
            }
        }

        // 同时如果当前节点已经是回调节点了，设置强制在末尾启动同时返回true：
        // 至于这里为什么要在这里位置判断，因为需要先判断下一个元素是否已经
        // 激活或者当前元素已经是最后一个，那么就不需要走这里了：
        // -------------------------------------------------------------
        // 这里只有进度的才需要设置成按末尾调用，其他类型正常调用即可：
        if (aniType == AniType.Callback && nextNode.type == StartType.Progress)
        {
            forceStartOnEnd = true;
            return;
        }

        // 只有到最后才是不跳过下一个：
        skipNext = false;
    }

    void PlayNextAndWiths_OnReady()
    {
        PlayNext_OnReady();

        // 只有在启动了这个时才play：
        if (startWiths) PlayWiths_OnReady();
    }

    // 这个running包含当前core的delaying和playing两个状态：
    void PlayNextAndWiths_OnRunning()
    {
        PlayNext_ByProgress();
        PlayWiths_OnPlaying();
    }


    // 这里参数叫old，是因为调用时可能已经变old了，就是在发送后
    // 有元素已经正常走流程，轮转到下一CLoop中了，那么此时我们不需要
    // 处理这个cloop的break，就是刚好在帧末尾错过了：
    internal void Cmd_BreakCloop(int oldCLoopIdx)
    {
        // 当前在cmd中调用者就是session header，所以下面的可以省掉header前缀的
        // 调用：
        Assert.That(Equals(sessionHeader));

        // 当前已经是新的cloop了，直接跳过接下来的处理：
        if (_cLoopSession_.curCLoopIdx != oldCLoopIdx) return;

        StopCLoopElms();
        UpdateNextLoopOnBreakCLoop();
    }

    // 然后我们选择当前的元素即session header调用下更新下一个cloop的逻辑
    // 或启动下一个resolved元素：
    void UpdateNextLoopOnBreakCLoop()
    {
        // 然后我们这个update尝试更新下：
        var isLastCLoop = UpdateNextCLoop_OrComplete(out _, out _);

        // 如果当前已经是最后一个loop了，那么选一个元素调用下on end即可：
        if (isLastCLoop)
        {
            // 首先假定cloop一定完成了，因为都整个完成了，正确的状态应该是这样的：
            Assert.That(headerCLoopsComplete);

            // 这里from stop应该算是，注意这里只是调用cloop on end
            // 不是直接调用ChainPartComplete，因为可能其他元素还在运行，那么不算
            // 真正完成
            CLoopOnEndImpl(true);
        }
        // 如果没有，那么正常启动即可：
        // 然后这里直接调用cmd play即可：
        // 这里用session header的start withs就行，因为第一个启动的会保存：
        else resolvedNext.Cmd_PlayNode(sessionHeader.startWiths);
    }

    // 这里我们把当前loop的元素统一停止下：
    void StopCLoopElms()
    {
        for (var i = _cLoopSession_.curCLoop.begin; i <= _cLoopSession_.curCLoop.end; i++)
            nodeList[i].StopSelfAndWiths(sessionHeader.startWiths,false);
    }

    // 这里还是要返回bool提前退出同时把skipNext设为true什么的
    // 因为如果不管后续的启动下一个，可能会先发送Break，那么此时
    // 停止的B是一个Complete状态，没有成功，但同时因为后续发送了B
    // Play，导致不该Play的Play了，从而造成Bug，所以应该返回：
    bool TrySendBreakCLoop()
    {
        // InRange判断即当前元素没有在当前Loop中，那么不管 返回false，比如多个
        // loop元素已经启动的，但是当前loop只包含少部分启动的元素，
        // 所以需要这个排除非cur loop的元素，和它们不相关了：
        // ----------------------------------------------------
        if (!headerCurCLoop.InRange(this)) return false;

        // 这里做一个优化，就是当已经发现break后，那么当前元素也无条件skipNext同时
        // 返回true禁用掉接下来的逻辑，做一个保险，就相当于是弱化版的抑制整个Ani的
        // 调用，只需要在特定条件下排除，而不需要每帧都判断一个frame count做整体的
        // 判断，会少每帧的这么一个判断why not？
        if (headerCurCLoop.isBreakCLoopFrame)
        {
            skipNext = true;
            return true;
        }

        // 这里两个是特殊判断，提前进入下一个循环或结束：
        // 如果跳出当前循环，那么直接走准备结束或去往下一个loop：
        // 首先需要保证当前的frame不等于已经跳出时的frame，防止当前元素
        // 和同一loop的正在运行的元素重入这里：
        if (DoBreakCLoop() || InvokeCLoopUntil())
        {
            // 然后直接发送即可：
            Scheduler.SendBreakCLoopCmd(sessionHeader, headerCLoopSession.curCLoopIdx);
            // 更新当前帧：
            headerCurCLoop.breakCLoopFrame = Time.frameCount;

            // 同时别忘了这里：
            skipNext = true;
            return true;
        }

        return false;
    }

    // 这里我们需要分清secs为0和不为0两种情况：
    // 这些都加
    void PlayChainNext_ByDelayImpl()
    {
        // 如果为0直接启动Ani，不用先启一个Carrier：
        if (nextNode.delay == 0)
        {
            // 因为这里一定是Busy的，那么就一定没有过期
            // 因为能启动就是没有过期的，要过期比如Dispose
            // 那么这里就执行不了了，因为会直接把元素从调度中移除：
            Assert.That(Scheduler.isBusy);

            PlayNextAndSetSkip();
        }
        // 如果不为0，那么启动Carrier：
        else
        {
            // 这里应该绑定在这个nodeData上，因为是要启动它的：
            resolvedNext._nodeData.delayCarrier = 
                Carrier.StartChainDelay(nextNode.delay, resolvedNext);
            // 同时设置跳过下一个，上面分支已经设置了：
            skipNext = true;
        }
    }

    // 处理在start启动的情况：
    // 这样即可：
    void PlayChainNext_OnBeginImpl() => PlayNextAndSetSkip();

    // 这里就很简单了，因为是否跳过前面已经判断了：
    // 这个方法还承载着随时跳出cloop的功能：
    void PlayNext_ByProgress()
    {
        // 首先能判断try break的前提是running in chain + use cloop
        if (runningInChain && headerUseCLoop && !transitionLoop && TrySendBreakCLoop() || skipNext)
            return;

        // 到这里就是没有skipNext，那么一定是running in chain的：
        Assert.That(runningInChain && lifetime == Lifetime.Chain);

        // 这里加上没有next，因为可能是最后一个元素了：
        // 记得加上类型判断：
        // 这里可以不用判断是否有下一个了，因为在开始时已经判断了：
        // -----------------------------------------------------------
        // 当wrapNext时，不需要走Progress：
        if (forceStartOnEnd || nextType != StartType.Progress)
            return;

        Assert.That(hasNext);

        PlayChainNext_ByProgressImpl();
    }

    void PlayChainNext_ByProgressImpl()
    {
        var totProgress = GetTotProgress();
        // 当获取到-1，抛出异常
        ThrowIfNegativeOne(totProgress, nameof(PlayChain));

        // 满足条件：
        if (totProgress >= nextNode.relative)
            PlayNextAndSetSkip();
    }

    // 最后在OnEnd时调用这个：
    void PlayChainNext_OnEnd()
    {
        // 这里需要加上on end判断，因为可能直接修改进度跳过中间可能会
        // 启动的那个点，那么skipNode就没有设置了：
        // 这里是不是wrapNext时同时不是Type=OnEnd时返回，即如果是wrapNext了
        // 就不返回了：
        if (skipNext || nextType != StartType.End && !forceStartOnEnd) return;

        // 正常来说这里必然是wrap或OnEnd：
        Assert.That(forceStartOnEnd || nextNode.type == StartType.End);

        PlayNextAndSetSkip();
    }

    void PlayNextAndSetSkip()
    {
        PlayNext(resolvedNext);
        skipNext = true;
    }

    // 这个是所有启动下一个元素的入口，包括start next delay：
    void PlayNext(Ani node)
    {
        // 然后我们每次Play Node不管有没有启用until和timeout，我们直接设置就行
        // 因为反正只是一个赋值，而不需要再判断，因为你先判断也需要一次读+判断
        // 指令，正常情况下是大于直接写的，哪怕这个分支90%都是false：
        headerCurCLoop.timer.Relay(node.core);

        Scheduler.SendPlayNodeCmd(node);
    }

    void ThrowIfNegativeOne(float totProgress, string method)
    {
        if (totProgress == -1)
            throw Log.NewChainException($"当前Ani \"{name}\" 在运行 {method} 处理相对进度时出错，存在任意类型的 Until  {nameof(PlayType)} 的阶段或无限 Loop，此时无法计算总进度，请改用固定时长相对时间");
    }
}