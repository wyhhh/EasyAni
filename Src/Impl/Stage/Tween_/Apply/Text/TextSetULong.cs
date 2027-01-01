using System.Globalization;
using EasyAniLib;

partial struct Tween_
{
    void ApplyTextSetULong(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetULong;
        InitTextSet(data.textTarget, core, ref data.init);

        if (stageBegin) InitTextSetULongOnBegin(core,ref data, data.textTarget);

        SetTextTargetStr(data.textTarget, TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    void InitTextSetULongOnBegin(AniCore core, ref TextSetData<EULong, ulong> data, TextTarget textTarget)
    {
        if (UseGetter(core, ref data)) return;

        if (Reset(core, data.onLoop, ref data.reset)) return;

        ParseULongFrom(ref data, textTarget);
    }

    void ParseULongFrom(ref TextSetData<EULong, ulong> textSet, TextTarget textTarget)
    {
        if (textSet.setFrom) return;

        var str = GetTextTargetStr(textTarget);

        if (!ulong.TryParse(str, NumberStyles.Any, objs.provider, out var from))
        {
            from = 0;
            WarningParseError(str);
        }

        textSet.from = from;
    }
}