using UnityEngine;

namespace EasyAniLib
{
    // 以下API全部可使用 Local()(或 Space).From(Vec3/xyz).ReverseBy().Snap(f/xyz/Vec3).Slerp().ResetOnStage()
    partial struct Ani
    {
        /// <summary>
        /// 移动到目标位置。
        /// </summary>
        /// <param name="target">目标位置。</param>
        public Ani MoveTo(Vector3 target) => cantCompile ? LogCantCompile(nameof(MoveTo)) : MoveAndSet(target, false);

        /// <summary>
        /// 移动一个偏移量。
        /// </summary>
        /// <param name="offset">偏移量。</param>
        public Ani MoveBy(Vector3 offset) => cantCompile ? LogCantCompile(nameof(MoveBy)) : MoveAndSet(offset, true);

        /// <summary>
        /// 移动一个偏移量。
        /// </summary>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        public Ani MoveBy(float x = 0, float y = 0, float z = 0) => MoveBy(new Vector3(x, y, z));

        /// <summary>
        /// 移动一个偏移量。等价于 <c>MoveBy(offset, offset, offset)</c>。
        /// </summary>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        public Ani MoveBy(float offset) => MoveBy(offset, offset, offset);

        /// <summary>
        /// 以速度移动，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="velocity">速度向量。</param>
        public Ani MoveAt(Vector3 velocity) => MoveBy(velocity * _Stage().duration);

        /// <summary>
        /// 以速度移动，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        public Ani MoveAt(float x = 0, float y = 0, float z = 0) => MoveAt(new Vector3(x, y, z));

        /// <summary>
        /// 以速度移动。等价于 <c>MoveAt(speed, speed, speed)</c>。
        /// </summary>
        /// <param name="speed">应用到所有轴的速度值。</param>
        public Ani MoveAt(float speed) => MoveAt(speed, speed, speed);

        /// <summary>
        /// 从指定位置移动到目标位置。等价于 <c>MoveTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        public Ani Move(Vector3 from, Vector3 to) => MoveTo(to).From(from);
        
        
        /// <summary>
        /// 同时移动到 <paramref name="pos"/> 并旋转到 <paramref name="rot"/>。
        /// <para/>
        /// 等价于 <c>MoveTo(pos).EaseMode(ease).RotateTo(rot).EaseMode(ease)</c>，
        /// 两个 Tween 用同一个 <paramref name="ease"/>。
        /// <para/>
        /// 如果需要“移动和旋转用不同 ease”（或不同 From / Space / Loop），
        /// 不要用这个，拆开写：<c>MoveTo(pos).EaseMode(easeA).RotateTo(rot).EaseMode(easeB)</c>。
        /// </summary>
        /// <param name="pos">目标位置。</param>
        /// <param name="rot">目标旋转。</param>
        /// <param name="ease">移动和旋转共用的缓动类型。默认 <see cref="Ease.Linear"/>。</param>
        public Ani MoveAndRotateTo(Vector3 pos, Quaternion rot, Ease ease = Ease.Linear)
            => MoveTo(pos).EaseMode(ease).RotateTo(rot).EaseMode(ease);
    }

    public static partial class Tween
    {
        // ===== DOMoveTo =====

        /// <summary>自动播放的 GameObject Tween 移动到目标位置。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveTo(this GameObject go, Vector3 target, float time = 1)
            => Ani.TweenSet(time, go).MoveTo(target).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 移动到目标位置。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveTo(this MonoBehaviour mb, Vector3 target, float time = 1)
            => mb.gameObject.DOMoveTo(target, time);

        /// <summary>自动播放的 Transform Tween 移动到目标位置。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveTo(this Transform ts, Vector3 target, float time = 1)
            => ts.gameObject.DOMoveTo(target, time);

        // ===== DOMoveBy =====

        /// <summary>自动播放的 GameObject Tween 偏移移动。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">偏移量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this GameObject go, Vector3 offset, float time = 1)
            => Ani.TweenSet(time, go).MoveBy(offset).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 偏移移动。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="offset">偏移量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this MonoBehaviour mb, Vector3 offset, float time = 1)
            => mb.gameObject.DOMoveBy(offset, time);

        /// <summary>自动播放的 Transform Tween 偏移移动。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="offset">偏移量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this Transform ts, Vector3 offset, float time = 1)
            => ts.gameObject.DOMoveBy(offset, time);

        /// <summary>自动播放的 GameObject Tween 偏移移动。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).MoveBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 偏移移动。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DOMoveBy(x, y, z, time);

        /// <summary>自动播放的 Transform Tween 偏移移动。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => ts.gameObject.DOMoveBy(x, y, z, time);

        /// <summary>自动播放的 GameObject Tween 偏移移动。等价于 <c>DOMoveBy(offset, offset, offset, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this GameObject go, float offset, float time = 1)
            => go.DOMoveBy(offset, offset, offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 偏移移动。等价于 <c>DOMoveBy(offset, offset, offset, time)</c>。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this MonoBehaviour mb, float offset, float time = 1)
            => mb.gameObject.DOMoveBy(offset, offset, offset, time);

        /// <summary>自动播放的 Transform Tween 偏移移动。等价于 <c>DOMoveBy(offset, offset, offset, time)</c>。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveBy(this Transform ts, float offset, float time = 1)
            => ts.gameObject.DOMoveBy(offset, offset, offset, time);

        // ===== DOMoveAt =====

        /// <summary>自动播放的 GameObject Tween 速度移动。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this GameObject go, Vector3 speed, float time = 1)
            => Ani.TweenSet(time, go).MoveAt(speed).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 速度移动。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this MonoBehaviour mb, Vector3 speed, float time = 1)
            => mb.gameObject.DOMoveAt(speed, time);

        /// <summary>自动播放的 Transform Tween 速度移动。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this Transform ts, Vector3 speed, float time = 1)
            => ts.gameObject.DOMoveAt(speed, time);

        /// <summary>自动播放的 GameObject Tween 速度移动。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).MoveAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 速度移动。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DOMoveAt(x, y, z, time);

        /// <summary>自动播放的 Transform Tween 速度移动。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => ts.gameObject.DOMoveAt(x, y, z, time);

        /// <summary>自动播放的 GameObject Tween 速度移动。等价于 <c>DOMoveAt(speed, speed, speed, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">应用到所有轴的速度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this GameObject go, float speed, float time = 1)
            => go.DOMoveAt(speed, speed, speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度移动。等价于 <c>DOMoveAt(speed, speed, speed, time)</c>。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="speed">应用到所有轴的速度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this MonoBehaviour mb, float speed, float time = 1)
            => mb.gameObject.DOMoveAt(speed, speed, speed, time);

        /// <summary>自动播放的 Transform Tween 速度移动。等价于 <c>DOMoveAt(speed, speed, speed, time)</c>。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="speed">应用到所有轴的速度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAt(this Transform ts, float speed, float time = 1)
            => ts.gameObject.DOMoveAt(speed, speed, speed, time);

        // ===== DOMove =====

        /// <summary>自动播放的 GameObject Tween 从指定位置移动到目标位置。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMove(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, go).Move(from, to).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour Tween 从指定位置移动到目标位置。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMove(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DOMove(from, to, time);

        /// <summary>自动播放的 Transform Tween 从指定位置移动到目标位置。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMove(this Transform ts, Vector3 from, Vector3 to, float time = 1)
            => ts.gameObject.DOMove(from, to, time);
        
        /// <summary>自动播放的 GameObject Tween 同时移动到 <paramref name="pos"/> 并旋转到 <paramref name="rot"/>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="pos">目标位置。</param>
        /// <param name="rot">目标旋转。</param>
        /// <param name="ease">移动和旋转共用的缓动类型。默认 <see cref="Ease.Linear"/>。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAndRotateTo(this GameObject go, Vector3 pos, Quaternion rot,
            Ease ease = Ease.Linear, float time = 1)
            => Ani.TweenSet(time, go).MoveAndRotateTo(pos, rot, ease).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 同时移动到 <paramref name="pos"/> 并旋转到 <paramref name="rot"/>。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="pos">目标位置。</param>
        /// <param name="rot">目标旋转。</param>
        /// <param name="ease">移动和旋转共用的缓动类型。默认 <see cref="Ease.Linear"/>。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAndRotateTo(this Transform ts, Vector3 pos, Quaternion rot,
            Ease ease = Ease.Linear, float time = 1)
            => ts.gameObject.DOMoveAndRotateTo(pos, rot, ease, time);

        /// <summary>自动播放的 MonoBehaviour Tween 同时移动到 <paramref name="pos"/> 并旋转到 <paramref name="rot"/>。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="pos">目标位置。</param>
        /// <param name="rot">目标旋转。</param>
        /// <param name="ease">移动和旋转共用的缓动类型。默认 <see cref="Ease.Linear"/>。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAndRotateTo(this MonoBehaviour mb, Vector3 pos, Quaternion rot,
            Ease ease = Ease.Linear, float time = 1)
            => mb.gameObject.DOMoveAndRotateTo(pos, rot, ease, time);
    }
}