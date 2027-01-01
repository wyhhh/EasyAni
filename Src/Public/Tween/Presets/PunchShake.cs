using System;
using UnityEngine;

namespace EasyAniLib
{
    partial class Preset
    {
#region PunchShake

        /// <summary>
        /// 冲击回弹（Punch）：沿 direction 猛地冲一下再弹回，正负交替、幅度递减、节奏递减，最终回到起始值。
        /// <para/>
        /// getter / setter 指定任意 Vector3 属性。内部从 Stage 开始，自己创建全部阶段。
        /// </summary>
        /// <param name="getter">读取当前值。创建时读一次作为起始值。</param>
        /// <param name="setter">写入值。每段调用一次。</param>
        /// <param name="getterArg">getter 参数是？</param>
        /// <param name="setterArg">setter 参数是？</param>
        /// <param name="direction">冲击方向和强度。</param>
        /// <param name="vibrato">震动次数。段数 = max(2, vibrato * time)。</param>
        /// <param name="elasticity">回弹强度（0~1）。1 时正反振幅对称，0 时只往正方向冲。</param>
        /// <param name="time">总时长（秒）。</param>
        /// <param name="go">绑定的游戏对象是？</param>
        public static Ani Punch<T, U>(RawGetter<T, Vector3> getter, Setter<Vector3, U> setter,
            T getterArg, U setterArg, Vector3 direction, int vibrato = 10, float elasticity = 1f,
            float time = 1, GameObject go = null) => Ani.PunchAndSet(getter, setter, getterArg, setterArg, direction, time, vibrato, elasticity, go);

        /// <summary>
        /// 随机抖动（Shake）：随机方向、幅度递减、节奏递减，最终回到起始值。
        /// <para/>
        /// getter / setter 指定任意 Vector3 属性。内部从 Stage 开始，自己创建全部阶段。
        /// <para/>
        /// 此重载取 strength 的 magnitude 作为抖动强度，不做每轴独立限制。
        /// </summary>
        /// <param name="getter">读取当前值。创建时读一次作为起始值。</param>
        /// <param name="setter">写入值。每段调用一次。</param>
        /// <param name="getterArg">getter 参数是？</param>
        /// <param name="setterArg">setter 参数是？</param>
        /// <param name="strength">抖动强度。取 magnitude 作为统一强度。</param>
        /// <param name="vibrato">震动次数。段数 = max(2, vibrato * time)。</param>
        /// <param name="randomness">随机度（0~180）。</param>
        /// <param name="ignoreZAxis">true 时只在 XY 平面抖动，false 时 3D 随机。</param>
        /// <param name="fadeOut">true 时幅度和节奏在时长内平滑衰减。</param>
        /// <param name="mode">随机模式，见 <see cref="ShakeMode"/>。</param>
        /// <param name="time">总时长（秒）。</param>
        /// <param name="go">绑定的游戏对象是？</param>
        public static Ani Shake<T, U>(RawGetter<T, Vector3> getter, Setter<Vector3, U> setter,
            T getterArg, U setterArg, Vector3 strength, int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            float time = 1, GameObject go = null) => Ani.ShakeAndSet(getter, setter, getterArg, setterArg, strength.magnitude, time, vibrato, randomness, ignoreZAxis, fadeOut, mode, go);

        /// <summary>随机抖动（Shake）。统一强度。</summary>
        public static Ani Shake<T, U>(RawGetter<T, Vector3> getter, Setter<Vector3, U> setter,
            T getterArg, U setterArg, float strength, int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            float time = 1, GameObject go = null)
            => Ani.ShakeAndSet(getter, setter, getterArg, setterArg, strength, time, vibrato, randomness, ignoreZAxis, fadeOut, mode, go);

#endregion

#region PunchShake-Transform

        /// <summary>Transform 的 Punch，作用于 position / localPosition。</summary>
        public static Ani PunchPosition(this Transform ts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => local ? Punch(static ts => ts.localPosition,
                    static c => c.arg.localPosition = c.val,
                    ts, ts, direction, vibrato, elasticity, time, ts.gameObject)
                : Punch(static ts => ts.position,
                    static c => c.arg.position = c.val,
                    ts, ts, direction, vibrato, elasticity, time, ts.gameObject);

        /// <summary>自动播放：Transform 的 Punch，作用于 position / localPosition。</summary>
        public static Ani DOPunchPosition(this Transform ts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => ts.PunchPosition(direction, vibrato, elasticity, local, time).DoRaw();

        /// <summary>Transform 的 Punch，作用于 localScale。</summary>
        public static Ani PunchScale(this Transform ts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static ts => ts.localScale,
                static c => c.arg.localScale = c.val,
                ts, ts, direction, vibrato, elasticity, time, ts.gameObject);

        /// <summary>自动播放：Transform 的 Punch，作用于 localScale。</summary>
        public static Ani DOPunchScale(this Transform ts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => ts.PunchScale(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>Transform 的 Punch，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani PunchRotation(this Transform ts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = true, float time = 1)
            => local ? Punch(static ts => ts.localEulerAngles,
                    static c => c.arg.localEulerAngles = c.val,
                    ts, ts, direction, vibrato, elasticity, time, ts.gameObject)
                : Punch(static ts => ts.eulerAngles,
                    static c => c.arg.eulerAngles = c.val,
                    ts, ts, direction, vibrato, elasticity, time, ts.gameObject);

        /// <summary>自动播放：Transform 的 Punch，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani DOPunchRotation(this Transform ts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => ts.PunchRotation(direction, vibrato, elasticity, local, time).DoRaw();

// ============================================================
// Shake — Transform
// ============================================================

        /// <summary>Transform 的 Shake，作用于 position / localPosition。</summary>
        public static Ani ShakePosition(this Transform ts, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true, bool fadeOut = true,
            ShakeMode mode = ShakeMode.Full, bool local = false, float time = 1)
            => local ? Shake(static ts => ts.localPosition,
                    static c => c.arg.localPosition = c.val,
                    ts, ts, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, ts.gameObject)
                : Shake(static ts => ts.position,
                    static c => c.arg.position = c.val,
                    ts, ts, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, ts.gameObject);

        /// <summary>自动播放：Transform 的 Shake，作用于 position / localPosition。</summary>
        public static Ani DOShakePosition(this Transform ts, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, bool local = false, float time = 1)
            => ts.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time).DoRaw();

        /// <summary>Transform 的 Shake，作用于 localScale。</summary>
        public static Ani ShakeScale(this Transform ts, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static ts => ts.localScale,
                static c => c.arg.localScale = c.val,
                ts, ts, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, ts.gameObject);

        /// <summary>自动播放：Transform 的 Shake，作用于 localScale。</summary>
        public static Ani DOShakeScale(this Transform ts, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => ts.ShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>Transform 的 Shake，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani ShakeRotation(this Transform ts, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, bool local = true, float time = 1)
            => local ? Shake(static ts => ts.localEulerAngles,
                    static c => c.arg.localEulerAngles = c.val,
                    ts, ts, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, ts.gameObject)
                : Shake(static ts => ts.eulerAngles,
                    static c => c.arg.eulerAngles = c.val,
                    ts, ts, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, ts.gameObject);

        /// <summary>自动播放：Transform 的 Shake，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani DOShakeRotation(this Transform ts, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => ts.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time).DoRaw();

#endregion

#region PunchShake-RectTransform

        /// <summary>RectTransform 的 Punch，作用于 anchoredPosition。</summary>
        public static Ani PunchAnchorPos(this RectTransform rts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static rts => rts.anchoredPosition,
                static c => c.arg.anchoredPosition = c.val,
                rts, rts, direction, vibrato, elasticity, time, rts.gameObject);

        /// <summary>自动播放：RectTransform 的 Punch，作用于 anchoredPosition。</summary>
        public static Ani DOPunchAnchorPos(this RectTransform rts, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => rts.PunchAnchorPos(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>RectTransform 的 Shake，作用于 anchoredPosition。</summary>
        public static Ani ShakeAnchorPos(this RectTransform rts, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static rts => rts.anchoredPosition,
                static c => c.arg.anchoredPosition = c.val,
                rts, rts, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, rts.gameObject);

        /// <summary>自动播放：RectTransform 的 Shake，作用于 anchoredPosition。</summary>
        public static Ani DOShakeAnchorPos(this RectTransform rts, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => rts.ShakeAnchorPos(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

#endregion

#region PunchShake-Rigidbody

        /// <summary>Rigidbody 的 Punch，作用于 position（走 MovePosition）。</summary>
        public static Ani PunchPosition(this Rigidbody rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static rb => rb.position,
                static c => c.arg.MovePosition(c.val),
                rb, rb, direction, vibrato, elasticity, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody 的 Punch，作用于 position（走 MovePosition）。</summary>
        public static Ani DOPunchPosition(this Rigidbody rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => rb.PunchPosition(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>Rigidbody 的 Punch，作用于 rotation（走 MoveRotation）。</summary>
        public static Ani PunchRotation(this Rigidbody rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static rb => rb.rotation.eulerAngles,
                static c => c.arg.MoveRotation(Quaternion.Euler(c.val)),
                rb, rb, direction, vibrato, elasticity, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody 的 Punch，作用于 rotation（走 MoveRotation）。</summary>
        public static Ani DOPunchRotation(this Rigidbody rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => rb.PunchRotation(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>Rigidbody 的 Shake，作用于 position（走 MovePosition）。</summary>
        public static Ani ShakePosition(this Rigidbody rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static rb => rb.position,
                static c => c.arg.MovePosition(c.val),
                rb, rb, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody 的 Shake，作用于 position（走 MovePosition）。</summary>
        public static Ani DOShakePosition(this Rigidbody rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => rb.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>Rigidbody 的 Shake，作用于 rotation（走 MoveRotation）。</summary>
        public static Ani ShakeRotation(this Rigidbody rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static rb => rb.rotation.eulerAngles,
                static c => c.arg.MoveRotation(Quaternion.Euler(c.val)),
                rb, rb, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody 的 Shake，作用于 rotation（走 MoveRotation）。</summary>
        public static Ani DOShakeRotation(this Rigidbody rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => rb.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

#endregion

#region PunchShake-Rigidbody2D

        /// <summary>Rigidbody2D 的 Punch，作用于 position（走 MovePosition）。</summary>
        public static Ani PunchPosition(this Rigidbody2D rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static rb => (Vector3)rb.position,
                static c => c.arg.MovePosition((Vector2)c.val),
                rb, rb, direction, vibrato, elasticity, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody2D 的 Punch，作用于 position（走 MovePosition）。</summary>
        public static Ani DOPunchPosition(this Rigidbody2D rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => rb.PunchPosition(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>Rigidbody2D 的 Punch，作用于 rotation（Z 轴欧拉角，直接设）。</summary>
        public static Ani PunchRotation(this Rigidbody2D rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static rb => new Vector3(0, 0, rb.rotation),
                static c => c.arg.rotation = c.val.z,
                rb, rb, new Vector3(0, 0, direction.z), vibrato, elasticity, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody2D 的 Punch，作用于 rotation（Z 轴欧拉角）。</summary>
        public static Ani DOPunchRotation(this Rigidbody2D rb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => rb.PunchRotation(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>Rigidbody2D 的 Shake，作用于 position（走 MovePosition）。</summary>
        public static Ani ShakePosition(this Rigidbody2D rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static rb => (Vector3)rb.position,
                static c => c.arg.MovePosition(c.val),
                rb, rb, strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody2D 的 Shake，作用于 position（走 MovePosition）。</summary>
        public static Ani DOShakePosition(this Rigidbody2D rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => rb.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>Rigidbody2D 的 Shake，作用于 rotation（Z 轴欧拉角，直接设）。</summary>
        public static Ani ShakeRotation(this Rigidbody2D rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static rb => new Vector3(0, 0, rb.rotation),
                static c => c.arg.rotation = c.val.z,
                rb, rb, new Vector3(0, 0, strength.z), vibrato, randomness, ignoreZAxis, fadeOut, mode, time, rb.gameObject);

        /// <summary>自动播放：Rigidbody2D 的 Shake，作用于 rotation（Z 轴欧拉角）。</summary>
        public static Ani DOShakeRotation(this Rigidbody2D rb, Vector3 strength,
            int vibrato = 10, float randomness = 90f, bool ignoreZAxis = true,
            bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => rb.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

#endregion

#region PunchShake-GameObject

        /// <summary>GameObject 的 Punch，作用于 position / localPosition。自动找 Transform。</summary>
        public static Ani PunchPosition(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => go.transform.PunchPosition(direction, vibrato, elasticity, local, time);

        /// <summary>自动播放：GameObject 的 Punch，作用于 position / localPosition。</summary>
        public static Ani DOPunchPosition(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => go.transform.DOPunchPosition(direction, vibrato, elasticity, local, time);

        /// <summary>GameObject 的 Punch，作用于 localScale。自动找 Transform。</summary>
        public static Ani PunchScale(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.transform.PunchScale(direction, vibrato, elasticity, time);

        /// <summary>自动播放：GameObject 的 Punch，作用于 localScale。</summary>
        public static Ani DOPunchScale(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.transform.DOPunchScale(direction, vibrato, elasticity, time);

        /// <summary>GameObject 的 Punch，作用于 eulerAngles / localEulerAngles。自动找 Transform。</summary>
        public static Ani PunchRotation(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => go.transform.PunchRotation(direction, vibrato, elasticity, local, time);

        /// <summary>自动播放：GameObject 的 Punch，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani DOPunchRotation(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => go.transform.DOPunchRotation(direction, vibrato, elasticity, local, time);

        /// <summary>GameObject 的 Shake，作用于 position / localPosition。自动找 Transform。</summary>
        public static Ani ShakePosition(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => go.transform.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>自动播放：GameObject 的 Shake，作用于 position / localPosition。</summary>
        public static Ani DOShakePosition(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => go.transform.DOShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>GameObject 的 Shake，作用于 localScale。自动找 Transform。</summary>
        public static Ani ShakeScale(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.transform.ShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：GameObject 的 Shake，作用于 localScale。</summary>
        public static Ani DOShakeScale(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.transform.DOShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>GameObject 的 Shake，作用于 eulerAngles / localEulerAngles。自动找 Transform。</summary>
        public static Ani ShakeRotation(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => go.transform.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>自动播放：GameObject 的 Shake，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani DOShakeRotation(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => go.transform.DOShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>GameObject 的 PunchAnchorPos。要求 go 上有 RectTransform。</summary>
        public static Ani PunchAnchorPos(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
        {
            if (!go.TryGetComponent<RectTransform>(out var rts))
                throw Log.NewMissingComponentException($"{nameof(PunchAnchorPos)}：GameObject \"{go.name}\" 上没有 RectTransform");

            return rts.PunchAnchorPos(direction, vibrato, elasticity, time);
        }

        /// <summary>自动播放：GameObject 的 PunchAnchorPos。</summary>
        public static Ani DOPunchAnchorPos(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.PunchAnchorPos(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>GameObject 的 ShakeAnchorPos。要求 go 上有 RectTransform。</summary>
        public static Ani ShakeAnchorPos(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
        {
            if (!go.TryGetComponent<RectTransform>(out var rts))
                throw Log.NewMissingComponentException($"{nameof(ShakeAnchorPos)}：GameObject \"{go.name}\" 上没有 RectTransform");

            return rts.ShakeAnchorPos(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);
        }

        /// <summary>自动播放：GameObject 的 ShakeAnchorPos。</summary>
        public static Ani DOShakeAnchorPos(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.ShakeAnchorPos(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>GameObject 的 PunchPosition（Rigidbody）。自动找 Rigidbody。</summary>
        public static Ani PunchPositionRB(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(PunchPositionRB)).PunchPosition(direction, vibrato, elasticity, time);

        /// <summary>自动播放：GameObject 的 PunchPosition（Rigidbody）。</summary>
        public static Ani DOPunchPositionRB(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOPunchPositionRB)).DOPunchPosition(direction, vibrato, elasticity, time);

        /// <summary>GameObject 的 PunchRotation（Rigidbody）。自动找 Rigidbody。</summary>
        public static Ani PunchRotationRB(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(PunchRotationRB)).PunchRotation(direction, vibrato, elasticity, time);

        /// <summary>自动播放：GameObject 的 PunchRotation（Rigidbody）。</summary>
        public static Ani DOPunchRotationRB(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOPunchRotationRB)).DOPunchRotation(direction, vibrato, elasticity, time);

        /// <summary>GameObject 的 ShakePosition（Rigidbody）。自动找 Rigidbody。</summary>
        public static Ani ShakePositionRB(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(ShakePositionRB)).ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：GameObject 的 ShakePosition（Rigidbody）。</summary>
        public static Ani DOShakePositionRB(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOShakePositionRB)).DOShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>GameObject 的 ShakeRotation（Rigidbody）。自动找 Rigidbody。</summary>
        public static Ani ShakeRotationRB(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(ShakeRotationRB)).ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：GameObject 的 ShakeRotation（Rigidbody）。</summary>
        public static Ani DOShakeRotationRB(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody>(nameof(DOShakeRotationRB)).DOShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>GameObject 的 PunchPosition（Rigidbody2D）。自动找 Rigidbody2D。</summary>
        public static Ani PunchPositionRB2D(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(PunchPositionRB2D)).PunchPosition(direction, vibrato, elasticity, time);

        /// <summary>自动播放：GameObject 的 PunchPosition（Rigidbody2D）。</summary>
        public static Ani DOPunchPositionRB2D(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOPunchPositionRB2D)).DOPunchPosition(direction, vibrato, elasticity, time);

        /// <summary>GameObject 的 PunchRotation（Rigidbody2D）。自动找 Rigidbody2D。</summary>
        public static Ani PunchRotationRB2D(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(PunchRotationRB2D)).PunchRotation(direction, vibrato, elasticity, time);

        /// <summary>自动播放：GameObject 的 PunchRotation（Rigidbody2D）。</summary>
        public static Ani DOPunchRotationRB2D(this GameObject go, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOPunchRotationRB2D)).DOPunchRotation(direction, vibrato, elasticity, time);

        /// <summary>GameObject 的 ShakePosition（Rigidbody2D）。自动找 Rigidbody2D。</summary>
        public static Ani ShakePositionRB2D(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(ShakePositionRB2D)).ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：GameObject 的 ShakePosition（Rigidbody2D）。</summary>
        public static Ani DOShakePositionRB2D(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOShakePositionRB2D)).DOShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>GameObject 的 ShakeRotation（Rigidbody2D）。自动找 Rigidbody2D。</summary>
        public static Ani ShakeRotationRB2D(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(ShakeRotationRB2D)).ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：GameObject 的 ShakeRotation（Rigidbody2D）。</summary>
        public static Ani DOShakeRotationRB2D(this GameObject go, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => go.GetCompo<Rigidbody2D>(nameof(DOShakeRotationRB2D)).DOShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

#endregion

#region PunchShake-MonoBehaviour

        /// <summary>MonoBehaviour 的 Punch，作用于 position / localPosition。</summary>
        public static Ani PunchPosition(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => mb.gameObject.PunchPosition(direction, vibrato, elasticity, local, time);

        /// <summary>自动播放：MonoBehaviour 的 Punch，作用于 position / localPosition。</summary>
        public static Ani DOPunchPosition(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => mb.gameObject.DOPunchPosition(direction, vibrato, elasticity, local, time);

        /// <summary>MonoBehaviour 的 Punch，作用于 localScale。</summary>
        public static Ani PunchScale(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.PunchScale(direction, vibrato, elasticity, time);

        /// <summary>自动播放：MonoBehaviour 的 Punch，作用于 localScale。</summary>
        public static Ani DOPunchScale(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.DOPunchScale(direction, vibrato, elasticity, time);

        /// <summary>MonoBehaviour 的 Punch，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani PunchRotation(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => mb.gameObject.PunchRotation(direction, vibrato, elasticity, local, time);

        /// <summary>自动播放：MonoBehaviour 的 Punch，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani DOPunchRotation(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
            => mb.gameObject.DOPunchRotation(direction, vibrato, elasticity, local, time);

        /// <summary>MonoBehaviour 的 Shake，作用于 position / localPosition。</summary>
        public static Ani ShakePosition(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => mb.gameObject.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>自动播放：MonoBehaviour 的 Shake，作用于 position / localPosition。</summary>
        public static Ani DOShakePosition(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => mb.gameObject.DOShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>MonoBehaviour 的 Shake，作用于 localScale。</summary>
        public static Ani ShakeScale(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.ShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：MonoBehaviour 的 Shake，作用于 localScale。</summary>
        public static Ani DOShakeScale(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.DOShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>MonoBehaviour 的 Shake，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani ShakeRotation(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => mb.gameObject.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>自动播放：MonoBehaviour 的 Shake，作用于 eulerAngles / localEulerAngles。</summary>
        public static Ani DOShakeRotation(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = false, float time = 1)
            => mb.gameObject.DOShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time);

        /// <summary>MonoBehaviour 的 PunchPosition（Rigidbody）。</summary>
        public static Ani PunchPositionRB(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.PunchPositionRB(direction, vibrato, elasticity, time);

        /// <summary>自动播放：MonoBehaviour 的 PunchPosition（Rigidbody）。</summary>
        public static Ani DOPunchPositionRB(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.DOPunchPositionRB(direction, vibrato, elasticity, time);

        /// <summary>MonoBehaviour 的 PunchRotation（Rigidbody）。</summary>
        public static Ani PunchRotationRB(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.PunchRotationRB(direction, vibrato, elasticity, time);

        /// <summary>自动播放：MonoBehaviour 的 PunchRotation（Rigidbody）。</summary>
        public static Ani DOPunchRotationRB(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.DOPunchRotationRB(direction, vibrato, elasticity, time);

        /// <summary>MonoBehaviour 的 ShakePosition（Rigidbody）。</summary>
        public static Ani ShakePositionRB(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.ShakePositionRB(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：MonoBehaviour 的 ShakePosition（Rigidbody）。</summary>
        public static Ani DOShakePositionRB(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.DOShakePositionRB(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>MonoBehaviour 的 ShakeRotation（Rigidbody）。</summary>
        public static Ani ShakeRotationRB(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.ShakeRotationRB(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：MonoBehaviour 的 ShakeRotation（Rigidbody）。</summary>
        public static Ani DOShakeRotationRB(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.DOShakeRotationRB(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>MonoBehaviour 的 PunchPosition（Rigidbody2D）。</summary>
        public static Ani PunchPositionRB2D(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.PunchPositionRB2D(direction, vibrato, elasticity, time);

        /// <summary>自动播放：MonoBehaviour 的 PunchPosition（Rigidbody2D）。</summary>
        public static Ani DOPunchPositionRB2D(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.DOPunchPositionRB2D(direction, vibrato, elasticity, time);

        /// <summary>MonoBehaviour 的 PunchRotation（Rigidbody2D）。</summary>
        public static Ani PunchRotationRB2D(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.PunchRotationRB2D(direction, vibrato, elasticity, time);

        /// <summary>自动播放：MonoBehaviour 的 PunchRotation（Rigidbody2D）。</summary>
        public static Ani DOPunchRotationRB2D(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.DOPunchRotationRB2D(direction, vibrato, elasticity, time);

        /// <summary>MonoBehaviour 的 ShakePosition（Rigidbody2D）。</summary>
        public static Ani ShakePositionRB2D(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.ShakePositionRB2D(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：MonoBehaviour 的 ShakePosition（Rigidbody2D）。</summary>
        public static Ani DOShakePositionRB2D(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.DOShakePositionRB2D(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>MonoBehaviour 的 ShakeRotation（Rigidbody2D）。</summary>
        public static Ani ShakeRotationRB2D(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.ShakeRotationRB2D(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：MonoBehaviour 的 ShakeRotation（Rigidbody2D）。</summary>
        public static Ani DOShakeRotationRB2D(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.DOShakeRotationRB2D(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>MonoBehaviour 的 PunchAnchorPos。</summary>
        public static Ani PunchAnchorPos(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.PunchAnchorPos(direction, vibrato, elasticity, time);

        /// <summary>自动播放：MonoBehaviour 的 PunchAnchorPos。</summary>
        public static Ani DOPunchAnchorPos(this MonoBehaviour mb, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => mb.gameObject.DOPunchAnchorPos(direction, vibrato, elasticity, time);

        /// <summary>MonoBehaviour 的 ShakeAnchorPos。</summary>
        public static Ani ShakeAnchorPos(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.ShakeAnchorPos(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

        /// <summary>自动播放：MonoBehaviour 的 ShakeAnchorPos。</summary>
        public static Ani DOShakeAnchorPos(this MonoBehaviour mb, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => mb.gameObject.DOShakeAnchorPos(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time);

#endregion

        [Serializable]
        public struct PunchParams
        {
            [Tooltip("冲击方向和强度。")]
            public Vector3 direction;

            [Tooltip("震动次数。")]
            public int vibrato;

            [Tooltip("回弹强度（0~1）。")]
            public float elasticity;

            [Tooltip("是否使用局部坐标。")]
            public bool local;

            [Tooltip("总时长（秒）。")]
            public float time;

            // 默认值构造：
            public PunchParams(Vector3 direction, int vibrato = 10, float elasticity = 1f,
                bool local = false, float time = 1)
            {
                this.direction = direction;
                this.vibrato = vibrato;
                this.elasticity = elasticity;
                this.local = local;
                this.time = time;
            }
        }

        [Serializable]
        public struct ShakeParams
        {
            public Vector3 strength;
            public int vibrato;
            public float randomness;
            public bool ignoreZAxis;
            public bool fadeOut;
            public ShakeMode mode;
            public bool local;
            public float time;

            public ShakeParams(Vector3 strength, int vibrato = 10, float randomness = 90f,
                bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
                bool local = false, float time = 1)
            {
                // ...
                throw new Exception("unexpected path");
            }
        }

//         // 参数包版（推荐，可序列化、可复用）：
//         public static Ani PunchPosition(this Transform ts, PunchParams p)
//             => ts.PunchPosition(p.direction, p.vibrato, p.elasticity, p.local, p.time);
//
// // 原参数版（保留，兼容 / 简单场景）：
//         public static Ani PunchPosition(this Transform ts, Vector3 direction,
//             int vibrato = 10, float elasticity = 1f, bool local = false, float time = 1)
//             => ...;

#region PunchShake-Camera

        /// <summary>
        /// Camera 的 Punch，作用于 fieldOfView（包装为 Vector3，只用 x 分量）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchFov(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static camera => new Vector3(camera.fieldOfView, 0, 0),
                    static c => c.arg.fieldOfView = c.val.x,
                    camera, camera, direction, vibrato, elasticity, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 fieldOfView（包装为 Vector3，只用 x 分量）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchFov(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => camera.PunchFov(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>
        /// Camera 的 Punch，作用于 orthographicSize（包装为 Vector3，只用 x 分量）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchOrthoSize(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static camera => new Vector3(camera.orthographicSize, 0, 0),
                    static c => c.arg.orthographicSize = c.val.x,
                    camera, camera, direction, vibrato, elasticity, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 orthographicSize（包装为 Vector3，只用 x 分量）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchOrthoSize(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => camera.PunchOrthoSize(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>
        /// Camera 的 Punch，作用于 rect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchRect(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static camera => new Vector3(camera.rect.x, camera.rect.y, camera.rect.width),
                    static c => c.arg.rect = new Rect(c.val.x, c.val.y, c.val.z, c.arg.rect.height),
                    camera, camera, direction, vibrato, elasticity, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 rect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchRect(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => camera.PunchRect(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>
        /// Camera 的 Punch，作用于 pixelRect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchPixelRect(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => Punch(static camera => new Vector3(camera.pixelRect.x, camera.pixelRect.y, camera.pixelRect.width),
                    static c => c.arg.pixelRect = new Rect(c.val.x, c.val.y, c.val.z, c.arg.pixelRect.height),
                    camera, camera, direction, vibrato, elasticity, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 pixelRect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchPixelRect(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => camera.PunchPixelRect(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 fieldOfView（strength 取 magnitude）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakeFov(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static camera => new Vector3(camera.fieldOfView, 0, 0),
                    static c => c.arg.fieldOfView = c.val.x,
                    camera, camera, strength.magnitude, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 fieldOfView（strength 取 magnitude）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakeFov(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => camera.ShakeFov(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 orthographicSize（strength 取 magnitude）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakeOrthoSize(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static camera => new Vector3(camera.orthographicSize, 0, 0),
                    static c => c.arg.orthographicSize = c.val.x,
                    camera, camera, strength.magnitude, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 orthographicSize（strength 取 magnitude）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakeOrthoSize(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => camera.ShakeOrthoSize(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 rect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakeRect(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static camera => new Vector3(camera.rect.x, camera.rect.y, camera.rect.width),
                    static c => c.arg.rect = new Rect(c.val.x, c.val.y, c.val.z, c.arg.rect.height),
                    camera, camera, strength.magnitude, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 rect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakeRect(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => camera.ShakeRect(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 pixelRect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakePixelRect(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => Shake(static camera => new Vector3(camera.pixelRect.x, camera.pixelRect.y, camera.pixelRect.width),
                    static c => c.arg.pixelRect = new Rect(c.val.x, c.val.y, c.val.z, c.arg.pixelRect.height),
                    camera, camera, strength.magnitude, vibrato, randomness, ignoreZAxis, fadeOut, mode, time, camera.gameObject)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 pixelRect（包装为 Vector3(x, y, w)，h 不抖动）。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakePixelRect(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => camera.ShakePixelRect(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

        /// <summary>
        /// Camera 的 Punch，作用于 <c>transform.position</c> / <c>localPosition</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchPosition(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = true, float time = 1)
            => camera.transform.PunchPosition(direction, vibrato, elasticity, local, time)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 <c>transform.position</c> / <c>localPosition</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchPosition(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = true, float time = 1)
            => camera.PunchPosition(direction, vibrato, elasticity, local, time).DoRaw();

        /// <summary>
        /// Camera 的 Punch，作用于 <c>transform.eulerAngles</c> / <c>localEulerAngles</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchRotation(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = true, float time = 1)
            => camera.transform.PunchRotation(direction, vibrato, elasticity, local, time)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 <c>transform.eulerAngles</c> / <c>localEulerAngles</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchRotation(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, bool local = true, float time = 1)
            => camera.PunchRotation(direction, vibrato, elasticity, local, time).DoRaw();

        /// <summary>
        /// Camera 的 Punch，作用于 <c>transform.localScale</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani PunchScale(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => camera.transform.PunchScale(direction, vibrato, elasticity, time)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Punch，作用于 <c>transform.localScale</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOPunchScale(this Camera camera, Vector3 direction,
            int vibrato = 10, float elasticity = 1f, float time = 1)
            => camera.PunchScale(direction, vibrato, elasticity, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 <c>transform.position</c> / <c>localPosition</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakePosition(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = true, float time = 1)
            => camera.transform.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 <c>transform.position</c> / <c>localPosition</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakePosition(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = true, float time = 1)
            => camera.ShakePosition(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 <c>transform.eulerAngles</c> / <c>localEulerAngles</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakeRotation(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = true, float time = 1)
            => camera.transform.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 <c>transform.eulerAngles</c> / <c>localEulerAngles</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakeRotation(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full,
            bool local = true, float time = 1)
            => camera.ShakeRotation(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, local, time).DoRaw();

        /// <summary>
        /// Camera 的 Shake，作用于 <c>transform.localScale</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani ShakeScale(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => camera.transform.ShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time)
                .UpdateModeAllImpl(UpdateType.Late);

        /// <summary>
        /// 自动播放：Camera 的 Shake，作用于 <c>transform.localScale</c>。
        /// 默认全部阶段更新都在 LateUpdate 中。
        /// </summary>
        public static Ani DOShakeScale(this Camera camera, Vector3 strength,
            int vibrato = 10, float randomness = 90f,
            bool ignoreZAxis = true, bool fadeOut = true, ShakeMode mode = ShakeMode.Full, float time = 1)
            => camera.ShakeScale(strength, vibrato, randomness, ignoreZAxis, fadeOut, mode, time).DoRaw();

#endregion
    }

    /// <summary>Shake 的随机模式。</summary>
    public enum ShakeMode
    {
        /// <summary>每段随机角度在 [-randomness, randomness]，正负都行。</summary>
        Full,

        /// <summary>每段随机角度在 [0, randomness]，只往一个方向偏。</summary>
        Harmonic,

        /// <summary>不随机，方向严格正负交替，等价于 Punch 的随机方向版。</summary>
        Alternating,

        /// <summary>每段随机角度在 [0, randomness]，不翻转 180，始终往正方向偏。</summary>
        Positive,

        /// <summary>每轴独立随机，不共享 degrees，抖动更散。</summary>
        PerAxis,

        /// <summary>随机方向但相邻段之间角度变化受限，抖动更平滑。</summary>
        Smooth,
    }
}