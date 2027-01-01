#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EasyAniLib
{
    // 这里不加readonly，因为在builder模式中C# JIT可能会
    // 因为readonly不可变特性拷贝每次返回，而非readonly则可能会
    // 优化成&mut self即原地修改：
    partial struct Ani
    {
#region 结构体定义区

        const int IndexBits = 15; // 最大32768个阶段

        const int IndexMask = (1 << IndexBits) - 1;

        // 最大的阶段数是？
        internal const int MaxStageCount = IndexMask + 1;

        internal Ani(int index, AniCore core)
        {
            // 把下标和version合并：
            packed = (core.version << IndexBits) | (uint)index;

            this.core = core;
        }

        internal Ani SetLastMethodNone()
        {
            core.lastMethodType = MethodType.None;
            return this;
        }

        internal Ani SetLastMethodType(MethodType method)
        {
            core.lastMethodType = method;
            return this;
        }

#endregion

        // 底层实现：

#region Dao

        /* 本体： */
        // 获得第一个：
        internal static Ani _Root(AniCore core) => new(0, core);
        Ani _root => new(0, core);
        Ani _last => new(stageCount - 1, core);

        // 获得兄弟节点：
        Ani _Ani(int index) => new(index, core);

        /* 阶段： */
        // 私有的获取当前的阶段：
        internal Stage _Stage() => _Stage(index);

        // 获得对应下标的阶段：
        Stage _Stage(int index) => core.stages[index];

#endregion

#region Ani 创建区：

#region TweenSet

        /// <summary>
        /// 绑定的生命周期为 <see cref="Lifetime.OneShot"/>。
        /// 创建 Tween 构造方式的动画。所谓 Tween 构造方式，
        /// 即 <see cref="OneShot(float, GameObject)"/> + HideGo 等设置的组合。
        /// </summary>
        /// <param name="duration">持续时间（秒）。</param>
        /// <param name="go">绑定的 GameObject，可为 null。</param>
        internal static Ani TweenSet(float duration, GameObject go = null) => OneShot(duration, go).TweenSetCfgImpl(true);

#endregion

#region Stage

        /*
         * 下面这些构造函数都不需要写ani.SetNoneFuncType();因为create中
         * reset已经包含了：
         * 因为这个方法是私有的，那么不会传入错误的其他参数，比如选择是AniName了
         * 那么duration必然是-1
         */
        // 这是创建root ani
        internal static Ani RootStage(GameObject go, string aniName = null, int layer = 0,
            CondCb until = default, float duration = -1, float timeout = -1)
        {
            // 必须要有go，不管是duration还是，因为后面要用tween：
            var core = AniCore.Spawn(go, aniName, layer, until, duration, timeout);
            // 此时必然是脏的：
            Assert.That(core.state.totalDurationDirty);

            // 这里也需要set：
            return core.SetLastMethodType(MethodType.Stage);
        }

#endregion

#region Cache

        // 是否是第一次创建？
        internal static Ani CacheAndSet(out bool first, GameObject go, CacheType type, string aniName = null, int layer = 0,
            CondCb until = default, float duration = -1, float timeout = -1, string id = null)
        {
            if (!TryGetCachedCore(go, type, aniName, layer, until.cond, duration, id, out var key, out var oldCore))
            {
                var core = GetCoreOfCache(go, type, aniName, layer, duration, until, timeout, id);

                cacheDict.Add(key, core);

                first = true;
                return core.SetLastMethodType(MethodType.Stage);
            }

            first = false;
            return oldCore.SetLastMethodType(MethodType.Stage);
        }

        // 这里的until用的object给key判断，因为可能是AniCond或AniCond<T>：
        static bool TryGetCachedCore(GameObject go, CacheType type, string aniName, int layer, object until,
            float duration, string id, out CacheKey key, out AniCore oldCore)
        {
            key = new CacheKey(go, type, aniName, layer, until, duration, id);

            if (cacheDict.TryGetValue(key, out var old))
            {
                // 别忘了这里，Cache也属于Stage：
                oldCore = old;
                return true;
            }

            oldCore = null;
            return false;
        }

        // 获得cache生命周期的core对象：
        static AniCore GetCoreOfCache(GameObject go, CacheType cacheType, string aniName, int layer, float duration, CondCb until, float timeout, string id)
        {
            var core = AniCore.Spawn(go, aniName, layer, until, duration, timeout);

            core.SetCacheData(cacheType, id);
            // 然后设置这个：
            core.SetLifetime(Lifetime.Cache);
            return core;
        }

        static bool RemoveCacheAndDispose(GameObject go, CacheType type, string aniName = null,
            int layer = 0, object until = null, float duration = -1, string id = null, bool dispose = true)
        {
            if (RemoveCacheImpl(out var core, go, type, aniName, layer, until, duration, id))
            {
                // 只有在需要的时候才dispose：
                if (dispose) RemoveCacheDispose(core);

                return true;
            }

            return false;
        }

        static void RemoveCacheDispose(AniCore core)
        {
            // 当删除cache后，哪怕用户再次使用同样的配置存cache
            // 也是新的core，所以原先的core应该要释放掉：
            core.SetLifetime(Lifetime.Owned); // 防止Dispose中二次删除

            // 因为这里生命周期是由Cache管理的，虽然用户可以通过ani.Dispose先Dispose掉，
            // 再调用这个方法，但是就不会进到这里了，因为已经被删了：
            core.Dispose(true);
        }

        // 这里只是remove掉，并不dispose：
        internal static bool RemoveCacheImpl(out AniCore core, GameObject go, CacheType type, string aniName = null,
            int layer = 0, object until = null, float duration = -1, string id = null)
        {
            var key = new CacheKey(go, type, aniName, layer, until, duration, id);
            return cacheDict.Remove(key, out core);
        }

        static void ClearCachesImpl()
        {
            using var _ = new NestingGuard(GuardType.ClearCaches, nameof(ClearCaches));

            foreach (var core in EasyAniLib.Cache.Get_ClearCaches_Cache())
                core.Dispose(true);

            // 这里不一定能立马清掉，因为可能在Busy，会晚一点清理：
            // Assert.That(cacheDict.Count == 0);
        }

        // 这里存core没问题的，因为只有Dispose会release，修改version
        // 同时dispose后会删除core，那么每次你创建复制一个version即可：
        internal static readonly Dictionary<CacheKey, AniCore> cacheDict = new(16);

#endregion

#region Pool

        static void ClearPoolMgrsImpl()
        {
            using var _ = new NestingGuard(GuardType.ClearPoolMgrs, nameof(ClearPoolMgrs));

            // 我们先获得cache，再遍历：
            foreach (var poolMgr in EasyAniLib.Cache.Get_ClearPoolMgrs_Cache())
                poolMgr.Dispose();

            // 可以不清空，因为会自动在Dispose中做：
            // PoolMgr.poolMgrDict.Clear();

            Assert.That(PoolMgr.poolMgrDict.Count == 0);
        }

        static Ani PoolAndSet(int cap, GameObject prefab, CacheType type, string aniName = null,
            int layer = 0, float duration = -1, CondCb until = default, float timeout = -1,
            string id = null, Transform parent = null)
        {
            if (prefab is null) Log.NewArgumentNullException(nameof(prefab), $"在调用 {nameof(Pool)} 时 prefab 不能为null");

            var key = new CacheKey(prefab, type, aniName, layer, until.cond, duration, id);

            // 如果没有，那先创建：
            if (!PoolMgr.poolMgrDict.TryGetValue(key, out var pool))
            {
                // 直接创建一个AniPool
                pool = new PoolMgr(cap, prefab, type, aniName, layer, duration, until, timeout, id, parent);

                PoolMgr.poolMgrDict.Add(key, pool);
            }

            
            // 注意这里没有走get，因为这种用法不需要编译，如果走编译
            // 那么用户需要额外注册，那么就失去了这种写法方便的优势了：
            var core = pool.Rent();
            // 自动开启hide：
            core.cold.config.hideOnEnd = true;
            
            return core.SetLastMethodType(MethodType.Stage);
        }

        // 这个的实现完全等价于PoolMgr的dispose，只是这个先找到，再dispose：
        static bool RemovePoolAndDispose(GameObject prefab, CacheType type, string aniName = null,
            int layer = 0, object until = null, float duration = -1, string id = null)
        {
            if (prefab is null) Log.NewArgumentNullException(nameof(prefab), $"在调用 {nameof(RemovePool)} 时 prefab 不能为 null");

            if (RemovePoolImpl(out var pool, prefab, type, aniName, layer, until, duration, id))
            {
                // 然后直接dispose掉即可，那么便会自动管理场上
                // 和空闲的core对象：
                pool.Dispose();
                return true;
            }

            return false;
        }

        internal static bool RemovePoolImpl(out PoolMgr pool, GameObject go, CacheType type, string aniName = null,
            int layer = 0, object until = null, float duration = -1, string id = null)
        {
            var key = new CacheKey(go, type, aniName, layer, until, duration, id);

            return PoolMgr.poolMgrDict.Remove(key, out pool);
        }

#endregion

#region Global

        static Ani SetGlobalImpl(string key, Ani ani, bool dispose)
        {
            if (ani.isInvalid)
                throw Log.NewInvalidOperationException($"在调用 {nameof(Ani)}.{nameof(SetGlobalAndCfg)} 时不能设置一个已经过期或为空的 Ani, id = {key}");

            // 如果有旧值同时需要dispose，那么直接dispose掉：
            if (globalDict.TryGetValue(key, out var oldAni))
            {
                // 如果有值，必须是global的：
                Assert.That(oldAni.isGlobal);

                // 如果完全相等，直接返回：
                if (oldAni == ani) return oldAni;

                // 这里注意，如果是相同，那么直接返回而不dispose，
                // 因为不符合逻辑，我想set的必定不是想disposed的：
                // 并且这里需要用AniCore Eq，说明它们从属一个AniCore
                if (ani.CoreEquals(oldAni))
                {
                    // 记得这里需要再次set，就是说这里不需要再次set global了：
                    globalDict[key] = ani;
                    return oldAni;
                }

                /* 到这里就是有元素，但是和传入的不相等： */
                // 这里内部会先删除原来，实际上可以不删，但是因为需要发cmd啥的
                // 要保存这个bool值选择删或不删，那么没必要，反而影响cmd的封装：
                if (dispose) oldAni.Dispose();
            }

            // 每次手动设置为global类型：
            SetGlobalAndCfg(key, ani);
            return oldAni;
        }

        static void ClearGlobalImpl()
        {
            using var _ = new NestingGuard(GuardType.ClearGlobals, nameof(ClearGlobals));

            // 因为dispose内部需要remove，所以直接到arr中做：
            foreach (var val in EasyAniLib.Cache.Get_ClearGlobals_Cache())
                val.Dispose(); // 内部修改 global 不影响遍历 

            // Assert.That(globalDict.Count == 0);
        }

        // 添加到global的dict并设置好数据：
        internal static void SetGlobalAndCfg(string key, Ani ani)
        {
            // 需要先clear，因为可能已经有了数据：
            // 并且也需要先判断是否是不能删除的生命周期：
            ani.core.ClearAndSetLifetime(Lifetime.Global);
            ani.core.cold.lifeTimeData.globalKey = key;

            globalDict[key] = ani;
        }

        static Ani RemoveGlobalImpl(string name, bool dispose)
        {
            if (globalDict.Remove(name, out var ani))
                // 这里可以调用dispose，必须保证在没有过期下：
                if (dispose && !ani.isExpired)
                {
                    // 手动置为manual类型，防止二次remove做多余的动作：
                    ani.core.SetLifetime(Lifetime.Owned);
                    ani.Dispose();
                }

            return ani;
        }

        static Ani GlobalImpl(string id)
        {
            return !globalDict.TryGetValue(id, out var old) ? throw Log.NewInvalidOperationException($"在调用 {nameof(Ani)}.{nameof(Global)} 时找不到 Global 的 key") :
                // 这里也要设置：
                old.SetLastMethodType(MethodType.Stage);
        }

        static Ani TryGlobalImpl(string id)
        {
            var ani = globalDict.GetValueOrDefault(id);

            if (!ani.isNull)
                ani.SetLastMethodType(MethodType.Stage);

            return ani;
        }

#if UNITY_EDITOR
        internal static int globalDictCount_editor => globalDict.Count;
        internal static int cacheDictCount_editor => cacheDict.Count;
#endif
        internal static readonly Dictionary<string, Ani> globalDict = new(8);

#endregion

#region CacheKey

        internal readonly struct CacheKey : IEquatable<CacheKey>
        {
            readonly int hash;
            readonly ulong goId;
            readonly CacheType cacheType;
            readonly string aniName; // 仅 AnimName 用
            readonly int layer; // 仅 AnimName 用
            readonly object until; // 仅 Until 用
            readonly float duration; // 仅 Duration 用
            readonly string id; // 用户自定义区分

            internal CacheKey(GameObject go, CacheType cacheType, string aniName,
                int layer, object until, float duration, string id)
            {
                goId = go == null ? 0 : go.GetID();

                this.cacheType = cacheType;
                this.aniName = aniName;
                this.layer = layer;
                this.until = until;
                this.duration = duration;

                this.id = id;

                hash = cacheType switch
                {
                    CacheType.AnimName => HashCode.Combine(goId, cacheType, aniName, layer, id),
                    CacheType.Until => HashCode.Combine(goId, cacheType, until, id),
                    CacheType.Duration => HashCode.Combine(goId, cacheType, duration, id),
                    _ => HashCode.Combine(goId, cacheType, id),
                };
            }

            public bool Equals(CacheKey other)
            {
                if (goId != other.goId || cacheType != other.cacheType || id != other.id)
                    return false;

                return cacheType switch
                {
                    CacheType.AnimName => aniName == other.aniName && layer == other.layer,
                    CacheType.Until => ReferenceEquals(until, other.until),
                    CacheType.Duration => duration == other.duration,
                    _ => true, // 此时上述条件都满足了
                };
            }

            public override int GetHashCode() => hash;

            public override string ToString() => cacheType switch
            {
                CacheType.AnimName => $"{goId}:AnimName:{aniName ?? "<null>"}:{layer}:{id ?? "<null>"}",
                CacheType.Until => $"{goId}:Until:{id ?? "<null>"}",
                CacheType.Duration => $"{goId}:Duration:{duration}:{id ?? "<null>"}",
                _ => $"{goId}:Default:{id ?? "<null>"}",
            };
        }

#endregion

#endregion

#region AniChecks

#region Basic

        internal bool CheckAniInvalid(Ani ani, string method)
        {
            if (ani.isInvalid)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {method} 时传入的 Ani 非法（为 Null 或已过期），已忽略");
                return true;
            }

            return false;
        }

        internal static void CheckListFromTo(int count, int from, ref int to, string method, string name)
        {
            to = to == -1 ? count - 1 : to;

            if (from < 0 || to < 0 || from > to)
            {
                var prefix = name == null ? "" : $"Ani \"{name}\" ";
                throw Log.NewArgumentOutOfRangeException("from / to", $"{prefix}在调用 {method} 时 {nameof(from)} / {nameof(to)} 不能为负数或 {nameof(from)} 大于 {nameof(to)}");
            }
        }

        void CheckArgNotNull(object arg, string method, string argName)
        {
            if (arg == null)
                throw Log.NewArgumentNullException(argName, $"Ani \"{name}\" 在调用 {method} 时，参数 {argName} 不能为null");
        }

        internal Ani LogCantCompile(string method)
        {
            // 这里现在就是等于log expired，即只打印过期的：
            if (isExpired) LogExpired(method);
            return this;
            // if (!EasyAni.hideCantCompile)
            // {
            //     if (isExpired) LogExpired(method);
            //     // 到这里一定只是启动了，所以给个Info即可：
            //     // 这个取消掉，因为这是Feature，不是Warning：
            //     else Log.Warning($"当前Ani \"{name}\" 已经启动同时是 {nameof(Lifetime.Cache)} 或 {nameof(Lifetime.Global)} 生命周期，不能再次编译 {method} ，请使用 {nameof(Recompile)} 方法代替。如果想关闭此提示请在游戏初始化时调用  {nameof(EasyAni)}.{nameof(EasyAni.HideCantCompile)}()");
            // }
            //
            // return this;
        }

        internal Ani LogExpired(string method)
        {
            if (!EasyAni.hideExpired) Log.Warning($"当前 Ani 已经过期，调用方法 {method} 无效，请检查。如果想关闭此提示请在游戏初始化时调用 {nameof(EasyAni)}.{nameof(EasyAni.hideExpired)}");
            return this;
        }

        internal void CheckGo(string tween)
        {
            if (core.go == null)
                throw NewGoNotFoundException(name, tween);
        }

        internal static MissingReferenceException NewGoNotFoundException(string goName, string tween) => Log.NewMissingReferenceException($"Ani \"{goName}\" 在添加 {tween} Tween 时，go 不能为 null");

        bool CheckExpired(string method, bool hideExpired = false)
        {
            if (isExpired)
            {
                // 只有在没有设置下，才log：
                if (!hideExpired) LogExpired(method);
                return true;
            }

            return false;
        }

        internal void CheckAniValid(string method)
        {
            if (isInvalid)
                throw Log.NewInvalidOperationException($"在调用 {method} 时传入的 Ani 非法（为 Null 或过期）");
        }

#endregion

#region Tween

#endregion

#region Ctrl

        void CheckPauseDuration(float duration, string method)
        {
            if (duration != -1 && duration < 0)
                throw Log.NewArgumentOutOfRangeException(nameof(duration), $"Ani \"{name}\" 在调用 {method} 时 duration 不能小于 0");
        }

        bool CheckPauseArgs(float duration, CondCb until, string method)
        {
            CheckPauseDuration(duration, method);
            // 优化下，如果duration和until都为空，那么直接返回：
            // 同时这里保证不会同时为空，注意这里的duration是为0
            // 即没有意义：
            return duration == 0 && until.isNull;
        }

        internal void CheckDelayValid(ref float delay, string method)
        {
            if (delay < 0)
            {
                delay = 0;
                Log.Warning($"Ani \"{name}\" 在设置 {method} 时，delay不能为负数，已重置为 0");
            }
        }

        bool CheckPoolLifetime(bool includeWiths)
        {
            if (lifetime == Lifetime.Pool)
            {
                Log.Warning($"当前正在对 {nameof(Lifetime.Pool)} 生命周期的元素进行 {nameof(Dispose)} ，我们将转移到 {nameof(Stop)} 的逻辑。如果需要清空专有对象池，请使用 {nameof(PoolMgr)} 的 {nameof(PoolMgr.Dispose)} ");

                Assert.That(!core.runningInChain);

                // 这里不用check，因为生命周期为Pool必然不会运行Chain：
                core.Stop(includeWiths);
                return true;
            }

            return false;
        }

        bool WarningNoSupportChainLifetime(string method, string alternative)
        {
            if (core.lifetime == Lifetime.Chain)
            {
                Log.Warning($"正在对单个 {nameof(Lifetime.Chain)} 生命周期元素 \"{name}\" 进行 {method} ，这是不支持的，请使用 {alternative} 代替，已忽略");
                return true;
            }

            return false;
        }

#endregion

#region Chain

        bool CheckNotChainLifetime(string method)
        {
            if (!isChain)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {method} 时不是 {nameof(Lifetime.Chain)} 生命周期（当前为 {core.lifetime}），已忽略");
                return true;
            }

            return false;
        }

        bool CheckRunningInChain(string method)
        {
            if (core.runningInChain)
            {
                // 如果已经在chain中运行，那么生命周期只能是Chain：
                Assert.That(lifetime == Lifetime.Chain);
                Log.Warning($"元素 \"{core.name}\" 正在 Chain 中运行，无法执行 {method}，已忽略。");
                return true;
            }

            return false;
        }

        // 专为Node 静态版本写的：
        internal static void CheckNodeWaitStatic(float wait)
        {
            if (wait <= 0)
                Log.NewArgumentOutOfRangeException(nameof(wait), $"在调用 {nameof(ChainMany)} 时插入 {nameof(wait)} 时必须大于 0");
        }

        void CheckExpiredAndAllowNull(Ani ani, string method)
        {
            // 这里允许null：
            if (ani is { isNull: false, isExpired: true })
                throw Log.NewArgumentNullException(nameof(ani), $"Ani \"{name}\" 在调用 {method} 系列方法时，传入的 Ani 已过期");
        }

        void CheckCtrlInvalid(Ctrl ctrl, string method)
        {
            if (!ctrl.isValid)
                throw Log.NewArgumentNullException(nameof(ctrl), $"Ani \"{name}\" 在调用 {method} 系列方法时，传入的 {nameof(Ctrl)} 非法（Ani 非法或 Group 为 null）");
        }

        internal void CheckSecs(float relativeOrDelay, bool delay, string method)
        {
            if (delay)
            {
                // 如果是secs那么需要保证不为负数，可以为0，因为使用的是
                // ani的delay实现：
                if (relativeOrDelay < 0)
                    throw Log.NewArgumentOutOfRangeException("after", $"Ani \"{core.name}\" 在调用 {method} 方法时，secs不能为负数");
            }
            else
            {
                if (relativeOrDelay != Point.Start && relativeOrDelay != Point.End && relativeOrDelay is < 0 or > 1)
                    throw Log.NewArgumentOutOfRangeException("relative", $"Ani \"{core.name}\" 在调用 {method} 方法时， relative= {relativeOrDelay}  超出范围，只能是[0~1]或特殊值，请检查");
            }
        }

        bool CheckNotSessionHeader(string method)
        {
            if (!core.isSessionHeader)
            {
                Log.Warning($"Ani \"{name}\" 不是 Session Header，调用 {method} 控制指令无效，已忽略。");
                return true;
            }

            return false;
        }

        bool CheckAniCoreEqual(AniCore another, string method)
        {
            if (core == another)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {method} 不能传入一个相等的 {nameof(AniCore)}，已忽略");
                return true;
            }

            return false;
        }

        bool CheckDisposeChain() =>
            // CheckExpired(nameof(DisposeChain))
            //                         || 
            CheckNotChainLifetime(nameof(DisposeChain))
            || CheckNotHeader(nameof(DisposeChain));

        bool CheckNotHeader(string method)
        {
            if (!core.isHeader)
            {
                Log.Warning($"Ani \"{name}\" 不是 Chain 的 Header，无法执行 {method} 操作，已忽略");
                return true;
            }

            return false;
        }

        // 这里同时检查session header用于非Play的控制调用：
        bool CheckChainInvalidAndSessionHeader(string method) => CheckChainInvalid(method) || CheckNotSessionHeader(method);
        bool CheckChainInvalidAndHeader(string method) => CheckChainInvalid(method) || CheckNotHeader(method);

        // 是否非Chain或者未激活chain？用于chain的控制api的guard：
        bool CheckChainInvalid(string method) => CheckNotChainLifetime(method) || core.ChainInactive(method);

#endregion

#endregion

#region Service

#region Ani

        // 获得兄弟节点：
        Ani GetSibling(StageRef stage, string method)
        {
            // 如果过期了，那么返回空：
            if (isExpired)
            {
                LogExpired(method);
                return default;
            }

            // 两手准备，一是获得下标，再通过底层方法sibling获得兄弟节点即可：
            return _Ani(ToStageIdx(stage, method));
        }

#endregion

#region Stage

        Stage ToStage(StageRef stage, string method) => _Stage(ToStageIdx(stage, method));

        // id 的重载：
        Stage ToStage(string stageIdx, string method) => _Stage(ToStageIdx(stageIdx, method));

        int NormalizeStageIdx(int stageIdx, string method) => stageIdx == -1 ? stageCount - 1 :
            (uint)stageIdx >= (uint)stageCount ? throw Log.NewArgumentOutOfRangeException(nameof(stageIdx), $"Ani \"{name}\" 在调用 {method} 时访问阶段下标越界：`{stageIdx}`, 阶段数: `{stageCount}`") : stageIdx;

        // 通过ref获得下标：
        int ToStageIdx(StageRef stage, string method)
        {
            return stage.type switch
            {
                // 这里不能用stage count - 1，因为这个值会变，可以它永远等于最后
                // 一个阶段；使用当前的 index 则代表当前 Ani 的阶段：
                StageRef.StageRefType.Bind => index,
                StageRef.StageRefType.ID => ToStageIdx(stage.id, method),
                StageRef.StageRefType.Index => NormalizeStageIdx(stage.idx, method),
                // 如果是 cur 返回当前阶段 index 即可：
                _ => curStageIdx,
            };
        }

        int ToStageIdx(string id, string method) => id == null ? stageCount - 1 : core.LookupStageIdx(id, method);

#endregion

#region Tween

        int NormalizeTweenIdx(Stage stage, int tweenIdx, string method)
        {
            // 当前阶段没有 Tween：
            ThrowIfTweenEmpty(stage, method);

            if (tweenIdx == -1) return stage.tweenCnt - 1;

            return (uint)tweenIdx >= (uint)stage.tweenCnt ? throw Log.NewIndexOutOfRangeException($"Ani \"{name}\" 在调用 {method} 时，Tween 下标越界：{tweenIdx}，当前 Tween Count：{stage.tweenCnt}") : tweenIdx;
        }

        void ThrowIfTweenEmpty(Stage stage, string method)
        {
            if (stage.tweenCnt == 0)
                throw Log.NewIndexOutOfRangeException($"Ani \"{name}\" 在调用 {method} 时，当前阶段 [{index}] 下没有任何 Tween，请检查");
        }

        // 通过tween ref得对应的tween下标，注意这里是当前绑定的stage：
        int ToTweenIdx_ofBindStage(TweenRef tween, string method) => ToTweenIdx(_Stage(), tween, method);

        // 通用版本：
        int ToTweenIdx(Stage stage, TweenRef tween, string method)
        {
            return tween.type switch
            {
                // Default时直接返回最后一个stage count：
                // 别忘了这里也需要检查：
                TweenRef.TweenRefType.Last => NormalizeTweenIdx(stage, -1, method),
                // string id:
                TweenRef.TweenRefType.ID => stage.LookupTweenIdx(tween.id, method),
                // 传入是直接下标，正规化即可：
                _ => NormalizeTweenIdx(stage, tween.idx, method),
            };
        }

        // to bind 的 stage tween idx：
        int ToTweenIdx_ofBindStage(string tweenId, string method) => ToTweenIdx(_Stage(), tweenId, method);

        // 通用的版本：
        static int ToTweenIdx(Stage stage, string tweenId, string method) => tweenId == null ? stage.tweenCnt - 1 : stage.LookupTweenIdx(tweenId, method);
        ref Tween_ StageLastTween() => ref _Stage().lastTween;

        // 获得当前绑定阶段的tween：
        ref Tween_ ToTween_ofBindStage(TweenRef tween, string method) => ref ToTween(default, tween, method);

        ref Tween_ ToTween(StageRef stageRef, TweenRef tween, string method)
        {
            var stage = ToStage(stageRef, method);

            var tweenIdx = ToTweenIdx(stage, tween, method);
            return ref stage.tweens[tweenIdx];
        }

#endregion

#region Loop

        int ToLoopIdx(string id, string method) => id == null ? loopCount - 1 : core.LookupLoopIdx(id, method);

#endregion

#region CLoop

        int ToCLoopIdx(string id, string method) => id == null ? chainLoopCount - 1 : core.LookupCLoopIdx(id, method);

#endregion

#endregion
    }

    partial class PoolMgr
    {
        RefList<AniCore> idleList;

        // 维护着场上借出去的 Ani 对象：
        internal IdxSyncList rentList;
        AniCore recent;

        // 当前pool下的元素挂在哪个parent中？
        readonly Transform parent;
        readonly GameObject prefab;
        readonly CacheType cacheType;
        readonly CondCb until;
        readonly string aniName;
        readonly int layer;
        readonly float duration;
        readonly float timeout;
        readonly string id;
        internal bool disposed;

        // 用来维护场上有多少个poolMgr，因为当需要DisposeAll时，如果
        // 这里的元素刚好没在场上，那么就不能访问到这个poolMgr，也就
        // 不能及时Dispose这个mgr，所以需要单独再维护一个列表：
        internal static readonly Dictionary<Ani.CacheKey, PoolMgr> poolMgrDict = new(8);
#if UNITY_EDITOR
        internal static int poolMgrDictCount_editor => poolMgrDict.Count;
#endif

        internal PoolMgr(int cap, GameObject prefab, CacheType cacheType, string aniName, int layer,
            float duration, CondCb until, float timeout, string id, Transform parent)
        {
            idleList = new(cap);
            rentList = new IdxSyncList(cap + 1); // 这里要多1，因为有recent

            this.parent = parent;

            this.prefab = prefab;
            this.cacheType = cacheType;

            this.until = until;
            this.aniName = aniName;
            this.layer = layer;
            this.duration = duration;
            this.timeout = timeout;
            this.id = id;
        }

        void DisposeImpl(bool includeWiths)
        {
            // 加个 Guard，Dispose 必然成功，也只需要一次，那么对于同一个
            // Mgr 最多也只会发 Cmd 一次：
            if (disposed) return;

            disposed = true;

            // 总数必然不等于 0，因为至少有一个元素才能有这个 Pool：
            Assert.That(total != 0);

            // fast path:如果为空，直接走归还全部空闲元素到core pool中：
            if (rentsCnt == 0)
            {
                ReturnIdlesAndClear();
                return;
            }

            // 最后我们再发 Cmd 即可：
            if (Scheduler.isBusy) Scheduler.SendDisposePoolMgrCmd(this, includeWiths);
            else Cmd_Dispose(includeWiths);
        }

        // 清理剩下的活动的和空闲的
        // 这里的cmd代码看似不需要单独在cmd中执行，但是问题是需要保证先cmd stop，再cmd
        // release idles，那么就是必要的了：
        internal void Cmd_Dispose(bool includeWiths)
        {
            // 那么此时场上的就是有元素的，我们先全部 Dispose 掉：
            // 这里要使用这个，因为会维护 enumerating 变量：
            // 这里也有边遍历边删除的问题，所以我们需要使用缓存list：
            foreach (var core in Cache.Get_PoolMgrDispose_Cache(rentList))
                // 我们直接 Stop 掉，然后就会自动归还到专有池：
                core.StopSelfAndWiths(includeWiths, true);

            ReturnIdlesAndClear();
        }

        internal AniCore Rent()
        {
            AniCore core;

            if (recent is not null)
            {
                core = recent;
                ResetCoreOnReuse(core);

                recent = null;
            }
            else if (idleList.Count == 0) core = CreateCore();
            else
            {
                var index = idleList.Count - 1;

                core = idleList[index];
                ResetCoreOnReuse(core);

                idleList.RemoveAt(index);
            }

            // Get 时同时添加到激活列表：
            rentList.Add(core, SyncType.PoolMgrRent);
            // 同时更新非idle状态：
            core.poolMgrRented = true;
            return core;
        }

        // 在重用时重新reset下core，只有go不需要重置，
        // 其他全部再重置下吧：
        void ResetCoreOnReuse(AniCore core)
        {
            core.Reset(core.go, aniName, layer, until, duration, timeout);
            // 别忘记设置这个：
            core.SetPoolMgr(this, false);
        }

        internal void Return(AniCore core)
        {
            if (recent is null) recent = core;
            else idleList.Add(core);

            // Release 了那么删除场上的元素：
            rentList.RemoveAt(core.rentIdx, SyncType.PoolMgrRent);
            // 返回了就是idle的：
            core.poolMgrRented = false;
        }

        AniCore CreateCore()
        {
            // 先实例化一个 GameObject 对象：
            var go = Object.Instantiate(prefab, parent);

            var core = AniCore.Spawn(go, aniName, layer, until, duration, timeout);
            core.SetPoolMgr(this, false);

            return core;
        }

        // 这里就是直接清除全部空闲的：
        // 这里可以不清引用，因为最终这个 Pool 的元素都会把这个 Mgr
        // 引用置 null，那么无人引用自然内部引用也会减少一次引用：
        void ReturnIdlesAndClear()
        {
            if (recent != null) DestroyAndReturn(recent);

            foreach (var core in idleList)
                DestroyAndReturn(core);

            // 不管是直接调用，还是走 Cmd，此时这个数量一定为 0：
            Assert.That(rentsCnt == 0);
            // 最后再 Clear 即可：
            idleList.Clear();
            // 然后再把这个pool从字典中删除：
            Ani.RemovePoolImpl(out _, prefab, cacheType, aniName, layer, until.cond, duration, id);
        }

        static void DestroyAndReturn(AniCore core)
        {
            Assert.That(core.go is not null);
            // 我们需要先 Destroy 申请的 GameObject：
            // 这个instantiate出来的go确实没用了，本身就是
            // 给对象池管理的：
            Object.Destroy(core.go);
            core.ReturnToPool();
        }
    }

    static class Unity7Support
    {
        // 对id的分发：
        internal static ulong GetID(this Object obj)
        {
#if UNITY_7000_0_OR_NEWER
            return EntityId.ToULong(obj.GetEntityId());
#else
            return (ulong)obj.GetInstanceID();
#endif
        }
    }

    // 对应的遍历类型是？
    enum GuardType
    {
        GroupForEachSafe,
        GroupForEachAllSafe,
        EasyAniForEachAll,
        ClearCaches,
        ClearGlobals,
        ClearPoolMgrs,
    }

    // 嵌套守卫，防止遍历时二次进入：
    readonly struct NestingGuard : IDisposable
    {
        readonly GuardType type;

        internal NestingGuard(GuardType type, string method)
        {
            this.type = type;

            ref var inUse = ref GetInUseRef(); // 用方法返回 ref
            if (inUse) throw Log.NewInvalidOperationException($"在调用 {method} 时不能嵌套调用");

            inUse = true;
        }

        ref bool GetInUseRef()
        {
            switch (type)
            {
                case GuardType.GroupForEachSafe: return ref Cache.Group_ForEachSafe_InUse;
                case GuardType.GroupForEachAllSafe: return ref Cache.Group_ForEachAllSafe_InUse;
                case GuardType.EasyAniForEachAll: return ref Cache.EasyAni_ForEachAll_InUse;
                case GuardType.ClearPoolMgrs: return ref Cache.ClearPoolMgrs_InUse;
                case GuardType.ClearCaches: return ref Cache.ClearCaches_InUse;
                case GuardType.ClearGlobals: return ref Cache.ClearGlobals_InUse;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public void Dispose() => GetInUseRef() = false; // ref 赋值
    }
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    static partial class Cache
    {
        internal static bool Group_ForEachSafe_InUse,
            Group_ForEachAllSafe_InUse,
            EasyAni_ForEachAll_InUse,
            ClearCaches_InUse,
            ClearGlobals_InUse,
            ClearPoolMgrs_InUse; // 清除poolMgr Dict时是否正在使用中

        // 这个cache list用于遍历场上元素，因为可能遍历时会删除set的元素：
        static readonly List<AniCore> OnSceneLoaded_Cache = new(32)
            , EasyAni_ForEachAll_Cache = new(64);
#if UNITY_7000_0_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static RefList<AniCore> Group_ForEachAllSafe_Cache = new(64),
            Group_ForEachSafe_Cache = new(16),
            PoolMgrDispose_Cache = new(64),
            ClearCaches_Cache = new(16);

        // 这个是ani：
        static RefList<Ani> ClearGlobals_Cache = new(6);
        static RefList<PoolMgr> ClearPoolMgrs_Cache = new(8);

        // 获得cache了元素的list，可以边遍历边操作原集合：
        internal static List<AniCore> Get_OnSceneLoaded_Cache(IEnumerable<AniCore> iter) => DoCache(OnSceneLoaded_Cache, iter);

        // 给actives all使用：
        internal static List<AniCore> Get_EasyAniForEachAll_Cache(IEnumerable<AniCore> iter) => DoCache(EasyAni_ForEachAll_Cache, iter);

        internal static RefList<AniCore> Get_ClearCaches_Cache()
        {
            ClearCaches_Cache.Clear();

            foreach (var poolMgr in Ani.cacheDict.Values)
                ClearCaches_Cache.Add(poolMgr);

            return ClearCaches_Cache;
        }

        internal static RefList<Ani> Get_ClearGlobals_Cache()
        {
            ClearGlobals_Cache.Clear();

            foreach (var ani in Ani.globalDict.Values)
                ClearGlobals_Cache.Add(ani);

            return ClearGlobals_Cache;
        }

        internal static RefList<PoolMgr> Get_ClearPoolMgrs_Cache()
        {
            ClearPoolMgrs_Cache.Clear();

            // 添加：
            foreach (var poolMgr in PoolMgr.poolMgrDict.Values)
                ClearPoolMgrs_Cache.Add(poolMgr);

            return ClearPoolMgrs_Cache;
        }

        internal static RefList<AniCore> Get_GroupForEachAllSafe_Cache()
        {
            Group_ForEachAllSafe_Cache.Clear();

            foreach (var groupCore in Group.groupCoreDict.Values)
            {
                // 我们直接对每个重复使用CopyFrom即可：
                Group_ForEachAllSafe_Cache.CopyFrom(ref groupCore.members.list);
            }

            return Group_ForEachAllSafe_Cache;
        }

        internal static RefList<AniCore> Get_GroupForEachSafe_Cache(IdxSyncList idxSyncList)
        {
            Group_ForEachSafe_Cache.Clear();
            Group_ForEachSafe_Cache.CopyFrom(ref idxSyncList.list);

            return Group_ForEachSafe_Cache;
        }

        internal static RefList<AniCore> Get_PoolMgrDispose_Cache(IdxSyncList idxSyncList)
        {
            PoolMgrDispose_Cache.Clear();

            // 我们直接从这拷贝进来：
            PoolMgrDispose_Cache.CopyFrom(ref idxSyncList.list);

            return PoolMgrDispose_Cache;
        }

        static List<AniCore> DoCache(List<AniCore> list, IEnumerable<AniCore> iter)
        {
            list.Clear();
            list.AddRange(iter);

            return list;
        }
    }

    internal enum CacheType
    {
        Default, // Cache(go)：Animator 默认动画
        AnimName, // Cache(go, aniName, layer)
        Until, // Cache(go, until, ...)
        Duration, // Cache(duration, go)
    }
}