using UnityEngine;
using UnityEngine.UI;
#if EASYANI_TMP
using TMPro;
#endif

namespace EasyAniLib
{
    // Ani的属性：
    partial struct Ani
    {
#region AniCore 状态区

        /// <summary>
        /// 当前正在运行的阶段对应的 Ani。如果当前 core 没有运行，那么可能
        /// 返回第一个阶段或最后终止的阶段对应的 Ani：
        /// </summary>
        public Ani cur => _Ani(curStageIdx);

        /// <summary>
        /// 获得当前 Ani 阶段中的第一个 Ani，即阶段下标为 0 的。
        /// </summary>
        public Ani root => _root;

        /// <summary>
        /// 返回当前 Ani 阶段中的最后一个 Ani。
        /// </summary>
        public Ani last => _last;

        /// <summary>
        /// 当前 Ani 的 <see cref="AniType"/> 是？
        /// </summary>
        public AniType type => core.aniType;

        /// <summary>
        /// 当前 Ani 是否是 Timer？
        /// </summary>
        public bool isTimer => core.isTimer;

        /// <summary>
        /// 当前 Ani 是否是 Container？
        /// </summary>
        public bool isContainer => core.isContainer;

        /// <summary>
        /// 当前 Ani 是否有 Group？
        /// </summary>
        public bool hasGroup => core.hasGroup;

        /// <summary>
        /// 是否为空 Ani。空 Ani 的定义是 aniCore 为 null。
        /// 使用 default、Ani() 或 Ani.empty 创建的都是空 Ani。
        /// 空 Ani 引发的空指针异常由用户保证。
        /// </summary>
        public bool isNull => core == null;

        /// <summary>
        /// isNull 的别名，即通过 default 关键字创建的 Ani：
        /// </summary>
        public bool isDefault => isNull;

        /// <summary>
        /// 所谓 isAlive 就是 isValid，即存活着，那么首先不能为 null，就是一定创建出来了同时
        /// 没有过期。那么不管是否启动，都是存活的。对于 OneShot 的 Ani，那么终止后就不存活了
        /// 因为过期了；对于 Owned 的终止后还是存活的，除非显式调用<see cref="Dispose"/>，不然
        /// 一直存活。
        /// </summary>
        public bool isAlive => isValid;

        /// <summary>
        /// 是否有效。某些时候需要同时判断 isNull 和 expired，等价于 <c>!isNull &amp;&amp; !expired</c>。
        /// </summary>
        public bool isValid => !isNull && !isExpired;

        /// <summary>
        /// 是否无效。等价于 Valid 取反：
        /// </summary>
        public bool isInvalid => !isValid;

        /// <summary>
        /// 是否已过期。以下所有操作都必须确保没有过期，否则获得的数据无效。
        /// 目前在结构体句柄模式下没法正确记录 disposed，
        /// 但可以保证过期是正确的，所以放弃掉这个信息。
        /// *对于OneShot生命周期的Ani，可以用这个属性判断是否已经结束，即Stop或
        /// Complete了就会自然的Release，那么便会过期。
        /// </summary>
        public bool isExpired => version != core.version;

        /// <summary>
        /// 是否不可编译。即已过期或未编译,而能编译就是说设置选项能否生效。
        /// </summary>
        public bool cantCompile => isExpired || !core.canCompile;

        /// <summary>
        /// 对于 Tween 类的 Ani 是否正在运行中？isAlive 的语义化表达：
        /// </summary>
        public bool isDoing => isAlive;

        /// <summary>
        /// 当前 Ani 是否处于“终结状态”：<c>expired || isEnded</c>。
        /// <para/>
        /// 覆盖所有终结路径：
        /// <list type="bullet">
        /// <item><b>正常完成</b>：<c>duration</c> 走完，触发 <c>OnComplete</c>。</item>
        /// <item><b>手动停止</b>：调用 <c>Stop</c>，触发 <c>OnStopped</c>（不触发 <c>OnComplete</c>）。</item>
        /// <item><b>批量停止</b>：<c>StopAll</c> / <c>CompleteAll</c> 等控制全体操作后进入终结。</item>
        /// <item><b>OneShot / Pool 的 OnEnd</b>：生命周期结束，自动归还对象池。</item>
        /// <item><b>手动 Dispose</b>：调用 <c>Dispose</c> 或 <c>DisposeAll</c>，句柄过期。</item>
        /// </list>
        /// <para/>
        /// 与 <see cref="isEnded"/> / <see cref="isExpired"/> 的区别：
        /// <c>isEnded</c> 只表示“播放结束”（完成或停止），<c>expired</c> 只表示“句柄过期”（Dispose 后），
        /// <c>isFinal</c> 是两者的并集，覆盖“完成、停止、销毁”所有终结路径。
        /// <para/>
        /// 用途：判断“这个 Ani 是否还能继续操作”。<c>isFinal</c> 为 <c>true</c> 时，
        /// 再调用 <c>Play</c> / <c>Pause</c> / <c>Stop</c> 等是未定义行为（或静默失败）。
        /// <para/>
        /// 与 <c>OnFinal</c> 事件的关系：<c>OnFinal</c> 在终结时触发一次，<c>isFinal</c> 是当前状态。
        /// 如果需要“终结时做某事”，用 <c>OnFinal</c>；如果需要“判断是否已终结”，用 <c>isFinal</c>。
        /// </summary>
        public bool isFinal => isExpired || isEnded;

        /// <summary>
        /// 当前 Ani 是否为 <c>null</c> 或已终结：<c>isNull || isFinal</c>。
        /// <para/>
        /// 覆盖两种情况：
        /// <list type="bullet">
        /// <item><b>Null Ani</b>：从未赋值（<c>default(Ani)</c>）。</item>
        /// <item><b>已终结</b>：<see cref="isFinal"/> 为 true（完成/停止/Dispose）。</item>
        /// </list>
        /// <para/>
        /// 用途：判断“是否需要重新创建”。<c>isNullOrFinal</c> 为 true 时，当前句柄不能继续用，
        /// 应重新创建（如 <c>Timer.Cache(...).Play()</c>）；为 false 时，可以安全操作。
        /// <para/>
        /// 与 <see cref="isNull"/> / <see cref="isFinal"/> 的关系：
        /// <c>isNullOrFinal</c> 就是两者的并集，不引入新语义，名字即公式。
        /// </summary>
        public bool nullOrFinal => isNull || isFinal;


        /// <summary>
        /// Null 或者在没有过期情况下的完成状态：
        /// </summary>
        public bool nullOrComplete => isNull || !isExpired && isComplete;

        /// <summary>
        /// Null 或者在没有过期情况下的 Ended 状态：
        /// </summary>
        public bool nullOrEnded => isNull || !isExpired && isEnded;

        /// <summary>
        /// 当前正在运行阶段的下标是？
        /// </summary>
        public int curStageIdx => core.curStageIdx;

        /// <summary>
        /// 对象池管理器。非 <see cref="Lifetime.Pool"/> 生命周期返回 null。
        /// </summary>
        public PoolMgr poolMgr => core.poolMgr;

        /// <summary>
        /// 所谓cached 生命周期，就是说这个构造函数每次返回的Ani是新创建
        /// 的还是缓存了的？主要用来判断是否检查编译：
        /// </summary>
        public bool isCached => core.isCached;

        /// <summary>
        /// 是否使用 Loop。
        /// </summary>
        public bool useLoop => core.useLoops;

        /// <summary>
        /// 是否使用线性调度。
        /// </summary>
        public bool useLinear => core.useLinear;

        /// <summary>
        /// Loop 的数量。
        /// </summary>
        public int loopCount => core.loopCnt;

        /// <summary>
        /// 阶段数量。
        /// </summary>
        public int stageCount => core.stageCount;

        /// <summary>
        /// 当前生命周期类型。
        /// </summary>
        public Lifetime lifetime => core.lifetime;

        /// <summary>
        /// 是否为 Owned 生命周期。
        /// </summary>
        public bool isOwned => lifetime == Lifetime.Owned;

        /// <summary>
        /// 是否为 OneShot 生命周期。
        /// </summary>
        public bool isOneShot => lifetime == Lifetime.OneShot;

        /// <summary>
        /// 是否为 Cache 生命周期。
        /// </summary>
        public bool isCache => lifetime == Lifetime.Cache;

        /// <summary>
        /// 是否为 Global 生命周期。
        /// </summary>
        public bool isGlobal => lifetime == Lifetime.Global;

        /// <summary>
        /// 是否为 Pool 生命周期。
        /// </summary>
        public bool isPool => lifetime == Lifetime.Pool;

        /// <summary>
        /// 是否为 Chain 生命周期。
        /// </summary>
        public bool isChain => lifetime == Lifetime.Chain;

        /// <summary>
        /// 整体 Core 的运行状态。
        /// </summary>
        public CoreState state => core.coreState;

        /// <summary>
        /// 是否处于运行状态。Started 状态指 First、Delaying、Playing 或 Paused 时，
        /// 其余状态属于静止状态。
        /// </summary>
        public bool isStarted => core.isStarted;

        /// <summary>
        /// 是否处于运行状态。Running 状态指 Delaying、Playing 或 Paused (非 First 状态转移来的)。
        /// </summary>
        public bool isRunning => core.isRunning;

        /// <summary>
        /// 活跃状态：<see cref="isDelaying"/> 或 <see cref="isPlaying"/>，即时间正在推进、未暂停。
        /// 不包含 <see cref="isPaused"/>。
        /// </summary>
        public bool isActive => isDelaying || isPlaying;

        /// <summary>
        /// 是否处于 Ready 状态。
        /// </summary>
        public bool isReady => state == CoreState.Ready;

        /// <summary>
        /// 是否处于 First 状态。
        /// </summary>
        public bool isFirst => state == CoreState.First;

        /// <summary>
        /// 是否处于 Delaying 状态。
        /// </summary>
        public bool isDelaying => state == CoreState.Delaying;

        /// <summary>
        /// 是否处于 Playing 状态。
        /// </summary>
        public bool isPlaying => state == CoreState.Playing;

        /// <summary>
        /// 是否处于 Paused 状态。
        /// </summary>
        public bool isPaused => state == CoreState.Paused;

        /// <summary>
        /// 是否处于 Stopped 状态。
        /// </summary>
        public bool isStopped => state == CoreState.Stopped;

        /// <summary>
        /// 是否处于 Complete 状态。
        /// </summary>
        public bool isComplete => state == CoreState.Complete;

        /// <summary>
        /// 是否处于结束状态？即完成或停止。
        /// </summary>
        public bool isEnded => isComplete || isStopped;

        /// <summary>
        /// 当前整体的进度。如果有无限循环或任意的 Until PlayType，返回 -1。
        /// </summary>
        public float totalProgress => core.GetTotProgress();

        /// <summary>
        /// 总的时长。同样会按上述条件返回 -1。
        /// </summary>
        public float totalDuration => core.GetTotDuration();

        /// <summary>
        /// 总阶段数。当使用 Loop 并包含无限循环时，返回 -1。
        /// </summary>
        public float totalStageCount => core.GetTotStageCnt();

        /// <summary>
        /// 当前 Delay 和 Duration 混合加权计算后的进度。
        /// </summary>
        public float curBlendedProgress => core.GetCurBlendedProgress();

        /// <summary>
        /// 当前 Ani 有多少个 With 元素。
        /// </summary>
        public int withsCount => core.withElmsCnt;

        /// <summary>
        /// 如果是 Global 类型，返回 Global 的名字。
        /// </summary>
        public string globalKey => core.cold.lifeTimeData.globalKey;

        /// <summary>
        /// 当前轮次。如果是 Linear，总是返回 1；Loop 则返回对应数量。
        /// 这里返回的都是当前正在被调度的 Loop 的属性。
        /// </summary>
        public int curRound => core.curRound;

        /// <summary>
        /// 当前是否为偶数轮。
        /// </summary>
        public bool evenRound => core.isEvenRound;

        /// <summary>
        /// 当前是否为奇数轮。
        /// </summary>
        public bool oddRound => core.isOddRound;

        /// <summary>
        /// 当前运行阶段的进度。等价于 <c>a.cur.progress</c>，这里访问更直接。
        /// </summary>
        public float curProgress => core.curStageProgress;

        /// <summary>
        /// 当前运行阶段的延迟进度。
        /// </summary>
        public float curDelayProgress => core.curDelayProgress;

        /// <summary>
        /// 是否有任意一个阶段需要执行 Until。
        /// </summary>
        public bool anyRunUntil => core.anyRunUntil;

#endregion

#region Stage 状态区

        /// <summary>
        /// 当前 Ani 是否是第一个阶段？
        /// </summary>
        public bool isRoot => index == 0;

        /// <summary>
        /// 当前绑定阶段的状态。
        /// </summary>
        public StageState stageState => _Stage().stageState;

        /// <summary>
        /// 当前阶段是否未开始播放？
        /// </summary>
        public bool isStageUnstarted => isStageReady || isStageStopped || isStageComplete;

        /// <summary>
        /// 当前阶段是否已经处于运行状态了？这里不叫 Started 是因为这个开始是由
        /// CoreState来完成的，即在当前在Running时一定是Started了的：
        /// </summary>
        public bool isStageRunning => isStageDelaying || isStagePlaying || isStagePaused;

        /// <summary>
        /// 是否处于 Ready 状态。
        /// </summary>
        public bool isStageReady => stageState == StageState.Ready;

        /// <summary>
        /// 是否处于 Delaying 状态。
        /// </summary>
        public bool isStageDelaying => stageState == StageState.Delaying;

        /// <summary>
        /// 是否处于 Playing 状态。
        /// </summary>
        public bool isStagePlaying => stageState == StageState.Playing;

        /// <summary>
        /// 是否处于 Paused 状态。
        /// </summary>
        public bool isStagePaused => stageState == StageState.Paused;

        /// <summary>
        /// 是否处于 Stopped 状态。
        /// </summary>
        public bool isStageStopped => stageState == StageState.Stopped;

        /// <summary>
        /// 是否处于 Complete 状态。
        /// </summary>
        public bool isStageComplete => stageState == StageState.Complete;

        /// <summary>
        /// 是否处于结束状态？即完成或停止。
        /// </summary>
        public bool isStageEnded => isStageComplete || isStageStopped;

        /// <summary>
        /// 获得当前阶段的 PlayType。
        /// </summary>
        public PlayType playType => _Stage().playType;

        /// <summary>
        /// 是否为 Duration 类型。
        /// </summary>
        public bool isDuration => playType == PlayType.Duration;

        /// <summary>
        /// 是否为 Until 类型。
        /// </summary>
        public bool isUntil => playType == PlayType.Until;

        /// <summary>
        /// 是否为 Default 类型。
        /// </summary>
        public bool isDefaultAni => playType == PlayType.DefaultAni;

        /// <summary>
        /// 是否为 AniName 类型。
        /// </summary>
        public bool isAniName => playType == PlayType.AnimName;

        /// <summary>
        /// 是否为 DefaultUntil 类型。
        /// </summary>
        public bool isDefaultUntil => playType == PlayType.DefaultUntil;

        /// <summary>
        /// 是否为 AniNameUntil 类型。
        /// </summary>
        public bool isAniNameUntil => playType == PlayType.AnimNameUntil;

        /// <summary>
        /// 是否属于需要执行 Until 的 PlayType。
        /// </summary>
        public bool runUntil => _Stage().runUntil;

        /// <summary>
        /// Clip 的持续时间。只有 Default 或 AniName 系列保存有。
        /// </summary>
        public float clipDuration => _Stage().clipDuration;

        /// <summary>
        /// 当前阶段的 Tween 数量。
        /// </summary>
        public int tweenCount => _Stage().tweensData.tweens.Count;

        /// <summary>
        /// 当前阶段经过的逻辑时间（秒）。按照速度为 1 计算，但不是真实时间。
        /// 本质和进度一样：(p * d + offsetSecs) / d = p + s/d。
        /// </summary>
        public float elapsed => _Stage().elapsed;

        /// <summary>
        /// 当前阶段的剩余时间是？
        /// </summary>
        public float remainTime => _Stage().remainTime;

        /// <summary>
        /// 当前阶段是否正在被调度。
        /// </summary>
        public bool isCurStage => index == core.curStageIdx;

#endregion

#region Go Data区

        /// <summary>
        /// 绑定的 GameObject。未传入时为null。
        /// </summary>
        public GameObject go => core.go;

        /// <summary>
        /// 绑定的 Transform。未传入gameObject时为null。
        /// </summary>
        public Transform ts => core.ts;

        /// <summary>
        /// 绑定的 Animator。未获取需要Animator的Stage <see cref="PlayType"/>时为null。
        /// </summary>
        public Animator animator => core.animator;

        /// <summary>
        /// 绑定的 Image。未获取Color Tween相关Target时为null。
        /// </summary>
        public Image image => core.compos.image;

        /// <summary>
        /// 绑定的 SpriteRenderer。未获取Color Tween相关Target时为null。
        /// </summary>
        public SpriteRenderer sr => core.compos.sr;

        /// <summary>
        /// 绑定的 Light。未获取Color Tween相关Target时为null。
        /// </summary>
        public Light light => core.compos.light;

        /// <summary>
        /// 绑定的 Camera。未获取Color Tween相关Target时为null。
        /// </summary>
        public Camera camera => core.compos.camera;

        /// <summary>
        /// 绑定的 Shadow。未获取Color Tween相关Target时为null。
        /// </summary>
        public Shadow shadow => core.compos.shadow;

        /// <summary>
        /// 绑定的 Graphic。未获取Color Tween相关Target时为null。
        /// </summary>
        public Graphic graphic => core.compos.graphic;

        /// <summary>
        /// 绑定的 TextMesh。未获取Color Tween相关Target时为null。
        /// </summary>
        public TextMesh textMesh => core.compos.textMesh;

        /// <summary>
        /// 绑定的 CanvasGroup。未获取Alpha Tween相关Target时为null。
        /// </summary>
        public CanvasGroup cg => core.compos.cg;

        /// <summary>
        /// 绑定的 Text。未获取Text Tween相关Target时为null。
        /// </summary>
        public Text text => core.compos.text;

#if EASYANI_TMP
        /// <summary>
        /// 绑定的 TMP_Text。未获取Text Tween相关Target时为null。
        /// </summary>
        public TMP_Text tmp => core.compos.tmp;
#endif

#endregion

#region Chain区

        /// <summary>
        /// 当前 Chain 元素的 Header 是？如果不是 Chain，那么返回
        /// 空的 Ani：
        /// </summary>
        public Ani header => core.header;

        /// <summary>
        /// 当前正在运行的 Chain 的进度是？如果不是 Chain 或没有运行
        /// 返回 0，如果有无限循环或任意的 Until PlayType，返回 -1：
        /// </summary>
        public float chainProgress => core.GetChainProgress();

        /// <summary>
        /// 当前 Chain 的节点计数完成比例（0~1）：
        /// 已完成节点数 / 总节点数。
        /// <para/>
        /// 语义和 <see cref="Group.completeRatio"/> 一致：都是“计数完成度”，不是时间进度。
        /// <see cref="Ani.totalProgress"/> 才是时间完成度。
        /// </summary>
        public float chainCompleteRatio => core.chainCompleteRatio;

        /// <summary>
        /// 当前 ChainLoop 的数量。如果没有设置，则为 0。
        /// </summary>
        public int chainLoopCount => core.curCLoopCnt;

        /// <summary>
        /// Session Header 的当前进行的 ChainLoop 到了第几轮？
        /// </summary>
        public int curChainLoopRound => core.headerCurCLoopRound;

        /// <summary>
        /// 当前元素是否正在链中运行？如果不是 Chain，那么返回false：
        /// </summary>
        public bool runningInChain => core.runningInChain;

        /// <summary>
        /// 当前 Ani 的 Chain 状态，如果不是 <see cref="Lifetime.Chain"/>
        /// 生命周期或没有启动，那么返回 <see cref="ChainState.Unstarted"/>；
        /// 否则返回 Header 的状态：
        /// </summary>
        public ChainState chainState => core.GetChainState();

        /// <summary>
        /// 当前 Chain 是否未启动？
        /// </summary>
        public bool isChainUnstarted => chainState == ChainState.Unstarted;

        /// <summary>
        /// 当前 Chain 是否正在运行？
        /// </summary>
        public bool isChainPlaying => chainState == ChainState.Playing;

        /// <summary>
        /// 当前 Chain 是否暂停了？
        /// </summary>
        public bool isChainPaused => chainState == ChainState.Paused;

#endregion
    }
}