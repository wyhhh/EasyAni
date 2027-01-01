using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomChar(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customChar, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Tween.CharLerp(from, to, t);
            val = SnapArithUnsigned(core, val, stageBegin, ref data.customChar.snap);

            InvokeSetter(core,val);
        }
    }
}