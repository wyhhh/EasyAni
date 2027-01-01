using System.Globalization;
using EasyAniLib;

partial struct Tween_
{
    void ApplyTextSetDouble(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetDouble;
        InitTextSet(data.textTarget, core, ref data.init);

        if (stageBegin) InitTextSetDoubleOnBegin(core,ref data, data.textTarget);

        SetTextTargetStr(data.textTarget, TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    void InitTextSetDoubleOnBegin(AniCore core, ref TextSetData<EDouble, double> data, TextTarget textTarget)
    {
        if (UseGetter(core, ref data)) return;

        if (Reset(core, data.onLoop, ref data.reset)) return;

        ParseDoubleFrom(ref data, textTarget);
    }

    void ParseDoubleFrom(ref TextSetData<EDouble, double> textSet, TextTarget textTarget)
    {
        if (textSet.setFrom) return;

        var str = GetTextTargetStr(textTarget);

        if (!double.TryParse(str, NumberStyles.Any, objs.provider, out var from))
        {
            from = 0;
            WarningParseError(str);
        }

        textSet.from = from;
    }
}