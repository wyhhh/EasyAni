using System;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 曲线种类。
    /// </summary>
    public enum CurveKind
    {
        // ---------------- 圆 ----------------

        /// <summary>圆（圆心 + 半径）。</summary>
        Circle,

        /// <summary>圆（圆心 + 直径）。</summary>
        CircleByDiameter,

        /// <summary>圆（直径两端点）。</summary>
        CircleByTwoPoints,

        /// <summary>圆（三点外接圆）。</summary>
        CircleByThreePoints,

        /// <summary>圆（圆心 + 经过一点）。</summary>
        CircleThroughPoint,

        // ---------------- 弧 ----------------

        /// <summary>圆弧。</summary>
        Arc,

        // ---------------- 扇形 / 弓形 ----------------

        /// <summary>扇形。</summary>
        Sector,

        /// <summary>弓形。</summary>
        CircleSegment,

        // ---------------- 椭圆 ----------------

        /// <summary>椭圆。</summary>
        Ellipse,

        // ---------------- 螺旋 ----------------

        /// <summary>螺旋线（2D）。</summary>
        Spiral,

        // ---------------- 柱面螺旋 ----------------

        /// <summary>柱面螺旋（3D）。</summary>
        CylindricalSpiral,

        // ---------------- 波浪 ----------------

        /// <summary>正弦波。</summary>
        Wave,

        // ---------------- 锯齿 ----------------

        /// <summary>锯齿折线。</summary>
        Zigzag,

        // ---------------- 圆角矩形 ----------------

        /// <summary>圆角矩形。</summary>
        RoundedRectangle,
    }

    /// <summary>
    /// 在 Inspector 中配置一条曲线，自动开始沿其移动。
    /// 支持多种确定方式，按 kind 显示必要参数。
    /// 不含样条（CatmullRom）。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-Curves")]
    public class EasyAniCurves : MonoBehaviour
    {
        [Tooltip("曲线种类，决定下面显示哪些参数。")]
        public CurveKind kind = CurveKind.Circle;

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

        [Tooltip("中心点 / 起点。外心 / 中心，视 kind 而定。")]
        public Vector3 center;

        [Tooltip("半径。用于 Circle / Arc / Sector / CircleSegment / CylindricalSpiral。")]
        public float radius = 1f;

        [Tooltip("直径。用于 CircleByDiameter。")]
        public float diameter = 2f;

        [Tooltip("直径端点 A。用于 CircleByTwoPoints。")]
        public Vector3 pointA;

        [Tooltip("直径端点 B。用于 CircleByTwoPoints。")]
        public Vector3 pointB;

        [Tooltip("三点 A。用于 CircleByThreePoints。")]
        public Vector3 p0;

        [Tooltip("三点 B。用于 CircleByThreePoints。")]
        public Vector3 p1;

        [Tooltip("三点 C。用于 CircleByThreePoints。")]
        public Vector3 p2;

        [Tooltip("经过的点。用于 CircleThroughPoint。")]
        public Vector3 through;

        [Tooltip("起始角度（度）。用于 Arc / Sector / CircleSegment。")]
        public float startAngleDeg;

        [Tooltip("结束角度（度）。用于 Arc / Sector / CircleSegment。")]
        public float endAngleDeg = 180f;

        [Tooltip("水平半径。用于 Ellipse。")]
        public float radiusX = 2f;

        [Tooltip("垂直半径。用于 Ellipse。")]
        public float radiusY = 1f;

        [Tooltip("起始半径。用于 Spiral。")]
        public float startRadius = 0.5f;

        [Tooltip("结束半径。用于 Spiral。")]
        public float endRadius = 2f;

        [Tooltip("圈数。用于 Spiral / CylindricalSpiral。")]
        public float turns = 2f;

        [Tooltip("轴向。用于 CylindricalSpiral。")]
        public Vector3 axis = Vector3.up;

        [Tooltip("沿轴总高度。用于 CylindricalSpiral。")]
        public float height = 5f;

        [Tooltip("水平总宽度。用于 Wave / Zigzag。")]
        public float width = 4f;

        [Tooltip("振幅。用于 Wave / Zigzag。")]
        public float amplitude = 1f;

        [Tooltip("波数（完整周期数）。用于 Wave。")]
        public float waves = 2f;

        [Tooltip("齿数。用于 Zigzag。")]
        public int teeth = 4;

        [Tooltip("宽。用于 RoundedRectangle。")]
        public float rectWidth = 3f;

        [Tooltip("高。用于 RoundedRectangle。")]
        public float rectHeight = 2f;

        [Tooltip("圆角半径。用于 RoundedRectangle。")]
        public float cornerRadius = 0.5f;

        // ---------------- 采样参数 ----------------

        [Tooltip("弧长表采样段数。用于匀速版。默认 200。")]
        public int arcSamples = Shape.ArcSamples;

        [Space(10)]
        [Tooltip("是否使用参数版（非匀速）。勾上则不走弧长表，按参数 t 走。")]
        public bool useArcTable;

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
        [Tooltip("是否顺时针。")]
        public bool clockwise;

        [Tooltip("所在平面。")]
        public Quaternion plane = Plane.XY;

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
            var moveTarget = MonoCommon.ResolveMoveTarget(this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniCurves));

            ani = BuildAni(moveTarget).TweenSetRaw(false)
                .EaseMode(ease).Loop(rounds).Reverse(reverse)
                .MonoSettings(nameof(EasyAniCurves), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        Ani BuildAni(object moveTarget)
        {
            return kind switch
            {
                // ---------------- 圆（参数 = 弧长，不分 useArcTable） ----------------

                CurveKind.Circle =>
                    this.DOCircle(center, radius, rotationDeg, clockwise, plane, local, moveTarget, time),

                CurveKind.CircleByDiameter =>
                    this.DOCircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, moveTarget, time),

                CurveKind.CircleByTwoPoints =>
                    this.DOCircleByTwoPoints(pointA, pointB, clockwise, plane, local, moveTarget, time),

                CurveKind.CircleByThreePoints =>
                    this.DOCircleByThreePoints(p0, p1, p2, rotationDeg, clockwise, plane, local, moveTarget, time),

                CurveKind.CircleThroughPoint =>
                    this.DOCircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, moveTarget, time),

                // ---------------- 弧（参数 = 弧长，不分 useArcTable） ----------------

                CurveKind.Arc =>
                    this.DOArc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, moveTarget, time),

                // ---------------- 扇形 / 弓形 ----------------

                CurveKind.Sector => this.DOSector(center, radius, startAngleDeg, endAngleDeg,
                    rotationDeg, clockwise, plane, arcSamples, useArcTable, local, moveTarget, time),

                CurveKind.CircleSegment => this.DOCircleSegment(center, radius, startAngleDeg, endAngleDeg,
                    rotationDeg, clockwise, plane, arcSamples, useArcTable, local, moveTarget, time),

// ---------------- 椭圆 ----------------

                CurveKind.Ellipse => this.DOEllipse(center, radiusX, radiusY,
                    rotationDeg, clockwise, plane, arcSamples, useArcTable, local, moveTarget, time),

// ---------------- 螺旋 ----------------

                CurveKind.Spiral => this.DOSpiral(center, startRadius, endRadius, turns,
                    rotationDeg, clockwise, plane, arcSamples, useArcTable, local, moveTarget, time),

// ---------------- 柱面螺旋 ----------------

                CurveKind.CylindricalSpiral => this.DOCylindricalSpiral(center, axis, radius, turns, height,
                    rotationDeg, clockwise, arcSamples, useArcTable, local, moveTarget, time),

// ---------------- 波浪 ----------------

                CurveKind.Wave => this.DOWave(center, width, amplitude, waves,
                    rotationDeg, plane, arcSamples, useArcTable, local, moveTarget, time),

// ---------------- 锯齿 ----------------

                CurveKind.Zigzag => this.DOZigzag(center, width, amplitude, teeth,
                    rotationDeg, plane, arcSamples, useArcTable, local, moveTarget, time),

// ---------------- 圆角矩形 ----------------

                CurveKind.RoundedRectangle => this.DORoundedRectangle(center, rectWidth, rectHeight, cornerRadius,
                    rotationDeg, plane, arcSamples, useArcTable, local, moveTarget, time),
                _ => throw new ArgumentOutOfRangeException(),
            };
        }
    }
}