using EasyAniLib;

partial struct Tween_
{
    void ApplyCustomDouble(AniCore core,bool stageBegin, float t, bool swap)
    {
        var (from, to) = GetFromTo(core,ref data.customDouble, stageBegin, swap);

        if (objs.custom.isApply) InvokeApply(core,from, to, t);
        else
        {
            var val = EasyAniLib.Tween.DoubleLerp(from, to, t);
                       
            val = SnapArith(core, val, stageBegin, ref this.data.customDouble.snap);
            InvokeSetter(core,val);
        }
    }
}