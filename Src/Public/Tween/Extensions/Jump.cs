using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
        /// <summary>
        /// 通用 Jump：在 <paramref name="start"/> 与 <paramref name="target"/> 之间做
        /// "水平线性移动 + 竖直分段跳跃"，每帧通过 <paramref name="setter"/> 写回目标。
        /// <para/>
        /// 这是 Jump 族的公开基础实现，不绑定任何具体组件；
        /// Rigidbody / Rigidbody2D / RectTransform 的重载都转调本方法。
        /// </summary>
        /// <param name="start">起点位置。通常为目标的当前位置。</param>
        /// <param name="target">终点位置。</param>
        /// <param name="setter">每帧写位置的回调。为 null 时抛出。</param>
        /// <param name="arg">Setter的参数是？如果没有可以用 <see cref="Unit"/> 替代。</param>
        /// <param name="jumpPower">单跳最大高度。默认 2。</param>
        /// <param name="jumpTimes">跳跃次数。默认 1。</param>
        /// <param name="upEase">上升缓动。默认 <see cref="Ease.OutQuad"/>。</param>
        /// <param name="downEase">下降缓动。默认 <see cref="Ease.InQuad"/>。</param>
        /// <param name="decay">
        /// 每跳高度衰减倍率。有效范围 [0,1]，超出范围归一（&lt;=0 → 0，&gt;1 → 1）。
        /// 例如 0.7 表示每跳高度乘 0.7：2.0 → 1.4 → 0.98 ... 1 表示不衰减。
        /// </param>
        /// <param name="hasZ">
        /// 是否处理 Z 轴。true 时 X、Z 均线性（3D）；false 时只动 X、Y，Z 保持 <paramref name="start"/>.z（2D / UI）。
        /// 默认 true。
        /// </param>
        /// <returns>当前 Ani 句柄，可继续编排（Stage / Chain / Loop 等）。</returns>
        public Ani Jump<T>(Vector3 start, Vector3 target, Setter<Vector3, T> setter, T arg,
            float jumpPower = 2, int jumpTimes = 1, Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad,
            float decay = 1f, bool hasZ = true)
        {
            if (cantCompile) return LogCantCompile(nameof(Jump));

            return setter == null ? throw Log.NewArgumentNullException(nameof(setter), $"Ani \"{name}\" 在调用 {nameof(Jump)} 时 {nameof(setter)} 不能为 null") :
                JumpCore(start, target, setter, arg, jumpPower, jumpTimes, upEase, downEase, decay, hasZ);
        }

        /// <summary>
        /// 支持 Rigidbody 的 Jump 插值：水平线性移动，竖直做跳跃。
        /// </summary>
        /// <param name="rb">目标 Rigidbody。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="jumpPower">跳跃高度。默认 2。</param>
        /// <param name="jumpTimes">跳跃次数。默认 1。</param>
        /// <param name="upEase">上升缓动。默认 OutQuad。</param>
        /// <param name="downEase">下降缓动。默认 InQuad。</param>
        /// <param name="decay">
        /// 每跳高度的衰减倍率。有效范围 [0, 1]，超出范围视为不衰减。
        /// 例如 0.7 表示每跳高度乘 0.7： 2.0 → 1.4 → 0.98 ... 1 表示不衰减。
        /// </param>
        public Ani Jump(Rigidbody rb, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1) => 
            cantCompile ? LogCantCompile(nameof(Jump)) : JumpAndSet(rb, target, jumpPower, jumpTimes, upEase, downEase, decay);

        /// <summary>
        /// 支持 Rigidbody2D 的 Jump 插值：水平线性移动，竖直做跳跃。
        /// 2D 跳跃不能使用 MovePosition，会直接设置 position。
        /// </summary>
        /// <param name="rb">目标 Rigidbody2D。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="jumpPower">跳跃高度。默认 2。</param>
        /// <param name="jumpTimes">跳跃次数。默认 1。</param>
        /// <param name="upEase">上升缓动。默认 OutQuad。</param>
        /// <param name="downEase">下降缓动。默认 InQuad。</param>
        /// <param name="decay">
        /// 每跳高度的衰减倍率。有效范围 [0, 1]，超出范围视为不衰减。
        /// 例如 0.7 表示每跳高度乘 0.7： 2.0 → 1.4 → 0.98 ... 1 表示不衰减。
        /// </param>
        public Ani Jump(Rigidbody2D rb, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f) => 
            cantCompile ? LogCantCompile(nameof(Jump)) : JumpAndSet(rb, target, jumpPower, jumpTimes, upEase, downEase, decay);

        /// <summary>
        /// RectTransform 的 anchoredPosition 跳跃：水平线性移动，竖直做跳跃。
        /// </summary>
        /// <param name="rt">目标 RectTransform。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="jumpPower">跳跃高度。默认 2。</param>
        /// <param name="jumpTimes">跳跃次数。默认 1。</param>
        /// <param name="upEase">上升缓动。默认 OutQuad。</param>
        /// <param name="downEase">下降缓动。默认 InQuad。</param>
        /// <param name="decay">
        /// 每跳高度的衰减倍率。有效范围 [0, 1]，超出范围视为不衰减。
        /// 例如 0.7 表示每跳高度乘 0.7： 2.0 → 1.4 → 0.98 ... 1 表示不衰减。
        /// </param>
        public Ani Jump(RectTransform rt, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f)
            => cantCompile ? LogCantCompile(nameof(Jump)) : JumpAndSet(rt, target, jumpPower, jumpTimes, upEase, downEase, decay);

        /// <summary>
        /// 底层实现：<see cref="JumpCore"/>
        /// Transform 的 position 跳跃：水平线性移动，竖直做跳跃。
        /// 直接设置 <c>transform.position</c>，不经过物理系统。
        /// </summary>
        /// <param name="target">目标位置。</param>
        /// <param name="jumpPower">跳跃高度。默认 2。</param>
        /// <param name="jumpTimes">跳跃次数。默认 1。</param>
        /// <param name="upEase">上升缓动。默认 OutQuad。</param>
        /// <param name="downEase">下降缓动。默认 InQuad。</param>
        /// <param name="decay">
        ///     每跳高度的衰减倍率。有效范围 [0, 1]，超出范围视为不衰减。
        ///     例如 0.7 表示每跳高度乘 0.7： 2.0 → 1.4 → 0.98 ... 1 表示不衰减。
        /// </param>
        /// <param name="local">是否启用本地坐标？</param>
        public Ani Jump(Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, bool local = false)
            => cantCompile ? LogCantCompile(nameof(Jump)) : JumpAndSet(target, jumpPower, jumpTimes, upEase, downEase, decay, local);
    }

    partial class Tween
    {
        // ============================================================
        // Rigidbody
        // ============================================================

        /// <summary>自动播放的 Rigidbody Jump 插值。</summary>
        /// <param name="rb">目标 Rigidbody。</param>
        /// <param name="target">目标位置。</param>
        /// <param name="jumpPower">跳跃力度。</param>
        /// <param name="jumpTimes">跳跃次数。</param>
        /// <param name="upEase">上升缓动。</param>
        /// <param name="downEase">下落缓动。</param>
        /// <param name="decay">衰减。</param>
        /// <param name="time">持续时间（秒）。</param>
        public static Ani DOJump(this Rigidbody rb, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => Ani.TweenSet(time, rb.gameObject).Jump(rb, target, jumpPower, jumpTimes, upEase, downEase, decay).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody Jump 插值。</summary>
        public static Ani DOJump(this GameObject go, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOJump)).DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody Jump 插值。</summary>
        public static Ani DOJump(this MonoBehaviour mb, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => mb.gameObject.DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, time);

        // ============================================================
        // Rigidbody2D
        // ============================================================

        /// <summary>自动播放的 Rigidbody2D Jump 插值。</summary>
        public static Ani DOJump(this Rigidbody2D rb, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => Ani.TweenSet(time, rb.gameObject).Jump(rb, target, jumpPower, jumpTimes, upEase, downEase, decay).PlayTweenLike();

        /// <summary>自动播放的 GameObject Rigidbody2D Jump 插值。</summary>
        public static Ani DOJump(this GameObject go, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOJump)).DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, time);

        /// <summary>自动播放的 MonoBehaviour Rigidbody2D Jump 插值。</summary>
        public static Ani DOJump(this MonoBehaviour mb, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => mb.gameObject.DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, time);

        // ============================================================
        // RectTransform
        // ============================================================

        /// <summary>自动播放的 RectTransform Jump 插值。</summary>
        public static Ani DOJump(this RectTransform rt, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => Ani.TweenSet(time, rt.gameObject).Jump(rt, target, jumpPower, jumpTimes, upEase, downEase, decay).PlayTweenLike();

        /// <summary>
        /// 自动播放的 GameObject RectTransform Jump 插值。
        /// 由于 GameObject 上已有 Rigidbody2D 版 <c>DOJump(Vector2, ...)</c>，此重载使用 <c>DOJumpRts</c> 后缀区分。
        /// </summary>
        public static Ani DOJumpRts(this GameObject go, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOJumpRts)).DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, time);

        /// <summary>
        /// 自动播放的 MonoBehaviour RectTransform Jump 插值。
        /// 由于 MonoBehaviour 上已有 Rigidbody2D 版 <c>DOJump(Vector2, ...)</c>，此重载使用 <c>DOJumpRts</c> 后缀区分。
        /// </summary>
        public static Ani DOJumpRts(this MonoBehaviour mb, Vector2 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, float time = 1)
            => mb.gameObject.DOJumpRts(target, jumpPower, jumpTimes, upEase, downEase, decay, time);

        // ============================================================
        // Transform
        // ============================================================

        /// <summary>自动播放的 Transform Jump 插值。</summary>
        public static Ani DOJump(this Transform ts, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, bool local = false, float time = 1)
            => Ani.TweenSet(time, ts.gameObject).Jump(target, jumpPower, jumpTimes, upEase, downEase, decay, local).PlayTweenLike();

        /// <summary>
        /// 自动播放的 GameObject Transform Jump 插值。
        /// 由于 GameObject 上已有 Rigidbody 版 <c>DOJump(Vector3, ...)</c>，此重载使用 <c>DOJumpTs</c> 后缀区分。
        /// </summary>
        public static Ani DOJumpTs(this GameObject go, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, bool local = false, float time = 1)
            => go.transform.DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, local, time);

        /// <summary>
        /// 自动播放的 MonoBehaviour Transform Jump 插值。
        /// 由于 MonoBehaviour 上已有 Rigidbody 版 <c>DOJump(Vector3, ...)</c>，此重载使用 <c>DOJumpTs</c> 后缀区分。
        /// </summary>
        public static Ani DOJumpTs(this MonoBehaviour mb, Vector3 target, float jumpPower = 2, int jumpTimes = 1,
            Ease upEase = Ease.OutQuad, Ease downEase = Ease.OutQuad, float decay = 1f, bool local = false, float time = 1)
            => mb.transform.DOJump(target, jumpPower, jumpTimes, upEase, downEase, decay, local, time);
    }
    
}