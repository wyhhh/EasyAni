using System;
using System.Collections.Generic;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    partial struct Group
    {
#region Basics

        Group DelayImpl(float delay)
        {
            // 正规化一下：
            if (delay < 0) delay = 0;

            groupCore.delay = delay;
            return this;
        }

        // 内部的构造函数：
        internal Group(GroupCore groupCore, ulong version)
        {
            this.groupCore = groupCore;
            this.version = version;
        }

        /* 实现： */
        static int CountImpl(string groupName)
        {
            if (groupName == null) return 0;

            var group = Get(groupName);
            return group.isNull ? 0 : group.count;
        }

        // ---- GroupImpl：1~8 个 Ani 的实现，零数组分配 ----

        static Group MakeImpl(string groupName, Ani a1)
        {
            groupName ??= GetAutoGroupName();
            return MakeAdd(groupName, a1);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            return MakeAdd(groupName, a2);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2, Ani a3)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            MakeAdd(groupName, a2);
            return MakeAdd(groupName, a3);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2, Ani a3, Ani a4)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            MakeAdd(groupName, a2);
            MakeAdd(groupName, a3);
            return MakeAdd(groupName, a4);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            MakeAdd(groupName, a2);
            MakeAdd(groupName, a3);
            MakeAdd(groupName, a4);
            return MakeAdd(groupName, a5);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            MakeAdd(groupName, a2);
            MakeAdd(groupName, a3);
            MakeAdd(groupName, a4);
            MakeAdd(groupName, a5);
            return MakeAdd(groupName, a6);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            MakeAdd(groupName, a2);
            MakeAdd(groupName, a3);
            MakeAdd(groupName, a4);
            MakeAdd(groupName, a5);
            MakeAdd(groupName, a6);
            return MakeAdd(groupName, a7);
        }

        static Group MakeImpl(string groupName, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, Ani a8)
        {
            groupName ??= GetAutoGroupName();
            MakeAdd(groupName, a1);
            MakeAdd(groupName, a2);
            MakeAdd(groupName, a3);
            MakeAdd(groupName, a4);
            MakeAdd(groupName, a5);
            MakeAdd(groupName, a6);
            MakeAdd(groupName, a7);
            return MakeAdd(groupName, a8);
        }

        internal static Group MakeImpl(ReadOnlySpan<Ani> anis, string groupName)
        {
            // 如果为空，直接返回：
            if (anis.IsEmpty) return Get(groupName);

            groupName ??= GetAutoGroupName();
            Group group = default;

            foreach (var ani in anis)
                group = MakeAdd(groupName, ani);

            return group;
        }

        internal static Group MakeImpl(List<Ani> anis, string groupName)
        {
            if (anis.Count == 0) return Get(groupName);

            groupName ??= GetAutoGroupName();
            Group group = default;

            foreach (var ani in anis)
                group = MakeAdd(groupName, ani);
            return group;
        }

        internal static Group MakeImpl<I>(I anis, string groupName) where I : IEnumerable<Ani>
        {
            groupName ??= GetAutoGroupName();

            using var e = anis.GetEnumerator();

            // 空集合：直接返回 default（不创建空组）：
            if (!e.MoveNext()) return default;

            // 非空：先加入第一个，再遍历剩余：
            var group = MakeAdd(groupName, e.Current);

            while (e.MoveNext())
                group = MakeAdd(groupName, e.Current);

            return group;
        }

        internal Group SetReturnCtx(Ctx ctx) => OnReturn(static c => c.arg.Return(), ctx);

        Group OnCompleteImpl(GroupCb cb)
        {
            groupCore.events.onComplete = groupCore.events.onComplete.Combine(cb);
            return this;
        }

        Group RemoveOnCompleteImpl(object cb)
        {
            groupCore.events.onComplete = groupCore.events.onComplete.Detach(cb);
            return this;
        }

        Group OnReturnImpl(GroupCb cb)
        {
            groupCore.events.onReturn = groupCore.events.onReturn.Combine(cb);
            return this;
        }

        // ratio或进度的实现：
        Ani WaitRatioOrProgress<T>(float target, GroupAction<T> cb, T arg, bool useProgress)
        {
            // 这个arg必须要装箱，所以对于结构体就是这样，引用的则没问题：
            var ctx = Ctx.Spawn(default).F1(target).O1(cb).O2(arg).G1(this).B1(useProgress);

            return Ani.Tick(static c =>
                {
                    var ctx = (Ctx)c.arg;

                    if (ctx.g1.isExpired)
                    {
                        c.ani.Kill();
                        return;
                    }

                    if (!ctx.g1.isStarted) return;

                    var (target, cb, arg, group, useProgress) = (ctx.f1, (GroupAction<T>)ctx.o1, (T)ctx.o2, ctx.g1, ctx.b1);
                    
                    if ((useProgress ? group.progress : group.completeRatio) >= target)
                    {
                        cb(new(group, arg));
                    
                        c.ani.Kill(); // 达到后结束 Tick
                    }
                }, float.MaxValue, ctx) // 这里用Object参数版的少一次强转：
                .SetReturnCtx(ctx);
        }

        Ani WaitRatioOrProgress(float target, GroupAction cb, object arg, bool useProgress)
        {
            // 这个arg必须要装箱，所以对于结构体就是这样，引用的则没问题：
            var ctx = Ctx.Spawn(default).F1(target).O1(cb).O2(arg).G1(this).B1(useProgress);

            return Ani.Tick(static c =>
                {
                    var ctx = (Ctx)c.arg;

                    // 如果已经过期，那么当前的tick也要kill：
                    if (ctx.g1.isExpired)
                    {
                        c.ani.Kill();
                        return;
                    }

                    // 同样的，如果 group 没有启动，后续逻辑也不需要执行
                    // 防止progress读到脏值：
                    if (!ctx.g1.isStarted) return;

                    var (target, cb, arg, group, useProgress) = (ctx.f1, (GroupAction)ctx.o1, ctx.o2, ctx.g1, ctx.b1);

                    if ((useProgress ? group.progress : group.completeRatio) >= target)
                    {
                        cb(new(group, arg));

                        c.ani.Kill(); // 达到后结束 Tick
                    }
                }, float.MaxValue, ctx) // 这里用Object参数版的少一次强转：
                .SetReturnCtx(ctx);
        }

        Group RemoveOnReturnImpl(object cb)
        {
            groupCore.events.onReturn = groupCore.events.onReturn.Detach(cb);
            return this;
        }

        Group OnCtrlEndImpl(GroupCb cb)
        {
            if (Scheduler.isBusy) Scheduler.SendGroupOnCtrlEndCbCmd(cb, this);
            else Cmd_OnCtrlEnd(cb);

            return this;
        }

        internal void Cmd_OnCtrlEnd(GroupCb cb)
        {
            Assert.That(!cb.isNull);

            try
            {
                cb.Invoke(this);
            }
            catch (Exception e)
            {
                Log.CallbackError($"{nameof(OnCtrlEnd)}", e);
            }
        }

        bool AllOrAnyImpl<T>(AniCond<T> pred, T arg, bool all)
        {
            if (pred == null) return false;

            foreach (var core in groupCore.members)
            {
                var res = pred(new(core, arg));

                if (all)
                {
                    // 如果是all模式，那么有一个不对，那么返回false：
                    if (!res) return false;
                }
                // 不是all模式，即any模式，那么有一个为真返回true：
                else if (res) return true;
            }

            // 最后直接返回all，即如果是all，到了这里全真，否则全假：
            return all;
        }

        bool AllOrAnyImpl(Func<Ani, bool> pred, bool all)
        {
            if (pred == null) return false;

            foreach (var core in groupCore.members)
            {
                var res = pred(core);

                if (all)
                {
                    if (!res) return false;
                }
                else if (res) return true;
            }

            return all;
        }

        Group ForEachSafeImpl(Action<Ani> action)
        {
            if (action == null) return this;

            using var _ = new NestingGuard(GuardType.GroupForEachSafe, nameof(ForEach));

            foreach (var core in Cache.Get_GroupForEachSafe_Cache(groupCore.members))
                action(core);

            return this;
        }

        Group ForEachSafeImpl<T>(AniAction<T> action, T arg)
        {
            if (action == null) return this;

            using var _ = new NestingGuard(GuardType.GroupForEachSafe, nameof(ForEach));

            foreach (var core in Cache.Get_GroupForEachSafe_Cache(groupCore.members))
                action(new(core, arg));

            return this;
        }

        Group ForEachImpl<T>(AniAction<T> action, T arg)
        {
            if (action == null) return this;

            foreach (var core in groupCore.members)
                action(new(core, arg));

            return this;
        }

        Group ForEachImpl(Action<Ani> action)
        {
            if (action == null) return this;

            foreach (var core in groupCore.members)
                action(core);

            return this;
        }

#endregion

#region Ctrls

        void ThenComplete(Ani ani, Group group, Restart restart, bool includeWiths)
        {
            var ctx = Ani.SpawnAniOrGroupCtx(ani, group, restart, includeWiths, this);

            OnComplete(GetPlayCb(ani), ctx).SetReturnCtx(ctx);
        }

        void ThanAniOrGroup(Ani ani, Group group, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            if (relative == -1) ThenComplete(ani, group, restart, includeWiths);
            else ThenProgress(ani, group, relative, useProgress, restart, includeWiths);
        }

        // group的实现不需要区分chain和ani，直接用wait即可：
        void ThenProgress(Ani ani, Group group, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            var ctx = Ani.SpawnAniOrGroupCtx(ani, group, restart, includeWiths, this);

            WaitRatioOrProgress(relative, GetPlayCb(ani), ctx, useProgress).SetReturnCtx(ctx);
        }

        static GroupAction GetPlayCb(Ani ani) => ani.isDefault ? PlayGroupCb : PlayAniCb;

        Group ThenGroup(Group group, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            ThanAniOrGroup(default, group, relative, useProgress, restart, includeWiths);
            return group;
        }

        Ani ThenAni(Ani ani, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            ThanAniOrGroup(ani, default, relative, useProgress, restart, includeWiths);
            return ani;
        }

        static void PlayGroupCb(GroupCtx c)
        {
            var ctx = (Ctx)c.arg;
            var (group, restart, includeWiths) = (ctx.g1, (Restart)ctx.bt1, ctx.b1);

            // 最后再play即可：
            group.PlayCtrl(restart, includeWiths);
        }

        static void PlayAniCb(GroupCtx c)
        {
            var ctx = (Ctx)c.arg;
            var (ani, restart, includeWiths) = (ctx.a1, (Restart)ctx.bt1, ctx.b1);

            ani.PlayCtrl(restart, includeWiths);
        }

    

        internal Group LogExpired(string method)
        {
            if (!EasyAni.hideExpired) Log.Warning($"当前 Group 已经过期，调用方法 {method} 无效，请检查。如果想关闭此提示请在游戏初始化时设置 {nameof(EasyAni)}.{nameof(EasyAni.hideExpired)}");
            return this;
        }

        Group RewindCtrlImpl(bool pause, bool includeWiths)
        {
            groupCore.RewindCtrl(pause, includeWiths);
            return this;
        }

        Group CompleteCtrlImpl(bool hideGo, bool includeWiths)
        {
            groupCore.CompleteCtrl(hideGo, includeWiths);
            return this;
        }

        Group ForEachCtrlCtrlImpl<T>(TypeAction<Ctrl, T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;

            foreach (var member in groupCore.members)
                member.RootAni().ForEachCtrlCtrlAndSet(cb, arg, excludeContainer);

            return this;
        }

        Group ForEachFlatCtrlImpl<T>(AniAction<T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;

            foreach (var member in groupCore.members)
                member.RootAni().ForEachFlatCtrlAndSet(cb, arg, excludeContainer);

            return this;
        }

        Group ForEachCtrlImpl<T>(AniAction<T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;

            foreach (var member in groupCore.members)
                member.RootAni().ForEachCtrlAndSet(cb, arg, excludeContainer);

            return this;
        }

        Group BackwardAllCtrlImpl(bool backward, bool includeWiths)
        {
            foreach (var member in groupCore.members)
                member.RootAni().BackwardAllCtrlAndSet(backward, includeWiths);

            return this;
        }

        Group SpeedCtrlImpl(float speed, bool includeWiths)
        {
            // 直接调用这个实现即可：
            foreach (var member in groupCore.members)
                member.RootAni().SpeedCtrlAndSet(speed, includeWiths);

            return this;
        }

        Group PlayCtrlImpl(Restart restart, bool includeWiths)
        {
            // 直接让渡到core实现：
            groupCore.PlayCtrl(restart, includeWiths);
            return this;
        }

        internal Group PauseCtrlImpl(float duration, CondCb until, bool repause, bool includeWiths)
        {
            groupCore.PauseCtrl(duration, until, repause, includeWiths);
            return this;
        }

        Group ResumeCtrlImpl(bool includeWiths)
        {
            groupCore.ResumeCtrl(includeWiths);
            return this;
        }

        Group StopCtrlImpl(bool includeWiths)
        {
            groupCore.StopCtrl(includeWiths);
            return this;
        }

        // 返回是否添加成功，如果成功，返回对应的Group
        // 否则返回default：
        static Group AddImpl(string name, Ani ani)
        {
            // 检查传入的ani是否合法：
            ani.CheckAniValid(nameof(Add));

            // 为null自然返回：
            if (name == null)
            {
                // 当传入的 group 为 null，我们需要转发到删除的语义：
                // 这里不调 ani 的，因为可以省掉判断：
                ani.core.TryRemoveGroup();
                // 直接返回default，因为只是删除：
                return default;
            }

            // 然后我们调用core的添加或创建实现即可：
            return GroupCore.AddOrCreateGroup(name, ani);
        }

        // 专门给Join实现的Add：
        static Group MakeAdd(string name, Ani ani)
        {
            // 检查传入的ani是否合法：
            ani.CheckAniValid(nameof(Add));
            return GroupCore.AddOrCreateGroup(name, ani);
        }

        // 静态实现，给定name和ani 从组中删除它：
        static bool RemoveImpl(string name, Ani ani)
        {
            ani.CheckAniValid(nameof(Remove));

            if (name == null) return false;

            // 如果没有name，那么直接返回false：
            return groupCoreDict.TryGetValue(name, out var groupCore) &&
                   groupCore.Remove(ani);
        }

        Group ClearLoopUntilCtrlImpl(string id)
        {
            foreach (var core in groupCore.members)
                core.RootAni().ClearLoopUntilCtrlImpl(id);

            return this;
        }

        Group UntilCtrlImpl(AniCond until, string id, float timeout, object arg)
        {
            foreach (var core in groupCore.members)
                core.RootAni().UntilCtrl(until, id, timeout, arg);

            return this;
        }

        Group UntilCtrlImpl<T>(AniCond<T> until, T arg, string id, float timeout)
        {
            foreach (var core in groupCore.members)
                core.RootAni().UntilCtrl(until, arg, id, timeout);

            return this;
        }

        Group BreakCtrlImpl(string id, bool @break, bool once)
        {
            foreach (var core in groupCore.members)
                core.RootAni().BreakCtrlImpl(id, @break, once);

            return this;
        }

        Group ClearLoopCtrlImpl()
        {
            foreach (var core in groupCore.members)
                core.RootAni().ClearCLoopCtrlImpl();

            return this;
        }

        Group LoopCtrlImpl(int begin = 0, int end = -1, int rounds = -1)
        {
            foreach (var core in groupCore.members)
                // 这里不能用impl，因为需要判断是否不能编译：
                core.RootAni().LoopCtrl(begin, end, rounds);

            return this;
        }

        Group DisposeCtrlImpl(bool includeWiths)
        {
            foreach (var ani in groupCore.members)
                DisposeAny(ani, includeWiths);

            return this;
        }

        void DisposeImpl()
        {
            if (isExpired)
            {
                LogExpired(nameof(Dispose));
                return;
            }

            groupCore.DisposeGroup();
        }

        IEnumerator<Ani> GetEnumeratorImpl()
        {
            // 这里直接抛异常，因为返回null，也会异常，不如主动抛更友好：
            if (isExpired) throw Log.NewInvalidOperationException($"当前 {nameof(Group)} 已过期，不能枚举");

            groupCore.Reset(); // 重置枚举下标
            return groupCore; // GroupCore 是 class，返回引用，零装箱
        }

        bool AddMemberImpl(Ani ani)
        {
            if (isExpired)
            {
                LogExpired(nameof(RemoveMember));
                return false;
            }

            // 最少校验：Ani 合法、不在当前组、不在其他组？
            ani.CheckAniValid(nameof(AddMember));

            // 如果已经在当前组，直接返回（避免重复）：
            if (ani.core.groupCore == groupCore)
                return false;

            // 如果在其他组，先移除：
            ani.core.TryRemoveGroup();

            // 最后再添加即可：
            groupCore.Add(ani);
            return true;
        }

        bool RemoveMemberImpl(Ani ani)
        {
            if (isExpired)
            {
                LogExpired(nameof(RemoveMember));
                return false;
            }

            return groupCore.Remove(ani);
        }

        Ani[] ToArrayImpl(bool dispose)
        {
            if (isExpired)
            {
                LogExpired(nameof(ToArray));
                return Array.Empty<Ani>(); // 空数组，不是 null
            }

            // 能使用方法那一定不为0：
            Assert.That(count != 0);

            var arr = new Ani[count];
            var i = 0;

            foreach (var ani in groupCore.members)
                arr[i++] = ani;

            // 如果dispose，那么释放：
            if (dispose)
                groupCore.DisposeGroup();

            return arr;
        }

        internal static void RewindAny(AniCore core, bool pause, bool includeWiths)
        {
            if (core.lifetime == Lifetime.Chain)
            {
                // 因为complete是可以对session header或header的，它本身不需要运行
                // 可以直接complete，但我们从这个any视角看，没法知道谁是谁，所以只能
                // 统一从Header Complete，哪怕这个是在OnEnable中调用的也是一样的道理：
                if (IsHeaderAndActive(core, nameof(RewindAny)))
                    core.RewindChain(pause, includeWiths);
            }
            else if (core.nonPoolLifetimeOrRented)
                core.Rewind(pause, includeWiths);
        }

        // core是否过期由caller保证：
        internal static void CompleteAny(AniCore core, bool hideGo, bool includeWiths)
        {
            if (core.lifetime == Lifetime.Chain)
            {
                // 因为complete是可以对session header或header的，它本身不需要运行
                // 可以直接complete，但我们从这个any视角看，没法知道谁是谁，所以只能
                // 统一从Header Complete，哪怕这个是在OnEnable中调用的也是一样的道理：
                if (IsHeaderAndActive(core, nameof(CompleteAny)))
                    core.CompleteChain(hideGo, includeWiths);
            }
            else if (core.nonPoolLifetimeOrRented)
                core.Complete(hideGo, includeWiths);
        }

        // 播放任意元素，注意如果是chain，那么session header默认是header：
        // 从哪里开始播放的？
        internal static void PlayAny(AniCore core, Restart restart, bool includeWiths, PlayFrom playFrom = PlayFrom.Normal)
        {
            // 是否参数replay取决于tryPlay取反：
            var (activeReplay, pausedReplay) = Ani.GetStartBools(restart);

            if (core.lifetime == Lifetime.Chain)
            {
                if (IsHeaderAndActive(core, nameof(PlayAny)))
                    core.PlayChain(activeReplay, pausedReplay, activeReplay, pausedReplay, includeWiths);
            }
            // 同时如果不是pool生命周期或者是pool同时处于rent状态时才能Play
            // 因为在core pool中维护的没有记录version，那么同时也包含poolMgr
            // 的元素，所以需要会再判断下这个属性：
            else if (core.nonPoolLifetimeOrRented)
                core.Play(activeReplay, pausedReplay, includeWiths, playFrom);
        }

        static bool IsHeaderAndActive(AniCore core, string method) => core.isHeader && !core.ChainInactive(method);

        internal static void ResumeAny(AniCore core, bool includeWiths)
        {
            if (core.lifetime == Lifetime.Chain)
            {
                // 这里需要加上chain inactive的判断，因为原方法就是这样设置的：
                if (IsSessionHeaderAndActive(core, nameof(ResumeAny)))
                    core.ResumeChain(includeWiths);
            }
            else if (core.nonPoolLifetimeOrRented)
                core.Resume(includeWiths);
        }

        // 这里必然是没有过期的，其他any方法一样，因为就两个使用地方，
        // 一是在Group中，如果过期了，自然没有group了，二是在Loaded中
        // 而loaded时使用的本来就是激活了的对象池元素，这就是没过期的保证：
        internal static void PauseAny(AniCore core, float duration, CondCb until, bool repause, bool includeWiths)
        {
            if (core.lifetime == Lifetime.Chain)
            {
                if (IsSessionHeaderAndActive(core, nameof(PauseAny)))
                    core.PauseChain(duration, until, repause, includeWiths);
            }
            // 然后对于其他类型直接stop即可：
            else if (core.nonPoolLifetimeOrRented)
                core.Pause(duration, until, repause, includeWiths);
        }

        // 停止任意类型，这里只需要判断两种情况，一是chain的，二是其他，
        // 像pool的直接stop即可：
        internal static void StopAny(AniCore core, bool includeWiths)
        {
            if (core.lifetime == Lifetime.Chain)
            {
                if (IsSessionHeaderAndActive(core, nameof(StopAny)))
                {
                    // 必然是：
                    Assert.That(core.runningInChain);
                    core.StopChain(includeWiths);
                }
            }
            // 然后对于其他类型直接stop即可：
            else if (core.nonPoolLifetimeOrRented)
            {
                core.Stop(includeWiths);
            }
        }

        // 所谓dispose any，就是指对于任意生命周期的元素，都可以正确执行Dispose操作：
        // 调用这个方法时需要保证core所属的ani没有过期：
        internal static void DisposeAny(AniCore core, bool includeWiths)
        {
            switch (core.lifetime)
            {
                // 这里直接调用即可，因为内部会判断是否已经dispose过：
                // 同时在mgr的dispose后每个元素的pool mgr引用不会直接清空，
                // 但是在调用单个Ani的release时会清空，所以对于第二个开始的pool
                // 元素，都需要判断null先：
                case Lifetime.Pool: core.poolMgr?.Dispose(); break;
                case Lifetime.Chain:
                    // 注意，我们这里直接调用这个就是少了一个chain active的检查
                    // 意思就是不管是否active，都直接执行dispose，这和遍历时不管
                    // active与否都进行下去是一个道理：
                    // -------------------------------------------------------------
                    // 并且这里没有使用dispose with，因为with元素也会可能打上group，比如
                    // 默认的，那么使用with就会重复dispose，所以不需要：
                    // 这里只需要是header就行了，dispose chain无关是否激活，其余检查已经通过了：
                    if (core.isHeader) core.DisposeChain(includeWiths);
                    break;
                // 这里会包含remove from group的逻辑，但是在set中这里是
                // 可以边遍历边删除的：
                default: core.Dispose(includeWiths); break;
            }
        }

        static bool IsSessionHeaderAndActive(AniCore core, string method) => core.isSessionHeader && !core.ChainInactive(method);
#if UNITY_EDITOR
        static readonly List<(string group, int count)> result = new();

        // Editor Only：获取所有分组名及对应数量。
        internal static List<(string group, int count)> GetAllGroupInfos()
        {
            result.Clear();

            foreach (var pair in groupCoreDict)
                result.Add((pair.Key, pair.Value.curMembers));
            return result;
        }
#endif

#endregion

#region OneByOne

        // ReadOnlySpan 版：切片零分配，for 遍历：
        internal static Group OneByOneImpl(ReadOnlySpan<Ani> anis, float interval, bool tweenSet, bool setGroup)
        {
            CheckInterval(interval);

            string groupName = null;

            if (setGroup) groupName = GetOneByOneGroupName();

            var delayAcc = 0f;

            for (var i = 0; i < anis.Length; i++)
                SetDelayAndPlay(groupName, anis[i], interval, tweenSet, ref delayAcc, i);

            return Get(groupName);
        }

        // List 版：支持 from / to 切片，用索引遍历：
        internal static Group OneByOneImpl(List<Ani> anis, int from, int to, float interval, bool tweenSet, bool setGroup)
        {
            CheckInterval(interval);
            CheckIter(anis);

            Ani.CheckListFromTo(anis.Count, from, ref to, nameof(Anis.OneByOneGroup), null);

            string groupName = null;

            if (setGroup) groupName = GetOneByOneGroupName();

            var delayAcc = 0f;

            // 用局部 index 保证 SetDelayAndPlay 的 index 从 0 开始（不受 from 影响）：
            var index = 0;

            for (var i = from; i <= to; i++)
                SetDelayAndPlay(groupName, anis[i], interval, tweenSet, ref delayAcc, index++);

            return Get(groupName);
        }

        // 合在一起写：
        internal static Group OneByOneImpl<I>(I aniIter, float interval, bool tweenSet, bool setGroup) where I : IEnumerable<Ani>
        {
            CheckInterval(interval);
            CheckIter(aniIter);

            string groupName = null;

            // 只有在需要设置时才设置：
            if (setGroup) groupName = GetOneByOneGroupName();

            // 不要用using var _ = iter，这相当于是一个拷贝，如果是结构体的话：
            // 要用using ver it = iter：
            var i = 0;
            var delayAcc = 0f;

            // 先获得ani：
            foreach (var ani in aniIter)
                SetDelayAndPlay(groupName, ani, interval, tweenSet, ref delayAcc, i++);

            // 最后再Get获得class：
            return Get(groupName);
        }

        static void SetDelayAndPlay(string groupName, Ani ani, float interval, bool tweenSet, ref float delayAcc, int i)
        {
            if (ani.isInvalid)
            {
                Log.Warning($"在调用 {nameof(Anis.OneByOneGroup)} 时传入的 Ani 为 Null 或 已过期，已忽略");
                return;
            }
            // 如果当前ani已经在启动中，我们先warning一下：
#if UNITY_EDITOR
            WarningRunning(ani);
#endif
            // 如果 Interval 是 -1，那么表示在上一个结束后才开始；
            // 如果不为 -1，那么使用它：
            // 当前的等于上一个的：
            var delay = delayAcc;

            if (interval == -1)
            {
                var totDuration = ani.totalDuration;

                if (totDuration == -1)
                    throw Log.NewInvalidOperationException($"当Ani \"{ani.name}\" 的 {nameof(PlayType)} 为 Until 系列或有无限 Loop 时，不支持使用 {nameof(Anis.OneByOneGroup)} 方法");

                delayAcc += totDuration;
            }
            else delayAcc += interval;

            // 强制设置 Delay 以实现 OneByOne：
            // 然后立马启动，所谓 Play，其实也只是添加到调度列表中
            // 等待 Mono 的 Update 调用才会真正启动：
            // 这里调用 ChangeTo 强转改变一下：
            if (tweenSet) ani.TweenSetImpl(true);

            var root = ani.root;

            // 如果是第一个元素，那么加上延迟：
            // 这里只有在下一个元素才会生效：
            if (i == 0) delayAcc += root.delay;
            // 只有非第一个元素设置：
            else root.Delay(delay);

            // 然后在这个通用的位置设置group：
            // 这个判断本身可以不用，因为group内部有== null return的逻辑
            // 但是出于清晰的目的，加上表示外部传一个null时不额外修改原先的
            // group，因为这本来就是从参数group来的anis：
            if (groupName != null) Add(groupName, ani);

            root.Play();
        }

        static void CheckIter<I>(I iter)
        {
            if (iter == null) throw Log.NewArgumentNullException(nameof(iter), $"在调用 {nameof(Anis.OneByOneGroup)} 方法时， {nameof(iter)} 不能为null");
        }

        static void CheckInterval(float interval)
        {
            if (interval < 0 && interval != -1)
                throw Log.NewArgumentOutOfRangeException(nameof(interval), $"在调用  {nameof(Anis.OneByOneGroup)}  时，interval 必须为 -1 或大于等于 0");
        }

        static void WarningRunning(Ani ani)
        {
            if (ani.core.isRunning)
                Log.Warning($"在调用 {nameof(Anis.OneByOneGroup)} 中，Ani \"{ani.name}\" 正在运行，将重新覆盖启动这个Ani。");
        }

        // 生成one by one的组群名：
        static string GetOneByOneGroupName() => $"{InternalPrefix}OneByOne{oneByOneSn++}";

        // 用于生成one by one的group序列号：
        internal static ulong oneByOneSn;

        // seq的组名字：
        static string GetSequenceGroupName() => $"{InternalPrefix}Sequence{sequenceSn++}";

        internal static ulong sequenceSn;

        // seq的组名字：
        static string GetAutoGroupName() => $"{InternalPrefix}Group{groupSn++}";

        internal static ulong groupSn;

        // 再次转发下：
        internal static Dictionary<string, GroupCore> groupCoreDict => Pools.groupCoreDict;

#endregion

#region Sequence

        static Group SequenceImpl<T>(Func<IndexCtx<T>, Ani> factory, T arg, int times, bool setGroup)
        {
            // 如果小于等于0（且不是 -1 表示无限），改为 0：
            if (times <= 0 && times != -1) times = 0;

            CheckFactoryNonNull(factory);

            string groupName = null;

            if (setGroup) groupName = GetSequenceGroupName();

            CreateAniRecurse(factory, arg, times, 0, groupName);

            return Get(groupName); // setGroup = false 时返回 default(Group)
        }

        static void CreateAniRecurse<T>(Func<IndexCtx<T>, Ani> factory, T arg, int times, int index, string group)
        {
            if (times != -1 && index >= times) return;

            var ani = factory(new IndexCtx<T>(default, index, arg));

            if (ani.isNull) return;

            using var _ = ani.RecompileScope();

            // group 为 null 时不归组（SetDelayAndPlay / Group 内部需兼容 null）：
            ani.OnComplete(static c =>
                {
                    var ctx = c.arg;
                    CreateAniRecurse(ctx.factory, ctx.arg, ctx.times, ctx.index + 1, ctx.group);
                }, new SeqCtx<T>(factory, arg, times, index, group))
                .CfgIf(group != null, static c => c.ani.Group(c.arg), group);
        }

        static void CheckFactoryNonNull(object factory)
        {
            if (factory == null) throw Log.NewArgumentNullException(nameof(factory), $"在调用 {nameof(Group)}.{nameof(Sequence)} 时，参数 {nameof(factory)} 不能为null");
        }

        // Sequence 递归上下文（泛型版，times = -1 表示无限）：
        struct SeqCtx<T>
        {
            internal readonly Func<IndexCtx<T>, Ani> factory;
            internal readonly T arg;
            internal readonly int times;
            internal readonly int index;
            internal readonly string group;

            internal SeqCtx(Func<IndexCtx<T>, Ani> factory, T arg, int times, int index, string group)
            {
                this.factory = factory;
                this.arg = arg;
                this.times = times;
                this.index = index;
                this.group = group;
            }
        }

#endregion
    }

#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    sealed partial class AniCoreComparer : IEqualityComparer<Ani>
    {
#if UNITY_7000_0_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        // 使用的core的comparer:
        internal static readonly AniCoreComparer ins = new();

        public bool Equals(Ani x, Ani y) => x.core == y.core;

        public int GetHashCode(Ani obj) => obj.core?.GetHashCode() ?? 0;
    }
}