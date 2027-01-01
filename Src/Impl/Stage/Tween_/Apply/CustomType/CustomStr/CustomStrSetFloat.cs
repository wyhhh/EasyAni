using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomStrSetFloat(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetFloat;
        if (stageBegin) InitCustomStrSetFloatOnBegin(core,ref data);

        InvokeSetter(core,TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    // 这里直接使用use getter就行：
    void InitCustomStrSetFloatOnBegin(AniCore core,ref TextSetData<EFloat, float > data) => UseGetter(core, ref data);
}