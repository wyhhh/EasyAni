using EasyAniLib;

partial class AniCore
{
    // 这是一个公有的session数据：
    internal struct ChainSession
    {
        internal ChainState state;
        // 当前chain header 启动后有多少个元素完成了？
        // 主要用来计算completeRatio：
        internal int completes;
        // 当前会话所有链元素的withs个数是？
        internal int totalWithsCnt;

        // 有多少个withs元素已经完成了？注意这里记录的是所有链元素的
        // withs元素的完成情况，而不是某一个Ani的withs：
        internal int totalWithsCompletes;

       
        // 用于withs complete功能，通过withs是否当前的整个链已经完成：
        internal bool chainPartComplete;

        // 当前会话是否已经调用了这个方法？
        internal bool invokedChainOnEndImpl;

        // 用于判断with那边是否已经完成：
        internal bool withsPartComplete
        {
            get
            {
                // 一定是小于等于cnt的：
                Assert.That(totalWithsCompletes <= totalWithsCnt);
                return totalWithsCompletes == totalWithsCnt;
            }
        }

        // 这是在play时调用：
        internal void ResetOnPlay(bool waitForWiths)
        {
            // 那么进入play状态：
            state = ChainState.Playing;

            completes = 0;
            invokedChainOnEndImpl = false;

            // 以下字段只有在开启了这个功能才需要初始化：
            if (!waitForWiths) return;

            totalWithsCnt = 0;
            totalWithsCompletes = 0;

            chainPartComplete = false;
        }

        // 这是是Ani的OnEnd时调用：
        internal void CallOnChainEnd()
        {
            // 那么在这里把数量++：
            completes++;
            state = ChainState.Unstarted;
        }
    }

    // 主要为了实现Chain功能，但是也需要设置下正常播放的Scope
    // 所以直接叫PlaySession而不用加ChainPlay：
    internal struct CLinearSession
    {
        // 当前完成的数目是？
        internal int linearCompletes;

        // 当前会话的总数是？
        internal int linearNodeCnt;

        internal void ResetOnPlay(bool useCLoop)
        {
            // 这个要初始化是为了计算completeRatio的分母
            // 即当前从header算起有多少个元素：
            linearNodeCnt = 0;
            
            // 如果使用cloop，那么不用初始化：
            if (useCLoop) return;

            linearCompletes = 0;
        }

        // 是否完成，一定是小于等于cnt的：
        internal bool complete
        {
            get
            {
                Assert.That(linearCompletes <= linearNodeCnt);
                return linearCompletes == linearNodeCnt;
            }
        }
    }

    // Chain Loop专用的Session：
    internal struct CLoopSession
    {
        internal int curCLoopIdx; // 当前是第几个loop了？
        internal int curCLoopRound; // 进行到第几轮了？
        internal CLoop curCLoop; // 当前是哪个loop？

        // 当前完成了几个cloop了？
        internal int cLoopCompletes;

        // 当前循环是否已经中断了？就是当发现任意元素未激活时：
        internal bool interrupted;

        internal void ResetOnPlay(ref RefList<CLoop> cLoops, ref RefList<AniCore> nodeList)
        {
            curCLoopRound = 1;
            curCLoopIdx = 0;

            // 第一个loop一定是从第一个元素开始的：
            SetCurCLoop(cLoops[0], ref nodeList);
            cLoopCompletes = 0;

            interrupted = false;
        }

        void SetCurCLoop(CLoop cLoop, ref RefList<AniCore> nodeList)
        {
            // 每次重置下：
            cLoop.timer.Reset(nodeList[cLoop.begin]);
            curCLoop = cLoop;
        }

        // 是否是一轮中的最后一个阶段了？
        // 传入当前的元素：
        internal bool isLastNodeOfRound(AniCore cur) => cur.nodeIdx == curCLoop.end;

        // 是否已经超过了最大轮数？至于为什么>=，见LoopSession：
        internal bool overMaxRounds => curCLoopRound >= curCLoop.rounds;

        // 是否是最后一个Loop？
        internal bool isLastCLoop(int cLoopCnt)
        {
            // 当前一定是小于它的：
            Assert.That(curCLoopIdx < cLoopCnt);
            return curCLoopIdx == cLoopCnt - 1;
        }

        // 这里只是把当前loop下标更新，同时设置当前Loop和round = 1：
        // 置于更新resolvedNext，在外面再做：
        internal AniCore UpdateNextLoop(ref RefList<CLoop> cLoops, ref RefList<AniCore> nodeList)
        {
            SetCurCLoop(cLoops[++curCLoopIdx], ref nodeList); // 更新当前的loop数据
            curCLoopRound = 1; // 别忘了把loop round置为1

            // 同时返回begin的节点，即下一个需要启动的core：
            return nodeList[curCLoop.begin];
        }

        // 更新下一轮，只需要把round数++，同时返回begin即可：
        internal AniCore UpdateNextRound(ref RefList<AniCore> headerNodeList)
        {
            curCLoopRound++;
            return headerNodeList[curCLoop.begin];
        }
    }
}