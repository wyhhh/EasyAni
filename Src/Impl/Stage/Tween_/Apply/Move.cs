using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyMove(AniCore core, bool stageBegin, float t, bool swap)
    {
        if (stageBegin) InitMoveOnBegin(core);

        var pos = ChooseLerpVec3(t, swap);

        pos = SnapArith(core, pos, stageBegin, ref data.vec3.snap);
        
        if (data.vec3.local) core.ts.localPosition = pos;
        else core.ts.position = pos;
    }

    void InitMoveOnBegin(AniCore core)
    {
        if (Reset(core, data.vec3.resetRound, ref data.vec3.reset)) return;

        SetMoveFrom(core);
        SetVec3To();
    }

    void SetMoveFrom(AniCore core)
    {
        // 如果没有set，那么设置from为pos或localPos：
        // 相对值：
        if (!data.vec3.setFrom) 
            data.vec3.from = data.vec3.local ? 
                core.ts.localPosition : core.ts.position;
    }
}