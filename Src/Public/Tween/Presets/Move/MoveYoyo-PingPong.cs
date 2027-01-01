#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
#region MoveYoyo

        /// <summary>
        /// 在当前 Ani 的最后一个阶段上设置：在 A、B 两点之间指定次数 Yoyo 往返。
        /// 等价于 MoveTo(b).From(a).CycleYoyo().LoopLast()。
        /// </summary>
        /// <param name="a">端点 A。</param>
        /// <param name="b">端点 B。</param>
        /// <param name="ease">缓动类型。</param>
        /// <param name="times">循环次数。</param>
        /// <param name="target"> 可传 null (走Transform) / Rigidbody / Rigidbody2D / RectTransform </param>
        /// <param name="local">如果 target 是 Transform 那么是否启用本地坐标？</param>
        public Ani MoveYoyo(Vector3 a, Vector3 b, Ease ease = Ease.Linear, int times = -1,
            object target = null, bool local = false) => MoveYoyoImpl(target, a, b, local, ease, times);

#endregion
    }

#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    // 预设命名空间Preset，下面都是多个tween混合而成预设好的Tween模块：
    public static partial class Preset
    {
#region MoveYoyo

        /// <summary>自动播放：在 A、B 两点之间做指定次数的 Yoyo 往复运动。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="a">端点 A。</param>
        /// <param name="b">端点 B。</param>
        /// <param name="ease">缓动类型。默认 Linear。</param>
        /// <param name="rounds">来回的次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从一端移动到另一端的时间（秒）。默认 1。</param>
        /// <param name="target">可传 null（走 Transform）/ Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <param name="local">如果 target 是 Transform，是否启用本地坐标。</param>
        public static Ani DOMoveYoyo(this GameObject go, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => Ani.TweenSet(time, go).MoveYoyo(a, b, ease, rounds, target, local).PlayTweenLike();

        /// <summary>自动播放：在 A、B 两点之间做指定次数的 Yoyo 往复运动。</summary>
        public static Ani DOMoveYoyo(this MonoBehaviour mb, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => mb.gameObject.DOMoveYoyo(a, b, ease, rounds, time, target, local);

        /// <summary>自动播放：在 A、B 两点之间做指定次数的 Yoyo 往复运动。</summary>
        public static Ani DOMoveYoyo(this Transform ts, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => ts.gameObject.DOMoveYoyo(a, b, ease, rounds, time, target, local);

#endregion

#region PingPong

        /// <summary>
        /// 在 A、B 两点之间做往返运动。
        /// 若当前物体不在 A 点，会先以匀速移动到 A 点，再开始 A ↔ B 往返。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="a">端点 A。</param>
        /// <param name="b">端点 B。</param>
        /// <param name="ease">缓动类型。默认 Linear。</param>
        /// <param name="times">循环次数。-1 表示无限循环。默认 -1。</param>
        /// <param name="time">从 A 到 B 的持续时间（秒）。默认 1。</param>
        /// <param name="target"> 可传 null (走Transform) / Rigidbody / Rigidbody2D / RectTransform </param>
        /// <param name="local">如果 target 是 Transform 那么是否启用本地坐标？</param>
        public static Ani PingPong(this GameObject go, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int times = -1, float time = 1,
            object target = null, bool local = false)
            => PingPongImpl(go, a, b, ease, times, time, target, local);

        /// <summary>在 A、B 两点之间做往返运动。</summary>
        public static Ani PingPong(this MonoBehaviour mb, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int times = -1, float time = 1,
            object target = null, bool local = false)
            => mb.gameObject.PingPong(a, b, ease, times, time, target, local);

        /// <summary>在 A、B 两点之间做往返运动。</summary>
        public static Ani PingPong(this Transform ts, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int times = -1, float time = 1, object target = null, bool local = false)
            => ts.gameObject.PingPong(a, b, ease, times, time, target, local);

        /// <summary>根据 SpriteRenderer 的边界，在指定轴的两端之间做往返运动。</summary>
        public static Ani PingPong(this GameObject go, SpriteRenderer sr, bool xAxis,
            Ease ease = Ease.Linear, int times = -1, float time = 1, object target = null, bool local = false)
        {
            sr.GetBoundsEnds(xAxis, out var a, out var b);
            return go.PingPong(a, b, ease, times, time, target, local);
        }

        /// <summary>根据 SpriteRenderer 的边界，在指定轴的两端之间做往返运动。</summary>
        public static Ani PingPong(this MonoBehaviour mb, SpriteRenderer sr, bool xAxis,
            Ease ease = Ease.Linear, int times = -1, float time = 1, object target = null, bool local = false)
            => mb.gameObject.PingPong(sr, xAxis, ease, times, time, target, local);

        /// <summary>根据 SpriteRenderer 的边界，在指定轴的两端之间做往返运动。</summary>
        public static Ani PingPong(this Transform ts, SpriteRenderer sr, bool xAxis,
            Ease ease = Ease.Linear, int times = -1, float time = 1, object target = null, bool local = false)
            => ts.gameObject.PingPong(sr, xAxis, ease, times, time, target, local);

        /// <summary>自动播放：在 A、B 两点之间做往返运动。</summary>
        public static Ani DoPingPong(this GameObject go, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => go.PingPong(a, b, ease, rounds, time, target,local).PlayTweenLike();

        /// <summary>自动播放：在 A、B 两点之间做往返运动。</summary>
        public static Ani DoPingPong(this MonoBehaviour mb, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => mb.gameObject.DoPingPong(a, b, ease, rounds, time, target, local);

        /// <summary>自动播放：在 A、B 两点之间做往返运动。</summary>
        public static Ani DoPingPong(this Transform ts, Vector3 a, Vector3 b,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => ts.gameObject.DoPingPong(a, b, ease, rounds, time, target, local);

        /// <summary>自动播放：根据 SpriteRenderer 的边界，在指定轴的两端之间做往返运动。</summary>
        public static Ani DoPingPong(this GameObject go, SpriteRenderer sr, bool xAxis,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => go.PingPong(sr, xAxis, ease, rounds, time, target, local).PlayTweenLike();

        /// <summary>自动播放：根据 SpriteRenderer 的边界，在指定轴的两端之间做往返运动。</summary>
        public static Ani DoPingPong(this MonoBehaviour mb, SpriteRenderer sr, bool xAxis,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => mb.gameObject.DoPingPong(sr, xAxis, ease, rounds, time, target, local);

        /// <summary>自动播放：根据 SpriteRenderer 的边界，在指定轴的两端之间做往返运动。</summary>
        public static Ani DoPingPong(this Transform ts, SpriteRenderer sr, bool xAxis,
            Ease ease = Ease.Linear, int rounds = -1, float time = 1, object target = null, bool local = false)
            => ts.gameObject.DoPingPong(sr, xAxis, ease, rounds, time, target, local);

        /// <summary>
        /// 根据 SpriteRenderer 的世界空间边界，计算指定轴上的两个端点。
        /// 当 xAxis 为 true 时，沿 X 轴计算左右两端；
        /// 当 xAxis 为 false 时，沿 Y 轴计算上下两端。
        /// </summary>
        /// <param name="sr">目标 SpriteRenderer。</param>
        /// <param name="xAxis">true 表示沿 X 轴计算，false 表示沿 Y 轴计算。</param>
        /// <param name="a">输出：轴负方向端点。</param>
        /// <param name="b">输出：轴正方向端点。</param>
        public static void GetBoundsEnds(this SpriteRenderer sr, bool xAxis, out Vector3 a, out Vector3 b)
        {
            var bounds = sr.bounds;

            if (xAxis)
            {
                var halfX = bounds.size.x * 0.5f;
                a = new Vector3(bounds.center.x - halfX, bounds.center.y, 0);
                b = new Vector3(bounds.center.x + halfX, bounds.center.y, 0);
            }
            else
            {
                var halfY = bounds.size.y * 0.5f;
                a = new Vector3(bounds.center.x, bounds.center.y - halfY, 0);
                b = new Vector3(bounds.center.x, bounds.center.y + halfY, 0);
            }
        }

#endregion
    }
}