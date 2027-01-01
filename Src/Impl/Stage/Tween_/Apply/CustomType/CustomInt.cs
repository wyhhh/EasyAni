using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomInt(AniCore core, bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customInt,
            stageBegin, swap);

        // 这里的apply和setter的差别只是一个需要提前计算
        // 一个直接apply，即把怎么插值的权利交给了用户：
        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = EasyAniLib.Tween.IntLerp(from, to, t);

            val = SnapArith(core, val, stageBegin, ref this.data.customInt.snap);
            InvokeSetter(core,val);
        }
    }
}