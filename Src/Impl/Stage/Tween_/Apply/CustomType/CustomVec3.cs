using UnityEngine;

partial struct Tween_
{
    void ApplyCustomVec3(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customVec3, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            // 这里支持slerp：
            var val = this.data.customVec3.slerp ? Vector3.SlerpUnclamped(from, to, t) :
                Vector3.LerpUnclamped(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customVec3.snap);
            InvokeSetter(core,val);
        }
    }
}