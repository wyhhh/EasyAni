using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomByte(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core, ref data.customByte, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core, from, to, t);
        else
        {
            var val = Tween.ByteLerp(from, to, t);

            val = SnapArithUnsigned(core, val, stageBegin, ref data.customByte.snap);
            InvokeSetter(core, val);
        }
    }
}