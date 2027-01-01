using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 平面旋转常量：把平面局部坐标 (u, v) 映射到世界空间。
    /// <para/>u 轴 = <c>plane * Vector3.right</c>，v 轴 = <c>plane * Vector3.up</c>。
    /// </summary>
    public static class Plane
    {
        /// <summary>XY 平面（Z 固定）。u = right（+X），v = up（+Y）。</summary>
        public static readonly Quaternion XY = Quaternion.identity;
        
        /// <summary>XZ 平面（Y 固定）。u = right（+X），v = forward（+Z）。</summary>
        public static readonly Quaternion XZ = Quaternion.Euler(90f, 0f, 0f);
       
        /// <summary>YZ 平面（X 固定）。u = forward（+Z），v = up（+Y）。</summary>
        public static readonly Quaternion YZ = Quaternion.Euler(0f, -90f, 0f);

        /// <summary>把「未传的 <c>default</c>」解析为 <see cref="XY"/>（<c>identity</c>），其余原样返回。</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion Resolve(this Quaternion planeRot) => planeRot.Equals(default) ? XY : planeRot;
    }

    // 辅助几何计算的静态类 Shape：
    public static class Shape
    {
        // 返回集合版：

#region Collection

        /// <summary>把平面内的二维坐标 (u, v) 映射到指定平面的三维点（Quaternion 版）。</summary>
        /// <para><c>default</c>（未传）和 <see cref="Plane.XY"/> 走 XY 快路径；<see cref="Plane.XZ"/> / <see cref="Plane.YZ"/> 走对应快路径；其余走任意平面乘法。</para>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 PlanePoint(Quaternion plane, Vector3 center, float u, float v)
        {
            // default（未传）和 XY（identity）等价，走 XY 快路径：
            if (plane.Equals(default) || plane.Equals(Plane.XY)) return center + new Vector3(u, v, 0f);
            if (plane.Equals(Plane.XZ)) return center + new Vector3(u, 0f, v);
            if (plane.Equals(Plane.YZ)) return center + new Vector3(0f, v, u);

            // 任意平面：u = plane * right，v = plane * up
            return center + plane * new Vector3(u, v, 0f);
        }

        /// <summary>
        /// 根据圆心、半径、角度和平面求得圆上的点的坐标向量：
        /// </summary>
        public static Vector3 PointOnCircle(this Vector3 center, float radius, float deg, Quaternion plane = default)
        {
            var ang = Mathf.Deg2Rad * deg;
            var u = Mathf.Cos(ang) * radius; // 偏移向量的 u 分量 = r·cosθ
            var v = Mathf.Sin(ang) * radius; // 偏移向量的 v 分量 = r·sinθ

            return PlanePoint(plane, center, u, v); // 叠加到圆心
        }

        /// <summary>
        /// 2D 版求圆上点的坐标：
        /// </summary>
        public static Vector2 PointOnCircle2D(this Vector2 center, float radius, float deg)
        {
            var ang = Mathf.Deg2Rad * deg;
            return center + new Vector2(Mathf.Cos(ang) * radius, Mathf.Sin(ang) * radius);
        }

        // ---------------- 等边 ----------------

        /// <summary>
        /// 等边三角形（按外接圆半径）。三个顶点落在以 circumcenter 为中心、半径 radius 的外接圆上。
        /// 默认在 XY 平面，rotationDeg = 0 时第一个顶点在正上方，逆时针排列。
        /// </summary>
        /// <param name="circumcenter">外心（外接圆圆心）。</param>
        /// <param name="radius">外接圆半径。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) Triangle(Vector3 circumcenter, float radius,
            float rotationDeg = 0, Quaternion plane = default)
        {
            var a = circumcenter.PointOnCircle(radius, rotationDeg + 90f, plane);
            var b = circumcenter.PointOnCircle(radius, rotationDeg + 210f, plane);
            var c = circumcenter.PointOnCircle(radius, rotationDeg + 330f, plane);

            return (a, b, c);
        }

        /// <summary>
        /// 等边三角形（按边长）。
        /// </summary>
        /// <param name="circumcenter">外心（外接圆圆心）。</param>
        /// <param name="side">边长。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) TriangleBySide(Vector3 circumcenter, float side,
            float rotationDeg = 0, Quaternion plane = default)
            => Triangle(circumcenter, side / Mathf.Sqrt(3f), rotationDeg, plane);

        // ---------------- 等腰（底 + 高） ----------------

        /// <summary>
        /// 等腰三角形。baseCenter 为底边中点，底边沿平面水平方向展开 baseWidth，
        /// 顶点在垂直于底边方向偏移 height。
        /// 默认在 XY 平面，rotationDeg = 0 时底边水平、顶点在正上方。
        /// </summary>
        /// <param name="baseCenter">底边中点。</param>
        /// <param name="baseWidth">底边宽度。</param>
        /// <param name="height">高。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) IsoscelesTriangle(Vector3 baseCenter,
            float baseWidth, float height, float rotationDeg = 0, Quaternion plane = default)
        {
            var half = baseWidth * 0.5f;

            // 局部坐标（未旋转）：底边左、底边右、顶点。
            var (u0, v0) = Rotate(-half, 0f, rotationDeg);
            var (u1, v1) = Rotate(half, 0f, rotationDeg);
            var (u2, v2) = Rotate(0f, height, rotationDeg);

            var a = PlanePoint(plane, baseCenter, u0, v0);
            var b = PlanePoint(plane, baseCenter, u1, v1);
            var c = PlanePoint(plane, baseCenter, u2, v2);

            return (a, b, c);
        }

        // ---------------- 任意（中心 + 三角度 + 半径） ----------------

        /// <summary>
        /// 任意三角形：在以外心 circumcenter 为中心、半径 radius 的外接圆上，
        /// 取三个角度 angleA / angleB / angleC（度）作为三个顶点。
        /// rotationDeg 会额外叠加到三个角度上。
        /// 默认在 XY 平面。
        /// </summary>
        /// <param name="circumcenter">外心（外接圆圆心）。</param>
        /// <param name="radius">外接圆半径。</param>
        /// <param name="angleA">顶点 a 在圆上的角度（度）。</param>
        /// <param name="angleB">顶点 b 在圆上的角度（度）。</param>
        /// <param name="angleC">顶点 c 在圆上的角度（度）。</param>
        /// <param name="rotationDeg">额外旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) TriangleByAngles(Vector3 circumcenter, float radius,
            float angleA, float angleB, float angleC, float rotationDeg = 0, Quaternion plane = default)
        {
            var a = PointOnCircle(circumcenter, radius, angleA + rotationDeg, plane);
            var b = PointOnCircle(circumcenter, radius, angleB + rotationDeg, plane);
            var c = PointOnCircle(circumcenter, radius, angleC + rotationDeg, plane);

            return (a, b, c);
        }

        // ---------------- 任意（三边） ----------------

        /// <summary>
        /// 任意三角形（按三边）。用三边确定形状，放到 centroid（重心）。
        /// sideA 是对着顶点 a 的边（即 |b-c|），sideB = |c-a|，sideC = |a-b|。
        /// 默认在 XY 平面，rotationDeg = 0 时边 sideA 水平。
        /// </summary>
        /// <param name="centroid">重心。</param>
        /// <param name="sideA">对着顶点 a 的边。</param>
        /// <param name="sideB">对着顶点 b 的边。</param>
        /// <param name="sideC">对着顶点 c 的边。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) TriangleBySides(Vector3 centroid,
            float sideA, float sideB, float sideC, float rotationDeg = 0, Quaternion plane = default)
        {
            // 三角不等式检查：
            if (sideA <= 0f || sideB <= 0f || sideC <= 0f ||
                sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(TriangleBySides)} 传入的三边无法构成三角形：{nameof(sideA)}={sideA}, {nameof(sideB)}={sideB}, {nameof(sideC)}={sideC}");

            // 把 sideA 对应的边 bc 水平放置，顶点 a 在中间。
            // 以 b 为原点，c 在 (sideA, 0)，a 由 sideB / sideC 定位。
            // 先求 a 的坐标：
            //   |a-b| = sideC
            //   |a-c| = sideB
            // 设 b=(0,0), c=(sideA,0), a=(ax, ay)
            //   ax² + ay² = sideC²
            //   (ax - sideA)² + ay² = sideB²
            // 两式相减：
            //   -2·ax·sideA + sideA² = sideB² - sideC²
            //   ax = (sideC² - sideB² + sideA²) / (2·sideA)
            var ax = (sideC * sideC - sideB * sideB + sideA * sideA) / (2f * sideA);
            var ay = Mathf.Sqrt(Mathf.Max(0f, sideC * sideC - ax * ax));

            // 局部坐标：
            var bLocal = (u: 0f, v: 0f);
            var cLocal = (u: sideA, v: 0f);
            var aLocal = (u: ax, v: ay);

            // 求重心（局部）：
            var gx = (aLocal.u + bLocal.u + cLocal.u) / 3f;
            var gy = (aLocal.v + bLocal.v + cLocal.v) / 3f;

            // 把重心平移到原点，再旋转：
            var (au, av) = Rotate(aLocal.u - gx, aLocal.v - gy, rotationDeg);
            var (bu, bv) = Rotate(bLocal.u - gx, bLocal.v - gy, rotationDeg);
            var (cu, cv) = Rotate(cLocal.u - gx, cLocal.v - gy, rotationDeg);

            var a = PlanePoint(plane, centroid, au, av);
            var b = PlanePoint(plane, centroid, bu, bv);
            var c = PlanePoint(plane, centroid, cu, cv);

            return (a, b, c);
        }

        // ---------------- 旋转辅助 ----------------

        static (float u, float v) Rotate(float u, float v, float deg)
        {
            if (deg == 0f) return (u, v);

            var rad = Mathf.Deg2Rad * deg;
            var cos = Mathf.Cos(rad);
            var sin = Mathf.Sin(rad);

            return (u * cos - v * sin, u * sin + v * cos);
        }

        // ---------------- SAS：两边 + 夹角 ----------------

        /// <summary>
        /// 任意三角形（SAS：两边 + 夹角）。
        /// 已知边 sideB、sideC 和它们的夹角 angleA（即对着顶点 a / 边 sideA 的那个角，单位为度）。
        /// 第三边 sideA 由余弦定理算出，三角形唯一确定。
        /// centroid 为重心，默认在 XY 平面，rotationDeg = 0 时边 sideA 水平。
        /// </summary>
        /// <param name="centroid">重心。</param>
        /// <param name="sideB">边 B（夹角的邻边之一）。</param>
        /// <param name="sideC">边 C（夹角的邻边之一）。</param>
        /// <param name="angleA">sideB 与 sideC 的夹角（度），范围 (0, 180)。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) TriangleBySAS(Vector3 centroid,
            float sideB, float sideC, float angleA, float rotationDeg = 0, Quaternion plane = default)
        {
            if (sideB <= 0f || sideC <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(TriangleBySAS)} 的边长必须大于 0：{nameof(sideB)}={sideB}, {nameof(sideC)}={sideC}");

            if (angleA is <= 0f or >= 180f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(TriangleBySAS)} 的夹角必须在 (0, 180) 度之间：{nameof(angleA)}={angleA}");

            // 余弦定理求第三边：
            var rad = Mathf.Deg2Rad * angleA;
            var sideA = Mathf.Sqrt(sideB * sideB + sideC * sideC - 2f * sideB * sideC * Mathf.Cos(rad));

            return TriangleBySides(centroid, sideA, sideB, sideC, rotationDeg, plane);
        }

        // ---------------- ASA：两角 + 一边 ----------------

        /// <summary>
        /// 任意三角形（ASA：两角 + 一边）。
        /// 已知角 angleA、angleB 和它们夹的边 sideC（即 sideC 对着顶点 c / 角 angleC）。
        /// 第三角 angleC = 180 - angleA - angleB，其余两边由正弦定理算出。
        /// centroid 为重心，默认在 XY 平面，rotationDeg = 0 时边 sideA 水平。
        /// </summary>
        /// <param name="centroid">重心。</param>
        /// <param name="angleA">角 A（度）。</param>
        /// <param name="angleB">角 B（度）。</param>
        /// <param name="sideC">角 A 与角 B 之间的边（即对着角 C 的边）。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) TriangleByASA(Vector3 centroid,
            float angleA, float angleB, float sideC, float rotationDeg = 0, Quaternion plane = default)
        {
            if (angleA <= 0f || angleB <= 0f || angleA + angleB >= 180f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(TriangleByASA)} 的角度非法：{nameof(angleA)}={angleA}, {nameof(angleB)}={angleB}（需 >0 且两者之和 < 180）");

            if (sideC <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(TriangleByASA)} 的边长必须大于 0：{nameof(sideC)}={sideC}");

            var angleC = 180f - angleA - angleB;

            var radA = Mathf.Deg2Rad * angleA;
            var radB = Mathf.Deg2Rad * angleB;
            var radC = Mathf.Deg2Rad * angleC;

            var sinC = Mathf.Sin(radC);
            var sideA = sideC * Mathf.Sin(radA) / sinC;
            var sideB = sideC * Mathf.Sin(radB) / sinC;

            return TriangleBySides(centroid, sideA, sideB, sideC, rotationDeg, plane);
        }

        // ---------------- 直角 ----------------

        /// <summary>
        /// 直角三角形。circumcenter 为斜边中点（外心，因为直角三角形斜边中点到三顶点等距）。
        /// 两直角边 legA、legB 沿平面两轴展开，直角在顶点 b。
        /// 默认在 XY 平面，rotationDeg = 0 时 legA 沿水平方向、legB 沿垂直方向。
        /// </summary>
        /// <param name="circumcenter">外心（斜边中点）。</param>
        /// <param name="legA">直角边 A（沿平面水平方向）。</param>
        /// <param name="legB">直角边 B（沿平面垂直方向）。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static (Vector3 a, Vector3 b, Vector3 c) RightTriangle(Vector3 circumcenter,
            float legA, float legB, float rotationDeg = 0, Quaternion plane = default)
        {
            if (legA <= 0f || legB <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RightTriangle)} 的直角边必须大于 0：{nameof(legA)}={legA}, {nameof(legB)}={legB}");

            // 直角在 b 点。局部坐标：
            //   b = (0, 0)         直角顶点
            //   c = (legA, 0)      沿 legA
            //   a = (0, legB)      沿 legB
            var bLocal = (u: 0f, v: 0f);
            var cLocal = (u: legA, v: 0f);
            var aLocal = (u: 0f, v: legB);

            // 外心 = 斜边 ac 的中点：
            var gx = (aLocal.u + cLocal.u) * 0.5f;
            var gy = (aLocal.v + cLocal.v) * 0.5f;

            var (au, av) = Rotate(aLocal.u - gx, aLocal.v - gy, rotationDeg);
            var (bu, bv) = Rotate(bLocal.u - gx, bLocal.v - gy, rotationDeg);
            var (cu, cv) = Rotate(cLocal.u - gx, cLocal.v - gy, rotationDeg);

            var a = PlanePoint(plane, circumcenter, au, av);
            var b = PlanePoint(plane, circumcenter, bu, bv);
            var c = PlanePoint(plane, circumcenter, cu, cv);

            return (a, b, c);
        }

        // ---------------- 四边形公共 ----------------

        /// <summary>
        /// 把四个局部顶点（已逆时针、以 center 为几何中心）映射到对应平面。
        /// 内部会先求几何中心，再平移到 center、旋转、平面映射。
        /// </summary>
        static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Quad(Vector3 center,
            (float u, float v) p0, (float u, float v) p1, (float u, float v) p2, (float u, float v) p3,
            float rotationDeg, Quaternion plane)
        {
            // 几何中心（顶点平均）：
            var gx = (p0.u + p1.u + p2.u + p3.u) * 0.25f;
            var gy = (p0.v + p1.v + p2.v + p3.v) * 0.25f;

            var (u0, v0) = Rotate(p0.u - gx, p0.v - gy, rotationDeg);
            var (u1, v1) = Rotate(p1.u - gx, p1.v - gy, rotationDeg);
            var (u2, v2) = Rotate(p2.u - gx, p2.v - gy, rotationDeg);
            var (u3, v3) = Rotate(p3.u - gx, p3.v - gy, rotationDeg);

            var a = PlanePoint(plane, center, u0, v0);
            var b = PlanePoint(plane, center, u1, v1);
            var c = PlanePoint(plane, center, u2, v2);
            var d = PlanePoint(plane, center, u3, v3);

            return (a, b, c, d);
        }

        // ---------------- 正方形 ----------------

        /// <summary>
        /// 正方形。center 为几何中心，side 为边长。
        /// 默认在 XY 平面，rotationDeg = 0 时边水平/垂直，顶点从左下角开始逆时针。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Square(Vector3 center, float side,
            float rotationDeg = 0, Quaternion plane = default)
        {
            if (side <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Square)} 的边长必须大于 0：{nameof(side)}={side}");

            var h = side * 0.5f;

            return Quad(center,
                (-h, -h), (h, -h), (h, h), (-h, h),
                rotationDeg, plane);
        }

        // ---------------- 矩形 ----------------

        /// <summary>
        /// 矩形。center 为几何中心，width 水平、height 垂直。
        /// 默认在 XY 平面，rotationDeg = 0 时边水平/垂直，顶点从左下角开始逆时针。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Rectangle(Vector3 center,
            float width, float height, float rotationDeg = 0, Quaternion plane = default)
        {
            if (width <= 0f || height <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Rectangle)} 的宽高必须大于 0：{nameof(width)}={width}, {nameof(height)}={height}");

            var hw = width * 0.5f;
            var hh = height * 0.5f;

            return Quad(center,
                (-hw, -hh), (hw, -hh), (hw, hh), (-hw, hh),
                rotationDeg, plane);
        }

        // ---------------- 平行四边形（shear） ----------------

        /// <summary>
        /// 平行四边形（按 shear：底边水平偏移量）。center 为几何中心。
        /// width 为底边宽，height 为高，shear 为顶边相对底边的水平偏移。
        /// 默认在 XY 平面，rotationDeg = 0 时底边水平，顶点从左下角开始逆时针。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Parallelogram(Vector3 center,
            float width, float height, float shear, float rotationDeg = 0, Quaternion plane = default)
        {
            if (width <= 0f || height <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Parallelogram)} 的宽高必须大于 0：{nameof(width)}={width}, {nameof(height)}={height}");

            var hw = width * 0.5f;
            var hh = height * 0.5f;

            // 底边：(-hw,-hh) → (hw,-hh)
            // 顶边：(-hw+shear, hh) → (hw+shear, hh)
            return Quad(center,
                (-hw, -hh), (hw, -hh), (hw + shear, hh), (-hw + shear, hh),
                rotationDeg, plane);
        }

        /// <summary>
        /// 平行四边形（按倾斜角）。shear = height / tan(angleDeg)。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) ParallelogramByAngle(Vector3 center,
            float width, float height, float angleDeg, float rotationDeg = 0, Quaternion plane = default)
        {
            if (angleDeg is <= 0f or >= 180f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(ParallelogramByAngle)} 的倾斜角必须在 (0, 180) 度之间：{nameof(angleDeg)}={angleDeg}");

            var rad = Mathf.Deg2Rad * angleDeg;
            var shear = height / Mathf.Tan(rad);

            return Parallelogram(center, width, height, shear, rotationDeg, plane);
        }

        // ---------------- 菱形 ----------------

        /// <summary>
        /// 菱形。center 为几何中心，diagA 为水平对角线，diagB 为垂直对角线。
        /// 默认在 XY 平面，rotationDeg = 0 时对角线水平/垂直，顶点从下顶点开始逆时针。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Rhombus(Vector3 center,
            float diagA, float diagB, float rotationDeg = 0, Quaternion plane = default)
        {
            if (diagA <= 0f || diagB <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Rhombus)} 的对角线必须大于 0：{nameof(diagA)}={diagA}, {nameof(diagB)}={diagB}");

            var hx = diagA * 0.5f;
            var hy = diagB * 0.5f;

            // 下、右、上、左，逆时针：
            return Quad(center,
                (0f, -hy), (hx, 0f), (0f, hy), (-hx, 0f),
                rotationDeg, plane);
        }

        // ---------------- 等腰梯形 ----------------

        /// <summary>
        /// 等腰梯形。center 为几何中心，bottomWidth 为下底宽，topWidth 为上底宽，height 为高。
        /// 默认在 XY 平面，rotationDeg = 0 时上下底水平，顶点从左下角开始逆时针。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Trapezoid(Vector3 center,
            float bottomWidth, float topWidth, float height, float rotationDeg = 0, Quaternion plane = default)
        {
            if (bottomWidth <= 0f || topWidth < 0f || height <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Trapezoid)} 的参数非法：{nameof(bottomWidth)}={bottomWidth}, {nameof(topWidth)}={topWidth}, {nameof(height)}={height}");

            var hb = bottomWidth * 0.5f;
            var ht = topWidth * 0.5f;
            var hh = height * 0.5f;

            // 左下、右下、右上、左上，逆时针：
            return Quad(center,
                (-hb, -hh), (hb, -hh), (ht, hh), (-ht, hh),
                rotationDeg, plane);
        }

        // ---------------- 直角梯形 ----------------

        /// <summary>
        /// 直角梯形。center 为几何中心，bottomWidth 为下底宽，topWidth 为上底宽，height 为高。
        /// 默认在 XY 平面，rotationDeg = 0 时上下底水平，直角在左侧。
        /// 顶点从右下角开始逆时针：右下、右上、左上、左下。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) RightTrapezoid(Vector3 center,
            float bottomWidth, float topWidth, float height, float rotationDeg = 0, Quaternion plane = default)
        {
            if (bottomWidth <= 0f || topWidth < 0f || height <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RightTrapezoid)} 的参数非法：{nameof(bottomWidth)}={bottomWidth}, {nameof(topWidth)}={topWidth}, {nameof(height)}={height}");

            var hb = bottomWidth * 0.5f;
            var ht = topWidth * 0.5f;
            var hh = height * 0.5f;

            // 直角在左侧：左上和左下 x 对齐，右侧上边比下边短。
            // 局部坐标（以底边中点为中心）：
            //   左下 = (-hb, -hh)
            //   右下 = ( hb, -hh)
            //   右上 = ( hb,  hh)
            //   左上 = (-hb + topWidth, hh)  → 等价于 (hb - (bottomWidth - topWidth), hh)
            // 为了顶点逆时针，按 左下 → 右下 → 右上 → 左上。
            return Quad(center,
                (-hb, -hh), (hb, -hh), (hb, hh), (-hb + topWidth, hh),
                rotationDeg, plane);
        }

        // ---------------- 风筝形 ----------------

        /// <summary>
        /// 风筝形（Kite）。center 为几何中心，diagA 为水平对角线，diagB 为垂直对角线，
        /// split 为垂直对角线被水平对角线分成的下段比例（0-1）。
        /// 默认在 XY 平面，rotationDeg = 0 时对角线水平/垂直，顶点从下顶点开始逆时针。
        /// </summary>
        public static (Vector3 a, Vector3 b, Vector3 c, Vector3 d) Kite(Vector3 center,
            float diagA, float diagB, float split = 0.5f, float rotationDeg = 0, Quaternion plane = default)
        {
            if (diagA <= 0f || diagB <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Kite)} 的对角线必须大于 0：{nameof(diagA)}={diagA}, {nameof(diagB)}={diagB}");

            if (split is <= 0f or >= 1f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Kite)} 的 split 必须在 (0, 1) 之间：{nameof(split)}={split}");

            var hx = diagA * 0.5f;

            // 垂直对角线被水平对角线分成下段 diagB*split、上段 diagB*(1-split)。
            // 但 Quad 内部会求几何中心并平移到 center，所以这里用「局部坐标」，
            // 上下段长度直接体现形状即可：
            var down = diagB * split;
            var up = diagB * (1f - split);

            // 下、右、上、左，逆时针：
            return Quad(center,
                (0f, -down), (hx, 0f), (0f, up), (-hx, 0f),
                rotationDeg, plane);
        }

        // ============================================================
        // 正多边形
        // ============================================================

        /// <summary>
        /// 正多边形（按外接圆半径）。顶点均匀分布在以外接圆圆心 circumcenter 为中心、
        /// 半径 radius 的圆上。默认在 XY 平面，rotationDeg = 0 时第一个顶点在正上方，逆时针。
        /// </summary>
        /// <param name="circumcenter">外接圆圆心（也是几何中心）。</param>
        /// <param name="radius">外接圆半径。</param>
        /// <param name="sides">边数，至少 3。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static List<Vector3> RegularPolygon(Vector3 circumcenter, float radius, int sides,
            float rotationDeg = 0, Quaternion plane = default)
        {
            if (sides < 3)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RegularPolygon)} 的边数至少为 3：{nameof(sides)}={sides}");

            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RegularPolygon)} 的外接圆半径必须大于 0：{nameof(radius)}={radius}");

            var pts = Pools.SpawnVec3List(sides);
            var step = 360f / sides;

            for (var i = 0; i < sides; i++)
                pts.Add(PointOnCircle(circumcenter, radius, rotationDeg + 90f + i * step, plane));

            return pts;
        }

        /// <summary>
        /// 正多边形（按边长）。外接圆半径 = side / (2·sin(π/n))。
        /// </summary>
        /// <param name="circumcenter">外接圆圆心（也是几何中心）。</param>
        /// <param name="side">边长。</param>
        /// <param name="sides">边数，至少 3。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static List<Vector3> RegularPolygonBySide(Vector3 circumcenter, float side, int sides,
            float rotationDeg = 0, Quaternion plane = default)
        {
            if (sides < 3)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RegularPolygonBySide)} 的边数至少为 3：{nameof(sides)}={sides}");

            if (side <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RegularPolygonBySide)} 的边长必须大于 0：{nameof(side)}={side}");

            var radius = side / (2f * Mathf.Sin(Mathf.PI / sides));

            return RegularPolygon(circumcenter, radius, sides, rotationDeg, plane);
        }

        // ============================================================
        // 正多边形便利重载：五 / 六 / 八边形
        // ============================================================

        /// <summary>正五边形（按外接圆半径）。</summary>
        public static List<Vector3> Pentagon(Vector3 circumcenter, float radius,
            float rotationDeg = 0, Quaternion plane = default)
            => RegularPolygon(circumcenter, radius, 5, rotationDeg, plane);

        /// <summary>正五边形（按边长）。</summary>
        public static List<Vector3> PentagonBySide(Vector3 circumcenter, float side,
            float rotationDeg = 0, Quaternion plane = default)
            => RegularPolygonBySide(circumcenter, side, 5, rotationDeg, plane);

        /// <summary>正六边形（按外接圆半径）。</summary>
        public static List<Vector3> Hexagon(Vector3 circumcenter, float radius,
            float rotationDeg = 0, Quaternion plane = default)
            => RegularPolygon(circumcenter, radius, 6, rotationDeg, plane);

        /// <summary>正六边形（按边长）。</summary>
        public static List<Vector3> HexagonBySide(Vector3 circumcenter, float side,
            float rotationDeg = 0, Quaternion plane = default)
            => RegularPolygonBySide(circumcenter, side, 6, rotationDeg, plane);

        /// <summary>正八边形（按外接圆半径）。</summary>
        public static List<Vector3> Octagon(Vector3 circumcenter, float radius,
            float rotationDeg = 0, Quaternion plane = default)
            => RegularPolygon(circumcenter, radius, 8, rotationDeg, plane);

        /// <summary>正八边形（按边长）。</summary>
        public static List<Vector3> OctagonBySide(Vector3 circumcenter, float side,
            float rotationDeg = 0, Quaternion plane = default)
            => RegularPolygonBySide(circumcenter, side, 8, rotationDeg, plane);

        // ============================================================
        // 星形
        // ============================================================

        /// <summary>
        /// 星形。顶点交替分布在外圆（outerRadius）和内圆（innerRadius）上，共 2·points 个顶点。
        /// 默认在 XY 平面，rotationDeg = 0 时第一个顶点（外圆）在正上方，逆时针。
        /// </summary>
        /// <param name="center">中心（也是几何中心）。</param>
        /// <param name="outerRadius">外圆半径（尖角）。</param>
        /// <param name="innerRadius">内圆半径（凹角）。</param>
        /// <param name="points">角的数量（星形尖角数），至少 2。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static List<Vector3> Star(Vector3 center, float outerRadius, float innerRadius, int points,
            float rotationDeg = 0, Quaternion plane = default)
        {
            if (points < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Star)} 的角数至少为 2：{nameof(points)}={points}");

            if (outerRadius <= 0f || innerRadius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Star)} 的外圆/内圆半径必须大于 0：{nameof(outerRadius)}={outerRadius}, {nameof(innerRadius)}={innerRadius}");

            if (innerRadius >= outerRadius)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Star)} 的内圆半径必须小于外圆半径：{nameof(innerRadius)}={innerRadius}, {nameof(outerRadius)}={outerRadius}");

            var count = points * 2;
            var pts = Pools.SpawnVec3List(count);
            var step = 360f / count;

            for (var i = 0; i < count; i++)
            {
                // 偶数下标在外圆（尖角），奇数下标在内圆（凹角）：
                var r = (i & 1) == 0 ? outerRadius : innerRadius;

                pts.Add(PointOnCircle(center, r, rotationDeg + 90f + i * step, plane));
            }

            return pts;
        }

        /// <summary>
        /// 星形（按尖角角度）。尖角之间的圆心角 = angleDeg，points = 360 / angleDeg，需能整除。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="outerRadius">外圆半径（尖角）。</param>
        /// <param name="innerRadius">内圆半径（凹角）。</param>
        /// <param name="angleDeg">尖角之间的圆心角（度），需能整除 360。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static List<Vector3> StarByAngle(Vector3 center, float outerRadius, float innerRadius, float angleDeg,
            float rotationDeg = 0, Quaternion plane = default)
        {
            if (angleDeg <= 0f || angleDeg >= 360f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(StarByAngle)} 的尖角角度必须在 (0, 360) 度之间：{nameof(angleDeg)}={angleDeg}");

            var points = Mathf.RoundToInt(360f / angleDeg);

            if (points < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(StarByAngle)} 的尖角角度过大，导致角数少于 2：{nameof(angleDeg)}={angleDeg}");

            // 检查是否能整除，避免 angleDeg = 100 这种导致顶点不对齐：
            if (!Mathf.Approximately(360f / points, angleDeg))
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(StarByAngle)} 的尖角角度必须能整除 360：{nameof(angleDeg)}={angleDeg}");

            return Star(center, outerRadius, innerRadius, points, rotationDeg, plane);
        }

        // ============================================================
        // 圆
        // ============================================================

        /// <summary>
        /// 圆（按圆心 + 半径）。默认在 XY 平面，rotationDeg = 0 时起点在正上方，逆时针。
        /// 采样 segments 个点（不含重复的终点），配合 close = true 走一圈。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。</param>
        /// <param name="segments">采样段数，至少 3。默认 36。</param>
        /// <param name="rotationDeg">起点角度。</param>
        /// <param name="clockwise">是否顺时针。默认 false（逆时针）。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] Circle(Vector3 center, float radius, int segments = 36,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            if (segments < 3)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Circle)} 的采样段数至少为 3：{nameof(segments)}={segments}");

            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Circle)} 的半径必须大于 0：{nameof(radius)}={radius}");

            var pts = new Vector3[segments];
            var step = 360f / segments;
            var dir = clockwise ? -1f : 1f;

            for (var i = 0; i < segments; i++)
                pts[i] = PointOnCircle(center, radius, rotationDeg + 90f + i * step * dir, plane);

            return pts;
        }

        /// <summary>
        /// 圆（按圆心 + 直径）。
        /// </summary>
        public static Vector3[] CircleByDiameter(Vector3 center, float diameter, int segments = 36,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            if (diameter <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CircleByDiameter)} 的直径必须大于 0：{nameof(diameter)}={diameter}");

            return Circle(center, diameter * 0.5f, segments, rotationDeg, clockwise, plane);
        }

        /// <summary>
        /// 圆（按直径两端点）。圆心 = (a+b)/2，半径 = |a-b|/2。
        /// 圆所在平面为 XY 平面（通过 a、b 的 z 取平均）。
        /// </summary>
        public static Vector3[] CircleByTwoPoints(Vector3 a, Vector3 b, int segments = 36,
            bool clockwise = false, Quaternion plane = default)
        {
            var center = (a + b) * 0.5f;
            var radius = Vector3.Distance(a, b) * 0.5f;

            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CircleByTwoPoints)} 的两点不能重合");

            return Circle(center, radius, segments, 0f, clockwise, plane);
        }

        /// <summary>
        /// 圆（按三点外接圆）。三点不能共线。
        /// </summary>
        /// <param name="a">点 A。</param>
        /// <param name="b">点 B。</param>
        /// <param name="c">点 C。</param>
        /// <param name="segments">采样段数。</param>
        /// <param name="rotationDeg">起点角度。</param>
        /// <param name="clockwise">是否顺时针。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] CircleByThreePoints(Vector3 a, Vector3 b, Vector3 c, int segments = 36,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            // 三点共线检查（叉积近似为 0）：
            var ab = b - a;
            var ac = c - a;
            var cross = Vector3.Cross(ab, ac).sqrMagnitude;

            if (cross < 1e-10f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CircleByThreePoints)} 三点共线，无法确定圆");

            var (center, radius) = CircleCenterRadius(a, b, c);

            return Circle(center, radius, segments, rotationDeg, clockwise, plane);
        }

        /// <summary>
        /// 圆（按圆心 + 经过一点）。半径 = |through - center|。
        /// </summary>
        public static Vector3[] CircleThroughPoint(Vector3 center, Vector3 through, int segments = 36,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            var radius = Vector3.Distance(center, through);

            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CircleThroughPoint)} 的 through 不能等于 center");

            return Circle(center, radius, segments, rotationDeg, clockwise, plane);
        }

        // ============================================================
        // 弧 / 扇形 / 弓形
        // ============================================================

        /// <summary>
        /// 圆弧。从 startAngleDeg 逆时针到 endAngleDeg。
        /// 若 endAngleDeg &lt; startAngleDeg，则自动 +360（跨 0°）。
        /// 不闭合，配合 close = false 使用。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。</param>
        /// <param name="startAngleDeg">起始角度（度）。</param>
        /// <param name="endAngleDeg">结束角度（度）。</param>
        /// <param name="segments">采样段数，至少 1。</param>
        /// <param name="rotationDeg">额外旋转角度。</param>
        /// <param name="clockwise">是否顺时针。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] Arc(Vector3 center, float radius, float startAngleDeg, float endAngleDeg,
            int segments = 36, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            if (segments < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Arc)} 的采样段数至少为 1：{nameof(segments)}={segments}");

            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Arc)} 的半径必须大于 0：{nameof(radius)}={radius}");

            var sweep = NormalizeSweep(startAngleDeg, endAngleDeg);

            var pts = new Vector3[segments + 1];
            var dir = clockwise ? -1f : 1f;

            for (var i = 0; i <= segments; i++)
            {
                var t = i / (float)segments;
                var ang = rotationDeg + startAngleDeg + sweep * t * dir;

                pts[i] = PointOnCircle(center, radius, ang, plane);
            }

            return pts;
        }

        /// <summary>
        /// 扇形。路径为：圆心 → 弧起点 → 沿弧 → 弧终点 → 回圆心。
        /// 配合 close = false 使用（因为已经手动回到圆心）。
        /// </summary>
        public static Vector3[] Sector(Vector3 center, float radius, float startAngleDeg, float endAngleDeg,
            int segments = 36, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            // 弧 + 圆心。
            var arc = Arc(center, radius, startAngleDeg, endAngleDeg, segments, rotationDeg, clockwise, plane);

            // 路径：圆心 → 弧...
            var pts = new Vector3[arc.Length + 1];
            pts[0] = center;

            for (var i = 0; i < arc.Length; i++)
                pts[i + 1] = arc[i];

            return pts;
        }

        /// <summary>
        /// 弓形。路径为：弧起点 → 沿弧 → 弧终点 → 直线回起点。
        /// 配合 close = false 使用（因为已经手动回到起点）。
        /// </summary>
        public static Vector3[] CircleSegment(Vector3 center, float radius, float startAngleDeg, float endAngleDeg,
            int segments = 36, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            // 弧本身已经包含了起点和终点。
            return Arc(center, radius, startAngleDeg, endAngleDeg, segments, rotationDeg, clockwise, plane);
        }

        // ============================================================
        // 椭圆
        // ============================================================

        /// <summary>
        /// 椭圆。radiusX 沿平面水平方向，radiusY 沿平面垂直方向。
        /// 默认在 XY 平面，rotationDeg = 0 时起点在正上方，逆时针。
        /// </summary>
        public static Vector3[] Ellipse(Vector3 center, float radiusX, float radiusY, int segments = 36,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            if (segments < 3)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Ellipse)} 的采样段数至少为 3：{nameof(segments)}={segments}");

            if (radiusX <= 0f || radiusY <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Ellipse)} 的半径必须大于 0：{nameof(radiusX)}={radiusX}, {nameof(radiusY)}={radiusY}");

            var pts = new Vector3[segments];
            var step = 360f / segments;
            var dir = clockwise ? -1f : 1f;

            for (var i = 0; i < segments; i++)
            {
                var ang = Mathf.Deg2Rad * (rotationDeg + 90f + i * step * dir);
                var u = Mathf.Cos(ang) * radiusX;
                var v = Mathf.Sin(ang) * radiusY;

                pts[i] = PlanePoint(plane, center, u, v);
            }

            return pts;
        }

        // ============================================================
        // 螺旋
        // ============================================================

        /// <summary>
        /// 螺旋线。半径从 startRadius 线性渐变到 endRadius，转 turns 圈。
        /// 默认在 XY 平面，起点在正上方，逆时针。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="startRadius">起始半径。</param>
        /// <param name="endRadius">结束半径。</param>
        /// <param name="turns">圈数，可为小数。</param>
        /// <param name="segmentsPerTurn">每圈采样段数，至少 3。</param>
        /// <param name="rotationDeg">起点角度。</param>
        /// <param name="clockwise">是否顺时针。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] Spiral(Vector3 center, float startRadius, float endRadius, float turns,
            int segmentsPerTurn = 36, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            if (startRadius <= 0f || endRadius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Spiral)} 的半径必须大于 0：{nameof(startRadius)}={startRadius}, {nameof(endRadius)}={endRadius}");

            if (turns <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Spiral)} 的圈数必须大于 0：{nameof(turns)}={turns}");

            if (segmentsPerTurn < 3)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Spiral)} 的每圈采样段数至少为 3：{nameof(segmentsPerTurn)}={segmentsPerTurn}");

            var total = Mathf.CeilToInt(turns * segmentsPerTurn);
            var pts = new Vector3[total + 1];
            var dir = clockwise ? -1f : 1f;

            for (var i = 0; i <= total; i++)
            {
                var t = i / (float)total;
                var ang = Mathf.Deg2Rad * (rotationDeg + 90f + t * turns * 360f * dir);
                var r = Mathf.Lerp(startRadius, endRadius, t);
                var u = Mathf.Cos(ang) * r;
                var v = Mathf.Sin(ang) * r;

                pts[i] = PlanePoint(plane, center, u, v);
            }

            return pts;
        }

        // ============================================================
        // 内部辅助
        // ============================================================

        // 规范化弧的扫过角：若 end < start，自动 +360。
        static float NormalizeSweep(float startAngleDeg, float endAngleDeg)
        {
            var sweep = endAngleDeg - startAngleDeg;

            if (sweep < 0f) sweep += 360f;

            return sweep;
        }

        // 三点外接圆的圆心与半径。
        internal static (Vector3 center, float radius) CircleCenterRadius(Vector3 a, Vector3 b, Vector3 c)
        {
            // 以 a 为原点：
            var ab = b - a;
            var ac = c - a;

            // 外心在 a + s*ab + t*ac，满足到 a、b、c 等距：
            var abLenSq = Vector3.Dot(ab, ab);
            var acLenSq = Vector3.Dot(ac, ac);
            var abac = Vector3.Dot(ab, ac);

            var denom = 2f * (abLenSq * acLenSq - abac * abac);

            if (Mathf.Abs(denom) < 1e-10f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CircleByThreePoints)} 三点共线，无法确定圆");

            var s = (acLenSq * (abLenSq - abac)) / denom;
            var t = (abLenSq * (acLenSq - abac)) / denom;

            var center = a + s * ab + t * ac;
            var radius = Vector3.Distance(center, a);

            return (center, radius);
        }

        // ============================================================
        // 圆角矩形
        // ============================================================

        /// <summary>
        /// 圆角矩形。center 为几何中心，宽 width、高 height，四角半径 cornerRadius。
        /// 默认在 XY 平面，rotationDeg = 0 时边水平/垂直，顶点从右下角圆角起点开始逆时针。
        /// </summary>
        /// <param name="center">几何中心。</param>
        /// <param name="width">宽。</param>
        /// <param name="height">高。</param>
        /// <param name="cornerRadius">圆角半径，最大为 min(width, height) / 2。</param>
        /// <param name="cornerSegments">每个圆角的采样段数，至少 1。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] RoundedRectangle(Vector3 center, float width, float height, float cornerRadius,
            int cornerSegments = 8, float rotationDeg = 0, Quaternion plane = default)
        {
            if (width <= 0f || height <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RoundedRectangle)} 的宽高必须大于 0：{nameof(width)}={width}, {nameof(height)}={height}");

            if (cornerSegments < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(RoundedRectangle)} 的圆角段数至少为 1：{nameof(cornerSegments)}={cornerSegments}");

            var maxR = Mathf.Min(width, height) * 0.5f;
            var r = Mathf.Clamp(cornerRadius, 0f, maxR);

            var hw = width * 0.5f;
            var hh = height * 0.5f;

            // 四个圆角的圆心（局部坐标）：
            // 右下 ( hw - r, -hh + r)
            // 右上 ( hw - r,  hh - r)
            // 左上 (-hw + r,  hh - r)
            // 左下 (-hw + r, -hh + r)
            var corners = new (float cx, float cy, float startDeg)[4]
            {
                (hw - r, -hh + r, -90f), // 右下：从 -90° 开始
                (hw - r, hh - r, 0f), // 右上：从 0° 开始
                (-hw + r, hh - r, 90f), // 左上：从 90° 开始
                (-hw + r, -hh + r, 180f), // 左下：从 180° 开始
            };

            // 每个圆角采样 cornerSegments + 1 个点（含两端），但相邻圆角之间的直线段
            // 由「上一圆角终点 → 下一圆角起点」自然连接，不需要额外采样。
            // 总点数 = 4 * (cornerSegments + 1)。
            var total = 4 * (cornerSegments + 1);
            var pts = new Vector3[total];
            var idx = 0;

            for (var c = 0; c < 4; c++)
            {
                var (cx, cy, startDeg) = corners[c];

                for (var s = 0; s <= cornerSegments; s++)
                {
                    var t = s / (float)cornerSegments;
                    var deg = startDeg + 90f * t;
                    var rad = Mathf.Deg2Rad * deg;

                    var u = cx + Mathf.Cos(rad) * r;
                    var v = cy + Mathf.Sin(rad) * r;

                    // 旋转 + 平面映射：
                    var (ru, rv) = Rotate(u, v, rotationDeg);
                    pts[idx++] = PlanePoint(plane, center, ru, rv);
                }
            }

            return pts;
        }

        // ============================================================
        // Catmull-Rom 样条
        // ============================================================

        /// <summary>
        /// Catmull-Rom 样条。曲线穿过所有给定点，切线自动计算。
        /// 开环时端点用「重复端点」处理；闭环时首尾相接。
        /// </summary>
        /// <param name="points">控制点，至少 2 个。</param>
        /// <param name="segmentsPerSegment">每段采样数，至少 1。默认 16。</param>
        /// <param name="closed">是否闭环。</param>
        /// <param name="tension">张力。默认 0.5（标准 Catmull-Rom）。0 更平，越大越甩。</param>
        public static Vector3[] CatmullRom(IReadOnlyList<Vector3> points, int segmentsPerSegment = 16, bool closed = false,
            float tension = 0.5f)
        {
            if (points == null || points.Count < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CatmullRom)} 至少需要 2 个点");

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CatmullRom)} 每段采样数至少为 1：{nameof(segmentsPerSegment)}={segmentsPerSegment}");

            var n = points.Count;
            var segCount = closed ? n : n - 1;

            var total = segCount * segmentsPerSegment + (closed ? 0 : 1);
            var result = new Vector3[total];

            var idx = 0;

            for (var i = 0; i < segCount; i++)
            {
                var p1 = points[i];
                var p2 = points[(i + 1) % n];

                var p0 = closed ? points[(i - 1 + n) % n] : (i > 0 ? points[i - 1] : points[0]);
                var p3 = closed ? points[(i + 2) % n] : (i + 2 < n ? points[i + 2] : points[n - 1]);

                // 闭环最后一段不采样 t=1，避免和首点重复：
                var last = (closed && i == segCount - 1) ? segmentsPerSegment - 1 : segmentsPerSegment;

                for (var s = 0; s <= last; s++)
                {
                    var t = s / (float)segmentsPerSegment;
                    result[idx++] = CatmullRomPoint(p0, p1, p2, p3, t, tension);
                }
            }

            if (idx < total)
                Array.Resize(ref result, idx);

            return result;
        }

        static Vector3 CatmullRomPoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t, float tension)
        {
            var t2 = t * t;
            var t3 = t2 * t;

            // Hermite 基函数：
            var h00 = 2f * t3 - 3f * t2 + 1f;
            var h10 = t3 - 2f * t2 + t;
            var h01 = -2f * t3 + 3f * t2;
            var h11 = t3 - t2;

            // 切线：
            var m1 = tension * (p2 - p0);
            var m2 = tension * (p3 - p1);

            return h00 * p1 + h10 * m1 + h01 * p2 + h11 * m2;
        }

        // ============================================================
        // 波浪（正弦）
        // ============================================================

        /// <summary>
        /// 正弦波。沿平面水平方向展开 width，垂直方向振幅 amplitude，波数 waves。
        /// 默认在 XY 平面，起点在左端。
        /// </summary>
        /// <param name="center">中心（波的中点）。</param>
        /// <param name="width">水平总宽度。</param>
        /// <param name="amplitude">振幅（峰到中线的距离）。</param>
        /// <param name="waves">波数（完整正弦周期数）。</param>
        /// <param name="segments">采样段数，至少 2。默认 36。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] Wave(Vector3 center, float width, float amplitude, float waves,
            int segments = 36, float rotationDeg = 0, Quaternion plane = default)
        {
            if (width <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Wave)} 的宽度必须大于 0：{nameof(width)}={width}");

            if (waves <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Wave)} 的波数必须大于 0：{nameof(waves)}={waves}");

            if (segments < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Wave)} 的采样段数至少为 2：{nameof(segments)}={segments}");

            var pts = new Vector3[segments + 1];
            var hw = width * 0.5f;

            for (var i = 0; i <= segments; i++)
            {
                var t = i / (float)segments;
                var u = Mathf.Lerp(-hw, hw, t);
                var v = Mathf.Sin(t * waves * Mathf.PI * 2f) * amplitude;

                var (ru, rv) = Rotate(u, v, rotationDeg);
                pts[i] = PlanePoint(plane, center, ru, rv);
            }

            return pts;
        }

        // ============================================================
        // 锯齿（Zigzag）
        // ============================================================

        /// <summary>
        /// 锯齿折线。沿平面水平方向展开 width，垂直方向振幅 amplitude，齿数 teeth。
        /// 默认在 XY 平面，起点在左端。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="width">水平总宽度。</param>
        /// <param name="amplitude">振幅（峰到中线的距离）。</param>
        /// <param name="teeth">齿数（完整上下往复次数）。</param>
        /// <param name="rotationDeg">旋转角度。</param>
        /// <param name="plane">所在平面。</param>
        public static Vector3[] Zigzag(Vector3 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default)
        {
            if (width <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Zigzag)} 的宽度必须大于 0：{nameof(width)}={width}");

            if (teeth < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(Zigzag)} 的齿数至少为 1：{nameof(teeth)}={teeth}");

            // 齿数 teeth：顶点数 = teeth * 2 + 1（左端 + 每齿上下 + 右端）。
            var total = teeth * 2 + 1;
            var pts = new Vector3[total];
            var hw = width * 0.5f;

            for (var i = 0; i < total; i++)
            {
                var t = i / (float)(total - 1);
                var u = Mathf.Lerp(-hw, hw, t);

                // 交替上下：
                var v = (i % 2 == 0) ? 0f : (i % 4 == 1 ? amplitude : -amplitude);

                // 修正：让首尾在中线，中间交替。
                // 更自然的锯齿：偶数点在 +amplitude / -amplitude 交替，首尾在中线。
                // 这里用：i 为奇数时按 (i/2) 奇偶取正负，i 为偶数时取 0（首尾）或交替。
                // 简化：i 为奇数 → 交替正负；i 为偶数且不是首尾 → 0。
                if (i == 0 || i == total - 1) v = 0f;
                else if (i % 2 == 1) v = ((i / 2) % 2 == 0) ? amplitude : -amplitude;
                else v = 0f;

                var (ru, rv) = Rotate(u, v, rotationDeg);
                pts[i] = PlanePoint(plane, center, ru, rv);
            }

            return pts;
        }

#endregion

        // 返回单点，每帧动态处理版：

#region Single

        // ============================================================
        // 圆角描述（私有）
        // ============================================================

        /// <summary>
        /// 圆角描述：圆心 + 起始角度（度）。逆时针。
        /// </summary>
        readonly struct Corner
        {
            public readonly float cx, cy, startDeg;

            public Corner(float cx, float cy, float startDeg)
            {
                this.cx = cx;
                this.cy = cy;
                this.startDeg = startDeg;
            }

            /// <summary>
            /// 圆角上沿逆时针走 t（0-1）处的点。
            /// </summary>
            public (float u, float v) Point(float r, float t)
            {
                var deg = startDeg + 90f * t;
                var rad = Mathf.Deg2Rad * deg;

                return (cx + Mathf.Cos(rad) * r, cy + Mathf.Sin(rad) * r);
            }
        }

        // ============================================================
        // 圆
        // ============================================================

        /// <summary>
        /// 圆上参数 t（0-1）处的点。t 同时是参数和弧长（圆上半径恒定）。
        /// 会检查 radius。
        /// </summary>
        public static Vector3 CircleAt(Vector3 center, float radius, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CircleAt)} 的半径必须大于 0：{nameof(radius)}={radius}");

            return CircleAtImpl(center, radius, t, rotationDeg, clockwise, plane);
        }

        /// <summary>
        /// 圆上参数 t（0-1）处的点（不检查）。
        /// </summary>
        public static Vector3 CircleAtImpl(Vector3 center, float radius, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            var dir = clockwise ? -1f : 1f;
            var deg = rotationDeg + 90f + t * 360f * dir;

            return PointOnCircle(center, radius, deg, plane);
        }

        // ============================================================
        // 弧
        // ============================================================

        /// <summary>
        /// 圆弧上参数 t（0-1）处的点（不检查）。t 在圆上等于弧长。
        /// </summary>
        public static Vector3 ArcAt(Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            var sweep = NormalizeSweep(startAngleDeg, endAngleDeg);
            var dir = clockwise ? -1f : 1f;
            var deg = rotationDeg + startAngleDeg + sweep * t * dir;

            return PointOnCircle(center, radius, deg, plane);
        }

        // ============================================================
        // 扇形（简化：三段等比例）
        // ============================================================

        /// <summary>
        /// 扇形上参数 t（0-1）处的点（不检查）。
        /// 路径：圆心 → 弧起点 → 沿弧 → 弧终点 → 回圆心。
        /// 三段按等比例分配（0~1/3 圆心到弧起点，1/3~2/3 弧，2/3~1 回圆心）。
        /// </summary>
        public static Vector3 SectorAt(Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            const float seg1 = 1f / 3f;
            const float seg2 = 2f / 3f;

            if (t <= seg1)
            {
                var u = t / seg1;
                var start = ArcAt(center, radius, startAngleDeg, endAngleDeg, 0f, rotationDeg, clockwise, plane);

                return Vector3.Lerp(center, start, u);
            }

            if (t <= seg2)
            {
                var u = (t - seg1) / (seg2 - seg1);

                return ArcAt(center, radius, startAngleDeg, endAngleDeg, u, rotationDeg, clockwise, plane);
            }

            var v = (t - seg2) / (1f - seg2);
            var end = ArcAt(center, radius, startAngleDeg, endAngleDeg, 1f, rotationDeg, clockwise, plane);

            return Vector3.Lerp(end, center, v);
        }

        // ============================================================
        // 弓形（简化：弧、弦各 0.5）
        // ============================================================

        /// <summary>
        /// 弓形上参数 t（0-1）处的点（不检查）。
        /// 路径：弧起点 → 沿弧 → 弧终点 → 直线回起点。
        /// 弧段、弦段按 0.5 / 0.5 分配。
        /// </summary>
        public static Vector3 CircleSegmentAt(Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            const float arcRatio = 0.5f;

            if (t <= arcRatio)
            {
                var u = t / arcRatio;

                return ArcAt(center, radius, startAngleDeg, endAngleDeg, u, rotationDeg, clockwise, plane);
            }

            var v = (t - arcRatio) / (1f - arcRatio);

            var arcStart = ArcAt(center, radius, startAngleDeg, endAngleDeg, 0f, rotationDeg, clockwise, plane);
            var arcEnd = ArcAt(center, radius, startAngleDeg, endAngleDeg, 1f, rotationDeg, clockwise, plane);

            return Vector3.Lerp(arcEnd, arcStart, v);
        }

        // ============================================================
        // 椭圆
        // ============================================================

        /// <summary>
        /// 椭圆上参数 t（0-1）处的点（不检查）。t 参数在椭圆上不等于弧长，速度不均匀。
        /// </summary>
        public static Vector3 EllipseAt(Vector3 center, float radiusX, float radiusY, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            var dir = clockwise ? -1f : 1f;
            var ang = Mathf.Deg2Rad * (rotationDeg + 90f + t * 360f * dir);

            var u = Mathf.Cos(ang) * radiusX;
            var v = Mathf.Sin(ang) * radiusY;

            return PlanePoint(plane, center, u, v);
        }

        // ============================================================
        // 螺旋
        // ============================================================

        /// <summary>
        /// 螺旋线上参数 t（0-1）处的点（不检查）。t 参数在螺旋上不等于弧长，速度不均匀。
        /// </summary>
        public static Vector3 SpiralAt(Vector3 center, float startRadius, float endRadius, float turns, float t,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default)
        {
            var dir = clockwise ? -1f : 1f;
            var ang = Mathf.Deg2Rad * (rotationDeg + 90f + t * turns * 360f * dir);
            var r = Mathf.Lerp(startRadius, endRadius, t);

            var u = Mathf.Cos(ang) * r;
            var v = Mathf.Sin(ang) * r;

            return PlanePoint(plane, center, u, v);
        }

        // ============================================================
        // 波浪
        // ============================================================

        /// <summary>
        /// 正弦波上参数 t（0-1）处的点（不检查）。
        /// </summary>
        public static Vector3 WaveAt(Vector3 center, float width, float amplitude, float waves, float t,
            float rotationDeg = 0, Quaternion plane = default)
        {
            var hw = width * 0.5f;
            var u = Mathf.Lerp(-hw, hw, t);
            var v = Mathf.Sin(t * waves * Mathf.PI * 2f) * amplitude;

            var (ru, rv) = Rotate(u, v, rotationDeg);

            return PlanePoint(plane, center, ru, rv);
        }

        // ============================================================
        // 锯齿
        // ============================================================

        /// <summary>
        /// 锯齿上参数 t（0-1）处的点（不检查）。
        /// 首尾在中线，中间交替上下。
        /// </summary>
        public static Vector3 ZigzagAt(Vector3 center, float width, float amplitude, int teeth, float t,
            float rotationDeg = 0, Quaternion plane = default)
        {
            var hw = width * 0.5f;
            var u = Mathf.Lerp(-hw, hw, t);

            // 顶点数 = teeth * 2 + 1，t 映射到 [0, teeth*2]。
            var scaled = t * teeth * 2f;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), teeth * 2 - 1);
            var frac = scaled - seg;

            // 段 0：0 → +amp，段 1：+amp → 0，段 2：0 → -amp，段 3：-amp → 0，循环。
            var fromV = (seg % 2 == 0)
                ? 0f
                : (seg % 4 == 1 ? amplitude : -amplitude);

            var toV = (seg % 2 == 0)
                ? (seg % 4 == 0 ? amplitude : -amplitude)
                : 0f;

            var v = Mathf.Lerp(fromV, toV, frac);

            var (ru, rv) = Rotate(u, v, rotationDeg);

            return PlanePoint(plane, center, ru, rv);
        }

        // ============================================================
        // 圆角矩形（简化：8 段等分）
        // ============================================================

        /// <summary>
        /// 圆角矩形上参数 t（0-1）处的点（不检查）。
        /// 路径 8 段：右下圆角 → 右边 → 右上圆角 → 上边 → 左上圆角 → 左边 → 左下圆角 → 下边。
        /// 8 段按等比例分配。
        /// </summary>
        public static Vector3 RoundedRectangleAt(Vector3 center, float width, float height, float cornerRadius, float t,
            float rotationDeg = 0, Quaternion plane = default)
        {
            var maxR = Mathf.Min(width, height) * 0.5f;
            var r = Mathf.Clamp(cornerRadius, 0f, maxR);

            var hw = width * 0.5f;
            var hh = height * 0.5f;

            // 四个圆角（圆心 + 起始角度）：
            var cRB = new Corner(hw - r, -hh + r, -90f); // 右下
            var cRT = new Corner(hw - r, hh - r, 0f); // 右上
            var cLT = new Corner(-hw + r, hh - r, 90f); // 左上
            var cLB = new Corner(-hw + r, -hh + r, 180f); // 左下

            const float segLen = 1f / 8f;

            var segIdx = Mathf.Min(Mathf.FloorToInt(t / segLen), 7);
            var segT = (t - segIdx * segLen) / segLen;

            var corner = segIdx switch
            {
                0 or 1 => cRB,
                2 or 3 => cRT,
                4 or 5 => cLT,
                _ => cLB,
            };

            float u, v;

            if (segIdx % 2 == 0)
            {
                // 圆角段：
                (u, v) = corner.Point(r, segT);
            }
            else
            {
                // 直线段：从当前圆角终点到下一圆角起点。
                var (endU, endV) = corner.Point(r, 1f);

                var nextCorner = segIdx switch
                {
                    1 => cRT,
                    3 => cLT,
                    5 => cLB,
                    _ => cRB,
                };

                var (nextU, nextV) = nextCorner.Point(r, 0f);

                u = Mathf.Lerp(endU, nextU, segT);
                v = Mathf.Lerp(endV, nextV, segT);
            }

            var (ru, rv) = Rotate(u, v, rotationDeg);

            return PlanePoint(plane, center, ru, rv);
        }

        /// <summary>Catmull-Rom 样条上参数 t（0-1）处的点（Vector3[] 版）。</summary>
        public static Vector3 CatmullRomAt(Vector3[] points, bool closed, float t, float tension)
        {
            var n = points.Length;

            var segCount = closed ? n : n - 1;
            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p1 = points[seg];
            var p2 = points[(seg + 1) % n];
            var p0 = closed ? points[(seg - 1 + n) % n] : (seg > 0 ? points[seg - 1] : points[0]);
            var p3 = closed ? points[(seg + 2) % n] : (seg + 2 < n ? points[seg + 2] : points[n - 1]);

            return CatmullRomPoint(p0, p1, p2, p3, segT, tension);
        }

        /// <summary>Catmull-Rom 样条上参数 t（0-1）处的点（List&lt;Vector3&gt; 版）。</summary>
        public static Vector3 CatmullRomAt(List<Vector3> points, bool closed, float t, float tension)
        {
            var n = points.Count;

            var segCount = closed ? n : n - 1;
            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p1 = points[seg];
            var p2 = points[(seg + 1) % n];
            var p0 = closed ? points[(seg - 1 + n) % n] : (seg > 0 ? points[seg - 1] : points[0]);
            var p3 = closed ? points[(seg + 2) % n] : (seg + 2 < n ? points[seg + 2] : points[n - 1]);

            return CatmullRomPoint(p0, p1, p2, p3, segT, tension);
        }

        /// <summary>Catmull-Rom 样条上参数 t（0-1）处的点（Transform[] 版，取 position）。</summary>
        public static Vector3 CatmullRomAt(Transform[] points, bool closed, float t, float tension)
        {
            var n = points.Length;

            var segCount = closed ? n : n - 1;
            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p1 = points[seg].position;
            var p2 = points[(seg + 1) % n].position;
            var p0 = (closed ? points[(seg - 1 + n) % n] : (seg > 0 ? points[seg - 1] : points[0])).position;
            var p3 = (closed ? points[(seg + 2) % n] : (seg + 2 < n ? points[seg + 2] : points[n - 1])).position;

            return CatmullRomPoint(p0, p1, p2, p3, segT, tension);
        }

        /// <summary>Catmull-Rom 样条上参数 t（0-1）处的点（IReadOnlyList&lt;Vector3&gt; 版）。</summary>
        public static Vector3 CatmullRomAt(IReadOnlyList<Vector3> points, bool closed, float t, float tension)
        {
            var n = points.Count;

            var segCount = closed ? n : n - 1;
            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p1 = points[seg];
            var p2 = points[(seg + 1) % n];
            var p0 = closed ? points[(seg - 1 + n) % n] : (seg > 0 ? points[seg - 1] : points[0]);
            var p3 = closed ? points[(seg + 2) % n] : (seg + 2 < n ? points[seg + 2] : points[n - 1]);

            return CatmullRomPoint(p0, p1, p2, p3, segT, tension);
        }

        /// <summary>Catmull-Rom 样条上参数 t（0-1）处的点（IReadOnlyList&lt;Transform&gt; 版，取 position）。</summary>
        public static Vector3 CatmullRomAt(IReadOnlyList<Transform> points, bool closed, float t, float tension)
        {
            var n = points.Count;

            var segCount = closed ? n : n - 1;
            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p1 = points[seg].position;
            var p2 = points[(seg + 1) % n].position;
            var p0 = (closed ? points[(seg - 1 + n) % n] : (seg > 0 ? points[seg - 1] : points[0])).position;
            var p3 = (closed ? points[(seg + 2) % n] : (seg + 2 < n ? points[seg + 2] : points[n - 1])).position;

            return CatmullRomPoint(p0, p1, p2, p3, segT, tension);
        }

        /// <summary>Catmull-Rom 样条上参数 t（0-1）处的点（List&lt;Transform&gt; 版，取 position）。</summary>
        public static Vector3 CatmullRomAt(List<Transform> points, bool closed, float t, float tension)
        {
            var n = points.Count;

            var segCount = closed ? n : n - 1;
            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p1 = points[seg].position;
            var p2 = points[(seg + 1) % n].position;
            var p0 = (closed ? points[(seg - 1 + n) % n] : (seg > 0 ? points[seg - 1] : points[0])).position;
            var p3 = (closed ? points[(seg + 2) % n] : (seg + 2 < n ? points[seg + 2] : points[n - 1])).position;

            return CatmullRomPoint(p0, p1, p2, p3, segT, tension);
        }
        // ============================================================
        // B-Spline（均匀三次，不穿过）
        // ============================================================

        // ---------------- Vector3[] ----------------

        /// <summary>均匀三次 B-Spline（采样数组，Vector3[]）。</summary>
        public static Vector3[] BSpline(Vector3[] points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Length < 4)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 至少需要 4 个点");

            return BSplineArray(points, segmentsPerSegment, closed);
        }

        /// <summary>B-Spline 上 t（0-1）处的点（Vector3[]，不检查）。</summary>
        public static Vector3 BSplineAt(Vector3[] points, bool closed, float t)
        {
            var n = points.Length;
            var segCount = closed ? n : n - 3;

            if (segCount <= 0) return points[0];

            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p0 = points[GetBSplineIndex(seg, 0, n, closed)];
            var p1 = points[GetBSplineIndex(seg, 1, n, closed)];
            var p2 = points[GetBSplineIndex(seg, 2, n, closed)];
            var p3 = points[GetBSplineIndex(seg, 3, n, closed)];

            return BSplinePoint(p0, p1, p2, p3, segT);
        }

        // ---------------- List<Vector3> ----------------

        /// <summary>均匀三次 B-Spline（采样数组，List&lt;Vector3&gt;）。</summary>
        public static Vector3[] BSpline(List<Vector3> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Count < 4)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 至少需要 4 个点");

            return BSplineList(points, segmentsPerSegment, closed);
        }

        /// <summary>B-Spline 上 t（0-1）处的点（List&lt;Vector3&gt;，不检查）。</summary>
        public static Vector3 BSplineAt(List<Vector3> points, bool closed, float t)
        {
            var n = points.Count;
            var segCount = closed ? n : n - 3;

            if (segCount <= 0) return points[0];

            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p0 = points[GetBSplineIndex(seg, 0, n, closed)];
            var p1 = points[GetBSplineIndex(seg, 1, n, closed)];
            var p2 = points[GetBSplineIndex(seg, 2, n, closed)];
            var p3 = points[GetBSplineIndex(seg, 3, n, closed)];

            return BSplinePoint(p0, p1, p2, p3, segT);
        }

        /// <summary>B-Spline 上 t（0-1）处的点（IReadOnlyList&lt;Vector3&gt;，不检查）。</summary>
        public static Vector3 BSplineAt(IReadOnlyList<Vector3> points, bool closed, float t)
        {
            var n = points.Count;
            var segCount = closed ? n : n - 3;

            if (segCount <= 0) return points[0];

            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p0 = points[GetBSplineIndex(seg, 0, n, closed)];
            var p1 = points[GetBSplineIndex(seg, 1, n, closed)];
            var p2 = points[GetBSplineIndex(seg, 2, n, closed)];
            var p3 = points[GetBSplineIndex(seg, 3, n, closed)];

            return BSplinePoint(p0, p1, p2, p3, segT);
        }

        /// <summary>B-Spline 上 t（0-1）处的点（IReadOnlyList&lt;Transform&gt;，取 position，不检查）。</summary>
        public static Vector3 BSplineAt(IReadOnlyList<Transform> points, bool closed, float t)
        {
            var n = points.Count;
            var segCount = closed ? n : n - 3;

            if (segCount <= 0) return points[0].position;

            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p0 = points[GetBSplineIndex(seg, 0, n, closed)].position;
            var p1 = points[GetBSplineIndex(seg, 1, n, closed)].position;
            var p2 = points[GetBSplineIndex(seg, 2, n, closed)].position;
            var p3 = points[GetBSplineIndex(seg, 3, n, closed)].position;

            return BSplinePoint(p0, p1, p2, p3, segT);
        }
        // ---------------- IEnumerable<Vector3> ----------------

        /// <summary>均匀三次 B-Spline（采样数组，IEnumerable&lt;Vector3&gt;，物化）。</summary>
        public static Vector3[] BSpline(IEnumerable<Vector3> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} {nameof(points)} 不能为 null");

            var arr = points is Vector3[] a ? a : new List<Vector3>(points).ToArray();

            return BSpline(arr, segmentsPerSegment, closed);
        }

        // ---------------- Transform[] ----------------

        /// <summary>均匀三次 B-Spline（采样数组，Transform[]，取 position）。</summary>
        public static Vector3[] BSpline(Transform[] points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Length < 4)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 至少需要 4 个点");

            return BSplineTransformArray(points, segmentsPerSegment, closed);
        }

        /// <summary>B-Spline 上 t（0-1）处的点（Transform[]，不检查）。</summary>
        public static Vector3 BSplineAt(Transform[] points, bool closed, float t)
        {
            var n = points.Length;
            var segCount = closed ? n : n - 3;

            if (segCount <= 0) return points[0].position;

            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p0 = points[GetBSplineIndex(seg, 0, n, closed)].position;
            var p1 = points[GetBSplineIndex(seg, 1, n, closed)].position;
            var p2 = points[GetBSplineIndex(seg, 2, n, closed)].position;
            var p3 = points[GetBSplineIndex(seg, 3, n, closed)].position;

            return BSplinePoint(p0, p1, p2, p3, segT);
        }

        // ---------------- List<Transform> ----------------

        /// <summary>均匀三次 B-Spline（采样数组，List&lt;Transform&gt;，取 position）。</summary>
        public static Vector3[] BSpline(List<Transform> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Count < 4)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 至少需要 4 个点");

            return BSplineTransformList(points, segmentsPerSegment, closed);
        }

        /// <summary>B-Spline 上 t（0-1）处的点（List&lt;Transform&gt;，不检查）。</summary>
        public static Vector3 BSplineAt(List<Transform> points, bool closed, float t)
        {
            var n = points.Count;
            var segCount = closed ? n : n - 3;

            if (segCount <= 0) return points[0].position;

            var scaled = t * segCount;
            var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
            var segT = scaled - seg;

            var p0 = points[GetBSplineIndex(seg, 0, n, closed)].position;
            var p1 = points[GetBSplineIndex(seg, 1, n, closed)].position;
            var p2 = points[GetBSplineIndex(seg, 2, n, closed)].position;
            var p3 = points[GetBSplineIndex(seg, 3, n, closed)].position;

            return BSplinePoint(p0, p1, p2, p3, segT);
        }

        // ---------------- 内部 ----------------

        static Vector3[] BSplineArray(Vector3[] points, int segmentsPerSegment, bool closed)
        {
            var n = points.Length;
            var segCount = closed ? n : n - 3;

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 每段采样数至少为 1");

            if (segCount <= 0)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 控制点不足以构成一段");

            var total = segCount * segmentsPerSegment + (closed ? 0 : 1);
            var result = new Vector3[total];
            var idx = 0;

            for (var i = 0; i < segCount; i++)
            {
                var p0 = points[GetBSplineIndex(i, 0, n, closed)];
                var p1 = points[GetBSplineIndex(i, 1, n, closed)];
                var p2 = points[GetBSplineIndex(i, 2, n, closed)];
                var p3 = points[GetBSplineIndex(i, 3, n, closed)];

                var last = (closed && i == segCount - 1) ? segmentsPerSegment - 1 : segmentsPerSegment;

                for (var s = 0; s <= last; s++)
                {
                    var t = s / (float)segmentsPerSegment;
                    result[idx++] = BSplinePoint(p0, p1, p2, p3, t);
                }
            }

            if (idx < total) Array.Resize(ref result, idx);

            return result;
        }

        static Vector3[] BSplineList(List<Vector3> points, int segmentsPerSegment, bool closed)
        {
            var n = points.Count;
            var segCount = closed ? n : n - 3;

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 每段采样数至少为 1");

            if (segCount <= 0)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 控制点不足以构成一段");

            var total = segCount * segmentsPerSegment + (closed ? 0 : 1);
            var result = new Vector3[total];
            var idx = 0;

            for (var i = 0; i < segCount; i++)
            {
                var p0 = points[GetBSplineIndex(i, 0, n, closed)];
                var p1 = points[GetBSplineIndex(i, 1, n, closed)];
                var p2 = points[GetBSplineIndex(i, 2, n, closed)];
                var p3 = points[GetBSplineIndex(i, 3, n, closed)];

                var last = (closed && i == segCount - 1) ? segmentsPerSegment - 1 : segmentsPerSegment;

                for (var s = 0; s <= last; s++)
                {
                    var t = s / (float)segmentsPerSegment;
                    result[idx++] = BSplinePoint(p0, p1, p2, p3, t);
                }
            }

            if (idx < total) Array.Resize(ref result, idx);

            return result;
        }

        static Vector3[] BSplineTransformArray(Transform[] points, int segmentsPerSegment, bool closed)
        {
            var n = points.Length;
            var segCount = closed ? n : n - 3;

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 每段采样数至少为 1");

            if (segCount <= 0)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 控制点不足以构成一段");

            var total = segCount * segmentsPerSegment + (closed ? 0 : 1);
            var result = new Vector3[total];
            var idx = 0;

            for (var i = 0; i < segCount; i++)
            {
                var p0 = points[GetBSplineIndex(i, 0, n, closed)].position;
                var p1 = points[GetBSplineIndex(i, 1, n, closed)].position;
                var p2 = points[GetBSplineIndex(i, 2, n, closed)].position;
                var p3 = points[GetBSplineIndex(i, 3, n, closed)].position;

                var last = (closed && i == segCount - 1) ? segmentsPerSegment - 1 : segmentsPerSegment;

                for (var s = 0; s <= last; s++)
                {
                    var t = s / (float)segmentsPerSegment;
                    result[idx++] = BSplinePoint(p0, p1, p2, p3, t);
                }
            }

            if (idx < total) Array.Resize(ref result, idx);

            return result;
        }

        static Vector3[] BSplineTransformList(List<Transform> points, int segmentsPerSegment, bool closed)
        {
            var n = points.Count;
            var segCount = closed ? n : n - 3;

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 每段采样数至少为 1");

            if (segCount <= 0)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} 控制点不足以构成一段");

            var total = segCount * segmentsPerSegment + (closed ? 0 : 1);
            var result = new Vector3[total];
            var idx = 0;

            for (var i = 0; i < segCount; i++)
            {
                var p0 = points[GetBSplineIndex(i, 0, n, closed)].position;
                var p1 = points[GetBSplineIndex(i, 1, n, closed)].position;
                var p2 = points[GetBSplineIndex(i, 2, n, closed)].position;
                var p3 = points[GetBSplineIndex(i, 3, n, closed)].position;

                var last = (closed && i == segCount - 1) ? segmentsPerSegment - 1 : segmentsPerSegment;

                for (var s = 0; s <= last; s++)
                {
                    var t = s / (float)segmentsPerSegment;
                    result[idx++] = BSplinePoint(p0, p1, p2, p3, t);
                }
            }

            if (idx < total) Array.Resize(ref result, idx);

            return result;
        }

        static int GetBSplineIndex(int seg, int offset, int n, bool closed)
        {
            var i = seg + offset;

            if (closed) return i % n;

            return Mathf.Clamp(i, 0, n - 1);
        }

        static Vector3 BSplinePoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            var t2 = t * t;
            var t3 = t2 * t;

            var b0 = (1f - 3f * t + 3f * t2 - t3) / 6f;
            var b1 = (4f - 6f * t2 + 3f * t3) / 6f;
            var b2 = (1f + 3f * t + 3f * t2 - 3f * t3) / 6f;
            var b3 = t3 / 6f;

            return b0 * p0 + b1 * p1 + b2 * p2 + b3 * p3;
        }

        /// <summary>均匀三次 B-Spline（采样数组，IEnumerable&lt;Transform&gt;，取 position，物化）。</summary>
        public static Vector3[] BSpline(IEnumerable<Transform> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(BSpline)} {nameof(points)} 不能为 null");

            var list = new List<Transform>(points);
            var arr = new Vector3[list.Count];

            for (var i = 0; i < list.Count; i++)
                arr[i] = list[i].position;

            return BSpline(arr, segmentsPerSegment, closed);
        }

        // ---------------- Vector3[] ----------------

        /// <summary>自然三次样条（采样数组，Vector3[]）。</summary>
        public static Vector3[] CubicSpline(Vector3[] points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Length < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 至少需要 2 个点");

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 每段采样数至少为 1");

            var data = CubicSplineData.Spawn(points, closed);

            try
            {
                return data.GetSamples(segmentsPerSegment);
            }
            finally
            {
                data.Return();
            }
        }
// ---------------- IReadOnlyList<Vector3> ----------------

        /// <summary>自然三次样条（采样数组，IReadOnlyList&lt;Vector3&gt;）。</summary>
        public static Vector3[] CubicSpline(IReadOnlyList<Vector3> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Count < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 至少需要 2 个点");

            if (segmentsPerSegment < 1)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 每段采样数至少为 1");

            var data = CubicSplineData.Spawn(points, closed);

            try
            {
                return data.GetSamples(segmentsPerSegment);
            }
            finally
            {
                data.Return();
            }
        }
        // ---------------- List<Vector3> ----------------

        /// <summary>自然三次样条（采样数组，List&lt;Vector3&gt;，物化）。</summary>
        public static Vector3[] CubicSpline(List<Vector3> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Count < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 至少需要 2 个点");

            return CubicSpline(points.ToArray(), segmentsPerSegment, closed);
        }

        // ---------------- IEnumerable<Vector3> ----------------

        /// <summary>自然三次样条（采样数组，IEnumerable&lt;Vector3&gt;，物化）。</summary>
        public static Vector3[] CubicSpline(IEnumerable<Vector3> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} {nameof(points)} 不能为 null");

            var arr = points is Vector3[] a ? a : new List<Vector3>(points).ToArray();

            return CubicSpline(arr, segmentsPerSegment, closed);
        }

        // ---------------- Transform[] ----------------

        /// <summary>自然三次样条（采样数组，Transform[]，取 position）。</summary>
        public static Vector3[] CubicSpline(Transform[] points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Length < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 至少需要 2 个点");

            var arr = new Vector3[points.Length];

            for (var i = 0; i < points.Length; i++)
                arr[i] = points[i].position;

            return CubicSpline(arr, segmentsPerSegment, closed);
        }

        // ---------------- List<Transform> ----------------

        /// <summary>自然三次样条（采样数组，List&lt;Transform&gt;，取 position）。</summary>
        public static Vector3[] CubicSpline(List<Transform> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null || points.Count < 2)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} 至少需要 2 个点");

            var arr = new Vector3[points.Count];

            for (var i = 0; i < points.Count; i++)
                arr[i] = points[i].position;

            return CubicSpline(arr, segmentsPerSegment, closed);
        }

        // ---------------- IEnumerable<Transform> ----------------

        /// <summary>自然三次样条（采样数组，IEnumerable&lt;Transform&gt;，取 position）。</summary>
        public static Vector3[] CubicSpline(IEnumerable<Transform> points, int segmentsPerSegment = 16, bool closed = false)
        {
            if (points == null)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CubicSpline)} {nameof(points)} 不能为 null");

            var list = new List<Transform>(points);
            var arr = new Vector3[list.Count];

            for (var i = 0; i < list.Count; i++)
                arr[i] = list[i].position;

            return CubicSpline(arr, segmentsPerSegment, closed);
        }

        // ============================================================
        // Cylindrical Spiral
        // ============================================================

        /// <summary>柱面螺旋（3D）。</summary>
        public static Vector3[] CylindricalSpiral(Vector3 center, Vector3 axis, float radius,
            float turns, float height, int segmentsPerTurn = 36,
            float rotationDeg = 0, bool clockwise = false)
        {
            if (axis.sqrMagnitude < 1e-10f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CylindricalSpiral)} {nameof(axis)} 不能为零");

            if (radius <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CylindricalSpiral)} {nameof(radius)} 必须大于 0");

            if (turns <= 0f)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CylindricalSpiral)} {nameof(turns)} 必须大于 0");

            if (segmentsPerTurn < 3)
                throw Log.NewArgumentException($"{nameof(Shape)}.{nameof(CylindricalSpiral)} {nameof(segmentsPerTurn)} 至少为 3");

            var total = Mathf.CeilToInt(turns * segmentsPerTurn);
            var result = new Vector3[total + 1];

            for (var i = 0; i <= total; i++)
            {
                var t = i / (float)total;
                result[i] = CylindricalSpiralAt(center, axis, radius, turns, height, t, rotationDeg, clockwise);
            }

            return result;
        }

        /// <summary>
        /// 柱面螺旋上 t（0-1）处的点（不检查）。
        /// rotationDeg 为绕 axis 的起始角，clockwise 语义：
        /// 从 axis 正方向看向负方向时，是否顺时针。
        /// </summary>
        public static Vector3 CylindricalSpiralAt(Vector3 center, Vector3 axis, float radius,
            float turns, float height, float t,
            float rotationDeg = 0, bool clockwise = false)
        {
            var axisN = axis.normalized;

            // 构造 u、v，使 u × v = axisN：
            var u = Vector3.Cross(Vector3.up, axisN);

            if (u.sqrMagnitude < 1e-6f)
                u = Vector3.Cross(Vector3.right, axisN);
            u.Normalize();

            var v = Vector3.Cross(axisN, u);

            // 旋向：逆时针（clockwise=false）时角度取负，顺时针取正。
            // 这里的方向定义与平面形状的 clockwise 保持一致。
            var dir = clockwise ? 1f : -1f;
            var ang = rotationDeg * Mathf.Deg2Rad + t * turns * Mathf.PI * 2f * dir;

            var radial = Mathf.Cos(ang) * u * radius + Mathf.Sin(ang) * v * radius;
            var axial = t * height * axisN;

            return center + radial + axial;
        }

#endregion

        /// <summary>
        /// 弧长表的采样段数。越大越精确，默认 200。
        /// </summary>
        public const int ArcSamples = 200;
        /// <summary>
        /// 主要用于Cubic Spline 的建表点数默认值：
        /// </summary>
        public const int SplineCap = 16;
    }
}