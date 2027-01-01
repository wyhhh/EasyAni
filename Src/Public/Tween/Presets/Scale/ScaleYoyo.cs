using UnityEngine;

namespace EasyAniLib
{
    // 对称缩放一个物体，本质就是 Scale + YoyoLoop：
    partial struct Ani
    {
        /// <summary>
        /// 对称缩放：缩放到目标值并做 Yoyo 循环。
        /// 本质是 ScaleTo + YoyoLoop。
        /// </summary>
        /// <param name="target">目标缩放值。</param>
        /// <param name="from">初始缩放值。</param> /// <param name="ease">缓动类型。默认 OutSine。</param>
        /// <param name="times">循环次数。-1 表示无限循环。默认 1。</param>
        public Ani ScaleYoyo(Vector3 target, Ease ease = Ease.OutSine, Vector3? from = null, int times = 1) => ScaleTo(target).From(from).EaseMode(ease).LoopYoyo(times);

        /// <summary>
        /// 对称缩放：缩放到目标值并做 Yoyo 循环。
        /// 本质是 ScaleTo + YoyoLoop。
        /// </summary>
        /// <param name="target">目标缩放值 float 版本。</param>
        /// <param name="from">初始缩放值。</param> /// <param name="ease">缓动类型。默认 OutSine。</param>
        /// <param name="times">循环次数。-1 表示无限循环。默认 1。</param>
        public Ani ScaleYoyo(float target, Ease ease = Ease.OutSine, Vector3? from = null, int times = 1) => ScaleYoyo(new Vector3(target, target, target), ease, from, times);

        /// <summary>挤压：横向变宽、纵向压扁，Yoyo 循环。等价于 <c>ScaleYoyo(SqueezeVec3, ease, from, times)</c>。</summary>
        /// <param name="ease">缓动类型。默认 OutSine。</param>
        /// <param name="from">初始缩放值。null 表示从当前值开始。</param>
        /// <param name="times">循环次数。-1 表示无限循环。默认 1。</param>
        public Ani Squeeze(Ease ease = Ease.OutSine, Vector3? from = null, int times = 1)
            => ScaleYoyo(Preset.SqueezeVec3, ease, from, times);

        /// <summary>拉伸：纵向变高、横向变窄，Yoyo 循环。等价于 <c>ScaleYoyo(StretchVec3, ease, from, times)</c>。</summary>
        public Ani Stretch(Ease ease = Ease.OutSine, Vector3? from = null, int times = 1)
            => ScaleYoyo(Preset.StretchVec3, ease, from, times);

        /// <summary>脉冲：整体放大，Yoyo 循环。等价于 <c>ScaleYoyo(PulseVec3, ease, from, times)</c>。</summary>
        public Ani Pulse(Ease ease = Ease.OutSine, Vector3? from = null, int times = 1)
            => ScaleYoyo(Preset.PulseVec3, ease, from, times);

        /// <summary>收缩：整体缩小，Yoyo 循环。等价于 <c>ScaleYoyo(ShrinkVec3, ease, from, times)</c>。</summary>
        public Ani Shrink(Ease ease = Ease.OutSine, Vector3? from = null, int times = 1)
            => ScaleYoyo(Preset.ShrinkVec3, ease, from, times);

        /// <summary>横向拉宽，Yoyo 循环。等价于 <c>ScaleYoyo(WideVec3, ease, from, times)</c>。</summary>
        public Ani Wide(Ease ease = Ease.OutSine, Vector3? from = null, int times = 1)
            => ScaleYoyo(Preset.WideVec3, ease, from, times);

        /// <summary>纵向拉高，Yoyo 循环。等价于 <c>ScaleYoyo(TallVec3, ease, from, times)</c>。</summary>
        public Ani Tall(Ease ease = Ease.OutSine, Vector3? from = null, int times = 1)
            => ScaleYoyo(Preset.TallVec3, ease, from, times);
    }

    partial class Preset
    {
        /// <summary>
        /// 推荐对称缩放时间。
        /// </summary>
        public const float ScaleYoyoTime = 0.2f;

        /// <summary>
        /// 挤压效果缩放预设值。压扁：横向变宽，纵向压扁。
        /// </summary>
        public static Vector3 SqueezeVec3 = new(1.16f, 0.91f, 1.16f);

        /// <summary>
        ///挤压效果缩放预设值。拉伸：纵向变高，横向变窄。
        /// </summary>
        public static Vector3 StretchVec3 = new(0.91f, 1.16f, 0.91f);

        /// <summary>
        /// 脉冲心跳缩放预设值。脉冲：整体放大。
        /// </summary>
        public static Vector3 PulseVec3 = new(1.2f, 1.2f, 1.2f);

        /// <summary>
        /// 收缩效果缩放预设值。收缩：整体缩小。
        /// </summary>
        public static Vector3 ShrinkVec3 = new(0.8f, 0.8f, 0.8f);

        /// <summary>
        /// 收缩效果缩放预设值。 单向变化：横向拉宽。
        /// </summary>
        public static Vector3 WideVec3 = new(1.2f, 1f, 1f);

        /// <summary>
        /// 收缩效果缩放预设值。 单向变化：纵向拉高。
        /// </summary>
        public static Vector3 TallVec3 = new(1f, 1.2f, 1f);

        /// <summary>
        /// 自动播放的 GameObject 对称缩放预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">目标缩放值。</param>
        /// <param name="from">初始缩放值。</param>
        /// <param name="ease">缓动类型。默认 OutSine。</param>
        /// <param name="times">循环次数。-1 表示无限循环。默认 1。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleYoyo(this GameObject go, Vector3 target, Vector3? from = null,
            Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(target, ease, from, times).PlayTweenLike();

        /// <summary>
        /// 自动播放的 MonoBehaviour 对称缩放预设。
        /// </summary>
        public static Ani DOScaleYoyo(this MonoBehaviour mb, Vector3 target, Vector3? from = null,
            Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOScaleYoyo(target, from, ease, times, time);

        /// <summary>
        /// 自动播放的 Transform 对称缩放预设。
        /// </summary>
        public static Ani DOScaleYoyo(this Transform ts, Vector3 target, Vector3? from = null,
            Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOScaleYoyo(target, from, ease, times, time);

        // ================= Squeeze（挤压） =================

        /// <summary>自动播放的挤压：横向变宽、纵向压扁，Yoyo 循环。等价于 <c>DOScaleYoyo(SqueezeVec3, from, ...)</c>。</summary>
        public static Ani DOSqueeze(this GameObject go, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(SqueezeVec3, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的挤压。</summary>
        public static Ani DOSqueeze(this MonoBehaviour mb, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOSqueeze(from, ease, times, time);

        /// <summary>自动播放的挤压。</summary>
        public static Ani DOSqueeze(this Transform ts, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOSqueeze(from, ease, times, time);

        // ================= Stretch（拉伸） =================

        /// <summary>自动播放的拉伸：纵向变高、横向变窄，Yoyo 循环。等价于 <c>DOScaleYoyo(StretchVec3, from, ...)</c>。</summary>
        public static Ani DOStretch(this GameObject go, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(StretchVec3, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的拉伸。</summary>
        public static Ani DOStretch(this MonoBehaviour mb, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOStretch(from, ease, times, time);

        /// <summary>自动播放的拉伸。</summary>
        public static Ani DOStretch(this Transform ts, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOStretch(from, ease, times, time);

        // ================= Pulse（脉冲） =================

        /// <summary>自动播放的脉冲：整体放大，Yoyo 循环。等价于 <c>DOScaleYoyo(PulseVec3, from, ...)</c>。</summary>
        public static Ani DOPulse(this GameObject go, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(PulseVec3, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的脉冲。</summary>
        public static Ani DOPulse(this MonoBehaviour mb, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOPulse(from, ease, times, time);

        /// <summary>自动播放的脉冲。</summary>
        public static Ani DOPulse(this Transform ts, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOPulse(from, ease, times, time);

        // ================= Shrink（收缩） =================

        /// <summary>自动播放的收缩：整体缩小，Yoyo 循环。等价于 <c>DOScaleYoyo(ShrinkVec3, from, ...)</c>。</summary>
        public static Ani DOShrink(this GameObject go, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(ShrinkVec3, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的收缩。</summary>
        public static Ani DOShrink(this MonoBehaviour mb, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOShrink(from, ease, times, time);

        /// <summary>自动播放的收缩。</summary>
        public static Ani DOShrink(this Transform ts, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOShrink(from, ease, times, time);

        // ================= Wide（横向拉宽） =================

        /// <summary>自动播放的横向拉宽，Yoyo 循环。等价于 <c>DOScaleYoyo(WideVec3, from, ...)</c>。</summary>
        public static Ani DOWide(this GameObject go, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(WideVec3, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的横向拉宽。</summary>
        public static Ani DOWide(this MonoBehaviour mb, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOWide(from, ease, times, time);

        /// <summary>自动播放的横向拉宽。</summary>
        public static Ani DOWide(this Transform ts, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOWide(from, ease, times, time);

        // ================= Tall（纵向拉高） =================

        /// <summary>自动播放的纵向拉高，Yoyo 循环。等价于 <c>DOScaleYoyo(TallVec3, from, ...)</c>。</summary>
        public static Ani DOTall(this GameObject go, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => Ani.TweenSet(time, go).ScaleYoyo(TallVec3, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的纵向拉高。</summary>
        public static Ani DOTall(this MonoBehaviour mb, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => mb.gameObject.DOTall(from, ease, times, time);

        /// <summary>自动播放的纵向拉高。</summary>
        public static Ani DOTall(this Transform ts, Vector3? from = null, Ease ease = Ease.OutSine, int times = 1, float time = ScaleYoyoTime)
            => ts.gameObject.DOTall(from, ease, times, time);
    }
}