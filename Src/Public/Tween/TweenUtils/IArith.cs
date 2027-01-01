using System;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 泛型算术接口。用于统一处理不同类型的插值计算。
    /// </summary>
    /// <typeparam name="A">算术类型。</typeparam>
    /// <typeparam name="S">步长类型。</typeparam>
    /// <typeparam name="T">原始值类型。</typeparam>
    public interface IArith<A, in S, T>
        where A : struct
        where S : struct, IStep
        where T : struct
    {
        T value { get; }

        A Add(A val);
        A Sub(A val);
        float SignedSub(A other);
        A AddFloat(float t);
        A Mul(float t);
        A Div(float t);
        A Snap(S step, SnapMode mode);

        A Zero { get; }
        A One { get; }
        A MinValue { get; }
        A MaxValue { get; }
        A Epsilon { get; }

        bool IsZero { get; }
        bool IsOne { get; }
        bool IsPositive { get; }
        bool IsNegative { get; }

        bool Eq(A other);
        /// <summary>
        /// 用于判断是否是浮点或包含浮点。
        /// </summary>
        bool IsFloat { get; }

        A Negate();
        A Abs();
        A Lerp(A to, float t);
        string ToStr();
        string ToStr(string format, IFormatProvider provider);

        /// <summary>
        /// 设置一个值，即可以覆盖原有 A 的值。
        /// </summary>
        void Set(T value);
    }

    /// <summary>
    /// 步长接口。
    /// </summary>
    public interface IStep
    {
        bool IsZero { get; }
        float FloatVal { get; }
    }

    // ========== 整数类型 ==========

    /// <summary>
    /// byte 的算术封装。
    /// </summary>
    public struct EByte : IArith<EByte, EFloat, byte>, IStep
    {
        public byte val;
        public EByte(byte v) => val = v;
        public byte value => val;
        public float FloatVal => val;

        public EByte Add(EByte other) => new((byte)(val + other.val));
        public EByte Sub(EByte other) => new((byte)(val - other.val));
        public float SignedSub(EByte other) => val - other.val;
        public EByte AddFloat(float t) => new((byte)(val + t));
        public EByte Mul(float t) => new((byte)(val * t));
        public EByte Div(float t) => new((byte)(val / t));
        public EByte Snap(EFloat step, SnapMode mode) => ((byte)this).Snap(step, mode);

        public EByte Zero => new(0);
        public EByte One => new(1);
        public EByte MinValue => new(byte.MinValue);
        public EByte MaxValue => new(byte.MaxValue);
        public EByte Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => false;
        public bool Eq(EByte other) => val == other.val;
        public bool IsFloat => false;

        public EByte Negate() => this;
        public EByte Abs() => this;
        public EByte Lerp(EByte to, float t) => Tween.ByteLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(byte value) => val = value;

        public static implicit operator EByte(byte v) => new(v);
        public static implicit operator byte(EByte v) => v.val;
    }

    /// <summary>
    /// sbyte 的算术封装。
    /// </summary>
    public struct ESByte : IArith<ESByte, EFloat, sbyte>, IStep
    {
        public sbyte val;
        public ESByte(sbyte v) => val = v;
        public sbyte value => val;
        public float FloatVal => val;

        public ESByte Add(ESByte other) => new((sbyte)(val + other.val));
        public ESByte Sub(ESByte other) => new((sbyte)(val - other.val));
        public float SignedSub(ESByte other) => val - other.val;
        public ESByte AddFloat(float t) => new((sbyte)(val + t));
        public ESByte Mul(float t) => new((sbyte)(val * t));
        public ESByte Div(float t) => new((sbyte)(val / t));
        public ESByte Snap(EFloat step, SnapMode mode) => ((sbyte)this).Snap(step, mode);

        public ESByte Zero => new(0);
        public ESByte One => new(1);
        public ESByte MinValue => new(sbyte.MinValue);
        public ESByte MaxValue => new(sbyte.MaxValue);
        public ESByte Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => val < 0;
        public bool Eq(ESByte other) => val == other.val;
        public bool IsFloat => false;

        public ESByte Negate() => new((sbyte)(-val));
        public ESByte Abs() => new(Math.Abs(val));
        public ESByte Lerp(ESByte to, float t) => Tween.SByteLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(sbyte value) => val = value;

        public static implicit operator ESByte(sbyte v) => new(v);
        public static implicit operator sbyte(ESByte v) => v.val;
    }

    /// <summary>
    /// char 的算术封装。
    /// </summary>
    public struct EChar : IArith<EChar, EFloat, char>, IStep
    {
        public char val;
        public EChar(char v) => val = v;
        public char value => val;
        public float FloatVal => val;

        public EChar Add(EChar other) => new((char)(val + other.val));
        public EChar Sub(EChar other) => new((char)(val - other.val));
        public float SignedSub(EChar other) => val - other.val;
        public EChar AddFloat(float t) => new((char)(val + t));
        public EChar Mul(float t) => new((char)(val * t));
        public EChar Div(float t) => new((char)(val / t));
        public EChar Snap(EFloat step, SnapMode mode) => ((char)this).Snap(step, mode);

        public EChar Zero => new('\0');
        public EChar One => new((char)1);
        public EChar MinValue => new(char.MinValue);
        public EChar MaxValue => new(char.MaxValue);
        public EChar Epsilon => new('\0');

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => false;
        public bool Eq(EChar other) => val == other.val;
        public bool IsFloat => false;

        public EChar Negate() => this;
        public EChar Abs() => this;
        public EChar Lerp(EChar to, float t) => Tween.CharLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(provider);
        public void Set(char value) => val = value;

        public static implicit operator EChar(char v) => new(v);
        public static implicit operator char(EChar v) => v.val;
    }

    /// <summary>
    /// short 的算术封装。
    /// </summary>
    public struct EShort : IArith<EShort, EFloat, short>, IStep
    {
        public short val;
        public EShort(short v) => val = v;
        public short value => val;
        public float FloatVal => val;

        public EShort Add(EShort other) => new((short)(val + other.val));
        public EShort Sub(EShort other) => new((short)(val - other.val));
        public float SignedSub(EShort other) => val - other.val;
        public EShort AddFloat(float t) => new((short)(val + t));
        public EShort Mul(float t) => new((short)(val * t));
        public EShort Div(float t) => new((short)(val / t));
        public EShort Snap(EFloat step, SnapMode mode) => ((short)this).Snap(step, mode);

        public EShort Zero => new(0);
        public EShort One => new(1);
        public EShort MinValue => new(short.MinValue);
        public EShort MaxValue => new(short.MaxValue);
        public EShort Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => val < 0;
        public bool Eq(EShort other) => val == other.val;
        public bool IsFloat => false;

        public EShort Negate() => new((short)(-val));
        public EShort Abs() => new(Math.Abs(val));
        public EShort Lerp(EShort to, float t) => Tween.ShortLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(short value) => val = value;

        public static implicit operator EShort(short v) => new(v);
        public static implicit operator short(EShort v) => v.val;
    }

    /// <summary>
    /// ushort 的算术封装。
    /// </summary>
    public struct EUShort : IArith<EUShort, EFloat, ushort>, IStep
    {
        public ushort val;
        public EUShort(ushort v) => val = v;
        public ushort value => val;
        public float FloatVal => val;

        public EUShort Add(EUShort other) => new((ushort)(val + other.val));
        public EUShort Sub(EUShort other) => new((ushort)(val - other.val));
        public float SignedSub(EUShort other) => val - other.val;
        public EUShort AddFloat(float t) => new((ushort)(val + t));
        public EUShort Mul(float t) => new((ushort)(val * t));
        public EUShort Div(float t) => new((ushort)(val / t));
        public EUShort Snap(EFloat step, SnapMode mode) => ((ushort)this).Snap(step, mode);

        public EUShort Zero => new(0);
        public EUShort One => new(1);
        public EUShort MinValue => new(ushort.MinValue);
        public EUShort MaxValue => new(ushort.MaxValue);
        public EUShort Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => false;
        public bool Eq(EUShort other) => val == other.val;
        public bool IsFloat => false;

        public EUShort Negate() => this;
        public EUShort Abs() => this;
        public EUShort Lerp(EUShort to, float t) => Tween.UShortLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(ushort value) => val = value;

        public static implicit operator EUShort(ushort v) => new(v);
        public static implicit operator ushort(EUShort v) => v.val;
    }

    /// <summary>
    /// int 的算术封装。
    /// </summary>
    public struct EInt : IArith<EInt, EFloat, int>, IStep
    {
        public int val;
        public EInt(int v) => val = v;
        public int value => val;
        public float FloatVal => val;

        public EInt Add(EInt other) => new(val + other.val);
        public EInt Sub(EInt other) => new(val - other.val);
        public float SignedSub(EInt other) => val - other.val;
        public EInt AddFloat(float t) => new((int)(val + t));
        public EInt Mul(float t) => new((int)(val * t));
        public EInt Div(float t) => new((int)(val / t));
        public EInt Snap(EFloat step, SnapMode mode) => ((int)this).Snap(step, mode);

        public EInt Zero => new(0);
        public EInt One => new(1);
        public EInt MinValue => new(int.MinValue);
        public EInt MaxValue => new(int.MaxValue);
        public EInt Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => val < 0;
        public bool Eq(EInt other) => val == other.val;
        public bool IsFloat => false;

        public EInt Negate() => new(-val);
        public EInt Abs() => new(Math.Abs(val));
        public EInt Lerp(EInt to, float t) => Tween.IntLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(int value) => val = value;

        public static implicit operator EInt(int v) => new(v);
        public static implicit operator int(EInt v) => v.val;
    }

    /// <summary>
    /// uint 的算术封装。
    /// </summary>
    public struct EUInt : IArith<EUInt, EFloat, uint>, IStep
    {
        public uint val;
        public EUInt(uint v) => val = v;
        public uint value => val;
        public float FloatVal => val;

        public EUInt Add(EUInt other) => new(val + other.val);
        public EUInt Sub(EUInt other) => new(val - other.val);
        public float SignedSub(EUInt other) => (float)val - other.val;
        public EUInt AddFloat(float t) => new((uint)(val + t));
        public EUInt Mul(float t) => new((uint)(val * t));
        public EUInt Div(float t) => new((uint)(val / t));
        public EUInt Snap(EFloat step, SnapMode mode) => ((uint)this).Snap(step, mode);

        public EUInt Zero => new(0);
        public EUInt One => new(1);
        public EUInt MinValue => new(uint.MinValue);
        public EUInt MaxValue => new(uint.MaxValue);
        public EUInt Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => false;
        public bool Eq(EUInt other) => val == other.val;
        public bool IsFloat => false;

        public EUInt Negate() => this;
        public EUInt Abs() => this;
        public EUInt Lerp(EUInt to, float t) => Tween.UIntLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(uint value) => val = value;

        public static implicit operator EUInt(uint v) => new(v);
        public static implicit operator uint(EUInt v) => v.val;
    }

    /// <summary>
    /// long 的算术封装。
    /// </summary>
    public struct ELong : IArith<ELong, EFloat, long>, IStep
    {
        public long val;
        public ELong(long v) => val = v;
        public long value => val;
        public float FloatVal => val;

        public ELong Add(ELong other) => new(val + other.val);
        public ELong Sub(ELong other) => new(val - other.val);
        public float SignedSub(ELong other) => (float)(val - other.val);
        public ELong AddFloat(float t) => new((long)(val + t));
        public ELong Mul(float t) => new((long)(val * t));
        public ELong Div(float t) => new((long)(val / t));
        public ELong Snap(EFloat step, SnapMode mode) => ((long)this).Snap(step, mode);

        public ELong Zero => new(0);
        public ELong One => new(1);
        public ELong MinValue => new(long.MinValue);
        public ELong MaxValue => new(long.MaxValue);
        public ELong Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => val < 0;
        public bool Eq(ELong other) => val == other.val;
        public bool IsFloat => false;

        public ELong Negate() => new(-val);
        public ELong Abs() => new(Math.Abs(val));
        public ELong Lerp(ELong to, float t) => Tween.LongLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(long value) => val = value;

        public static implicit operator ELong(long v) => new(v);
        public static implicit operator long(ELong v) => v.val;
    }

    /// <summary>
    /// ulong 的算术封装。
    /// </summary>
    public struct EULong : IArith<EULong, EFloat, ulong>, IStep
    {
        public ulong val;
        public EULong(ulong v) => val = v;
        public ulong value => val;
        public float FloatVal => val;

        public EULong Add(EULong other) => new(val + other.val);
        public EULong Sub(EULong other) => new(val - other.val);
        public float SignedSub(EULong other) => (float)val - other.val;
        public EULong AddFloat(float t) => new((ulong)(val + t));
        public EULong Mul(float t) => new((ulong)(val * t));
        public EULong Div(float t) => new((ulong)(val / t));
        public EULong Snap(EFloat step, SnapMode mode) => ((ulong)this).Snap(step, mode);

        public EULong Zero => new(0);
        public EULong One => new(1);
        public EULong MinValue => new(ulong.MinValue);
        public EULong MaxValue => new(ulong.MaxValue);
        public EULong Epsilon => new(0);

        public bool IsZero => val == 0;
        public bool IsOne => val == 1;
        public bool IsPositive => val > 0;
        public bool IsNegative => false;
        public bool Eq(EULong other) => val == other.val;
        public bool IsFloat => false;

        public EULong Negate() => this;
        public EULong Abs() => this;
        public EULong Lerp(EULong to, float t) => Tween.ULongLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(ulong value) => val = value;

        public static implicit operator EULong(ulong v) => new(v);
        public static implicit operator ulong(EULong v) => v.val;
    }

    // ========== 浮点类型 ==========

    /// <summary>
    /// float 的算术封装。
    /// </summary>
    public struct EFloat : IArith<EFloat, EFloat, float>, IStep
    {
        public float val;
        public EFloat(float v) => val = v;
        public float value => val;
        public float FloatVal => val;

        public EFloat Add(EFloat other) => new(val + other.val);
        public EFloat Sub(EFloat other) => new(val - other.val);
        public float SignedSub(EFloat other) => val - other.val;
        public EFloat AddFloat(float t) => new(val + t);
        public EFloat Mul(float t) => new(val * t);
        public EFloat Div(float t) => new(val / t);
        public EFloat Snap(EFloat step, SnapMode mode) => ((float)this).Snap(step, mode);

        public EFloat Zero => new(0f);
        public EFloat One => new(1f);
        public EFloat MinValue => new(float.MinValue);
        public EFloat MaxValue => new(float.MaxValue);
        public EFloat Epsilon => new(1e-6f);

        public bool IsZero => Math.Abs(val) < 1e-6f;
        public bool IsOne => Math.Abs(val - 1f) < 1e-6f;
        public bool IsPositive => val > 0f;
        public bool IsNegative => val < 0f;
        public bool Eq(EFloat other) => Math.Abs(val - other.val) < 1e-6f;
        public bool IsFloat => true;

        public EFloat Negate() => new(-val);
        public EFloat Abs() => new(Math.Abs(val));
        public EFloat Lerp(EFloat to, float t) => Tween.FloatLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(float value) => val = value;

        public static implicit operator EFloat(float v) => new(v);
        public static implicit operator float(EFloat v) => v.val;
    }

    /// <summary>
    /// double 的算术封装。
    /// </summary>
    public struct EDouble : IArith<EDouble, EFloat, double>, IStep
    {
        public double val;
        public EDouble(double v) => val = v;
        public double value => val;
        /// <summary>
        /// double 转 float 可能丢精度。
        /// </summary>
        public float FloatVal => (float)val;

        public EDouble Add(EDouble other) => new(val + other.val);
        public EDouble Sub(EDouble other) => new(val - other.val);

        /// <summary>
        /// double 太大的话 float 会溢出。
        /// </summary>
        public float SignedSub(EDouble other) => (float)(val - other.val);

        public EDouble AddFloat(float t) => new(val + t);
        public EDouble Mul(float t) => new(val * t);
        public EDouble Div(float t) => new(val / t);
        public EDouble Snap(EFloat step, SnapMode mode) => ((double)this).Snap(step, mode);

        public EDouble Zero => new(0.0);
        public EDouble One => new(1.0);
        public EDouble MinValue => new(double.MinValue);
        public EDouble MaxValue => new(double.MaxValue);
        public EDouble Epsilon => new(1e-9);

        public bool IsZero => Math.Abs(val) < 1e-9;
        public bool IsOne => Math.Abs(val - 1.0) < 1e-9;
        public bool IsPositive => val > 0.0;
        public bool IsNegative => val < 0.0;
        public bool Eq(EDouble other) => Math.Abs(val - other.val) < 1e-9;
        public bool IsFloat => true;

        public EDouble Negate() => new(-val);
        public EDouble Abs() => new(Math.Abs(val));
        public EDouble Lerp(EDouble to, float t) => Tween.DoubleLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(double value) => val = value;

        public static implicit operator EDouble(double v) => new(v);
        public static implicit operator double(EDouble v) => v.val;
    }

    /// <summary>
    /// decimal 的算术封装。
    /// </summary>
    public struct EDecimal : IArith<EDecimal, EFloat, decimal>, IStep
    {
        public decimal val;
        public EDecimal(decimal v) => val = v;
        public decimal value => val;
        /// <summary>
        /// decimal 转 float 可能丢精度。
        /// </summary>
        public float FloatVal => (float)val;

        public EDecimal Add(EDecimal other) => new(val + other.val);
        public EDecimal Sub(EDecimal other) => new(val - other.val);
        public float SignedSub(EDecimal other) => (float)(val - other.val);
        public EDecimal AddFloat(float t) => new(val + (decimal)t);
        public EDecimal Mul(float t) => new(val * (decimal)t);
        public EDecimal Div(float t) => new(val / (decimal)t);
        public EDecimal Snap(EFloat step, SnapMode mode) => ((decimal)this).Snap(step, mode);

        public EDecimal Zero => new(0m);
        public EDecimal One => new(1m);
        public EDecimal MinValue => new(decimal.MinValue);
        public EDecimal MaxValue => new(decimal.MaxValue);
        public EDecimal Epsilon => new(0m);

        public bool IsZero => val == 0m;
        public bool IsOne => val == 1m;
        public bool IsPositive => val > 0m;
        public bool IsNegative => val < 0m;
        public bool Eq(EDecimal other) => val == other.val;
        public bool IsFloat => true;

        public EDecimal Negate() => new(-val);
        public EDecimal Abs() => new(Math.Abs(val));
        public EDecimal Lerp(EDecimal to, float t) => Tween.DecimalLerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(decimal value) => val = value;

        public static implicit operator EDecimal(decimal v) => new(v);
        public static implicit operator decimal(EDecimal v) => v.val;
    }

    // ========== Unity 复合类型 ==========

    /// <summary>
    /// Vector2 的算术封装。
    /// </summary>
    public struct EVec2 : IArith<EVec2, EVec2, Vector2>, IStep
    {
        public Vector2 val;
        public EVec2(Vector2 v) => val = v;
        public Vector2 value => val;
        /// <summary>
        /// 返回长度。
        /// </summary>
        public float FloatVal => val.magnitude;

        public EVec2 Add(EVec2 other) => new(val + other.val);
        public EVec2 Sub(EVec2 other) => new(val - other.val);
        public float SignedSub(EVec2 other) => (val - other.val).magnitude;
        public EVec2 AddFloat(float t) => new(val + new Vector2(t, t));
        public EVec2 Mul(float t) => new(val * t);
        public EVec2 Div(float t) => new(val / t);
        public EVec2 Snap(EVec2 step, SnapMode mode) => ((Vector2)this).Snap(step, mode);

        public EVec2 Zero => new(Vector2.zero);
        public EVec2 One => new(Vector2.one);
        public EVec2 MinValue => new(new Vector2(float.MinValue, float.MinValue));
        public EVec2 MaxValue => new(new Vector2(float.MaxValue, float.MaxValue));
        public EVec2 Epsilon => new(new Vector2(1e-6f, 1e-6f));

        public bool IsZero => val == Vector2.zero;
        public bool IsOne => val == Vector2.one;
        public bool IsPositive => val.x > 0f && val.y > 0f;
        public bool IsNegative => val.x < 0f && val.y < 0f;
        public bool Eq(EVec2 other) => val == other.val;
        public bool IsFloat => true;

        public EVec2 Negate() => new(-val);
        public EVec2 Abs() => new(new Vector2(Math.Abs(val.x), Math.Abs(val.y)));
        public EVec2 Lerp(EVec2 to, float t) => Vector2.Lerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(Vector2 value) => val = value;

        public static implicit operator EVec2(Vector2 v) => new(v);
        public static implicit operator Vector2(EVec2 v) => v.val;
    }

    /// <summary>
    /// Vector3 的算术封装。
    /// </summary>
    public struct EVec3 : IArith<EVec3, EVec3, Vector3>, IStep
    {
        public Vector3 val;
        public EVec3(Vector3 v) => val = v;
        public Vector3 value => val;
        /// <summary>
        /// 返回长度。
        /// </summary>
        public float FloatVal => val.magnitude;

        public EVec3 Add(EVec3 other) => new(val + other.val);
        public EVec3 Sub(EVec3 other) => new(val - other.val);
        public float SignedSub(EVec3 other) => (val - other.val).magnitude;
        public EVec3 AddFloat(float t) => new(val + new Vector3(t, t, t));
        public EVec3 Mul(float t) => new(val * t);
        public EVec3 Div(float t) => new(val / t);
        public EVec3 Snap(EVec3 step, SnapMode mode) => ((Vector3)this).Snap(step, mode);

        public EVec3 Zero => new(Vector3.zero);
        public EVec3 One => new(Vector3.one);
        public EVec3 MinValue => new(new Vector3(float.MinValue, float.MinValue, float.MinValue));
        public EVec3 MaxValue => new(new Vector3(float.MaxValue, float.MaxValue, float.MaxValue));
        public EVec3 Epsilon => new(new Vector3(1e-6f, 1e-6f, 1e-6f));

        public bool IsZero => val == Vector3.zero;
        public bool IsOne => val == Vector3.one;
        public bool IsPositive => val.x > 0f && val.y > 0f && val.z > 0f;
        public bool IsNegative => val.x < 0f && val.y < 0f && val.z < 0f;
        public bool Eq(EVec3 other) => val == other.val;
        public bool IsFloat => true;

        public EVec3 Negate() => new(-val);
        public EVec3 Abs() => new(new Vector3(Math.Abs(val.x), Math.Abs(val.y), Math.Abs(val.z)));
        public EVec3 Lerp(EVec3 to, float t) => Vector3.Lerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(Vector3 value) => val = value;

        public static implicit operator EVec3(Vector3 v) => new(v);
        public static implicit operator Vector3(EVec3 v) => v.val;
    }

    /// <summary>
    /// Vector4 的算术封装。
    /// </summary>
    public struct EVec4 : IArith<EVec4, EVec4, Vector4>, IStep
    {
        public Vector4 val;
        public EVec4(Vector4 v) => val = v;
        public Vector4 value => val;
        /// <summary>
        /// 返回长度。
        /// </summary>
        public float FloatVal => val.magnitude;

        public EVec4 Add(EVec4 other) => new(val + other.val);
        public EVec4 Sub(EVec4 other) => new(val - other.val);
        public float SignedSub(EVec4 other) => (val - other.val).magnitude;
        public EVec4 AddFloat(float t) => new(val + new Vector4(t, t, t, t));
        public EVec4 Mul(float t) => new(val * t);
        public EVec4 Div(float t) => new(val / t);
        public EVec4 Snap(EVec4 step, SnapMode mode) => ((Vector4)this).Snap(step, mode);

        public EVec4 Zero => new(Vector4.zero);
        public EVec4 One => new(Vector4.one);
        public EVec4 MinValue => new(new Vector4(float.MinValue, float.MinValue, float.MinValue, float.MinValue));
        public EVec4 MaxValue => new(new Vector4(float.MaxValue, float.MaxValue, float.MaxValue, float.MaxValue));
        public EVec4 Epsilon => new(new Vector4(1e-6f, 1e-6f, 1e-6f, 1e-6f));

        public bool IsZero => val == Vector4.zero;
        public bool IsOne => val == Vector4.one;
        public bool IsPositive => val.x > 0f && val.y > 0f && val.z > 0f && val.w > 0f;
        public bool IsNegative => val.x < 0f && val.y < 0f && val.z < 0f && val.w < 0f;
        public bool Eq(EVec4 other) => val == other.val;
        public bool IsFloat => true;

        public EVec4 Negate() => new(-val);
        public EVec4 Abs() => new(new Vector4(Math.Abs(val.x), Math.Abs(val.y), Math.Abs(val.z), Math.Abs(val.w)));
        public EVec4 Lerp(EVec4 to, float t) => Vector4.Lerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(Vector4 value) => val = value;

        public static implicit operator EVec4(Vector4 v) => new(v);
        public static implicit operator Vector4(EVec4 v) => v.val;
    }

    /// <summary>
    /// Color 的算术封装。
    /// </summary>
    public struct EColor : IArith<EColor, EColor, Color>, IStep
    {
        public Color val;
        public EColor(Color v) => val = v;
        public Color value => val;
        /// <summary>
        /// 返回 RGBA 平均值。
        /// </summary>
        public float FloatVal => (val.r + val.g + val.b + val.a) / 4f;

        public EColor Add(EColor other) => new(val + other.val);
        public EColor Sub(EColor other) => new(val - other.val);

        public float SignedSub(EColor other)
        {
            var diff = val - other.val;
            return (diff.r + diff.g + diff.b + diff.a) / 4f;
        }

        public EColor AddFloat(float t) => new(val + new Color(t, t, t, t));
        public EColor Mul(float t) => new(val * t);
        public EColor Div(float t) => new(val / t);
        public EColor Snap(EColor step, SnapMode mode) => ((Color)this).Snap(step, mode);

        public EColor Zero => new(Color.clear);
        public EColor One => new(Color.white);
        public EColor MinValue => new(new Color(0, 0, 0, 0));
        public EColor MaxValue => new(new Color(1, 1, 1, 1));
        public EColor Epsilon => new(new Color(1e-6f, 1e-6f, 1e-6f, 1e-6f));

        public bool IsZero => val == Color.clear;
        public bool IsOne => val == Color.white;
        public bool IsPositive => val.r > 0f && val.g > 0f && val.b > 0f && val.a > 0f;
        public bool IsNegative => val.r < 0f && val.g < 0f && val.b < 0f && val.a < 0f;
        public bool Eq(EColor other) => val == other.val;
        public bool IsFloat => true;

        public EColor Negate() => new(new Color(1 - val.r, 1 - val.g, 1 - val.b, val.a));
        public EColor Abs() => new(new Color(Math.Abs(val.r), Math.Abs(val.g), Math.Abs(val.b), Math.Abs(val.a)));
        public EColor Lerp(EColor to, float t) => Color.Lerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(Color value) => val = value;

        public static implicit operator EColor(Color v) => new(v);
        public static implicit operator Color(EColor v) => v.val;
    }

    /// <summary>
    /// Quaternion 的算术封装。
    /// </summary>
    public struct EQuat : IArith<EQuat, EVec3, Quaternion>, IStep
    {
        public Quaternion val;
        public EQuat(Quaternion v) => val = v;
        public Quaternion value => val;
        /// <summary>
        /// 返回与 identity 的角度差。
        /// </summary>
        public float FloatVal => Quaternion.Angle(Quaternion.identity, val);

        public EQuat Add(EQuat other) => new(new Quaternion(val.x + other.val.x, val.y + other.val.y,
            val.z + other.val.z, val.w + other.val.w));

        public EQuat Sub(EQuat other) => new(new Quaternion(val.x - other.val.x, val.y - other.val.y,
            val.z - other.val.z, val.w - other.val.w));

        public float SignedSub(EQuat other) => Quaternion.Angle(val, other.val);
        public EQuat AddFloat(float t) => new(new Quaternion(val.x + t, val.y + t, val.z + t, val.w + t));
        public EQuat Mul(float t) => new(new Quaternion(val.x * t, val.y * t, val.z * t, val.w * t));
        public EQuat Div(float t) => new(new Quaternion(val.x / t, val.y / t, val.z / t, val.w / t));
        public EQuat Snap(EVec3 step, SnapMode mode) => ((Quaternion)this).SnapEuler(step, mode);

        public EQuat Zero => new(Quaternion.identity);
        public EQuat One => new(Quaternion.identity);
        public EQuat MinValue => new(Quaternion.identity);
        public EQuat MaxValue => new(Quaternion.identity);
        public EQuat Epsilon => new(Quaternion.identity);

        public bool IsZero => val == Quaternion.identity;
        public bool IsOne => val == Quaternion.identity;
        public bool IsPositive => true;
        public bool IsNegative => false;
        public bool Eq(EQuat other) => Math.Abs(Quaternion.Dot(val, other.val)) > 0.9999f;
        public bool IsFloat => true;

        public EQuat Negate() => new(Quaternion.Inverse(val));
        public EQuat Abs() => this;
        public EQuat Lerp(EQuat to, float t) => Quaternion.Slerp(val, to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(Quaternion value) => val = value;

        public static implicit operator EQuat(Quaternion v) => new(v);
        public static implicit operator Quaternion(EQuat v) => v.val;
    }

    /// <summary>
    /// Rect 的算术封装。
    /// </summary>
    public struct ERect : IArith<ERect, ERect, Rect>, IStep
    {
        public Rect val;
        public ERect(Rect v) => val = v;
        public Rect value => val;
        /// <summary>
        /// 返回面积。
        /// </summary>
        public float FloatVal => val.width * val.height;

        public ERect Add(ERect other) => new(new Rect(val.x + other.val.x, val.y + other.val.y,
            val.width + other.val.width, val.height + other.val.height));

        public ERect Sub(ERect other) => new(new Rect(val.x - other.val.x, val.y - other.val.y,
            val.width - other.val.width, val.height - other.val.height));

        public float SignedSub(ERect other) => Vector2.Distance(val.center, other.val.center);
        public ERect AddFloat(float t) => new(new Rect(val.x + t, val.y + t, val.width + t, val.height + t));
        public ERect Mul(float t) => new(new Rect(val.x * t, val.y * t, val.width * t, val.height * t));
        public ERect Div(float t) => new(new Rect(val.x / t, val.y / t, val.width / t, val.height / t));
        public ERect Snap(ERect step, SnapMode mode) => ((Rect)this).Snap(step, mode);

        public ERect Zero => new(new Rect(0, 0, 0, 0));
        public ERect One => new(new Rect(1, 1, 1, 1));
        public ERect MinValue => new(new Rect(float.MinValue, float.MinValue, float.MinValue, float.MinValue));
        public ERect MaxValue => new(new Rect(float.MaxValue, float.MaxValue, float.MaxValue, float.MaxValue));
        public ERect Epsilon => new(new Rect(1e-6f, 1e-6f, 1e-6f, 1e-6f));

        public bool IsZero => val == new Rect(0, 0, 0, 0);
        public bool IsOne => val == new Rect(1, 1, 1, 1);
        public bool IsPositive => val.x > 0f && val.y > 0f && val.width > 0f && val.height > 0f;
        public bool IsNegative => val.x < 0f && val.y < 0f && val.width < 0f && val.height < 0f;
        public bool Eq(ERect other) => val == other.val;
        public bool IsFloat => true;

        public ERect Negate() => new(new Rect(-val.x, -val.y, val.width, val.height));
        public ERect Abs() => new(new Rect(Math.Abs(val.x), Math.Abs(val.y), Math.Abs(val.width), Math.Abs(val.height)));
        public ERect Lerp(ERect to, float t) => val.RectLerp(to.val, t);

        public string ToStr() => val.ToString();
        public string ToStr(string format, IFormatProvider provider) => val.ToString(format, provider);
        public void Set(Rect value) => val = value;

        public static implicit operator ERect(Rect v) => new(v);
        public static implicit operator Rect(ERect v) => v.val;
    }

    /// <summary>
    /// Snap 舍入模式。
    /// </summary>
    public enum SnapMode
    {
        /// <summary>
        /// 往零截断：Math.Truncate。
        /// </summary>
        ToZero,
        
        /// <summary>
        /// 银行家舍入：中点往最近的偶数靠。
        /// </summary>
        ToEven,

        /// <summary>
        /// 四舍五入：中点往远离零的方向靠。
        /// </summary>
        AwayFromZero,

        /// <summary>
        /// 往负无穷：Math.Floor。
        /// </summary>
        Floor,

        /// <summary>
        /// 往正无穷：Math.Ceiling。
        /// </summary>
        Ceiling,
    }
}