using UnityEngine;

namespace EasyAniLib
{
    // 在指定角度之间对称的旋转一个物体，就是 Rotate + YoyoLoop：
    partial struct Ani
    {
#region Rotate360

        /// <summary>
        /// 绕指定轴旋转指定圈数。
        /// 本质是 RotateEulerBy(360°) + LoopLast。
        /// </summary>
        /// <param name="axis">旋转轴。默认 Z。</param>
        /// <param name="rounds">圈数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。</param>
        public Ani Rotate360(Axis axis = Axis.Z, int rounds = -1, Ease ease = Ease.Linear) => RotateEulerBy(Preset.Get360Euler(axis)).EaseMode(ease).LoopLast(rounds);

#endregion

#region RotateSeamless

        /// <summary>
        /// 无缝旋转：每轮按 offset 旋转，并通过 ResetOnStage 在每轮开始时重置起点，
        /// 从而让旋转看起来是连续的。
        /// </summary>
        /// <param name="offset">每轮的旋转偏移量（欧拉角）。</param>
        /// <param name="rounds">轮数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。默认 Linear。</param>
        /// <param name="euler">是否使用欧拉角旋转？默认为 true，false 则使用四元数插值。</param>
        public Ani RotateSeamless(Vector3 offset, int rounds = -1, Ease ease = Ease.Linear, bool euler = true) => (euler ? RotateEulerBy(offset) : RotateBy(offset)).EaseMode(ease).ResetOnStage().LoopLast(rounds);

        /// <summary>
        /// 无缝旋转：每轮按 offset 旋转，并通过 ResetOnStage 在每轮开始时重置起点，
        /// 从而让旋转看起来是连续的。Vector3 的重载版本：
        /// </summary>
        public Ani RotateSeamless(float x = 0, float y = 0, float z = 0, int rounds = -1, Ease ease = Ease.Linear, bool euler = true) => RotateSeamless(new Vector3(x, y, z), rounds, ease, euler);

#endregion

#region Swing

        /// <summary>
        /// 旋转摇摆预设：以 <paramref name="offset"/> 为每轮旋转偏移量，
        /// 先做一次 <c>RotateBy</c>，再由 <see cref="Swing"/> 驱动来回摇摆。
        /// </summary>
        /// <param name="offset">每轮旋转偏移量（相对量，不是绝对欧拉角）。</param>
        /// <param name="from">起始欧拉角。null 表示从当前值开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        /// <remarks>
        /// 等价于 <c>RotateBy(offset).From(from).Swing(times)</c>。
        /// 注意 <paramref name="offset"/> 是偏移量语义，不是目标欧拉角；
        /// 需要绝对角度请用其他 Rotate 系列 API。
        /// </remarks>
        public Ani RotateSwing(Vector3 offset, Vector3? from = null, int times = -1)
            => RotateBy(offset).From(from).Swing(times);

        /// <summary>
        /// 旋转摇摆预设（xyz 分量版）：转调 <see cref="RotateSwing(Vector3, Vector3?, int)"/>。
        /// </summary>
        /// <param name="x">每轮旋转偏移量 X（相对量，不是绝对欧拉角）。默认 0。</param>
        /// <param name="y">每轮旋转偏移量 Y（相对量，不是绝对欧拉角）。默认 0。</param>
        /// <param name="z">每轮旋转偏移量 Z（相对量，不是绝对欧拉角）。默认 0。</param>
        /// <param name="from">起始欧拉角。null 表示从当前值开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        public Ani RotateSwing(float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1)
            => RotateSwing(new Vector3(x, y, z), from, times);

        /// <summary>
        /// 位移摇摆预设：以 <paramref name="offset"/> 为每轮位移偏移量，
        /// 先做一次 <c>MoveBy</c>，再由 <see cref="Swing"/> 驱动来回摇摆。
        /// </summary>
        /// <param name="offset">每轮位移偏移量（相对量）。</param>
        /// <param name="from">起始位置。null 表示从当前位置开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        /// <remarks>
        /// 等价于 <c>MoveBy(offset).From(from).Swing(times)</c>。
        /// 与 <see cref="RotateSwing(Vector3, Vector3?, int)"/> 一样，传入的是偏移量，不是目标位置。
        /// </remarks>
        public Ani MoveSwing(Vector3 offset, Vector3? from = null, int times = -1)
            => MoveBy(offset).From(from).Swing(times);

        /// <summary>
        /// 位移摇摆预设（xyz 分量版）：转调 <see cref="MoveSwing(Vector3, Vector3?, int)"/>。
        /// </summary>
        /// <param name="x">每轮位移偏移量 X（相对量）。默认 0。</param>
        /// <param name="y">每轮位移偏移量 Y（相对量）。默认 0。</param>
        /// <param name="z">每轮位移偏移量 Z（相对量）。默认 0。</param>
        /// <param name="from">起始位置。null 表示从当前位置开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        public Ani MoveSwing(float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1)
            => MoveSwing(new Vector3(x, y, z), from, times);

        /// <summary>
        /// 让当前 Tween 来回摇摆（像手臂一样往复），内部只用一个阶段实现。
        /// </summary>
        /// <param name="times">
        /// 完整摇摆次数。一次完整摇摆 = 去 + 回 + 反向去 + 反向回（共 4 个 Yoyo 半周期）；
        /// 内部会换算成 <c>LoopYoyo(times * 4)</c>。 -1 表示无限循环。默认 -1。
        /// </param>
        /// <remarks>
        /// <para>
        /// <b>用法</b>：这是一个“辅助”配置，必须先有一个 Tween 作为载体，例如
        /// <c>RotateBy(...)</c> / <c>MoveBy(...)</c>，再链式调用 <c>Swing()</c>。
        /// 单独调用 <c>Swing()</c> 没有动画内容可摇摆。
        /// </para>
        /// <para>
        /// <b>实现</b>：内部把 <paramref name="times"/> 乘以 2 后传给 <c>LoopYoyo</c>，
        /// <c>LoopYoyo</c> 再乘以 2，就是乘以 4 总共，并用 <c>OnStageCompleteAndSet</c>
        /// 在每轮完成时切换配置——偶数轮开启 <c>ResetOnStage</c> 并反转 <c>ReverseBy</c>
        /// 方向，奇数轮关闭 <c>ResetOnStage</c>，从而只用一个阶段完成「正向 → Yoyo 回 →
        /// 反向 → Yoyo 回」的完整摇摆。
        /// </para>
        /// </remarks>
        public Ani Swing(int times = -1) => cantCompile ? LogCantCompile(nameof(Swing)) : SwingImpl(times == -1 ? -1 : times << 1);

#endregion
    }

    partial class Preset
    {
#region Rotate360

        /// <summary>
        /// 绕 X 轴转一圈的欧拉角。
        /// </summary>
        public static Vector3 X360Euler = new(360, 0, 0);

        /// <summary>
        /// 绕 Y 轴转一圈的欧拉角。
        /// </summary>
        public static Vector3 Y360Euler = new(0, 360, 0);

        /// <summary>
        /// 绕 Z 轴转一圈的欧拉角。
        /// </summary>
        public static Vector3 Z360Euler = new(0, 0, 360);

        /// <summary>
        /// 绕 X 轴反向转一圈的欧拉角。
        /// </summary>
        public static Vector3 NegX360Euler = new(-360, 0, 0);

        /// <summary>
        /// 绕 Y 轴反向转一圈的欧拉角。
        /// </summary>
        public static Vector3 NegY360Euler = new(0, -360, 0);

        /// <summary>
        /// 绕 Z 轴反向转一圈的欧拉角。
        /// </summary>
        public static Vector3 NegZ360Euler = new(0, 0, -360);

        /// <summary>
        /// 根据轴获得转一圈的欧拉角。
        /// </summary>
        /// <param name="axis">旋转轴。</param>
        public static Vector3 Get360Euler(Axis axis) => axis switch
        {
            Axis.X => X360Euler,
            Axis.Y => Y360Euler,
            Axis.Z => Z360Euler,
            Axis.NegX => NegX360Euler,
            Axis.NegY => NegY360Euler,
            Axis.NegZ => NegZ360Euler,
            _ => default
        };

        /// <summary>
        /// 自动播放的 GameObject Rotate360 预设。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="axis">旋转轴。默认 Z。</param>
        /// <param name="rounds">圈数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotate360(this GameObject go, Axis axis = Axis.Z, int rounds = -1, Ease ease = Ease.Linear, float time = 1)
            => Ani.TweenSet(time, go).Rotate360(axis, rounds, ease).PlayTweenLike();

        /// <summary>
        /// 自动播放的 MonoBehaviour Rotate360 预设。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="axis">旋转轴。默认 Z。</param>
        /// <param name="rounds">圈数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotate360(this MonoBehaviour mb, Axis axis = Axis.Z, int rounds = -1, Ease ease = Ease.Linear, float time = 1)
            => mb.gameObject.DORotate360(axis, rounds, ease, time);

        /// <summary>
        /// 自动播放的 Transform Rotate360 预设。
        /// </summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="axis">旋转轴。默认 Z。</param>
        /// <param name="rounds">圈数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotate360(this Transform ts, Axis axis = Axis.Z, int rounds = -1, Ease ease = Ease.Linear, float time = 1)
            => ts.gameObject.DORotate360(axis, rounds, ease, time);

#endregion

#region RotateSeamless

        /// <summary>自动播放的 GameObject 无缝旋转预设（xyz 分量版）。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">每轮旋转偏移量 X。</param>
        /// <param name="y">每轮旋转偏移量 Y。</param>
        /// <param name="z">每轮旋转偏移量 Z。</param>
        /// <param name="rounds">轮数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。默认 Linear。</param>
        /// <param name="euler">是否使用欧拉角旋转。默认 true；false 则使用四元数插值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateSeamless(this GameObject go, float x = 0, float y = 0, float z = 0, int rounds = -1, Ease ease = Ease.Linear, bool euler = true, float time = 1)
            => Ani.TweenSet(time, go).RotateSeamless(new Vector3(x, y, z), rounds, ease, euler).PlayTweenLike();

        /// <summary>自动播放的 GameObject 无缝旋转预设。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">每轮的旋转偏移量（欧拉角）。</param>
        /// <param name="rounds">轮数。-1 表示无限循环。默认 -1。</param>
        /// <param name="ease">缓动类型。默认 Linear。</param>
        /// <param name="euler">是否使用欧拉角旋转。默认 true；false 则使用四元数插值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateSeamless(this GameObject go, Vector3 offset, int rounds = -1, Ease ease = Ease.Linear, bool euler = true, float time = 1)
            => Ani.TweenSet(time, go).RotateSeamless(offset, rounds, ease, euler).PlayTweenLike();

        /// <summary>自动播放的 MonoBehaviour 无缝旋转预设（xyz 分量版）。</summary>
        public static Ani DORotateSeamless(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, int rounds = -1, Ease ease = Ease.Linear, bool euler = true, float time = 1)
            => mb.gameObject.DORotateSeamless(x, y, z, rounds, ease, euler, time);

        /// <summary>自动播放的 MonoBehaviour 无缝旋转预设。</summary>
        public static Ani DORotateSeamless(this MonoBehaviour mb, Vector3 offset, int rounds = -1, Ease ease = Ease.Linear, bool euler = true, float time = 1)
            => mb.gameObject.DORotateSeamless(offset, rounds, ease, euler, time);

        /// <summary>自动播放的 Transform 无缝旋转预设（xyz 分量版）。</summary>
        public static Ani DORotateSeamless(this Transform ts, float x = 0, float y = 0, float z = 0, int rounds = -1, Ease ease = Ease.Linear, bool euler = true, float time = 1)
            => ts.gameObject.DORotateSeamless(x, y, z, rounds, ease, euler, time);

        /// <summary>自动播放的 Transform 无缝旋转预设。</summary>
        public static Ani DORotateSeamless(this Transform ts, Vector3 offset, int rounds = -1, Ease ease = Ease.Linear, bool euler = true, float time = 1)
            => ts.gameObject.DORotateSeamless(offset, rounds, ease, euler, time);

#endregion

#region Swing

        /// <summary>
        /// 自动播放的旋转摇摆预设。以 <paramref name="x"/> / <paramref name="y"/> / <paramref name="z"/>
        /// 为每轮旋转偏移量，先做一次 <c>RotateBy</c>，再由 <c>Swing</c> 驱动来回摇摆。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">每轮旋转偏移量 X（相对量，不是绝对欧拉角）。默认 0。</param>
        /// <param name="y">每轮旋转偏移量 Y（相对量，不是绝对欧拉角）。默认 0。</param>
        /// <param name="z">每轮旋转偏移量 Z（相对量，不是绝对欧拉角）。默认 0。</param>
        /// <param name="from">起始欧拉角。null 表示从当前值开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateSwing(this GameObject go, float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1, float time = 1)
            => Ani.TweenSet(time, go).RotateSwing(new Vector3(x, y, z), from, times).PlayTweenLike();

        /// <summary>
        /// 自动播放的旋转摇摆预设（Vector3 偏移版）。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">每轮旋转偏移量（相对量，不是绝对欧拉角）。</param>
        /// <param name="from">起始欧拉角。null 表示从当前值开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DORotateSwing(this GameObject go, Vector3 offset, Vector3? from = null, int times = -1, float time = 1)
            => Ani.TweenSet(time, go).RotateSwing(offset, from, times).PlayTweenLike();

        /// <summary>自动播放的旋转摇摆预设。</summary>
        public static Ani DORotateSwing(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1, float time = 1)
            => mb.gameObject.DORotateSwing(x, y, z, from, times, time);

        /// <summary>自动播放的旋转摇摆预设（Vector3 偏移版）。</summary>
        public static Ani DORotateSwing(this MonoBehaviour mb, Vector3 offset, Vector3? from = null, int times = -1, float time = 1)
            => mb.gameObject.DORotateSwing(offset, from, times, time);

        /// <summary>自动播放的旋转摇摆预设。</summary>
        public static Ani DORotateSwing(this Transform ts, float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1, float time = 1)
            => ts.gameObject.DORotateSwing(x, y, z, from, times, time);

        /// <summary>自动播放的旋转摇摆预设（Vector3 偏移版）。</summary>
        public static Ani DORotateSwing(this Transform ts, Vector3 offset, Vector3? from = null, int times = -1, float time = 1)
            => ts.gameObject.DORotateSwing(offset, from, times, time);

        /// <summary>
        /// 自动播放的位移摇摆预设。以 <paramref name="x"/> / <paramref name="y"/> / <paramref name="z"/>
        /// 为每轮位移偏移量，先做一次 <c>MoveBy</c>，再由 <c>Swing</c> 驱动来回摇摆。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="x">每轮位移偏移量 X（相对量）。默认 0。</param>
        /// <param name="y">每轮位移偏移量 Y（相对量）。默认 0。</param>
        /// <param name="z">每轮位移偏移量 Z（相对量）。默认 0。</param>
        /// <param name="from">起始位置。null 表示从当前位置开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveSwing(this GameObject go, float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1, float time = 1)
            => Ani.TweenSet(time, go).MoveSwing(new Vector3(x, y, z), from, times).PlayTweenLike();

        /// <summary>
        /// 自动播放的位移摇摆预设（Vector3 偏移版）。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="offset">每轮位移偏移量（相对量）。</param>
        /// <param name="from">起始位置。null 表示从当前位置开始。</param>
        /// <param name="times">
        /// 完整摇摆次数（一次完整摇摆 = 去 + 回 + 反向去 + 反向回，共 4 个 Yoyo 半周期）。
        /// -1 表示无限循环。默认 -1。
        /// </param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOMoveSwing(this GameObject go, Vector3 offset, Vector3? from = null, int times = -1, float time = 1)
            => Ani.TweenSet(time, go).MoveSwing(offset, from, times).PlayTweenLike();

        /// <summary>自动播放的位移摇摆预设。</summary>
        public static Ani DOMoveSwing(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1, float time = 1)
            => mb.gameObject.DOMoveSwing(x, y, z, from, times, time);

        /// <summary>自动播放的位移摇摆预设（Vector3 偏移版）。</summary>
        public static Ani DOMoveSwing(this MonoBehaviour mb, Vector3 offset, Vector3? from = null, int times = -1, float time = 1)
            => mb.gameObject.DOMoveSwing(offset, from, times, time);

        /// <summary>自动播放的位移摇摆预设。</summary>
        public static Ani DOMoveSwing(this Transform ts, float x = 0, float y = 0, float z = 0, Vector3? from = null, int times = -1, float time = 1)
            => ts.gameObject.DOMoveSwing(x, y, z, from, times, time);

        /// <summary>自动播放的位移摇摆预设（Vector3 偏移版）。</summary>
        public static Ani DOMoveSwing(this Transform ts, Vector3 offset, Vector3? from = null, int times = -1, float time = 1)
            => ts.gameObject.DOMoveSwing(offset, from, times, time);

#endregion

    }

    /// <summary>
    /// 指定对应轴进行操作。
    /// </summary>
    public enum Axis
    {
        X,
        Y,
        Z,
        NegX,
        NegY,
        NegZ,
    }
}