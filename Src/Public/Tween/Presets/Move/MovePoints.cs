using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyAniLib
{
    partial class Preset
    {
#region Transform

        /// <summary>沿 3 个 Transform 的位置移动：<paramref name="t0"/> → <paramref name="t1"/> → <paramref name="t2"/>。参数语义同 Vector3 版。</summary>
        public static Ani MovePoints(this GameObject go, Transform t0, Transform t1, Transform t2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(t0.position, t1.position, t2.position, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>沿 4 个 Transform 的位置移动。参数语义同 Vector3 版。</summary>
        public static Ani MovePoints(this GameObject go, Transform t0, Transform t1, Transform t2, Transform t3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(t0.position, t1.position, t2.position, t3.position, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>沿 5 个 Transform 的位置移动。参数语义同 Vector3 版。</summary>
        public static Ani MovePoints(this GameObject go, Transform t0, Transform t1, Transform t2, Transform t3, Transform t4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(t0.position, t1.position, t2.position, t3.position, t4.position, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>沿 6 个 Transform 的位置移动。参数语义同 Vector3 版。</summary>
        public static Ani MovePoints(this GameObject go, Transform t0, Transform t1, Transform t2, Transform t3, Transform t4, Transform t5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(t0.position, t1.position, t2.position, t3.position, t4.position, t5.position, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>沿 7 个 Transform 的位置移动。参数语义同 Vector3 版。</summary>
        public static Ani MovePoints(this GameObject go, Transform t0, Transform t1, Transform t2, Transform t3, Transform t4, Transform t5, Transform t6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(t0.position, t1.position, t2.position, t3.position, t4.position, t5.position, t6.position, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>沿 8 个 Transform 的位置移动。参数语义同 Vector3 版。</summary>
        public static Ani MovePoints(this GameObject go, Transform t0, Transform t1, Transform t2, Transform t3, Transform t4, Transform t5, Transform t6, Transform t7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(t0.position, t1.position, t2.position, t3.position, t4.position, t5.position, t6.position, t7.position, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>
        /// 在 Transform 集合的位置之间按顺序移动（绝对位移）。至少 3 个点。
        /// 取每个 Transform 的 <c>position</c> 作为路径点，其余参数语义同 Vector3 集合版。
        /// </summary>
        public static Ani MovePointsTs<I>(this GameObject go, I points, float speed, int rounds = -1,
            Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => MovePointsTsImpl(go, points, speed, rounds, ease, close, target, local, cfg, arg);

#endregion

#region Vector3

        /// <summary>
        /// 沿 3 点路径移动：<paramref name="p0"/> → <paramref name="p1"/> → <paramref name="p2"/>。
        /// <para/>
        /// 每段时长 = 该段距离 / <paramref name="speed"/>，保证匀速（距离长的段耗时更久，速度不变）。
        /// <paramref name="close"/> 为 <c>true</c> 时，最后追加一段 <paramref name="p2"/> → <paramref name="p0"/> 闭合路径。
        /// 内部通过 <c>Stage + Move + EaseMode</c> 创建各段，最后由 <c>Loop</c> 循环、<c>ConfigStages</c> 逐阶段配置。
        /// <para/>
        /// <paramref name="target"/> 支持 <see cref="Transform"/>（默认）、<see cref="Rigidbody"/>、
        /// <see cref="Rigidbody2D"/>、<see cref="RectTransform"/>，按类型自动分派移动方式；
        /// 传 <c>null</c> 时写 <c>Transform.position</c>，<paramref name="local"/> 为 <c>true</c> 时写 <c>localPosition</c>。
        /// <para/>
        /// <paramref name="cfg"/> 的下标从 0 开始：
        /// 0 表示 p0→p1，1 表示 p1→p2；<paramref name="close"/> 为 <c>true</c> 时 2 表示 p2→p0。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="p0">起点。</param>
        /// <param name="p1">中间点。</param>
        /// <param name="p2">终点（<paramref name="close"/> 为 true 时闭合回 p0）。</param>
        /// <param name="speed">移动速度（单位/秒）。每段时长 = 距离 / speed。</param>
        /// <param name="rounds">循环次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">每段的缓动类型。默认 <see cref="Ease.Linear"/>。</param>
        /// <param name="close">是否追加 p2 → p0 的闭合段。默认 <c>true</c>。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 <c>false</c>。</param>
        /// <param name="cfg">逐阶段配置回调，参数为 <see cref="IndexCtx"/>（阶段句柄 + 下标 + arg）。</param>
        /// <param name="arg">传给 <paramref name="cfg"/> 的参数。</param>
        /// <example>
        /// <code>
        /// Ani.Stage(1, cube).MovePoints(p0, p1, p2, cfg: c =&gt;
        /// {
        ///     // 修改 p2→p0 这一段的 ease：
        ///     if (c.index == 2) c.ani.EaseInBounce();
        /// }).Play();
        /// </code>
        /// </example>
        public static Ani MovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => Ani.Stage(speed.GetTime(p0, p1), go).MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2)).MoveTarget(target, p1, p2, local).EaseMode(ease)
                .TryCfgClose(close, speed, target, p2, p0, local, ease)
                .Loop(rounds)
                .ConfigStages(cfg, arg);

        /// <summary>沿 4 点路径匀速移动，<paramref name="close"/> 时 p3 → p0 闭合。参数语义同 3 点版。</summary>
        public static Ani MovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => Ani.Stage(speed.GetTime(p0, p1), go).MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2)).MoveTarget(target, p1, p2, local).EaseMode(ease)
                .Stage(speed.GetTime(p2, p3)).MoveTarget(target, p2, p3, local).EaseMode(ease)
                .TryCfgClose(close, speed, target, p3, p0, local, ease)
                .Loop(rounds)
                .ConfigStages(cfg, arg);

        /// <summary>沿 5 点路径匀速移动，<paramref name="close"/> 时 p4 → p0 闭合。参数语义同 3 点版。</summary>
        public static Ani MovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => Ani.Stage(speed.GetTime(p0, p1), go).MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2)).MoveTarget(target, p1, p2, local).EaseMode(ease)
                .Stage(speed.GetTime(p2, p3)).MoveTarget(target, p2, p3, local).EaseMode(ease)
                .Stage(speed.GetTime(p3, p4)).MoveTarget(target, p3, p4, local).EaseMode(ease)
                .TryCfgClose(close, speed, target, p4, p0, local, ease)
                .Loop(rounds)
                .ConfigStages(cfg, arg);

        /// <summary>沿 6 点路径匀速移动，<paramref name="close"/> 时 p5 → p0 闭合。参数语义同 3 点版。</summary>
        public static Ani MovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => Ani.Stage(speed.GetTime(p0, p1), go).MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2)).MoveTarget(target, p1, p2, local).EaseMode(ease)
                .Stage(speed.GetTime(p2, p3)).MoveTarget(target, p2, p3, local).EaseMode(ease)
                .Stage(speed.GetTime(p3, p4)).MoveTarget(target, p3, p4, local).EaseMode(ease)
                .Stage(speed.GetTime(p4, p5)).MoveTarget(target, p4, p5, local).EaseMode(ease)
                .TryCfgClose(close, speed, target, p5, p0, local, ease)
                .Loop(rounds)
                .ConfigStages(cfg, arg);

        /// <summary>沿 7 点路径匀速移动，<paramref name="close"/> 时 p6 → p0 闭合。参数语义同 3 点版。</summary>
        public static Ani MovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => Ani.Stage(speed.GetTime(p0, p1), go).MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2)).MoveTarget(target, p1, p2, local).EaseMode(ease)
                .Stage(speed.GetTime(p2, p3)).MoveTarget(target, p2, p3, local).EaseMode(ease)
                .Stage(speed.GetTime(p3, p4)).MoveTarget(target, p3, p4, local).EaseMode(ease)
                .Stage(speed.GetTime(p4, p5)).MoveTarget(target, p4, p5, local).EaseMode(ease)
                .Stage(speed.GetTime(p5, p6)).MoveTarget(target, p5, p6, local).EaseMode(ease)
                .TryCfgClose(close, speed, target, p6, p0, local, ease)
                .Loop(rounds)
                .ConfigStages(cfg, arg);

        /// <summary>沿 8 点路径匀速移动，<paramref name="close"/> 时 p7 → p0 闭合。参数语义同 3 点版。</summary>
        public static Ani MovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true,
            object target = null, bool local = false, Action<IndexCtx> cfg = null, object arg = null)
            => Ani.Stage(speed.GetTime(p0, p1), go).MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2)).MoveTarget(target, p1, p2, local).EaseMode(ease)
                .Stage(speed.GetTime(p2, p3)).MoveTarget(target, p2, p3, local).EaseMode(ease)
                .Stage(speed.GetTime(p3, p4)).MoveTarget(target, p3, p4, local).EaseMode(ease)
                .Stage(speed.GetTime(p4, p5)).MoveTarget(target, p4, p5, local).EaseMode(ease)
                .Stage(speed.GetTime(p5, p6)).MoveTarget(target, p5, p6, local).EaseMode(ease)
                .Stage(speed.GetTime(p6, p7)).MoveTarget(target, p6, p7, local).EaseMode(ease)
                .TryCfgClose(close, speed, target, p7, p0, local, ease)
                .Loop(rounds)
                .ConfigStages(cfg, arg);

        /// <summary>
        /// 在点集合之间按顺序移动（绝对位移）。至少 3 个点。
        /// cfg 下标从 0 开始：0 表示 p0→p1，1 表示 p1→p2……
        /// close = true 时最后还会加一段 pn→p0。
        /// </summary>
        public static Ani MovePoints<I>(this GameObject go, I points, float speed, int rounds = -1,
            Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => MovePointsImpl(go, points, speed, rounds, ease, close, target, local, cfg, arg);

#endregion
    }

    /* 扩展： */
    partial class Preset
    {
#region MovePoints

        // ---------------- MonoBehaviour ----------------

        /// <summary>在若干点之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 4 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 5 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 6 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 7 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 8 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePoints<I>(this MonoBehaviour mb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => mb.gameObject.MovePoints(points, speed, rounds, ease, close, target, local, cfg, arg);

        // ---------------- Transform ----------------

        /// <summary>在若干点之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 4 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 5 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 6 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 7 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 8 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePoints<I>(this Transform ts, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => ts.gameObject.MovePoints(points, speed, rounds, ease, close, null, local, cfg, arg);

        // ============================================================
        // MovePoints（Rigidbody）
        // ============================================================

        /// <summary>在若干点之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition（FixedUpdate）。</summary>
        public static Ani MovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 4 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 5 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 6 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 7 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 8 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints<I>(this Rigidbody rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => rb.gameObject.MovePoints(points, speed, rounds, ease, close, rb, local, cfg, arg);

// ============================================================
// MovePoints（Rigidbody2D）
// ============================================================

        /// <summary>在若干点之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition（FixedUpdate，z 被忽略）。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 4 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 5 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 6 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 7 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 8 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 p6, Vector2 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints<I>(this Rigidbody2D rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => rb.gameObject.MovePoints(points, speed, rounds, ease, close, rb, local, cfg, arg);

        // ---------------- Transform 点集（MonoBehaviour） ----------------

        /// <summary>在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 4 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 5 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 6 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 7 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在 8 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePointsTs<I>(this MonoBehaviour mb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => mb.gameObject.MovePointsTs(points, speed, rounds, ease, close, target, local, cfg, arg);

        // ---------------- Transform 点集（Transform） ----------------

        /// <summary>在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePoints(this Transform ts, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 4 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 5 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 6 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 7 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在 8 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani MovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani MovePointsTs<I>(this Transform ts, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => ts.gameObject.MovePointsTs(points, speed, rounds, ease, close, null, local, cfg, arg);
// ============================================================
// MovePoints（Rigidbody）Transform 点集
// ============================================================

        /// <summary>在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 4 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 5 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 6 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 7 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 8 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani MovePointsTs<I>(this Rigidbody rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => rb.gameObject.MovePointsTs(points, speed, rounds, ease, close, rb, local, cfg, arg);

// ============================================================
// MovePoints（Rigidbody2D）Transform 点集
// ============================================================

        /// <summary>在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition（z 被忽略）。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 4 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 5 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 6 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 7 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在 8 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.gameObject.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, rb, local, cfg, arg);

        /// <summary>在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition。</summary>
        public static Ani MovePointsTs<I>(this Rigidbody2D rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => rb.gameObject.MovePointsTs(points, speed, rounds, ease, close, rb, local, cfg, arg);

#endregion

#region DoMovePoints

        // ---------------- GameObject ----------------

        /// <summary>自动播放：在若干点之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 4 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 5 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 6 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 7 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 8 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints<I>(this GameObject go, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => go.MovePoints(points, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        // ---------------- MonoBehaviour ----------------

        /// <summary>自动播放：在若干点之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 4 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 5 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 6 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 7 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 8 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints<I>(this MonoBehaviour mb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => mb.gameObject.DoMovePoints(points, speed, rounds, ease, close, target, local, cfg, arg);

        // ---------------- Transform ----------------

        /// <summary>自动播放：在若干点之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 4 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 5 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 6 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 7 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 8 个点之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints<I>(this Transform ts, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => ts.gameObject.DoMovePoints(points, speed, rounds, ease, close, null, local, cfg, arg);

        // ---------------- Transform 点集（GameObject） ----------------

        /// <summary>自动播放：在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints(this GameObject go, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 4 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 5 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 6 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 7 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 8 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this GameObject go, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => go.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePointsTs<I>(this GameObject go, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => go.MovePointsTs(points, speed, rounds, ease, close, target, local, cfg, arg).PlayTweenLike();

        // ---------------- Transform 点集（MonoBehaviour） ----------------

        /// <summary>自动播放：在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 4 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 5 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 6 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 7 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在 8 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this MonoBehaviour mb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => mb.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, target, local, cfg, arg);

        /// <summary>自动播放：在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePointsTs<I>(this MonoBehaviour mb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, object target = null, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => mb.gameObject.DoMovePointsTs(points, speed, rounds, ease, close, target, local, cfg, arg);

        // ---------------- Transform 点集（Transform） ----------------

        /// <summary>自动播放：在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePoints(this Transform ts, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 4 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 5 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 6 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 7 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在 8 个 Transform 的位置之间按顺序移动（绝对位移）。</summary>
        public static Ani DoMovePoints(this Transform ts, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => ts.gameObject.DoMovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。</summary>
        public static Ani DoMovePointsTs<I>(this Transform ts, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => ts.gameObject.DoMovePointsTs(points, speed, rounds, ease, close, null, local, cfg, arg);

        /// <summary>自动播放：在若干点之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 4 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 5 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 6 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 7 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 8 个点之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5, Vector3 p6, Vector3 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints<I>(this Rigidbody rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => rb.MovePoints(points, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在若干点之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 4 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 5 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 6 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 7 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 8 个点之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 p6, Vector2 p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在可枚举点序列之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints<I>(this Rigidbody2D rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Vector3>
            => rb.MovePoints(points, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();
// ============================================================
// DoMovePoints（Rigidbody）Transform 点集
// ============================================================

        /// <summary>自动播放：在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 4 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 5 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 6 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 7 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 8 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody.MovePosition。</summary>
        public static Ani DoMovePointsTs<I>(this Rigidbody rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => rb.MovePointsTs(points, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

// ============================================================
// DoMovePoints（Rigidbody2D）Transform 点集
// ============================================================

        /// <summary>自动播放：在若干 Transform 的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition（z 被忽略）。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 4 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 5 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 6 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 7 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在 8 个 Transform 的位置之间按顺序移动（绝对位移）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePoints(this Rigidbody2D rb, Transform p0, Transform p1, Transform p2, Transform p3, Transform p4, Transform p5, Transform p6, Transform p7,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null)
            => rb.MovePoints(p0, p1, p2, p3, p4, p5, p6, p7, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

        /// <summary>自动播放：在可枚举 Transform 序列的位置之间按顺序移动（绝对位移）。至少 3 个点。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoMovePointsTs<I>(this Rigidbody2D rb, I points,
            float speed, int rounds = -1, Ease ease = Ease.Linear, bool close = true, bool local = false,
            Action<IndexCtx> cfg = null, object arg = null) where I : IEnumerable<Transform>
            => rb.MovePointsTs(points, speed, rounds, ease, close, local, cfg, arg).PlayTweenLike();

#endregion
    }
}