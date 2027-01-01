using System;
using UnityEngine;

namespace EasyAniLib
{
    partial class Preset
    {
#region Triangles

        /// <summary>
        /// 沿三角形走一圈（等边，按外接圆半径）。
        /// <paramref name="target"/> 透传给 <see cref="MovePoints"/>，可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        public static Ani Triangle(this GameObject go, Vector3 circumcenter, float radius, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.Triangle(circumcenter, radius, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿三角形走一圈（等边，按边长）。</summary>
        public static Ani TriangleBySide(this GameObject go, Vector3 circumcenter, float side, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.TriangleBySide(circumcenter, side, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿等腰三角形走一圈。</summary>
        public static Ani IsoTriangle(this GameObject go, Vector3 baseCenter, float baseWidth, float height, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.IsoscelesTriangle(baseCenter, baseWidth, height, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿任意三角形走一圈（外心 + 三角度 + 半径）。</summary>
        public static Ani TriangleByAngles(this GameObject go, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿任意三角形走一圈（三边）。</summary>
        public static Ani TriangleBySides(this GameObject go, Vector3 centroid, float sideA, float sideB, float sideC, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.TriangleBySides(centroid, sideA, sideB, sideC, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿任意三角形走一圈（SAS：两边 + 夹角）。</summary>
        public static Ani TriangleBySAS(this GameObject go, Vector3 centroid, float sideB, float sideC, float angleA, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.TriangleBySAS(centroid, sideB, sideC, angleA, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿任意三角形走一圈（ASA：两角 + 一边）。</summary>
        public static Ani TriangleByASA(this GameObject go, Vector3 centroid, float angleA, float angleB, float sideC, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.TriangleByASA(centroid, angleA, angleB, sideC, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿直角三角形走一圈。</summary>
        public static Ani RightTriangle(this GameObject go, Vector3 circumcenter, float legA, float legB, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c) = Shape.RightTriangle(circumcenter, legA, legB, rotationDeg, plane);

            return go.MovePoints(a, b, c, speed, rounds, ease, true, target, local, config, arg);
        }

#endregion
    }

    partial class Preset
    {
        // ================= MonoBehaviour =================

        /// <summary>沿三角形走一圈（等边，按外接圆半径）。</summary>
        public static Ani Triangle(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿三角形走一圈（等边，按边长）。</summary>
        public static Ani TriangleBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿等腰三角形走一圈。</summary>
        public static Ani IsoTriangle(this MonoBehaviour mb, Vector3 baseCenter,
            float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿任意三角形走一圈（外心 + 三角度 + 半径）。</summary>
        public static Ani TriangleByAngles(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿任意三角形走一圈（三边）。</summary>
        public static Ani TriangleBySides(this MonoBehaviour mb, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿任意三角形走一圈（SAS：两边 + 夹角）。</summary>
        public static Ani TriangleBySAS(this MonoBehaviour mb, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿任意三角形走一圈（ASA：两角 + 一边）。</summary>
        public static Ani TriangleByASA(this MonoBehaviour mb, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿直角三角形走一圈。</summary>
        public static Ani RightTriangle(this MonoBehaviour mb, Vector3 circumcenter,
            float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ================= Transform =================

        /// <summary>沿三角形走一圈（等边，按外接圆半径）。</summary>
        public static Ani Triangle(this Transform ts, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿三角形走一圈（等边，按边长）。</summary>
        public static Ani TriangleBySide(this Transform ts, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿等腰三角形走一圈。</summary>
        public static Ani IsoTriangle(this Transform ts, Vector3 baseCenter,
            float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿任意三角形走一圈（外心 + 三角度 + 半径）。</summary>
        public static Ani TriangleByAngles(this Transform ts, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿任意三角形走一圈（三边）。</summary>
        public static Ani TriangleBySides(this Transform ts, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿任意三角形走一圈（SAS：两边 + 夹角）。</summary>
        public static Ani TriangleBySAS(this Transform ts, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿任意三角形走一圈（ASA：两角 + 一边）。</summary>
        public static Ani TriangleByASA(this Transform ts, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿直角三角形走一圈。</summary>
        public static Ani RightTriangle(this Transform ts, Vector3 circumcenter,
            float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        // ==================================================
        // Triangle（Rigidbody）
        // ==================================================

        /// <summary>沿三角形走一圈（等边，按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani Triangle(this Rigidbody rb, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿三角形走一圈（等边，按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani TriangleBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿等腰三角形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani IsoTriangle(this Rigidbody rb, Vector3 baseCenter, float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（外心 + 三角度 + 半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani TriangleByAngles(this Rigidbody rb, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（三边）。走 Rigidbody.MovePosition。</summary>
        public static Ani TriangleBySides(this Rigidbody rb, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（SAS：两边 + 夹角）。走 Rigidbody.MovePosition。</summary>
        public static Ani TriangleBySAS(this Rigidbody rb, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（ASA：两角 + 一边）。走 Rigidbody.MovePosition。</summary>
        public static Ani TriangleByASA(this Rigidbody rb, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿直角三角形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani RightTriangle(this Rigidbody rb, Vector3 circumcenter, float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);
        // ==================================================
        // Triangle（Rigidbody2D）
        // ==================================================

        /// <summary>沿三角形走一圈（等边，按外接圆半径）。走 Rigidbody2D.MovePosition（z 被忽略）。</summary>
        public static Ani Triangle(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿三角形走一圈（等边，按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani TriangleBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿等腰三角形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani IsoTriangle(this Rigidbody2D rb, Vector2 baseCenter, float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（外心 + 三角度 + 半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani TriangleByAngles(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（三边）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani TriangleBySides(this Rigidbody2D rb, Vector2 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（SAS：两边 + 夹角）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani TriangleBySAS(this Rigidbody2D rb, Vector2 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿任意三角形走一圈（ASA：两角 + 一边）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani TriangleByASA(this Rigidbody2D rb, Vector2 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿直角三角形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani RightTriangle(this Rigidbody2D rb, Vector2 circumcenter, float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);
        // ==================================================
        // Do 版：自动播放（末尾 .PlayTweenLike()）
        // ==================================================

        // ==================================================
        // GameObject
        // ==================================================

        /// <summary>自动播放：沿三角形走一圈（等边，按外接圆半径）。</summary>
        public static Ani DoTriangle(this GameObject go, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿三角形走一圈（等边，按边长）。</summary>
        public static Ani DoTriangleBySide(this GameObject go, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰三角形走一圈。</summary>
        public static Ani DoIsoTriangle(this GameObject go, Vector3 baseCenter,
            float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（外心 + 三角度 + 半径）。</summary>
        public static Ani DoTriangleByAngles(this GameObject go, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（三边）。</summary>
        public static Ani DoTriangleBySides(this GameObject go, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（SAS：两边 + 夹角）。</summary>
        public static Ani DoTriangleBySAS(this GameObject go, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（ASA：两角 + 一边）。</summary>
        public static Ani DoTriangleByASA(this GameObject go, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角三角形走一圈。</summary>
        public static Ani DoRightTriangle(this GameObject go, Vector3 circumcenter,
            float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        // ==================================================
        // MonoBehaviour
        // ==================================================

        /// <summary>自动播放：沿三角形走一圈（等边，按外接圆半径）。</summary>
        public static Ani DoTriangle(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTriangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿三角形走一圈（等边，按边长）。</summary>
        public static Ani DoTriangleBySide(this MonoBehaviour mb, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTriangle(circumcenter, side, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿等腰三角形走一圈。</summary>
        public static Ani DoIsoTriangle(this MonoBehaviour mb, Vector3 baseCenter,
            float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoIsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（外心 + 三角度 + 半径）。</summary>
        public static Ani DoTriangleByAngles(this MonoBehaviour mb, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（三边）。</summary>
        public static Ani DoTriangleBySides(this MonoBehaviour mb, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（SAS：两边 + 夹角）。</summary>
        public static Ani DoTriangleBySAS(this MonoBehaviour mb, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（ASA：两角 + 一边）。</summary>
        public static Ani DoTriangleByASA(this MonoBehaviour mb, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿直角三角形走一圈。</summary>
        public static Ani DoRightTriangle(this MonoBehaviour mb, Vector3 circumcenter,
            float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoRightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ==================================================
        // Transform
        // ==================================================

        /// <summary>自动播放：沿三角形走一圈（等边，按外接圆半径）。</summary>
        public static Ani DoTriangle(this Transform ts, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTriangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿三角形走一圈（等边，按边长）。</summary>
        public static Ani DoTriangleBySide(this Transform ts, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTriangle(circumcenter, side, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿等腰三角形走一圈。</summary>
        public static Ani DoIsoTriangle(this Transform ts, Vector3 baseCenter,
            float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoIsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（外心 + 三角度 + 半径）。</summary>
        public static Ani DoTriangleByAngles(this Transform ts, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（三边）。</summary>
        public static Ani DoTriangleBySides(this Transform ts, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（SAS：两边 + 夹角）。</summary>
        public static Ani DoTriangleBySAS(this Transform ts, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿任意三角形走一圈（ASA：两角 + 一边）。</summary>
        public static Ani DoTriangleByASA(this Transform ts, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿直角三角形走一圈。</summary>
        public static Ani DoRightTriangle(this Transform ts, Vector3 circumcenter,
            float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoRightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        // ==================================================
        // DoTriangle（Rigidbody）
        // ==================================================

        /// <summary>自动播放：沿三角形走一圈（等边，按外接圆半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTriangle(this Rigidbody rb, Vector3 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿三角形走一圈（等边，按边长）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTriangleBySide(this Rigidbody rb, Vector3 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰三角形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoIsoTriangle(this Rigidbody rb, Vector3 baseCenter, float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（外心 + 三角度 + 半径）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTriangleByAngles(this Rigidbody rb, Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（三边）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTriangleBySides(this Rigidbody rb, Vector3 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（SAS：两边 + 夹角）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTriangleBySAS(this Rigidbody rb, Vector3 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（ASA：两角 + 一边）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTriangleByASA(this Rigidbody rb, Vector3 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角三角形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoRightTriangle(this Rigidbody rb, Vector3 circumcenter, float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();
        // ==================================================
        // DoTriangle（Rigidbody2D）
        // ==================================================

        /// <summary>自动播放：沿三角形走一圈（等边，按外接圆半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTriangle(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿三角形走一圈（等边，按边长）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTriangleBySide(this Rigidbody2D rb, Vector2 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰三角形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoIsoTriangle(this Rigidbody2D rb, Vector2 baseCenter, float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（外心 + 三角度 + 半径）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTriangleByAngles(this Rigidbody2D rb, Vector2 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（三边）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTriangleBySides(this Rigidbody2D rb, Vector2 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（SAS：两边 + 夹角）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTriangleBySAS(this Rigidbody2D rb, Vector2 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（ASA：两角 + 一边）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTriangleByASA(this Rigidbody2D rb, Vector2 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角三角形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoRightTriangle(this Rigidbody2D rb, Vector2 circumcenter, float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        // ==================================================
// Triangle（RectTransform）
// ==================================================

        /// <summary>沿三角形走一圈（等边，按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani Triangle(this RectTransform rts, Vector2 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿三角形走一圈（等边，按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani TriangleBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿等腰三角形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani IsoTriangle(this RectTransform rts, Vector2 baseCenter, float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿任意三角形走一圈（外心 + 三角度 + 半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani TriangleByAngles(this RectTransform rts, Vector2 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿任意三角形走一圈（三边）。走 RectTransform.anchoredPosition。</summary>
        public static Ani TriangleBySides(this RectTransform rts, Vector2 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿任意三角形走一圈（SAS：两边 + 夹角）。走 RectTransform.anchoredPosition。</summary>
        public static Ani TriangleBySAS(this RectTransform rts, Vector2 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿任意三角形走一圈（ASA：两角 + 一边）。走 RectTransform.anchoredPosition。</summary>
        public static Ani TriangleByASA(this RectTransform rts, Vector2 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿直角三角形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani RightTriangle(this RectTransform rts, Vector2 circumcenter, float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);
        // ==================================================
// DoTriangle（RectTransform）
// ==================================================

        /// <summary>自动播放：沿三角形走一圈（等边，按外接圆半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTriangle(this RectTransform rts, Vector2 circumcenter, float radius,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Triangle(circumcenter, radius, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿三角形走一圈（等边，按边长）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTriangleBySide(this RectTransform rts, Vector2 circumcenter, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.TriangleBySide(circumcenter, side, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰三角形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoIsoTriangle(this RectTransform rts, Vector2 baseCenter, float baseWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.IsoTriangle(baseCenter, baseWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（外心 + 三角度 + 半径）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTriangleByAngles(this RectTransform rts, Vector2 circumcenter, float radius,
            float angleA, float angleB, float angleC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.TriangleByAngles(circumcenter, radius, angleA, angleB, angleC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（三边）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTriangleBySides(this RectTransform rts, Vector2 centroid,
            float sideA, float sideB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.TriangleBySides(centroid, sideA, sideB, sideC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（SAS：两边 + 夹角）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTriangleBySAS(this RectTransform rts, Vector2 centroid,
            float sideB, float sideC, float angleA,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.TriangleBySAS(centroid, sideB, sideC, angleA, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿任意三角形走一圈（ASA：两角 + 一边）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTriangleByASA(this RectTransform rts, Vector2 centroid,
            float angleA, float angleB, float sideC,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.TriangleByASA(centroid, angleA, angleB, sideC, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角三角形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoRightTriangle(this RectTransform rts, Vector2 circumcenter, float legA, float legB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.RightTriangle(circumcenter, legA, legB, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();
    }
}