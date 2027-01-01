namespace EasyAniLib
{
    partial struct Ani
    {
        /// <summary>
        /// 启动一个协程式的 Tick 任务：在 <paramref name="time"/> 秒内每帧调用 <paramref name="update"/>，
        /// 直到时间结束或被 Stop/Dispose。
        /// <para/>
        /// 语义上类似协程（长期运行、可暂停/恢复/停止），但 API 命名用 Tick，
        /// 因为它本质是“用 Ani 的每帧播放驱动一个回调”。返回的 Ani 句柄可以 Pause/Resume/Stop/Dispose。
        /// <para/>
        /// 示例：
        /// <code>
        /// // 每帧打印一次，5 秒后自动结束：
        /// Ani.Tick(c => Debug.Log(c.ani.progress), time: 5f);
        ///
        /// // 带参数版本，条件满足时手动停止：
        /// var tick = Ani.Tick(static c =>
        /// {
        ///     if (c.arg.condition) c.ani.Stop();
        /// }, myArg, float.MaxValue);
        /// </code>
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="update">每帧回调，参数为 <see cref="AniAction{T}"/>（包含 Ani 和 arg）。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="float.MaxValue"/>，即无限。</param>
        /// <returns>驱动该 Tick 的 Ani 句柄，可用于 Pause/Resume/Stop/Dispose。</returns>
        public static Ani Tick<T>(AniAction<T> update, T arg, float time = float.MaxValue) => TickImpl(update, arg, time);

        /// <summary>
        /// 启动一个协程式的 Tick 任务（object 参数版）：在 <paramref name="time"/> 秒内每帧调用 <paramref name="update"/>。
        /// 返回的 Ani 句柄可 Pause/Resume/Stop/Dispose。
        /// </summary>
        /// <param name="update">每帧回调。</param>
        /// <param name="arg">传给回调的额外参数，可为 null。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="float.MaxValue"/>，即无限。</param>
        /// <returns>驱动该 Tick 的 Ani 句柄。</returns>
        public static Ani Tick(AniAction update, float time = float.MaxValue, object arg = null) => TickImpl(update, arg, time);
    }
}