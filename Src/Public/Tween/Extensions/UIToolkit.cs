using UnityEngine;
using UnityEngine.UIElements;

namespace EasyAniLib
{
    partial struct Ani
    {
        // ============================================================
        // VisualElement — Move（translate，Vector3）
        // ============================================================

        /// <summary>
        /// VisualElement 的 translate 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// 语义：设置 <c>style.translate</c>（相对布局位置的平移量），不是绝对坐标。
        /// </summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="from">起始 translate。</param>
        /// <param name="to">目标 translate。</param>
        public Ani Move(VisualElement ve, Vector3 from, Vector3 to)
            => cantCompile ? LogCantCompile(nameof(Move)) : MoveAndSet(ve, from, to);

        // ============================================================
        // VisualElement — XxxTo（从当前值开始）
        // ============================================================

        /// <summary>VisualElement 的 translate 插值：从当前 translate 到 <paramref name="to"/>。</summary>
        public Ani MoveTo(VisualElement ve, Vector3 to)
            => cantCompile ? LogCantCompile(nameof(MoveTo)) : MoveToAndSet(ve, to);

        // ============================================================
        // VisualElement — Scale（scale，Vector2）
        // ============================================================

        /// <summary>
        /// VisualElement 的 scale 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// 语义：设置 <c>style.scale</c>（相对元素布局尺寸的缩放），(1,1) 为原始大小，(2,2) 为放大 2 倍。
        /// </summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="from">起始 scale。</param>
        /// <param name="to">目标 scale。</param>
        public Ani Scale(VisualElement ve, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(Scale)) : ScaleAndSet(ve, from, to);

        /// <summary>VisualElement 的 scale 插值：从当前 scale 到 <paramref name="to"/>。</summary>
        public Ani ScaleTo(VisualElement ve, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(ScaleTo)) : ScaleToAndSet(ve, to);

        // ============================================================
        // VisualElement — Rotate（rotate，float，度）
        // ============================================================

        /// <summary>
        /// VisualElement 的 rotate 插值：从 <paramref name="fromDeg"/> 到 <paramref name="toDeg"/>（度）。
        /// <para/>
        /// 语义：设置 <c>style.rotate</c>（相对元素布局的旋转，绕 Z 轴）。
        /// </summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="fromDeg">起始旋转角（度）。</param>
        /// <param name="toDeg">目标旋转角（度）。</param>
        public Ani Rotate(VisualElement ve, float fromDeg, float toDeg)
            => cantCompile ? LogCantCompile(nameof(Rotate)) : RotateAndSet(ve, fromDeg, toDeg);

        /// <summary>VisualElement 的 rotate 插值：从当前 rotate 到 <paramref name="toDeg"/>（度）。</summary>
        public Ani RotateTo(VisualElement ve, float toDeg)
            => cantCompile ? LogCantCompile(nameof(RotateTo)) : RotateToAndSet(ve, toDeg);

        // ============================================================
        // VisualElement — Opacity（opacity，float，0~1）
        // ============================================================

        /// <summary>
        /// VisualElement 的 opacity 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// 语义：设置 <c>style.opacity</c>（0 全透明，1 不透明）。
        /// </summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="from">起始不透明度（0~1）。</param>
        /// <param name="to">目标不透明度（0~1）。</param>
        public Ani Opacity(VisualElement ve, float from, float to)
            => cantCompile ? LogCantCompile(nameof(Opacity)) : OpacityAndSet(ve, from, to);

        /// <summary>VisualElement 的 opacity 插值：从当前 opacity 到 <paramref name="to"/>。</summary>
        public Ani OpacityTo(VisualElement ve, float to)
            => cantCompile ? LogCantCompile(nameof(FadeTo)) : FadeToAndSet(ve, to);
    }

    partial class EasyAni
    {
        // ============================================================
        // VisualElement — 读当前值（resolvedStyle）
        // ============================================================

        /// <summary>读取当前 translate（来自 resolvedStyle，需元素已挂载）。</summary>
        public static Vector3 GetTranslate(this VisualElement ve) => ve.resolvedStyle.translate;

        /// <summary>读取当前 scale（来自 resolvedStyle，需元素已挂载）。</summary>
        public static Vector2 GetScale(this VisualElement ve)
            => ve.resolvedStyle.scale.value;

        /// <summary>读取当前 rotate 角度（度，来自 resolvedStyle，需元素已挂载）。</summary>
        public static float GetRotateDeg(this VisualElement ve)
            => ve.resolvedStyle.rotate.angle.ToDegrees();

        /// <summary>读取当前 opacity（来自 resolvedStyle，需元素已挂载）。</summary>
        public static float GetOpacity(this VisualElement ve)
            => ve.resolvedStyle.opacity;

// ============================================================
// VisualElement — 写值（inline style）
// ============================================================

        /// <summary>写入 VisualElement 的 translate（inline style）。</summary>
        public static void SetTranslate(this VisualElement ve, Vector3 v)
            => ve.style.translate = new Translate(v.x, v.y, v.z);

        /// <summary>写入 VisualElement 的 scale（inline style）。</summary>
        public static void SetScale(this VisualElement ve, Vector2 v)
            => ve.style.scale = new Scale(v);

        /// <summary>写入 VisualElement 的 rotate（inline style，度）。</summary>
        public static void SetRotateDeg(this VisualElement ve, float v)
            => ve.style.rotate = new Rotate(new Angle(v, AngleUnit.Degree));

        /// <summary>写入 VisualElement 的 opacity（inline style，0~1）。</summary>
        public static void SetOpacity(this VisualElement ve, float v)
            => ve.style.opacity = v;
    }

    partial class Tween
    {
// ============================================================
// VisualElement — Move
// ============================================================

        /// <summary>自动播放：VisualElement 的 translate 插值。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMove(this VisualElement ve, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time).Move(ve, from, to).PlayTweenLike();

        /// <summary>自动播放：VisualElement 的 translate 插值（从当前值）。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="to">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveTo(this VisualElement ve, Vector3 to, float time = 1)
            => Ani.TweenSet(time).MoveTo(ve, to).PlayTweenLike();

// ============================================================
// VisualElement — Scale
// ============================================================

        /// <summary>自动播放：VisualElement 的 scale 插值。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="from">起始缩放。</param>
        /// <param name="to">目标缩放。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScale(this VisualElement ve, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time).Scale(ve, from, to).PlayTweenLike();

        /// <summary>自动播放：VisualElement 的 scale 插值（从当前值）。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="to">目标缩放。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleTo(this VisualElement ve, Vector2 to, float time = 1)
            => Ani.TweenSet(time).ScaleTo(ve, to).PlayTweenLike();

// ============================================================
// VisualElement — Rotate
// ============================================================

        /// <summary>自动播放：VisualElement 的 rotate 插值（度）。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="fromDeg">起始角度（度）。</param>
        /// <param name="toDeg">目标角度（度）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotate(this VisualElement ve, float fromDeg, float toDeg, float time = 1)
            => Ani.TweenSet(time).Rotate(ve, fromDeg, toDeg).PlayTweenLike();

        /// <summary>自动播放：VisualElement 的 rotate 插值（从当前值，度）。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="toDeg">目标角度（度）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateTo(this VisualElement ve, float toDeg, float time = 1)
            => Ani.TweenSet(time).RotateTo(ve, toDeg).PlayTweenLike();

// ============================================================
// VisualElement — Opacity
// ============================================================

        /// <summary>自动播放：VisualElement 的 opacity 插值（0~1）。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="from">起始 opacity。</param>
        /// <param name="to">目标 opacity。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOOpacity(this VisualElement ve, float from, float to, float time = 1)
            => Ani.TweenSet(time).Opacity(ve, from, to).PlayTweenLike();

        /// <summary>自动播放：VisualElement 的 opacity 插值（从当前值）。</summary>
        /// <param name="ve">目标 VisualElement。</param>
        /// <param name="to">目标 opacity。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOOpacityTo(this VisualElement ve, float to, float time = 1)
            => Ani.TweenSet(time).OpacityTo(ve, to).PlayTweenLike();
    }
}