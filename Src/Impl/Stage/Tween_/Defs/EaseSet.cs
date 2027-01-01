using EasyAniLib;
using UnityEngine;

internal struct EaseSet
{
    // 如果fn不为null，优先调用它：
    internal EaseCb cb;
    AnimationCurve _curve;
    Ease ease;

    // 这里不复用，因为在使用通用入口Ease()设置时需要设置三个的默认值：
    internal float overshoot;
    internal float amplitude;
    internal float period;

    internal static EaseSet Normal(Ease ease) => new()
    {
        ease = ease,
        // 这里要保证每个都是默认值，不然选择了特殊的值都为0就不对了：
        overshoot = 1.70158f, amplitude = 1f, period = 0.3f
    };

    internal static EaseSet Back(Ease ease, float overshoot) => new()
    {
        ease = ease,
        overshoot = overshoot, amplitude = 1f, period = 0.3f
    };

    internal static EaseSet Elastic(Ease ease, float amplitude, float period) => new()
    {
        ease = ease,
        overshoot = 1.70158f,
        amplitude = amplitude,
        period = period
    };

    internal AnimationCurve curve
    {
        get => _curve;
        set
        {
#if UNITY_EDITOR
            // 当curve为空，给个警告：
            if (IsCurveEmpty(value)) Log.Warning($"在设置 Ease 时传入的 {nameof(AnimationCurve)} 为空，将不会有效果");
#endif
            _curve = value;
        }
    }

    static bool IsCurveEmpty(AnimationCurve curve)
    {
        // 这里的意思就是虽然你是null，但是这里不检查，正常赋值
        // null也没问题，因为下面eval会判断null：
        if (curve == null) return false;
        if (curve.length == 0) return true;

        // 检查是否所有关键帧的 value 都为 0（或接近 0）
        // 这种情况通常也是"没配置过"
        for (int i = 0; i < curve.length; i++)
        {
            if (Mathf.Abs(curve[i].value) > 0.0001f ||
                Mathf.Abs(curve[i].outTangent) > 0.0001f ||
                Mathf.Abs(curve[i].inTangent) > 0.0001f)
                return false;
        }

        return true;
    }

    internal float Eval(AniCore core, float t, int tweenIdx)
    {
        if (!cb.isNull) return cb.Invoke(core.CurAni(), t, tweenIdx);
        if (curve != null) return curve.Evaluate(t);

        return ease switch
        {
            Ease.Linear => Tween.Linear(t),
            Ease.InQuad => Tween.InQuad(t),
            Ease.OutQuad => Tween.OutQuad(t),
            Ease.InOutQuad => Tween.InOutQuad(t),
            Ease.InCubic => Tween.InCubic(t),
            Ease.OutCubic => Tween.OutCubic(t),
            Ease.InOutCubic => Tween.InOutCubic(t),
            Ease.InQuart => Tween.InQuart(t),
            Ease.OutQuart => Tween.OutQuart(t),
            Ease.InOutQuart => Tween.InOutQuart(t),
            Ease.InQuint => Tween.InQuint(t),
            Ease.OutQuint => Tween.OutQuint(t),
            Ease.InOutQuint => Tween.InOutQuint(t),
            Ease.InSine => Tween.InSine(t),
            Ease.OutSine => Tween.OutSine(t),
            Ease.InOutSine => Tween.InOutSine(t),
            Ease.InExpo => Tween.InExpo(t),
            Ease.OutExpo => Tween.OutExpo(t),
            Ease.InOutExpo => Tween.InOutExpo(t),
            Ease.InCirc => Tween.InCirc(t),
            Ease.OutCirc => Tween.OutCirc(t),
            Ease.InOutCirc => Tween.InOutCirc(t),

            Ease.InBack => Tween.InBack(t, overshoot),
            Ease.OutBack => Tween.OutBack(t, overshoot),
            Ease.InOutBack => Tween.InOutBack(t, overshoot),

            Ease.InElastic => Tween.InElastic(t, amplitude, period),
            Ease.OutElastic => Tween.OutElastic(t, amplitude, period),
            Ease.InOutElastic => Tween.InOutElastic(t, amplitude, period),

            Ease.InBounce => Tween.InBounce(t),
            Ease.OutBounce => Tween.OutBounce(t),
            Ease.InOutBounce => Tween.InOutBounce(t),
            _ => t
        };
    }
}