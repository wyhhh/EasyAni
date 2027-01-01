using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomStrSetDouble(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetDouble;
        if (stageBegin) InitCustomStrSetDoubleOnBegin(core,ref data);

        InvokeSetter(core,TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    // 这里直接使用use getter就行：
    void InitCustomStrSetDoubleOnBegin(AniCore core,ref TextSetData<EDouble, double> data) => UseGetter(core, ref data);
}