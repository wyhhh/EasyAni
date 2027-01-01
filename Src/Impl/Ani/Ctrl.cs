using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace EasyAniLib
{
    partial struct Ctrl
    {
        /// <summary>
        /// <see cref="AniTask"/> 的实现：每帧检查条件 + 过期 + 取消，未完成时让出一帧。
        /// <para/>
        /// 拆出 <c>Impl</c> 是为了让 <see cref="AniTask"/> 保持“非 async 转发”（1 个状态机），
        /// 同时把 <c>async</c> 逻辑集中在一处。
        /// </summary>
        internal static async Task CtrlTask<T>(Ctrl ctrl, Func<CtrlCtx<T>, bool> isDone, T arg,
            CancellationToken? ct, string instruction, string defInstruction)
        {
            CheckIsDone(ctrl, isDone, instruction);

            for (;;)
            {
                // 先检查过期，如果过期直接返回
                if (CheckExpired(ctrl, instruction, defInstruction)) return;

                // 再检查ct：
                ct?.ThrowIfCancellationRequested();

                // 最后再调用回调判断是否已经完成
                if (isDone(new(ctrl, arg))) return;

                // 没有完成则等待一次：
#if UNITY_2023_3_OR_NEWER
                await Awaitable.NextFrameAsync(ct ?? CancellationToken.None);
#else
                await Task.Yield();
#endif
            }
        }

        internal static async Task AwaitExpiredAsync(Ctrl ctrl, CancellationToken? ct)
        {
            for (;;)
            {
                if (ctrl.isExpired) return;

                ct?.ThrowIfCancellationRequested();

#if UNITY_2023_3_OR_NEWER
                await Awaitable.NextFrameAsync(ct ?? CancellationToken.None);
#else
                await Task.Yield();
#endif
            }
        }

        internal static bool CheckExpired(Ctrl ctrl, string instruction, string defaultIns)
        {
            if (ctrl.isExpired)
            {
                Log.Warning($"Ctrl 在等待 {instruction ?? defaultIns} 指令时已过期，将跳过执行");
                return true;
            }

            return false;
        }

        internal static void CheckIsDone(Ctrl ctrl, object isDone, string name)
        {
            if (isDone == null)
                throw Log.NewArgumentNullException(nameof(isDone), $"Ctrl \"{ctrl.name}\" 在创建 {name} 条件 {nameof(isDone)} 不能为 null");
        }

        internal Ctrl PauseCtrlImpl(float duration, CondCb until, bool repause, bool includeWiths)
        {
            switch (type)
            {
                case CtrlType.Ani:
                    // 这里需要先检查，因为impl没有过期检查：
                    if (ani.isExpired)
                    {
                        ani.LogExpired(nameof(PauseCtrl));
                        break;
                    }

                    ani.PauseCtrlImpl(duration, until, repause, includeWiths);
                    break;
                case CtrlType.Group:
                    if (group.isExpired)
                    {
                        group.LogExpired(nameof(PauseCtrl));
                        break;
                    }

                    group.PauseCtrlImpl(duration, until, repause, includeWiths);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        // 专属于Ctrl的LogExpired：
        Ctrl LogExpired(string method)
        {
            if (!EasyAni.hideExpired) Log.Warning($"当前 Ctrl 已经过期，调用方法 {method} 无效，请检查。如果想关闭此提示请在游戏初始化时设置 {nameof(EasyAni)}.{nameof(EasyAni.hideExpired)}");
            return this;
        }

        Ctrl ForEachImpl(Action<Ani> cb, bool @internal = true)
        {
            if (cb == null) return this;

            switch (type)
            {
                // 如果是 Ani，直接调用即可：
                case CtrlType.Ani: cb(ani); break;
                case CtrlType.Group:
                    // 如果是内部使用那么使用无检查的版本：
                    if (@internal)
                        foreach (var core in group.groupCore.members)
                            cb(core);
                    else
                        foreach (var ani in group)
                            cb(ani);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        // 内部使用事件类型，用于把ctrl的事件传递到具体类型的实现时
        // 区分：
        enum EventType
        {
            OnComplete,
            OnEnd,
            OnReturn
        }

      

        // 我们让渡到对应类型实现，再包装下即可：
        Ctrl OnEventsImpl<T>(CtrlAction<T> cb, T arg, EventType type)
        {
            if (cb == null) return this;

            // 这里的spawn ani参数可以不传：
            var ctx = Ctx.Spawn(this).O1(cb).O2(arg);

            DispatchEvents(type, ctx, AniCb, GroupCb);
            return this;

            static void AniCb(AniCtx c)
            {
                var ctx = (Ctx)c.arg;
                // 再强转出来：
                var (cb, arg) = ((CtrlAction<T>)ctx.o1, (T)ctx.o2);

                // 最后调用：
                cb(new(c.ani, arg));
            }

            static void GroupCb(GroupCtx c)
            {
                var ctx = (Ctx)c.arg;
                // 再强转出来：
                var (cb, arg) = ((CtrlAction<T>)ctx.o1, (T)ctx.o2);

                // 最后调用：
                cb(new(c.group, arg));
            }
        }

        Ctrl OnEventsImpl(CtrlAction cb, object arg, EventType type)
        {
            if (cb == null) return this;

            // 这里的spawn ani参数可以不传：
            var ctx = Ctx.Spawn(this).O1(cb).O2(arg);

            DispatchEvents(type, ctx, AniCb, GroupCb);
            return this;

            static void AniCb(AniCtx c)
            {
                var ctx = (Ctx)c.arg;
                var (cb, arg) = ((CtrlAction)ctx.o1, ctx.o2);
                cb(new(c.ani, arg));
            }

            static void GroupCb(GroupCtx c)
            {
                var ctx = (Ctx)c.arg;
                var (cb, arg) = ((CtrlAction)ctx.o1, ctx.o2);
                cb(new(c.group, arg));
            }
        }

        void DispatchEvents(EventType type, Ctx ctx, AniAction aniCb, GroupAction groupCb)
        {
            switch (this.type)
            {
                // 然后把ctx归还掉：
                case CtrlType.Ani:
                    (type switch
                    {
                        // 这里关于ani都是Ctrl版本的事件：
                        EventType.OnComplete => ani.OnCompleteCtrl(aniCb, ctx),
                        EventType.OnEnd => ani.OnEndCtrl(aniCb, ctx),
                        _ => ani.OnReturn(aniCb, ctx),
                    }).SetReturnCtx(ctx);
                    break;
                case CtrlType.Group:
                    (type switch
                    {
                        EventType.OnReturn => group.OnReturn(groupCb, ctx),
                        _ => group.OnComplete(groupCb, ctx),
                    }).SetReturnCtx(ctx);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }

        Ctrl SetReturnCtx(Ctx ctx) => OnReturn(static c => c.arg.Return(), ctx);

        internal Ctrl ForEachImpl<T>(AniAction<T> cb, T arg, bool @internal = true)
        {
            if (cb == null) return this;

            switch (type)
            {
                // 如果是 Ani，直接调用即可：
                case CtrlType.Ani: cb(new(ani, arg)); break;
                case CtrlType.Group:
                    if (@internal)
                        foreach (var core in group.groupCore.members)
                            cb(new(core, arg));
                    else
                        foreach (var ani in group)
                            cb(new(ani, arg));
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }
    }
}