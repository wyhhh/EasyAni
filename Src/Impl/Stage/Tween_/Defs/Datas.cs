using System.Runtime.InteropServices;
using EasyAniLib;
using UnityEngine;

// 使用这个有一个需要注意的点就是不同同时使用多个，因为这样会数据冲突：
[StructLayout(LayoutKind.Explicit)]
struct TweenData
{
    [FieldOffset(0)]
    internal Vec3Data vec3;
    [FieldOffset(0)]
    internal QuatData quat;
    [FieldOffset(0)]
    internal ColorData color;
    [FieldOffset(0)]
    internal AlphaData alpha;

    /* Text */
    [FieldOffset(0)]
    internal TextAddVal textAdd;
    [FieldOffset(0)]
    internal TextSubVal textSub;
    [FieldOffset(0)]
    internal TextSetData<EInt, int> textSetInt;
    [FieldOffset(0)]
    internal TextSetData<ELong, long> textSetLong;
    [FieldOffset(0)]
    internal TextSetData<EULong, ulong> textSetULong;
    [FieldOffset(0)]
    internal TextSetData<EFloat, float> textSetFloat;
    [FieldOffset(0)]
    internal TextSetData<EDouble, double> textSetDouble;
    [FieldOffset(0)]
    internal TextSetData<EDecimal, decimal> textSetDecimal;

    /* Customs: */
    [FieldOffset(0)]
    internal CustomData<EByte, EFloat, byte> customByte;
    [FieldOffset(0)]
    internal CustomData<ESByte, EFloat, sbyte> customSByte;
    [FieldOffset(0)]
    internal CustomData<EChar, EFloat, char> customChar;
    [FieldOffset(0)]
    internal CustomData<EShort, EFloat, short> customShort;
    [FieldOffset(0)]
    internal CustomData<EUShort, EFloat, ushort> customUshort;
    [FieldOffset(0)]
    internal CustomData<EInt, EFloat, int> customInt;
    [FieldOffset(0)]
    internal CustomData<EUInt, EFloat, uint> customUint;
    [FieldOffset(0)]
    internal CustomData<ELong, EFloat, long> customLong;
    [FieldOffset(0)]
    internal CustomData<EULong, EFloat, ulong> customUlong;
    [FieldOffset(0)]
    internal CustomData<EFloat, EFloat, float> customFloat;
    [FieldOffset(0)]
    internal CustomData<EDouble, EFloat, double> customDouble;
    [FieldOffset(0)]
    internal CustomData<EDecimal, EFloat, decimal> customDecimal;
    [FieldOffset(0)]
    internal CustomData<EVec2, EVec2, Vector2> customVec2;
    [FieldOffset(0)]
    internal CustomData<EVec3, EVec3, Vector3> customVec3;
    [FieldOffset(0)]
    internal CustomData<EVec4, EVec4, Vector4> customVec4;
    [FieldOffset(0)]
    internal CustomData<EColor, EColor, Color> customColor;
    [FieldOffset(0)]
    internal CustomData<EQuat, EVec3, Quaternion> customQuat;
    [FieldOffset(0)]
    internal CustomData<ERect, ERect, Rect> customRect; // 这里虽然写了AS的泛型，但是不支持Snap功能
}

struct CustomData<A, S, T> where A : struct, IArith<A, S, T>
    where S : struct, IStep
    where T : struct
{
    internal Snap<A, S, T> snap;
    internal T from, to;
    // 虽然每个custom都有这个字段，但只有少量会用，并且不影响Data的整体大小：
    internal bool slerp;
}

internal struct AlphaData
{
    internal Snap<EFloat, EFloat, float> snap;
    internal float from, toOrOffset, to;

    internal AlphaTarget alphaTarget;
    internal Round onLoop;
    
    internal bool init, setFrom, useOffset, negativeBy,  reset;

    internal void SetFrom(float alpha)
    {
        from = alpha;
        setFrom = true;
    }
}

internal struct ColorData
{
    internal Snap<EColor, EColor, Color> snap;
    internal Color from, toOrOffset, to;

    // 改动颜色的目标组件：
    internal ColorTarget colorTarget;
    internal Round onLoop;
    
    internal bool init, fade, setFrom, useOffset, negativeBy,  reset;

    internal void SetFrom(Color color)
    {
        from = color;
        setFrom = true;
    }
}

struct QuatData
{
    internal Quaternion from, toOrOffset, to;
    // Quat的每个snap点是？
    internal Quaternion snap;

    // QuatVec3时使用的：
    internal Vector3 vec3Step, vec3Snap;
    internal float angleStep; // SnapAngle 的角度步进（度）

    internal QuatSnapType quatType;
    internal SnapMode snapMode;
    

    internal Round onLoop;
    internal bool setFrom, useOffset, local, slerp, negativeBy, reset;
    internal bool alignEnd;

    // SnapEuler 的每轴步进（度）
    internal Vector3 eulerStep => vec3Step;

    // 给Snap Vec3使用的：
    internal void SetSnapVec3(Vector3 step, SnapMode mode, bool alignEnd)
    {
        if (step == Vector3.zero)
        {
            quatType = QuatSnapType.None;
            return;
        }

        SetSnapVec3Impl(step, mode, alignEnd);
        quatType = QuatSnapType.Vec3;
    }

    internal void SetSnapAngle(float angle, SnapMode mode, bool alignEnd)
    {
        // 如果是0，那么直接清空：
        if (angle == 0)
        {
            quatType = QuatSnapType.None;
            return;
        }

        angleStep = angle;
        snapMode = mode;
        this.alignEnd = alignEnd;
        quatType = QuatSnapType.Angle;
    }

    internal void SetSnapEuler(Vector3 step, SnapMode mode, bool alignEnd)
    {
        // 此时如果为0，那么直接不启用：
        if (step == Vector3.zero)
        {
            quatType = QuatSnapType.None;
            return;
        }

        SetSnapVec3Impl(step, mode, alignEnd);
        quatType = QuatSnapType.Euler;
    }

    void SetSnapVec3Impl(Vector3 step, SnapMode mode, bool alignEnd)
    {
        vec3Step = step;
        snapMode = mode;
        this.alignEnd = alignEnd;
    }

    internal void SetFrom(Quaternion from)
    {
        this.from = from;
        setFrom = true;
    }
}

namespace EasyAniLib
{
    public enum QuatSnapType
    {
        None, // 不启用
        Euler, // 按欧拉角分量
        Vec3,
        Angle // 按轴角角度
        // 先不实现：
        // ToSet           // 对齐到离散集合
    }
}

struct TextSetData<A, T> where A : struct, IArith<A, EFloat, T> where T : struct
{
    internal Snap<A, EFloat, T> snap;
    internal TextTarget textTarget;
    internal A from, to;
    // 同样的，这里也需要这个字段：
    // 不过这里是lastVal
    internal A lastVal;

    // set也支持reset on loop和reset：
    internal bool setFrom, init,  reset;
    internal Round onLoop;
    
}

struct TextAddVal
{
    internal Snap<EInt, EFloat, int> snap;
    // 默认为Text：
    internal TextTarget textTarget;
    // 上一个下标
    internal int lastLen;
    // 即当前target string的len
    internal int target;

    // backward：文字输出方向是否是反向的？
    internal bool init, backward;
}

struct TextSubVal
{
    internal Snap<EInt, EFloat, int> snap;
    internal TextTarget textTarget;

    // 需要剩多少字符？
    internal int remain;
    // 用于优化重复的赋值：
    internal int lastLen;
    // 目标字数：
    internal int target;
    // meetLen：是否满足长度要求？
    internal bool init, backward, meetRemainLen;
}

struct Snap<A, S, T>
    where A : struct, IArith<A, S, T>
    where S : struct, IStep
    where T : struct
{
    // snap字段：
    internal S step;
    internal A snap;
    // 对应的模式是？
    internal SnapMode mode;
    internal bool useSnap, alignEnd;

    internal void SetSnap(S step, SnapMode mode, bool alignEnd)
    {
        if (step.IsZero)
        {
            useSnap = false;
            return;
        }

        this.step = step;
        this.mode = mode;
        this.alignEnd = alignEnd;
        useSnap = true;
    }
}

struct Vec3Data
{
    internal Snap<EVec3, EVec3, Vector3> snap;
    // 原始的to，to是动态的to：
    internal Vector3 from, toOrOffset, to;
    internal Round resetRound;
    // dif表示from和to的差值，因为两个值是不变的，其实是没必要
    // 用这个优化，即DOTween的changeValue，因为我每轮因为reverse
    // 的存在，所以需要额外初始化一次，即多了一个bool传参和每帧的
    // 一个判断，但是在simd指令下3个数的减法是很快的，这种优化可能反而
    // 还达不到效果：
    // internal Vector3 dif;
    // 虽然这些bool用得多，但不代表每个tween都需要，
    // 出于好维护的考量，还是用啥拿啥：
    // reverseBy：是否翻转offset的符号以实现某些时候的反向功能？
    internal bool setFrom, useOffset, local, slerp, negativeBy,  reset;

    internal void SetFrom(Vector3 from)
    {
        this.from = from;
        setFrom = true;
    }
}