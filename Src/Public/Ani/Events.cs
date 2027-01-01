#if UNITY_7000_0_OR_NEWER
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
#region Events

        // ================= OnInit =================
        /// <summary>注册初始化事件回调（泛型参数版），仅在第一次 Play 时触发一次。</summary>
        public Ani OnInit<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnInit)) : OnInitAndSet(Cb.From(cb, arg, nameof(OnInit)));

        /// <summary>注册初始化事件回调（object 参数版），仅在第一次 Play 时触发一次。</summary>
        public Ani OnInit(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnInit)) : OnInitAndSet(Cb.From(cb, arg, nameof(OnInit)));

        // ================= OnPlay =================
        /// <summary>注册 Play 时触发的事件回调（泛型参数版）。</summary>
        public Ani OnPlay<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnPlay)) : OnPlayAndSet(Cb.From(cb, arg, nameof(OnPlay)));

        /// <summary>注册 Play 时触发的事件回调（object 参数版）。</summary>
        public Ani OnPlay(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnPlay)) : OnPlayAndSet(Cb.From(cb, arg, nameof(OnPlay)));

        // ================= OnDelaying =================
        /// <summary>注册全局延迟中持续触发的事件回调（泛型参数版）。</summary>
        public Ani OnDelaying<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnDelaying)) : OnDelayingAndSet(Cb.From(cb, arg, nameof(OnDelaying)));

        /// <summary>注册全局延迟中持续触发的事件回调（object 参数版）。</summary>
        public Ani OnDelaying(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnDelaying)) : OnDelayingAndSet(Cb.From(cb, arg, nameof(OnDelaying)));

        // ================= OnDelayingOnce =================
        /// <summary>注册全局延迟中触发一次的事件回调（泛型参数版），仅在第一次满足条件时触发。</summary>
        public Ani OnDelayingOnce<T, U>(AniCond<T> cond, AniAction<U> cb, T condArg, U arg) => cantCompile ? LogCantCompile(nameof(OnDelayingOnce)) : OnDelayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnDelayingOnce)), Cb.From(cb, arg, nameof(OnDelayingOnce)));

        /// <summary>注册全局延迟中触发一次的事件回调（object 参数版）。</summary>
        public Ani OnDelayingOnce(AniCond cond, AniAction cb, object condArg = null, object arg = null) => cantCompile ? LogCantCompile(nameof(OnDelayingOnce)) : OnDelayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnDelayingOnce)), Cb.From(cb, arg, nameof(OnDelayingOnce)));

        // ================= OnPlaying =================
        /// <summary>注册全局播放中持续触发的事件回调（泛型参数版）。</summary>
        public Ani OnPlaying<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnPlaying)) : OnPlayingAndSet(Cb.From(cb, arg, nameof(OnPlaying)));

        /// <summary>注册全局播放中持续触发的事件回调（object 参数版）。</summary>
        public Ani OnPlaying(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnPlaying)) : OnPlayingAndSet(Cb.From(cb, arg, nameof(OnPlaying)));

        // ================= OnPlayingOnce =================
        /// <summary>注册全局播放中触发一次的事件回调（泛型参数版），仅在第一次满足条件时触发。</summary>
        public Ani OnPlayingOnce<T, U>(AniCond<T> cond, AniAction<U> cb, T condArg, U arg) => cantCompile ? LogCantCompile(nameof(OnPlayingOnce)) : OnPlayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnPlayingOnce)), Cb.From(cb, arg, nameof(OnPlayingOnce)));

        /// <summary>注册全局播放中触发一次的事件回调（object 参数版）。</summary>
        public Ani OnPlayingOnce(AniCond cond, AniAction cb, object condArg = null, object arg = null) => cantCompile ? LogCantCompile(nameof(OnPlayingOnce)) : OnPlayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnPlayingOnce)), Cb.From(cb, arg, nameof(OnPlayingOnce)));

        /// <summary>
        /// 指定总阶段进度，然后在大于等于这个进度时触发回调，等价于 <see cref="OnPlayingOnce"/>:
        /// </summary>
        public Ani OnAtProgress<T>(float progress, AniAction<T> cb, T arg)
        {
            var ctx = Ctx.Spawn(this).F1(progress);

            return OnPlayingOnce(c => c.ani.totalProgress >= c.arg.f1, cb, ctx, arg)
                .SetReturnCtx(ctx);
        }

        /// <summary>
        /// OnAtProgress 的 object 参数版：
        /// </summary>
        public Ani OnAtProgress(float progress, AniAction cb, object arg = null)
        {
            var ctx = Ctx.Spawn(this).F1(progress);

            return OnPlayingOnce(c => c.ani.totalProgress >= ((Ctx)c.arg).f1, cb, ctx, arg)
                .SetReturnCtx(ctx);
        }

        // ================= OnEndOfPlaying =================
        /// <summary>注册播放即将结束时触发的事件回调（泛型参数版）。</summary>
        public Ani OnEndOfPlaying<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnEndOfPlaying)) : OnEndOfPlayingAndSet(Cb.From(cb, arg, nameof(OnEndOfPlaying)));

        /// <summary>注册播放即将结束时触发的事件回调（object 参数版）。</summary>
        public Ani OnEndOfPlaying(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnEndOfPlaying)) : OnEndOfPlayingAndSet(Cb.From(cb, arg, nameof(OnEndOfPlaying)));

        // ================= OnRewind =================
        /// <summary>注册倒带时触发的事件回调（泛型参数版）。</summary>
        public Ani OnRewind<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnRewind)) : OnRewindAndSet(Cb.From(cb, arg, nameof(OnRewind)));

        /// <summary>注册倒带时触发的事件回调（object 参数版）。</summary>
        public Ani OnRewind(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnRewind)) : OnRewindAndSet(Cb.From(cb, arg, nameof(OnRewind)));

        // ================= OnPause =================
        /// <summary>注册暂停时触发的事件回调（泛型参数版）。</summary>
        public Ani OnPause<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnPause)) : OnPauseAndSet(Cb.From(cb, arg, nameof(OnPause)));

        /// <summary>注册暂停时触发的事件回调（object 参数版）。</summary>
        public Ani OnPause(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnPause)) : OnPauseAndSet(Cb.From(cb, arg, nameof(OnPause)));

        // ================= OnResume =================
        /// <summary>注册恢复时触发的事件回调（泛型参数版）。</summary>
        public Ani OnResume<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnResume)) : OnResumeAndSet(Cb.From(cb, arg, nameof(OnResume)));

        /// <summary>注册恢复时触发的事件回调（object 参数版）。</summary>
        public Ani OnResume(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnResume)) : OnResumeAndSet(Cb.From(cb, arg, nameof(OnResume)));

        // ================= OnStop =================
        /// <summary>注册停止时触发的事件回调（泛型参数版）。</summary>
        public Ani OnStop<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStop)) : OnStopAndSet(Cb.From(cb, arg, nameof(OnStop)));

        /// <summary>注册停止时触发的事件回调（object 参数版）。</summary>
        public Ani OnStop(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStop)) : OnStopAndSet(Cb.From(cb, arg, nameof(OnStop)));

        // ================= OnDispose =================
        /// <summary>注册释放时触发的事件回调（泛型参数版）。</summary>
        public Ani OnDispose<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnDispose)) : OnDisposeAndSet(Cb.From(cb, arg, nameof(OnDispose)));

        /// <summary>注册释放时触发的事件回调（object 参数版）。</summary>
        public Ani OnDispose(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnDispose)) : OnDisposeAndSet(Cb.From(cb, arg, nameof(OnDispose)));

        // ================= OnComplete =================
        /// <summary>注册动画完成时触发的事件回调（泛型参数版）。</summary>
        public Ani OnComplete<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnComplete)) : OnCompleteAndSet(Cb.From(cb, arg, nameof(OnComplete)));

        /// <summary>注册动画完成时触发的事件回调（object 参数版）。</summary>
        public Ani OnComplete(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnComplete)) : OnCompleteAndSet(Cb.From(cb, arg, nameof(OnComplete)));

        /// <summary>OnComplete 的语义化别名（泛型参数版）。</summary>
        public Ani Then<T>(AniAction<T> cb, T arg) => OnComplete(cb, arg);

        /// <summary>OnComplete 的语义化别名（object 参数版）。</summary>
        public Ani Then(AniAction cb, object arg = null) => OnComplete(cb, arg);

        // ================= OnEnd =================
        /// <summary>注册动画结束时（正常结束 + Stop）触发的事件回调（泛型参数版）。</summary>
        public Ani OnEnd<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnEnd)) : OnEndAndSet(Cb.From(cb, arg, nameof(OnEnd)));

        /// <summary>注册动画结束时（正常结束 + Stop）触发的事件回调（object 参数版）。</summary>
        public Ani OnEnd(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnEnd)) : OnEndAndSet(Cb.From(cb, arg, nameof(OnEnd)));

        // ================= OnReturn =================
        /// <summary>在归还对象池时触发的事件回调（泛型参数版）。</summary>
        public Ani OnReturn<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnReturn)) : OnReturnAndSet(Cb.From(cb, arg, nameof(OnReturn)));

        /// <summary>在归还对象池时触发的事件回调（object 参数版）。</summary>
        public Ani OnReturn(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnReturn)) : OnReturnAndSet(Cb.From(cb, arg, nameof(OnReturn)));

        // ================= OnFinal =================
        /// <summary>
        /// 在 OnEnd 时机 + OnReturn 时都会调用的事件，同时调用时保证只调用一次：
        /// </summary>
        public Ani OnFinal<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnFinal)) : OnFinalAndSet(Cb.From(cb, arg, nameof(OnFinal)));

        /// <summary>
        /// 在 OnEnd 时机 + OnReturn 时都会调用的事件，但是当生命周期是 OneShot 时，
        /// 调用了 Stop 那么只会触发一次（object 版）；
        /// </summary>
        public Ani OnFinal(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnFinal)) : OnFinalAndSet(Cb.From(cb, arg, nameof(OnFinal)));

        // ================= OnStageStart =================
        /// <summary>注册阶段开始时触发的事件回调（泛型参数版）。</summary>
        public Ani OnStageStart<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStageStart)) : OnStageStartAndSet(Cb.From(cb, arg, nameof(OnStageStart)));

        /// <summary>注册阶段开始时触发的事件回调（object 参数版）。</summary>
        public Ani OnStageStart(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStageStart)) : OnStageStartAndSet(Cb.From(cb, arg, nameof(OnStageStart)));

        // ================= OnStageDelaying =================
        /// <summary>注册阶段延迟中持续触发的事件回调（泛型参数版）。</summary>
        public Ani OnStageDelaying<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStageDelaying)) : OnStageDelayingAndSet(Cb.From(cb, arg, nameof(OnStageDelaying)));

        /// <summary>注册阶段延迟中持续触发的事件回调（object 参数版）。</summary>
        public Ani OnStageDelaying(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStageDelaying)) : OnStageDelayingAndSet(Cb.From(cb, arg, nameof(OnStageDelaying)));

        // ================= OnStageDelayingOnce =================
        /// <summary>注册阶段延迟中触发一次的事件回调（泛型参数版），仅在第一次满足条件时触发。</summary>
        public Ani OnStageDelayingOnce<T, U>(AniCond<T> cond, AniAction<U> cb, T condArg, U arg) => cantCompile ? LogCantCompile(nameof(OnStageDelayingOnce)) : OnStageDelayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnStageDelayingOnce)), Cb.From(cb, arg, nameof(OnStageDelayingOnce)));

        /// <summary>注册阶段延迟中触发一次的事件回调（object 参数版）。</summary>
        public Ani OnStageDelayingOnce(AniCond cond, AniAction cb, object condArg = null, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStageDelayingOnce)) : OnStageDelayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnStageDelayingOnce)), Cb.From(cb, arg, nameof(OnStageDelayingOnce)));

        /// <summary>注册阶段延迟开始时触发的事件回调（泛型参数版）。</summary>
        public Ani OnStageDelayStart<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStageDelayStart)) : OnStageDelayStartAndSet(Cb.From(cb, arg, nameof(OnStageDelayStart)));

        /// <summary>注册阶段延迟开始时触发的事件回调（object 参数版）。</summary>
        public Ani OnStageDelayStart(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStageDelayStart)) : OnStageDelayStartAndSet(Cb.From(cb, arg, nameof(OnStageDelayStart)));

        /// <summary>注册阶段延迟结束时触发的事件回调（泛型参数版）。</summary>
        public Ani OnStageDelayOver<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStageDelayOver)) : OnStageDelayOverAndSet(Cb.From(cb, arg, nameof(OnStageDelayOver)));

        /// <summary>注册阶段延迟结束时触发的事件回调（object 参数版）。</summary>
        public Ani OnStageDelayOver(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStageDelayOver)) : OnStageDelayOverAndSet(Cb.From(cb, arg, nameof(OnStageDelayOver)));

        // ================= OnStagePlaying =================
        /// <summary>注册阶段播放中持续触发的事件回调（泛型参数版）。</summary>
        public Ani OnStagePlaying<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStagePlaying)) : OnStagePlayingAndSet(Cb.From(cb, arg, nameof(OnStagePlaying)));

        /// <summary>注册阶段播放中持续触发的事件回调（object 参数版）。</summary>
        public Ani OnStagePlaying(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStagePlaying)) : OnStagePlayingAndSet(Cb.From(cb, arg, nameof(OnStagePlaying)));

        // ================= OnStagePlayingOnce =================
        /// <summary>注册阶段播放中触发一次的事件回调（泛型参数版），仅在第一次满足条件时触发。</summary>
        public Ani OnStagePlayingOnce<T, U>(AniCond<T> cond, AniAction<U> cb, T condArg, U arg) => cantCompile ? LogCantCompile(nameof(OnStagePlayingOnce)) : OnStagePlayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnStagePlayingOnce)), Cb.From(cb, arg, nameof(OnStagePlayingOnce)));

        /// <summary>注册阶段播放中触发一次的事件回调（object 参数版）。</summary>
        public Ani OnStagePlayingOnce(AniCond cond, AniAction cb, object condArg = null, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStagePlayingOnce)) : OnStagePlayingOnceAndSet(CondCb.From(cond, condArg, nameof(OnStagePlayingOnce)), Cb.From(cb, arg, nameof(OnStagePlayingOnce)));

        /// <summary>
        /// 指定阶段进度，然后在大于等于这个进度时触发回调，等价于 <see cref="OnStagePlayingOnce"/>:
        /// </summary>
        public Ani OnAtStageProgress<T>(float progress, AniAction<T> cb, T arg)
        {
            var ctx = Ctx.Spawn(this).F1(progress);

            return OnStagePlayingOnce(c => c.ani.progress >= c.arg.f1, cb, ctx, arg)
                .SetReturnCtx(ctx);
        }

        /// <summary>
        /// OnAtStageProgress 的 object 参数版：
        /// </summary>
        public Ani OnAtStageProgress(float progress, AniAction cb, object arg = null)
        {
            var ctx = Ctx.Spawn(this).F1(progress);

            return OnStagePlayingOnce(c => c.ani.progress >= ((Ctx)c.arg).f1, cb, ctx, arg)
                .SetReturnCtx(ctx);
        }

        // ================= OnStageComplete =================
        /// <summary>注册阶段完成时触发的事件回调（泛型参数版）。</summary>
        public Ani OnStageComplete<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnStageComplete)) : OnStageCompleteAndSet(Cb.From(cb, arg, nameof(OnStageComplete)));

        /// <summary>注册阶段完成时触发的事件回调（object 参数版）。</summary>
        public Ani OnStageComplete(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnStageComplete)) : OnStageCompleteAndSet(Cb.From(cb, arg, nameof(OnStageComplete)));

        // ================= Chain 事件 =================
        /// <summary>注册 Chain 暂停时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainPause<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainPause)) : OnChainPauseAndSet(Cb.From(cb, arg, nameof(OnChainPause)));

        /// <summary>注册 Chain 暂停时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainPause(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainPause)) : OnChainPauseAndSet(Cb.From(cb, arg, nameof(OnChainPause)));

        /// <summary>注册 Chain 重启时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainResume<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainResume)) : OnChainResumeAndSet(Cb.From(cb, arg, nameof(OnChainResume)));

        /// <summary>注册 Chain 重启时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainResume(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainResume)) : OnChainResumeAndSet(Cb.From(cb, arg, nameof(OnChainResume)));

        /// <summary>注册 Chain 停止时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainStop<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainStop)) : OnChainStopAndSet(Cb.From(cb, arg, nameof(OnChainStop)));

        /// <summary>注册 Chain 停止时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainStop(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainStop)) : OnChainStopAndSet(Cb.From(cb, arg, nameof(OnChainStop)));

        /// <summary>注册 Chain 结束时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainEnd<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainEnd)) : OnChainEndAndSet(Cb.From(cb, arg, nameof(OnChainEnd)));

        /// <summary>注册 Chain 结束时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainEnd(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainEnd)) : OnChainEndAndSet(Cb.From(cb, arg, nameof(OnChainEnd)));

        /// <summary>注册 Chain 倒带时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainRewind<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainRewind)) : OnChainRewindAndSet(Cb.From(cb, arg, nameof(OnChainRewind)));

        /// <summary>注册 Chain 倒带时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainRewind(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainRewind)) : OnChainRewindAndSet(Cb.From(cb, arg, nameof(OnChainRewind)));

        /// <summary>注册 Chain 完成时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainComplete<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainComplete)) : OnChainCompleteAndSet(Cb.From(cb, arg, nameof(OnChainComplete)));

        /// <summary>注册 Chain 完成时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainComplete(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainComplete)) : OnChainCompleteAndSet(Cb.From(cb, arg, nameof(OnChainComplete)));

        /// <summary>注册 Chain Dispose 时触发的事件回调（泛型参数版）。</summary>
        public Ani OnChainDispose<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(OnChainDispose)) : OnChainDisposeAndSet(Cb.From(cb, arg, nameof(OnChainDispose)));

        /// <summary>注册 Chain Dispose 时触发的事件回调（object 参数版）。</summary>
        public Ani OnChainDispose(AniAction cb, object arg = null) => cantCompile ? LogCantCompile(nameof(OnChainDispose)) : OnChainDisposeAndSet(Cb.From(cb, arg, nameof(OnChainDispose)));

#endregion

#region Event Operations

        /// <summary>
        /// 按事件类型注册回调（泛型参数版）。
        /// <para/>
        /// 非 Once 事件（<see cref="Event.OnInit"/> / <see cref="Event.OnPlay"/> 等）使用本方法。
        /// Once 事件（<see cref="Event.OnDelayingOnce"/> 等）请用 <see cref="AddOnceEvent{T,U}(Event, AniCond{T}, AniAction{U}, T, U)"/>。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="type">事件类型。</param>
        /// <param name="cb">回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani AddEvent<T>(Event type, AniAction<T> cb, T arg)
            => cantCompile ? LogCantCompile(nameof(AddEvent)) : AddEventImpl(type, Cb.From(cb, arg, nameof(AddEvent)));

        /// <summary>
        /// 按事件类型注册回调（object 参数版）。
        /// </summary>
        /// <param name="type">事件类型。</param>
        /// <param name="cb">回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani AddEvent(Event type, AniAction cb, object arg = null)
            => cantCompile ? LogCantCompile(nameof(AddEvent)) : AddEventImpl(type, Cb.From(cb, arg, nameof(AddEvent)));

        /// <summary>
        /// 按事件类型注册 Once 条件回调（泛型条件 + 泛型回调）。
        /// </summary>
        public Ani AddOnceEvent<T, U>(Event type, AniCond<T> cond, AniAction<U> cb, T condArg, U arg)
            => cantCompile ? LogCantCompile(nameof(AddOnceEvent)) : AddOnceEventImpl(type, CondCb.From(cond, condArg, nameof(AddOnceEvent)), Cb.From(cb, arg, nameof(AddOnceEvent)));

        /// <summary>
        /// 按事件类型注册 Once 条件回调（object 条件 + object 回调）。
        /// </summary>
        public Ani AddOnceEvent(Event type, AniCond cond, AniAction cb, object condArg = null, object arg = null)
            => cantCompile ? LogCantCompile(nameof(AddOnceEvent)) : AddOnceEventImpl(type, CondCb.From(cond, condArg, nameof(AddOnceEvent)), Cb.From(cb, arg, nameof(AddOnceEvent)));

        /// <summary>
        /// 按事件类型移除回调。
        /// </summary>
        /// <param name="type">事件类型。</param>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveEvent(Event type, object cb)
            => isExpired ? LogExpired(nameof(RemoveEvent)) : RemoveEventImpl(type, cb);

        /// <summary>
        /// 按事件类型获取已注册的回调数量。
        /// </summary>
        /// <param name="type">事件类型。</param>
        public int EventCount(Event type)
        {
            if (isExpired)
            {
                LogExpired(nameof(EventCount));
                return 0;
            }

            return EventCountImpl(type);
        }

        /// <summary>
        /// 按事件类型清空全部回调。
        /// </summary>
        /// <param name="type">事件类型。</param>
        public void ClearEvent(Event type)
        {
            if (isExpired)
            {
                LogExpired(nameof(ClearEvent));
                return;
            }

            ClearEventImpl(type);
        }

#endregion

#region Remove Events

        /// <summary>
        /// 移除初始化事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnInit(object cb) => isExpired ? LogExpired(nameof(RemoveOnInit)) : RemoveOnInitAndSet(cb);

        /// <summary>
        /// 移除 Play 事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnPlay(object cb) => isExpired ? LogExpired(nameof(RemoveOnPlay)) : RemoveOnPlayAndSet(cb);

        /// <summary>
        /// 移除阶段开始时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStageStart(object cb) => isExpired ? LogExpired(nameof(RemoveOnStageStart)) : RemoveOnStageStartAndSet(cb);

        /// <summary>
        /// 移除阶段延迟中触发一次的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStageDelayingOnce(object cb) => isExpired ? LogExpired(nameof(RemoveOnStageDelayingOnce)) : RemoveOnStageDelayingOnceAndSet(cb);

        /// <summary>
        /// 移除阶段延迟中持续触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStageDelaying(object cb) => isExpired ? LogExpired(nameof(RemoveOnStageDelaying)) : RemoveOnStageDelayingAndSet(cb);

        /// <summary>
        /// 移除全局延迟中持续触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnDelaying(object cb) => isExpired ? LogExpired(nameof(RemoveOnDelaying)) : RemoveOnDelayingAndSet(cb);

        /// <summary>
        /// 移除全局延迟中触发一次的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnDelayingOnce(object cb) => isExpired ? LogExpired(nameof(RemoveOnDelayingOnce)) : RemoveOnDelayingOnceAndSet(cb);

        /// <summary>
        /// 移除阶段延迟开始时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStageDelayStart(object cb) => isExpired ? LogExpired(nameof(RemoveOnStageDelayStart)) : RemoveOnStageDelayStartAndSet(cb);

        /// <summary>
        /// 移除阶段延迟结束时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStageDelayOver(object cb) => isExpired ? LogExpired(nameof(RemoveOnStageDelayOver)) : RemoveOnStageDelayOverAndSet(cb);

        /// <summary>
        /// 移除阶段播放中触发一次的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStagePlayingOnce(object cb) => isExpired ? LogExpired(nameof(RemoveOnStagePlayingOnce)) : RemoveOnStagePlayingOnceAndSet(cb);

        /// <summary>
        /// 移除阶段播放中持续触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStagePlaying(object cb) => isExpired ? LogExpired(nameof(RemoveOnStagePlaying)) : RemoveOnStagePlayingAndSet(cb);

        /// <summary>
        /// 移除全局播放中持续触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnPlaying(object cb) => isExpired ? LogExpired(nameof(RemoveOnPlaying)) : RemoveOnPlayingAndSet(cb);

        /// <summary>
        /// 移除全局播放中触发一次的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnPlayingOnce(object cb) => isExpired ? LogExpired(nameof(RemoveOnPlayingOnce)) : RemoveOnPlayingOnceAndSet(cb);

        /// <summary>
        /// 移除播放即将结束时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnEndOfPlaying(object cb) => isExpired ? LogExpired(nameof(RemoveOnEndOfPlaying)) : RemoveOnEndOfPlayingAndSet(cb);

        /// <summary>
        /// 移除倒带时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnRewind(object cb) => isExpired ? LogExpired(nameof(RemoveOnRewind)) : RemoveOnRewindAndSet(cb);

        /// <summary>
        /// 移除暂停时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnPause(object cb) => isExpired ? LogExpired(nameof(RemoveOnPause)) : RemoveOnPauseAndSet(cb);

        /// <summary>
        /// 移除恢复时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnResume(object cb) => isExpired ? LogExpired(nameof(RemoveOnResume)) : RemoveOnResumeAndSet(cb);

        /// <summary>
        /// 移除停止时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStop(object cb) => isExpired ? LogExpired(nameof(RemoveOnStop)) : RemoveOnStopAndSet(cb);

        /// <summary>
        /// 移除释放时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnDispose(object cb) => isExpired ? LogExpired(nameof(RemoveOnDispose)) : RemoveOnDisposeAndSet(cb);

        /// <summary>
        /// 移除阶段完成时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnStageComplete(object cb) => isExpired ? LogExpired(nameof(RemoveOnStageComplete)) : RemoveOnStageCompleteAndSet(cb);

        /// <summary>
        /// 移除动画完成时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnComplete(object cb) => isExpired ? LogExpired(nameof(RemoveOnComplete)) : RemoveOnCompleteAndSet(cb);

        /// <summary>
        /// 移除动画结束时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnEnd(object cb) => isExpired ? LogExpired(nameof(RemoveOnEnd)) : RemoveOnEndAndSet(cb);

        /// <summary>
        /// 移除动 OnEnd + OnReturn 事件同时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnFinal(object cb) => isExpired ? LogExpired(nameof(RemoveOnFinal)) : RemoveOnFinalAndSet(cb);

        /// <summary>
        /// 移除归还对象池时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnReturn(object cb) => isExpired ? LogExpired(nameof(RemoveOnReturn)) : RemoveOnReturnAndSet(cb);

        /// <summary>
        /// 移除 Chain 暂停时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainPause(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainPauseAndSet(cb);

        /// <summary>
        /// 移除 Chain 重启时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainResume(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainResumeAndSet(cb);

        /// <summary>
        /// 移除 Chain 停止时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainStop(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainStopAndSet(cb);

        /// <summary>
        /// 移除 Chain 结束时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainEnd(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainEndAndSet(cb);

        /// <summary>
        /// 移除 Chain 倒带时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainRewind(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainRewindAndSet(cb);

        /// <summary>
        /// 移除 Chain 完成时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainComplete(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainCompleteAndSet(cb);

        /// <summary>
        /// 移除 Chain Dispose时触发的事件回调。
        /// </summary>
        /// <param name="cb">要移除的回调委托。</param>
        public Ani RemoveOnChainDispose(object cb) => isExpired ? LogExpired(nameof(RemoveOnChainComplete)) : RemoveOnChainDisposeAndSet(cb);

#endregion
    }

#region EventProxy

    /// <summary>
    /// 事件代理：指定某个事件，通过 <c>+=</c> 注册回调。
    /// 支持泛型参数版、object 参数版、Once 条件版。
    /// </summary>
    public readonly struct EventProxy
    {
        public readonly Event type;
        public readonly Ani ani;

        public EventProxy(Event type, Ani ani)
        {
            this.type = type;
            this.ani = ani;
        }

        /// <summary>注册 object 参数版事件回调（带参数）。</summary>
        public static EventProxy operator +(EventProxy proxy, (AniAction cb, object arg) pair)
        {
            proxy.ani.AddEvent(proxy.type, pair.cb, pair.arg);
            return proxy;
        }

        /// <summary>注册 object 参数版事件回调（无参数）。</summary>
        public static EventProxy operator +(EventProxy proxy, AniAction cb)
        {
            proxy.ani.AddEvent(proxy.type, cb);
            return proxy;
        }

        /// <summary>注册 Once 条件版事件回调（object cond + object cb，带参数）。</summary>
        public static EventProxy operator +(EventProxy proxy, (AniCond cond, AniAction cb, object condArg, object arg) tuple)
        {
            proxy.ani.AddOnceEvent(proxy.type, tuple.cond, tuple.cb, tuple.condArg, tuple.arg);
            return proxy;
        }

        /// <summary>注册 Once 条件版事件回调（object cond + object cb，无参数）。</summary>
        public static EventProxy operator +(EventProxy proxy, (AniCond cond, AniAction cb) pair)
        {
            proxy.ani.AddOnceEvent(proxy.type, pair.cond, pair.cb);
            return proxy;
        }

        /// <summary>移除事件回调（object 委托）。</summary>
        public static EventProxy operator -(EventProxy proxy, object cb)
        {
            proxy.ani.RemoveEvent(proxy.type, cb);
            return proxy;
        }

        /// <summary>当前事件已注册的回调数量。</summary>
        public int count => ani.EventCount(type);

        /// <summary>当前是否一个事件也没有？</summary>
        public bool isEmpty => count == 0;

        /// <summary>清空当前事件的全部回调。</summary>
        public void Clear() => ani.ClearEvent(type);
    }

    partial struct Ani
    {
        /// <summary>初始化事件代理，支持 <c>+=</c> / <c>-=</c> 注册 / 移除回调。</summary>
        public EventProxy onInit { get => new(Event.OnInit, this); set { } }
        /// <summary>Play 事件代理。</summary>
        public EventProxy onPlay { get => new(Event.OnPlay, this); set { } }
        /// <summary>阶段开始事件代理。</summary>
        public EventProxy onStageStart { get => new(Event.OnStageStart, this); set { } }
        /// <summary>阶段延迟中触发一次事件代理。</summary>
        public EventProxy onStageDelayingOnce { get => new(Event.OnStageDelayingOnce, this); set { } }
        /// <summary>阶段延迟中持续触发事件代理。</summary>
        public EventProxy onStageDelaying { get => new(Event.OnStageDelaying, this); set { } }
        /// <summary>全局延迟中持续触发事件代理。</summary>
        public EventProxy onDelaying { get => new(Event.OnDelaying, this); set { } }
        /// <summary>全局延迟中触发一次事件代理。</summary>
        public EventProxy onDelayingOnce { get => new(Event.OnDelayingOnce, this); set { } }
        /// <summary>阶段延迟开始事件代理。</summary>
        public EventProxy onStageDelayStart { get => new(Event.OnStageDelayStart, this); set { } }
        /// <summary>阶段延迟结束事件代理。</summary>
        public EventProxy onStageDelayOver { get => new(Event.OnStageDelayOver, this); set { } }
        /// <summary>阶段播放中触发一次事件代理。</summary>
        public EventProxy onStagePlayingOnce { get => new(Event.OnStagePlayingOnce, this); set { } }
        /// <summary>阶段播放中持续触发事件代理。</summary>
        public EventProxy onStagePlaying { get => new(Event.OnStagePlaying, this); set { } }
        /// <summary>全局播放中持续触发事件代理。</summary>
        public EventProxy onPlaying { get => new(Event.OnPlaying, this); set { } }
        /// <summary>全局播放中触发一次事件代理。</summary>
        public EventProxy onPlayingOnce { get => new(Event.OnPlayingOnce, this); set { } }
        /// <summary>播放即将结束事件代理。</summary>
        public EventProxy onEndOfPlaying { get => new(Event.OnEndOfPlaying, this); set { } }
        /// <summary>倒带事件代理。</summary>
        public EventProxy onRewind { get => new(Event.OnRewind, this); set { } }
        /// <summary>暂停事件代理。</summary>
        public EventProxy onPause { get => new(Event.OnPause, this); set { } }
        /// <summary>恢复事件代理。</summary>
        public EventProxy onResume { get => new(Event.OnResume, this); set { } }
        /// <summary>停止事件代理。</summary>
        public EventProxy onStop { get => new(Event.OnStop, this); set { } }
        /// <summary>释放事件代理。</summary>
        public EventProxy onDispose { get => new(Event.OnDispose, this); set { } }
        /// <summary>阶段完成事件代理。</summary>
        public EventProxy onStageComplete { get => new(Event.OnStageComplete, this); set { } }
        /// <summary>动画完成事件代理。</summary>
        public EventProxy onComplete { get => new(Event.OnComplete, this); set { } }
        /// <summary>动画结束事件代理。</summary>
        public EventProxy onEnd { get => new(Event.OnEnd, this); set { } }
        /// <summary>归还对象池代理。</summary>
        public EventProxy onReturn { get => new(Event.OnReturn, this); set { } }
        /// <summary>OnEnd + OnReturn 事件代理。</summary>
        public EventProxy onFinal { get => new(Event.OnFinal, this); set { } }
        /// <summary>Chain 暂停事件代理。</summary>
        public EventProxy onChainPause { get => new(Event.OnChainPause, this); set { } }
        /// <summary>Chain 重启事件代理。</summary>
        public EventProxy onChainResume { get => new(Event.OnChainResume, this); set { } }
        /// <summary>Chain 停止事件代理。</summary>
        public EventProxy onChainStop { get => new(Event.OnChainStop, this); set { } }
        /// <summary>Chain 结束事件代理。</summary>
        public EventProxy onChainEnd { get => new(Event.OnChainEnd, this); set { } }
        /// <summary>Chain 倒带事件代理。</summary>
        public EventProxy onChainRewind { get => new(Event.OnChainRewind, this); set { } }
        /// <summary>Chain 完成事件代理。</summary>
        public EventProxy onChainComplete { get => new(Event.OnChainComplete, this); set { } }
        /// <summary>Chain Dispose 事件代理。</summary>
        public EventProxy onChainDispose { get => new(Event.OnChainDispose, this); set { } }
    }

    /// <summary>
    /// 事件类型。用于在事件容器中标记“这是哪个事件”，
    /// 便于低频事件走 List + 类型判断，高频事件保留真实字段。
    /// <para/>
    /// 分组：
    /// <list type="bullet">
    /// <item><b>Core 级</b>：整个 Ani 生命周期内触发（如 OnInit / OnPlay / OnPlaying / OnComplete）。</item>
    /// <item><b>Stage 级</b>：某个阶段内触发（如 OnStageStart / OnStagePlaying / OnStageComplete）。</item>
    /// <item><b>Each 级</b>：每个阶段各触发一次（如 OnEachStart / OnEachComplete）。</item>
    /// <item><b>Chain 级</b>：Chain 整体生命周期内触发（如 OnChainPause / OnChainComplete）。</item>
    /// </list>
    /// </summary>
    public enum Event
    {
        // ================= Core 级 =================

        /// <summary>初始化时触发一次，仅在第一次 Play 时。</summary>
        OnInit,

        /// <summary>Play 时触发（每次 Play 都触发）。</summary>
        OnPlay,

        /// <summary>全局延迟中持续触发（每帧，处于 Delaying 状态时）。</summary>
        OnDelaying,

        /// <summary>全局延迟中触发一次（满足条件时，仅一次）。</summary>
        OnDelayingOnce,

        /// <summary>全局播放中持续触发（每帧，处于 Playing 状态时）。</summary>
        OnPlaying,

        /// <summary>全局播放中触发一次（满足条件时，仅一次）。</summary>
        OnPlayingOnce,

        /// <summary>播放即将结束时触发一次（进入 EndOfPlaying 时）。</summary>
        OnEndOfPlaying,

        /// <summary>倒带时触发。</summary>
        OnRewind,

        /// <summary>暂停时触发。</summary>
        OnPause,

        /// <summary>恢复时触发。</summary>
        OnResume,

        /// <summary>停止时触发。</summary>
        OnStop,

        /// <summary>释放时触发。</summary>
        OnDispose,

        /// <summary>整个动画完成时触发。</summary>
        OnComplete,

        /// <summary>整个动画结束时触发（Stop 或 Complete）。</summary>
        OnEnd,

        /// <summary>归还对象池时触发。</summary>
        OnReturn,

        /// <summary>OnEnd + OnReturn。</summary>
        OnFinal,

        // ================= Stage 级 =================

        /// <summary>当前阶段开始时触发。</summary>
        OnStageStart,

        /// <summary>当前阶段延迟中持续触发。</summary>
        OnStageDelaying,

        /// <summary>当前阶段延迟中触发一次（满足条件时，仅一次）。</summary>
        OnStageDelayingOnce,

        /// <summary>当前阶段延迟开始时触发。</summary>
        OnStageDelayStart,

        /// <summary>当前阶段延迟结束时触发。</summary>
        OnStageDelayOver,

        /// <summary>当前阶段播放中持续触发。</summary>
        OnStagePlaying,

        /// <summary>当前阶段播放中触发一次（满足条件时，仅一次）。</summary>
        OnStagePlayingOnce,

        /// <summary>当前阶段完成时触发。</summary>
        OnStageComplete,

        // ================= Chain 级 =================

        /// <summary>Chain 暂停时触发。</summary>
        OnChainPause,

        /// <summary>Chain 重启时触发。</summary>
        OnChainResume,

        /// <summary>Chain 停止时触发。</summary>
        OnChainStop,

        /// <summary>Chain 结束时触发。</summary>
        OnChainEnd,

        /// <summary>Chain 倒带时触发。</summary>
        OnChainRewind,

        /// <summary>Chain 完成时触发。</summary>
        OnChainComplete,

        /// <summary>Chain Dispose 时触发。</summary>
        OnChainDispose,
    }

#endregion
}