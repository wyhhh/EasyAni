using System;
using UnityEngine;

namespace EasyAniLib
{
       partial class Preset
    {
#region Quadrilaterals

        /// <summary>
        /// 沿正方形走一圈。
        /// <paramref name="target"/> 透传给 <see cref="MovePoints"/>，可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        public static Ani Square(this GameObject go, Vector3 center, float side, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.Square(center, side, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿矩形走一圈。</summary>
        public static Ani Rectangle(this GameObject go, Vector3 center, float width, float height, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.Rectangle(center, width, height, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿平行四边形走一圈（按 shear：底边水平偏移量）。</summary>
        public static Ani Parallelogram(this GameObject go, Vector3 center, float width, float height, float shear, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.Parallelogram(center, width, height, shear, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿平行四边形走一圈（按倾斜角）。</summary>
        public static Ani ParallelogramByAngle(this GameObject go, Vector3 center, float width, float height, float angleDeg, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.ParallelogramByAngle(center, width, height, angleDeg, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿菱形走一圈。</summary>
        public static Ani Rhombus(this GameObject go, Vector3 center, float diagA, float diagB, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.Rhombus(center, diagA, diagB, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿等腰梯形走一圈。</summary>
        public static Ani Trapezoid(this GameObject go, Vector3 center, float bottomWidth, float topWidth, float height, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.Trapezoid(center, bottomWidth, topWidth, height, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿直角梯形走一圈。</summary>
        public static Ani RightTrapezoid(this GameObject go, Vector3 center, float bottomWidth, float topWidth, float height, float speed,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.RightTrapezoid(center, bottomWidth, topWidth, height, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

        /// <summary>沿风筝形走一圈。</summary>
        public static Ani Kite(this GameObject go, Vector3 center, float diagA, float diagB, float speed, float split = 0.5f,
            int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
        {
            var (a, b, c, d) = Shape.Kite(center, diagA, diagB, split, rotationDeg, plane);

            return go.MovePoints(a, b, c, d, speed, rounds, ease, true, target, local, config, arg);
        }

#endregion
    }
    partial class Preset
    {
        // ==================================================
        // MonoBehaviour
        // ==================================================

        /// <summary>沿正方形走一圈。</summary>
        public static Ani Square(this MonoBehaviour mb, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Square(center, side, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿矩形走一圈。</summary>
        public static Ani Rectangle(this MonoBehaviour mb, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿平行四边形走一圈（按 shear）。</summary>
        public static Ani Parallelogram(this MonoBehaviour mb, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿平行四边形走一圈（按倾斜角）。</summary>
        public static Ani ParallelogramByAngle(this MonoBehaviour mb, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿菱形走一圈。</summary>
        public static Ani Rhombus(this MonoBehaviour mb, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿等腰梯形走一圈。</summary>
        public static Ani Trapezoid(this MonoBehaviour mb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿直角梯形走一圈。</summary>
        public static Ani RightTrapezoid(this MonoBehaviour mb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>沿风筝形走一圈。</summary>
        public static Ani Kite(this MonoBehaviour mb, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ==================================================
        // Transform
        // ==================================================

        /// <summary>沿正方形走一圈。</summary>
        public static Ani Square(this Transform ts, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Square(center, side, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿矩形走一圈。</summary>
        public static Ani Rectangle(this Transform ts, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿平行四边形走一圈（按 shear）。</summary>
        public static Ani Parallelogram(this Transform ts, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿平行四边形走一圈（按倾斜角）。</summary>
        public static Ani ParallelogramByAngle(this Transform ts, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿菱形走一圈。</summary>
        public static Ani Rhombus(this Transform ts, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿等腰梯形走一圈。</summary>
        public static Ani Trapezoid(this Transform ts, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿直角梯形走一圈。</summary>
        public static Ani RightTrapezoid(this Transform ts, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>沿风筝形走一圈。</summary>
        public static Ani Kite(this Transform ts, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, null, local, config, arg);
        // ==================================================
        // Square / Rectangle / Parallelogram / Rhombus /
        // Trapezoid / RightTrapezoid / Kite（Rigidbody）
        // ==================================================

        /// <summary>沿正方形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani Square(this Rigidbody rb, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Square(center, side, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿矩形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani Rectangle(this Rigidbody rb, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿平行四边形走一圈（按 shear）。走 Rigidbody.MovePosition。</summary>
        public static Ani Parallelogram(this Rigidbody rb, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿平行四边形走一圈（按倾斜角）。走 Rigidbody.MovePosition。</summary>
        public static Ani ParallelogramByAngle(this Rigidbody rb, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿菱形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani Rhombus(this Rigidbody rb, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿等腰梯形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani Trapezoid(this Rigidbody rb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿直角梯形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani RightTrapezoid(this Rigidbody rb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿风筝形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani Kite(this Rigidbody rb, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        // ==================================================
        // Square / Rectangle / Parallelogram / Rhombus /
        // Trapezoid / RightTrapezoid / Kite（Rigidbody2D）
        // ==================================================

        /// <summary>沿正方形走一圈。走 Rigidbody2D.MovePosition（z 被忽略）。</summary>
        public static Ani Square(this Rigidbody2D rb, Vector2 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Square(center, side, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿矩形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Rectangle(this Rigidbody2D rb, Vector2 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿平行四边形走一圈（按 shear）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Parallelogram(this Rigidbody2D rb, Vector2 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿平行四边形走一圈（按倾斜角）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani ParallelogramByAngle(this Rigidbody2D rb, Vector2 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿菱形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Rhombus(this Rigidbody2D rb, Vector2 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿等腰梯形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Trapezoid(this Rigidbody2D rb, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿直角梯形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani RightTrapezoid(this Rigidbody2D rb, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        /// <summary>沿风筝形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani Kite(this Rigidbody2D rb, Vector2 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.gameObject.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, rb, false, config, arg);

        // ==================================================
        // Do 版：GameObject
        // ==================================================

        /// <summary>自动播放：沿正方形走一圈。</summary>
        public static Ani DoSquare(this GameObject go, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Square(center, side, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿矩形走一圈。</summary>
        public static Ani DoRectangle(this GameObject go, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按 shear）。</summary>
        public static Ani DoParallelogram(this GameObject go, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按倾斜角）。</summary>
        public static Ani DoParallelogramByAngle(this GameObject go, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿菱形走一圈。</summary>
        public static Ani DoRhombus(this GameObject go, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰梯形走一圈。</summary>
        public static Ani DoTrapezoid(this GameObject go, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角梯形走一圈。</summary>
        public static Ani DoRightTrapezoid(this GameObject go, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿风筝形走一圈。</summary>
        public static Ani DoKite(this GameObject go, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => go.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, target, local, config, arg).PlayTweenLike();

        // ==================================================
        // Do 版：MonoBehaviour
        // ==================================================

        /// <summary>自动播放：沿正方形走一圈。</summary>
        public static Ani DoSquare(this MonoBehaviour mb, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoSquare(center, side, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿矩形走一圈。</summary>
        public static Ani DoRectangle(this MonoBehaviour mb, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoRectangle(center, width, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿平行四边形走一圈（按 shear）。</summary>
        public static Ani DoParallelogram(this MonoBehaviour mb, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoParallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿平行四边形走一圈（按倾斜角）。</summary>
        public static Ani DoParallelogramByAngle(this MonoBehaviour mb, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿菱形走一圈。</summary>
        public static Ani DoRhombus(this MonoBehaviour mb, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoRhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿等腰梯形走一圈。</summary>
        public static Ani DoTrapezoid(this MonoBehaviour mb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿直角梯形走一圈。</summary>
        public static Ani DoRightTrapezoid(this MonoBehaviour mb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoRightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        /// <summary>自动播放：沿风筝形走一圈。</summary>
        public static Ani DoKite(this MonoBehaviour mb, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, object target = null, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => mb.gameObject.DoKite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, target, local, config, arg);

        // ==================================================
        // Do 版：Transform
        // ==================================================

        /// <summary>自动播放：沿正方形走一圈。</summary>
        public static Ani DoSquare(this Transform ts, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoSquare(center, side, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿矩形走一圈。</summary>
        public static Ani DoRectangle(this Transform ts, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoRectangle(center, width, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿平行四边形走一圈（按 shear）。</summary>
        public static Ani DoParallelogram(this Transform ts, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoParallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿平行四边形走一圈（按倾斜角）。</summary>
        public static Ani DoParallelogramByAngle(this Transform ts, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿菱形走一圈。</summary>
        public static Ani DoRhombus(this Transform ts, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoRhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿等腰梯形走一圈。</summary>
        public static Ani DoTrapezoid(this Transform ts, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿直角梯形走一圈。</summary>
        public static Ani DoRightTrapezoid(this Transform ts, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoRightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        /// <summary>自动播放：沿风筝形走一圈。</summary>
        public static Ani DoKite(this Transform ts, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default, bool local = false,
            Action<IndexCtx> config = null, object arg = null)
            => ts.gameObject.DoKite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, null, local, config, arg);

        // ==================================================
        // Do（Rigidbody）
        // ==================================================

        /// <summary>自动播放：沿正方形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoSquare(this Rigidbody rb, Vector3 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Square(center, side, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿矩形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoRectangle(this Rigidbody rb, Vector3 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按 shear）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoParallelogram(this Rigidbody rb, Vector3 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按倾斜角）。走 Rigidbody.MovePosition。</summary>
        public static Ani DoParallelogramByAngle(this Rigidbody rb, Vector3 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿菱形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoRhombus(this Rigidbody rb, Vector3 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰梯形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoTrapezoid(this Rigidbody rb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角梯形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoRightTrapezoid(this Rigidbody rb, Vector3 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿风筝形走一圈。走 Rigidbody.MovePosition。</summary>
        public static Ani DoKite(this Rigidbody rb, Vector3 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();
        // ==================================================
        // Do（Rigidbody2D）
        // ==================================================

        /// <summary>自动播放：沿正方形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoSquare(this Rigidbody2D rb, Vector2 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Square(center, side, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿矩形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoRectangle(this Rigidbody2D rb, Vector2 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按 shear）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoParallelogram(this Rigidbody2D rb, Vector2 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按倾斜角）。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoParallelogramByAngle(this Rigidbody2D rb, Vector2 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿菱形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoRhombus(this Rigidbody2D rb, Vector2 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰梯形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoTrapezoid(this Rigidbody2D rb, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角梯形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoRightTrapezoid(this Rigidbody2D rb, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿风筝形走一圈。走 Rigidbody2D.MovePosition。</summary>
        public static Ani DoKite(this Rigidbody2D rb, Vector2 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rb.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        // ==================================================
// Square / Rectangle / Parallelogram / Rhombus /
// Trapezoid / RightTrapezoid / Kite（RectTransform）
// ==================================================

        /// <summary>沿正方形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani Square(this RectTransform rts, Vector2 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Square(center, side, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿矩形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani Rectangle(this RectTransform rts, Vector2 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿平行四边形走一圈（按 shear）。走 RectTransform.anchoredPosition。</summary>
        public static Ani Parallelogram(this RectTransform rts, Vector2 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿平行四边形走一圈（按倾斜角）。走 RectTransform.anchoredPosition。</summary>
        public static Ani ParallelogramByAngle(this RectTransform rts, Vector2 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿菱形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani Rhombus(this RectTransform rts, Vector2 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿等腰梯形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani Trapezoid(this RectTransform rts, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿直角梯形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani RightTrapezoid(this RectTransform rts, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

        /// <summary>沿风筝形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani Kite(this RectTransform rts, Vector2 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.gameObject.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, rts, false, config, arg);

// ==================================================
// Do（RectTransform）
// ==================================================

        /// <summary>自动播放：沿正方形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoSquare(this RectTransform rts, Vector2 center, float side,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Square(center, side, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿矩形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoRectangle(this RectTransform rts, Vector2 center, float width, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Rectangle(center, width, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按 shear）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoParallelogram(this RectTransform rts, Vector2 center, float width, float height, float shear,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Parallelogram(center, width, height, shear, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿平行四边形走一圈（按倾斜角）。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoParallelogramByAngle(this RectTransform rts, Vector2 center, float width, float height, float angleDeg,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.ParallelogramByAngle(center, width, height, angleDeg, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿菱形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoRhombus(this RectTransform rts, Vector2 center, float diagA, float diagB,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Rhombus(center, diagA, diagB, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿等腰梯形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoTrapezoid(this RectTransform rts, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Trapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿直角梯形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoRightTrapezoid(this RectTransform rts, Vector2 center, float bottomWidth, float topWidth, float height,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.RightTrapezoid(center, bottomWidth, topWidth, height, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();

        /// <summary>自动播放：沿风筝形走一圈。走 RectTransform.anchoredPosition。</summary>
        public static Ani DoKite(this RectTransform rts, Vector2 center, float diagA, float diagB, float split = 0.5f,
            float time = 1, int rounds = -1, Ease ease = Ease.Linear,
            float rotationDeg = 0, Quaternion plane = default,
            Action<IndexCtx> config = null, object arg = null)
            => rts.Kite(center, diagA, diagB, split, time, rounds, ease, rotationDeg, plane, config, arg).PlayTweenLike();
    }
}