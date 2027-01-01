using UnityEngine;

namespace EasyAniLib
{
    // 所谓Presets预设，就是指当前库已经设计好效果组合，方便用户直接使用：
    partial struct Ani
    {
#region Popup

        /// <summary>
        /// 完整弹窗预设：缩放 + 淡入。需要CanvasGroup组件，可传入。
        /// </summary>
        /// <param name="scale">缩放缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        /// <param name="alpha">淡入缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。为null则自动寻找CanvasGroup组件。</param>
        public Ani Popup(Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null) => ScalePopup(scale).AlphaPopup(alpha, cg);

        /// <summary>
        /// 缩放弹入预设。推荐 Ease：OutBack/OutCubic/OutElastic。
        /// </summary>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        public Ani ScalePopup(Ease ease = Ease.OutBack) => Scale(Vector3.zero, Vector3.one).EaseMode(ease);

        /// <summary>
        /// Alpha 淡入预设。推荐 Ease：OutCubic/OutSine/OutQuad。需要CanvasGroup组件，可传入。
        /// </summary>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。为null则自动寻找CanvasGroup组件。</param>
        public Ani AlphaPopup(Ease ease = Ease.OutCubic, CanvasGroup cg = null) => Alpha(0, 1).TargetCanvasGroup(cg).EaseMode(ease);

#endregion

        // 窗口消失动画：

#region Dismiss

        /// <summary>
        /// Alpha 淡出预设。推荐 Ease：InCubic/InSine/InQuad。需要 CanvasGroup 组件，可传入。
        /// 注意这里默认打开了 <see cref="Ani.HideOnEnd"/>，因为正常情况下结束是不需要显示 Go 的。
        /// </summary>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public Ani AlphaDismiss(Ease ease = Ease.InCubic, CanvasGroup cg = null) => Alpha(1, 0).TargetCanvasGroup(cg).EaseMode(ease).HideOnEnd();

#endregion
    }

    partial class Preset
    {
#region Popup

        /// <summary>
        /// 推荐的弹出时间：
        /// </summary>
        public const float PopupTime = 0.5f;

        /// <summary>自动播放的 GameObject 完整弹窗预设：缩放 + 淡入。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="scale">缩放缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        /// <param name="alpha">淡入缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。为 null 则自动寻找 CanvasGroup 组件。</param>
        public static Ani DOPopup(this GameObject go, float time = PopupTime, Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null)
            => Ani.TweenSet(time, go).Popup(scale, alpha, cg).PlayTweenLike();

        /// <summary>自动播放的 GameObject 缩放弹入预设。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        public static Ani DOScalePopup(this GameObject go, float time = PopupTime, Ease ease = Ease.OutBack)
            => Ani.TweenSet(time, go).ScalePopup(ease).PlayTweenLike();

        /// <summary>自动播放的 GameObject Alpha 淡入预设。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。为 null 则自动寻找 CanvasGroup 组件。</param>
        public static Ani DOAlphaPopup(this GameObject go, float time = PopupTime, Ease ease = Ease.OutCubic, CanvasGroup cg = null)
            => Ani.TweenSet(time, go).AlphaPopup(ease, cg).PlayTweenLike();

// ===== MonoBehaviour =====

        /// <summary>自动播放的 MonoBehaviour 完整弹窗预设：缩放 + 淡入。</summary>
        public static Ani DOPopup(this MonoBehaviour mb, float time = PopupTime, Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null)
            => mb.gameObject.DOPopup(time, scale, alpha, cg);

        /// <summary>自动播放的 MonoBehaviour 缩放弹入预设。</summary>
        public static Ani DOScalePopup(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.OutBack)
            => mb.gameObject.DOScalePopup(time, ease);

        /// <summary>自动播放的 MonoBehaviour Alpha 淡入预设。</summary>
        public static Ani DOAlphaPopup(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.OutCubic, CanvasGroup cg = null)
            => mb.gameObject.DOAlphaPopup(time, ease, cg);

// ===== Transform =====

        /// <summary>自动播放的 Transform 缩放弹入预设。</summary>
        public static Ani DOScalePopup(this Transform ts, float time = PopupTime, Ease ease = Ease.OutBack)
            => Ani.TweenSet(time, ts.gameObject).ScalePopup(ease).PlayTweenLike();

// ===== CanvasGroup =====

        /// <summary>自动播放的 CanvasGroup Alpha 淡入预设。</summary>
        /// <param name="cg">目标 CanvasGroup。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        public static Ani DOAlphaPopup(this CanvasGroup cg, float time = PopupTime, Ease ease = Ease.OutCubic)
            => Ani.TweenSet(time).AlphaPopup(ease, cg).PlayTweenLike();

        /// <summary>
        /// 缓存版完整弹窗预设：缩放 + 淡入。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="scale">缩放缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        /// <param name="alpha">淡入缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani CachePopup(this GameObject go, float time = PopupTime, Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null) => Ani.Cache(time, go).Popup(scale, alpha, cg);

        /// <summary>
        /// 缓存版缩放弹入预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        public static Ani CacheScalePopup(this GameObject go, float time = PopupTime, Ease ease = Ease.OutBack) => Ani.Cache(time, go).ScalePopup(ease);

        /// <summary>
        /// 缓存版 Alpha 淡入预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani CacheAlphaPopup(this GameObject go, float time = PopupTime, Ease ease = Ease.OutCubic, CanvasGroup cg = null) => Ani.Cache(time, go).AlphaPopup(ease, cg);

        /// <summary>
        /// 自动播放并缓存的 GameObject 完整弹窗预设：缩放 + 淡入。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="scale">缩放缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        /// <param name="alpha">淡入缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DoCachePopup(this GameObject go, float time = PopupTime, Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null) => go.CachePopup(time, scale, alpha, cg).Do();

        /// <summary>
        /// 自动播放并缓存的 GameObject 缩放弹入预设。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        public static Ani DoCacheScalePopup(this GameObject go, float time = PopupTime, Ease ease = Ease.OutBack) => go.CacheScalePopup(time, ease).Do();

        /// <summary>
        /// 自动播放并缓存的 GameObject Alpha 淡入预设。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DoCacheAlphaPopup(this GameObject go, float time = PopupTime, Ease ease = Ease.OutCubic, CanvasGroup cg = null) => go.CacheAlphaPopup(time, ease, cg).Do();

        /// <summary>
        /// MonoBehaviour 的缓存版完整弹窗预设：缩放 + 淡入。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="scale">缩放缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        /// <param name="alpha">淡入缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani CachePopup(this MonoBehaviour mb, float time = PopupTime, Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null) => mb.gameObject.CachePopup(time, scale, alpha, cg);

        /// <summary>
        /// MonoBehaviour 的缓存版缩放弹入预设。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        public static Ani CacheScalePopup(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.OutBack) => mb.gameObject.CacheScalePopup(time, ease);

        /// <summary>
        /// MonoBehaviour 的缓存版 Alpha 淡入预设。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani CacheAlphaPopup(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.OutCubic, CanvasGroup cg = null) => mb.gameObject.CacheAlphaPopup(time, ease, cg);

        /// <summary>
        /// 自动播放并缓存的 MonoBehaviour 完整弹窗预设：缩放 + 淡入。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="scale">缩放缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        /// <param name="alpha">淡入缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DoCachePopup(this MonoBehaviour mb, float time = PopupTime, Ease scale = Ease.OutBack, Ease alpha = Ease.OutCubic, CanvasGroup cg = null) => mb.gameObject.DoCachePopup(time, scale, alpha, cg);

        /// <summary>
        /// 自动播放并缓存的 MonoBehaviour 缩放弹入预设。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutBack"/>。</param>
        public static Ani DoCacheScalePopup(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.OutBack) => mb.gameObject.DoCacheScalePopup(time, ease);

        /// <summary>
        /// 自动播放并缓存的 MonoBehaviour Alpha 淡入预设。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DoCacheAlphaPopup(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.OutCubic, CanvasGroup cg = null) => mb.gameObject.DoCacheAlphaPopup(time, ease, cg);

#endregion

#region Dismiss

        /// <summary>
        /// 自动播放的 GameObject Alpha 淡出预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DOAlphaDismiss(this GameObject go, float time = PopupTime, Ease ease = Ease.InCubic, CanvasGroup cg = null)
            => Ani.TweenSet(time, go).AlphaDismiss(ease, cg).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Alpha 淡出预设。</summary>
        public static Ani DOAlphaDismiss(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.InCubic, CanvasGroup cg = null)
            => mb.gameObject.DOAlphaDismiss(time, ease, cg);

        /// <summary>自动播放的 CanvasGroup Alpha 淡出预设。</summary>
        /// <param name="cg">目标 CanvasGroup。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        public static Ani DOAlphaDismiss(this CanvasGroup cg, float time = PopupTime, Ease ease = Ease.InCubic)
            => Ani.TweenSet(time).AlphaDismiss(ease, cg).PlayTweenLike();

        /// <summary>
        /// 缓存版 Alpha 淡出预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani CacheAlphaDismiss(this GameObject go, float time = PopupTime, Ease ease = Ease.InCubic, CanvasGroup cg = null) => Ani.Cache(time, go).AlphaDismiss(ease, cg);

        /// <summary>
        /// MonoBehaviour 的缓存版 Alpha 淡出预设。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani CacheAlphaDismiss(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.InCubic, CanvasGroup cg = null) => mb.gameObject.CacheAlphaDismiss(time, ease, cg);

        /// <summary>
        /// 自动播放并缓存的 GameObject Alpha 淡出预设。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DoCacheAlphaDismiss(this GameObject go, float time = PopupTime, Ease ease = Ease.InCubic, CanvasGroup cg = null) => go.CacheAlphaDismiss(time, ease, cg).Do();

        /// <summary>
        /// 自动播放并缓存的 MonoBehaviour Alpha 淡出预设。
        /// *注意 DoCache 打头的函数返回的 Ani 不能再次编译，所以不是传统的那种 DO 函数。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="time">持续时间（秒）。默认 <see cref="PopupTime"/>。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.InCubic"/>。</param>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public static Ani DoCacheAlphaDismiss(this MonoBehaviour mb, float time = PopupTime, Ease ease = Ease.InCubic, CanvasGroup cg = null) => mb.gameObject.DoCacheAlphaDismiss(time, ease, cg);

#endregion
    }
}