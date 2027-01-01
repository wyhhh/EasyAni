using EasyAniLib;

partial class AniCore
{
    // 所谓rewind，就是指把每个阶段的进度拉到0并生效（Goto 0）
    // 然后暂停或播放：
    internal void Rewind(bool pause, bool includeWiths)
    {
        ResetStates();

        if (Scheduler.isBusy) Scheduler.SendRewindCmd(this, pause, includeWiths);
        else Cmd_Rewind(pause, includeWiths);
    }

    internal void Cmd_Rewind(bool pause, bool includeWiths)
    {
        if (CheckSelfOrWithElmRunningInChain(nameof(Ani.Rewind))) return;

        RewindSelf(pause);

        if (includeWiths)
            RewindWiths(pause);
    }

    void RewindSelf(bool pause)
    {
        RewindPrepare();

        // 这里不管需不需要play都应该先调用play初始化正确的状态：
        // 虽然这里Replay会强行重新开始，但是Tweens的状态只有在运行
        // 的那一刻才初始化，上面set progress就是强行更新：
        // 同时记得set started，因为可能是第一个调用这个，那么因为本质调用了play
        // 也需要设置：
        PlayImpl(true, true, false, PlayFrom.Normal);

        // 再不需要play
        // 这里这里的pause开启了repause，这样可以强行刷新比如pause duration
        // 等等的状态：
        // 这里可以使用no check的版本，因为在上面的cmd_play中已经检查了running in chain：
        if (pause)
            PauseSelf(-1, default, false);

        // 最后再调用这个：
        InvokeOnRewind();
    }

    void RewindWiths(bool pause)
    {
        if (!withActive) return;

        foreach (ref var elm in WithElms("RewindWiths"))
        {
            elm.delayCarrier.SafeDispose(false);
            elm.ctrl.RewindCtrl(pause);
        }
    }

    void RewindPrepare()
    {
        // 对于rewind我们也需要初始化，因为要访问这些tween，那么
        // 如果是color tween 并且没有初始化过下面就不崩了：
        InitUpdateTweens();

        // 对于rewind和complete，我们首先需要判定是否在isRunning状态，
        // 因为没有started，那么我们正常全部阶段反向倒带；如果Started，
        // 那么我们只需要对已经运行的阶段开始反向设置属性：
        if (isRunning) RewindPrepareOnRunning();
        else RewindPrepareOnStatic();
    }

    void RewindPrepareOnRunning()
    {
        // 我们先处理当前的阶段，因为和后面的不同：
        var cur = curStage;
        var target = GetRewindTarget(cur);

        // 然后设置进度，更新tween即可：
        cur.SetProgress(target);
        cur.UpdateTweensOnceManually();

        // 我们再从前一个开始处理：
        for (var i = curStageIdx - 1; i >= 0; i--)
            UpdateTweensOnce(stages[i]);
    }

    void RewindPrepareOnStatic()
    {
        // 这里必须要rev遍历，防止后面阶段相同的属性覆盖掉前面的，
        // 所谓Rewind嘛：
        foreach (var stage in Rev())
            UpdateTweensOnce(stage);
    }

    static void UpdateTweensOnce(Stage stage)
    {
        var target = GetRewindTarget(stage);

        // 因为我们处于静止状态，所以每次无条件为stageBegin
        // 我们也只需要对每个阶段处理一次：
        stage.UpdateTweensOnce(target);
    }

    static int GetRewindTarget(Stage stage) => stage.backward ? 1 : 0;

    void InvokeOnRewind() => coldEvents?.onRewind.Invoke(CurAni(), nameof(Ani.OnRewind));
}