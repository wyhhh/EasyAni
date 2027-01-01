using System;
using UnityEngine;
using UnityEngine.UI;
#if EASYANI_TMP
using TMPro;
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
        // 所谓Standard开头的，就是全部的Tween都可以使用的标准选项：

#region Standard_Id

        // 见C#文件Public/Ani/Configs.cs/Options_Id

#endregion

#region Standard_Ease

// ========== 万能入口 ==========
        /// <summary>
        /// 直接设置指定 Tween 下标的缓动类型。
        /// </summary>
        /// <param name="ease">缓动类型。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="overshoot">过冲量。默认 1.70158f。</param>
        /// <param name="amplitude">振幅。默认 1f。</param>
        /// <param name="period">周期。默认 0.3f。</param>
        public Ani EaseMode(Ease ease, TweenRef tween = default, float overshoot = 1.70158f,
            float amplitude = 1f, float period = 0.3f) => cantCompile ? LogCantCompile(nameof(EaseMode)) : GeneralEaseMode(tween, ease, overshoot, amplitude, period);

        // ========== 无参基础缓动 ==========
        /// <summary>
        /// 设置缓动为 Linear。
        /// </summary>
        public Ani EaseLinear(TweenRef tween = default) => BasicEase(Ease.Linear, tween, nameof(EaseLinear));

        /// <summary>
        /// 设置缓动为 InQuad。
        /// </summary>
        public Ani EaseInQuad(TweenRef tween = default) => BasicEase(Ease.InQuad, tween, nameof(EaseInQuad));

        /// <summary>
        /// 设置缓动为 OutQuad。
        /// </summary>
        public Ani EaseOutQuad(TweenRef tween = default) => BasicEase(Ease.OutQuad, tween, nameof(EaseOutQuad));

        /// <summary>
        /// 设置缓动为 InOutQuad。
        /// </summary>
        public Ani EaseInOutQuad(TweenRef tween = default) => BasicEase(Ease.InOutQuad, tween, nameof(EaseInOutQuad));

        /// <summary>
        /// 设置缓动为 InCubic。
        /// </summary>
        public Ani EaseInCubic(TweenRef tween = default) => BasicEase(Ease.InCubic, tween, nameof(EaseInCubic));

        /// <summary>
        /// 设置缓动为 OutCubic。
        /// </summary>
        public Ani EaseOutCubic(TweenRef tween = default) => BasicEase(Ease.OutCubic, tween, nameof(EaseOutCubic));

        /// <summary>
        /// 设置缓动为 InOutCubic。
        /// </summary>
        public Ani EaseInOutCubic(TweenRef tween = default) => BasicEase(Ease.InOutCubic, tween, nameof(EaseInOutCubic));

        /// <summary>
        /// 设置缓动为 InQuart。
        /// </summary>
        public Ani EaseInQuart(TweenRef tween = default) => BasicEase(Ease.InQuart, tween, nameof(EaseInQuart));

        /// <summary>
        /// 设置缓动为 OutQuart。
        /// </summary>
        public Ani EaseOutQuart(TweenRef tween = default) => BasicEase(Ease.OutQuart, tween, nameof(EaseOutQuart));

        /// <summary>
        /// 设置缓动为 InOutQuart。
        /// </summary>
        public Ani EaseInOutQuart(TweenRef tween = default) => BasicEase(Ease.InOutQuart, tween, nameof(EaseInOutQuart));

        /// <summary>
        /// 设置缓动为 InQuint。
        /// </summary>
        public Ani EaseInQuint(TweenRef tween = default) => BasicEase(Ease.InQuint, tween, nameof(EaseInQuint));

        /// <summary>
        /// 设置缓动为 OutQuint。
        /// </summary>
        public Ani EaseOutQuint(TweenRef tween = default) => BasicEase(Ease.OutQuint, tween, nameof(EaseOutQuint));

        /// <summary>
        /// 设置缓动为 InOutQuint。
        /// </summary>
        public Ani EaseInOutQuint(TweenRef tween = default) => BasicEase(Ease.InOutQuint, tween, nameof(EaseInOutQuint));

        /// <summary>
        /// 设置缓动为 InSine。
        /// </summary>
        public Ani EaseInSine(TweenRef tween = default) => BasicEase(Ease.InSine, tween, nameof(EaseInSine));

        /// <summary>
        /// 设置缓动为 OutSine。
        /// </summary>
        public Ani EaseOutSine(TweenRef tween = default) => BasicEase(Ease.OutSine, tween, nameof(EaseOutSine));

        /// <summary>
        /// 设置缓动为 InOutSine。
        /// </summary>
        public Ani EaseInOutSine(TweenRef tween = default) => BasicEase(Ease.InOutSine, tween, nameof(EaseInOutSine));

        /// <summary>
        /// 设置缓动为 InExpo。
        /// </summary>
        public Ani EaseInExpo(TweenRef tween = default) => BasicEase(Ease.InExpo, tween, nameof(EaseInExpo));

        /// <summary>
        /// 设置缓动为 OutExpo。
        /// </summary>
        public Ani EaseOutExpo(TweenRef tween = default) => BasicEase(Ease.OutExpo, tween, nameof(EaseOutExpo));

        /// <summary>
        /// 设置缓动为 InOutExpo。
        /// </summary>
        public Ani EaseInOutExpo(TweenRef tween = default) => BasicEase(Ease.InOutExpo, tween, nameof(EaseInOutExpo));

        /// <summary>
        /// 设置缓动为 InCirc。
        /// </summary>
        public Ani EaseInCirc(TweenRef tween = default) => BasicEase(Ease.InCirc, tween, nameof(EaseInCirc));

        /// <summary>
        /// 设置缓动为 OutCirc。
        /// </summary>
        public Ani EaseOutCirc(TweenRef tween = default) => BasicEase(Ease.OutCirc, tween, nameof(EaseOutCirc));

        /// <summary>
        /// 设置缓动为 InOutCirc。
        /// </summary>
        public Ani EaseInOutCirc(TweenRef tween = default) => BasicEase(Ease.InOutCirc, tween, nameof(EaseInOutCirc));

        /// <summary>
        /// 设置缓动为 InBounce。
        /// </summary>
        public Ani EaseInBounce(TweenRef tween = default) => BasicEase(Ease.InBounce, tween, nameof(EaseInBounce));

        /// <summary>
        /// 设置缓动为 OutBounce。
        /// </summary>
        public Ani EaseOutBounce(TweenRef tween = default) => BasicEase(Ease.OutBounce, tween, nameof(EaseOutBounce));

        /// <summary>
        /// 设置缓动为 InOutBounce。
        /// </summary>
        public Ani EaseInOutBounce(TweenRef tween = default) => BasicEase(Ease.InOutBounce, tween, nameof(EaseInOutBounce));

        // ========== Back 系列（有参，保持独立） ==========
        /// <summary>
        /// 设置缓动为 InBack。
        /// </summary>
        public Ani EaseInBack(float overshoot = 1.70158f, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseInBack)) : EaseInBackImpl(overshoot, tween);

        /// <summary>
        /// 设置缓动为 OutBack。
        /// </summary>
        public Ani EaseOutBack(float overshoot = 1.70158f, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseOutBack)) : EaseOutBackImpl(overshoot, tween);

        /// <summary>
        /// 设置缓动为 InOutBack。
        /// </summary>
        public Ani EaseInOutBack(float overshoot = 1.70158f, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseInOutBack)) : EaseInOutBackImpl(overshoot, tween);

        // ========== Elastic 系列（有参，保持独立） ==========
        /// <summary>
        /// 设置缓动为 InElastic。
        /// </summary>
        public Ani EaseInElastic(float amplitude = 1f, float period = 0.3f, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseInElastic)) : EaseInElasticImpl(amplitude, period, tween);

        /// <summary>
        /// 设置缓动为 OutElastic。
        /// </summary>
        public Ani EaseOutElastic(float amplitude = 1f, float period = 0.3f, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseOutElastic)) : EaseOutElasticImpl(amplitude, period, tween);

        /// <summary>
        /// 设置缓动为 InOutElastic。
        /// </summary>
        public Ani EaseInOutElastic(float amplitude = 1f, float period = 0.3f, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseInOutElastic)) : EaseInOutElasticImpl(amplitude, period, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的自定义缓动函数。随时可用。
        /// </summary>
        /// <param name="fn">缓动函数。</param>
        /// <param name="arg">回调参数。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani EaseFn<T>(EaseAction<T> fn, T arg, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseFn)) : EaseFnAndSet(EaseCb.From(fn, arg, nameof(EaseFn)), tween);

        /// <summary>
        /// EaseFn 的 object 参数版：
        /// </summary>
        public Ani EaseFn(EaseAction fn, TweenRef tween = default, object arg = null) => cantCompile ? LogCantCompile(nameof(EaseFn)) : EaseFnAndSet(EaseCb.From(fn, arg, nameof(EaseFn)), tween);

        /// <summary>
        /// 清除指定 Tween 下标的自定义缓动函数，即设为 null。随时可设置。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearEaseFn(TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(ClearEaseFn)) : EaseFnAndSet(EaseCb.From(null, null, null), tween);

        /// <summary>
        /// 直接指定 Tween 下标的 Ease 为 AnimationCurve。
        /// </summary>
        /// <param name="curve">动画曲线。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani EaseCurve(AnimationCurve curve, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(EaseCurve)) : EaseCurveImpl(curve, tween);

        /// <summary>
        /// 清除指定 Tween 下标的 EaseCurve，即设为 null。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearEaseCurve(TweenRef tween = default) => EaseCurve(null, tween);

#endregion

#region Standard_Cycle

        /// <summary>
        /// 直接设置指定 Tween 下标的 Cycle 模式。
        /// </summary>
        /// <param name="mode">Cycle 模式。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani Cycle(CycleMode mode, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Cycle)) : CycleAndSet(tween, mode);

        // ========== 具体模式 ==========
        /// <summary>
        /// 设置 Cycle 模式为 Restart。
        /// </summary>
        public Ani CycleRestart(TweenRef tween = default) => Cycle(CycleMode.Restart, tween);

        /// <summary>
        /// 设置 Cycle 模式为 Increase。
        /// </summary>
        public Ani CycleIncrease(TweenRef tween = default) => Cycle(CycleMode.Increase, tween);

        /// <summary>
        /// 设置 Cycle 模式为 Rewind。
        /// </summary>
        public Ani CycleRewind(TweenRef tween = default) => Cycle(CycleMode.Rewind, tween);

        /// <summary>
        /// 设置 Cycle 模式为 Mirror。
        /// </summary>
        public Ani CycleMirror(TweenRef tween = default) => Cycle(CycleMode.Mirror, tween);

        /// <summary>
        /// 设置 Cycle 模式为 Yoyo。
        /// </summary>
        public Ani CycleYoyo(TweenRef tween = default) => Cycle(CycleMode.Yoyo, tween);

        /// <summary>
        /// 设置 Cycle 模式为 YoyoRev。
        /// </summary>
        public Ani CycleYoyoRev(TweenRef tween = default) => Cycle(CycleMode.YoyoRev, tween);

        /// <summary>
        /// 设置 Cycle 模式为 RewindRev。
        /// </summary>
        public Ani CycleRewindRev(TweenRef tween = default) => Cycle(CycleMode.RewindRev, tween);

        /// <summary>
        /// 设置 Cycle 模式为 MirrorRev。
        /// </summary>
        public Ani CycleMirrorRev(TweenRef tween = default) => Cycle(CycleMode.MirrorRev, tween);

        /// <summary>
        /// 设置 Cycle 模式为 YoyoBoth。
        /// </summary>
        public Ani CycleYoyoBoth(TweenRef tween = default) => Cycle(CycleMode.YoyoBoth, tween);

        /// <summary>
        /// 设置 Cycle 模式为 CrossRev。
        /// </summary>
        public Ani CycleCrossRev(TweenRef tween = default) => Cycle(CycleMode.CrossRev, tween);

        /// <summary>
        /// 设置 Cycle 模式为 CrossMirror。
        /// </summary>
        public Ani CycleCrossMirror(TweenRef tween = default) => Cycle(CycleMode.CrossMirror, tween);

        /// <summary>
        /// 设置 Cycle 模式为 CrossYoyo。
        /// </summary>
        public Ani CycleCrossYoyo(TweenRef tween = default) => Cycle(CycleMode.CrossYoyo, tween);

        /// <summary>
        /// 设置 Cycle 模式为 MirrorYoyo。
        /// </summary>
        public Ani CycleMirrorYoyo(TweenRef tween = default) => Cycle(CycleMode.MirrorYoyo, tween);

        /// <summary>
        /// 设置 Cycle 模式为 RewindBoth。
        /// </summary>
        public Ani CycleRewindBoth(TweenRef tween = default) => Cycle(CycleMode.RewindBoth, tween);

        /// <summary>
        /// 设置 Cycle 模式为 RewindMirror。
        /// </summary>
        public Ani CycleRewindMirror(TweenRef tween = default) => Cycle(CycleMode.RewindMirror, tween);

        /// <summary>
        /// 设置 Cycle 模式为 MirrorRewind。
        /// </summary>
        public Ani CycleMirrorRewind(TweenRef tween = default) => Cycle(CycleMode.MirrorRewind, tween);

        /// <summary>
        /// 设置 Cycle 模式为 MirrorBoth。
        /// </summary>
        public Ani CycleMirrorBoth(TweenRef tween = default) => Cycle(CycleMode.MirrorBoth, tween);

        /// <summary>
        /// 直接使用 bool 设置指定 Tween 下标的自定义 Cycle 模式。
        /// </summary>
        /// <param name="oddEaseRev">奇数轮 Ease 是否反向。</param>
        /// <param name="evenEaseRev">偶数轮 Ease 是否反向。</param>
        /// <param name="oddTweenRev">奇数轮 Tween 是否反向。</param>
        /// <param name="evenTweenRev">偶数轮 Tween 是否反向。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani CycleCustom(bool oddEaseRev = false, bool evenEaseRev = false, bool oddTweenRev = false, bool evenTweenRev = false
            , TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(CycleCustom)) : CycleCustomAndSet(tween, oddEaseRev, evenEaseRev, oddTweenRev, evenTweenRev);

#endregion

#region Dir

        /// <summary>
        /// 直接设置指定 Tween 下标的文本方向。
        /// 在使用 Raw 动态切换时，注意可能会错乱文本。
        /// </summary>
        /// <param name="dir">文本方向。默认 <see cref="TextDir.Backward"/>。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani Dir(TextDir dir, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Dir)) : DirOrToggleDirAndSet(dir == TextDir.Backward, tween, false, nameof(Dir));

        /// <summary>
        /// 设置文本方向为正向。
        /// </summary>
        public Ani DirForward(TweenRef tween = default) => Dir(TextDir.Forward, tween);

        /// <summary>
        /// 设置文本方向为反向。
        /// </summary>
        public Ani DirBackward(TweenRef tween = default) => Dir(TextDir.Forward, tween);

        /// <summary>
        /// 动态切换对应 TextAdd/TextSub 和 CustomStrAdd/CustomStrSub 的方向。
        /// </summary>
        /// <param name="tween">Tween 下标。-1 代表当前 Tween。</param>
        public Ani ToggleDir(TweenRef tween = default) => isExpired ? LogExpired(nameof(ToggleDir)) : DirOrToggleDirAndSet(false, tween, true, nameof(ToggleDir));

#endregion

#region Format

        /// <summary>
        /// 直接设置指定 Tween 下标的 Format 和 Provider。
        /// </summary>
        /// <param name="format">格式化字符串。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="provider">格式化提供器。默认 null。</param>
        public Ani Format(string format, TweenRef tween = default, IFormatProvider provider = null) => cantCompile ? LogCantCompile(nameof(Format)) : FormatAndSet(format, provider, tween);

#endregion

#region Local

        /// <summary>
        /// 直接设置指定 Tween 下标为 Local 模式。随时可用。
        /// </summary>
        /// <param name="local">是否使用 Local 模式。默认 <c>true</c>。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani Local(bool local = true, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Local)) : LocalAndSet(local, tween);

#endregion

#region Slerp

        /// <summary>
        /// 直接设置指定 Tween 下标是否开启球面插值。
        /// </summary>
        /// <param name="slerp">是否开启球面插值。默认 <c>true</c>。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani Slerp(bool slerp = true, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Slerp)) : SlerpAndSet(slerp, tween);

#endregion

#region Space

        /// <summary>
        /// 直接设置指定 Tween 下标的坐标系。
        /// </summary>
        /// <param name="space">坐标系类型。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani Space(SpaceType space, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Space)) : SpaceAndSet(space == SpaceType.Self, tween);

        /// <summary>
        /// 设置坐标系为世界空间。
        /// </summary>
        public Ani SpaceWorld(TweenRef tween = default) => Space(SpaceType.World, tween);

        /// <summary>
        /// 设置坐标系为局部空间。
        /// </summary>
        public Ani SpaceSelf(TweenRef tween = default) => Space(SpaceType.Self, tween);

#endregion

#region ReverseBy

        /// <summary>
        /// 翻转指定 <c>xxxBy</c>（相对/偏移）Tween 的偏移符号，实现运行时反向运动。
        /// <para/>
        /// <c>reverse = true</c> 时偏移量按 <c>-toOrOffset</c> 计算（+ ↔ -），<c>false</c> 恢复原方向。
        /// 配合 <see cref="ResetOnStage"/> 可实现"每轮从当前位置再加一次偏移"的单方向持续运动。
        /// <para/>
        /// 仅对设置过 <c>offset</c> 的 Tween（<c>MoveBy</c> / <c>ScaleBy</c> / <c>RotateBy</c> / <c>ColorBy</c> / <c>AlphaBy</c> 等）有效；
        /// 未设 offset 时只记录值、不产生效果，并打 Warning。对不支持的 Tween 类型抛异常。
        /// <para/>
        /// 注意：这不是"反转 Tween"（<c>t → 1-t</c>），而是"翻转偏移的正负号"。
        /// </summary>
        /// <param name="negative">是否翻转偏移方向。默认 <c>true</c>。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="stage">阶段引用。支持 int 下标、string ID；default 表示当前 Ani 的绑定阶段，-1 或 null 表示最后一个阶段，或通过 <see cref="StageRef.cur"/> 去访问当前正在运行的阶段。</param>
        public Ani NegativeBy(bool negative = true, TweenRef tween = default, StageRef stage = default) =>
            isExpired ? LogExpired(nameof(NegativeBy)) : NegativeByAndSet(negative, stage, tween);

        /// <summary>
        /// 当前阶段最后一个 Tween 的偏移是否反向（只写）。
        /// <para/>
        /// 读取时返回该 Tween 的 <c>reverseBy</c>（不支持的 Tween 类型返回 <c>false</c>）；
        /// 写入时等价于调用 <see cref="NegativeBy"/>，作用于当前阶段最后一个 Tween。
        /// </summary>
        public bool negativeBy { get => GetBindStageLastTweenReversBy(); set => NegativeBy(value); }

#endregion

#region ResetOnStage

        /// <summary>
        /// 直接设置指定 Tween 下标是否每轮 Reset from/to 等属性，开启后
        /// 在每次这个阶段更新时都会重置指定的 Tween 初始状态，不同 Tween
        /// 都重置的部分可能不同。比如对于 MoveBy 每次重置能重新获取当前
        /// 位置即from，以实现一种无限 move 而不是固定 from/to 位置的效果：
        /// </summary>
        /// <param name="round">是否每轮重置。默认 <c>true</c>。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ResetOnStage(Round round = Round.Both, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(ResetOnStage)) : ResetOnStageAndSet(round, tween);

#endregion

#region ColorTarget

        /// <summary>
        /// 设置颜色动画的目标组件。注意这个通用接口参数为 Object，可以传递对应 target 的对象。
        /// 如果对象类型不对，那么会报错。还有 Material 必须传递，如果不传递，那么使用对应 GameObject 上的组件。
        /// </summary>
        /// <param name="colorTarget">颜色目标类型。</param>
        /// <param name="target">目标对象。默认 null。</param>
        /// <param name="tween">需要指定的 TweenRef 是？</param>
        public Ani Target(ColorTarget colorTarget, object target = null, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Target)) : ColorTargetAndSet(tween, colorTarget, target);

        /// <summary>
        /// 自动寻找 GameObject 上相关的Color所需组件，如果找不到则报错。
        /// </summary>
        public Ani TargetAuto() => Target(ColorTarget.Auto);

        /// <summary>
        /// 设置目标为 Image。如果没有传入，自动寻找 GameObject 上的。
        /// </summary>
        /// <param name="img">目标 Image。默认 null。</param>
        public Ani TargetImage(Image img = null) => Target(ColorTarget.Image, img);

        /// <summary>
        /// 设置目标为 SpriteRenderer。如果没有传入，自动寻找 GameObject 上的。
        /// </summary>
        /// <param name="sr">目标 SpriteRenderer。默认 null。</param>
        public Ani TargetSprite(SpriteRenderer sr = null) => Target(ColorTarget.Sprite, sr);

        /// <summary>
        /// 设置目标为 Light。如果没有传入，自动寻找 GameObject 上的。
        /// </summary>
        /// <param name="light">目标 Light。默认 null。</param>
        public Ani TargetLight(Light light = null) => Target(ColorTarget.Light, light);

        /// <summary>
        /// 设置目标为 Camera。如果没有传入，自动寻找 GameObject 上的。
        /// </summary>
        /// <param name="camera">目标 Camera。默认 null。</param>
        public Ani TargetCamera(Camera camera = null) => Target(ColorTarget.Camera, camera);

        /// <summary>
        /// 设置目标为 Shadow。如果没有传入，自动寻找 GameObject 上的。
        /// </summary>
        /// <param name="shadow">目标 Shadow。默认 null。</param>
        public Ani TargetShadow(Shadow shadow = null) => Target(ColorTarget.Shadow, shadow);

        /// <summary>
        /// 设置目标为 Graphic。这里注意是找到第一个 Graphic，这是个抽象类。
        /// </summary>
        /// <param name="graphic">目标 Graphic。默认 null。</param>
        public Ani TargetGraphic(Graphic graphic = null) => Target(ColorTarget.Graphic, graphic);

        /// <summary>
        /// 设置目标为 TextMesh。如果没有传入，自动寻找 GameObject 上的。
        /// </summary>
        /// <param name="textMesh">目标 TextMesh。默认 null。</param>
        public Ani TargetTextMesh(TextMesh textMesh = null) => Target(ColorTarget.TextMesh, textMesh);

        /// <summary>
        /// 设置目标为 Material。必须传递。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        public Ani TargetMaterial(Material mat) => Target(ColorTarget.Material, mat);

#endregion

#region AlphaTarget

        /// <summary>
        /// 设置 Alpha 的目标组件。如果 AlphaTarget 为 CanvasGroup，那么 target 也必须为这个类型。
        /// </summary>
        /// <param name="alphaTarget">Alpha 目标类型。</param>
        /// <param name="target">目标对象。</param>
        /// <param name="tween">需要指定的 TweenRef 是？</param>
        public Ani Target(AlphaTarget alphaTarget, object target, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Target)) : TargetAndSet(tween, alphaTarget, target);

        /// <summary>
        /// 设置目标为 CanvasGroup。不过目前不设置也行，因为默认值就是这个。
        /// </summary>
        /// <param name="cg">目标 CanvasGroup。默认 null。</param>
        public Ani TargetCanvasGroup(CanvasGroup cg = null) => Target(AlphaTarget.CanvasGroup, cg);

#endregion

#region TextTarget

        /// <summary>
        /// 设置 Text 的 Target 组件。这个 object 类型的 target 必须根据第一个参数选择对应的类型对象。
        /// </summary>
        /// <param name="textTarget">文本目标类型。</param>
        /// <param name="target">目标对象。默认 null。</param>
        /// <param name="tween">需要指定的 TweenRef 是？</param>
        public Ani Target(TextTarget textTarget, object target = null, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(Target)) : TextTargetAndSet(tween, textTarget, target);

        /// <summary>
        /// 设置目标为 Text。
        /// </summary>
        /// <param name="text">目标 Text。</param>
        public Ani TargetText(Text text) => Target(TextTarget.Text, text);

#if EASYANI_TMP
        /// <summary>
        /// 设置目标为 TMP_Text。只有开启 EASYANI_TMP 才能选择。
        /// </summary>
        /// <param name="tmp">目标 TMP_Text。</param>
        public Ani TargetTMP(TMP_Text tmp = null) => Target(TextTarget.TMP, tmp);
#endif

#endregion

#region From-Vec3Quat

        /// <summary>
        /// 直接设置指定 Tween 下标的 Vec3 From 值。
        /// </summary>
        /// <param name="from">起始 Vector3。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From(Vector3? from, TweenRef tween = default) => !from.HasValue ? this : cantCompile ? LogCantCompile(nameof(From)) : Vec3FromAndSet(from.Value, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 XYZ From 值。
        /// </summary>
        /// <param name="x">起始 X。</param>
        /// <param name="y">起始 Y。</param>
        /// <param name="z">起始 Z。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From(float x, float y, float z, TweenRef tween = default) => From(new Vector3(x, y, z), tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 Quaternion From 值。
        /// </summary>
        /// <param name="from">起始 Quaternion。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From(Quaternion? from, TweenRef tween = default) => !from.HasValue ? this : cantCompile ? LogCantCompile(nameof(From)) : QuatFromAndSet(from.Value, tween);

#endregion

#region From-Color

        /// <summary>
        /// 直接设置指定 Tween 下标的 Color From 值。
        /// </summary>
        /// <param name="from">起始颜色。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From(Color? from, TweenRef tween = default) => !from.HasValue ? this : cantCompile ? LogCantCompile(nameof(From)) : ColorFromAndSet(from.Value, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 RGBA From 值。
        /// </summary>
        /// <param name="r">起始颜色 R。</param>
        /// <param name="g">起始颜色 G。</param>
        /// <param name="b">起始颜色 B。</param>
        /// <param name="a">起始颜色 A。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani FromRGBA(float r = 1, float g = 1, float b = 1, float a = 1, TweenRef tween = default) => From(new Color(r, g, b, a), tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 Fade From 值。
        /// </summary>
        /// <param name="alpha">起始 Alpha。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From(float alpha, TweenRef tween = default) => From(new Color(0, 0, 0, alpha), tween);

#endregion

#region From-TextAddSub

        /// <summary>
        /// 直接设置指定 Tween 下标的 Text From 值。
        /// </summary>
        /// <param name="from">起始字符串。默认 null。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From(string from = null, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(From)) : TextAddSubFromAndSet(from, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 TextSub Getter 版本 From。From 可以写 null，只是没效果。
        /// </summary>
        /// <param name="from">起始字符串 Getter。</param>
        /// <param name="arg">回调的参数。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani From<T>(Getter<T, string> from, T arg, TweenRef tween = default) => cantCompile ? LogCantCompile(nameof(From)) : TextSubFromGetterAndSet(GetterCb<string>.From(from, arg, nameof(From)), tween);

        /// <summary>
        /// From 的 object 参数版：
        /// </summary>
        public Ani From(Getter<string> from, TweenRef tween = default, object arg = null) => cantCompile ? LogCantCompile(nameof(From)) : TextSubFromGetterAndSet(GetterCb<string>.From(from, arg, nameof(From)), tween);

#endregion

#region Snap

        /// <summary>
        /// 直接设置指定 Tween 下标的 double 步长，注意这里使用 double 类型而不是 float
        /// 是为了和下面的重载区分：
        /// 如果是负数 step，可能和正数一样的效果，取决于 mode 和对哪个进行 Snap 操作，
        /// 因为 Round(val/step) * step 已经把符号抵消了。
        /// </summary>
        /// <param name="step">步长。注意这里用 double 是为了区分重载。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(double step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) =>
            cantCompile ? LogCantCompile(nameof(Snap)) : SnapFloatAndSet((float)step, mode, alignEnd, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 Vector3 步长。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(Vector3 step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => cantCompile ? LogCantCompile(nameof(Snap)) : SnapVec3AndSet(step, mode, alignEnd, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 XYZ 步长。
        /// </summary>
        /// <param name="x">步长 X。</param>
        /// <param name="y">步长 Y。</param>
        /// <param name="z">步长 Z。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(float x = 0, float y = 0, float z = 0, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => Snap(new Vector3(x, y, z), tween, mode, alignEnd);

        /// <summary>
        /// 清除指定 Tween 下标的 Snap。如果 idx 为 -1，表明是当前 Ani 的最后一个 Tween。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnap(TweenRef tween = default) => Snap(0, tween);

#endregion

#region SnapVec2

        /// <summary>
        /// 直接设置指定 Tween 下标的 Vector2 Snap 步长。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(Vector2 step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) =>
            cantCompile ? LogCantCompile(nameof(Snap)) : SnapVec2AndSet(step, mode, alignEnd, tween);

        /// <summary>
        /// 清除指定 Tween 下标的 Snap。如果 idx 为 -1，表明是当前 Ani 的最后一个 Tween。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapVec2(TweenRef tween = default) => Snap(new Vector2(0, 0), tween);

#endregion

#region SnapQuat_Vec3

        /// <summary>
        /// 直接设置指定 Tween 下标的 Vec3 Snap，使用统一的 float 步长。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapVec3(float step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => SnapVec3(new Vector3(step, step, step), tween, mode, alignEnd);

        /// <summary>
        /// 直接设置指定 Tween 下标的 Vec3 Snap。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapVec3(Vector3 step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => cantCompile ? LogCantCompile(nameof(SnapVec3)) : SnapQuatVec3AndSet(step, mode, alignEnd, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 XYZ Vec3 Snap。
        /// </summary>
        /// <param name="x">步长 X。</param>
        /// <param name="y">步长 Y。</param>
        /// <param name="z">步长 Z。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapVec3(float x = 0, float y = 0, float z = 0, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => SnapVec3(new Vector3(x, y, z), tween, mode, alignEnd);

        /// <summary>
        /// 清除指定 Tween 下标的 SnapVec3。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapVec3(TweenRef tween = default) => SnapVec3(0, tween);

#endregion

#region SnapVec4

        /// <summary>
        /// 直接设置指定 Tween 下标的 Vector4 Snap 步长。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(Vector4 step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) =>
            cantCompile ? LogCantCompile(nameof(Snap)) : SnapVec4AndSet(step, mode, alignEnd, tween);

        /// <summary>
        /// 清除指定 Tween 下标的 Snap。如果 idx 为 -1，表明是当前 Ani 的最后一个 Tween。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapVec4(TweenRef tween = default) => Snap(new Vector4(0, 0, 0, 0), tween);

#endregion

#region SnapColor

        /// <summary>
        /// 直接设置指定 Tween 下标的 Color Snap 步长。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(Color step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) =>
            cantCompile ? LogCantCompile(nameof(Snap)) : SpanColorAndSet(step, mode, alignEnd, tween);

        /// <summary>
        /// 直接设置指定 Tween 下标的 RGBA Snap 步长。
        /// </summary>
        /// <param name="r">步长 R。</param>
        /// <param name="g">步长 G。</param>
        /// <param name="b">步长 B。</param>
        /// <param name="a">步长 A。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapRGBA(float r = 0, float g = 0, float b = 0, float a = 0, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) =>
            Snap(new Color(r, g, b, a), tween, mode, alignEnd);

        /// <summary>
        /// 清除指定 Tween 下标的 Snap。如果 idx 为 -1，表明是当前 Ani 的最后一个 Tween。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapColor(TweenRef tween = default) => Snap(new Color(0, 0, 0, 0), tween);

#endregion

#region SnapRect

        /// <summary>
        /// 直接设置指定 Tween 下标的 Rect Snap 步长。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani Snap(Rect step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) =>
            cantCompile ? LogCantCompile(nameof(Snap)) : SpanRectAndSet(step, mode, alignEnd, tween);

        /// <summary>
        /// 清除指定 Tween 下标的 Snap。如果 idx 为 -1，表明是当前 Ani 的最后一个 Tween。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapRect(TweenRef tween = default) => Snap(new Rect(0, 0, 0, 0), tween);

#endregion

#region SnapQuat_Angle

        /// <summary>
        /// 直接设置指定 Tween 下标的 Angle Snap。
        /// </summary>
        /// <param name="angle">角度步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapAngle(float angle, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => cantCompile ? LogCantCompile(nameof(SnapAngle)) : SnapAngleAndSet(angle, mode, alignEnd, tween);

        /// <summary>
        /// 清除指定 Tween 下标的 SnapAngle。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapAngle(TweenRef tween = default) => SnapAngle(0, tween);

#endregion

#region SnapQuat_Euler

        /// <summary>
        /// 直接设置指定 Tween 下标的欧拉角 Step。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapEuler(float step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => Snap(step, tween, mode, alignEnd);

        /// <summary>
        /// 直接设置指定 Tween 下标的欧拉角 Step。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapEuler(Vector3 step, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => Snap(step, tween, mode, alignEnd);

        /// <summary>
        /// 直接设置指定 Tween 下标的 XYZ 欧拉角 Step。
        /// </summary>
        /// <param name="x">步长 X。</param>
        /// <param name="y">步长 Y。</param>
        /// <param name="z">步长 Z。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapEuler(float x = 0, float y = 0, float z = 0, TweenRef tween = default, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => Snap(x, y, z, tween, mode, alignEnd);

        /// <summary>
        /// 清除指定 Tween 下标的 SnapEuler。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapEuler(TweenRef tween = default) => SnapEuler(0, tween);

#endregion

#region SnapQuat_Quat

        /// <summary>
        /// 直接设置指定 Tween 下标的 Quat Snap。
        /// </summary>
        /// <param name="step">步长。</param>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        /// <param name="quatSnap">Quat Snap 类型。默认 <see cref="QuatSnap.Vec3"/>。</param>
        /// <param name="mode">Snap 模式。默认 <see cref="SnapMode.ToZero"/>。</param>
        /// <param name="alignEnd">是否对齐最后一帧。默认 <c>true</c>。</param>
        public Ani SnapQuat(float step, TweenRef tween = default, QuatSnap quatSnap = QuatSnap.Vec3, SnapMode mode = SnapMode.ToZero, bool alignEnd = true) => cantCompile ? LogCantCompile(nameof(SnapQuat)) : SnapQuatAndSet(step, quatSnap, mode, alignEnd, tween);

        /// <summary>
        /// 清除指定 Tween 下标的 SnapQuat。这里就是清除任意的，因为不管是什么类型，只要为 0 值那么都会设置 None。
        /// </summary>
        /// <param name="tween">Tween 引用。支持 int 下标、string ID；default、-1 或 null 表示当前阶段的最后一个 Tween。</param>
        public Ani ClearSnapQuat(TweenRef tween = default) => SnapQuat(0, tween);

#endregion
    }

    /// <summary>
    /// 循环重置的轮次模式：控制 Tween 在 Loop 的哪些轮次重新采样 from/to。
    /// </summary>
    public enum Round
    {
        /// <summary>从不重置。</summary>
        None,
        
        /// <summary>每轮都重置（偶数轮、奇数轮都重置）。</summary>
        Both,

        /// <summary>只在奇数轮重置（第 1、3、5… 轮）。</summary>
        Odd,

        /// <summary>只在偶数轮重置（第 2、4、6… 轮）。</summary>
        Even,
    }
}