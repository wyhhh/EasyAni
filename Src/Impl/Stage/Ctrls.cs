using EasyAniLib;

partial class Stage
{
#region Goto

    internal void Goto(float progress)
    {
        // 这里不需要设置start progress，会干扰这个设置：
        SetProgress(progress, false);
        // 这里要用阶段的is playing，因为可能在非当前阶段运行时
        // 调用这个方法，那么正在play时，就和直接set progress一个
        // 效果：
        // 这里不应该判断playing，因为比如当前帧已经update了
        // 然后在末尾goto，同时末尾有一个暂停，那么下一帧就不会
        // 运行了，那么这帧的update tweens就没做：
        // if (ani.aniState != AniState.Playing)
        UpdateTweensOnceInAnyState();
    }
#endregion

#region Pause
    internal void Pause()
    {
        // 直接停止动画，内部自动判断是否可以停：
        core.StopAnim();
        
        state.pauseFrom = state.stageState;
        // 其实这里还能从rewind的pause中来：
        state.stageState = StageState.Paused;
    }

#endregion

#region Resume
    internal void Resume()
    {
        SyncAnimatorSpeed();
           
        // 每次重启时同步下动画的进度，比如在paused时用户设置了
        // 新的进度，那么这里也需要同步：
        // 最好在这里play，让上面的speed先恢复：
        // 这里只要不是第一个阶段同时从delaying来的，那么就不需要warning：
        PlayAnim(progress, !(index == 0 && state.pauseFrom == StageState.Delaying));

        // 重启时都需要设置下moment，这样下次update才能用
        core.SetStartMoment(ComputeStageMomentDelta());
        // 从原状态恢复：
        stageState = state.pauseFrom;
    }


    // 这里计算下stage的moment和pause moment的差值：
    float ComputeStageMomentDelta()
    {
        var delta = core.startMoment == -1 ? 0
            : core.startMoment - core.pauseState.pauseMoment;

        Assert.That(delta <= 0); // 计算后的一定小于等于0
        return delta;
    }
#endregion

#region Stop
    internal void Stop() => state.stageState = StageState.Stopped;

#endregion
}