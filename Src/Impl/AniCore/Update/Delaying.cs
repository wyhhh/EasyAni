using EasyAniLib;

partial class AniCore
{
    bool UpdateDelay()
    {
        // 就是目前update delay一定是在Scheduler调度中的：
        Assert.That(Scheduler.isBusy);
        // 如果需要跳过，那么返回false，不弹出
        if (skipFrame.Skip()) return false;

        curDelayProgress = GetNewDelayProgress();

        InvokeOnDelaying();

        // 这里加上一个completing，那么不管有没有到1进度，那么都
        // 成功往下走：
        var pop = (curDelayProgress >= 1 || completing) && OnDelayOver();

        // 实际上在delaying时也需要判断这里，因为总进度本来就计算了delay：
        PlayNextAndWiths_OnRunning();
        return pop;
    }

    void InvokeOnDelaying()
    {
        curStage.onceEvents.onStageDelayingOnce.Invoke(this, nameof(Ani.OnStageDelayingOnce));
        coldEvents?.once.onDelayingOnce.Invoke(this, nameof(Ani.OnDelayingOnce));

        curStage.events.onStageDelaying.Invoke(CurAni(), nameof(Ani.OnStageDelaying));
        events.onDelaying.Invoke(CurAni(), nameof(Ani.OnDelaying));
    }

    // 这个可以支持动态设置0delay，那么最终会返回正无穷，直接结束这轮delay：
    float GetNewDelayProgress() => curDelayProgress + curStage.GetDt(true) / curStage.realtimeDelay;

    // 当delay结束后，我们需要重置状态，
    // 把fixed送回去：
    bool OnDelayOver()
    {
#if UNITY_EDITOR
        // 这里就是保证当使用了carrier时，一定只有一个stage：
        if (carrierCtx.type != CarrierType.None) Assert.That(stageCount == 1);
#endif
        // 第一时间调用carrier的OnDelayOver：
        carrierCtx.OnDelayOver(this);

        // 同样的，如果没有跳过，那么才start：
        if (!curStage.skipPlay)
            // 那不是fixed，就是update或late，正常设置状态即可：
            // 这里ret也要续上，因为start play也会返回是否更新完：
            curStage.StartPlay(); // 首先开始播放
        // 同时要及时更新这个状态，虽然是skip play了，但是逻辑上还是Playing
        // 而不是Delaying，这样在play时再去跳过：
        else curStage.stageState = StageState.Playing;

        // 不管是否跳过，都Playing：
        coreState = CoreState.Playing;

        // 既然是在调度中，那么正常更新，下一帧的dt必然是对的：
        // 所以本来就不需要打点：
        // 下面的逻辑就算这个阶段是skip的，那么也没问题：
        var pop = false;

        // 如果是从fixed来的，那么需要送回去：
        if (fixedState.delayFromFixed)
        {
            Assert.That(curStage.updateType == UpdateType.Update);
            // 这里只是把fixed从update删除然后加到fixed中，
            // 下面也需要start play啥的，逻辑一样：
            OnFixedDelayOver();

            // 但是这里需要打点，因为Fixed的不知道什么时候调用：
            SetStartMoment();
            pop = true;
        }

        InvokeOnDelayOver();
        return pop;
    }

    void InvokeOnDelayOver()
    {
        curStage.cold.events.onStageDelayOver.Invoke(CurAni(), nameof(Ani.OnStageDelayOver));
    }

    void OnFixedDelayOver()
    {
        // 这里一定是在被调度中，所以在末尾直接add即可：
        Scheduler.AddFixed(this);
        RevertDelayFromFixed();
    }

    void RevertDelayFromFixed()
    {
        Assert.That(curStage.updateType == UpdateType.Update);

        curStage.config.updateType = UpdateType.Fixed;
        fixedState.delayFromFixed = false;
    }
}