using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomSByte(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customSByte, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.SByteLerp(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customSByte.snap);
            InvokeSetter(core,val);
        }
    }
}