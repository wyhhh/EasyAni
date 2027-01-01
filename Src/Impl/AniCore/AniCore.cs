using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EasyAniLib;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

#if UNITY_7000_0_OR_NEWER
[AutoStaticsCleanup]
#endif
sealed partial class AniCore : IEquatable<AniCore>
{
    // 等于是每次new AniCore时，同步先new一个cold：
    internal readonly Cold cold = new();

    WithData withData = new(0);
    WithSession withSession;
    /* --------------------Chain数据----------------- */
    // 对于一个链的Header是？每次创建时确定：
    internal AniCore header;
    // 以下带下划线开头的一般不直接访问，通过特定的引用访问数据：
    // 1. 公有数据，一般通过header访问：
    HeaderCommon _headerCommon = new(0);

    // 2. 节点数据，一般通过当前节点访问：
    // chain使用的节点结构体：
    Node nextNode;

    // 3. 会话数据，一般通过sessionHeader访问：
    // 在每次chainPlay会话时指定的header，然后可以通过这个header
    // 找到chainSession
    // 如果不为null，说明当前节点已经在play中了，因为在playChain最后
    // onEnd时一定会清空这个引用，所以这个引用可以来判断是否在playChain中：
    AniCore sessionHeader;
    // 这里虽然叫NodeData，但在运行会话时还是通过session header访问node data：
    // 所以还是加上下划线，表示可能需要通过header访问，而不是直接通过当前元素访问：
    internal NodeData _nodeData = new(0);
    // 每次play时的会话数据：
    // 这个数据起作用只是在当前元素为header时，如果
    // 在整个Play中是子元素，那么这个数据是无关的：
    // 这个session可以在出生时不调用：
    ChainSession _chainSession_;
    CLinearSession _cLinearSession_;
    CLoopSession _cLoopSession_;
    // 所谓resolvedNext，就是指每次在初始启动时设置的下一个节点，
    // 根据是否使用CLoop来获取：
    AniCore resolvedNext;

    // 所谓with session header，就是指当前元素作为with元素，运行时
    // 需要绑定的chain的session header是，那么在on end时需要执行判断
    // 是否整个链（包括withs）结束的逻辑： 
    readonly Queue<AniCore> sessionHeaders_asWithElm = new(3);
    /* --------------------Chain数据完----------------- */

    internal ColdEvents coldEvents; // 在添加时通过属性访问，在删除或调用时用字段访问
    internal Events events;

    internal StagesData stagesData = new(0);
    internal GoData goData;

    internal State state;
    internal Config config;
    internal LoopData loopData = new(0);

    // 公有的播放会话：
    internal PlaySession playSession;
    LinearSession linearSession;
    internal LoopSession loopSession; // 这个不需要ani的Reset，因为后面会reset

    internal Ctxs ctxs; // 上下文对象组
    internal PauseState pauseState;
    internal FixedState fixedState; // 专用于fixed的状态
    internal SkipFrame skipFrame; // Reset可以不set，因为在每次new stage时清除

    GroupData groupData; // group 信息
    internal GroupSession groupSession; // group play时的会话，主要是记录是否complete过

    SubState subState;

#if UNITY_EDITOR
    // 编译参数，仅仅在编译器中使用：
    internal bool lastActive_editor;
#endif

    // 恢复初始状态：
    internal AniCore Reset(GameObject go, string aniName, int layer, CondCb until,
        float duration, float timeout)
    {
        _headerCommon.Reset();
        _nodeData.Reset(); // 每次重置

        withData.Reset();

        cold.Reset();
        // reset时默认为用户创建或tween，cache只能在Cache扩展方法中设置
        config = new(0);

#if UNITY_EDITOR
        if (go is not null) lastActive_editor = go.activeInHierarchy;
#endif
        goData = new(go);
        // 可以不set，因为每次stage会在开始时set fromFixed，
        // 另一个参数会在使用前set，不使用不读，所以set不set无所谓
        // 但是从逻辑上讲正确的状态应该是这个，虽然不影响代码实现，
        // 但最好符合现实逻辑, 就是说实现逻辑一致更重要，而省这么
        // 一下可能会给将来造成bug：
        fixedState = new(0);
        pauseState = new(0);

        stagesData.Reset(this, aniName, layer, until, duration, timeout);

        loopData.Reset();

        state = new(0);
        subState = default;

        playSession.Init();
        linearSession.Init(ref stages);

        return this;
    }

    // 从对象池中获取一个AniCore并初始化：
    internal static AniCore Spawn(GameObject go, string aniName, int layer, CondCb until,
        float duration, float timeout) => Pools.corePool.Rent().Reset(go, aniName, layer, until, duration, timeout);

    // 把自身归还到Pool中：
    internal void ReturnToPool()
    {
        ReturnCommon(false);

        // 最后再把自己释放到池中：
        Pools.corePool.Return(this);
    }

    void TryReturnColdEvents()
    {
        // 只有在不为null时返回，并置为null
        if (!useColdEvents) return;

        Pools.coreEventsPool.Return(coldEvents);
        coldEvents = null;
    }

    // 获取ctx，如果没有则spawn一个：
    internal static Ctx GetOrSpawnCtx(ref Ctx ctx, Ani cur)
    {
        ctx ??= Ctx.Spawn(cur);
        return ctx;
    }

    // 从上下文list中获取一个ctx对象：
    internal Ctx SpawnCtx(Ani cur, out int index)
    {
        // 如果为空，那么先创建list：
        if (ctxs.list.isNull) ctxs.list = new(2);

        // 那么这个方法必定会添加元素：
        var ctx = Ctx.Spawn(cur);
   
        ctxs.list.Add(ctx);
        // 然后再设置下标：
        index = ctxs.list.Count - 1;

        return ctx;
    }

    // 通过下标获得已经存在的ctx：
    internal Ctx GetCtx(int index) => (uint)index >= (uint)ctxs.list.Count ? throw Log.NewIndexOutOfRangeException($"Ani \"{name}\" 在调用 {nameof(Ani.GetCtx)} 时下标越界")
        : ctxs.list[index];

    // 就是poolMgr和普通的ani都要做的事，虽然没有完全返还给对象池
    // 只是返还给poolMgr，但每次出来还是会重新注册的，并且像事件
    // 就必须先清空，不然会累积：
    void ReturnCommon(bool poolElm)
    {
        // 在这里调用，需要在remove from group前面调用
        // 不然就没有group了：
        groupCore?.OnMemberReturn(this);
        
        // 首先调用on return，防止数据删除：
        InvokeOnReturn();
        // 下面的不需要在PoolMgr的return中做，因为本质还会复用：
        // 从事件监听器中清除自身：
        RemoveFromListener();
        // 先从group中删除：
        TryRemoveGroup();

        header = null;

        // next在这里清，因为包含引用：
        nextNode = default;

        sessionHeader = null;
        // 虽然不写不影响正确性，但还是把引用清掉：
        resolvedNext = null;

        // 这里正常情况下会自动清空，但为了保险，还是加上：
        // 加上是对的，因为对于dispose的实现，是直接对每个
        // 元素进行dispose操作，不管它是什么状态了，直接套用原ani
        // 的实现，那么必然很多数据没有初始化，留到这里和reset on spawn做了：
        sessionHeaders_asWithElm.Clear();

        cold.ReturnReset(poolElm);

        TryReturnColdEvents();

        events = default;

        // 这里只有在需要清时才清：
        if (!poolElm) goData = default;
        
        ctxs.TryReturns();

        ReturnStages();
        version++;
    }

    // 我们从监听器删除当前core的注册：
    void RemoveFromListener()
    {
        // 这里需要用==，因为此时go可能已经销毁了，而这里属于Dispose也要用
        // 的部分，所以应该归这里管：
        if (go == null) return;

        var listener = Ani.GetListener(go);

        // 如果没有listener，那必定没有注册，不需要处理：
        if (listener == null) return;

        // 然后判断三个即可：
        if (destroyOp != DestroyOp.None) listener.UnregisterDestroy(this);
        if (enableOp != EnableOp.None) listener.UnregisterEnable(this);
        if (disableOp != DisableOp.None) listener.UnregisterDisable(this);
    }

    void ReturnStages()
    {
        foreach (var stage in this)
            stage.ReturnToPool();

        stages.Clear();
    }

    // 然后我们会根据对应的类型更新对应的下标：
    internal void SyncIdx(SyncType sync, int index)
    {
        switch (sync)
        {
            case SyncType.Schedule: scheduleIdx = index; break;
            case SyncType.Pause: pauseIdx = index; break;
            case SyncType.PoolMgrRent: rentIdx = index; break;
            case SyncType.Group: groupIdx = index; break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException(nameof(sync), sync, null);
#endif
        }
    }

    // clear：是否先清除原先的生命周期再设置为pool？
    internal void SetPoolMgr(PoolMgr poolMgr, bool clearSetLifetime)
    {
        cold.poolMgrData.poolMgr = poolMgr;

        // 最后设置lifetime为pool即可：
        if (clearSetLifetime) ClearAndSetLifetime(Lifetime.Pool);
        else SetLifetime(Lifetime.Pool);
    }

    internal Stage GetRootStage() => stages[0];

    internal void SetSpeed(float factor)
    {
        speed = factor;

        // 这里不需要判断当前阶段正在running，
        // 因为curStage本身就是维护着这个数据
        curStage.SyncAnimatorSpeedNonPaused();
    }

    void InvokeOnReturn()
    {
        events.onReturn.Invoke(CurAni(), nameof(Ani.OnReturn));
        // 这里无条件调用：
        InvokeOnFinal();
    }

    // 只有三个打点的机会
    // 一是转阶段如果是delay时(而delay只有在启动和转阶段时需要，
    // 因此写进set delay)， 二是Delaying完后；三是Resume时。
    // 我们知道每次on new stage时会设置为-1，
    // 那么都不会覆盖掉上面三种情况：
    internal void SetStartMoment(float delta = 0) => startMoment = curMoment + delta;

    // 目前只是简单的先这么实现：
    public override string ToString() => $"{name} [{aniType}]";

    internal void TryShowGo()
    {
        // 因为show和hide有副作用，所以如果已经show了，那么不开启
        if (go == null || go.activeSelf) return;

        // 当需要show时，只有设置了才行：
        if (!curStage.cold.config.hideOnStage) go.Show();
    }

    internal Ani RootAni() => Ani._Root(this);

    // 获得当前正在运行的Ani：
    internal Ani CurAni() => curStage._Ani();

    void HideGo()
    {
        if (go == null || !go.activeSelf) return;

        go.Hide();
    }

    // 从当前组中删除，直接转发到remove member：
    internal bool TryRemoveGroup() => groupCore?.RemoveRaw(this) ?? false;

    internal void OnAddGroup(GroupCore core)
    {
        // 首先添加设置core：
        groupCore = core;
    }

    // 在自己从组中移除时：
    internal void OnRemoveGroup()
    {
        // 清理即可：
        groupData.Reset();
    }

    public static implicit operator Ani(AniCore core) => Ani._Root(core);
    public static implicit operator AniCore(Ani ani) => ani.core;

    /* 正反迭代器： */
    public RefList<Stage>.RefListEnumerator GetEnumerator() => stages.GetEnumerator();

    RefList<Stage>.RefListReverseEnumerable Rev() => stages.Rev();

    // 在group play时做什么：
    internal void ResetOnGroupPlay()
    {
        // 覆盖掉：
        groupSession.Reset();
    }

    // 直接引用比较：
    public bool Equals(AniCore other) => ReferenceEquals(this, other);

    public override bool Equals(object obj) => ReferenceEquals(this, obj) || obj is AniCore other && Equals(other);

    // 这个也可以不实现，因为和默认的一样的，不过实现下更清楚：
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
}