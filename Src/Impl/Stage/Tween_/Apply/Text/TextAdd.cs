using System;
using System.Globalization;
using EasyAniLib;
using UnityEngine;
#if EASYANI_TMP
using TMPro;
#endif

partial struct Tween_
{
    void ApplyTextAdd(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textAdd;
        InitTextAdd(data.textTarget, core);

        if (stageBegin) InitTextAddOnBegin(core, data.textTarget);

        var len = GetTextLen(core, stageBegin, t, data.target, ref data.snap, swap);

        // 如果当前长度等于上一个，那么直接return即可：
        if (len == data.lastLen) return;

        if (data.backward) AppendBackward(ref data, len);
        else AppendForward(ref data, len);

        data.lastLen = len;
    }

    // 专给text add & sub和str add & sub使用：
    static int GetTextLen(AniCore core, bool stageBegin, float t, int target, ref Snap<EInt, EFloat, int> snap, bool swap)
    {
        var len = TextAddSubLerpLen(target, t, swap);
        // 再对len做snap：
        len = SnapArith(core, len, stageBegin, ref snap);

        return Mathf.Clamp(len, 0, target);
    }

    // 专属于add sub的插值len：
    static int TextAddSubLerpLen(int target, float t, bool reverse)
    {
        var (from, to) = (0, target);
        
        // 如果reverse，交换它们：
        // 这里就算交换了下面的lerp也不会为负数，最小也只是0：
        if (reverse) (from, to) = (target, 0);
        
        // 获得len：
        var len = EasyAniLib.Tween.IntLerp(from, to, t);
        return len;
    }

    // R: 6 -> 56 -> 456 -> 3456...
    void AppendBackward(ref TextAddVal val, int len)
    {
        // 注意这里0时下面的subString不能切，会越界：
        if (len == 0) return;

        // 我们直接减去len即可，即如果为0，那么不切
        // 如果为1，那么切最后一个字符：
        var newStr = objs.text.origin + objs.text.stringInfo.SubstringByTextElements(val.target - len);

        SetTextTargetStr(val.textTarget, newStr);
    }

    // 123456
    // 1 -> 12 -> 123 -> 1234...
    // 如果大于，直接追加：
    void AppendForward(ref TextAddVal val, int len)
    {
        // 这里分大于小于只是因为效率更高，每次可以少切一点
        // 不考虑效率那么可以无脑切：
        if (len > val.lastLen)
        {
            // 这里只是添加str：
            var addStr = objs.text.stringInfo.SubstringByTextElements(val.lastLen, len - val.lastLen);

            SetAddStr(val.textTarget, addStr);
        }
        // 倒退：需要从 init 重建到当前位置
        else if (len < val.lastLen)
        {
            var newStr = objs.text.origin + objs.text.stringInfo.SubstringByTextElements(0, len);

            SetTextTargetStr(val.textTarget, newStr);
        }
    }

    void InitTextAddOnBegin(AniCore core, TextTarget textTarget)
    {
        // 首先初始化文本数据：
        // 这个相当于每次运行前set，需要在first frame中做：
        // 这里就是set用户传进来的From(str):
        if (objs.text.from != null) SetTextTargetStr(textTarget, objs.text.from);

        data.textAdd.lastLen = 0; // 每次初始化为0
        
        // 为什么要在这里设置，因为如果是纯追加，即不set from时
        // 那么正常讲一轮完了此时的原始字符串已经积累了，而不再是最
        // 开始的那个了；如果已经设置了from，那么原始字符串还是from
        // 这也是对的，只是多set了一次，
        objs.text.origin = GetTextTargetStr(textTarget); // 每次设置下原始字符串

        // 如果targetGetter不为null，更新下target：
        if (objs.custom.ctx.toGetter != null)
            InitTextAddTarget(objs.custom.GetToGetterCb<string>()
                .InvokeRaw(core.CurAni()));
    }

    void InitTextAddTarget(string target)
    {
        objs.text.stringInfo = new StringInfo(target);
        // Text不需要set from，因为如果set了就有from，没set就没有
        // 不需要像其他组件一样从组件中读取，而且本身它的插值可以不依赖于from
        data.textAdd.target = objs.text.stringInfo.LengthInTextElements;
    }

    void SetTextTargetStr(TextTarget textTarget, string str)
    {
        switch (textTarget)
        {
            case TextTarget.Text: objs.text.text.text = str; break;
#if EASYANI_TMP
            case TextTarget.TMP: objs.text.tmp.text = str; break;
#endif
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    string GetTextTargetStr(TextTarget textTarget)
    {
        switch (textTarget)
        {
            case TextTarget.Text: return objs.text.text.text;
            // 这里还是要加的，因为可能没有这个类型：
#if EASYANI_TMP
            case TextTarget.TMP: return objs.text.tmp.text;
#endif
            default: throw new ArgumentOutOfRangeException();
        }
    }

    void SetAddStr(TextTarget textTarget, string addStr)
    {
        switch (textTarget)
        {
            case TextTarget.Text: objs.text.text.text += addStr; break;
#if EASYANI_TMP
            case TextTarget.TMP: objs.text.tmp.text += addStr; break;
#endif
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    void InitTextCompo(TextTarget textTarget, AniCore core)
    {
#if EASYANI_TMP
        switch (textTarget)
        {
            case TextTarget.Text: SetTextTargetText(core); break;
            case TextTarget.TMP: SetTMPTargetText(core);break;
                // objs.text.tmp ??= core.go.GetComponent<TMP_Text>();
                // break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException(nameof(textTarget), textTarget, null);
#endif
        }
#else
        SetTextTargetText(core);
#endif
    }

    // 如果为null，那么尝试从go获得：
    void SetTextTargetText(AniCore core) => objs.text.text ??= core.compos.GetTextCompo(core.go);
#if EASYANI_TMP
    void SetTMPTargetText(AniCore core) => objs.text.tmp ??= core.compos.GetTMPComp(core.go);
#endif

    void InitTextAdd(TextTarget textTarget, AniCore core)
    {
        if (Init(ref data.textAdd.init)) return;

        InitTextCompo(textTarget, core);

        // 一定要在后面做：
        // 同样的，这里为了支持getter，如果没有设置getter，那么
        // 才调用这个设置一次性target：
        if (objs.custom.ctx.toGetter == null)
            InitTextAddTarget(objs.text.target);
    }
}