using System;
using System.Collections.Generic;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Chain 配置区：

#region Chain

        Ani ForEachNodeAndSet<T>(AniAction<T> cb, T arg)
        {
            if (cb == null || CheckNotChainLifetime(nameof(ForEachNode)))
                return this;

            // 这里不用检查active：
            foreach (var node in core.ChainNodes())
                cb(new(node, arg));
            return this;
        }

        Ani FlatChainAndSet<T>(AniAction<T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;
            
            core.FlatChainOrSelf(cb, arg, excludeContainer);
            return this;
        }

        Ani ForEachNodeAndSet(Action<Ani> cb)
        {
            if (cb == null || CheckNotChainLifetime(nameof(ForEachNode)))
                return this;

            foreach (var node in core.ChainNodes())
                cb(node);
            return this;
        }

        Ani ChainWaitAndSet(float wait, float relativeOrAfter, bool after)
        {
            if (wait <= 0) Log.NewArgumentOutOfRangeException(nameof(wait), $"Ani \"{name}\" 在调用 {nameof(Chain)} 插入 {nameof(wait)} 时参数超出范围，合法范围为 > 0");

            return ChainAndSet(GetWaitNode(wait), relativeOrAfter, after);
        }

        // 每个Chain返回的都是第一个Ani：
        Ani ChainAndSet(Ani next, float relativeOrDelay, bool delay)
        {
            // 这里只是检查是否过期，即可以为null：
            CheckExpiredAndAllowNull(next, nameof(Chain));
            // 这里其实可以不用这么严格，等到运行时再检查也不迟，因为这样可以让
            // 不使用相对进度的那些元素通过：
            // ThrowIfAnyRunUntil(next);
            // 这里的检查和next没关系，所以是null也没事：
            CheckSecs(relativeOrDelay, delay, nameof(Chain));

            // 现在没有raw模式了，所以需要统一看待：
            if (CheckRunningInChain(nameof(Chain)) ||
                !next.isNull && next.CheckRunningInChain(nameof(Chain)))
            {
                // 这里需要注意，因为这个方法是最底层其他方法本质都调用的，
                // 所以在没有成功时需要把非normal的node给释放掉，不然就内存泄露了：
                if (next.core.aniType != AniType.Normal)
                    core.Dispose(false); // 此时没有withs，所以可以不dispose withs

                return this;
            }

            // 直接让渡到chain的实现即可：
            core.Chain(next.core, relativeOrDelay, delay);
            return SetLastMethodNone();
        }

#endregion

#region ChainMany

        // 这里我们只需要检查header是否为null，因为expire不管是raw还是非raw版本
        // 后续都会检查：
        internal Ani CheckNonNone() => isNull ? throw Log.NewArgumentNullException("header", $"在调用 {nameof(ChainMany)} 的静态方法时，header 为 null，请检查。") : this;

        // 注意如果只有一个元素，那么不会添加chain，那么原先的header是什么生命周期就是
        // 什么生命周期，这里并没有再隐式的添加一个empty node，因为感觉有点违背语义：
        Ani ChainManyRelativeOrDelay(float relativeOrDelay, ReadOnlySpan<Ani> anis, bool delay)
        {
            // 然后我们从第一个元素开始遍历：
            foreach (var ani in anis)
                ChainAndSet(delay ? (ani, relativeOrDelay.s()) : (ani, relativeOrDelay));

            return this;
        }

        Ani ChainManyRelativeOrDelay(float relativeOrDelay, List<Ani> anis, bool delay, int from, int to)
        {
            CheckListFromTo(anis.Count, from, ref to, nameof(ChainMany), name);

            for (var i = from; i <= to; i++)
                ChainAndSet(delay ? (anis[i], relativeOrDelay.s()) : (anis[i], relativeOrDelay));

            return this;
        }

        Ani ChainManyRelativeOrDelay<I>(float relativeOrDelay, I anis, bool delay) where I : IEnumerable<Ani>
        {
            foreach (var ani in anis)
                ChainAndSet(delay ? (ani, relativeOrDelay.s()) : (ani, relativeOrDelay));

            return this;
        }

        //  enumerable版本，alloc没办法避免：
        Ani ChainManyAndSet<I>(I nodes) where I : IEnumerable<Node>
        {
            foreach (var node in nodes) ChainAndSet(node);
            return this;
        }

        // 优化list 版本，减少一次alloc：
        Ani ChainManyAndSet(List<Node> nodes, int from, int to)
        {
            CheckListFromTo(nodes.Count, from, ref to, nameof(ChainMany), name);

            for (var i = from; i <= to; i++)
                ChainAndSet(nodes[i]);

            return this;
        }

        Ani ChainManyAndSet(ReadOnlySpan<Node> nodes)
        {
            foreach (var node in nodes) ChainAndSet(node);
            return this;
        }

        // 对ChainAndSet加一个Node的重载，方便调用：
        Ani ChainAndSet(Node node) => ChainAndSet(node.val, node.relativeOrDelay, node.delay);

#endregion

#region ChainActive

        Ani ChainActiveImpl(bool active)
        {
            if (CheckRunningInChain(nameof(ChainActive))) return this;

            // 直接设置即可：
            core.chainActive = active;
            return this;
        }

#endregion

#region GetChainLast

        Ani GetChainLastImpl(bool untilInactive)
        {
            // 首先不管怎么样都要检查expired，然后就是是否为Chain生命周期：
            return CheckNotChainLifetime(nameof(GetChainLast)) ? this :
                core.GetChainLast(untilInactive);
        }

#endregion

#region Wait
        Ani WaitChainRatioOrProgress<T>(float target, AniAction<T> cb, T arg, bool useProgress)
        {
            
            var ctx = Ctx.Spawn(default).F1(target).O1(cb).O2(arg).A1(this).B1(useProgress);

            return Tick(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    if (ctx.a1.isExpired)
                    {
                        c.ani.Kill();
                        return ;
                    } 
                    // 如果没有运行，那么先return，因为下面的chain progress可能是脏值：
                    if (!ctx.a1.runningInChain) return ;

                    var (target, cb, arg, chain, useProgress) = (ctx.f1, (AniAction<T>)ctx.o1, (T)ctx.o2, ctx.a1, ctx.b1);

                    if ((useProgress ? chain.chainProgress : chain.chainCompleteRatio) >= target)
                    {
                        cb(new(chain, arg));

                        c.ani.Kill();
                    }
                }, float.MaxValue, ctx)
                .SetReturnCtx(ctx);
        }

        Ani WaitChainRatioOrProgress(float target, AniAction cb, object  arg, bool useProgress)
        {
            var ctx = Ctx.Spawn(default).F1(target).O1(cb).O2(arg).A1(this).B1(useProgress);

            return Tick(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    
                    // 如果此时携带的ani已经过期了，那么kill这个tick：
                    if (ctx.a1.isExpired)
                    {
                        c.ani.Kill();
                        return ;
                    }
                    
                    if (!ctx.a1.runningInChain) return ;

                    var (target, cb, arg, chain, useProgress) = (ctx.f1, (AniAction)ctx.o1, ctx.o2, ctx.a1, ctx.b1);

                    if ((useProgress ? chain.chainProgress : chain.chainCompleteRatio) >= target)
                    {
                        cb(new(chain, arg));

                        c.ani.Kill();
                    }
                }, float.MaxValue, ctx)
                .SetReturnCtx(ctx);
        }

#endregion

#region WaitForWiths

        Ani WaitForWithsAndSet(bool wait)
        {
            if (CheckRunningInChain(nameof(WaitForWiths))) return this;

            // 直接设置即可：
            core.waitForWiths = wait;
            return SetLastMethodNone();
        }

#endregion

#region SplitChain

        bool SplitChainImpl(bool stopIfRunning)
        {
            if (CheckChainInvalid(nameof(SplitChain))) return false;

            // 如果当前元素已经是header了，那么直接返回即可：
            if (core.isHeader)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(SplitChain)} 时已经是 Header，无需执行 Split 操作。");
                return false;
            }

            return core.SplitChain(stopIfRunning);
        }

#endregion

#region DetachNode

        bool DetachNodeImpl(out Ani front, out Ani back, bool stopIfRunning)
        {
            front = default;
            back = default;

            return !CheckChainInvalid(nameof(DetachNode)) &&
                   core.DetachNode(out front, out back, stopIfRunning);
        }

#endregion

#region MergeChain

        bool MergeChainImpl(Ani chain, float relativeOrDelay, bool delay, bool stopIfRunning)
        {
            // 对于merge操作，需要同时检查两个：
            // 并且需要检查是header，需要全部判定是否在运行中，虽然header
            // 不是必要的，但是最好规范：
            if (CheckChainInvalidAndHeader(nameof(MergeChain))
                // 先检查必要的是否过期 chain header等等，此时再检查如果二者相等
                // 就可以避免掉下面的检查：
                || CheckAniCoreEqual(chain, nameof(MergeChain))
                || CheckAniInvalid(chain, nameof(MergeChain))
                || chain.CheckChainInvalidAndHeader(nameof(MergeChain)))
                return false;

            return core.MergeChain(chain, relativeOrDelay, delay, stopIfRunning);
        }

#endregion

#endregion

#region Chain 控制区：

#region PlayChain

        Ani PlayChainImpl(Restart restart, Restart subRestart, bool includeWiths)
        {
            if (CheckChainInvalid(nameof(PlayChain))) return this;

            var (activeReplay, pausedReplay) = GetStartBools(restart);
            var (subactiveReplay, sbuPausedReplay) = GetStartBools(subRestart);

            core.PlayChain(activeReplay, pausedReplay, subactiveReplay, sbuPausedReplay, includeWiths);
            return this;
        }

#endregion

#region PauseChain

        Ani TogglePauseChainImpl(bool includeWiths)
        {
            if (CheckChainInvalidAndSessionHeader(nameof(TogglePauseChain))) return this;

            switch (core.curChainState)
            {
                case ChainState.Playing: core.PauseChain(-1, default, false, includeWiths); break;
                case ChainState.Paused: core.ResumeChain(includeWiths); break;
                default:
                    Log.Warning($"Ani \"{name}\" 在 {nameof(AniCore)} 的当前状态 {core.curChainState} 下调用 {nameof(TogglePauseChain)} 无效，已忽略");
                    break;
            }

            return this;
        }

        Ani PauseChainImpl(float duration, CondCb until, bool repause, bool includeWiths)
        {
            if (CheckChainInvalidAndSessionHeader(nameof(PauseChain))
                || CheckPauseArgs(duration, until, nameof(PauseChain)))
                return this;

            // 像chain某些API需要多一个检查就是当前元素是否是session header，因为只有session header
            // 才有资格去控制，否则不够明确：
            core.PauseChain(duration, until, repause, includeWiths);
            return this;
        }

#endregion

#region ResumeChain

        Ani ResumeChainImpl(bool includeWiths)
        {
            if (CheckChainInvalidAndSessionHeader(nameof(PauseChain))) return this;

            core.ResumeChain(includeWiths);
            return this;
        }

#endregion

#region StopChain

        Ani StopChainImpl(bool includeWiths)
        {
            if (CheckChainInvalidAndSessionHeader(nameof(StopChain))) return this;

            core.StopChain(includeWiths);
            return this;
        }

#endregion

#region RewindChain

        Ani RewindChainImpl(bool pause, bool includeWiths)
        {
            if (CheckChainInvalid(nameof(RewindChain))) return this;

            core.RewindChain(pause, includeWiths);
            return this;
        }

#endregion

#region CompleteChain

        Ani CompleteChainImpl(bool hideGo, bool includeWiths)
        {
            if (CheckChainInvalid(nameof(CompleteChain))) return this;

            core.CompleteChain(hideGo, includeWiths);
            return this;
        }

#endregion

#region DisposeChain

        Ani DisposeChainImpl(bool includeWiths)
        {
            // 现在不需要激活也能DisposeChain了：
            if (CheckDisposeChain()) return this;

            core.DisposeChain(includeWiths);
            return this;
        }

#endregion

#endregion

#region Chain Loop区：

#region ChainLoop

        // 清空当前元素的cloop设置，注意cloop本质是绑定在任意
        // Chain元素中的，所以可以对于任何Chain元素使用：
        Ani ClearCLoopAndSet()
        {
            // 首先得是chain同时不能running in chain，不然乱套了：
            if (CheckNotChainLifetime(nameof(ClearCLoop)) || CheckRunningInChain(nameof(ClearCLoop)))
                return this;

            // 找到对应的cloop data即可：
            core.ClearCLoop();
            return SetLastMethodNone();
        }

        Ani ChainLoopAndSet(int begin, int end, int rounds)
        {
            // 检查是否是Chain生命周期的元素，只能对当前为Chain生命周期元素进行设置：
            if (CheckNotChainLifetime(nameof(ChainLoop))) return this;

            // 首先我们需要看是否正在运行
            // 这里就是说除开下面这种情况其他都可以
            // ------------------------------------------------------------
            // 然后我们再看当前的元素是否是会话header，如果是，那么我们
            // 再判断是否使用了cloop：
            // ------------------------------------------------------------
            // 当前当前没有使用cloop，那么不能添加，因为此时
            // 突然添加数据没有初始化，那么数据可能会错乱：
            if (core.runningInChain && core.isSessionHeader && !core.curUseCLoop)
            {
                Log.Warning($"Ani \"{name}\" 当前元素为session header并正在运行中，之前没有添加Chain Loop，此时不能再添加 {nameof(ChainLoop)} ");
                return this;
            }

            // 有chain lifetime那么一定有Header：
            Assert.That(core.header != null);

            AddCLoop(begin, end, rounds, nameof(ChainLoop));

            return SetLastMethodType(MethodType.ChainLoop);
        }

        // 抽象出来方便和cfg一起使用：
        internal void AddCLoop(int begin, int end, int rounds, string method)
        {
            // 这里from必须从当前下标开始：
            NormalizeAndCheckLoopArgs(ref begin, ref end, rounds, core.nodeIdx, core.nodeCnt, method);

            // 这里使用的是_chainLoopData，即添加到当前元素：
            // 但是内部访问时则是通过sessionHeader：
            core._nodeData.cLoopData.AddLoop(begin, end, rounds, core.nodeIdx);
        }

#endregion

#region BreakChain

        // 所谓methodChain，就是说这个方法只能跟在对应方法类型的后面，一般是没有 stageId
        // loopId 或 tweenId 的方法：
        Ani BreakCLoopAndSet(int loopIdx, bool @break, bool once)
        {
            // 这里都要检查：
            if (CheckNotChainLifetime(nameof(BreakCLoop))) return this;

            core.CheckOneOfTwoLoopsEmpty(chainLoopCount, nameof(BreakCLoop));

            loopIdx = loopIdx == -1 ? chainLoopCount - 1 : loopIdx;

            core.SetBreakCLoop(loopIdx, @break, once);
            // 不管是不是是raw，都要设置，因为没有在调用链中使用，也没关系：
            return SetLastMethodNone();
        }

#endregion

#endregion
    }
}