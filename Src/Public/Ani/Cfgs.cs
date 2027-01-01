using System;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
#endif

namespace EasyAniLib
{
    // Ani相关的配置：
    partial struct Ani
    {
#region Stage

        /// <summary>
        /// 可使用Id().Until().Duration()(仅AniName/Default/Duration可使用)
        /// 添加一个新的默认动画阶段。
        /// </summary>
        public Ani Stage() => SubStage();

        /// <summary>
        /// 添加一个指定动画名的新阶段。
        /// </summary>
        /// <param name="aniName">动画状态名。</param>
        /// <param name="layer">动画层，默认 0。</param>
        public Ani Stage(string aniName, int layer = 0) => SubStage(aniName, layer);

        /// <summary>
        /// 添加一个持续指定秒数的新阶段。
        /// </summary>
        /// <param name="duration">持续时间（秒）。</param>
        public Ani Stage(float duration) => SubStage(duration: duration);

        /// <summary>
        /// 添加一个在 <paramref name="until"/> 委托返回 <c>true</c> 时结束的新阶段。
        /// </summary>
        /// <param name="until">结束条件委托。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 <paramref name="until"/> 的参数。</param>
        public Ani Stage<T>(AniCond<T> until, T arg, float timeout = -1) => SubStage(until: CondCb.From(until, arg, nameof(Stage)), timeout: timeout);

        /// <summary>
        /// until 阶段的 object 参数版：
        /// </summary>
        public Ani Stage(AniCond until, float timeout = -1, object arg = null) => SubStage(until: CondCb.From(until, arg, nameof(Stage)), timeout: timeout);

        /// <summary>
        /// 创建一个"跳过 play、立即完成"的回调阶段，作用等价于 Chain 中的 cb 节点，
        /// 只是挂在 Stage 体系上。
        /// 常用于多段动画编排中的事件节点，或"几乎立即完成"的时序分隔点。
        /// </summary>
        /// <param name="cb">阶段完成时执行的回调。</param>
        /// <param name="arg">传给 <paramref name="cb"/> 的参数。</param>
        public Ani Stage<T>(AniAction<T> cb, T arg) => CbStage(Cb.From(cb, arg, nameof(Stage)));

        /// <summary>
        /// 阶段回调的 object 版本：
        /// </summary>
        public Ani Stage(AniAction cb, object arg = null) => CbStage(Cb.From(cb, arg, nameof(Stage)));

        /// <summary>
        /// 追加一个纯等待阶段：时长 seconds，不修改任何属性。
        /// 等价于 Stage(seconds)。可以放在任意阶段前后。
        /// </summary>
        public Ani Wait(float seconds) => Stage(seconds);

#endregion

#region ForEach

        /// <summary>
        /// 遍历当前每个阶段对应的 <see cref="Ani"/> 对象
        /// </summary>
        /// <param name="cb">遍历回调。</param>
        /// <param name="from">起始阶段下标，-1代表当前最后一个阶段。</param>
        /// <param name="to">终点阶段下标，-1代表当前最后一个阶段。</param>
        public Ani ForEach(Action<Ani> cb, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(ForEach)) : ForEachAndSet(cb, from, to);

        /// <summary>
        /// 遍历当前每个阶段对应的 <see cref="Ani"/> 对象，支持多传一个参数。
        /// </summary>
        /// <param name="cb">遍历回调。其中回调的下标表示遍历到当前阶段的下标。</param>
        /// <param name="from">起始阶段下标，-1代表当前最后一个阶段。</param>
        /// <param name="to">终点阶段下标，-1代表当前最后一个阶段。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani ForEach(IndexAction cb, int from = 0, int to = -1, object arg = null) => cantCompile ? LogCantCompile(nameof(ForEach)) : ForEachAndSet(cb, from, to, arg);

        /// <summary>
        /// 遍历当前每个阶段对应的 <see cref="Ani"/> 对象，支持多传一个参数。
        /// </summary>
        /// <param name="cb">遍历回调。其中回调的下标表示遍历到当前阶段的下标。</param>
        /// <param name="arg">传给回调的参数。</param>
        /// <param name="from">起始阶段下标，-1代表当前最后一个阶段。</param>
        /// <param name="to">终点阶段下标，-1代表当前最后一个阶段。</param>
        public Ani ForEach<T>(IndexAction<T> cb, T arg, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(ForEach)) : ForEachAndSet(cb, from, to, arg);

        /// <summary>
        /// 遍历指定阶段下所有 Tween 的上下文信息。
        /// <code>
        /// ani.MoveTo(target).ScaleTo(target)
        ///    .ForEachTween(c => c.ani.EaseMode(Ease.InSine, c.index));
        /// </code>
        /// </summary>
        /// <param name="cb">遍历回调。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="from">起始Tween下标，-1代表当前最后一个Tween。</param>
        /// <param name="to">终点Tween下标，-1代表当前最后一个Tween。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani ForEachTween(IndexAction cb, StageRef stage = default, int from = 0, int to = -1, object arg = null) => cantCompile ? LogCantCompile(nameof(SetIgnoreEachTween)) : ForEachTweenAndSet(cb, stage, from, to, arg);

        /// <summary>
        /// 遍历指定阶段下所有 Tween 的上下文信息。
        /// </summary>
        /// <param name="cb">遍历回调。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="from">起始Tween下标，-1代表当前最后一个Tween。</param>
        /// <param name="to">终点Tween下标，-1代表当前最后一个Tween。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani ForEachTween<T>(IndexAction<T> cb, T arg, StageRef stage = default, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(SetIgnoreEachTween)) : ForEachTweenAndSet(cb, stage, from, to, arg);

#endregion

#region HideOnStage

        /// <summary>
        /// 设置当前阶段或指定阶段是否需要隐藏 GameObject。
        /// 例如在 Stage 为 duration 时，第一个阶段又 skip 了，
        /// 此时可能选择是否 show。默认值为 false，即默认在每个
        /// 阶段都尝试打开 go。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="hide">是否隐藏。默认 <c>true</c>。</param>
        /// <param name="once">是否在整个 Play 过程中只隐藏一次。默认 <c>false</c>，即默认都显示。</param>
        public Ani HideOnStage(StageRef stage = default, bool hide = true, bool once = false) => cantCompile ? LogCantCompile(nameof(HideOnStage)) : HideOnStageAndSet(stage, hide, once);

#endregion

#region Name

        /// <summary>
        /// 设置当前 Ani 的名字。
        /// </summary>
        /// <param name="name">要设置的名字。</param>
        public Ani Name(string name) => cantCompile ? LogCantCompile(nameof(Name)) : NameAndSet(name);

        /// <summary>
        /// 当前 Ani 的名字。可以手动设置，并且不为 null，空 Go 会显示 &lt;null&gt;。
        /// </summary>
        public string name { get => core?.name ?? "<NullAni>"; set => Name(value); }

#endregion

#region Go

        /// <summary>
        /// 单独设置 GameObject go，用于某些需要游戏对象的时候，比如
        /// <see cref="OnGoDestroy"/>。如果已经有 go，那么设置无效：
        /// </summary>
        public Ani Go(GameObject go) => cantCompile ? LogCantCompile(nameof(Go)) : GoAndSet(go);

#endregion

#region Ctx

        /// <summary>
        /// 默认上下文对象 1（懒创建，首次访问时从池中取出并绑定到当前 Ani）。
        /// <para/>该对象随 Ani 结束自动归还池，归还后不可再访问（属未定义行为）。
        /// <para/>归还时会自动 <see cref="Ctx.Reset"/>，因此领取到的字段已是默认值。
        /// </summary>
        public Ctx ctx => AniCore.GetOrSpawnCtx(ref core.ctxs.ctx, this);

        /// <summary>
        /// 默认上下文对象 2（懒创建，同 <see cref="ctx"/>）。
        /// <para/>适合一个 Ani 内需要两份独立上下文时使用，避免与 <see cref="ctx"/> 字段冲突。
        /// </summary>
        public Ctx ctx2 => AniCore.GetOrSpawnCtx(ref core.ctxs.ctx2, this);

        /// <summary>
        /// 从当前 Ani 的上下文列表中再领取一个 <see cref="Ctx"/>，并通过 <paramref name="index"/> 返回其下标。
        /// <para/>领取出的 <see cref="Ctx"/> 字段已是默认值（归还时已自动 <see cref="Ctx.Reset"/>）。
        /// <para/>该对象随 Ani 结束自动归还池，归还后不可再访问（属未定义行为）。
        /// </summary>
        /// <param name="index">领取到的上下文在 Ani 内部列表中的下标，可用于 <see cref="GetCtx"/> 再次取回。</param>
        /// <returns>领取到的上下文对象；若 Ani 已过期则返回 <c>null</c>。</returns>
        public Ctx SpawnCtx(out int index)
        {
            if (isExpired)
            {
                LogExpired(nameof(SpawnCtx));
                index = 0;
                return null;
            }

            return core.SpawnCtx(this, out index);
        }

        /// <summary>
        /// 通过下标取回此前由 <see cref="SpawnCtx"/> 领取的上下文对象。
        /// <para/>该对象仍随 Ani 结束自动归还池；归还后不可再访问（属未定义行为）。
        /// </summary>
        /// <param name="index">此前 <see cref="SpawnCtx"/> 返回的下标。</param>
        /// <returns>对应的上下文对象；若 Ani 已过期则返回 <c>null</c>；若下标越界则抛异常。</returns>
        public Ctx GetCtx(int index)
        {
            if (isExpired)
            {
                LogExpired(nameof(GetCtx));
                return null;
            }

            return core.GetCtx(index);
        }

#endregion

#region Group

        /// <summary>
        /// 将当前 Ani 加入指定分组。如果 group 为 null，那么会从原先的
        /// 分组中移除； 如果已经属于其他分组，会先从旧分组移除，再添加
        /// 到新的分组中。
        /// </summary>
        /// <param name="group">目标分组名。</param>
        public Ani Group(string group) => cantCompile ? LogCantCompile(nameof(Group)) : GroupAndSet(group);

        /// <summary>
        /// 自动设置一个 Group，其中 Group ID 由 <see cref="Group.Generate"/>
        /// 生成：
        /// </summary>
        /// <returns></returns>
        public Ani AutoGroup() => cantCompile ? LogCantCompile(nameof(AutoGroup)) : GroupAndSet(EasyAniLib.Group.Generate());

        public Group group => core.groupCore;
        /// <summary>
        /// 当前 Ani 的Group组是？如果为 null 则表示没有 group。
        /// </summary>
        public string groupName { get => core.groupCore?.name; set => Group(value); }

        /// <summary>
        /// 从当前所属分组中移除自身。
        /// 如果当前没有分组，则不做任何事。
        /// </summary>
        public bool RemoveGroup() => RemoveGroupImpl();

#endregion

#region ChageLifetime

        /// <summary>
        /// 手动设置当前 Ani 为只播放一次就自动回收。
        /// 不能修改已经是 <see cref="Lifetime.Pool"/> 和 <see cref="Lifetime.Chain"/>
        /// 的生命周期。修改 <see cref="Lifetime.Cache"/> 和 <see cref="Lifetime.Global"/>
        /// 时会先删除它们对应的缓存。
        /// </summary>
        public Ani OneShot() => cantCompile ? LogCantCompile(nameof(OneShot)) : OneShotAndSet();

        /// <summary>
        /// 是否为 OneShot 生命周期。
        /// 读取时返回当前状态；写入时 true 切到 <see cref="Lifetime.OneShot"/>，
        /// false 切到 <see cref="Lifetime.Owned"/>。
        /// </summary>
        public bool oneShot
        {
            get => isOneShot;
            set
            {
                if (value) OneShot();
                else Owned();
            }
        }

        /// <summary>
        /// 设置当前 Ani 为用户创建的类型，什么时候 Dispose 由用户决定。
        /// 不能修改已经是 <see cref="Lifetime.Pool"/> 和 <see cref="Lifetime.Chain"/>
        /// 的生命周期。修改 <see cref="Lifetime.Cache"/> 和 <see cref="Lifetime.Global"/>
        /// 时会先删除它们对应的缓存。
        /// </summary>
        public Ani Owned() => cantCompile ? LogCantCompile(nameof(Owned)) : OwnedAndSet();

        /// <summary>
        /// 修改当前 Ani 生命周期为 Cache。如果已经是 Cache 生命周期，那么不起作用。
        /// 不能修改已经是 <see cref="Lifetime.Pool"/> 和 <see cref="Lifetime.Chain"/>
        /// 的生命周期。修改 <see cref="Lifetime.Cache"/> 和 <see cref="Lifetime.Global"/>
        /// 时会先删除它们对应的缓存。
        /// </summary>
        /// <param name="id">id 是？</param>
        public Ani Cached(string id = null) => cantCompile ? LogCantCompile(nameof(Cached)) : CachedAndSet(id);

        /// <summary>
        /// 修改当前 Ani 生命周期为 Global。如果已经是 Global 生命周期并且 Key 相同，
        /// 那么不起作用。同时注意不能修改已经是 <see cref="Lifetime.Pool"/> 和
        /// <see cref="Lifetime.Chain"/>的生命周期。修改 <see cref="Lifetime.Cache"/>
        /// 和 <see cref="Lifetime.Global"/> 时会先删除它们对应的缓存。
        /// </summary>
        public Ani Globalize(string key) => cantCompile ? LogCantCompile(nameof(Globalize)) : GlobalizeAndSet(key);

#endregion

#region StartTransform

        /// <summary>
        /// 设置播放时的位置。
        /// </summary>
        /// <param name="pos">目标位置。若为 <c>null</c>，取消设置。</param>
        /// <param name="local">是否使用本地坐标。默认 <c>false</c>。</param>
        /// <param name="immediate">是否立即设置？false 则等到 Ready 状态时才设置</param>
        public Ani Position(Vector3? pos, bool local = false, bool immediate = true) => cantCompile ? LogCantCompile(nameof(Position)) : PositionAndSet(pos, local, immediate);

        /// <summary>
        /// 设置播放时的旋转。
        /// </summary>
        /// <param name="rot">目标旋转。若为 <c>null</c>，取消设置。</param>
        /// <param name="local">是否使用本地旋转。默认 <c>true</c>。</param>
        /// <param name="immediate">是否立即设置？false 则等到 Ready 状态时才设置</param>
        public Ani Rotation(Quaternion? rot, bool local = true, bool immediate = true) => cantCompile ? LogCantCompile(nameof(Rotation)) : RotationAndSet(rot, local, immediate);

        /// <summary>
        /// 设置播放时的旋转（欧拉角）。
        /// </summary>
        /// <param name="angles">目标欧拉角。若为 <c>null</c>，取消设置。</param>
        /// <param name="local">是否使用本地旋转。默认 <c>true</c>。</param>
        /// <param name="immediate">是否立即设置？false 则等到 Ready 状态时才设置</param>
        public Ani Rotation(Vector3? angles, bool local = true, bool immediate = true) => Rotation(angles == null ? null : Quaternion.Euler(angles.Value), local, immediate);

        /// <summary>
        /// 设置播放时的旋转（欧拉角）。
        /// </summary>
        /// <param name="x">目标欧拉角 X。</param>
        /// <param name="y">目标欧拉角 Y。</param>
        /// <param name="z">目标欧拉角 Z。</param>
        /// <param name="local">是否使用本地旋转。默认 <c>true</c>。</param>
        /// <param name="immediate">是否立即设置？false 则等到 Ready 状态时才设置</param>
        public Ani Rotation(float x = 0, float y = 0, float z = 0, bool local = true, bool immediate = true) => Rotation(new Vector3(x, y, z), local, immediate);

        /// <summary>
        /// 设置播放时的缩放。
        /// </summary>
        /// <param name="scale">目标缩放。若为 <c>null</c>，取消设置。</param>
        /// <param name="immediate">是否立即设置？false 则等到 Ready 状态时才设置</param>
        public Ani Scale(Vector3? scale, bool immediate = true) => cantCompile ? LogCantCompile(nameof(Scale)) : ScaleAndSet(scale, immediate);

        /// <summary>
        /// 设置播放时的缩放。
        /// </summary>
        /// <param name="x">目标缩放 X。</param>
        /// <param name="y">目标缩放 Y。</param>
        /// <param name="z">目标缩放 Z。</param>
        /// <param name="immediate">是否立即设置？false 则等到 Ready 状态时才设置</param>
        public Ani Scale(float x = 1, float y = 1, float z = 1, bool immediate = true) => Scale(new Vector3(x, y, z), immediate);

#endregion

#region Recover

        /// <summary>
        /// 整体的 Recover 开关，即在动画 End 时是否恢复初始状态（如位置、缩放）,
        /// 默认值： 默认关闭。
        /// *注意：在默认恢复开启的情况下，如果使用 <c>PlayFore</c> / <c>PlayBack</c> 交替播放，
        /// 且动画包含 Move，那么 PlayBack 的瞬间会先恢复到起始位置再继续，
        /// 可能出现一帧的位置跳变。关闭此选项即可避免。
        /// </summary>
        /// <param name="recover">是否启用恢复。默认 true。</param>
        public Ani Recover(bool recover = true) => cantCompile ? LogCantCompile(nameof(Recover)) : RecoverAndSet(recover);

        /// <summary>
        /// 当前 Ani 是否在 End 时恢复初始状态。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="Recover(bool)"/>。
        /// </summary>
        public bool recover { get => core.initState.recover; set => Recover(value); }

        /// <summary>
        /// 指定在中止时恢复哪些状态。这些状态都在 Ani 整个生命周期中第一次 Play 时设置。
        /// </summary>
        /// <param name="op">要恢复的状态选项。</param>
        /// <param name="local">是否强制设置恢复 local？比如在设置 position 和 rotation 时：</param>
        public Ani Recover(Option op, bool local = false) => cantCompile ? LogCantCompile(nameof(Recover)) : RecoverStateAndSet(op, local);

        /// <summary>
        /// 设置是否恢复位置。
        /// </summary>
        /// <param name="recover">是否恢复。默认 <c>true</c>。</param>
        /// <param name="local">是否强制设置恢复 local？比如在设置 position 和 rotation 时：</param>
        public Ani RecoverPosition(bool recover = true, bool local = false) => Recover(recover ? Option.RecoverPos : Option.NotRecoverPos, local);

        /// <summary>
        /// 设置是否恢复旋转。
        /// </summary>
        /// <param name="recover">是否恢复。默认 <c>true</c>。</param>
        /// <param name="local">是否强制设置恢复 local？比如在设置 position 和 rotation 时：</param>
        public Ani RecoverRotation(bool recover = true, bool local = false) => Recover(recover ? Option.RecoverRotation : Option.NotRecoverRotation, local);

        /// <summary>
        /// 设置是否恢复缩放。
        /// </summary>
        /// <param name="recover">是否恢复。默认 <c>true</c>。</param>
        public Ani RecoverScale(bool recover = true) => Recover(recover ? Option.RecoverScale : Option.NotRecoverScale);

        /// <summary>
        /// 设置是否恢复颜色。
        /// </summary>
        /// <param name="recover">是否恢复。默认 <c>true</c>。</param>
        public Ani RecoverColor(bool recover = true) => Recover(recover ? Option.RecoverColor : Option.NotRecoverColor);

        /// <summary>
        /// 设置是否恢复 CanvasGroup 等的 Alpha。
        /// </summary>
        /// <param name="recover">是否恢复。默认 <c>true</c>。</param>
        public Ani RecoverAlpha(bool recover = true) => Recover(recover ? Option.RecoverAlpha : Option.NotRecoverAlpha);

#endregion

#region SyncAnim

        /// <summary>
        /// 设置是否需要同步 Animator 动画。开启后每帧调用 <c>animator.Play(name, t)</c>
        /// 强制让进度与 Animator 动画一致。有一定性能开销，如不需要请勿打开。
        /// 不使用 Animator 动画的 PlayType 时此设置不会起作用。
        /// </summary>
        /// <param name="sync">是否同步。默认 <c>true</c>。</param>
        public Ani SyncAnim(bool sync = true) => cantCompile ? LogCantCompile(nameof(SyncAnim)) : SyncAnimAndSet(sync);

        /// <summary>
        /// 当前 Ani 是否同步 Animator 动画。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="SyncAnim(bool)"/>。
        /// </summary>
        public bool syncAnim { get => core.config.syncAnim; set => SyncAnim(value); }

#endregion

#region Unscaled

        /// <summary>
        /// 设置是否使用 Unscaled Time。
        /// </summary>
        /// <param name="unscaled">是否使用 Unscaled Time。默认 <c>true</c>。</param>
        public Ani Unscaled(bool unscaled = true) => cantCompile ? LogCantCompile(nameof(Unscaled)) : UnscaledAndSet(unscaled);

        /// <summary>
        /// 当前 Ani 是否使用 Unscaled Time。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="Unscaled(bool)"/>。
        /// </summary>
        public bool unscaled { get => core.unscaled; set => Unscaled(value); }

#endregion

#region ShowOnEnd

        /// <summary>
        /// 设置是否在结束时隐藏 GameObject。默认为 <c>false</c>。
        /// </summary>
        /// <param name="hide">是否显示。默认 <c>true</c>。</param>
        public Ani HideOnEnd(bool hide = true) => cantCompile ? LogCantCompile(nameof(HideOnEnd)) : HideOnEndAndSet(hide);

        /// <summary>
        /// 当前 Ani 是否在结束时隐藏 GameObject。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="HideOnEnd"/>。
        /// </summary>
        public bool hideOnEnd { get => core.cold.config.hideOnEnd; set => HideOnEnd(value); }

#endregion

#region StopAnimOnEnd

        /// <summary>
        /// 设置是否在动画结束时停止 Animator 的播放。默认为 false。
        /// 等价于 <code>animator.speed = 0;</code>
        /// 仅当该 Ani 使用 Animator 组件驱动时才有效。
        /// </summary>
        /// <param name="stop">true 表示动画结束时停止 Animator；false 表示不停止</param>
        public Ani StopAnimOnEnd(bool stop = true) => cantCompile ? LogCantCompile(nameof(StopAnimOnEnd)) : StopAnimOnEndAndSet(stop);

        /// <summary>
        /// 当前 Ani 是否在结束时停止 Animator 的播放。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="StopAnimOnEnd(bool)"/>。
        /// 仅当该 Ani 使用 Animator 组件驱动时才有效。
        /// </summary>
        public bool stopAnimOnEnd { get => core.cold.config.stopAnimOnEnd; set => StopAnimOnEnd(value); }

#endregion

#region UpdateMode

        /// <summary>
        /// 设置当前阶段的更新模式。如果当前 Ani 正在运行，则不能修改。
        /// </summary>
        /// <param name="update">更新类型。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani UpdateMode(UpdateType update, StageRef stage = default) => cantCompile ? LogCantCompile(nameof(UpdateMode)) : UpdateModeAndSet(update, stage);

        /// <summary>
        /// 当前阶段的更新模式。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="UpdateMode(UpdateType, StageRef)"/>。
        /// </summary>
        public UpdateType updateType { get => _Stage().updateType; set => UpdateMode(value); }

        /// <summary>
        /// 设置当前阶段使用 FixedUpdate 更新。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Fixed(StageRef stage = default) => UpdateMode(UpdateType.Fixed, stage);

        /// <summary>
        /// 设置当前阶段使用 Update 更新。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Update(StageRef stage = default) => UpdateMode(UpdateType.Update, stage);

        /// <summary>
        /// 设置当前阶段使用 LateUpdate 更新。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Late(StageRef stage = default) => UpdateMode(UpdateType.Late, stage);

        /// <summary>
        /// 设置所有阶段的更新模式。如果 Ani 已经运行，则不能修改。
        /// <para/>
        /// 与 <see cref="UpdateMode(UpdateType, StageRef)"/> 只作用于单个阶段不同，本方法作用于当前 AniCore 的全部阶段。
        /// </summary>
        /// <param name="update">更新类型。</param>
        public Ani UpdateModeAll(UpdateType update) => cantCompile ? LogCantCompile(nameof(UpdateModeAll)) : UpdateModeAllAndSet(update);

        /// <summary>
        /// 将所有阶段设置为 FixedUpdate 更新。等价于 <c>UpdateModeAll(UpdateType.Fixed)</c>。
        /// </summary>
        public Ani FixedAll() => UpdateModeAll(UpdateType.Fixed);

        /// <summary>
        /// 将所有阶段设置为 Update 更新。等价于 <c>UpdateModeAll(UpdateType.Update)</c>。
        /// </summary>
        public Ani UpdateAll() => UpdateModeAll(UpdateType.Update);

        /// <summary>
        /// 将所有阶段设置为 LateUpdate 更新。等价于 <c>UpdateModeAll(UpdateType.Late)</c>。
        /// </summary>
        public Ani LateAll() => UpdateModeAll(UpdateType.Late);

#endregion

#region Options_Id

        /// <summary>
        /// 给 Stage、Tween、Loop、ChainLoop 指定名字，方便在需要时使用。
        /// 实际上 id → idx 是多对一关系，即可以对同一个下标取多个 id。
        /// </summary>
        /// <param name="id">要设置的 ID。</param>
        public Ani Id(string id) => cantCompile ? LogCantCompile(nameof(Id)) : IdImpl(id);

        /// <summary>
        /// 直接给指定 Stage 设置 ID。
        /// </summary>
        /// <param name="id">要设置的 ID。</param>
        /// <param name="stageIdx">阶段下标。若为 -1，代表最后一个阶段。</param>
        public Ani StageId(string id, int stageIdx = -1) => cantCompile ? LogCantCompile(nameof(StageId)) : StageIdImpl(id, stageIdx);

        /// <summary>
        /// 直接给指定阶段下标下的 Tween 设置 ID。
        /// </summary>
        /// <param name="tweenId">要设置的 Tween ID。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="tweenIdx">Tween 下标。若为 -1，代表该阶段最后一个 Tween。</param>
        public Ani TweenId(string tweenId, StageRef stage = default, int tweenIdx = -1) => cantCompile ? LogCantCompile(nameof(TweenId)) : TweenIdImpl(stage, tweenId, tweenIdx);

#endregion

#region DestroyGoOnFinal

        /// <summary>
        /// 设置动画在结束时自动销毁 GameObject，并根据生命周期释放自身。
        /// <para/>
        /// 仅 <see cref="Lifetime.Owned"/> 和 <see cref="Lifetime.OneShot"/> 支持。
        /// <para/>
        /// 注意：当 <see cref="Lifetime.Owned"/> 设置后，会在动画末尾同步 Release 归还对象池。
        /// </summary>
        /// <param name="destroy">是否启用自动销毁。默认 true。</param>
        public Ani DestroyGoOnFinal(bool destroy = true) => cantCompile ? LogCantCompile(nameof(DestroyGoOnFinal)) : DestroyGoOnFinalAndSet(destroy);

        /// <summary>
        /// 当前 Ani 是否在结束时自动销毁 GameObject。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="DestroyGoOnFinal"/>。
        /// 仅 <see cref="Lifetime.Owned"/> 和 <see cref="Lifetime.OneShot"/> 支持。
        /// </summary>
        public bool destroyGoOnFinal { get => core.destroyGoOnFinal; set => DestroyGoOnFinal(value); }

#endregion

        // 当场景加载时每个Ani的行为时：

#region OnSceneLoaded

        /// <summary>
        /// 设置当前 Ani 在场景加载后的处理行为。可以处理任意元素生命周期类型。
        /// </summary>
        /// <param name="behavior">场景加载后的处理行为。默认 <see cref="Behavior.Dispose"/>。</param>
        public Ani OnSceneLoaded(Behavior behavior = Behavior.Dispose) => cantCompile ? LogCantCompile(nameof(OnSceneLoaded)) : OnSceneLoadedAndSet(behavior);

        /// <summary>
        /// 当前 Ani 在场景加载后的处理行为。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="OnSceneLoaded(Behavior)"/>。
        /// </summary>
        public Behavior Behavior { get => core.cold.config.behavior; set => OnSceneLoaded(value); }

#endregion

#region OnGoEnable

        /// <summary>
        /// 设置当前 Ani 在宿主 GameObject 触发 OnEnable 时的行为。
        /// <para/>
        /// 如果 <paramref name="op"/> 为 <see cref="EnableOp.None"/>，
        /// 则会移除原先注册的操作。
        /// 注意：<see cref="Lifetime.Pool"/>  生命周期不支持此操作。
        /// </summary>
        /// <param name="op">启用时的处理行为。</param>
        /// <param name="go">可选的游戏对象 go，等价于调用 <see cref="Go"/>。</param>
        public Ani OnGoEnable(EnableOp op, GameObject go = null) => cantCompile ? LogCantCompile(nameof(OnGoEnable)) : OnGoEnableAndSet(op, go);

        /// <summary>
        /// 当前 Ani 在宿主 GameObject 触发 OnEnable 时的行为。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="OnGoEnable(EnableOp)"/>。
        /// </summary>
        public EnableOp enableOp { get => core.enableOp; set => OnGoEnable(value); }

#endregion

#region OnGoDisable

        /// <summary>
        /// 设置当前 Ani 在宿主 GameObject 触发 OnDisable 时的行为。
        /// <para/>
        /// 如果 <paramref name="op"/> 为 <see cref="DisableOp.None"/>，
        /// 则会移除原先注册的操作。
        /// 注意：<see cref="Lifetime.Pool"/>  生命周期不支持此操作。
        /// </summary>
        /// <param name="op">禁用时的处理行为。</param>
        /// <param name="go">可选的游戏对象 go，等价于调用 <see cref="Go"/>。</param>
        public Ani OnGoDisable(DisableOp op, GameObject go = null) => cantCompile ? LogCantCompile(nameof(OnGoDisable)) : OnGoDisableAndSet(op, go);

        /// <summary>
        /// 当前 Ani 在宿主 GameObject 触发 OnDisable 时的行为。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="OnGoDisable(DisableOp)"/>。
        /// </summary>
        public DisableOp disableOp { get => core.disableOp; set => OnGoDisable(value); }

#endregion

#region OnGoDestroy

        /// <summary>
        /// 设置当前 Ani 在宿主 GameObject 销毁时的行为。
        /// <para/>
        /// 如果 <paramref name="op"/> 为 <see cref="DestroyOp.None"/>，
        /// 则会移除原先注册的操作。
        /// 注意：<see cref="Lifetime.Pool"/>  生命周期不支持此操作。
        /// </summary>
        /// <param name="op">销毁时的处理行为。默认 <see cref="DestroyOp.Dispose"/>。</param>
        /// <param name="go">可选的游戏对象 go，等价于调用 <see cref="Go"/>。</param>
        public Ani OnGoDestroy(DestroyOp op = DestroyOp.Dispose, GameObject go = null) => cantCompile ? LogCantCompile(nameof(OnGoDestroy)) : OnGoDestroyAndSet(op, go);

        /// <summary>
        /// 当前 Ani 在宿主 GameObject 销毁时的行为。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="OnGoDestroy(DestroyOp)"/>。
        /// </summary>
        public DestroyOp destroyOp { get => core.destroyOp; set => OnGoDestroy(value); }

#endregion

        // 对于mono脚本通用的设置是：

#region MonoSettings

        /// <summary>
        /// 一次性应用 MonoBehaviour 组件的常用设置：
        /// 设置调试名、分组，以及是否跟随 GameObject 销毁而释放。
        /// </summary>
        /// <param name="monoName">MonoBehaviour 名字，用于生成调试名。</param>
        /// <param name="advanced">Mono设置的高级选项。</param>
        /// <param name="go">可选的游戏对象 go，等价于调用 <see cref="Go"/>。</param>
        public Ani MonoSettings(string monoName, MonoAdvanced advanced, GameObject go = null) =>
            cantCompile ? LogCantCompile(nameof(MonoSettings)) : MonoSettingsAndSet(monoName, advanced, go);

#endregion

#region CfgIf

        /// <summary>
        /// 满足条件后调用configs生效配置，一般用于选项性配置某些Ani的设置。
        /// 比如这里的需要选择性设置From：
        /// <code>
        /// ani.ScaleTo(target).TryConfig(setFrom, static c => c.ani.From(c.arg), from);
        /// </code>
        /// </summary>
        public Ani CfgIf<T>(bool cond, AniFunc<T> configs, T arg) => cantCompile ? LogCantCompile(nameof(CfgIf)) : CfgIfImpl(cond, configs, arg);

        /// <summary>
        /// 无参的 Cfg 版：
        /// </summary>
        public Ani CfgIf(bool cond, Func<Ani, Ani> configs) => cantCompile ? LogCantCompile(nameof(CfgIf)) : CfgIfImpl(cond, configs);

        /// <summary>
        /// TryCfg 直接设置版本，等价于 <code>.TryCfg(true, configs, arg)</code>：
        /// </summary>
        public Ani Cfg<T>(AniFunc<T> configs, T arg) => CfgIf(true, configs, arg);

        /// <summary>
        /// TryCfg 直接设置版本，等价于 <code>.TryCfg(true, configs)</code>：
        /// </summary>
        public Ani Cfg(Func<Ani, Ani> configs) => CfgIf(true, configs);

#region CompileLock & Recompile

        /// <summary>
        /// 强制锁定 / 解锁编译。
        /// <para/>
        /// 语义分两层：
        /// <list type="bullet">
        /// <item>
        /// <b>非 Cache / Global</b>（Owned / OneShot / Pool / Chain）：
        /// 是否可编译<b>只取决于</b> <paramref name="locked"/>。
        /// <c>true</c> 禁止，<c>false</c> 允许。
        /// </item>
        /// <item>
        /// <b>Cache / Global</b>：
        /// 是否可编译取决于 <paramref name="locked"/> <b>和</b> 是否已启动（<c>started</c>）
        /// <b>和</b> <see cref="Recompilable"/>。
        /// <list type="bullet">
        /// <item>未启动：只看 <paramref name="locked"/>。</item>
        /// <item>
        /// 已启动：即使 <paramref name="locked"/> 为 <c>false</c> 也<b>不能编译</b>
        /// （<c>started</c> 锁定），必须配合 <see cref="Recompilable"/> 作用域才能临时解锁。
        /// </item>
        /// <item>
        /// <paramref name="locked"/> 为 <c>true</c> 时<b>优先级最高</b>，
        /// <see cref="Recompilable"/> 也无法绕过。
        /// </item>
        /// </list>
        /// </item>
        /// </list>
        /// 换句话说：<c>UnlockCompile()</c> 对<b>已启动的 Cache / Global 无效</b>，
        /// 它们需要 <see cref="Recompilable"/> 才能临时改配置。
        /// </summary>
        /// <param name="locked">是否锁定编译。默认 <c>true</c>。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani CompileLock(bool locked = true)
        {
            if (isExpired) return LogExpired(nameof(CompileLock));

            core.compileLock = locked;
            return this;
        }

        /// <summary>
        /// 当前是否被 <see cref="CompileLock(bool)"/> 强制锁住编译。
        /// <para/>
        /// 注意：<c>compileLocked = false</c> <b>不代表一定能编译</b>。
        /// 对已启动的 <c>Cache</c> / <c>Global</c>，<c>started</c> 仍会锁定，
        /// 需要 <see cref="Recompilable"/> 才能临时解锁。
        /// </summary>
        public bool compileLock { get => core.compileLock; set => CompileLock(value); }

        /// <summary>
        /// 临时允许重新编译，并在指定作用域内执行配置。
        /// 默认情况下，Cache 和 Global 在编译后不允许再次修改配置。
        /// <para/>
        /// 使用示例：
        /// <code>
        /// cacheAni.Recompile(a =>
        /// {
        ///     a.Delay(2f);
        ///     a.MoveTo(target);
        /// });
        /// </code>
        /// 过了这个方法后会自动恢复锁定。
        /// </summary>
        /// <param name="config">在解锁期间执行的配置。</param>
        public Ani Recompile(Action<Ani> config) => isExpired ? LogExpired(nameof(Recompile)) : RecompileImpl(config);

        /// <summary>
        /// 临时允许重新编译，并在指定作用域内执行带参数的配置。
        /// <para/>
        /// 与 <see cref="Recompile(Action{Ani})"/> 相同，只是 <paramref name="config"/> 额外接收 <paramref name="arg"/>，
        /// 避免用闭包捕获外部变量。
        /// </summary>
        /// <typeparam name="T">参数类型。</typeparam>
        /// <param name="config">在解锁期间执行的配置，接收当前 Ani 和 <paramref name="arg"/>。</param>
        /// <param name="arg">传给 <paramref name="config"/> 的额外参数。</param>
        public Ani Recompile<T>(Action<Ani, T> config, T arg) => isExpired ? LogExpired(nameof(Recompile)) : RecompileImpl(config, arg);

        /// <summary>
        /// 获得一个临时的重编译作用域。
        /// 在这个作用域内，Cache / Global 类型的 Ani 可以再次修改配置。
        /// <para/>
        /// 使用示例：
        /// <code>
        /// using (ani.RecompileScope())
        /// {
        ///     ani.Delay(2f);
        ///     ani.MoveTo(target);
        /// }
        /// </code>
        /// </summary>
        public Recompilable RecompileScope() => new(this);

        /// <summary>
        /// 临时允许重新编译的 RAII 作用域。类似于 Recompile，只是内部少一点检查
        /// <para/>
        /// 构造时把 <c>recompilable</c> 设为 true，
        /// 离开 using 作用域时自动恢复为 false。
        /// <para/>
        /// 使用示例：
        /// <code>
        /// using (new Recompilable(cacheAni))
        /// {
        ///     cacheAni.Delay(2f);
        ///     cacheAni.MoveTo(target);
        /// }
        /// </code>
        /// </summary>
        public readonly struct Recompilable : IDisposable
        {
            readonly Ani ani;

            /// <summary>
            /// 构造时立即解锁，允许重新编译。
            /// </summary>
            /// <param name="ani">目标 Ani。</param>
            public Recompilable(Ani ani)
            {
                this.ani = ani;

                if (ani.isExpired)
                {
                    ani.LogExpired(nameof(Recompilable));
                    return;
                }

                ani.core.recompilable = true;
            }

            /// <summary>
            /// 离开作用域时恢复锁定。
            /// </summary>
            public void Dispose()
            {
                if (!ani.isExpired) ani.core.recompilable = false;
            }
        }

#endregion

#endregion
    }

    /// <summary>
    /// <b>扩展 Tween 的复用上下文（哑容器）</b>。
    /// <para/>
    /// EasyAni 的扩展 Tween（形状轨迹、Custom 插值等）在运行时需要携带一批参数（中心点、半径、目标组件、
    /// 弧长表等）。如果直接用闭包捕获这些参数，每次创建 Tween 都会产生一次闭包分配；高频创建时会造成
    /// GC 压力。<see cref="Ctx"/> 就是用来替代闭包的「可复用参数容器」：
    /// 用户或库把参数写进 <see cref="Ctx"/> 的字段，Tween 的 setter/getter 只持有 <see cref="Ctx"/> 引用，
    /// 运行时从字段读取，从而做到<b>创建时零闭包、运行时零分配</b>。
    /// <para/>
    /// <b>它是「哑容器」：</b>字段本身没有固定业务含义，只是按类型分组的编号槽位。
    /// 同一个 <c>v1</c> 在 <c>Circle</c> 里可能是圆心、在 <c>Arc</c> 里可能是中心点、在自定义 Tween 里
    /// 可能是任意向量——语义由使用方约定，容器不解释。字段名取短名（<c>v1</c> / <c>f1</c> / <c>o1</c>）
    /// 是为了链式调用紧凑、补全列表好扫；具体含义请看你所用 Tween 的文档或源码。
    /// <para/>
    /// <b>生命周期：</b>
    /// <list type="bullet">
    /// <item>通过 <see cref="Ani.ctx"/> / <see cref="Ani.ctx2"/> / <see cref="Ani.SpawnCtx"/> 从 Ani 领取；</item>
    /// <item>随所属 Ani 结束（Stop / Complete / Dispose）自动归还对象池，<b>用户无需手动归还</b>；</item>
    /// <item>归还时会自动 <see cref="Reset"/>（清空所有字段，含引用槽置 <c>null</c>），因此下次领取到的
    /// <see cref="Ctx"/> 字段已是默认值；</item>
    /// <item>归还后该对象可能被复用给别的 Ani，<b>不可再访问</b>（属未定义行为）。</item>
    /// </list>
    /// </summary>
    public sealed partial class Ctx
    {
        /// <summary>Ani 槽：用于在 Ctx 中携带 Ani 引用（避免装箱 Ani）。</summary>
        public Ani a1, a2, a3, a4, a5, a6;

        /// <summary>Group 槽：用于在 Ctx 中携带 Group 结构体。</summary>
        public Group g1, g2, g3, g4, g5, g6;

        /// <summary>引用槽：目标组件、弧长表、Spline 数据等引用类型（存引用不装箱）。</summary>
        public object o1, o2, o3, o4, o5, o6, o7, o8;

        /// <summary>向量槽（3D）：中心点、轴、位置、法线等。</summary>
        public Vector3 v1, v2, v3, v4, v5, v6, v7, v8;

        /// <summary>向量槽（2D）：UV、屏幕坐标、平面参数等。</summary>
        public Vector2 v2_1, v2_2, v2_3, v2_4, v2_5, v2_6;

        /// <summary>向量槽（4D）：齐次坐标、四元数分量、RGBA 等。</summary>
        public Vector4 v4_1, v4_2, v4_3, v4_4, v4_5, v4_6;

        /// <summary>四元数槽：旋转、朝向等。</summary>
        public Quaternion q1, q2, q3, q4, q5, q6;

        /// <summary>矩形槽：UI Rect、区域范围等。</summary>
        public Rect r1, r2, r3, r4, r5, r6;

        /// <summary>颜色槽：颜色插值、RGBA 参数等。</summary>
        public Color c1, c2, c3, c4, c5, c6;

        /// <summary>颜色32槽：低精度颜色、顶点色等（省内存）。</summary>
        public Color32 c32_1, c32_2, c32_3, c32_4, c32_5, c32_6;

        /// <summary>浮点槽：半径、起止角、圈数、旋转角等数值参数。</summary>
        public float f1, f2, f3, f4, f5, f6, f7, f8;

        /// <summary>双精度浮点槽：高精度数值参数。</summary>
        public double d1, d2, d3, d4, d5, d6;

        /// <summary>整数槽：齿数、采样数、下标、ID 等整数参数。</summary>
        public int i1, i2, i3, i4, i5, i6;

        /// <summary>长整数槽：大整数、时间戳、ID 等。</summary>
        public long l1, l2, l3, l4, l5, l6;

        /// <summary>布尔槽：顺时针、局部坐标、useArcTable 等开关标记。</summary>
        public bool b1, b2, b3, b4, b5, b6;

        /// <summary>字节槽：平面枚举、备用枚举等小整数标记。</summary>
        public byte bt1, bt2, bt3, bt4, bt5, bt6;

        /// <summary>第 1 个 Ctrl 槽：a1 有效取 a1，否则 g1。</summary>
        public Ctrl ct1 => !a1.isNull ? a1 : g1;

        /// <summary>第 2 个 Ctrl 槽：a2 有效取 a2，否则 g2。</summary>
        public Ctrl ct2 => !a2.isNull ? a2 : g2;

        /// <summary>第 3 个 Ctrl 槽：a3 有效取 a3，否则 g3。</summary>
        public Ctrl ct3 => !a3.isNull ? a3 : g3;

        /// <summary>第 4 个 Ctrl 槽：a4 有效取 a4，否则 g4。</summary>
        public Ctrl ct4 => !a4.isNull ? a4 : g4;

        /// <summary>第 5 个 Ctrl 槽：a5 有效取 a5，否则 g5。</summary>
        public Ctrl ct5 => !a5.isNull ? a5 : g5;

        /// <summary>第 6 个 Ctrl 槽：a6 有效取 a6，否则 g6。</summary>
        public Ctrl ct6 => !a6.isNull ? a6 : g6;

        /// <summary>
        /// 获得时绑定的 Ani 是？
        /// </summary>
        public Ctrl ctrl { get; private set; }

        /// <summary>
        /// 获得时绑定的 Ani 是？从 ctrl 字段获取：
        /// </summary>
        public Ani ani => ctrl.ani;

        /// <summary>
        /// 获得时绑定的 Group 是？从 ctrl 字段获取：
        /// </summary>
        public Group group => ctrl.group;

        /// <summary>默认无参构造（对象池要求）。</summary>
        public Ctx()
        {
        }

        /// <summary>
        /// 清空所有数据字段（<b>不影响对象池归属</b>）。默认不清空，
        /// 通过 <see cref="EasyAni.ctxClearOnReset"/> 设置。
        /// <para/>归还时会<b>自动调用</b>本方法（引用槽置 <c>null</c> 帮助 GC，值类型槽清零）；
        /// 也可在领取后手动调用，确保字段是干净初值。
        /// </summary>
        public void Reset()
        {
            if (!EasyAni.ctxClearOnReset) return;

            a1 = a2 = a3 = a4 = a5 = a6 = default;
            g1 = g2 = g3 = g4 = g5 = g6 = default;
            o1 = o2 = o3 = o4 = o5 = o6 = o7 = o8 = null;

            v1 = v2 = v3 = v4 = v5 = v6 = v7 = v8 = default;
            v2_1 = v2_2 = v2_3 = v2_4 = v2_5 = v2_6 = default;
            v4_1 = v4_2 = v4_3 = v4_4 = v4_5 = v4_6 = default;
            q1 = q2 = q3 = q4 = q5 = q6 = default;
            r1 = r2 = r3 = r4 = r5 = r6 = default;
            c1 = c2 = c3 = c4 = c5 = c6 = default;
            c32_1 = c32_2 = c32_3 = c32_4 = c32_5 = c32_6 = default;

            f1 = f2 = f3 = f4 = f5 = f6 = f7 = f8 = 0;
            d1 = d2 = d3 = d4 = d5 = d6 = 0;
            i1 = i2 = i3 = i4 = i5 = i6 = 0;
            l1 = l2 = l3 = l4 = l5 = l6 = 0;

            b1 = b2 = b3 = b4 = b5 = b6 = false;
            bt1 = bt2 = bt3 = bt4 = bt5 = bt6 = 0;
        }

        /// <summary>设置第 1 个 Ctrl 槽（Ani 写 a1，Group 写 g1）。</summary>
        public Ctx Ct1(Ctrl ctrl)
        {
            switch (ctrl.type)
            {
                case CtrlType.Ani: a1 = ctrl.ani; break;
                case CtrlType.Group: g1 = ctrl.group; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }
        
        // @formatter:off
        /// <summary>设置第 2 个 Ctrl 槽（Ani 写 a2，Group 写 g2）。</summary>
        public Ctx Ct2(Ctrl ctrl)
        {
            switch (ctrl.type)
            {
                case CtrlType.Ani: a2 = ctrl.ani; break;
                case CtrlType.Group: g2 = ctrl.group; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary>设置第 3 个 Ctrl 槽（Ani 写 a3，Group 写 g3）。</summary>
        public Ctx Ct3(Ctrl ctrl)
        {
            switch (ctrl.type)
            {
                case CtrlType.Ani: a3 = ctrl.ani; break;
                case CtrlType.Group: g3 = ctrl.group; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary>设置第 4 个 Ctrl 槽（Ani 写 a4，Group 写 g4）。</summary>
        public Ctx Ct4(Ctrl ctrl)
        {
            switch (ctrl.type)
            {
                case CtrlType.Ani: a4 = ctrl.ani; break;
                case CtrlType.Group: g4 = ctrl.group; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary>设置第 5 个 Ctrl 槽（Ani 写 a5，Group 写 g5）。</summary>
        public Ctx Ct5(Ctrl ctrl)
        {
            switch (ctrl.type)
            {
                case CtrlType.Ani: a5 = ctrl.ani; break;
                case CtrlType.Group: g5 = ctrl.group; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary>设置第 6 个 Ctrl 槽（Ani 写 a6，Group 写 g6）。</summary>
        public Ctx Ct6(Ctrl ctrl)
        {
            switch (ctrl.type)
            {
                case CtrlType.Ani: a6 = ctrl.ani; break;
                case CtrlType.Group: g6 = ctrl.group; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        
        /// <summary>设置 <see cref="a1"/> 并返回自身。</summary>
        public Ctx A1(Ani value) { a1 = value; return this; }
        /// <summary>设置 <see cref="a2"/> 并返回自身。</summary>
        public Ctx A2(Ani value) { a2 = value; return this; }
        /// <summary>设置 <see cref="a3"/> 并返回自身。</summary>
        public Ctx A3(Ani value) { a3 = value; return this; }
        /// <summary>设置 <see cref="a4"/> 并返回自身。</summary>
        public Ctx A4(Ani value) { a4 = value; return this; }
        /// <summary>设置 <see cref="a5"/> 并返回自身。</summary>
        public Ctx A5(Ani value) { a5 = value; return this; }
        /// <summary>设置 <see cref="a6"/> 并返回自身。</summary>
        public Ctx A6(Ani value) { a6 = value; return this; }
        
       /// <summary>设置 <see cref="g1"/> 并返回自身。</summary>
        public Ctx G1(Group value) { g1 = value; return this; }
        /// <summary>设置 <see cref="g2"/> 并返回自身。</summary>
        public Ctx G2(Group value) { g2 = value; return this; }
        /// <summary>设置 <see cref="g3"/> 并返回自身。</summary>
        public Ctx G3(Group value) { g3 = value; return this; }
        /// <summary>设置 <see cref="g4"/> 并返回自身。</summary>
        public Ctx G4(Group value) { g4 = value; return this; }
        /// <summary>设置 <see cref="g5"/> 并返回自身。</summary>
        public Ctx G5(Group value) { g5 = value; return this; }
        /// <summary>设置 <see cref="g6"/> 并返回自身。</summary>
        public Ctx G6(Group value) { g6 = value; return this; } 
        
        /// <summary>设置 <see cref="o1"/> 并返回自身。</summary>
        public Ctx O1(object value) { o1 = value; return this; }
        /// <summary>设置 <see cref="o2"/> 并返回自身。</summary>
        public Ctx O2(object value) { o2 = value; return this; }
        /// <summary>设置 <see cref="o3"/> 并返回自身。</summary>
        public Ctx O3(object value) { o3 = value; return this; }
        /// <summary>设置 <see cref="o4"/> 并返回自身。</summary>
        public Ctx O4(object value) { o4 = value; return this; }
        /// <summary>设置 <see cref="o5"/> 并返回自身。</summary>
        public Ctx O5(object value) { o5 = value; return this; }
        /// <summary>设置 <see cref="o6"/> 并返回自身。</summary>
        public Ctx O6(object value) { o6 = value; return this; }
        /// <summary>设置 <see cref="o7"/> 并返回自身。</summary>
        public Ctx O7(object value) { o7 = value; return this; }
        /// <summary>设置 <see cref="o8"/> 并返回自身。</summary>
        public Ctx O8(object value) { o8 = value; return this; }

        /// <summary>设置 <see cref="v1"/> 并返回自身。</summary>
        public Ctx V1(Vector3 value) { v1 = value; return this; }
        /// <summary>设置 <see cref="v2"/> 并返回自身。</summary>
        public Ctx V2(Vector3 value) { v2 = value; return this; }
        /// <summary>设置 <see cref="v3"/> 并返回自身。</summary>
        public Ctx V3(Vector3 value) { v3 = value; return this; }
        /// <summary>设置 <see cref="v4"/> 并返回自身。</summary>
        public Ctx V4(Vector3 value) { v4 = value; return this; }
        /// <summary>设置 <see cref="v5"/> 并返回自身。</summary>
        public Ctx V5(Vector3 value) { v5 = value; return this; }
        /// <summary>设置 <see cref="v6"/> 并返回自身。</summary>
        public Ctx V6(Vector3 value) { v6 = value; return this; }
        /// <summary>设置 <see cref="v7"/> 并返回自身。</summary>
        public Ctx V7(Vector3 value) { v7 = value; return this; }
        /// <summary>设置 <see cref="v8"/> 并返回自身。</summary>
        public Ctx V8(Vector3 value) { v8 = value; return this; }

        /// <summary>设置 <see cref="v2_1"/> 并返回自身。</summary>
        public Ctx V2_1(Vector2 value) { v2_1 = value; return this; }
        /// <summary>设置 <see cref="v2_2"/> 并返回自身。</summary>
        public Ctx V2_2(Vector2 value) { v2_2 = value; return this; }
        /// <summary>设置 <see cref="v2_3"/> 并返回自身。</summary>
        public Ctx V2_3(Vector2 value) { v2_3 = value; return this; }
        /// <summary>设置 <see cref="v2_4"/> 并返回自身。</summary>
        public Ctx V2_4(Vector2 value) { v2_4 = value; return this; }
        /// <summary>设置 <see cref="v2_5"/> 并返回自身。</summary>
        public Ctx V2_5(Vector2 value) { v2_5 = value; return this; }
        /// <summary>设置 <see cref="v2_6"/> 并返回自身。</summary>
        public Ctx V2_6(Vector2 value) { v2_6 = value; return this; }

        /// <summary>设置 <see cref="v4_1"/> 并返回自身。</summary>
        public Ctx V4_1(Vector4 value) { v4_1 = value; return this; }
        /// <summary>设置 <see cref="v4_2"/> 并返回自身。</summary>
        public Ctx V4_2(Vector4 value) { v4_2 = value; return this; }
        /// <summary>设置 <see cref="v4_3"/> 并返回自身。</summary>
        public Ctx V4_3(Vector4 value) { v4_3 = value; return this; }
        /// <summary>设置 <see cref="v4_4"/> 并返回自身。</summary>
        public Ctx V4_4(Vector4 value) { v4_4 = value; return this; }
        /// <summary>设置 <see cref="v4_5"/> 并返回自身。</summary>
        public Ctx V4_5(Vector4 value) { v4_5 = value; return this; }
        /// <summary>设置 <see cref="v4_6"/> 并返回自身。</summary>
        public Ctx V4_6(Vector4 value) { v4_6 = value; return this; }

        /// <summary>设置 <see cref="q1"/> 并返回自身。</summary>
        public Ctx Q1(Quaternion value) { q1 = value; return this; }
        /// <summary>设置 <see cref="q2"/> 并返回自身。</summary>
        public Ctx Q2(Quaternion value) { q2 = value; return this; }
        /// <summary>设置 <see cref="q3"/> 并返回自身。</summary>
        public Ctx Q3(Quaternion value) { q3 = value; return this; }
        /// <summary>设置 <see cref="q4"/> 并返回自身。</summary>
        public Ctx Q4(Quaternion value) { q4 = value; return this; }
        /// <summary>设置 <see cref="q5"/> 并返回自身。</summary>
        public Ctx Q5(Quaternion value) { q5 = value; return this; }
        /// <summary>设置 <see cref="q6"/> 并返回自身。</summary>
        public Ctx Q6(Quaternion value) { q6 = value; return this; }

        /// <summary>设置 <see cref="r1"/> 并返回自身。</summary>
        public Ctx R1(Rect value) { r1 = value; return this; }
        /// <summary>设置 <see cref="r2"/> 并返回自身。</summary>
        public Ctx R2(Rect value) { r2 = value; return this; }
        /// <summary>设置 <see cref="r3"/> 并返回自身。</summary>
        public Ctx R3(Rect value) { r3 = value; return this; }
        /// <summary>设置 <see cref="r4"/> 并返回自身。</summary>
        public Ctx R4(Rect value) { r4 = value; return this; }
        /// <summary>设置 <see cref="r5"/> 并返回自身。</summary>
        public Ctx R5(Rect value) { r5 = value; return this; }
        /// <summary>设置 <see cref="r6"/> 并返回自身。</summary>
        public Ctx R6(Rect value) { r6 = value; return this; }

        /// <summary>设置 <see cref="c1"/> 并返回自身。</summary>
        public Ctx C1(Color value) { c1 = value; return this; }
        /// <summary>设置 <see cref="c2"/> 并返回自身。</summary>
        public Ctx C2(Color value) { c2 = value; return this; }
        /// <summary>设置 <see cref="c3"/> 并返回自身。</summary>
        public Ctx C3(Color value) { c3 = value; return this; }
        /// <summary>设置 <see cref="c4"/> 并返回自身。</summary>
        public Ctx C4(Color value) { c4 = value; return this; }
        /// <summary>设置 <see cref="c5"/> 并返回自身。</summary>
        public Ctx C5(Color value) { c5 = value; return this; }
        /// <summary>设置 <see cref="c6"/> 并返回自身。</summary>
        public Ctx C6(Color value) { c6 = value; return this; }

        /// <summary>设置 <see cref="c32_1"/> 并返回自身。</summary>
        public Ctx C32_1(Color32 value) { c32_1 = value; return this; }
        /// <summary>设置 <see cref="c32_2"/> 并返回自身。</summary>
        public Ctx C32_2(Color32 value) { c32_2 = value; return this; }
        /// <summary>设置 <see cref="c32_3"/> 并返回自身。</summary>
        public Ctx C32_3(Color32 value) { c32_3 = value; return this; }
        /// <summary>设置 <see cref="c32_4"/> 并返回自身。</summary>
        public Ctx C32_4(Color32 value) { c32_4 = value; return this; }
        /// <summary>设置 <see cref="c32_5"/> 并返回自身。</summary>
        public Ctx C32_5(Color32 value) { c32_5 = value; return this; }
        /// <summary>设置 <see cref="c32_6"/> 并返回自身。</summary>
        public Ctx C32_6(Color32 value) { c32_6 = value; return this; }

        /// <summary>设置 <see cref="f1"/> 并返回自身。</summary>
        public Ctx F1(float value) { f1 = value; return this; }
        /// <summary>设置 <see cref="f2"/> 并返回自身。</summary>
        public Ctx F2(float value) { f2 = value; return this; }
        /// <summary>设置 <see cref="f3"/> 并返回自身。</summary>
        public Ctx F3(float value) { f3 = value; return this; }
        /// <summary>设置 <see cref="f4"/> 并返回自身。</summary>
        public Ctx F4(float value) { f4 = value; return this; }
        /// <summary>设置 <see cref="f5"/> 并返回自身。</summary>
        public Ctx F5(float value) { f5 = value; return this; }
        /// <summary>设置 <see cref="f6"/> 并返回自身。</summary>
        public Ctx F6(float value) { f6 = value; return this; }
        /// <summary>设置 <see cref="f7"/> 并返回自身。</summary>
        public Ctx F7(float value) { f7 = value; return this; }
        /// <summary>设置 <see cref="f8"/> 并返回自身。</summary>
        public Ctx F8(float value) { f8 = value; return this; }

        /// <summary>设置 <see cref="d1"/> 并返回自身。</summary>
        public Ctx D1(double value) { d1 = value; return this; }
        /// <summary>设置 <see cref="d2"/> 并返回自身。</summary>
        public Ctx D2(double value) { d2 = value; return this; }
        /// <summary>设置 <see cref="d3"/> 并返回自身。</summary>
        public Ctx D3(double value) { d3 = value; return this; }
        /// <summary>设置 <see cref="d4"/> 并返回自身。</summary>
        public Ctx D4(double value) { d4 = value; return this; }
        /// <summary>设置 <see cref="d5"/> 并返回自身。</summary>
        public Ctx D5(double value) { d5 = value; return this; }
        /// <summary>设置 <see cref="d6"/> 并返回自身。</summary>
        public Ctx D6(double value) { d6 = value; return this; }

        /// <summary>设置 <see cref="i1"/> 并返回自身。</summary>
        public Ctx I1(int value) { i1 = value; return this; }
        /// <summary>设置 <see cref="i2"/> 并返回自身。</summary>
        public Ctx I2(int value) { i2 = value; return this; }
        /// <summary>设置 <see cref="i3"/> 并返回自身。</summary>
        public Ctx I3(int value) { i3 = value; return this; }
        /// <summary>设置 <see cref="i4"/> 并返回自身。</summary>
        public Ctx I4(int value) { i4 = value; return this; }
        /// <summary>设置 <see cref="i5"/> 并返回自身。</summary>
        public Ctx I5(int value) { i5 = value; return this; }
        /// <summary>设置 <see cref="i6"/> 并返回自身。</summary>
        public Ctx I6(int value) { i6 = value; return this; }

        /// <summary>设置 <see cref="l1"/> 并返回自身。</summary>
        public Ctx L1(long value) { l1 = value; return this; }
        /// <summary>设置 <see cref="l2"/> 并返回自身。</summary>
        public Ctx L2(long value) { l2 = value; return this; }
        /// <summary>设置 <see cref="l3"/> 并返回自身。</summary>
        public Ctx L3(long value) { l3 = value; return this; }
        /// <summary>设置 <see cref="l4"/> 并返回自身。</summary>
        public Ctx L4(long value) { l4 = value; return this; }
        /// <summary>设置 <see cref="l5"/> 并返回自身。</summary>
        public Ctx L5(long value) { l5 = value; return this; }
        /// <summary>设置 <see cref="l6"/> 并返回自身。</summary>
        public Ctx L6(long value) { l6 = value; return this; }

        /// <summary>设置 <see cref="b1"/> 并返回自身。</summary>
        public Ctx B1(bool value) { b1 = value; return this; }
        /// <summary>设置 <see cref="b2"/> 并返回自身。</summary>
        public Ctx B2(bool value) { b2 = value; return this; }
        /// <summary>设置 <see cref="b3"/> 并返回自身。</summary>
        public Ctx B3(bool value) { b3 = value; return this; }
        /// <summary>设置 <see cref="b4"/> 并返回自身。</summary>
        public Ctx B4(bool value) { b4 = value; return this; }
        /// <summary>设置 <see cref="b5"/> 并返回自身。</summary>
        public Ctx B5(bool value) { b5 = value; return this; }
        /// <summary>设置 <see cref="b6"/> 并返回自身。</summary>
        public Ctx B6(bool value) { b6 = value; return this; }

        /// <summary>设置 <see cref="bt1"/> 并返回自身。</summary>
        public Ctx Bt1(byte value) { bt1 = value; return this; }
        /// <summary>设置 <see cref="bt2"/> 并返回自身。</summary>
        public Ctx Bt2(byte value) { bt2 = value; return this; }
        /// <summary>设置 <see cref="bt3"/> 并返回自身。</summary>
        public Ctx Bt3(byte value) { bt3 = value; return this; }
        /// <summary>设置 <see cref="bt4"/> 并返回自身。</summary>
        public Ctx Bt4(byte value) { bt4 = value; return this; }
        /// <summary>设置 <see cref="bt5"/> 并返回自身。</summary>
        public Ctx Bt5(byte value) { bt5 = value; return this; }
        /// <summary>设置 <see cref="bt6"/> 并返回自身。</summary>
        public Ctx Bt6(byte value) { bt6 = value; return this; }
        // @formatter:on

        /// <summary>批量设置 Ani 槽；未传的槽保持原值。</summary>
        public Ctx A(Ani? a1 = null, Ani? a2 = null, Ani? a3 = null,
            Ani? a4 = null, Ani? a5 = null, Ani? a6 = null)
        {
            if (a1.HasValue) this.a1 = a1.Value;
            if (a2.HasValue) this.a2 = a2.Value;
            if (a3.HasValue) this.a3 = a3.Value;
            if (a4.HasValue) this.a4 = a4.Value;
            if (a5.HasValue) this.a5 = a5.Value;
            if (a6.HasValue) this.a6 = a6.Value;
            return this;
        }

        /// <summary>批量设置引用槽；未传的槽保持原值。</summary>
        public Ctx O(object o1 = null, object o2 = null, object o3 = null, object o4 = null,
            object o5 = null, object o6 = null, object o7 = null, object o8 = null)
        {
            if (o1 != null) this.o1 = o1;
            if (o2 != null) this.o2 = o2;
            if (o3 != null) this.o3 = o3;
            if (o4 != null) this.o4 = o4;
            if (o5 != null) this.o5 = o5;
            if (o6 != null) this.o6 = o6;
            if (o7 != null) this.o7 = o7;
            if (o8 != null) this.o8 = o8;
            return this;
        }

        /// <summary>批量设置 Group 槽；未传的槽保持原值。</summary>
        public Ctx G(Group? g1 = null, Group? g2 = null, Group? g3 = null,
            Group? g4 = null, Group? g5 = null, Group? g6 = null)
        {
            if (g1.HasValue) this.g1 = g1.Value;
            if (g2.HasValue) this.g2 = g2.Value;
            if (g3.HasValue) this.g3 = g3.Value;
            if (g4.HasValue) this.g4 = g4.Value;
            if (g5.HasValue) this.g5 = g5.Value;
            if (g6.HasValue) this.g6 = g6.Value;
            return this;
        }

        /// <summary>批量设置 3D 向量槽；未传的槽保持原值。</summary>
        public Ctx V(Vector3? v1 = null, Vector3? v2 = null, Vector3? v3 = null, Vector3? v4 = null,
            Vector3? v5 = null, Vector3? v6 = null, Vector3? v7 = null, Vector3? v8 = null)
        {
            if (v1.HasValue) this.v1 = v1.Value;
            if (v2.HasValue) this.v2 = v2.Value;
            if (v3.HasValue) this.v3 = v3.Value;
            if (v4.HasValue) this.v4 = v4.Value;
            if (v5.HasValue) this.v5 = v5.Value;
            if (v6.HasValue) this.v6 = v6.Value;
            if (v7.HasValue) this.v7 = v7.Value;
            if (v8.HasValue) this.v8 = v8.Value;
            return this;
        }

        /// <summary>批量设置 2D 向量槽；未传的槽保持原值。</summary>
        public Ctx V2(Vector2? v1 = null, Vector2? v2 = null, Vector2? v3 = null,
            Vector2? v4 = null, Vector2? v5 = null, Vector2? v6 = null)
        {
            if (v1.HasValue) v2_1 = v1.Value;
            if (v2.HasValue) v2_2 = v2.Value;
            if (v3.HasValue) v2_3 = v3.Value;
            if (v4.HasValue) v2_4 = v4.Value;
            if (v5.HasValue) v2_5 = v5.Value;
            if (v6.HasValue) v2_6 = v6.Value;
            return this;
        }

        /// <summary>批量设置 4D 向量槽；未传的槽保持原值。</summary>
        public Ctx V4(Vector4? v1 = null, Vector4? v2 = null, Vector4? v3 = null,
            Vector4? v4 = null, Vector4? v5 = null, Vector4? v6 = null)
        {
            if (v1.HasValue) v4_1 = v1.Value;
            if (v2.HasValue) v4_2 = v2.Value;
            if (v3.HasValue) v4_3 = v3.Value;
            if (v4.HasValue) v4_4 = v4.Value;
            if (v5.HasValue) v4_5 = v5.Value;
            if (v6.HasValue) v4_6 = v6.Value;
            return this;
        }

        /// <summary>批量设置四元数槽；未传的槽保持原值。</summary>
        public Ctx Q(Quaternion? q1 = null, Quaternion? q2 = null, Quaternion? q3 = null,
            Quaternion? q4 = null, Quaternion? q5 = null, Quaternion? q6 = null)
        {
            if (q1.HasValue) this.q1 = q1.Value;
            if (q2.HasValue) this.q2 = q2.Value;
            if (q3.HasValue) this.q3 = q3.Value;
            if (q4.HasValue) this.q4 = q4.Value;
            if (q5.HasValue) this.q5 = q5.Value;
            if (q6.HasValue) this.q6 = q6.Value;
            return this;
        }

        /// <summary>批量设置矩形槽；未传的槽保持原值。</summary>
        public Ctx R(Rect? r1 = null, Rect? r2 = null, Rect? r3 = null,
            Rect? r4 = null, Rect? r5 = null, Rect? r6 = null)
        {
            if (r1.HasValue) this.r1 = r1.Value;
            if (r2.HasValue) this.r2 = r2.Value;
            if (r3.HasValue) this.r3 = r3.Value;
            if (r4.HasValue) this.r4 = r4.Value;
            if (r5.HasValue) this.r5 = r5.Value;
            if (r6.HasValue) this.r6 = r6.Value;
            return this;
        }

        /// <summary>批量设置颜色槽；未传的槽保持原值。</summary>
        public Ctx C(Color? c1 = null, Color? c2 = null, Color? c3 = null,
            Color? c4 = null, Color? c5 = null, Color? c6 = null)
        {
            if (c1.HasValue) this.c1 = c1.Value;
            if (c2.HasValue) this.c2 = c2.Value;
            if (c3.HasValue) this.c3 = c3.Value;
            if (c4.HasValue) this.c4 = c4.Value;
            if (c5.HasValue) this.c5 = c5.Value;
            if (c6.HasValue) this.c6 = c6.Value;
            return this;
        }

        /// <summary>批量设置颜色32槽；未传的槽保持原值。</summary>
        public Ctx C32(Color32? c1 = null, Color32? c2 = null, Color32? c3 = null,
            Color32? c4 = null, Color32? c5 = null, Color32? c6 = null)
        {
            if (c1.HasValue) c32_1 = c1.Value;
            if (c2.HasValue) c32_2 = c2.Value;
            if (c3.HasValue) c32_3 = c3.Value;
            if (c4.HasValue) c32_4 = c4.Value;
            if (c5.HasValue) c32_5 = c5.Value;
            if (c6.HasValue) c32_6 = c6.Value;
            return this;
        }

        /// <summary>批量设置浮点槽；未传的槽保持原值。</summary>
        public Ctx F(float? f1 = null, float? f2 = null, float? f3 = null, float? f4 = null,
            float? f5 = null, float? f6 = null, float? f7 = null, float? f8 = null)
        {
            if (f1.HasValue) this.f1 = f1.Value;
            if (f2.HasValue) this.f2 = f2.Value;
            if (f3.HasValue) this.f3 = f3.Value;
            if (f4.HasValue) this.f4 = f4.Value;
            if (f5.HasValue) this.f5 = f5.Value;
            if (f6.HasValue) this.f6 = f6.Value;
            if (f7.HasValue) this.f7 = f7.Value;
            if (f8.HasValue) this.f8 = f8.Value;
            return this;
        }

        /// <summary>批量设置双精度槽；未传的槽保持原值。</summary>
        public Ctx D(double? d1 = null, double? d2 = null, double? d3 = null,
            double? d4 = null, double? d5 = null, double? d6 = null)
        {
            if (d1.HasValue) this.d1 = d1.Value;
            if (d2.HasValue) this.d2 = d2.Value;
            if (d3.HasValue) this.d3 = d3.Value;
            if (d4.HasValue) this.d4 = d4.Value;
            if (d5.HasValue) this.d5 = d5.Value;
            if (d6.HasValue) this.d6 = d6.Value;
            return this;
        }

        /// <summary>批量设置整数槽；未传的槽保持原值。</summary>
        public Ctx I(int? i1 = null, int? i2 = null, int? i3 = null,
            int? i4 = null, int? i5 = null, int? i6 = null)
        {
            if (i1.HasValue) this.i1 = i1.Value;
            if (i2.HasValue) this.i2 = i2.Value;
            if (i3.HasValue) this.i3 = i3.Value;
            if (i4.HasValue) this.i4 = i4.Value;
            if (i5.HasValue) this.i5 = i5.Value;
            if (i6.HasValue) this.i6 = i6.Value;
            return this;
        }

        /// <summary>批量设置长整数槽；未传的槽保持原值。</summary>
        public Ctx L(long? l1 = null, long? l2 = null, long? l3 = null,
            long? l4 = null, long? l5 = null, long? l6 = null)
        {
            if (l1.HasValue) this.l1 = l1.Value;
            if (l2.HasValue) this.l2 = l2.Value;
            if (l3.HasValue) this.l3 = l3.Value;
            if (l4.HasValue) this.l4 = l4.Value;
            if (l5.HasValue) this.l5 = l5.Value;
            if (l6.HasValue) this.l6 = l6.Value;
            return this;
        }

        /// <summary>批量设置布尔槽；未传的槽保持原值。</summary>
        public Ctx B(bool? b1 = null, bool? b2 = null, bool? b3 = null,
            bool? b4 = null, bool? b5 = null, bool? b6 = null)
        {
            if (b1.HasValue) this.b1 = b1.Value;
            if (b2.HasValue) this.b2 = b2.Value;
            if (b3.HasValue) this.b3 = b3.Value;
            if (b4.HasValue) this.b4 = b4.Value;
            if (b5.HasValue) this.b5 = b5.Value;
            if (b6.HasValue) this.b6 = b6.Value;
            return this;
        }

        /// <summary>批量设置字节槽；未传的槽保持原值。</summary>
        public Ctx Bt(byte? bt1 = null, byte? bt2 = null, byte? bt3 = null,
            byte? bt4 = null, byte? bt5 = null, byte? bt6 = null)
        {
            if (bt1.HasValue) this.bt1 = bt1.Value;
            if (bt2.HasValue) this.bt2 = bt2.Value;
            if (bt3.HasValue) this.bt3 = bt3.Value;
            if (bt4.HasValue) this.bt4 = bt4.Value;
            if (bt5.HasValue) this.bt5 = bt5.Value;
            if (bt6.HasValue) this.bt6 = bt6.Value;
            return this;
        }
    }
}