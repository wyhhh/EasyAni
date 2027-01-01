using System;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 三角形种类。
    /// </summary>
    public enum TriangleKind
    {
        /// <summary>等边三角形（按外接圆半径）。</summary>
        EquilateralByRadius,

        /// <summary>等边三角形（按边长）。</summary>
        EquilateralBySide,

        /// <summary>等腰三角形（底 + 高）。</summary>
        Isosceles,

        /// <summary>任意三角形（外心 + 三角度 + 半径）。</summary>
        ByAngles,

        /// <summary>任意三角形（三边）。</summary>
        BySides,

        /// <summary>任意三角形（SAS：两边 + 夹角）。</summary>
        SAS,

        /// <summary>任意三角形（ASA：两角 + 一边）。</summary>
        ASA,

        /// <summary>直角三角形（两直角边）。</summary>
        Right,
    }

    /// <summary>
    /// 在 Inspector 中配置一个三角形，自动开始沿三角形移动。
    /// 支持 8 种确定三角形的方式，按 kind 显示必要参数。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-Triangle")]
    public class EasyAniTriangle : MonoBehaviour
    {
        [Tooltip("三角形种类，决定下面显示哪些参数。")]
        public TriangleKind kind;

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

        [Tooltip("中心点。外心 / 底边中点 / 重心，视 kind 而定。")]
        public Vector3 center;

        [Tooltip("外接圆半径。用于 EquilateralByRadius / ByAngles。")]
        public float radius = 1f;

        [Tooltip("边长。用于 EquilateralBySide。")]
        public float side = 1f;

        [Tooltip("底边宽度。用于 Isosceles。")]
        public float baseWidth = 2f;

        [Tooltip("高。用于 Isosceles。")]
        public float height = 1f;

        [Tooltip("顶点 a 在圆上的角度（度）。用于 ByAngles。")]
        public float angleA = 30f;

        [Tooltip("顶点 b 在圆上的角度（度）。用于 ByAngles。")]
        public float angleB = 120f;

        [Tooltip("顶点 c 在圆上的角度（度）。用于 ByAngles。")]
        public float angleC = 240f;

        [Tooltip("对着顶点 a 的边。用于 BySides。")]
        public float sideA = 1f;

        [Tooltip("对着顶点 b 的边。用于 BySides / SAS。")]
        public float sideB = 1f;

        [Tooltip("对着顶点 c 的边。用于 BySides / SAS。")]
        public float sideC = 1f;

        [Tooltip("直角边 A（沿平面水平方向）。用于 Right。")]
        public float legA = 1f;

        [Tooltip("直角边 B（沿平面垂直方向）。用于 Right。")]
        public float legB = 1f;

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
            var moveTarget = MonoCommon.ResolveMoveTarget(this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniTriangle));

            ani = BuildAni(moveTarget)
                .Reverse(reverse)
                .MonoSettings(nameof(EasyAniTriangle), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        // 使用 Do 版 API，自动播放：
        Ani BuildAni(object moveTarget)
        {
            return kind switch
            {
                TriangleKind.EquilateralByRadius =>
                    this.DoTriangle(center, radius, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.EquilateralBySide =>
                    this.DoTriangleBySide(center, side, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.Isosceles =>
                    this.DoIsoTriangle(center, baseWidth, height, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.ByAngles =>
                    this.DoTriangleByAngles(center, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.BySides =>
                    this.DoTriangleBySides(center, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.SAS =>
                    this.DoTriangleBySAS(center, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.ASA =>
                    this.DoTriangleByASA(center, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, moveTarget),

                TriangleKind.Right =>
                    this.DoRightTriangle(center, legA, legB, time, rounds, ease, rotationDeg, plane, moveTarget),

                _ => throw new ArgumentOutOfRangeException(),
            };
        }
    }
}