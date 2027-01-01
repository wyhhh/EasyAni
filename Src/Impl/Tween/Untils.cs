using UnityEngine;

namespace EasyAniLib
{

    partial class Tween
    {
        
        static Ani SpeedLerpImpl(Ani target, float from, float to, float time, bool includeWiths)
        {
            if (target.isInvalid)
                throw Log.NewInvalidOperationException($"在调用 {nameof(SpeedLerp)} 时传入的 {nameof(target)} Ani 无效（Null 或过期），请确认");

            return Ani.Stage(time).CustomFloat(from, to).Setter(static c =>
            {
                var (target, includeWiths) = (c.ani.ctx.a1, c.ani.ctx.b1);
                // 现在有了这个，直接用这个即可：
                // /这里每帧都要检查，因为这个target随时可能过期：
                target.SpeedCtrl(c.val, includeWiths);
            }).ctx.A1(target).B(includeWiths).ani;
        }
    }
}