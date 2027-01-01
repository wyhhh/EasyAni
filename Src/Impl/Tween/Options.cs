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
#region Standard_Ease

        // 就是通用的ease实现，包含含参数的ease：
        Ani GeneralEaseMode(TweenRef tweenRef, Ease ease, float overshoot, float amplitude, float period)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(EaseMode));

            tween.ease = EaseSet.Normal(ease);
            tween.ease.overshoot = overshoot;
            tween.ease.amplitude = amplitude;
            tween.ease.period = period;
            return this;
        }

        Ani EaseInBackImpl(float overshoot, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseInBack)).ease =
                EaseSet.Back(Ease.InBack, overshoot);
            return this;
        }

        Ani EaseOutBackImpl(float overshoot, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseInBack)).ease =
                EaseSet.Back(Ease.OutBack, overshoot);
            return this;
        }

        Ani EaseInOutBackImpl(float overshoot, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseInBack)).ease =
                EaseSet.Back(Ease.InOutBack, overshoot);
            return this;
        }

        Ani EaseInElasticImpl(float amplitude, float period, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseInBack)).ease =
                EaseSet.Elastic(Ease.InElastic, amplitude, period);
            return this;
        }

        Ani EaseOutElasticImpl(float amplitude, float period, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseInBack)).ease =
                EaseSet.Elastic(Ease.OutElastic, amplitude, period);
            return this;
        }

        Ani EaseInOutElasticImpl(float amplitude, float period, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseInBack)).ease =
                EaseSet.Elastic(Ease.InOutElastic, amplitude, period);
            return this;
        }

        // 不包括需要参数的Ease：
        Ani BasicEase(Ease ease, TweenRef tween, string method)
        {
            if (cantCompile) return LogCantCompile(method);

            ToTween_ofBindStage(tween, nameof(EaseMode)).ease = EaseSet.Normal(ease);
            return this;
        }

        Ani EaseFnAndSet(EaseCb fn, TweenRef tween)
        {
            // 对于raw的找到对应tween直接赋值即可：
            ToTween_ofBindStage(tween, nameof(EaseFn)).ease.cb = fn;
            return this;
        }

        Ani EaseCurveImpl(AnimationCurve curve, TweenRef tween)
        {
            ToTween_ofBindStage(tween, nameof(EaseCurve)).ease.curve = curve;

            return this;
        }

#endregion

#region Standard_Cycle

        Ani CycleAndSet(TweenRef tween, CycleMode mode)
        {
            ToTween_ofBindStage(tween, nameof(Cycle))
                .cycle.SetCycle(mode);

#if UNITY_EDITOR
            TextTweenModeWarning(mode);
#endif
            return this;
        }

        void TextTweenModeWarning(CycleMode mode)
        {
            // 这里也要要加上String add & sub类型的提示：
            if (core.lastTweenMethod is TweenType.TextAdd or TweenType.TextSub
                or TweenType.CustomStrAdd or TweenType.CustomStrSub)
                if (mode == CycleMode.Increase)
                    Log.Warning($"当添加 Text 或 String 类型的Tween时，设置 {nameof(CycleMode.Increase)} 模式时受限于文本长度，实际执行时到达上限后将不会再增加或减少文本长度");
            // 以下现在都可以支持了：
            // case CycleMode.Yoyo:
            // case CycleMode.Mirror:
            // case CycleMode.YoyoRev:
            // case CycleMode.MirrorRev:
            // case CycleMode.YoyoBoth:
            // case CycleMode.CrossRev:
            // case CycleMode.CrossMirror:
            // case CycleMode.CrossYoyo:
            // case CycleMode.MirrorYoyo:
            // case CycleMode.RewindMirror:
            // case CycleMode.MirrorRewind:
            // case CycleMode.MirrorBoth:
            //     Log.Warning($"当添加 Text 或 String 类型的Tween时，设置  {mode}  CycleMode与 tween reverse 相关的部分将不作用");
            //     break;
        }

        Ani CycleCustomAndSet(TweenRef tween, bool oddEaseRev, bool evenEaseRev, bool oddTweenRev, bool evenTweenRev)
        {
            // if (methodChain) aniCore.CheckFollowTween(nameof(Cycle));

            ToTween_ofBindStage(tween, nameof(CycleCustom))
                .cycle.SetCustom(oddEaseRev, evenEaseRev, oddTweenRev, evenTweenRev);

#if UNITY_EDITOR
            TextTweenRevCheck(oddTweenRev, evenTweenRev);
#endif
            return this;
        }

        void TextTweenRevCheck(bool oddTweenRev, bool evenTweenRev)
        {
            // 就是说这些tween不支持
            if (core.lastTweenMethod is TweenType.TextAdd or TweenType.TextSub
                && (oddTweenRev || evenTweenRev))
                Log.Warning($"当添加 Text 类型的Tween时，调用  {nameof(CycleCustom)}  选项设置与 tween reverse 相关的部分将不作用");
        }

#endregion

#region Dir

        Ani DirOrToggleDirAndSet(bool backward, TweenRef tweenRef, bool toggle, string method)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, method);
            return DirOrToggleImpl(backward, ref tween, method, toggle);
        }

        Ani DirOrToggleImpl(bool backward, ref Tween_ tween, string method, bool toggle)
        {
            switch (tween.type)
            {
                // 注意这里和add的变量不同：
                case TweenType.TextSub:
                    if (toggle) tween.data.textSub.backward = !tween.data.textSub.backward;
                    else tween.data.textSub.backward = backward;
                    return this;
                // 注意这里的str add sub都用textAdd的数据，
                // 因为它们更契合，而不是str sub也用textSub：
                case TweenType.CustomStrAdd:
                case TweenType.CustomStrSub:
                case TweenType.TextAdd:
                    if (toggle) tween.data.textAdd.backward = !tween.data.textAdd.backward;
                    else tween.data.textAdd.backward = backward;
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        // void WarningOptionNoEffect(TweenType type, string optionName) => Log.Warning($"Ani \"{name}\" 的当前Tween {type} 对于选项 {optionName} 没有效果，已忽略");

#endregion

#region Format

        Ani FormatAndSet(string format, IFormatProvider provider, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Format));
            return FormatImpl(format, provider, ref tween, nameof(Format));
        }

        Ani FormatImpl(string format, IFormatProvider provider, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.TextSetInt:
                case TweenType.TextSetLong:
                case TweenType.TextSetULong:
                case TweenType.TextSetFloat:
                case TweenType.TextSetDouble:
                case TweenType.TextSetDecimal:
                // str set也是用的这里的参数：
                case TweenType.CustomStrSetInt:
                case TweenType.CustomStrSetLong:
                case TweenType.CustomStrSetULong:
                case TweenType.CustomStrSetFloat:
                case TweenType.CustomStrSetDouble:
                case TweenType.CustomStrSetDecimal:
                    ref var objs = ref tween.objs;
                    objs.text.format = format;
                    objs.provider = provider;
                    return this;

                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region Local

        Ani LocalAndSet(bool local, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Local));
            return LocalImpl(local, ref tween, nameof(Local));
        }

        Ani LocalImpl(bool local, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Move:
                    SetVec3Local(ref tween, local);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region Slerp

        Ani SlerpAndSet(bool slerp, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Slerp));
            return SlerpImpl(slerp, ref tween, nameof(Slerp));
        }

        Ani SlerpImpl(bool slerp, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Move:
                case TweenType.Scale:
                case TweenType.RotateEuler:
                    tween.data.vec3.slerp = slerp;
                    return this;
                case TweenType.Rotate:
                    tween.data.quat.slerp = slerp;
                    return this;
                case TweenType.CustomVec3:
                    ThrowIfUseApply(ref tween, nameof(Slerp));
                    tween.data.customVec3.slerp = slerp;
                    return this;
                case TweenType.CustomQuat:
                    ThrowIfUseApply(ref tween, nameof(Slerp));
                    tween.data.customQuat.slerp = slerp;
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        static void ThrowIfUseApply(ref Tween_ tween, string method)
        {
            if (tween.objs.custom.isApply)
                throw Log.NewInvalidOperationException($"当前Tween方法 {tween.type} 在使用Apply时（仅支持Setter），不支持设置 {method}，请检查文档");
        }

#endregion

#region ReverseBy

        Ani NegativeByAndSet(bool reverse, StageRef stage, TweenRef tweenRef)
        {
            ref var tween = ref ToTween(stage, tweenRef, nameof(NegativeBy));

            ref var reverseBy = ref GetReverseBy(ref tween, out var match, out var useOffset);

            // 如果不匹配抛异常即可：
            if (!match)
            {
                ThrowUnsupportedTweenOption(tween.type, nameof(NegativeBy));
                return this;
            }

            // 如果没有使用 offset，那么将没有效果，不过这个值还是会设置好：
            if (!useOffset)
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(NegativeBy)} 时 Tween {tween.type} 未设置 offset 量，{nameof(NegativeBy)} 将不起作用");

            reverseBy = reverse;
            return SetLastMethodNone();
        }

        internal bool GetBindStageLastTweenReversBy()
        {
            var stage = _Stage();

            // 如果没有tween 直接返回false，因为只是一个属性而已：
            if (stage.tweenCnt == 0) return false;

            var reverseBy = GetReverseBy(ref stage.lastTween, out var match, out _);

            // 如果不匹配，返回 false：
            return match && reverseBy;
        }

        ref bool GetReverseBy(ref Tween_ tween, out bool match, out bool useOffset)
        {
            match = true;

            switch (tween.type)
            {
                case TweenType.Move:
                case TweenType.Scale:
                case TweenType.RotateEuler:
                    useOffset = tween.data.vec3.useOffset;
                    return ref tween.data.vec3.negativeBy;
                case TweenType.Rotate:
                    useOffset = tween.data.quat.useOffset;
                    return ref tween.data.quat.negativeBy;
                case TweenType.Color:
                    useOffset = tween.data.color.useOffset;
                    return ref tween.data.color.negativeBy;
                case TweenType.Alpha:
                    useOffset = tween.data.alpha.useOffset;
                    return ref tween.data.alpha.negativeBy;
                // 其他不支持：
                default:
                    match = false;
                    useOffset = false;
                    // 随便返回一个占位：
                    return ref tween.data.vec3.negativeBy;
            }
        }

#endregion

#region Space

        Ani SpaceAndSet(bool local, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Space));
            return SpaceImpl(local, ref tween, nameof(Space));
        }

        Ani SpaceImpl(bool local, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Move:
                    SetVec3Local(ref tween, local);
                    return this;
                case TweenType.Rotate:
                    SetRotateLocal(ref tween, local);
                    return this;
                case TweenType.RotateEuler:
                    SetRotateEulerLocal(ref tween, local);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        internal void SetVec3Local(ref Tween_ tween, bool local)
        {
            tween.data.vec3.local = local;
            core.initState.SetRecoverMove(local, true);
        }

        internal void SetRotateLocal(ref Tween_ tween, bool local)
        {
            tween.data.quat.local = local;
            core.initState.SetRecoverRotate(local, true);
        }

        internal void SetRotateEulerLocal(ref Tween_ tween, bool local)
        {
            tween.data.vec3.local = local;
            core.initState.SetRecoverRotate(local, true);
        }

#endregion

#region ResetOnStage

        Ani ResetOnStageAndSet(Round round, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(ResetOnStage));
            return ResetOnStageImpl(round, ref tween, nameof(ResetOnStage));
        }

        // get once就不要那么严格，比如在没有getter时也调用了
        // 不影响，只是没效果，没必要这么严格：
        Ani ResetOnStageImpl(Round round, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Custom:
                case TweenType.CustomInt:
                case TweenType.CustomByte:
                case TweenType.CustomSByte:
                case TweenType.CustomChar:
                case TweenType.CustomShort:
                case TweenType.CustomUShort:
                case TweenType.CustomUInt:
                case TweenType.CustomLong:
                case TweenType.CustomULong:
                case TweenType.CustomFloat:
                case TweenType.CustomDouble:
                case TweenType.CustomDecimal:
                case TweenType.CustomVec2:
                case TweenType.CustomVec3:
                case TweenType.CustomVec4:
                case TweenType.CustomColor:
                case TweenType.CustomQuat:
                case TweenType.CustomRect:
                    ResetOnStageCustom(ref tween, round);
                    return this;
                case TweenType.Move:
                // euler和move一样：
                case TweenType.RotateEuler:
                case TweenType.Scale:
                    ResetOnStageVec3(ref tween, round);
                    return this;
                case TweenType.Color:
                    ResetOnStageColor(ref tween, round);
                    return this;
                case TweenType.Alpha:
                    ResetOnStageAlpha(ref tween, round);
                    return this;
                case TweenType.Rotate:
                    ResetOnStageQuat(ref tween, round);
                    return this;
                case TweenType.TextSetInt:
                    TextSetResetOnStage(ref tween, round, ref tween.data.textSetInt);
                    return this;
                case TweenType.TextSetLong:
                    TextSetResetOnStage(ref tween, round, ref tween.data.textSetLong);
                    return this;
                case TweenType.TextSetULong:
                    TextSetResetOnStage(ref tween, round, ref tween.data.textSetULong);
                    return this;
                case TweenType.TextSetFloat:
                    TextSetResetOnStage(ref tween, round, ref tween.data.textSetFloat);
                    return this;
                case TweenType.TextSetDouble:
                    TextSetResetOnStage(ref tween, round, ref tween.data.textSetDouble);
                    return this;
                case TweenType.TextSetDecimal:
                    TextSetResetOnStage(ref tween, round, ref tween.data.textSetDecimal);
                    return this;
                //  这里为什么没有text add和sub？还有str add & sub，
                // 因为它们就没有支持：
                // case TweenType.TextAdd: break;
                // case TweenType.TextSub: break;
                // case TweenType.CustomLite: break;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        internal void ResetOnStageCustom(ref Tween_ tween, Round round)
        {
            ref var ctx = ref tween.objs.custom.ctx;

            // 只有在reset下才算：
            if (ctx.fromGetter == null && round != Round.None)
            {
                Log.Warning($"在添加 {nameof(CustomLite)} Tween 时使用非 getter 模式的 from / to，设置 {nameof(ResetOnStage)} 没有效果，已忽略");
                return;
            }

            ctx.onLoop = round;
        }

        void ResetOnStageAlpha(ref Tween_ tween, Round round)
        {
#if UNITY_EDITOR
            AlphaWarnNoEffect(ref tween, round);
#endif
            tween.data.alpha.onLoop = round;
        }

        internal void ResetOnStageColor(ref Tween_ tween, Round round)
        {
#if UNITY_EDITOR
            ColorWarnNoEffect(ref tween, round);
#endif
            tween.data.color.onLoop = round;
        }

        internal void ResetOnStageQuat(ref Tween_ tween, Round round)
        {
#if UNITY_EDITOR
            QuatWarnNoEffect(ref tween, round);
#endif
            tween.data.quat.onLoop = round;
        }

        internal void ResetOnStageVec3(ref Tween_ tween, Round round)
        {
#if UNITY_EDITOR
            // 这里就是说写死了from和并同时使用非偏移量to，即
            // 也写死了to的，那么使用reset将没有效果：
            Vec3WarnNoEffect(ref tween, round);
#endif
            tween.data.vec3.resetRound = round;
        }

        internal void TextSetResetOnStage<A, T>(ref Tween_ tween, Round round
            , ref TextSetData<A, T> textSet) where A : struct, IArith<A, EFloat, T> where T : struct
        {
#if UNITY_EDITOR
            TextSetWarnNoEffect(ref tween, textSet.setFrom, round);
#endif
            textSet.onLoop = round;
        }

        void TextSetWarnNoEffect(ref Tween_ tween, bool setFrom, Round round)
        {
            if (tween.objs.custom.ctx.fromGetter != null)
                Log.Warning($"当使用  {core.lastTweenMethod}  Tween的Getter时，设置ResetOnStage不会对Getter的调用产生影响。Getter必然会每轮更新");

            // 注意要么使用getter 要么使用setFrom，不会同时发生：
            else if (setFrom && round != Round.None) WarningResetWhenNoEffect();
        }

        void QuatWarnNoEffect(ref Tween_ tween, Round round)
        {
            if (tween.data.quat.setFrom && round != Round.None)
                WarningResetWhenNoEffect();
        }

        void AlphaWarnNoEffect(ref Tween_ tween, Round round)
        {
            if (tween.data.alpha.setFrom && round != Round.None)
                WarningResetWhenNoEffect();
        }

        void ColorWarnNoEffect(ref Tween_ tween, Round round)
        {
            if (tween.data.color.setFrom && round != Round.None)
                WarningResetWhenNoEffect();
        }

        void Vec3WarnNoEffect(ref Tween_ tween, Round round)
        {
            if (tween.data.vec3.setFrom && round != Round.None)
                WarningResetWhenNoEffect();
        }

        void WarningResetWhenNoEffect() => Log.Warning($"当添加  {core.lastTweenMethod}  Tween并已经设置了了from时，设置 {nameof(ResetOnStage)} 没有效果");

#endregion

#region ColorTarget

        // 这里必须接收一个mat，因为这个不是组件，没法通过go
        // 获得，只能用户传递进来：
        Ani ColorTargetAndSet(TweenRef tweenRef, ColorTarget colorTarget, object target)
        {
            // 这里我们换到自动查找：
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(ColorTarget));

            SetColorTarget(ref tween, colorTarget, target);
            return this;
        }

        ArgumentException TargetInvalidException(string method, string typeName, object target) => Log.NewArgumentException($"Ani \"{name}\" 在设置 {method}   {nameof(Target)} 时类型不匹配，期望类型： {typeName} ，实际类型： {target.GetType()} ");

        // 这里set color target和init state属于是双重保险，就是每次添加color tween本身会
        // 先放到InitState中，然后如果设置了，那么会更新Init的，同时会记录下传入的对象。
        // 注意在动画开始时会统一查找下组件，即如果当前的为null，那么走go组件自动查找流程
        // 这样保证需要的组件一定会有，没有则抛异常了中止了。
        // 如果在Color Tween初始化时找不到组件，那么就会再次通过go data查找，所以我们实现auto
        // 组件查找应该怎么搞呢？
        internal void SetColorTarget(ref Tween_ tween, ColorTarget colorTarget, object target)
        {
            switch (colorTarget)
            {
                // 如果是auto，那么我们立马查找对应组件：
                // 然后修改对应的参数即可：
                case ColorTarget.Auto:
                    core.cold.compos.SetColorAutoCompo(go, ref colorTarget, ref target);
                    break;
                case ColorTarget.Image:
                    // 每个都要先检查下类型是否匹配：
                    if (target != null && target is not Image)
                        throw TargetInvalidException(nameof(Color), nameof(Image), target);

                    tween.objs.color.image = (Image)target;
                    break;
                case ColorTarget.Sprite:
                    if (target != null && target is not SpriteRenderer)
                        throw TargetInvalidException(nameof(Color), nameof(SpriteRenderer), target);

                    tween.objs.color.sr = (SpriteRenderer)target;
                    break;
                case ColorTarget.Light:
                    if (target != null && target is not Light)
                        throw TargetInvalidException(nameof(Color), nameof(Light), target);

                    tween.objs.color.light = (Light)target;
                    break;
                case ColorTarget.Camera:
                    if (target != null && target is not Camera)
                        throw TargetInvalidException(nameof(Color), nameof(Camera), target);

                    tween.objs.color.camera = (Camera)target;
                    break;
                case ColorTarget.Shadow:
                    if (target != null && target is not Shadow)
                        throw TargetInvalidException(nameof(Color), nameof(Shadow), target);

                    tween.objs.color.shadow = (Shadow)target;
                    break;
                case ColorTarget.Graphic:
                    if (target != null && target is not Graphic)
                        throw TargetInvalidException(nameof(Color), nameof(Graphic), target);

                    tween.objs.color.graphic = (Graphic)target;
                    break;
                case ColorTarget.TextMesh:
                    if (target != null && target is not TextMesh)
                        throw TargetInvalidException(nameof(Color), nameof(TextMesh), target);

                    tween.objs.color.textMesh = (TextMesh)target;
                    break;
                case ColorTarget.Material:
                    if (target is null) throw Log.NewArgumentNullException(nameof(target), $"Ani \"{name}\" 在设置 {nameof(Target)} 时，当选择颜色目标为材质时，Material对象不能为null");

                    if (target is not Material mat)
                        throw TargetInvalidException(nameof(Color), nameof(Material), target);

                    tween.objs.color.material = mat;
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(colorTarget), colorTarget, null);
#endif
            }

            tween.data.color.colorTarget = colorTarget;
            // 同时这个initState也需要更新：
            core.initState.SetLastColorTarget(colorTarget, target);
        }

        void ThrowUnsupportedTweenOption(TweenType tweenType, string optionName) =>
            throw Log.NewInvalidOperationException($"Ani \"{name}\" 的当前 Tween 方法 {tweenType} 不支持设置 {optionName} 或参数类型有误，请检查注释");

#endregion

#region TextTarget

        Ani TextTargetAndSet(TweenRef tweenRef, TextTarget textTarget, object target)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Target));

            // 我们再检查这两个对象对应关系：
            CheckTextTarget(ref textTarget, ref target);

            switch (core.lastTweenMethod)
            {
                case TweenType.TextAdd:
                    SetTextTarget(ref tween, ref tween.data.textAdd.textTarget, textTarget, target);
                    break;

                case TweenType.TextSub:
                    SetTextTarget(ref tween, ref tween.data.textSub.textTarget, textTarget, target);
                    break;

                case TweenType.TextSetInt:
                    SetTextTarget(ref tween, ref tween.data.textSetInt.textTarget, textTarget, target);
                    break;
                case TweenType.TextSetLong:
                    SetTextTarget(ref tween, ref tween.data.textSetLong.textTarget, textTarget, target);
                    break;
                case TweenType.TextSetULong:
                    SetTextTarget(ref tween, ref tween.data.textSetULong.textTarget, textTarget, target);
                    break;
                case TweenType.TextSetFloat:
                    SetTextTarget(ref tween, ref tween.data.textSetFloat.textTarget, textTarget, target);
                    break;
                case TweenType.TextSetDouble:
                    SetTextTarget(ref tween, ref tween.data.textSetDouble.textTarget, textTarget, target);
                    break;
                case TweenType.TextSetDecimal:
                    SetTextTarget(ref tween, ref tween.data.textSetDecimal.textTarget, textTarget, target);
                    break;

                default:
                    ThrowUnsupportedTweenOption(tween.type, nameof(Target));
                    break;
            }

            return this;
        }

        static void SetTextTarget(ref Tween_ tween, ref TextTarget targetRef, TextTarget textTarget, object target)
        {
            targetRef = textTarget;

#if EASYANI_TMP
            switch (textTarget)
            {
                case TextTarget.Text: tween.objs.text.text = (Text)target; break;
                case TextTarget.TMP: tween.objs.text.tmp = (TMP_Text)target; break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(textTarget), textTarget, null);
#endif
            }

#else
            // 如果没开启，那么正常这样走即可，此时类型一定是Text：
            Assert.That(textTarget == TextTarget.Text);
            tween.objs.text.text = (Text)target;
#endif
        }

        void CheckTextTarget(ref TextTarget textTarget, ref object target)
        {
            // 如果目标为null，直接返回即可，不用再验证类型了：
            if (target == null) return;

            // 根据用户是否打开这个开关来决定：
            switch (textTarget)
            {
                case TextTarget.Text:
                    if (target is not Text)
                        ThrowInvalidTargetType(nameof(TextTarget.Text), nameof(Text));
                    break;
                case TextTarget.TMP:
#if EASYANI_TMP
                    if (target is not TMP_Text)
                        ThrowInvalidTargetType(nameof(TextTarget.TMP), nameof(TMP_Text));
#else
                    // 如果没有打开，那么给用户一个警告，同时把target置为null走默认的寻找组件逻辑：
                    Log.Warning($"Ani \"{name}\" 在调用 {nameof(Target)} 时未开启 EASYANI_TMP ，自动转到找寻 {nameof(TextTarget.Text)} 组件逻辑，如果需要使用 TMP，请打开 EASYANI_TMP，同时需要在 EasyAni 根目录的 .asmdef 选择 `Unity.TextMeshPro` 引用");
                    textTarget = TextTarget.Text;
                    target = null;
#endif
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(textTarget), textTarget, null);
#endif
            }
        }

        void ThrowInvalidTargetType(string textTarget, string type) =>
            throw Log.NewInvalidOperationException($"Ani \"{name}\" 在调用 {nameof(Target)} 时选择 {textTarget} 时object对象类型必须为 {type} ");

#endregion

#region ColorFrom

        Ani ColorFromAndSet(Color from, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(From));
            return ColorFromImpl(from, ref tween, nameof(From));
        }

        Ani ColorFromImpl(Color from, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Color:
                    tween.data.color.SetFrom(from);
                    return this;
                // 如果是alpha，那么只需要提取alpha值，因为这里color和alpha共用一个API：
                case TweenType.Alpha:
                    tween.data.alpha.SetFrom(from.a);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region TextAddSubFrom

        Ani TextAddSubFromAndSet(string from, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(From));
            return TextAddSubFromImpl(from, ref tween, nameof(From));
        }

        Ani TextSubFromGetterAndSet(GetterCb<string> from, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(From));
            return TextSubFromGetterImpl(from, ref tween, nameof(From));
        }

        Ani TextSubFromGetterImpl(GetterCb<string> from, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.TextSub:
                    // 直接设置即可：
                    tween.objs.custom.SetFromGetterCb(from);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        Ani TextAddSubFromImpl(string from, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.TextAdd:
                case TweenType.TextSub:
                    TextAddSubSetFrom(ref tween, from);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        // 这里是add和sub公用的set from：
        internal void TextAddSubSetFrom(ref Tween_ tween, string from)
        {
            tween.objs.text.from = from;
#if UNITY_EDITOR
            // 这里提示下，如果TextSub已经初始化过了，那么再set from将没有作用
            // 因为只会使用这个一次：
            if (tween is { type: TweenType.TextSub, data: { textSub: { init: true } } })
                Log.Warning($"对于  {nameof(TextSub)}  Tween，在已经第一次初始化后，设置 {nameof(From)} 将不起作用");
#endif
        }

#endregion

#region Vec3QuatFrom

        Ani Vec3FromAndSet(Vector3 from, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(From));
            return Vec3FromImpl(from, ref tween, nameof(From));
        }

        Ani QuatFromAndSet(Quaternion from, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(From));
            return QuatFromImpl(from, ref tween, nameof(From));
        }

        Ani Vec3FromImpl(Vector3 from, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Move:
                case TweenType.Scale:
                case TweenType.RotateEuler:
                    tween.data.vec3.SetFrom(from);
                    return this;
                case TweenType.Rotate:
                    tween.data.quat.SetFrom(Quaternion.Euler(from));
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

        Ani QuatFromImpl(Quaternion from, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Rotate:
                    var stage = _Stage();
                    stage.lastTween.data.quat.SetFrom(from);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region Snap

        Ani SnapFloatAndSet(float step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Snap));
            return SnapFloatImpl(step, mode, alignEnd, ref tween, nameof(Snap));
        }

        // 这里做一个分流，如果是color，那么走color，不然走剩下的：
        Ani SnapFloatImpl(float step, SnapMode mode, bool alignEnd, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Color:
                    tween.data.color.snap.SetSnap(new Color(step, step, step, step), mode, alignEnd);
                    return this;
                case TweenType.CustomColor:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customColor.snap.SetSnap(new Color(step, step, step, step), mode, alignEnd);
                    return this;
                case TweenType.Alpha:
                    tween.data.alpha.snap.SetSnap(step, mode, alignEnd);
                    return this;
                // 注意这里的snap也是用的textAdd的：
                case TweenType.CustomStrAdd:
                case TweenType.CustomStrSub:
                case TweenType.TextAdd:
                    tween.data.textAdd.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.TextSub:
                    tween.data.textSub.snap.SetSnap(step, mode, alignEnd);
                    return this;
                // 注意这里的str set也是用的和text set一样的data参数
                // 所以是同样的snap参数：
                case TweenType.TextSetInt:
                case TweenType.CustomStrSetInt:
                    tween.data.textSetInt.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.TextSetLong:
                case TweenType.CustomStrSetLong:
                    tween.data.textSetLong.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.TextSetULong:
                case TweenType.CustomStrSetULong:
                    tween.data.textSetULong.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.TextSetFloat:
                case TweenType.CustomStrSetFloat:
                    tween.data.textSetFloat.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.TextSetDouble:
                case TweenType.CustomStrSetDouble:
                    tween.data.textSetDouble.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.TextSetDecimal:
                case TweenType.CustomStrSetDecimal:
                    tween.data.textSetDecimal.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomByte:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customByte.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomSByte:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customSByte.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomChar:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customChar.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomShort:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customShort.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomUShort:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customUshort.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomInt:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customInt.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomUInt:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customUint.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomLong:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customLong.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomULong:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customUlong.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomFloat:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customFloat.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomDouble:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customDouble.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomDecimal:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customDecimal.snap.SetSnap(step, mode, alignEnd);
                    return this;
                // 复合类型：
                case TweenType.CustomVec2:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customVec2.snap.SetSnap(new Vector2(step, step), mode, alignEnd);
                    return this;

                case TweenType.CustomVec4:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customVec4.snap.SetSnap(new Vector4(step, step, step, step), mode, alignEnd);
                    return this;
                case TweenType.CustomRect:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customRect.snap.SetSnap(new Rect(step, step, step, step), mode, alignEnd);
                    return this;

                default:
                    return SnapVec3Impl(new(step, step, step), mode, alignEnd, ref tween, method, false);
            }
        }

        bool WarnSnapApplyNoEffect(ref Tween_ tween)
        {
            if (tween.objs.custom.isApply)
            {
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(Snap)} 选项使用 Apply 模式时，{nameof(Snap)} 无效果，已忽略");
                return true;
            }

            return false;
        }

        Ani SnapVec3AndSet(Vector3 step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Snap));
            return SnapVec3Impl(step, mode, alignEnd, ref tween, nameof(Snap), false);
        }

        // 所谓snapQuatVec3是指除了Euler外，就是Vec3的SnapQuat版本：
        Ani SnapVec3Impl(Vector3 step, SnapMode mode, bool alignEnd, ref Tween_ tween, string method, bool snapQuatVec3)
        {
            switch (tween.type)
            {
                case TweenType.Move:
                case TweenType.Scale:
                case TweenType.RotateEuler:
                    tween.data.vec3.snap.SetSnap(step, mode, alignEnd);
                    return this;
                // rotate和上面有点不同，因为有多个模式
                // 这里vec3版本的是euler：
                case TweenType.Rotate:
                    if (snapQuatVec3) tween.data.quat.SetSnapVec3(step, mode, alignEnd);
                    else tween.data.quat.SetSnapEuler(step, mode, alignEnd);
                    return this;
                case TweenType.CustomVec3:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customVec3.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomQuat:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customQuat.snap.SetSnap(step, mode, alignEnd);
                    return this;

                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region SnapColor

        Ani SpanColorAndSet(Color step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Snap));
            return SnapColorImpl(step, mode, alignEnd, ref tween, nameof(Snap));
        }

        Ani SnapColorImpl(Color step, SnapMode mode, bool alignEnd, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Color:
                    tween.data.color.snap.SetSnap(step, mode, alignEnd);
                    return this;
                case TweenType.CustomColor:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customColor.snap.SetSnap(step, mode, alignEnd);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region SnapRect

        Ani SpanRectAndSet(Rect step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Snap));
            return SnapRectImpl(step, mode, alignEnd, ref tween, nameof(Snap));
        }

        Ani SnapRectImpl(Rect step, SnapMode mode, bool alignEnd, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.CustomRect:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customRect.snap.SetSnap(step, mode, alignEnd);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region SnapVec2

        Ani SnapVec2AndSet(Vector2 step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Snap));
            return SnapVec2Impl(step, mode, alignEnd, ref tween, nameof(Snap));
        }

        Ani SnapVec2Impl(Vector2 step, SnapMode mode, bool alignEnd, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.CustomVec2:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customVec2.snap.SetSnap(step, mode, alignEnd);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region SnapVec4

        Ani SnapVec4AndSet(Vector4 step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Snap));
            return SnapVec4Impl(step, mode, alignEnd, ref tween, nameof(Snap));
        }

        Ani SnapVec4Impl(Vector4 step, SnapMode mode, bool alignEnd, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.CustomVec4:
                    if (WarnSnapApplyNoEffect(ref tween)) return this;

                    tween.data.customVec4.snap.SetSnap(step, mode, alignEnd);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region SnapQuat_Angle

        Ani SnapAngleAndSet(float angle, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(SnapAngle));
            return SnapAngleImpl(angle, mode, alignEnd, ref tween, nameof(SnapAngle));
        }

        Ani SnapAngleImpl(float angle, SnapMode mode, bool alignEnd, ref Tween_ tween, string method)
        {
            switch (tween.type)
            {
                case TweenType.Rotate:
                    tween.data.quat.SetSnapAngle(angle, mode, alignEnd);
                    return this;
                default:
                    ThrowUnsupportedTweenOption(tween.type, method);
                    return this;
            }
        }

#endregion

#region SnapQuat_Quat

        Ani SnapQuatAndSet(float step, QuatSnap quatSnap, SnapMode mode, bool alignEnd, TweenRef tween)
        {
            switch (quatSnap)
            {
                case QuatSnap.Euler:
                    SnapVec3AndSet(new Vector3(step, step, step), mode, alignEnd, tween);
                    break;
                case QuatSnap.Angle:
                    SnapAngleAndSet(step, mode, alignEnd, tween);
                    break;
                case QuatSnap.Vec3:
                    SnapQuatVec3AndSet(new Vector3(step, step, step), mode, alignEnd, tween);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(quatSnap), quatSnap, null);
#endif
            }

            return this;
        }

#endregion

#region SnapQuat_Vec3

        Ani SnapQuatVec3AndSet(Vector3 step, SnapMode mode, bool alignEnd, TweenRef tweenRef)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(SnapVec3));
            return SnapVec3Impl(step, mode, alignEnd, ref tween, nameof(SnapVec3), true);
        }

#endregion
    }
}