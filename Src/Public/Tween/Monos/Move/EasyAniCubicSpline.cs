using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 在 Inspector 中配置一组控制点，自动沿自然三次样条移动。
    /// Cubic Spline 穿过所有控制点，曲线贴合路径。至少需要 2 个控制点。
    /// 支持手动指定点集，或自动遍历某个父物体下的所有子物体作为点。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-CubicSpline")]
    public class EasyAniCubicSpline : MonoBehaviour
    {
        [Tooltip("是否根据父物体下的子物体自动查找点集？按子物体顺序依次作为点。")]
        public bool autoFind = true;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public Transform parent;

        [Tooltip("手动模式下的点集。至少 2 个点。")]
        public Transform[] points;

        [Tooltip("是否闭环。闭环时首尾相接。")]
        public bool closed;

        // ---------------- 移动目标 ----------------

        [Tooltip("移动目标类型。Transform：写 position；RectTransform：写 anchoredPosition；Rigidbody / Rigidbody2D：走 MovePosition。")]
        public MoveTarget target = MoveTarget.Transform;

        [Tooltip("target = Rigidbody 时使用。留空则自动从当前物体获取。")]
        public Rigidbody rb;

        [Tooltip("target = Rigidbody2D 时使用。留空则自动从当前物体获取。")]
        public Rigidbody2D rb2d;

        [Tooltip("target = RectTransform 时使用。留空则自动从当前物体获取。")]
        public RectTransform rts;

        // ---------------- 采样参数 ----------------

        [Tooltip("弧长表采样段数。用于匀速版。默认 200。")]
        public int arcSamples = Shape.ArcSamples;

        [Space(10)]
        [Tooltip("是否使用参数版（非匀速）。勾上则不走弧长表，按参数 t 走。")]
        public bool useArcTable;

        // ---------------- 运动参数 ----------------

        [Tooltip("每段移动的持续时间（秒）。")]
        public float time = 1f;

        [Tooltip("循环次数。-1 表示无限循环。")]
        public int rounds = -1;

        [Space(10)]
        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;

        [Tooltip("是否使用局部坐标（localPosition）。")]
        public bool local;

        [Tooltip("是否反向。")]
        public bool reverse;

        // ---------------- 其他 ----------------

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            if (autoFind) ResolveAutoPoints();
            else EnsureManualPoints();

            var moveTarget = MonoCommon.ResolveMoveTarget(this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniCubicSpline));

            ani = BuildAni(moveTarget).TweenSetRaw(false)
                .EaseMode(ease).Loop(rounds).Backwards(reverse)
                .MonoSettings(nameof(EasyAniCubicSpline), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        Ani BuildAni(object moveTarget)
        {
            if (points == null || points.Length < 2)
                throw Log.NewArgumentException($"{nameof(EasyAniCubicSpline)} 至少需要 2 个控制点，当前 {(points == null ? 0 : points.Length)} 个");

            return this.DOCubicSplineTs(points, closed, arcSamples, useArcTable, local, moveTarget, time);
        }

        void ResolveAutoPoints()
        {
            var ts = parent == null ? transform : parent;
            var count = ts.childCount;

            points = new Transform[count];

            for (var i = 0; i < count; i++)
                points[i] = ts.GetChild(i);
        }

        void EnsureManualPoints()
        {
            if (points == null)
                throw Log.NewMissingReferenceException($"{nameof(EasyAniCubicSpline)} ：未配置点集");
        }
    }
}