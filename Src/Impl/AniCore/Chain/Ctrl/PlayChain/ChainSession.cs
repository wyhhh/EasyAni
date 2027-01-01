using EasyAniLib;

partial class AniCore
{
    // 设置chain play会话，在每次播放时设置：
    // 返回是否是非正常scope？
    // 这里同时设置chain整体的和CLinear的：
    void ResetChainSessions(bool playWiths)
    {
        // 访问当前的withs complete设置：
        _chainSession_.ResetOnPlay(_nodeData.waitForWiths);
        _cLinearSession_.ResetOnPlay(curUseCLoop);

        // 那么剩下的就是把每个节点设置好Header：
        StopAndSetNodes(playWiths);
    }

    // 遍历设置即可：
    void StopAndSetNodes(bool playWiths)
    {
        // 这是从根元素开始遍历的：
        foreach (var node in ChainNodes(true))
        {
#if UNITY_EDITOR
            // 设置header指向：
            WarningNodeCanStop_Editor(node);
#endif

            // 把每个都停止：
            // 必然是不检查chain的，因为当前就是在chain中：
            // 这里直接使用Root是因为既然在跑到这里，必然是没有过期的
            // 因为在调用最上层入口已经检查了：
            // 这里直接调用Stop就行，因为在cmd中：

            // 这里需不需要停止withs 取决于有没有选择启动 withs：
            node.StopSelfAndWiths(false, playWiths);

            node.sessionHeader = this;

            // 这里只是一个简单的++，所以不判断是否使用cloop了，要注意下：
            _cLinearSession_.linearNodeCnt++; // 每次++
            
            // 同样的，只有开启withs才需要设置wait for：
            if (playWiths) InitWaitForWiths(node);
        }
    }

    // 当当前Chain元素在动画结束时应该做什么：
    // 这里有两套系统，分别对应着Linear和Loop的，但是Loop结束的标志是
    // 按全部Loop运行完算的，因为每个Loop可能是Until的，或者是无限循环
    // break的，所以按Loop数比较靠谱：
    void ChainOnEnd(bool fromStop)
    {
        if (headerUseCLoop) CLoopOnEnd(fromStop);
        else CLinearOnEnd(fromStop);
    }

    // 对于每个node元素，我们把它withs元素绑定到当前这个元素为header：
    void InitWaitForWiths(AniCore core)
    {
        // 如果没有开启，那么不需要：
        // 如果当前header没有开启等待或当前元素没有激活with功能，那么
        // 这个元素不需要添加队列等等：
        if (!_nodeData.waitForWiths || !core.withActive) return;

        // 那么只需要把当前header enqueue到对应with元素的队列中记录下即可：
        // 同时记录下总个数：
        foreach (ref var elm in core.WithElms(nameof(PlayChain)))
        {
            elm.ctrl.ForEachImpl(static c =>
                c.ani.core.sessionHeaders_asWithElm.Enqueue(c.arg), this);

            // 然后记录下总数：
            _chainSession_.totalWithsCnt++;
        }
    }

    void NormalAniOnEnd(bool fromStop)
    {
        // 在这里调用这个：
        groupCore?.OnMemberEnd(this);

        InvokeOnEnd_SessionHeaders_asWithElm(fromStop);
    }

    // 尝试调用会话header的方法:
    void InvokeOnEnd_SessionHeaders_asWithElm(bool fromStop)
    {
        // 直接出队然后调用这个方法即可：
        while (sessionHeaders_asWithElm.Count > 0)
            sessionHeaders_asWithElm.Dequeue().OnEnd_asWithElm(fromStop);
    }

    // 这个方法给属于with的元素在on end时complete(作为普通元素或Chain完成时)调用的：
    void OnEnd_asWithElm(bool fromStop)
    {
        // 这里我们先++，然后再判断是否两个条件都满足，如果是那么可以
        // 调用最终的chain on complete了：
        _chainSession_.totalWithsCompletes++;

        // 最后如果完成了，调用这个on complete即可：
        if (_chainSession_.withsPartComplete && chainPartComplete)
            _FinishChainEnd(fromStop);
    }

    void CLoopOnEnd(bool fromStop)
    {
        // 这里不用++CLoopCompletes，因为在这个元素启动时已经按
        // 情况加了：
        // 这里还需要保证每个元素都complete了，不然不算是完成：
        // 这里就是当中断后也执行complete：
        // ------------------------------------
        // 这里同时加上这个判断，表示在当前break cloop cmd时stop任意元素时
        // 防止进入这个逻辑，然后手动找一个元素调用面的impl即可：
        // --------------------------------------------------------
        // 同样的，因为这里屏蔽掉了on end的执行，转到cmd中执行，那么一定不会
        // 调用 on end impl，所以一定不会结束，这个逻辑等到cmd中找header执行即可：
        if (headerCurCLoop.isBreakCLoopFrame) return;

        CLoopOnEndImpl(fromStop);
    }

    void CLoopOnEndImpl(bool fromStop)
    {
        // 这里加上一个当正在完成这个chain时，如果此时也全部元素完成了，那么说明就是整个完成了
        // 有一种情况就是只有一个CLoop，然后运行到最后一个元素了，但是起点判断cloop时已经过了
        // completing chain的点了，所以这里补上：
        if ((headerCLoopsComplete || headerCLoopSession.interrupted || LastNodeCompletingChain())
            && AllNodesCompleted())
            ChainPartComplete(fromStop);
    }

    // 即同时正在完成chain 是最后一个cloop + 最后一个节点： 
    // 虽然是completing，同时也需要是最后一个循环的最后一个元素：
    bool LastNodeCompletingChain() => headerCompletingChain && IsLastCLoop() && IsLastNodeOfRound();

    void CLinearOnEnd(bool fromStop)
    {
        headerCLinearSession.linearCompletes++;

        // 考虑withs系统再计算是否完成：
        if (headerCLinearSession.complete) ChainPartComplete(fromStop);
    }

    // 这个方法就是在说只是chain 的部分完成了，如果启动了withs complete，
    // 那么还需要知道withs的部分是否已经完成：
    void ChainPartComplete(bool fromStop)
    {
        // 不管怎么样，首先chain的部分是已经完成了，需要同步这个变量：
        headerChainPartComplete = true;

        // 这里还需要多判断一个条件，就是当使用了withsComplete机制时，withs是否
        // 已经完成：
        // 这里当interrupt后直接走后面的分支：
        if (!headerCLoopSession.interrupted && headerWaitingForWiths)
        {
            // 在使用withs时必须同时要这个完成，才算完成：
            if (headerWithsPartComplete) _FinishChainEnd(fromStop);
        }
        else _FinishChainEnd(fromStop);
    }

    // 所谓ChainOnComplete，就是当整个链条完成后怎么办：
    // 注意这里我们是没有把playScope重置的，还是Chain的：
    // 最终执行的逻辑：
    void _FinishChainEnd(bool fromStop)
    {
        // 这里调用，即对于一个成员是Chain的ani来说，判断它
        // 完成是在ChainOnEnd这里，另外，对于每个成员所说的
        // 完成实际是指OnEnd，而不仅仅是OnComplete：
        groupCore?.OnMemberEnd(this);

        headerInvokedChainOnEndImpl = true;
        // 同时需要调用session header的方法，因为如果当前元素是chain
        // 那么存在header，那么也需要调用这个：
        // ----------------------------------------
        // 这里的这个方法不管是在被每个元素正常on complete on end时调用
        // 还是被stop chain时调用，都应该正常调用，因为被stop chain调用就是
        // 正常的一种结束：
        InvokeOnEnd_SessionHeaders_asWithElm(fromStop);

        // 注意这里只需要设置header的on end即可，因为session是共享的：
        headerChainSession.CallOnChainEnd();

        // 上面的要先调用，因为如果清理了header，那么上面的session
        // 访问Header就为null了：
        ChainClearAndInvokes(fromStop);
    }

    // 那么我们首先需要遍历整个链条，把一些状态清掉：
    void ChainClearAndInvokes(bool stop)
    {
        // 当前会话是否正在完成chain中？
        var completing = headerCompletingChain;

        // 然后置为false，只需要设置一个，需要提前设置，因为下面会清空
        // session header：
        headerCompletingChain = false;

        // 注意这里是sessionHeader，而不是当前的元素：
        foreach (var node in sessionHeader.ChainNodes(true))
        {

            // 先调用，防止数据清空，注意这里需要对每个元素都调用，因为都算是
            // 完成：
            if (stop) node.InvokeOnChainStop();
            else node.InvokeOnChainComplete();

            // 一定要调用的：
            node.InvokeOnChainEnd();

            // 清空header：
            node.sessionHeader = null;

            RestoreCompletingChain(completing, node);
        }
    }

    // 恢复completing chain的功能，因为没有维护当前行进到哪个
    // 元素了，所以干脆只要到了末尾，全部把设置过的清空：
    static void RestoreCompletingChain(bool completing, AniCore node)
    {
        // 如果没有完成，可以不清：
        if (!completing) return;

        foreach (var stage in node)
        {
            // 重置为正常状态：
            stage.foreStartProgress = 0;
            stage.backStartProgress = 1;

            // 清空trigger，可以不清空也没问题，但清空下逻辑更正确：
            stage.AnyStartProgressTrigger = false;
        }
    }

    // 注意这里当中断后我们还是只需要遍历到inactive的，不会担心出现inactive
    // 元素之后有启动的，因为loop都是从前向后执行元素的，不会跳着执行，就算用户
    // 写了后面的，中间中断的部分也会补齐的，所以这点不用担心：
    bool AllNodesCompleted()
    {
        foreach (var node in sessionHeader.ChainNodes(true))
        {
            // 都完成那么就是
            if (node.coreState != CoreState.Complete)
                return false;
        }

#if UNITY_EDITOR
        // 同时我们假定当全部元素（直到未激活的元素）已经完全结束后，
        // 后续元素也没有正在运行的保证说没有跳过执行的cloop元素：
        foreach (var node in sessionHeader.ChainNodes())
            Assert.That(node.isStatic);
#endif

        return true;
    }

    void InvokeOnChainStop()
    {
        // 此时还不是null：
        Assert.That(sessionHeader != null);
        coldEvents?.onChainStop.Invoke(CurAni(), nameof(Ani.OnChainStop));
    }

    void InvokeOnChainComplete()
    {
        // 此时还不是null：
        Assert.That(sessionHeader != null);
        coldEvents?.onChainComplete.Invoke(CurAni(), nameof(Ani.OnChainComplete));
    }

    void InvokeOnChainEnd()
    {
        Assert.That(sessionHeader != null);
        coldEvents?.onChainEnd.Invoke(CurAni(), nameof(Ani.OnChainEnd));
    }

#if UNITY_EDITOR
    static void WarningNodeCanStop_Editor(AniCore node)
    {
        // 给一个友好的提示：
        if (node.canStop)
            Log.Warning($"当前 Ani \"{node.name}\" 正在运行中，为了正常运行 Chain，将首先停止这个 Ani");
    }
#endif
}