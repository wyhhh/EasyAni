using System;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 多边形 / 星形种类。
    /// </summary>
    public enum PolygonKind
    {
        /// <summary>正多边形（按外接圆半径）。</summary>
        RegularPolygon,

        /// <summary>正多边形（按边长）。</summary>
        RegularPolygonBySide,

        /// <summary>正五边形（按外接圆半径）。</summary>
        Pentagon,

        /// <summary>正五边形（按边长）。</summary>
        PentagonBySide,

        /// <summary>正六边形（按外接圆半径）。</summary>
        Hexagon,

        /// <summary>正六边形（按边长）。</summary>
        HexagonBySide,

        /// <summary>正八边形（按外接圆半径）。</summary>
        Octagon,

        /// <summary>正八边形（按边长）。</summary>
        OctagonBySide,

        /// <summary>星形。</summary>
        Star,

        /// <summary>星形（按尖角角度）。</summary>
        StarByAngle,
    }

    /// <summary>
    /// 在 Inspector 中配置一个正多边形 / 星形，自动开始沿其移动。
    /// 支持 10 种方式，按 kind 显示必要参数。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-Polygon")]
    public class EasyAniPolygon : MonoBehaviour
    {
        [Tooltip("种类，决定下面显示哪些参数。")]
        public PolygonKind kind = PolygonKind.RegularPolygon;

        [Tooltip("target = Rigidbody 时使用。留空则自动从当前物体获取。")]
        public Rigidbody rb;

        [Tooltip("target = Rigidbody2D 时使用。留空则自动从当前物体获取。")]
        public Rigidbody2D rb2d;

        [Tooltip("target = RectTransform 时使用。留空则自动从当前物体获取。")]
        public RectTransform rts;

        // ---------------- 公共几何参数 ----------------

        [Tooltip("中心点。正多边形为外接圆圆心，星形为中心。")]
        public Vector3 center;

        [Tooltip("外接圆半径。用于 RegularPolygon / Pentagon / Hexagon / Octagon。")]
        public float radius = 1f;

        [Tooltip("边长。用于 RegularPolygonBySide / PentagonBySide / HexagonBySide / OctagonBySide。")]
        public float side = 1f;

        [Tooltip("边数，至少 3。用于 RegularPolygon / RegularPolygonBySide。")]
        public int sides = 5;

        [Tooltip("外圆半径（尖角）。用于 Star / StarByAngle。")]
        public float outerRadius = 1f;

        [Tooltip("内圆半径（凹角）。用于 Star / StarByAngle。")]
        public float innerRadius = 0.5f;

        [Tooltip("尖角数量，至少 2。用于 Star。")]
        public int points = 5;

        [Tooltip("尖角之间的圆心角（度），需能整除 360。用于 StarByAngle。")]
        public float angleDeg = 72f;

        // ---------------- 移动目标 ----------------
        [Space(10)]
        [Tooltip("移动目标类型。Transform：写 position；RectTransform：写 anchoredPosition；Rigidbody / Rigidbody2D：走 MovePosition。")]
        public MoveTarget target = MoveTarget.Transform;

        // ---------------- 运动参数 ----------------

        [Tooltip("每段移动的速度。")]
        public float speed;

        [Tooltip("循环次数。-1 表示无限循环。")]
        public int rounds = -1;

        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;

        [Space(10)]
        [Tooltip("旋转角度。")]
        public float rotationDeg;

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
                this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniPolygon));

            ani = BuildAni(moveTarget)
                .Reverse(reverse)
                .MonoSettings(nameof(EasyAniPolygon), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        // 使用 Do 版 API，自动播放：
        Ani BuildAni(object moveTarget)
        {
            return kind switch
            {
                PolygonKind.RegularPolygon =>
                    gameObject.DoRegularPolygon(center, radius, sides, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.RegularPolygonBySide =>
                    gameObject.DoRegularPolygonBySide(center, side, sides, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.Pentagon =>
                    gameObject.DoPentagon(center, radius, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.PentagonBySide =>
                    gameObject.DoPentagonBySide(center, side, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.Hexagon =>
                    gameObject.DoHexagon(center, radius, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.HexagonBySide =>
                    gameObject.DoHexagonBySide(center, side, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.Octagon =>
                    gameObject.DoOctagon(center, radius, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.OctagonBySide =>
                    gameObject.DoOctagonBySide(center, side, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.Star =>
                    gameObject.DoStar(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, moveTarget),

                PolygonKind.StarByAngle =>
                    gameObject.DoStarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, moveTarget),

                _ => throw new ArgumentOutOfRangeException(),
            };
        }
    }
}