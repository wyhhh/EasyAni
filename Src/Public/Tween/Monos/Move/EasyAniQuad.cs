using System;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 四边形种类。
    /// </summary>
    public enum QuadKind
    {
        /// <summary>正方形。</summary>
        Square,

        /// <summary>矩形。</summary>
        Rectangle,

        /// <summary>平行四边形（按 shear：底边水平偏移量）。</summary>
        Parallelogram,

        /// <summary>平行四边形（按倾斜角）。</summary>
        ParallelogramByAngle,

        /// <summary>菱形。</summary>
        Rhombus,

        /// <summary>等腰梯形。</summary>
        Trapezoid,

        /// <summary>直角梯形。</summary>
        RightTrapezoid,

        /// <summary>风筝形。</summary>
        Kite,
    }

    /// <summary>
    /// 在 Inspector 中配置一个四边形，自动开始沿四边形移动。
    /// 支持 8 种确定四边形的方式，按 kind 显示必要参数。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-Quad")]
    public class EasyAniQuad : MonoBehaviour
    {
        [Tooltip("四边形种类，决定下面显示哪些参数。")]
        public QuadKind kind;

        // ---------------- 移动目标 ----------------

        [Tooltip("移动目标类型。Transform：写 position；RectTransform：写 anchoredPosition；Rigidbody / Rigidbody2D：走 MovePosition。")]
        public MoveTarget target = MoveTarget.Transform;

        [Tooltip("target = Rigidbody 时使用。留空则自动从当前物体获取。")]
        public Rigidbody rb;

        [Tooltip("target = Rigidbody2D 时使用。留空则自动从当前物体获取。")]
        public Rigidbody2D rb2d;

        [Tooltip("target = RectTransform 时使用。留空则自动从当前物体获取。")]
        public RectTransform rts;

        // ---------------- 公共几何参数 ----------------

        [Tooltip("中心点（几何中心）。")]
        public Vector3 center;

        [Tooltip("边长。用于 Square。")]
        public float side = 1f;

        [Tooltip("宽。用于 Rectangle / Parallelogram。")]
        public float width = 2f;

        [Tooltip("高。用于 Rectangle / Parallelogram / Trapezoid。")]
        public float height = 1f;

        [Tooltip("底边水平偏移量（shear）。用于 Parallelogram。")]
        public float shear;

        [Tooltip("倾斜角（度），侧边与底边的夹角。用于 ParallelogramByAngle。")]
        public float angleDeg = 60f;

        [Tooltip("水平对角线长度。用于 Rhombus / Kite。")]
        public float diagA = 2f;

        [Tooltip("垂直对角线长度。用于 Rhombus / Kite。")]
        public float diagB = 1f;

        [Tooltip("下底宽。用于 Trapezoid / RightTrapezoid。")]
        public float bottomWidth = 2f;

        [Tooltip("上底宽。用于 Trapezoid / RightTrapezoid。")]
        public float topWidth = 1f;

        [Tooltip("垂直对角线被水平对角线分成的下段比例（0-1）。用于 Kite。")]
        public float split = 0.5f;

        // ---------------- 运动参数 ----------------
        [Space(10)]

        [Tooltip("每段移动的持续时间（秒）。")]
        public float time = 1f;

        [Tooltip("循环次数。-1 表示无限循环。")]
        public int rounds = -1;

        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;

        [Tooltip("旋转角度。")]
        public float rotationDeg;

        [Space(10)]
        [Tooltip("所在平面。")]
        public Quaternion plane = default;

        [Tooltip("是否整体反向（阶段顺序 + 循环方向都反向）。")]
        public bool reverse;

        // ---------------- 其他 ----------------

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            var moveTarget = MonoCommon.ResolveMoveTarget(
                this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniQuad));

            ani = BuildAni(moveTarget)
                .Reverse(reverse)
                .MonoSettings(nameof(EasyAniQuad), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        // 使用 Do 版 API，自动播放：
        Ani BuildAni(object moveTarget)
        {
            return kind switch
            {
                QuadKind.Square =>
                    this.DoSquare(center, side, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.Rectangle =>
                    this.DoRectangle(center, width, height, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.Parallelogram =>
                    this.DoParallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.ParallelogramByAngle =>
                    this.DoParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.Rhombus =>
                    this.DoRhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.Trapezoid =>
                    this.DoTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.RightTrapezoid =>
                    this.DoRightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, moveTarget),

                QuadKind.Kite =>
                    this.DoKite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, moveTarget),

                _ => throw new ArgumentOutOfRangeException(),
            };
        }
    }
}