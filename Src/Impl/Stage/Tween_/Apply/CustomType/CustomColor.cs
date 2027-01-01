using UnityEngine;

partial struct Tween_
{
    void ApplyCustomColor(AniCore core,bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customColor, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Color.LerpUnclamped(from, to, t);
                       
            val = SnapArith(core, val, stageBegin, ref this.data.customColor.snap);
            InvokeSetter(core,val);
        }
    }
}