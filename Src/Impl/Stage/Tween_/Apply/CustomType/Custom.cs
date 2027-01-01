using EasyAniLib;

partial struct Tween_
{
    void ApplyCustom(AniCore core, bool stageBegin, float t, bool swap)
    {
        // 必定是一样的：
        Assert.That(core.Equals(objs.custom.ctx.core));
        // 先赋值t：
        objs.custom.ctx.t = t;
        objs.custom.ctx.stageBegin = stageBegin;
        objs.custom.ctx.swap = swap;

        // 再调用即可，具体的逻辑在apply实现中：
        ((CustomApply)objs.custom.apply)(ref objs.custom.ctx);
    }

    void ApplyCustomLite(AniCore core, bool stageBegin, float t, bool swap)
    {
        // 直接调用即可，剩下不用管了：
        objs.custom.liteCb.InvokeRaw(core.CurAni(), t, stageBegin, swap);
    }
}

namespace EasyAniLib
{
    partial struct Ani
    {
        internal Ani AddApply<T, V>(TargetApply<T, V> apply)
        {
            if (apply == null) throw Log.NewArgumentNullException(nameof(apply), $"在添加 {nameof(CustomLite)} Tween 时，{nameof(TargetApply<T, V>)} 函数不能为 null");

            ref var custom = ref StageLastTween().objs.custom;

            custom.ctx.cb = apply;
            custom.apply = (CustomApply)Apply;
            return this;

            // 这里虽然需要一个空的泛型类 + 一个借用泛型强转的方法
            // 但实际我觉得最终优化只会有一个从这个方法到委托的new的
            // alloc，就是和普通的静态方法到委托的alloc一样，那么算上
            // 传参的委托的alloc，只有两个委托的地方需要alloc，可以接受：
            static void Apply(ref CustomCtx ctx)
            {
                var ani = new Ani(ctx.index, ctx.core);
                var apply = (TargetApply<T, V>)ctx.cb;
                var target = (T)ctx.target;
                V from, to;

                // 如果是getter同时是第一帧：
                if (ctx is { stageBegin: true, fromGetter: not null }
                    // 如果满足前面的条件，那么在没有init下必定要init；如果已经init了
                    // 那么再根据是否要ResetOnStage去确定要不要继续初始化：
                    && (!ctx.reset || Tween_.NeedReset(ctx.core, ctx.onLoop)))
                {
                    // 这里都不会为null：
                    from = ((TargetGetter<T, V>)ctx.fromGetter)(new(ani, target));
                    to = ((TargetGetter<T, V>)ctx.toGetter)(new(ani, target));

                    ctx.from = from;
                    ctx.to = to;
                    ctx.reset = true;
                }
                // 如果没有启用getter，那么正常读from和to即可：
                else (from, to) = ((V)ctx.from, (V)ctx.to);

                if (ctx.swap) (from, to) = (to, from);

                // 这里直接调用，并不捕获异常，让异常自然流出，
                // 防止静默处理：
                apply(new(ani, target, from, to, ctx.t));
            }
        }
    }
}