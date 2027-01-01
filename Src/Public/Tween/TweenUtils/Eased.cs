using System;
using UnityEngine;

namespace EasyAniLib
{
    partial class Tween
    {
        /// <summary>
        /// 给定一个 from 和 to 还有 t，算出指定 Ease 类型的结果。
        /// </summary>
        public static A EasedVal<A, S, T>(A from, A to, float t, Ease ease,
            float overshoot = 1.70158f, float amplitude = 1f, float period = 0.3f)
            where A : struct, IArith<A, S, T>
            where S : struct, IStep
            where T : struct
        {
            t = Eval(ease, t, overshoot, amplitude, period);

            // from + (to - from) * t
            return from.Add(to.Sub(from).Mul(t));
        }

        // ========== 整数类型 ==========
        /// <summary>
        /// byte 的 Eased 计算。
        /// </summary>
        public static byte EasedByte(byte from, byte to, float t, Ease ease = Ease.Linear) => EasedVal<EByte, EFloat, byte>(from, to, t, ease);

        /// <summary>
        /// byte 的 Eased Back 计算。
        /// </summary>
        public static byte EasedByteBack(byte from, byte to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EByte, EFloat, byte>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// byte 的 Eased Elastic 计算。
        /// </summary>
        public static byte EasedByteElastic(byte from, byte to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EByte, EFloat, byte>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// sbyte 的 Eased 计算。
        /// </summary>
        public static sbyte EasedSByte(sbyte from, sbyte to, float t, Ease ease = Ease.Linear) => EasedVal<ESByte, EFloat, sbyte>(from, to, t, ease);

        /// <summary>
        /// sbyte 的 Eased Back 计算。
        /// </summary>
        public static sbyte EasedSByteBack(sbyte from, sbyte to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<ESByte, EFloat, sbyte>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// sbyte 的 Eased Elastic 计算。
        /// </summary>
        public static sbyte EasedSByteElastic(sbyte from, sbyte to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<ESByte, EFloat, sbyte>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// char 的 Eased 计算。
        /// </summary>
        public static char EasedChar(char from, char to, float t, Ease ease = Ease.Linear) => EasedVal<EChar, EFloat, char>(from, to, t, ease);

        /// <summary>
        /// char 的 Eased Back 计算。
        /// </summary>
        public static char EasedCharBack(char from, char to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EChar, EFloat, char>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// char 的 Eased Elastic 计算。
        /// </summary>
        public static char EasedCharElastic(char from, char to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EChar, EFloat, char>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// short 的 Eased 计算。
        /// </summary>
        public static short EasedShort(short from, short to, float t, Ease ease = Ease.Linear) => EasedVal<EShort, EFloat, short>(from, to, t, ease);

        /// <summary>
        /// short 的 Eased Back 计算。
        /// </summary>
        public static short EasedShortBack(short from, short to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EShort, EFloat, short>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// short 的 Eased Elastic 计算。
        /// </summary>
        public static short EasedShortElastic(short from, short to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EShort, EFloat, short>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// ushort 的 Eased 计算。
        /// </summary>
        public static ushort EasedUShort(ushort from, ushort to, float t, Ease ease = Ease.Linear) => EasedVal<EUShort, EFloat, ushort>(from, to, t, ease);

        /// <summary>
        /// ushort 的 Eased Back 计算。
        /// </summary>
        public static ushort EasedUShortBack(ushort from, ushort to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EUShort, EFloat, ushort>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// ushort 的 Eased Elastic 计算。
        /// </summary>
        public static ushort EasedUShortElastic(ushort from, ushort to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EUShort, EFloat, ushort>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// int 的 Eased 计算。
        /// </summary>
        public static int EasedInt(int from, int to, float t, Ease ease = Ease.Linear) => EasedVal<EInt, EFloat, int>(from, to, t, ease);

        /// <summary>
        /// int 的 Eased Back 计算。
        /// </summary>
        public static int EasedIntBack(int from, int to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EInt, EFloat, int>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// int 的 Eased Elastic 计算。
        /// </summary>
        public static int EasedIntElastic(int from, int to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EInt, EFloat, int>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// uint 的 Eased 计算。
        /// </summary>
        public static uint EasedUInt(uint from, uint to, float t, Ease ease = Ease.Linear) => EasedVal<EUInt, EFloat, uint>(from, to, t, ease);

        /// <summary>
        /// uint 的 Eased Back 计算。
        /// </summary>
        public static uint EasedUIntBack(uint from, uint to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EUInt, EFloat, uint>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// uint 的 Eased Elastic 计算。
        /// </summary>
        public static uint EasedUIntElastic(uint from, uint to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EUInt, EFloat, uint>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// long 的 Eased 计算。
        /// </summary>
        public static long EasedLong(long from, long to, float t, Ease ease = Ease.Linear) => EasedVal<ELong, EFloat, long>(from, to, t, ease);

        /// <summary>
        /// long 的 Eased Back 计算。
        /// </summary>
        public static long EasedLongBack(long from, long to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<ELong, EFloat, long>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// long 的 Eased Elastic 计算。
        /// </summary>
        public static long EasedLongElastic(long from, long to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<ELong, EFloat, long>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// ulong 的 Eased 计算。
        /// </summary>
        public static ulong EasedULong(ulong from, ulong to, float t, Ease ease = Ease.Linear) => EasedVal<EULong, EFloat, ulong>(from, to, t, ease);

        /// <summary>
        /// ulong 的 Eased Back 计算。
        /// </summary>
        public static ulong EasedULongBack(ulong from, ulong to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EULong, EFloat, ulong>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// ulong 的 Eased Elastic 计算。
        /// </summary>
        public static ulong EasedULongElastic(ulong from, ulong to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EULong, EFloat, ulong>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        // ========== 浮点类型 ==========
        /// <summary>
        /// float 的 Eased 计算。
        /// </summary>
        public static float EasedFloat(float from, float to, float t, Ease ease = Ease.Linear) => EasedVal<EFloat, EFloat, float>(from, to, t, ease);

        /// <summary>
        /// float 的 Eased Back 计算。
        /// </summary>
        public static float EasedFloatBack(float from, float to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EFloat, EFloat, float>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// float 的 Eased Elastic 计算。
        /// </summary>
        public static float EasedFloatElastic(float from, float to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EFloat, EFloat, float>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// double 的 Eased 计算。
        /// </summary>
        public static double EasedDouble(double from, double to, float t, Ease ease = Ease.Linear) => EasedVal<EDouble, EFloat, double>(from, to, t, ease);

        /// <summary>
        /// double 的 Eased Back 计算。
        /// </summary>
        public static double EasedDoubleBack(double from, double to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EDouble, EFloat, double>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// double 的 Eased Elastic 计算。
        /// </summary>
        public static double EasedDoubleElastic(double from, double to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EDouble, EFloat, double>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// decimal 的 Eased 计算。
        /// </summary>
        public static decimal EasedDecimal(decimal from, decimal to, float t, Ease ease = Ease.Linear) => EasedVal<EDecimal, EFloat, decimal>(from, to, t, ease);

        /// <summary>
        /// decimal 的 Eased Back 计算。
        /// </summary>
        public static decimal EasedDecimalBack(decimal from, decimal to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EDecimal, EFloat, decimal>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// decimal 的 Eased Elastic 计算。
        /// </summary>
        public static decimal EasedDecimalElastic(decimal from, decimal to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EDecimal, EFloat, decimal>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        // ========== Unity 复合类型 ==========
        /// <summary>
        /// Vector2 的 Eased 计算。
        /// </summary>
        public static Vector2 EasedVec2(Vector2 from, Vector2 to, float t, Ease ease = Ease.Linear) => EasedVal<EVec2, EVec2, Vector2>(from, to, t, ease);

        /// <summary>
        /// Vector2 的 Eased Back 计算。
        /// </summary>
        public static Vector2 EasedVec2Back(Vector2 from, Vector2 to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EVec2, EVec2, Vector2>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// Vector2 的 Eased Elastic 计算。
        /// </summary>
        public static Vector2 EasedVec2Elastic(Vector2 from, Vector2 to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EVec2, EVec2, Vector2>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// Vector3 的 Eased 计算。
        /// </summary>
        public static Vector3 EasedVec3(Vector3 from, Vector3 to, float t, Ease ease = Ease.Linear) => EasedVal<EVec3, EVec3, Vector3>(from, to, t, ease);

        /// <summary>
        /// Vector3 的 Eased Back 计算。
        /// </summary>
        public static Vector3 EasedVec3Back(Vector3 from, Vector3 to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EVec3, EVec3, Vector3>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// Vector3 的 Eased Elastic 计算。
        /// </summary>
        public static Vector3 EasedVec3Elastic(Vector3 from, Vector3 to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EVec3, EVec3, Vector3>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        // ========== Vec3 Slerp 版本 ==========
        /// <summary>
        /// Vector3 的 Slerp Eased 计算。
        /// </summary>
        public static Vector3 EasedVec3Slerp(Vector3 from, Vector3 to, float t, Ease ease = Ease.Linear) => Vector3.Slerp(from, to, Eval(ease, t));

        /// <summary>
        /// Vector3 的 Slerp Eased Back 计算。
        /// </summary>
        public static Vector3 EasedVec3SlerpBack(Vector3 from, Vector3 to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => Vector3.Slerp(from, to, Eval(BackOfMode(inOut), t, overshoot));

        /// <summary>
        /// Vector3 的 Slerp Eased Elastic 计算。
        /// </summary>
        public static Vector3 EasedVec3SlerpElastic(Vector3 from, Vector3 to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => Vector3.Slerp(from, to, Eval(ElasticOfMode(inOut), t, amplitude: amplitude, period: period));

        /// <summary>
        /// Vector4 的 Eased 计算。
        /// </summary>
        public static Vector4 EasedVec4(Vector4 from, Vector4 to, float t, Ease ease = Ease.Linear) => EasedVal<EVec4, EVec4, Vector4>(from, to, t, ease);

        /// <summary>
        /// Vector4 的 Eased Back 计算。
        /// </summary>
        public static Vector4 EasedVec4Back(Vector4 from, Vector4 to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EVec4, EVec4, Vector4>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// Vector4 的 Eased Elastic 计算。
        /// </summary>
        public static Vector4 EasedVec4Elastic(Vector4 from, Vector4 to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EVec4, EVec4, Vector4>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// Color 的 Eased 计算。
        /// </summary>
        public static Color EasedColor(Color from, Color to, float t, Ease ease = Ease.Linear) => EasedVal<EColor, EColor, Color>(from, to, t, ease);

        /// <summary>
        /// Color 的 Eased Back 计算。
        /// </summary>
        public static Color EasedColorBack(Color from, Color to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<EColor, EColor, Color>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// Color 的 Eased Elastic 计算。
        /// </summary>
        public static Color EasedColorElastic(Color from, Color to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<EColor, EColor, Color>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        /// <summary>
        /// Quaternion 的 Eased 计算。这里还是换成 Unity 的 Lerp，因为里面做了归一化。
        /// </summary>
        public static Quaternion EasedQuat(Quaternion from, Quaternion to, float t, Ease ease = Ease.Linear) => Quaternion.Lerp(from, to, Eval(ease, t));

        /// <summary>
        /// Quaternion 的 Eased Back 计算。
        /// </summary>
        public static Quaternion EasedQuatBack(Quaternion from, Quaternion to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => Quaternion.Lerp(from, to, Eval(BackOfMode(inOut), t, overshoot));

        /// <summary>
        /// Quaternion 的 Eased Elastic 计算。
        /// </summary>
        public static Quaternion EasedQuatElastic(Quaternion from, Quaternion to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => Quaternion.Lerp(from, to, Eval(ElasticOfMode(inOut), t, amplitude: amplitude, period: period));

        // ========== Quat Slerp 版本 ==========
        /// <summary>
        /// Quaternion 的 Slerp Eased 计算。
        /// </summary>
        public static Quaternion EasedQuatSlerp(Quaternion from, Quaternion to, float t, Ease ease = Ease.Linear) => Quaternion.Slerp(from, to, Eval(ease, t));

        /// <summary>
        /// Quaternion 的 Slerp Eased Back 计算。
        /// </summary>
        public static Quaternion EasedQuatSlerpBack(Quaternion from, Quaternion to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => Quaternion.Slerp(from, to, Eval(BackOfMode(inOut), t, overshoot));

        /// <summary>
        /// Quaternion 的 Slerp Eased Elastic 计算。
        /// </summary>
        public static Quaternion EasedQuatSlerpElastic(Quaternion from, Quaternion to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => Quaternion.Slerp(from, to, Eval(ElasticOfMode(inOut), t, amplitude: amplitude, period: period));

        /// <summary>
        /// Rect 的 Eased 计算。
        /// </summary>
        public static Rect EasedRect(Rect from, Rect to, float t, Ease ease = Ease.Linear) => EasedVal<ERect, ERect, Rect>(from, to, t, ease);

        /// <summary>
        /// Rect 的 Eased Back 计算。
        /// </summary>
        public static Rect EasedRectBack(Rect from, Rect to, float t, EaseInOut inOut = EaseInOut.In, float overshoot = 1.70158f) => EasedVal<ERect, ERect, Rect>(from, to, t, BackOfMode(inOut), overshoot);

        /// <summary>
        /// Rect 的 Eased Elastic 计算。
        /// </summary>
        public static Rect EasedRectElastic(Rect from, Rect to, float t, EaseInOut inOut = EaseInOut.In, float amplitude = 1f, float period = 0.3f) => EasedVal<ERect, ERect, Rect>(from, to, t, ElasticOfMode(inOut), amplitude: amplitude, period: period);

        static Ease BackOfMode(EaseInOut inOut)
        {
            return inOut switch
            {
                EaseInOut.In => Ease.InBack,
                EaseInOut.Out => Ease.OutBack,
                EaseInOut.InOut => Ease.InOutBack,
                _ => throw new ArgumentOutOfRangeException(nameof(inOut), inOut, null)
            };
        }

        static Ease ElasticOfMode(EaseInOut inOut)
        {
            return inOut switch
            {
                EaseInOut.In => Ease.InElastic,
                EaseInOut.Out => Ease.OutElastic,
                EaseInOut.InOut => Ease.InOutElastic,
                _ => throw new ArgumentOutOfRangeException(nameof(inOut), inOut, null)
            };
        }
    }

    /// <summary>
    /// Ease 的 In/Out/InOut 模式。
    /// </summary>
    public enum EaseInOut
    {
        /// <summary>
        /// In。
        /// </summary>
        In,

        /// <summary>
        /// Out。
        /// </summary>
        Out,

        /// <summary>
        /// InOut。
        /// </summary>
        InOut,
    }
}