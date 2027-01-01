using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    // 这里调度有一点需要明确，就是当处于节点状态时，
    // stage自动设置好状态，同时返回相应的信号，那么
    // 这里也按照既定的信号也设置好对应状态即可：
    bool UpdatePlay()
    {
        // 这里跳过在前面，和下面的不会同时为true，因为skip激活是在第一帧，
        // 而ready是在倒数第二帧，必须要先skip消耗掉，再才能可能触发ready：
        Assert.That(!(skipFrame.active && playSession.readyToComplete));

        // 这里两个判断本质是互斥的，但是ready to出现概率更大：
        // 这里如果已经是ready to complete了，那么直接走这里也不会影响
        // completing，或者说本来就该这样，因为你completing也只是修改下
        // 进度为同时跳过什么until之类的，最终也要走complete，现在等于是
        // 刚好自己已经要走了，这是符合预期的：
        if (playSession.readyToComplete) return OnComplete();

        // 这里优化下，因为skip初衷就是在不同update type转阶段时
        // 防止下一个阶段动画立马覆盖掉上一个阶段最后一帧的动画
        // 但是现在已经是completing了，那么不管了，直接早点执行就行：
        // 这里就是你虽然skip，但是不能在completing状态下，只有在false
        // 时才能return false跳过后面的执行：
        if (skipFrame.Skip() && !completing) return false;

        var pop = useLoops ? ScheduleLoop() : ScheduleLinear();

        // 这playing的调用一定要在最后，这样才能得到正确的状态，
        // 比如readyToEnd的状态，如果写在stage的update中，那么得不到：
        InvokesOnEndOfPlaying();

        // 我们先到这里调用这个：
        PlayNextAndWiths_OnRunning();
        return pop;
    }

    void InvokesOnEndOfPlaying() => coldEvents?.onEndOfPlaying.Invoke(CurAni(), nameof(Ani.OnEndOfPlaying));

    bool ScheduleLinear() => curStage.Update() && OnLinearStageComplete();

    // 当一个线性阶段结束后, 返回是否：
    bool OnLinearStageComplete()
    {
        // 当超出阶段数时，我们发送给op队列最后调用下OnCompleteAll即可：
        if (linearSession.curIsLastStage(ref stages))
            // 这个收尾不要在当前帧做，因为会hide go，
            // 那么最后一帧动画就渲染不出来了，要提到开头。
            return SetReadyToComplete();

        // 当不是最后一个阶段时，我们再++：
        var oldUpdate = SetCurStage(++linearSession.curStageIdx);
        return UpdateNextStage(oldUpdate);
    }

    // 因为没有0的duration和0的loop rounds，
    // 那么我们一上来就可以直接调用Update：
    bool ScheduleLoop()
    {
        // 这里要排除completing状态，因为completing更大
        // 不用管是否跳出了，直接走完成的逻辑：
        // 这里break优先级要比until高，因为可能还没until
        // 但break了，那么优先走这个，当然放后面也可以，
        // 只是语义上这样更清晰：
        // 如果跳出当前循环，那么直接走准备结束或去往下一个loop：
        // 这里就是并行的，你上面成不成功和我这里要判断
        // 没关系：
        if (!completing && (BreakLoop() || InvokeLoopUntil()))
            return UpdateNextLoop_OrComplete();

        // 调度一次update：
        return curStage.Update() && OnLoopStageComplete();
    }

    bool BreakLoop()
    {
        if (!curLoop.breakLoop) return false;

        // 如果只是trigger，那么触发后立马变false：
        if (curLoop.once)
        {
            curLoop.breakLoop = false;
            // 这里还要同步修改数组中的那个，因为curLoop本质是个拷贝
            // 修改没有传递到数组中的：
            loops[loopSession.curLoopIdx].breakLoop = false;
        }

        return true;
    }

    // 返回是否调用后返回true：
    bool InvokeLoopUntil()
    {
        if (!curLoop.useUntil) return false;

        // 如果timeout模块 update成功才返回：
        if (curLoop.timeout.TryUpdate(this)) return true;

        try
        {
            if (curLoop.until.Invoke(CurAni()))
                return true;
        }
        catch (Exception e)
        {
            Log.AniCallbackError(CurAni(), "LoopUntil", e);
            return true;
        }

        return false;
    }

    // 当一个阶段完成时：
    // 分为三个层次，Stages -> Rounds -> Loops完
    // 每次判断或从Round到Loop，当前如果是最后一个Round，
    // 那么意味着这个Loop的结束，那是否是最后一个Loop呢？是就是
    // 整个动画结束了：
    bool OnLoopStageComplete()
    {
        // 不是一轮的最后阶段 → 直接前进：
        if (!loopSession.CurIsLastStage(linearSession.curStageIdx))
        {
            var oldUpdate = SetCurStage(linearSession.curStageIdx + loopSession.stageStep);

            return UpdateNextStage(oldUpdate);
        }

        // 是最后阶段 → 判断是否最后一轮，那么有两种选择，一是是否是
        // 最后一轮了，那么直接readyToComplete；否则是去往下一个Loop：
        // -----------------------------------------------------------------------
        // 同时如果处于completing状态，那么也视为最后一轮，不管当前跑了几轮了：
        // 所以说就是completing时相当于把所有Loop的轮数变为1，当然已经跑完的轮数不是1：1
        if (loopSession is { overMaxRounds: true, curLoop: { infinite: false } } || completing)
            return UpdateNextLoop_OrComplete();

        // 无限循环 或 不是最后一轮 → 进入下一轮
        var nextRoundType = loopSession.UpdateNextRound(this);
        return UpdateNextStage(nextRoundType);
    }

    // 把go next loop写在前面会更清楚知道是为了去往下一个loop，虽然
    // 逻辑判断是先判断complete：
    bool UpdateNextLoop_OrComplete()
    {
        // 最后一个 loop → 完成
        if (loopSession.isLastLoop(loopCnt)) return SetReadyToComplete();

        // 不是最后 loop → 前进 loop
        var oldUpdate = loopSession.UpdateNextLoop(ref loops, this);

        return UpdateNextStage(oldUpdate);
    }

    UpdateType SetCurStage(int index)
    {
        var oldUpdateType = curStage.updateType;
        linearSession.SetCurStage(ref stages, index);

        // 我们获取下之前的和当下的是否相同：
        return oldUpdateType;
    }

    // 因为在调这个方法前下一个阶段已经赋值了，这里只是设置状态
    // 然后分发列表：
    bool UpdateNextStage(UpdateType oldUpdate)
    {
        // 这里去到下一个阶段有一个问题就是delay是不是也需要等待一帧
        // 如果下一个阶段是在当前的下面的话，答案是，也需要，因为
        // 首先set delay后progress归零，同时delay没有打点，那么
        // 如果是从fixed到update，那么可能这帧就结束了，那么就会
        // 把这帧上一个阶段的最后一帧动画覆盖掉，所以不行，相比之下
        // 应该优先动画，而晚一点延迟, 那么言下之意就是说不管是delay
        // 还是play，都需要管理跳帧，因为去往下一个阶段是立即发生的：
        if (!TrySetDelay())
            coreState = CoreState.Playing; // 那么就是playing

        // 设置delay后再判断是否相等，因为fixed可能会改变：
        if (oldUpdate == curStageUpdate) return false;

        // 那么到这里就是上一个阶段和当前的update不同：
        return Dispatch(oldUpdate);
    }

    bool Dispatch(UpdateType oldUpdate)
    {
        // 如果当前的update大于老的，说明在它下面，也就是
        // 需要设置skip，隔一帧再调用，小于的不用，因为只会在
        // 下一帧调用：
        if (curStageUpdate > oldUpdate)
            skipFrame.SetSkip();

        Scheduler.Add(this); // 最后直接send即可
        return true; // 然后这里弹出
    }

    // 这里如果是非fixed的，那么直接设置complete，然后调用隐藏啥的没问题；
    // 如果是fixed，那么直接返回true，然后加一个op等待在合适时机调用即可：
    // 返回是否弹出：
    bool SetReadyToComplete()
    {
        // 当完成后，我们转到最后一个状态就是准备去收尾，
        // 并且一定是在这个的第二帧去调用的，因为不能
        // 覆盖当前的最后一帧：
        playSession.readyToComplete = true;

        return curStage.updateType == UpdateType.Fixed && SetFixedComplete();
    }

    // 如果是fixed，那么需要运输到update中调用
    bool SetFixedComplete()
    {
        SetCompleteFromFixed();
        fixedState.completeFrame = Time.frameCount;

        Scheduler.AddUpdate(this); // 然后直接把this送到update中即可

        // 返回true弹出fixed的调度列表
        return true;
    }

    void SetCompleteFromFixed()
    {
        Assert.That(!fixedState.readyToCompleteFromFixed);

        curStage.config.updateType = UpdateType.Update; // 别忘了把这里set
        fixedState.readyToCompleteFromFixed = true;
    }

    // 这里就是on complete，只是上一帧是ready，那这一帧就是complete
    bool OnComplete()
    {
        // 比如update一定不等于fixed，但是有from fixed的
        Assert.That(curStage.updateType != UpdateType.Fixed);

        // 如果是fixed：
        if (fixedState.readyToCompleteFromFixed)
        {
            Assert.That(Time.frameCount >= fixedState.completeFrame); // 一定是大于等于的，不可能在它之前发生

            // 当前帧，还没完成，那么直接返回false，继续下一帧调用
            if (Time.frameCount == fixedState.completeFrame) return false;

            // 能到这里就说明fixed需要调用了：
            RevertReadyToEndFromFixed();
        }

        // 排除和terminal公有的，剩下要做的事：
        coreState = CoreState.Complete; // 别忘了这里

        // 注意这里要后置，因为会release清空一些数据：
        OnEnd(false);
        return true;
    }

    // 当update中调用on end完毕后，就应该恢复为原来的状态：
    void RevertReadyToEndFromFixed()
    {
        curStage.config.updateType = UpdateType.Fixed; // 别忘了把这里set
        fixedState.readyToCompleteFromFixed = false;
    }

    void InvokeOnComplete() => events.onComplete.Invoke(CurAni(), nameof(Ani.OnComplete));
}