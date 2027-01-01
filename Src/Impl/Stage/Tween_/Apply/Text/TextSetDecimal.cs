using System.Globalization;
using EasyAniLib;

partial struct Tween_
{
    void ApplyTextSetDecimal(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetDecimal;
        InitTextSet(data.textTarget, core, ref data.init);

        if (stageBegin) InitTextSetDecimalOnBegin(core, ref data, data.textTarget);

        SetTextTargetStr(data.textTarget, TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    void InitTextSetDecimalOnBegin(AniCore core, ref TextSetData<EDecimal, decimal> data, TextTarget textTarget)
    {
        if (UseGetter(core, ref data)) return;

        if (Reset(core, data.onLoop, ref data.reset)) return;

        ParseDecimalFrom(ref data, textTarget);
    }

    void ParseDecimalFrom(ref TextSetData<EDecimal, decimal> textSet, TextTarget textTarget)
    {
        if (textSet.setFrom) return;

        var str = GetTextTargetStr(textTarget);

        if (!decimal.TryParse(str, NumberStyles.Any, objs.provider, out var from))
        {
            from = 0;
            WarningParseError(str);
        }

        textSet.from = from;
    }
}