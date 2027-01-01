using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyRotateEuler(AniCore core, bool stageBegin, float t, bool swap)
    {
        if (stageBegin) InitRotateEulerOnBegin(core);

        var angles = ChooseLerpVec3(t, swap);

        // 这里虽然是Rotate，但是使用的都是Vec3Data：
        angles = SnapArith(core, angles, stageBegin, ref data.vec3.snap);

        if (data.vec3.local) core.ts.localEulerAngles = angles;
        else core.ts.eulerAngles = angles;
    }
    

    void InitRotateEulerOnBegin(AniCore core)
    {
        if (Reset(core, data.vec3.resetRound, ref data.vec3.reset)) return;

        SetRotateEulerFrom(core);
        SetVec3To();
        
     
    }

    void SetRotateEulerFrom(AniCore ani)
    {
        if (!data.vec3.setFrom)
            data.vec3.from = data.vec3.local ? ani.ts.localEulerAngles : ani.ts.eulerAngles;
    }
}