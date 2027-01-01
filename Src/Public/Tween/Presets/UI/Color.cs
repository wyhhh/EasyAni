using UnityEngine;
using UnityEngine.UI;

namespace EasyAniLib
{
    partial struct Ani
    {
#region ColorYoyo
        /// <summary>
        /// 颜色 Yoyo 循环：从 <paramref name="from"/>（或当前颜色）过渡到 <paramref name="target"/>，
        /// 再 yoyo 回起点，循环 <paramref name="times"/> 个来回。
        /// <para/>
        /// 等价于 <c>ColorTo(target).From(from).EaseMode(ease).LoopYoyo(times)</c>。
        /// <para/>
        /// <b>Yoyo 语义</b>：<c>times = 1</c> 表示“去一次 + 回一次”（一个完整来回），
        /// 不是“只去一次”。<c>times = 2</c> 表示两个来回。
        /// <para/>
        /// <b><paramref name="from"/> 为 null</b>：从当前颜色开始（创建时读一次当前颜色作为起点）。
        /// 传非 null 时，从指定颜色开始，不读当前颜色。
        /// <para/>
        /// 适用于：受击闪烁、UI 提示脉冲、低血量警告等“颜色来回渐变”的效果。
        /// 如果只需要“去一次不回”，用 <c>ColorTo</c>；如果需要“去 + 回但只一次”，用 <c>ColorTo(...).LoopYoyo(1)</c>。
        /// </summary>
        /// <param name="target">目标颜色。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutSine"/>（先快后慢，柔和）。</param>
        /// <param name="from">起始颜色。null 表示从当前颜色开始。默认 null。</param>
        /// <param name="times">yoyo 来回次数。1 表示一个完整来回（去 + 回）。默认 1。</param>
        public Ani ColorYoyo(Color target, Ease ease = Ease.OutSine, Color? from = null, int times = 1) =>
            ColorTo(target).From(from).EaseMode(ease).LoopYoyo(times);
        
#endregion
        
#region Fade
        /// <summary>
        /// 透明度闪烁：把 alpha 淡到 <paramref name="fadeTo"/>，再 yoyo 回原值，循环 <paramref name="times"/> 个来回。
        /// <para/>
        /// 等价于 <c>FadeTo(fadeTo).LoopYoyo(rounds)</c>，但语义更直接。
        /// 常用于受击闪烁、UI 提示、无敌帧闪烁、低血量警告。
        /// <para/>
        /// 注意：
        /// <list type="bullet">
        /// <item><paramref name="times"/> 是 yoyo 来回次数：<c>1</c> 表示“淡出一次 + 淡回一次”，<c>2</c> 表示两个来回。</item>
        /// <item>本方法只配置，不自动播放；需要调用 <c>Play()</c> 才生效。需要自动播放请用 <c>DOBlink</c>。</item>
        /// <item><paramref name="fadeTo"/> 是 alpha 目标值（0~1），<c>0.1</c> 表示淡到 10% 透明度。</item>
        /// </list>
        /// </summary>
        /// <param name="fadeTo">闪烁时淡到的最低 alpha（0~1）。默认 0.1。</param>
        /// <param name="times">yoyo 来回次数。-1 表示无限循环。默认 1（淡出 + 淡回）。</param>
        public Ani Blink(float fadeTo = 0.1f, int times = 1) => FadeTo(fadeTo).LoopYoyo(times);     

#endregion
    }
    
    partial class Preset
    {
#region ColorYoyo

        /// <summary>自动播放的 GameObject Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this GameObject go, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, go).ColorYoyo(target, ease, from, times).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this MonoBehaviour mb, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => mb.gameObject.DOColorYoyo(target, ease, from, times, time);

        /// <summary>自动播放的 Image Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this Image img, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorYoyo(target, ease, from, times).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this SpriteRenderer sr, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorYoyo(target, ease, from, times).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this Light light, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorYoyo(target, ease, from, times).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this Camera camera, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorYoyo(target, ease, from, times).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this Shadow shadow, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorYoyo(target, ease, from, times).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this Graphic graphic, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorYoyo(target, ease, from, times).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色 Yoyo 循环。</summary>
        public static Ani DOColorYoyo(this TextMesh textMesh, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorYoyo(target, ease, from, times).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色 Yoyo 循环。
        /// <para/><c>Material</c> 没有 <c>gameObject</c>，所以不绑定生命周期，用无 <c>go</c> 的 <c>TweenSet</c>。</summary>
        public static Ani DOColorYoyo(this Material material, Color target, Ease ease = Ease.OutSine,
            Color? from = null, int times = 1, float time = 1)
            => Ani.TweenSet(time).ColorYoyo(target, ease, from, times).TargetMaterial(material).PlayTweenLike();

#endregion
#region Fade
        /// <summary>自动播放：透明度闪烁。参数语义同 <see cref="Blink"/>。</summary>
        /// <param name="go">目标 GameObject（自动找 SpriteRenderer / Image 等支持 Fade 的组件）。</param>
        /// <param name="fadeTo">闪烁时淡到的最低 alpha（0~1）。默认 0.1。</param>
        /// <param name="rounds">yoyo 来回次数。-1 表示无限循环。默认 1。</param>
        /// <param name="time">单程时长（秒）。默认 0.1。</param>
        public static Ani DOBlink(this GameObject go, float fadeTo = 0.1f, int rounds = 1, float time = 0.1f)
            => Ani.TweenSet(time, go).Blink(fadeTo, rounds).PlayTweenLike();

        /// <summary>自动播放：透明度闪烁。参数语义同 <see cref="Blink"/>。</summary>
        public static Ani DOBlink(this MonoBehaviour mb, float fadeTo = 0.1f, int rounds = 1, float time = 0.1f)
            => mb.gameObject.DOBlink(fadeTo, rounds, time);
#endregion
    }
}