using System;
using UnityEngine;

namespace EasyAniLib
{
    partial class Tween
    {
#region decimal

        /// <summary>
        /// decimal 的 Snap。
        /// </summary>
        public static decimal Snap(this decimal val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var decStep = (decimal)step;
            var divided = val / decStep;
            var snapped = RoundDecimal(divided, mode);
            return snapped * decStep;
        }

#endregion

#region 基础数值类型

        // ---- 有符号整数 ----
        // 如果为某项为 0，那么表明这项不参与计算，返回原值：
        // 如果某项为负数，那么根据 mode 的不同可能和正值一样的效果
        // 或者不同，但是不会是反向的作用：
        // 注意如果当前 step 大于 val，那么会返回 0，这可能不是你想要的
        // 结果，这种情况应该自行处理，比如使用增量 Snap，pos += Snap(posDelta)
        // 而不是 pos = Snap(pos)：
        /// <summary>
        /// byte 的 Snap。
        /// </summary>
        public static byte Snap(this byte val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return (byte)(snapped * step);
        }

        /// <summary>
        /// sbyte 的 Snap。
        /// </summary>
        public static sbyte Snap(this sbyte val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return (sbyte)(snapped * step);
        }

        /// <summary>
        /// short 的 Snap。
        /// </summary>
        public static short Snap(this short val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return (short)(snapped * step);
        }

        /// <summary>
        /// ushort 的 Snap。
        /// </summary>
        public static ushort Snap(this ushort val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return (ushort)(snapped * step);
        }

        /// <summary>
        /// int 的 Snap。
        /// 注意这里最后是用的截断，比如 2*1.9 = 3.8 会变成 3，但是这里不要再用
        /// Round To Even 或者 Away From Zero，这样某些 Case 时数据会来回横跳。
        /// </summary>
        public static int Snap(this int val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return (int)(snapped * step);
        }

        /// <summary>
        /// uint 的 Snap。
        /// </summary>
        public static uint Snap(this uint val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return (uint)(snapped * step);
        }

        /// <summary>
        /// long 的 Snap。
        /// </summary>
        public static long Snap(this long val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / (double)step;
            var snapped = RoundDouble(divided, mode);
            return (long)(snapped * step);
        }

        /// <summary>
        /// ulong 的 Snap。
        /// </summary>
        public static ulong Snap(this ulong val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / (double)step;
            var snapped = RoundDouble(divided, mode);
            return (ulong)(snapped * step);
        }

// ---- 浮点 ----
        /// <summary>
        /// float 的 Snap。
        /// </summary>
        public static float Snap(this float val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundFloat(divided, mode);
            return snapped * step;
        }

        /// <summary>
        /// double 的 Snap。
        /// </summary>
        public static double Snap(this double val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            if (step == 0) return val;

            var divided = val / step;
            var snapped = RoundDouble(divided, mode);
            return snapped * step;
        }

// ---- 字符 ----
        /// <summary>
        /// char 的 Snap。
        /// </summary>
        public static char Snap(this char val, float step = 1f, SnapMode mode = SnapMode.ToZero)
        {
            var snapped = ((ushort)val).Snap(step, mode);
            return (char)snapped;
        }

#endregion

#region 核心舍入逻辑（仿 .NET 源码实现）

        /// <summary>
        /// float 的舍入逻辑。
        /// </summary>
        public static float RoundFloat(float value, SnapMode mode)
        {
            switch (mode)
            {
                case SnapMode.ToZero:
                    return MathF.Truncate(value);
                case SnapMode.ToEven:
                    return MathF.Round(value);
                case SnapMode.AwayFromZero:
                    return MathF.Truncate(value + (value >= 0 ? 0.5f : -0.5f));
                case SnapMode.Floor:
                    return MathF.Floor(value);
                case SnapMode.Ceiling:
                    return MathF.Ceiling(value);
                default:
                    throw new ArgumentException($"Invalid SnapMode:  {mode} ");
            }
        }

        /// <summary>
        /// double 的舍入逻辑。
        /// </summary>
        public static double RoundDouble(double value, SnapMode mode)
        {
            switch (mode)
            {
                case SnapMode.ToEven:
                    return Math.Round(value);
                case SnapMode.AwayFromZero:
                    return Math.Truncate(value + (value >= 0 ? 0.5 : -0.5));
                case SnapMode.ToZero:
                    return Math.Truncate(value);
                case SnapMode.Floor:
                    return Math.Floor(value);
                case SnapMode.Ceiling:
                    return Math.Ceiling(value);
                default:
                    throw new ArgumentException($"Invalid SnapMode:  {mode} ");
            }
        }

        /// <summary>
        /// decimal 的舍入逻辑。
        /// </summary>
        public static decimal RoundDecimal(decimal value, SnapMode mode)
        {
            switch (mode)
            {
                case SnapMode.ToEven:
                    return Math.Round(value, MidpointRounding.ToEven);
                case SnapMode.AwayFromZero:
                    return Math.Round(value, MidpointRounding.AwayFromZero);
                case SnapMode.ToZero:
                    return Math.Truncate(value);
                case SnapMode.Floor:
                    return Math.Floor(value);
                case SnapMode.Ceiling:
                    return Math.Ceiling(value);
                default:
                    throw new ArgumentException($"Invalid SnapMode:  {mode} ");
            }
        }

#endregion

#region 复合类型

        // ---- Vector2 ----
        /// <summary>
        /// Vector2 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static Vector2 Snap(this Vector2 val, float step = 1f, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step, mode),
            val.y.Snap(step, mode));

        /// <summary>
        /// Vector2 的 Snap。
        /// </summary>
        public static Vector2 Snap(this Vector2 val, Vector2 step, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step.x, mode),
            val.y.Snap(step.y, mode));

        // ---- Vector3 ----
        /// <summary>
        /// Vector3 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static Vector3 Snap(this Vector3 val, float step = 1f, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step, mode),
            val.y.Snap(step, mode),
            val.z.Snap(step, mode));

        /// <summary>
        /// Vector3 的 Snap。
        /// </summary>
        public static Vector3 Snap(this Vector3 val, Vector3 step, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step.x, mode),
            val.y.Snap(step.y, mode),
            val.z.Snap(step.z, mode));

        // ---- Vector4 ----
        /// <summary>
        /// Vector4 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static Vector4 Snap(this Vector4 val, float step = 1f, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step, mode),
            val.y.Snap(step, mode),
            val.z.Snap(step, mode),
            val.w.Snap(step, mode));

        /// <summary>
        /// Vector4 的 Snap。
        /// </summary>
        public static Vector4 Snap(this Vector4 val, Vector4 step, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step.x, mode),
            val.y.Snap(step.y, mode),
            val.z.Snap(step.z, mode),
            val.w.Snap(step.w, mode));

        // ---- Color ----
        /// <summary>
        /// Color 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static Color Snap(this Color val, float step = 0.1f, SnapMode mode = SnapMode.ToZero) => new(val.r.Snap(step, mode),
            val.g.Snap(step, mode),
            val.b.Snap(step, mode),
            val.a.Snap(step, mode));

        /// <summary>
        /// Color 的 Snap。
        /// </summary>
        public static Color Snap(this Color val, Color step, SnapMode mode = SnapMode.ToZero) => new(val.r.Snap(step.r, mode),
            val.g.Snap(step.g, mode),
            val.b.Snap(step.b, mode),
            val.a.Snap(step.a, mode));

        // ---- Quaternion ----
        /// <summary>
        /// Quaternion 的欧拉角 Snap，使用统一的 float 步长。
        /// </summary>
        public static Quaternion SnapEuler(this Quaternion val, float angleStep = 1f, SnapMode mode = SnapMode.ToZero) =>
            val.SnapEuler(new Vector3(angleStep, angleStep, angleStep), mode);

        /// <summary>
        /// Quaternion 的欧拉角 Snap。
        /// </summary>
        public static Quaternion SnapEuler(this Quaternion val, Vector3 eulerStep, SnapMode mode = SnapMode.ToZero)
        {
            var euler = val.eulerAngles;
            euler = euler.Snap(eulerStep, mode);
            return Quaternion.Euler(euler);
        }

        /// <summary>
        /// Quaternion 的角度 Snap。
        /// </summary>
        public static Quaternion SnapAngle(this Quaternion val, float angleStep = 1f, SnapMode mode = SnapMode.ToZero)
        {
            val.ToAngleAxis(out var angle, out var axis);

            if (axis.sqrMagnitude < 0.0001f)
                return Quaternion.identity;

            var snappedAngle = angle.Snap(angleStep, mode);
            return Quaternion.AngleAxis(snappedAngle, axis);
        }

        /// <summary>
        /// 把任意旋转，对齐到一组预定义的"允许的旋转"中最接近的那个。
        /// </summary>
        public static Quaternion SnapToSet(this Quaternion val, Quaternion[] discreteSet)
        {
            if (discreteSet == null || discreteSet.Length == 0) return val;

            var maxDot = -2f;
            var bestIndex = 0;

            for (var i = 0; i < discreteSet.Length; i++)
            {
                var dot = Mathf.Abs(Quaternion.Dot(val, discreteSet[i]));

                if (dot > maxDot)
                {
                    maxDot = dot;
                    bestIndex = i;
                }
            }

            if (Quaternion.Dot(val, discreteSet[bestIndex]) < 0f)
            {
                var q = discreteSet[bestIndex];
                return new Quaternion(-q.x, -q.y, -q.z, -q.w);
            }

            return discreteSet[bestIndex];
        }

        // ---- Rect ----
        /// <summary>
        /// Rect 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static Rect Snap(this Rect val, float step = 1f, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step, mode),
            val.y.Snap(step, mode),
            val.width.Snap(step, mode),
            val.height.Snap(step, mode));

        /// <summary>
        /// Rect 的 Snap。
        /// </summary>
        public static Rect Snap(this Rect val, Rect step, SnapMode mode = SnapMode.ToZero) => new(val.x.Snap(step.x, mode),
            val.y.Snap(step.y, mode),
            val.width.Snap(step.width, mode),
            val.height.Snap(step.height, mode));

        // static void WarningStepZero(float step)
        // {
        //     if (step == 0)
        //         Log.Warning($"在调用 {nameof(Snap)} 时，参数 {nameof(step)} 为0时返回原值");
        // }

#endregion

        /// <summary>
        /// EByte 的 Snap。
        /// </summary>
        public static EByte Snap(this EByte val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((byte)val).Snap(step, mode);

        /// <summary>
        /// ESByte 的 Snap。
        /// </summary>
        public static ESByte Snap(this ESByte val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((sbyte)val).Snap(step, mode);

        /// <summary>
        /// EChar 的 Snap。
        /// </summary>
        public static EChar Snap(this EChar val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((char)val).Snap(step, mode);

        /// <summary>
        /// EShort 的 Snap。
        /// </summary>
        public static EShort Snap(this EShort val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((short)val).Snap(step, mode);

        /// <summary>
        /// EUShort 的 Snap。
        /// </summary>
        public static EUShort Snap(this EUShort val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((ushort)val).Snap(step, mode);

        /// <summary>
        /// EInt 的 Snap。
        /// </summary>
        public static EInt Snap(this EInt val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((int)val).Snap(step, mode);

        /// <summary>
        /// EUInt 的 Snap。
        /// </summary>
        public static EUInt Snap(this EUInt val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((uint)val).Snap(step, mode);

        /// <summary>
        /// ELong 的 Snap。
        /// </summary>
        public static ELong Snap(this ELong val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((long)val).Snap(step, mode);

        /// <summary>
        /// EULong 的 Snap。
        /// </summary>
        public static EULong Snap(this EULong val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((ulong)val).Snap(step, mode);

        /// <summary>
        /// EFloat 的 Snap。
        /// </summary>
        public static EFloat Snap(this EFloat val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((float)val).Snap(step, mode);

        /// <summary>
        /// EDouble 的 Snap。
        /// </summary>
        public static EDouble Snap(this EDouble val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((double)val).Snap(step, mode);

        /// <summary>
        /// EDecimal 的 Snap。
        /// </summary>
        public static EDecimal Snap(this EDecimal val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((decimal)val).Snap(step, mode);

        /// <summary>
        /// EVec2 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static EVec2 Snap(this EVec2 val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((Vector2)val).Snap(step, mode);

        /// <summary>
        /// EVec2 的 Snap。
        /// </summary>
        public static EVec2 Snap(this EVec2 val, Vector2 step, SnapMode mode = SnapMode.ToZero)
            => ((Vector2)val).Snap(step, mode);

        /// <summary>
        /// EVec3 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static EVec3 Snap(this EVec3 val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((Vector3)val).Snap(step, mode);

        /// <summary>
        /// EVec3 的 Snap。
        /// </summary>
        public static EVec3 Snap(this EVec3 val, Vector3 step, SnapMode mode = SnapMode.ToZero)
            => ((Vector3)val).Snap(step, mode);

        /// <summary>
        /// EVec4 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static EVec4 Snap(this EVec4 val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((Vector4)val).Snap(step, mode);

        /// <summary>
        /// EVec4 的 Snap。
        /// </summary>
        public static EVec4 Snap(this EVec4 val, Vector4 step, SnapMode mode = SnapMode.ToZero)
            => ((Vector4)val).Snap(step, mode);

        /// <summary>
        /// EColor 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static EColor Snap(this EColor val, float step = 0.1f, SnapMode mode = SnapMode.ToZero)
            => ((Color)val).Snap(step, mode);

        /// <summary>
        /// EColor 的 Snap。
        /// </summary>
        public static EColor Snap(this EColor val, Color step, SnapMode mode = SnapMode.ToZero)
            => ((Color)val).Snap(step, mode);

        /// <summary>
        /// ERect 的 Snap，使用统一的 float 步长。
        /// </summary>
        public static ERect Snap(this ERect val, float step = 1f, SnapMode mode = SnapMode.ToZero)
            => ((Rect)val).Snap(step, mode);

        /// <summary>
        /// ERect 的 Snap。
        /// </summary>
        public static ERect Snap(this ERect val, ERect step, SnapMode mode = SnapMode.ToZero)
            => ((Rect)val).Snap(step, mode);

        /// <summary>
        /// EQuat 的欧拉角 Snap。
        /// </summary>
        public static EQuat SnapEuler(this EQuat val, float angleStep = 1f, SnapMode mode = SnapMode.ToZero)
            => ((Quaternion)val).SnapEuler(angleStep, mode);

        /// <summary>
        /// EQuat 的欧拉角 Snap。
        /// </summary>
        public static EQuat SnapEuler(this EQuat val, Vector3 eulerStep, SnapMode mode = SnapMode.ToZero)
            => ((Quaternion)val).SnapEuler(eulerStep, mode);

        /// <summary>
        /// EQuat 的角度 Snap。
        /// </summary>
        public static EQuat SnapAngle(this EQuat val, float angleStep = 1f, SnapMode mode = SnapMode.ToZero)
            => ((Quaternion)val).SnapAngle(angleStep, mode);

        /// <summary>
        /// EQuat 的离散集合 Snap。
        /// </summary>
        public static EQuat SnapToSet(this EQuat val, Quaternion[] discreteSet)
            => ((Quaternion)val).SnapToSet(discreteSet);
    }
}