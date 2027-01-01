using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomDecimal(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customDecimal, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = EasyAniLib.Tween.DecimalLerp(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customDecimal.snap);
            InvokeSetter(core,val);
        }
    }
}