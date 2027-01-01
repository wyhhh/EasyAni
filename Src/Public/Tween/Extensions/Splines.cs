using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Catmull-Rom

        /// <summary>
        /// 沿 Catmull-Rom 样条走一遍（匀速，params 点集）。
        /// Catmull-Rom 穿过所有控制点，切线由相邻点自动计算。
        /// <para/>
        /// null 写 Transform.position，Rigidbody 走 MovePosition（FixedUpdate），
        /// Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="closed">是否闭环。闭环时首尾相接。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。</param>
        /// <param name="tension">张力。默认 0.5（标准 Catmull-Rom）。0 更平，越大越甩。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="points">控制点，至少 2 个。</param>
        public Ani CatmullRom<I>(I points, bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null) where I : IEnumerable<Vector3>
            => cantCompile ? LogCantCompile(nameof(CatmullRom)) : CatmullRomAndSet(points, closed, arcSamples, tension, useArcTable, local, target);

        public Ani CatmullRomTs<I>(I points, bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null) where I : IEnumerable<Transform>
            => cantCompile ? LogCantCompile(nameof(CatmullRom)) : CatmullRomTsAndSet(points, closed, arcSamples, tension, useArcTable, local, target);

#endregion

#region Bezier

        /// <summary>
        /// 沿 <see cref="BezierSO"/> 描述的贝塞尔曲线走一遍（匀速）。
        /// 曲线数据来自 ScriptableObject 资产，切线模式由各控制点的 inMode / outMode 决定。
        /// <para/>
        /// null 写 Transform.position，Rigidbody 走 MovePosition（FixedUpdate），
        /// Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="curve">贝塞尔曲线资产，至少 2 个控制点。</param>
        /// <param name="arcSamples">弧长表采样段数。与 curve.arcSamples 不同时会重建曲线弧长表。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani Bezier(BezierSO curve, int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Bezier)) : BezierAndSet(curve, arcSamples, useArcTable, local, target);

#endregion

#region BSpline

        /// <summary>
        /// 沿均匀三次 B-Spline 走一遍（匀速）。
        /// B-Spline 不穿过控制点，曲线落在控制点凸包内，适合做平滑引导线。
        /// 至少需要 4 个控制点。
        /// <para/>
        /// null 写 Transform.position，Rigidbody 走 MovePosition（FixedUpdate），
        /// Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="closed">是否闭环。闭环时首尾相接。</param>
        /// <param name="arcSamples">弧长表采样段数。越大越精确，默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="points">控制点，至少 4 个。</param>
        public Ani BSpline<I>(I points, bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null) where I : IEnumerable<Vector3>
            => cantCompile ? LogCantCompile(nameof(BSpline)) : BSplineAndSet(points, closed, arcSamples, useArcTable, local, target);

        public Ani BSplineTs<I>(I points, bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null) where I : IEnumerable<Transform>
            => cantCompile ? LogCantCompile(nameof(BSpline)) : BSplineTsAndSet(points, closed, arcSamples, useArcTable, local, target);

#endregion

#region CubieSpline

        /// <summary>
        /// 沿自然三次样条（Cubic Spline）走一遍（匀速）。
        /// 曲线穿过所有控制点，二阶导连续，整体光滑。
        /// 至少需要 2 个控制点。
        /// <para/>
        /// null 写 Transform.position，Rigidbody 走 MovePosition（FixedUpdate），
        /// Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="closed">是否闭环。闭环时首尾相接。</param>
        /// <param name="arcSamples">弧长表采样段数。越大越精确，默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="points">控制点，至少 2 个。</param>
        public Ani CubicSpline<I>(I points, bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null) where I : IEnumerable<Vector3>
            => cantCompile ? LogCantCompile(nameof(CubicSpline)) : CubicSplineAndSet(points, closed, arcSamples, useArcTable, local, target);

        public Ani CubicSplineTs<I>(I points, bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null) where I : IEnumerable<Transform>
            => cantCompile ? LogCantCompile(nameof(CubicSpline)) : CubicSplineTsAndSet(points, closed, arcSamples, useArcTable, local, target);

#endregion
    }

    partial class Tween
    {
#region CatumllRom

// ============================================================
// CatmullRom（GameObject）— Vector3 版
// ============================================================
        /// <summary>
        /// 沿 Catmull-Rom 样条走一遍（匀速），并自动播放（OneShot）。
        /// Catmull-Rom 穿过所有控制点，切线由相邻点自动计算。
        /// <para/>
        /// null 写 Transform.position，RectTransform 写 anchoredPosition，
        /// Rigidbody 走 MovePosition（FixedUpdate），Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="points">控制点，至少 2 个。</param>
        /// <param name="closed">是否闭环。闭环时首尾相接。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。</param>
        /// <param name="tension">张力。默认 0.5（标准 Catmull-Rom）。0 更平，越大越甩。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOCatmullRom<I>(this GameObject go, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time, go).CatmullRom(points, closed, arcSamples, tension, useArcTable, local, target).PlayTweenLike();

// ============================================================
// CatmullRom（GameObject）— Transform 集合版
// ============================================================
        public static Ani DOCatmullRomTs<I>(this GameObject go, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time, go).CatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, target).PlayTweenLike();

// ============================================================
// CatmullRom（MonoBehaviour）
// ============================================================
        public static Ani DOCatmullRom<I>(this MonoBehaviour mb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => mb.gameObject.DOCatmullRom(points, closed, arcSamples, tension, useArcTable, local, target, time);

        public static Ani DOCatmullRomTs<I>(this MonoBehaviour mb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => mb.gameObject.DOCatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, target, time);

// ============================================================
// CatmullRom（Transform）
// ============================================================
        public static Ani DOCatmullRom<I>(this Transform ts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => ts.gameObject.DOCatmullRom(points, closed, arcSamples, tension, useArcTable, local, target, time);

        public static Ani DOCatmullRomTs<I>(this Transform ts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => ts.gameObject.DOCatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, target, time);

// ============================================================
// CatmullRom（Rigidbody）
// ============================================================
        public static Ani DOCatmullRom<I>(this Rigidbody rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time).CatmullRom(points, closed, arcSamples, tension, useArcTable, local, rb).PlayTweenLike();

        public static Ani DOCatmullRomTs<I>(this Rigidbody rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time).CatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// CatmullRom（Rigidbody2D）
// ============================================================
        public static Ani DOCatmullRom<I>(this Rigidbody2D rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time).CatmullRom(points, closed, arcSamples, tension, useArcTable, local, rb).PlayTweenLike();

        public static Ani DOCatmullRomTs<I>(this Rigidbody2D rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time).CatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// CatmullRom（RectTransform）
// ============================================================
        public static Ani DOCatmullRom<I>(this RectTransform rts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time, rts.gameObject).CatmullRom(points, closed, arcSamples, tension, useArcTable, local, rts).PlayTweenLike();

        public static Ani DOCatmullRomTs<I>(this RectTransform rts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples, float tension = 0.5f,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time, rts.gameObject).CatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, rts).PlayTweenLike();

#endregion

#region Bezier

// ============================================================
// Bezier（GameObject）
// ============================================================
        /// <summary>
        /// 沿 <see cref="BezierSO"/> 描述的贝塞尔曲线走一遍（匀速），并自动播放（OneShot）。
        /// 曲线数据来自 ScriptableObject 资产，切线模式由各控制点的 inMode / outMode 决定。
        /// <para/>
        /// null 写 Transform.position，RectTransform 写 anchoredPosition，
        /// Rigidbody 走 MovePosition（FixedUpdate），Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="curve">贝塞尔曲线资产，至少 2 个控制点。</param>
        /// <param name="arcSamples">弧长表采样段数。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速；<c>false</c> 按参数 t。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOBezier(this GameObject go, BezierSO curve,
            int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Bezier(curve, arcSamples, useArcTable, local, target).PlayTweenLike();

        public static Ani DOBezier(this MonoBehaviour mb, BezierSO curve,
            int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOBezier(curve, arcSamples, useArcTable, local, target, time);

        public static Ani DOBezier(this Transform ts, BezierSO curve,
            int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOBezier(curve, arcSamples, useArcTable, local, target, time);

        public static Ani DOBezier(this Rigidbody rb, BezierSO curve,
            int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, float time = 1)
            => Ani.TweenSet(time).Bezier(curve, arcSamples, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// Bezier（Rigidbody2D）
// ============================================================
        public static Ani DOBezier(this Rigidbody2D rb, BezierSO curve,
            int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, float time = 1)
            => Ani.TweenSet(time).Bezier(curve, arcSamples, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// Bezier（RectTransform）
// ============================================================
        public static Ani DOBezier(this RectTransform rts, BezierSO curve,
            int arcSamples = Shape.ArcSamples, bool useArcTable = true,
            bool local = false, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).Bezier(curve, arcSamples, useArcTable, local, rts).PlayTweenLike();

#endregion

#region BSpline

// ============================================================
// BSpline（GameObject）— Vector3 版
// ============================================================
        /// <summary>
        /// 沿均匀三次 B-Spline 走一遍（匀速），并自动播放（OneShot）。
        /// B-Spline 不穿过控制点，曲线落在控制点凸包内，适合做平滑引导线。至少需要 4 个控制点。
        /// <para/>
        /// null 写 Transform.position，RectTransform 写 anchoredPosition，
        /// Rigidbody 走 MovePosition（FixedUpdate），Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="points">控制点，至少 4 个。</param>
        /// <param name="closed">是否闭环。闭环时首尾相接。</param>
        /// <param name="arcSamples">弧长表采样段数。</param>
        /// <param name="useArcTable">是否按弧长参数化：<c>true</c> 匀速；<c>false</c> 按参数 t。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOBSpline<I>(this GameObject go, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time, go).BSpline(points, closed, arcSamples, useArcTable, local, target).PlayTweenLike();

// ============================================================
// BSpline（GameObject）— Transform 集合版
// ============================================================
        public static Ani DOBSplineTs<I>(this GameObject go, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time, go).BSplineTs(points, closed, arcSamples, useArcTable, local, target).PlayTweenLike();

// ============================================================
// BSpline（MonoBehaviour）
// ============================================================
        public static Ani DOBSpline<I>(this MonoBehaviour mb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => mb.gameObject.DOBSpline(points, closed, arcSamples, useArcTable, local, target, time);

        public static Ani DOBSplineTs<I>(this MonoBehaviour mb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => mb.gameObject.DOBSplineTs(points, closed, arcSamples, useArcTable, local, target, time);

// ============================================================
// BSpline（Transform）
// ============================================================
        public static Ani DOBSpline<I>(this Transform ts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => ts.gameObject.DOBSpline(points, closed, arcSamples, useArcTable, local, target, time);

        public static Ani DOBSplineTs<I>(this Transform ts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => ts.gameObject.DOBSplineTs(points, closed, arcSamples, useArcTable, local, target, time);

// ============================================================
// BSpline（Rigidbody）
// ============================================================
        public static Ani DOBSpline<I>(this Rigidbody rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time).BSpline(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

        public static Ani DOBSplineTs<I>(this Rigidbody rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time).BSplineTs(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// BSpline（Rigidbody2D）
// ============================================================
        public static Ani DOBSpline<I>(this Rigidbody2D rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time).BSpline(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

        public static Ani DOBSplineTs<I>(this Rigidbody2D rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time).BSplineTs(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// BSpline（RectTransform）
// ============================================================
        public static Ani DOBSpline<I>(this RectTransform rts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time, rts.gameObject).BSpline(points, closed, arcSamples, useArcTable, local, rts).PlayTweenLike();

        public static Ani DOBSplineTs<I>(this RectTransform rts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time, rts.gameObject).BSplineTs(points, closed, arcSamples, useArcTable, local, rts).PlayTweenLike();

#endregion

#region CubicSpline

// ============================================================
// CubicSpline（GameObject）— Vector3 版
// ============================================================
        /// <summary>
        /// 沿自然三次样条（Cubic Spline）走一遍（匀速），并自动播放（OneShot）。
        /// 曲线穿过所有控制点，二阶导连续，整体光滑。至少需要 2 个控制点。
        /// <para/>
        /// null 写 Transform.position，RectTransform 写 anchoredPosition，
        /// Rigidbody 走 MovePosition（FixedUpdate），Rigidbody2D 走 MovePosition（Vector2，z 被忽略）。
        /// </summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="points">控制点，至少 2 个。</param>
        /// <param name="closed">是否闭环。闭环时首尾相接。</param>
        /// <param name="arcSamples">弧长表采样段数。</param>
        /// <param name="useArcTable">是否按弧长参数化：<c>true</c> 匀速；<c>false</c> 按参数 t。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOCubicSpline<I>(this GameObject go, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time, go).CubicSpline(points, closed, arcSamples, useArcTable, local, target).PlayTweenLike();

// ============================================================
// CubicSpline（GameObject）— Transform 集合版
// ============================================================
        public static Ani DOCubicSplineTs<I>(this GameObject go, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time, go).CubicSplineTs(points, closed, arcSamples, useArcTable, local, target).PlayTweenLike();

// ============================================================
// CubicSpline（MonoBehaviour）
// ============================================================
        public static Ani DOCubicSpline<I>(this MonoBehaviour mb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => mb.gameObject.DOCubicSpline(points, closed, arcSamples, useArcTable, local, target, time);

        public static Ani DOCubicSplineTs<I>(this MonoBehaviour mb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => mb.gameObject.DOCubicSplineTs(points, closed, arcSamples, useArcTable, local, target, time);

// ============================================================
// CubicSpline（Transform）
// ============================================================
        public static Ani DOCubicSpline<I>(this Transform ts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Vector3>
            => ts.gameObject.DOCubicSpline(points, closed, arcSamples, useArcTable, local, target, time);

        public static Ani DOCubicSplineTs<I>(this Transform ts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, object target = null, float time = 1)
            where I : IEnumerable<Transform>
            => ts.gameObject.DOCubicSplineTs(points, closed, arcSamples, useArcTable, local, target, time);

// ============================================================
// CubicSpline（Rigidbody）
// ============================================================
        public static Ani DOCubicSpline<I>(this Rigidbody rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time).CubicSpline(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

        public static Ani DOCubicSplineTs<I>(this Rigidbody rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time).CubicSplineTs(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// CubicSpline（Rigidbody2D）
// ============================================================
        public static Ani DOCubicSpline<I>(this Rigidbody2D rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time).CubicSpline(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

        public static Ani DOCubicSplineTs<I>(this Rigidbody2D rb, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time).CubicSplineTs(points, closed, arcSamples, useArcTable, local, rb).PlayTweenLike();

// ============================================================
// CubicSpline（RectTransform）
// ============================================================
        public static Ani DOCubicSpline<I>(this RectTransform rts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Vector3>
            => Ani.TweenSet(time, rts.gameObject).CubicSpline(points, closed, arcSamples, useArcTable, local, rts).PlayTweenLike();

        public static Ani DOCubicSplineTs<I>(this RectTransform rts, I points,
            bool closed = false, int arcSamples = Shape.ArcSamples,
            bool useArcTable = true, bool local = false, float time = 1)
            where I : IEnumerable<Transform>
            => Ani.TweenSet(time, rts.gameObject).CubicSplineTs(points, closed, arcSamples, useArcTable, local, rts).PlayTweenLike();

#endregion
    }

    /// <summary>
    /// 弧长表：预计算 t → 累积弧长，运行时按弧长反查 t（二分）。
    /// </summary>
    public sealed class ArcTable : IDisposable
    {
        /// <summary>
        /// 弧长表的总弧长：
        /// </summary>
        public float totalLen { get; private set; }

        RefList<float> _t = new(Shape.ArcSamples + 1); // 每个采样点对应的 t（单调递增）
        RefList<float> _len = new(Shape.ArcSamples + 1); // 每个采样点对应的累积弧长（单调递增）
        int _count; // 采样段数

        // 上次命中的段下标（lo-1 到 lo 之间），用于连续查询时局部搜索：
        int _lastIdx = -1;

        public ArcTable()
        {
        }

        /// <summary>
        /// 从对象池取出元素并重置：
        /// </summary>
        public static ArcTable Spawn<T>(Func<float, T, Vector3> sample, T arg, int segments) =>
            Pools.arcTablePool.Rent().Build(sample, arg, segments);

        /// <summary>
        /// 返还给对象池，*使用完必须归还对象池，否则将会造成内存泄露！
        /// 推荐使用 RAII 模式自动释放：
        /// </summary>
        public void Return() => Pools.arcTablePool.Return(this);

        /// <summary>
        /// 构建弧长表。sample 是「(ctx, t) → 点」的求值委托，segments 是采样段数。
        /// </summary>
        /// <typeparam name="T">传给 sample 的上下文类型。</typeparam>
        /// <param name="arg">上下文参数，原样传给 sample。</param>
        /// <param name="sample">采样委托：接收 ctx 与 t，返回对应点。</param>
        /// <param name="segments">采样段数，至少为 2。</param>
        /// <summary>
        /// 重置并重新采样（复用 RefList 内部数组，Clear 后 EnsureExtra）。
        /// </summary>
        public ArcTable Build<T>(Func<float, T, Vector3> sample, T arg, int segments)
        {
            _lastIdx = -1; // 复用池对象，清掉旧缓存

            var count = Mathf.Max(2, segments);

            // 我们先清空缓存：
            _t.Clear();
            _len.Clear();
            _t.EnsureExtra(count + 1);
            _len.EnsureExtra(count + 1);

            var prev = sample(0f, arg);

            _t.Add(0f);
            _len.Add(0f);

            var acc = 0f;

            for (var i = 1; i <= count; i++)
            {
                var ti = i / (float)count;
                var cur = sample(ti, arg);

                acc += Vector3.Distance(prev, cur);

                _t.Add(ti);
                _len.Add(acc);
                prev = cur;
            }

            _count = count;
            totalLen = acc;
            return this;
        }

        /// <summary>
        /// 按归一化弧长 u（0-1）反查对应的参数 t。
        /// <para/>
        /// 采用「缓存上次下标 + 局部搜索」策略：连续查询时接近 O(1)，
        /// 跳变时回退二分，精度与二分完全一致。
        /// </summary>
        public float TAtDistance(float u)
        {
            if (totalLen <= 0f) return 0f;

            // 这里需要 clamp，因为可能是 increase：
            var target = Mathf.Clamp01(u) * totalLen;

            var lo = FindLo(target);

            if (lo <= 0) return _t[0];

            var lenLo = _len[lo - 1];
            var lenHi = _len[lo];
            var tLo = _t[lo - 1];
            var tHi = _t[lo];

            var segLen = lenHi - lenLo;
            if (segLen <= 0f) return tLo;

            var f = (target - lenLo) / segLen;

            return Mathf.Lerp(tLo, tHi, f);
        }

        /// <summary>
        /// 找到第一个 _len[i] >= target 的 i。
        /// 优先从上次下标附近局部搜索；跳变时回退二分。
        /// </summary>
        int FindLo(float target)
        {
            var n = _count; // 合法 lo 范围 [0, n]

            var i = _lastIdx;

            // 首次查询或无效缓存：直接二分：
            if (i < 0 || i > n)
                return BinarySearch(target);

            // 局部搜索：从 i 开始，按方向线性移动，最多走 _localScanLimit 步，
            // 超出则认为发生跳变，回退二分：
            const int localScanLimit = 8;

            // 先处理 i 处的边界：我们要找第一个 _len[lo] >= target。
            // 若 _len[i] >= target，向左收缩；否则向右扩张。
            if (_len[i] >= target)
            {
                var steps = 0;

                while (i > 0 && _len[i - 1] >= target)
                {
                    i--;
                    if (++steps > localScanLimit) return BinarySearch(target);
                }

                _lastIdx = i;
                return i;
            }

            // _len[i] < target，向右找第一个 >= target：
            while (i < n && _len[i] < target)
            {
                i++;
                if (i - _lastIdx > localScanLimit) return BinarySearch(target);
            }

            _lastIdx = i;
            return i;
        }

        int BinarySearch(float target)
        {
            var lo = 0;
            var hi = _count;

            while (lo < hi)
            {
                var mid = (lo + hi) >> 1;

                if (_len[mid] < target) lo = mid + 1;
                else hi = mid;
            }

            _lastIdx = lo;
            return lo;
        }

        /// <summary>
        /// Dispose就是归还对象池：
        /// </summary>
        public void Dispose() => Return();
    }
}