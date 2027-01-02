using System;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    // Ani的结构体数据概览：
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    [Serializable]
    public readonly partial struct Ani : ICtrl<Ani>, IName, IDisposable, IEquatable<Ani>
    {
#region 结构体定义区：

        /// <summary>
        /// 指向内部核心实现的引用，所有实际动画逻辑都委托给它。
        /// </summary>
        internal readonly AniCore core;

        /// <summary>
        /// index 与 version 的位压缩封装。低 <see cref="IndexBits"/> 位存 index，高位存 version。
        /// </summary>
        readonly ulong packed;

        /// <summary>
        /// 当前 Ani 绑定的阶段下标。通过 <see cref="packed"/> 与 <see cref="IndexMask"/> 按位与得到。
        /// </summary>
        public int index => (int)(packed & IndexMask);

        /// <summary>
        /// 当前版本号，用来判定句柄是否过期失效。通过 <see cref="packed"/> 右移 <see cref="IndexBits"/> 位得到：
        /// </summary>
        ulong version => packed >> IndexBits;

        /// <summary>
        /// 返回一个Null的Ani，即<see cref="core"/>为null：
        /// </summary>
        public static Ani Null => default;

        /// <summary>
        /// 把当前 Ani 的 <see cref="AniCore"/> 以 <see cref="object"/> 形式暴露，
        /// 用于在参数 <c>arg</c> 需要 <see cref="object"/> 时<b>避免装箱 <see cref="Ani"/></b>（struct）。
        /// <para/>
        /// 典型用法：事件回调的 <c>arg</c> 是 <see cref="object"/>，直接传 <see cref="Ani"/> 会装箱；
        /// 改传 <c>coreObj</c>，回调里再用 <see cref="From(object, int)"/> 还原成 Root Ani，即可零装箱传参。
        /// </summary>
        public object coreObj => isExpired ? null : core;

        /// <summary>
        /// 从 <see cref="coreObj"/>（<see cref="object"/> 装箱的 <see cref="AniCore"/>）还原出指定下标的 Ani。
        /// <para/>
        /// *如果这个 core 已经过期了，那么得到的 Ani 是当前 core 或对象池中空闲中的对象，属于未定义行为。
        /// 用于在参数 <c>arg</c> 需要 <see cref="object"/> 时<b>避免装箱 <see cref="Ani"/></b>（struct）：
        /// 传 <see cref="coreObj"/>，回调里用本方法还原。
        /// <para/>
        /// <paramref name="index"/> 指定还原的<b>阶段下标</b>，默认 0（Root 阶段）。
        /// 若原 Ani 是某个具体阶段（如 <c>stage 2</c>），需传对应 <c>index</c> 才能还原到同一阶段；
        /// 仅做 Core 级操作（Play / speed / Dispose 等）时 index 无关紧要。
        /// <para/>
        /// 若 <paramref name="core"/> 不是 <see cref="AniCore"/>，返回 <see cref="Ani.Null"/>。
        /// </summary>
        /// 使用示例（事件中通过 arg 中转传参，避免 Ani 装箱）：
        /// <code>
        /// // 注册事件时传 coreObj 而非 Ani：
        /// someAni.OnStageComplete(static c =>
        /// {
        ///     // 从 arg 还原出 Ani（默认 Root 阶段），零装箱：
        ///     var ani = c.arg.ToAni(); // ToAni 是 From 的扩展方法
        ///     ani.Play();
        /// }, targetAni.coreObj);
        ///
        /// // 若需要还原到原 Ani 的具体阶段（如 stage 2）：
        /// bodyAni.OnPlaying(static c =>
        /// {
        ///     var body = c.arg.ToAni(2);   // 还原 stage 2
        ///     body.speed = 0.5f;
        /// }, bodyAni.coreObj);
        /// </code>
        /// <param name="core">装箱的 <see cref="AniCore"/>（通常来自 <see cref="coreObj"/>）。</param>
        /// <param name="index">阶段下标。默认 0（Root 阶段）。</param>
        /// <returns>指定下标的 Ani；若 <paramref name="core"/> 不是 <see cref="AniCore"/>，返回 <see cref="Ani.Null"/>。</returns>
        public static Ani From(object core, int index = 0) => core is AniCore aniCore ? new(index, aniCore) : default;

        /// <summary>
        /// 获得对应下标的Ani结构体： 如果为-1，那么表示最后一个：
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <returns>绑定对应阶段的Ani</returns>
        public Ani Get(StageRef stage = default) => GetSibling(stage, nameof(Get));

        /// <summary>
        /// 通过阶段引用获取对应阶段的 Ani。
        /// 支持 int 下标、string ID；-1 或 null 表示当前阶段。
        /// </summary>
        /// <param name="stage">阶段引用。</param>
        public Ani this[StageRef stage] => Get(stage);

        /// <summary>
        /// 获得遍历当前<see cref="core"/>全部阶段绑定的Ani的迭代器：
        /// </summary>
        public StagesEnumerator GetEnumerator() => new(core);

        /// <summary>
        /// 判断两个 <see cref="Ani"/> 是否指向同一个核心实现且版本一致。
        /// 与 <see cref="Equals(Ani)"/> 不同，这里不比较 <see cref="packed"/> 中的 index 部分。
        /// </summary>
        public bool CoreEquals(Ani b) => core.Equals(b.core) && version == b.version;

        /// <summary>
        /// 判断两个 <see cref="Ani"/> 是否完全相等。
        /// 由于同一核心对象的 version 总是自增的，如果 packed 完全相等，
        /// 则必然指向同一个 index 且 version 一致，因此实现是正确的。
        /// </summary>
        public static bool operator ==(Ani a, Ani b) => a.packed == b.packed && a.core.Equals(b.core);

        /// <summary>
        /// 判断两个 <see cref="Ani"/> 是否不相等。
        /// </summary>
        public static bool operator !=(Ani a, Ani b) => !(a == b);

        /// <summary>
        /// 判断当前 <see cref="Ani"/> 是否与另一个 <see cref="Ani"/> 相等。
        /// </summary>
        public bool Equals(Ani other) => this == other;

        /// <summary>
        /// 判断当前 <see cref="Ani"/> 是否与指定对象相等。
        /// </summary>
        public override bool Equals(object obj) => obj is Ani other && Equals(other);

        /// <summary>
        /// 返回当前 <see cref="Ani"/> 的哈希码，基于 <see cref="packed"/> 和 <see cref="core"/> 计算。
        /// </summary>
        public override int GetHashCode() => HashCode.Combine(packed, core);

        public override string ToString() => $"Ani[{index}-{name}]";

#endregion

#region Ani 创建区：

        /// <summary>
        /// 极小阶段时长，1 微秒。小于等于这个值的阶段在正常帧率下会一帧内完成。
        /// 用于“几乎立即完成”的场景，如 Callback 前的占位、极短过渡。因为 Duration
        /// 不能为 0，所以一帧完成的请使用这个代替：
        /// </summary>
        public const float MinTime = 1e-6f;

        /// <summary>
        /// 用于占位的空 Ani，不要对它进行额外的设置，因为是静态共享的，
        /// 在某些时候需要传参时可以用来占位：
        /// </summary>
        public static Ani placeholder = Empty();

        /// <summary>
        /// 占位使用的空 Ani，无执行时间，瞬间完成，会触发某些事件，
        /// 本质就是 Null 的 回调 Root 阶段的 Ani：
        /// </summary>
        public static Ani Empty()
        {
            var ani = RootCbStage(default);
#if UNITY_EDITOR
            ani.name = "*EmptyAni";
#endif
            return ani;
        }

        /// <summary>
        /// 创建一个纯回调的 Ani，相当于只执行这个回调：
        /// </summary>
        public Ani Callback<T>(AniAction<T> cb, T arg) => GetCallbackNode(Cb.From(cb, arg, null));

        /// <summary>
        /// Callback 的 object 参数版：
        /// </summary>
        public Ani Callback(AniAction cb, object arg = null) => GetCallbackNode(Cb.From(cb, arg, null));

#endregion

        /// <summary>
        /// OneShot 生命周期的空 Ani，用于比如在 Group 中添加
        /// 占位，并运行一次后自动退出组：
        /// </summary>
        /// <returns></returns>
        public static Ani EmptyOneShot() => Empty().OneShotRaw();

#region Stage

        /// <summary>
        /// 可使用Id().Duration()(仅AniName/Default/Duration可使用)
        /// 绑定的生命周期为 <see cref="Lifetime.Owned"/>。
        /// 创建绑定到 <paramref name="go"/> 的默认 Stage 动画。
        /// 使用第 0 层的当前动画状态，通常为第一个。
        /// 具体为哪个取决于第一次播放时正在播放的动画；
        /// 如果原本隐藏，则为第 0 层入口的第一个动画。
        /// 内部通过 <c>animator.GetCurrentAnimatorStateInfo(0)</c> 查找。
        /// </summary>
        public static Ani Stage(GameObject go) => RootStage(go);

        /// <summary>
        /// 创建绑定到 <paramref name="go"/> 且指定动画名的 Stage 动画。
        /// 可传完整路径名，如 <c>"Base Layer.Walk"</c> 或 <c>"Base Layer.SubMachine.Attack"</c>，
        /// 也可传简短状态名，如 <c>"Idle"</c>。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="aniName">动画状态名。</param>
        /// <param name="layer">动画层，默认为 0。</param>
        public static Ani Stage(GameObject go, string aniName, int layer = 0) => RootStage(go, aniName, layer);

        /// <summary>
        /// 创建在 <paramref name="until"/> 委托返回 <c>true</c> 时结束的 Stage 动画。
        /// </summary>
        /// <param name="until">结束条件委托。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 <paramref name="until"/> 的参数。</param>
        public static Ani Stage<T>(AniCond<T> until, T arg, GameObject go = null, float timeout = -1) => RootStage(go, until: CondCb.From(until, arg, nameof(Stage)), timeout: timeout);

        /// <summary>
        /// AniCond 阶段的 object 版本：
        /// </summary>
        public static Ani Stage(AniCond until, GameObject go = null, float timeout = -1, object arg = null) => RootStage(go, until: CondCb.From(until, arg, nameof(Stage)), timeout: timeout);

        /// <summary>
        /// 创建持续指定秒数的 Stage 动画。
        /// 注意此处的 <paramref name="go"/> 可以为 null，其余类型的 Stage 不行。
        /// </summary>
        /// <param name="duration">持续时间（秒）。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        public static Ani Stage(float duration, GameObject go = null) => RootStage(go, duration: duration);

        /// <summary>
        /// 绑定的生命周期为 <see cref="Lifetime.Owned"/>。
        /// 创建一个"跳过 play、立即完成"的回调阶段，作用等价于 Chain 中的 cb 节点，
        /// 只是挂在 Stage 体系上。
        /// 常用于多段动画编排中的事件节点，或"几乎立即完成"的时序分隔点。
        /// </summary>
        /// <param name="cb">阶段完成时执行的回调。</param>
        /// <param name="arg">传给 <paramref name="cb"/> 的参数。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        public static Ani Stage<T>(AniAction<T> cb, T arg, GameObject go = null) => RootCbStage(Cb.From(cb, arg, nameof(Stage)), go);

        /// <summary>
        /// Root 回调阶段的 object 版本：
        /// </summary>
        public static Ani Stage(AniAction cb, GameObject go = null, object arg = null) => RootCbStage(Cb.From(cb, arg, nameof(Stage)), go);

        /// <summary>
        /// 创建一个纯等待阶段：时长 seconds，不修改任何属性。
        /// 等价于 Stage(seconds, go)，即 Stage 的等待语义化
        /// 版本：
        /// </summary>
        public static Ani Wait(float seconds, GameObject go = null) => Stage(seconds, go);

#endregion

#region Cache

        /// <summary>
        /// 绑定的生命周期为 <see cref="Lifetime.Cache"/>。
        /// 返回该 <paramref name="go"/> 绑定的默认缓存动画。不同的 <paramref name="go"/> 视作不同的缓存。
        /// </summary>
        /// <param name="go">默认动画的go是？</param>
        public static Ani Cache(GameObject go) => CacheAndSet(out _, go, CacheType.Default);

        /// <summary>
        /// 默认动画 Cache 的 id 版：
        /// </summary>
        public static Ani Cache(string id, GameObject go) => CacheAndSet(out _, go, CacheType.Default, id: id);

        /// <summary>
        /// 返回绑定指定动画名的缓存动画。若 <paramref name="go"/> 相同但 <paramref name="aniName"/> 不同，视作不同的缓存。
        /// </summary>
        public static Ani Cache(GameObject go, string aniName, int layer = 0, string id = null) => CacheAndSet(out _, go, CacheType.AnimName, aniName, layer, id: id);

        /// <summary>
        /// 返回绑定 <paramref name="until"/> 条件的缓存动画。若 <paramref name="go"/> 相同但 <paramref name="until"/> 不同，视作不同的缓存。
        /// </summary>
        public static Ani Cache<T>(GameObject go, AniCond<T> until, T arg, float timeout = -1, string id = null) => CacheAndSet(out _, go, CacheType.Until, until: CondCb.From(until, arg, nameof(Cache)), timeout: timeout, id: id);

        /// <summary>
        /// Cache until 的 object 版：
        /// </summary>
        public static Ani Cache(GameObject go, AniCond until, float timeout = -1, object arg = null, string id = null) => CacheAndSet(out _, go, CacheType.Until, until: CondCb.From(until, arg, nameof(Cache)), timeout: timeout, id: id);

        /// <summary>
        /// 返回绑定持续时间的缓存动画。若 <paramref name="go"/> 相同但 <paramref name="duration"/> 不同，视作不同的缓存。
        /// </summary>
        public static Ani Cache(float duration, GameObject go = null, string id = null) => CacheAndSet(out _, go, CacheType.Duration, duration: duration, id: id);

        /// <summary>
        /// 根据对应的 <paramref name="go"/> 删除对应的缓存动画。
        /// </summary>
        public static bool RemoveCache(GameObject go, string id = null) => RemoveCacheAndDispose(go, CacheType.Default, id: id);

        /// <summary>
        /// 根据 <paramref name="go"/> 与动画名删除对应的缓存动画。
        /// </summary>
        public static bool RemoveCache(GameObject go, string aniName, int layer = 0, string id = null) => RemoveCacheAndDispose(go, CacheType.AnimName, aniName, layer, id: id);

        /// <summary>
        /// 根据 <paramref name="go"/> 与 <paramref name="until"/> 删除对应的缓存动画。
        /// </summary>
        public static bool RemoveCache(GameObject go, object until, string id = null) => RemoveCacheAndDispose(go, CacheType.Until, until: until, id: id);

        /// <summary>
        /// 根据 <paramref name="go"/> 与持续时间删除对应的缓存动画。
        /// </summary>
        public static bool RemoveCache(GameObject go, float duration, string id = null) => RemoveCacheAndDispose(go, CacheType.Duration, duration: duration, id: id);

        /// <summary>
        /// 清空所有缓存动画。
        /// </summary>
        public static void ClearCaches() => ClearCachesImpl();

#endregion

        // 如果是 Pool 生命周期，会自动开启 HideOnEnd 即当物体结束后自动关闭go：
#region Pool

        /// <summary>
        /// 绑定的生命周期为 <see cref="Lifetime.Pool"/>。
        /// 创建对象池动画并返回一个 <see cref="Ani"/>。
        /// 缓存 key 规则与 <see cref="Cache(GameObject)"/> 相同，但会先从对象池获取实例。
        /// </summary>
        /// <param name="prefab">用于实例化的预制体。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="id">当前的 id 是？用于进一步区分缓存。</param>
        /// <param name="cap">对象池容量，默认 64。</param>
        public static Ani Pool(GameObject prefab, Transform parent = null, string id = null, int cap = 64) => PoolAndSet(cap, prefab, CacheType.Default, parent: parent, id: id);

        /// <summary>
        /// 创建绑定指定动画名的对象池动画。
        /// </summary>
        /// <param name="prefab">用于实例化的预制体。</param>
        /// <param name="aniName">动画状态名。</param>
        /// <param name="layer">动画层，默认 0。</param>
        /// <param name="id">缓存id是？</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="cap">对象池容量，默认 64。</param>
        public static Ani Pool(GameObject prefab, string aniName, int layer = 0, Transform parent = null, string id = null, int cap = 64) => PoolAndSet(cap, prefab, CacheType.AnimName, aniName, layer, parent: parent, id: id);

        /// <summary>
        /// 创建绑定 <paramref name="until"/> 条件的对象池动画。
        /// </summary>
        /// <param name="prefab">用于实例化的预制体。</param>
        /// <param name="until">结束条件委托。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 <paramref name="until"/> 的参数。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="id">缓存id是？</param>
        /// <param name="cap">对象池容量，默认 64。</param>
        public static Ani Pool<T>(GameObject prefab, AniCond<T> until, T arg, float timeout = -1, Transform parent = null, string id = null, int cap = 64) => PoolAndSet(cap, prefab, CacheType.Until, until: CondCb.From(until, arg, nameof(Pool)), timeout: timeout, parent: parent, id: id);

        /// <summary>
        /// Pool until 的 object 版：
        /// </summary>
        public static Ani Pool(GameObject prefab, AniCond until, float timeout = -1, Transform parent = null, string id = null, int cap = 64, object arg = null) => PoolAndSet(cap, prefab, CacheType.Until, until: CondCb.From(until, arg, nameof(Pool)), timeout: timeout, parent: parent, id: id);

        /// <summary>
        /// 创建绑定持续时间的对象池动画。
        /// </summary>
        /// <param name="prefab">用于实例化的预制体。</param>
        /// <param name="duration">持续时间（秒）。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="id">缓存id是？</param>
        /// <param name="cap">对象池容量，默认 64。</param>
        public static Ani Pool(GameObject prefab, float duration, Transform parent = null, string id = null, int cap = 64) => PoolAndSet(cap, prefab, CacheType.Duration, duration: duration, parent: parent, id: id);

        /// <summary>
        /// 获得一个组件的快捷方法。
        /// <para/>
        /// 如果当前 Ani 已过期（<see cref="isExpired"/>）或宿主 <see cref="go"/> 为 null，
        /// 直接返回 <c>default</c>，不会调用 <see cref="GameObject.GetComponent{T}"/>。
        /// 否则返回 <c>go.GetComponent&lt;T&gt;()</c>。
        /// </summary>
        /// <typeparam name="T">要获取的组件类型（可为 Component 子类或接口）。</typeparam>
        /// <returns>找到的组件；Ani 过期、go 为 null 或组件不存在时返回 <c>default</c>。</returns>
        public T Get<T>() => isExpired || go is null ? default : go.GetComponent<T>();

        /// <summary>
        /// 根据 <paramref name="prefab"/> 删除对应的对象池动画。
        /// </summary>
        public static bool RemovePool(GameObject prefab, string id = null) => RemovePoolAndDispose(prefab, CacheType.Default, id: id);

        /// <summary>
        /// 根据 <paramref name="prefab"/> 与动画名删除对应的对象池动画。
        /// </summary>
        public static bool RemovePool(GameObject prefab, string aniName, int layer = 0, string id = null) => RemovePoolAndDispose(prefab, CacheType.AnimName, aniName, layer, id: id);

        /// <summary>
        /// 根据 <paramref name="prefab"/> 与 <paramref name="until"/> 删除对应的对象池动画。
        /// </summary>
        public static bool RemovePool(GameObject prefab, object until, string id = null) => RemovePoolAndDispose(prefab, CacheType.Until, until: until, id: id);

        /// <summary>
        /// 根据 <paramref name="prefab"/> 与持续时间删除对应的对象池动画。
        /// </summary>
        public static bool RemovePool(GameObject prefab, float duration, string id = null) => RemovePoolAndDispose(prefab, CacheType.Until, duration: duration, id: id);

        /// <summary>
        /// 清空所有对象池动画。
        /// </summary>
        public static void ClearPoolMgrs() => ClearPoolMgrsImpl();

#endregion

#region Global

        /// <summary>
        /// 设置指定 <paramref name="key"/> 的全局动画。
        /// 若存在旧值，则返回旧值，可通过<see cref="isNull"/>判断是否返回了旧值。
        /// </summary>
        /// <param name="key">全局动画的唯一标识。</param>
        /// <param name="ani">要设置的动画。</param>
        /// <param name="dispose">若为 <c>true</c>，存在旧值时直接 Dispose 旧值。默认 <c>true</c>。</param>
        public static Ani SetGlobal(string key, Ani ani, bool dispose = true) => SetGlobalImpl(key, ani, dispose);

        /// <summary>
        /// 绑定的生命周期为 <see cref="Lifetime.Global"/>。
        /// 创建或获取指定 <paramref name="key"/> 的全局动画。若不存在则创建，若已存在则返回旧值。
        /// </summary>
        /// <param name="key">全局动画的唯一标识。</param>
        public static Ani Global(string key) => GlobalImpl(key);

        /// <summary>
        /// 尝试获取指定 <paramref name="key"/> 的全局动画。若不存在，返回空 Ani，可通过<see cref="isNull"/>判断。
        /// </summary>
        /// <param name="key">全局动画的唯一标识。</param>
        public static Ani TryGlobal(string key) => TryGlobalImpl(key);

        /// <summary>
        /// 删除指定 <paramref name="name"/> 的全局动画。
        /// </summary>
        /// <param name="name">全局动画的唯一标识。</param>
        /// <param name="dispose">若为 <c>true</c>，删除时直接 Dispose。默认 <c>true</c>。</param>
        /// <returns>被删除的 Ani。若未删除成功，返回空 Ani。</returns>
        public static Ani RemoveGlobal(string name, bool dispose = true) => RemoveGlobalImpl(name, dispose);

        /// <summary>
        /// 清空所有全局动画。
        /// </summary>
        public static void ClearGlobals() => ClearGlobalImpl();

#endregion

#region OneShot

        /// <summary>
        /// 绑定的生命周期为 <see cref="Lifetime.OneShot"/>。
        /// 创建一次性播放的默认动画。播放完成后自动归还给对象池。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        public static Ani OneShot(GameObject go) => Stage(go).OneShotRaw();

        /// <summary>
        /// 创建一次性播放的指定名称动画。播放完成后自动归还给对象池。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="aniName">动画状态名。</param>
        /// <param name="layer">动画层，默认 0。</param>
        public static Ani OneShot(GameObject go, string aniName, int layer = 0) => Stage(go, aniName, layer).OneShotRaw();

        /// <summary>
        /// 创建一次性播放的 <paramref name="until"/> 条件动画。播放完成后自动归还给对象池。
        /// </summary>
        /// <param name="until">结束条件委托。</param>
        /// <param name="arg">传给 <paramref name="until"/> 的参数。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        public static Ani OneShot<T>(AniCond<T> until, T arg, GameObject go = null, float timeout = -1) => Stage(until, arg, go, timeout).OneShotRaw();

        /// <summary>
        /// OneShot until 的 object 版:
        /// </summary>
        public static Ani OneShot(AniCond until, GameObject go = null, float timeout = -1, object arg = null) => Stage(until, go, timeout, arg).OneShotRaw();

        /// <summary>
        /// 创建一次性播放的持续时间动画。播放完成后自动归还给对象池。
        /// </summary>
        /// <param name="duration">持续时间（秒）。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        public static Ani OneShot(float duration, GameObject go = null) => Stage(duration, go).OneShotRaw();

#endregion

        // 对于Owned、OneShot 和 Cache 生命周期公有的构造方式：

#region Create

        /// <summary>
        /// 按指定生命周期创建一个持续时间驱动的 Ani。
        /// <para/>
        /// 等价于按 <paramref name="kind"/> 转发到：
        /// <list type="bullet">
        /// <item><see cref="LifeKind.Owned"/> → <see cref="Stage(float,UnityEngine.GameObject)"/></item>
        /// <item><see cref="LifeKind.Cache"/> → <see cref="Cache(float, GameObject)"/></item>
        /// <item><see cref="LifeKind.OneShot"/> → <see cref="OneShot(float, GameObject)"/></item>
        /// </list>
        /// 其他 <see cref="LifeKind"/> 值（如未定义）按 <see cref="LifeKind.Owned"/> 处理。
        /// </summary>
        /// <param name="kind">生命周期类型，决定创建的 Ani 由谁管理、何时回收。</param>
        /// <param name="duration">持续时间（秒）。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        /// <returns>创建好的 Ani。</returns>
        public static Ani Create(LifeKind kind, float duration, GameObject go = null) => kind switch
        {
            LifeKind.Cache => Cache(duration, go),
            LifeKind.OneShot => OneShot(duration, go),
            _ => Stage(duration, go),
        };

#endregion
    }

    /// <summary>
    /// <see cref="Ani.Create"/> 支持的生命周期类型。
    /// 只包含可直接通过 duration / go / cfg 创建的三类：
    /// <see cref="Lifetime.Owned"/>、<see cref="Lifetime.Cache"/>、<see cref="Lifetime.OneShot"/>。
    /// </summary>
    public enum LifeKind
    {
        Owned,
        Cache,
        OneShot,
    }

    /// <summary>
    /// Stages迭代器实现：
    /// </summary>
    public struct StagesEnumerator
    {
        readonly AniCore core;
        int index;

        internal StagesEnumerator(AniCore core)
        {
            this.core = core;
            Current = default;
            index = 0;
        }

        public Ani Current { get; private set; }

        public bool MoveNext()
        {
            if (index >= core.stageCount) return false;

            Current = new(index++, core);
            return true;
        }
    }

    /// <summary>
    /// IName 接口，获得一个 name：
    /// </summary>
    public interface IName
    {
        string name { get; }
    }

    partial class EasyAni
    {
        
        /// <summary>
        /// OneShot.Play 的快捷方式：
        /// </summary>
        public static Ani Play(this GameObject go, string aniName, int layer = 0) => Ani.OneShot(go, aniName, layer).Play();
        
        /// <summary>
        /// 把 <see cref="object"/>（装箱的 <see cref="AniCore"/>，通常来自 <see cref="Ani.coreObj"/>）
        /// 还原成指定下标的 <see cref="Ani"/>。
        /// <para/>
        /// 等价于 <c>Ani.From(core, index)</c>，是扩展方法风格，方便链式调用：
        /// <code>
        /// targetAni.coreObj.ToAni().Play();
        /// </code>
        /// <para/>
        /// 若 <paramref name="core"/> 不是 <see cref="AniCore"/>，返回 <see cref="Ani.Null"/>。
        /// </summary>
        /// <param name="core">装箱的 <see cref="AniCore"/>。</param>
        /// <param name="index">阶段下标。默认 0（Root 阶段）。</param>
        /// <returns>指定下标的 Ani；若 <paramref name="core"/> 不是 <see cref="AniCore"/>，返回 <see cref="Ani.Null"/>。</returns>
        public static Ani ToAni(this object core, int index = 0) => Ani.From(core, index);

        /// <summary>
        /// 类似 ToAni，<see cref="Group.From"/> 的扩展方法：
        /// </summary>
        public static Group ToGroup(this object core) => Group.From(core);
    }
}