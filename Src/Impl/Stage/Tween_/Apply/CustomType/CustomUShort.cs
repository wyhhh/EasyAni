using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomUShort(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customUshort, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.UShortLerp(from, to, t);

            val = SnapArithUnsigned(core, val, stageBegin, ref this.data.customUshort.snap);
            InvokeSetter(core,val);
        }
    }
}