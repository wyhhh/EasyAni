using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    // 这里专给QuatVec3使用，因为quat的已经检查useSnap选项了：
    static Vector3 SnapVec3Impl(Vector3 val, bool stageBegin, ref Vector3 snap, Vector3 step, SnapMode mode)
    {
        // 只需要在第一帧的时候初始化位置：
        if (stageBegin)
        {
            snap = val;
            return val;
        }

        // 计算增量，对增量做Snap变换得到变换后的增量：
        var delta = (val - snap).Snap(step, mode);

        if (delta != Vector3.zero)
        {
            val = snap + delta;
            snap = val;
        }
        else val = snap;

        return val;
    }

    // 如果是偏移量，那么加上初始值：
    void SetVec3To()
    {
        // 这里应该是原始的+from，因为如果用户停止后重新计算，
        // 如果是直接在to上加，那么就是累加了，就不对了：
        data.vec3.to = data.vec3.useOffset
            ? data.vec3.from + data.vec3.toOrOffset * (data.vec3.negativeBy ? -1f : 1f)
            : data.vec3.toOrOffset;
    }

    // 自动选择对应lerp方法：
    Vector3 ChooseLerpVec3(float t, bool swap)
    {
        var (from, to) = swap ? (data.vec3.to, data.vec3.from) : (data.vec3.from, data.vec3.to);

        return data.vec3.slerp ? Vector3.SlerpUnclamped(from, to, t)
            : Vector3.LerpUnclamped(from, to, t);
    }

    // 如果是偏移量，那么加上初始值：
    void SetColorTo()
    {
        data.color.to = data.color.useOffset
            ? data.color.from + data.color.toOrOffset * (data.color.negativeBy ? -1f : 1f)
            : data.color.toOrOffset;
    }

    // color是没有slerp的：
    Color ColorLerp(float t, bool reverse)
    {
        var (from, to) = reverse ? (data.color.to, data.color.from) : (data.color.from, data.color.to);
        return Color.LerpUnclamped(from, to, t);
    }

    (T, T) GetFromTo<A, S, T>(AniCore core, ref CustomData<A, S, T> data, bool stageBegin, bool swap) where A : struct, IArith<A, S, T> where S : struct, IStep where T : struct
    {
        ref var custom = ref objs.custom;
        ref var c = ref custom.ctx;

        // 先尝试init，这里只需要判断一个from getter不为null即可，因为在传参时保证
        // 都不为null：
        if (stageBegin && c.fromGetter != null && (!c.reset || NeedReset(core, c.onLoop)))
        {
            // 通过getter获得：
            data.from = custom.GetFromGetterCb<T>().InvokeRaw(core.CurAni());
            data.to = custom.GetToGetterCb<T>().InvokeRaw(core.CurAni());
            
            c.reset = true;
        }

        return swap ? (data.to, data.from) : (data.from, data.to);
    }

    // 是否需要reset？取决于当前是奇数轮还是偶数轮：
    internal static bool NeedReset(AniCore core, Round round)
    {

        return round switch
        {
            Round.Both => true,
            Round.Even => core.isEvenRound,
            Round.Odd => core.isOddRound,
            _ => false
        };
    }

    // 调用setter即可：
    void InvokeSetter<V>(AniCore core, V val) =>
        objs.custom.GetSetterCb<V>().InvokeRaw(core.CurAni(), val);

    // 调用customType的apply：
    void InvokeApply<V>(AniCore core, V from, V to, float t) where V : struct =>
        objs.custom.GetApplyCb<V>().InvokeRaw(core.CurAni(), from, to, t);

    // A代表IArith，通过传入指定参数，每帧自动实现Snap后的结果，
    // 这就是一套标准的相对值的通用Snap实现：
    static A SnapArith<A, S, T>(AniCore core, A cur, bool stageBegin, ref Snap<A, S, T> snap)
        where A : struct, IArith<A, S, T>
        where S : struct, IStep
        where T : struct
    {
        // 如果需要跳过，那么直接跳过：
        if (SkipSnap(snap.useSnap, core, snap.alignEnd)) return cur;

        if (stageBegin)
        {
            snap.snap = cur;
            return cur;
        }

        var delta = cur.Sub(snap.snap).Snap(snap.step, snap.mode);

        if (!delta.IsZero) // delta != zero
        {
            cur = snap.snap.Add(delta);
            snap.snap = cur;
        }
        else cur = snap.snap;

        return cur;
    }

    // 无符号数的snap算术：
    // 专供无符号数计算，因为中间会涉及负数，而无符号数无法表达
    // 因为需要单独处理：
    static A SnapArithUnsigned<A, S, T>(AniCore core, A cur, bool stageBegin, ref Snap<A, S, T> snap)
        where A : struct, IArith<A, S, T>
        where S : struct, IStep
        where T : struct
    {
        if (SkipSnap(snap.useSnap, core, snap.alignEnd)) return cur;

        if (stageBegin)
        {
            snap.snap = cur;
            return cur;
        }

        var delta = cur.SignedSub(snap.snap).Snap(snap.step.FloatVal, snap.mode);

        if (delta != 0) // delta != zero
        {
            cur = snap.snap.AddFloat(delta);
            snap.snap = cur;
        }
        else cur = snap.snap;

        return cur;
    }

    Quaternion SnapQuatVec3(AniCore core, bool stageBegin, Quaternion val)
    {
        ref var data = ref this.data.quat;
        if (SkipLastSnap(core, data.alignEnd)) return val;

        var euler = val.eulerAngles;
        euler = SnapVec3Impl(euler, stageBegin, ref data.vec3Snap, data.vec3Step, data.snapMode);

        val = Quaternion.Euler(euler);
        return val;
    }

    Quaternion SnapAngle(AniCore core, Quaternion val, bool stageBegin)
    {
        ref var data = ref this.data.quat;
        if (SkipLastSnap(core, data.alignEnd)) return val;

        if (stageBegin)
        {
            data.snap = val;
            return val;
        }

        // 计算增量旋转
        var delta = val * Quaternion.Inverse(data.snap);

        // 对增量做 SnapAngle，这里等于是把增量拆解了：
        delta.ToAngleAxis(out var angle, out var axis);

        if (axis.sqrMagnitude < 0.0001f)
            // 增量几乎为零旋转，不更新锚点
            return data.snap;

        var snappedAngle = angle.Snap(data.angleStep, data.snapMode);

        // 发生了吸附，更新锚点
        if (snappedAngle != angle)
        {
            delta = Quaternion.AngleAxis(snappedAngle, axis);
            val = delta * data.snap;
            data.snap = val;
        }
        // 没命中吸附，保持锚点不变
        else val = data.snap;

        return val;
    }

    Quaternion SnapEuler(AniCore core, Quaternion val, bool stageBegin)
    {
        ref var data = ref this.data.quat;

        if (SkipLastSnap(core, data.alignEnd)) return val;

        if (stageBegin)
        {
            data.snap = val;
            return val;
        }

        // 计算增量旋转：从 snap 到 val 需要旋转多少
        var delta = val * Quaternion.Inverse(data.snap);

        // 对增量做 SnapEuler
        delta = delta.SnapEuler(data.eulerStep, data.snapMode);

        // 如果增量不是零旋转（即发生了吸附），更新锚点
        // 这个稍慢：
        // if (Mathf.Abs(Quaternion.Dot(delta, Quaternion.identity)) < 0.9999f)
        // 这个最慢，因为要转欧拉，除非已经提前转了：
        // delta.eulerAngles.sqrMagnitude < 0.0001f
        // 用这个：
        // 注意：w < 0.9999 表示有明显旋转
        if (delta.w < 0.9999f)
        {
            // 应用吸附后的增量，顺序很重要：
            val = delta * data.snap;
            data.snap = val;
        }
        else val = data.snap;

        return val;
    }

    // 如果是偏移量，那么加上初始值：
    void SetQuatTo()
    {
        // 注意这里的+是*
        if (data.quat.useOffset)
            data.quat.to = data.quat.from *
                           (data.quat.negativeBy ? Quaternion.Inverse(data.quat.toOrOffset) : data.quat.toOrOffset);
        else data.quat.to = data.quat.toOrOffset;
    }

    Quaternion ChooseLerpQuat(float t, bool reverse)
    {
        var (from, to) = reverse ? (data.quat.to, data.quat.from) : (data.quat.from, data.quat.to);

        return data.quat.slerp ? Quaternion.SlerpUnclamped(from, to, t)
            : Quaternion.LerpUnclamped(from, to, t);
    }

    string TextSetImpl<A, T>(ref TextSetData<A, T> data, AniCore core,
        bool stageBegin, float t, bool swap)
        where A : struct, IArith<A, EFloat, T> where T : struct
    {
        var (from, to) = swap ? (data.to, data.from) : (data.from, data.to);
        var val = from.Lerp(to, t);

        val = SnapArith(core, val, stageBegin, ref data.snap);

        // 同时如果是浮点数，那么直接进入，因为绝大部分都是不相等的
        // 而不用走后面的eq：
        if (val.IsFloat) return val.ToStr(objs.text.format, objs.provider);

        // 这里优化下，如果len相同，那么使用上一个缓存的
        // 如果上一个值和当前值不相同，那么需要更新下：
        // 第一帧无条件更新，那么可以不初始化lastVal和lastStr了：
        if (stageBegin || !data.lastVal.Eq(val))
        {
            var ret = val.ToStr(objs.text.format, objs.provider);

            data.lastVal = val;
            objs.text.lastStr = ret;
            return ret;
        }

        return objs.text.lastStr;
    }
}