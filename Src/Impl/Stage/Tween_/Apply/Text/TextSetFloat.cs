using System.Globalization;
using EasyAniLib;

partial struct Tween_
{
    void ApplyTextSetFloat(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetFloat;
        InitTextSet(data.textTarget, core, ref data.init);

        if (stageBegin) InitTextSetFloatOnBegin(core,ref data, data.textTarget);

        SetTextTargetStr(data.textTarget, TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    void InitTextSetFloatOnBegin(AniCore core, ref TextSetData<EFloat, float> data, TextTarget textTarget)
    {
        if (UseGetter(core, ref data)) return;

        if (Reset(core, data.onLoop, ref data.reset)) return;

        ParseFloatFrom(ref data, textTarget);
    }

    void ParseFloatFrom(ref TextSetData<EFloat, float> textSet, TextTarget textTarget)
    {
        if (textSet.setFrom) return;

        var str = GetTextTargetStr(textTarget);

        if (!float.TryParse(str, NumberStyles.Any, objs.provider, out var from))
        {
            from = 0;
            WarningParseError(str);
        }

        textSet.from = from;
    }
}