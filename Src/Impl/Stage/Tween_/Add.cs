using EasyAniLib;
using UnityEngine;

partial class Stage
{
    internal void AddMove(Vector3 targetOrOffset, bool offset)
    {
        // 这里每次对go进行null检查，防止为null：
        // 虽然有this Transform this的接口，但本质还是走的gameObject，所以这里一样需要检查：
        CheckGo(nameof(Ani.Move));

        tweens.Add(Tween_.FromVec3(TweenType.Move, targetOrOffset, offset));
        // 默认是global：
        core.initState.SetRecoverMove(false);
    }

    internal void AddScale(Vector3 targetOrOffset, bool offset)
    {
        CheckGo(nameof(Ani.Scale));

        tweens.Add(Tween_.FromVec3(TweenType.Scale, targetOrOffset, offset));

        // Scale都设置恢复位置
        core.initState.SetRecoverScale();
    }

    internal void AddRotateEuler(Vector3 targetOrOffset, bool offset)
    {
        CheckGo("RotateEuler");

        // 旋转默认是local：
        tweens.Add(Tween_.FromVec3(TweenType.RotateEuler,
            targetOrOffset, offset, true));

        // 同时set rotate：
        core.initState.SetRecoverRotate(true);
    }

    internal void AddRotate(Quaternion targetOrOffset, bool offset)
    {
        CheckGo(nameof(Ani.Rotation));

        tweens.Add(Tween_.FromQuat(TweenType.Rotate,
            targetOrOffset, offset, true));

        core.initState.SetRecoverRotate(true);
    }

    void CheckGo(string tween)
    {
        if (core.go == null)
            throw Ani.NewGoNotFoundException(core.name, tween);
    }

    // 添加默认的color tween：
    internal void AddColor(Color toOrOffset, bool offset, bool fade)
    {
        // 这里只需要传一个color target即可，因为target会在color tween启动时再次从
        // go compos中找：
        tweens.Add(Tween_.FromColor(ColorTarget.Auto, toOrOffset, offset, fade));

        // 因为这里是添加color default，而default是image，不需要mat对象，
        // 所以这里为null：
        // 这里前两个下标参数直接找就行了：
        core.initState.AddColorTarget(index, tweens.Count - 1, ColorTarget.Auto);
    }

    internal void AddAlpha(float toOrOffset, bool offset)
    {
        tweens.Add(Tween_.FromAlphaDefault(toOrOffset, offset));

        // 同样的，这里也需要添加到init state，好让它恢复：
        core.initState.AddAlphaTarget(Tween_.DefaultAlphaTarget);
    }

    internal void AddCustom(object target, object from, object to, bool getter)
    {
        tweens.Add(Tween_.FromCustom(target, from, to, core, index, getter));
        // 这里的index就是和对应的Ani一样，因为像sub stage本身就是stage
        // 的index传递给Ani结构体的
    }

    internal void AddCustomLite(LiteCb cb) => tweens.Add(Tween_.FromCustomLite(cb));

    internal void AddCustomStr(string target, bool add) => tweens.Add(Tween_.FromCustomStr(target, add));

    // 最基本的add Tween：
    internal void AddTween(Tween_ tween) => tweens.Add(tween);

    internal void AddCustomTypeGetter<V>(TweenType type, GetterCb<V> from, GetterCb<V> to) =>
        tweens.Add(Tween_.FromCustomTypeGetter(type, from, to));

    // 指定类型，添加target getter：
    internal void AddTargetGetter(TweenType type, GetterCb<string> target) =>
        tweens.Add(Tween_.FromTargetGetter(type, target));

    internal void AddTextAdd(string target)
    {
        tweens.Add(Tween_.FromTextAdd(target));
        // 注意Text组件本身不需要恢复，不像color，可能是下次再从
        // 初始状态开始插值，
    }

    internal void AddTextSub(int remain)
    {
        tweens.Add(Tween_.FromTextSub(remain));
    }

    internal void AddTextSetInt(int? from, int to, bool str)
    {
        tweens.Add(Tween_.FromTextSetInt(from, to, str));
    }

    internal void AddTextSetLong(long? from, long to, bool str)
    {
        tweens.Add(Tween_.FromTextSetLong(from, to, str));
    }

    internal void AddTextSetULong(ulong? from, ulong to, bool str)
    {
        tweens.Add(Tween_.FromTextSetULong(from, to, str));
    }

    internal void AddTextSetFloat(float? from, float to, bool str)
    {
        tweens.Add(Tween_.FromTextSetFloat(from, to, str));
    }

    internal void AddTextSetDouble(double? from, double to, bool str)
    {
        tweens.Add(Tween_.FromTextSetDouble(from, to, str));
    }

    internal void AddTextSetDecimal(decimal? from, decimal to, bool str)
    {
        tweens.Add(Tween_.FromTextSetDecimal(from, to, str));
    }
}