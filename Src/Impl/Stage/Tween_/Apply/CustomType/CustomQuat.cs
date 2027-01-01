using UnityEngine;

partial struct Tween_
{
    void ApplyCustomQuat(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customQuat, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core, from, to, t);
        else
        {
            var val = data.customQuat.slerp ? Quaternion.SlerpUnclamped(from, to, t) :
                Quaternion.LerpUnclamped(from, to, t);

            InvokeSetter(core, val);
        }
    }
}