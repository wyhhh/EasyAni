partial struct Tween_
{
    void ApplyCustomStrSub(AniCore core, bool stageBegin, float t, bool swap)
    {
        // 这里和str add是一样的：
        InitCustomStrAdd();
        if (stageBegin) InitCustomStrAddOnBegin(core);
        
        ref var data = ref this.data.textAdd;
        var len = GetTextLen(core, stageBegin, t, data.target, ref data.snap, swap);

        // 这里和add的差别只有这里：
        var slice = SliceSubStr(ref data, len);

        InvokeSetter(core,slice);
    }

    string SliceSubStr(ref TextAddVal val, int len)
    {
        string slice;

        // 不管哪种模式，只要上一个长度相等，那么都返回已经存储的str：
        if (val.lastLen == len) slice = objs.text.lastStr;
        else
        {
            // 同样的，在backward时也需要判断空串的情况，因为len已经越界了：
            slice = val.backward ? len == val.target ? "" :
                    objs.text.stringInfo.SubstringByTextElements(len, val.target - len) :
                objs.text.stringInfo.SubstringByTextElements(0, val.target - len);

            val.lastLen = len;
            objs.text.lastStr = slice;
        }

        return slice;
    }
}