using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomULong(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customUlong, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.ULongLerp(from, to, t);

            val = SnapArithUnsigned(core, val, stageBegin, ref this.data.customUlong.snap);
            InvokeSetter(core,val);
        }
    }
}