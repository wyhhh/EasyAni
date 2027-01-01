using EasyAniLib;
using UnityEngine;

partial class AniCore
{
#region Basic

    internal string name
    {
        get => cold.config.name ?? (go != null ? go.name :
            // 这里优化下，如果只有一个阶段同时只有一个Tween，那么名字为这个tween name：
            stageCount == 1 && stages[0].tweenCnt == 1 ? $"-*{stages[0].tweens[0].type} " : "<NullGo>");
        set => cold.config.name = value;
    }

    internal GameObject go => goData.go;
    internal Transform ts => goData.ts;
    internal ref Animator animator => ref goData.animator;
    internal ref TweenType lastTweenMethod => ref cold.builderCheck.tweenType;
    internal ref float speed => ref config.speed;

    /* AniType： */
    // 是否是timer，就是看类型：
    internal bool isTimer => aniType == AniType.Timer;
    internal bool isContainer => aniType == AniType.Container;

#endregion

#region Cold Events

    // 如果为空，那么我们就从池中借用，等到Release时再还回去：
    internal ColdEvents coldEvents_rent => coldEvents ??= Pools.coreEventsPool.Rent();
    // 是否使用cold events？
    internal bool useColdEvents => coldEvents != null;

#endregion

#region Stage & States

    // 当前是否达到当前阶段的最后一帧？
    internal bool isStageLast => curStage.progress == (curStage.backward ? 0f : 1f);

    /* 状态判断： */
    // 这里把ready排除，因为很多设置其实可以在Ready状态下调整的，因为Ready只是发送到了对应的
    // update list中，所以目前只有UpdateType这个不能再Ready时设置了，因为已经发送到对应的Update
    // 中了，至于其他的任何配置都是可以改的，比如Loop，因为Ready只是代表发送到调度列表中了，并没有
    // 初始化数据，这个初始化数据需要等到调度器正式工作后才开始：
    // 它们的差别就是Ready状态的有无：
    // 这里的两个Delaying或Playing一定是初始化了的
    // ---------------------------------------------
    // 这里还需要判定不是从ready中来，因为这就是即时暂停，那么数据没有初始化，所以不能算running。
    internal bool isRunning => coreState == CoreState.Delaying
                               || coreState == CoreState.Playing
                               || coreState == CoreState.Paused && !fromFirst;

    // 是否是在on end时需要return？注意pool也是：
    bool onEndReturn => lifetime is Lifetime.OneShot or Lifetime.Pool;
    // ready本来就是Started：
    // 编译后：(uint)(coreState - 1) <= 3u
    internal bool isStarted => coreState is CoreState.First or CoreState.Delaying
        or CoreState.Playing or CoreState.Paused;

    // is static就是指是否处于静止状态，比如init，stop 和complete：
    // 注意这里这样写效率更高，如果写死3个判断，
    // 会分为两个判断：coreState == CoreState.Init || (uint)(coreState - 5) <= 1u
    bool isStatic => !isStarted;

    // 这里stop和pause都是是否在running中：
    bool canStop => isStarted;
    bool canPause => isStarted;
    bool canResume => coreState == CoreState.Paused;

    internal CoreState coreState
    {
        get => state.coreState;
        private set
        {
            fromFirst = coreState == CoreState.First; // 每次记录一下：
            state.coreState = value;
        }
    }

    // 所谓from first，就是指上一个状态是否是从first状态来的，为什么要记录这个
    // 因为此时数据还未更新，某些依赖初始化数据的就会错乱，比如set progress，
    // 假如当前是paused，那么是从ready来的，就会出问题，所以需要记录一下：
    internal bool fromFirst;

    // 当前阶段的延迟进度是？
    internal ref float curDelayProgress => ref playSession.curDelayProgress;

    // 当前正在运行的进度：
    internal float curStageProgress => curStage.progress;

    // 某些时刻启动的时间点是？
    internal ref float startMoment => ref playSession.startMoment;
   
 

    // 当前Core是否已经初始化过了？目前主要用于判断InitState是否能设置成功：
    internal ref bool init => ref state.init;

#endregion

#region Time & Unscaled

    internal ref bool unscaled => ref config.unscaled;

    internal float curMoment => unscaled ? Time.unscaledTime : Time.time;
    // 所谓update dt，就是指只有update调用类型的，没有fixed的：
    internal float updateDeltaTime => unscaled ? Time.unscaledDeltaTime : Time.deltaTime;

    // 注意因为fixedDelta是可配置的，那么当Time.timeScale = 0时
    // Unity是让FixedUpdate不调用了，但按照Time.deltaTime的逻辑应该为0，
    // 所以这里我们手动置为0保持一致，至于Fixed不调用后，我们还是要手动模拟
    // fixedUpdate的调用，当然只调用了开启了unscaled的：
    internal float fixedDeltaTime => config.unscaled ? Time.fixedUnscaledDeltaTime :
        Time.timeScale == 0 ? 0 : Time.fixedDeltaTime; // 这里手动置0

#endregion

#region Stage / Loop / Linear

    internal ref RefList<Stage> stages => ref stagesData.stages;
    internal int stageCount => stages.Count;

    internal ref RefList<Loop> loops => ref loopData.loops;
    ref Loop curLoop => ref loopSession.curLoop;
    internal int loopCnt => loops.Count;
    internal int curRound => loopSession.curRound;

    internal bool isOddRound => (curRound & 1) == 1;
    internal bool isEvenRound => (curRound & 1) == 0;

    internal bool useLoops => loopData.useCLoops;
    internal bool useLinear => !useLoops;

    // 注意这个变量在linear时不需要改变控制流，因为线性的本来就是正常走的：
    internal ref bool completing => ref subState.completing;

    internal Stage curStage => linearSession.curStage;
    internal int curStageIdx => linearSession.curStageIdx;
    ref UpdateType curStageUpdate  => ref curStage.updateType;

    internal Lifetime lifetime => config.lifetime;
    internal ListType curScheduleList => (ListType)curStageUpdate;

    internal ref bool anyUseAnimator  => ref stagesData.anyUseAnimator;

    internal ref int untilCnt  =>ref  subState.untilCnt;
    // 是否有任意的Until类型？
    internal bool anyRunUntil
    {
        get
        {
            Assert.That(untilCnt >= 0); // 一定是大于等于0的
            return untilCnt > 0;
        }
    }

#endregion

#region Chain

    /* ------------------------Chain--------------------------- */
    // 所谓running in chain当前元素正在链中跑（play或者paused），
    // 但是从当前元素开始还是更前一点的位置就没有区分：
    // 如果需要进一步区分使用isChainHeader即可：
    internal bool runningInChain => sessionHeader != null;
    // 这里是判断当前元素是否是总的header：
    internal bool isHeader => header == this;
    internal bool isSessionHeader => sessionHeader.Equals(this);

    // 这里只需要判断是否running in chain，那么cnt一定不为0了：
    internal float chainCompleteRatio => runningInChain ?
        (float)headerChainSession.completes / headerCLinearSession.linearNodeCnt : 0; 

    // 当前元素的delay carrier是？
    Ani delayCarrier => _nodeData.delayCarrier;

    internal ref bool chainActive => ref _nodeData.chainActive;
    // 当前元素处在Chain中的几号元素：
    internal ref int nodeIdx => ref _nodeData.index;
    ref AniCore lastNode => ref cold.compileChain.last;

    // 当前状态是否可以stop？就是说是否真正生效：
    bool hasNext => nextNode.hasVal;
    StartType nextType => nextNode.type;
    // 是否跳过这个node？就是一个整体的flag：
    ref bool skipNext => ref nextNode.skipThis;
    // 真正的数据载体：
    ref AniCore nextNodeCore => ref nextNode.core;

    // 共享的状态是？注意是header的：
    ref ChainSession headerChainSession => ref sessionHeader._chainSession_;
    internal ref ChainState curChainState => ref _chainSession_.state;
    ref ChainState headerChainState => ref sessionHeader.curChainState;
    ref CLinearSession headerCLinearSession => ref sessionHeader._cLinearSession_;

    // 当前元素的node type是？
    internal ref AniType aniType => ref config.aniType;

    /* CLoop数据： */
    // 一样这里是header的session，就是共享的数据：
    ref CLoopSession headerCLoopSession => ref sessionHeader._cLoopSession_;
    // 当前的cloop是？
    ref CLoop headerCurCLoop => ref headerCLoopSession.curCLoop;

    // 因为这个数据是公有的，所以一定是通过header访问：
    ref RefList<AniCore> nodeList => ref header._headerCommon.nodeList;
    // 当前一共有多少个元素？
    internal int nodeCnt => nodeList.Count;
    // 都是通过session header访问每次：
    ref RefList<CLoop> curCLoops => ref _nodeData.cLoopData.cLoops;

    // 当前的CLoop的个数是：
    internal int curCLoopCnt => curCLoops.Count;

    // 当前Ani是否使用了loop？
    internal bool curUseCLoop => curCLoopCnt > 0;

    ref RefList<CLoop> headerCLoops => ref sessionHeader.curCLoops;
    int headerCLoopTotCnt => headerCLoops.Count;
    // 是否使用chain loop？
    // 注意这里我们要通过session header访问，因为取决于调用PlayChain的那个元素的数据
    // 是否启用了loop：
    bool headerUseCLoop => headerCLoopTotCnt > 0;

    // header的当前cloop轮数是？
    internal int headerCurCLoopRound => headerCLoopSession.curCLoopRound;

    // 当前这个元素是否是末尾元素，需要回到一轮的开头？
    // 属于一个特殊状态，只需要在每次ResolveNext时初始化即可：
    ref bool forceStartOnEnd => ref nextNode.forceStartOnEnd;
    // 所谓transition loop就是处于交界处，即转下一个loop时：
    ref bool transitionLoop => ref nextNode.transitionLoop;

    // 当前有多少个cloop计数了？
    ref int headerCLoopCompletes => ref headerCLoopSession.cLoopCompletes;
    // withs部分是否已经完成？
    bool headerWithsPartComplete => headerChainSession.withsPartComplete;

    // 当前cLoop是否已经达到了数量？
    // 可能是0，0，即虽然开启了wait，但是总withs数为0，那么一样是true：
    bool headerCLoopsComplete
    {
        get
        {
            // 当调用这个判断时，一定是处于useCLoop状态下：
            Assert.That(headerUseCLoop);
            Assert.That(headerCLoopCompletes <= headerCLoopTotCnt, $"{name} ");

            return headerCLoopCompletes == headerCLoopTotCnt;
        }
    }

    // 当前session header的这个属性是？
    bool headerWaitForWiths => sessionHeader._nodeData.waitForWiths;

    // 这是更进一步的判断，如果cnt都为0，哪怕开启了，也不算使用这个功能：
    bool headerWaitingForWiths => headerChainSession.totalWithsCnt > 0 && headerWaitForWiths;

    // 这里当前的会话的chain part是否已经完成：
    ref bool chainPartComplete => ref _chainSession_.chainPartComplete;
    // header的版本：
    ref bool headerChainPartComplete => ref sessionHeader.chainPartComplete;

    // 必须在playing或paused时才能pause chain：
    bool chainIsRunning => curChainState is ChainState.Playing or ChainState.Paused;
    // 只有当chain运行时才能暂停chain：
    bool canPauseChain => chainIsRunning;
    bool canResumeChain => curChainState is ChainState.Paused;
    // 同样的，只有当chain运行时才能停止chain：
    bool canStopChain => chainIsRunning;
    // 当前core是否调用了这个方法？
    ref bool curInvokedChainOnEndImpl => ref _chainSession_.invokedChainOnEndImpl;
    // header的版本：
    ref bool headerInvokedChainOnEndImpl => ref sessionHeader.curInvokedChainOnEndImpl;

    // 当前Core是否正在作为with元素运行在chain中？
    bool withElmRunningInChain => sessionHeaders_asWithElm.Count > 0;

    // 当前header是否正在执行completing chain功能？
    ref bool headerCompletingChain => ref sessionHeader._nodeData.completingChain;
    /* ------------------------Chain完----------------- */

    // 用于给Ani暴露，同时说明了如果这个元素不是Chain元素，或者当前是
    // Chain元素但是没有播放是什么状态：
    internal ChainState GetChainState()
    {
        //这里基本的逻辑就是说当不是Chain时，返回未开始，确实是这样；
        // 同时没有运行，那么必然就是未开始，否则就是正常的状态变量：
        if (lifetime != Lifetime.Chain) return ChainState.Unstarted;

        return runningInChain ? headerChainState :
            // 这里就是说如果没有在运行，那么必然是Unstarted，这就要求
            // 在停止时更新好状态：
            // 这里不能访问了，因为session header为null了：
            // Assert.That(headerChainState == ChainState.Unstarted);
            ChainState.Unstarted;
    }

#endregion

#region With

    /* PlayWith: */
    // 是否启动了play with？需要同时设置传入play with和激活这个功能：
    // 还有元素个数需要不为0：
    bool shouldPlayWiths => withElmsCnt > 0 && withActive;

    // 当前元素是否开启了with功能？
    internal ref bool withActive => ref withData.active;
    // 这里为什么叫startWiths而不是叫统一的includeWiths，因为启动有点特殊
    // 需要保存这个值，那么需要表明start的语义：
    ref bool startWiths => ref withData.startWiths;

    internal ref RefList<WithElm> withElms => ref withData.withElms;
    internal int withElmsCnt => withElms.Count;

    // 条目是否已经排序过？
    internal ref bool withElmsSorted => ref withData.sorted;
    // 下一个需要播放的下标是？
    ref int nextWithIdx => ref withSession.nextElmIdx;

    internal ref bool waitForWiths => ref _nodeData.waitForWiths;
    /* PlayWith完 */

#endregion

#region Group
    ref PlayFrom playFrom => ref playSession.playFrom;
    // 当前播放是否从group来？
    internal bool playFromGroup => playFrom == PlayFrom.Group;
    
    internal ref GroupCore groupCore => ref groupData.core;
    // 下标是？
    internal ref int groupIdx => ref groupData.index;
    internal bool hasGroup => groupCore != null;

#endregion

#region Lifetime
    bool isChain => lifetime == Lifetime.Chain;

    // 就是判断当前元素要么不是pool生命周期，要么是但同时处于rent状态：
    internal bool nonPoolLifetimeOrRented => lifetime != Lifetime.Pool || poolMgrRented;

    // 首先看大锁，没锁住才是其他的，主要给非Cached手动锁住服务的：
    // 所谓能编译，就是指首先不是cached的，其次如果是cached，必须没有启动：
    // 如果是cached同时已经启动了，只有第三个bool可以救了：
    internal bool canCompile => !compileLock && (!isCached || !started || recompilable);

    // 是否已经启动？
    bool started => cold.coldState.started;

    // 大锁：
    internal ref bool compileLock => ref cold.config.compileLock;
    // 当前是否可以重编译？
    internal ref bool recompilable => ref cold.config.recompilable;

    // 所谓is cached，就是说这个构造函数每次返回的Ani是新创建的还是缓存了的？
    internal bool isCached => lifetime is Lifetime.Cache or Lifetime.Global;

    internal ref ulong version => ref cold.version;

    /* PoolMgr： */
    internal PoolMgr poolMgr => cold.poolMgrData.poolMgr;
    // 当前元素是否被poolMgr借出去了？
    internal ref bool poolMgrRented => ref cold.poolMgrData.poolMgrRented;

    // 所谓rentIdx，就是指pool生命周期的在场上时的下标：
    internal ref int rentIdx => ref cold.poolMgrData.rentIdx;
    /* PoolMgr 完 */

    internal ref int scheduleIdx => ref playSession.scheduleIdx;
    internal ref int pauseIdx => ref pauseState.pauseIdx;

    internal ref CarrierCtx carrierCtx => ref cold.carrier;

#endregion

#region Cold

    internal ref CompoData compos => ref cold.compos;
    internal ref InitState initState => ref cold.initState;

    internal ref DestroyOp destroyOp => ref cold.config.destroyOp;
    internal ref EnableOp enableOp => ref cold.config.enableOp;
    internal ref DisableOp disableOp => ref cold.config.disableOp;

    internal ref MethodType lastMethodType => ref cold.builderCheck.methodType;

    internal ref bool destroyGoOnFinal => ref cold.config.destroyGoOnFinal;

#endregion
}