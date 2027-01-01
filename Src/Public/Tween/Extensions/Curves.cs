using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
        // ============================================================
        // 圆
        // ============================================================

        /// <summary>
        /// 沿圆走一圈（按圆心 + 半径）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。必须大于 0。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <summary>沿圆走一圈（center 静态 Vector3）。</summary>
        public Ani Circle(Vector3 center, float radius, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Circle))
                : CircleAndSet(DummyGetter, default, center, false,
                    radius, rotationDeg, clockwise, plane, local, target, nameof(Circle));

        /// <summary>沿圆走一圈（center 动态 Getter）。</summary>
        public Ani Circle<T>(Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Circle))
                : CircleAndSet(centerGetter, arg, default, true,
                    radius, rotationDeg, clockwise, plane, local, target, nameof(Circle));

        /// <summary>
        /// 沿圆走一圈（按圆心 + 直径）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="diameter">直径。必须大于 0。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani CircleByDiameter(Vector3 center, float diameter, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleByDiameter))
                : CircleByDiameterAndSet(DummyGetter, default, center, false, diameter, rotationDeg, clockwise, plane, local, target);

        /// <summary>沿圆走一圈（按直径，center 动态 Getter）。</summary>
        public Ani CircleByDiameter<T>(Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleByDiameter))
                : CircleByDiameterAndSet(centerGetter, arg, default, true, diameter, rotationDeg, clockwise, plane, local, target);

        /// <summary>
        /// 沿圆走一圈（按直径两端点）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        /// <param name="a">直径端点 A。</param>
        /// <param name="b">直径端点 B。不能与 a 重合。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani CircleByTwoPoints(Vector3 a, Vector3 b,
            bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleByTwoPoints))
                : CircleByTwoPointsAndSet(a, b, clockwise, plane, local, target);

        /// <summary>
        /// 沿圆走一圈（按三点外接圆）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        /// <param name="a">点 A。</param>
        /// <param name="b">点 B。</param>
        /// <param name="c">点 C。三点不能共线。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani CircleByThreePoints(Vector3 a, Vector3 b, Vector3 c, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleByThreePoints))
                : CircleByThreePointsAndSet(a, b, c, rotationDeg, clockwise, plane, local, target);

        /// <summary>
        /// 沿圆走一圈（按圆心 + 经过一点）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="through">圆上经过的点。不能等于 center。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani CircleThroughPoint(Vector3 center, Vector3 through, float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleThroughPoint))
                : CircleThroughPointAndSet(center, through, rotationDeg, clockwise, plane, local, target);

        // ============================================================
        // 弧
        // ============================================================

        /// <summary>
        /// 沿圆弧走一遍（不闭合）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。必须大于 0。</param>
        /// <param name="startAngleDeg">起始角度（度）。</param>
        /// <param name="endAngleDeg">结束角度（度）。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani Arc(Vector3 center, float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Arc))
                : ArcAndSet(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, nameof(Arc));

        /// <summary>沿圆弧走一遍（center 动态 Getter）。</summary>
        public Ani Arc<T>(Getter<T, Vector3> centerGetter, T arg, float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Arc))
                : ArcAndSet(centerGetter, arg, default, true,
                    radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, nameof(Arc));

        // ============================================================
        // 扇形 / 弓形
        // ============================================================

        /// <summary>
        /// 沿扇形走一圈（匀速）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。必须大于 0。</param>
        /// <param name="startAngleDeg">起始角度（度）。</param>
        /// <param name="endAngleDeg">结束角度（度）。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable">
        /// 是否按弧长参数化。
        /// <para/><c>true</c>（默认）：用弧长表把进度映射为「已走弧长占总弧长的比例」，沿曲线移动时<b>速度均匀</b>（单位时间走单位弧长）。
        /// <para/><c>false</c>：进度直接当曲线参数 <c>t</c>，速度可能不均匀（如椭圆长轴附近快、短轴附近慢；样条/螺旋参数域速度不均）。
        /// <para/>代价：<c>true</c> 需建一张 <c>ArcTable</c>（池化复用，<c>arcSamples</c> 控制精度）；<c>false</c> 不建表，省一次建表开销。
        /// </param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <summary>沿扇形路径走一遍（center 静态 Vector3）。</summary>
        public Ani Sector(Vector3 center, float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Sector))
                : SectorAndSet(DummyGetter, default, center, false,
                    radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, nameof(Sector));

        /// <summary>沿扇形路径走一遍（center 动态 Getter）。</summary>
        public Ani Sector<T>(Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Sector))
                : SectorAndSet(centerGetter, arg, default, true,
                    radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, nameof(Sector));

        /// <summary>
        /// 沿弓形走一圈（匀速）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。必须大于 0。</param>
        /// <param name="startAngleDeg">起始角度（度）。</param>
        /// <param name="endAngleDeg">结束角度（度）。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani CircleSegment(Vector3 center, float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleSegment))
                : CircleSegmentAndSet(DummyGetter, default, center, false,
                    radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, nameof(CircleSegment));

        /// <summary>沿弓形路径走一遍（center 动态 Getter）。</summary>
        public Ani CircleSegment<T>(Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CircleSegment))
                : CircleSegmentAndSet(centerGetter, arg, default, true,
                    radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, nameof(CircleSegment)); // ============================================================
        // 椭圆
        // ============================================================

        /// <summary>
        /// 沿椭圆走一圈（匀速）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="radiusX">水平半径。必须大于 0。</param>
        /// <param name="radiusY">垂直半径。必须大于 0。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        /// <summary>沿椭圆走一圈（center 静态 Vector3）。</summary>
        /// <param name="plane">平面旋转。<c>default</c> 表示 XY 平面（由 <c>PlanePoint</c> 统一处理）。</param>
        /// <summary>沿椭圆走一圈（center 静态 Vector3）。</summary>
        public Ani Ellipse(Vector3 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false,
            object target = null)
            => cantCompile ? LogCantCompile(nameof(Ellipse))
                : EllipseAndSet(DummyGetter, default, center, false,
                    radiusX, radiusY, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target);

        /// <summary>沿椭圆走一圈（center 动态 Getter）。</summary>
        public Ani Ellipse<T>(Getter<T, Vector3> centerGetter, T arg, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false,
            object target = null)
            => cantCompile ? LogCantCompile(nameof(Ellipse))
                : EllipseAndSet(centerGetter, arg, default, true,
                    radiusX, radiusY, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target);

        // ============================================================
        // 螺旋
        // ============================================================

        /// <summary>
        /// 沿螺旋线走一遍（匀速，不闭合）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="startRadius">起始半径。必须大于 0。</param>
        /// <param name="endRadius">结束半径。必须大于 0。</param>
        /// <param name="turns">圈数。必须大于 0。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani Spiral(Vector3 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Spiral))
                : SpiralAndSet(DummyGetter, default, center, false,
                    startRadius, endRadius, turns, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target);

        /// <summary>沿螺旋线走一圈（center 动态 Getter）。</summary>
        public Ani Spiral<T>(Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Spiral))
                : SpiralAndSet(centerGetter, arg, default, true,
                    startRadius, endRadius, turns, rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target);

        // ============================================================
        // 波浪
        // ============================================================

        /// <summary>
        /// 沿正弦波走一遍（匀速，不闭合）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="width">水平总宽度。必须大于 0。</param>
        /// <param name="amplitude">振幅。</param>
        /// <param name="waves">波数（完整周期数）。必须大于 0。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani Wave(Vector3 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Wave))
                : WaveAndSet(DummyGetter, default, center, false,
                    width, amplitude, waves, rotationDeg, plane, arcSamples, useArcTable, local, target);

        /// <summary>沿正弦波走一遍（center 动态 Getter）。</summary>
        public Ani Wave<T>(Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Wave))
                : WaveAndSet(centerGetter, arg, default, true,
                    width, amplitude, waves, rotationDeg, plane, arcSamples, useArcTable, local, target);

        // ============================================================
        // 锯齿
        // ============================================================

        /// <summary>
        /// 沿锯齿折线走一遍（匀速，不闭合）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="width">水平总宽度。必须大于 0。</param>
        /// <param name="amplitude">振幅。</param>
        /// <param name="teeth">齿数。至少为 1。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani Zigzag(Vector3 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Zigzag))
                : ZigzagAndSet(DummyGetter, default, center, false,
                    width, amplitude, teeth, rotationDeg, plane, arcSamples, useArcTable, local, target);

        /// <summary>沿锯齿折线走一遍（center 动态 Getter）。</summary>
        public Ani Zigzag<T>(Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(Zigzag))
                : ZigzagAndSet(centerGetter, arg, default, true,
                    width, amplitude, teeth, rotationDeg, plane, arcSamples, useArcTable, local, target);

        // ============================================================
        // 圆角矩形
        // ============================================================

        /// <summary>
        /// 沿圆角矩形走一圈（匀速）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">中心。</param>
        /// <param name="width">宽。必须大于 0。</param>
        /// <param name="height">高。必须大于 0。</param>
        /// <param name="cornerRadius">圆角半径。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="plane">所在平面。默认 XY。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani RoundedRectangle(Vector3 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(RoundedRectangle))
                : RoundedRectangleAndSet(DummyGetter, default, center, false,
                    width, height, cornerRadius, rotationDeg, plane, arcSamples, useArcTable, local, target);

        /// <summary>沿圆角矩形走一圈（center 动态 Getter）。</summary>
        public Ani RoundedRectangle<T>(Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(RoundedRectangle))
                : RoundedRectangleAndSet(centerGetter, arg, default, true,
                    width, height, cornerRadius, rotationDeg, plane, arcSamples, useArcTable, local, target);

        // ============================================================
        // Cylindrical Spiral
        // ============================================================

        /// <summary>
        /// 沿柱面螺旋走一遍（匀速）。
        /// <para/>
        /// target 可传 null / Rigidbody / Rigidbody2D / RectTransform：
        /// null 写 Transform.position，Rigidbody / Rigidbody2D 走 MovePosition，
        /// RectTransform 写 anchoredPosition。
        /// </summary>
        /// <param name="center">底面圆心。</param>
        /// <param name="axis">螺旋轴方向。不能为零向量。</param>
        /// <param name="radius">半径。必须大于 0。</param>
        /// <param name="turns">圈数。必须大于 0。</param>
        /// <param name="height">沿轴总高度。</param>
        /// <param name="rotationDeg">整体旋转角度（度）。默认 0。</param>
        /// <param name="clockwise">是否顺时针。默认 false。</param>
        /// <param name="arcSamples">弧长表采样段数。用于匀速版。默认 200。</param>
        /// <param name="useArcTable"> 是否按弧长参数化：<c>true</c> 匀速（建弧长表，<c>arcSamples</c> 控制精度）；<c>false</c> 按参数 t（非匀速，不建表）。</param>
        /// <param name="local">是否使用局部坐标（localPosition）。默认 false。</param>
        /// <param name="target">移动目标。null / Rigidbody / Rigidbody2D / RectTransform。</param>
        public Ani CylindricalSpiral(Vector3 center, Vector3 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CylindricalSpiral))
                : CylindricalSpiralAndSet(DummyCenterAxisGetter, default, false,
                    center, axis, radius, turns, height, rotationDeg, clockwise, arcSamples, useArcTable, local, target);

        /// <summary>沿柱面螺旋走一圈（center 与 axis 由同一个 Getter 动态返回）。</summary>
        public Ani CylindricalSpiral<T>(Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(CylindricalSpiral))
                : CylindricalSpiralAndSet(caGetter, arg, true,
                    default, default, radius, turns, height, rotationDeg, clockwise, arcSamples, useArcTable, local, target);
    }

    /// <summary>柱面螺旋的中心与轴，一次 Getter 同时返回两者。</summary>
    public readonly struct CenterAxis
    {
        public readonly Vector3 center;
        public readonly Vector3 axis;

        public CenterAxis(Vector3 center, Vector3 axis)
        {
            this.center = center;
            this.axis = axis;
        }
    }

    partial class Tween
    {
// GameObject（静态）
        /// <summary>沿圆走一圈（按圆心 + 半径），并自动播放（OneShot）。</summary>
        public static Ani DOCircle(this GameObject go, Vector3 center, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Circle(center, radius, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿圆走一圈（center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOCircle<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Circle(centerGetter, arg, radius, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCircle(this MonoBehaviour mb, Vector3 center, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircle(center, radius, rotationDeg, clockwise, plane, local, target, time);

        public static Ani DOCircle<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircle(centerGetter, arg, radius, rotationDeg, clockwise, plane, local, target, time);

// Transform
        public static Ani DOCircle(this Transform ts, Vector3 center, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircle(center, radius, rotationDeg, clockwise, plane, local, target, time);

        public static Ani DOCircle<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircle(centerGetter, arg, radius, rotationDeg, clockwise, plane, local, target, time);

// Rigidbody
        public static Ani DOCircle(this Rigidbody rb, Vector3 center, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircle(center, radius, rotationDeg, clockwise, plane, local, rb, time);

        public static Ani DOCircle<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircle(centerGetter, arg, radius, rotationDeg, clockwise, plane, local, rb, time);

// Rigidbody2D
        public static Ani DOCircle(this Rigidbody2D rb, Vector2 center, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircle(center, radius, rotationDeg, clockwise, plane, local, rb, time);

        public static Ani DOCircle<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircle(centerGetter, arg, radius, rotationDeg, clockwise, plane, local, rb, time);

// RectTransform
        public static Ani DOCircle(this RectTransform rts, Vector2 center, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircle(center, radius, rotationDeg, clockwise, plane, local, rts, time);

        public static Ani DOCircle<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg, float radius,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircle(centerGetter, arg, radius, rotationDeg, clockwise, plane, local, rts, time);

// GameObject
        /// <summary>沿圆走一圈（按直径），并自动播放（OneShot）。</summary>
        public static Ani DOCircleByDiameter(this GameObject go, Vector3 center, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

        /// <summary>沿圆走一圈（按直径，center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOCircleByDiameter<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleByDiameter(centerGetter, arg, diameter, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCircleByDiameter(this MonoBehaviour mb, Vector3 center, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, target, time);

        public static Ani DOCircleByDiameter<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleByDiameter(centerGetter, arg, diameter, rotationDeg, clockwise, plane, local, target, time);

// Transform
        public static Ani DOCircleByDiameter(this Transform ts, Vector3 center, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, target, time);

        public static Ani DOCircleByDiameter<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleByDiameter(centerGetter, arg, diameter, rotationDeg, clockwise, plane, local, target, time);

// Rigidbody
        public static Ani DOCircleByDiameter(this Rigidbody rb, Vector3 center, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, rb, time);

        public static Ani DOCircleByDiameter<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleByDiameter(centerGetter, arg, diameter, rotationDeg, clockwise, plane, local, rb, time);

// Rigidbody2D
        public static Ani DOCircleByDiameter(this Rigidbody2D rb, Vector2 center, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, rb, time);

        public static Ani DOCircleByDiameter<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleByDiameter(centerGetter, arg, diameter, rotationDeg, clockwise, plane, local, rb, time);

// RectTransform
        public static Ani DOCircleByDiameter(this RectTransform rts, Vector2 center, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircleByDiameter(center, diameter, rotationDeg, clockwise, plane, local, rts, time);

        public static Ani DOCircleByDiameter<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg, float diameter,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircleByDiameter(centerGetter, arg, diameter, rotationDeg, clockwise, plane, local, rts, time);

// GameObject
        /// <summary>沿圆走一圈（按直径两端点），并自动播放（OneShot）。</summary>
        public static Ani DOCircleByTwoPoints(this GameObject go, Vector3 a, Vector3 b,
            bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleByTwoPoints(a, b, clockwise, plane, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCircleByTwoPoints(this MonoBehaviour mb, Vector3 a, Vector3 b,
            bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleByTwoPoints(a, b, clockwise, plane, local, target, time);

// Transform
        public static Ani DOCircleByTwoPoints(this Transform ts, Vector3 a, Vector3 b,
            bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleByTwoPoints(a, b, clockwise, plane, local, target, time);

// Rigidbody
        public static Ani DOCircleByTwoPoints(this Rigidbody rb, Vector3 a, Vector3 b,
            bool clockwise = false, Quaternion plane = default, bool local = false, float time = 1)
            => rb.gameObject.DOCircleByTwoPoints(a, b, clockwise, plane, local, rb, time);

// Rigidbody2D
        public static Ani DOCircleByTwoPoints(this Rigidbody2D rb, Vector2 a, Vector2 b,
            bool clockwise = false, Quaternion plane = default, bool local = false, float time = 1)
            => rb.gameObject.DOCircleByTwoPoints(a, b, clockwise, plane, local, rb, time);

// RectTransform
        public static Ani DOCircleByTwoPoints(this RectTransform rts, Vector2 a, Vector2 b,
            bool clockwise = false, Quaternion plane = default, bool local = false, float time = 1)
            => rts.gameObject.DOCircleByTwoPoints(a, b, clockwise, plane, local, rts, time);

// GameObject
        /// <summary>沿圆走一圈（按三点外接圆），并自动播放（OneShot）。</summary>
        public static Ani DOCircleByThreePoints(this GameObject go, Vector3 a, Vector3 b, Vector3 c,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleByThreePoints(a, b, c, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCircleByThreePoints(this MonoBehaviour mb, Vector3 a, Vector3 b, Vector3 c,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleByThreePoints(a, b, c, rotationDeg, clockwise, plane, local, target, time);

// Transform
        public static Ani DOCircleByThreePoints(this Transform ts, Vector3 a, Vector3 b, Vector3 c,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleByThreePoints(a, b, c, rotationDeg, clockwise, plane, local, target, time);

// Rigidbody
        public static Ani DOCircleByThreePoints(this Rigidbody rb, Vector3 a, Vector3 b, Vector3 c,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleByThreePoints(a, b, c, rotationDeg, clockwise, plane, local, rb, time);

// Rigidbody2D
        public static Ani DOCircleByThreePoints(this Rigidbody2D rb, Vector2 a, Vector2 b, Vector2 c,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleByThreePoints(a, b, c, rotationDeg, clockwise, plane, local, rb, time);

// RectTransform
        public static Ani DOCircleByThreePoints(this RectTransform rts, Vector2 a, Vector2 b, Vector2 c,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircleByThreePoints(a, b, c, rotationDeg, clockwise, plane, local, rts, time);

// GameObject
        /// <summary>沿圆走一圈（按圆心 + 经过一点），并自动播放（OneShot）。</summary>
        public static Ani DOCircleThroughPoint(this GameObject go, Vector3 center, Vector3 through,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCircleThroughPoint(this MonoBehaviour mb, Vector3 center, Vector3 through,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, target, time);

// Transform
        public static Ani DOCircleThroughPoint(this Transform ts, Vector3 center, Vector3 through,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, target, time);

// Rigidbody
        public static Ani DOCircleThroughPoint(this Rigidbody rb, Vector3 center, Vector3 through,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, rb, time);

// Rigidbody2D
        public static Ani DOCircleThroughPoint(this Rigidbody2D rb, Vector2 center, Vector2 through,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, rb, time);

// RectTransform
        public static Ani DOCircleThroughPoint(this RectTransform rts, Vector2 center, Vector2 through,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircleThroughPoint(center, through, rotationDeg, clockwise, plane, local, rts, time);

// GameObject（静态）
        /// <summary>沿圆弧走一遍（不闭合），并自动播放（OneShot）。</summary>
        public static Ani DOArc(this GameObject go, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Arc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿圆弧走一遍（不闭合，center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOArc<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Arc(centerGetter, arg, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOArc(this MonoBehaviour mb, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOArc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, time);

        public static Ani DOArc<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOArc(centerGetter, arg, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, time);

// Transform
        public static Ani DOArc(this Transform ts, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOArc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, time);

        public static Ani DOArc<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOArc(centerGetter, arg, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, time);

// Rigidbody
        public static Ani DOArc(this Rigidbody rb, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOArc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, rb, time);

        public static Ani DOArc<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOArc(centerGetter, arg, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, rb, time);

// Rigidbody2D
        public static Ani DOArc(this Rigidbody2D rb, Vector2 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOArc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, rb, time);

        public static Ani DOArc<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rb.gameObject.DOArc(centerGetter, arg, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, rb, time);

// RectTransform
        public static Ani DOArc(this RectTransform rts, Vector2 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOArc(center, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, rts, time);

        public static Ani DOArc<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            bool local = false, float time = 1)
            => rts.gameObject.DOArc(centerGetter, arg, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, rts, time);

// GameObject（静态）
        /// <summary>沿扇形路径走一遍，并自动播放（OneShot）。</summary>
        public static Ani DOSector(this GameObject go, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Sector(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿扇形路径走一遍（center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOSector<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Sector(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOSector(this MonoBehaviour mb, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOSector(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOSector<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOSector(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOSector(this Transform ts, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOSector(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOSector<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOSector(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOSector(this Rigidbody rb, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSector(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOSector<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSector(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOSector(this Rigidbody2D rb, Vector2 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSector(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOSector<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSector(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOSector(this RectTransform rts, Vector2 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOSector(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DOSector<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOSector(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿弓形路径走一遍，并自动播放（OneShot）。</summary>
        public static Ani DOCircleSegment(this GameObject go, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleSegment(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿弓形路径走一遍（center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOCircleSegment<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CircleSegment(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCircleSegment(this MonoBehaviour mb, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleSegment(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOCircleSegment<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCircleSegment(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOCircleSegment(this Transform ts, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleSegment(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOCircleSegment<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCircleSegment(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOCircleSegment(this Rigidbody rb, Vector3 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleSegment(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOCircleSegment<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleSegment(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOCircleSegment(this Rigidbody2D rb, Vector2 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleSegment(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOCircleSegment<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCircleSegment(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOCircleSegment(this RectTransform rts, Vector2 center, float radius,
            float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircleSegment(center, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DOCircleSegment<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOCircleSegment(centerGetter, arg, radius, startAngleDeg, endAngleDeg,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿椭圆走一圈，并自动播放（OneShot）。</summary>
        public static Ani DOEllipse(this GameObject go, Vector3 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Ellipse(center, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿椭圆走一圈（center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOEllipse<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Ellipse(centerGetter, arg, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOEllipse(this MonoBehaviour mb, Vector3 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOEllipse(center, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOEllipse<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOEllipse(centerGetter, arg, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOEllipse(this Transform ts, Vector3 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOEllipse(center, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOEllipse<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOEllipse(centerGetter, arg, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOEllipse(this Rigidbody rb, Vector3 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOEllipse(center, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOEllipse<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOEllipse(centerGetter, arg, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOEllipse(this Rigidbody2D rb, Vector2 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOEllipse(center, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOEllipse<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOEllipse(centerGetter, arg, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOEllipse(this RectTransform rts, Vector2 center, float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOEllipse(center, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DOEllipse<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float radiusX, float radiusY,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOEllipse(centerGetter, arg, radiusX, radiusY,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿螺旋线走一遍（不闭合），并自动播放（OneShot）。</summary>
        public static Ani DOSpiral(this GameObject go, Vector3 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Spiral(center, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿螺旋线走一遍（不闭合，center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOSpiral<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Spiral(centerGetter, arg, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOSpiral(this MonoBehaviour mb, Vector3 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOSpiral(center, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOSpiral<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOSpiral(centerGetter, arg, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOSpiral(this Transform ts, Vector3 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOSpiral(center, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOSpiral<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOSpiral(centerGetter, arg, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOSpiral(this Rigidbody rb, Vector3 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSpiral(center, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOSpiral<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSpiral(centerGetter, arg, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOSpiral(this Rigidbody2D rb, Vector2 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSpiral(center, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOSpiral<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOSpiral(centerGetter, arg, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOSpiral(this RectTransform rts, Vector2 center, float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOSpiral(center, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DOSpiral<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float startRadius, float endRadius, float turns,
            float rotationDeg = 0, bool clockwise = false, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOSpiral(centerGetter, arg, startRadius, endRadius, turns,
                rotationDeg, clockwise, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿正弦波走一遍（不闭合），并自动播放（OneShot）。</summary>
        public static Ani DOWave(this GameObject go, Vector3 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Wave(center, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿正弦波走一遍（不闭合，center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOWave<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Wave(centerGetter, arg, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOWave(this MonoBehaviour mb, Vector3 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOWave(center, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOWave<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOWave(centerGetter, arg, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOWave(this Transform ts, Vector3 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOWave(center, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOWave<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOWave(centerGetter, arg, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOWave(this Rigidbody rb, Vector3 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOWave(center, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOWave<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOWave(centerGetter, arg, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOWave(this Rigidbody2D rb, Vector2 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOWave(center, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOWave<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOWave(centerGetter, arg, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOWave(this RectTransform rts, Vector2 center, float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOWave(center, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DOWave<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, float waves,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOWave(centerGetter, arg, width, amplitude, waves,
                rotationDeg, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿锯齿折线走一遍（不闭合），并自动播放（OneShot）。</summary>
        public static Ani DOZigzag(this GameObject go, Vector3 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Zigzag(center, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿锯齿折线走一遍（不闭合，center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DOZigzag<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).Zigzag(centerGetter, arg, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOZigzag(this MonoBehaviour mb, Vector3 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOZigzag(center, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOZigzag<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOZigzag(centerGetter, arg, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOZigzag(this Transform ts, Vector3 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOZigzag(center, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DOZigzag<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOZigzag(centerGetter, arg, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOZigzag(this Rigidbody rb, Vector3 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOZigzag(center, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOZigzag<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOZigzag(centerGetter, arg, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOZigzag(this Rigidbody2D rb, Vector2 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOZigzag(center, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DOZigzag<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOZigzag(centerGetter, arg, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOZigzag(this RectTransform rts, Vector2 center, float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOZigzag(center, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DOZigzag<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float width, float amplitude, int teeth,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOZigzag(centerGetter, arg, width, amplitude, teeth,
                rotationDeg, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿圆角矩形走一圈，并自动播放（OneShot）。</summary>
        public static Ani DORoundedRectangle(this GameObject go, Vector3 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).RoundedRectangle(center, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿圆角矩形走一圈（center 动态 Getter），并自动播放（OneShot）。</summary>
        public static Ani DORoundedRectangle<T>(this GameObject go, Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).RoundedRectangle(centerGetter, arg, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DORoundedRectangle(this MonoBehaviour mb, Vector3 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DORoundedRectangle(center, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DORoundedRectangle<T>(this MonoBehaviour mb, Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DORoundedRectangle(centerGetter, arg, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DORoundedRectangle(this Transform ts, Vector3 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DORoundedRectangle(center, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

        public static Ani DORoundedRectangle<T>(this Transform ts, Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DORoundedRectangle(centerGetter, arg, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DORoundedRectangle(this Rigidbody rb, Vector3 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DORoundedRectangle(center, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DORoundedRectangle<T>(this Rigidbody rb, Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DORoundedRectangle(centerGetter, arg, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DORoundedRectangle(this Rigidbody2D rb, Vector2 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DORoundedRectangle(center, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

        public static Ani DORoundedRectangle<T>(this Rigidbody2D rb, Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DORoundedRectangle(centerGetter, arg, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DORoundedRectangle(this RectTransform rts, Vector2 center, float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DORoundedRectangle(center, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, rts, time);

        public static Ani DORoundedRectangle<T>(this RectTransform rts, Getter<T, Vector3> centerGetter, T arg,
            float width, float height, float cornerRadius,
            float rotationDeg = 0, Quaternion plane = default,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DORoundedRectangle(centerGetter, arg, width, height, cornerRadius,
                rotationDeg, plane, arcSamples, useArcTable, local, rts, time);

// GameObject（静态）
        /// <summary>沿柱面螺旋走一遍，并自动播放（OneShot）。</summary>
        public static Ani DOCylindricalSpiral(this GameObject go,
            Vector3 center, Vector3 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CylindricalSpiral(center, axis, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, target).PlayTweenLike();

// GameObject（动态）
        /// <summary>沿柱面螺旋走一遍（center 与 axis 由同一个 Getter 动态返回），并自动播放（OneShot）。</summary>
        public static Ani DOCylindricalSpiral<T>(this GameObject go,
            Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => Ani.TweenSet(time, go).CylindricalSpiral(caGetter, arg, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, target).PlayTweenLike();

// MonoBehaviour
        public static Ani DOCylindricalSpiral(this MonoBehaviour mb,
            Vector3 center, Vector3 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCylindricalSpiral(center, axis, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, target, time);

        public static Ani DOCylindricalSpiral<T>(this MonoBehaviour mb,
            Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => mb.gameObject.DOCylindricalSpiral(caGetter, arg, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, target, time);

// Transform
        public static Ani DOCylindricalSpiral(this Transform ts,
            Vector3 center, Vector3 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCylindricalSpiral(center, axis, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, target, time);

        public static Ani DOCylindricalSpiral<T>(this Transform ts,
            Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, object target = null, float time = 1)
            => ts.gameObject.DOCylindricalSpiral(caGetter, arg, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, target, time);

// Rigidbody
        public static Ani DOCylindricalSpiral(this Rigidbody rb,
            Vector3 center, Vector3 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCylindricalSpiral(center, axis, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, rb, time);

        public static Ani DOCylindricalSpiral<T>(this Rigidbody rb,
            Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCylindricalSpiral(caGetter, arg, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, rb, time);

// Rigidbody2D
        public static Ani DOCylindricalSpiral(this Rigidbody2D rb,
            Vector2 center, Vector2 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCylindricalSpiral(center, axis, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, rb, time);

        public static Ani DOCylindricalSpiral<T>(this Rigidbody2D rb,
            Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rb.gameObject.DOCylindricalSpiral(caGetter, arg, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, rb, time);

// RectTransform
        public static Ani DOCylindricalSpiral(this RectTransform rts,
            Vector2 center, Vector2 axis, float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOCylindricalSpiral(center, axis, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, rts, time);

        public static Ani DOCylindricalSpiral<T>(this RectTransform rts,
            Getter<T, CenterAxis> caGetter, T arg,
            float radius, float turns, float height,
            float rotationDeg = 0, bool clockwise = false,
            int arcSamples = Shape.ArcSamples, bool useArcTable = false,
            bool local = false, float time = 1)
            => rts.gameObject.DOCylindricalSpiral(caGetter, arg, radius, turns, height,
                rotationDeg, clockwise, arcSamples, useArcTable, local, rts, time);
    }
}