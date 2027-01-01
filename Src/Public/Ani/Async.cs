using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
#endif

namespace EasyAniLib
{
#region AniYield

    /// <summary>
    /// 协程等待指令（带参数版）：每帧调用检查完成条件，
    /// 条件满足或 Ani 过期时结束等待。
    /// 用于 <c>yield return ani.AwaitComplete();</c> 等场景。
    /// <para/>
    /// 参数通过字段传递，避免闭包分配。
    /// </summary>
    public sealed class AniYield<T> : CustomYieldInstruction
    {
        readonly Ani ani;
        readonly Func<AniCtx<T>, bool> isDone;
        readonly T arg;
        readonly string instruction;

        public AniYield(Ani ani, Func<AniCtx<T>, bool> isDone, T arg, string instruction = null)
        {
            Ctrl.CheckIsDone(ani, isDone, nameof(AniYield<T>));

            this.ani = ani;
            this.isDone = isDone;
            this.arg = arg;
            this.instruction = instruction;
        }

        public override bool keepWaiting
        {
            get
            {
                if (Ctrl.CheckExpired(ani, instruction, nameof(AniYield<T>))) return false;

                return !isDone(new(ani, arg));
            }
        }
    }

#endregion

    partial struct Ani
    {
#region Coroutine

        /// <summary>
        /// 创建等待指令。等价于 <c>new AniYield(this, isDone, default, instruction)</c>。
        /// </summary>
        /// <param name="isDone">完成条件。返回 true 时结束等待。</param>
        /// <param name="instruction">指令名（用于 warning 信息）。</param>
        public AniYield<Unit> NewYield(Func<AniCtx<Unit>, bool> isDone, string instruction = null) => new(this, isDone, default, instruction);

        /// <summary>
        /// 创建等待指令泛型参数版。等价于 <c>new AniYield(this, isDone, arg, instruction)</c>。
        /// </summary>
        /// <param name="isDone">完成条件。返回 true 时结束等待。</param>
        /// <param name="arg">需要传递的参数是？</param>
        /// <param name="instruction">指令名（用于 warning 信息）。</param> 
        public AniYield<T> NewYield<T>(Func<AniCtx<T>, bool> isDone, T arg = default, string instruction = null) => new(this, isDone, arg, instruction);

        /// <summary>
        /// 自动选择动画完成的 Yield，如果是 OneShot 选择 Expired 可以防止 Log 提示：
        /// </summary>
        public CustomYieldInstruction Await() => isOneShot ? AwaitExpired() : AwaitComplete();

        /// <summary>等待 Ani 启动（<c>isStarted</c>）。</summary>
        public CustomYieldInstruction AwaitStarted() =>
            CtrlYield.Spawn(this, static c => c.ctrl.ani.isStarted, nameof(AwaitStarted));

        /// <summary>等待 Ani 运行（<c>isRunning</c>）。</summary>
        public CustomYieldInstruction AwaitRunning()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isRunning, nameof(AwaitRunning));

        /// <summary>等待进入 Ready 状态（<c>isReady</c>）。</summary>
        public CustomYieldInstruction AwaitReady()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isFirst, nameof(AwaitReady));

        /// <summary>等待进入 Delaying 状态（<c>isDelaying</c>）。</summary>
        public CustomYieldInstruction AwaitDelaying()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isDelaying, nameof(AwaitDelaying));

        /// <summary>等待进入 Playing 状态（<c>isPlaying</c>）。</summary>
        public CustomYieldInstruction AwaitPlaying()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isPlaying, nameof(AwaitPlaying));

        /// <summary>等待 Ani 暂停（<c>isPaused</c>）。</summary>
        public CustomYieldInstruction AwaitPaused()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isPaused, nameof(AwaitPaused));

        /// <summary>等待 Ani 停止（<c>isStopped</c>）。</summary>
        public CustomYieldInstruction AwaitStop()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStopped, nameof(AwaitStop));

        /// <summary>等待 Ani 完成（<c>isComplete</c>）。</summary>
        public CustomYieldInstruction AwaitComplete()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isComplete, nameof(AwaitComplete));

        /// <summary>等待 Ani 结束（Stop 或 Complete）（<c>isEnd</c>）。</summary>
        public CustomYieldInstruction AwaitEnded()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isEnded, nameof(AwaitEnded));

        /// <summary>
        /// 等待 Ani 过期（<c>isExpired</c>）。
        /// <para/>
        /// 与其他等待不同，过期本身就是预期结果，因此传入 <c>checkExpired: false</c>，
        /// 不触发过期 Warning，而是由 <c>isDone</c> 条件（<c>ani.expired</c>）正常结束等待。
        /// </summary>
        public CustomYieldInstruction AwaitExpired()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isExpired, nameof(AwaitExpired), checkExpired: false);

        /// <summary>
        /// 等待 Ani 整体进度达到 <paramref name="progress"/>（0~1，含循环）。
        /// <para/>
        /// 条件：<c>ani.totalProgress &gt;= progress</c>。
        /// </summary>
        /// <param name="progress">目标进度（0~1）。</param>
        public CustomYieldInstruction AwaitTotalProgress(float progress) => CtrlYield.Spawn(this, static c => c.ctrl.ani.totalProgress >= ((Ctx)c.arg).f1,
            nameof(AwaitTotalProgress), Ctx.Spawn(this).F1(progress));

        /// <summary>等待当前阶段进入未开始状态（<c>isStageUnstarted</c>）。</summary>
        public CustomYieldInstruction AwaitStageUnstarted()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageUnstarted, nameof(AwaitStageUnstarted));

        /// <summary>等待当前阶段正在运行（<c>isStageRunning</c>）。</summary>
        public CustomYieldInstruction AwaitStageRunning()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageRunning, nameof(AwaitStageRunning));

        /// <summary>等待当前阶段进入 Ready 状态（<c>isStageReady</c>）。</summary>
        public CustomYieldInstruction AwaitStageReady()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageReady, nameof(AwaitStageReady));

        /// <summary>等待当前阶段进入 Delaying 状态（<c>isStageDelaying</c>）。</summary>
        public CustomYieldInstruction AwaitStageDelaying()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageDelaying, nameof(AwaitStageDelaying));

        /// <summary>等待当前阶段进入 Playing 状态（<c>isStagePlaying</c>）。</summary>
        public CustomYieldInstruction AwaitStagePlaying()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStagePlaying, nameof(AwaitStagePlaying));

        /// <summary>等待当前阶段暂停（<c>isStagePaused</c>）。</summary>
        public CustomYieldInstruction AwaitStagePaused()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStagePaused, nameof(AwaitStagePaused));

        /// <summary>等待当前阶段停止（<c>isStageStopped</c>）。</summary>
        public CustomYieldInstruction AwaitStageStopped()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageStopped, nameof(AwaitStageStopped));

        /// <summary>等待当前阶段完成（<c>isStageComplete</c>）。</summary>
        public CustomYieldInstruction AwaitStageComplete()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageComplete, nameof(AwaitStageComplete));

        /// <summary>等待当前阶段结束（<c>isStageEnded</c>）。</summary>
        public CustomYieldInstruction AwaitStageEnded()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isStageEnded, nameof(AwaitStageEnded));

        /// <summary>
        /// 等待当前阶段进度达到 <paramref name="progress"/>（0~1）。
        /// <para/>
        /// 条件：<c>ani.stageProgress &gt;= progress</c>。
        /// </summary>
        /// <param name="progress">目标阶段进度（0~1）。</param>
        public CustomYieldInstruction AwaitStageProgress(float progress) => CtrlYield.Spawn(this, static c => c.ctrl.ani.progress >= ((Ctx)c.arg).f1,
            nameof(AwaitStageProgress), Ctx.Spawn(this).F1(progress));

        /// <summary>
        /// 等待当前 Loop 轮数达到 <paramref name="round"/>（从 1 开始）。
        /// <para/>
        /// 注意：一个 Ani 可能不止一个 Loop / ChainLoop，<c>curRound</c> 会随 Loop 切换而重置。
        /// 例如上一个 Loop 总轮数为 3，到达 3 轮后切换到新的 Loop，<c>curRound</c> 从 1 重新开始。
        /// ChainLoop 同理。
        /// </summary>
        /// <param name="round">目标轮数（从 1 开始）。</param>
        public CustomYieldInstruction AwaitCurRound(int round) => CtrlYield.Spawn(this, static c => c.ctrl.ani.curRound >= ((Ctx)c.arg).i1,
            nameof(AwaitCurRound), Ctx.Spawn(this).I1(round));

        /// <summary>
        /// 等待当前正在运行的阶段下标达到 <paramref name="stageIdx"/>。
        /// <para/>
        /// 条件：<c>ani.curStageIdx &gt;= stageIdx</c>。
        /// </summary>
        /// <param name="stageIdx">目标阶段下标。</param>
        public CustomYieldInstruction AwaitCurStage(int stageIdx)
            => CtrlYield.Spawn(this,
                static c => c.ctrl.ani.curStageIdx >= ((Ctx)c.arg).i1,
                nameof(AwaitCurStage), Ctx.Spawn(this).I1(stageIdx));

        /// <summary>
        /// 等待 Chain 回到未启动状态（<c>isChainUnstarted</c>）。
        /// <para/>
        /// 注意：Chain 没有“完成”或“结束”状态，只有“未启动”。
        /// 从启动到终止（playing → unstarted）。如需精确区分 complete / end，请用
        /// <c>OnChainComplete</c> / <c>OnChainEnd</c> 事件。
        /// </summary>
        public CustomYieldInstruction AwaitChainUnstarted()
            => CtrlYield.Spawn(this, static c => c.ctrl.ani.isChainUnstarted, nameof(AwaitChainUnstarted));

        /// <summary>
        /// 等待 Chain 开始播放（<c>isChainPlaying</c>）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// </summary>
        public CustomYieldInstruction AwaitChainPlaying() => CtrlYield.Spawn(this, ChainPlayingDone, nameof(AwaitChainPlaying));

        /// <summary>
        /// 等待 Chain 暂停（<c>isChainPaused</c>）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// </summary>
        public CustomYieldInstruction AwaitChainPaused() => CtrlYield.Spawn(this, ChainPausedDone, nameof(AwaitChainPaused));

        /// <summary>
        /// 等待当前元素在 Chain 中运行（<c>runningInChain</c>）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// </summary>
        public CustomYieldInstruction AwaitRunningInChain() => CtrlYield.Spawn(this, RunningInChainDone, nameof(AwaitRunningInChain));

        /// <summary>
        /// 等待当前 ChainLoop 轮数达到 <paramref name="round"/>（从 1 开始）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// <para/>
        /// 注意：与 <see cref="AwaitCurRound"/> 类似，<c>curChainLoopRound</c> 会随 ChainLoop 切换而重置。
        /// </summary>
        /// <param name="round">目标 ChainLoop 轮数（从 1 开始）。</param>
        public CustomYieldInstruction AwaitCurChainRound(int round) => CtrlYield.Spawn(this, CurChainRoundDone, nameof(AwaitCurChainRound), Ctx.Spawn(this).I1(round));
        
        /// <summary>
        /// 返回一个供 <c>yield return</c> 使用的等待指令：等待当前 Chain 的
        /// <see cref="overallProgress"/> 达到 <paramref name="progress"/>。
        /// <para/>
        /// 内部用 <see cref="CtrlYield"/> 每帧检查 <c>chainProgress &gt;= progress</c>，
        /// 条件满足时结束等待。仅在当前 Ani 是 Chain 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>yield return ani.AwaitChainProgress(0.9f);</c>
        /// </summary>
        /// <param name="progress">目标链进度（0~1）。</param>
        /// <returns>供 <c>yield return</c> 使用的 <see cref="CustomYieldInstruction"/>。</returns>
        public CustomYieldInstruction AwaitChainProgress(float progress) =>
            CtrlYield.Spawn(this, static c => c.ctrl.ani.chainProgress >= ((Ctx)c.arg).f1,
                nameof(AwaitChainProgress), Ctx.Spawn(this).F1(progress));

        /// <summary>
        /// 返回一个供 <c>yield return</c> 使用的等待指令：等待当前 Chain 的
        /// <see cref="chainCompleteRatio"/> 达到 <paramref name="ratio"/>。
        /// <para/>
        /// 与 <see cref="AwaitChainProgress"/> 的区别：本方法等待“静态完成计数比例”，
        /// 不是含动态计算的整体进度。仅在当前 Ani 是 Chain 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>yield return ani.AwaitChainRatio(0.9f);</c>
        /// </summary>
        /// <param name="ratio">目标完成计数比例（0~1）。</param>
        /// <returns>供 <c>yield return</c> 使用的 <see cref="CustomYieldInstruction"/>。</returns>
        public CustomYieldInstruction AwaitChainRatio(float ratio) =>
            CtrlYield.Spawn(this, static c => c.ctrl.ani.chainCompleteRatio >= ((Ctx)c.arg).f1,
                nameof(AwaitChainRatio), Ctx.Spawn(this).F1(ratio));
#endregion

#region Async

        /// <summary>
        /// 异步等待：每帧检查 <paramref name="isDone"/>，条件满足或 Ani 过期时返回。
        /// <para/>
        /// 用法：<c>await ani.AniTask(a => c.ani.isComplete);</c>
        /// </summary>
        /// <param name="isDone">完成条件。返回 true 时结束等待。</param>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        /// <param name="instruction">指令名（用于 warning 信息）。</param>
        public Task AniTask(Func<CtrlCtx<Unit>, bool> isDone, CancellationToken? ct = null, string instruction = null) => Ctrl.CtrlTask(this, isDone, default, ct, instruction, nameof(AniTask));

        /// <summary>
        /// 异步等待（带参数版）：每帧调用 <paramref name="isDone"/> 检查条件，
        /// 条件满足或 Ani 过期时返回。
        /// <para/>
        /// 参数 <paramref name="arg"/> 通过字段传递，避免闭包分配。
        /// </summary>
        public Task AniTask<T>(Func<CtrlCtx<T>, bool> isDone, T arg, CancellationToken? ct = null, string instruction = null) => Ctrl.CtrlTask(this, isDone, arg, ct, instruction, nameof(AniTask));

        /// <summary>
        /// 自动选择动画完成的 async 版：
        /// </summary>
        public Task AwaitAsync(CancellationToken? ct = null) => isOneShot ? AwaitExpiredAsync(ct) : AwaitCompleteAsync(ct);

        /// <summary>等待 Ani 启动（<c>isStarted</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStartedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStarted, ct, nameof(AwaitStartedAsync));

        /// <summary>等待 Ani 正在运行（<c>isRunning</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitRunningAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isRunning, ct, nameof(AwaitRunningAsync));

        /// <summary>等待进入 Ready 状态（<c>isReady</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitReadyAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isFirst, ct, nameof(AwaitReadyAsync));

        /// <summary>等待进入 Delaying 状态（<c>isDelaying</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitDelayingAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isDelaying, ct, nameof(AwaitDelayingAsync));

        /// <summary>等待进入 Playing 状态（<c>isPlaying</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitPlayingAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isPlaying, ct, nameof(AwaitPlayingAsync));

        /// <summary>等待 Ani 暂停（<c>isPaused</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitPausedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isPaused, ct, nameof(AwaitPausedAsync));

        /// <summary>等待 Ani 停止（<c>isStopped</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStopAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStopped, ct, nameof(AwaitStopAsync));

        /// <summary>等待 Ani 完成（<c>isComplete</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitCompleteAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isComplete, ct, nameof(AwaitCompleteAsync));

        /// <summary>等待 Ani 结束（<c>isEnd</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitEndedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isEnded, ct, nameof(AwaitEndedAsync));

        /// <summary>
        /// 等待 Ani 过期（<c>isExpired</c>）。
        /// <para/>
        /// 单独实现：<see cref="AniTask"/> 的 <c>CheckExpired</c> 会在过期时直接返回，
        /// 无法等到 <c>isExpired</c>。因此这里绕过 <see cref="AniTask"/> 直接轮询。
        /// <para/>
        /// 注意：<c>ct</c> 每帧检查，取消时抛 <see cref="OperationCanceledException"/>。
        /// 过期优先于取消（<c>isExpired</c> 先检查）。
        /// </summary>
        public Task AwaitExpiredAsync(CancellationToken? ct = null) => Ctrl.AwaitExpiredAsync(this, ct);

        /// <summary>
        /// 等待 Ani 整体进度达到 <paramref name="progress"/>（0~1，含循环）。
        /// <para/>
        /// 条件：<c>ani.progress &gt;= progress</c>。
        /// </summary>
        /// <param name="progress">目标进度（0~1）。</param>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitTotalProgressAsync(float progress, CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.totalProgress >= c.arg, progress, ct, nameof(AwaitTotalProgressAsync));

        /// <summary>等待当前阶段进入未开始状态（<c>isStageUnstarted</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageUnstartedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageUnstarted, ct, nameof(AwaitStageUnstartedAsync));

        /// <summary>等待当前阶段正在运行（<c>isStageRunning</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageRunningAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageRunning, ct, nameof(AwaitStageRunningAsync));

        /// <summary>等待当前阶段进入 Ready 状态（<c>isStageReady</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageReadyAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageReady, ct, nameof(AwaitStageReadyAsync));

        /// <summary>等待当前阶段进入 Delaying 状态（<c>isStageDelaying</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageDelayingAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageDelaying, ct, nameof(AwaitStageDelayingAsync));

        /// <summary>等待当前阶段进入 Playing 状态（<c>isStagePlaying</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStagePlayingAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStagePlaying, ct, nameof(AwaitStagePlayingAsync));

        /// <summary>等待当前阶段暂停（<c>isStagePaused</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStagePausedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStagePaused, ct, nameof(AwaitStagePausedAsync));

        /// <summary>等待当前阶段停止（<c>isStageStopped</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageStoppedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageStopped, ct, nameof(AwaitStageStoppedAsync));

        /// <summary>等待当前阶段完成（<c>isStageComplete</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageCompleteAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageComplete, ct, nameof(AwaitStageCompleteAsync));

        /// <summary>等待当前阶段结束（<c>isStageEnded</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageEndedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isStageEnded, ct, nameof(AwaitStageEndedAsync));

        /// <summary>
        /// 等待当前阶段进度达到 <paramref name="progress"/>（0~1）。
        /// <para/>
        /// 条件：<c>ani.stageProgress &gt;= progress</c>。
        /// </summary>
        /// <param name="progress">目标阶段进度（0~1）。</param>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitStageProgressAsync(float progress, CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.progress >= c.arg, progress, ct, nameof(AwaitStageProgressAsync));

        /// <summary>
        /// 等待当前 Loop 轮数达到 <paramref name="round"/>（从 1 开始）。
        /// <para/>
        /// 注意：<c>curRound</c> 会随 Loop 切换而重置（详见 <see cref="AwaitCurRound"/>）。
        /// </summary>
        /// <param name="round">目标轮数（从 1 开始）。</param>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitCurRoundAsync(int round, CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.curRound >= c.arg, round, ct, nameof(AwaitCurRoundAsync));

        /// <summary>
        /// 等待当前正在运行的阶段下标达到 <paramref name="stageIdx"/>。
        /// <para/>
        /// 条件：<c>ani.curStageIdx &gt;= stageIdx</c>。
        /// </summary>
        /// <param name="stageIdx">目标阶段下标。</param>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitCurStageAsync(int stageIdx, CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.curStageIdx >= c.arg, stageIdx, ct, nameof(AwaitCurStageAsync));

        /// <summary>
        /// 等待 Chain 回到未启动状态（<c>isChainUnstarted</c>）。
        /// <para/>
        /// 注意：Chain 没有“完成”或“结束”状态，只有“未启动”。
        /// 从启动到终止（playing → unstarted）。如需精确区分 complete / end，请用
        /// <c>OnChainComplete</c> / <c>OnChainEnd</c> 事件。
        /// </summary>
        public Task AwaitChainUnstartedAsync(CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.isChainUnstarted, ct, nameof(AwaitChainUnstartedAsync));

        /// <summary>
        /// 等待 Chain 开始播放（<c>isChainPlaying</c>）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// </summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitChainPlayingAsync(CancellationToken? ct = null)
            => AniTask(ChainPlayingDone, ct, nameof(AwaitChainPlayingAsync));

        /// <summary>
        /// 等待 Chain 暂停（<c>isChainPaused</c>）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// </summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitChainPausedAsync(CancellationToken? ct = null)
            => AniTask(ChainPausedDone, ct, nameof(AwaitChainPausedAsync));

        /// <summary>
        /// 等待当前元素在 Chain 中运行（<c>runningInChain</c>）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// </summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitRunningInChainAsync(CancellationToken? ct = null) => AniTask(RunningInChainDone, ct, nameof(AwaitRunningInChainAsync));

        /// <summary>
        /// 等待当前 ChainLoop 轮数达到 <paramref name="round"/>（从 1 开始）。
        /// <para/>
        /// 当不是 Chain 生命周期时，视为已完成（立即返回）。
        /// <para/>
        /// 注意：<c>curChainLoopRound</c> 会随 ChainLoop 切换而重置（详见 <see cref="AwaitCurChainRound"/>）。
        /// </summary>
        /// <param name="round">目标 ChainLoop 轮数（从 1 开始）。</param>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitCurChainRoundAsync(int round, CancellationToken? ct = null) => AniTask(CurChainRoundDone, round, ct, nameof(AwaitCurChainRoundAsync));
        
        /// <summary>
        /// 返回一个供 <c>await</c> 使用的异步任务：等待当前 Chain 的
        /// <see cref="overallProgress"/>（<c>chainProgress</c>）达到 <paramref name="progress"/>。
        /// <para/>
        /// 内部用 <see cref="AniTask"/> 每帧检查 <c>chainProgress &gt;= progress</c>，
        /// 条件满足或取消时完成任务。仅在当前 Ani 是 Chain 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>await ani.AwaitChainProgressAsync(0.9f, ct);</c>
        /// </summary>
        /// <param name="progress">目标链进度（0~1）。</param>
        /// <param name="ct">可选取消令牌。取消时任务以取消状态结束。</param>
        /// <returns>等待链进度的 <see cref="Task"/>。</returns>
        public Task AwaitChainProgressAsync(float progress, CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.chainProgress >= c.arg, progress, ct, nameof(AwaitChainProgressAsync));

        /// <summary>
        /// 返回一个供 <c>await</c> 使用的异步任务：等待当前 Chain 的
        /// <see cref="chainCompleteRatio"/>（静态完成计数比例）达到 <paramref name="ratio"/>。
        /// <para/>
        /// 与 <see cref="AwaitChainProgressAsync"/> 的区别：本方法等待“静态完成计数比例”，
        /// 不是含动态计算的整体进度。仅在当前 Ani 是 Chain 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>await ani.AwaitChainRatioAsync(0.9f, ct);</c>
        /// </summary>
        /// <param name="ratio">目标完成计数比例（0~1）。</param>
        /// <param name="ct">可选取消令牌。取消时任务以取消状态结束。</param>
        /// <returns>等待完成计数比例的 <see cref="Task"/>。</returns>
        public Task AwaitChainRatioAsync(float ratio, CancellationToken? ct = null)
            => AniTask(static c => c.ctrl.ani.chainCompleteRatio >= c.arg, ratio, ct, nameof(AwaitChainRatioAsync));

#endregion
    }
#region AniYield

    /// <summary>
    /// 协程等待指令（带参数版）：每帧调用检查完成条件，
    /// 条件满足或 Group 过期时结束等待。
    /// 用于 <c>yield return group.AwaitComplete();</c> 等场景。
    /// <para/>
    /// 参数通过字段传递，避免闭包分配。
    /// </summary>
    public sealed class GroupYield<T> : CustomYieldInstruction
    {
        readonly Group group;
        readonly Func<GroupCtx<T>, bool> isDone;
        readonly T arg;
        readonly string instruction;

        public GroupYield(Group group, Func<GroupCtx<T>, bool> isDone, T arg, string instruction = null)
        {
            Ctrl.CheckIsDone(group, isDone, nameof(GroupYield<T>));

            this.group = group;
            this.isDone = isDone;
            this.arg = arg;
            this.instruction = instruction;
        }

        public override bool keepWaiting
        {
            get
            {
                if (Ctrl.CheckExpired(group, instruction, nameof(GroupYield<T>))) return false;

                return !isDone(new(group, arg));
            }
        }
    }

#endregion

    partial struct Group
    {
#region Corotinue
        /// <summary>
        /// 创建等待指令。等价于 <c>new GroupYield(this, isDone, default, instruction)</c>。
        /// </summary>
        /// <param name="isDone">完成条件。返回 true 时结束等待。</param>
        /// <param name="instruction">指令名（用于 warning 信息）。</param>
        public GroupYield<Unit> NewYield(Func<GroupCtx<Unit>, bool> isDone, string instruction = null) => new(this, isDone, default, instruction);

        /// <summary>
        /// 创建等待指令泛型参数版。等价于 <c>new GroupYield(this, isDone, arg, instruction)</c>。
        /// </summary>
        /// <param name="isDone">完成条件。返回 true 时结束等待。</param>
        /// <param name="arg">需要传递的参数是？</param>
        /// <param name="instruction">指令名（用于 warning 信息）。</param> 
        public GroupYield<T> NewYield<T>(Func<GroupCtx<T>, bool> isDone, T arg = default, string instruction = null) => new(this, isDone, arg, instruction);


        /// <summary>
        /// AwaitComplete 的别名：
        /// </summary>
        public CustomYieldInstruction Await() => AwaitComplete();

        /// <summary>
        /// 异步等待 Group 运行完成： 
        /// </summary>
        CustomYieldInstruction AwaitComplete()
            => CtrlYield.Spawn(this, static c => c.ctrl.group.isComplete, nameof(AwaitComplete));

        /// <summary>
        /// 异步等待 Group 过期：
        /// </summary>
        public CustomYieldInstruction AwaitExpired()
            => CtrlYield.Spawn(this, static c => c.ctrl.group.isExpired, nameof(AwaitExpired), checkExpired: false);
        
        
        /// <summary>
        /// 返回一个供 <c>yield return</c> 使用的等待指令：等待当前 Group 的
        /// <see cref="overallProgress"/>（<c>progress</c>）达到 <paramref name="progress"/>。
        /// <para/>
        /// 内部用 <see cref="CtrlYield"/> 每帧检查 <c>group.progress &gt;= progress</c>，
        /// 条件满足时结束等待。仅在当前 Ani 是 Group 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>yield return group.AwaitProgress(0.9f);</c>
        /// </summary>
        /// <param name="progress">目标整体进度（0~1）。</param>
        /// <returns>供 <c>yield return</c> 使用的 <see cref="CustomYieldInstruction"/>。</returns>
        public CustomYieldInstruction AwaitProgress(float progress) =>
            CtrlYield.Spawn(this, static c => c.ctrl.group.progress >= ((Ctx)c.arg).f1,
                nameof(AwaitProgress), Ctx.Spawn(this).F1(progress));

        /// <summary>
        /// 返回一个供 <c>yield return</c> 使用的等待指令：等待当前 Group 的
        /// <see cref="Group.completeRatio"/>（静态完成计数比例）达到 <paramref name="ratio"/>。
        /// <para/>
        /// 与 <see cref="AwaitProgress"/> 的区别：本方法等待“静态完成计数比例”
        /// （已完成成员数 / 开始时成员数），不是含动态计算的整体进度。
        /// 仅在当前 Ani 是 Group 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>yield return group.AwaitRatio(0.9f);</c>
        /// </summary>
        /// <param name="ratio">目标完成计数比例（0~1）。</param>
        /// <returns>供 <c>yield return</c> 使用的 <see cref="CustomYieldInstruction"/>。</returns>
        public CustomYieldInstruction AwaitRatio(float ratio) =>
            CtrlYield.Spawn(this, static c => c.ctrl.group.completeRatio >= ((Ctx)c.arg).f1,
                nameof(AwaitRatio), Ctx.Spawn(this).F1(ratio));
#endregion

#region Async

        /// <summary>
        /// 手动创建一个 GroupTask：
        /// </summary>
        public Task GroupTask(Func<CtrlCtx<Unit>, bool> isDone, CancellationToken? ct = null, string instruction = null) => Ctrl.CtrlTask(this, isDone, default, ct, instruction, nameof(GroupTask));

        /// <summary>
        ///  GroupTask 泛型参数版：
        /// </summary>
        public Task GroupTask<T>(Func<CtrlCtx<T>, bool> isDone, T arg, CancellationToken? ct = null, string instruction = null) => Ctrl.CtrlTask(this, isDone, arg, ct, instruction, nameof(GroupTask));

        /// <summary>
        /// AwaitCompleteAsync 的别名： 
        /// </summary>
        public Task AwaitAsync(CancellationToken? ct = null) => AwaitCompleteAsync(ct);

        /// <summary>等待 Group 完成（<c>isComplete</c>）。</summary>
        /// <param name="ct">取消 token。取消时抛 <see cref="OperationCanceledException"/>。</param>
        public Task AwaitCompleteAsync(CancellationToken? ct = null)
            => GroupTask(static c => c.ctrl.group.isComplete, ct, nameof(AwaitCompleteAsync));

        /// <summary>
        /// 等待 Group 过期：
        /// </summary>
        public Task AwaitExpiredAsync(CancellationToken? ct = null) => Ctrl.AwaitExpiredAsync(this, ct);
      
        /// <summary>
        /// 返回一个供 <c>await</c> 使用的异步任务：等待当前 Group 的
        /// <see cref="overallProgress"/>（<c>group.progress</c>）达到 <paramref name="progress"/>。
        /// <para/>
        /// 内部用 <see cref="GroupTask"/> 每帧检查 <c>group.progress &gt;= progress</c>，
        /// 条件满足或取消时完成任务。仅在当前 Ani 是 Group 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>await group.AwaitProgressAsync(0.9f, ct);</c>
        /// </summary>
        /// <param name="progress">目标整体进度（0~1）。</param>
        /// <param name="ct">可选取消令牌。取消时任务以取消状态结束。</param>
        /// <returns>等待整体进度的 <see cref="Task"/>。</returns>
        public Task AwaitProgressAsync(float progress, CancellationToken? ct = null)
            => GroupTask(static c => c.ctrl.group.progress >= c.arg, progress, ct, nameof(AwaitProgressAsync));

        /// <summary>
        /// 返回一个供 <c>await</c> 使用的异步任务：等待当前 Group 的
        /// <see cref="Group.completeRatio"/>（静态完成计数比例）达到 <paramref name="ratio"/>。
        /// <para/>
        /// 与 <see cref="AwaitProgressAsync"/> 的区别：本方法等待“静态完成计数比例”
        /// （已完成成员数 / 开始时成员数），不是含动态计算的整体进度。
        /// 仅在当前 Ani 是 Group 且正在运行时有效。
        /// <para/>
        /// 使用示例：<c>await group.AwaitRatioAsync(0.9f, ct);</c>
        /// </summary>
        /// <param name="ratio">目标完成计数比例（0~1）。</param>
        /// <param name="ct">可选取消令牌。取消时任务以取消状态结束。</param>
        /// <returns>等待完成计数比例的 <see cref="Task"/>。</returns>
        public Task AwaitRatioAsync(float ratio, CancellationToken? ct = null)
            => GroupTask(static c => c.ctrl.group.completeRatio >= c.arg, ratio, ct, nameof(AwaitRatioAsync));
#endregion
    }
}