using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomShort(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customShort, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.ShortLerp(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customShort.snap);
            InvokeSetter(core,val);
        }
    }
}