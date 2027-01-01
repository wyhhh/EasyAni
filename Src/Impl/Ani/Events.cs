using System;
using System.Collections.Generic;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    delegate V GetterCaptured<out V>(object cb, Ani ani, object arg);

    // 基本的泛型Action封装：
    internal readonly struct GetterCb<V> : IEquatable<GetterCb<V>>
    {
        internal readonly GetterCaptured<V> captured;
        internal readonly object cb, arg;

        internal bool isNull => cb == null;
        bool isObjArg => captured == null;

        internal static GetterCb<V> From<T>(Getter<T, V> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(Getter<T, V>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static GetterCb<V> From(Getter<V> cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(Getter<V>));
            return new(cb, arg);
        }

        internal GetterCb(object cb, object arg, GetterCaptured<V> captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        // 这个有返回值，所以需要返回：
        internal V InvokeRaw(Ani ani) =>
            isObjArg ? ((Getter<V>)cb)(new(ani, arg)) : captured(cb, ani, arg);

        static class CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            // 对应参数重新封装下：
            internal static readonly GetterCaptured<V> cb = static (cb, ani, arg) =>
                ((Getter<T, V>)cb)(new(ani, (T)arg));
        }

        public static bool operator ==(GetterCb<V> a, GetterCb<V> b) => a.Equals(b);
        public static bool operator !=(GetterCb<V> a, GetterCb<V> b) => !(a == b);

        public bool Equals(GetterCb<V> other) => cb == other.cb;
        public override bool Equals(object obj) => obj is GetterCb<V> other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }

    delegate void ApplyCaptured<in V>(object cb, Ani ani, V from, V to, float t, object arg);

    internal readonly struct ApplyCb<V> : IEquatable<ApplyCb<V>>
    {
        internal readonly ApplyCaptured<V> captured;
        internal readonly object cb, arg;

        internal bool isNull => cb == null;
        bool isObjArg => captured == null;

        internal static ApplyCb<V> From<T>(Apply<V, T> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(Apply<V, T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static ApplyCb<V> From(Apply<V> cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(Apply<V>));
            return new(cb, arg);
        }

        internal ApplyCb(object cb, object arg, ApplyCaptured<V> captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        internal void InvokeRaw(Ani ani, V from, V to, float t)
        {
            if (isObjArg) ((Apply<V>)cb)(new(ani, from, to, t, arg));
            else captured(cb, ani, from, to, t, arg);
        }

        static class CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            // 对应参数重新封装下：
            internal static readonly ApplyCaptured<V> cb = static (cb, ani, from, to, t, arg) =>
                ((Apply<V, T>)cb)(new(ani, from, to, t, (T)arg));
        }

        public static bool operator ==(ApplyCb<V> a, ApplyCb<V> b) => a.Equals(b);
        public static bool operator !=(ApplyCb<V> a, ApplyCb<V> b) => !(a == b);

        public bool Equals(ApplyCb<V> other) => cb == other.cb;
        public override bool Equals(object obj) => obj is ApplyCb<V> other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }

    // V就是插值类型：
    delegate void SetterCaptured<in V>(object cb, Ani ani, V val, object arg);

    // 对Setter cb的封装：
    internal readonly struct SetterCb<V> : IEquatable<SetterCb<V>>
    {
        internal readonly SetterCaptured<V> captured;
        internal readonly object cb, arg;

        internal bool isNull => cb == null;
        bool isObjArg => captured == null;

        internal static SetterCb<V> From<T>(Setter<V, T> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(Setter<V, T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static SetterCb<V> From(Setter<V> cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(Setter<V>));
            return new(cb, arg);
        }

        internal SetterCb(object cb, object arg, SetterCaptured<V> captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        internal void InvokeRaw(Ani ani, V val)
        {
            if (isObjArg) ((Setter<V>)cb)(new(ani, val, arg));
            else captured(cb, ani, val, arg);
        }

        static class CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            // 对应参数重新封装下：
            internal static readonly SetterCaptured<V> cb = static (cb, ani, val, arg) =>
                ((Setter<V, T>)cb)(new(ani, val, (T)arg));
        }

        public static bool operator ==(SetterCb<V> a, SetterCb<V> b) => a.Equals(b);
        public static bool operator !=(SetterCb<V> a, SetterCb<V> b) => !(a == b);

        public bool Equals(SetterCb<V> other) => cb == other.cb;
        public override bool Equals(object obj) => obj is SetterCb<V> other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }

    delegate void LiteCaptured(object cb, Ani ani, float t, bool begin, bool swap, object arg);

    // 基本的泛型Action封装：
    internal readonly struct LiteCb : IEquatable<LiteCb>
    {
        internal readonly LiteCaptured captured;
        internal readonly object cb, arg;

        internal bool isNull => cb == null;

        bool isObjArg => captured == null;

        internal static LiteCb From<T>(LiteApply<T> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(LiteApply<T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static LiteCb From(LiteApply cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(LiteApply));
            return new(cb, arg);
        }

        internal LiteCb(object cb, object arg, LiteCaptured captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        internal void InvokeRaw(Ani ani, float t, bool begin, bool swap)
        {
            if (isObjArg) ((LiteApply)cb)(new(ani, t, begin, swap, arg));
            else captured(cb, ani, t, begin, swap, arg);
        }

        static class CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            // 对应参数重新封装下：
            internal static readonly LiteCaptured cb = static (cb, ani, t, begin, swap, arg) =>
                ((LiteApply<T>)cb)(new(ani, t, begin, swap, (T)arg));
        }

        public static bool operator ==(LiteCb a, LiteCb b) => a.Equals(b);
        public static bool operator !=(LiteCb a, LiteCb b) => !(a == b);

        public bool Equals(LiteCb other) => cb == other.cb;
        public override bool Equals(object obj) => obj is LiteCb other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }

    partial struct Ani
    {
#region Events Impl

        // ================= AndSet 实现 =================

        // ---- OnInit ----

        Ani OnInitAndSet(Cb cb)
        {
            core.coldEvents_rent.onInit = core.coldEvents_rent.onInit.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnPlayAndSet(Cb cb)
        {
            core.coldEvents_rent.onPlay = core.coldEvents_rent.onPlay.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnStageStartAndSet(Cb cb)
        {
            OnStageStartImpl(cb);
            return SetLastMethodNone();
        }

        void OnStageStartImpl(Cb cb)
        {
            var stage = _Stage();
            stage.cold.events.onStageStart = stage.cold.events.onStageStart.Combine(cb);
        }

     

        Ani OnStageDelayingOnceAndSet(CondCb cond, Cb cb)
        {
            CheckEventArgsNonNull(cond.cond, cb.cb, nameof(OnStageDelayingOnce));
            var stage = _Stage();

            stage.onceEvents.onStageDelayingOnce = stage.onceEvents.onStageDelayingOnce.Combine(new(cond, cb));
            return SetLastMethodNone();
        }

        Ani OnStageDelayingAndSet(Cb cb)
        {
            var stage = _Stage();

            stage.events.onStageDelaying = stage.events.onStageDelaying
                .Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnDelayingAndSet(Cb cb)
        {
            core.events.onDelaying = core.events.onDelaying.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnDelayingOnceAndSet(CondCb cond, Cb cb)
        {
            CheckEventArgsNonNull(cond.cond, cb.cb, nameof(OnDelayingOnce));

            core.coldEvents_rent.once.onDelayingOnce = core.coldEvents_rent.once.onDelayingOnce.Combine(new(cond, cb));
            return SetLastMethodNone();
        }
        
        Ani OnStageDelayStartAndSet(Cb cb)
        {
            var stage = _Stage();

            stage.cold.events.onStageDelayStart = stage.cold.events.onStageDelayStart.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnStageDelayOverAndSet(Cb cb)
        {
            var stage = _Stage();

            stage.cold.events.onStageDelayOver = stage.cold.events.onStageDelayOver.Combine(cb);
            return SetLastMethodNone();
        }

     

        Ani OnStagePlayingOnceAndSet(CondCb cond, Cb cb)
        {
            CheckEventArgsNonNull(cond.cond, cb.cb, nameof(OnStagePlayingOnce));
            var stage = _Stage();

            stage.onceEvents.onStagePlayingOnce = stage.onceEvents.onStagePlayingOnce.Combine(new(cond, cb));
            return SetLastMethodNone();
        }

        Ani OnStagePlayingAndSet(Cb cb)
        {
            var stage = _Stage();

            stage.events.onStagePlaying = stage.events.onStagePlaying
                .Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnPlayingAndSet(Cb cb)
        {
            core.events.onPlaying = core.events.onPlaying.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnPlayingOnceAndSet(CondCb cond, Cb cb)
        {
            CheckEventArgsNonNull(cond.cond, cb.cb, nameof(OnPlayingOnce));

            core.coldEvents_rent.once.onPlayingOnce = core.coldEvents_rent.once.onPlayingOnce.Combine(new(cond, cb));
            return SetLastMethodNone();
        }

        Ani OnEndOfPlayingAndSet(Cb cb)
        {
            core.coldEvents_rent.onEndOfPlaying = core.coldEvents_rent.onEndOfPlaying.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnRewindAndSet(Cb cb)
        {
            core.coldEvents_rent.onRewind = core.coldEvents_rent.onRewind.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnPauseAndSet(Cb cb)
        {
            core.coldEvents_rent.onPause = core.coldEvents_rent.onPause.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnResumeAndSet(Cb cb)
        {
            core.coldEvents_rent.onResume = core.coldEvents_rent.onResume.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnStopAndSet(Cb cb)
        {
            core.coldEvents_rent.onStop = core.coldEvents_rent.onStop.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnDisposeAndSet(Cb cb)
        {
            core.coldEvents_rent.onDispose = core.coldEvents_rent.onDispose.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnStageCompleteAndSet(Cb cb)
        {
            OnStageCompleteImpl(cb);
            return SetLastMethodNone();
        }

        internal void OnStageCompleteImpl(Cb cb)
        {
            var stage = _Stage();
            stage.cold.events.onStageComplete = stage.cold.events.onStageComplete.Combine(cb);
        }
 

        Ani OnCompleteAndSet(Cb cb)
        {
            core.events.onComplete = core.events.onComplete.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnEndAndSet(Cb cb)
        {
            core.events.onEnd = core.events.onEnd.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnFinalAndSet(Cb cb)
        {
            core.events.onFinal = core.events.onFinal.Combine(cb);
            return SetLastMethodNone();
        }

        internal Ani OnReturnAndSet(Cb cb)
        {
            core.events.onReturn = core.events.onReturn.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainPauseAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainPause = core.coldEvents_rent.onChainPause.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainResumeAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainResume = core.coldEvents_rent.onChainResume.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainStopAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainStop = core.coldEvents_rent.onChainStop.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainEndAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainEnd = core.coldEvents_rent.onChainEnd.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainRewindAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainRewind = core.coldEvents_rent.onChainRewind.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainCompleteAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainComplete = core.coldEvents_rent.onChainComplete.Combine(cb);
            return SetLastMethodNone();
        }

        Ani OnChainDisposeAndSet(Cb cb)
        {
            core.coldEvents_rent.onChainDispose = core.coldEvents_rent.onChainDispose.Combine(cb);
            return SetLastMethodNone();
        }

        // ================= 辅助 =================

        void CheckEventArgsNonNull(object cond, object cb, string method)
        {
            if (cond == null || cb == null)
                throw Log.NewArgumentNullException(nameof(cond), $"Ani \"{name}\" 在添加 {method} 事件时，{nameof(cond)} 和 {nameof(cb)} 参数都不能为 null");
        }

#endregion

#region Remove Events

        /* REMOVE PRIVATE: */
        Ani RemoveOnInitAndSet(object cb)
        {
            // 如果有值：
            if (core.useColdEvents)
                core.coldEvents.onInit = core.coldEvents.onInit.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnPlayAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onPlay = core.coldEvents.onPlay.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnStageStartAndSet(object cb)
        {
            var stage = _Stage();
            stage.cold.events.onStageStart = stage.cold.events.onStageStart.Detach(cb);
            return SetLastMethodNone();
        }

     

        Ani RemoveOnStageDelayingOnceAndSet(object cb)
        {
            var stage = _Stage();
            stage.onceEvents.onStageDelayingOnce = stage.onceEvents.onStageDelayingOnce.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnStageDelayingAndSet(object cb)
        {
            var stage = _Stage();
            stage.events.onStageDelaying = stage.events.onStageDelaying.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnDelayingAndSet(object cb)
        {
            core.events.onDelaying = core.events.onDelaying.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnDelayingOnceAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.once.onDelayingOnce = core.coldEvents.once.onDelayingOnce.Detach(cb);
            return SetLastMethodNone();
        }
        Ani RemoveOnStageDelayStartAndSet(object cb)
        {
            var stage = _Stage();
            stage.cold.events.onStageDelayStart = stage.cold.events.onStageDelayStart.Detach(cb);
            return SetLastMethodNone();
        }
        Ani RemoveOnStageDelayOverAndSet(object cb)
        {
            var stage = _Stage();
            stage.cold.events.onStageDelayOver = stage.cold.events.onStageDelayOver.Detach(cb);
            return SetLastMethodNone();
        }

    

        Ani RemoveOnStagePlayingOnceAndSet(object cb)
        {
            var stage = _Stage();
            stage.onceEvents.onStagePlayingOnce = stage.onceEvents.onStagePlayingOnce.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnStagePlayingAndSet(object cb)
        {
            var stage = _Stage();
            stage.events.onStagePlaying = stage.events.onStagePlaying.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnPlayingAndSet(object cb)
        {
            core.events.onPlaying = core.events.onPlaying.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnPlayingOnceAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.once.onPlayingOnce = core.coldEvents.once.onPlayingOnce.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnEndOfPlayingAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onEndOfPlaying = core.coldEvents.onEndOfPlaying.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnRewindAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onRewind = core.coldEvents.onRewind.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnPauseAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onPause = core.coldEvents.onPause.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnResumeAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onResume = core.coldEvents.onResume.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnStopAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onStop = core.coldEvents.onStop.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnDisposeAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onDispose = core.coldEvents.onDispose.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnStageCompleteAndSet(object cb)
        {
            var stage = _Stage();
            stage.cold.events.onStageComplete = stage.cold.events.onStageComplete.Detach(cb);
            return SetLastMethodNone();
        }


        Ani RemoveOnCompleteAndSet(object cb)
        {
            core.events.onComplete = core.events.onComplete.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnEndAndSet(object cb)
        {
            core.events.onEnd = core.events.onEnd.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnFinalAndSet(object cb)
        {
            core.events.onFinal = core.events.onFinal.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnReturnAndSet(object cb)
        {
            core.events.onReturn = core.events.onReturn.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainPauseAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainPause = core.coldEvents.onChainPause.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainResumeAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainResume = core.coldEvents.onChainResume.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainStopAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainStop = core.coldEvents.onChainStop.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainEndAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainEnd = core.coldEvents.onChainEnd.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainRewindAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainRewind = core.coldEvents.onChainRewind.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainCompleteAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainComplete = core.coldEvents.onChainComplete.Detach(cb);
            return SetLastMethodNone();
        }

        Ani RemoveOnChainDisposeAndSet(object cb)
        {
            if (core.useColdEvents)
                core.coldEvents.onChainDispose = core.coldEvents.onChainDispose.Detach(cb);
            return SetLastMethodNone();
        }

#endregion

#region Event Operations

        // ================= 统一事件入口（按 Event 分发） =================
        /// <summary>按事件类型注册回调（非 Once 事件）。</summary>
        internal Ani AddEventImpl(Event type, Cb cb)
        {
            return type switch
            {
                Event.OnInit => OnInitAndSet(cb),
                Event.OnPlay => OnPlayAndSet(cb),
                Event.OnDelaying => OnDelayingAndSet(cb),
                Event.OnPlaying => OnPlayingAndSet(cb),
                Event.OnEndOfPlaying => OnEndOfPlayingAndSet(cb),
                Event.OnRewind => OnRewindAndSet(cb),
                Event.OnPause => OnPauseAndSet(cb),
                Event.OnResume => OnResumeAndSet(cb),
                Event.OnStop => OnStopAndSet(cb),
                Event.OnDispose => OnDisposeAndSet(cb),
                Event.OnComplete => OnCompleteAndSet(cb),
                Event.OnEnd => OnEndAndSet(cb),
                Event.OnReturn => OnReturnAndSet(cb),
                Event.OnFinal => OnFinalAndSet(cb),
                Event.OnStageStart => OnStageStartAndSet(cb),
                Event.OnStageDelaying => OnStageDelayingAndSet(cb),
                Event.OnStageDelayStart => OnStageDelayStartAndSet(cb),
                Event.OnStageDelayOver => OnStageDelayOverAndSet(cb),
                Event.OnStagePlaying => OnStagePlayingAndSet(cb),
                Event.OnStageComplete => OnStageCompleteAndSet(cb),
                Event.OnChainPause => OnChainPauseAndSet(cb),
                Event.OnChainResume => OnChainResumeAndSet(cb),
                Event.OnChainStop => OnChainStopAndSet(cb),
                Event.OnChainEnd => OnChainEndAndSet(cb),
                Event.OnChainRewind => OnChainRewindAndSet(cb),
                Event.OnChainComplete => OnChainCompleteAndSet(cb),
                Event.OnChainDispose => OnChainDisposeAndSet(cb),
                Event.OnDelayingOnce or Event.OnPlayingOnce or Event.OnStageDelayingOnce or Event.OnStagePlayingOnce => throw Log.NewInvalidOperationException($"Ani \"{name}\" 在调用 {nameof(AddEvent)} 时事件 {type} 是 Once 事件，必须通过 AddEventOnce(cond, cb) 注册"),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        /// <summary>按事件类型注册 Once 条件回调。</summary>
        internal Ani AddOnceEventImpl(Event type, CondCb cond, Cb cb)
        {
            switch (type)
            {
                case Event.OnDelayingOnce: return OnDelayingOnceAndSet(cond, cb);
                case Event.OnPlayingOnce: return OnPlayingOnceAndSet(cond, cb);
                case Event.OnStageDelayingOnce: return OnStageDelayingOnceAndSet(cond, cb);
                case Event.OnStagePlayingOnce: return OnStagePlayingOnceAndSet(cond, cb);
                default: throw Log.NewInvalidOperationException($"Ani \"{name}\" 在调用 {nameof(AddOnceEvent)} 时事件 {type} 不是 Once 事件，不能通过 AddEventOnce(cond, cb) 注册");
            }
        }

        /// <summary>按事件类型移除回调。</summary>
        internal Ani RemoveEventImpl(Event type, object cb)
        {
            return type switch
            {
                Event.OnInit => RemoveOnInitAndSet(cb),
                Event.OnPlay => RemoveOnPlayAndSet(cb),
                Event.OnDelaying => RemoveOnDelayingAndSet(cb),
                Event.OnDelayingOnce => RemoveOnDelayingOnceAndSet(cb),
                Event.OnPlaying => RemoveOnPlayingAndSet(cb),
                Event.OnPlayingOnce => RemoveOnPlayingOnceAndSet(cb),
                Event.OnEndOfPlaying => RemoveOnEndOfPlayingAndSet(cb),
                Event.OnRewind => RemoveOnRewindAndSet(cb),
                Event.OnPause => RemoveOnPauseAndSet(cb),
                Event.OnResume => RemoveOnResumeAndSet(cb),
                Event.OnStop => RemoveOnStopAndSet(cb),
                Event.OnDispose => RemoveOnDisposeAndSet(cb),
                Event.OnComplete => RemoveOnCompleteAndSet(cb),
                Event.OnEnd => RemoveOnEndAndSet(cb),
                Event.OnReturn => RemoveOnReturnAndSet(cb),
                Event.OnFinal => RemoveOnFinalAndSet(cb),
                Event.OnStageStart => RemoveOnStageStartAndSet(cb),
                Event.OnStageDelaying => RemoveOnStageDelayingAndSet(cb),
                Event.OnStageDelayingOnce => RemoveOnStageDelayingOnceAndSet(cb),
                Event.OnStageDelayStart => RemoveOnStageDelayStartAndSet(cb),
                Event.OnStageDelayOver => RemoveOnStageDelayOverAndSet(cb),
                Event.OnStagePlaying => RemoveOnStagePlayingAndSet(cb),
                Event.OnStagePlayingOnce => RemoveOnStagePlayingOnceAndSet(cb),
                Event.OnStageComplete => RemoveOnStageCompleteAndSet(cb),
                Event.OnChainPause => RemoveOnChainPauseAndSet(cb),
                Event.OnChainResume => RemoveOnChainResumeAndSet(cb),
                Event.OnChainStop => RemoveOnChainStopAndSet(cb),
                Event.OnChainEnd => RemoveOnChainEndAndSet(cb),
                Event.OnChainRewind => RemoveOnChainRewindAndSet(cb),
                Event.OnChainComplete => RemoveOnChainCompleteAndSet(cb),
                Event.OnChainDispose => RemoveOnChainDisposeAndSet(cb),
                _ => default
            };
        }

        /// <summary>按事件类型获取已注册的回调数量。</summary>
        internal int EventCountImpl(Event type)
        {
            return type switch
            {
                // ---- core 级（coldEvents） ----
                Event.OnInit => core.coldEvents?.onInit.cnt ?? 0,
                Event.OnPlay => core.coldEvents?.onPlay.cnt ?? 0,
                Event.OnDelaying => core.events.onDelaying.cnt,
                Event.OnDelayingOnce => core.coldEvents?.once.onDelayingOnce.cnt ?? 0,
                Event.OnPlaying => core.events.onPlaying.cnt,
                Event.OnPlayingOnce => core.coldEvents?.once.onPlayingOnce.cnt ?? 0,
                Event.OnEndOfPlaying => core.coldEvents?.onEndOfPlaying.cnt ?? 0,
                Event.OnRewind => core.coldEvents?.onRewind.cnt ?? 0,
                Event.OnPause => core.coldEvents?.onPause.cnt ?? 0,
                Event.OnResume => core.coldEvents?.onResume.cnt ?? 0,
                Event.OnStop => core.coldEvents?.onStop.cnt ?? 0,
                Event.OnDispose => core.coldEvents?.onDispose.cnt ?? 0,
                Event.OnComplete => core.events.onComplete.cnt,
                Event.OnEnd => core.events.onEnd.cnt,
                Event.OnReturn => core.events.onReturn.cnt,
                Event.OnFinal => core.events.onFinal.cnt,
                // ---- stage 级（非 lazy，直接访问） ----
                Event.OnStageStart => _Stage().cold.events.onStageStart.cnt,
                Event.OnStageDelaying => _Stage().events.onStageDelaying.cnt,
                Event.OnStageDelayingOnce => _Stage().onceEvents.onStageDelayingOnce.cnt,
                Event.OnStageDelayStart => _Stage().cold.events.onStageDelayStart.cnt,
                Event.OnStageDelayOver => _Stage().cold.events.onStageDelayOver.cnt,
                Event.OnStagePlaying => _Stage().events.onStagePlaying.cnt,
                Event.OnStagePlayingOnce => _Stage().onceEvents.onStagePlayingOnce.cnt,
                Event.OnStageComplete => _Stage().cold.events.onStageComplete.cnt,
                // ---- Chain 级（core.coldEvents） ----
                Event.OnChainPause => core.coldEvents?.onChainPause.cnt ?? 0,
                Event.OnChainResume => core.coldEvents?.onChainResume.cnt ?? 0,
                Event.OnChainStop => core.coldEvents?.onChainStop.cnt ?? 0,
                Event.OnChainEnd => core.coldEvents?.onChainEnd.cnt ?? 0,
                Event.OnChainRewind => core.coldEvents?.onChainRewind.cnt ?? 0,
                Event.OnChainComplete => core.coldEvents?.onChainComplete.cnt ?? 0,
                Event.OnChainDispose => core.coldEvents?.onChainDispose.cnt ?? 0,
#if UNITY_EDITOR
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
#else
                _ => 0
#endif
            };
        }

        /// <summary>按事件类型清空全部回调。</summary>
        internal void ClearEventImpl(Event type)
        {
            switch (type)
            {
                // ---- core 级（coldEvents） ----
                case Event.OnInit:
                    if (core.coldEvents != null) core.coldEvents.onInit = default;
                    break;
                case Event.OnPlay:
                    if (core.coldEvents != null) core.coldEvents.onPlay = default;
                    break;
                case Event.OnDelaying:
                    core.events.onDelaying = default;
                    break;
                case Event.OnDelayingOnce:
                    if (core.coldEvents != null) core.coldEvents.once.onDelayingOnce = default;
                    break;
                case Event.OnPlaying:
                    core.events.onPlaying = default;
                    break;
                case Event.OnPlayingOnce:
                    if (core.coldEvents != null) core.coldEvents.once.onPlayingOnce = default;
                    break;
                case Event.OnEndOfPlaying:
                    if (core.coldEvents != null) core.coldEvents.onEndOfPlaying = default;
                    break;
                case Event.OnRewind:
                    if (core.coldEvents != null) core.coldEvents.onRewind = default;
                    break;
                case Event.OnPause:
                    if (core.coldEvents != null) core.coldEvents.onPause = default;
                    break;
                case Event.OnResume:
                    if (core.coldEvents != null) core.coldEvents.onResume = default;
                    break;
                case Event.OnStop:
                    if (core.coldEvents != null) core.coldEvents.onStop = default;
                    break;
                case Event.OnDispose:
                    if (core.coldEvents != null) core.coldEvents.onDispose = default;
                    break;
                case Event.OnComplete:
                    core.events.onComplete = default;
                    break;
                case Event.OnEnd:
                    core.events.onEnd = default;
                    break;
                case Event.OnReturn:
                    core.events.onReturn = default;
                    break;
                case Event.OnFinal:
                    core.events.onFinal = default;
                    break;

                // ---- stage 级（非 lazy，直接访问） ----
                case Event.OnStageStart:
                     _Stage().cold.events.onStageStart = default;
                    break;
                case Event.OnStageDelaying:
                    _Stage().events.onStageDelaying = default;
                    break;
                case Event.OnStageDelayingOnce:
                    _Stage().onceEvents.onStageDelayingOnce = default;
                    break;
                case Event.OnStageDelayStart:
                    _Stage().cold.events.onStageDelayStart = default;
                    break;
                case Event.OnStageDelayOver:
                     _Stage().cold.events.onStageDelayOver = default;
                    break;
                case Event.OnStagePlaying:
                    _Stage().events.onStagePlaying = default;
                    break;
                case Event.OnStagePlayingOnce:
                    _Stage().onceEvents.onStagePlayingOnce = default;
                    break;
                case Event.OnStageComplete:
                     _Stage().cold.events.onStageComplete = default;
                    break;

                // ---- Chain 级（core.coldEvents） ----
                case Event.OnChainPause:
                    if (core.coldEvents != null) core.coldEvents.onChainPause = default;
                    break;
                case Event.OnChainResume:
                    if (core.coldEvents != null) core.coldEvents.onChainResume = default;
                    break;
                case Event.OnChainStop:
                    if (core.coldEvents != null) core.coldEvents.onChainStop = default;
                    break;
                case Event.OnChainEnd:
                    if (core.coldEvents != null) core.coldEvents.onChainEnd = default;
                    break;
                case Event.OnChainRewind:
                    if (core.coldEvents != null) core.coldEvents.onChainRewind = default;
                    break;
                case Event.OnChainComplete:
                    if (core.coldEvents != null) core.coldEvents.onChainComplete = default;
                    break;
                case Event.OnChainDispose:
                    if (core.coldEvents != null) core.coldEvents.onChainDispose = default;
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }
        }

#endregion
    }

#region EventDef

    internal delegate void GroupCaptured(object cb, Group group, object arg);

    // 用于Group参数的环境，比如Group控制执行后的回调：
    internal readonly struct GroupCb : ICb<Group>, IEquatable<GroupCb>
    {
        internal readonly GroupCaptured captured;
        // cb是用户传进来原始的cb：
        internal readonly object cb, arg;

        // 当前cb是否不为空？即cb不为null即可：
        public bool isNull => cb == null;

        object ICb<Group>.cb => cb;

        // 当然是否是object arg的事件？
        bool isObjArg => captured == null;

        // 从泛型来的就需要把arg box cache下因为可能是Unit：
        internal static GroupCb From<T>(GroupAction<T> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(GroupAction<T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static GroupCb From(GroupAction cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(GroupAction));
            return new(cb, arg);
        }

        internal GroupCb(object cb, object arg, GroupCaptured captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        public void Invoke(Group group)
        {
            if (isObjArg) ((GroupAction)cb)(new(group, arg));
            else captured(cb, group, arg);
        }

        struct CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            internal static readonly GroupCaptured cb = static (cb, group, arg) => ((GroupAction<T>)cb)(new(group, (T)arg));
        }

        public static bool operator ==(GroupCb a, GroupCb b) => a.Equals(b);
        public static bool operator !=(GroupCb a, GroupCb b) => !(a == b);
        public bool Equals(GroupCb other) => cb == other.cb;
        public override bool Equals(object obj) => obj is GroupCb other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }

// 捕获了泛型 TypeAction 的委托：type 是主类型，arg 是委托参数：
    delegate void TypeCaptured(object cb, Ani ani, object type, object arg);

    internal readonly struct TypeCb<T> : IEquatable<TypeCb<T>>
    {
        readonly TypeCaptured captured;
        readonly object cb, arg;

        internal bool isNull => cb == null;

        bool isObjArg => captured == null;

        // 泛型版：从 TypeAction<T, U> 构造（不存 type）：
        internal static TypeCb<T> From<U>(TypeAction<T, U> cb, U arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(TypeAction<T, U>));
            return new(cb, Unit.BoxCache(arg), CaptureU<U>.cb);
        }

        // object 版：从 TypeAction<T> 构造（不存 type）：
        internal static TypeCb<T> From(TypeAction<T> cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(TypeAction<T>));
            return new(cb, arg);
        }

        TypeCb(object cb, object arg, TypeCaptured captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        // 调用时传入 ani 和 type：
        internal void InvokeRaw(Ani ani, T type)
        {
            if (isObjArg) ((TypeAction<T>)cb)(new(ani, type, arg));
            else captured(cb, ani, type, arg);
        }

        static class CaptureU<U>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            internal static readonly TypeCaptured cb = static (cb, ani, type, arg) =>
                ((TypeAction<T, U>)cb)(new(ani, (T)type, (U)arg));
        }

        public static bool operator ==(TypeCb<T> a, TypeCb<T> b) => a.Equals(b);
        public static bool operator !=(TypeCb<T> a, TypeCb<T> b) => !(a == b);
        public bool Equals(TypeCb<T> other) => cb == other.cb;
        public override bool Equals(object obj) => obj is TypeCb<T> other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }

    // 对Cb GroupCb的统一封装：
    internal interface ICb<in T>
    {
        bool isNull { get; }
        // 最原始的cb是？
        object cb { get; }

        // 用于调用：
        void Invoke(T type);
    }

    // 所谓Captured，就是指捕获了泛型的委托：
    delegate void Captured(object cb, Ani ani, object arg);

    // 基本的泛型Action封装：
    internal readonly struct Cb : ICb<Ani>, IEquatable<Cb>
    {
        readonly Captured captured;
        // cb是用户传进来原始的cb：
        internal readonly object cb;
        readonly object arg;

        // 当前cb是否不为空？即cb不为null即可：
        public bool isNull => cb == null;

        object ICb<Ani>.cb => cb;

        // 当然是否是object arg的事件？
        bool isObjArg => captured == null;

        // 从泛型来的就需要把arg box cache下因为可能是Unit：
        internal static Cb From<T>(AniAction<T> cb, T arg, string method)
        {
            CheckCbNonNull(cb, method, nameof(AniAction<T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static Cb From(AniAction cb, object arg, string method)
        {
            CheckCbNonNull(cb, method, nameof(AniAction));
            return new(cb, arg);
        }

        Cb(object cb, object arg, Captured captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        public void Invoke(Ani ani)
        {
            // 如果是obj arg，那么强转成AniAction即可：
            if (isObjArg) ((AniAction)cb)(new(ani, arg));
            else captured(cb, ani, arg);
        }

        static class CaptureT<T>
        {
            // 只会在第一次访问这个类时 new 一次委托：
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            internal static readonly Captured cb = static (cb, ani, arg) =>
                ((AniAction<T>)cb)(new(ani, (T)arg));
        }

        public static bool operator ==(Cb a, Cb b) => a.Equals(b);
        public static bool operator !=(Cb a, Cb b) => !(a == b);
        public bool Equals(Cb other) => cb == other.cb;
        public override bool Equals(object obj) => obj is Cb other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);

        internal static void CheckCbNonNull(object cb, string method, string cbName)
        {
            // 如果方法名为null，那就不检查：
            if (method == null) return;

            if (cb == null) throw Log.NewArgumentNullException(cbName, $"在调用 {method} 时，传入的回调 {cbName} 不能为 null");
        }
    }

    // once 的条件捕获闭包，返回bool：
    delegate bool CondCaptured(object cb, Ani ani, object arg);

    // 对条件判断回调的封装：
    internal readonly struct CondCb : IEquatable<CondCb>
    {
        /* 条件callback： */
        internal readonly CondCaptured captured;
        internal readonly object cond, arg;

        // 这里是否为null用cond判断就行：
        internal bool isNull => cond == null;

        // 当前条件是否是object arg类型的？
        bool condIsObjArg => captured == null;

        // 两个版本：
        internal static CondCb From<T>(AniCond<T> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(AniCond<T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static CondCb From(AniCond cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(AniCond));
            return new(cb, arg);
        }

        internal CondCb(object cond, object arg, CondCaptured captured = null)
        {
            this.captured = captured;
            this.cond = cond;
            this.arg = arg;
        }

        internal bool Invoke(Ani ani) => condIsObjArg ? ((AniCond)cond)(new(ani, arg)) :
            captured(cond, ani, arg);

        static class CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            internal static readonly CondCaptured cb = static (cond, ani, arg) => ((AniCond<T>)cond)(new(ani, (T)arg));
        }

        public static bool operator ==(CondCb a, CondCb b) => a.Equals(b);
        public static bool operator !=(CondCb a, CondCb b) => !(a == b);
        public bool Equals(CondCb other) => cond == other.cond;
        public override bool Equals(object obj) => obj is CondCb other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cond, arg);
    }
    // 捕获了泛型 EaseAction 的委托：ani 是当前 Ani，t 是进度，tweenIdx 是 Tween 下标：
    delegate float EaseCaptured(object cb, Ani ani, float t, int tweenIdx, object arg);

    internal readonly struct EaseCb : IEquatable<EaseCb>
    {
        readonly EaseCaptured captured;
        readonly object cb, arg;

        internal bool isNull => cb == null;

        bool isObjArg => captured == null;

        internal static EaseCb From<T>(EaseAction<T> cb, T arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(EaseAction<T>));
            return new(cb, Unit.BoxCache(arg), CaptureT<T>.cb);
        }

        internal static EaseCb From(EaseAction cb, object arg, string method)
        {
            Cb.CheckCbNonNull(cb, method, nameof(EaseAction));
            return new(cb, arg);
        }

        EaseCb(object cb, object arg, EaseCaptured captured = null)
        {
            this.captured = captured;
            this.cb = cb;
            this.arg = arg;
        }

        internal float Invoke(Ani ani, float t, int tweenIdx) =>
            isObjArg ? ((EaseAction)cb)(new(ani, t, tweenIdx, arg)) :
                captured(cb, ani, t, tweenIdx, arg);

        static class CaptureT<T>
        {
#if UNITY_7000_0_OR_NEWER
            [NoAutoStaticsCleanup]
#endif
            internal static readonly EaseCaptured cb = static (cb, ani, t, tweenIdx, arg) =>
                ((EaseAction<T>)cb)(new(ani, t, tweenIdx, (T)arg));
        }

        public static bool operator ==(EaseCb a, EaseCb b) => a.Equals(b);
        public static bool operator !=(EaseCb a, EaseCb b) => !(a == b);
        public bool Equals(EaseCb other) => cb == other.cb;
        public override bool Equals(object obj) => obj is EaseCb other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(captured, cb, arg);
    }
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    // 支持泛型，目前Cb和GroupCb在使用：
    internal partial struct Event<C, T> where C : struct, ICb<T> where T : struct, IName
    {
        C single;
        readonly C[] callbacks;

        // 如果single为null，那么就是0，其余不用看了：
        internal int cnt => single.isNull ? 0 : callbacks?.Length ?? 1;

        Event(C single, C[] callbacks)
        {
            this.single = single;
            this.callbacks = callbacks;
        }

        // 这里不传参数了，直接combine一个整体：
        internal Event<C, T> Combine(C cb)
        {
            // 如果本身是null，那么返回自身
            if (cb.isNull) return this;

            if (single.isNull)
                return new(cb, callbacks);

            if (callbacks == null)
                return new(single, new[] { cb });

            // 当都不为null，直接创建新的数组
            var newArr = new C[callbacks.Length + 1];

            Array.Copy(callbacks, newArr, callbacks.Length);
            newArr[callbacks.Length] = cb;

            return new(single, newArr);
        }

        internal Event<C, T> Detach(object cb)
        {
            if (cb == null) return this;

            var single = this.single;

            if (single.isNull && callbacks == null)
                return this;

            // 删除第一个：
            if (single.cb == cb) single = default;

            var arr = RemoveAll(cb);

            return new(single, arr);
        }

        // 静态临时List，避免重复分配
        static readonly List<C> remain = new(3);

        C[] RemoveAll(object cb)
        {
            if (callbacks == null) return null;

            // 清空并复用静态List
            remain.Clear();

            // 只读原数组，收集要保留的
            foreach (var t in callbacks)
                if (t.cb != cb)
                    remain.Add(t);

            // 没有保留的
            if (remain.Count == 0) return null;

            // 全部保留，返回原数组（避免分配）
            if (remain.Count == callbacks.Length) return callbacks;

            // 创建新数组并拷贝
            var result = new C[remain.Count];
            remain.CopyTo(result);

            return result;
        }

        // 这里需要注意是获得的curStage的ani，而不是Root，这样对于某些
        // 当前阶段的事件比如OnStagePlaying是有用的，但是别的就不一定了：
        internal void Invoke(T type, string eventName)
        {
            // 单播快速路径
            if (!single.isNull)
                InvokeAsEvent(single, type, eventName);

            // 多播路径
            if (callbacks != null)
                foreach (var cb in callbacks)
                    InvokeAsEvent(cb, type, eventName);
        }

        // 正常的调用：
        static void InvokeAsEvent(C cb, T type, string eventName)
        {
            try
            {
                cb.Invoke(type);
            }
            catch (Exception ex)
            {
                Log.EventError(type, eventName, ex);
            }
        }
    }

    // Once = Cond + Callback封装：
    internal struct OnceCallback
    {
        readonly CondCb cond;

        // 真正要执行的cb：
        internal readonly Cb cb;
        // 是否执行？
        internal bool invoked;

        // 当前是否为null转发自cond：
        internal bool isNull => cond.isNull;

        // 能否执行取决于不是null同时没有执行过：
        internal bool canInvoke => !cond.isNull && !invoked;

        // 无CondCaptured版本，同时这个callback也一定是：
        internal OnceCallback(CondCb cond, Cb cb)
        {
            this.cond = cond;
            this.cb = cb;
            invoked = false;
        }

        internal void Invoke(Ani ani, string eventName)
        {
            try
            {
                // 如果是obj arg类型的，那么我们就把它转成OnceCond:
                // 然后再调用即可：
                if (cond.Invoke(ani))
                {
                    cb.Invoke(ani);
                    invoked = true;
                }
            }
            catch (Exception cb)
            {
                // 保证出异常了不再调用
                invoked = true;
                Log.EventError(ani, eventName, cb);
            }
        }
    }

#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    internal partial struct OnceEvent
    {
        OnceCallback single;
        readonly OnceCallback[] callbacks;

        internal int cnt => single.isNull ? 0 : callbacks?.Length ?? 1;

        OnceEvent(OnceCallback single, OnceCallback[] callbacks)
        {
            this.single = single;
            this.callbacks = callbacks;
        }

        internal void Reset()
        {
            // 分别把每个是否执行清空：
            single.invoked = false;

            if (callbacks != null)
                for (var i = 0; i < callbacks.Length; i++)
                    callbacks[i].invoked = false;
        }

        internal OnceEvent Combine(OnceCallback callback)
        {
            // cache为null：
            if (single.isNull)
                return new(callback, callbacks);

            // callbacks为null：
            if (callbacks == null)
                return new(single, new[] { callback });

            // 当都不为null，直接创建新的数组
            var newArr = new OnceCallback[callbacks.Length + 1];
            Array.Copy(callbacks, newArr, callbacks.Length);

            newArr[callbacks.Length] = callback;

            return new(single, newArr);
        }

        internal OnceEvent Detach(object cb)
        {
            var single = this.single;

            // 如果都是null 直接返回就行：
            if (single.isNull && callbacks == null)
                return this;

            // 删除第一个：
            if (single.cb.Equals(cb)) single = default;

            var arr = RemoveAll(cb);

            return new(single, arr);
        }

        // 静态临时List，避免重复分配
        static readonly List<OnceCallback> remain = new();

        OnceCallback[] RemoveAll(object cb)
        {
            if (callbacks == null) return null;

            // 清空并复用静态List
            remain.Clear();

            // 只读原数组，收集要保留的
            foreach (var o in callbacks)
                if (!o.cb.Equals(cb))
                    remain.Add(o);

            // 没有保留的
            if (remain.Count == 0) return null;

            // 全部保留，返回原数组（避免分配）
            if (remain.Count == callbacks.Length) return callbacks;

            // 创建新数组并拷贝
            var result = new OnceCallback[remain.Count];
            remain.CopyTo(result);

            return result;
        }

        internal void Invoke(AniCore core, string eventName)
        {
            // 单播快速路径
            if (single.canInvoke)
                single.Invoke(core.CurAni(), eventName);

            // 多播路径
            if (callbacks != null)
                foreach (var callback in callbacks)
                    // 没有使用过时才调用，这里不用判断为null了，因为一定不为null：
                    if (!callback.invoked)
                        callback.Invoke(core.CurAni(), eventName);
        }
    }

#endregion
}