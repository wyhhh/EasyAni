using System;

namespace EasyAniLib
{
    /// <summary>
    /// 统一控制目标：单个 <see cref="Ani"/> 或 <see cref="Group"/>。
    /// <para/>
    /// 它是一个<b>通用的控制目标抽象</b>，不是某个 API 专用：
    /// 可用于批量控制（<c>PlayCtrl</c> / <c>PauseCtrl</c> 等）、遍历（<c>ForEach</c> / <c>ForEachWith</c>）、
    /// 选择/过滤、UI 批量操作等。将来可扩展 <see cref="CtrlType"/>（如 Chain / Timer / Pool），
    /// 承载更多"可控制对象"。
    /// <para/>
    /// 用 <c>enum + data</c> 代替接口引用，避免 <see cref="Ani"/>（struct）装箱。
    /// 支持 <see cref="ICtrl"/>（返回 void）和 <see cref="ICtrl{T}"/>（返回 <see cref="Ctrl"/>，链式）。
    /// </summary>
    public readonly partial struct Ctrl : ICtrl<Ctrl>, IEquatable<Ctrl>
    {
        /// <summary>目标类型。</summary>
        public readonly CtrlType type;

        /// <summary>
        /// 单个 Ani（<see cref="type"/> 为 <see cref="CtrlType.Ani"/> 时有效）。
        /// 可以直接访问，但需要用户保证存在，如果不存在则为 default：
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 分组（<see cref="type"/> 为 <see cref="CtrlType.Group"/> 时有效）。
        /// 可以直接访问，但需要用户保证存在，如果不存在则为 default：
        /// </summary>
        public readonly Group group;

        /// <summary>构造单个 Ani 的 Ctrl。</summary>
        public Ctrl(Ani ani)
        {
            type = CtrlType.Ani;
            this.ani = ani;
            group = default;
        }

        /// <summary>构造 Group 的 Ctrl。</summary>
        public Ctrl(Group group)
        {
            type = CtrlType.Group;
            this.group = group;
            ani = default;
        }

        /// <summary>Ani → Ctrl 隐式转换。</summary>
        public static implicit operator Ctrl(Ani ani) => new(ani);

        /// <summary>Group → Ctrl 隐式转换。</summary>
        public static implicit operator Ctrl(Group group) => new(group);

        /// <summary>Ctrl 的名字是？</summary>
        public string name => type switch
        {
            CtrlType.Ani => ani.name,
            CtrlType.Group => group.name,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        /// <summary>是否过期。</summary>
        public bool isExpired => type switch
        {
            CtrlType.Ani => ani.isExpired,
            CtrlType.Group => group.isExpired,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        /// <summary>是否合法（Ani 合法 / Group 不为 null）。</summary>
        public bool isValid => type switch
        {
            CtrlType.Ani => ani.isValid,
            CtrlType.Group => group.isValid,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        /// <summary>是否为 null（Ani 过期 / Group 为 null）。</summary>
        public bool isNull => type switch
        {
            CtrlType.Ani => ani.isNull,
            CtrlType.Group => group.isNull,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        /// <summary>
        /// 当前 Ctrl 是否是 Ani？
        /// </summary>
        public bool isAni => type == CtrlType.Ani;

        /// <summary>
        /// 当前 Ctrl 是否是 Group？
        /// </summary>
        public bool isGroup => type == CtrlType.Group;

        /// <summary>
        /// 当前 Ctrl 是否是 Container？Ani 看情况，Group 一定不是：
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public bool isContainer
        {
            get
            {
                return type switch
                {
                    CtrlType.Ani => ani.isContainer,
                    CtrlType.Group => false,
                    _ => throw new ArgumentOutOfRangeException()
                };
            }
        }

#region Methods

        /// <summary>取回 Ani。如果当前不是 Ani（是 Group），抛 <see cref="InvalidOperationException"/>。</summary>
        public Ani GetAni() => type switch
        {
            CtrlType.Ani => ani,
            CtrlType.Group => throw Log.NewInvalidOperationException($"{nameof(Ctrl)} 当前是 {nameof(CtrlType.Group)}，不能取 {nameof(Ani)}"),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        /// <summary>尝试取回 Ani。当前是 Ani 返回 true，否则 false。</summary>
        public bool TryGetAni(out Ani ani)
        {
            switch (type)
            {
                case CtrlType.Ani:
                    ani = this.ani;
                    return true;
                case CtrlType.Group:
                    ani = default;
                    return false;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        /// <summary>取回 Group。如果当前不是 Group（是 Ani），抛 <see cref="InvalidOperationException"/>。</summary>
        public Group GetGroup() => type switch
        {
            CtrlType.Ani => throw Log.NewInvalidOperationException($"{nameof(Ctrl)} 当前是 {nameof(CtrlType.Ani)}，不能取 {nameof(Group)}"),
            CtrlType.Group => group,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        /// <summary>尝试取回 Group。当前是 Group 返回 true，否则 false。</summary>
        public bool TryGetGroup(out Group group)
        {
            switch (type)
            {
                case CtrlType.Ani:
                    group = default;
                    return false;
                case CtrlType.Group:
                    group = this.group;
                    return true;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        /// <summary>
        /// 对当前 <see cref="Ctrl"/> 进行遍历，对每个 <see cref="Ani"/> 执行回调。
        /// <para/>
        /// <see cref="CtrlType.Ani"/>：只对单个 <see cref="Ani"/> 执行一次回调。
        /// <see cref="CtrlType.Group"/>：对 <see cref="Group"/> 内所有 <see cref="Ani"/> 逐个执行回调。
        /// <para/>
        /// 返回当前 <see cref="Ctrl"/>，支持链式调用。若 <paramref name="cb"/> 为 null，直接返回自身，不遍历。
        /// </summary>
        /// <param name="cb">对每个 <see cref="Ani"/> 执行的回调。为 null 时跳过遍历。</param>
        /// <returns>当前 <see cref="Ctrl"/>，支持链式调用。</returns>
        public Ctrl ForEach(Action<Ani> cb) => isExpired ? LogExpired(nameof(ForEach)) : ForEachImpl(cb, false);

        /// <summary>
        /// 对当前 <see cref="Ctrl"/> 进行遍历，对每个 <see cref="Ani"/> 执行带参数的回调（泛型参数版）。
        /// <para/>
        /// <see cref="CtrlType.Ani"/>：只对单个 <see cref="Ani"/> 执行一次回调。
        /// <see cref="CtrlType.Group"/>：对 <see cref="Group"/> 内所有 <see cref="Ani"/> 逐个执行回调。
        /// <para/>
        /// 相比无参版，<paramref name="arg"/> 会原样传给每个回调，避免用闭包捕获外部变量。
        /// 返回当前 <see cref="Ctrl"/>，支持链式调用。若 <paramref name="cb"/> 为 null，直接返回自身，不遍历。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个 <see cref="Ani"/> 执行的回调，参数为 <paramref name="arg"/>。为 null 时跳过遍历。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>当前 <see cref="Ctrl"/>，支持链式调用。</returns>
        public Ctrl ForEach<T>(AniAction<T> cb, T arg) => isExpired ? LogExpired(nameof(ForEach)) : ForEachImpl(cb, arg, false);

        /// <summary>
        /// 通用的 OnCompleteCtrl 定义，委托中具体是什么类型需要用户
        /// 自己判断，对于 Ani 是 Chain，将使用 OnChainComplete：
        /// </summary>
        public Ctrl OnCompleteCtrl<T>(CtrlAction<T> cb, T arg) => isExpired ? LogExpired(nameof(OnCompleteCtrl)) : OnEventsImpl(cb, arg, EventType.OnComplete);

        /// <summary>
        /// OnCompleteCtrl 的 object 参数版：
        /// </summary>
        public Ctrl OnCompleteCtrl(CtrlAction cb, object arg = null) => isExpired ? LogExpired(nameof(OnCompleteCtrl)) : OnEventsImpl(cb, arg, EventType.OnComplete);

        /// <summary>
        /// 通用的 OnEndCtrl 定义，委托中具体是什么类型需要用户自己判断，
        /// 即在停止或正常结束后调用的事件，对于 Ani 而言，调用的是
        /// 它的 OnEnd / OnChainEnd 事件，对于 Group，则是 OnComplete
        /// 事件，因为这本身也是 OnEnd 的功能：
        /// </summary>
        public Ctrl OnEndCtrl<T>(CtrlAction<T> cb, T arg) => isExpired ? LogExpired(nameof(OnEndCtrl)) : OnEventsImpl(cb, arg, EventType.OnEnd);

        /// <summary>
        /// OnEndCtrl 的 object 参数版：
        /// </summary>
        public Ctrl OnEndCtrl(CtrlAction cb, object arg = null) => isExpired ? LogExpired(nameof(OnEndCtrl)) : OnEventsImpl(cb, arg, EventType.OnEnd);

        /// <summary>
        /// 在 Ani 或 Group 归还到对象池时调用的方法：
        /// </summary>
        public Ctrl OnReturn<T>(CtrlAction<T> cb, T arg) => isExpired ? LogExpired(nameof(OnReturn)) : OnEventsImpl(cb, arg, EventType.OnReturn);

        /// <summary>
        /// OnReturn 的 object 参数版：
        /// </summary>
        public Ctrl OnReturn(CtrlAction cb, object arg = null) => isExpired ? LogExpired(nameof(OnReturn)) : OnEventsImpl(cb, arg, EventType.OnReturn);

#endregion

#region ICtrl

        /// <summary>
        /// overallProgress 的实现，让渡到对应类型：
        /// </summary>
        public float overallProgress => type switch
        {
            CtrlType.Ani => ani.overallProgress,
            CtrlType.Group => group.overallProgress,
            _ => 0
        };

        /// <summary>
        /// completion 的实现，让渡到对应类型：
        /// </summary>
        public float completion => type switch
        {
            CtrlType.Ani => ani.completion,
            CtrlType.Group => group.completion,
            _ => 0
        };

        /// <summary>当前对象名字。</summary>
        public string GetName() =>
            type switch
            {
                CtrlType.Ani => ani.GetName(),
                CtrlType.Group => group.GetName(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

        /// <summary>Delay 设置。</summary>
        public Ctrl DelayCtrl(float delay, bool scaleWithSpeed = true, bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.DelayCtrl(delay); break;
                case CtrlType.Group: group.DelayCtrl(delay); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary> delayCtrl 属性实现：</summary>
        public float delayCtrl
        {
            get => type switch
            {
                CtrlType.Ani => ani.delayCtrl,
                CtrlType.Group => group.delayCtrl,
                _ => throw new ArgumentOutOfRangeException()
            };
            set => DelayCtrl(value);
        }

        /// <summary>
        /// SpeedCtrl 的实现：
        /// </summary>
        public Ctrl SpeedCtrl(float speed, bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.SpeedCtrl(speed, includeWiths); break;
                case CtrlType.Group: group.SpeedCtrl(speed, includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary> 属性实现： </summary>
        public float speedCtrl { set => SpeedCtrl(value); }

        /// <summary> BackwardAllCtrl 的实现：</summary>
        public Ctrl BackwardAllCtrl(bool backward, bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.BackwardAllCtrl(backward, includeWiths); break;
                case CtrlType.Group: group.BackwardAllCtrl(backward, includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary> backwardAllCtrl 的属性实现： </summary>
        public bool backwardAllCtrl { set => BackwardAllCtrl(value); }

        /// <summary> ForEachCtrl 的实现：</summary>
        public Ctrl ForEachCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.ForEachCtrl(cb, arg, excludeContainer); break;
                case CtrlType.Group: group.ForEachCtrl(cb, arg, excludeContainer); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary> ForEachFlatCtrl 的实现：</summary>
        public Ctrl ForEachFlatCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.ForEachFlatCtrl(cb, arg, excludeContainer); break;
                case CtrlType.Group: group.ForEachFlatCtrl(cb, arg, excludeContainer); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary> ForEachCtrlCtrl 的实现：</summary>
        public Ctrl ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg = default, bool excludeContainer = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.ForEachCtrlCtrl(cb, arg, excludeContainer); break;
                case CtrlType.Group: group.ForEachCtrlCtrl(cb, arg, excludeContainer); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            return this;
        }

        /// <summary>播放。Ani 走 Ani.PlayCtrl，Group 走 Group.PlayCtrl。</summary>
        public Ctrl PlayCtrl(Restart restart = Restart.Always, bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.PlayCtrl(restart, includeWiths); break;
                case CtrlType.Group: group.PlayCtrl(restart, includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>永久暂停。Ani 走 Ani.PauseCtrl，Group 走 Group.PauseCtrl。</summary>
        public Ctrl PauseCtrl(bool includeWiths = true) => PauseCtrlImpl(-1, default, false, includeWiths);

        /// <summary>暂停指定时长。Ani 走 Ani.PauseCtrl，Group 走 Group.PauseCtrl。</summary>
        public Ctrl PauseCtrl(float duration, bool repause = true, bool includeWiths = true) => PauseCtrlImpl(duration, default, repause, includeWiths);

        /// <summary>暂停直到条件满足（泛型条件版）。</summary>
        public Ctrl PauseCtrl<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true) => PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseCtrl)), repause, includeWiths);

        /// <summary>暂停直到条件满足（object 条件版）。</summary>
        public Ctrl PauseCtrl(AniCond until, bool repause = true, object arg = null, bool includeWiths = true)
            => PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseCtrl)), repause, includeWiths);

        /// <summary>恢复播放。Ani 走 Ani.ResumeCtrl，Group 走 Group.ResumeCtrl。</summary>
        public Ctrl ResumeCtrl(bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.ResumeCtrl(includeWiths); break;
                case CtrlType.Group: group.ResumeCtrl(includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>停止。Ani 走 Ani.StopCtrl，Group 走 Group.StopCtrl。</summary>
        public Ctrl StopCtrl(bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.StopCtrl(includeWiths); break;
                case CtrlType.Group: group.StopCtrl(includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>倒带。Ani 走 Ani.RewindCtrl，Group 走 Group.RewindCtrl。</summary>
        public Ctrl RewindCtrl(bool pause = true, bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.RewindCtrl(pause, includeWiths); break;
                case CtrlType.Group: group.RewindCtrl(pause, includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>直接完成。Ani 走 Ani.CompleteCtrl，Group 走 Group.CompleteCtrl。</summary>
        public Ctrl CompleteCtrl(bool hideGo = false, bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.CompleteCtrl(hideGo, includeWiths); break;
                case CtrlType.Group: group.CompleteCtrl(hideGo, includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>释放。Ani 走 Ani.DisposeCtrl，Group 走 Group.DisposeCtrl。</summary>
        public void DisposeCtrl(bool includeWiths = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.DisposeCtrl(includeWiths); break;
                case CtrlType.Group: group.DisposeCtrl(includeWiths); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }
        }

        /// <summary>设置循环（Ani 走 Loop，Group 走组内统一设置）。</summary>
        public Ctrl LoopCtrl(int begin = 0, int end = -1, int rounds = -1)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.LoopCtrl(begin, end, rounds); break;
                case CtrlType.Group: group.LoopCtrl(begin, end, rounds); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>清空循环设置。</summary>
        public Ctrl ClearLoopCtrl()
        {
            switch (type)
            {
                case CtrlType.Ani: ani.ClearLoopCtrl(); break;
                case CtrlType.Group: group.ClearLoopCtrl(); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>设置循环跳出。</summary>
        public Ctrl BreakCtrl(string id = null, bool @break = true, bool once = true)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.BreakCtrl(id, @break, once); break;
                case CtrlType.Group: group.BreakCtrl(id, @break, once); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>设置 Until 跳出条件（泛型条件版）。</summary>
        public Ctrl UntilCtrl<U>(AniCond<U> until, U arg, string id = null, float timeout = -1)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.UntilCtrl(until, arg, id, timeout); break;
                case CtrlType.Group: group.UntilCtrl(until, arg, id, timeout); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>设置 Until 跳出条件（object 条件版）。</summary>
        public Ctrl UntilCtrl(AniCond until, string id = null, float timeout = -1, object arg = null)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.UntilCtrl(until, id, timeout, arg); break;
                case CtrlType.Group: group.UntilCtrl(until, id, timeout, arg); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /// <summary>清空 Until 跳出条件。</summary>
        public Ctrl ClearLoopUntilCtrl(string id = null)
        {
            switch (type)
            {
                case CtrlType.Ani: ani.ClearLoopUntilCtrl(id); break;
                case CtrlType.Group: group.ClearLoopUntilCtrl(id); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(type), type, null);
#endif
            }

            return this;
        }

        /* ICtrl 的实现： */
        void ICtrl.DelayCtrl(float delay, bool scaleWithSpeed, bool includeWiths) => DelayCtrl(delay, scaleWithSpeed, includeWiths);

        void ICtrl.SpeedCtrl(float speed, bool includeWiths) => SpeedCtrl(speed, includeWiths);

        void ICtrl.BackwardAllCtrl(bool backward, bool includeWiths) => BackwardAllCtrl(backward, includeWiths);

        void ICtrl.ForEachCtrl<T>(AniAction<T> cb, T arg, bool excludeContainer) => ForEachCtrl(cb, arg, excludeContainer);

        void ICtrl.ForEachFlatCtrl<T>(AniAction<T> cb, T arg, bool excludeContainer) => ForEachFlatCtrl(cb, arg, excludeContainer);

        void ICtrl.ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg, bool excludeContainer) => ForEachCtrlCtrl(cb, arg, excludeContainer);

        void ICtrl.PlayCtrl(Restart restart, bool includeWiths) => PlayCtrl(restart, includeWiths);

        void ICtrl.PauseCtrl(bool includeWiths) => PauseCtrl(includeWiths);

        void ICtrl.PauseCtrl(float duration, bool repause, bool includeWiths) => PauseCtrl(duration, repause, includeWiths);

        void ICtrl.PauseCtrl<T>(AniCond<T> until, T arg, bool repause, bool includeWiths) => PauseCtrl(until, arg, repause, includeWiths);

        void ICtrl.PauseCtrl(AniCond until, bool repause, object arg, bool includeWiths) => PauseCtrl(until, repause, arg, includeWiths);

        void ICtrl.ResumeCtrl(bool includeWiths) => ResumeCtrl(includeWiths);

        void ICtrl.StopCtrl(bool includeWiths) => StopCtrl(includeWiths);

        void ICtrl.RewindCtrl(bool pause, bool includeWiths) => RewindCtrl(pause, includeWiths);

        void ICtrl.CompleteCtrl(bool hideGo, bool includeWiths) => CompleteCtrl(hideGo, includeWiths);

        void ICtrl.DisposeCtrl(bool includeWiths) => DisposeCtrl(includeWiths);

        void ICtrl.LoopCtrl(int begin, int end, int rounds) => LoopCtrl(begin, end, rounds);

        void ICtrl.ClearLoopCtrl() => ClearLoopCtrl();

        void ICtrl.BreakCtrl(string id, bool @break, bool once) => BreakCtrl(id, @break, once);

        void ICtrl.UntilCtrl<T>(AniCond<T> until, T arg, string id, float timeout) => UntilCtrl(until, arg, id, timeout);

        void ICtrl.UntilCtrl(AniCond until, string id, float timeout, object arg) => UntilCtrl(until, id, timeout, arg);

        void ICtrl.ClearLoopUntilCtrl(string id) => ClearLoopUntilCtrl(id); // ================= 相等性 =================

#endregion

        /// <inheritdoc/>
        public bool Equals(Ctrl other)
        {
            if (type != other.type) return false;

            return type switch
            {
                // 注意这里要用core equals，而不比较下标：
                CtrlType.Ani => ani.CoreEquals(other.ani),
                CtrlType.Group => group.Equals(other.group),
                _ => false
            };
        }

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Ctrl other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return type switch
            {
                CtrlType.Ani => ani.GetHashCode(),
                CtrlType.Group => group.GetHashCode(),
                _ => 0
            };
        }

        /// <inheritdoc/>
        public override string ToString() => GetName();

        /// <summary>相等。</summary>
        public static bool operator ==(Ctrl a, Ctrl b) => a.Equals(b);

        /// <summary>不等。</summary>
        public static bool operator !=(Ctrl a, Ctrl b) => !a.Equals(b);
    }

    /// <summary>控制目标类型。</summary>
    public enum CtrlType
    {
        /// <summary>单个 <see cref="Ani"/>。</summary>
        Ani,

        /// <summary><see cref="Group"/>。</summary>
        Group,
    }

    /// <summary>
    /// 对任意生命周期统一控制的接口（非泛型版，返回 <c>void</c>）。
    /// <para/>
    /// 所谓 Ctrl，就是“对任意生命周期都可以统一控制”：非 Chain 走普通控制（<c>Play</c> / <c>Pause</c> 等），
    /// Chain 优先走 <c>PlayChain</c>。它把“Ani / Group”的统一控制抽象出来，避免调用方关心具体类型和生命周期。
    /// <para/>
    /// 所有方法返回 <c>void</c>，避免 <see cref="Ani"/>（struct）通过接口返回时装箱。
    /// 需要链式调用时用 <see cref="ICtrl{T}"/> 或具体类型的方法。
    /// </summary>
    public interface ICtrl
    {
        /// <summary>
        /// 当前 Ctrl 的整体进度（0~1）。
        /// <para/>
        /// 按 Ctrl 类型返回不同的进度：
        /// <list type="bullet">
        /// <item><see cref="Ani"/>：返回 <c>totalProgress</c>（各阶段时间总进度，delay + playing）；</item>
        /// <item><see cref="Ani.Chain()"/>：返回 <c>chainProgress</c>（节点计数完成度）；</item>
        /// <item><see cref="Group"/>：返回 <c>progress</c>（成员计数完成度，含已退出按 1 计入）。</item>
        /// </list>
        /// 具体度量（时间进度 vs 计数进度）取决于当前 Ctrl 类型，但都归一化到 0~1。
        /// </summary>
        float overallProgress { get; }

        /// <summary>
        /// 当前 ICtrl 的完成度（0~1）。
        /// <para/>
        /// 不同实现的度量不同：
        /// <list type="bullet">
        /// <item>
        ///     <see cref="Ani"/>：时间完成度（delay + playing 的总进度）,
        /// 即 <see cref="Ani.totalProgress"/>
        /// </item>
        /// <item>
        ///     <see cref="Group"/>：成员计数完成度（已完成成员数 / 开始时成员数），
        /// 即 <see cref="Group.completeRatio"/>
        /// </item>
        /// <item>
        ///     <see cref="Ani.Chain()"/>：节点计数完成度（已完成节点数 / 总节点数）。
        /// 即 <see cref="Ani.chainCompleteRatio"/>
        /// </item>
        /// </list>
        /// 具体是“时间进度”还是“计数比例”，取决于当前 Ctrl 的类型。
        /// </summary>
        float completion { get; }

        /// <summary>当前对象的名字。</summary>
        string GetName();

        /// <summary>
        /// 播放前的延迟是？如果包含 withs 元素，会对每个 withs 元素也设置 delay：
        /// </summary>
        void DelayCtrl(float delay, bool scaleWithSpeed = true, bool includeWiths = true);

        /// <summary>
        /// 延迟设置的属性：
        /// </summary>
        float delayCtrl { get; set; }

        /// <summary>
        /// 对速度的整体控制，可同时设置 withs:
        /// </summary>
        void SpeedCtrl(float speed, bool includeWiths = true);

        /// <summary>
        /// speedCtrl 的 setter：
        /// </summary>
        float speedCtrl { set; }

        /// <summary>
        /// 对所有阶段进行反向，如果是 Chain，那么包含每个节点：
        /// </summary>
        /// <param name="backward">是否启用 backward all。</param>
        /// <param name="includeWiths">是否对 withs 元素也全部反向？</param>
        void BackwardAllCtrl(bool backward, bool includeWiths = true);

        /// <summary>
        /// backwardAllCtrl 的 setter：
        /// </summary>
        bool backwardAllCtrl { set; }

        /// <summary>
        /// 对当前对象以及 withs 元素进行遍历执行回调函数，执行 withs 时展开到 ani
        /// （包含 Chain）这一级别，会对每个 Group 成员也展开：
        /// </summary>
        void ForEachCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true);

        /// <summary>
        /// 对当前对象（对于 Chain 会进一步展开到每个节点）以及 withs 元素进行遍历执行回调函数，
        /// 这是最彻底的展开：
        /// </summary>
        void ForEachFlatCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true);

        /// <summary>
        /// 对当前对象以及 withs 元素进行遍历执行回调函数，只展开到 Ctrl 这一级别，即不会
        /// 展开 Group：
        /// </summary>
        void ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg = default, bool excludeContainer = true);

        /// <summary>播放。非 Chain 走 <c>Play</c>，Chain 走 <c>PlayChain</c>。</summary>
        /// <param name="restart">重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        void PlayCtrl(Restart restart = Restart.Always, bool includeWiths = true);

        /// <summary>永久暂停（直到手动 Resume）。</summary>
        void PauseCtrl(bool includeWiths = true);

        /// <summary>暂停指定时长后自动恢复。</summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="repause">如果已暂停，是否重新计算暂停时长。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        void PauseCtrl(float duration, bool repause = true, bool includeWiths = true);

        /// <summary>暂停直到条件满足后自动恢复（泛型条件版）。</summary>
        /// <typeparam name="T">条件参数类型。</typeparam>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="repause">如果已暂停，是否重新计算暂停条件。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        void PauseCtrl<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true);

        /// <summary>暂停直到条件满足后自动恢复（object 条件版）。</summary>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="repause">如果已暂停，是否重新计算暂停条件。默认 <c>true</c>。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        void PauseCtrl(AniCond until, bool repause = true, object arg = null, bool includeWiths = true);

        /// <summary>恢复播放。</summary>
        void ResumeCtrl(bool includeWiths = true);

        /// <summary>停止。</summary>
        void StopCtrl(bool includeWiths = true);

        /// <summary>倒带回到起点。</summary>
        /// <param name="pause">倒带后是否暂停。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        void RewindCtrl(bool pause = true, bool includeWiths = true);

        /// <summary>直接完成，走到终点。</summary>
        /// <param name="hideGo">完成时是否隐藏宿主 GameObject。默认 <c>false</c>。</param>
        /// <param name="includeWiths">是否包含 withs 元素？</param>
        void CompleteCtrl(bool hideGo = false, bool includeWiths = true);

        /// <summary>释放。</summary>
        /// <param name="includeWiths">是否同步释放绑定的 With 元素。默认 <c>true</c>。</param>
        void DisposeCtrl(bool includeWiths = true);

        /// <summary>
        /// 对普通 Ani 或 Chain Ani 进行统一的循环设置：
        /// 非 Chain 走 <c>Loop</c>，Chain 走 <c>ChainLoop</c>。
        /// </summary>
        /// <param name="begin">起始下标（含）。默认 0。</param>
        /// <param name="end">结束下标（含）。默认 -1 表示到末尾。</param>
        /// <param name="rounds">循环轮数。-1 表示无限循环。默认 -1。</param>
        void LoopCtrl(int begin = 0, int end = -1, int rounds = -1);

        /// <summary>
        /// 统一清除循环设置（非 Chain 走 <c>ClearLoop</c>，Chain 走 <c>ClearCLoop</c>）。
        /// </summary>
        void ClearLoopCtrl();

        /// <summary>
        /// 跳过循环控制（非 Chain 走 <c>Break</c>，Chain 走 <c>BreakCLoop</c>）。
        /// </summary>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <param name="break">是否跳出。默认 <c>true</c>。</param>
        /// <param name="once">是否只跳出一次。默认 <c>true</c>。</param>
        void BreakCtrl(string id = null, bool @break = true, bool once = true);

        /// <summary>
        /// 对 Loop 或 ChainLoop 设置 Until 条件（泛型条件版）。
        /// 条件满足后循环提前结束；设置后循环变为无限循环，除非条件返回 <c>true</c> 或达到 <paramref name="timeout"/>。
        /// </summary>
        /// <typeparam name="T">条件参数类型。</typeparam>
        /// <param name="until">跳出条件。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <param name="timeout">超时秒数。-1 表示不启用。默认 -1。</param>
        void UntilCtrl<T>(AniCond<T> until, T arg, string id = null, float timeout = -1);

        /// <summary>
        /// 对 Loop 或 ChainLoop 设置 Until 条件（object 条件版）。
        /// 条件满足后循环提前结束；设置后循环变为无限循环，除非条件返回 <c>true</c> 或达到 <paramref name="timeout"/>。
        /// </summary>
        /// <param name="until">跳出条件。</param>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <param name="timeout">超时秒数。-1 表示不启用。默认 -1。</param>
        /// <param name="arg">传给条件的参数。</param>
        void UntilCtrl(AniCond until, string id = null, float timeout = -1, object arg = null);

        /// <summary>
        /// 清除 Loop 或 ChainLoop 的 Until 设置（取决于当前是 Loop 还是 ChainLoop）。
        /// </summary>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        void ClearLoopUntilCtrl(string id = null);
    }

    /// <summary>
    /// 对任意生命周期统一控制的接口（泛型版，返回具体类型支持链式）。
    /// <para/>
    /// 所谓 Ctrl，就是“对任意生命周期都可以统一控制”：非 Chain 走普通控制（<c>Play</c> / <c>Pause</c> 等），
    /// Chain 优先走 <c>PlayChain</c>。它把“Ani / Group”的统一控制抽象出来，避免调用方关心具体类型和生命周期。
    /// <para/>
    /// 泛型参数 <typeparamref name="T"/> 是具体类型（如 <c>Ani</c> / <c>Group</c> / <c>Ctrl</c>），方法返回 <typeparamref name="T"/>，支持链式调用。
    /// </summary>
    public interface ICtrl<T> : ICtrl where T : ICtrl<T>
    {
        /// <inheritdoc cref="ICtrl.DelayCtrl"/>
        new T DelayCtrl(float delay, bool scaleWithSpeed = true, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.SpeedCtrl"/>
        new T SpeedCtrl(float speed, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.BackwardAllCtrl"/>
        new T BackwardAllCtrl(bool backward, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.ForEachCtrl"/>
        new T ForEachCtrl<U>(AniAction<U> cb, U arg = default, bool excludeContainer = true);

        /// <inheritdoc cref="ICtrl.ForEachFlatCtrl"/>
        new T ForEachFlatCtrl<U>(AniAction<U> cb, U arg = default, bool excludeContainer = true);

        /// <inheritdoc cref="ICtrl.ForEachCtrlCtrl"/>
        new T ForEachCtrlCtrl<U>(TypeAction<Ctrl, U> cb, U arg = default, bool excludeContainer = true);

        /// <inheritdoc cref="ICtrl.PlayCtrl(Restart, bool)"/>
        new T PlayCtrl(Restart restart = Restart.Always, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.PauseCtrl(bool)"/>
        new T PauseCtrl(bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.PauseCtrl(float, bool, bool)"/>
        new T PauseCtrl(float duration, bool repause = true, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.PauseCtrl{T}(AniCond{T}, T, bool, bool)"/>
        new T PauseCtrl<U>(AniCond<U> until, U arg, bool repause = true, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.PauseCtrl(AniCond, bool, object, bool)"/>
        new T PauseCtrl(AniCond until, bool repause = true, object arg = null, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.ResumeCtrl"/>
        new T ResumeCtrl(bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.StopCtrl"/>
        new T StopCtrl(bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.RewindCtrl(bool, bool)"/>
        new T RewindCtrl(bool pause = true, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.CompleteCtrl(bool, bool)"/>
        new T CompleteCtrl(bool hideGo = false, bool includeWiths = true);

        /// <inheritdoc cref="ICtrl.LoopCtrl(int, int, int)"/>
        new T LoopCtrl(int begin = 0, int end = -1, int rounds = -1);

        /// <inheritdoc cref="ICtrl.ClearLoopCtrl"/>
        new T ClearLoopCtrl();

        /// <inheritdoc cref="ICtrl.BreakCtrl(string, bool, bool)"/>
        new T BreakCtrl(string id = null, bool @break = true, bool once = true);

        /// <inheritdoc cref="ICtrl.UntilCtrl{T}(AniCond{T}, T, string, float)"/>
        new T UntilCtrl<U>(AniCond<U> until, U arg, string id = null, float timeout = -1);

        /// <inheritdoc cref="ICtrl.UntilCtrl(AniCond, string, float, object)"/>
        new T UntilCtrl(AniCond until, string id = null, float timeout = -1, object arg = null);

        /// <inheritdoc cref="ICtrl.ClearLoopUntilCtrl(string)"/>
        new T ClearLoopUntilCtrl(string id = null);
    }
}