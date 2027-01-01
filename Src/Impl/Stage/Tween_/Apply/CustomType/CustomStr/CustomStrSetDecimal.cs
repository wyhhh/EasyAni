using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomStrSetDecimal(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetDecimal;
        if (stageBegin) InitCustomStrSetDecimalOnBegin(core, ref data);

        InvokeSetter(core,TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    // 这里直接使用use getter就行：
    void InitCustomStrSetDecimalOnBegin(AniCore core, ref TextSetData<EDecimal, decimal> data) =>
        UseGetter(core, ref data);
}