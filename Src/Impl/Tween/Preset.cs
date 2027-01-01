#if EASYANI_TMP
using TMPro;
#endif
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace EasyAniLib
{
    partial struct Ani
    {
#region FloatingText

#if EASYANI_TMP
        internal static Ani TmpPool(TMP_Text prefab, NumText text, Transform parent, float time, string id)
        {
            var ani = Pool(prefab.gameObject, time, parent, id);
            // 这里我们复用compos数据，保证在pool元素return时也不会清空，因为go
            // 没变：
            (ani.core.compos.tmp ??= ani.go.GetComponent<TMP_Text>()).text = text.Text();
            return ani;
        }
#endif

        internal static Ani TextPool(Text prefab, NumText text, Transform parent, float time, string id)
        {
            var ani = Pool(prefab.gameObject, time, parent, id);
            (ani.core.compos.text ??= ani.go.GetComponent<Text>()).text = text.Text();
            return ani;
        }

        Ani ArcTextAndSet(Vector3 headPos, Vector3 planeNormal, Vector3 startDir, float sweepDeg, bool clockwise, float radius, Ease ease, bool local, object target)
        {
            // 1. 构造平面
            var plane = Quaternion.LookRotation(planeNormal, Vector3.up);

            // 2. 把 startDir 投影到平面，算起始角
            var u = plane * Vector3.right;
            var v = plane * Vector3.up;
            var startAngle = Mathf.Atan2(Vector3.Dot(startDir, v), Vector3.Dot(startDir, u)) * Mathf.Rad2Deg;
            var endAngle = startAngle + (clockwise ? -sweepDeg : sweepDeg);

            // 3. 圆心 = headPos - startDir.normalized * radius
            var center = headPos - startDir.normalized * radius;

            return ArcAndSet(center, radius, startAngle, endAngle, 0, clockwise, plane, local, target, nameof(ArcText))
                .EaseMode(ease).HideOnEnd();
        }

        // 这个套用的实现有点不太对，比如toRight时90效果应该是设置到-90才是想要的：
        // public Ani ArcText2D(Vector3 headPos, float sweepDeg = 90f, bool toLeft = true, 
        //     float radius = 0.5f, Ease ease = Ease.OutCubic, bool local = false, object target = null)
        // {
        //     // 2D 俯视角：XY 平面，startDir = +X（toLeft）或 -X（toRight）
        //     var planeNormal = Vector3.forward;  // XY 平面法线
        //     var startDir = toLeft ? Vector3.right : Vector3.left;
        //
        //     return ArcText(headPos, planeNormal, startDir, sweepDeg, !toLeft, radius, ease, local, target);
        // }

        Ani ArcText2DAndSet(Vector3 headPos, float swapDeg, bool toLeft, float radius, Ease ease, bool local, object target)
        {
            float startAngle, endAngle;

            // 如果是左边，那么起始从0度开始：
            if (toLeft)
            {
                startAngle = 0;

                // 那么终角等于扫过的角度：
                endAngle = Mathf.Abs(swapDeg);

                // 那么此时圆心在左边：
                headPos.x -= radius;
            }
            else
            {
                startAngle = 180;
                endAngle = 180 + Mathf.Abs(swapDeg);

                // 那么此时圆心在左边：
                headPos.x += radius;
            }

            return ArcAndSet(headPos, radius, startAngle, endAngle, 0, !toLeft, default, local, target, nameof(ArcText2D))
                .EaseMode(ease).HideOnEnd();
        }

#endregion

#region MovePoints

        // 设置归还list：
        internal Ani SetReturnList(List<Vector3> list) => OnReturn(static c => Pools.ReturnVec3List(c.arg), list);

        internal Ani MoveTarget(object target, Vector3 from, Vector3 to, bool local, string method = nameof(Preset.MovePoints))
        {
            return target switch
            {
                Rigidbody rb => RbMove(rb, from, to, method),
                Rigidbody2D rb => Rb2DMove(rb, from, to, method),
                RectTransform rts => RtsMove(rts, from, to, method),

                // 否则默认为ts的move：
                _ => Move(from, to).Local(local)
            };
        }

        // 必要的是否配置最后的 close 段：
        internal Ani TryCfgClose(bool close, float speed, object target, Vector3 pn, Vector3 p0, bool local, Ease ease) =>
            CfgIf(close, static c =>
                c.ani.Stage(c.arg.speed.GetTime(c.arg.pn, c.arg.p0)).MoveTarget(c.arg.target, c.arg.pn, c.arg.p0, c.arg.local).EaseMode(c.arg.ease), (speed, target, pn, p0, local, ease));

        internal Ani ConfigStages(Action<IndexCtx> config, object arg)
        {
            if (config == null) return this;

            // 这里阶段下标就是这个i：
            for (var i = 0; i < stageCount; i++)
                config(new(this[i], i, arg));

            return this;
        }

        internal Ani MoveYoyoImpl(object target, Vector3 a, Vector3 b, bool local, Ease ease, int times) =>
            MoveTarget(target, a, b, local).EaseMode(ease).LoopYoyo(times);

#endregion

#region SpecialRotate

        // 像手臂一样来回摇摆的效果，内部实现只用了一个阶段，这个属于辅助
        // 设置，需要先写上一个tween 比如rotateBy：
        Ani SwingImpl(int times)
        {
            // 这里我们需要在每两轮时完成时换一个方向：
            return OnStageCompleteAndSet(Cb.From(static c =>
                {
                    // 我们在偶数轮时打开reverse：
                    if (c.ani.evenRound) c.ani.NegativeBy(!c.ani.negativeBy);
                }, null, nameof(Swing)))
                // 注意这里是odd，不是even
                .ResetOnStage(Round.Odd)
                .LoopYoyo(times);
        }

#endregion

#region Physics

        internal Ani MoveBy(object target, Vector3 offset, bool local, string method)
        {
            switch (target)
            {
                case Rigidbody rb:
                {
                    var from = rb.position;
                    return RbMove(rb, from, from + offset, method);
                }
                case Rigidbody2D rb:
                {
                    var from = rb.position;
                    return Rb2DMove(rb, from, from + (Vector2)offset, method);
                }
                case RectTransform rts:
                {
                    var from = rts.anchoredPosition;
                    return RtsMove(rts, from, from + (Vector2)offset, method);
                }
                default:
                {
                    // 这里先获得ts：
                    // 不是ts，那么判断go：
                    var ts = target as Transform ?? (go == null ?
                        throw Log.NewMissingReferenceException($"Ani \"{name}\" 在调用 {method} 时，{nameof(target)} 使用 {nameof(Transform)} 时找不到 GameObject")
                        : this.ts);

                    var from = local ? ts.localPosition : ts.position;
                    return Move(from, from + offset).Local(local);
                }
            }
        }

#endregion

#region PunchShake

        // ---------------- 静态实现 ----------------

        internal static Ani PunchAndSet<T, U>(RawGetter<T, Vector3> targetGetter, Setter<Vector3, U> setter,
            T getterArg, U setterArg, Vector3 direction, float time, int vibrato, float elasticity, GameObject go)
        {
            CheckTime(time, nameof(Preset.Punch), go);

            elasticity = Mathf.Clamp01(elasticity);

            var magnitude = direction.magnitude;
            var length = Mathf.Max(2, (int)(vibrato * time));
            var step = magnitude / length;
            var scale = 2f / (length + 1);

            var start = targetGetter(getterArg);
            var accumulated = Vector3.zero;
            var mag = magnitude;

            Ani ani = default;
            var first = true;

            for (var i = 0; i < length; i++)
            {
                var duration = time * ((i + 1) / (float)length) * scale;

                Vector3 offset;

                if (i < length - 1)
                {
                    offset = i != 0 ? i % 2 == 0 ? Vector3.ClampMagnitude(direction, mag)
                            : -Vector3.ClampMagnitude(direction, mag * elasticity)
                        : direction;

                    mag -= step;
                }
                else offset = Vector3.zero;

                var from = start + accumulated;
                accumulated += offset;
                var to = start + accumulated;

                ani = first
                    ? Stage(duration, go).CustomVec3Setter(from, to, setter, setterArg, nameof(Preset.Punch))
                    : ani.Stage(duration).CustomVec3Setter(from, to, setter, setterArg, nameof(Preset.Punch));

                first = false;
            }

            return ani;
        }

        internal static Ani ShakeAndSet<T, U>(RawGetter<T, Vector3> targetGetter, Setter<Vector3, U> setter,
            T getterArg, U setterArg, float magnitude, float time, int vibrato, float randomness,
            bool ignoreZAxis, bool fadeOut, ShakeMode mode, GameObject go)
        {
            CheckTime(time, nameof(Preset.Shake), go);

            var length = Mathf.Max(2, (int)(vibrato * time));
            var mag = magnitude;
            var step = mag / length;
            var scale = fadeOut ? 2f / (length + 1) : 1f;

            var start = targetGetter(getterArg);
            var accumulated = Vector3.zero;
            var degrees = Random.Range(0f, 360f);

            var dirX = 0f;
            var dirY = 0f;
            var dirZ = 0f;

            Ani ani = default;
            var first = true;

            for (var i = 0; i < length; i++)
            {
                var duration = fadeOut
                    ? time * ((i + 1) / (float)length) * scale
                    : time / length;

                Vector3 offset;

                if (i < length - 1)
                {
                    offset = mode switch
                    {
                        ShakeMode.Full => NextFull(randomness, ignoreZAxis, mag, ref degrees),
                        ShakeMode.Harmonic => NextHarmonic(randomness, ignoreZAxis, mag, ref degrees),
                        ShakeMode.Alternating => NextAlternating(ref degrees, ignoreZAxis, mag),
                        ShakeMode.Positive => NextPositive(randomness, ignoreZAxis, mag, ref degrees),
                        ShakeMode.PerAxis => NextPerAxis(randomness, ignoreZAxis, mag, ref dirX, ref dirY, ref dirZ),
                        ShakeMode.Smooth => NextSmooth(randomness, ignoreZAxis, mag, ref degrees),
                        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
                    };

                    if (fadeOut) mag -= step;
                }
                else
                {
                    offset = Vector3.zero;
                }

                var from = start + accumulated;
                accumulated += offset;
                var to = start + accumulated;

                ani = first
                    ? Stage(duration, go).CustomVec3Setter(from, to, setter, setterArg, nameof(Preset.Shake))
                    : ani.Stage(duration).CustomVec3Setter(from, to, setter, setterArg, nameof(Preset.Shake));

                first = false;
            }

            return ani;
        }

        static void CheckTime(float time, string method, GameObject go)
        {
            if (time <= 0f)
                throw Log.NewArgumentOutOfRangeException(nameof(time), $"{(go == null ? "" : "游戏对象 \"" + go.name + " \"")}在调用 {method} 时 {nameof(time)} 不能小于等于0");
        }

        // ---------------- Shake 各模式 ----------------

        static Vector3 NextFull(float randomness, bool ignoreZAxis, float mag, ref float state)
        {
            state -= 180f + Random.Range(-randomness, randomness);
            return FromDegrees(state, ignoreZAxis, mag);
        }

        static Vector3 NextHarmonic(float randomness, bool ignoreZAxis, float mag, ref float state)
        {
            state -= 180f + Random.Range(0f, randomness);
            return FromDegrees(state, ignoreZAxis, mag);
        }

        static Vector3 NextAlternating(ref float state, bool ignoreZAxis, float mag)
        {
            state += 180f;
            return FromDegrees(state, ignoreZAxis, mag);
        }

        static Vector3 NextPositive(float randomness, bool ignoreZAxis, float mag, ref float state)
        {
            state += Random.Range(0f, randomness);
            return FromDegrees(state, ignoreZAxis, mag);
        }

        static Vector3 NextPerAxis(float randomness, bool ignoreZAxis, float mag,
            ref float dirX, ref float dirY, ref float dirZ)
        {
            var r = randomness * Mathf.Deg2Rad;
            dirX += Random.Range(-r, r);
            dirY += Random.Range(-r, r);

            if (ignoreZAxis) dirZ = 0f;
            else dirZ += Random.Range(-r, r);

            return new Vector3(Mathf.Cos(dirX),
                Mathf.Cos(dirY),
                ignoreZAxis ? 0f : Mathf.Cos(dirZ)) * mag;
        }

        static Vector3 NextSmooth(float randomness, bool ignoreZAxis, float mag, ref float state)
        {
            state -= 180f + Random.Range(-randomness * 0.5f, randomness * 0.5f);
            return FromDegrees(state, ignoreZAxis, mag);
        }

        static Vector3 FromDegrees(float degrees, bool ignoreZAxis, float mag)
        {
            if (ignoreZAxis)
            {
                var rad = degrees * Mathf.Deg2Rad;
                return new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * mag;
            }

            return Quaternion.AngleAxis(degrees, Vector3.up) * Vector3.right * mag;
        }

#endregion
    }

    partial class Preset
    {
#region MovePoints

        internal static float GetTime(this float speed, Vector3 p1, Vector3 p2) => Vector3.Distance(p1, p2) / speed;

        static ArgumentException NewOverThreeElmsException() => Log.NewArgumentException($"在调用 {nameof(MovePoints)} 时集合至少要有 3 个元素");

        static Ani MovePointsImpl<I>(GameObject go, I points, float speed, int rounds,
            Ease ease, bool close, object target, bool local, Action<IndexCtx> config, object arg)
            where I : IEnumerable<Vector3>
            => MovePointsCore<Vector3, I>(go, points, static p => p, speed, rounds, ease, close, target, local, config, arg);

        static Ani MovePointsTsImpl<I>(GameObject go, I points, float speed, int rounds,
            Ease ease, bool close, object target, bool local, Action<IndexCtx> config, object arg)
            where I : IEnumerable<Transform>
            => MovePointsCore<Transform, I>(go, points, static t => t.position, speed, rounds, ease, close, target, local, config, arg);

        // ===== 核心 1：IReadOnlyList<T> =====
        static Ani MovePointsCore<T>(GameObject go, IReadOnlyList<T> points, Func<T, Vector3> getPos,
            float speed, int rounds, Ease ease, bool close, object target, bool local,
            Action<IndexCtx> config, object arg)
        {
            if (points == null) throw new ArgumentNullException(nameof(points));

            var count = points.Count;

            if (count < 3)
                throw NewOverThreeElmsException();

            Ani ani = default;

            for (var i = 0; i < count - 1; i++)
            {
                var from = getPos(points[i]);
                var to = getPos(points[i + 1]);
                var duration = speed.GetTime(from, to);

                ani = (i == 0 ? Ani.Stage(duration, go) : ani.Stage(duration))
                    .MoveTarget(target, from, to, local).EaseMode(ease);
            }

            return ani.TryCfgClose(close, speed, target, getPos(points[count - 1]), getPos(points[0]), local, ease)
                .Loop(rounds).ConfigStages(config, arg);
        }

        // ===== 核心 2：IEnumerable<T> =====
        static Ani MovePointsCore<T, I>(GameObject go, I points, Func<T, Vector3> getPos,
            float speed, int rounds, Ease ease, bool close, object target, bool local,
            Action<IndexCtx> config, object arg) where I : IEnumerable<T>
        {
            if (points == null) throw new ArgumentNullException(nameof(points));

            if (Utils.IsRef<I>() && points is IReadOnlyList<T> list)
                return MovePointsCore(go, list, getPos, speed, rounds, ease, close, target, local, config, arg);

            using var e = points.GetEnumerator();

            if (!e.MoveNext()) throw NewOverThreeElmsException();

            var p0 = getPos(e.Current);

            if (!e.MoveNext()) throw NewOverThreeElmsException();

            var p1 = getPos(e.Current);

            if (!e.MoveNext()) throw NewOverThreeElmsException();

            var p2 = getPos(e.Current);

            var ani = Ani.Stage(speed.GetTime(p0, p1), go)
                .MoveTarget(target, p0, p1, local).EaseMode(ease)
                .Stage(speed.GetTime(p1, p2))
                .MoveTarget(target, p1, p2, local).EaseMode(ease);

            var prev = p2;

            while (e.MoveNext())
            {
                var cur = getPos(e.Current);

                ani = ani.Stage(speed.GetTime(prev, cur))
                    .MoveTarget(target, prev, cur, local).EaseMode(ease);
                prev = cur;
            }

            return ani.TryCfgClose(close, speed, target, prev, p0, local, ease)
                .Loop(rounds).ConfigStages(config, arg);
        }

#endregion

#region RotatePingPong

        static Ani RotatePingPongImpl(GameObject go, Vector3 a, Vector3 b, Ease ease, int times, float time)
        {
            CheckGoNotNull(go, nameof(RotatePingPong));
            CheckTime(go, nameof(RotatePingPong), time);

            if (a == b)
                throw Log.NewArgumentException($"GameObject  {go.name}  在调用 {nameof(RotatePingPong)} 系列函数时，AB角度不能相等");

            // 用欧拉角比较当前旋转
            var cur = go.transform.eulerAngles;

            // 已经在 A：
            if (cur == a) return Ani.Stage(time, go).RotateYoyo(a, b, ease, times);

            // 已经在 B：
            if (cur == b) return Ani.Stage(time, go).RotateYoyo(b, a, ease, times);

            var qa = Quaternion.Euler(a);

            // 注意这里的角度比如0 0 0到0 0 360返回的是0，179到-181也是0，就是走的最短路径，
            // 这就意味着有些角度对没法正确处理，所以干脆认为这是Feature 不是Bug：
            var abAngle = Quaternion.Angle(qa, Quaternion.Euler(b));

            if (abAngle == 0)

                // 给个友好的提示：
                Log.Warning($"在调用 {nameof(RotatePingPong)} 时，AB两个欧拉角最终姿态一致，此时当前Ani将不会运动。");

            // A → B 的角速度，计算角度就是距离：
            var speed = abAngle / time; // 度 / 秒 

            // 当前 → A 需要的时间
            var duration = Quaternion.Angle(Quaternion.Euler(cur), qa) / speed;

            return Ani.Stage(duration, go).RotateEulerTo(a).EaseMode(ease)
                .Stage(time).RotateYoyo(a, b, ease, times);
        }

#endregion

#region PingPong

        // PingPong 的核心实现。
        // 逻辑：
        // 1. 根据 A→B 的时间和距离计算速度。
        // 2. 如果当前点不在 A，则先移动到 A。
        // 3. 然后无限往返 A ↔ B。
        static Ani PingPongImpl(GameObject go, Vector3 a, Vector3 b, Ease ease, int times,
            float time, object target, bool local)
        {
            CheckPingPongArgs(go, a, b, time, nameof(PingPong));

            // 先获得当前pos：
            var pos = go.transform.position;

            // 如果等于A点：那么 B -> A 这样循环：
            if (pos == a) return Ani.Stage(time, go).MoveYoyo(a, b, ease, times, target, local);

            // 如果等于B点：那么 A -> B 这样循环：
            if (pos == b) return Ani.Stage(time, go).MoveYoyo(b, a, ease, times, target, local);

            var speed = Vector3.Distance(a, b) / time;

            // 否则先从当前位置找到A，再B这样，即 P → A → B：
            // 我们先算出前面小段的时间，因为A在前面，所以先移动到A，不管有多远：
            var duration = Vector3.Distance(pos, a) / speed;

            var ani = Ani.Stage(duration, go);

            return ani.MoveTarget(target, pos, a, local).EaseMode(ease)
                .Stage(time).MoveYoyoImpl(target, a, b, local, ease, times);
        }

        static void CheckPingPongArgs(GameObject go, Vector3 a, Vector3 b, float time, string method)
        {
            // go不能为null：
            CheckGoNotNull(go, method);

            // time不能小于等于0：
            CheckTime(go, method, time);

            // AB 不能为同一个点，否则速度为零，无法运动：
            CheckABNotEqual(go, a, b, method);
        }

        static void CheckABNotEqual(GameObject go, Vector3 a, Vector3 b, string method)
        {
            if (a == b) throw Log.NewArgumentException($"GameObject  {go.name}  在调用 {method} 系列函数时，AB不能为同一个点");
        }

        static void CheckGoNotNull(GameObject go, string method)
        {
            if (go is null) throw Log.NewArgumentNullException(nameof(go), $"在调用 {method} 系列函数时， {nameof(go)} 不能为null");
        }

        static void CheckTime(GameObject go, string method, float time)
        {
            if (time <= 0) throw Log.NewArgumentOutOfRangeException(nameof(time), $"GameObject  {go.name}  在调用 {method} 系列函数时， {nameof(time)} 不能小于等于0");
        }

#endregion
    }
}