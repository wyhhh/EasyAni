using System;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
#region Stage

        Ani SubStage(string aniName = null, int layer = 0, CondCb until = default, float duration = -1,
            float timeout = -1) => cantCompile ? LogCantCompile(nameof(SubStage)) : SubStageImpl(aniName, layer, until, duration, timeout);

        internal Ani SubStageImpl(string aniName, int layer, CondCb until,
            float duration, float timeout)
        {
            var index = core.stagesData.AddStage(core, aniName, layer, until, duration, timeout);

            // 每次创建时mark下：
            core.MarkTotalDurationDirty();
            // 返回一个新的Ani结构体，绑定了对应的下标和version，
            // 复用原来的ani对象：
            SetLastMethodType(MethodType.Stage);

            return new(index, core);
        }

#endregion

#region Foreach

        Ani ForEachTweenAndSet<T>(IndexAction<T> cb, StageRef stageRef, int from, int to, T arg)
        {
            if (CheckForEachTweenArgs(cb, stageRef, ref from, ref to, out var stage)) return this;

            var ani = stage._Ani();

            for (var i = from; i <= to; i++)
                cb(new(ani, i, arg));

            return SetLastMethodNone();
        }

        // 其中from to是指tween的下标from to：
        Ani ForEachTweenAndSet(IndexAction cb, StageRef stageRef, int from, int to, object arg)
        {
            if (CheckForEachTweenArgs(cb, stageRef, ref from, ref to, out var stage)) return this;

            // 只需要获取一次：
            // 注意这里的ani是这个stage的：
            var ani = stage._Ani();

            for (var i = from; i <= to; i++)
                cb(new(ani, i, arg));

            return SetLastMethodNone();
        }

        bool CheckForEachTweenArgs(object cb, StageRef stageRef, ref int from, ref int to, out Stage stage)
        {
            if (cb == null)
            {
                stage = null;
                return true;
            }

            stage = ToStage(stageRef, nameof(SetIgnoreEachTween));
            from = NormalizeTweenIdx(stage, from, nameof(SetIgnoreEachTween));
            to = NormalizeTweenIdx(stage, to, nameof(SetIgnoreEachTween));
            return false;
        }

        Ani ForEachAndSet(Action<Ani> cb, int from, int to)
        {
            if (CheckForEachArgs(cb, ref from, ref to)) return this;

            for (var i = from; i <= to; i++)
                cb(_Ani(i));

            return SetLastMethodNone();
        }

        Ani ForEachAndSet<T>(IndexAction<T> cb, int from, int to, T arg)
        {
            if (CheckForEachArgs(cb, ref from, ref to)) return this;

            for (var i = from; i <= to; i++)
                cb(new(_Ani(i), i, arg));

            return SetLastMethodNone();
        }

        Ani ForEachAndSet(IndexAction cb, int from, int to, object arg)
        {
            if (CheckForEachArgs(cb, ref from, ref to)) return this;

            for (var i = from; i <= to; i++)
                cb(new(_Ani(i), i, arg));

            return SetLastMethodNone();
        }

        bool CheckForEachArgs(object cb, ref int from, ref int to)
        {
            if (cb == null) return true;

            from = NormalizeStageIdx(from, nameof(ForEach));
            to = NormalizeStageIdx(to, nameof(ForEach));
            return false;
        }

#endregion

#region TweenSet

        Ani TweenSetAndSet(bool set)
        {
            TweenSetImpl(set);
            return SetLastMethodNone();
        }

        internal void TweenSetImpl(bool set)
        {
            // 手动设置为one shot生命周期：
            // 如果不是tween，那么恢复到Manual：
            core.ClearAndSetLifetime(set ? Lifetime.OneShot : Lifetime.Owned);
            TweenSetCfgImpl(set);
        }

        internal Ani TweenSetRaw(bool set)
        {
            // 调用这个方法时必须保证只有这两个生命周期：
            Assert.That(lifetime is Lifetime.OneShot or Lifetime.Owned);

            core.SetLifetime(set ? Lifetime.OneShot : Lifetime.Owned);
            TweenSetCfgImpl(set);
            return this;
        }

        Ani TweenSetCfgImpl(bool set)
        {
            core.cold.config.isTween = set;
            return this;
        }

        /// <summary>
        /// 把当前 Ani 转变为 Tween 模式。TweenSet = OneShot生命周期 + isTween。
        /// </summary>
        /// <param name="set">若为 <c>false</c>，切换为 manual 生命周期并恢复 Tween 之前的设置。</param>
        internal Ani TweenSet(bool set = true) => cantCompile ? LogCantCompile(nameof(TweenSet)) : TweenSetAndSet(set);

        /// <summary>
        /// 是否为 Tween 模式。调用 <see cref="TweenSet"/> 静态方法创建的或使用
        /// <see cref="TweenSet(bool)"/> 的为 Tween，只是一个 bool值 + OneShot，
        /// 在 <see cref="Tween"/> 静态类下全部为 Tween：
        /// </summary>
        internal bool isTween => core.cold.config.isTween;

#endregion

#region HideOnStage

        Ani HideOnStageAndSet(StageRef stage, bool hide, bool once)
        {
            ToStage(stage, nameof(HideOnStage))
                .cold.config.HideOnStage(hide, once);

            return SetLastMethodNone();
        }

#endregion

#region Name

        Ani NameAndSet(string name)
        {
            core.name = name;
            return SetLastMethodNone();
        }

#endregion

#region Go

        Ani GoAndSet(GameObject go2)
        {
            // 如果为 null 直接return：
            if (go2 == null) return this;

            // 已经有了设置无效：
            if (go != null)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(Go)} 时已经有了 GameObject，已忽略");
                return this;
            }

            // 给到这里即可：
            core.goData.ResetGo(go2);
            return SetLastMethodNone();
        }

#endregion

#region Group

        Ani GroupAndSet(string group)
        {
            // 直接添加到group中：
            EasyAniLib.Group.Add(group, this);
            return SetLastMethodNone();
        }

        bool RemoveGroupImpl()
        {
            if (isExpired)
            {
                LogExpired(nameof(RemoveGroup));
                return false;
            }

            return core.TryRemoveGroup();
        }

#endregion

#region ChangeLifetime

        Ani OneShotAndSet()
        {
            core.ClearAndSetLifetime(Lifetime.OneShot);
            return SetLastMethodNone();
        }

        internal Ani OneShotRaw()
        {
            core.SetLifetime(Lifetime.OneShot);
            return this;
        }

        Ani OwnedAndSet()
        {
            core.ClearAndSetLifetime(Lifetime.Owned);
            return SetLastMethodNone();
        }

        // 这个不用走提示，实现都是一样的，所以需要caller保证
        // 调用正确：
        Ani OwnedRaw()
        {
            core.SetLifetime(Lifetime.Owned);
            return this;
        }

        Ani CachedAndSet(string id)
        {
            // 如果已经是了，那么不起作用：
            if (isCache)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(Cached)} 变更为 {nameof(Lifetime.Cache)} 生命周期时已经是此生命周期，已忽略");
                return this;
            }

            var root = core.GetRootStage();

            var cacheType = root.playType switch
            {
                PlayType.Duration => CacheType.Duration,
                PlayType.Until => CacheType.Until,
                PlayType.DefaultAni => CacheType.Default,
                PlayType.AnimName => CacheType.AnimName,
                _ => throw Log.NewNotSupportedException($"Ani \"{name}\" 在调用 {nameof(Cached)} 不支持 root 阶段 {nameof(root.playType)} 的 {nameof(PlayType)}")
            };

            var key = new CacheKey(go, cacheType, root.playData.aniName,
                root.playData.layer, root.playData.until.cond,
                AniCore.GetCacheDuration(root), id);

            var ok = cacheDict.TryAdd(key, core);

            // 如果发现已经有了，不能修改：
            if (!ok)
            {
                Log.Warning($"Ani \"{name}\" 在设置 {nameof(Cached)} 时已经存在相同 Key 的 {nameof(Lifetime.Cache)} 生命周期的 Ani，不能添加");
                return this;
            }

            // 同时设置：
            core.SetCacheData(cacheType, id);
            core.ClearAndSetLifetime(Lifetime.Cache);
            return this;
        }

        Ani GlobalizeAndSet(string key)
        {
            // 如果已经是global同时key相同，那么不用转换：
            if (isGlobal && core.cold.lifeTimeData.globalKey == key)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(Globalize)} 变更为 {nameof(Lifetime.Global)} 生命周期时已存在相同 {nameof(Lifetime.Global)} Key 的缓存副本，已忽略");
                return this;
            }

            // 然后直接调用这个方法即可：
            SetGlobalAndCfg(key, this);
            return this;
        }

#endregion

#region SetTransform

        bool CheckGoNotExist(string method)
        {
            if (go == null)
            {
                Log.Warning($"Ani \"{name}\" 在设置 {method} 时 GameObject 不存在，已忽略");
                return true;
            }

            return false;
        }

        // 这在每次start play时都会重新设置下，所以这个随时可以生效：
        // 当然说在运行中没法生效，因为已经在播放时设置了或者没设置位置：
        Ani PositionAndSet(Vector3? pos, bool local, bool immediate)
        {
            // 如果是一次性的，先设置一次，再保存下次设置：
            if (immediate && pos.HasValue)
            {
                // 提前返回：
                if (CheckGoNotExist(nameof(Position))) return this;

                if (local) ts.localPosition = pos.Value;
                else ts.position = pos.Value;
            }

            core.cold.setTransform.SetPos(pos, local);
            return SetLastMethodNone();
        }

        Ani RotationAndSet(Quaternion? rot, bool local, bool immediate)
        {
            if (immediate && rot.HasValue)
            {
                if (CheckGoNotExist(nameof(Rotation))) return this;

                if (local) ts.localRotation = rot.Value;
                else ts.rotation = rot.Value;
            }

            core.cold.setTransform.SetRotate(rot, local);
            return SetLastMethodNone();
        }

        Ani ScaleAndSet(Vector3? scale, bool immediate)
        {
            if (immediate && scale.HasValue)
            {
                if (CheckGoNotExist(nameof(Scale))) return this;

                ts.localScale = scale.Value;
            }

            core.cold.setTransform.SetScale(scale);
            return SetLastMethodNone();
        }

#endregion

#region Recover

        Ani RecoverAndSet(bool recover)
        {
            RecoverImpl(core, recover);
            return SetLastMethodNone();
        }

        internal static void RecoverImpl(AniCore core, bool recover) => core.initState.recover = recover;

        Ani RecoverStateAndSet(Option op, bool local)
        {
            // 需要先warning这个：
            if (CheckInited()) return this;

            switch (op)
            {
                case Option.RecoverPos: core.initState.SetRecoverMove(local, true); break;
                case Option.RecoverRotation: core.initState.SetRecoverRotate(local, true); break;
                case Option.RecoverScale: core.initState.SetRecoverScale(); break;
                case Option.RecoverColor: core.initState.recoverColor = true; break;
                case Option.RecoverAlpha: core.initState.recoverAlpha = true; break;
                case Option.NotRecoverPos: core.initState.recoverPos = false; break;
                case Option.NotRecoverRotation: core.initState.recoverRotate = false; break;
                case Option.NotRecoverScale: core.initState.recoverScale = false; break;
                case Option.NotRecoverColor: core.initState.recoverColor = false; break;
                case Option.NotRecoverAlpha: core.initState.recoverAlpha = false; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(op), op, null);
#endif
            }

            return SetLastMethodNone();
        }

        // 因为init是指在Core整个生命周期中只初始化一次的东西
        // 那么如果已经初始化过了，就不会再次初始化，所以这里
        // 设置Recover实际属于InitState，所以已经无效了：
        bool CheckInited()
        {
            if (core.init)
            {
                Log.Warning($"Ani \"{name}\" 已经初始化，当前对 {nameof(Recover)} 的设置无效，已忽略");
                return true;
            }

            return false;
        }

#endregion

#region SyncAnim

        Ani SyncAnimAndSet(bool sync)
        {
            core.config.syncAnim = sync;
            return SetLastMethodNone();
        }

#endregion

#region Unscaled

        Ani UnscaledAndSet(bool unscaled)
        {
            core.unscaled = unscaled;
            return SetLastMethodNone();
        }

#endregion

#region ShowOnEnd

        Ani HideOnEndAndSet(bool hide)
        {
            core.cold.config.hideOnEnd = hide;
            return SetLastMethodNone();
        }

#endregion

#region StopOnEnd

        Ani StopAnimOnEndAndSet(bool stop)
        {
            StopOnEndImpl(core, stop);
            return SetLastMethodNone();
        }

        internal static void StopOnEndImpl(AniCore core, bool stop) => core.cold.config.stopAnimOnEnd = stop;

#endregion

#region UpdateMode

        Ani UpdateModeAllAndSet(UpdateType update)
        {
            // 在运行时不能修改：
            if (isRunning)
            {
                Log.Warning($"Ani \"{name}\" 不能在已经启动后整体修改 {nameof(UpdateModeAll)}，已忽略");
                return this;
            }

            return UpdateModeAllImpl(update);
        }

        internal Ani UpdateModeAllImpl(UpdateType update)
        {
            foreach (var stage in core.stages)
                stage.updateType = update;

            return SetLastMethodNone();
        }

        Ani UpdateModeAndSet(UpdateType update, StageRef stageRef)
        {
            // 如果正在运行同时运行到当前阶段了，那么便不能生效：
            var stage = ToStage(stageRef, nameof(UpdateMode));

            if (stage.isCurStageStarted)
            {
                Log.Warning($"Ani \"{name}\" 不能在已经启动后修改 {nameof(UpdateMode)}，已忽略");
                return this;
            }

            stage.updateType = update;
            return SetLastMethodNone();
        }

#endregion

#region Options_Id

        Ani TweenIdImpl(StageRef stageRef, string id, int tweenIdx)
        {
            CheckIdNonNull(id, nameof(TweenId));

            var stage = ToStage(stageRef, nameof(TweenId));

            tweenIdx = NormalizeTweenIdx(stage, tweenIdx, nameof(TweenId));

            stage.AddTweenId(id, tweenIdx);
            return this;
        }

        Ani StageIdImpl(string id, int stageIdx)
        {
            stageIdx = NormalizeStageIdx(stageIdx, nameof(StageId));

            core.AddStageID(id, stageIdx);
            return this;
        }

        // 这里不用检查是否存在 stage、tween、loop 和 cloop，因为上一个方法类型限制了必须有：
        Ani IdImpl(string id)
        {
            CheckIdNonNull(id, nameof(Id));

            switch (core.lastMethodType)
            {
                // 这里没法指定哪个 stage 或 tween 或 loop，因为 Loop 不用下标，
                // 所以默认都是按最近的 method 处理：
                case MethodType.Stage: core.AddStageID(id, stageCount - 1); break;
                case MethodType.Tween:
                    _Stage().AddTweenId(id, _Stage().tweenCnt - 1);
                    break;
                case MethodType.Loop: core.AddLoopID(id); break;
                case MethodType.ChainLoop: core.AddCLoopID(id); break;
                default: ThrowInvalidIdOption(); break;
            }

            // 这种指定类型的选项都不需要set none method，因为后面
            // 可能还会加新的选项：
            return this;
        }

        void CheckIdNonNull(string id, string method)
        {
            if (id == null) throw Log.NewArgumentNullException(nameof(id), $"在Ani [{core.name}] 在调用 {method} 时传入的 id 不能为null");
        }

        void ThrowInvalidIdOption() => throw Log.NewInvalidOperationException($"Ani \"{name}\" 的 {nameof(Id)} 设置只能跟在 {nameof(MethodType.Stage)}、{nameof(MethodType.Tween)}、{nameof(MethodType.Loop)} 或 {nameof(MethodType.ChainLoop)} 后面，请检查");

#endregion

#region DestroyGoOnFinal

        Ani DestroyGoOnFinalAndSet(bool destroy)
        {
            // 如果不等于需求的生命周期，那么无效化：
            if (CheckDestroyOnFinalLifetime(core)) return this;

            // 设置下bool即可：
            core.destroyGoOnFinal = destroy;
            return SetLastMethodNone();
        }

        internal static bool CheckDestroyOnFinalLifetime(AniCore core)
        {
            if (core.lifetime != Lifetime.Owned && core.lifetime != Lifetime.OneShot)
            {
                Log.Warning($"Ani \"{core.name}\" 在调用 {nameof(DestroyGoOnFinal)} 时只支持 {nameof(Lifetime.Owned)} 和 {nameof(Lifetime.OneShot)} 生命周期，已忽略");
                return true;
            }

            return false;
        }

#endregion

#region OnSceneLoaded

        Ani OnSceneLoadedAndSet(Behavior behavior)
        {
            core.cold.config.behavior = behavior;
            return SetLastMethodNone();
        }

#endregion

#region OnGoEnable

        internal Ani OnGoEnableAndSet(EnableOp op, GameObject go2)
        {
            if (CheckGoAndNonPoolLifetime(nameof(OnGoEnable)) || core.enableOp == op) return this;

            GoAndSet(go2);
            var listener = GetListener(go);

            if (op == EnableOp.None) listener?.UnregisterEnable(this);
            else (listener ?? AddListener(go)).RegisterEnable(this);

            core.enableOp = op;
            return SetLastMethodNone();
        }

#endregion

#region OnGoDisable

        internal Ani OnGoDisableAndSet(DisableOp op, GameObject go2)
        {
            if (CheckGoAndNonPoolLifetime(nameof(OnGoDisable)) || core.disableOp == op) return this;

            GoAndSet(go2);
            var listener = GetListener(go);

            if (op == DisableOp.None) listener?.UnregisterDisable(this);
            else (listener ?? AddListener(go)).RegisterDisable(this);

            core.disableOp = op;
            return SetLastMethodNone();
        }

#endregion

        // 所谓 OnGoDestroy，就是指给当前go添加一个OnDestroy事件的脚本，即当销毁时
        // 自动Dispose这个Ani：

#region OnGoDestroy

        internal Ani OnGoDestroyAndSet(DestroyOp op, GameObject go2)
        {
            // 先检查go和生命周期：
            // ----------------------
            // 如果go是null，那么直接跳过设置即可：
            // 或者说在已经存储的bool和set值相同时返回，即已经set了再set，返回
            // 没有set，现在也不set，也返回：
            if (CheckGoAndNonPoolLifetime(nameof(OnGoDestroy)) || core.destroyOp == op) return this;

            GoAndSet(go2);

            // 注意这里得this.go：
            var listener = GetListener(go);

            // 能到这里就说明已经注册了：
            // 简单说就是如果为空，那么反注册：
            if (op == DestroyOp.None) listener?.UnregisterDestroy(this);
            // 不为空就注册，至于是哪个选项，ani已经记录在案了：
            else (listener ?? AddListener(go)).RegisterDestroy(this);

            core.destroyOp = op;
            return SetLastMethodNone();
        }

        bool CheckGoAndNonPoolLifetime(string method)
        {
            if (go is null) return true;

            // pool没法支持，因为首先pool的元素是第一次new出来就Instantial一个
            // 新的go，然后这个元素播完或Stop就会回收到对象池，那么这些go一直是
            // 存在的，只是会反复利用，并且它们本身是Clone出来的游戏物体，一般不会
            // 直接操控什么Enable，Disable事件，然后由于是PoolMgr管理的，所以本身
            // 也不会直接Dispose掉，并且PoolMgr要注册也只能注册到一个go上，所以找不到
            // 主，所以没法支持这个体系，只能等用户自己在对应的位置写逻辑了，比如什么时候
            // 全部Dispose或停止，它本身是单个go不是绑定的关系就：
            if (lifetime is Lifetime.Pool)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {method} 不支持 {nameof(Lifetime.Pool)} 生命周期，请手动在逻辑代码或 Unity 事件 OnDestroy 中添加 {nameof(PoolMgr)}.{nameof(PoolMgr.Dispose)}，已忽略");
                return true;
            }

            return false;
        }

        internal static EasyAni.__EventsListener__ GetListener(GameObject go)
        {
            return go.GetComponent<EasyAni.__EventsListener__>();
        }

        internal static EasyAni.__EventsListener__ AddListener(GameObject go) => go.AddComponent<EasyAni.__EventsListener__>();

        // 得到或添加监听器，主要给 go anis 注册时使用，当然因为是多个 ani 对一个监听器
        // 使用，所以当后面的 ani 添加时可能同一个 go 已经被别人添加过了，所以需要判断下：
        internal static EasyAni.__EventsListener__ GetOrAddListener(GameObject go) => GetListener(go) ?? AddListener(go);

#endregion

#region MonoSettings

        Ani MonoSettingsAndSet(string monoName, MonoAdvanced advanced, GameObject go)
        {
            name = go.GetDebugName(monoName);

            OnGoEnableAndSet(advanced.enableOp, go);
            OnGoDisableAndSet(advanced.disableOp, go);
            OnGoDestroyAndSet(advanced.destroyOp, go);

            return SetLastMethodNone();
        }

#endregion

#region CfgIf

        // 这里不用set none method，如果不能执行，那么相当于不存在，如果能执行，那么
        // 最后执行的配置自然会设置：
        Ani CfgIfImpl<T>(bool cond, AniFunc<T> configs, T arg)
        {
            // 如果满足条件同时委托不为null，则执行并返回委托的结果：
            if (cond && configs != null) return configs(new(this, arg));

            return this;
        }

        Ani CfgIfImpl(bool cond, Func<Ani, Ani> configs)
        {
            // 如果满足条件同时委托不为null，则执行并返回委托的结果：
            if (cond && configs != null) return configs(this);

            return this;
        }

#endregion

#region CompileLock & Recompile

        // 泛型参数版本的核心：
        Ani RecompileImpl<T>(Action<Ani, T> config, T arg)
        {
            if (config == null) return this;

#if UNITY_EDITOR
            WarnIfNotCached_Editor(nameof(Recompile));
#endif

            try
            {
                core.recompilable = true;
                config(this, arg);
            }
            finally
            {
                core.recompilable = false;
            }

            return this;
        }

        Ani RecompileImpl(Action<Ani> config)
        {
            if (config == null) return this;

#if UNITY_EDITOR
            WarnIfNotCached_Editor(nameof(Recompile));
#endif

            // 这里还是需要用到finally，虽然这个config抛异常不是我的责任，但万一
            // 上层捕获了，那么这个bool值就不对了，所以还是需要finally：
            try
            {
                // 刚开始可以：
                core.recompilable = true;
                config(this);
            }
            finally
            {
                // 调用完毕后锁上：
                core.recompilable = false;
            }

            return this;
        }

        // 编辑器下提示：非 Cache/Global 生命周期无需 Recompile：
        void WarnIfNotCached_Editor(string method)
        {
#if UNITY_EDITOR
            if (!isCached)
                Log.Warning($"当前Ani \"{name}\" 不是 {nameof(Lifetime.Cache)} / {nameof(Lifetime.Global)} 生命周期，可直接配置，无需 {method}");
#endif
        }

#endregion
    }

    partial class Ctx
    {
        /// <summary>
        /// 从对象池取一个 <see cref="Ctx"/>（<b>不清空字段</b>，字段可能残留上一次使用者的值）。
        /// 通常由 <see cref="Ani.ctx"/> / <see cref="Ani.SpawnCtx"/> 内部调用，用户一般不直接调。
        /// </summary>
        internal static Ctx Spawn(Ctrl ctrl) => Pools.ctxPool.Rent().Set(ctrl);

        // 每次获得时都要设置下owner：
        Ctx Set(Ctrl ctrl)
        {
            this.ctrl = ctrl;
            return this;
        }

        /// <summary>
        /// 归还到对象池。通常由 Ani 结束时自动调用，用户<b>不要手动调用</b>
        /// （手动归还 + 库自动归还可能重复归还，虽池有防护，但不建议依赖）。
        /// </summary>
        internal void Return()
        {
            Reset(); // 先清空引用
            Pools.ctxPool.Return(this);
        }
    }
}