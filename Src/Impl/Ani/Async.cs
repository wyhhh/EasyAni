using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
#endif

namespace EasyAniLib
{
    partial struct Ani
    {
        /// <summary>
        /// Chain 播放完成条件：非 Chain 或 Chain 正在播放。
        /// <para/>
        /// 非 Chain 生命周期时视为已完成（立即返回）。
        /// </summary>
        static bool ChainPlayingDone(CtrlCtx<Unit> c) => !c.ctrl.ani.isChain || c.ctrl.ani.isChainPlaying;

        // 再补上非参数版的：
        static bool ChainPlayingDone(CtrlCtx c) => !c.ctrl.ani.isChain || c.ctrl.ani.isChainPlaying;

        /// <summary>
        /// Chain 暂停完成条件：非 Chain 或 Chain 已暂停。
        /// <para/>
        /// 非 Chain 生命周期时视为已完成（立即返回）。
        /// </summary>
        static bool ChainPausedDone(CtrlCtx<Unit> c) => !c.ctrl.ani.isChain || c.ctrl.ani.isChainPaused;

        static bool ChainPausedDone(CtrlCtx c) => !c.ctrl.ani.isChain || c.ctrl.ani.isChainPaused;

        /// <summary>
        /// ChainLoop 轮数完成条件：非 Chain、正在 Chain 中运行、或当前 ChainLoop 轮数达到目标。
        /// <para/>
        /// 非 Chain 生命周期时视为已完成（立即返回）。
        /// <para/>
        /// 注意：<c>runningInChain</c> 为 true 时也视为完成——因为此时需要访问 session header，
        /// 而当前元素可能还没进入 ChainLoop 的运行状态。
        /// </summary>
        static bool CurChainRoundDone(CtrlCtx<int> c)
            => !c.ctrl.ani.isChain || c.ctrl.ani.runningInChain || c.ctrl.ani.curChainLoopRound >= c.arg;

        static bool CurChainRoundDone(CtrlCtx c)
            => !c.ctrl.ani.isChain || c.ctrl.ani.runningInChain || c.ctrl.ani.curChainLoopRound >= ((Ctx)c.arg).i1;

        /// <summary>
        /// 在 Chain 中运行条件：非 Chain 或正在 Chain 中运行。
        /// <para/>
        /// 非 Chain 生命周期时视为已完成（立即返回）。
        /// </summary>
        static bool RunningInChainDone(CtrlCtx<Unit> c) => !c.ctrl.ani.isChain || c.ctrl.ani.runningInChain;

        static bool RunningInChainDone(CtrlCtx c) => !c.ctrl.ani.isChain || c.ctrl.ani.runningInChain;



      
    }

    // 内部使用的对象池yield：
    internal sealed class CtrlYield : CustomYieldInstruction
    {
        // 现在改成ctrl了：
        Ctrl ctrl;
        Func<CtrlCtx, bool> isDone;
        object arg;
        internal string instruction;
        bool checkExpired; // 是否检查过期？对于本身就要是检查过期Yield的不检查

        // Spawn：
        internal static CtrlYield Spawn(Ctrl ctrl, Func<CtrlCtx, bool> isDone, string instruction, object arg = null, bool checkExpired = true) =>
            Pools.yieldPool.Rent().Reset(ctrl, isDone, arg, instruction, checkExpired);

        // 在reset时：
        CtrlYield Reset(Ctrl ctrl, Func<CtrlCtx, bool> isDone, object arg, string instruction, bool checkExpired)
        {
            Ctrl.CheckIsDone(ctrl, isDone, nameof(CtrlYield));

            this.ctrl = ctrl;
            this.isDone = isDone;
            this.arg = arg;
            this.instruction = instruction;
            this.checkExpired = checkExpired;

            return this;
        }

        void ClearAndReturn()
        {
            ctrl = default;
            isDone = null;
            arg = null;
            instruction = null;

            Pools.yieldPool.Return(this);
        }

        public override bool keepWaiting
        {
            get
            {
                // 当结束时我们需要返回给对象池：
                if (checkExpired && Ctrl.CheckExpired(ctrl, instruction, nameof(CtrlYield))
                    || isDone(new(ctrl, arg)))
                {
                    // 同时如果参数是Ctx，也需要返还：
                    // 这里保证这个class只做内部使用，同时传Ctx必定是Spawn来的：
                    if (arg is Ctx c) c.Return();

                    // 这个必须在后面，因为会清理数据：
                    ClearAndReturn();
                    return false;
                }

                return true;
            }
        }

        public CtrlYield()
        {
        }
    }
}