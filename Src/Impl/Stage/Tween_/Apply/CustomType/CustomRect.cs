using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomRect(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core, ref data.customRect, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core, from, to, t);
        else
        {
            var val = from.RectLerp(to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customRect.snap);
            InvokeSetter(core, val);
        }
    }
}