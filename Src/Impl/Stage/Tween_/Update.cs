using System;
using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    // 所谓StageBegin，就是指每个阶段的第一帧，注意每个阶段可以被重复update的
    // 所以代表的是每次阶段start play的第一帧：
    internal void Update(AniCore core, float t, int tweenIdx, bool stageBegin)
    {
        var odd = core.isOddRound;
        // 1. ease rev就是cycle mode的t 到 1 - t
        t = GetEaseT(core, t, tweenIdx, GetEaseRev(odd));

        // 2. 这里的t就是轮换的，并且increaseT只能在后面做
        // 因为如果在前面就得到，再换1-t，那么t是大于1的
        // 可能，那么t就变负数了，并且也不能放到ease前面，
        // 因为已经叠加了，再经过ease 数值会膨胀的：
        t = GetIncreaseT(core, t);

        // 3. 对最终求值 t 加偏移，并以 1 为周期回绕：
        // 保证最后这个值是[0, 1)，不含1，因为1被计算成0了：
        if (offset != 0f) t = Mathf.Repeat(t + offset, 1);

        // 4. 而这个tween rev就是是否把from 和 to调换位置，也取决于cycle mode：
        Apply(core, stageBegin, t, GetTweenRev(odd));
    }

    void Apply(AniCore core, bool stageBegin, float t, bool swap)
    {
        switch (type)
        {
            /* Normal: */
            case TweenType.Move: ApplyMove(core, stageBegin, t, swap); break;
            case TweenType.Scale: ApplyScale(core, stageBegin, t, swap); break;
            case TweenType.RotateEuler: ApplyRotateEuler(core, stageBegin, t, swap); break;
            case TweenType.Rotate: ApplyRotate(core, stageBegin, t, swap); break;
            case TweenType.Color: ApplyColor(core, stageBegin, t, swap); break;
            case TweenType.Alpha: ApplyAlpha(core, stageBegin, t, swap); break;

            /* Text: */
            case TweenType.TextAdd: ApplyTextAdd(core, stageBegin, t, swap); break;
            case TweenType.TextSub: ApplyTextSub(core, stageBegin, t, swap); break;
            case TweenType.TextSetInt: ApplyTextSetInt(core, stageBegin, t, swap); break;
            case TweenType.TextSetLong: ApplyTextSetLong(core, stageBegin, t, swap); break;
            case TweenType.TextSetULong: ApplyTextSetULong(core, stageBegin, t, swap); break;
            case TweenType.TextSetFloat: ApplyTextSetFloat(core, stageBegin, t, swap); break;
            case TweenType.TextSetDouble: ApplyTextSetDouble(core, stageBegin, t, swap); break;
            case TweenType.TextSetDecimal: ApplyTextSetDecimal(core, stageBegin, t, swap); break;

            /* Custom: */
            case TweenType.Custom: ApplyCustom(core, stageBegin, t, swap); break;
            case TweenType.CustomLite: ApplyCustomLite(core, stageBegin, t, swap); break;
            case TweenType.CustomByte: ApplyCustomByte(core, stageBegin, t, swap); break;
            case TweenType.CustomSByte: ApplyCustomSByte(core, stageBegin, t, swap); break;
            case TweenType.CustomChar: ApplyCustomChar(core, stageBegin, t, swap); break;
            case TweenType.CustomShort: ApplyCustomShort(core, stageBegin, t, swap); break;
            case TweenType.CustomUShort: ApplyCustomUShort(core, stageBegin, t, swap); break;
            case TweenType.CustomInt: ApplyCustomInt(core, stageBegin, t, swap); break;
            case TweenType.CustomUInt: ApplyCustomUInt(core, stageBegin, t, swap); break;
            case TweenType.CustomLong: ApplyCustomLong(core, stageBegin, t, swap); break;
            case TweenType.CustomULong: ApplyCustomULong(core, stageBegin, t, swap); break;
            case TweenType.CustomFloat: ApplyCustomFloat(core, stageBegin, t, swap); break;
            case TweenType.CustomDouble: ApplyCustomDouble(core, stageBegin, t, swap); break;
            case TweenType.CustomDecimal: ApplyCustomDecimal(core, stageBegin, t, swap); break;
            case TweenType.CustomVec2: ApplyCustomVec2(core, stageBegin, t, swap); break;
            case TweenType.CustomVec3: ApplyCustomVec3(core, stageBegin, t, swap); break;
            case TweenType.CustomVec4: ApplyCustomVec4(core, stageBegin, t, swap); break;
            case TweenType.CustomColor: ApplyCustomColor(core, stageBegin, t, swap); break;
            case TweenType.CustomQuat: ApplyCustomQuat(core, stageBegin, t, swap); break;
            case TweenType.CustomRect: ApplyCustomRect(core, stageBegin, t, swap); break;

            /* Str: */
            case TweenType.CustomStrAdd: ApplyCustomStrAdd(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSub: ApplyCustomStrSub(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSetInt: ApplyCustomStrSetInt(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSetLong: ApplyCustomStrSetLong(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSetULong: ApplyCustomStrSetULong(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSetFloat: ApplyCustomStrSetFloat(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSetDouble: ApplyCustomStrSetDouble(core, stageBegin, t, swap); break;
            case TweenType.CustomStrSetDecimal: ApplyCustomStrSetDecimal(core, stageBegin, t, swap); break;

#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    // 这个没用了，直接用对应的cycle mode即可实现全部的需求：
    // float GetReverseT(float t) => invert ? 1 - t : t;

    float GetIncreaseT(AniCore core, float t)
    {
        // 如果不是增长的cycle，那么直接返回原始的进度即可：
        if (!cycle.increase) return t;

        // 如果是，那么算是当前是第几轮，比如第二轮，就就是1.p：
        return core.curRound - 1 + t;
    }

    bool GetEaseRev(bool odd) => odd ? cycle.oddEaseRev : cycle.evenEaseRev;

    // tween rev就是flip：
    bool GetTweenRev(bool odd) => odd ? cycle.oddTweenRev : cycle.evenTweenRev;

    // t: 当前阶段的进度是？
    float GetEaseT(AniCore core, float t, int tweenIdx, bool reverse) => ease.Eval(core, reverse ? 1 - t : t, tweenIdx);
}