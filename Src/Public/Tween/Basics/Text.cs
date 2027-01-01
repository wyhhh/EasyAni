using UnityEngine;
using UnityEngine.UI;
#if EASYANI_TMP
using TMPro;
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
        // TextAdd系列可使用 From(string).Snap(d).Target(TextTarget).Dir()
#region TextAdd

        /// <summary>
        /// 指定一个 target，让 Text 组件去插值到目标值。
        /// </summary>
        /// <param name="target">目标字符串。</param>
        public Ani TextAdd(string target) => cantCompile ? LogCantCompile(nameof(TextAdd)) : TextAddAndSet(target);

        /// <summary>
        /// Getter 版本：可以动态获取 target，保证每轮都会调用一次。
        /// </summary>
        /// <param name="target">目标字符串 Getter。</param>
        /// <param name="arg">回调的参数。</param>
        public Ani TextAdd<T>(Getter<T, string> target, T arg) => cantCompile ? LogCantCompile(nameof(TextAdd)) : TargetGetterAndSet(TweenType.TextAdd, GetterCb<string>.From(target, arg, nameof(TextAdd)));

        /// <summary>
        /// TextAdd 的 object 参数版：
        /// </summary>
        public Ani TextAdd(Getter<string> target, object arg = null) => cantCompile ? LogCantCompile(nameof(TextAdd)) : TargetGetterAndSet(TweenType.TextAdd, GetterCb<string>.From(target, arg, nameof(TextAdd)));

        /// <summary>
        /// 从指定字符串插值到目标字符串。
        /// </summary>
        /// <param name="from">起始字符串。</param>
        /// <param name="to">目标字符串。</param>
        public Ani TextAdd(string from, string to) => TextAdd(to).From(from);

        /// <summary>
        /// 从指定字符串插值到目标字符串。Getter 版本。
        /// </summary>
        /// <param name="from">起始字符串。</param>
        /// <param name="to">目标字符串 Getter。</param>
        /// <param name="arg">回调的参数。</param>
        public Ani TextAdd<T>(string from, Getter<T, string> to, T arg) => TextAdd(to, arg).From(from);

        /// <summary>
        /// TextAdd to 的 object 参数版：
        /// </summary> 
        public Ani TextAdd(string from, Getter<string> to, object arg = null) => TextAdd(to, arg).From(from);

#endregion

        // TextSub系列可使用From(string/Getter<string>).Snap(d).Target(Text).Dir()

#region TextSub

        /// <summary>
        /// 对当前 Text 组件的文本进行减少操作，remain 表示还剩多少。
        /// </summary>
        /// <param name="remain">剩余字符数。默认 0。</param>
        public Ani TextSub(int remain = 0) => cantCompile ? LogCantCompile(nameof(TextSub)) : TextSubAndSet(remain);

        /// <summary>
        /// 从指定字符串减少到剩余指定字符数。
        /// </summary>
        /// <param name="from">起始字符串。</param>
        /// <param name="remain">剩余字符数。默认 0。</param>
        public Ani TextSub(string from, int remain = 0) => TextSub(remain).From(from);

        /// <summary>
        /// 从指定字符串 Getter 减少到剩余指定字符数。
        /// </summary>
        /// <param name="from">起始字符串 Getter。</param>
        /// <param name="arg">回调的参数。</param>
        /// <param name="remain">剩余字符数。默认 0。</param>
        public Ani TextSub<T>(Getter<T, string> from, T arg, int remain = 0) => TextSub(remain).From(from, arg);

        /// <summary>
        /// TextSub 的 object 参数版：
        /// </summary>
        public Ani TextSub(Getter<string> from, int remain = 0, object arg = null) => TextSub(remain).From(from, default, arg);

#endregion

        // TextSet系列可使用Format().Target(TextTarget).Snap(d).ResetOnStage()

#region TextSet

        /// <summary>
        /// 指定 from 和 to，自动对 Text.text 插值。如果 format 为 null 或空，那么保持原样；
        /// 如果 from 为 null，那么解析原 Text 的文本成数字。
        /// int 版本。
        /// </summary>
        /// <param name="from">起始值。若为 null，解析原文本。</param>
        /// <param name="to">目标值。</param>
        public Ani TextSet(int? from, int to) => cantCompile ? LogCantCompile(nameof(TextSet)) : TextSetIntAndSet(from, to);

        /// <summary>
        /// 指定 from 和 to，自动对 Text.text 插值。long 版本。
        /// </summary>
        /// <param name="from">起始值。若为 null，解析原文本。</param>
        /// <param name="to">目标值。</param>
        public Ani TextSet(long? from, long to) => cantCompile ? LogCantCompile(nameof(TextSet)) : TextSetLongAndSet(from, to);

        /// <summary>
        /// 指定 from 和 to，自动对 Text.text 插值。ulong 版本。
        /// </summary>
        /// <param name="from">起始值。若为 null，解析原文本。</param>
        /// <param name="to">目标值。</param>
        public Ani TextSet(ulong? from, ulong to) => cantCompile ? LogCantCompile(nameof(TextSet)) : TextSetULongAndSet(from, to);

        /// <summary>
        /// 指定 from 和 to，自动对 Text.text 插值。float 版本。
        /// </summary>
        /// <param name="from">起始值。若为 null，解析原文本。</param>
        /// <param name="to">目标值。</param>
        public Ani TextSet(float? from, float to) => cantCompile ? LogCantCompile(nameof(TextSet)) : TextSetFloatAndSet(from, to);

        /// <summary>
        /// 指定 from 和 to，自动对 Text.text 插值。double 版本。
        /// </summary>
        /// <param name="from">起始值。若为 null，解析原文本。</param>
        /// <param name="to">目标值。</param>
        public Ani TextSet(double? from, double to) => cantCompile ? LogCantCompile(nameof(TextSet)) : TextSetDoubleAndSet(from, to);

        /// <summary>
        /// 指定 from 和 to，自动对 Text.text 插值。decimal 版本。
        /// </summary>
        /// <param name="from">起始值。若为 null，解析原文本。</param>
        /// <param name="to">目标值。</param>
        public Ani TextSet(decimal? from, decimal to) => cantCompile ? LogCantCompile(nameof(TextSet)) : TextSetDecimalAndSet(from, to);

        /// <summary>
        /// 指定 from 和 to 的 Getter，自动对 Text.text 插值。int Getter 版本。
        /// 若 from 为 null，则表明自动解析文本值为 from：
        /// </summary>
        public Ani TextSet<T1, T2>(Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2) =>
            cantCompile ? LogCantCompile(nameof(TextSet)) : CustomTypeGetter(TweenType.TextSetInt,
                GetterCb<int>.From(from, arg1, null), GetterCb<int>.From(to, arg2, nameof(TextSet)));

        /// <summary>TextSet 的 object 参数版。</summary>
        public Ani TextSet(Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null) =>
            cantCompile ? LogCantCompile(nameof(TextSet)) : CustomTypeGetter(TweenType.TextSetInt,
                GetterCb<int>.From(from, arg1, null), GetterCb<int>.From(to, arg2, nameof(TextSet)));

        /// <summary>TextSet 的 long 版本。Getter 版本。</summary>
        public Ani TextSetLong<T1, T2>(Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2) =>
            cantCompile ? LogCantCompile(nameof(TextSetLong)) : CustomTypeGetter(TweenType.TextSetLong,
                GetterCb<long>.From(from, arg1, null), GetterCb<long>.From(to, arg2, nameof(TextSetLong)));

        /// <summary>TextSetLong 的 object 参数版。</summary>
        public Ani TextSetLong(Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null) =>
            cantCompile ? LogCantCompile(nameof(TextSetLong)) : CustomTypeGetter(TweenType.TextSetLong,
                GetterCb<long>.From(from, arg1, null), GetterCb<long>.From(to, arg2, nameof(TextSetLong)));

        /// <summary>TextSet 的 ulong 版本。Getter 版本。</summary>
        public Ani TextSetULong<T1, T2>(Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2) =>
            cantCompile ? LogCantCompile(nameof(TextSetULong)) : CustomTypeGetter(TweenType.TextSetULong,
                GetterCb<ulong>.From(from, arg1, null), GetterCb<ulong>.From(to, arg2, nameof(TextSetULong)));

        /// <summary>TextSetULong 的 object 参数版。</summary>
        public Ani TextSetULong(Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null) =>
            cantCompile ? LogCantCompile(nameof(TextSetULong)) : CustomTypeGetter(TweenType.TextSetULong,
                GetterCb<ulong>.From(from, arg1, null), GetterCb<ulong>.From(to, arg2, nameof(TextSetULong)));

        /// <summary>TextSet 的 float 版本。Getter 版本。</summary>
        public Ani TextSetFloat<T1, T2>(Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2) =>
            cantCompile ? LogCantCompile(nameof(TextSetFloat)) : CustomTypeGetter(TweenType.TextSetFloat,
                GetterCb<float>.From(from, arg1, null), GetterCb<float>.From(to, arg2, nameof(TextSetFloat)));

        /// <summary>TextSetFloat 的 object 参数版。</summary>
        public Ani TextSetFloat(Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null) =>
            cantCompile ? LogCantCompile(nameof(TextSetFloat)) : CustomTypeGetter(TweenType.TextSetFloat,
                GetterCb<float>.From(from, arg1, null), GetterCb<float>.From(to, arg2, nameof(TextSetFloat)));

        /// <summary>TextSet 的 double 版本。Getter 版本。</summary>
        public Ani TextSetDouble<T1, T2>(Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2) =>
            cantCompile ? LogCantCompile(nameof(TextSetDouble)) : CustomTypeGetter(TweenType.TextSetDouble,
                GetterCb<double>.From(from, arg1, null), GetterCb<double>.From(to, arg2, nameof(TextSetDouble)));

        /// <summary>TextSetDouble 的 object 参数版。</summary>
        public Ani TextSetDouble(Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null) =>
            cantCompile ? LogCantCompile(nameof(TextSetDouble)) : CustomTypeGetter(TweenType.TextSetDouble,
                GetterCb<double>.From(from, arg1, null), GetterCb<double>.From(to, arg2, nameof(TextSetDouble)));

        /// <summary>TextSet 的 decimal 版本。Getter 版本。</summary>
        public Ani TextSetDecimal<T1, T2>(Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2) =>
            cantCompile ? LogCantCompile(nameof(TextSetDecimal)) : CustomTypeGetter(TweenType.TextSetDecimal,
                GetterCb<decimal>.From(from, arg1, null), GetterCb<decimal>.From(to, arg2, nameof(TextSetDecimal)));

        /// <summary>TextSetDecimal 的 object 参数版。</summary>
        public Ani TextSetDecimal(Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null) =>
            cantCompile ? LogCantCompile(nameof(TextSetDecimal)) : CustomTypeGetter(TweenType.TextSetDecimal,
                GetterCb<decimal>.From(from, arg1, null), GetterCb<decimal>.From(to, arg2, nameof(TextSetDecimal)));

#endregion
    }

    partial class Tween
    {
#region TextAdd

// ===== GameObject =====
        /// <summary>自动播放：GameObject 扩展，插值到目标字符串。</summary>
        public static Ani DOTextAdd(this GameObject go, string target, float time = 1)
            => Ani.TweenSet(time, go).TextAdd(target).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，从 from 插值到 to。</summary>
        public static Ani DOTextAdd(this GameObject go, string from, string to, float time = 1)
            => Ani.TweenSet(time, go).TextAdd(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，从 from 插值到 to（泛型 Getter）。</summary>
        public static Ani DOTextAdd<T>(this GameObject go, string from, Getter<T, string> to, T arg, float time = 1)
            => Ani.TweenSet(time, go).TextAdd(from, to, arg).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，从 from 插值到 to（object Getter）。</summary>
        public static Ani DOTextAdd(this GameObject go, string from, Getter<string> to, object arg = null, float time = 1)
            => Ani.TweenSet(time, go).TextAdd(from, to, arg).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，target 为泛型 Getter。</summary>
        public static Ani DOTextAdd<T>(this GameObject go, Getter<T, string> target, T arg, float time = 1)
            => Ani.TweenSet(time, go).TextAdd(target, arg).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，target 为 object Getter。</summary>
        public static Ani DOTextAdd(this GameObject go, Getter<string> target, object arg = null, float time = 1)
            => Ani.TweenSet(time, go).TextAdd(target, arg).PlayTweenLike();

// ===== MonoBehaviour（转发） =====
        /// <summary>自动播放：MonoBehaviour 扩展，插值到目标字符串。</summary>
        public static Ani DOTextAdd(this MonoBehaviour mb, string target, float time = 1)
            => mb.gameObject.DOTextAdd(target, time);

        /// <summary>自动播放：MonoBehaviour 扩展，从 from 插值到 to。</summary>
        public static Ani DOTextAdd(this MonoBehaviour mb, string from, string to, float time = 1)
            => mb.gameObject.DOTextAdd(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，从 from 插值到 to（泛型 Getter）。</summary>
        public static Ani DOTextAdd<T>(this MonoBehaviour mb, string from, Getter<T, string> to, T arg, float time = 1)
            => mb.gameObject.DOTextAdd(from, to, arg, time);

        /// <summary>自动播放：MonoBehaviour 扩展，从 from 插值到 to（object Getter）。</summary>
        public static Ani DOTextAdd(this MonoBehaviour mb, string from, Getter<string> to, object arg = null, float time = 1)
            => mb.gameObject.DOTextAdd(from, to, arg, time);

        /// <summary>自动播放：MonoBehaviour 扩展，target 为泛型 Getter。</summary>
        public static Ani DOTextAdd<T>(this MonoBehaviour mb, Getter<T, string> target, T arg, float time = 1)
            => mb.gameObject.DOTextAdd(target, arg, time);

        /// <summary>自动播放：MonoBehaviour 扩展，target 为 object Getter。</summary>
        public static Ani DOTextAdd(this MonoBehaviour mb, Getter<string> target, object arg = null, float time = 1)
            => mb.gameObject.DOTextAdd(target, arg, time);

// ===== Text =====
        /// <summary>自动播放：Text 组件扩展，插值到目标字符串。</summary>
        public static Ani DOTextAdd(this Text text, string target, float time = 1)
            => Ani.TweenSet(time,text.gameObject).TextAdd(target).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，从 from 插值到 to。</summary>
        public static Ani DOTextAdd(this Text text, string from, string to, float time = 1)
            => Ani.TweenSet(time,text.gameObject).TextAdd(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，从 from 插值到 to（泛型 Getter）。</summary>
        public static Ani DOTextAdd<T>(this Text text, string from, Getter<T, string> to, T arg, float time = 1)
            => Ani.TweenSet(time,text.gameObject).TextAdd(from, to, arg).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，从 from 插值到 to（object Getter）。</summary>
        public static Ani DOTextAdd(this Text text, string from, Getter<string> to, object arg = null, float time = 1)
            => Ani.TweenSet(time,text.gameObject).TextAdd(from, to, arg).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，target 为泛型 Getter。</summary>
        public static Ani DOTextAdd<T>(this Text text, Getter<T, string> target, T arg, float time = 1)
            => Ani.TweenSet(time,text.gameObject).TextAdd(target, arg).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，target 为 object Getter。</summary>
        public static Ani DOTextAdd(this Text text, Getter<string> target, object arg = null, float time = 1)
            => Ani.TweenSet(time,text.gameObject).TextAdd(target, arg).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // ===== TMP_Text =====
        /// <summary>自动播放：TMP_Text 扩展，插值到目标字符串。</summary>
        public static Ani DOTextAdd(this TMP_Text tmp, string target, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextAdd(target).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，从 from 插值到 to。</summary>
        public static Ani DOTextAdd(this TMP_Text tmp, string from, string to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextAdd(from, to).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，从 from 插值到 to（泛型 Getter）。</summary>
        public static Ani DOTextAdd<T>(this TMP_Text tmp, string from, Getter<T, string> to, T arg, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextAdd(from, to, arg).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，从 from 插值到 to（object Getter）。</summary>
        public static Ani DOTextAdd(this TMP_Text tmp, string from, Getter<string> to, object arg = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextAdd(from, to, arg).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，target 为泛型 Getter。</summary>
        public static Ani DOTextAdd<T>(this TMP_Text tmp, Getter<T, string> target, T arg, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextAdd(target, arg).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，target 为 object Getter。</summary>
        public static Ani DOTextAdd(this TMP_Text tmp, Getter<string> target, object arg = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextAdd(target, arg).TargetTMP(tmp).PlayTweenLike();
#endif

#endregion

#region TextSub

// ===== GameObject =====
        /// <summary>自动播放：GameObject 扩展，减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this GameObject go, int remain = 0, float time = 1)
            => Ani.TweenSet(time, go).TextSub(remain).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，从 from 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this GameObject go, string from, int remain = 0, float time = 1)
            => Ani.TweenSet(time, go).TextSub(from, remain).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，从 from 泛型 Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub<T>(this GameObject go, Getter<T, string> from, T arg, int remain = 0, float time = 1)
            => Ani.TweenSet(time, go).TextSub(from, arg, remain).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，从 from object Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this GameObject go, Getter<string> from, int remain = 0, object arg = null, float time = 1)
            => Ani.TweenSet(time, go).TextSub(from, remain, arg).PlayTweenLike();

// ===== MonoBehaviour =====
        /// <summary>自动播放：MonoBehaviour 扩展，减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this MonoBehaviour mb, int remain = 0, float time = 1)
            => mb.gameObject.DOTextSub(remain, time);

        /// <summary>自动播放：MonoBehaviour 扩展，从 from 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this MonoBehaviour mb, string from, int remain = 0, float time = 1)
            => mb.gameObject.DOTextSub(from, remain, time);

        /// <summary>自动播放：MonoBehaviour 扩展，从 from 泛型 Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub<T>(this MonoBehaviour mb, Getter<T, string> from, T arg, int remain = 0, float time = 1)
            => mb.gameObject.DOTextSub(from, arg, remain, time);

        /// <summary>自动播放：MonoBehaviour 扩展，从 from object Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this MonoBehaviour mb, Getter<string> from, int remain = 0, object arg = null, float time = 1)
            => mb.gameObject.DOTextSub(from, remain, arg, time);

// ===== Text =====
        /// <summary>自动播放：Text 组件扩展，减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this Text text, int remain = 0, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSub(remain).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，从 from 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this Text text, string from, int remain = 0, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSub(from, remain).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，从 from 泛型 Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub<T>(this Text text, Getter<T, string> from, T arg, int remain = 0, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSub(from, arg, remain).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，从 from object Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this Text text, Getter<string> from, int remain = 0, object arg = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSub(from, remain, arg).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // ===== TMP_Text =====
        /// <summary>自动播放：TMP_Text 扩展，减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this TMP_Text tmp, int remain = 0, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSub(remain).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，从 from 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this TMP_Text tmp, string from, int remain = 0, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSub(from, remain).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，从 from 泛型 Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub<T>(this TMP_Text tmp, Getter<T, string> from, T arg, int remain = 0, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSub(from, arg, remain).TargetTMP(tmp).PlayTweenLike();

        /// <summary>自动播放：TMP_Text 扩展，从 from object Getter 减少到剩余 remain 个字符。</summary>
        public static Ani DOTextSub(this TMP_Text tmp, Getter<string> from, int remain = 0, object arg = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSub(from, remain, arg).TargetTMP(tmp).PlayTweenLike();
#endif

#endregion

#region TextSet

        // ================= TextSet:int =================

        /// <summary>自动播放：GameObject 扩展，int 插值到 to。</summary>
        public static Ani DOTextSet(this GameObject go, int? from, int to, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，int Getter 版（泛型）。</summary>
        public static Ani DOTextSet<T1, T2>(this GameObject go, Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，int Getter 版（object）。</summary>
        public static Ani DOTextSet(this GameObject go, Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：MonoBehaviour 扩展，int 插值。</summary>
        public static Ani DOTextSet(this MonoBehaviour mb, int? from, int to, float time = 1)
            => mb.gameObject.DOTextSet(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，int Getter 版（泛型）。</summary>
        public static Ani DOTextSet<T1, T2>(this MonoBehaviour mb, Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2, float time = 1)
            => mb.gameObject.DOTextSet(from, to, arg1, arg2, time);

        /// <summary>自动播放：MonoBehaviour 扩展，int Getter 版（object）。</summary>
        public static Ani DOTextSet(this MonoBehaviour mb, Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null, float time = 1)
            => mb.gameObject.DOTextSet(from, to, arg1, arg2, time);

        /// <summary>自动播放：Text 组件扩展，int 插值。</summary>
        public static Ani DOTextSet(this Text text, int? from, int to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，int Getter 版（泛型）。</summary>
        public static Ani DOTextSet<T1, T2>(this Text text, Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，int Getter 版（object）。</summary>
        public static Ani DOTextSet(this Text text, Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // TMP_Text
        /// <summary>自动播放：TMP_Text 扩展，int 插值。</summary>
        public static Ani DOTextSet(this TMP_Text tmp, int? from, int to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，int Getter 版（泛型）。</summary>
        public static Ani DOTextSet<T1, T2>(this TMP_Text tmp, Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，int Getter 版（object）。</summary>
        public static Ani DOTextSet(this TMP_Text tmp, Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
#endif

        // ================= TextSet:long =================

        /// <summary>自动播放：GameObject 扩展，long 插值到 to。</summary>
        public static Ani DOTextSetLong(this GameObject go, long? from, long to, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，long Getter 版（泛型）。</summary>
        public static Ani DOTextSetLong<T1, T2>(this GameObject go, Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, go).TextSetLong(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，long Getter 版（object）。</summary>
        public static Ani DOTextSetLong(this GameObject go, Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, go).TextSetLong(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：MonoBehaviour 扩展，long 插值。</summary>
        public static Ani DOTextSetLong(this MonoBehaviour mb, long? from, long to, float time = 1)
            => mb.gameObject.DOTextSetLong(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，long Getter 版（泛型）。</summary>
        public static Ani DOTextSetLong<T1, T2>(this MonoBehaviour mb, Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2, float time = 1)
            => mb.gameObject.DOTextSetLong(from, to, arg1, arg2, time);

        /// <summary>自动播放：MonoBehaviour 扩展，long Getter 版（object）。</summary>
        public static Ani DOTextSetLong(this MonoBehaviour mb, Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null, float time = 1)
            => mb.gameObject.DOTextSetLong(from, to, arg1, arg2, time);

        /// <summary>自动播放：Text 组件扩展，long 插值。</summary>
        public static Ani DOTextSetLong(this Text text, long? from, long to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，long Getter 版（泛型）。</summary>
        public static Ani DOTextSetLong<T1, T2>(this Text text, Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetLong(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，long Getter 版（object）。</summary>
        public static Ani DOTextSetLong(this Text text, Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetLong(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // TMP_Text
        /// <summary>自动播放：TMP_Text 扩展，long 插值。</summary>
        public static Ani DOTextSetLong(this TMP_Text tmp, long? from, long to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，long Getter 版（泛型）。</summary>
        public static Ani DOTextSetLong<T1, T2>(this TMP_Text tmp, Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetLong(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，long Getter 版（object）。</summary>
        public static Ani DOTextSetLong(this TMP_Text tmp, Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetLong(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
#endif

        // ================= TextSet:ulong =================

        /// <summary>自动播放：GameObject 扩展，ulong 插值到 to。</summary>
        public static Ani DOTextSetULong(this GameObject go, ulong? from, ulong to, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，ulong Getter 版（泛型）。</summary>
        public static Ani DOTextSetULong<T1, T2>(this GameObject go, Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, go).TextSetULong(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，ulong Getter 版（object）。</summary>
        public static Ani DOTextSetULong(this GameObject go, Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, go).TextSetULong(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：MonoBehaviour 扩展，ulong 插值。</summary>
        public static Ani DOTextSetULong(this MonoBehaviour mb, ulong? from, ulong to, float time = 1)
            => mb.gameObject.DOTextSetULong(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，ulong Getter 版（泛型）。</summary>
        public static Ani DOTextSetULong<T1, T2>(this MonoBehaviour mb, Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2, float time = 1)
            => mb.gameObject.DOTextSetULong(from, to, arg1, arg2, time);

        /// <summary>自动播放：MonoBehaviour 扩展，ulong Getter 版（object）。</summary>
        public static Ani DOTextSetULong(this MonoBehaviour mb, Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null, float time = 1)
            => mb.gameObject.DOTextSetULong(from, to, arg1, arg2, time);

        /// <summary>自动播放：Text 组件扩展，ulong 插值。</summary>
        public static Ani DOTextSetULong(this Text text, ulong? from, ulong to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，ulong Getter 版（泛型）。</summary>
        public static Ani DOTextSetULong<T1, T2>(this Text text, Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetULong(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，ulong Getter 版（object）。</summary>
        public static Ani DOTextSetULong(this Text text, Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetULong(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // TMP_Text
        /// <summary>自动播放：TMP_Text 扩展，ulong 插值。</summary>
        public static Ani DOTextSetULong(this TMP_Text tmp, ulong? from, ulong to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，ulong Getter 版（泛型）。</summary>
        public static Ani DOTextSetULong<T1, T2>(this TMP_Text tmp, Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetULong(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，ulong Getter 版（object）。</summary>
        public static Ani DOTextSetULong(this TMP_Text tmp, Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetULong(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
#endif

        // ================= TextSet:float =================

        /// <summary>自动播放：GameObject 扩展，float 插值到 to。</summary>
        public static Ani DOTextSetFloat(this GameObject go, float? from, float to, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，float Getter 版（泛型）。</summary>
        public static Ani DOTextSetFloat<T1, T2>(this GameObject go, Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, go).TextSetFloat(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，float Getter 版（object）。</summary>
        public static Ani DOTextSetFloat(this GameObject go, Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, go).TextSetFloat(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：MonoBehaviour 扩展，float 插值。</summary>
        public static Ani DOTextSetFloat(this MonoBehaviour mb, float? from, float to, float time = 1)
            => mb.gameObject.DOTextSetFloat(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，float Getter 版（泛型）。</summary>
        public static Ani DOTextSetFloat<T1, T2>(this MonoBehaviour mb, Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2, float time = 1)
            => mb.gameObject.DOTextSetFloat(from, to, arg1, arg2, time);

        /// <summary>自动播放：MonoBehaviour 扩展，float Getter 版（object）。</summary>
        public static Ani DOTextSetFloat(this MonoBehaviour mb, Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null, float time = 1)
            => mb.gameObject.DOTextSetFloat(from, to, arg1, arg2, time);

        /// <summary>自动播放：Text 组件扩展，float 插值。</summary>
        public static Ani DOTextSetFloat(this Text text, float? from, float to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，float Getter 版（泛型）。</summary>
        public static Ani DOTextSetFloat<T1, T2>(this Text text, Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetFloat(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，float Getter 版（object）。</summary>
        public static Ani DOTextSetFloat(this Text text, Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetFloat(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // TMP_Text
        /// <summary>自动播放：TMP_Text 扩展，float 插值。</summary>
        public static Ani DOTextSetFloat(this TMP_Text tmp, float? from, float to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，float Getter 版（泛型）。</summary>
        public static Ani DOTextSetFloat<T1, T2>(this TMP_Text tmp, Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetFloat(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，float Getter 版（object）。</summary>
        public static Ani DOTextSetFloat(this TMP_Text tmp, Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetFloat(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
#endif

        // ================= TextSet:double =================

        /// <summary>自动播放：GameObject 扩展，double 插值到 to。</summary>
        public static Ani DOTextSetDouble(this GameObject go, double? from, double to, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，double Getter 版（泛型）。</summary>
        public static Ani DOTextSetDouble<T1, T2>(this GameObject go, Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, go).TextSetDouble(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，double Getter 版（object）。</summary>
        public static Ani DOTextSetDouble(this GameObject go, Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, go).TextSetDouble(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：MonoBehaviour 扩展，double 插值。</summary>
        public static Ani DOTextSetDouble(this MonoBehaviour mb, double? from, double to, float time = 1)
            => mb.gameObject.DOTextSetDouble(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，double Getter 版（泛型）。</summary>
        public static Ani DOTextSetDouble<T1, T2>(this MonoBehaviour mb, Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2, float time = 1)
            => mb.gameObject.DOTextSetDouble(from, to, arg1, arg2, time);

        /// <summary>自动播放：MonoBehaviour 扩展，double Getter 版（object）。</summary>
        public static Ani DOTextSetDouble(this MonoBehaviour mb, Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null, float time = 1)
            => mb.gameObject.DOTextSetDouble(from, to, arg1, arg2, time);

        /// <summary>自动播放：Text 组件扩展，double 插值。</summary>
        public static Ani DOTextSetDouble(this Text text, double? from, double to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，double Getter 版（泛型）。</summary>
        public static Ani DOTextSetDouble<T1, T2>(this Text text, Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetDouble(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，double Getter 版（object）。</summary>
        public static Ani DOTextSetDouble(this Text text, Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetDouble(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // TMP_Text
        /// <summary>自动播放：TMP_Text 扩展，double 插值。</summary>
        public static Ani DOTextSetDouble(this TMP_Text tmp, double? from, double to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，double Getter 版（泛型）。</summary>
        public static Ani DOTextSetDouble<T1, T2>(this TMP_Text tmp, Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetDouble(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，double Getter 版（object）。</summary>
        public static Ani DOTextSetDouble(this TMP_Text tmp, Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetDouble(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
#endif

        // ================= TextSet:decimal =================

        /// <summary>自动播放：GameObject 扩展，decimal 插值到 to。</summary>
        public static Ani DOTextSetDecimal(this GameObject go, decimal? from, decimal to, float time = 1)
            => Ani.TweenSet(time, go).TextSet(from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，decimal Getter 版（泛型）。</summary>
        public static Ani DOTextSetDecimal<T1, T2>(this GameObject go, Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, go).TextSetDecimal(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：GameObject 扩展，decimal Getter 版（object）。</summary>
        public static Ani DOTextSetDecimal(this GameObject go, Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, go).TextSetDecimal(from, to, arg1, arg2).PlayTweenLike();

        /// <summary>自动播放：MonoBehaviour 扩展，decimal 插值。</summary>
        public static Ani DOTextSetDecimal(this MonoBehaviour mb, decimal? from, decimal to, float time = 1)
            => mb.gameObject.DOTextSetDecimal(from, to, time);

        /// <summary>自动播放：MonoBehaviour 扩展，decimal Getter 版（泛型）。</summary>
        public static Ani DOTextSetDecimal<T1, T2>(this MonoBehaviour mb, Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2, float time = 1)
            => mb.gameObject.DOTextSetDecimal(from, to, arg1, arg2, time);

        /// <summary>自动播放：MonoBehaviour 扩展，decimal Getter 版（object）。</summary>
        public static Ani DOTextSetDecimal(this MonoBehaviour mb, Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null, float time = 1)
            => mb.gameObject.DOTextSetDecimal(from, to, arg1, arg2, time);

        /// <summary>自动播放：Text 组件扩展，decimal 插值。</summary>
        public static Ani DOTextSetDecimal(this Text text, decimal? from, decimal to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSet(from, to).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，decimal Getter 版（泛型）。</summary>
        public static Ani DOTextSetDecimal<T1, T2>(this Text text, Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetDecimal(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

        /// <summary>自动播放：Text 组件扩展，decimal Getter 版（object）。</summary>
        public static Ani DOTextSetDecimal(this Text text, Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, text.gameObject).TextSetDecimal(from, to, arg1, arg2).TargetText(text).PlayTweenLike();

#if EASYANI_TMP
        // TMP_Text
        /// <summary>自动播放：TMP_Text 扩展，decimal 插值。</summary>
        public static Ani DOTextSetDecimal(this TMP_Text tmp, decimal? from, decimal to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSet(from, to).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，decimal Getter 版（泛型）。</summary>
        public static Ani DOTextSetDecimal<T1, T2>(this TMP_Text tmp, Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetDecimal(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
        /// <summary>自动播放：TMP_Text 扩展，decimal Getter 版（object）。</summary>
        public static Ani DOTextSetDecimal(this TMP_Text tmp, Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).TextSetDecimal(from, to, arg1, arg2).TargetTMP(tmp).PlayTweenLike();
#endif

#endregion
    }
}