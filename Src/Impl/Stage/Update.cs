using System;
using EasyAniLib;
using UnityEngine;

partial class Stage
{
#region StartPlay

    // 从头开始播放
    internal bool StartPlay()
    {
        // 还是应该在这里设置go，因为只有当前阶段需要播放，
        // 才需要显示go，如果整个都跳过，那么自然就自动的不显示
        // go，这是合理的，而delay时无关播不播放：
        core.TryShowGo();
        SetPlayAndPlayAnim();

        // 注意这里只有在不是until才更新：
        if (!runUntil)
        {
            // 然后我们在这里更新下：
            UpdateTweensOnce(true);
        }

        OnStartPlayEnd();
        return false;
    }

    void SetPlayAndPlayAnim()
    {
        stepState.ResetOnStageReady();
        playData.ResetOnStageReady();

        // 每次播放前同步下
        SyncAnimatorSpeed();

        InitStartProgress();
        PlayAnim(progress);
        // 最后再变成Playing：
        state.stageState = StageState.Playing;
    }

    // 我们需要设置起始进度和播放进度：
    void InitStartProgress()
    {
        // 这里是属于start play范围，所以能到这里的要不就是
        // Ready要不就是Delaying，而Paused不是重新播放，而是
        // Resume：
        Assert.That(stageState is StageState.Ready or StageState.Delaying, $"{stageState} ");

        // fast path：
        // 如果是until，那么进度还是为0，同时不需要播放动画：
        if (runUntil)
        {
            // 这里为0是因为可能在until切换到Duration()
            // 那么因为没有去重置进度，所以这里用0才是正确的：
            // 那么使用until 进度为0逻辑上好像是正确的：
            progress = 0;
            return;
        }

        SetStartProgress();
    }

    // 同时把需要动画的duration设置下：
    void SetStartProgress()
    {
        // 对于toggle backward，实际上是没问题的，因为如果是play中，
        // 那么基于当前的进度加或减；而在开头时，一定有一个选项，然后
        // 根据设置设置对应的值，如果没有则为默认值即可：
        if (backward) SetBackProgress();
        else SetForeProgress();

        // 第一次播放时设置下snap，不管用不用，直接赋值
        // 因为多加一个useInterval判断反而可能会分支预测失败更慢：
        // 就是说不用也set，一般比一个判断快：
        stepState.snapProgress = progress;
    }

    void SetBackProgress()
    {
        progress = backStartProgress;

        // 这里只有在不等于同时set once时需要重置下，如果等于1，即默认值
        // 那么每次都是1就行了，相当于没有设置这个起始进度；如果set 永久
        // 那么也不用更改，因为这是用户的意思：
        if (backStartProgress != 1 && backStartOnce)
            backStartProgress = 1;

        if (AnyStartProgressTrigger)
        {
            // 设置另一个为初始进度0，因为这边已经触发了：
            foreStartProgress = 0;
            // 同时设置flag为false：
            AnyStartProgressTrigger = false;
            // 当设置了both后，必然这里也是为once，因为目前只有在Progress中用：
            Assert.That(foreStartOnce && backStartOnce);
        }
    }

    void SetForeProgress()
    {
        // 这里当进度为1，就应该这样，即显示最后一帧，如果
        // 跳过play animation，那就和skip一样了，本着特殊的
        // 原则，就这样搞，因为如果需要不显示，直接设置skip
        // 更好，即保留这个原始效果：
        progress = foreStartProgress;

        // 如果只需要设置一次，那么立马设置为0，因为默认值就是0：
        // 这里优化下，先判断不等于，保证这个分支最多只会进入一次：
        // 当start不为0同时只需要设置一次时，我们就置为0；如果需要
        // 一直设置，那自然不set 0：
        if (foreStartProgress != 0 && foreStartOnce)
            foreStartProgress = 0;

        if (AnyStartProgressTrigger)
        {
            backStartProgress = 1;
            AnyStartProgressTrigger = false;
            // 当设置了both后，必然这里也是为once，因为目前只有在Progress中用：
            Assert.That(foreStartOnce && backStartOnce);
        }
    }

    // 是否warning no obj？默认都是true，但是在第一阶段就delay，
    // 然后再pause resume时不应该显示这个警告，因为这是正常的：
    internal bool PlayAnim(float t, bool warningNoObj = true)
    {
        // 这里go可能没有显示，因为可以hide on stage或
        // 用户人为隐藏：
        if (useAnimator)
        {
            // 这里的go一定不为null，因为能use animator的
            // 那么对于play type就提前检查了：
            Assert.That(core.go is not null);

            if (core.go!.activeSelf)
            {
                core.animator.Play(playData.fullHash, playData.layer, t);
                return true;
            }

#if UNITY_EDITOR
            // 如果没有显示，给一个warning：
            if (warningNoObj) Log.Warning($"Ani \"{core.name}\" 游戏对象当前并未显示，无法播放 Animator 动画");
#endif
        }

        return false;
    }

    void OnStartPlayEnd() => cold.events.onStageStart.Invoke(core.CurAni(), nameof(Ani.OnStageStart));

#endregion

#region Update

    // 每一帧调用：
    internal bool Update()
    {
        // 这里直接返回这个：
        if (skipPlay) return OnStageComplete();

        return state.stageState == StageState.Ready ? StartPlay()
            : UpdateImpl();
    }

    bool UpdateImpl()
    {
        // 这里不要依赖于==0，因为当打点（使用curMoment后），因为
        // 内部使用的Time.time，那么在同一帧中update和late返回的结果
        // 是一样的，是Unity故意锁存的，这样保证在update和late都是
        // 同一时间，这个时间反而是精准的，比如在同一帧中按钮事件触发
        // 然后update中运行一个阶段，实际上是没有执行Animator动画的，
        // 没有真正调度update，所以这个进度不加也是正常的
        // var stageBegin = progress == 0f;
        bool complete;

        if (runUntil)
        {
            // 当处于completing状态时，就是下达了Complete指令，那么
            // 直接complete：
            complete = core.completing || InvokeStageUntil();

            // 对于completing，该调用就调用，和正常流程一样：
            InvokeOnStagePlaying(); // 这里别忘了，虽然是until，但是该调的事件一样得调
        }
        else
        {
            // 如果刚开始play，那么dt为0：
            var dt = GetDt();
            // 当前必定在对应的update列表中：
            complete = UpdateProgress(dt);

            StepUpdateTweens(dt, complete);
        }

        // 这里是一个为了一行写完的巧妙短路应用
        return complete && OnStageComplete();
    }

    // 这个dt包含提前打点的时间，并且不用再计算了，所以使用这个：
    void StepUpdateTweens(float dt, bool complete)
    {
        // 如果不用freq功能，那么直接更新完事：
        if (!stepState.useStep)
        {
            UpdateTweensNormal();
            return;
        }

        // 先加：
        stepState.timer += dt;

        // 如果大于等于interval了，那么需要更新下
        if (stepState.timer >= stepState.step)
        {
            UpdateTweensAndSnap();
            // 这里就是要算%=，因为是按间隔算的，不能累积
            // 比如说你上一次累积够长时间了，但是下一帧实际没有到
            // 时间，这时你还调度吗？明显不对，所以得%=，因为
            // 这个interval的语义就是说大于等于这个间隔算一次：
            // 倒是最后的那个尾巴可以算一算：
            stepState.timer %= stepState.step;
        }
        // 如果还没到时间时，但是已经是最后一帧了，我们看情况更新：
        // complete就表明是最后一帧：
        else if (complete && stepState.updateLast) UpdateTweensAndSnap();

        // 这里就是让动画同步，一直使用snap：
        PlayAnim(stepState.snapProgress);
    }

    void UpdateTweensNormal()
    {
        UpdateTweensAndInvoke();

        // 这里需要同步动画，那么同步：
        // 如果是backward，那么也无条件同步，因为默认
        // 是正向播放：
        if (backward || core.config.syncAnim)
            PlayAnim(progress);
    }

    void UpdateTweensAndSnap()
    {
        UpdateTweensAndInvoke();
        stepState.snapProgress = progress; // 打点
    }

    void UpdateTweensAndInvoke()
    {
        // 在这里调用必定不是第一帧，因为第一帧在start play处：
        UpdateTweensOnce(false);
        // 这里调用的是在运行中的事件，对应的还有每个阶段在
        // 末尾的playing事件：
        InvokeOnStagePlaying();
    }

    // 此时一定是true：
    internal void UpdateTweensOnce(float progress) =>
        tweensData.UpdateTweens(core, progress, true);

    void UpdateTweensOnce(bool stageBegin)
    {
        tweensData.UpdateTweens(core, progress, stageBegin);
        // 如果已经stage begin了，即阶段开端，那么下面的init就设为
        // true，那么当前这个阶段不再重新初始化过，比如在一个阶段启动
        // 后必然就是true，保证在一个阶段中只初始化一次，对于手动的
        // 在未启动新阶段前都只更新一次：
        if (stageBegin) cold.state.stageBeginInit = true;
    }

    bool UpdateProgress(float dt) => backward ? UpdateBackProgress(dt) : UpdateForeProgress(dt);

    bool UpdateForeProgress(float dt)
    {
        // 正常这里应该有个判断一个savedGotoFrame == Time.frame, return
        // 就是当刚好这帧设置了goto，那么这里就不应该再更新进度了，因为
        // 从语义上讲就是这帧设置为这个值，当然下帧怎么样管不着，但是这帧是
        // 不能再更新了，但是有点没必要，问题不大：
        // 并且发生重叠的可能性不大，因为这里更多的是在update中调用
        // 那么你需要提前它，就得在fixed或什么Unity事件中调用，这本身
        // 就很少这样。
        // 不能超过1
        // 这里当速度speed为负数时会一直减少，没有意义，所以我们clamp到01：
        progress = Mathf.Clamp01(GetForeProgress(dt));

        // 是否完成取决于是否大于这个进度：
        var complete = progress >= foreCompleteProgress;

        // 然后看情况是否重置下进度，注意这里需要是complete之后，不然第一帧
        // 就给重置了：
        if (complete && foreCompleteProgress != 1 && foreCompleteOnce)
            foreCompleteProgress = 1;

        return complete;
    }

    bool UpdateBackProgress(float dt)
    {
        // back是不能超过0：
        // 同样的这里也要clamp 01：
        progress = Mathf.Clamp01(GetBackProgress(dt));

        var complete = progress <= backCompleteProgress;

        if (complete && backCompleteProgress != 0 && backCompleteOnce)
            backCompleteProgress = 0;

        return complete;
    }

    // 如果是back，那么我们减去dt/duration：
    float GetForeProgress(float dt) => progress + dt / realtimeDuration;
    float GetBackProgress(float dt) => progress - dt / realtimeDuration;

    bool InvokeStageUntil()
    {
        // 我们先尝试下timeout，如果成功则直接返回true，否则走下面的逻辑：
        if (playData.timeout.TryUpdate(core)) return true;

        try
        {
            if (playData.until.Invoke(_Ani()))
                return true;
        }
        catch (Exception e)
        {
            Log.AniCallbackError(_Ani(), nameof(AniCond), e);
            return true;
        }

        return false;
    }

    void InvokeOnStagePlaying()
    {
        // 先once，再stage，最后ani的：
        onceEvents.onStagePlayingOnce.Invoke(core, nameof(Ani.OnStagePlayingOnce));
        core.coldEvents?.once.onPlayingOnce.Invoke(core, nameof(Ani.OnPlayingOnce));

        events.onStagePlaying.Invoke(core.CurAni(), nameof(Ani.OnStagePlaying));
        core.events.onPlaying.Invoke(core.CurAni(), nameof(Ani.OnPlaying));
    }

    bool OnStageComplete()
    {
        state.stageState = StageState.Complete;
        // 在每次阶段完成后把这个变量++
        core.playSession.stageCompletes++;

        InvokeOnStageComplete();
        // 这里不用清pause状态，因为如果是结束前调用，那么必定能生效，
        // 如果结束后调用，那么暂停的就是下一个了。或者说如果是最后一个stage完成后再调用，
        // 可能都不能调用，因为那时已经expired了
        return true;
    }

    void InvokeOnStageComplete() => cold.events.onStageComplete.Invoke(core.CurAni(), nameof(Ani.OnStageComplete));

    // 获得当前dt是包含moment还是直接deltaTime：
    // 这里no fixed就是说只使用deltaTime而不使用fixedDt：
    internal float GetDt(bool noFixed = false)
    {
        // 因为当你update时，有可能是从begin/delay/resume来的，
        // 那么需要使用这个间隔时间：
        if (core.startMoment != -1)
        {
            var dt = core.curMoment - core.startMoment;
            core.startMoment = -1; // 只用一次
            return dt;
        }

        return noFixed ? core.updateDeltaTime : effectiveDeltaTime;
    }

#endregion
}