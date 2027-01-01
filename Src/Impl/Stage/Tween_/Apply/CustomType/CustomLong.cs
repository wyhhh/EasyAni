using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomLong(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customLong, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.LongLerp(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customLong.snap);
            InvokeSetter(core,val);
        }
    }
}