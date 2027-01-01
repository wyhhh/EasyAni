using EasyAniLib;

partial struct Tween_
{
    // 这里没有int因为init的是text compo，这里不需要：
    // 然后也没有reset，因为虽然有getter，但是只有有必定是每轮
    // 都有调用更新from/to的，而不是关了就不更新了，这不符合逻辑：
    void ApplyCustomStrSetInt(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetInt;
        if (stageBegin) InitCustomStrSetIntOnBegin(core,ref data);

        // 直接设置即可：
        InvokeSetter(core,TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    // 这里直接使用use getter就行：
    void InitCustomStrSetIntOnBegin(AniCore core,ref TextSetData<EInt, int> data) => UseGetter(core, ref data);
}