using System;
using UnityEngine;

namespace EasyAniLib
{
    // 常规控制：
    partial struct Ani
    {
#region 常规控制区：

#region Play

        Ani PlayImpl(Restart restart, bool includeWiths)
        {
            var (activeReplay, pausedReplay) = GetStartBools(restart);

            // 这里也只能传aniVersion，因为可能当前是Busy的，那么将来这个aniVersion
            // 就可能过期了：
            core.Play(activeReplay, pausedReplay, includeWiths);
            // 这里play这种控制是不写set other的，因为正常要配置也要写在
            // play前，不然可能会不生效，哪怕是raw的：
            return this;
        }

        // 基本给需要立即执行的Tween或可以重复设置的Ani情况使用的，
        // 所以叫TweenLike：
        internal Ani PlayTweenLike()
        {
            core.Play(true, true, true);
            return this;
        }

        internal static (bool activeReplay, bool pausedReplay) GetStartBools(Restart restart)
        {
            return restart switch
            {
                Restart.Always => (true, true),
                Restart.IfActive => (true, false),
                Restart.IfPaused => (false, true),
                Restart.Never => (false, false),
                _ => (true, true)
            };
        }

        Ani PlayForeOrBackImpl(Restart restart, bool backward, bool includeWiths)
        {
            // 先set，再play即可，注意这是整体set：
            BackwardStages(backward);

            // 同时我们在需要时启用with的设置：
            if (includeWiths) WithsBackwards(backward);

            var (activeReplay, pausedReplay) = GetStartBools(restart);

            core.Play(activeReplay, pausedReplay, includeWiths);
            return this;
        }

        void WithsBackwards(bool backward)
        {
            if (!core.withActive) return;

            // 然后直接调用这个，因为支持递归：
            core.ForEachWith(static c => c.ani.BackwardStages(c.arg),
                backward, true, false, true, "PlayForeOrBack");
        }

        // 专给内部直接转换Tween用：
        internal Ani DoRaw()
        {
            TweenSetRaw(true);
            return PlayTweenLike();
        }

#endregion

#region Pause

        Ani TogglePauseImpl(bool includeWiths)
        {
            switch (core.coreState)
            {
                case CoreState.First:
                case CoreState.Delaying:
                case CoreState.Playing:
                    // 因为必然不会在pause状态下repause，所以直接false repause也行：
                    core.Pause(-1, default, false, includeWiths);
                    break;
                // 如果是paused，那么必然是resume，也只有可能在paused下才能resume：
                // 那在这个状态下本来是支持repause的，但是由于和resume冲突了，当然
                // 优先resume：
                case CoreState.Paused:
                    core.Resume(includeWiths);
                    break;
                // 在其它状态下直接return：
                default:
                    Log.Warning($"Ani \"{name}\" 在 {nameof(AniCore)} 的当前状态 {core.state} 下调用 {nameof(TogglePause)} 无效，已忽略");
                    break;
            }

            return this;
        }

        Ani PauseImpl(float duration, CondCb until, bool repause, bool includeWiths)
        {
            if (CheckPauseArgs(duration, until, nameof(Pause))) return this;

            core.Pause(duration, until, repause, includeWiths);
            return this;
        }

        // 用于在pause carrier时：
        internal void SafePauseInternal(float duration, CondCb until, bool repause, bool includeWiths)
        {
            if (isInvalid) return;

            PauseImpl(duration, until, repause, includeWiths);
        }

#endregion

#region Resume

        Ani ResumeImpl(bool includeWiths)
        {
            core.Resume(includeWiths);
            return this;
        }

#endregion

#region Stop

        Ani StopImpl(bool includeWiths)
        {
            core.Stop(includeWiths);
            return this;
        }

#endregion

#region Rewind

        Ani RewindImpl(bool pause, bool includeWiths)
        {
            core.Rewind(pause, includeWiths);
            return this;
        }

#endregion

#region Complete

        Ani CompleteImpl(bool hideGo, bool includeWiths)
        {
            core.Complete(hideGo, includeWiths);
            return this;
        }

#endregion

#region Dispose

        void DisposeWithsImpl(bool includeWiths)
        {
            if (CheckRunningInChain(nameof(includeWiths))) return;

            core.includeWiths(includeWiths);
        }

        internal Ani LoopCtrlImpl(int begin, int end, int rounds) => isChain ? ChainLoopAndSet(begin, end, rounds) : LoopAndSet(begin, end, rounds);

        internal Ani ClearCLoopCtrlImpl() => isChain ? ClearCLoopAndSet() : ClearLoopAndSet();

        internal Ani BreakCtrlImpl(string id, bool @break, bool once) => isChain ? BreakCLoopAndSet(ToCLoopIdx(id, nameof(BreakCtrl)), @break, once) : BreakAndSet(ToLoopIdx(id, nameof(BreakCtrl)), @break, once);

        internal Ani UntilCtrlImpl<U>(AniCond<U> until, U arg, string id, float timeout) => isChain ? CLoopUntilAndSet(CondCb.From(until, arg, nameof(UntilCtrl)), ToCLoopIdx(id, nameof(UntilCtrl)), timeout) : UntilAndSet(CondCb.From(until, arg, nameof(UntilCtrl)), id, timeout);

        internal Ani UntilCtrlImpl(AniCond until, string id, float timeout, object arg) => isChain ? CLoopUntilAndSet(CondCb.From(until, arg, nameof(UntilCtrl)), ToCLoopIdx(id, nameof(UntilCtrl)), timeout) : UntilAndSet(CondCb.From(until, arg, nameof(UntilCtrl)), id, timeout);

        internal Ani ClearLoopUntilCtrlImpl(string id) => isChain ? CLoopUntilAndSet(default, ToCLoopIdx(id, nameof(ClearLoopUntilCtrl)), -1) : LoopUntilAndSet(default, ToLoopIdx(id, nameof(ClearLoopUntilCtrl)), -1);

        // 自动选择是普通complete还是chain的：
        internal Ani OnCompleteCtrl(AniAction cb, object arg) => isChain ? OnChainComplete(cb, arg) : OnComplete(cb, arg);

        internal Ani OnEndCtrl(AniAction cb, object arg) => isChain ? OnChainEnd(cb, arg) : OnEnd(cb, arg);

        static void PlayGroupCb(AniCtx c)
        {
            var ctx = (Ctx)c.arg;
            var (group, restart, includeWiths) = (ctx.g1, (Restart)ctx.bt1, ctx.b1);

            // 最后再play即可：
            group.PlayCtrl(restart, includeWiths);
        }

        Group ThenGroup(Group group, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            ThanAniOrGroup(default, group, relative, useProgress, restart, includeWiths);
            return group;
        }

        // 这是基于普通 Ani 或 Chain 的 Then 实现：
        Ani ThenAni(Ani ani, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            ThanAniOrGroup(ani, default, relative, useProgress, restart, includeWiths);
            return ani;
        }

        void ThanAniOrGroup(Ani ani, Group group, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            if (relative == -1) ThenComplete(ani, group, restart, includeWiths);
            else ThenProgress(ani, group, relative, useProgress, restart, includeWiths);
        }

        // 对于ani或chain的进度then实现：
        void ThenProgress(Ani ani, Group group, float relative, bool useProgress, Restart restart, bool includeWiths)
        {
            var ctx = SpawnAniOrGroupCtx(ani, group, restart, includeWiths, this);

            // 这里不是挨个执行，那么我们先判断是否是chain，对于普通ani是否使用
            // progress都是一样的用进度算，因为它没有所谓的complete ratio：
            if (isChain)
            {
                // 现在是说当前 chain 一直等待对应的进度时启动下一个ani：
                WaitChainRatioOrProgress(relative, GetPlayCb(ani), ctx, useProgress);

                // 这里需要单独调用，因为上面返回的是tick的ani：
                SetReturnCtx(ctx);
            }
            else
            {
                // 这里设置：
                ctx.F1(relative);

                // 这里直接用on playing once，而不用on at progress，省去一次on return的事件alloc
                // 开销：
                OnPlayingOnce(c => c.ani.totalProgress >= ((Ctx)c.arg).f1,
                    // 这里参数都是ctx：
                    GetPlayCb(ani), ctx, ctx).SetReturnCtx(ctx);
            }
        }

        static AniAction GetPlayCb(Ani ani) => ani.isDefault ? PlayGroupCb : PlayAniCb;

        // 最后的self用于传入debug：
        internal static Ctx SpawnAniOrGroupCtx(Ani ani, Group group, Restart restart, bool includeWiths, Ctrl self)
        {
            var ctx = Ctx.Spawn(self).Bt1((byte)restart).B1(includeWiths);

            // 这里我们判断下，看是ani还是group，如果不是ani必定是group：
            if (!ani.isDefault) ctx.A1(ani);
            else ctx.G1(group);

            return ctx;
        }

        // 这里也是和Ctrl一样，直接在complete事件中调用对应方法即可：
        static void PlayAniCb(AniCtx c)
        {
            var ctx = (Ctx)c.arg;
            // 把参数解出来：
            var (ani, restart, includeWiths) = (ctx.a1, (Restart)ctx.bt1, ctx.b1);

            // 最后再play即可：
            ani.PlayCtrl(restart, includeWiths);
        }

        void ThenComplete(Ani ani, Group group, Restart restart, bool includeWiths)
        {
            var ctx = SpawnAniOrGroupCtx(ani, group, restart, includeWiths, this);

            // 这里注意需要区分下chain：
            OnCompleteCtrl(GetPlayCb(ani), ctx).SetReturnCtx(ctx);
        }

        // 所谓hide expired ，就是关闭当出现过期时的提示，常用于SafeKill SafeStop一类
        // 的API：
        void DisposeImpl(bool includeWiths)
        {
            // 当句柄过期后自然不能调用别人的Dispose：
            // ------------------------------------------------
            /* 下面的两个判断提前做是因为Dispose成功后立马就是version++
             * 所以不会出现发送时不是Chain或Pool，再真正实现时变成Chain或Pool
             * 的情况：
             */
            // 如果是pool，我们直接走stop的逻辑，因为pool的元素没法
            // 单独dispose掉，正常是要归还到大池子，但这没有意义，
            // 如果需要删除专有池，那么请使用PoolMgr的dispose：
            // ---------------------------------------------------
            // 对于Chain的生命周期，我们不支持单个元素的Dispose：
            if (CheckPoolLifetime(includeWiths)
                || WarningNoSupportChainLifetime(nameof(Dispose), nameof(DisposeChain))) return;

            core.Dispose(includeWiths);
        }

#endregion

#region ICtrl

        internal Ani ForEachCtrlAndSet<T>(AniAction<T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;

            // 直接给到这个实现即可：
            core.ForEachWith(cb, arg, true, true, excludeContainer, nameof(ForEachCtrl));
            return SetLastMethodNone();
        }

        internal Ani ForEachFlatCtrlAndSet<T>(AniAction<T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;

            // 直接给到这个实现即可：
            core.ForEachWithFlat(cb, arg, true, true, excludeContainer, nameof(ForEachFlatCtrl));
            return SetLastMethodNone();
        }

        internal Ani ForEachCtrlCtrlAndSet<T>(TypeAction<Ctrl, T> cb, T arg, bool excludeContainer)
        {
            if (cb == null) return this;

            // 直接给到这个实现即可：
            core.ForEachWithCtrl(cb, arg, true, true, excludeContainer, nameof(ForEachCtrlCtrl));
            return SetLastMethodNone();
        }

        internal Ani BackwardAllCtrlAndSet(bool backward, bool includeWiths)
        {
            // 直接这个实现即可：
            core.ForEachWithFlat(static c => c.ani.backwardAll = c.arg,
                backward, true, true, true, nameof(BackwardAllCtrl), includeWiths);

            return SetLastMethodNone();
        }

        internal Ani SpeedCtrlAndSet(float speed, bool includeWiths)
        {
            // 直接这个实现即可：
            core.ForEachWithFlat(static c => c.ani.speed = c.arg,
                speed, true, true, true, nameof(SpeedCtrl), includeWiths);

            return SetLastMethodNone();
        }

        Ani DelayCtrlAndSet(float delay, bool scaleWithSpeed, bool includeWiths)
        {
            // 这里不管是不是chain，都是设置当前元素的delay，然后下面再区分：
            DelayAndSet(0, delay, scaleWithSpeed);

            if (includeWiths)
            {
                if (isChain)
                    foreach (var node in core.ChainNodes())
                        ForEachWithDelay(node, delay, scaleWithSpeed);
                else
                    ForEachWithDelay(core, delay, scaleWithSpeed);
            }

            return SetLastMethodNone();
        }

        // 对每个with设置delay：
        static void ForEachWithDelay(AniCore core, float delay, bool scaleWithSpeed)
        {
            // 这里要用ctrl，因为要对group单独设置：
            core.ForEachWithCtrl(static c =>
                {
                    var ctrl = c.type;

                    switch (ctrl.type)
                    {
                        // 如果是ani，应该用delay ctrl，这样兼容chain：
                        case CtrlType.Ani: ctrl.ani.DelayCtrl(c.arg.delay, c.arg.scaleWithSpeed); break;
                        // group有自己的delay，所以用这个：
                        case CtrlType.Group: ctrl.group.Delay(c.arg.delay); break;
#if UNITY_EDITOR
                        default: throw new ArgumentOutOfRangeException();
#endif
                    }
                },
                (delay, scaleWithSpeed), true, false, true, nameof(DelayCtrl));
        }

        internal Ani PauseCtrlImpl(float duration, CondCb until, bool repause, bool includeWiths)
        {
            Assert.That(!isExpired); // 先假定下这里一定没有过期
            return isChain ? PauseChainImpl(duration, until, repause, includeWiths) : PauseImpl(duration, until, repause, includeWiths);
        }

#endregion

#endregion

        // 流程控制：

#region 流程控制区：

#region Duration

        // 这里的raw已经不存在了，但是还是要区分下用法，怎么限制，通过上层接口限制：
        Ani DurationImpl(StageRef stageRef, float time)
        {
            CheckTimeValid(time, nameof(Duration));
            var stage = ToStage(stageRef, nameof(Duration));

            // 都要设置：
            stage.ConvertPlayTypeByDuration(time, nameof(Duration));

            // 这里别忘了，因为重新set了duration
            core.MarkTotalDurationDirty();
            return this;
        }

        internal void CheckTimeValid(float time, string method)
        {
            if (time <= 0) throw Log.NewArgumentOutOfRangeException(nameof(time), $"Ani \"{name}\" 在调用 {method} 时，{nameof(time)} 不能小于等于0：{time}");
        }

#endregion

#region Delay

        Ani ClearDelayImpl(StageRef stage)
        {
            ToStage(stage, nameof(ClearDelay)).delay = global::Stage.EmptyDelay;
            return this;
        }

        Ani DelayProgressAndSet(float progress)
        {
            core.curDelayProgress = Mathf.Clamp01(progress);
            return SetLastMethodNone();
        }

        Ani DelayAndSet(StageRef stage, float delay, bool scaleWithSpeed)
        {
            CheckDelayValid(ref delay, nameof(Delay));
            DelayImpl(ToStage(stage, nameof(Delay)), delay, scaleWithSpeed);

            return SetLastMethodNone();
        }

        // 最底层的set delay，给Carrier或什么地方使用：
        internal static void DelayImpl(Stage stage, float delay, bool scaleWithSpeed = true) => stage.config.SetDelay(delay, scaleWithSpeed);

#endregion

#region Speed

        Ani StageSpeedAndSet(StageRef stage, float speed)
        {
#if UNITY_EDITOR
            WarningSpeedNegative(speed, nameof(StageSpeed));
#endif
            ToStage(stage, nameof(StageSpeed)).SetStageSpeed(speed);

            return SetLastMethodNone();
        }

        Ani SpeedAndSet(float speed)
        {
#if UNITY_EDITOR
            WarningSpeedNegative(speed, nameof(Speed));
#endif

            core.SetSpeed(speed);
            return SetLastMethodNone();
        }

        void WarningSpeedNegative(float speed, string method)
        {
            if (speed < 0)
                Log.Warning($"Ani \"{name}\" 在设置 {method} 时传入负数，进度会反向累加，而 Progress 被限制在 0~1，可能停在起点不动。建议在运行到中途后再切换为负数或使用 {nameof(Backwards)} 系列方法切换反向");
        }

#endregion

#region Fps

        Ani StepAllAndSet(float interval, bool updateLast)
        {
            NormalizeStep(ref interval);

            // 遍历一遍即可：
            foreach (var stage in core)
                StepImpl(stage, interval, updateLast);

            return SetLastMethodNone();
        }

        // stepT是否是
        Ani StepAndSet(float interval, StageRef stage, bool updateLast)
        {
            NormalizeStep(ref interval);

            StepImpl(ToStage(stage, nameof(Step)), interval, updateLast);
            return SetLastMethodNone();
        }

        internal void NormalizeStep(ref float step)
        {
#if UNITY_EDITOR
            // 这里改成warning，然后下面会再次设置为0
            CheckStep(step);
#endif

            // 这里是为了如果使用until类型的StepT时获得duration为-1，
            // 那么再乘以step的进度值就会小于0，所以直接覆盖为0：
            if (step < 0) step = 0;
        }

        internal static void StepImpl(Stage stage, float step, bool updateLast)
        {
#if UNITY_EDITOR
            WarnStageRunUntil(stage);
#endif

            stage.stepState.SetStep(step, updateLast);
        }

        static void WarnStageRunUntil(Stage stage)
        {
            // 同样的，因为需要设置进度步长，那么until没有，所以不行
            // 注意可以通过raw方法修改非until的到until的，那么此时这个设置不改也
            // 没事，因为本质是不走那个逻辑
            if (stage.runUntil)
                Log.Warning($"在调用  {nameof(Step)}  系列方法时，指定阶段的 {nameof(PlayType)} 是Until系列时设置 {nameof(Step)} 将不会生效，除非后续修改Until为非Until {nameof(PlayType)} ");
        }

        void CheckStep(float secs)
        {
            if (secs < 0)
                Log.Warning($"Ani \"{name}\" 在调用 {nameof(Step)} 时的参数 {nameof(secs)} 小于0，将重置为0");
        }

#endregion

#region Progress

        Ani ProgressAndSet(float progress, StageRef stageRef)
        {
            var stage = ToStage(stageRef, nameof(Progress));

#if UNITY_EDITOR
            WarnUntilSetProgress(stage);
#endif

            stage.SetProgress(progress, true);
            return SetLastMethodNone();
        }

        static void WarnUntilSetProgress(Stage stage)
        {
            if (stage.runUntil)
                Log.Warning($"{nameof(PlayType)} 为Until系列类型时设置  {nameof(Progress)}  无法生效，除非重新调用 {nameof(Duration)} 设置回来");
        }

#endregion

#region Fore & Back StartOrCompleteProgress

        Ani ForeOrBackStartProgressAndSet(StageRef stageRef, float progress, bool once, bool back)
        {
            var stage = ToStage(stageRef, "ForeOrBackProgress");

            if (back) stage.SetBackStartProgress(progress, once);
            else stage.SetForeStartProgress(progress, once);

            return SetLastMethodNone();
        }

        Ani ForeOrBackCompleteProgressAndSet(StageRef stageRef, float progress, bool once, bool back)
        {
            var stage = ToStage(stageRef, "ForeOrBackCompleteProgress");

            if (back) stage.SetBackCompleteProgress(progress, once);
            else stage.SetForeCompleteProgress(progress, once);

            return SetLastMethodNone();
        }

        Ani ForeProgressAndSet(float start, float complete, StageRef stageRef, bool once)
        {
            var stage = ToStage(stageRef, nameof(ForeProgress));

            stage.SetForeStartProgress(start, once);
            stage.SetForeCompleteProgress(complete, once);

            return SetLastMethodNone();
        }

        Ani BackProgressAndSet(float start, float complete, StageRef stageRef, bool once)
        {
            var stage = ToStage(stageRef, nameof(BackProgress));

            stage.SetBackStartProgress(start, once);
            stage.SetBackCompleteProgress(complete, once);

            return SetLastMethodNone();
        }

        Ani SymmetricProgressAndSet(float foreStart, float foreComplete, StageRef stageRef, bool once, string method)
        {
            var stage = ToStage(stageRef, method);

            // 同时设定4个：
            stage.SetForeStartProgress(foreStart, once);
            stage.SetForeCompleteProgress(foreComplete, once);

            stage.SetBackStartProgress(foreComplete, once);
            stage.SetBackCompleteProgress(foreStart, once);

            return SetLastMethodNone();
        }

#endregion

#region Goto

        Ani GotoImpl(StageRef stageRef, float targetOrOffset, bool offset)
        {
            var stage = ToStage(stageRef, nameof(Goto));

            // 如果是until，那么不支持Seek：
            // 而且until的也添加不进tween，所以本身也无效：
            if (stage.runUntil)
            {
                Log.Warning($"{nameof(PlayType)} 为 Until 系列类型时，不支持使用 {nameof(Goto)} ，已忽略");
                return this;
            }

            // 直接调用stage的goto即可：
            // 其实run until运行goto也没问题，不就是
            // set progress 0同时更新tweens，那么是until
            // 的必然没有tweens可更新：
            stage.Goto(offset ? stage.progress + targetOrOffset : targetOrOffset);

            return this;
        }

#endregion

#region Skip

        Ani SkipAndSet(StageRef stageRef, SkipMode mode)
        {
            // 如果为-1，那么说明是当前绑定阶段：
            var stage = ToStage(stageRef, nameof(Skip));

            SkipImpl(stage, mode);
            return SetLastMethodNone();
        }

        internal static void SkipImpl(Stage stage, SkipMode mode)
        {
            (stage.skipDelay, stage.skipPlay) = mode switch
            {
                SkipMode.Both => (true, true),
                SkipMode.Delay => (true, false),
                SkipMode.Play => (false, true),
                // 只剩下None，这里必然只有一种可能，所以可以这么写：
                _ => (false, false)
            };
        }

#endregion

#region Backward

        Ani ToggleBackwardAndSet(StageRef stageRef)
        {
            var stage = ToStage(stageRef, nameof(Backwards));

            stage.backward = !stage.backward;
            return SetLastMethodNone();
        }

        void BackwardStages(bool backward)
        {
            foreach (var stage in core)
                stage.backward = backward;
        }

        Ani ToggleBackwardStagesAndSet()
        {
            foreach (var stage in core)
                stage.backward = !stage.backward;

            return SetLastMethodNone();
        }

        Ani BackwardAllAndSet(bool backward)
        {
            BackwardStages(backward);
            return SetLastMethodNone();
        }

        Ani BackwardAndSet(StageRef stageRef, bool backward)
        {
            var stage = ToStage(stageRef, nameof(Backwards));

            stage.backward = backward;
            return SetLastMethodNone();
        }

#endregion

#region Ignore

        Ani SelectAndSet(StageRef stage, TweenRef tween)
        {
            // 先设置其他全是 false（即全部 ignore = true）：
            SetIgnoreEachTween(stage, true, nameof(Select));
            // 再把需要的设置为 false（即 ignore = false，启用）：
            ToTween(stage, tween, nameof(Ignore)).ignore = false;

            return SetLastMethodNone();
        }

        Ani IgnoreAllAndSet(StageRef stageRef, bool ignore)
        {
            // 对每个tween ignore即可：
            SetIgnoreEachTween(stageRef, ignore, nameof(ignoreAll));

            return SetLastMethodNone();
        }

        void SetIgnoreEachTween(StageRef stageRef, bool ignore, string method)
        {
            foreach (ref var tween in ToStage(stageRef, method))
                tween.ignore = ignore;
        }

        // 这里没有支持选择stage idx和tween idx同时存在，因为外面用ref的话，不能保证这个
        // tweenIdx从ref的id来的stage和stage idx是同一个stage，所以干脆只支持当前阶段的
        // 指定 tween 下标：
        Ani IgnoreAndSet(StageRef stage, TweenRef tween, bool ignore)
        {
            ToTween(stage, tween, nameof(Ignore)).ignore = ignore;
            return SetLastMethodNone();
        }

#endregion

#region Offset

        Ani OffsetAndSet(float offset, StageRef stage, TweenRef tween)
        {
            ToTween(stage, tween, nameof(Offset)).offset = offset;
            return SetLastMethodNone();
        }

#endregion

#region PlayAnim

        Ani PlayAnimImpl(float t)
        {
            if (!_Stage().PlayAnim(t))
                Log.Warning($"Ani \"{name}\" 调用 {nameof(PlayAnim)} 播放动画失败，请检查 {nameof(PlayType)} 是否可以播放动画");

            return this;
        }

#endregion

#region UpdateTweens

        Ani UpdateTweensAndSet(StageRef stageRef)
        {
            ToStage(stageRef, nameof(UpdateTweens)).UpdateTweensOnceInAnyState();
            return SetLastMethodNone();
        }

        Ani UpdateTweensAllAndSet()
        {
            // 如果是初始状态，那么先初始化一下：
            core.InitUpdateTweens();

            // 然后对当前每个阶段进行一次更新：
            foreach (var stage in core)
                stage.UpdateTweensOnceManually();

            return SetLastMethodNone();
        }

#endregion

#region Loop

        internal Ani LoopAndSet(int begin, int end, int rounds)
        {
            // 这里需要加一个guard，就是在已经启动同时没有use loop下
            // 直接返回，因为这意味着使用的linear，在这种情况下添加loop
            // 逻辑是错乱的，如果要实现，得牺牲很多，没必要，所以return：
            // 这里就是说只要是使用的loop，那么随时可以loop raw；或者是在
            // 线性的非running时添加：
            // 这里可以允许Ready状态：
            if (core.isRunning && core.useLinear)
            {
                Log.Warning($"Ani \"{name}\" 正在运行且处于线性模式，无法设置 {nameof(Loop)}，已忽略。");
                return this;
            }

            NormalizeAndCheckLoopArgs(ref begin, ref end, rounds, 0, stageCount, nameof(Loop));

            core.loopData.AddLoop(begin, end, rounds);
            core.MarkTotalDurationDirty(); // 这个别忘了

            return SetLastMethodType(MethodType.Loop);
        }

        Ani ClearLoopAndSet()
        {
            // 检查下是否正在运行：
            // 这里可以注掉，因为实际上应该是没问题的，就是可以在运行时
            // 清除，因为Linear和Loop刚好共用Linear的当前下标和当前阶段
            // 所以只要清除必要的设置比如useLoop，那么刚好可以随时接上
            // 下一个阶段：
            // if (aniCore.isRunning)
            // {
            // Log.Warning($"当Ani  {aniCore.name}  正在运行时不能使用 {nameof(ClearLoop)} ，已忽略");
            // return this;
            // }

            // 直接reset即可：
            core.loopData.Reset();
            return SetLastMethodNone();
        }

        // from就是区间开始：
        void NormalizeAndCheckLoopArgs(ref int begin, ref int end, int rounds, int from, int total, string loopName)
        {
            begin = begin == -1 ? total - 1 : begin;
            end = end == -1 ? total - 1 : end;

            // 假定至少有一个stage
            // 注意这里round也不能等于0，和duration不能为0同理，
            // 因为可能为了这个极少数情况，后面逻辑得大改，也非常不好实现：
            // 先检查三元数：
            if (begin < from || end < begin || end >= total)
                throw Log.NewIndexOutOfRangeException($"在对Ani [{name}] 添加 {loopName} 时参数超出范围，必须在[ {from} ~ {total - 1} ](总元素区间范围内)之间同时 {nameof(end)} 不能大于 {nameof(begin)} ,请检查！");

            // 再检查rounds：
            if (rounds <= 0 && rounds != -1)
                throw Log.NewIndexOutOfRangeException($"在对Ani [{name}] 添加 {loopName} 时 {nameof(rounds)} 超出范围，必须是大于等于1的正整数，请检查！");
        }

#endregion

#region LoopMode

        static (bool oddRev, bool evenRev) GetLoopModeRev(LoopType type)
        {
            return type switch
            {
                LoopType.Forward => (false, false),
                LoopType.Backward => (true, true),
                LoopType.Rewind => (false, true),
                LoopType.RewindRev => (true, false),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        Ani ToggleLoopModeAndSet(int loopIdx)
        {
            core.CheckOneOfTwoLoopsEmpty(loopCount, nameof(ToggleLoopMode));

            // 我们先获得对应的loop，反向两个bool值即可：
            ref var loop = ref core.loops[loopIdx];

            core.loopData.SetLoopMode(loopIdx, !loop.oddRev, !loop.evenRev, core);

            return SetLastMethodNone();
        }

        Ani LoopModeAndSet(int loopIdx, LoopType type)
        {
            // 这里都要检查是否为空，因为用户也可能在启动后再调用所谓非raw的，
            // 那么如果一开始没有设置，这里就为空loop，所以需要检查：
            core.CheckOneOfTwoLoopsEmpty(loopCount, nameof(LoopMode));

            LoopModeImpl(core, loopIdx, type);

            return SetLastMethodNone();
        }

        internal static void LoopModeImpl(AniCore core, int loopIdx, LoopType type)
        {
            var (oddRev, evenRev) = GetLoopModeRev(type);

            core.loopData.SetLoopMode(loopIdx, oddRev, evenRev, core);
        }

#endregion

#region Break

        Ani BreakAndSet(int loopIdx, bool @break, bool once)
        {
            // 这里只有在非raw同时id为null才检查是否跟在Loop()后面
            // 因为这就是表示跟在某个loop后面设置跳出：
            // if (methodChain) aniCore.CheckFollowOneOfTwoLoops(MethodType.Loop, nameof(Break));
            core.CheckOneOfTwoLoopsEmpty(loopCount, nameof(Break));
            // 规范下：
            loopIdx = loopIdx == -1 ? loopCount - 1 : loopIdx;
            // 单个core可以这么设置，实际这里内部也是在设置一个静态loops + 动态的cur Loop
            // 只是都封装到了LoopSession中，但是像Chain Loop的break不要这么设置，需要单独
            // 搞一个方法设置更清楚：
            core.loopSession.SetBreak(loopIdx, @break, once, core);
            return SetLastMethodNone();
        }

#endregion

#region Until

        // id为三种公用一个参数：
        Ani UntilAndSet(CondCb until, string id, float timeout)
        {
            CheckUntilTimeout(timeout);

            // 这里我们首先需要检查属于哪个：
            switch (core.lastMethodType)
            {
                case MethodType.Stage:
                    StageUntilRaw(ToStage(id, nameof(Until)), until, timeout);
                    break;
                case MethodType.Loop:
                    core.loopSession.SetUntil(ToLoopIdx(id, nameof(Until)), until, timeout, core);
                    break;
                case MethodType.ChainLoop:
                    core.SetUntilCLoop(ToCLoopIdx(id, nameof(Until)), until, timeout);
                    break;
                default: throw Log.NewInvalidOperationException($"Ani \"{name}\" 的 {nameof(Until)} 方法仅支持跟在 {nameof(Stage)} 、 {nameof(Loop)} 或 {nameof(ChainLoop)} 后面，请检查");
            }

            return this;
        }

        void CheckUntilTimeout(float timeout)
        {
            if (timeout != -1 && timeout < 0)
                throw Log.NewArgumentOutOfRangeException(nameof(timeout), $"Ani \"{name}\" 在设置 {nameof(Until)} 时 {nameof(timeout)} 不能在非 -1 时小于 0");
        }

        Ani StageUntilImpl(CondCb until, StageRef stage, float timeout)
        {
            CheckUntilTimeout(timeout);

            StageUntilRaw(ToStage(stage, nameof(StageUntil)), until, timeout);
            return this;
        }

        void StageUntilRaw(Stage stage, CondCb until, float timeout)
        {
            switch (stage.playType)
            {
                case PlayType.DefaultAni:
                case PlayType.DefaultUntil:
#if UNITY_EDITOR
                    if (stage.playType == PlayType.DefaultAni)
                        Log.Info($"Ani \"{name}\" 正在从 {PlayType.DefaultAni} 的 {nameof(PlayType)} 切换到 {PlayType.DefaultUntil}");
#endif
                    stage.SetDefaultUntil(until, timeout);
                    break;
                case PlayType.AnimNameUntil:
                case PlayType.AnimName:
#if UNITY_EDITOR
                    if (stage.playType == PlayType.AnimName)
                        Log.Info($"Ani \"{name}\" 正在从 {PlayType.AnimName} 的 {nameof(PlayType)} 切换到 {PlayType.AnimName}");
#endif
                    stage.SetAniUntil(until, timeout);
                    break;
                default: throw Log.NewInvalidOperationException($"Ani \"{name}\" 当前 {nameof(PlayType)} ：{stage.playType} 不支持设置Until");
            }

#if UNITY_EDITOR
            // 这里给一个提示，你可以在原来有tween的基础上修改until，但是这个阶段上的tweens就不会再更新了：
            if (core.isRunning) Log.Warning($"Ani \"{name}\" 在设置 {nameof(StageUntil)} 后，这个阶段上的Tweens将就不会再更新");
#endif
        }

        Ani LoopUntilAndSet(CondCb until, int loopIdx, float timeout)
        {
            CheckUntilTimeout(timeout);
            core.CheckOneOfTwoLoopsEmpty(loopCount, nameof(LoopUntil));

            core.loopSession.SetUntil(loopIdx, until, timeout, core);
            return this;
        }

        Ani CLoopUntilAndSet(CondCb until, int cloopIdx, float timeout)
        {
            CheckUntilTimeout(timeout);

            // 常规检查下面两项：
            if (CheckNotChainLifetime(nameof(CLoopUntil))) return this;

            core.CheckOneOfTwoLoopsEmpty(chainLoopCount, nameof(CLoopUntil));

            core.SetUntilCLoop(cloopIdx, until, timeout);
            return this;
        }

#endregion

#endregion
    }
}