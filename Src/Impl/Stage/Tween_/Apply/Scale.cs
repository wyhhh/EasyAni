using EasyAniLib;

partial struct Tween_
{
    void ApplyScale(AniCore core, bool stageBegin, float t, bool swap)
    {
        if (stageBegin) InitScaleOnBegin(core);

        var scale = ChooseLerpVec3(t, swap);

        scale = SnapArith(core, scale, stageBegin, ref data.vec3.snap);

        core.ts.localScale = scale;
    }

    void InitScaleOnBegin(AniCore core)
    {
        if (Reset(core, data.vec3.resetRound, ref data.vec3.reset)) return;

        SetScaleFrom(core);
        SetVec3To();
    }

    void SetScaleFrom(AniCore ani)
    {
        if (!data.vec3.setFrom) data.vec3.from = ani.ts.localScale;
    }
}