using System;
using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyRotate(AniCore core, bool stageBegin, float t, bool swap)
    {
        if (stageBegin) InitRotateOnBegin(core);

        var quat = ChooseLerpQuat(t, swap);

        // 这里不要先转euler再用Vec3版的，因为可能会有万向锁等问题：
        switch (data.quat.quatType)
        {
            case QuatSnapType.None: break;
            case QuatSnapType.Euler:
                quat = SnapEuler(core, quat, stageBegin);
                break;
            case QuatSnapType.Angle:
                quat = SnapAngle(core, quat, stageBegin);
                break;
            case QuatSnapType.Vec3:
                quat = SnapQuatVec3(core, stageBegin, quat);
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }

        if (data.quat.local) core.ts.localRotation = quat;
        else core.ts.rotation = quat;
    }

    void InitRotateOnBegin(AniCore core)
    {
        if (Reset(core, data.quat.onLoop, ref data.quat.reset)) return;

        SetRotateFrom(core);
        SetQuatTo();
    }

    void SetRotateFrom(AniCore ani)
    {
        if (!data.quat.setFrom)
            data.quat.from = data.quat.local ? ani.ts.localRotation : ani.ts.rotation;
    }
}