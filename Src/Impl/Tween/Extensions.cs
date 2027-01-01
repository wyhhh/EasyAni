#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
#if EASYANI_TMP
using TMPro;
#endif
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;
using Shape = EasyAniLib.Shape;
using Slider = UnityEngine.UI.Slider;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Common

        // 专门只在编辑器中生效的Name：
        // 编译选项需要自己确定：
        Ani EditorName(string name)
        {
#if UNITY_EDITOR
            // 注意只有在tween才设置这个，因为不是tween可能有多个阶段/tween
            // 那么只叫它就不准确了：
            if (isTween) core.name = $"*{name}";
#endif
            return this;
        }

        /* Custom Lite: */
        Ani CustomLite(LiteApply apply, object arg, string method) => CustomLiteAndSet(LiteCb.From(apply, arg, method));

        /* Float: */
        Ani CustomFloatSetter(float from, float to, Setter<float> setter, object arg, string method) =>
            CustomFloatAndSet(from, to).Setter(SetterCb<float>.From(setter, arg, method));

        Ani Custom01Setter(Setter<float> setter, object arg, string method) =>
            CustomFloatSetter(0, 1, setter, arg, method);

        Ani CustomFloatSetter(Getter<float> from, Getter<float> to, Setter<float> setter,
            object fromArg, object toArg, object setterArg, string method) => CustomTypeGetter(TweenType.CustomFloat,
                GetterCb<float>.From(from, fromArg, method), GetterCb<float>.From(to, toArg, method))
            .Setter(SetterCb<float>.From(setter, setterArg, method));

        /* Int: */
        Ani CustomIntSetter(int from, int to, Setter<int> setter, object arg, string method) =>
            CustomIntAndSet(from, to).Setter(SetterCb<int>.From(setter, arg, method));

        /* Vec2: */
        Ani CustomVec2Setter(Vector2 from, Vector2 to, Setter<Vector2> setter, object setterArg, string method) =>
            CustomVec2AndSet(from, to).Setter(SetterCb<Vector2>.From(setter, setterArg, method));

        /* Vec3: */
        Ani CustomVec3Setter(Vector3 from, Vector3 to, Setter<Vector3> setter, object arg, string method) =>
            CustomVec3AndSet(from, to).Setter(SetterCb<Vector3>.From(setter, arg, method));

        Ani CustomVec3Setter<T>(Vector3 from, Vector3 to, Setter<Vector3, T> setter, T arg, string method) =>
            CustomVec3AndSet(from, to).Setter(SetterCb<Vector3>.From(setter, arg, method));

        /* Vec4: */
        Ani CustomVec4Setter(Vector4 from, Vector4 to, Setter<Vector4> setter, object arg, string method) =>
            CustomVec4AndSet(from, to).Setter(SetterCb<Vector4>.From(setter, arg, method));

        /* Quat: */
        Ani CustomQuatSetter(Quaternion from, Quaternion to, Setter<Quaternion> setter, object arg, string method) =>
            CustomQuatAndSet(from, to).Setter(SetterCb<Quaternion>.From(setter, arg, method));

        Ani CustomQuatSetter(Getter<Quaternion> from, Getter<Quaternion> to, Setter<Quaternion> setter,
            object fromArg, object toArg, object setterArg, string method) =>
            CustomTypeGetter(TweenType.CustomQuat, GetterCb<Quaternion>.From(from, fromArg, method), GetterCb<Quaternion>.From(to, toArg, method))
                .Setter(SetterCb<Quaternion>.From(setter, setterArg, method));

        /* Color: */
        Ani CustomColorSetter(Color from, Color to, Setter<Color> setter, object arg, string method) =>
            CustomColorAndSet(from, to).Setter(SetterCb<Color>.From(setter, arg, method));

        /* Rect: */
        Ani CustomRectSetter(Rect from, Rect to, Setter<Rect> setter, object arg, string method) =>
            CustomRectAndSet(from, to).Setter(SetterCb<Rect>.From(setter, arg, method));

        // 给定target，然后设定对应位置：
        static void SetPosition(object target, Transform ts, Vector3 pos, bool local)
        {
            switch (target)
            {
                case Rigidbody rb: rb.MovePosition(pos); break;
                case Rigidbody2D rb: rb.MovePosition(pos); break;
                case RectTransform rts: rts.anchoredPosition = pos; break;
                default:
                    if (local) ts.localPosition = pos;
                    else ts.position = pos;
                    break;
            }
        }

        void CheckGoAndSetFixed(object target, string tween)
        {
            switch (target)
            {
                // 如果是rb的，需要设置fixed：
                case Rigidbody:
                case Rigidbody2D: Fixed(); break;
                case RectTransform:
                    break;
                // 最后再就是ts，检查go：
                default:
                    if (core.go == null) throw NewGoNotFoundException(name, tween);

                    break;
            }
        }

#endregion

#region Shapes

        internal Ani SetReturnCtx(Ctx ctx) => OnReturn(static c => c.arg.Return(), ctx);

        // ============================================================
        // 圆
        // ============================================================

        Ani CircleAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float radius,
            float rotationDeg, bool clockwise, Quaternion plane, bool local, object target, string method)
        {
            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Circle)} 时 {nameof(radius)} 必须大于 0：{radius}");

            // 在有 target 下需要检查：
            CheckGoAndSetFixed(target, nameof(Circle));

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Circle), nameof(centerGetter));

            // 我们先创建下 ctx，不使用内部的 ctx，因为可能和用户产生冲突：
            var ctx = (useGetter ? Ctx.Spawn(this).O2(centerGetter).O3(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(radius, rotationDeg).B1(clockwise)
                .Q1(plane).B2(local).B4(useGetter)
                .O1(target);

            return Custom01Setter(static c =>
            {
                // 然后把参数拼接出来：
                var ctx = (Ctx)c.arg;

                var (radius, rotationDeg, clockwise, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.b1, ctx.q1, ctx.b2, ctx.o1);

                var center = ctx.b4
                    ? ((Getter<T, Vector3>)ctx.o2)(new(c.ani, (T)ctx.o3))
                    : ctx.v1;

                var pos = Shape.CircleAtImpl(center, radius, c.val, rotationDeg, clockwise, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, method).SetReturnCtx(ctx).EditorName(nameof(Circle));
        }

        Ani CircleByDiameterAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float diameter,
            float rotationDeg, bool clockwise, Quaternion plane, bool local, object target)
        {
            if (diameter <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(CircleByDiameter)} 时 {nameof(diameter)} 必须大于 0：{diameter}");

            return CircleAndSet(centerGetter, arg, center, useGetter,
                    diameter * 0.5f, rotationDeg, clockwise, plane, local, target, nameof(CircleByDiameter))
                .EditorName(nameof(CircleByDiameter));
        }

        Ani CircleByTwoPointsAndSet(Vector3 a, Vector3 b,
            bool clockwise, Quaternion plane, bool local, object target)
        {
            var radius = Vector3.Distance(a, b) * 0.5f;

            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(CircleByTwoPoints)} 时两点不能重合");

            return CircleAndSet(DummyGetter, default, (a + b) * 0.5f, false,
                    radius, 0f, clockwise, plane, local, target, nameof(CircleByTwoPoints))
                .EditorName(nameof(CircleByTwoPoints));
        }

        Ani CircleByThreePointsAndSet(Vector3 a, Vector3 b, Vector3 c,
            float rotationDeg, bool clockwise, Quaternion plane, bool local, object target)
        {
            var (center, radius) = Shape.CircleCenterRadius(a, b, c);

            return CircleAndSet(DummyGetter, default, center, false,
                    radius, rotationDeg, clockwise, plane, local, target, nameof(CircleByThreePoints))
                .EditorName(nameof(CircleByThreePoints));
        }

        Ani CircleThroughPointAndSet(Vector3 center, Vector3 through,
            float rotationDeg, bool clockwise, Quaternion plane, bool local, object target)
        {
            var radius = Vector3.Distance(center, through);

            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(CircleThroughPoint)} 时 {nameof(through)} 不能等于 {nameof(center)}");

            return CircleAndSet(DummyGetter, default, center, false,
                    radius, rotationDeg, clockwise, plane, local, target, nameof(CircleThroughPoint))
                .EditorName(nameof(CircleThroughPoint));
        }

        Ani ArcAndSet(Vector3 center, float radius, float startAngleDeg, float endAngleDeg, float rotationDeg, bool clockwise, Quaternion plane, bool local, object target, string method) =>
            ArcAndSet(DummyGetter, default, center, false, radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target, method);

        Ani ArcAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg, bool clockwise, Quaternion plane, bool local, object target, string method)
        {
            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Arc)} 时 {nameof(radius)} 必须大于 0：{radius}");

            CheckGoAndSetFixed(target, nameof(Arc));

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Arc), nameof(centerGetter));

            var ctx = (useGetter ? Ctx.Spawn(this).O2(centerGetter).O3(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(radius, startAngleDeg, endAngleDeg, rotationDeg).B1(clockwise)
                .Q1(plane).B2(local).B4(useGetter)
                .O1(target);

            return Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;

                var (radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.b1, ctx.q1, ctx.b2, ctx.o1);

                var center = ctx.b4
                    ? ((Getter<T, Vector3>)ctx.o2)(new(c.ani, (T)ctx.o3))
                    : ctx.v1;

                var pos = Shape.ArcAt(center, radius, startAngleDeg, endAngleDeg, c.val, rotationDeg, clockwise, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, method).SetReturnCtx(ctx).EditorName(nameof(Arc));
        }
// ============================================================
// 扇形
// ============================================================

        Ani SectorAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg, bool clockwise, Quaternion plane,
            int arcSamples, bool useArcTable, bool local, object target, string method)
        {
            CheckGoAndSetFixed(target, nameof(Sector));

            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Sector)} 时 {nameof(radius)} 必须大于 0：{radius}");

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Sector), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                // 建表只算弧长，center 在 Distance 里被抵消，故传 zero；tuple 不含 center。
                table = ArcTable.Spawn(static (t, args) => Shape.SectorAt(Vector3.zero,
                        args.radius, args.startAngleDeg, args.endAngleDeg, t, args.rotationDeg, args.clockwise, args.plane),
                    (radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane), arcSamples);

            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(radius, startAngleDeg, endAngleDeg, rotationDeg)
                .B1(clockwise).Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.b1, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter
                    ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.SectorAt(center, radius, startAngleDeg, endAngleDeg, t, rotationDeg, clockwise, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, method);

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(Sector));
        }

        Ani CircleSegmentAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float radius, float startAngleDeg, float endAngleDeg,
            float rotationDeg, bool clockwise, Quaternion plane,
            int arcSamples, bool useArcTable, bool local, object target, string method)
        {
            CheckGoAndSetFixed(target, nameof(CircleSegment));

            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(CircleSegment)} 时 {nameof(radius)} 必须大于 0：{radius}");

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(CircleSegment), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                // 建表只算弧长，center 在 Distance 里被抵消，故传 zero；tuple 不含 center。
                table = ArcTable.Spawn(static (t, args) => Shape.CircleSegmentAt(Vector3.zero,
                        args.radius, args.startAngleDeg, args.endAngleDeg, t, args.rotationDeg, args.clockwise, args.plane),
                    (radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane), arcSamples);

            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(radius, startAngleDeg, endAngleDeg, rotationDeg)
                .B1(clockwise).Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (radius, startAngleDeg, endAngleDeg, rotationDeg, clockwise, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.b1, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter
                    ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.CircleSegmentAt(center, radius, startAngleDeg, endAngleDeg, t, rotationDeg, clockwise, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, method);

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(CircleSegment));
        }

// ============================================================
// 椭圆
// ============================================================
        /// <summary>静态空 Getter：静态 Vector3 版用它占位，不会被调用（useStaticCenter = true 时走 ctx.v1）。</summary>
#if UNITY_7000_0_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly Getter<Unit, Vector3> DummyGetter = static _ => default;

        Ani EllipseAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float radiusX, float radiusY, float rotationDeg, bool clockwise, Quaternion plane,
            int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(Ellipse));

            if (radiusX <= 0f || radiusY <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Ellipse)} 时 {nameof(radiusX)} / {nameof(radiusY)} 必须大于 0：{radiusX}, {radiusY}");

            // 动态 Getter 时检查 getter 非 null；静态 Unit 时不检查：
            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Ellipse), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                table = ArcTable.Spawn(static (t, args) => Shape.EllipseAt(Vector3.zero, args.radiusX, args.radiusY,
                        t, args.rotationDeg, args.clockwise, args.plane),
                    (radiusX, radiusY, rotationDeg, clockwise, plane), arcSamples);

            // 先设置不同的：
            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(radiusX, radiusY, rotationDeg)
                .B1(clockwise).Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (radiusX, radiusY, rotationDeg, clockwise, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.b1, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.EllipseAt(center, radiusX, radiusY, t, rotationDeg, clockwise, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(Ellipse));

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(Ellipse));
        }

// ============================================================
// 螺旋
// ============================================================

        Ani SpiralAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float startRadius, float endRadius, float turns,
            float rotationDeg, bool clockwise, Quaternion plane,
            int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(Spiral));

            if (startRadius <= 0f || endRadius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Spiral)} 时 {nameof(startRadius)} / {nameof(endRadius)} 必须大于 0：{startRadius}, {endRadius}");

            if (turns <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Spiral)} 时 {nameof(turns)} 必须大于 0：{turns}");

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Spiral), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                table = ArcTable.Spawn(static (t, args) => Shape.SpiralAt(Vector3.zero, args.startRadius, args.endRadius,
                        args.turns, t, args.rotationDeg, args.clockwise, args.plane),
                    (startRadius, endRadius, turns, rotationDeg, clockwise, plane), arcSamples);

            // 先设置不同的：
            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(startRadius, endRadius, turns, rotationDeg)
                .B1(clockwise).Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (startRadius, endRadius, turns, rotationDeg, clockwise, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.b1, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.SpiralAt(center, startRadius, endRadius, turns, t, rotationDeg, clockwise, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(Spiral));

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(Spiral));
        }
// ============================================================
// 波浪
// ============================================================

        Ani WaveAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float width, float amplitude, float waves,
            float rotationDeg, Quaternion plane, int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(Wave));

            if (width <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Wave)} 时 {nameof(width)} 必须大于 0：{width}");

            if (waves <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Wave)} 时 {nameof(waves)} 必须大于 0：{waves}");

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Wave), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                // 建表只算弧长，center 在 Distance 里被抵消，故传 zero；tuple 不含 center。
                table = ArcTable.Spawn(static (t, args) => Shape.WaveAt(Vector3.zero, args.width, args.amplitude,
                        args.waves, t, args.rotationDeg, args.plane),
                    (width, amplitude, waves, rotationDeg, plane), arcSamples);

            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(width, amplitude, waves, rotationDeg)
                .Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (width, amplitude, waves, rotationDeg, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.WaveAt(center, width, amplitude, waves, t, rotationDeg, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(Wave));

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(Wave));
        }
// ============================================================
// 锯齿
// ============================================================

        Ani ZigzagAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float width, float amplitude, int teeth,
            float rotationDeg, Quaternion plane, int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(Zigzag));

            if (width <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Zigzag)} 时 {nameof(width)} 必须大于 0：{width}");

            if (teeth < 1)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Zigzag)} 时 {nameof(teeth)} 至少为 1：{teeth}");

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(Zigzag), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                // 建表只算弧长，center 在 Distance 里被抵消，故传 zero；tuple 不含 center。
                table = ArcTable.Spawn(static (t, args) => Shape.ZigzagAt(Vector3.zero, args.width, args.amplitude,
                        args.teeth, t, args.rotationDeg, args.plane),
                    (width, amplitude, teeth, rotationDeg, plane), arcSamples);

            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(width, amplitude, rotationDeg)
                .I1(teeth)
                .Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (width, amplitude, teeth, rotationDeg, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.i1, ctx.f3, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.ZigzagAt(center, width, amplitude, teeth, t, rotationDeg, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(Zigzag));

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(Zigzag));
        }
// ============================================================
// 圆角矩形
// ============================================================

        Ani RoundedRectangleAndSet<T>(Getter<T, Vector3> centerGetter, T arg, Vector3 center, bool useGetter,
            float width, float height, float cornerRadius,
            float rotationDeg, Quaternion plane, int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(RoundedRectangle));

            if (width <= 0f || height <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(RoundedRectangle)} 时 {nameof(width)} / {nameof(height)} 必须大于 0：{width}, {height}");

            if (useGetter)
                CheckArgNotNull(centerGetter, nameof(RoundedRectangle), nameof(centerGetter));

            ArcTable table = null;

            if (useArcTable)
                // 建表只算弧长，center 在 Distance 里被抵消，故传 zero；tuple 不含 center。
                table = ArcTable.Spawn(static (t, args) => Shape.RoundedRectangleAt(Vector3.zero, args.width,
                        args.height, args.cornerRadius, t, args.rotationDeg, args.plane),
                    (width, height, cornerRadius, rotationDeg, plane), arcSamples);

            var ctx = (useGetter ? Ctx.Spawn(this).O1(centerGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center))
                .F(width, height, cornerRadius, rotationDeg)
                .Q1(plane).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (width, height, cornerRadius, rotationDeg, plane, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.q1, ctx.b2, ctx.o3);

                var center = useGetter ? ((Getter<T, Vector3>)ctx.o1)(new(c.ani, (T)ctx.o2))
                    : ctx.v1;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.RoundedRectangleAt(center, width, height, cornerRadius, t, rotationDeg, plane);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(RoundedRectangle));

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(RoundedRectangle));
        }
// ============================================================
// 柱面螺旋
// ============================================================

        // 哑 Getter（静态重载占位，useGetter=false 时不读）：
#if UNITY_7000_0_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly Getter<Unit, CenterAxis> DummyCenterAxisGetter = static _ => default;

        Ani CylindricalSpiralAndSet<T>(Getter<T, CenterAxis> caGetter, T arg, bool useGetter,
            Vector3 center, Vector3 axis,
            float radius, float turns, float height,
            float rotationDeg, bool clockwise, int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(CylindricalSpiral));

            if (useGetter)
                CheckArgNotNull(caGetter, nameof(CylindricalSpiral), nameof(caGetter));
            else if (axis.sqrMagnitude < 1e-10f)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CylindricalSpiral)} {nameof(axis)} 不能为零");

            if (radius <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CylindricalSpiral)} {nameof(radius)} 必须 > 0");

            if (turns <= 0f)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CylindricalSpiral)} {nameof(turns)} 必须 > 0");

            // TODO: 动态 axis 时弧长表基于「创建时那一刻的 axis」，运行时 axis 变化会导致表与曲线失配，
            //       匀速性不保证。后续测试确认是否需要禁止该组合（useGetter && useArcTable）或改语义。
            // if (useArcTable && useGetter)
            //     throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(CylindricalSpiral)} 时使用动态 Getter，不支持 {nameof(useArcTable)} = true，请改用静态 axis 或设 {nameof(useArcTable)} = false");

            ArcTable table = null;

            if (useArcTable)
            {
                // 建表需要真实 axis；静态用形参，动态先调一次 getter 取参考轴。
                var buildAxis = useGetter
                    ? caGetter(new(this, arg)).axis
                    : axis;

                if (buildAxis.sqrMagnitude < 1e-10f)
                    throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CylindricalSpiral)} 建表时取到的 {nameof(axis)} 为零，无法建弧长表");

                // center 与弧长无关，传 zero；axis 参与形状，必须是真实值。
                table = ArcTable.Spawn(static (t, args) => Shape.CylindricalSpiralAt(Vector3.zero, args.buildAxis,
                        args.radius, args.turns, args.height, t, args.rotationDeg, args.clockwise),
                    (buildAxis, radius, turns, height, rotationDeg, clockwise), arcSamples);
            }

            var ctx = (useGetter ? Ctx.Spawn(this).O1(caGetter).O2(arg)
                    : Ctx.Spawn(this).V1(center).V2(axis))
                .F(radius, turns, height, rotationDeg)
                .B1(clockwise).B2(local).B3(useArcTable).B4(useGetter)
                .O3(target).O4(table);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o4;
                var useArcTable = ctx.b3;
                var useGetter = ctx.b4;

                var (radius, turns, height, rotationDeg, clockwise, local, target) =
                    (ctx.f1, ctx.f2, ctx.f3, ctx.f4, ctx.b1, ctx.b2, ctx.o3);

                Vector3 center, axis;

                if (useGetter)
                {
                    var ca = ((Getter<T, CenterAxis>)ctx.o1)(new(c.ani, (T)ctx.o2));
                    center = ca.center;
                    axis = ca.axis;
                }
                else
                {
                    center = ctx.v1;
                    axis = ctx.v2;
                }

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.CylindricalSpiralAt(center, axis, radius, turns, height, t, rotationDeg, clockwise);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(CylindricalSpiral));

            return OnReturn(static c =>
            {
                ((ArcTable)c.arg.o4)?.Return();
                c.arg.Return();
            }, ctx).EditorName(nameof(CylindricalSpiral));
        }

#endregion

#region Splines

        // ============================================================
        // Cubic Spline
        // ============================================================
        Ani CubicSplineAndSet<T>(T points, bool closed, int arcSamples,
            bool useArcTable, bool local, object target) where T : IEnumerable<Vector3>
        {
            CheckGoAndSetFixed(target, nameof(CubicSpline));

            if (points == null)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CubicSpline)} {nameof(points)} 不能为 null");

            // 轻量预检：能拿 Count 的直接判断（不装箱/不走 switch）
            if (points is IReadOnlyCollection<Vector3> { Count: < 2 })
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CubicSpline)} 至少 2 个点");

            var data = CubicSplineData.Spawn(points, closed);

            // 兜底：纯 IEnumerable 预检拿不到 Count，Spawn 后确认点数
            if (data.SegmentCount < 1 && data.PointCount < 2)
            {
                data.Return();
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CubicSpline)} 至少 2 个点");
            }

            return CubicSplineAndSetCore(data, arcSamples, useArcTable, local, target, null);
        }

        Ani CubicSplineTsAndSet<T>(T points, bool closed, int arcSamples,
            bool useArcTable, bool local, object target) where T : IEnumerable<Transform>
        {
            CheckGoAndSetFixed(target, nameof(CubicSpline));

            if (points == null)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CubicSpline)} {nameof(points)} 不能为 null");

            var list = Pools.SpawnVec3ListFrom(points, static ts => ts.position);

            // 至少 2 个点（list 已是快照，可直接判断）
            if (list.Count < 2)
            {
                Pools.ReturnVec3List(list);
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CubicSpline)} 至少 2 个点");
            }

            // list 实现 IReadOnlyList<Vector3>，走 Vector3 版；toReturn = list 由 Core 归还
            return CubicSplineAndSetCore(CubicSplineData.Spawn(list, closed), arcSamples, useArcTable, local, target, list);
        }

        // 共用核心：data 已 Spawn，负责建表 + ctx + setter + 归还
        Ani CubicSplineAndSetCore(CubicSplineData data, int arcSamples,
            bool useArcTable, bool local, object target, List<Vector3> toReturn)
        {
            ArcTable table = null;

            if (useArcTable)
                table = ArcTable.Spawn(static (t, d) => d.At(t), data, arcSamples);

            var ctx = Ctx.Spawn(this).O1(target).O2(table).O3(data).B2(local).B3(useArcTable).O4(toReturn);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var data = (CubicSplineData)ctx.o3;
                var table = (ArcTable)ctx.o2;
                var useArcTable = ctx.b3;
                var target = ctx.o1;
                var local = ctx.b2;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = data.At(t);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(CubicSpline));

            return OnReturn(static c =>
            {
                var ctx = c.arg;
                ((ArcTable)ctx.o2)?.Return();
                ((CubicSplineData)ctx.o3).Return();

                // 如果不为null，那么需要回收
                if (ctx.o4 != null)
                    Pools.ReturnVec3List((List<Vector3>)ctx.o4);

                ctx.Return();
            }, ctx).EditorName(nameof(CubicSpline));
        }

// ============================================================
// B-Spline
// ============================================================

        Ani BSplineAndSet<I>(I points, bool closed, int arcSamples,
            bool useArcTable, bool local, object target) where I : IEnumerable<Vector3>
        {
            CheckGoAndSetFixed(target, nameof(BSpline));

            if (points == null)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(BSpline)} {nameof(points)} 不能为 null");

            // IReadOnlyList 直通（数组/List），不物化、不池化
            if (Utils.IsRef<I>() && points is IReadOnlyList<Vector3> rol)
            {
                if (rol.Count < 4)
                    throw Log.NewArgumentException($"Ani \"{name}\" {nameof(BSpline)} 至少 4 个点");

                return BSplineAndSetCore(rol, closed, arcSamples, useArcTable, local, target, null);
            }

            // 纯 IEnumerable：用 Vec3List 物化，ctx.o4 持有并归还
            var list = Pools.SpawnVec3ListFrom(points);

            if (list.Count < 4)
            {
                Pools.ReturnVec3List(list);
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(BSpline)} 至少 4 个点");
            }

            return BSplineAndSetCore(list, closed, arcSamples, useArcTable, local, target, list);
        }

        Ani BSplineTsAndSet<T>(T points, bool closed, int arcSamples,
            bool useArcTable, bool local, object target) where T : IEnumerable<Transform>
        {
            CheckGoAndSetFixed(target, nameof(BSpline));

            if (points == null)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(BSpline)} {nameof(points)} 不能为 null");

            var list = Pools.SpawnVec3ListFrom(points, static ts => ts.position);

            if (list.Count < 4)
            {
                Pools.ReturnVec3List(list);
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(BSpline)} 至少 4 个点");
            }

            return BSplineAndSetCore(list, closed, arcSamples, useArcTable, local, target, list);
        }

        // 共用核心：points 是 IReadOnlyList（List / 数组 / 池化 List），toReturn 非 null 时归还
        Ani BSplineAndSetCore(IReadOnlyList<Vector3> points, bool closed, int arcSamples,
            bool useArcTable, bool local, object target, List<Vector3> toReturn)
        {
            ArcTable table = null;

            if (useArcTable)
                table = ArcTable.Spawn(static (t, args) => Shape.BSplineAt(args.points, args.closed, t),
                    (points, closed), arcSamples);

            var ctx = Ctx.Spawn(this).O1(target).O2(table).O3(points).B1(closed).B2(local).B3(useArcTable).O4(toReturn);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o2;
                var points = (IReadOnlyList<Vector3>)ctx.o3;
                var closed = ctx.b1;
                var useArcTable = ctx.b3;
                var target = ctx.o1;
                var local = ctx.b2;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.BSplineAt(points, closed, t);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(BSpline));

            return OnReturn(static c =>
            {
                var ctx = c.arg;
                ((ArcTable)ctx.o2)?.Return();

                if (ctx.o4 != null)
                    Pools.ReturnVec3List((List<Vector3>)ctx.o4);

                ctx.Return();
            }, ctx).EditorName(nameof(BSpline));
        }

        // ============================================================
        // Bezier
        // ============================================================
        Ani BezierAndSet(BezierSO curve, int arcSamples, bool useArcTable, bool local, object target)
        {
            CheckGoAndSetFixed(target, nameof(Bezier));

            if (curve == null)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Bezier)} 时 {nameof(curve)} 不能为 null");

            if (curve.points == null || curve.points.Count < 2)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(Bezier)} 时曲线至少需要 2 个点");

            // 表归 SO 所有，命中缓存直接复用，不重复建；Ani 不归还
            var table = useArcTable ? curve.GetOrBuildArcTable(arcSamples) : null;

            var ctx = Ctx.Spawn(this).O1(target).O2(curve).O3(table).B2(local);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var curve = (BezierSO)ctx.o2;
                var table = (ArcTable)ctx.o3;
                var target = ctx.o1;
                var local = ctx.b2;

                var pos = table != null
                    ? curve.Eval(table.TAtDistance(c.val))
                    : curve.Eval(c.val);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(Bezier));

            // 表归 SO，不归还；只归还 ctx
            return OnReturn(static c => c.arg.Return(), ctx).EditorName(nameof(Bezier));
        }
        // ============================================================
        // Catmull-Rom（匀速，六个集合版）
        // ============================================================

        // ============================================================
        // Catmull-Rom
        // ============================================================

        Ani CatmullRomAndSet<T>(T points, bool closed, int arcSamples,
            float tension, bool useArcTable, bool local, object target) where T : IEnumerable<Vector3>
        {
            CheckGoAndSetFixed(target, nameof(CatmullRom));

            if (points == null)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CatmullRom)} {nameof(points)} 不能为 null");

            // IReadOnlyList 直通（数组 / List），不物化、不池化
            if (points is IReadOnlyList<Vector3> rol)
            {
                if (rol.Count < 2)
                    throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CatmullRom)} 至少 2 个点");

                return CatmullRomAndSetCore(rol, closed, arcSamples, tension, useArcTable, local, target, null);
            }

            // 纯 IEnumerable：用 Vec3List 物化，ctx.o4 持有并归还
            var list = Pools.SpawnVec3ListFrom(points);

            if (list.Count < 2)
            {
                Pools.ReturnVec3List(list);
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CatmullRom)} 至少 2 个点");
            }

            return CatmullRomAndSetCore(list, closed, arcSamples, tension, useArcTable, local, target, list);
        }

        Ani CatmullRomTsAndSet<T>(T points, bool closed, int arcSamples,
            float tension, bool useArcTable, bool local, object target) where T : IEnumerable<Transform>
        {
            CheckGoAndSetFixed(target, nameof(CatmullRom));

            if (points == null)
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CatmullRom)} {nameof(points)} 不能为 null");

            var list = Pools.SpawnVec3ListFrom(points, static ts => ts.position);

            if (list.Count < 2)
            {
                Pools.ReturnVec3List(list);
                throw Log.NewArgumentException($"Ani \"{name}\" {nameof(CatmullRom)} 至少 2 个点");
            }

            return CatmullRomAndSetCore(list, closed, arcSamples, tension, useArcTable, local, target, list);
        }

// 共用核心：points 是 IReadOnlyList（List / 数组 / 池化 List），toReturn 非 null 时归还
        Ani CatmullRomAndSetCore(IReadOnlyList<Vector3> points, bool closed, int arcSamples,
            float tension, bool useArcTable, bool local, object target, List<Vector3> toReturn)
        {
            ArcTable table = null;

            if (useArcTable)
                table = ArcTable.Spawn(static (t, args) => Shape.CatmullRomAt(args.points, args.closed, t, args.tension),
                    (points, closed, tension), arcSamples);

            var ctx = Ctx.Spawn(this).O1(target).O2(table).O3(points).O4(toReturn)
                .F1(tension).B1(closed).B2(local).B3(useArcTable);

            Custom01Setter(static c =>
            {
                var ctx = (Ctx)c.arg;
                var table = (ArcTable)ctx.o2;
                var points = (IReadOnlyList<Vector3>)ctx.o3;
                var tension = ctx.f1;
                var closed = ctx.b1;
                var useArcTable = ctx.b3;
                var target = ctx.o1;
                var local = ctx.b2;

                var t = useArcTable ? table.TAtDistance(c.val) : c.val;
                var pos = Shape.CatmullRomAt(points, closed, t, tension);

                SetPosition(target, c.ani.ts, pos, local);
            }, ctx, nameof(CatmullRom));

            return OnReturn(static c =>
            {
                var ctx = c.arg;
                ((ArcTable)ctx.o2)?.Return();

                if (ctx.o4 != null)
                    Pools.ReturnVec3List((List<Vector3>)ctx.o4);

                ctx.Return();
            }, ctx).EditorName(nameof(CatmullRom));
        }

#endregion

#region Rigidbody2D

        Ani LookAtAngleAndSet(Rigidbody2D rb, Vector2 towards)
        {
            CheckArgNotNull(rb, nameof(LookAtAngle), nameof(rb));

            var dir = towards - rb.position;
            var fromAngle = rb.rotation;

            // 方向几乎为零，不转
            if (dir.sqrMagnitude < 0.0001f) return this;

            var toAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            // 最短弧：避免 -170 → 170 走 340 度
            var toAngleShortest = fromAngle + Mathf.DeltaAngle(fromAngle, toAngle);

            return CustomFloatSetter(fromAngle, toAngleShortest,
                    static c => ((Rigidbody2D)c.arg).MoveRotation(c.val), rb, nameof(LookAtAngle))
                .Fixed().EditorName(nameof(LookAtAngle));
        }

        Ani LookAtAngleDynamicAndSet(Rigidbody2D rb, Vector2 towards)
        {
            CheckArgNotNull(rb, nameof(LookAtAngleDynamic), nameof(rb));

            var ctx = Ctx.Spawn(this).O1(rb).V2_1(towards);

            return CustomFloatSetter(static c => ((Rigidbody2D)c.arg).rotation,
                    static c =>
                    {
                        var arg = (Ctx)c.arg;
                        var (rb, towards) = ((Rigidbody2D)arg.o1, arg.v2_1);

                        var dir = towards - rb.position;
                        if (dir.sqrMagnitude < 0.0001f) return rb.rotation;

                        var to = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                        return rb.rotation + Mathf.DeltaAngle(rb.rotation, to); // 最短弧
                    },
                    static c => ((Rigidbody2D)c.arg).MoveRotation(c.val), rb, ctx, rb, nameof(LookAtAngleDynamic))
                .SetReturnCtx(ctx).EditorName(nameof(LookAtAngleDynamic));
        }

        Ani RotateAndSet(Rigidbody2D rb, float from, float to)
        {
            CheckArgNotNull(rb, nameof(Rotation), nameof(rb));

            return CustomFloatSetter(from, to, static c => ((Rigidbody2D)c.arg).MoveRotation(c.val), rb,
                nameof(Rotate)).Fixed().EditorName(nameof(Rotation));
        }

        Ani MoveAndSet(Rigidbody2D rb, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rb, nameof(Move), nameof(rb));

            return Rb2DMove(rb, from, to, nameof(Move)).EditorName(nameof(Move));
        }

        Ani Rb2DMove(Rigidbody2D rb, Vector2 from, Vector2 to, string method) =>
            CustomVec2Setter(from, to, static c => ((Rigidbody2D)c.arg).MovePosition(c.val), rb, method).Fixed();

#endregion

#region Transform

        Ani MoveAxisAndSet(LocalAxis axis, float distance, bool local)
        {
            CheckGo(nameof(MoveAxis));

            var ctx = Ctx.Spawn(this).Bt1((byte)axis).F1(distance).B1(local);

            return CustomVec3((Getter<Vector3>)(static c => ((Ctx)c.arg).b1 ? c.ani.ts.localPosition : c.ani.ts.position),
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (ts, axis, local, distance) = (c.ani.ts, (LocalAxis)ctx.bt1, ctx.b1, ctx.f1);
                        var dir = GetLocalAxis(ts, axis);
                        var from = local ? ts.localPosition : ts.position;

                        return from + dir * distance;
                    }, ctx, ctx)
                .Setter((Setter<Vector3>)(static c =>
                {
                    var local = ((Ctx)c.arg).b1;

                    if (local) c.ani.ts.localPosition = c.val;
                    else c.ani.ts.position = c.val;
                }), ctx).SetReturnCtx(ctx);
        }

        static Vector3 GetLocalAxis(Transform ts, LocalAxis axis) => axis switch
        {
            LocalAxis.Right => ts.right,
            LocalAxis.Up => ts.up,
            LocalAxis.Forward => ts.forward,
            _ => ts.right,
        };

        Ani LookAtAndSet(Vector3 towards, AxisLock axisLock, Vector3? up)
        {
            CheckGo(nameof(LookAt));

            var ts = this.ts;
            var upDir = up ?? Vector3.up;
            var to = ResolveLookAt(ts, towards, axisLock, upDir);

            return CustomQuatSetter(ts.rotation, to,
                    static c => ((Transform)c.arg).rotation = c.val, ts, nameof(LookAt))
                .EditorName(nameof(LookAt));
        }

        Ani LookAtDynamicAndSet(Vector3 towards, AxisLock axisLock, Vector3? up)
        {
            CheckGo(nameof(LookAtDynamic));

            var ts = this.ts;
            var upDir = up ?? Vector3.up;

            var ctx = Ctx.Spawn(this).O1(ts).V1(towards).V2(upDir).Bt1((byte)axisLock);

            return CustomQuatSetter(static c => ((Transform)((Ctx)c.arg).o1).rotation,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        return ResolveLookAt((Transform)ctx.o1, ctx.v1, (AxisLock)ctx.bt1, ctx.v2);
                    },
                    static c => ((Transform)((Ctx)c.arg).o1).rotation = c.val,
                    ctx, ctx, ctx, nameof(LookAtDynamic))
                .SetReturnCtx(ctx).EditorName(nameof(LookAtDynamic));
        }

#endregion

#region Rigidbody

        static void NormalizeJumpTimesAndDecay(ref int numJumps, ref float decay)
        {
            if (numJumps < 1) numJumps = 1;

            decay = NormalizeDecay(decay);
        }

        internal static float NormalizeDecay(float decay)
        {
            return decay switch
            {
                <= 0f => 0,
                > 1f => 1f,
                _ => decay
            };
        }

// ===== 3D LookAt：Rigidbody =====

        Ani LookAtAndSet(Rigidbody rb, Vector3 towards, AxisLock axisLock, Vector3? up)
        {
            CheckArgNotNull(rb, nameof(LookAt), nameof(rb));

            var upDir = up ?? Vector3.up;
            var to = ResolveLookAt(rb, towards, axisLock, upDir);

            return CustomQuatSetter(rb.rotation, to,
                    static c => ((Rigidbody)c.arg).MoveRotation(c.val), rb, nameof(LookAt))
                .Fixed().EditorName(nameof(LookAt));
        }

        Ani LookAtDynamicAndSet(Rigidbody rb, Vector3 towards, AxisLock axisLock, Vector3? up)
        {
            CheckArgNotNull(rb, nameof(LookAtDynamic), nameof(rb));

            var upDir = up ?? Vector3.up;

            var ctx = Ctx.Spawn(this).O1(rb).V1(towards).V2(upDir).Bt1((byte)axisLock);

            return CustomQuatSetter(static c => ((Rigidbody)c.arg).rotation,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        return ResolveLookAt((Rigidbody)ctx.o1, ctx.v1, (AxisLock)ctx.bt1, ctx.v2);
                    },
                    static c => ((Rigidbody)c.arg).MoveRotation(c.val),
                    rb, ctx, rb, nameof(LookAtDynamic)).Fixed()
                .SetReturnCtx(ctx).EditorName(nameof(LookAtDynamic));
        }

        /// <summary>
        /// 对 Rigidbody 计算 LookAt 目标旋转（应用轴向约束）。
        /// </summary>
        static Quaternion ResolveLookAt(Rigidbody rb, Vector3 towards, AxisLock axisLock, Vector3 upDir)
            => ResolveLookAt(rb.position, rb.rotation, towards, axisLock, upDir);

        /// <summary>
        /// 对 Transform 计算 LookAt 目标旋转（应用轴向约束）。
        /// </summary>
        static Quaternion ResolveLookAt(Transform ts, Vector3 towards, AxisLock axisLock, Vector3 upDir)
            => ResolveLookAt(ts.position, ts.rotation, towards, axisLock, upDir);

        /// <summary>
        /// LookAt 的公共实现：根据“当前位置 + 当前旋转 + 目标点”计算目标旋转（应用轴向约束）。
        /// </summary>
        /// <param name="position">当前世界位置。</param>
        /// <param name="currentRotation">当前世界旋转。</param>
        /// <param name="towards">看向的目标点（世界坐标）。</param>
        /// <param name="axisLock">轴向约束。</param>
        /// <param name="upDir">上方向。</param>
        static Quaternion ResolveLookAt(Vector3 position, Quaternion currentRotation,
            Vector3 towards, AxisLock axisLock, Vector3 upDir)
        {
            var dir = towards - position;

            // 方向几乎为零时，保持当前旋转
            if (dir.sqrMagnitude < 0.0001f) return currentRotation;

            var look = Quaternion.LookRotation(dir, upDir);
            return ApplyAxisLock(currentRotation, look, axisLock);
        }

        // 对目标旋转应用轴向约束。只保留被约束轴上的旋转分量。
        static Quaternion ApplyAxisLock(Quaternion cur, Quaternion target, AxisLock axisLock)
        {
            if (axisLock == AxisLock.None) return target;

            var curEuler = cur.eulerAngles;
            var tgtEuler = target.eulerAngles;

            if ((axisLock & AxisLock.X) != 0) tgtEuler.x = curEuler.x;
            if ((axisLock & AxisLock.Y) != 0) tgtEuler.y = curEuler.y;
            if ((axisLock & AxisLock.Z) != 0) tgtEuler.z = curEuler.z;

            return Quaternion.Euler(tgtEuler);
        }

        Ani RotateAndSet(Rigidbody rb, Vector3 from, Vector3 to)
        {
            CheckArgNotNull(rb, nameof(Rotation), nameof(rb));

            var qFrom = Quaternion.Euler(from);
            var qTo = Quaternion.Euler(to);

            return CustomQuatSetter(qFrom, qTo,
                    static c => ((Rigidbody)c.arg).MoveRotation(c.val), rb, nameof(Rotate))
                .Fixed().EditorName(nameof(Rotation));
        }

        Ani MoveAndSet(Rigidbody rb, Vector3 from, Vector3 to)
        {
            CheckArgNotNull(rb, nameof(Move), nameof(rb));

            return RbMove(rb, from, to, nameof(Move)).EditorName(nameof(Move));
        }

        Ani RbMove(Rigidbody rb, Vector3 from, Vector3 to, string method) =>
            CustomVec3Setter(from, to, static c => ((Rigidbody)c.arg).MovePosition(c.val), rb, method)
                .Fixed();

#endregion

#region FontSize

        /// <summary>
        /// 把 <see cref="Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。
        /// </summary>
        /// <param name="text">目标 Text。</param>
        /// <param name="from">起始字号。</param>
        /// <param name="to">目标字号。</param>
        Ani FontSizeAndSet(Text text, int from, int to)
        {
            CheckArgNotNull(text, nameof(FontSize), nameof(text));

            return CustomIntSetter(from, to, static c =>
            {
                ((Text)c.arg).fontSize = c.val;
            }, text, nameof(FontSize)).EditorName(nameof(FontSize));
        }

#if EASYANI_TMP
        /// <summary>
        /// 把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。
        /// 支持 <see cref="TextMeshProUGUI"/> 和 <see cref="TextMeshPro"/>。
        /// <para/>
        /// <c>TMP_Text.fontSize</c> 是 <c>float</c>，但此处按 <c>int</c> 插值以对齐 <see cref="Text"/> 的语义；
        /// 需要亚像素字号时请用 <c>float</c> 版重载。
        /// </summary>
        /// <param name="tmp">目标 TMP_Text。</param>
        /// <param name="from">起始字号。</param>
        /// <param name="to">目标字号。</param>
        Ani FontSizeAndSet(TMP_Text tmp, int from, int to)
        {
            CheckArgNotNull(tmp, nameof(FontSize), nameof(tmp));

            return CustomIntSetter(from, to, static c =>
            {
                ((TMP_Text)c.arg).fontSize = c.val;
            }, tmp, nameof(FontSize)).EditorName(nameof(FontSize));
        }

        /// <summary>
        /// 把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>（float 版）。
        /// 支持亚像素字号，适合需要平滑缩放 TMP 文本的场景。
        /// </summary>
        Ani FontSizeAndSet(TMP_Text tmp, float from, float to)
        {
            CheckArgNotNull(tmp, nameof(FontSize), nameof(tmp));

            return CustomFloatSetter(from, to, static c =>
            {
                ((TMP_Text)c.arg).fontSize = c.val;
            }, tmp, nameof(FontSize)).EditorName(nameof(FontSize));
        }
#endif

#endregion

#region AudioMixer

        Ani SetFloatToAndSet(AudioMixer mixer, string floatName, float to)
        {
            CheckArgNotNull(mixer, nameof(SetFloat), nameof(mixer));
            CheckFloatName(mixer, floatName, nameof(SetFloat));

            var ctx = Ctx.Spawn(this).O1(mixer).O2(floatName).F1(to);

            return CustomFloatSetter(static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mixer, floatName) = ((AudioMixer)ctx.o1, (string)ctx.o2);
                        mixer.GetFloat(floatName, out var v);
                        return v;
                    },
                    static c => ((Ctx)c.arg).f1,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mixer, floatName) = ((AudioMixer)ctx.o1, (string)ctx.o2);
                        mixer.SetFloat(floatName, c.val);
                    },
                    ctx, ctx, ctx, nameof(SetFloat))
                .SetReturnCtx(ctx).EditorName(nameof(SetFloat));
        }

        Ani SetFloatAndSet(AudioMixer mixer, string floatName, float from, float to)
        {
            CheckArgNotNull(mixer, nameof(SetFloat), nameof(mixer));
            CheckFloatName(mixer, floatName, nameof(SetFloat));

            var ctx = Ctx.Spawn(this).O1(mixer).O2(floatName);

            return CustomFloatSetter(from, to,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mixer, floatName) = ((AudioMixer)ctx.o1, (string)ctx.o2);
                        mixer.SetFloat(floatName, c.val);
                    },
                    ctx, nameof(SetFloat))
                .SetReturnCtx(ctx).EditorName(nameof(SetFloat));
        }

        void CheckFloatName(AudioMixer mixer, string floatName, string method)
        {
            if (string.IsNullOrEmpty(floatName))
                throw Log.NewArgumentNullException(nameof(floatName), $"Ani \"{name}\" 在调用 {method} 时， {nameof(floatName)} 不能为空");

            if (!mixer.GetFloat(floatName, out _))
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {method} 时，AudioMixer 中不存在暴露的 float： {floatName} ");
        }

#endregion

#region AudioSource

        Ani PitchAndSet(AudioSource audio, float from, float to)
        {
            CheckArgNotNull(audio, nameof(Pitch), nameof(audio));

            return CustomFloatSetter(from, to,
                static c =>
                {
                    var audio = (AudioSource)c.arg;
                    audio.pitch = c.val;
                },
                audio, nameof(Pitch)).EditorName(nameof(Pitch));
        }

#endregion

#region AudioSource

        Ani VolumeAndSet(AudioSource audio, float from, float to)
        {
            CheckArgNotNull(audio, nameof(Volume), nameof(audio));
            CheckFromTo01(from, to, nameof(Volume));

            return CustomFloatSetter(from, to,
                static c =>
                {
                    var audio = (AudioSource)c.arg;
                    audio.volume = c.val;
                },
                audio, nameof(Volume)).EditorName(nameof(Volume));
        }

#endregion

#region GradientColor

        Ani GradientColorAndSet(Image img, Gradient gradient)
        {
            CheckArgNotNull(img, nameof(GradientColor), nameof(img));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(img).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (img, gradient) = ((Image)ctx.o1, (Gradient)ctx.o2);
                    img.color = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(SpriteRenderer sr, Gradient gradient)
        {
            CheckArgNotNull(sr, nameof(GradientColor), nameof(sr));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(sr).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (sr, gradient) = ((SpriteRenderer)ctx.o1, (Gradient)ctx.o2);
                    sr.color = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(Light light, Gradient gradient)
        {
            CheckArgNotNull(light, nameof(GradientColor), nameof(light));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(light).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (light, gradient) = ((Light)ctx.o1, (Gradient)ctx.o2);
                    light.color = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(Camera camera, Gradient gradient)
        {
            CheckArgNotNull(camera, nameof(GradientColor), nameof(camera));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(camera).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (camera, gradient) = ((Camera)ctx.o1, (Gradient)ctx.o2);
                    camera.backgroundColor = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(Shadow shadow, Gradient gradient)
        {
            CheckArgNotNull(shadow, nameof(GradientColor), nameof(shadow));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(shadow).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (shadow, gradient) = ((Shadow)ctx.o1, (Gradient)ctx.o2);
                    shadow.effectColor = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(Graphic graphic, Gradient gradient)
        {
            CheckArgNotNull(graphic, nameof(GradientColor), nameof(graphic));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(graphic).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (graphic, gradient) = ((Graphic)ctx.o1, (Gradient)ctx.o2);
                    graphic.color = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(TextMesh textMesh, Gradient gradient)
        {
            CheckArgNotNull(textMesh, nameof(GradientColor), nameof(textMesh));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(textMesh).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (textMesh, gradient) = ((TextMesh)ctx.o1, (Gradient)ctx.o2);
                    textMesh.color = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        Ani GradientColorAndSet(Material mat, Gradient gradient)
        {
            CheckArgNotNull(mat, nameof(GradientColor), nameof(mat));
            CheckGradientNonNull(gradient);

            var ctx = Ctx.Spawn(this).O1(mat).O2(gradient);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (mat, gradient) = ((Material)ctx.o1, (Gradient)ctx.o2);
                    mat.color = gradient.Evaluate(c.val);
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        internal Ani GradientColorAndSet(Material mat, string property, Gradient gradient)
        {
            CheckArgNotNull(mat, nameof(GradientColor), nameof(mat));
            CheckGradientNonNull(gradient);

            var id = CheckProperty(mat, property, nameof(GradientColor));

            // mat / gradient / id 都进 ctx：o1 = mat, o2 = gradient, i1 = id
            var ctx = Ctx.Spawn(this).O1(mat).O2(gradient).I1(id);

            return Custom01Setter(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (mat, gradient, id) = ((Material)ctx.o1, (Gradient)ctx.o2, ctx.i1);
                    mat.SetColor(id, gradient.Evaluate(c.val));
                }, ctx, nameof(GradientColor))
                .SetReturnCtx(ctx).EditorName(nameof(GradientColor));
        }

        void CheckGradientNonNull(Gradient gradient)
        {
            if (gradient == null)
                throw Log.NewArgumentNullException(nameof(gradient),
                    $"Ani \"{name}\" 在调用 {nameof(GradientColor)} 时 {nameof(gradient)} 不能为 null");
        }

#endregion

#region BlendColor

        /// <summary>
        /// 计算这一帧要累加的增量，并更新 <paramref name="last"/>。
        /// begin 为 true 时重置 last。
        /// </summary>
        static Color BlendColorDelta(Color delta, float t, bool begin, bool swap, ref Color last)
        {
            if (begin) last = UnityEngine.Color.clear;

            var u = swap ? 1f - t : t;
            var cur = delta * u;

            var diff = cur - last;
            last = cur;

            return diff;
        }

        // ============================================================
// BlendColor
// ============================================================

        Ani BlendColorAndSet(Image img, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(img, nameof(BlendColor), nameof(img));

            var ctx = Ctx.Spawn(this).O1(img).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (img, target, ResetOnStage) = ((Image)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - img.color; // delta
                    }

                    img.color += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2); // ref last
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(SpriteRenderer sr, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(sr, nameof(BlendColor), nameof(sr));

            var ctx = Ctx.Spawn(this).O1(sr).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (sr, target, ResetOnStage) = ((SpriteRenderer)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - sr.color;
                    }

                    sr.color += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(Light light, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(light, nameof(BlendColor), nameof(light));

            var ctx = Ctx.Spawn(this).O1(light).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (light, target, ResetOnStage) = ((Light)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - light.color;
                    }

                    light.color += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(Camera camera, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(camera, nameof(BlendColor), nameof(camera));

            var ctx = Ctx.Spawn(this).O1(camera).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (camera, target, ResetOnStage) = ((Camera)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - camera.backgroundColor;
                    }

                    camera.backgroundColor += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(Shadow shadow, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(shadow, nameof(BlendColor), nameof(shadow));

            var ctx = Ctx.Spawn(this).O1(shadow).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (shadow, target, ResetOnStage) = ((Shadow)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - shadow.effectColor;
                    }

                    shadow.effectColor += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(Graphic graphic, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(graphic, nameof(BlendColor), nameof(graphic));

            var ctx = Ctx.Spawn(this).O1(graphic).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (graphic, target, ResetOnStage) = ((Graphic)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - graphic.color;
                    }

                    graphic.color += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(TextMesh textMesh, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(textMesh, nameof(BlendColor), nameof(textMesh));

            var ctx = Ctx.Spawn(this).O1(textMesh).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (textMesh, target, ResetOnStage) = ((TextMesh)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - textMesh.color;
                    }

                    textMesh.color += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(Material mat, string property, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(mat, nameof(BlendColor), nameof(mat));
            var id = CheckProperty(mat, property, nameof(BlendColor));

            var ctx = Ctx.Spawn(this).O1(mat).I1(id).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (mat, id, target, ResetOnStage) = ((Material)ctx.o1, ctx.i1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - mat.GetColor(id);
                    }

                    mat.SetColor(id, mat.GetColor(id) + BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2));
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

        Ani BlendColorAndSet(Material mat, Color target, bool ResetOnStage)
        {
            CheckArgNotNull(mat, nameof(BlendColor), nameof(mat));

            var ctx = Ctx.Spawn(this).O1(mat).C1(UnityEngine.Color.clear).C2(UnityEngine.Color.clear).C3(target).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (mat, target, ResetOnStage) = ((Material)ctx.o1, ctx.c3, ctx.b2);

                    if (c.begin && (!ctx.b1 || ResetOnStage))
                    {
                        ctx.b1 = true;
                        ctx.c1 = target - mat.color;
                    }

                    mat.color += BlendColorDelta(ctx.c1, c.t, c.begin, c.swap, ref ctx.c2);
                }, ctx, nameof(BlendColor))
                .SetReturnCtx(ctx).EditorName(nameof(BlendColor));
        }

#endregion

#region Render

        /// <summary>
        /// 计算这一帧要累加的位移增量，并更新 <paramref name="last"/>。
        /// <paramref name="reset"/> 为 true 时把 last 重置为 zero。
        /// </summary>
        static Vector3 BlendMoveDelta(Vector3 offset, float t, bool reset, bool swap, ref Vector3 last)
        {
            if (reset) last = Vector3.zero;

            var u = swap ? 1f - t : t;
            var cur = offset * u;

            var diff = cur - last;
            last = cur;

            return diff;
        }

        /// <summary>
        /// 计算这一帧的缩放比值，并更新 <paramref name="last"/>。
        /// <paramref name="reset"/> 为 true 时把 last 重置为 one。某轴 last 为 0 时该轴比值置 1。
        /// </summary>
        static Vector3 BlendScaleRatio(Vector3 scale, float t, bool reset, bool swap, ref Vector3 last)
        {
            if (reset) last = Vector3.one;

            var u = swap ? 1f - t : t;
            var cur = Vector3.LerpUnclamped(Vector3.one, scale, u);

            var ratio = new Vector3(Mathf.Approximately(last.x, 0f) ? 1f : cur.x / last.x,
                Mathf.Approximately(last.y, 0f) ? 1f : cur.y / last.y,
                Mathf.Approximately(last.z, 0f) ? 1f : cur.z / last.z);

            last = cur;
            return ratio;
        }

        /// <summary>
        /// 计算这一帧的旋转增量四元数，并更新 <paramref name="last"/>。
        /// <paramref name="reset"/> 为 true 时把 last 重置为 identity。
        /// </summary>
        static Quaternion BlendRotateDelta(Quaternion delta, float t, bool reset, bool swap, ref Quaternion last)
        {
            if (reset) last = Quaternion.identity;

            var u = swap ? 1f - t : t;
            var cur = Quaternion.SlerpUnclamped(Quaternion.identity, delta, u);
            var diff = cur * Quaternion.Inverse(last);
            last = cur;

            return diff;
        }

        Ani BlendMoveAndSet(Vector3 offset, bool ResetOnStage, bool local, object target)
        {
            var ts = target as Transform ?? this.ts;

            if (ts == null)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(BlendMove)} 时找不到有效的 Transform：" +
                                               $"请传入 target 或确保 Ani 绑定了 GameObject");

            if (target != null && target is not Transform)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(BlendMove)} 时 {nameof(target)} 必须是 Transform 或 RectTransform，" +
                                               $"不支持 {target.GetType().Name}（Rigidbody 的 MovePosition 接受目标位置而非增量，无法叠加）");

            var ctx = Ctx.Spawn(this).O1(ts).V1(offset).V2(Vector3.zero).B1(false).B2(ResetOnStage).B3(local);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (ts, offset, ResetOnStage, local) = ((Transform)ctx.o1, ctx.v1, ctx.b2, ctx.b3);

                    var reset = c.begin && (!ctx.b1 || ResetOnStage);
                    if (reset) ctx.b1 = true;

                    var diff = BlendMoveDelta(offset, c.t, reset, c.swap, ref ctx.v2);

                    if (ts is RectTransform rts)
                        rts.anchoredPosition += (Vector2)diff;
                    else if (local)
                        ts.localPosition += diff;
                    else
                        ts.position += diff;
                }, ctx, nameof(BlendMove))
                .SetReturnCtx(ctx).EditorName(nameof(BlendMove));
        }

        Ani BlendScaleAndSet(Vector3 scale, bool ResetOnStage, object target)
        {
            var ts = target as Transform ?? this.ts;

            if (ts == null)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(BlendScale)} 时找不到有效的 Transform");

            if (target != null && target is not Transform)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(BlendScale)} 时 {nameof(target)} 必须是 Transform，不支持 {target.GetType().Name}");

            var ctx = Ctx.Spawn(this).O1(ts).V1(scale).V2(Vector3.one).B1(false).B2(ResetOnStage);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (ts, scale, ResetOnStage) = ((Transform)ctx.o1, ctx.v1, ctx.b2);

                    var reset = c.begin && (!ctx.b1 || ResetOnStage);
                    if (reset) ctx.b1 = true;

                    var ratio = BlendScaleRatio(scale, c.t, reset, c.swap, ref ctx.v2);
                    ts.localScale = Vector3.Scale(ts.localScale, ratio);
                }, ctx, nameof(BlendScale))
                .SetReturnCtx(ctx).EditorName(nameof(BlendScale));
        }

        Ani BlendRotateAndSet(Quaternion delta, bool ResetOnStage, bool local, Space space, object target)
        {
            var ts = target as Transform ?? this.ts;

            if (ts == null)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(BlendRotate)} 时找不到有效的 Transform");

            if (target != null && target is not Transform)
                throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {nameof(BlendRotate)} 时 {nameof(target)} 必须是 Transform，不支持 {target.GetType().Name}");

            // o1 = ts, q1 = delta, q2 = last, b1 = 已初始化, b2 = ResetOnStage, b3 = local, bt1 = space
            var ctx = Ctx.Spawn(this).O1(ts).Q1(delta).Q2(Quaternion.identity)
                .B1(false).B2(ResetOnStage).B3(local).Bt1((byte)space);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;

                    var (ts, delta, ResetOnStage, local, space) =
                        ((Transform)ctx.o1, ctx.q1, ctx.b2, ctx.b3, (Space)ctx.bt1);

                    var reset = c.begin && (!ctx.b1 || ResetOnStage);
                    if (reset) ctx.b1 = true;

                    var diff = BlendRotateDelta(delta, c.t, reset, c.swap, ref ctx.q2);

                    var cur = local ? ts.localRotation : ts.rotation;
                    var next = space == UnityEngine.Space.Self ? cur * diff : diff * cur;

                    if (local) ts.localRotation = next;
                    else ts.rotation = next;
                }, ctx, nameof(BlendRotate))
                .SetReturnCtx(ctx).EditorName(nameof(BlendRotate));
        }

        Ani ResizeAndSet(TrailRenderer tr, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(tr, nameof(Resize), nameof(tr));

            return CustomVec2Setter(from, to, static c =>
            {
                var tr = (TrailRenderer)c.arg;
                tr.startWidth = c.val.x;
                tr.endWidth = c.val.y;
            }, tr, nameof(Resize)).EditorName(nameof(Resize));
        }

        Ani TimeAndSet(TrailRenderer tr, float from, float to)
        {
            CheckArgNotNull(tr, nameof(Time), nameof(tr));

            return CustomFloatSetter(from, to,
                    static c => ((TrailRenderer)c.arg).time = c.val, tr, nameof(Time))
                .EditorName(nameof(Time));
        }

        Ani MoveAndSet(RectTransform rts, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rts, nameof(Move), nameof(rts));

            return RtsMove(rts, from, to, nameof(Move)).EditorName(nameof(Move));
        }

        Ani RtsMove(RectTransform rts, Vector2 from, Vector2 to, string method) =>
            CustomVec2Setter(from, to, static c => ((RectTransform)c.arg).anchoredPosition = c.val, rts, method);

        Ani ValueAndSet(Scrollbar scrollbar, float from, float to)
        {
            CheckArgNotNull(scrollbar, nameof(Value), nameof(scrollbar));
            CheckFromTo01(from, to, nameof(Value));

            return CustomFloatSetter(from, to,
                    static c => ((Scrollbar)c.arg).value = c.val, scrollbar, nameof(Value))
                .EditorName(nameof(Value));
        }

        Ani FillAmountAndSet(Image img, float from, float to)
        {
            CheckArgNotNull(img, nameof(FillAmount), nameof(img));
            CheckFromTo01(from, to, nameof(FillAmount));

            return CustomFloatSetter(from, to,
                    static c => ((Image)c.arg).fillAmount = c.val, img, nameof(FillAmount))
                .EditorName(nameof(FillAmount));
        }

        Ani ValueAndSet(Slider slider, float from, float to)
        {
            CheckArgNotNull(slider, nameof(Value), nameof(slider));
            CheckFromTo01(from, to, nameof(Value));

            return CustomFloatSetter(from, to,
                    static c => ((Slider)c.arg).value = c.val, slider, nameof(Value))
                .EditorName(nameof(Value));
        }

        Ani MinSizeAndSet(LayoutElement le, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(le, nameof(MinSize), nameof(le));

            return CustomVec2Setter(from, to, static c =>
            {
                var le = (LayoutElement)c.arg;
                le.minWidth = c.val.x;
                le.minHeight = c.val.y;
            }, le, nameof(MinSize)).EditorName(nameof(MinSize));
        }

        Ani AnchorPosAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(AnchorPos), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).anchoredPosition = c.val, rt, nameof(AnchorPos))
                .EditorName(nameof(AnchorPos));
        }

        Ani AnchorPos3DAndSet(RectTransform rt, Vector3 from, Vector3 to)
        {
            CheckArgNotNull(rt, nameof(AnchorPos3D), nameof(rt));

            return CustomVec3Setter(from, to,
                    static c => ((RectTransform)c.arg).anchoredPosition3D = c.val, rt, nameof(AnchorPos3D))
                .EditorName(nameof(AnchorPos3D));
        }

        Ani SizeDeltaAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(SizeDelta), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).sizeDelta = c.val, rt, nameof(SizeDelta))
                .EditorName(nameof(SizeDelta));
        }

        Ani AnchorMinAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(AnchorMin), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).anchorMin = c.val, rt, nameof(AnchorMin))
                .EditorName(nameof(AnchorMin));
        }

        Ani AnchorMaxAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(AnchorMax), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).anchorMax = c.val, rt, nameof(AnchorMax))
                .EditorName(nameof(AnchorMax));
        }

        Ani PivotAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(Pivot), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).pivot = c.val, rt, nameof(Pivot))
                .EditorName(nameof(Pivot));
        }

        Ani OffsetMinAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(OffsetMin), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).offsetMin = c.val, rt, nameof(OffsetMin))
                .EditorName(nameof(OffsetMin));
        }

        Ani OffsetMaxAndSet(RectTransform rt, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(rt, nameof(OffsetMax), nameof(rt));

            return CustomVec2Setter(from, to,
                    static c => ((RectTransform)c.arg).offsetMax = c.val, rt, nameof(OffsetMax))
                .EditorName(nameof(OffsetMax));
        }

        Ani MainTextureOffsetAndSet(Material mat, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(mat, nameof(MainTextureOffset), nameof(mat));

            return CustomVec2Setter(from, to,
                    static c => ((Material)c.arg).mainTextureOffset = c.val, mat, nameof(MainTextureOffset))
                .EditorName(nameof(MainTextureOffset));
        }

        Ani MainTextureScaleAndSet(Material mat, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(mat, nameof(MainTextureScale), nameof(mat));

            return CustomVec2Setter(from, to,
                    static c => ((Material)c.arg).mainTextureScale = c.val, mat, nameof(MainTextureScale))
                .EditorName(nameof(MainTextureScale));
        }

        Ani IntensityAndSet(Light light, float from, float to)
        {
            CheckArgNotNull(light, nameof(Intensity), nameof(light));

            return CustomFloatSetter(from, to,
                    static c => ((Light)c.arg).intensity = c.val, light, nameof(Intensity))
                .EditorName(nameof(Intensity));
        }

        Ani ShadowStrengthAndSet(Light light, float from, float to)
        {
            CheckArgNotNull(light, nameof(ShadowStrength), nameof(light));

            return CustomFloatSetter(from, to,
                    static c => ((Light)c.arg).shadowStrength = c.val, light, nameof(ShadowStrength))
                .EditorName(nameof(ShadowStrength));
        }

        Ani NormalizedPosAndSet(ScrollRect scroll, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(scroll, nameof(NormalizedPos), nameof(scroll));

            return CustomVec2Setter(from, to, static c =>
            {
                var scroll = (ScrollRect)c.arg;
                scroll.horizontalNormalizedPosition = c.val.x;
                scroll.verticalNormalizedPosition = c.val.y;
            }, scroll, nameof(NormalizedPos)).EditorName(nameof(NormalizedPos));
        }

        Ani EffectDistanceAndSet(Shadow shadow, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(shadow, nameof(EffectDistance), nameof(shadow));

            return CustomVec2Setter(from, to,
                    static c => ((Shadow)c.arg).effectDistance = c.val, shadow, nameof(EffectDistance))
                .EditorName(nameof(EffectDistance));
        }

        Ani PreferredSizeAndSet(LayoutElement le, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(le, nameof(PreferredSize), nameof(le));

            return CustomVec2Setter(from, to, static c =>
            {
                var le = (LayoutElement)c.arg;
                le.preferredWidth = c.val.x;
                le.preferredHeight = c.val.y;
            }, le, nameof(PreferredSize)).EditorName(nameof(PreferredSize));
        }

        Ani FlexibleSizeAndSet(LayoutElement le, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(le, nameof(FlexibleSize), nameof(le));

            return CustomVec2Setter(from, to, static c =>
            {
                var le = (LayoutElement)c.arg;
                le.flexibleWidth = c.val.x;
                le.flexibleHeight = c.val.y;
            }, le, nameof(FlexibleSize)).EditorName(nameof(FlexibleSize));
        }

        Ani OffsetAndSet(Material mat, string property, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(mat, nameof(Offset), nameof(mat));
            var id = CheckProperty(mat, property, nameof(Offset));

            var ctx = Ctx.Spawn(this).O1(mat).I1(id);

            return CustomVec2Setter(from, to,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mat, id) = ((Material)ctx.o1, ctx.i1);
                        mat.SetTextureOffset(id, c.val);
                    },
                    ctx, nameof(Offset))
                .SetReturnCtx(ctx).EditorName(nameof(Offset));
        }

        internal Ani ColorAndSet(Material mat, string property, Color from, Color to)
        {
            CheckArgNotNull(mat, nameof(Color), nameof(mat));
            var id = CheckProperty(mat, property, nameof(Color));

            var ctx = Ctx.Spawn(this).O1(mat).I1(id);

            return CustomColorSetter(from, to,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mat, id) = ((Material)ctx.o1, ctx.i1);
                        mat.SetColor(id, c.val);
                    },
                    ctx, nameof(Color))
                .SetReturnCtx(ctx).EditorName(nameof(Color));
        }

        Ani VectorAndSet(Material mat, string property, Vector4 from, Vector4 to)
        {
            CheckArgNotNull(mat, nameof(Vector), nameof(mat));
            var id = CheckProperty(mat, property, nameof(Vector));

            var ctx = Ctx.Spawn(this).O1(mat).I1(id);

            return CustomVec4Setter(from, to,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mat, id) = ((Material)ctx.o1, ctx.i1);
                        mat.SetVector(id, c.val);
                    },
                    ctx, nameof(Vector))
                .SetReturnCtx(ctx).EditorName(nameof(Vector));
        }

        Ani FloatAndSet(Material mat, string property, float from, float to)
        {
            CheckArgNotNull(mat, nameof(Float), nameof(mat));
            var id = CheckProperty(mat, property, nameof(Float));

            var ctx = Ctx.Spawn(this).O1(mat).I1(id);

            return CustomFloatSetter(from, to,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mat, id) = ((Material)ctx.o1, ctx.i1);
                        mat.SetFloat(id, c.val);
                    },
                    ctx, nameof(Float))
                .SetReturnCtx(ctx).EditorName(nameof(Float));
        }

        Ani TilingAndSet(Material mat, string property, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(mat, nameof(Tiling), nameof(mat));
            var id = CheckProperty(mat, property, nameof(Tiling));

            var ctx = Ctx.Spawn(this).O1(mat).I1(id);

            return CustomVec2Setter(from, to,
                    static c =>
                    {
                        var ctx = (Ctx)c.arg;
                        var (mat, id) = ((Material)ctx.o1, ctx.i1);
                        mat.SetTextureScale(id, c.val);
                    },
                    ctx, nameof(Tiling))
                .SetReturnCtx(ctx).EditorName(nameof(Tiling));
        }

// ============================================================
// 第三批：Color2（CustomLite，from/to 放 ctx）
// ============================================================

        Ani Color2AndSet(LineRenderer lr, Color2 from, Color2 to)
        {
            CheckArgNotNull(lr, nameof(Color2), nameof(lr));

            // from.ca / from.cb / to.ca / to.cb 四个 Color 值类型，static 不能捕获 → 放 ctx.c1..c4
            var ctx = Ctx.Spawn(this).O1(lr).C1(from.ca).C2(from.cb).C3(to.ca).C4(to.cb);

            return CustomLite(static c =>
                {
                    var ctx = (Ctx)c.arg;
                    var (lr, fca, fcb, tca, tcb) = ((LineRenderer)ctx.o1, ctx.c1, ctx.c2, ctx.c3, ctx.c4);

                    var (f, t) = c.swap ? (tca, fca) : (fca, tca);
                    var (f2, t2) = c.swap ? (tcb, fcb) : (fcb, tcb);

                    lr.startColor = UnityEngine.Color.LerpUnclamped(f, t, c.t);
                    lr.endColor = UnityEngine.Color.LerpUnclamped(f2, t2, c.t);
                }, ctx, nameof(Color2))
                .SetReturnCtx(ctx).EditorName(nameof(Color2));
        }

        /// <summary>
        /// 检查 Material 是否存在指定属性，不存在则抛出。
        /// </summary>
        int CheckProperty(Material mat, string property, string method)
        {
            var id = Shader.PropertyToID(property);

            return !mat.HasProperty(property) ? throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {method} 时，Material 上不存在属性 ：{property}") : id;
        }

        void CheckFromTo01(float from, float to, string method)
        {
            Check01(from, method, nameof(from));
            Check01(to, method, nameof(to));
        }

        void Check01(float value, string method, string argName)
        {
            if (value is < 0 or > 1)
                throw Log.NewArgumentOutOfRangeException(argName, $"Ani \"{name}\" 在调用 {method} 时，参数 {argName} 必须在0到1范围内");
        }

#endregion

#region Camera

        Ani OrthoSizeAndSet(Camera camera, float from, float to)
        {
            CheckArgNotNull(camera, nameof(OrthoSize), nameof(camera));

            return CustomFloatSetter(from, to,
                    static c => ((Camera)c.arg).orthographicSize = c.val, camera, nameof(OrthoSize))
                .Late().EditorName(nameof(OrthoSize));
        }

        Ani FieldOfViewAndSet(Camera camera, float from, float to)
        {
            CheckArgNotNull(camera, nameof(FieldOfView), nameof(camera));
            CheckCameraFov(from, to, nameof(FieldOfView));

            return CustomFloatSetter(from, to,
                    static c => ((Camera)c.arg).fieldOfView = c.val, camera, nameof(FieldOfView))
                .Late().EditorName(nameof(FieldOfView));
        }

        Ani NearClipPlaneAndSet(Camera camera, float from, float to)
        {
            CheckArgNotNull(camera, nameof(NearClipPlane), nameof(camera));
            CheckCameraNearClip(from, to, nameof(NearClipPlane));

            return CustomFloatSetter(from, to,
                    static c => ((Camera)c.arg).nearClipPlane = c.val, camera, nameof(NearClipPlane))
                .Late().EditorName(nameof(NearClipPlane));
        }

        Ani FarClipPlaneAndSet(Camera camera, float from, float to)
        {
            CheckArgNotNull(camera, nameof(FarClipPlane), nameof(camera));
            CheckCameraFarClip(camera, from, to, nameof(FarClipPlane));

            return CustomFloatSetter(from, to,
                    static c => ((Camera)c.arg).farClipPlane = c.val, camera, nameof(FarClipPlane))
                .Late().EditorName(nameof(FarClipPlane));
        }

        Ani RectAndSet(Camera camera, Rect from, Rect to)
        {
            CheckArgNotNull(camera, nameof(Rect), nameof(camera));

            return CustomRectSetter(from, to,
                    static c => ((Camera)c.arg).rect = c.val, camera, nameof(Rect))
                .Late().EditorName(nameof(Rect));
        }

        Ani PixelRectAndSet(Camera camera, Rect from, Rect to)
        {
            CheckArgNotNull(camera, nameof(PixelRect), nameof(camera));

            return CustomRectSetter(from, to,
                    static c => ((Camera)c.arg).pixelRect = c.val, camera, nameof(PixelRect))
                .Late().EditorName(nameof(PixelRect));
        }

        Ani AspectAndSet(Camera camera, float from, float to)
        {
            CheckArgNotNull(camera, nameof(Aspect), nameof(camera));

            return CustomFloatSetter(from, to,
                    static c => ((Camera)c.arg).aspect = c.val, camera, nameof(Aspect))
                .Late().EditorName(nameof(Aspect));
        }

        /// <summary>FOV 合法范围 [1, 179]，越界打印警告（不阻止）。</summary>
        void CheckCameraFov(float from, float to, string method)
        {
            if (from is < 1 or > 179 || to is < 1 or > 179)
                Log.Warning($"Ani \"{name}\" 在调用 {method} 时，FOV 建议在 [1, 179] 范围内（当前 from={from}, to={to}）");
        }

        /// <summary>nearClipPlane 必须 > 0，非正数打印警告（不阻止）。</summary>
        void CheckCameraNearClip(float from, float to, string method)
        {
            if (from <= 0 || to <= 0)
                Log.Warning($"Ani \"{name}\" 在调用 {method} 时，nearClipPlane 必须大于 0（当前 from={from}, to={to}）");
        }

        /// <summary>farClipPlane 必须大于当前 nearClipPlane，越界打印警告（不阻止）。</summary>
        void CheckCameraFarClip(Camera camera, float from, float to, string method)
        {
            var near = camera.nearClipPlane;

            if (from <= near || to <= near)
                Log.Warning($"Ani \"{name}\" 在调用 {method} 时，farClipPlane 必须大于 nearClipPlane（near={near}, from={from}, to={to}）");
        }

#endregion

#region Animator

        Ani AnimatorSpeedAndSet(Animator anim, float from, float to)
        {
            CheckArgNotNull(anim, nameof(AnimatorSpeed), nameof(anim));

            return CustomFloatSetter(from, to,
                    static c => ((Animator)c.arg).speed = c.val,
                    anim, nameof(AnimatorSpeed))
                .EditorName(nameof(AnimatorSpeed));
        }

#endregion

#region Jump

        /// <summary>
        /// Jump 的统一核心。三个重载（Rigidbody / Rigidbody2D / RectTransform）共用：
        /// 水平线性插值 + 竖直按 jumpTimes 次分段跳跃 + decay 逐跳衰减。
        /// </summary>
        /// <param name="start">起点位置。</param>
        /// <param name="target">终点位置。</param>
        /// <param name="setTarget">setter目标target。</param>
        /// <param name="jumpPower">单跳最大高度。</param>
        /// <param name="jumpTimes">跳跃次数。</param>
        /// <param name="upEase">上升缓动。</param>
        /// <param name="downEase">下降缓动。</param>
        /// <param name="decay">每跳高度衰减倍率，已 Normalize 到 [0,1]。</param>
        /// <param name="set">每帧写位置。</param>
        /// <param name="hasZ">是否处理 Z 轴（3D=true，2D/RT=false）。</param>
        Ani JumpCore<T>(Vector3 start, Vector3 target, Setter<Vector3, T> set, T setTarget, float jumpPower, int jumpTimes,
            Ease upEase, Ease downEase, float decay, bool hasZ)
        {
            // 把这个放到这里，可以省掉多余的：
            NormalizeJumpTimesAndDecay(ref jumpTimes, ref decay);

            var ctx = Ctx.Spawn(this).V1(start).V2(target).F1(jumpPower).F2(decay)
                .I1(jumpTimes).I2((int)upEase).I3((int)downEase).B1(hasZ)
                .O1(set).O2(setTarget); // set 是委托（引用），setTarget 是 set 的 c.arg

            return Custom01Setter(static c =>
                {
                    var t = c.val;
                    var ctx = (Ctx)c.arg;

                    var (start, target, jumpPower, decay, jumpTimes, upEase, downEase, hasZ, set, setTarget) =
                        (ctx.v1, ctx.v2, ctx.f1, ctx.f2, ctx.i1, (Ease)ctx.i2, (Ease)ctx.i3, ctx.b1, (Setter<Vector3, T>)ctx.o1, ctx.o2);

                    // 水平：X 恒线性，Z 仅 3D 线性。
                    var x = Mathf.Lerp(start.x, target.x, t);
                    var z = hasZ ? Mathf.Lerp(start.z, target.z, t) : start.z;

                    // 竖直：把 t 映射到 jumpTimes*2 段的"跳跃时间轴"。
                    var raw = t * jumpTimes * 2f;
                    var jumpT = raw % 2f; // 当前段内 0..2
                    var round = Mathf.FloorToInt(raw / 2f); // 当前是第几跳

                    // 段内：0..1 用 upEase，1..2 用 downEase（镜像成 0..1）。
                    var jumpLerp = jumpT <= 1f
                        ? Tween.Eval(upEase, jumpT)
                        : Tween.Eval(downEase, 2f - jumpT);

                    // 每跳高度按 decay 递减：decay==1 不退化为 Pow(1,n)=1。
                    var power = decay == 1f ? jumpPower : jumpPower * Mathf.Pow(decay, round);
                    var yOffset = power * jumpLerp;

                    // 终点 Y 由 Lerp 保证，跳跃偏移叠加其上。
                    var y = Mathf.Lerp(start.y, target.y, t) + yOffset;

                    set(new(c.ani, new Vector3(x, y, z), (T)setTarget));
                }, ctx, nameof(Jump))
                .SetReturnCtx(ctx).EditorName(nameof(Jump));
        }

        Ani JumpAndSet(Vector3 target, float jumpPower, int jumpTimes,
            Ease upEase, Ease downEase, float decay, bool local)
        {
            CheckGo(nameof(Jump));
            CheckArgNotNull(ts, nameof(Jump), nameof(ts));

            var start = local ? ts.localPosition : ts.position;

            var set = local
                ? (Setter<Vector3, Transform>)(static c => c.arg.localPosition = c.val)
                : static c => c.arg.position = c.val;

            return JumpCore(start, target, set, ts, jumpPower, jumpTimes, upEase, downEase, decay, hasZ: true);
        }

        internal Ani JumpAndSet(Rigidbody2D rb, Vector2 target, float jumpPower, int jumpTimes,
            Ease upEase, Ease downEase, float decay)
        {
            CheckArgNotNull(rb, nameof(Jump), nameof(rb));

            return JumpCore(rb.position, target,
                static c => c.arg.position = new Vector2(c.val.x, c.val.y),
                rb, jumpPower, jumpTimes, upEase, downEase, decay, hasZ: false).Fixed();
        }

        internal Ani JumpAndSet(Rigidbody rb, Vector3 target, float jumpPower, int jumpTimes,
            Ease upEase, Ease downEase, float decay)
        {
            CheckArgNotNull(rb, nameof(Jump), nameof(rb));

            return JumpCore(rb.position, target,
                static c => c.arg.MovePosition(c.val),
                rb, jumpPower, jumpTimes, upEase, downEase, decay, hasZ: true).Fixed();
        }

        Ani JumpAndSet(RectTransform rt, Vector2 target, float jumpPower, int jumpTimes,
            Ease upEase, Ease downEase, float decay)
        {
            CheckArgNotNull(rt, nameof(Jump), nameof(rt));

            return JumpCore(rt.anchoredPosition, target,
                static c => c.arg.anchoredPosition = new Vector2(c.val.x, c.val.y),
                rt, jumpPower, jumpTimes, upEase, downEase, decay, hasZ: false);
        }

#endregion

#region UIToolkit

        Ani MoveAndSet(VisualElement ve, Vector3 from, Vector3 to)
        {
            CheckArgNotNull(ve, nameof(Move), nameof(ve));

            return CustomVec3Setter(from, to,
                static c => ((VisualElement)c.arg).style.translate = new Translate(c.val.x, c.val.y, c.val.z),
                ve, nameof(Move)).EditorName(nameof(Move));
        }

        Ani ScaleAndSet(VisualElement ve, Vector2 from, Vector2 to)
        {
            CheckArgNotNull(ve, nameof(Scale), nameof(ve));

            return CustomVec2Setter(from, to,
                static c => ((VisualElement)c.arg).style.scale = new Scale(c.val),
                ve, nameof(Scale)).EditorName(nameof(Scale));
        }

        Ani RotateAndSet(VisualElement ve, float fromDeg, float toDeg)
        {
            CheckArgNotNull(ve, nameof(Rotate), nameof(ve));

            return CustomFloatSetter(fromDeg, toDeg,
                static c => ((VisualElement)c.arg).style.rotate = new Rotate(new Angle(c.val, AngleUnit.Degree)),
                ve, nameof(Rotate)).EditorName(nameof(Rotate));
        }

        Ani OpacityAndSet(VisualElement ve, float from, float to)
        {
            CheckArgNotNull(ve, nameof(Opacity), nameof(ve));

            return CustomFloatSetter(from, to,
                static c => ((VisualElement)c.arg).style.opacity = c.val,
                ve, nameof(Opacity)).EditorName(nameof(Opacity));
        }

        Ani MoveToAndSet(VisualElement ve, Vector3 to)
        {
            CheckArgNotNull(ve, nameof(MoveTo), nameof(ve));
            return MoveAndSet(ve, ve.GetTranslate(), to).EditorName(nameof(MoveTo));
        }

        Ani ScaleToAndSet(VisualElement ve, Vector2 to)
        {
            CheckArgNotNull(ve, nameof(ScaleTo), nameof(ve));
            return ScaleAndSet(ve, ve.GetScale(), to).EditorName(nameof(ScaleTo));
        }

        Ani RotateToAndSet(VisualElement ve, float toDeg)
        {
            CheckArgNotNull(ve, nameof(RotateTo), nameof(ve));
            return RotateAndSet(ve, ve.GetRotateDeg(), toDeg).EditorName(nameof(RotateTo));
        }

        Ani FadeToAndSet(VisualElement ve, float to)
        {
            CheckArgNotNull(ve, nameof(FadeTo), nameof(ve));
            return OpacityAndSet(ve, ve.GetOpacity(), to).EditorName(nameof(FadeTo));
        }

#endregion
    }

    partial class EasyAni
    {
        // 辅助方法，用于扩展tween的通过go获得组件：
        internal static T GetCompo<T>(this GameObject go, string method) where T : Component
        {
            var compo = go.GetComponent<T>();

            // 这里用Unity的==，因为有些组件需要这样判断，比如Animator
            // 如果为null，那么抛异常：
            return compo == null ?
                throw Log.NewMissingComponentException($"GameObject \"{go.name}\" 在调用 {method} 时找不到 {typeof(T).Name} 组件") : compo;
        }
    }
}

// ============================================================
// Cubic Spline（自然三次，穿过，预计算）
// ============================================================

/// <summary>Cubic Spline 预计算数据（二阶导 m），池化版。</summary>
internal sealed class CubicSplineData
{
    // 点与二阶导（池化缓冲，容量可复用）
    RefList<Vector3> _points = new(Shape.SplineCap);
    RefList<Vector3> _m = new(Shape.SplineCap);
    bool _closed;

    // 三对角求解临时缓冲（池化复用）
    RefList<float> _a = new(Shape.SplineCap);
    RefList<float> _b = new(Shape.SplineCap);
    RefList<float> _c = new(Shape.SplineCap);
    RefList<Vector3> _d = new(Shape.SplineCap);

    public CubicSplineData()
    {
    }

    /// <summary>
    /// 从对象池取出元素并重置。
    /// <para/>内部按运行时类型分派：
    /// <list type="bullet">
    /// <item><c>Vector3[]</c>：<c>Array.Copy</c> 整体拷贝，最快。</item>
    /// <item><c>List&lt;Vector3&gt;</c>：直接索引，无接口虚调用。</item>
    /// <item><c>IReadOnlyList&lt;Vector3&gt;</c>：接口索引（<c>Vector3</c> 值类型，无装箱）。</item>
    /// <item><c>IReadOnlyCollection&lt;Vector3&gt;</c>：预分配 <c>Count</c> 后 <c>foreach</c>。</item>
    /// <item>纯 <c>IEnumerable&lt;Vector3&gt;</c>：<c>foreach</c> 按需扩容。</item>
    /// </list>
    /// </summary>
    internal static CubicSplineData Spawn<T>(T points, bool closed) where T : IEnumerable<Vector3> =>
        Pools.cubicSplinePool.Rent().Reset(points, closed);

    /// <summary>
    /// 返还给对象池：
    /// </summary>
    internal void Return() => Pools.cubicSplinePool.Return(this);

    public int SegmentCount => _closed ? _points.Count : _points.Count - 1;
    public int PointCount => _points.Count;

    /// <summary>
    /// 重置并重新求解。
    /// </summary>
    CubicSplineData Reset<T>(T points, bool closed) where T : IEnumerable<Vector3>
    {
        _closed = closed;
        _points.Clear();
        _points.FillFrom(points); // T : IEnumerable<Vector3>，T 推断为 points 的类型

        Solve();
        return this;
    }

    /// <summary>
    /// 归还池前清空状态。RefList 的数组引用保留，下次 Reset 复用。
    /// </summary>
    internal void OnReturn()
    {
        _points.Clear();
        _m.Clear();
        _a.Clear();
        _b.Clear();
        _c.Clear();
        _d.Clear();
        _closed = false;
    }

    /// <summary>
    /// 按归一化参数 t（0-1）求值。
    /// </summary>
    public Vector3 At(float t)
    {
        var n = _points.Count;
        var segCount = SegmentCount;

        if (segCount <= 0) return n > 0 ? _points[0] : Vector3.zero;

        var scaled = t * segCount;
        var seg = Mathf.Min(Mathf.FloorToInt(scaled), segCount - 1);
        var segT = scaled - seg;

        var p0 = _points[seg];
        var p1 = _points[(seg + 1) % n];
        var m0 = _m[seg];
        var m1 = _m[(seg + 1) % n];

        return CubicSplinePoint(p0, p1, m0, m1, segT);
    }

    /// <summary>
    /// 按 <paramref name="segmentsPerSegment"/> 采样曲线点。
    /// </summary>
    public Vector3[] GetSamples(int segmentsPerSegment)
    {
        var segCount = SegmentCount;
        var total = segCount * segmentsPerSegment + (_closed ? 0 : 1);
        var result = new Vector3[total];
        var idx = 0;

        for (var i = 0; i < segCount; i++)
        {
            var last = (_closed && i == segCount - 1) ? segmentsPerSegment - 1 : segmentsPerSegment;

            for (var s = 0; s <= last; s++)
            {
                var t = (i + s / (float)segmentsPerSegment) / segCount;
                result[idx++] = At(t);
            }
        }

        if (idx < total) Array.Resize(ref result, idx);

        return result;
    }

    /// <summary>
    /// 求解二阶导 m（复用 scratch 缓冲）。
    /// </summary>
    void Solve()
    {
        var n = _points.Count;

        _m.Clear();
        _m.EnsureExtra(n);

        if (n < 2) return;

        if (!_closed)
        {
            if (n == 2)
            {
                for (var i = 0; i < n; i++) _m.Add(Vector3.zero);
                return;
            }

            var count = n - 2;

            _a.Clear();
            _a.EnsureExtra(count);
            _b.Clear();
            _b.EnsureExtra(count);
            _c.Clear();
            _c.EnsureExtra(count);
            _d.Clear();
            _d.EnsureExtra(count);

            for (var i = 0; i < count; i++)
            {
                _a.Add(1f);
                _b.Add(4f);
                _c.Add(1f);
                _d.Add(6f * (_points[i + 2] - 2f * _points[i + 1] + _points[i]));
            }

            for (var i = 1; i < count; i++)
            {
                var w = _a[i] / _b[i - 1];
                _b[i] -= w * _c[i - 1];
                _d[i] -= w * _d[i - 1];
            }

            for (var i = 0; i < n; i++) _m.Add(Vector3.zero);

            _m[n - 2] = _d[count - 1] / _b[count - 1];

            for (var i = count - 2; i >= 0; i--)
                _m[i + 1] = (_d[i] - _c[i] * _m[i + 2]) / _b[i];
        }
        else
        {
            _a.Clear();
            _a.EnsureExtra(n);
            _b.Clear();
            _b.EnsureExtra(n);
            _c.Clear();
            _c.EnsureExtra(n);
            _d.Clear();
            _d.EnsureExtra(n);

            for (var i = 0; i < n; i++)
            {
                _a.Add(1f);
                _b.Add(4f);
                _c.Add(1f);
                _d.Add(6f * (_points[(i + 2) % n] - 2f * _points[(i + 1) % n] + _points[i]));
            }

            for (var i = 1; i < n; i++)
            {
                var w = _a[i] / _b[i - 1];
                _b[i] -= w * _c[i - 1];
                _d[i] -= w * _d[i - 1];
            }

            for (var i = 0; i < n; i++) _m.Add(Vector3.zero);

            _m[n - 1] = _d[n - 1] / _b[n - 1];

            for (var i = n - 2; i >= 0; i--)
                _m[i] = (_d[i] - _c[i] * _m[i + 1]) / _b[i];
        }
    }

    static Vector3 CubicSplinePoint(Vector3 p0, Vector3 p1, Vector3 m0, Vector3 m1, float t)
    {
        var t2 = t * t;
        var t3 = t2 * t;

        var h00 = 2f * t3 - 3f * t2 + 1f;
        var h10 = t3 - 2f * t2 + t;
        var h01 = -2f * t3 + 3f * t2;
        var h11 = t3 - t2;

        return h00 * p0 + h10 * m0 + h01 * p1 + h11 * m1;
    }
}