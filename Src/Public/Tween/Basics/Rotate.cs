using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
        // Rotate系列可使用.From(Vec3/xyz/Quat).ReverseBy()./SnapQuat()/Snap(f/xyz/Vec3)/SnapEuler(f/xyz/Vec3)
        // /SnapAngle(f)/SnapVec3(f/xyz/Vec3).Slerp().Space().ResetOnStage()

#region Rotate

        /// <summary>
        /// 其中 Snap 又分 Euler、Angle 和 Vec3 三个版本，而 SnapQuat 就是这三个的通用版本。
        /// 而 Snap(f/xyz/Vec3) 等价于 SnapEuler。
        /// 旋转到目标角度。
        /// </summary>
        /// <param name="angle">目标旋转（四元数）。</param>
        public Ani RotateTo(Quaternion angle) => cantCompile ? LogCantCompile(nameof(RotateTo)) : RotateAndSet(angle, false);

        /// <summary>
        /// 旋转到目标欧拉角。
        /// </summary>
        /// <param name="angle">目标旋转（欧拉角）。</param>
        public Ani RotateTo(Vector3 angle) => RotateTo(Quaternion.Euler(angle));

        /// <summary>
        /// 旋转到目标欧拉角。
        /// </summary>
        /// <param name="x">目标欧拉角 X。</param>
        /// <param name="y">目标欧拉角 Y。</param>
        /// <param name="z">目标欧拉角 Z。</param>
        public Ani RotateTo(float x = 0, float y = 0, float z = 0) => RotateTo(new Vector3(x, y, z));

        /// <summary>
        /// 旋转到指定欧拉角。等价于 <c>RotateTo(target, target, target)</c>。
        /// </summary>
        /// <param name="target">应用到所有轴的欧拉角值。</param>
        public Ani RotateTo(float target) => RotateTo(target, target, target);

        /// <summary>
        /// 旋转一个偏移量。
        /// </summary>
        /// <param name="offset">偏移量（四元数）。</param>
        public Ani RotateBy(Quaternion offset) => cantCompile ? LogCantCompile(nameof(RotateBy)) : RotateAndSet(offset, true);

        /// <summary>
        /// 旋转一个偏移量。
        /// </summary>
        /// <param name="offset">偏移量（欧拉角）。</param>
        public Ani RotateBy(Vector3 offset) => RotateBy(Quaternion.Euler(offset));

        /// <summary>
        /// 旋转一个偏移量。
        /// </summary>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        public Ani RotateBy(float x = 0, float y = 0, float z = 0) => RotateBy(new Vector3(x, y, z));

        /// <summary>
        /// 旋转一个偏移量。等价于 <c>RotateBy(offset, offset, offset)</c>。
        /// </summary>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        public Ani RotateBy(float offset) => RotateBy(offset, offset, offset);

        /// <summary>
        /// 以速度旋转，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="speed">速度向量。</param>
        public Ani RotateAt(Vector3 speed) => RotateBy(speed * _Stage().duration);

        /// <summary>
        /// 以速度旋转，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        public Ani RotateAt(float x = 0, float y = 0, float z = 0) => RotateAt(new Vector3(x, y, z));

        /// <summary>
        /// 以速度旋转。等价于 <c>RotateAt(speed, speed, speed)</c>。
        /// </summary>
        /// <param name="speed">应用到所有轴的速度值。</param>
        public Ani RotateAt(float speed) => RotateAt(speed, speed, speed);

        /// <summary>
        /// 从指定欧拉角旋转到目标欧拉角。等价于 <c>RotateTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        public Ani Rotate(Vector3 from, Vector3 to) => RotateTo(to).From(from);

        /// <summary>
        /// 从指定 Quaternion 旋转到目标 Quaternion。等价于 <c>RotateTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始 Quaternion。</param>
        /// <param name="to">目标 Quaternion。</param>
        public Ani Rotate(Quaternion from, Quaternion to) => RotateTo(to).From(from);

#endregion

#region RotateAxis

        /// <summary>
        /// RotateAxis 本质就是前面 Rotate 的封装。绕指定轴旋转到目标角度。
        /// </summary>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateAxisTo(float angle, Vector3 axis) => RotateTo(Quaternion.AngleAxis(angle, axis));

        /// <summary>
        /// RotateAxis 本质就是前面 Rotate 的封装。绕指定轴旋转一个角度偏移量。
        /// </summary>
        /// <param name="angleOffset">角度偏移量。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateAxisBy(float angleOffset, Vector3 axis) => RotateBy(Quaternion.AngleAxis(angleOffset, axis));

        /// <summary>
        /// RotateAxis 本质就是前面 Rotate 的封装。绕指定轴以角速度旋转。
        /// </summary>
        /// <param name="angleSpeed">角速度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateAxisAt(float angleSpeed, Vector3 axis) => RotateAxisBy(angleSpeed * _Stage().duration, axis);

        /// <summary>
        /// 从指定欧拉角绕轴旋转到目标角度。
        /// </summary>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateAxis(Vector3 from, float angle, Vector3 axis) => RotateAxisTo(angle, axis).From(from);

        /// <summary>
        /// 从指定 Quaternion 绕轴旋转到目标角度。
        /// </summary>
        /// <param name="from">起始 Quaternion。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateAxis(Quaternion from, float angle, Vector3 axis) => RotateAxisTo(angle, axis).From(from);

#endregion

        // RotateEuler系列可使用 From(Vec3/xyz).ReverseBy().Snap(f/xyz/Vec3).Slerp().Space().ResetOnStage()

#region RotateEuler

        /// <summary>
        /// 这是欧拉角的实现版本。如果先把 X 轴调到 90°，此时就会发生 Y 和 Z 轴重合的
        /// 万向锁问题，因为 Unity 内部是使用 Z→X→Y 的顺序。
        /// 旋转到目标欧拉角。
        /// </summary>
        /// <param name="target">目标欧拉角。</param>
        public Ani RotateEulerTo(Vector3 target) => cantCompile ? LogCantCompile(nameof(RotateEulerTo)) : AddEulerRotate(target, false);

        /// <summary>
        /// 旋转到目标欧拉角。
        /// </summary>
        /// <param name="x">目标欧拉角 X。</param>
        /// <param name="y">目标欧拉角 Y。</param>
        /// <param name="z">目标欧拉角 Z。</param>
        public Ani RotateEulerTo(float x = 0, float y = 0, float z = 0) => RotateEulerTo(new Vector3(x, y, z));

        /// <summary>
        /// 旋转到指定欧拉角。等价于 <c>RotateEulerTo(target, target, target)</c>。
        /// </summary>
        /// <param name="target">应用到所有轴的欧拉角值。</param>
        public Ani RotateEulerTo(float target) => RotateEulerTo(target, target, target);

        /// <summary>
        /// 旋转一个欧拉角偏移量。
        /// </summary>
        /// <param name="offset">偏移量。</param>
        public Ani RotateEulerBy(Vector3 offset) => cantCompile ? LogCantCompile(nameof(RotateEulerBy)) : AddEulerRotate(offset, true);

        /// <summary>
        /// 旋转一个欧拉角偏移量。
        /// </summary>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        public Ani RotateEulerBy(float x = 0, float y = 0, float z = 0) => RotateEulerBy(new Vector3(x, y, z));

        /// <summary>
        /// 旋转一个欧拉角偏移量。等价于 <c>RotateEulerBy(offset, offset, offset)</c>。
        /// </summary>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        public Ani RotateEulerBy(float offset) => RotateEulerBy(offset, offset, offset);

        /// <summary>
        /// 以速度旋转欧拉角，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="speed">速度向量。</param>
        public Ani RotateEulerAt(Vector3 speed) => RotateEulerBy(speed * _Stage().duration);

        /// <summary>
        /// 以速度旋转欧拉角，本质只是乘以这个阶段的持续时长。
        /// </summary>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        public Ani RotateEulerAt(float x = 0, float y = 0, float z = 0) => RotateEulerAt(new Vector3(x, y, z));

        /// <summary>
        /// 以速度旋转欧拉角。等价于 <c>RotateEulerAt(speed, speed, speed)</c>。
        /// </summary>
        /// <param name="speed">应用到所有轴的速度值。</param>
        public Ani RotateEulerAt(float speed) => RotateEulerAt(speed, speed, speed);

        /// <summary>
        /// 从指定欧拉角旋转到目标欧拉角（欧拉角版本）。等价于 <c>RotateEulerTo(to).From(from)</c>。
        /// </summary>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        public Ani RotateEuler(Vector3 from, Vector3 to) => RotateEulerTo(to).From(from);

#endregion

#region RotateEulerAxis

        /// <summary>
        /// 这是轴 Rotate 版本，下同。但是这是欧拉角模拟的版本，可能会有一些
        /// 路径上的问题。单纯的一个标准轴 XYZ 没问题，但在一些歪轴时就会
        /// 出问题，所以最好用 RotateAxis 代替。
        /// 绕指定轴旋转到目标角度。
        /// </summary>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateEulerAxisTo(float angle, Vector3 axis) => cantCompile ? LogCantCompile(nameof(RotateEulerAxisTo)) : AddEulerRotate(Quaternion.AngleAxis(angle, axis).eulerAngles, false);

        /// <summary>
        /// 绕指定轴旋转一个角度偏移量。
        /// </summary>
        /// <param name="angleOffset">角度偏移量。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateEulerAxisBy(float angleOffset, Vector3 axis) => cantCompile ? LogCantCompile(nameof(RotateEulerAxisBy)) : AddEulerRotate(Quaternion.AngleAxis(angleOffset, axis).eulerAngles, true);

        /// <summary>
        /// 绕指定轴以角速度旋转。
        /// </summary>
        /// <param name="angleSpeed">角速度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateEulerAxisAt(float angleSpeed, Vector3 axis) => RotateEulerAxisBy(angleSpeed * _Stage().duration, axis);

        /// <summary>
        /// 从指定欧拉角绕轴旋转到目标角度（欧拉角模拟版本）。
        /// </summary>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        public Ani RotateEulerAxis(Vector3 from, float angle, Vector3 axis) => RotateEulerAxisTo(angle, axis).From(from); /* Stage: */

#endregion
    }

    partial class Tween
    {
#region Rotate

        /// <summary>自动播放的 GameObject Tween 旋转到目标欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angle">目标旋转（欧拉角）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateTo(this GameObject go, Vector3 angle, float time = 1)
            => Ani.TweenSet(time, go).RotateTo(angle).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转到目标角度。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angle">目标旋转（四元数）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateTo(this GameObject go, Quaternion angle, float time = 1)
            => Ani.TweenSet(time, go).RotateTo(angle).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转到目标欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">目标欧拉角 X。</param>
        /// <param name="y">目标欧拉角 Y。</param>
        /// <param name="z">目标欧拉角 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateTo(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).RotateTo(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转到指定欧拉角。等价于 <c>DORotateTo(target, target, target, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">应用到所有轴的欧拉角值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateTo(this GameObject go, float target, float time = 1)
            => go.DORotateTo(target, target, target, time);

        /// <summary>自动播放的 GameObject Tween 旋转偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">偏移量（四元数）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateBy(this GameObject go, Quaternion offset, float time = 1)
            => Ani.TweenSet(time, go).RotateBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">偏移量（欧拉角）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateBy(this GameObject go, Vector3 offset, float time = 1)
            => Ani.TweenSet(time, go).RotateBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateBy(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).RotateBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转偏移量。等价于 <c>DORotateBy(offset, offset, offset, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateBy(this GameObject go, float offset, float time = 1)
            => go.DORotateBy(offset, offset, offset, time);

        /// <summary>自动播放的 GameObject Tween 速度旋转。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAt(this GameObject go, Vector3 speed, float time = 1)
            => Ani.TweenSet(time, go).RotateAt(speed).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度旋转。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAt(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).RotateAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度旋转。等价于 <c>DORotateAt(speed, speed, speed, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">应用到所有轴的速度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAt(this GameObject go, float speed, float time = 1)
            => go.DORotateAt(speed, speed, speed, time);

        /// <summary>自动播放的 GameObject Tween 从指定欧拉角旋转到目标欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotate(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, go).Rotate(from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 从指定 Quaternion 旋转到目标 Quaternion。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始 Quaternion。</param>
        /// <param name="to">目标 Quaternion。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotate(this GameObject go, Quaternion from, Quaternion to, float time = 1)
            => Ani.TweenSet(time, go).Rotate(from, to).PlayTweenLike();

// ===== MonoBehaviour =====

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到目标欧拉角。</summary>
        public static Ani DORotateTo(this MonoBehaviour mb, Vector3 angle, float time = 1)
            => mb.gameObject.DORotateTo(angle, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到目标角度。</summary>
        public static Ani DORotateTo(this MonoBehaviour mb, Quaternion angle, float time = 1)
            => mb.gameObject.DORotateTo(angle, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到目标欧拉角。</summary>
        public static Ani DORotateTo(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DORotateTo(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到指定欧拉角。等价于 <c>DORotateTo(target, target, target, time)</c>。</summary>
        public static Ani DORotateTo(this MonoBehaviour mb, float target, float time = 1)
            => mb.gameObject.DORotateTo(target, target, target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转偏移量。</summary>
        public static Ani DORotateBy(this MonoBehaviour mb, Quaternion offset, float time = 1)
            => mb.gameObject.DORotateBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转偏移量。</summary>
        public static Ani DORotateBy(this MonoBehaviour mb, Vector3 offset, float time = 1)
            => mb.gameObject.DORotateBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转偏移量。</summary>
        public static Ani DORotateBy(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DORotateBy(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转偏移量。等价于 <c>DORotateBy(offset, offset, offset, time)</c>。</summary>
        public static Ani DORotateBy(this MonoBehaviour mb, float offset, float time = 1)
            => mb.gameObject.DORotateBy(offset, offset, offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度旋转。</summary>
        public static Ani DORotateAt(this MonoBehaviour mb, Vector3 speed, float time = 1)
            => mb.gameObject.DORotateAt(speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度旋转。</summary>
        public static Ani DORotateAt(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DORotateAt(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度旋转。等价于 <c>DORotateAt(speed, speed, speed, time)</c>。</summary>
        public static Ani DORotateAt(this MonoBehaviour mb, float speed, float time = 1)
            => mb.gameObject.DORotateAt(speed, speed, speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定欧拉角旋转到目标欧拉角。</summary>
        public static Ani DORotate(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DORotate(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定 Quaternion 旋转到目标 Quaternion。</summary>
        public static Ani DORotate(this MonoBehaviour mb, Quaternion from, Quaternion to, float time = 1)
            => mb.gameObject.DORotate(from, to, time);

// ===== Transform =====

        /// <summary>自动播放的 Transform Tween 旋转到目标角度。</summary>
        public static Ani DORotateTo(this Transform ts, Quaternion angle, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateTo(angle).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转到目标欧拉角。</summary>
        public static Ani DORotateTo(this Transform ts, Vector3 angle, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateTo(angle).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转到目标欧拉角。</summary>
        public static Ani DORotateTo(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateTo(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转到指定欧拉角。等价于 <c>DORotateTo(target, target, target, time)</c>。</summary>
        public static Ani DORotateTo(this Transform ts, float target, float time = 1)
            => ts.DORotateTo(target, target, target, time);

        /// <summary>自动播放的 Transform Tween 旋转偏移量。</summary>
        public static Ani DORotateBy(this Transform ts, Quaternion offset, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateBy(offset).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转偏移量。</summary>
        public static Ani DORotateBy(this Transform ts, Vector3 offset, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateBy(offset).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转偏移量。</summary>
        public static Ani DORotateBy(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转偏移量。等价于 <c>DORotateBy(offset, offset, offset, time)</c>。</summary>
        public static Ani DORotateBy(this Transform ts, float offset, float time = 1)
            => ts.DORotateBy(offset, offset, offset, time);

        /// <summary>自动播放的 Transform Tween 速度旋转。</summary>
        public static Ani DORotateAt(this Transform ts, Vector3 speed, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAt(speed).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 速度旋转。</summary>
        public static Ani DORotateAt(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 速度旋转。等价于 <c>DORotateAt(speed, speed, speed, time)</c>。</summary>
        public static Ani DORotateAt(this Transform ts, float speed, float time = 1)
            => ts.DORotateAt(speed, speed, speed, time);

        /// <summary>自动播放的 Transform Tween 从指定欧拉角旋转到目标欧拉角。</summary>
        public static Ani DORotate(this Transform ts, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).Rotate(from, to).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 从指定 Quaternion 旋转到目标 Quaternion。</summary>
        public static Ani DORotate(this Transform ts, Quaternion from, Quaternion to, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).Rotate(from, to).PlayTweenLike();

#endregion

#region RotateAxis

        // ===== GameObject =====

        /// <summary>自动播放的 GameObject Tween 绕指定轴旋转到目标角度。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxisTo(this GameObject go, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateAxisTo(angle, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 绕指定轴旋转一个角度偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angleOffset">角度偏移量。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxisBy(this GameObject go, float angleOffset, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateAxisBy(angleOffset, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 绕指定轴以角速度旋转。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angleSpeed">角速度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxisAt(this GameObject go, float angleSpeed, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateAxisAt(angleSpeed, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 从指定欧拉角绕轴旋转到目标角度。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxis(this GameObject go, Vector3 from, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateAxis(from, angle, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 从指定 Quaternion 绕轴旋转到目标角度。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始 Quaternion。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxis(this GameObject go, Quaternion from, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateAxis(from, angle, axis).PlayTweenLike();

// ===== MonoBehaviour =====

        /// <summary>自动播放的 MonoBehaviour Tween 绕指定轴旋转到目标角度。</summary>
        public static Ani DORotateAxisTo(this MonoBehaviour mb, float angle, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateAxisTo(angle, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 绕指定轴旋转一个角度偏移量。</summary>
        public static Ani DORotateAxisBy(this MonoBehaviour mb, float angleOffset, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateAxisBy(angleOffset, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 绕指定轴以角速度旋转。</summary>
        public static Ani DORotateAxisAt(this MonoBehaviour mb, float angleSpeed, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateAxisAt(angleSpeed, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定欧拉角绕轴旋转到目标角度。</summary>
        public static Ani DORotateAxis(this MonoBehaviour mb, Vector3 from, float angle, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateAxis(from, angle, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定 Quaternion 绕轴旋转到目标角度。</summary>
        public static Ani DORotateAxis(this MonoBehaviour mb, Quaternion from, float angle, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateAxis(from, angle, axis, time);

// ===== Transform =====

        /// <summary>自动播放的 Transform Tween 绕指定轴旋转到目标角度。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxisTo(this Transform ts, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAxisTo(angle, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 绕指定轴旋转一个角度偏移量。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="angleOffset">角度偏移量。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxisBy(this Transform ts, float angleOffset, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAxisBy(angleOffset, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 绕指定轴以角速度旋转。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="angleSpeed">角速度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxisAt(this Transform ts, float angleSpeed, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAxisAt(angleSpeed, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 从指定欧拉角绕轴旋转到目标角度。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxis(this Transform ts, Vector3 from, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAxis(from, angle, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 从指定 Quaternion 绕轴旋转到目标角度。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">起始 Quaternion。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateAxis(this Transform ts, Quaternion from, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateAxis(from, angle, axis).PlayTweenLike();

#endregion

#region RotateEuler

// ===== GameObject =====

        /// <summary>自动播放的 GameObject Tween 旋转到目标欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">目标欧拉角。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerTo(this GameObject go, Vector3 target, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerTo(target).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转到目标欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">目标欧拉角 X。</param>
        /// <param name="y">目标欧拉角 Y。</param>
        /// <param name="z">目标欧拉角 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerTo(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerTo(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转到指定欧拉角。等价于 <c>DORotateEulerTo(target, target, target, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="target">应用到所有轴的欧拉角值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerTo(this GameObject go, float target, float time = 1)
            => go.DORotateEulerTo(target, target, target, time);

        /// <summary>自动播放的 GameObject Tween 旋转欧拉角偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">偏移量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerBy(this GameObject go, Vector3 offset, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerBy(offset).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转欧拉角偏移量。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerBy(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 旋转欧拉角偏移量。等价于 <c>DORotateEulerBy(offset, offset, offset, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">应用到所有轴的偏移值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerBy(this GameObject go, float offset, float time = 1)
            => go.DORotateEulerBy(offset, offset, offset, time);

        /// <summary>自动播放的 GameObject Tween 速度旋转欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAt(this GameObject go, Vector3 speed, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerAt(speed).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度旋转欧拉角。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAt(this GameObject go, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 速度旋转欧拉角。等价于 <c>DORotateEulerAt(speed, speed, speed, time)</c>。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="speed">应用到所有轴的速度值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAt(this GameObject go, float speed, float time = 1)
            => go.DORotateEulerAt(speed, speed, speed, time);

        /// <summary>自动播放的 GameObject Tween 从指定欧拉角旋转到目标欧拉角（欧拉角版本）。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEuler(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, go).RotateEuler(from, to).PlayTweenLike();

// ===== MonoBehaviour =====

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到目标欧拉角。</summary>
        public static Ani DORotateEulerTo(this MonoBehaviour mb, Vector3 target, float time = 1)
            => mb.gameObject.DORotateEulerTo(target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到目标欧拉角。</summary>
        public static Ani DORotateEulerTo(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DORotateEulerTo(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转到指定欧拉角。等价于 <c>DORotateEulerTo(target, target, target, time)</c>。</summary>
        public static Ani DORotateEulerTo(this MonoBehaviour mb, float target, float time = 1)
            => mb.gameObject.DORotateEulerTo(target, target, target, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转欧拉角偏移量。</summary>
        public static Ani DORotateEulerBy(this MonoBehaviour mb, Vector3 offset, float time = 1)
            => mb.gameObject.DORotateEulerBy(offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转欧拉角偏移量。</summary>
        public static Ani DORotateEulerBy(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DORotateEulerBy(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 旋转欧拉角偏移量。等价于 <c>DORotateEulerBy(offset, offset, offset, time)</c>。</summary>
        public static Ani DORotateEulerBy(this MonoBehaviour mb, float offset, float time = 1)
            => mb.gameObject.DORotateEulerBy(offset, offset, offset, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度旋转欧拉角。</summary>
        public static Ani DORotateEulerAt(this MonoBehaviour mb, Vector3 speed, float time = 1)
            => mb.gameObject.DORotateEulerAt(speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度旋转欧拉角。</summary>
        public static Ani DORotateEulerAt(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, float time = 1)
            => mb.gameObject.DORotateEulerAt(x, y, z, time);

        /// <summary>自动播放的 MonoBehaviour Tween 速度旋转欧拉角。等价于 <c>DORotateEulerAt(speed, speed, speed, time)</c>。</summary>
        public static Ani DORotateEulerAt(this MonoBehaviour mb, float speed, float time = 1)
            => mb.gameObject.DORotateEulerAt(speed, speed, speed, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定欧拉角旋转到目标欧拉角（欧拉角版本）。</summary>
        public static Ani DORotateEuler(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DORotateEuler(from, to, time);

// ===== Transform =====

        /// <summary>自动播放的 Transform Tween 旋转到目标欧拉角。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="target">目标欧拉角。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerTo(this Transform ts, Vector3 target, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerTo(target).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转到目标欧拉角。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="x">目标欧拉角 X。</param>
        /// <param name="y">目标欧拉角 Y。</param>
        /// <param name="z">目标欧拉角 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerTo(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerTo(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转到指定欧拉角。等价于 <c>DORotateEulerTo(target, target, target, time)</c>。</summary>
        public static Ani DORotateEulerTo(this Transform ts, float target, float time = 1)
            => ts.DORotateEulerTo(target, target, target, time);

        /// <summary>自动播放的 Transform Tween 旋转欧拉角偏移量。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="offset">偏移量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerBy(this Transform ts, Vector3 offset, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerBy(offset).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转欧拉角偏移量。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="x">偏移量 X。</param>
        /// <param name="y">偏移量 Y。</param>
        /// <param name="z">偏移量 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerBy(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerBy(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 旋转欧拉角偏移量。等价于 <c>DORotateEulerBy(offset, offset, offset, time)</c>。</summary>
        public static Ani DORotateEulerBy(this Transform ts, float offset, float time = 1)
            => ts.DORotateEulerBy(offset, offset, offset, time);

        /// <summary>自动播放的 Transform Tween 速度旋转欧拉角。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="speed">速度向量。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAt(this Transform ts, Vector3 speed, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerAt(speed).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 速度旋转欧拉角。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="x">速度 X。</param>
        /// <param name="y">速度 Y。</param>
        /// <param name="z">速度 Z。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAt(this Transform ts, float x = 0, float y = 0, float z = 0, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerAt(x, y, z).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 速度旋转欧拉角。等价于 <c>DORotateEulerAt(speed, speed, speed, time)</c>。</summary>
        public static Ani DORotateEulerAt(this Transform ts, float speed, float time = 1)
            => ts.DORotateEulerAt(speed, speed, speed, time);

        /// <summary>自动播放的 Transform Tween 从指定欧拉角旋转到目标欧拉角（欧拉角版本）。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEuler(this Transform ts, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEuler(from, to).PlayTweenLike();

#endregion

#region RotateEulerAxis

// ===== GameObject =====

        /// <summary>自动播放的 GameObject Tween 绕指定轴旋转到目标角度（欧拉角模拟版本）。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxisTo(this GameObject go, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerAxisTo(angle, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 绕指定轴旋转角度偏移量（欧拉角模拟版本）。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angleOffset">角度偏移量。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxisBy(this GameObject go, float angleOffset, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerAxisBy(angleOffset, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 绕指定轴以角速度旋转（欧拉角模拟版本）。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="angleSpeed">角速度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxisAt(this GameObject go, float angleSpeed, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerAxisAt(angleSpeed, axis).PlayTweenLike();

        /// <summary>自动播放的 GameObject Tween 从指定欧拉角绕轴旋转到目标角度（欧拉角模拟版本）。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxis(this GameObject go, Vector3 from, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, go).RotateEulerAxis(from, angle, axis).PlayTweenLike();

// ===== MonoBehaviour =====

        /// <summary>自动播放的 MonoBehaviour Tween 绕指定轴旋转到目标角度（欧拉角模拟版本）。</summary>
        public static Ani DORotateEulerAxisTo(this MonoBehaviour mb, float angle, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateEulerAxisTo(angle, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 绕指定轴旋转角度偏移量（欧拉角模拟版本）。</summary>
        public static Ani DORotateEulerAxisBy(this MonoBehaviour mb, float angleOffset, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateEulerAxisBy(angleOffset, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 绕指定轴以角速度旋转（欧拉角模拟版本）。</summary>
        public static Ani DORotateEulerAxisAt(this MonoBehaviour mb, float angleSpeed, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateEulerAxisAt(angleSpeed, axis, time);

        /// <summary>自动播放的 MonoBehaviour Tween 从指定欧拉角绕轴旋转到目标角度（欧拉角模拟版本）。</summary>
        public static Ani DORotateEulerAxis(this MonoBehaviour mb, Vector3 from, float angle, Vector3 axis, float time = 1)
            => mb.gameObject.DORotateEulerAxis(from, angle, axis, time);

// ===== Transform =====

        /// <summary>自动播放的 Transform Tween 绕指定轴旋转到目标角度（欧拉角模拟版本）。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxisTo(this Transform ts, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerAxisTo(angle, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 绕指定轴旋转角度偏移量（欧拉角模拟版本）。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="angleOffset">角度偏移量。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxisBy(this Transform ts, float angleOffset, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerAxisBy(angleOffset, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 绕指定轴以角速度旋转（欧拉角模拟版本）。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="angleSpeed">角速度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxisAt(this Transform ts, float angleSpeed, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerAxisAt(angleSpeed, axis).PlayTweenLike();

        /// <summary>自动播放的 Transform Tween 从指定欧拉角绕轴旋转到目标角度（欧拉角模拟版本）。</summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="angle">目标角度。</param>
        /// <param name="axis">旋转轴。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateEulerAxis(this Transform ts, Vector3 from, float angle, Vector3 axis, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).RotateEulerAxis(from, angle, axis).PlayTweenLike();

#endregion
    }
}