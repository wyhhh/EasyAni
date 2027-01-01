#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using UnityEngine;
using UnityEngine.UI;
#if EASYANI_TMP
using TMPro;
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
#region ArcText

        /// <summary>
        /// 沿圆弧飘出的文本/数字（3D 通用版）：从 <paramref name="headPos"/> 开始，沿
        /// <paramref name="planeNormal"/> 确定的平面、以 <paramref name="radius"/> 为半径、
        /// 从 <paramref name="startDir"/> 方向扫过 <paramref name="sweepDeg"/> 度。
        /// <para/>
        /// <b>圆心</b> = <c>headPos - startDir.normalized * radius</c>。
        /// 也就是说 <paramref name="headPos"/> 是“弧的起点”（数字出现的位置），
        /// 圆心在起点的反方向 <paramref name="radius"/> 处。
        /// <para/>
        /// <b>平面</b>由 <paramref name="planeNormal"/> 确定：<c>Quaternion.LookRotation(planeNormal, Vector3.up)</c>。
        /// 局部 u 轴 = <c>plane * Vector3.right</c>，v 轴 = <c>plane * Vector3.up</c>。
        /// <paramref name="startDir"/> 会投影到该平面，用 <c>Atan2</c> 算出起始角。
        /// <para/>
        /// <b>扫向</b>：<paramref name="clockwise"/> 为 false 时逆时针（角度增加），
        /// 为 true 时顺时针（角度减少）。扫过角 = <paramref name="sweepDeg"/>。
        /// <para/>
        /// 适用于：头顶伤害数字、飘字、拾取提示等“从某位置沿弧飘出”的效果。
        /// 2D 俯视角的便利版见 <see cref="ArcText2D"/>。
        /// </summary>
        /// <param name="headPos">弧的起点（数字出现的世界坐标，通常是角色头顶）。</param>
        /// <param name="planeNormal">弧所在平面的法线。例如 XY 平面用 <c>Vector3.forward</c>，面向相机用 <c>camera.forward</c>。</param>
        /// <param name="startDir">起点相对圆心的方向（平面内）。例如 <c>Vector3.right</c> 表示起点在圆心右侧，数字从右往左上/下飘。</param>
        /// <param name="sweepDeg">扫过的角度（度）。默认 90（四分之一弧）。</param>
        /// <param name="clockwise">平面内的旋向：false 逆时针，true 顺时针。默认 false。</param>
        /// <param name="radius">弧半径（飘出距离）。默认 0.5。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>（先快后慢，像“飘出去后减速”）。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        public Ani ArcText(Vector3 headPos, Vector3 planeNormal, Vector3 startDir, float sweepDeg = 90f,
            bool clockwise = false, float radius = 0.5f, Ease ease = Ease.OutCubic, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(ArcText)) : ArcTextAndSet(headPos, planeNormal, startDir, sweepDeg, clockwise, radius, ease, local, target);

        /// <summary>
        /// 沿圆弧飘出的文本/数字（2D 俯视角便利版）：只确定头顶位置、半径、往左/往右，
        /// 内部转调 3D 通用版 <see cref="ArcText"/>。
        /// <para/>
        /// 平面固定为 XY（<c>planeNormal = Vector3.forward</c>）：
        /// <list type="bullet">
        /// <item><paramref name="toLeft"/> 为 true：<c>startDir = Vector3.right</c>（起点在圆心右侧），逆时针扫过，数字从右往左上飘。</item>
        /// <item><paramref name="toLeft"/> 为 false：<c>startDir = Vector3.left</c>（起点在圆心左侧），顺时针扫过，数字从左往右上飘。</item>
        /// </list>
        /// <para/>
        /// 如果游戏是 XZ 平面（Y 固定）的俯视角，用 3D 版并传 <c>planeNormal = Vector3.up</c>。
        /// </summary>
        /// <param name="headPos">弧的起点（数字出现的世界坐标，通常是角色头顶）。</param>
        /// <param name="swapDeg">扫过的角度（度）。默认 90（四分之一弧）。</param>
        /// <param name="toLeft">是否往左飘：true 从右往左上飘，false 从左往右上飘。默认 true。</param>
        /// <param name="radius">弧半径（飘出距离）。默认 0.5。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        public Ani ArcText2D(Vector3 headPos, float swapDeg = 90f,
            bool toLeft = true, float radius = 0.5f, Ease ease = Ease.OutCubic, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(ArcText2D)) : ArcText2DAndSet(headPos, swapDeg, toLeft, radius, ease, local, target);

#endregion

#region RaiseText

        /// <summary>
        /// 直线飘字：从 <paramref name="headPos"/> 沿 <paramref name="offset"/> 方向移动，播完隐藏。
        /// <para/>
        /// 等价于 <c>Move(target, headPos, headPos + offset, local).ShowOnEnd(false).EaseMode(ease)</c>。
        /// 默认 <see cref="Ease.OutCubic"/>，即“先快后慢”，像“飘出去后减速”。
        /// <para/>
        /// <paramref name="offset"/> 是位移量（方向 + 距离），不是目标位置：
        /// 终点 = <c>headPos + offset</c>。例如 <c>offset = (0, 1, 0)</c> 表示向上飘 1 个单位。
        /// <para/>
        /// 与 <see cref="ArcText"/> 的区别：<c>ArcText</c> 沿弧飘，<c>RaiseText</c> 沿直线飘。
        /// </summary>
        /// <param name="headPos">起点（通常是角色头顶）。</param>
        /// <param name="offset">位移量（方向 + 距离），不是目标位置。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        public Ani RaiseText(Vector3 headPos, Vector3 offset, Ease ease = Ease.OutCubic,
            bool local = false, object target = null) => cantCompile ? LogCantCompile(nameof(RaiseText)) :
            MoveTarget(target, headPos, headPos + offset, local, nameof(RaiseText))
                .HideOnEnd().EaseMode(ease);

#endregion
    }

    /// <summary>
    /// 数字字符串缓存：缓存小范围整数的 <c>ToString</c> 结果，避免每次飘字分配 string。
    /// <para/>
    /// 使用前调用 <see cref="Init"/> 初始化（建议在 GameManager.Awake）：
    /// <code>
    /// NumCache.Init(-999, 9999);
    /// </code>
    /// 未初始化时，<see cref="Get"/> 退化为直接 <c>ToString</c>，不影响正确性。
    /// <para/>
    /// 配合 <see cref="NumText"/> 使用：<c>ArcText(pos, 123)</c> 会自动走缓存。
    /// </summary>
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public static partial class NumCache
    {
        /// <summary>缓存下限（含）。未初始化时为 -1023。</summary>
        public static int min { get; private set; } = -1023;

        /// <summary>缓存上限（含）。未初始化时为 1023。</summary>
        public static int max { get; private set; } = 1023;

        /// <summary>缓存是否已经初始化？</summary>
        public static bool inited => cache != null;

        internal static string[] cache;

        /// <summary>
        /// 初始化缓存。建议在游戏启动时调用一次。
        /// 已初始化时直接返回，不重复分配、不清空已有缓存。
        /// </summary>
        /// <param name="min">缓存下限（含）。默认 -1023。</param>
        /// <param name="max">缓存上限（含）。默认 1023。</param>
        public static void Init(int min = -1023, int max = 1023)
        {
            if (inited) return;

            if (min > max)
                throw Log.NewArgumentException($"{nameof(NumCache)}: min ({min}) 不能大于 max ({max})");

            NumCache.min = min;
            NumCache.max = max;
            cache = new string[max - min + 1];
        }

        /// <summary>
        /// 获取 <paramref name="v"/> 的字符串。在缓存范围内走缓存，否则直接 <c>ToString</c>。
        /// 未调用 <see cref="Init"/> 时退化为直接 <c>ToString</c>。
        /// </summary>
        public static string Get(int v)
        {
            if (cache == null || v < min || v > max)
                return v.ToString();

            var idx = v - min;
            return cache[idx] ??= v.ToString();
        }
    }

    /// <summary>
    /// 数字或字符串文本：支持 <c>int</c> 和 <c>string</c> 的隐式转换。
    /// <para/>
    /// <c>int</c> 走 <see cref="NumCache"/> 缓存，<c>string</c> 直接使用。
    /// 用法：<c>ArcText(pos, 123)</c> 或 <c>ArcText(pos, "暴击!")</c>。
    /// </summary>
    public readonly struct NumText
    {
        readonly int num;
        readonly string str;

        NumText(int num)
        {
            this.num = num;
            str = null;
        }

        NumText(string str)
        {
            num = 0;
            this.str = str;
        }

        public static implicit operator NumText(int v) => new(v);
        public static implicit operator NumText(string v) => new(v);

        /// <summary>转为显示文本。数字走缓存，字符串直接返回。</summary>
        public string Text() => str ?? NumCache.Get(num);

        public override string ToString() => Text();
    }

    partial class Preset
    {
#region ArcText

        /// <summary>
        /// 从对象池取一个 <see cref="Text"/> 预制体实例，设置文本后沿 2D 圆弧飘出，播完自动归还对象池。
        /// <para/>
        /// 流程：<c>TextPool</c>（从池取实例、设置 <c>text</c>）→ <see cref="ArcText2D"/>（沿弧飘）→
        /// <c>ShowOnEnd(false)</c>（播完隐藏 GameObject，避免归还前闪一下）→ <c>Play</c>。
        /// <para/>
        /// <paramref name="text"/> 支持 <c>int</c> / <c>string</c> 隐式转换：
        /// 传 <c>int</c> 走 <see cref="NumCache"/> 缓存，传 <c>string</c> 直接使用。
        /// <para/>
        /// <paramref name="id"/> 用于在同一个 <paramref name="prefab"/> 下开多个独立对象池
        /// （比如“伤害数字池”和“治疗数字池”共用同一个预制体但互不干扰）。
        /// </summary>
        /// <param name="prefab">文本预制体（带 <see cref="Text"/> 组件）。池按 prefab + id 共享。</param>
        /// <param name="text">显示文本。传 <c>int</c> 走数字缓存，传 <c>string</c> 直接使用。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="headPos">弧的起点（数字出现的世界坐标，通常是角色头顶）。</param>
        /// <param name="swapDeg">扫过的角度（度）。默认 90（四分之一弧）。</param>
        /// <param name="toLeft">是否往左飘：true 从右往左上飘，false 从左往右上飘。默认 true。</param>
        /// <param name="radius">弧半径（飘出距离）。默认 0.5。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="time">持续时间（秒）。默认 0.4。</param>
        /// <param name="id">对象池区分 id，同一 prefab 下用于开多个独立池。默认 null。</param>
        public static Ani DOPoolArcText2D(this Text prefab, NumText text, Transform parent,
            Vector3 headPos, float swapDeg = 90f,
            bool toLeft = true, float radius = 0.5f, Ease ease = Ease.OutCubic,
            bool local = false, object target = null, float time = 0.4f, string id = null) =>
            Ani.TextPool(prefab, text, parent, time, id)
                .ArcText2D(headPos, swapDeg, toLeft, radius, ease, local, target)
                .Play();

#if EASYANI_TMP

        /// <summary>
        /// 从对象池取一个 <see cref="TMP_Text"/> 预制体实例，设置文本后沿 2D 圆弧飘出，播完自动归还对象池。
        /// <para/>
        /// 流程：<c>TmpPool</c>（从池取实例、设置 <c>text</c>）→ <see cref="ArcText2D"/>（沿弧飘）→
        /// <c>ShowOnEnd(false)</c>（播完隐藏 GameObject，避免归还前闪一下）→ <c>Play</c>。
        /// <para/>
        /// <paramref name="text"/> 支持 <c>int</c> / <c>string</c> 隐式转换：
        /// 传 <c>int</c> 走 <see cref="NumCache"/> 缓存，传 <c>string</c> 直接使用。
        /// <para/>
        /// 支持 <see cref="TextMeshProUGUI"/> 和 <see cref="TextMeshPro"/>；
        /// <paramref name="id"/> 用于同一 <paramref name="prefab"/> 下开多个独立对象池。
        /// </summary>
        /// <param name="prefab">文本预制体（带 <see cref="TMP_Text"/> 组件）。池按 prefab + id 共享。</param>
        /// <param name="text">显示文本。传 <c>int</c> 走数字缓存，传 <c>string</c> 直接使用。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="headPos">弧的起点（数字出现的世界坐标，通常是角色头顶）。</param>
        /// <param name="swapDeg">扫过的角度（度）。默认 90（四分之一弧）。</param>
        /// <param name="toLeft">是否往左飘：true 从右往左上飘，false 从左往右上飘。默认 true。</param>
        /// <param name="radius">弧半径（飘出距离）。默认 0.5。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="time">持续时间（秒）。默认 0.4。</param>
        /// <param name="id">对象池区分 id，同一 prefab 下用于开多个独立池。默认 null。</param>
        public static Ani DOPoolArcText2D(this TMP_Text prefab, NumText text, Transform parent,
            Vector3 headPos, float swapDeg = 90f,
            bool toLeft = true, float radius = 0.5f, Ease ease = Ease.OutCubic,
            bool local = false, object target = null, float time = 0.4f, string id = null)
        {
            return Ani.TmpPool(prefab, text, parent, time, id)
                .ArcText2D(headPos, swapDeg, toLeft, radius, ease, local, target)
                .Play();
        }
#endif

        /// <summary>
        /// 从对象池取一个 <see cref="Text"/> 预制体实例，设置文本后沿 3D 圆弧飘出，播完自动归还对象池。
        /// <para/>
        /// 流程：<c>TextPool</c>（从池取实例、设置 <c>text</c>）→ <see cref="ArcText"/>（沿 3D 弧飘）→
        /// <c>ShowOnEnd(false)</c>（播完隐藏 GameObject，避免归还前闪一下）→ <c>Play</c>。
        /// <para/>
        /// <paramref name="text"/> 支持 <c>int</c> / <c>string</c> 隐式转换：
        /// 传 <c>int</c> 走 <see cref="NumCache"/> 缓存，传 <c>string</c> 直接使用。
        /// <para/>
        /// 弧的平面由 <paramref name="planeNormal"/> 确定，起点方向由 <paramref name="startDir"/> 确定，
        /// 圆心 = <c>headPos - startDir.normalized * radius</c>。
        /// <paramref name="id"/> 用于在同一个 <paramref name="prefab"/> 下开多个独立对象池。
        /// </summary>
        /// <param name="prefab">文本预制体（带 <see cref="Text"/> 组件）。池按 prefab + id 共享。</param>
        /// <param name="text">显示文本。传 <c>int</c> 走数字缓存，传 <c>string</c> 直接使用。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="headPos">弧的起点（数字出现的世界坐标，通常是角色头顶）。</param>
        /// <param name="planeNormal">弧所在平面的法线。例如 XY 平面用 <c>Vector3.forward</c>，面向相机用 <c>camera.forward</c>。</param>
        /// <param name="startDir">起点相对圆心的方向（平面内）。例如 <c>Vector3.right</c> 表示起点在圆心右侧。</param>
        /// <param name="sweepDeg">扫过的角度（度）。默认 90（四分之一弧）。</param>
        /// <param name="clockwise">平面内的旋向：false 逆时针，true 顺时针。默认 false。</param>
        /// <param name="radius">弧半径（飘出距离）。默认 0.5。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="time">持续时间（秒）。默认 0.4。</param>
        /// <param name="id">对象池区分 id，同一 prefab 下用于开多个独立池。默认 null。</param>
        public static Ani DOPoolArcText(this Text prefab, NumText text, Transform parent,
            Vector3 headPos, Vector3 planeNormal, Vector3 startDir,
            float sweepDeg = 90f, bool clockwise = false, float radius = 0.5f, Ease ease = Ease.OutCubic,
            bool local = false, object target = null, float time = 0.4f, string id = null)
            => Ani.TextPool(prefab, text, parent, time, id)
                .ArcText(headPos, planeNormal, startDir, sweepDeg, clockwise, radius, ease, local, target)
                .Play();

#if EASYANI_TMP

        /// <summary>
        /// 从对象池取一个 <see cref="TMP_Text"/> 预制体实例，设置文本后沿 3D 圆弧飘出，播完自动归还对象池。
        /// <para/>
        /// 流程：<c>TmpPool</c>（从池取实例、设置 <c>text</c>）→ <see cref="ArcText"/>（沿 3D 弧飘）→
        /// <c>ShowOnEnd(false)</c>（播完隐藏 GameObject，避免归还前闪一下）→ <c>Play</c>。
        /// <para/>
        /// <paramref name="text"/> 支持 <c>int</c> / <c>string</c> 隐式转换：
        /// 传 <c>int</c> 走 <see cref="NumCache"/> 缓存，传 <c>string</c> 直接使用。
        /// <para/>
        /// 支持 <see cref="TextMeshProUGUI"/> 和 <see cref="TextMeshPro"/>；
        /// 弧的平面由 <paramref name="planeNormal"/> 确定，起点方向由 <paramref name="startDir"/> 确定。
        /// </summary>
        /// <param name="prefab">文本预制体（带 <see cref="TMP_Text"/> 组件）。池按 prefab + id 共享。</param>
        /// <param name="text">显示文本。传 <c>int</c> 走数字缓存，传 <c>string</c> 直接使用。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="headPos">弧的起点（数字出现的世界坐标，通常是角色头顶）。</param>
        /// <param name="planeNormal">弧所在平面的法线。例如 XY 平面用 <c>Vector3.forward</c>，面向相机用 <c>camera.forward</c>。</param>
        /// <param name="startDir">起点相对圆心的方向（平面内）。例如 <c>Vector3.right</c> 表示起点在圆心右侧。</param>
        /// <param name="sweepDeg">扫过的角度（度）。默认 90（四分之一弧）。</param>
        /// <param name="clockwise">平面内的旋向：false 逆时针，true 顺时针。默认 false。</param>
        /// <param name="radius">弧半径（飘出距离）。默认 0.5。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="time">持续时间（秒）。默认 0.4。</param>
        /// <param name="id">对象池区分 id，同一 prefab 下用于开多个独立池。默认 null。</param>
        public static Ani DOPoolArcText(this TMP_Text prefab, NumText text, Transform parent,
            Vector3 headPos, Vector3 planeNormal, Vector3 startDir,
            float sweepDeg = 90f, bool clockwise = false, float radius = 0.5f, Ease ease = Ease.OutCubic,
            bool local = false, object target = null, float time = 0.4f, string id = null)
            => Ani.TmpPool(prefab, text, parent, time, id)
                .ArcText(headPos, planeNormal, startDir, sweepDeg, clockwise, radius, ease, local, target)
                .Play();

#endif

#endregion

#region RaiseText

        /// <summary>
        /// 从对象池取一个 <see cref="Text"/> 预制体实例，设置文本后沿直线飘出，播完自动归还对象池。
        /// <para/>
        /// 流程：<c>TextPool</c>（从池取实例、设置 <c>text</c>）→ <see cref="RaiseText"/>（沿直线飘）→ <c>Play</c>。
        /// <see cref="RaiseText"/> 内部已调用 <c>ShowOnEnd(false)</c>（播完隐藏 GameObject，避免归还前闪一下）。
        /// <para/>
        /// <paramref name="text"/> 支持 <c>int</c> / <c>string</c> 隐式转换：
        /// 传 <c>int</c> 走 <see cref="NumCache"/> 缓存，传 <c>string</c> 直接使用。
        /// <para/>
        /// <paramref name="id"/> 用于在同一个 <paramref name="prefab"/> 下开多个独立对象池
        /// （比如“伤害数字池”和“治疗数字池”共用同一个预制体但互不干扰）。
        /// </summary>
        /// <param name="prefab">文本预制体（带 <see cref="Text"/> 组件）。池按 prefab + id 共享。</param>
        /// <param name="text">显示文本。传 <c>int</c> 走数字缓存，传 <c>string</c> 直接使用。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="headPos">起点（通常是角色头顶）。</param>
        /// <param name="offset">位移量（方向 + 距离），不是目标位置。例如 <c>(0, 1, 0)</c> 表示向上飘 1 个单位。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="time">持续时间（秒）。默认 0.4。</param>
        /// <param name="id">对象池区分 id，同一 prefab 下用于开多个独立池。默认 null。</param>
        public static Ani DOPoolRaiseText(this Text prefab, NumText text, Transform parent,
            Vector3 headPos, Vector3 offset,
            Ease ease = Ease.OutCubic, bool local = false, object target = null,
            float time = 0.4f, string id = null) =>
            Ani.TextPool(prefab, text, parent, time, id)
                .RaiseText(headPos, offset, ease, local, target)
                .Play();

#if EASYANI_TMP

        /// <summary>
        /// 从对象池取一个 <see cref="TMP_Text"/> 预制体实例，设置文本后沿直线飘出，播完自动归还对象池。
        /// <para/>
        /// 流程：<c>TmpPool</c>（从池取实例、设置 <c>text</c>）→ <see cref="RaiseText"/>（沿直线飘）→ <c>Play</c>。
        /// <see cref="RaiseText"/> 内部已调用 <c>ShowOnEnd(false)</c>（播完隐藏 GameObject，避免归还前闪一下）。
        /// <para/>
        /// <paramref name="text"/> 支持 <c>int</c> / <c>string</c> 隐式转换：
        /// 传 <c>int</c> 走 <see cref="NumCache"/> 缓存，传 <c>string</c> 直接使用。
        /// <para/>
        /// 支持 <see cref="TextMeshProUGUI"/> 和 <see cref="TextMeshPro"/>；
        /// <paramref name="id"/> 用于同一 <paramref name="prefab"/> 下开多个独立对象池。
        /// </summary>
        /// <param name="prefab">文本预制体（带 <see cref="TMP_Text"/> 组件）。池按 prefab + id 共享。</param>
        /// <param name="text">显示文本。传 <c>int</c> 走数字缓存，传 <c>string</c> 直接使用。</param>
        /// <param name="parent">父级 Transform，可为 null。</param>
        /// <param name="headPos">起点（通常是角色头顶）。</param>
        /// <param name="offset">位移量（方向 + 距离），不是目标位置。例如 <c>(0, 1, 0)</c> 表示向上飘 1 个单位。</param>
        /// <param name="ease">缓动类型。默认 <see cref="Ease.OutCubic"/>。</param>
        /// <param name="local">是否使用 localPosition（仅对 Transform 生效）。默认 false。</param>
        /// <param name="target">目标组件，可为 null（默认用 Ani 绑定的 Transform）。</param>
        /// <param name="time">持续时间（秒）。默认 0.4。</param>
        /// <param name="id">对象池区分 id，同一 prefab 下用于开多个独立池。默认 null。</param>
        public static Ani DOPoolRaiseText(this TMP_Text prefab, NumText text, Transform parent,
            Vector3 headPos, Vector3 offset,
            Ease ease = Ease.OutCubic, bool local = false, object target = null,
            float time = 0.4f, string id = null) =>
            Ani.TmpPool(prefab, text, parent, time, id)
                .RaiseText(headPos, offset, ease, local, target)
                .Play();

#endif

#endregion
    }
}