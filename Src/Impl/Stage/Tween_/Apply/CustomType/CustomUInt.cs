using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomUInt(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customUint, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.UIntLerp(from, to, t);

            val = SnapArithUnsigned(core, val, stageBegin, ref this.data.customUint.snap);
            InvokeSetter(core,val);
        }
    }
}