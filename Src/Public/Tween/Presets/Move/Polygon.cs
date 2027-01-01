using System;
using UnityEngine;

namespace EasyAniLib
{
    partial class Preset
    {
#region RegularPolygon

        /// <summary>
        /// 沿正多边形走一圈（按外接圆半径）。
        /// <paramref name="target"/> 透传给 <see cref="MovePoints"/>，可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        public static Ani RegularPolygon(this GameObject go, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var points = Shape.RegularPolygon(circumcenter, radius, sides, rotationDeg, plane);

            return go.MovePoints(points, speed, rounds, ease, true, target, local, config, arg)
                .SetReturnList(points);
        }

        /// <summary>沿正多边形走一圈（按边长）。</summary>
        public static Ani RegularPolygonBySide(this GameObject go, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var points = Shape.RegularPolygonBySide(circumcenter, side, sides, rotationDeg, plane);

            return go.MovePoints(points, speed, rounds, ease, true, target, local, config, arg)
                .SetReturnList(points);
        }

        /// <summary>沿正五边形走一圈（按外接圆半径）。</summary>
        public static Ani Pentagon(this GameObject go, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygon(circumcenter, radius, 5, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正五边形走一圈（按边长）。</summary>
        public static Ani PentagonBySide(this GameObject go, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygonBySide(circumcenter, side, 5, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正六边形走一圈（按外接圆半径）。</summary>
        public static Ani Hexagon(this GameObject go, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygon(circumcenter, radius, 6, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正六边形走一圈（按边长）。</summary>
        public static Ani HexagonBySide(this GameObject go, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygonBySide(circumcenter, side, 6, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正八边形走一圈（按外接圆半径）。</summary>
        public static Ani Octagon(this GameObject go, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygon(circumcenter, radius, 8, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正八边形走一圈（按边长）。</summary>
        public static Ani OctagonBySide(this GameObject go, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygonBySide(circumcenter, side, 8, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

#endregion

#region Star

        /// <summary>沿星形走一圈。</summary>
        public static Ani Star(this GameObject go, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var pts = Shape.Star(center, outerRadius, innerRadius, points, rotationDeg, plane);

            return go.MovePoints(pts, speed, rounds, ease, true, target, local, config, arg).SetReturnList(pts);
        }

        /// <summary>沿星形走一圈（按尖角角度）。</summary>
        public static Ani StarByAngle(this GameObject go, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var points = Shape.StarByAngle(center, outerRadius, innerRadius, angleDeg, rotationDeg, plane);

            return go.MovePoints(points, speed, rounds, ease, true, target, local, config, arg).SetReturnList(points);
        }

#endregion
    }

    /* 扩展： */
    partial class Preset
    {
        // ==================================================
        // MonoBehaviour
        // ==================================================

        /// <summary>沿正多边形走一圈（按外接圆半径）。</summary>
        public static Ani RegularPolygon(this MonoBehaviour mb, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正多边形走一圈（按边长）。</summary>
        public static Ani RegularPolygonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正五边形走一圈（按外接圆半径）。</summary>
        public static Ani Pentagon(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正五边形走一圈（按边长）。</summary>
        public static Ani PentagonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正六边形走一圈（按外接圆半径）。</summary>
        public static Ani Hexagon(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正六边形走一圈（按边长）。</summary>
        public static Ani HexagonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正八边形走一圈（按外接圆半径）。</summary>
        public static Ani Octagon(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正八边形走一圈（按边长）。</summary>
        public static Ani OctagonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿星形走一圈。</summary>
        public static Ani Star(this MonoBehaviour mb, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿星形走一圈（按尖角角度）。</summary>
        public static Ani StarByAngle(this MonoBehaviour mb, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ==================================================
        // Transform
        // ==================================================

        /// <summary>沿正多边形走一圈（按外接圆半径）。</summary>
        public static Ani RegularPolygon(this Transform ts, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正多边形走一圈（按边长）。</summary>
        public static Ani RegularPolygonBySide(this Transform ts, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正五边形走一圈（按外接圆半径）。</summary>
        public static Ani Pentagon(this Transform ts, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正五边形走一圈（按边长）。</summary>
        public static Ani PentagonBySide(this Transform ts, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正六边形走一圈（按外接圆半径）。</summary>
        public static Ani Hexagon(this Transform ts, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正六边形走一圈（按边长）。</summary>
        public static Ani HexagonBySide(this Transform ts, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正八边形走一圈（按外接圆半径）。</summary>
        public static Ani Octagon(this Transform ts, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿正八边形走一圈（按边长）。</summary>
        public static Ani OctagonBySide(this Transform ts, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿星形走一圈。</summary>
        public static Ani Star(this Transform ts, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿星形走一圈（按尖角角度）。</summary>
        public static Ani StarByAngle(this Transform ts, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ==================================================
        // 正多边形 / 星形（Rigidbody）
        // ==================================================

        /// <summary>沿正多边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani RegularPolygon(this Rigidbody rb, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正多边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani RegularPolygonBySide(this Rigidbody rb, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正五边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani Pentagon(this Rigidbody rb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正五边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani PentagonBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正六边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani Hexagon(this Rigidbody rb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正六边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani HexagonBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正八边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani Octagon(this Rigidbody rb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正八边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani OctagonBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿星形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani Star(this Rigidbody rb, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿星形走一圈（按尖角角度）。走 Rigidbody.MovePosition。</summary>
        public static Ani StarByAngle(this Rigidbody rb, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);
        // ==================================================
        // 正多边形 / 星形（Rigidbody2D）
        // ==================================================

        /// <summary>沿正多边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition（z 被忽略）。</summary>
        public static Ani RegularPolygon(this Rigidbody2D rb, Vector2 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正多边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani RegularPolygonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正五边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Pentagon(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正五边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani PentagonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正六边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Hexagon(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正六边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani HexagonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正八边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Octagon(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿正八边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani OctagonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿星形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Star(this Rigidbody2D rb, Vector2 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿星形走一圈（按尖角角度）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani StarByAngle(this Rigidbody2D rb, Vector2 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        // ==================================================
        // Do 版：GameObject
        // ==================================================

        /// <summary>自动播放：沿正多边形走一圈（按外接圆半径）。</summary>
        public static Ani DoRegularPolygon(this GameObject go, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正多边形走一圈（按边长）。</summary>
        public static Ani DoRegularPolygonBySide(this GameObject go, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按外接圆半径）。</summary>
        public static Ani DoPentagon(this GameObject go, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按边长）。</summary>
        public static Ani DoPentagonBySide(this GameObject go, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按外接圆半径）。</summary>
        public static Ani DoHexagon(this GameObject go, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按边长）。</summary>
        public static Ani DoHexagonBySide(this GameObject go, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按外接圆半径）。</summary>
        public static Ani DoOctagon(this GameObject go, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按边长）。</summary>
        public static Ani DoOctagonBySide(this GameObject go, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈。</summary>
        public static Ani DoStar(this GameObject go, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈（按尖角角度）。</summary>
        public static Ani DoStarByAngle(this GameObject go, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        // ==================================================
        // Do 版：MonoBehaviour
        // ==================================================

        /// <summary>自动播放：沿正多边形走一圈（按外接圆半径）。</summary>
        public static Ani DoRegularPolygon(this MonoBehaviour mb, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoRegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正多边形走一圈（按边长）。</summary>
        public static Ani DoRegularPolygonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoRegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正五边形走一圈（按外接圆半径）。</summary>
        public static Ani DoPentagon(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoPentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正五边形走一圈（按边长）。</summary>
        public static Ani DoPentagonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoPentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正六边形走一圈（按外接圆半径）。</summary>
        public static Ani DoHexagon(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoHexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正六边形走一圈（按边长）。</summary>
        public static Ani DoHexagonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoHexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正八边形走一圈（按外接圆半径）。</summary>
        public static Ani DoOctagon(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoOctagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿正八边形走一圈（按边长）。</summary>
        public static Ani DoOctagonBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoOctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿星形走一圈。</summary>
        public static Ani DoStar(this MonoBehaviour mb, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoStar(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿星形走一圈（按尖角角度）。</summary>
        public static Ani DoStarByAngle(this MonoBehaviour mb, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoStarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ==================================================
        // Do 版：Transform
        // ==================================================

        /// <summary>自动播放：沿正多边形走一圈（按外接圆半径）。</summary>
        public static Ani DoRegularPolygon(this Transform ts, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoRegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正多边形走一圈（按边长）。</summary>
        public static Ani DoRegularPolygonBySide(this Transform ts, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoRegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正五边形走一圈（按外接圆半径）。</summary>
        public static Ani DoPentagon(this Transform ts, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoPentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正五边形走一圈（按边长）。</summary>
        public static Ani DoPentagonBySide(this Transform ts, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoPentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正六边形走一圈（按外接圆半径）。</summary>
        public static Ani DoHexagon(this Transform ts, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoHexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正六边形走一圈（按边长）。</summary>
        public static Ani DoHexagonBySide(this Transform ts, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoHexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正八边形走一圈（按外接圆半径）。</summary>
        public static Ani DoOctagon(this Transform ts, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoOctagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿正八边形走一圈（按边长）。</summary>
        public static Ani DoOctagonBySide(this Transform ts, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoOctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿星形走一圈。</summary>
        public static Ani DoStar(this Transform ts, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoStar(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿星形走一圈（按尖角角度）。</summary>
        public static Ani DoStarByAngle(this Transform ts, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoStarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, null, local, config, arg);

        // ---------------- Do ----------------

        /// <summary>自动播放：沿正多边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoRegularPolygon(this Rigidbody rb, Vector3 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正多边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoRegularPolygonBySide(this Rigidbody rb, Vector3 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoPentagon(this Rigidbody rb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoPentagonBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoHexagon(this Rigidbody rb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoHexagonBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoOctagon(this Rigidbody rb, Vector3 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoOctagonBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoStar(this Rigidbody rb, Vector3 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈（按尖角角度）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoStarByAngle(this Rigidbody rb, Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();
        // ---------------- Do ----------------

        /// <summary>自动播放：沿正多边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoRegularPolygon(this Rigidbody2D rb, Vector2 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正多边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoRegularPolygonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoPentagon(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoPentagonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoHexagon(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoHexagonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoOctagon(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoOctagonBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoStar(this Rigidbody2D rb, Vector2 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈（按尖角角度）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoStarByAngle(this Rigidbody2D rb, Vector2 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        // ==================================================
// 正多边形 / 星形（RectTransform）
// ==================================================

        /// <summary>沿正多边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani RegularPolygon(this RectTransform rts, Vector2 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正多边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani RegularPolygonBySide(this RectTransform rts, Vector2 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正五边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani Pentagon(this RectTransform rts, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正五边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani PentagonBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正六边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani Hexagon(this RectTransform rts, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正六边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani HexagonBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正八边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani Octagon(this RectTransform rts, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿正八边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani OctagonBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿星形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani Star(this RectTransform rts, Vector2 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿星形走一圈（按尖角角度）。走 RectTransform.anchoredPosition。</summary>
        public static Ani StarByAngle(this RectTransform rts, Vector2 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, rts, false, config, arg);

// ==================================================
// Do 版：RectTransform
// ==================================================

        /// <summary>自动播放：沿正多边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoRegularPolygon(this RectTransform rts, Vector2 circumcenter, float radius, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.RegularPolygon(circumcenter, radius, sides, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正多边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoRegularPolygonBySide(this RectTransform rts, Vector2 circumcenter, float side, int sides,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.RegularPolygonBySide(circumcenter, side, sides, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoPentagon(this RectTransform rts, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Pentagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正五边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoPentagonBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.PentagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoHexagon(this RectTransform rts, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Hexagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正六边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoHexagonBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.HexagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoOctagon(this RectTransform rts, Vector2 circumcenter, float radius,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Octagon(circumcenter, radius, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿正八边形走一圈（按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoOctagonBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.OctagonBySide(circumcenter, side, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoStar(this RectTransform rts, Vector2 center, float outerRadius, float innerRadius, int points,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Star(center, outerRadius, innerRadius, points, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿星形走一圈（按尖角角度）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoStarByAngle(this RectTransform rts, Vector2 center, float outerRadius, float innerRadius, float angleDeg,
            float speed, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.StarByAngle(center, outerRadius, innerRadius, angleDeg, speed, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();
    }
}