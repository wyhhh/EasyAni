using UnityEngine;

namespace EasyAniLib
{
    // 以下API全部可使用.From(Vec3/xyz).ReverseBy().Snap(f/xyz/Vec3).Slerp().ResetOnStage()
    partial struct Ani
    {
        /// <summary>
        /// 缩放到目标值。
        /// </summary>
        /// <param name="target">目标缩放值。</param>
        public Ani ScaleTo(Vector3 target) => cantCompile ? LogCantCompile(nameof(ScaleTo)) : AddScale(target, false);

        /// <summary>
        /// 缩放到目标值。
        /// </summary>
        /// <param name="x">目标缩放 X。</param>
        /// <param name="y">目标缩放 Y。</param>
        /// <param name="z">目标缩放 Z。</param>
        public Ani ScaleTo(float x, float y, float z) => ScaleTo(new Vector3(x, y, z));

        /// <summary>
        /// 统一缩放到指定值。等价于 <c>ScaleTo(target, target, target)</c>。
        /// </summary>
        /// <param name="target">应用到所有轴的缩放值。</param>
        public Ani ScaleTo(float target) => ScaleTo(target, target, target);

        /// <summary>
        /// 缩放一个偏移量。
        /// </summary>
        /// <param name="offset">偏移量。</param>
        public Ani ScaleBy(Vector3 offset) => cantCompile ? LogCantCompile(nameof(ScaleBy)) : AddScale(offset, true);

        /// <summary>
        /// 缩放一个偏移量。
        /// </summary>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        public Ani ScaleBy(float x, float y, float z) => ScaleBy(new Vector3(x, y, z));

        /// <summary>
        /// 缩放一个偏移量。等价于 <c>ScaleBy(offset, offset, offset)</c>。
        /// </summary>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        public Ani ScaleBy(float offset) => ScaleBy(offset, offset, offset);

        /// <summary>
        /// 以速度缩放，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="speed">速度向量。</param>
        public Ani ScaleAt(Vector3 speed) => ScaleBy(speed * _Stage().duration);

        /// <summary>
        /// 以速度缩放，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        public Ani ScaleAt(float x, float y, float z) => ScaleAt(new Vector3(x, y, z));

        /// <summary>
        /// 以速度缩放。等价于 <c>ScaleAt(speed, speed, speed)</c>。
        /// </summary>
        /// <param name="speed">应用到所有轴的速度值。</param>
        public Ani ScaleAt(float speed) => ScaleAt(speed, speed, speed);

        /// <summary>
        /// 从指定缩放值过渡到目标缩放值。等价于 <c>ScaleTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始缩放值。</param>
        /// <param name="to">目标缩放值。</param>
        public Ani Scale(Vector3 from, Vector3 to) => ScaleTo(to).From(from);
    }

    partial class Tween
    {
        /// <summary>自动播放的 GameObject Tween 缩放到目标值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">目标缩放值。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOScaleTo(this GameObject go, Vector3 target, float time)
            => Ani.TweenSet(time, go).ScaleTo(target).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 缩放到目标值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">目标缩放 X。</param>
        /// <param name="y">目标缩放 Y。</param>
        /// <param name="z">目标缩放 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleTo(this GameObject go, float x, float y, float z, float time = 1)
            => Ani.TweenSet(time, go).ScaleTo(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 统一缩放到指定值。等价于 <c>DOScaleTo(target, target, target, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">应用到所有轴的缩放值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleTo(this GameObject go, float target, float time = 1)
            => go.DOScaleTo(target, target, target, time);

        /// <summary>自动播放的 GameObject Tween 缩放偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">偏移量。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOScaleBy(this GameObject go, Vector3 offset, float time)
            => Ani.TweenSet(time, go).ScaleBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 缩放偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleBy(this GameObject go, float x, float y, float z, float time = 1)
            => Ani.TweenSet(time, go).ScaleBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 缩放偏移量。等价于 <c>DOScaleBy(offset, offset, offset, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleBy(this GameObject go, float offset, float time = 1)
            => go.DOScaleBy(offset, offset, offset, time);

        /// <summary>自动播放的 GameObject Tween 速度缩放。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOScaleAt(this GameObject go, Vector3 speed, float time)
            => Ani.TweenSet(time, go).ScaleAt(speed).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度缩放。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleAt(this GameObject go, float x, float y, float z, float time = 1)
            => Ani.TweenSet(time, go).ScaleAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度缩放。等价于 <c>DOScaleAt(speed, speed, speed, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">应用到所有轴的速度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScaleAt(this GameObject go, float speed, float time = 1)
            => go.DOScaleAt(speed, speed, speed, time);

        /// <summary>自动播放的 GameObject Tween 从指定缩放值过渡到目标缩放值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始缩放值。</param>
        /// <param name="to">目标缩放值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOScale(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, go).Scale(from, to).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 缩放到目标值。</summary>
        public static Ani DOScaleTo(this MonoBehaviour mb, Vector3 target, float time)
            => mb.gameObject.DOScaleTo(target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 缩放到目标值。</summary>
        public static Ani DOScaleTo(this MonoBehaviour mb, float x, float y, float z, float time = 1)
            => mb.gameObject.DOScaleTo(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 统一缩放到指定值。等价于 <c>DOScaleTo(target, target, target, time)</c>。</summary>
        public static Ani DOScaleTo(this MonoBehaviour mb, float target, float time = 1)
            => mb.gameObject.DOScaleTo(target, target, target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 缩放偏移量。</summary>
        public static Ani DOScaleBy(this MonoBehaviour mb, Vector3 offset, float time)
            => mb.gameObject.DOScaleBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 缩放偏移量。</summary>
        public static Ani DOScaleBy(this MonoBehaviour mb, float x, float y, float z, float time = 1)
            => mb.gameObject.DOScaleBy(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 缩放偏移量。等价于 <c>DOScaleBy(offset, offset, offset, time)</c>。</summary>
        public static Ani DOScaleBy(this MonoBehaviour mb, float offset, float time = 1)
            => mb.gameObject.DOScaleBy(offset, offset, offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度缩放。</summary>
        public static Ani DOScaleAt(this MonoBehaviour mb, Vector3 speed, float time)
            => mb.gameObject.DOScaleAt(speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度缩放。</summary>
        public static Ani DOScaleAt(this MonoBehaviour mb, float x, float y, float z, float time = 1)
            => mb.gameObject.DOScaleAt(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度缩放。等价于 <c>DOScaleAt(speed, speed, speed, time)</c>。</summary>
        public static Ani DOScaleAt(this MonoBehaviour mb, float speed, float time = 1)
            => mb.gameObject.DOScaleAt(speed, speed, speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定缩放值过渡到目标缩放值。</summary>
        public static Ani DOScale(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DOScale(from, to, time);

        /// <summary>自动播放的 Transform Tween 缩放到目标值。</summary>
        public static Ani DOScaleTo(this Transform ts, Vector3 target, float time)
            => Ani.TweenSet(time, ts.gameObject).ScaleTo(target).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 缩放到目标值。</summary>
        public static Ani DOScaleTo(this Transform ts, float x, float y, float z, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).ScaleTo(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 统一缩放到指定值。等价于 <c>DOScaleTo(target, target, target, time)</c>。</summary>
        public static Ani DOScaleTo(this Transform ts, float target, float time = 1)
            => ts.DOScaleTo(target, target, target, time);

        /// <summary>自动播放的 Transform Tween 缩放偏移量。</summary>
        public static Ani DOScaleBy(this Transform ts, Vector3 offset, float time)
            => Ani.TweenSet(time, ts.gameObject).ScaleBy(offset).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 缩放偏移量。</summary>
        public static Ani DOScaleBy(this Transform ts, float x, float y, float z, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).ScaleBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 缩放偏移量。等价于 <c>DOScaleBy(offset, offset, offset, time)</c>。</summary>
        public static Ani DOScaleBy(this Transform ts, float offset, float time = 1)
            => ts.DOScaleBy(offset, offset, offset, time);

        /// <summary>自动播放的 Transform Tween 速度缩放。</summary>
        public static Ani DOScaleAt(this Transform ts, Vector3 speed, float time)
            => Ani.TweenSet(time, ts.gameObject).ScaleAt(speed).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 速度缩放。</summary>
        public static Ani DOScaleAt(this Transform ts, float x, float y, float z, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).ScaleAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 速度缩放。等价于 <c>DOScaleAt(speed, speed, speed, time)</c>。</summary>
        public static Ani DOScaleAt(this Transform ts, float speed, float time = 1)
            => ts.DOScaleAt(speed, speed, speed, time);

        /// <summary>自动播放的 Transform Tween 从指定缩放值过渡到目标缩放值。</summary>
        public static Ani DOScale(this Transform ts, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).Scale(from, to).PlayTweenLike();
    }
}