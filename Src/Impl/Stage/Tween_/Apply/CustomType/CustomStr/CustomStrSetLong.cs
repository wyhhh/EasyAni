using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomStrSetLong(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetLong;
        if (stageBegin) InitCustomStrSetLongOnBegin(core,ref data);

        InvokeSetter(core,TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    // 这里直接使用use getter就行：
    void InitCustomStrSetLongOnBegin(AniCore core,ref TextSetData<ELong, long> data) => UseGetter(core, ref data);
}