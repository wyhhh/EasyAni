using System.Globalization;
using EasyAniLib;

partial struct Tween_
{
    void ApplyTextSetInt(AniCore core, bool stageBegin, float t, bool swap)
    {
        ref var data = ref this.data.textSetInt;
        InitTextSet(data.textTarget, core, ref data.init);

        if (stageBegin) InitTextSetIntOnBegin(core,ref data, data.textTarget);

        SetTextTargetStr(data.textTarget, TextSetImpl(ref data, core, stageBegin, t, swap));
    }

    void InitTextSetIntOnBegin(AniCore core, ref TextSetData<EInt, int> data, TextTarget textTarget)
    {
        // 如果使用了getter，那么直接调用获得：
        if (UseGetter(core, ref data)) return;

        // 注意这里不受reset的影响了：
        if (Reset(core, data.onLoop, ref data.reset)) return;

        ParseIntFrom(ref data, textTarget);
    }

    bool UseGetter<A, T>(AniCore core,ref TextSetData<A, T> data) where A : struct, IArith<A, EFloat, T> where T : struct
    {
        if (objs.custom.ctx.fromGetter != null)
        {
            // 然后调用：
            data.from.Set(objs.custom.GetFromGetterCb<T>().InvokeRaw(core.CurAni()));
            data.to.Set(objs.custom.GetToGetterCb<T>().InvokeRaw(core.CurAni()));
            return true;
        }

        return false;
    }

    void ParseIntFrom(ref TextSetData<EInt, int> textSet, TextTarget textTarget)
    {
        // 这里加上return即可，因为在构造时已经设置了from：
        if (textSet.setFrom) return;

        var str = GetTextTargetStr(textTarget);

        // 这里我们使用any：
        if (!int.TryParse(str, NumberStyles.Any, objs.provider, out var from))
        {
            from = 0;
            WarningParseError(str);
        }

        textSet.from = from;
    }

    void InitTextSet(TextTarget textTarget, AniCore core, ref bool init)
    {
        if (Init(ref init)) return;

        // set也需要先获得组件：
        InitTextCompo(textTarget, core);
    }

    static void WarningParseError(string content) =>
        Log.Warning($"在调用  {nameof(Ani.TextSet)}  Tween时，解析原文本数字时` {content} `出错，已重置为默认值0");
}