using UnityEngine;

namespace EasyAniLib
{
    // 在指定角度之间对称的旋转一个物体，就是Rotate + YoyoLoop：
    partial struct Ani
    {
#region RotateYoyo

        /// <summary>
        /// 在 from 和 to 两个欧拉角之间做 Yoyo 往复旋转。
        /// </summary>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        public Ani RotateYoyo(Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1) => RotateEuler(from, to).EaseMode(ease).LoopYoyo(times);

      
#endregion
    }

    partial class Preset
    {
#region RotateYoyo


        /// <summary>
        /// 自动播放的 GameObject RotateYoyo 预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateYoyo(this GameObject go, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1)
            => Ani.TweenSet(time, go).RotateYoyo(from, to, ease, times).PlayTweenLike();

        /// <summary>
        /// 自动播放的 MonoBehaviour RotateYoyo 预设。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateYoyo(this MonoBehaviour mb, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1)
            => mb.gameObject.DORotateYoyo(from, to, ease, times, time);

        /// <summary>
        /// 自动播放的 Transform RotateYoyo 预设。
        /// </summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateYoyo(this Transform ts, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1)
            => ts.gameObject.DORotateYoyo(from, to, ease, times, time);

#endregion

#region RotatePingPong

        /// <summary>
        /// 从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
        /// 若当前不在 from，会先以匀速转到 from，再开始 from ↔ to 往返。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">端点 from。</param>
        /// <param name="to">端点 to。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一个端点到另一个端点的持续时间（秒）。默认 1。</param>
        public static Ani RotatePingPong(this GameObject go, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1) =>
            RotatePingPongImpl(go, from, to, ease, times, time);

        /// <summary>
        /// 从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="from">端点 from。</param>
        /// <param name="to">端点 to。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一个端点到另一个端点的持续时间（秒）。默认 1。</param>
        public static Ani RotatePingPong(this MonoBehaviour mb, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1) =>
            mb.gameObject.RotatePingPong(from, to, ease, times, time);

        /// <summary>
        /// 从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
        /// </summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">端点 from。</param>
        /// <param name="to">端点 to。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一个端点到另一个端点的持续时间（秒）。默认 1。</param>
        public static Ani RotatePingPong(this Transform ts, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1) =>
            ts.gameObject.RotatePingPong(from, to, ease, times, time);

        /// <summary>
        /// 自动播放：从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
        /// 注意：Do 打头表示不是 Tween Set，生命周期不是 OneShot。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">端点 from。</param>
        /// <param name="to">端点 to。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一个端点到另一个端点的持续时间（秒）。默认 1。</param>
        public static Ani DoRotatePingPong(this GameObject go, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1) =>
            go.RotatePingPong(from, to, ease, times, time).PlayTweenLike();

        /// <summary>
        /// 自动播放：从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
        /// 注意：Do 打头表示不是 Tween Set，生命周期不是 OneShot。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="from">端点 from。</param>
        /// <param name="to">端点 to。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一个端点到另一个端点的持续时间（秒）。默认 1。</param>
        public static Ani DoRotatePingPong(this MonoBehaviour mb, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1) =>
            mb.gameObject.DoRotatePingPong(from, to, ease, times, time);

        /// <summary>
        /// 自动播放：从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
        /// 注意：Do 打头表示不是 Tween Set，生命周期不是 OneShot。
        /// </summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">端点 from。</param>
        /// <param name="to">端点 to。</param>
        /// <param name="ease">缓动类型。默认 InOutSine。</param>
        /// <param name="times">往复次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一个端点到另一个端点的持续时间（秒）。默认 1。</param>
        public static Ani DoRotatePingPong(this Transform ts, Vector3 from, Vector3 to, Ease ease = Ease.InOutSine, int times = -1, float time = 1) =>
            ts.gameObject.DoRotatePingPong(from, to, ease, times, time);

#endregion
    }
}