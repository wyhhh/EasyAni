#if EASYANI_TMP
using TMPro;
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
#region TextAdd

        Ani TextAddAndSet(string target)
        {
            core.CheckAndSetTween(TweenType.TextAdd);

            if (target == null) throw Log.NewArgumentNullException(nameof(target), $"在添加TextAdd Tween时，参数  {nameof(target)}  不能为null");

            _Stage().AddTextAdd(target);
            return this;
        }

#endregion

#region TextSub

        Ani TextSubAndSet(int remain)
        {
            AddTextSub(remain);
            return this;
        }

        internal void AddTextSub(int remain)
        {
            if (remain < 0)
                throw Log.NewArgumentOutOfRangeException(nameof(remain), $"在添加  {nameof(TextSub)}  Tween时， {nameof(remain)} 不能小于0");

            core.CheckAndSetTween(TweenType.TextSub);

            _Stage().AddTextSub(remain);
        }

#endregion

#region TextSet

        Ani TextSetIntAndSet(int? from, int to)
        {
            core.CheckAndSetTween(TweenType.TextSetInt);

            _Stage().AddTextSetInt(from, to, false);
            return this;
        }


        Ani TextSetLongAndSet(long? from, long to)
        {
            core.CheckAndSetTween(TweenType.TextSetLong);

            _Stage().AddTextSetLong(from, to, false);
            return this;
        }


        Ani TextSetULongAndSet(ulong? from, ulong to)
        {
            core.CheckAndSetTween(TweenType.TextSetULong);

            _Stage().AddTextSetULong(from, to, false);
            return this;
        }


        Ani TextSetFloatAndSet(float? from, float to)
        {
            core.CheckAndSetTween(TweenType.TextSetFloat);

            _Stage().AddTextSetFloat(from, to, false);
            return this;
        }


        Ani TextSetDoubleAndSet(double? from, double to)
        {
            core.CheckAndSetTween(TweenType.TextSetDouble);

            _Stage().AddTextSetDouble(from, to, false);
            return this;
        }


        Ani TextSetDecimalAndSet(decimal? from, decimal to)
        {
            core.CheckAndSetTween(TweenType.TextSetDecimal);

            _Stage().AddTextSetDecimal(from, to, false);
            return this;
        }


#endregion
    }
}