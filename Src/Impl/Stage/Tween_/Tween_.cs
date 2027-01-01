using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    internal EaseSet ease;
    internal CycleSet cycle;
    /* 数据区 */
    // 这里存放纯值类型，因为C#的Union不能同时存引用：
    internal TweenData data;
    // 这里存放引用类型：
    internal Objs objs;
    internal TweenType type;
    internal float offset; // 当前tween最后进度的偏移是？
    internal bool ignore; // 是否忽略掉当前Tween？

    internal static Tween_ FromVec3(TweenType type, Vector3 toOrOffset, bool offset, bool local = false) => new()
    {
        type = type,
        data = new() { vec3 = new() { toOrOffset = toOrOffset, useOffset = offset, local = local } }
    };

    internal static Tween_ FromQuat(TweenType type, Quaternion targetOrOffset, bool offset
        , bool local) => new()
    {
        type = type,
        data = new()
        {
            quat = new()
            {
                toOrOffset = targetOrOffset,
                useOffset = offset,
                local = local
            }
        }
    };

    internal static Tween_ FromAlphaDefault(float toOrOffset, bool offset) => new()
    {
        type = TweenType.Alpha,
        data = new()
        {
            alpha = new()
            {
                toOrOffset = toOrOffset,
                alphaTarget = DefaultAlphaTarget,
                useOffset = offset
            }
        }
    };

    // 这里需要手动传入target：
    internal static Tween_ FromColor(ColorTarget colorTarget, Color toOrOffset, bool offset, bool fade) => new()
    {
        type = TweenType.Color,
        data = new()
        {
            color = new()
            {
                toOrOffset = toOrOffset,
                colorTarget = colorTarget,
                fade = fade,
                useOffset = offset
            }
        }
    };

    // 这里只是第一轮，后面还需要添加数据：
    internal static Tween_ FromCustom(object target, object from, object to,
        AniCore core, int index, bool getter) => new()
    {
        type = TweenType.Custom,
        objs = new()
        {
            custom = new()
            {
                ctx = new()
                {
                    target = target,
                    // 这里的两个如果是getter，那么为null
                    from = getter ? null : from,
                    to = getter ? null : to,
                    // 这样写保证正确赋值而不用写if-else
                    fromGetter = getter ? from : null,
                    toGetter = getter ? to : null,
                    core = core,
                    index = index,
                }
            }
        }
    };

    internal static Tween_ FromCustomLite(LiteCb cb) => new()
    {
        type = TweenType.CustomLite,
        objs = new()
        {
            // 然后从这里开始把它拆解下：
            custom = new()
            {
                apply = cb.captured,

                ctx = new()
                {
                    cb = cb.cb,
                    target = cb.arg
                }
            }
        }
    };

    internal static Tween_ FromCustomTypeGetter<V>(TweenType type, GetterCb<V> from, GetterCb<V> to) => new()
    {
        type = type,
        objs = new()
        {
            custom = new()
            {
                // 拆解：
                ctx = new()
                {
                    fromGetter = from.cb,
                    toGetter = to.cb,
                },
                fromCaptured = from.captured,
                toCaptured = to.captured,
                fromArg = from.arg,
                toArg = to.arg,
            }
        }
    };

    // add：不是add就是sub：
    internal static Tween_ FromCustomStr(string target, bool add) => new()
    {
        type = add ? TweenType.CustomStrAdd : TweenType.CustomStrSub,
        objs = new()
        {
            text = new()
            {
                target = target
            }
        }
    };

    // target getter统一都是用的custom的数据：
    internal static Tween_ FromTargetGetter(TweenType type, GetterCb<string> target) => new()
    {
        type = type,
        objs = new()
        {
            custom = new()
            {
                ctx = new()
                {
                    toGetter = target.cb,
                },
                toCaptured = target.captured,
                toArg = target.arg,
            }
        }
    };

    internal static Tween_ FromType(TweenType type) => new() { type = type };

    internal static Tween_ FromTextAdd(string target) => new()
    {
        type = TweenType.TextAdd,
        objs = new()
        {
            text = new()
            {
                target = target
            }
        }
    };

    internal static Tween_ FromTextSub(int remain) => new()
    {
        type = TweenType.TextSub,
        data = new()
        {
            textSub = new()
            {
                remain = remain
            }
        }
    };

    // 这里和str set int公用data参数：
    internal static Tween_ FromTextSetInt(int? from, int to, bool str)
    {
#if UNITY_EDITOR
        // 这里就是如果是str，那么一定有值，因为str set没有目标能够
        // 去获得from，只有用户传进来：
        if (str) Assert.That(from.HasValue);
#endif
        return new Tween_
        {
            type = str ? TweenType.CustomStrSetInt : TweenType.TextSetInt,
            data = new()
            {
                textSetInt = new()
                {
                    to = to, from = from ?? 0, setFrom = from.HasValue
                }
            }
        };
    }

    internal static Tween_ FromTextSetLong(long? from, long to, bool str) => new()
    {
        type = str ? TweenType.CustomStrSetLong : TweenType.TextSetLong,
        data = new() { textSetLong = new() { to = to, from = from ?? 0, setFrom = from.HasValue } }
    };

    internal static Tween_ FromTextSetULong(ulong? from, ulong to, bool str) => new()
    {
        type = str ? TweenType.CustomStrSetULong : TweenType.TextSetULong,
        data = new() { textSetULong = new() { to = to, from = from ?? 0, setFrom = from.HasValue } }
    };

    internal static Tween_ FromTextSetFloat(float? from, float to, bool str) => new()
    {
        type = str ? TweenType.CustomStrSetFloat : TweenType.TextSetFloat,
        data = new() { textSetFloat = new() { to = to, from = from ?? 0, setFrom = from.HasValue } }
    };

    internal static Tween_ FromTextSetDouble(double? from, double to, bool str) => new()
    {
        type = str ? TweenType.CustomStrSetDouble : TweenType.TextSetDouble,
        data = new() { textSetDouble = new() { to = to, from = from ?? 0, setFrom = from.HasValue } }
    };

    internal static Tween_ FromTextSetDecimal(decimal? from, decimal to, bool str) => new()
    {
        type = str ? TweenType.CustomStrSetDecimal : TweenType.TextSetDecimal,
        data = new() { textSetDecimal = new() { to = to, from = from ?? 0, setFrom = from.HasValue } }
    };

    internal const AlphaTarget DefaultAlphaTarget = AlphaTarget.CanvasGroup;

    static bool Init(ref bool init)
    {
        if (init) return true;

        init = true;
        return false;
    }

    // 这里判断就是说如果没有reset，那么必定要reset一次；
    // 或者已经reset过了，但是设置了reset on loop，那么
    // 还需要再reset，即返回false：
    static bool Reset(AniCore core, Round onLoop, ref bool reset)
    {
        if (!reset || NeedReset(core, onLoop))
        {
            reset = true;
            return false;
        }

        return true;
    }

    // 当前是否跳过这次的Snap？
    // 那么在最后一帧和需要对齐end时才skip：
    static bool SkipSnap(bool useSnap, AniCore core, bool alignEnd) => !useSnap || SkipLastSnap(core, alignEnd);

    // 这里只是单独判断是否需要跳过最后次的snap：
    static bool SkipLastSnap(AniCore core, bool alignEnd) => core.isStageLast && alignEnd;
}