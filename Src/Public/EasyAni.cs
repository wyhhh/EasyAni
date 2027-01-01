#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace EasyAniLib
{
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public static partial class EasyAni
    {
#region Init

        /// <summary>
        /// 初始化和配置 EasyAni，主要设置各类对象池容量。
        /// </summary>
        /// <param name="fixedCap">FixedUpdate 调度器容量。默认 <see cref="Scheduler.FixedCap"/>。</param>
        /// <param name="updateCap">Update 调度器容量。默认 <see cref="Scheduler.UpdateCap"/>。</param>
        /// <param name="lateCap">LateUpdate 调度器容量。默认 <see cref="Scheduler.LateCap"/>。</param>
        /// <param name="coreCap">AniCore 对象池容量。默认 <see cref="Pools.CoreCap"/>。</param>
        /// <param name="stageCap">Stage 对象池容量。默认 <see cref="Pools.StageCap"/>。</param>
        /// <param name="arcTableCap">弧长表对象池的容量是？在画曲线和圆需要用到。</param>
        /// <param name="cubicSplineCap">三阶样条的数据class容量是？</param>
        /// <param name="vec3ListCap">设置Vec3 List的物化容量，在某些场景比如三阶样条可能用到。</param>
        /// <param name="yieldCap">Unity 协程对象的容量是？</param>
        /// <param name="safeMode">是否启用安全模式。开启后，Ani 在 Update 中发生异常会被自动 Dispose，避免影响其他 Ani。默认 false。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Init(int fixedCap = Scheduler.FixedCap,
            int updateCap = Scheduler.UpdateCap,
            int lateCap = Scheduler.LateCap,
            int coreCap = Pools.CoreCap,
            int stageCap = Pools.StageCap,
            int arcTableCap = Pools.ArcTableCap,
            int cubicSplineCap = Pools.CubicSplineCap,
            int vec3ListCap = Pools.Vec3ListCap,
            int yieldCap = Pools.YieldCap,
            bool safeMode = false)
            => InitImpl(fixedCap, updateCap, lateCap, coreCap, stageCap, arcTableCap, cubicSplineCap, vec3ListCap, yieldCap, safeMode, nameof(Init));

        /// <summary>
        /// 按需初始化：与 <see cref="Init"/> 流程相同，但<b>所有容量参数默认 0（不预热）</b>，
        /// 只初始化调度器与池容器，不预先分配任何池对象；之后首次 <c>Rent</c> 时懒创建。
        /// <para/>适合「不确定需要多少池、按需预热」的场景；需要默认预热用 <see cref="Init"/>。
        /// <para/>容量参数 <c>&gt; 0</c> 时预热对应池，<c>= 0</c> 时不预热，<c>&lt; 0</c> 抛异常。
        /// </summary>
        /// <param name="fixedCap">FixedUpdate 调度列表初始容量。默认 0（不预热）。</param>
        /// <param name="updateCap">Update 调度列表初始容量。默认 0（不预热）。</param>
        /// <param name="lateCap">LateUpdate 调度列表初始容量。默认 0（不预热）。</param>
        /// <param name="coreCap">AniCore 池预热数量。默认 0（不预热）。</param>
        /// <param name="stageCap">Stage 池预热数量。默认 0（不预热）。</param>
        /// <param name="arcTableCap">ArcTable 池预热数量。默认 0（不预热）。</param>
        /// <param name="cubicSplineCap">CubicSplineData 池预热数量。默认 0（不预热）。</param>
        /// <param name="vec3ListCap">List&lt;Vector3&gt; 池预热数量。默认 0（不预热）。</param>
        /// <param name="yieldCap">Unity 协程对象的容量是？</param>
        /// <param name="safeMode">是否开启安全模式（调度异常自动 Dispose）。默认 <c>false</c>。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void InitOnDemand(int fixedCap = 0,
            int updateCap = 0,
            int lateCap = 0,
            int coreCap = 0,
            int stageCap = 0,
            int arcTableCap = 0,
            int cubicSplineCap = 0,
            int vec3ListCap = 0,
            int yieldCap = 0,
            bool safeMode = false)
            => InitImpl(fixedCap, updateCap, lateCap, coreCap, stageCap, arcTableCap, cubicSplineCap, vec3ListCap, yieldCap, safeMode, nameof(InitOnDemand));

        /// <summary>
        /// 统一设置显示各类日志打印入口。
        /// </summary>
        /// <param name="hideWarning">是否隐藏 Warning 日志。默认 false。</param>
        /// <param name="hideInfo">是否隐藏 Info 日志。默认 false。</param>
        /// <param name="hideError">是否隐藏 Error 日志。默认 false。</param>
        /// <param name="hideExpired">是否隐藏“已过期”相关日志。默认 false。</param>
        /// <param name="hideCmdExpired">是否隐藏“Cmd 已过期”相关日志。默认 false。</param>
        /// <param name="hideCantCtrl">是否隐藏“控制状态不匹配”相关日志。默认 false。</param>
        /// <param name="hideGoInactive">是否隐藏当游戏物体不活跃时 Ani 还在运行的提醒。默认 false。</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void HideLogs(bool hideWarning = false,
            bool hideInfo = false,
            bool hideError = false,
            bool hideExpired = false,
            bool hideCmdExpired = false,
            bool hideCantCtrl = false,
            bool hideGoInactive = false)
        {
            EasyAni.hideWarning = hideWarning;
            EasyAni.hideInfo = hideInfo;
            EasyAni.hideError = hideError;
            EasyAni.hideExpired = hideExpired;
            EasyAni.hideCmdExpired = hideCmdExpired;
            EasyAni.hideCantCtrl = hideCantCtrl;
            EasyAni.hideGoInactive = hideGoInactive;
        }

#endregion

#region OverallCtrl

        /// <summary>
        /// 当前在场上激活的Ani有多少？包含Timer
        /// </summary>
        public static int actives => Pools.corePool.rentCnt;

        /// <summary>
        /// 遍历当前场上正在运行的所有 Ani，并对每个执行回调。
        /// 同时包含某些特殊的 Ani，比如 Carrier 和 Special Nodes。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定：
        /// <see cref="Filter.All"/> 两者都遍历。
        /// <see cref="Filter.Ani"/> 只遍历普通 Ani，
        /// <see cref="Filter.Timer"/> 只遍历 Timer，
        /// </summary>
        /// <param name="cb">对每个活跃 Ani 执行的回调。</param>
        /// <param name="filter">遍历范围。默认只遍历普通 Ani，不含 Timer。</param>
        /// <returns>返回遍历了多少个元素，范围与 <paramref name="filter"/> 一致。</returns>
        public static int ForEachAll(Action<Ani> cb, Filter filter = Filter.All) => ForEachAllImpl(cb, filter);

        /// <summary>
        /// 遍历当前场上正在运行的所有 Ani，并对每个执行带参数的回调（泛型参数版）。
        /// 同时包含某些特殊的 Ani，比如 Carrier 和 Special Nodes。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定：
        /// <see cref="Filter.All"/> 两者都遍历。
        /// <see cref="Filter.Ani"/> 只遍历普通 Ani，
        /// <see cref="Filter.Timer"/> 只遍历 Timer，
        /// <para/>
        /// 相比无参版，<paramref name="arg"/> 会原样传给每个回调，避免用闭包捕获外部变量。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个活跃 Ani 执行的回调，参数为 <paramref name="arg"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <param name="filter">遍历范围。默认只遍历普通 Ani，不含 Timer。</param>
        /// <returns>返回遍历了多少个元素，范围与 <paramref name="filter"/> 一致。</returns>
        public static int ForEachAll<T>(AniAction<T> cb, T arg, Filter filter = Filter.All) => ForEachAllImpl(cb, arg, filter);

        /// <summary>
        /// 重新播放场上激活的全部 Ani。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定：
        /// <see cref="Filter.All"/> 两者都操作。
        /// <see cref="Filter.Ani"/> 只操作普通 Ani（默认），
        /// <see cref="Filter.Timer"/> 只操作 Timer，
        /// </summary>
        /// <param name="restart">
        /// 如果正在播放，是否从头开始？如果正在暂停，是否重新开始？
        /// Restart 和 Resume 分别指在 Playing 和 Paused 时是否从头播放。
        /// </param>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int PlayAll(Restart restart = Restart.Always, Filter filter = Filter.All) => PlayAllImpl(restart, filter);

        /// <summary>
        /// 永久暂停场上激活的全部 Ani（直到手动 Resume）。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int PauseAll(Filter filter = Filter.All) => PauseAllImpl(filter);

        /// <summary>
        /// 暂停场上激活的全部 Ani，持续 <paramref name="duration"/> 秒后自动恢复。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <param name="repause">
        /// 如果 Ani 已经处于暂停状态，是否重新计算暂停时长。
        /// <c>true</c>（默认）表示重新暂停，<c>false</c> 表示保持原暂停。
        /// </param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int PauseAll(float duration, Filter filter = Filter.All, bool repause = true) => PauseAllImpl(duration, filter, repause);

        /// <summary>
        /// 暂停场上激活的全部 Ani，直到 <paramref name="until"/> 条件满足后自动恢复（泛型条件版）。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <typeparam name="T">条件参数类型。</typeparam>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <param name="repause">
        /// 如果 Ani 已经处于暂停状态，是否重新计算暂停条件。
        /// <c>true</c>（默认）表示重新暂停，<c>false</c> 表示保持原暂停。
        /// </param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int PauseAll<T>(AniCond<T> until, T arg, Filter filter = Filter.All, bool repause = true) =>
            PauseAllImpl(until, arg, filter, repause);

        /// <summary>
        /// 暂停场上激活的全部 Ani，直到 <paramref name="until"/> 条件满足后自动恢复（object 条件版）。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <param name="repause">
        /// 如果 Ani 已经处于暂停状态，是否重新计算暂停条件。
        /// <c>true</c>（默认）表示重新暂停，<c>false</c> 表示保持原暂停。
        /// </param>
        /// <param name="arg">传给条件的参数。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int PauseAll(AniCond until, Filter filter = Filter.All, bool repause = true, object arg = null) => PauseAllImpl(until, filter, repause, arg);

        /// <summary>
        /// 恢复场上激活的全部 Ani。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int ResumeAll(Filter filter = Filter.All) => ResumeAllImpl(filter);

        /// <summary>
        /// 停止场上激活的全部 Ani。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int StopAll(Filter filter = Filter.All) => StopAllImpl(filter);

        /// <summary>
        /// 倒带场上激活的全部 Ani。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <param name="pause">倒带后是否暂停。默认 <c>true</c>。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int RewindAll(Filter filter = Filter.All, bool pause = true) => RewindAllImpl(filter, pause);

        /// <summary>
        /// 完成场上激活的全部 Ani，直接走到终点。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <param name="hideGo">完成时是否隐藏宿主 GameObject。默认 <c>false</c>。</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int CompleteAll(Filter filter = Filter.All, bool hideGo = false) => CompleteAllImpl(filter, hideGo);

        /// <summary>
        /// Dispose 场上激活的全部 Ani，彻底回收。
        /// <para/>
        /// 是否包含 Timer 由 <paramref name="filter"/> 决定，默认只操作普通 Ani。
        /// </summary>
        /// <param name="filter">操作范围。默认只操作普通 Ani，不含 Timer。</param>
        /// <param name="disposeWith">是否同步释放每个 Ani 绑定的 With 元素？</param>
        /// <returns>返回操作了多少个，范围与 <paramref name="filter"/> 一致。</returns>
        public static int DisposeAll(Filter filter = Filter.All, bool disposeWith = true) => DisposeAllImpl(filter, disposeWith);

#endregion

#region Scheduler

        /// <summary>
        /// 当前调度器是否正在运行任务中？即在FixedUpdate、Update或LateUpdate任意
        /// 有Ani正在运行：
        /// </summary>
        public static bool isBusy => Scheduler.isBusy;

        /// <summary>
        /// 设置调度器是否启用。
        /// </summary>
        /// <param name="enable">是否启用。默认 <c>true</c>。</param>
        public static void SchedulerEnabled(bool enable = true) => Scheduler.ins.enabled = enable;

#endregion

#region Config

        /// <summary>
        /// 是否启用安全模式。
        /// 开启后，在发布模式下，Ani 在 Update 中发生异常时会被自动 Dispose，避免影响其他 Ani。
        /// 关闭后，异常会直接抛出，便于定位问题。
        /// *对编辑器模式不影响。
        /// </summary>
        public static bool safeMode;

        /// <summary>
        /// 是否隐藏警告。
        /// </summary>
        public static bool hideWarning;

        /// <summary>
        /// 是否隐藏信息。
        /// </summary>
        public static bool hideInfo;

        /// <summary>
        /// 是否隐藏错误。
        /// </summary>
        public static bool hideError;

        /// <summary>
        /// 是否隐藏过期提醒。
        /// </summary>
        public static bool hideExpired;

        /// <summary>
        /// 是否隐藏 Cmd 执行时的过期提醒。
        /// </summary>
        public static bool hideCmdExpired;

        /// <summary>
        /// 是否隐藏 Ctrl 指令执行时状态不匹配的提醒。
        /// </summary>
        public static bool hideCantCtrl;

        /// <summary>
        /// 是否隐藏当游戏物体不活跃时 Ani 还在运行的提醒。
        /// </summary>
        public static bool hideGoInactive;

        /// <summary>
        /// 是否开启上下文 <see cref="Ctx"/> 清空字段在 Reset时，
        /// 默认不开启：
        /// </summary>
        public static bool ctxClearOnReset;

#endregion

#region DelayCall

        /// <summary>
        /// 指定对应延迟，然后执行一个回调。就是<see cref="Timer.Run(float, AniAction, object)"/>的实现。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="cb">回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        /// <returns>启动的 Timer Ani。</returns>
        public static Ani DelayCall<T>(float delay, AniAction<T> cb, T arg) => Timer.Run(delay, cb, arg);

        /// <summary>
        /// DelayCall object 参数版：
        /// </summary>
        public static Ani DelayCall(float delay, AniAction cb, object arg = null) => Timer.Run(delay, cb, arg);

#endregion
    }

    /// <summary>
    /// 日志工具类。
    /// </summary>
    public static class Log
    {
        /// <summary>
        /// 输出 Info 日志。
        /// </summary>
        /// <param name="msg">日志消息。</param>
        [Conditional("UNITY_EDITOR")]
        public static void Info(object msg)
        {
            if (!EasyAni.hideInfo) Debug.Log(FormatLog(InfoFlag, msg));
        }

        /// <summary>
        /// 输出 Warning 日志。
        /// </summary>
        /// <param name="msg">日志消息。</param>
        [Conditional("UNITY_EDITOR")]
        public static void Warning(string msg)
        {
            if (!EasyAni.hideWarning) Debug.LogWarning(FormatLog(WarnFlag, msg));
        }

        /// <summary>
        /// 输出 Error 日志。
        /// </summary>
        /// <param name="msg">日志消息。</param>
        [Conditional("UNITY_EDITOR")]
        public static void Error(string msg)
        {
            if (!EasyAni.hideError) ErrorImpl(msg);
        }

        internal static void ErrorImpl(string msg) => Debug.LogError(FormatLog(ErrorFlag, msg));

        /// <summary>
        /// 输出事件异常日志。
        /// </summary>
        /// <param name="type">所属 类型。</param>
        /// <param name="eventName">事件名。</param>
        /// <param name="ex">异常。</param>
        [Conditional("UNITY_EDITOR")]
        public static void EventError<T>(T type, string eventName, Exception ex) where T : IName
        {
            Error($"`{eventName}` 事件异常: `{ex.GetType().Name}`:  {ex.Message} \n" +
                  $"  所属 {typeof(T)}: ` {type.name} `\n" +
                  $"  异常位置: ` {ex.TargetSite?.Name} `\n" +
                  $"  详细堆栈:\n` {ex.StackTrace} `");
        }

        [Conditional("UNITY_EDITOR")]
        internal static void AniCallbackError(Ani ani, string cbName, Exception ex)
        {
            Error($"`{cbName}` 回调异常: `{ex.GetType().Name}`:  {ex.Message} \n" +
                  $"  所属 Ani: ` {ani.name} `\n" +
                  $"  异常位置: ` {ex.TargetSite?.Name} `\n" +
                  $"  详细堆栈:\n` {ex.StackTrace} `");
        }

        [Conditional("UNITY_EDITOR")]
        internal static void CallbackError(string cbName, Exception ex)
        {
            Error($"`{cbName}` 回调异常: `{ex.GetType().Name}`:  {ex.Message} \n" +
                  $"  异常位置: ` {ex.TargetSite?.Name} `\n" +
                  $"  详细堆栈:\n` {ex.StackTrace} `");
        }

        public static InvalidOperationException NewInvalidOperationException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static NotSupportedException NewNotSupportedException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static ArgumentOutOfRangeException NewArgumentOutOfRangeException(string paramName, string msg) => new(paramName, FormatLog(ErrorFlag, msg));
        public static ArgumentNullException NewArgumentNullException(string paramName, string msg) => new(paramName, FormatLog(ErrorFlag, msg));
        public static ArgumentException NewArgumentException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static IndexOutOfRangeException NewIndexOutOfRangeException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static MissingComponentException NewMissingComponentException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static MissingReferenceException NewMissingReferenceException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static KeyNotFoundException NewKeyNotFoundException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static CustomTweenException NewCustomTweenException(string msg) => new(FormatLog(ErrorFlag, msg));
        public static ChainException NewChainException(string msg) => new(FormatLog(ErrorFlag, msg));
        static string FormatLog(string flag, object msg) => $"{flag} 「{Time.frameCount}」 {msg} ";
        const string InfoFlag = "<color=cyan>[EasyAni]</color>";
        const string WarnFlag = "<color=yellow>[EasyAni]</color>";
        const string ErrorFlag = "<color=red>❌[EasyAni]</color>";
    }

    /// <summary>
    /// 自定义的 Custom Tween 异常，当未设置 Setter 或 Apply 时
    /// 抛出：
    /// </summary>
    public sealed class CustomTweenException : Exception
    {
        public CustomTweenException(string msg) : base(msg)
        {
        }
    }

    /// <summary>
    /// 自定义的 Chain 异常，当在运行 Chain 时发生然后异常时
    /// （比如计算总进度时存在循环或 Until PlayType）抛出：
    /// </summary>
    public sealed class ChainException : Exception
    {
        public ChainException(string msg) : base(msg)
        {
        }
    }

    /// <summary>
    /// 断言工具类。
    /// </summary>
    public static class Assert
    {
        /// <summary>
        /// 断言条件为真。
        /// </summary>
        /// <param name="b">条件。</param>
        /// <param name="msg">失败消息。默认 "断言失败！"。</param>
        [Conditional("UNITY_EDITOR")]
        public static void That([DoesNotReturnIf(false)] bool b, string msg = "断言失败！") => Debug.Assert(b, msg);
    }
}