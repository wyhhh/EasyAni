using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Knockback

        /// <summary>
        /// 击退：让目标从当前位置沿 <paramref name="power"/> 方向移动一段距离。
        /// <para/>
        /// 等价于 <c>MoveBy(target, power, local).EaseMode(ease)</c>。
        /// 默认 <see cref="Ease.OutCubic"/>，即“先快后慢”的击退手感：一开始冲得远，逐渐减速停下。
        /// <para/>
        /// <paramref name="target"/> 支持 <see cref="Rigidbody"/>、<see cref="Rigidbody2D"/>、
        /// <see cref="RectTransform"/>、<see cref="Transform"/>（传 null 时用 Ani 绑定的 Transform）：
        /// <list type="bullet">
        /// <item><see cref="Rigidbody"/> / <see cref="Rigidbody2D"/>：读 <c>position</c>，走 <c>MovePosition</c>。</item>
        /// <item><see cref="RectTransform"/>：读 <c>anchoredPosition</c>，写 <c>anchoredPosition</c>。</item>
        /// <item><see cref="Transform"/>：<paramref name="local"/> 为 true 读写 <c>localPosition</c>，否则读写 <c>position</c>。</item>
        /// </list>
        /// <para/>
        /// 注意：<paramref name="power"/> 是“位移量”，不是“目标位置”。击退终点 = 起点 + power。
        /// </summary>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="power">击退位移量（方向 + 距离）。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>（先快后慢）。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 <c>false</c>。</param>
        public Ani Knockback(object target, Vector3 power, Ease ease = Ease.OutCubic, bool local = false)
            => cantCompile ? LogCantCompile(nameof(Knockback)) : MoveBy(target, power, local, nameof(Knockback)).EaseMode(ease);

#endregion
    }

    partial class Preset
    {
#region Knockback

        /// <summary>自动播放：击退。参数语义同 <see cref="Knockback"/>，额外暴露 <paramref name="time"/> 作为 TweenSet 时长。</summary>
        /// <param name="go">绑定的 GameObject。</param>
        /// <param name="target">移动目标：Rigidbody / Rigidbody2D / RectTransform / Transform，传 null 时用 go 的 Transform。</param>
        /// <param name="power">击退位移量（方向 + 距离）。</param>
        /// <param name="time">持续时间（秒）。默认 0.3。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 <c>false</c>。</param>
        public static Ani DOKnockback(this GameObject go, object target, Vector3 power,
            float time = 0.3f, Ease ease = Ease.OutCubic, bool local = false)
            => Ani.TweenSet(time, go).Knockback(target, power, ease, local).PlayTweenLike();

        /// <summary>自动播放：击退。参数语义同 <see cref="Knockback"/>。</summary>
        public static Ani DOKnockback(this MonoBehaviour mb, object target, Vector3 power,
            float time = 0.3f, Ease ease = Ease.OutCubic, bool local = false)
            => mb.gameObject.DOKnockback(target, power, time, ease, local);

        /// <summary>自动播放：击退。参数语义同 <see cref="Knockback"/>。</summary>
        public static Ani DOKnockback(this Rigidbody rb, Vector3 power,
            float time = 0.3f, Ease ease = Ease.OutCubic)
            => Ani.TweenSet(time, rb.gameObject).Knockback(rb, power, ease).PlayTweenLike();

        /// <summary>自动播放：击退。参数语义同 <see cref="Knockback"/>。</summary>
        public static Ani DOKnockback(this Rigidbody2D rb, Vector3 power,
            float time = 0.3f, Ease ease = Ease.OutCubic)
            => Ani.TweenSet(time, rb.gameObject).Knockback(rb, power, ease).PlayTweenLike();

        /// <summary>自动播放：击退。参数语义同 <see cref="Knockback"/>。</summary>
        public static Ani DOKnockback(this RectTransform rts, Vector3 power,
            float time = 0.3f, Ease ease = Ease.OutCubic)
            => Ani.TweenSet(time, rts.gameObject).Knockback(rts, power, ease).PlayTweenLike();

        /// <summary>自动播放：击退。参数语义同 <see cref="Knockback"/>。</summary>
        public static Ani DOKnockback(this Transform ts, Vector3 power,
            float time = 0.3f, Ease ease = Ease.OutCubic, bool local = false)
            => Ani.TweenSet(time, ts.gameObject).Knockback(ts, power, ease, local).PlayTweenLike();

#endregion
    }
}