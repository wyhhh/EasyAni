using UnityEngine;

partial struct Tween_
{
    void ApplyCustomVec4(AniCore core,bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customVec4, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = Vector4.LerpUnclamped(from, to, t);
                       
            val = SnapArith(core, val, stageBegin, ref this.data.customVec4.snap);
            InvokeSetter(core,val);
        }
    }
}