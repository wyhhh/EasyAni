using System.Globalization;
using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyTextSub(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSub;
        InitTextSub(data.textTarget, core);

        if (stageBegin) InitTextSubOnBegin(core, data.textTarget);

        // 这里需要放在后面，因为当使用from getter时需要重新设置数据：
        if (!data.meetRemainLen) return;
        
        var len = GetTextLen(core, stageBegin, t, data.target, ref data.snap, swap);

        // 优化下，0不需要set（过时）：
        // 这里不能优化，因为在Backward下当complete时这里返回0
        // 但是没有更新这里，导致看不到结果：
        // if (len == 0) return;
        if (len == data.lastLen) return;

        if (data.backward)
        {
            // 当是最大长度时，继续切会越界，所以直接返回空串即可：
            var newStr = objs.text.prefix + (len == data.target ? "" : objs.text.stringInfo.SubstringByTextElements(data.remain + len));
            SetTextTargetStr(data.textTarget, newStr);
        }
        else
            // 从后面开始减少：
        {
            // 注意这里是从remain开始切
            var newStr = objs.text.prefix + objs.text.stringInfo.SubstringByTextElements(data.remain, data.target - len);
            SetTextTargetStr(data.textTarget, newStr);
        }

        data.lastLen = len;
    }

    void InitTextSubOnBegin(AniCore core, TextTarget textTarget)
    {
        // 当不为null时，更新数据：
        if (objs.custom.ctx.fromGetter != null)
            SetData(objs.custom.GetFromGetterCb<string>()
                .InvokeRaw(core.CurAni()));

        // 每次在第一帧时都更新下当前文本：
        SetTextTargetStr(textTarget, objs.text.origin);

        data.textSub.lastLen = 0; // 每次初始化为0
    }

    void InitData(TextTarget textTarget)
    {
        // 这里就是当from getter不等于null时，这里不需要更新：
        if (objs.custom.ctx.fromGetter == null)
            SetData(objs.text.from ?? GetTextTargetStr(textTarget));
    }

    void SetData(string from)
    {
        var info = new StringInfo(from);

        objs.text.origin = from; // 同时set origin
        objs.text.stringInfo = info;
        // 减去剩下的：
        data.textSub.target = info.LengthInTextElements - data.textSub.remain;
        // 是否大于0：
        data.textSub.meetRemainLen = data.textSub.target > 0;

        if (!data.textSub.meetRemainLen)
            Log.Warning($"Tween {nameof(TweenType.TextSub)} 当前剩余长度不够 {data.textSub.target} !> 0 ，将不会进行实际补间操作");
        else
            // 然后这个前缀恒等于剩下的：
            // 这里只需要在合法时赋值，来到这里的Text.text至少有一个字符：
            objs.text.prefix = info.SubstringByTextElements(0, data.textSub.remain);
    }

    void InitTextSub(TextTarget textTarget, AniCore core)
    {
        if (Init(ref data.textSub.init)) return;

        InitTextCompo(textTarget, core);
        InitData(textTarget);
    }
}