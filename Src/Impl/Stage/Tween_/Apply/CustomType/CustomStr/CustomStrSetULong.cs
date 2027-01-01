using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomStrSetULong(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetULong;
        if (stageBegin) InitCustomStrSetULongOnBegin(core,ref data);

        InvokeSetter(core,TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    // 这里直接使用use getter就行：
    void InitCustomStrSetULongOnBegin(AniCore core,ref TextSetData<EULong, ulong> data) => UseGetter(core, ref data);
}