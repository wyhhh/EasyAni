using System;
using EasyAniLib;

partial struct Tween_
{
    void ApplyAlpha(AniCore core, bool stageBegin, float t, bool swap)
    {
        InitAlpha(core);
        
        if (stageBegin) InitAlphaOnBegin(core);

        var alpha = AlphaLerp(t, swap);
        alpha = SnapArith(core, alpha, stageBegin, ref data.alpha.snap);

        SetAlpha(alpha);
    }

    void InitAlphaOnBegin(AniCore core)
    {
        if (Reset(core, data.alpha.onLoop, ref data.alpha.reset)) return;

        SetAlphaFrom();
        SetAlphaTo();
    }

    void SetAlphaFrom()
    {
        if (!data.alpha.setFrom)
            data.alpha.from = GetAlpha(data.alpha.alphaTarget);
    }

    float GetAlpha(AlphaTarget target)
    {
        // 此时这些组件一定不为null，因为已经初始化到objs了：
        return target switch
        {
            AlphaTarget.CanvasGroup => objs.alpha.cg.alpha,
            _ => throw new ArgumentOutOfRangeException(nameof(target), target, null)
        };
    }

    void SetAlpha(float alpha)
    {
        switch (data.alpha.alphaTarget)
        {
            case AlphaTarget.CanvasGroup:
                objs.alpha.cg.alpha = alpha;
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    void SetAlphaTo()
    {
        data.alpha.to = data.alpha.useOffset
            ? data.alpha.from + data.alpha.toOrOffset  * (data.alpha.negativeBy ? -1f : 1f)
            : data.alpha.toOrOffset;
    }

    float AlphaLerp(float t, bool reverse)
    {
        var (from, to) = reverse ? (data.alpha.to, data.alpha.from) : (data.alpha.from, data.alpha.to);
        // 最后传到float lerp即可：
        return EasyAniLib.Tween.FloatLerp(from, to, t);
    }

    void InitAlpha(AniCore ani)
    {
        if (Init(ref data.alpha.init)) return;

        InitAlphaCompo(ani);
    }

    void InitAlphaCompo(AniCore core)
    {
        switch (data.alpha.alphaTarget)
        {
            case AlphaTarget.CanvasGroup:
                objs.alpha.cg ??= core.compos.cg;
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }
}