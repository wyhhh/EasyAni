using UnityEngine;
using UnityEngine.UI;

namespace EasyAniLib
{
    // 以下API全部可使用Target(ColorTarget).From(Color)/FromRGBA().ReverseBy().Snap(f/Color)/SnapRGBA().ResetOnStage()
    // Color以及Fade默认的组件都是自动查找的，如果找不到或不对，可以再次使用Target手动指定：
    partial struct Ani
    {
#region Color

        /// <summary>
        /// 颜色过渡到目标值。
        /// </summary>
        /// <param name="target">目标颜色。</param>
        public Ani ColorTo(Color target) => cantCompile ? LogCantCompile(nameof(ColorTo)) : ColorAndSet(target, false, false);

        /// <summary>
        /// 颜色过渡到目标值。
        /// </summary>
        /// <param name="r">目标颜色 R。</param>
        /// <param name="g">目标颜色 G。</param>
        /// <param name="b">目标颜色 B。</param>
        /// <param name="a">目标颜色 A。默认 1。</param>
        public Ani ColorTo(float r, float g, float b, float a = 1) => ColorTo(new Color(r, g, b, a));

        /// <summary>
        /// 颜色过渡到目标灰度值。等价于 <c>ColorTo(gray, gray, gray, 1)</c>。
        /// </summary>
        /// <param name="gray">灰度值。</param>
        public Ani ColorToGray(float gray) => ColorTo(gray, gray, gray);

        /// <summary>
        /// 颜色过渡一个偏移量。
        /// </summary>
        /// <param name="offset">颜色偏移量。</param>
        public Ani ColorBy(Color offset) => cantCompile ? LogCantCompile(nameof(ColorBy)) : ColorAndSet(offset, true, false);

        /// <summary>
        /// 颜色过渡一个偏移量。
        /// </summary>
        /// <param name="r">偏移量 R。</param>
        /// <param name="g">偏移量 G。</param>
        /// <param name="b">偏移量 B。</param>
        /// <param name="a">偏移量 A。</param>
        public Ani ColorBy(float r = 0, float g = 0, float b = 0, float a = 0) => ColorBy(new Color(r, g, b, a));

        /// <summary>
        /// 颜色过渡一个灰度偏移量。等价于 <c>ColorBy(gray, gray, gray, 0)</c>。
        /// </summary>
        /// <param name="gray">灰度偏移值。</param>
        public Ani ColorByGray(float gray) => ColorBy(gray, gray, gray, 0);

        /// <summary>
        /// 以速度过渡颜色，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="speed">颜色速度。</param>
        public Ani ColorAt(Color speed) => ColorBy(speed * _Stage().duration);

        /// <summary>
        /// 以速度过渡颜色，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="r">速度 R。</param>
        /// <param name="g">速度 G。</param>
        /// <param name="b">速度 B。</param>
        /// <param name="a">速度 A。</param>
        public Ani ColorAt(float r = 0, float g = 0, float b = 0, float a = 0) => ColorAt(new Color(r, g, b, a));

        /// <summary>
        /// 以速度过渡灰度。等价于 <c>ColorAt(gray, gray, gray, 0)</c>。
        /// </summary>
        /// <param name="gray">灰度速度。</param>
        public Ani ColorAtGray(float gray) => ColorAt(gray, gray, gray, 0);

        /// <summary>
        /// Color 从指定值过渡到目标值。等价于 <c>ColorTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始颜色。</param>
        /// <param name="to">目标颜色。</param>
        public Ani Color(Color from, Color to) => ColorTo(to).From(from);

#endregion

        // fade本质就是color不变rgb：

#region Fade

        /// <summary>
        /// 调整 Color 的 Alpha 值，达到淡入淡出的效果。
        /// 当使用 Fade 时参数 Color 的 RGB 随便传什么都可以，在启动时内部会相应处理。
        /// 淡入淡出到目标 Alpha。
        /// </summary>
        /// <param name="target">目标 Alpha 值。</param>
        public Ani FadeTo(float target) => cantCompile ? LogCantCompile(nameof(FadeTo)) : ColorAndSet(new(0, 0, 0, target), false, true);

        /// <summary>
        /// 淡入淡出一个 Alpha 偏移量。
        /// </summary>
        /// <param name="offset">Alpha 偏移量。</param>
        public Ani FadeBy(float offset) => cantCompile ? LogCantCompile(nameof(FadeBy)) : ColorAndSet(new(0, 0, 0, offset), true, true);

        /// <summary>
        /// 以速度淡入淡出，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="speed">Alpha 速度。</param>
        public Ani FadeAt(float speed) => FadeBy(speed * _Stage().duration);

        /// <summary>
        /// Fade 从指定 Alpha 过渡到目标 Alpha。等价于 <c>FadeTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始 Alpha。</param>
        /// <param name="to">目标 Alpha。</param>
        public Ani Fade(float from, float to) => FadeTo(to).From(from);

#endregion

#region Alpha

        // Alpha系列可使用Target(AlphaTarget).From(float).ReverseBy().Snap(float).ResetOnStage()

        /// <summary>
        /// CanvasGroup 的 Alpha 过渡到目标值。
        /// </summary>
        /// <param name="target">目标 Alpha。</param>
        public Ani AlphaTo(float target) => cantCompile ? LogCantCompile(nameof(AlphaTo)) : AlphaAndSet(target, false);

        /// <summary>
        /// CanvasGroup 的 Alpha 过渡一个偏移量。
        /// </summary>
        /// <param name="offset">Alpha 偏移量。</param>
        public Ani AlphaBy(float offset) => cantCompile ? LogCantCompile(nameof(AlphaTo)) : AlphaAndSet(offset, true);

        /// <summary>
        /// CanvasGroup 的 Alpha 以速度过渡。
        /// </summary>
        /// <param name="speed">Alpha 速度。</param>
        public Ani AlphaAt(float speed) => AlphaBy(speed * _Stage().duration);

        /// <summary>
        /// CanvasGroup 的 Alpha 从指定值过渡到目标值。等价于 <c>AlphaTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始 Alpha。</param>
        /// <param name="to">目标 Alpha。</param>
        public Ani Alpha(float from, float to) => AlphaTo(to).From(from);

#endregion
    }

    partial class Tween
    {
#region Color

        /// <summary>自动播放的 GameObject Tween 颜色过渡到目标值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">目标颜色。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorTo(this GameObject go, Color target, float time = 1)
            => Ani.TweenSet(time, go).ColorTo(target).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 颜色过渡到目标值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="r">目标颜色 R。</param>
        /// <param name="g">目标颜色 G。</param>
        /// <param name="b">目标颜色 B。</param>
        /// <param name="a">目标颜色 A。默认 1。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorTo(this GameObject go, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, go).ColorTo(r, g, b, a).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 颜色过渡到目标灰度值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="gray">灰度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorToGray(this GameObject go, float gray, float time = 1)
            => Ani.TweenSet(time, go).ColorTo(gray, gray, gray, 1).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 颜色过渡偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">颜色偏移量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorBy(this GameObject go, Color offset, float time = 1)
            => Ani.TweenSet(time, go).ColorBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 颜色过渡偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="r">偏移量 R。</param>
        /// <param name="g">偏移量 G。</param>
        /// <param name="b">偏移量 B。</param>
        /// <param name="a">偏移量 A。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorBy(this GameObject go, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, go).ColorBy(r, g, b, a).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 颜色过渡灰度偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="gray">灰度偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorByGray(this GameObject go, float gray, float time = 1)
            => Ani.TweenSet(time, go).ColorBy(gray, gray, gray, 0).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度过渡颜色。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">颜色速度。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorAt(this GameObject go, Color speed, float time = 1)
            => Ani.TweenSet(time, go).ColorAt(speed).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度过渡颜色。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="r">速度 R。</param>
        /// <param name="g">速度 G。</param>
        /// <param name="b">速度 B。</param>
        /// <param name="a">速度 A。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorAt(this GameObject go, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, go).ColorAt(r, g, b, a).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度过渡灰度。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="gray">灰度速度。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColorAtGray(this GameObject go, float gray, float time = 1)
            => Ani.TweenSet(time, go).ColorAt(gray, gray, gray, 0).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 进行 Color 从指定值过渡到目标值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始颜色。</param>
        /// <param name="to">目标颜色。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOColor(this GameObject go, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, go).Color(from, to).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this MonoBehaviour mb, Color target, float time = 1)
            => mb.gameObject.DOColorTo(target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this MonoBehaviour mb, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => mb.gameObject.DOColorTo(r, g, b, a, time);

        /// <summary>自动播放的 MonoBehaviour Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this MonoBehaviour mb, float gray, float time = 1)
            => mb.gameObject.DOColorToGray(gray, time);

        /// <summary>自动播放的 MonoBehaviour Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this MonoBehaviour mb, Color offset, float time = 1)
            => mb.gameObject.DOColorBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this MonoBehaviour mb, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => mb.gameObject.DOColorBy(r, g, b, a, time);

        /// <summary>自动播放的 MonoBehaviour Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this MonoBehaviour mb, float gray, float time = 1)
            => mb.gameObject.DOColorByGray(gray, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this MonoBehaviour mb, Color speed, float time = 1)
            => mb.gameObject.DOColorAt(speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this MonoBehaviour mb, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => mb.gameObject.DOColorAt(r, g, b, a, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this MonoBehaviour mb, float gray, float time = 1)
            => mb.gameObject.DOColorAtGray(gray, time);

        /// <summary>自动播放的 MonoBehaviour Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this MonoBehaviour mb, Color from, Color to, float time = 1)
            => mb.gameObject.DOColor(from, to, time);

        /// <summary>自动播放的 Image Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Image img, Color target, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorTo(target).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Image img, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorTo(r, g, b, a).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this Image img, float gray, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorTo(gray, gray, gray, 1).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Image img, Color offset, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorBy(offset).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Image img, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorBy(r, g, b, a).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this Image img, float gray, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorBy(gray, gray, gray, 0).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Image img, Color speed, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorAt(speed).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Image img, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorAt(r, g, b, a).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this Image img, float gray, float time = 1)
            => Ani.TweenSet(time, img.gameObject).ColorAt(gray, gray, gray, 0).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this Image img, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, img.gameObject).Color(from, to).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this SpriteRenderer sr, Color target, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorTo(target).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this SpriteRenderer sr, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorTo(r, g, b, a).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this SpriteRenderer sr, float gray, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorTo(gray, gray, gray, 1).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this SpriteRenderer sr, Color offset, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorBy(offset).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this SpriteRenderer sr, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorBy(r, g, b, a).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this SpriteRenderer sr, float gray, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorBy(gray, gray, gray, 0).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this SpriteRenderer sr, Color speed, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorAt(speed).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this SpriteRenderer sr, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorAt(r, g, b, a).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this SpriteRenderer sr, float gray, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).ColorAt(gray, gray, gray, 0).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this SpriteRenderer sr, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).Color(from, to).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Light light, Color target, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorTo(target).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Light light, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorTo(r, g, b, a).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this Light light, float gray, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorTo(gray, gray, gray, 1).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Light light, Color offset, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorBy(offset).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Light light, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorBy(r, g, b, a).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this Light light, float gray, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorBy(gray, gray, gray, 0).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Light light, Color speed, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorAt(speed).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Light light, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorAt(r, g, b, a).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this Light light, float gray, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ColorAt(gray, gray, gray, 0).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this Light light, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, light.gameObject).Color(from, to).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Camera camera, Color target, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorTo(target).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Camera camera, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorTo(r, g, b, a).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this Camera camera, float gray, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorTo(gray, gray, gray, 1).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Camera camera, Color offset, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorBy(offset).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Camera camera, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorBy(r, g, b, a).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this Camera camera, float gray, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorBy(gray, gray, gray, 0).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Camera camera, Color speed, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorAt(speed).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Camera camera, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorAt(r, g, b, a).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this Camera camera, float gray, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).ColorAt(gray, gray, gray, 0).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this Camera camera, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).Color(from, to).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Shadow shadow, Color target, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorTo(target).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Shadow shadow, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorTo(r, g, b, a).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this Shadow shadow, float gray, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorTo(gray, gray, gray, 1).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Shadow shadow, Color offset, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorBy(offset).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Shadow shadow, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorBy(r, g, b, a).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this Shadow shadow, float gray, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorBy(gray, gray, gray, 0).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Shadow shadow, Color speed, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorAt(speed).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Shadow shadow, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorAt(r, g, b, a).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this Shadow shadow, float gray, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).ColorAt(gray, gray, gray, 0).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this Shadow shadow, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).Color(from, to).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Graphic graphic, Color target, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorTo(target).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Graphic graphic, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorTo(r, g, b, a).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this Graphic graphic, float gray, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorTo(gray, gray, gray, 1).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Graphic graphic, Color offset, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorBy(offset).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Graphic graphic, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorBy(r, g, b, a).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this Graphic graphic, float gray, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorBy(gray, gray, gray, 0).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Graphic graphic, Color speed, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorAt(speed).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Graphic graphic, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorAt(r, g, b, a).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this Graphic graphic, float gray, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).ColorAt(gray, gray, gray, 0).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this Graphic graphic, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).Color(from, to).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this TextMesh textMesh, Color target, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorTo(target).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this TextMesh textMesh, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorTo(r, g, b, a).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this TextMesh textMesh, float gray, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorTo(gray, gray, gray, 1).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this TextMesh textMesh, Color offset, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorBy(offset).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this TextMesh textMesh, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorBy(r, g, b, a).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this TextMesh textMesh, float gray, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorBy(gray, gray, gray, 0).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this TextMesh textMesh, Color speed, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorAt(speed).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this TextMesh textMesh, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorAt(r, g, b, a).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this TextMesh textMesh, float gray, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).ColorAt(gray, gray, gray, 0).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this TextMesh textMesh, Color from, Color to, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).Color(from, to).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色过渡到目标值。
        /// <para/><c>Material</c> 没有 <c>gameObject</c>，不绑定生命周期。</summary>
        public static Ani DOColorTo(this Material material, Color target, float time = 1)
            => Ani.TweenSet(time).ColorTo(target).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色过渡到目标值。</summary>
        public static Ani DOColorTo(this Material material, float r = 0, float g = 0, float b = 0, float a = 1, float time = 1)
            => Ani.TweenSet(time).ColorTo(r, g, b, a).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色过渡到目标灰度值。</summary>
        public static Ani DOColorToGray(this Material material, float gray, float time = 1)
            => Ani.TweenSet(time).ColorTo(gray, gray, gray, 1).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Material material, Color offset, float time = 1)
            => Ani.TweenSet(time).ColorBy(offset).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色过渡偏移量。</summary>
        public static Ani DOColorBy(this Material material, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time).ColorBy(r, g, b, a).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 颜色过渡灰度偏移量。</summary>
        public static Ani DOColorByGray(this Material material, float gray, float time = 1)
            => Ani.TweenSet(time).ColorBy(gray, gray, gray, 0).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Material material, Color speed, float time = 1)
            => Ani.TweenSet(time).ColorAt(speed).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 速度过渡颜色。</summary>
        public static Ani DOColorAt(this Material material, float r = 0, float g = 0, float b = 0, float a = 0, float time = 1)
            => Ani.TweenSet(time).ColorAt(r, g, b, a).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 速度过渡灰度。</summary>
        public static Ani DOColorAtGray(this Material material, float gray, float time = 1)
            => Ani.TweenSet(time).ColorAt(gray, gray, gray, 0).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 进行 Color 从指定值过渡到目标值。</summary>
        public static Ani DOColor(this Material material, Color from, Color to, float time = 1)
            => Ani.TweenSet(time).Color(from, to).TargetMaterial(material).PlayTweenLike();

#endregion

#region Fade

        /// <summary>自动播放的 Image Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this Image img, float target, float time = 1)
            => Ani.TweenSet(time, img.gameObject).FadeTo(target).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this Image img, float offset, float time = 1)
            => Ani.TweenSet(time, img.gameObject).FadeBy(offset).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this Image img, float speed, float time = 1)
            => Ani.TweenSet(time, img.gameObject).FadeAt(speed).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 Image Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this Image img, float from, float to, float time = 1)
            => Ani.TweenSet(time, img.gameObject).Fade(from, to).TargetImage(img).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this SpriteRenderer sr, float target, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).FadeTo(target).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this SpriteRenderer sr, float offset, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).FadeBy(offset).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this SpriteRenderer sr, float speed, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).FadeAt(speed).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 SpriteRenderer Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this SpriteRenderer sr, float from, float to, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).Fade(from, to).TargetSprite(sr).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this Light light, float target, float time = 1)
            => Ani.TweenSet(time, light.gameObject).FadeTo(target).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this Light light, float offset, float time = 1)
            => Ani.TweenSet(time, light.gameObject).FadeBy(offset).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this Light light, float speed, float time = 1)
            => Ani.TweenSet(time, light.gameObject).FadeAt(speed).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Light Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this Light light, float from, float to, float time = 1)
            => Ani.TweenSet(time, light.gameObject).Fade(from, to).TargetLight(light).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this Camera camera, float target, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).FadeTo(target).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this Camera camera, float offset, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).FadeBy(offset).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this Camera camera, float speed, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).FadeAt(speed).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Camera Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this Camera camera, float from, float to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).Fade(from, to).TargetCamera(camera).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this Shadow shadow, float target, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).FadeTo(target).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this Shadow shadow, float offset, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).FadeBy(offset).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this Shadow shadow, float speed, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).FadeAt(speed).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Shadow Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this Shadow shadow, float from, float to, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).Fade(from, to).TargetShadow(shadow).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this Graphic graphic, float target, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).FadeTo(target).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this Graphic graphic, float offset, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).FadeBy(offset).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this Graphic graphic, float speed, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).FadeAt(speed).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 Graphic Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this Graphic graphic, float from, float to, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).Fade(from, to).TargetGraphic(graphic).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this TextMesh textMesh, float target, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).FadeTo(target).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this TextMesh textMesh, float offset, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).FadeBy(offset).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this TextMesh textMesh, float speed, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).FadeAt(speed).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 TextMesh Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this TextMesh textMesh, float from, float to, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).Fade(from, to).TargetTextMesh(textMesh).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 淡入淡出到目标 Alpha。
        /// <para/><c>Material</c> 没有 <c>gameObject</c>，不绑定生命周期。</summary>
        public static Ani DOFadeTo(this Material material, float target, float time = 1)
            => Ani.TweenSet(time).FadeTo(target).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 淡入淡出一个 Alpha 偏移量。</summary>
        public static Ani DOFadeBy(this Material material, float offset, float time = 1)
            => Ani.TweenSet(time).FadeBy(offset).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this Material material, float speed, float time = 1)
            => Ani.TweenSet(time).FadeAt(speed).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 Material Tween 进行 Fade 从指定 Alpha 过渡到目标 Alpha。</summary>
        public static Ani DOFade(this Material material, float from, float to, float time = 1)
            => Ani.TweenSet(time).Fade(from, to).TargetMaterial(material).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this GameObject go, float target, float time = 1)
            => Ani.TweenSet(time, go).FadeTo(target).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 淡入淡出偏移量。</summary>
        public static Ani DOFadeBy(this GameObject go, float offset, float time = 1)
            => Ani.TweenSet(time, go).FadeBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this GameObject go, float speed, float time = 1)
            => Ani.TweenSet(time, go).FadeAt(speed).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 进行 Fade。</summary>
        public static Ani DOFade(this GameObject go, float from, float to, float time = 1)
            => Ani.TweenSet(time, go).Fade(from, to).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 淡入淡出到目标 Alpha。</summary>
        public static Ani DOFadeTo(this MonoBehaviour mb, float target, float time = 1)
            => mb.gameObject.DOFadeTo(target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 淡入淡出偏移量。</summary>
        public static Ani DOFadeBy(this MonoBehaviour mb, float offset, float time = 1)
            => mb.gameObject.DOFadeBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 以速度淡入淡出。</summary>
        public static Ani DOFadeAt(this MonoBehaviour mb, float speed, float time = 1)
            => mb.gameObject.DOFadeAt(speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 进行 Fade。</summary>
        public static Ani DOFade(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOFade(from, to, time);

#endregion

#region Alpha

        /// <summary>自动播放的 CanvasGroup Tween 进行 Alpha 过渡到目标值。</summary>
        public static Ani DOAlphaTo(this CanvasGroup cg, float target, float time = 1)
            => Ani.TweenSet(time, cg.gameObject).AlphaTo(target).TargetCanvasGroup(cg).PlayTweenLike();

        /// <summary>自动播放的 CanvasGroup Tween 进行 Alpha 过渡一个偏移量。</summary>
        public static Ani DOAlphaBy(this CanvasGroup cg, float offset, float time = 1)
            => Ani.TweenSet(time, cg.gameObject).AlphaBy(offset).TargetCanvasGroup(cg).PlayTweenLike();

        /// <summary>自动播放的 CanvasGroup Tween 进行 Alpha 以速度过渡。</summary>
        public static Ani DOAlphaAt(this CanvasGroup cg, float speed, float time = 1)
            => Ani.TweenSet(time, cg.gameObject).AlphaAt(speed).TargetCanvasGroup(cg).PlayTweenLike();

        /// <summary>自动播放的 CanvasGroup Tween 进行 Alpha 从指定值过渡到目标值。</summary>
        public static Ani DOAlpha(this CanvasGroup cg, float from, float to, float time = 1)
            => Ani.TweenSet(time, cg.gameObject).Alpha(from, to).TargetCanvasGroup(cg).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 进行 CanvasGroup 的 Alpha 过渡到目标值。</summary>
        public static Ani DOAlphaTo(this GameObject go, float target, float time = 1)
            => Ani.TweenSet(time, go).AlphaTo(target).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 进行 CanvasGroup 的 Alpha 过渡一个偏移量。</summary>
        public static Ani DOAlphaBy(this GameObject go, float offset, float time = 1)
            => Ani.TweenSet(time, go).AlphaBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 进行 CanvasGroup 的 Alpha 以速度过渡。</summary>
        public static Ani DOAlphaAt(this GameObject go, float speed, float time = 1)
            => Ani.TweenSet(time, go).AlphaAt(speed).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 进行 CanvasGroup 的 Alpha 从指定值过渡到目标值。</summary>
        public static Ani DOAlpha(this GameObject go, float from, float to, float time = 1)
            => Ani.TweenSet(time, go).Alpha(from, to).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 进行 CanvasGroup 的 Alpha 过渡到目标值。</summary>
        public static Ani DOAlphaTo(this MonoBehaviour mb, float target, float time = 1)
            => mb.gameObject.DOAlphaTo(target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 进行 CanvasGroup 的 Alpha 过渡一个偏移量。</summary>
        public static Ani DOAlphaBy(this MonoBehaviour mb, float offset, float time = 1)
            => mb.gameObject.DOAlphaBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 进行 CanvasGroup 的 Alpha 以速度过渡。</summary>
        public static Ani DOAlphaAt(this MonoBehaviour mb, float speed, float time = 1)
            => mb.gameObject.DOAlphaAt(speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 进行 CanvasGroup 的 Alpha 从指定值过渡到目标值。</summary>
        public static Ani DOAlpha(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOAlpha(from, to, time);

#endregion
    }
}