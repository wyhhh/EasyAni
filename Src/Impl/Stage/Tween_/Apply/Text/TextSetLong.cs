using System.Globalization;
using EasyAniLib;

partial struct Tween_
{
    void ApplyTextSetLong(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetLong;
        InitTextSet(data.textTarget, core, ref data.init);

        if (stageBegin) InitTextSetLongOnBegin(core,ref data, data.textTarget);

        SetTextTargetStr(data.textTarget, TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    void InitTextSetLongOnBegin(AniCore core, ref TextSetData<ELong, long> data, TextTarget textTarget)
    {
        if (UseGetter(core, ref data)) return;

        if (Reset(core, data.onLoop, ref data.reset)) return;

        ParseLongFrom(ref data, textTarget);
    }

    void ParseLongFrom(ref TextSetData<ELong, long> textSet, TextTarget textTarget)
    {
        if (textSet.setFrom) return;

        var str = GetTextTargetStr(textTarget);

        if (!long.TryParse(str, NumberStyles.Any, objs.provider, out var from))
        {
            from = 0;
            WarningParseError(str);
        }

        textSet.from = from;
    }
}