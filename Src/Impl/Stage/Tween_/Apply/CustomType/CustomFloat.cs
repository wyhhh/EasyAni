using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyCustomFloat(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core, ref data.customFloat, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core, from, to, t);
        else
        {
            var val = Tween.FloatLerp(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customFloat.snap);
            InvokeSetter(core, val);
        }
    }
}