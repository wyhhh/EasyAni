using System;
using UnityEngine;

namespace EasyAniLib
{
    // 全部数值类型的 Lerp 实现：
    partial class Tween
    {
        /// <summary>
        /// byte 的 Lerp。
        /// </summary>
        public static byte ByteLerp(byte from, byte to, float t) => (byte)(from + (to - from) * t);

        /// <summary>
        /// sbyte 的 Lerp。
        /// </summary>
        public static sbyte SByteLerp(sbyte from, sbyte to, float t) => (sbyte)(from + (to - from) * t);

        /// <summary>
        /// char 的 Lerp。
        /// </summary>
        public static char CharLerp(char from, char to, float t) => (char)(from + (to - from) * t);

        /// <summary>
        /// short 的 Lerp。
        /// </summary>
        public static short ShortLerp(short from, short to, float t) => (short)(from + (to - from) * t);

        /// <summary>
        /// ushort 的 Lerp。
        /// </summary>
        public static ushort UShortLerp(ushort from, ushort to, float t) => (ushort)(from + (to - from) * t);

        /// <summary>
        /// int 的 Lerp。
        /// </summary>
        public static int IntLerp(int from, int to, float t) => (int)(from + (to - from) * t);

        /// <summary>
        /// uint 的 Lerp。
        /// </summary>
        public static uint UIntLerp(uint from, uint to, float t) => (uint)(from + (to - from) * t);

        /// <summary>
        /// long 的 Lerp。
        /// </summary>
        public static long LongLerp(long from, long to, float t) => (long)(from + (to - from) * t);

        /// <summary>
        /// ulong 的 Lerp。
        /// </summary>
        public static ulong ULongLerp(ulong from, ulong to, float t) => (ulong)(from + (to - from) * t);

        /// <summary>
        /// float 的 Lerp。
        /// </summary>
        public static float FloatLerp(float from, float to, float t) => from + (to - from) * t;

        /// <summary>
        /// double 的 Lerp。
        /// </summary>
        public static double DoubleLerp(double from, double to, float t) => from + (to - from) * t;

        /// <summary>
        /// decimal 的 Lerp。
        /// </summary>
        public static decimal DecimalLerp(decimal from, decimal to, float t) => from + (to - from) * (decimal)t;

        /// <summary>
        /// Rect 的 Lerp。
        /// </summary>
        public static Rect RectLerp(this Rect from, Rect to, float t) => new(new Rect(from.x + (to.x - from.x) * t,
            from.y + (to.y - from.y) * t,
            from.width + (to.width - from.width) * t,
            from.height + (to.height - from.height) * t));

        /// <summary>
        /// Rect 的 Lerp（按 <c>(xMin, yMin, xMax, yMax)</c> 逐分量插值）。
        /// <para/>
        /// 与 <see cref="RectLerp"/> 的区别：<see cref="RectLerp"/> 对 <c>(x, y, width, height)</c> 插值，
        /// 本方法对 <c>(xMin, yMin, xMax, yMax)</c> 插值。两者数学上等价（<c>xMax = x + width</c> 线性），
        /// 但参数化不同，适用于“四边各自线性变化”的语义。
        /// </summary>
        public static Rect RectLerpMinMax(this Rect from, Rect to, float t)
            => UnityEngine.Rect.MinMaxRect(from.xMin + (to.xMin - from.xMin) * t,
                from.yMin + (to.yMin - from.yMin) * t,
                from.xMax + (to.xMax - from.xMax) * t,
                from.yMax + (to.yMax - from.yMax) * t);

        /// <summary>
        /// 用于占位的null go，那么可以Null.MoveTo(ts)/ColorTo等等：
        /// </summary>
        public const GameObject Null = null;
    }
}