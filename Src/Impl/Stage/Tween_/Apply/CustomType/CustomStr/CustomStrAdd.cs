using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyCustomStrAdd(AniCore core, bool stageBegin, float t, bool swap)
    {
        InitCustomStrAdd();
        if (stageBegin) InitCustomStrAddOnBegin(core);

        ref var data = ref this.data.textAdd;
        var len = GetTextLen(core, stageBegin, t, data.target, ref data.snap, swap);

        var slice = SliceAddStr(ref data, len);

        // 这里只有setter，最后切完后set即可：
        InvokeSetter(core,slice);
    }

    string SliceAddStr(ref TextAddVal val, int len)
    {
        string slice;

        // 不管哪种模式，只要上一个长度相等，那么都返回已经存储的str：
        if (val.lastLen == len) slice = objs.text.lastStr;
        else
        {
            // backward从后面开始切：
            slice = val.backward ? objs.text.stringInfo.SubstringByTextElements(val.target - len) :
                // 这里就是简单的subString切len即可：
                objs.text.stringInfo.SubstringByTextElements(0, len);

            val.lastLen = len;
            objs.text.lastStr = slice;
        }

        return slice;
    }

    // 这里就是用text add的：
    void InitCustomStrAddOnBegin(AniCore core)
    {
        // 每次初始化为0
        data.textAdd.lastLen = 0;
        // 每次更新下上一个str为""
        objs.text.lastStr = "";

        // 第二种情况就是如果有getter时，那么在每次第一帧时都
        // 需要再次获取下：
        if (objs.custom.ctx.toGetter != null)
            // 然后调用to getter：
            InitTextAddTarget(objs.custom.GetToGetterCb<string>()
                .InvokeRaw(core.CurAni()));
    }

    // 参数都是用的text add的：
    void InitCustomStrAdd()
    {
        if (Init(ref data.textAdd.init)) return;

        // 这里分两种情况，如果是没有getter时，那么只需要设置一次：
        if (objs.custom.ctx.toGetter == null)
            InitTextAddTarget(objs.text.target);
    }
}