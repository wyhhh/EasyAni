using UnityEngine;

namespace EasyAniLib
{
    /* Ani的动画播放暂停等常规控制（normal ctrl）：*/
    partial struct Ani
    {
#region 指令控制区：

#region Play

        /// <summary>
        /// 播放动画。如果有With元素，会同时尝试Play全部的With元素：
        /// </summary>
        /// <param name="restart">
        /// 如果正在播放，是否从头开始？如果正在暂停，是否重新开始？
        /// Restart 和 Resume 分别指在 Playing 和 Paused 时是否从头播放。
        /// </param>
        /// <param name="includeWiths">是否同步启动 withs 元素？</param>
        public Ani Play(Restart restart = Restart.Always, bool includeWiths = true) =>
            isExpired ? LogExpired(nameof(Play)) : PlayImpl(restart, includeWiths);

        /// <summary>
        /// 尝试播放：如果当前正在播放，则跳过；如果已经暂停了，
        /// 则重启。其他状态下正常播放。
        /// 等价于 Play(Restart.Never)。
        /// </summary>
        public Ani TryPlay(bool includeWiths = true) => Play(Restart.Never, includeWiths);

        /// <summary>
        /// 重新播放。等价于 <see cref="Play(Restart)"/> 使用默认参数。
        /// 如果有With元素，会同时尝试Play全部的With元素：
        /// </summary>
        public Ani Replay(bool includeWiths = true) => Play(includeWiths: includeWiths);

        /// <summary>
        /// 安全播放。能同时处理 null 的情况。如果有With元素，会同时尝试Play全部的With元素。
        /// *所有带 Safe 的版本都静默提示。
        /// </summary>
        public void SafePlay(Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayImpl(restart, includeWiths);
        }

        /// <summary>
        /// 安全尝试播放。能同时处理 null 的情况1。
        /// 等价于 <see cref="SafePlay(Restart)"/> 使用 <see cref="Restart.Never"/>。
        /// </summary>
        public void SafeTryPlay(bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayImpl(Restart.Never, includeWiths);
        }

        /// <summary>
        /// 按指定方向播放。forward 为 true 时等价于 <see cref="PlayForward"/>，
        /// 为 false 时等价于 <see cref="PlayBackward"/>。
        /// 用于方向来自变量的场景；方向固定时建议直接调用
        /// <see cref="PlayForward"/> 或 <see cref="PlayBackward"/>，可读性更好。
        /// 如果有 With 元素，会同时尝试按相同方向播放全部的 With 元素。
        /// </summary>
        /// <param name="forward">是否向前播放。true 向前，false 向后。</param>
        /// <param name="restart">重启策略。</param>
        /// <param name="includeWiths">是否包含 with 元素？</param>
        public Ani PlayDir(bool forward, Restart restart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(PlayDir)) : PlayForeOrBackImpl(restart, !forward, includeWiths);

        /// <summary>
        /// 保证向前播放。如果有With元素，会同时尝试PlayFore全部的With元素：
        /// </summary>
        /// <param name="restart">重启策略。</param>
        /// <param name="includeWiths">是否包含 with 元素？</param>
        public Ani PlayForward(Restart restart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(PlayForward)) : PlayForeOrBackImpl(restart, false, includeWiths);

        /// <summary>
        /// 保证向后播放。如果有With元素，会同时尝试PlayBack全部的With元素：
        /// </summary>
        /// <param name="restart">重启策略。</param>
        /// <param name="includeWiths">是否包含 with 元素？</param>
        public Ani PlayBackward(Restart restart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(PlayBackward)) : PlayForeOrBackImpl(restart, true, includeWiths);

        /// <summary>
        /// 按指定方向播放，若当前 Ani 为 Null 则直接返回。
        /// forward 为 true 时等价于 <see cref="SafePlayForward"/>，
        /// 为 false 时等价于 <see cref="SafePlayBackward"/>。
        /// 如果有 With 元素，会同时尝试按相同方向播放全部的 With 元素。
        /// </summary>
        /// <param name="forward">是否向前播放。true 向前，false 向后。</param>
        /// <param name="restart">重启策略。</param>
        /// <param name="includeWiths">是否包含 with 元素？</param>
        public void SafePlayDir(bool forward, Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayForeOrBackImpl(restart, !forward, includeWiths);
        }

        /// <summary>
        /// 安全向前播放。能同时处理 null 的情况。
        /// 等价于 <see cref="PlayForward"/>。
        /// </summary>
        /// <param name="restart">重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">是否包含 with 元素？</param>
        public void SafePlayForward(Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayForeOrBackImpl(restart, false, includeWiths);
        }

        /// <summary>
        /// 安全向后播放。能同时处理 null 的情况。
        /// 等价于 <see cref="PlayBackward"/>。
        /// </summary>
        /// <param name="restart">重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">是否包含 with 元素？</param>
        public void SafePlayBackward(Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayForeOrBackImpl(restart, true, includeWiths);
        }

        /// <summary>
        /// 以 Tween 语义播放动画。本质就是调用 TweenSet + Play。
        /// 此时为 OneShot 生命周期，TweenSet 基本等同于 OneShot
        /// 构造函数：
        /// </summary>
        public Ani Do(Restart restart = Restart.Always, bool includeWiths = true) => TweenSet().Play(restart, includeWiths);

        /// <summary>
        /// 以 Tween 语义播放动画的安全版本。本质就是调用 TweenSet + PlayDir。
        /// </summary>
        public void SafeDo(Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            TweenSetAndSet(true).PlayImpl(restart, includeWiths);
        }

#endregion

#region Pause

        /// <summary>
        /// 无限暂停。如果有With元素，会同时尝试Pause全部的With元素：
        /// </summary>
        public Ani Pause(bool includeWiths = true) => Pause(-1, false, includeWiths);

        /// <summary>
        /// 暂停一段时间。如果有With元素，会同时尝试Pause全部的With元素：
        /// </summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="repause">是否重新设置 Pause 属性？</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani Pause(float duration, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(Pause)) : PauseImpl(duration, default, repause, includeWiths);

        /// <summary>
        /// 暂停直到 Until 条件返回 true 时结束暂停。如果有With元素，会同时尝试Pause全部的With元素：
        /// </summary>
        /// <param name="until">暂停结束条件委托。</param>
        /// <param name="arg">传给 until 的参数。</param>
        /// <param name="repause">是否重新设置 Pause 属性？</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani Pause<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(Pause)) : PauseImpl(-1, CondCb.From(until, arg, nameof(Pause)), repause, includeWiths);

        /// <summary>
        /// Pause 的 object 参数版：
        /// </summary>
        public Ani Pause(AniCond until, bool repause = true, object arg = null, bool includeWiths = true) => isExpired ? LogExpired(nameof(Pause)) : PauseImpl(-1, CondCb.From(until, arg, nameof(Pause)), repause, includeWiths);

        /// <summary>
        /// 对 Pause 状态进行自动切换。如果有With元素，会同时尝试TogglePause全部的With元素：
        /// </summary>
        public Ani TogglePause(bool includeWiths = true) => isExpired ? LogExpired(nameof(TogglePause)) : TogglePauseImpl(includeWiths);

        /// <summary>
        /// 安全无限暂停。能同时处理 null 的情况。
        /// </summary>
        public void SafePause(bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseImpl(-1, default, false, includeWiths);
        }

        /// <summary>
        /// 安全暂停一段时间。能同时处理 null 的情况。
        /// </summary>
        public void SafePause(float duration, bool repause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseImpl(duration, default, repause, includeWiths);
        }

        /// <summary>
        /// 安全暂停直到 Until 条件返回 true。能同时处理 null 的情况。
        /// </summary>
        public void SafePause<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseImpl(-1, CondCb.From(until, arg, nameof(SafePause)), repause, includeWiths);
        }

        /// <summary>
        /// SafePause 的 object 参数版：
        /// </summary>
        public void SafePause(AniCond until, bool repause = true, object arg = null, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseImpl(-1, CondCb.From(until, arg, nameof(SafePause)), repause, includeWiths);
        }

        /// <summary>
        /// 安全切换 Pause 状态。能同时处理 null 的情况。
        /// 等价于 <see cref="TogglePause"/>。
        /// </summary>
        public void SafeTogglePause(bool includeWiths = true)
        {
            if (isInvalid) return;

            TogglePauseImpl(includeWiths);
        }

#endregion

#region Resume

        /// <summary>
        /// 恢复播放。仅在Pause状态生效。如果有With元素，会同时尝试Resume全部的With元素。
        /// </summary>
        public Ani Resume(bool includeWiths = true) => isExpired ? LogExpired(nameof(Resume)) : ResumeImpl(includeWiths);

        /// <summary>
        /// 安全恢复播放。能同时处理 null 的情况。
        /// 等价于 <see cref="Resume"/>。
        /// </summary>
        public void SafeResume(bool includeWiths = true)
        {
            if (isInvalid) return;

            ResumeImpl(includeWiths);
        }

#endregion

#region Stop

        /// <summary>
        /// 停止动画。在播放和暂停时可以停止。如果有 With 元素，会同时尝试 Stop 全部的 With 元素。
        /// </summary>
        public Ani Stop(bool includeWiths = true) => isExpired ? LogExpired(nameof(Stop)) : StopImpl(includeWiths);

        /// <summary>
        /// 安全停止动画。能同时处理 null 的情况。如果有 With 元素，会同时尝试 Stop 全部的 With 元素。
        /// </summary>
        public void SafeStop(bool includeWiths = true)
        {
            if (isInvalid) return;

            StopImpl(includeWiths);
        }

        /// <summary>
        /// 先安全停止旧的 Ani，再返回新的 Ani，是一种标准的“替换模式”。
        /// 适合"替换动画"的场景，避免旧动画继续运行。
        /// 另外，对于 Tween 类型 Ani 的 Stop 和 Dispose 一样，都会把这个 Ani
        /// 回收，但是推荐使用 Dispose，可以少做一些处理，更好的性能。
        /// 使用示例：
        /// <code>
        /// Ani cur;
        ///
        /// void Show() => cur = gameObject.DOAlphaPopup().StopReplace(cur);
        /// void Close() => cur = gameObject.DOAlphaDismiss().StopReplace(cur);
        /// </code>
        /// </summary>
        /// <param name="old">要停止的旧false Ani。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani StopReplace(Ani old, bool includeWiths = true)
        {
            old.SafeStop(includeWiths);
            return this;
        }

#endregion

#region Rewind

        /// <summary>
        /// 倒带，即 Goto 0 + Pause。如果有With元素，会同时尝试Rewind 全部的With元素：
        /// </summary>
        /// <param name="pause">倒带后是否暂停。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani Rewind(bool pause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(Rewind)) : RewindImpl(pause, includeWiths);

        /// <summary>
        /// 安全倒带。能同时处理 null 的情况。
        /// </summary>
        /// <param name="pause">倒带后是否暂停。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public void SafeRewind(bool pause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            RewindImpl(pause, includeWiths);
        }

#endregion

#region Complete

        /// <summary>
        /// 立刻完成当前 Ani，并更新全部的 Tweens。
        /// 不管是 Until 类型，还是包含无限 Loop 的 Ani 都适用。
        /// </summary>
        /// <param name="hideGo">在完成时是否隐藏对象。默认 <c>false</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani Complete(bool hideGo = false, bool includeWiths = true) => isExpired ? LogExpired(nameof(Complete)) : CompleteImpl(hideGo, includeWiths);

        /// <summary>
        /// 安全完成。能同时处理 null 的情况。
        /// 等价于 <see cref="Complete"/>。
        /// </summary>
        /// <param name="hideGo">在完成时是否隐藏对象。默认 <c>false</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public void SafeComplete(bool hideGo = false, bool includeWiths = true)
        {
            if (isInvalid) return;

            CompleteImpl(hideGo, includeWiths);
        }

#endregion

#region Dispose

        /// <summary>
        /// 释放整个 Ani，释放资源并回收到池中循环利用。随时可以调用。
        /// Dispose 方法本身可能重入，可重复调用。
        /// 默认也会同时释放 With 元素。
        /// </summary>
        public void Dispose() => Dispose(true);

        /// <summary>
        /// includeWiths 为 true 时会同时释放自己和所有 With 元素，
        /// 并递归的释放 With 元素的 Withs：
        /// 否则只释放当前 Ani：
        /// </summary>
        public void Dispose(bool includeWiths = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(Dispose));
                return;
            }

            DisposeImpl(includeWiths);
        }

        /// <summary>
        /// Dispose 的别名：
        /// </summary>
        public void Kill(bool includeWiths = true) => Dispose(includeWiths);

        /// <summary>
        /// 释放当前 Ani 的所有 With 元素。
        /// 需要考虑：一是当前 Ani 本身 running in chain，那么不打乱节奏，不能执行；
        /// 那么开始遍历每个 With 元素后，需要先检查是否存在不能 Dispose 的，
        /// 只要有一个，那么都不能 Dispose，不能说只 Dispose 某些。
        /// </summary>
        /// <param name="includeWiths">是否同步递归的释放 With 元素的 Withs？</param>
        public void DisposeWiths(bool includeWiths = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(includeWiths));
                return;
            }

            DisposeWithsImpl(includeWiths);
        }

        /// <summary>
        /// 安全释放。能同时处理 null 的情况。
        /// </summary>
        public void SafeDispose(bool includeWiths = true)
        {
            if (isInvalid) return;

            DisposeImpl(includeWiths);
        }

        /// <summary>
        /// SafeDispose 的别名：
        /// </summary>
        public void SafeKill(bool includeWiths = true) => SafeDispose(includeWiths);

        /// <summary>
        /// 先安全释放旧的 Ani，再返回新的 Ani，是一种标准的“替换模式”。
        /// 适合"替换动画"的场景，避免旧动画继续占用资源。
        /// 
        /// 
        /// 使用示例：
        /// <code>
        /// Ani cur;
        /// 
        /// void Show() => cur = gameObject.DOAlphaPopup().Replace(cur);
        /// void Close() => cur = gameObject.DOAlphaDismiss().Replace(cur);
        /// </code>
        /// </summary>
        /// <param name="old">要释放的旧 Ani。</param>
        /// <param name="includeWiths">释放 old 时是否同步释放绑定的 With 元素？</param>
        public Ani Replace(Ani old, bool includeWiths = true)
        {
            old.SafeDispose(includeWiths);
            return this;
        }

        /// <summary>
        /// 安全释放所有 With 元素。能同时处理 null 的情况。
        /// 等价于 <see cref="DisposeWiths"/>。
        /// </summary>
        /// <param name="includeWiths">释放 old 时是否同步释放绑定的 With 元素？</param>
        public void SafeDisposeWiths(bool includeWiths = true)
        {
            if (isNull) return;

            DisposeWiths(includeWiths);
        }

#endregion

#region Then

        /// <summary>
        /// Then Ani 的实现：在当前 Ani 完成后（或达到指定进度/比例后），自动播放下一个 Ani。
        /// <para/>
        /// <paramref name="relative"/> 与 <paramref name="useProgress"/>：
        /// <list type="bullet">
        /// <item><paramref name="relative"/> &lt; 0（默认 -1）：等当前 Ani 完全结束后再播放；
        /// 如果当前 Ani 是 Chain，则等 Chain 完成后再播放；</item>
        /// <item><paramref name="relative"/> &gt;= 0 且 <paramref name="useProgress"/> = <c>true</c>：
        /// 按“整体进度”判断——当前 Ani 用总进度，Chain 用链进度，达到 <paramref name="relative"/> 时播放；</item>
        /// <item><paramref name="relative"/> &gt;= 0 且 <paramref name="useProgress"/> = <c>false</c>：
        /// 按“完成计数比例”判断（Chain 用 chain complete ratio），达到 <paramref name="relative"/> 时播放。</item>
        /// </list>
        /// <para/>
        /// <paramref name="restart"/> / <paramref name="includeWiths"/> 会透传给下一个 Ani 的播放。
        /// </summary>
        /// <param name="ani">当前 Ani 完成/达到进度后要播放的下一个 Ani。</param>
        /// <param name="relative">
        /// 触发阈值。默认 <c>-1</c> 表示等当前 Ani 完全结束；
        /// 传 0~1 时按 <paramref name="useProgress"/> 选择用整体进度还是完成计数比例判断。
        /// </param>
        /// <param name="useProgress">
        /// 当 <paramref name="relative"/> &gt;= 0 时有效：<c>true</c> 用整体进度，<c>false</c> 用完成计数比例。默认 <c>false</c>。
        /// </param>
        /// <param name="restart">下一个 Ani 的重启策略，透传给其播放。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">下一个 Ani 是否包含 With 元素一起播放，透传给其播放。默认 <c>true</c>。</param>
        /// <returns>下一个 Ani，支持链式调用。</returns>
        public Ani Then(Ani ani, float relative = -1, bool useProgress = false,
            Restart restart = Restart.Always, bool includeWiths = true) => cantCompile ? LogCantCompile(nameof(Then)) : ThenAni(ani, relative, useProgress, restart, includeWiths);

        /// <summary>
        /// 当前 Ani 完成后（或达到指定进度/比例后），自动播放下一个 Group。
        /// <para/>
        /// <paramref name="relative"/> / <paramref name="useProgress"/> 的语义与
        /// <see cref="Then(Ani, float, bool, Restart, bool)"/> 一致：
        /// <c>relative &lt; 0</c> 等当前 Ani 完全结束（Chain 等 Chain 完成）；
        /// <c>relative &gt;= 0</c> 时按 <paramref name="useProgress"/> 选择整体进度或完成计数比例判断。
        /// <para/>
        /// <paramref name="restart"/> / <paramref name="includeWiths"/> 会透传给下一个 Group 的播放。
        /// </summary>
        /// <param name="group">当前 Ani 完成/达到进度后要播放的下一个 Group。</param>
        /// <param name="relative">触发阈值。默认 <c>-1</c> 表示等当前 Ani 完全结束。</param>
        /// <param name="useProgress">当 <paramref name="relative"/> &gt;= 0 时有效：<c>true</c> 用整体进度，<c>false</c> 用完成计数比例。默认 <c>false</c>。</param>
        /// <param name="restart">下一个 Group 的重启策略，透传给其播放。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">下一个 Group 是否包含 With 元素一起播放，透传给其播放。默认 <c>true</c>。</param>
        /// <returns>下一个 Group，支持链式调用。</returns>
        public Group Then(Group group, float relative = -1, bool useProgress = false,
            Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (cantCompile)
            {
                LogCantCompile(nameof(Then));
                return group;
            }

            return ThenGroup(group, relative, useProgress, restart, includeWiths);
        }

#endregion

#region ICtrl

        /// <summary>
        /// overallProgress 总进度的实现，如果是 Chain 则返回 Chain 的
        /// 运行进度；否则返回总阶段进度：
        /// </summary>
        public float overallProgress => isChain ? chainProgress : totalProgress;

        /// <summary>
        /// complete 完成度的实现，如果是 Chain 则返回 completeRatio，否则是总进度：
        /// </summary>
        public float completion => isChain ? chainCompleteRatio : totalProgress;

        // ================= 公开方法（具体类型，返回 Ani，支持链式） =================
        /// <summary>
        /// 统一设置 Ani 或 Chain 的 Delay，其中 Chain 默认走 Root 的第一个阶段的延迟：
        /// </summary>
        public Ani DelayCtrl(float delay, bool scaleWithSpeed = true, bool includeWiths = true) => cantCompile ? LogCantCompile(nameof(DelayCtrl)) : DelayCtrlAndSet(delay, scaleWithSpeed, includeWiths);

        /// <summary>
        /// delayCtrl 的属性实现：
        /// </summary>
        public float delayCtrl { get => (isChain ? header : this).delay; set => DelayCtrl(value); }

        /// <summary>
        /// SpeedCtrl 统一设置速度，对 Ani 或整个链，可包含 withs：
        /// </summary>
        public Ani SpeedCtrl(float speed, bool includeWiths = true) => cantCompile ? LogCantCompile(nameof(SpeedCtrl)) : SpeedCtrlAndSet(speed, includeWiths);

        /// <summary>
        /// speedCtrl 的属性：
        /// </summary>
        public float speedCtrl { set => SpeedCtrl(value); }

        /// <summary>
        /// 对自身（或包括 Chain 元素）或同时对 withs 元素设置 <see cref="backwardAll"/>
        /// 以实现整体反向的效果：
        /// </summary>
        public Ani BackwardAllCtrl(bool backward, bool includeWiths = true) =>
            cantCompile ? LogCantCompile(nameof(BackwardAllCtrl)) : BackwardAllCtrlAndSet(backward, includeWiths);

        /// <summary>
        /// backwardAllCtrl 的属性：
        /// </summary>
        public bool backwardAllCtrl { set => BackwardAllCtrl(value); }

        /// <summary>
        /// 对当前 Ani 及其 Withs 元素进行遍历并执行回调，展开到 Ani 这一级（可能是Chain）：
        /// </summary>
        public Ani ForEachCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true) =>
            cantCompile ? LogCantCompile(nameof(ForEachCtrl)) : ForEachCtrlAndSet(cb, arg, excludeContainer);

        /// <summary>
        /// 对当前 Ani 及其 Withs 元素进行遍历并执行回调，展开到 Chain 这一级，是最彻底的
        /// 展开：
        /// </summary>
        public Ani ForEachFlatCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true) =>
            cantCompile ? LogCantCompile(nameof(ForEachFlatCtrl)) : ForEachFlatCtrlAndSet(cb, arg, excludeContainer);

        /// <summary>
        /// 对当前 Ani 及其 Withs 元素进行遍历并执行回调，展开到 Ctrl 这一级，即 Group 不
        /// 展开：
        /// </summary>
        public Ani ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg = default, bool excludeContainer = true) =>
            cantCompile ? LogCantCompile(nameof(ForEachCtrlCtrl)) : ForEachCtrlCtrlAndSet(cb, arg, excludeContainer);

        /// <summary>播放。非 Chain 走 Play，Chain 走 PlayChain。</summary>
        /// <param name="restart">重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani PlayCtrl(Restart restart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(PlayCtrl)) : isChain ? PlayChainImpl(restart, restart, includeWiths) : PlayImpl(restart, includeWiths);

        /// <summary>永久暂停。非 Chain 走 Pause，Chain 走 PauseChain。</summary>
        public Ani PauseCtrl(bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseCtrl)) : PauseCtrlImpl(-1, default, false, includeWiths);

        /// <summary>暂停指定时长后自动恢复。非 Chain 走 Pause，Chain 走 PauseChain。</summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="repause">如果已暂停，是否重新计算暂停时长。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani PauseCtrl(float duration, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseCtrl)) : PauseCtrlImpl(duration, default, repause, includeWiths);

        /// <summary>暂停直到条件满足后自动恢复（泛型条件版）。非 Chain / Chain 分别处理。</summary>
        /// <typeparam name="U">条件参数类型。</typeparam>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="repause">如果已暂停，是否重新计算暂停条件。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani PauseCtrl<U>(AniCond<U> until, U arg, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseCtrl)) : PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseCtrl)), repause, includeWiths);

        /// <summary>暂停直到条件满足后自动恢复（object 条件版）。非 Chain / Chain 分别处理。</summary>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="repause">如果已暂停，是否重新计算暂停条件。默认 <c>true</c>。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani PauseCtrl(AniCond until, bool repause = true, object arg = null, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseCtrl)) : PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseCtrl)), repause, includeWiths);

        /// <summary>恢复播放。非 Chain 走 Resume，Chain 走 ResumeChain。</summary>
        public Ani ResumeCtrl(bool includeWiths = true) => isExpired ? LogExpired(nameof(ResumeCtrl)) : isChain ? ResumeChainImpl(includeWiths) : ResumeImpl(includeWiths);

        /// <summary>停止。非 Chain 走 Stop，Chain 走 StopChain。</summary>
        public Ani StopCtrl(bool includeWiths = true) => isExpired ? LogExpired(nameof(StopCtrl)) : isChain ? StopChainImpl(includeWiths) : StopImpl(includeWiths);

        /// <summary>倒带回到起点。非 Chain 走 Rewind，Chain 走 RewindChain。</summary>
        /// <param name="pause">倒带后是否暂停。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani RewindCtrl(bool pause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(RewindCtrl)) : isChain ? RewindChainImpl(pause, includeWiths) : RewindImpl(pause, includeWiths);

        /// <summary>直接完成，走到终点。非 Chain 走 Complete，Chain 走 CompleteChain。</summary>
        /// <param name="hideGo">完成时是否隐藏宿主 GameObject。默认 <c>false</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        public Ani CompleteCtrl(bool hideGo = false, bool includeWiths = true) => isExpired ? LogExpired(nameof(CompleteCtrl)) : isChain ? CompleteChainImpl(hideGo, includeWiths) : CompleteImpl(hideGo, includeWiths);

        /// <summary>释放。非 Chain 走 Dispose，Chain 走 DisposeChain。</summary>
        /// <param name="includeWiths">是否同步释放绑定的 With 元素。默认 <c>true</c>。</param>
        public void DisposeCtrl(bool includeWiths = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(DisposeCtrl));
                return;
            }

            if (isChain) DisposeChainImpl(includeWiths);
            else DisposeImpl(includeWiths);
        }

        /// <summary>
        /// 设置循环（非 Chain 走 <c>Loop</c>，Chain 走 <c>ChainLoop</c>）。
        /// <para/>
        /// 非 Chain：对当前阶段区间 <paramref name="begin"/>~<paramref name="end"/> 循环 <paramref name="rounds"/> 轮。
        /// Chain：对整条链从 <paramref name="begin"/> 到 <paramref name="end"/> 节点循环 <paramref name="rounds"/> 轮。
        /// </summary>
        /// <param name="begin">起始下标（含）。</param>
        /// <param name="end">结束下标（含）。</param>
        /// <param name="rounds">循环轮数。-1 表示无限循环。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani LoopCtrl(int begin = 0, int end = -1, int rounds = -1) =>
            cantCompile ? LogCantCompile(nameof(LoopCtrl)) : LoopCtrlImpl(begin, end, rounds);

        /// <summary>
        /// 清空循环设置（非 Chain 走 <c>ClearLoop</c>，Chain 走 <c>ClearCLoop</c>）。
        /// <para/>
        /// 清空后回到线性播放（非 Chain）或线性链播放（Chain）。
        /// </summary>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani ClearLoopCtrl() =>
            isExpired ? LogExpired(nameof(ClearLoopCtrl)) : ClearCLoopCtrlImpl();

        /// <summary>
        /// 设置循环跳出（非 Chain 走 <c>Break</c>，Chain 走 <c>BreakCLoop</c>）。
        /// <para/>
        /// 满足跳出条件后，循环在指定节点处提前结束。
        /// </summary>
        /// <param name="id">循环 ID。非 Chain 是 Loop ID，Chain 是 ChainLoop ID。</param>
        /// <param name="break">是否跳出。</param>
        /// <param name="once">是否只跳出一次（<c>true</c>）还是持续跳出（<c>false</c>）。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani BreakCtrl(string id = null, bool @break = true, bool once = true) =>
            isExpired ? LogExpired(nameof(BreakCtrl)) : BreakCtrlImpl(id, @break, once);

        /// <summary>
        /// 设置 Until 跳出条件（泛型条件版；非 Chain 走 <c>Until</c>，Chain 走 <c>CLoopUntil</c>）。
        /// <para/>
        /// 条件满足后，循环在指定节点处提前结束。设置后循环变为无限循环，除非条件返回 <c>true</c> 或达到 <paramref name="timeout"/>。
        /// </summary>
        /// <typeparam name="U">条件参数类型。</typeparam>
        /// <param name="until">跳出条件。每帧检查，返回 <c>true</c> 时跳出。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="id">循环 ID。非 Chain 是 Loop ID，Chain 是 ChainLoop ID。</param>
        /// <param name="timeout">超时秒数。-1 表示不启用。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani UntilCtrl<U>(AniCond<U> until, U arg, string id = null, float timeout = -1) =>
            cantCompile ? LogCantCompile(nameof(UntilCtrl)) : UntilCtrlImpl(until, arg, id, timeout);

        /// <summary>
        /// 设置 Until 跳出条件（object 条件版；非 Chain 走 <c>Until</c>，Chain 走 <c>CLoopUntil</c>）。
        /// <para/>
        /// 条件满足后，循环在指定节点处提前结束。设置后循环变为无限循环，除非条件返回 <c>true</c> 或达到 <paramref name="timeout"/>。
        /// </summary>
        /// <param name="until">跳出条件。每帧检查，返回 <c>true</c> 时跳出。</param>
        /// <param name="id">循环 ID。非 Chain 是 Loop ID，Chain 是 ChainLoop ID。</param>
        /// <param name="timeout">超时秒数。-1 表示不启用。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani UntilCtrl(AniCond until, string id = null, float timeout = -1, object arg = null) =>
            cantCompile ? LogCantCompile(nameof(UntilCtrl)) : UntilCtrlImpl(until, id, timeout, arg);

        /// <summary>
        /// 清空 Until 跳出条件（非 Chain 走 <c>LoopUntil</c>，Chain 走 <c>CLoopUntil</c>）。
        /// <para/>
        /// 清空后回到原轮数计算。
        /// </summary>
        /// <param name="id">循环 ID。非 Chain 是 Loop ID，Chain 是 ChainLoop ID。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani ClearLoopUntilCtrl(string id = null) => isExpired ? LogExpired(nameof(ClearLoopUntilCtrl)) :
            ClearLoopUntilCtrlImpl(id);

        // ================= 显式接口实现（返回 void，转发到公开方法） =================

        /* ICtrl的实现： */
        public string GetName() => name;

        void ICtrl.DelayCtrl(float delay, bool scaleWithSpeed, bool includeWiths) => DelayCtrl(delay, scaleWithSpeed, includeWiths);

        void ICtrl.SpeedCtrl(float speed, bool includeWiths) => SpeedCtrl(speed, includeWiths);

        void ICtrl.BackwardAllCtrl(bool backward, bool includeWiths) => BackwardAllCtrl(backward, includeWiths);

        void ICtrl.ForEachCtrl<T>(AniAction<T> cb, T arg, bool excludeContainer) => ForEachCtrl(cb, arg, excludeContainer);

        void ICtrl.ForEachFlatCtrl<T>(AniAction<T> cb, T arg, bool excludeContainer) => ForEachFlatCtrl(cb, arg, excludeContainer);

        void ICtrl.ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg, bool excludeContainer) => ForEachCtrlCtrl(cb, arg, excludeContainer);

        void ICtrl.PlayCtrl(Restart restart, bool includeWiths) => PlayCtrl(restart, includeWiths);

        void ICtrl.PauseCtrl(bool includeWiths) => PauseCtrl(includeWiths);

        void ICtrl.PauseCtrl(float duration, bool repause, bool includeWiths) => PauseCtrl(duration, repause, includeWiths);

        void ICtrl.PauseCtrl<T>(AniCond<T> until, T arg, bool repause, bool includeWiths) => PauseCtrl(until, arg, repause, includeWiths);

        void ICtrl.PauseCtrl(AniCond until, bool repause, object arg, bool includeWiths) => PauseCtrl(until, repause, arg, includeWiths);

        void ICtrl.ResumeCtrl(bool includeWiths) => ResumeCtrl(includeWiths);

        void ICtrl.StopCtrl(bool includeWiths) => StopCtrl(includeWiths);

        void ICtrl.RewindCtrl(bool pause, bool includeWiths) => RewindCtrl(pause, includeWiths);

        void ICtrl.CompleteCtrl(bool hideGo, bool includeWiths) => CompleteCtrl(hideGo, includeWiths);

        void ICtrl.DisposeCtrl(bool includeWiths) => DisposeCtrl(includeWiths);

        void ICtrl.LoopCtrl(int begin, int end, int rounds) => LoopCtrl(begin, end, rounds);

        void ICtrl.ClearLoopCtrl() => ClearLoopCtrl();

        void ICtrl.BreakCtrl(string id, bool @break, bool once) => BreakCtrl(id, @break, once);

        void ICtrl.UntilCtrl<T>(AniCond<T> until, T arg, string id, float timeout) => UntilCtrl(until, arg, id, timeout);

        void ICtrl.UntilCtrl(AniCond until, string id, float timeout, object arg) => UntilCtrl(until, id, timeout, arg);

        void ICtrl.ClearLoopUntilCtrl(string id) => ClearLoopUntilCtrl(id);

#endregion

#endregion

        /* 以下能改变Ani执行时流程的流程控制（flow ctrl）设置：*/

#region 流程控制区：

#region Duration

        /// <summary>
        /// 把当前 Stage 的 PlayType 修改 duration 属性，并可能转换类型。
        /// <para/>
        /// 不同 PlayType 的处理方式：
        /// <list type="bullet">
        /// <item><see cref="PlayType.DefaultAni"/> / <see cref="PlayType.AnimName"/>：不改变类型，只更新 duration。</item>
        /// <item><see cref="PlayType.DefaultUntil"/>：转换成 <see cref="PlayType.DefaultAni"/>，并设置 duration。</item>
        /// <item><see cref="PlayType.AnimNameUntil"/>：转换成 <see cref="PlayType.AnimName"/>，并设置 duration。</item>
        /// <item><see cref="PlayType.Duration"/>：直接更新 duration。</item>
        /// <item><see cref="PlayType.Until"/>：不支持，抛出异常。</item>
        /// </list>
        /// 动态修改 (即在Running时) Duration 可能需要下一轮才能完全生效。例如在一个 Delay 中的 Stage
        /// 先修改为 Default Until，再在 Delay 后 Playing 时修改为 Duration（即 Default 类型），
        /// 那么 stageBegin 就永远得不到更新，即这个初始化在当前这轮不会再做了。
        /// 这是合理的，不必为了这个 corner case 维护新的状态。
        /// </summary>
        /// <param name="time">持续时间（秒）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Duration(float time, StageRef stage = default) => isExpired ? LogExpired(nameof(Duration)) : DurationImpl(stage, time);

        /// <summary>
        /// 当前阶段的 Duration。
        /// 读取时返回当前阶段的持续时间；如果是 Until 类型，则返回 -1。
        /// 写入时等价于调用 <see cref="Duration(float, StageRef)"/>。
        /// </summary>
        public float duration { get => _Stage().duration; set => Duration(value); }

        /// <summary>
        /// 所谓 speed duration，是指计算了总速度和阶段速度的时长，
        /// 如果有一项为 0，那么返回 0：
        /// </summary>
        public float speedDuration => speed == 0 || stageSpeed == 0 ? 0 : duration / speed / stageSpeed;

#endregion

#region Delay

        /// <summary>
        /// 直接设置指定阶段的延迟秒数。可在全状态下使用。
        /// 哪怕当前阶段正在 Delay，也可以修改，会立即应用新值，保留原 Delay 进度。
        /// 如果设置为 0，则立即结束 Delay 状态。
        /// </summary>
        /// <param name="delay">延迟时间（秒）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="scaleWithSpeed">是否受速度影响。默认 <c>true</c>。</param>
        public Ani Delay(float delay, StageRef stage = default, bool scaleWithSpeed = true) => cantCompile ? LogCantCompile(nameof(Delay)) : DelayAndSet(stage, delay, scaleWithSpeed);

        /// <summary>
        /// 在整段动画最前面插入一个延迟阶段。
        /// 等价于 <c>Delay(delay, 0)</c>，即把延迟插到阶段 0 之前。
        /// 延迟结束后才开始原本的第一阶段。
        /// </summary>
        /// <param name="delay">延迟时长（秒）。</param>
        public Ani DelayRoot(float delay) => Delay(delay, 0);

        /// <summary>
        /// 当前阶段的延迟秒数。一定大于等于 0。设置为 0 表示清除 delay。
        /// 读取时返回当前阶段设置的延迟；
        /// 写入时等价于调用 <see cref="Delay(float, StageRef, bool)"/>。
        /// </summary>
        public float delay { get => _Stage().delay; set => Delay(value); }

        /// <summary> 
        /// 删除指定阶段的 Delay，等价于 <c>Delay(0)</c>，即刻生效。
        /// 如果当前正在 Delay 中，则立即结束。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearDelay(StageRef stage = default) => isExpired ? LogExpired(nameof(ClearDelay)) : ClearDelayImpl(stage);

        /// <summary>
        /// 设置当前正在运行阶段的延迟进度：
        /// </summary>
        public Ani DelayProgress(float progress) => cantCompile ? LogCantCompile(nameof(DelayProgress)) : DelayProgressAndSet(progress);

        /// <summary>
        /// delayProgress 的读取与设置属性：
        /// </summary>
        public float delayProgress { get => core.curDelayProgress; set => DelayProgress(value); }

#endregion

#region Speed

        /// <summary>
        /// 设置整体的速度，即时生效。
        /// </summary>
        /// <param name="speed">速度值。可为任意值，负数表示方向相反。默认 1。</param>
        public Ani Speed(float speed) => isExpired ? LogExpired(nameof(Speed)) : SpeedAndSet(speed);

        /// <summary>
        /// 当前整体的速度。可为任意值，负数表示方向相反。
        /// 读取时返回当前速度；写入时等价于调用 <see cref="Speed(float)"/>。
        /// </summary>
        public float speed { get => core.speed; set => Speed(value); }

        /// <summary>
        /// 设置目标阶段的动画速度。如果目标阶段正在运行，则即时生效。
        /// </summary>
        /// <param name="speed">速度值。默认 1。</param>
        /// <param name="stage">
        /// 阶段引用。支持 int 下标、string ID；
        /// default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段。
        /// </param>
        public Ani StageSpeed(float speed, StageRef stage = default) => isExpired ? LogExpired(nameof(StageSpeed)) : StageSpeedAndSet(stage, speed);

        /// <summary>
        /// 当前阶段的动画速度。
        /// 读取时返回当前阶段的速度；
        /// 写入时等价于调用 <see cref="StageSpeed(float, StageRef)"/>。
        /// </summary>
        public float stageSpeed { get => _Stage().speed; set => StageSpeed(value); }

#endregion

#region Fps

        /// <summary>
        /// 指定帧率，让 Tween 和动画按照这个频率更新。
        /// </summary>
        /// <param name="fps">更新帧率。若为 0，则正常每帧更新。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="updateLast">是否强制更新最后一帧。</param>
        public Ani Fps(float fps = 60, StageRef stage = default, bool updateLast = true) => Step(fps == 0 ? 0 : 1 / fps, stage, updateLast);

        /// <summary>
        /// 当前阶段的更新帧率。
        /// <para/>
        /// 读取时由 step 换算：fps = step &lt;= 0 ? 0 : 1 / step。
        /// 写入时等价于调用 <see cref="Step(float, StageRef, bool)"/>，即 fps == 0 表示正常每帧更新。
        /// </summary>
        public float fps
        {
            get
            {
                var step = _Stage().stepState.step;

                Assert.That(step >= 0);
                return step == 0 ? 0 : 1 / step;
            }
            set => Step(value == 0 ? 0 : 1 / value);
        }

        /// <summary>
        /// 统一设置全部阶段的更新帧率。注意此时作用于当前最大阶段。
        /// </summary>
        /// <param name="fps">更新帧率。若为 0，则正常每帧更新。</param>
        /// <param name="updateLast">是否强制更新最后一帧。</param>
        public Ani FpsAll(float fps, bool updateLast = true) => StepAll(fps == 0 ? 0 : 1 / fps, updateLast);

        /// <summary>
        /// 指定更新间隔秒数，让 Tween 和动画按照这个间隔更新。
        /// 本质是进度的 Step 步进，但没有四舍五入或截取到刚刚好的程度，
        /// 只是在两个点区间内取小值。
        /// </summary>
        /// <param name="step">更新间隔（秒）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="updateLast">是否强制更新最后一帧。</param>
        public Ani Step(float step = 1 / 60f, StageRef stage = default, bool updateLast = true) => isExpired ? LogExpired(nameof(Step)) : StepAndSet(step, stage, updateLast);

        /// <summary>
        /// 当前阶段的更新间隔（秒）。0 表示正常每帧更新。
        /// 读取时返回当前阶段的 step；
        /// 写入时等价于调用 <see cref="Step(float, StageRef, bool)"/>。
        /// </summary>
        public float step { get => _Stage().stepState.step; set => Step(value); }

        /// <summary>
        /// 指定一个百分比进度，每次按照这个数值步进。
        /// </summary>
        /// <param name="t">百分比进度（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="updateLast">是否强制更新最后一帧。</param>
        public Ani StepT(float t = 0.1f, StageRef stage = default, bool updateLast = true) => Step(duration * t, stage, updateLast);

        /// <summary>
        /// 统一设置全部阶段的更新间隔秒数。
        /// </summary>
        /// <param name="step">更新间隔（秒）。</param>
        /// <param name="updateLast">是否强制更新最后一帧。</param>
        public Ani StepAll(float step = 1 / 60f, bool updateLast = true) => isExpired ? LogExpired(nameof(StepAll)) : StepAllAndSet(step, updateLast);

        /// <summary>
        /// 统一设置全部阶段的百分比步进。
        /// </summary>
        /// <param name="t">百分比进度（0-1）。</param>
        /// <param name="updateLast">是否强制更新最后一帧。</param>
        public Ani StepTAll(float t = 0.1f, bool updateLast = true) => StepAll(duration * t, updateLast);

        /// <summary>
        /// 清除指定阶段的更新间隔设置。清除即设置为 0。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearFps(StageRef stage = default) => ClearStep(stage);

        /// <summary>
        /// 清除指定阶段的更新间隔设置。清除即设置为 0。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearStep(StageRef stage = default) => isExpired ? LogExpired(nameof(ClearStep)) : StepAndSet(0, stage, true);

        /// <summary>
        /// 清除全部阶段的更新间隔设置。
        /// </summary>
        public Ani ClearFpsAll() => ClearStepAll();

        /// <summary>
        /// 清除全部阶段的更新间隔设置。
        /// </summary>
        public Ani ClearStepAll() => isExpired ? LogExpired(nameof(ClearStepAll)) : StepAllAndSet(0, true);

#endregion

#region Progress

        /// <summary>
        /// 设置指定阶段的进度。
        /// <para/>
        /// 关于 StartProgress：
        /// 当阶段处于非 Paused / Playing 状态（即即将重启的状态）时，
        /// 是否将进度设置为 StartProgress。
        /// </summary>
        /// <param name="progress">进度值（0-1）。</param>
        /// <param name="stage">
        /// 阶段引用。支持 int 下标、string ID；
        /// default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段。
        /// </param>
        public Ani Progress(float progress, StageRef stage = default) => isExpired ? LogExpired(nameof(Progress)) : ProgressAndSet(progress, stage);

        /// <summary>
        /// 当前绑定阶段的进度。
        /// 读取时返回当前阶段的进度；
        /// 写入时等价于调用 <see cref="Progress(float, StageRef)"/>。
        /// </summary>
        public float progress { get => _Stage().progress; set => Progress(value); }

#endregion

#region Fore & Back StartProgress

        /// <summary>
        /// 设置指定阶段的起始进度（正向）。
        /// </summary>
        /// <param name="progress">进度值（0-1）。</param>
        /// <param name="stage">
        /// 阶段引用。支持 int 下标、string ID；
        /// default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段。
        /// </param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani ForeStartProgress(float progress, StageRef stage = default, bool once = false) => isExpired ? LogExpired(nameof(ForeStartProgress)) : ForeOrBackStartProgressAndSet(stage, progress, once, false);

        /// <summary>
        /// 当前阶段的正向起始进度。
        /// 读取时返回当前阶段的正向起始进度；
        /// 写入时等价于调用 <see cref="ForeStartProgress"/>。
        /// </summary>
        public float foreStartProgress { get => _Stage().foreStartProgress; set => ForeStartProgress(value); }

        /// <summary>
        /// 清除指定阶段的起始进度（正向），即设置为 0。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearForeStartProgress(StageRef stage = default) => isExpired ? LogExpired(nameof(ClearForeStartProgress)) : ForeOrBackStartProgressAndSet(stage, 0, false, false);

        /// <summary>
        /// 设置指定阶段的起始进度（反向），即使用 Backward 模式时的初始进度。
        /// </summary>
        /// <param name="progress">进度值（0-1）。</param>
        /// <param name="stage">
        /// 阶段引用。支持 int 下标、string ID；
        /// default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段。
        /// </param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani BackStartProgress(float progress, StageRef stage = default, bool once = false) =>
            isExpired ? LogExpired(nameof(BackStartProgress)) : ForeOrBackStartProgressAndSet(stage, progress, once, true);

        /// <summary>
        /// 当前阶段的反向起始进度，即使用 Backward 模式时的初始进度。
        /// 读取时返回当前阶段的反向起始进度；
        /// 写入时等价于调用 <see cref="BackStartProgress"/>。
        /// </summary>
        public float backStartProgress { get => _Stage().backStartProgress; set => BackStartProgress(value); }

        /// <summary>
        /// 清除指定阶段的起始进度（反向），即设置为 1。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearBackStartProgress(StageRef stage = default) => isExpired ? LogExpired(nameof(ClearBackStartProgress)) : ForeOrBackStartProgressAndSet(stage, 1, false, true);

#endregion

#region Fore & Back CompleteProgress

        /// <summary>
        /// 设置指定阶段的结束进度（正向），即正向播放到达该进度时视为完成。
        /// </summary>
        /// <param name="progress">进度值（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani ForeCompleteProgress(float progress, StageRef stage = default, bool once = false) => isExpired ? LogExpired(nameof(ForeCompleteProgress)) : ForeOrBackCompleteProgressAndSet(stage, progress, once, false);

        /// <summary>
        /// 当前阶段的结束进度（正向）。
        /// 读取时返回当前阶段的正向结束进度；
        /// 写入时等价于调用 <see cref="ForeCompleteProgress(float, StageRef, bool)"/>。
        /// </summary>
        public float foreCompleteProgress { get => _Stage().foreCompleteProgress; set => ForeCompleteProgress(value); }

        /// <summary>
        /// 清除指定阶段的结束进度（正向），即设置为 1（默认值）。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearForeCompleteProgress(StageRef stage = default) => isExpired ? LogExpired(nameof(ClearForeCompleteProgress)) : ForeOrBackCompleteProgressAndSet(stage, 1, false, false);

        /// <summary>
        /// 设置指定阶段的结束进度（反向），即反向播放到达该进度时视为完成。
        /// </summary>
        /// <param name="progress">进度值（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani BackCompleteProgress(float progress, StageRef stage = default, bool once = false) => isExpired ? LogExpired(nameof(BackCompleteProgress)) : ForeOrBackCompleteProgressAndSet(stage, progress, once, true);

        /// <summary>
        /// 当前阶段的结束进度（反向）。
        /// 读取时返回当前阶段的反向结束进度；
        /// 写入时等价于调用 <see cref="BackCompleteProgress(float, StageRef, bool)"/>。
        /// </summary>
        public float backCompleteProgress { get => _Stage().backCompleteProgress; set => BackCompleteProgress(value); }

        /// <summary>
        /// 清除指定阶段的结束进度（反向），即设置为 0（默认值）。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearBackCompleteProgress(StageRef stage = default) => isExpired ? LogExpired(nameof(ClearBackCompleteProgress)) : ForeOrBackCompleteProgressAndSet(stage, 0, false, true);

#endregion

#region Fore & Back Progress

        /// <summary>
        /// 同时设置指定阶段的正向起始进度和正向结束进度。
        /// 等价于 <see cref="ForeStartProgress"/> + <see cref="ForeCompleteProgress"/>。
        /// </summary>
        /// <param name="start">正向起始进度（0-1）。</param>
        /// <param name="complete">正向结束进度（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani ForeProgress(float start, float complete, StageRef stage = default, bool once = false) =>
            isExpired ? LogExpired(nameof(ForeProgress)) : ForeProgressAndSet(start, complete, stage, once);

        /// <summary>
        /// 同时设置指定阶段的反向起始进度和反向结束进度。
        /// 等价于 <see cref="BackStartProgress"/> + <see cref="BackCompleteProgress"/>。
        /// </summary>
        /// <param name="start">反向起始进度（0-1）。</param>
        /// <param name="complete">反向结束进度（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani BackProgress(float start, float complete, StageRef stage = default, bool once = false) =>
            isExpired ? LogExpired(nameof(BackProgress)) : BackProgressAndSet(start, complete, stage, once);

        /// <summary>
        /// 清除指定阶段的正向进度设置，即起始 0、结束 1（默认值）。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearForeProgress(StageRef stage = default) =>
            isExpired ? LogExpired(nameof(ClearForeProgress)) : ForeProgressAndSet(0, 1, stage, false);

        /// <summary>
        /// 清除指定阶段的反向进度设置，即起始 1、结束 0（默认值）。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearBackProgress(StageRef stage = default) =>
            isExpired ? LogExpired(nameof(ClearBackProgress)) : BackProgressAndSet(1, 0, stage, false);

        /// <summary>
        /// 同时设置正向和反向的进度，使两者互为对称（镜像）。
        /// <para/>
        /// 设正向为 <c>[foreStart, foreComplete]</c>，则反向为 <c>[foreComplete, foreStart]</c>。
        /// 即：反向起始 = 正向结束，反向结束 = 正向起始。
        /// 例如 <c>SymmetricProgress(0, 0.5)</c> 表示正向 0→0.5，反向 0.5→0。
        /// </summary>
        /// <param name="foreStart">正向起始进度（0-1）。</param>
        /// <param name="foreComplete">正向结束进度（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="once">是否只生效一次。默认 <c>false</c>，即一直生效。</param>
        public Ani SymmetricProgress(float foreStart, float foreComplete, StageRef stage = default, bool once = false) =>
            isExpired ? LogExpired(nameof(SymmetricProgress)) : SymmetricProgressAndSet(foreStart, foreComplete, stage, once, nameof(SymmetricProgress));

        /// <summary>
        /// 清除全部四个进度设置（正向/反向的起始与结束），恢复默认值。
        /// 等价于正向 <c>[0, 1]</c>，反向 <c>[1, 0]</c>。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ClearAllProgress(StageRef stage = default) =>
            isExpired ? LogExpired(nameof(ClearAllProgress)) : SymmetricProgressAndSet(0, 1, stage, false, nameof(ClearAllProgress));

#endregion

#region Goto

        /// <summary>
        /// 设置进度并同时更新 Tween，合并了设置进度和更新 Tween 的操作，
        /// 即等价于 SetProgress + UpdateTweens 每次调用。
        /// 不止可以在运行中操作，也可以在静止时操作。
        /// 使用示例：
        /// <code>
        /// void Update()
        /// {
        ///     if (Input.GetKeyDown(KeyCode.LeftArrow))
        ///         a.Goto(a.progress - delta);
        ///     else if (Input.GetKeyDown(KeyCode.RightArrow))
        ///         a.Goto(a.progress + delta);
        /// }
        /// </code>
        /// 如果需要 Play 或 Pause，就 <c>Goto(...).Play()/Pause()</c> 即可。
        /// 以上在初始或暂停状态下就可以手动控制 Tween 的落点。
        /// 这本身就是 Raw 方法。
        /// </summary>
        /// <param name="progress">进度值（0-1）。默认 0.5。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Goto(float progress, StageRef stage = default) => isExpired ? LogExpired(nameof(Goto)) : GotoImpl(stage, progress, false);

        /// <summary>
        /// 指定偏移量百分比，然后去到该位置。
        /// </summary>
        /// <param name="offset">进度偏移量（0-1）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani GotoBy(float offset, StageRef stage = default) => isExpired ? LogExpired(nameof(GotoBy)) : GotoImpl(stage, offset, true);

        /// <summary>
        /// 设置指定时间（秒），找到目标位置。是 Goto 的封装。
        /// 使用示例：
        /// <code>
        /// void Update()
        /// {
        ///     const float delta = 0.5f;
        ///     if (Input.GetKeyDown(KeyCode.LeftArrow))
        ///         a.GotoSecs(a.elapsed - delta);
        ///     else if (Input.GetKeyDown(KeyCode.RightArrow))
        ///         a.GotoSecs(a.elapsed + delta);
        /// }
        /// </code>
        /// 注意 duration 不会为 0。
        /// </summary>
        /// <param name="secs">目标时间（秒）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani GotoSecs(float secs, StageRef stage = default) => Goto(secs / duration, stage);

        /// <summary>
        /// 指定一个偏移量秒数，然后 Goto。本质还是设置进度。
        /// 这个时间不代表真实时间，都是按照速度为 1 计算的。
        /// </summary>
        /// <param name="offset">时间偏移量（秒）。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani GotoSecsBy(float offset, StageRef stage = default) => GotoSecs(elapsed + offset, stage);

#endregion

#region Skip

        /// <summary>
        /// 跳过指定的阶段。
        /// 注意 Skip 的实现是至少有一帧的运行（但保证不会启动动画和运行 Tween 或其它干扰，
        /// 只是有一帧的检查时间）。
        /// 如果下标是 -1，表示跳过当前阶段。
        /// 注意当跳过 Play 后，当前的 Stage Start 事件不会触发，但是 Stage Complete会。
        /// 但是 Delay 跳过后，Delay Complete 事件不会触发。
        /// </summary>
        /// <param name="mode">跳过模式。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Skip(SkipMode mode = SkipMode.Both, StageRef stage = default) => isExpired ? LogExpired(nameof(Skip)) : SkipAndSet(stage, mode);

        /// <summary>
        /// 以 Both 模式跳过指定阶段。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani SkipBoth(StageRef stage = default) => Skip(SkipMode.Both, stage);

        /// <summary>
        /// 当前阶段是否同时跳过 Delay 和 Play。
        /// 读取时返回两者是否都为 true；
        /// 写入时 true 表示两个都跳过，false 表示两个都不跳过。
        /// </summary>
        public bool skipBoth
        {
            get
            {
                var stage = _Stage();
                return stage.skipDelay && stage.skipPlay;
            }
            set
            {
                if (cantCompile)
                {
                    LogCantCompile(nameof(skipBoth));
                    return;
                }

                var stage = _Stage();
                stage.skipDelay = value;
                stage.skipPlay = value;
            }
        }

        /// <summary>
        /// 以 Delay 模式跳过指定阶段。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani SkipDelay(StageRef stage = default) => Skip(SkipMode.Delay, stage);

        /// <summary>
        /// 当前阶段是否跳过 Delay。
        /// 读取时返回当前阶段的状态；写入时只影响 Delay，不会改动 Play。
        /// 这点和方法版的不一样 ，方法版的设置 <see cref="SkipMode.Delay"/>
        /// 只会跳过 Delay 而不跳过 Play。<see cref="skipPlay"/> 属性和这个
        /// 设置方向一样；
        /// </summary>
        public bool skipDelay
        {
            get => _Stage().skipDelay;
            set
            {
                if (cantCompile)
                {
                    LogCantCompile(nameof(skipDelay));
                    return;
                }

                _Stage().skipDelay = value;
            }
        }

        /// <summary>
        /// 以 Play 模式跳过指定阶段。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani SkipPlay(StageRef stage = default) => Skip(SkipMode.Play, stage);

        /// <summary>
        /// 当前阶段是否跳过 Play。
        /// 读取时返回当前阶段的状态；写入时只影响 Play，不会改动 Delay。
        /// </summary>
        public bool skipPlay
        {
            get => _Stage().skipPlay;
            set
            {
                if (cantCompile)
                {
                    LogCantCompile(nameof(skipPlay));
                    return;
                }

                _Stage().skipPlay = value;
            }
        }

        /// <summary>
        /// 清除指定阶段的跳过设置。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani SkipNone(StageRef stage = default) => Skip(SkipMode.None, stage);

        /// <summary>
        /// 当前阶段是否两个都不跳过。
        /// 读取时返回 Delay 和 Play 都为 false；
        /// 写入时 true 表示两个都不跳过，false 表示两个都跳过。
        /// </summary>
        public bool skipNone
        {
            get
            {
                var stage = _Stage();
                return !stage.skipDelay && !stage.skipPlay;
            }
            set
            {
                if (cantCompile)
                {
                    LogCantCompile(nameof(skipNone));
                    return;
                }

                var stage = _Stage();
                stage.skipDelay = !value;
                stage.skipPlay = !value;
            }
        }

#endregion

#region Backward

        /// <summary>
        /// 直接设置指定阶段启动时是否向后运行。
        /// </summary>
        /// <param name="backward">是否向后运行。默认 <c>true</c>。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Backwards(bool backward = true, StageRef stage = default) => isExpired ? LogExpired(nameof(Backwards)) : BackwardAndSet(stage, backward);

        /// <summary>
        /// 当前阶段启动时是否向后运行。
        /// 读取时返回当前阶段的状态；
        /// 写入时等价于调用 <see cref="Backwards"/>。
        /// </summary>
        public bool backward { get => _Stage().backward; set => Backwards(value); }

        /// <summary>
        /// 自动切换指定阶段的倒退/前进模式。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani ToggleBackward(StageRef stage = default) => isExpired ? LogExpired(nameof(ToggleBackward)) : ToggleBackwardAndSet(stage);

        /// <summary>
        /// 兼容 DOTween 的 Flip：切换指定阶段的播放方向。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Flip(StageRef stage = default) => ToggleBackward(stage);

        /// <summary>
        /// 设置全部阶段启动时是否向后运行。
        /// </summary>
        /// <param name="backward">是否向后运行。默认 <c>true</c>。</param>
        public Ani BackwardAll(bool backward = true) => isExpired ? LogExpired(nameof(BackwardAll)) : BackwardAllAndSet(backward);

        /// <summary>
        /// 所有阶段是否都向后运行。
        /// 读取时只有当每个阶段都为 <c>true</c> 才返回 <c>true</c>；
        /// 写入时等价于调用 <see cref="BackwardAll(bool)"/>。
        /// </summary>
        public bool backwardAll
        {
            get
            {
                // 只要有一个阶段不是 backward，就返回 false：
                foreach (var stage in core)
                {
                    if (!stage.backward)
                        return false;
                }

                return true;
            }
            set => BackwardAll(value);
        }

        /// <summary>
        /// 整体切换每个阶段的倒退/前进模式，首先通过 <see cref="backwardAll"/> 判断
        /// 是否是整体的 backward：
        /// </summary> 
        public Ani ToggleBackwardAll() => isExpired ? LogExpired(nameof(ToggleBackwardAll)) : BackwardAllAndSet(!backwardAll);

        /// <summary>
        /// 自动切换每个阶段的倒退/前进模式，注意这是对每个阶段单独
        /// 切换，而不是整体切换。
        /// </summary> 
        public Ani ToggleBackwardStages() => isExpired ? LogExpired(nameof(ToggleBackwardStages)) : ToggleBackwardStagesAndSet();

        /// <summary>
        /// 兼容 DOTween 的 Flip：切换全部阶段的播放方向。
        /// </summary> 
        public Ani FlipAll() => ToggleBackwardAll();

#endregion

#region StagesReverse

        /// <summary>
        /// 把当前所有阶段作为一轮，按反向顺序整体走一遍。
        /// 例如阶段顺序 1 → 2 → 3 会变成 3 → 2 → 1。
        /// <para/>
        /// 等价于对全部阶段建立一次循环（默认 1 轮），并让循环按反向顺序推进。
        /// 注意：这里只改变阶段的推进顺序，不改变每个阶段自身的 <see cref="Backwards"/>。
        /// 如果还需要阶段内部也反向，请配合 <see cref="BackwardAll"/> 使用。
        /// 与 <see cref="Reverse"/> 的区别：<see cref="Reverse"/> 同时会让每个阶段内部
        /// 反向，而本方法只反转阶段顺序。
        /// </summary>
        /// <param name="rounds">反向的轮数。默认 1。</param>
        public Ani StagesReverse(int rounds = 1) => Loop(rounds).LoopModeBackward();

#endregion

#region Ignore

        /// <summary>
        /// 设置是否忽略指定下标的 Tween。
        /// </summary>
        /// <param name="ignore">是否忽略。默认 <c>true</c>。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Ignore(bool ignore = true, TweenRef tween = default, StageRef stage = default) => cantCompile ? LogCantCompile(nameof(Ignore)) : IgnoreAndSet(stage, tween, ignore);

        /// <summary>
        /// 设置是否忽略当前阶段的全部 Tween。
        /// </summary>
        /// <param name="ignore">是否忽略。默认 <c>true</c>。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani IgnoreAll(bool ignore = true, StageRef stage = default) => cantCompile ? LogCantCompile(nameof(IgnoreAll)) : IgnoreAllAndSet(stage, ignore);

        /// <summary>
        /// 只启用指定 <paramref name="tween"/>，并把当前阶段的其他 Tween 全部设为忽略（<c>ignore = true</c>）。
        /// <para/>
        /// 等价于：先对所有 Tween 设置 <c>ignore = true</c>，再把 <paramref name="tween"/> 设回 <c>ignore = false</c>。
        /// 用于"多 Tween 阶段中只让某一个生效"的场景。
        /// <para/>
        /// 与 <see cref="Ignore"/> / <see cref="IgnoreAll"/> 互补：
        /// <list type="bullet">
        /// <item><see cref="Ignore"/>：忽略指定 Tween（其余保持）。</item>
        /// <item><see cref="IgnoreAll"/>：忽略当前阶段全部 Tween。</item>
        /// <item><see cref="Select"/>：只启用指定 Tween，其余全部忽略。</item>
        /// </list>
        /// </summary>
        /// <param name="tween">要保留启用的 Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani Select(TweenRef tween = default, StageRef stage = default) => cantCompile ? LogCantCompile(nameof(Select)) : SelectAndSet(stage, tween);

        /// <summary>
        /// 只启用指定 Tween（写入即调用 <see cref="Select"/>），其余全部忽略。
        /// <para/>
        /// 只写属性，不能读取。
        /// </summary>
        public TweenRef select { set => Select(value); }
        /// <summary>
        /// 当前阶段是否忽略了全部 Tween。
        /// 读取时，若当前阶段没有 Tween 或存在任意一个未忽略的 Tween，则返回 <c>false</c>；
        /// 只有全部 Tween 都被忽略时才返回 <c>true</c>。
        /// 写入时等价于调用 <see cref="IgnoreAll(bool, StageRef)"/>。
        /// </summary>
        public bool ignoreAll
        {
            get
            {
                if (tweenCount == 0) return false;

                // 只要有一个 Tween 没有忽略，就返回 false：
                foreach (ref var tween in _Stage())
                    if (!tween.ignore)
                        return false;

                return true;
            }
            set => IgnoreAll(value);
        }

#endregion

#region Offset

        /// <summary>
        /// 设置指定 Tween 的最终进度偏移量（以 1 为周期循环）。
        /// <para/>
        /// 偏移作用在 Tween 求值用的 t 上（Ease、Increase 之后），
        /// 通过 <see cref="Mathf.Repeat"/> 回绕到 [0,1)，因此支持任意正负 offset，
        /// 无需保证 t + offset 落在 [0,1] 内。
        /// <para/>
        /// 常用于让同一条曲线上的多个元素错开起点，例如履带链节：
        /// <c>offset = i / linkCount</c>。对闭合曲线（圆、圆角矩形）语义自然；
        /// 非闭合曲线（Arc、Wave 等）在 t=1 处会回绕到 offset 处，属预期行为。
        /// </summary>
        /// <param name="offset">进度偏移量，单位为一个完整周期（1 = 绕一圈）。可为任意正负值。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani Offset(float offset, TweenRef tween = default, StageRef stage = default) =>
            isExpired ? LogExpired(nameof(Offset)) : OffsetAndSet(offset, stage, tween);

        /// <summary>
        /// 当前阶段最后一个 Tween 的进度偏移量。
        /// <para/>
        /// 读取时返回该 Tween 的 offset（无 Tween 时为 0）；
        /// 写入时等价于调用 <see cref="Offset(float, TweenRef, StageRef)"/>，
        /// 作用于当前阶段的最后一个 Tween。
        /// </summary>
        public float offset
        {
            get
            {
                var stage = _Stage();
                return stage.tweenCnt == 0 ? 0 : stage.lastTween.offset;
            }
            set => Offset(value);
        }

#endregion

#region PlayAnim

        /// <summary>
        /// 手动播放动画，指定对应进度。如果不支持，则无效果。
        /// 这本身就是个 Raw 方法。
        /// </summary>
        /// <param name="t">动画进度（0-1）。默认 0。</param>
        public Ani PlayAnim(float t = 0) => isExpired ? LogExpired(nameof(PlayAnim)) : PlayAnimImpl(t);

#endregion

#region UpdateTweens

        /// <summary>
        /// 基于当前进度手动更新一帧的 Tweens。一般搭配 Progress 使用，可在暂停时也更新。
        /// </summary>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani UpdateTweens(StageRef stage = default) => isExpired ? LogExpired(nameof(UpdateTweens)) : UpdateTweensAndSet(stage);

        /// <summary>
        /// 对全部阶段的 Tweens 进行一帧的更新。
        /// </summary>
        public Ani UpdateTweensAll() => isExpired ? LogExpired(nameof(UpdateTweensAll)) : UpdateTweensAllAndSet();

#endregion

        /* 以下为Loop配置： */

#region Loop

        /// <summary>
        /// 可以使用Id().Until().Mode(...)
        /// 设置一个阶段的循环。默认为从 0 到最后阶段的无限循环。
        /// </summary>
        /// <param name="begin">循环起始下标。默认 0。</param>
        /// <param name="end">循环结束下标。若为 -1，表示当前总阶段的最后一个下标。</param>
        /// <param name="rounds">循环次数。若为 -1，表示无限循环。</param>
        public Ani Loop(int begin = 0, int end = -1, int rounds = -1) => cantCompile ? LogCantCompile(nameof(Loop)) : LoopAndSet(begin, end, rounds);

        /// <summary>
        /// 使用阶段 ID 指定循环区间。
        /// </summary>
        /// <param name="from">循环起始阶段的 ID。null 表示当前最后一个阶段。</param>
        /// <param name="to">循环结束阶段的 ID。null 表示当前最后一个阶段。</param>
        /// <param name="rounds">循环次数。-1 表示无限循环。</param>
        public Ani Loop(string from, string to, int rounds = -1) => Loop(ToStageIdx(from, nameof(Loop)), ToStageIdx(to, nameof(Loop)), rounds);

        /// <summary>
        /// 便捷重载：设置一个循环。
        /// 自动从第 0 个阶段开始，循环到当前最后一个阶段。
        /// </summary>
        /// <param name="rounds">循环次数。-1 表示无限循环。</param>
        public Ani Loop(int rounds) => Loop(0, -1, rounds);

        /// <summary>
        /// 清除当前 Ani 的 Loop，变为线性调用顺序。可随时改变，哪怕是 Ani 运行时。
        /// </summary>
        public Ani ClearLoop() => isExpired ? LogExpired(nameof(ClearLoop)) : ClearLoopAndSet();

        /// <summary>
        /// 只对当前最后一个阶段设置循环。
        /// </summary>
        /// <param name="rounds">循环次数。若为 -1，表示无限循环。</param>
        public Ani LoopLast(int rounds = -1) => Loop(-1, -1, rounds);

        /// <summary>
        /// 常用模式 LoopYoyo，指定一个轮数，对当前最后一个 Tween 进行 YoyoCycle 模式
        /// 的循环，实际循环次数会乘以 2：
        /// </summary>
        public Ani LoopYoyo(int times = -1) => CycleYoyo().LoopLast(times == -1 ? -1 : times << 1);

        /// <summary>
        /// 只 Yoyo 一次，等价于 LoopYoyo(1)：
        /// </summary>
        public Ani YoyoOnce() => LoopYoyo(1);

        /// <summary>
        /// 带重置的 Loop：等价于 <see cref="ResetOnStage"/> + <see cref="LoopLast"/>。
        /// 每轮循环开始时重置阶段状态（回到起始值），再按 <paramref name="rounds"/> 循环。
        /// </summary>
        public Ani LoopReset(int rounds = -1) => ResetOnStage().LoopLast(rounds);

#endregion

#region LoopMode

        /// <summary>
        /// 设置当前 Loop 的循环模式。至少需要2个阶段才能生效，因为是按1->2->3阶段顺序，或者3->2->1阶段
        /// 顺序调用的。另外，LoopMode 更准确应该叫 Round 模式，即每一轮是怎么循环的。
        /// 但是出于好记、好对应，还是取名叫 LoopMode。
        /// 注意在运行时设置只会在下一轮同步效果。
        /// </summary>
        /// <param name="type">循环模式。</param>
        /// <param name="loopId">Loop 的 ID。若为 null，自动找寻最后一个 Loop。</param>
        public Ani LoopMode(LoopType type, string loopId = null) => cantCompile ? LogCantCompile(nameof(LoopMode)) : LoopModeAndSet(ToLoopIdx(loopId, nameof(LoopMode)), type);

        /// <summary>
        /// 设置当前 Loop 为始终正向播放。
        /// </summary>
        public Ani LoopModeForward(string loopId = null) => LoopMode(LoopType.Forward, loopId);

        /// <summary>
        /// 设置当前 Loop 为始终反向播放。
        /// </summary>
        public Ani LoopModeBackward(string loopId = null) => LoopMode(LoopType.Backward, loopId);

        /// <summary>
        /// 设置当前 Loop 为正向后回放。
        /// </summary>
        public Ani LoopModeRewind(string loopId = null) => LoopMode(LoopType.Rewind, loopId);

        /// <summary>
        /// 设置当前 Loop 为反向后回放。
        /// </summary>
        public Ani LoopModeRewindRev(string loopId = null) => LoopMode(LoopType.RewindRev, loopId);

        /// <summary>
        /// 切换 LoopMode，即从奇数轮正向到反向或反向到正向，同时
        /// 偶数轮也是这样。
        /// </summary>
        public Ani ToggleLoopMode(string loopId = null) => cantCompile ? LogCantCompile(nameof(ToggleLoopMode)) : ToggleLoopModeAndSet(ToLoopIdx(loopId, nameof(ToggleLoopMode)));

#endregion

#region Break

        /// <summary>
        /// 直接指定对应 ID 的 Loop 跳出。
        /// </summary>
        /// <param name="loopId">Loop 的 ID。若为 null，表示最后一个 Loop。</param>
        /// <param name="break">是否跳出。默认 <c>true</c>。</param>
        /// <param name="once">是否只跳出一次。默认 <c>true</c>。</param>
        public Ani Break(string loopId = null, bool @break = true, bool once = true) => isExpired ? LogExpired(nameof(Break)) : BreakAndSet(ToLoopIdx(loopId, nameof(Break)), @break, once);

#endregion

#region Until

        /// <summary>
        /// 设置 Until 条件。Stage、Loop 和 ChainLoop 都可以设置。
        /// Stage 则是 Default 或 AniName 的 PlayType 变到对应的 Until 类型。
        /// 注意 ChainLoop 的 Until 参数 Ani 为 session header，而不一定是当前主调的 Ani。
        /// Loop 的 Until 选项可以把 Loop 设置为到达某个条件自动跳出（返回 true）。
        /// 注意此时 Loop 自动变成无限循环，除非返回 true。
        /// 如果 until 为 null，表示清空此功能，按原先的 rounds 计算轮数；
        /// 如果不为 null，则无限循环除非返回 true。
        /// </summary>
        /// <param name="until">结束条件委托。若为 null，清除该设置。</param>
        /// <param name="id">Stage、Loop 或 ChainLoop 的 ID</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 until 的参数。</param>
        public Ani Until<T>(AniCond<T> until, T arg, string id = null, float timeout = -1) => cantCompile ? LogCantCompile(nameof(Until)) : UntilAndSet(CondCb.From(until, arg, nameof(Until)), id, timeout);

        /// <summary>
        /// Until 的 object 参数版：
        /// </summary>
        public Ani Until(AniCond until, string id = null, float timeout = -1, object arg = null) => cantCompile ? LogCantCompile(nameof(Until)) : UntilAndSet(CondCb.From(until, arg, nameof(Until)), id, timeout);

        /// <summary>
        /// 直接给指定阶段设置 Until 条件。
        /// </summary>
        /// <param name="until">结束条件委托。若为 null，清除该设置。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 until 的参数。</param>
        public Ani StageUntil<T>(AniCond<T> until, T arg, StageRef stage = default, float timeout = -1) => cantCompile ? LogCantCompile(nameof(StageUntil)) : StageUntilImpl(CondCb.From(until, arg, nameof(StageUntil)), stage, timeout);

        /// <summary>
        /// StageUntil 的 object 参数版：
        /// </summary>
        public Ani StageUntil(AniCond until, StageRef stage = default, float timeout = -1, object arg = null) => cantCompile ? LogCantCompile(nameof(StageUntil)) : StageUntilImpl(CondCb.From(until, arg, nameof(StageUntil)), stage, timeout);

        /// <summary>
        /// 直接给指定 ID 的 Loop 设置 Until 条件。
        /// </summary>
        /// <param name="until">结束条件委托。若为 null，清除该设置。</param>
        /// <param name="loopId">Loop 的 ID。若为 null，选择最后一个 Loop。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 until 的参数。</param>
        public Ani LoopUntil<T>(AniCond<T> until, T arg, string loopId = null, float timeout = -1) => cantCompile ? LogCantCompile(nameof(LoopUntil)) : LoopUntilAndSet(CondCb.From(until, arg, nameof(LoopUntil)), ToLoopIdx(loopId, nameof(LoopUntil)), timeout);

        /// <summary>
        /// LoopUntil 的 object 参数版：
        /// </summary>
        public Ani LoopUntil(AniCond until, string loopId = null, float timeout = -1, object arg = null) => cantCompile ? LogCantCompile(nameof(LoopUntil)) : LoopUntilAndSet(CondCb.From(until, arg, nameof(LoopUntil)), ToLoopIdx(loopId, nameof(LoopUntil)), timeout);

        /// <summary>
        /// 直接给指定 ID 的 ChainLoop 设置 Until 条件。
        /// </summary>
        /// <param name="until">结束条件委托。若为 null，清除该设置。</param>
        /// <param name="cLoopId">ChainLoop 的 ID。若为 null，选择最后一个 ChainLoop。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="arg">传给 until 的参数。</param>
        public Ani CLoopUntil<T>(AniCond<T> until, T arg, string cLoopId = null, float timeout = -1) => cantCompile ? LogCantCompile(nameof(CLoopUntil)) : CLoopUntilAndSet(CondCb.From(until, arg, nameof(CLoopUntil)), ToCLoopIdx(cLoopId, nameof(CLoopUntil)), timeout);

        /// <summary>
        /// CLoopUntil 的 object参数版：
        /// </summary>
        public Ani CLoopUntil(AniCond until, string cLoopId = null, float timeout = -1, object arg = null) => cantCompile ? LogCantCompile(nameof(CLoopUntil)) : CLoopUntilAndSet(CondCb.From(until, arg, nameof(CLoopUntil)), ToCLoopIdx(cLoopId, nameof(CLoopUntil)), timeout);

        /// <summary>
        /// 清除 Loop 的 Until 条件，即设置为 null。
        /// 注意这里只是清掉 Until，还会跑原来的 rounds。
        /// 如果清除时还剩没跑完的轮数，需要同时跳出循环，
        /// 请使用 <c>ClearUntil().Break()</c> 或 <see cref="ClearAndBreak"/>。
        /// </summary>
        /// <param name="loopId">Loop 的 ID。若为 null，选择最后一个 Loop。</param>
        public Ani ClearLoopUntil(string loopId = null) => isExpired ? LogExpired(nameof(ClearLoopUntil)) : LoopUntilAndSet(default, ToLoopIdx(loopId, nameof(ClearLoopUntil)), -1);

        /// <summary>
        /// 清除 ChainLoop 的 Until 条件，即设置为 null。
        /// </summary>
        /// <param name="cLoopId">ChainLoop 的 ID。若为 null，选择最后一个 ChainLoop。</param>
        public Ani ClearCLoopUntil(string cLoopId = null) => isExpired ? LogExpired(nameof(ClearCLoopUntil)) : CLoopUntilAndSet(default, ToCLoopIdx(cLoopId, nameof(ClearCLoopUntil)), -1);

        /// <summary>
        /// 清除 Until 设置并跳出当前循环。
        /// </summary>
        /// <param name="loopId">Loop 的 ID。若为 null，选择最后一个 Loop。</param>
        public Ani ClearAndBreak(string loopId = null) => ClearLoopUntil(loopId).Break(loopId);

        /// <summary>
        /// 清除 Chain Loop 的 Until 设置并跳出当前循环。
        /// </summary>
        public Ani ClearAndBreakCLoop(string cloopId = null) => ClearCLoopUntil(cloopId).BreakCLoop(cloopId);

#endregion

        // 对多个阶段每个阶段包含至少一个tween的情况下，并且整体会循环开启 yoyo 模式：

#region OverallCtrl

        /// <summary>
        /// 让最后一个 Loop 在阶段之间来回播放（整体 Yoyo）。
        /// <para/>
        /// 实现方式：
        /// <list type="bullet">
        /// <item>对每个阶段的最后一个 Tween 设置 <see cref="CycleMode.Yoyo"/> 或 <see cref="CycleMode.Rewind"/>。</item>
        /// <item>对最后一个 Loop 设置 <see cref="LoopType.Rewind"/>。</item>
        /// </list>
        /// <para/>
        /// 两者的区别：
        /// <list type="bullet">
        /// <item>
        /// <see cref="CycleMode.Yoyo"/>：交换 from / to。
        /// 例如 A → B 会变成 B → A，缓动曲线方向不变。
        /// </item>
        /// <item>
        /// <see cref="CycleMode.Rewind"/>：把 t 映射为 1 - t。
        /// 例如 A → B 会变成 A → B 的进度反向，但 from / to 不变。
        /// 缓动曲线也会反向，例如 OutQuad 在反向时会变成从终点出发的“慢起快落”。
        /// </item>
        /// </list>
        /// <para/>
        /// 举例：
        /// <list type="bullet">
        /// <item>
        /// 位移 A → B，使用 CycleYoyo：偶数轮变成 B → A，和正常往返一致。
        /// </item>
        /// <item>
        /// 位移 A → B，使用 CycleRewind：偶数轮仍从 A 出发，但进度从 1 到 0，
        /// 视觉上也是 A → B 的反向，只是缓动也反了。
        /// </item>
        /// <item>
        /// 旋转 0° → 360°，使用 CycleRewind：偶数轮会从 360° 回到 0°，
        /// 配合缓动反向，视觉上更像“倒放”。
        /// </item>
        /// </list>
        /// 按需求选择即可。
        /// </summary>
        /// <param name="cycleYoyo">true 使用 CycleYoyo，false 使用 CycleRewind。默认 true。</param>
        /// <param name="loopId">Loop 的 ID。若为 <c>null</c>，表示最后一个 Loop。</param>
        public Ani Yoyo(bool cycleYoyo = true, string loopId = null) => ForEach(static c => c.ani.Cycle(c.arg ? CycleMode.Yoyo : CycleMode.Rewind), cycleYoyo).LoopModeAndSet(ToLoopIdx(loopId, nameof(Yoyo)), LoopType.Rewind);

        /// <summary>
        /// 整体反向：把当前 Ani 的多阶段整体反向运行。
        /// 如果只有一个阶段直接使用 <see cref="Backwards"/> 即可。
        /// 等价于对所有阶段启用 <see cref="BackwardAll"/>，
        /// 并让循环按反向顺序推进（从最后一个阶段往回走，如 … → 3 → 2 → 1）。
        /// <para/>
        /// 因此对于路径/形状类动画，调用一次即可实现自动反向播放。
        /// 比如：go.Triangle(...).Reverse();
        /// </summary>
        /// <param name="reverse">是否开启 reverse。true 为开启，false 则表示正向设置</param>
        /// <param name="loopId">Loop 的 ID。若为 <c>null</c>，表示最后一个 Loop。</param>
        public Ani Reverse(bool reverse = true, string loopId = null) => reverse ? BackwardAll().LoopModeAndSet(ToLoopIdx(loopId, nameof(Reverse)), LoopType.Backward) :
            BackwardAll(false).LoopModeAndSet(ToLoopIdx(loopId, nameof(Reverse)), LoopType.Forward);

        /// <summary>
        /// 切换 Reverse &lt;-&gt; Forward，注意切换的标准是按 <see cref="backwardAll"/> 来
        /// 确定的。 
        /// </summary>
        /// <param name="loopId">Loop 的 ID。若为 <c>null</c>，表示最后一个 Loop。</param>
        public Ani ToggleReverse(string loopId = null)
        {
            if (isExpired) return LogExpired(nameof(ToggleReverse));

            var backwardAll = this.backwardAll;
            return BackwardAllAndSet(!backwardAll).LoopModeAndSet(ToLoopIdx(loopId, nameof(ToggleReverse)), backwardAll ? LoopType.Forward : LoopType.Backward);
        }

#endregion

#endregion
    }
}