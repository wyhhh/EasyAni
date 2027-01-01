using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// Ease 类型。
    /// </summary>
    public enum Ease
    {
        // 保持Linear第一位，因为是默认值：
        Linear,
        InQuad, OutQuad, InOutQuad,
        InCubic, OutCubic, InOutCubic,
        InQuart, OutQuart, InOutQuart,
        InQuint, OutQuint, InOutQuint,
        InSine, OutSine, InOutSine,
        InExpo, OutExpo, InOutExpo,
        InCirc, OutCirc, InOutCirc,
        InBack, OutBack, InOutBack,
        InElastic, OutElastic, InOutElastic,
        InBounce, OutBounce, InOutBounce
    }

    /// <summary>
    /// 完整缓动函数库 - 纯 t 版本（无 b, c, d）。
    /// 所有函数输入 0~1 的进度 t，返回变形后的 0~1 进度。
    /// </summary>
    partial class Tween
    {
        /// <summary>
        /// 根据 EaseType 计算缓动后的 t 值。
        /// </summary>
        /// <param name="ease">缓动类型。</param>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="overshoot">过冲量。默认 1.70158f。</param>
        /// <param name="amplitude">振幅。默认 1f。</param>
        /// <param name="period">周期。默认 0.3f。</param>
        public static float Eval(Ease ease, float t,
            float overshoot = 1.70158f, float amplitude = 1f, float period = 0.3f)
        {
            return ease switch
            {
                Ease.Linear => Linear(t),
                Ease.InQuad => InQuad(t),
                Ease.OutQuad => OutQuad(t),
                Ease.InOutQuad => InOutQuad(t),
                Ease.InCubic => InCubic(t),
                Ease.OutCubic => OutCubic(t),
                Ease.InOutCubic => InOutCubic(t),
                Ease.InQuart => InQuart(t),
                Ease.OutQuart => OutQuart(t),
                Ease.InOutQuart => InOutQuart(t),
                Ease.InQuint => InQuint(t),
                Ease.OutQuint => OutQuint(t),
                Ease.InOutQuint => InOutQuint(t),
                Ease.InSine => InSine(t),
                Ease.OutSine => OutSine(t),
                Ease.InOutSine => InOutSine(t),
                Ease.InExpo => InExpo(t),
                Ease.OutExpo => OutExpo(t),
                Ease.InOutExpo => InOutExpo(t),
                Ease.InCirc => InCirc(t),
                Ease.OutCirc => OutCirc(t),
                Ease.InOutCirc => InOutCirc(t),
                Ease.InBack => InBack(t, overshoot),
                Ease.OutBack => OutBack(t, overshoot),
                Ease.InOutBack => InOutBack(t, overshoot),
                Ease.InElastic => InElastic(t, amplitude, period),
                Ease.OutElastic => OutElastic(t, amplitude, period),
                Ease.InOutElastic => InOutElastic(t, amplitude, period),
                Ease.InBounce => InBounce(t),
                Ease.OutBounce => OutBounce(t),
                Ease.InOutBounce => InOutBounce(t),
                _ => t
            };
        }

        /// <summary>
        /// 根据 EaseType 计算缓动后的 t 值。特殊参数使用默认值：
        /// </summary>
        /// <param name="ease">缓动类型。</param>
        /// <param name="t">进度 t（0-1）。</param> 
        public static float Eval(Ease ease, float t)
        {
            return ease switch
            {
                Ease.Linear => Linear(t),
                Ease.InQuad => InQuad(t),
                Ease.OutQuad => OutQuad(t),
                Ease.InOutQuad => InOutQuad(t),
                Ease.InCubic => InCubic(t),
                Ease.OutCubic => OutCubic(t),
                Ease.InOutCubic => InOutCubic(t),
                Ease.InQuart => InQuart(t),
                Ease.OutQuart => OutQuart(t),
                Ease.InOutQuart => InOutQuart(t),
                Ease.InQuint => InQuint(t),
                Ease.OutQuint => OutQuint(t),
                Ease.InOutQuint => InOutQuint(t),
                Ease.InSine => InSine(t),
                Ease.OutSine => OutSine(t),
                Ease.InOutSine => InOutSine(t),
                Ease.InExpo => InExpo(t),
                Ease.OutExpo => OutExpo(t),
                Ease.InOutExpo => InOutExpo(t),
                Ease.InCirc => InCirc(t),
                Ease.OutCirc => OutCirc(t),
                Ease.InOutCirc => InOutCirc(t),
                Ease.InBack => InBack(t),
                Ease.OutBack => OutBack(t),
                Ease.InOutBack => InOutBack(t),
                Ease.InElastic => InElastic(t),
                Ease.OutElastic => OutElastic(t),
                Ease.InOutElastic => InOutElastic(t),
                Ease.InBounce => InBounce(t),
                Ease.OutBounce => OutBounce(t),
                Ease.InOutBounce => InOutBounce(t),
                _ => t
            };
        }
        
        // ============================================================
        // 基础类：只有 t
        // ============================================================

        // 安全范围总结：
        // Ease 类型	返回值范围	是否安全
        // Linear	0~1	✅
        // Quad / Cubic / Quart / Quint	0~1	✅
        // Sine	0~1	✅
        // Expo	0~1	✅
        // Circ	0~1	✅
        // Back	可能 < 0 或 > 1	⚠️
        // Elastic	可能 < 0 或 > 1	⚠️
        // Bounce	OutBounce 安全，InBounce 可能 < 0	⚠️
        /// <summary>
        /// Linear 缓动。
        /// </summary>
        public static float Linear(float t) => t;

#region Quad (二次方)

        /// <summary>
        /// InQuad 缓动。
        /// </summary>
        public static float InQuad(float t) => t * t;

        /// <summary>
        /// OutQuad 缓动。
        /// </summary>
        public static float OutQuad(float t) => 1f - (1f - t) * (1f - t);

        /// <summary>
        /// InOutQuad 缓动。
        /// </summary>
        public static float InOutQuad(float t)
        {
            if (t < 0.5f) return 2f * t * t;

            return 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
        }

#endregion

#region Cubic (三次方)

        /// <summary>
        /// InCubic 缓动。
        /// </summary>
        public static float InCubic(float t) => t * t * t;

        /// <summary>
        /// OutCubic 缓动。
        /// </summary>
        public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);

        /// <summary>
        /// InOutCubic 缓动。
        /// </summary>
        public static float InOutCubic(float t)
        {
            if (t < 0.5f) return 4f * t * t * t;

            return 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
        }

#endregion

#region Quart (四次方)

        /// <summary>
        /// InQuart 缓动。
        /// </summary>
        public static float InQuart(float t) => t * t * t * t;

        /// <summary>
        /// OutQuart 缓动。
        /// </summary>
        public static float OutQuart(float t) => 1f - Mathf.Pow(1f - t, 4f);

        /// <summary>
        /// InOutQuart 缓动。
        /// </summary>
        public static float InOutQuart(float t)
        {
            if (t < 0.5f) return 8f * t * t * t * t;

            return 1f - Mathf.Pow(-2f * t + 2f, 4f) / 2f;
        }

#endregion

#region Quint (五次方)

        /// <summary>
        /// InQuint 缓动。
        /// </summary>
        public static float InQuint(float t) => t * t * t * t * t;

        /// <summary>
        /// OutQuint 缓动。
        /// </summary>
        public static float OutQuint(float t) => 1f - Mathf.Pow(1f - t, 5f);

        /// <summary>
        /// InOutQuint 缓动。
        /// </summary>
        public static float InOutQuint(float t)
        {
            if (t < 0.5f) return 16f * t * t * t * t * t;

            return 1f - Mathf.Pow(-2f * t + 2f, 5f) / 2f;
        }

#endregion

#region Sine (正弦)

        /// <summary>
        /// InSine 缓动。
        /// </summary>
        public static float InSine(float t) => 1f - Mathf.Cos(t * Mathf.PI / 2f);

        /// <summary>
        /// OutSine 缓动。
        /// </summary>
        public static float OutSine(float t) => Mathf.Sin(t * Mathf.PI / 2f);

        /// <summary>
        /// InOutSine 缓动。
        /// </summary>
        public static float InOutSine(float t) => -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;

#endregion

#region Expo (指数)

        // 这些函数在 t=0 和 t=1 时通常做了边界保护，返回 0 或 1。
        // InExpo(0)   → 0f（做了特殊处理）
        // OutExpo(1)  → 1f（做了特殊处理）
        // InElastic(0) → 0f
        // OutElastic(1) → 1f
        /// <summary>
        /// InExpo 缓动。
        /// </summary>
        public static float InExpo(float t) => t == 0f ? 0f : Mathf.Pow(2f, 10f * t - 10f);

        /// <summary>
        /// OutExpo 缓动。
        /// </summary>
        public static float OutExpo(float t) => t == 1f ? 1f : 1f - Mathf.Pow(2f, -10f * t);

        /// <summary>
        /// InOutExpo 缓动。
        /// </summary>
        public static float InOutExpo(float t)
        {
            if (t == 0f) return 0f;
            if (t == 1f) return 1f;
            if (t < 0.5f) return Mathf.Pow(2f, 20f * t - 10f) / 2f;

            return (2f - Mathf.Pow(2f, -20f * t + 10f)) / 2f;
        }

#endregion

#region Circ (圆形)

        /// <summary>
        /// InCirc 缓动。
        /// </summary>
        public static float InCirc(float t) => 1f - Mathf.Sqrt(1f - t * t);

        /// <summary>
        /// OutCirc 缓动。
        /// </summary>
        public static float OutCirc(float t) => Mathf.Sqrt(1f - (t - 1f) * (t - 1f));

        /// <summary>
        /// InOutCirc 缓动。
        /// </summary>
        public static float InOutCirc(float t)
        {
            if (t < 0.5f) return (1f - Mathf.Sqrt(1f - 4f * t * t)) / 2f;

            return (Mathf.Sqrt(1f - (-2f * t + 2f) * (-2f * t + 2f)) + 1f) / 2f;
        }

#endregion

#region Back (回退)

        // Back 可能会返回负数：
        // 这是 Back 系列的设计目的——先往回退一点再出发，或者超过目标再弹回来。如果不超出 0~1，就不叫 Back 了。
        // InBack(0.5f)   → 负值（约 -0.1 到 -0.3）
        // OutBack(0.5f)  → 大于 1（约 1.1 到 1.3）
        // InOutBack(0.25f) → 负值
        // InOutBack(0.75f) → 大于 1
        /// <summary>
        /// InBack 缓动。
        /// </summary>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="overshoot">过冲量。默认 1.70158f。</param>
        public static float InBack(float t, float overshoot = 1.70158f)
        {
            var s = overshoot;
            return t * t * ((s + 1f) * t - s);
        }

        /// <summary>
        /// OutBack 缓动。
        /// </summary>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="overshoot">过冲量。默认 1.70158f。</param>
        public static float OutBack(float t, float overshoot = 1.70158f)
        {
            var s = overshoot;
            t -= 1f;
            return t * t * ((s + 1f) * t + s) + 1f;
        }

        /// <summary>
        /// InOutBack 缓动。
        /// </summary>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="overshoot">过冲量。默认 1.70158f。</param>
        public static float InOutBack(float t, float overshoot = 1.70158f)
        {
            var s = overshoot * 1.525f;

            if (t < 0.5f)
            {
                t *= 2f;
                return 0.5f * (t * t * ((s + 1f) * t - s));
            }

            t = t * 2f - 2f;
            return 0.5f * (t * t * ((s + 1f) * t + s) + 2f);
        }

#endregion

#region Elastic (弹性)

        // 振幅越大，超出范围越多。这是弹性效果的核心。
        // InElastic(0.3f)   → 负值（可能到 -0.1 甚至更低）
        // OutElastic(0.7f)  → 大于 1（可能到 1.1 甚至 1.3）
        /// <summary>
        /// InElastic 缓动。
        /// </summary>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="amplitude">振幅。默认 1f。</param>
        /// <param name="period">周期。默认 0.3f。</param>
        public static float InElastic(float t, float amplitude = 1f, float period = 0.3f)
        {
            if (t == 0f) return 0f;
            if (t == 1f) return 1f;

            var s = period / 4f;
            var a = amplitude;

            if (a < 1f)
            {
                a = 1f;
                s = period / 4f;
            }
            else
            {
                s = period / (2f * Mathf.PI) * Mathf.Asin(1f / a);
            }

            t -= 1f;
            return -(a * Mathf.Pow(2f, 10f * t) * Mathf.Sin((t - s) * (2f * Mathf.PI) / period));
        }

        /// <summary>
        /// OutElastic 缓动。
        /// </summary>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="amplitude">振幅。默认 1f。</param>
        /// <param name="period">周期。默认 0.3f。</param>
        public static float OutElastic(float t, float amplitude = 1f, float period = 0.3f)
        {
            if (t == 0f) return 0f;
            if (t == 1f) return 1f;

            var s = period / 4f;
            var a = amplitude;

            if (a < 1f)
            {
                a = 1f;
                s = period / 4f;
            }
            else
            {
                s = period / (2f * Mathf.PI) * Mathf.Asin(1f / a);
            }

            return a * Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - s) * (2f * Mathf.PI) / period) + 1f;
        }

        /// <summary>
        /// InOutElastic 缓动。
        /// </summary>
        /// <param name="t">进度 t（0-1）。</param>
        /// <param name="amplitude">振幅。默认 1f。</param>
        /// <param name="period">周期。默认 0.3f。</param>
        public static float InOutElastic(float t, float amplitude = 1f, float period = 0.3f)
        {
            if (t == 0f) return 0f;
            if (t == 1f) return 1f;

            var s = period / 4f;
            var a = amplitude;

            if (a < 1f)
            {
                a = 1f;
                s = period / 4f;
            }
            else
            {
                s = period / (2f * Mathf.PI) * Mathf.Asin(1f / a);
            }

            if (t < 0.5f)
            {
                t = t * 2f - 1f;
                return -0.5f * (a * Mathf.Pow(2f, 10f * t) * Mathf.Sin((t - s) * (2f * Mathf.PI) / period));
            }

            t = t * 2f - 1f;
            return a * Mathf.Pow(2f, -10f * t) * Mathf.Sin((t - s) * (2f * Mathf.PI) / period) * 0.5f + 1f;
        }

#endregion

#region Bounce (弹跳)

        // OutBounce 本身不超出 1，但 InBounce 在 t 很小时会掉到负值
        // InBounce(0.1f) → 负值
        // OutBounce 内部保持在 0~1，但 InBounce = 1 - OutBounce(1-t)，在 t 小时可能为负。
        /// <summary>
        /// InBounce 缓动。
        /// </summary>
        public static float InBounce(float t) => 1f - OutBounce(1f - t);

        /// <summary>
        /// OutBounce 缓动。
        /// </summary>
        public static float OutBounce(float t)
        {
            if (t < 1f / 2.75f)
                return 7.5625f * t * t;

            if (t < 2f / 2.75f)
            {
                t -= 1.5f / 2.75f;
                return 7.5625f * t * t + 0.75f;
            }

            if (t < 2.5f / 2.75f)
            {
                t -= 2.25f / 2.75f;
                return 7.5625f * t * t + 0.9375f;
            }

            t -= 2.625f / 2.75f;
            return 7.5625f * t * t + 0.984375f;
        }

        /// <summary>
        /// InOutBounce 缓动。
        /// </summary>
        public static float InOutBounce(float t)
        {
            if (t < 0.5f) return InBounce(t * 2f) * 0.5f;

            return OutBounce(t * 2f - 1f) * 0.5f + 0.5f;
        }

#endregion
    }
}