using UnityEngine;

partial struct Tween_
{
    void ApplyCustomVec2(AniCore core,bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customVec2, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Vector2.LerpUnclamped(from, to, t);
                       
            val = SnapArith(core, val, stageBegin, ref this.data.customVec2.snap);
            InvokeSetter(core,val);
        }
    }
}