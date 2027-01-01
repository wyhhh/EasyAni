using System;
using UnityEngine;

namespace EasyAniLib
{
    // 这里需要 Rigidbody / Rigidbody2D 的都是跑在FixedUpdate中：
    partial struct Ani
    {
#region Rigidbody

        /// <summary>
        /// 支持 Rigidbody 的 MovePosition 插值。
        /// </summary>
        /// <param name="rb">目标 Rigidbody。</param>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        public Ani Move(Rigidbody rb, Vector3 from, Vector3 to) => cantCompile ? LogCantCompile(nameof(Move)) : MoveAndSet(rb, from, to);

        /// <summary>
        /// 支持 Rigidbody 的 MoveRotation 插值。
        /// </summary>
        /// <param name="rb">目标 Rigidbody。</param>
        /// <param name="from">起始欧拉角。</param>
        /// <param name="to">目标欧拉角。</param>
        public Ani Rotate(Rigidbody rb, Vector3 from, Vector3 to) => cantCompile ? LogCantCompile(nameof(Rotation)) : RotateAndSet(rb, from, to);

        /// <summary>
        /// 支持 Rigidbody 的 LookAt 插值，目标旋转在创建时计算一次。
        /// 目标旋转在创建时计算一次，之后不再更新。
        /// </summary>
        /// <param name="rb">目标 Rigidbody。</param>
        /// <param name="towards">看向的目标点。</param>
        /// <param name="axisLock">轴向锁定。</param>
        /// <param name="up">上方向。默认 Vector3.up。</param>
        public Ani LookAt(Rigidbody rb, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null) => cantCompile ? LogCantCompile(nameof(LookAt)) : LookAtAndSet(rb, towards, axisLock, up);

        /// <summary>
        /// 支持 Rigidbody 的 LookAt 插值。
        /// 目标旋转每帧根据当前位置重新计算，会持续追踪目标点。
        /// </summary>
        /// <param name="rb">目标 Rigidbody。</param>
        /// <param name="towards">看向的目标点。</param>
        /// <param name="axisLock">轴向约束。</param>
        /// <param name="up">上方向。默认 Vector3.up。</param>
        public Ani LookAtDynamic(Rigidbody rb, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null) => cantCompile ? LogCantCompile(nameof(LookAtDynamic)) : LookAtDynamicAndSet(rb, towards, axisLock, up);

#endregion

#region Rigidbody2D

        /// <summary>
        /// 支持 Rigidbody2D 的 MovePosition 插值。
        /// </summary>
        /// <param name="rb">目标 Rigidbody2D。</param>
        /// <param name="from">起始位置。</param>
        /// <param name="to">目标位置。</param>
        public Ani Move(Rigidbody2D rb, Vector2 from, Vector2 to) => cantCompile ? LogCantCompile(nameof(Move)) : MoveAndSet(rb, from, to);

        /// <summary>
        /// 支持 Rigidbody2D 的 MoveRotation 插值。
        /// </summary>
        /// <param name="rb">目标 Rigidbody2D。</param>
        /// <param name="from">起始角度。</param>
        /// <param name="to">目标角度。</param>
        public Ani Rotate(Rigidbody2D rb, float from, float to) => cantCompile ? LogCantCompile(nameof(Rotation)) : RotateAndSet(rb, from, to);

        /// <summary>
        /// Rigidbody2D 的“朝向”插值：计算朝向 <paramref name="towards"/> 的角度，从当前角度旋转到该角度（最短弧）。
        /// <para/>
        /// 注意：2D 只有 Z 轴旋转（float 度），不是 3D 的 Quaternion.LookAt。
        /// </summary>
        /// <param name="rb">目标 Rigidbody2D。</param>
        /// <param name="towards">看向的目标点（世界坐标）。</param>
        public Ani LookAtAngle(Rigidbody2D rb, Vector2 towards)
            => cantCompile ? LogCantCompile(nameof(LookAtAngle)) : LookAtAngleAndSet(rb, towards);

        /// <summary>
        /// Rigidbody2D 的“朝向”插值（动态）：每帧根据当前位置计算朝向 <paramref name="towards"/> 的角度。
        /// </summary>
        public Ani LookAtAngleDynamic(Rigidbody2D rb, Vector2 towards)
            => cantCompile ? LogCantCompile(nameof(LookAtAngleDynamic)) : LookAtAngleDynamicAndSet(rb, towards);

#endregion

#region Transform

        /// <summary>
        /// 动态沿本地基轴移动一段距离。距离可正可负，内部每帧动态取当前位置作为
        /// from， to = 当前位置 + 基轴方向 * distance。
        /// </summary>
        /// <param name="axis">本地基轴：Right / Up / Forward。</param>
        /// <param name="distance">移动距离，正负表示方向。</param>
        /// <param name="local">是否使用 localPosition。默认 false（世界位置）。</param>
        public Ani MoveAxis(LocalAxis axis, float distance, bool local = false)
            => cantCompile ? LogCantCompile(nameof(MoveAxis)) : MoveAxisAndSet(axis, distance, local);

        /// <summary>
        /// Transform 的 LookAt 插值：目标旋转在创建时计算一次，之后不再更新。
        /// </summary>
        /// <param name="towards">看向的目标点（世界坐标）。</param>
        /// <param name="axisLock">轴向约束。</param>
        /// <param name="up">上方向。默认 <see cref="Vector3.up"/>。</param>
        public Ani LookAt(Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => cantCompile ? LogCantCompile(nameof(LookAt)) : LookAtAndSet(towards, axisLock, up);

        /// <summary>
        /// Transform 的 LookAtDynamic 插值：目标旋转每帧根据当前位置重新计算，持续追踪目标点。
        /// </summary>
        /// <param name="towards">看向的目标点（世界坐标）。</param>
        /// <param name="axisLock">轴向约束。</param>
        /// <param name="up">上方向。默认 <see cref="Vector3.up"/>。</param>
        public Ani LookAtDynamic(Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => cantCompile ? LogCantCompile(nameof(LookAtDynamic)) : LookAtDynamicAndSet(towards, axisLock, up);

#endregion

#region Collider

        /// <summary>
        /// 对 <see cref="CapsuleCollider.radius"/> 做 Tween：从 <paramref name="from"/> 插值到 <paramref name="to"/>。
        /// <para/>
        /// 注意：<see cref="CapsuleCollider"/> 要求 <c>height &gt;= 2 * radius</c>，
        /// 目标值需保证合法，否则会被物理引擎 clamp。
        /// 修改 Collider 尺寸会在下一帧物理更新时生效，高频修改有物理重建开销。
        /// </summary>
        /// <param name="c">目标胶囊碰撞体。</param>
        /// <param name="from">起始半径。</param>
        /// <param name="to">目标半径。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani Radius(CapsuleCollider c, float from, float to)
            => CustomFloat(from, to).Setter(ctx => ctx.arg.radius = ctx.val, c);

        /// <summary>
        /// 对 <see cref="CapsuleCollider.height"/> 做 Tween：从 <paramref name="from"/> 插值到 <paramref name="to"/>。
        /// <para/>
        /// 注意：<see cref="CapsuleCollider"/> 要求 <c>height &gt;= 2 * radius</c>，
        /// 目标值需保证合法，否则会被物理引擎 clamp。
        /// 修改 Collider 尺寸会在下一帧物理更新时生效，高频修改有物理重建开销。
        /// </summary>
        /// <param name="c">目标胶囊碰撞体。</param>
        /// <param name="from">起始高度。</param>
        /// <param name="to">目标高度。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani Height(CapsuleCollider c, float from, float to)
            => CustomFloat(from, to).Setter(ctx => ctx.arg.height = ctx.val, c);

#endregion
    }

    partial class Tween
    {
#region RigidBody

        /// <summary>自动播放的 Rigidbody MovePosition 插值。</summary>
        public static Ani DOMove(this Rigidbody rb, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time).Move(rb, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody MovePosition 插值。</summary>
        public static Ani DOMoveRB(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOMoveRB)).DOMove(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody MovePosition 插值。</summary>
        public static Ani DOMoveRB(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DOMoveRB(from, to, time);

        /// <summary>自动播放的 Rigidbody MoveRotation 插值。</summary>
        public static Ani DORotate(this Rigidbody rb, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time).Rotate(rb, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody MoveRotation 插值。</summary>
        public static Ani DORotateRB(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DORotateRB)).DORotate(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody MoveRotation 插值。</summary>
        public static Ani DORotateRB(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DORotateRB(from, to, time);

        /// <summary>自动播放的 Rigidbody LookAt 插值。目标旋转在创建时计算一次，之后不再更新。</summary>
        public static Ani DOLookAt(this Rigidbody rb, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null, float time = 1)
            => Ani.TweenSet(time).LookAt(rb, towards, axisLock, up).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody LookAt 插值。</summary>
        public static Ani DOLookAt(this GameObject go, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOLookAt)).DOLookAt(towards, axisLock, up, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody LookAt 插值。</summary>
        public static Ani DOLookAt(this MonoBehaviour mb, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null, float time = 1)
            => mb.gameObject.DOLookAt(towards, axisLock, up, time);

        /// <summary>自动播放的 Rigidbody LookAtDynamic 插值。目标旋转每帧根据当前位置重新计算。</summary>
        public static Ani DOLookAtDynamic(this Rigidbody rb, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null, float time = 1)
            => Ani.TweenSet(time).LookAtDynamic(rb, towards, axisLock, up).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody LookAtDynamic 插值。</summary>
        public static Ani DOLookAtDynamic(this GameObject go, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOLookAtDynamic)).DOLookAtDynamic(towards, axisLock, up, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody LookAtDynamic 插值。</summary>
        public static Ani DOLookAtDynamic(this MonoBehaviour mb, Vector3 towards, AxisLock axisLock = AxisLock.None, Vector3? up = null, float time = 1)
            => mb.gameObject.DOLookAtDynamic(towards, axisLock, up, time);

#endregion

#region RigidBody2D

        /// <summary>自动播放的 Rigidbody2D MovePosition 插值。</summary>
        public static Ani DOMove(this Rigidbody2D rb, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time).Move(rb, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody2D MovePosition 插值。</summary>
        public static Ani DOMove(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOMove)).DOMove(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody2D MovePosition 插值。</summary>
        public static Ani DOMove(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOMove(from, to, time);

        /// <summary>自动播放的 Rigidbody2D MoveRotation 插值。</summary>
        public static Ani DORotate(this Rigidbody2D rb, float from, float to, float time = 1)
            => Ani.TweenSet(time).Rotate(rb, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody2D MoveRotation 插值。</summary>
        public static Ani DORotate(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DORotate)).DORotate(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody2D MoveRotation 插值。</summary>
        public static Ani DORotate(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DORotate(from, to, time);

        /// <summary>自动播放：Rigidbody2D 的朝向插值（最短弧）。</summary>
        public static Ani DOLookAtAngle(this Rigidbody2D rb, Vector2 towards, float time = 1)
            => Ani.TweenSet(time, rb.gameObject).LookAtAngle(rb, towards).PlayTweenLike();

        /// <summary>自动播放：Rigidbody2D 的动态朝向插值。</summary>
        public static Ani DOLookAtDynamicAngle(this Rigidbody2D rb, Vector2 towards, float time = 1)
            => Ani.TweenSet(time, rb.gameObject).LookAtAngleDynamic(rb, towards).PlayTweenLike();

        /// <summary>自动播放：GameObject 的 Rigidbody2D 朝向插值。</summary>
        public static Ani DOLookAtAngle(this GameObject go, Vector2 towards, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOLookAtAngle)).DOLookAtAngle(towards, time);

        /// <summary>自动播放：GameObject 的 Rigidbody2D 动态朝向插值。</summary>
        public static Ani DOLookAtDynamicAngle(this GameObject go, Vector2 towards, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOLookAtDynamicAngle)).DOLookAtDynamicAngle(towards, time);

        /// <summary>自动播放：MonoBehaviour 的 Rigidbody2D 朝向插值。</summary>
        public static Ani DOLookAtAngle(this MonoBehaviour mb, Vector2 towards, float time = 1)
            => mb.gameObject.DOLookAtAngle(towards, time);

        /// <summary>自动播放：MonoBehaviour 的 Rigidbody2D 动态朝向插值。</summary>
        public static Ani DOLookAtDynamicAngle(this MonoBehaviour mb, Vector2 towards, float time = 1)
            => mb.gameObject.DOLookAtDynamicAngle(towards, time);

#endregion

#region Transform

        /// <summary>自动播放：沿本地基轴移动一段距离。</summary>
        /// <param name="go">目标 GameObject（用其 Transform）。</param>
        /// <param name="axis">本地基轴。</param>
        /// <param name="distance">移动距离，正负表示方向。</param>
        /// <param name="local">是否使用 localPosition。默认 false（世界位置）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveAxis(this GameObject go, LocalAxis axis, float distance, bool local = false, float time = 1)
            => Ani.TweenSet(time, go).MoveAxis(axis, distance, local).PlayTweenLike();

        /// <summary>自动播放：沿本地基轴移动一段距离。</summary>
        public static Ani DOMoveAxis(this MonoBehaviour mb, LocalAxis axis, float distance, bool local = false, float time = 1)
            => mb.gameObject.DOMoveAxis(axis, distance, local, time);

        /// <summary>自动播放：沿本地基轴移动一段距离。</summary>
        public static Ani DOMoveAxis(this Transform ts, LocalAxis axis, float distance, bool local = false, float time = 1)
            => ts.gameObject.DOMoveAxis(axis, distance, local, time);

        /// <summary>自动播放：GameObject 的 LookAt 插值。</summary>
        public static Ani DOLookAt(this GameObject go, Vector3 towards, float time = 1,
            AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => Ani.TweenSet(time, go).LookAt(towards, axisLock, up).PlayTweenLike();

        /// <summary>自动播放：GameObject 的 LookAtDynamic 插值。</summary>
        public static Ani DOLookAtDynamic(this GameObject go, Vector3 towards, float time = 1,
            AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => Ani.TweenSet(time, go).LookAtDynamic(towards, axisLock, up).PlayTweenLike();

        /// <summary>自动播放：Transform 的 LookAt 插值。</summary>
        public static Ani DOLookAt(this Transform ts, Vector3 towards, float time = 1,
            AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => ts.gameObject.DOLookAt(towards, time, axisLock, up);

        /// <summary>自动播放：Transform 的 LookAtDynamic 插值。</summary>
        public static Ani DOLookAtDynamic(this Transform ts, Vector3 towards, float time = 1,
            AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => ts.gameObject.DOLookAtDynamic(towards, time, axisLock, up);

        /// <summary>自动播放：MonoBehaviour 的 LookAt 插值。</summary>
        public static Ani DOLookAt(this MonoBehaviour mb, Vector3 towards, float time = 1,
            AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => mb.gameObject.DOLookAt(towards, time, axisLock, up);

        /// <summary>自动播放：MonoBehaviour 的 LookAtDynamic 插值。</summary>
        public static Ani DOLookAtDynamic(this MonoBehaviour mb, Vector3 towards, float time = 1,
            AxisLock axisLock = AxisLock.None, Vector3? up = null)
            => mb.gameObject.DOLookAtDynamic(towards, time, axisLock, up);

#endregion

#region Colldier

        /// <summary>
        /// 对 CapsuleCollider.radius 做 Tween：从 <paramref name="from"/> 插值到 <paramref name="to"/>，时长 <paramref name="time"/> 秒，自动播放。
        /// </summary>
        /// <param name="c">目标胶囊碰撞体。</param>
        /// <param name="from">起始半径。</param>
        /// <param name="to">目标半径。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        /// <returns>驱动该 Tween 的 Ani 句柄。</returns>
        public static Ani DORadius(this CapsuleCollider c, float from, float to, float time = 1f) =>
            Ani.TweenSet(time, c.gameObject).Radius(c, from, to).PlayTweenLike();

        /// <summary>
        /// 对 GameObject 上的 CapsuleCollider.radius 做 Tween：从 <paramref name="from"/> 插值到 <paramref name="to"/>，时长 <paramref name="time"/> 秒，自动播放。
        /// </summary>
        /// <param name="go">目标 GameObject（自动查找 CapsuleCollider）。</param>
        /// <param name="from">起始半径。</param>
        /// <param name="to">目标半径。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        /// <returns>驱动该 Tween 的 Ani 句柄。</returns>
        public static Ani DORadius(this GameObject go, float from, float to, float time = 1f) =>
            go.GetCompo<CapsuleCollider>(nameof(DORadius)).DORadius(from, to, time);

        /// <summary>
        /// 对 MonoBehaviour 所在 GameObject 上的 CapsuleCollider.radius 做 Tween。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour（自动查找其 GameObject 上的 CapsuleCollider）。</param>
        /// <param name="from">起始半径。</param>
        /// <param name="to">目标半径。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        /// <returns>驱动该 Tween 的 Ani 句柄。</returns>
        public static Ani DORadius(this MonoBehaviour mb, float from, float to, float time = 1f) =>
            mb.gameObject.DORadius(from, to, time);

        /// <summary>
        /// 对 CapsuleCollider.height 做 Tween：从 <paramref name="from"/> 插值到 <paramref name="to"/>，时长 <paramref name="time"/> 秒，自动播放。
        /// </summary>
        /// <param name="c">目标胶囊碰撞体。</param>
        /// <param name="from">起始高度。</param>
        /// <param name="to">目标高度。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        /// <returns>驱动该 Tween 的 Ani 句柄。</returns>
        public static Ani DOHeight(this CapsuleCollider c, float from, float to, float time = 1f) =>
            Ani.TweenSet(time, c.gameObject).Height(c, from, to).PlayTweenLike();

        /// <summary>
        /// 对 GameObject 上的 CapsuleCollider.height 做 Tween：从 <paramref name="from"/> 插值到 <paramref name="to"/>，时长 <paramref name="time"/> 秒，自动播放。
        /// </summary>
        /// <param name="go">目标 GameObject（自动查找 CapsuleCollider）。</param>
        /// <param name="from">起始高度。</param>
        /// <param name="to">目标高度。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        /// <returns>驱动该 Tween 的 Ani 句柄。</returns>
        public static Ani DOHeight(this GameObject go, float from, float to, float time = 1f) =>
            go.GetCompo<CapsuleCollider>(nameof(DOHeight)).DOHeight(from, to, time);

        /// <summary>
        /// 对 MonoBehaviour 所在 GameObject 上的 CapsuleCollider.height 做 Tween。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour（自动查找其 GameObject 上的 CapsuleCollider）。</param>
        /// <param name="from">起始高度。</param>
        /// <param name="to">目标高度。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        /// <returns>驱动该 Tween 的 Ani 句柄。</returns>
        public static Ani DOHeight(this MonoBehaviour mb, float from, float to, float time = 1f) =>
            mb.gameObject.DOHeight(from, to, time);

#endregion
    }

    /// <summary>
    /// 轴向约束。
    /// 用于限制旋转只作用于指定轴，其余轴保持当前值。
    /// </summary>
    [Flags]
    public enum AxisLock
    {
        /// <summary>
        /// 不锁定任何轴，完整应用旋转结果。
        /// </summary>
        None = 0,

        /// <summary>
        /// 锁定 X 轴，只让 Y、Z 参与旋转。
        /// </summary>
        X = 1,

        /// <summary>
        /// 锁定 Y 轴，只让 X、Z 参与旋转。
        /// </summary>
        Y = 2,

        /// <summary>
        /// 锁定 Z 轴，只让 X、Y 参与旋转。
        /// </summary>
        Z = 4,

        /// <summary>
        /// 锁定 X、Y 轴，只让 Z 参与旋转。
        /// </summary>
        XY = X | Y,

        /// <summary>
        /// 锁定 X、Z 轴，只让 Y 参与旋转。
        /// </summary>
        XZ = X | Z,

        /// <summary>
        /// 锁定 Y、Z 轴，只让 X 参与旋转。
        /// </summary>
        YZ = Y | Z,

        /// <summary>
        /// 锁定全部轴，不产生旋转。
        /// </summary>
        XYZ = X | Y | Z,
    }

    /// <summary>
    /// 本地坐标系的基轴，用于沿本地轴移动/旋转等。
    /// </summary>
    public enum LocalAxis
    {
        /// <summary>本地上方向（+Y）。</summary>
        Up,

        /// <summary>本地右方向（+X）。</summary>
        Right,

        /// <summary>本地前方向（+Z）。</summary>
        Forward,
    }
}