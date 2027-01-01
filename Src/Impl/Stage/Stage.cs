using EasyAniLib;
using UnityEngine;

internal sealed partial class Stage
{
    internal readonly Cold cold = new();
    internal Config config; // 每个stage的配置数据，注意结构体某些时候不要使用属性返回，因为这是临时属性
    internal StepState stepState;

    internal OnceEvents onceEvents;
    internal StageEvents events;

    internal AniCore core; // 绑定的父ani对象
    internal TweensData tweensData = new(0);
    // 注意这里需要在new的初始化，因为不是默认值，有-1的字段：
    internal PlayData playData = new(0); // 每个动画片段需要的数据，比如时长，动画名
    State state;

    int index; // 当前stage在ani的第几个元素？

    Stage Reset(AniCore core, int index, string aniName, int layer,
        CondCb until,
        float duration, float timeout)
    {
        // 这个core要放到上面，因为依赖这个值：
        this.core = core;
        cold.ResetOnSpawn();
        
        config = new Config(0);

        // 这里是叫init，因为reset已经在release中做了
        InitPlayData(aniName, layer, until, duration, timeout);

        state = default; // 默认为0值即可
        stepState = default;
        
        tweensData.Reset();
        this.index = index;
        return this;
    }

    // 归还：
    internal void ReturnToPool()
    {
        // 可以提前清空某些变量：
        cold.ResetOnRelease();
        
        events = default;
        onceEvents = default;
        // 这里直接把play data清掉，然后下次reset时就可以不用那么麻烦设置了
        playData = new(0);
        
        // 最后再release即可：
        Pools.stagePool.Return(this);
    }

    // 当重新选择为新阶段时
    internal void OnNewStage()
    {
        state.stageState = StageState.Ready; // 记得把状态也置为Ready，因为会结束后变成了complete
        // progress = 0; // 这个没必要设置，因为在start play中有设置

        core.startMoment = -1; // 注意这个在重置时最好也置为-1比较保险
        core.pauseState.pauseMoment = -1; // 同样的，设置下更保险

        // 在每一次新的阶段时又更新一次，相当于firstFrame，因为
        // firstFrame本来就是这样的，比如在同一个阶段的新一轮时
        // 这里被重置，那么下次再使用Goto或updateTweensInAny那么
        // 便又可以调用firstFrame中的内容了：
        cold.state.stageBeginInit = false;
        // 正常情况下这3个fixed bool值都为false，但是还是重置下保险
        // MyDebug.Assert(ani.fixedState is { delayFromFixed: false, pauseLimitFromFixed: false, readyToEndFromFixed: false }, ani.fixedState.ToString());

        // 这里只有一种情况，就是在replay时，
        // 那么有可能需要清fixed状态，统一在这里清更好，
        // 而不用分那么细了，并且一定会在后面调用start play
        // 那么里面上有这个方法的调用：
        core.fixedState.ResetFromFixeds();
        core.skipFrame.Reset(); // 每次开头清除，防止stop或什么时候忘记

        // 重置once：
        onceEvents.Reset();
    }

    // 这个get ani只在调用事件时使用，那么能调用play或pause本身
    // 就说明它是没有过期的，自然和ani.version相等，所以这里的versionShot
    // 就等于version：
    internal Ani _Ani() => new(index, core);

    // 动态调用阶段播放速度，意思就是说可以即时生效：
    internal void SetStageSpeed(float factor)
    {
        // 先设置：
        speed = factor;
        // 当更新stage的速度时，也需要更新下：
        // 注意只有在当前阶段正在运行时才需要更新，不然没有运行，
        // 又因为这个animator是共享的，所以把别人的给改了，但是
        // 在ani中调用这个方法是可以的，因为使用了前缀curStage：
        if (isCurStage) SyncAnimatorSpeedNonPaused();
    }

    // 注意是当前阶段的动画器速度：
    internal void SyncAnimatorSpeedNonPaused()
    {
        // 在pause时别设置这里，因为会把paused的动画唤醒，
        // 在resume后再同步：
        // 另外注意这个paused是当前阶段的，而不是ani的，
        // 因为可能你设置了另一个没有暂停的阶段速度，但是此时
        // 另一个阶段正在暂停，那么ani必然返回正在暂停，那么就不对了，
        // 就把别人正在播放的给改了，因为animator是公用的：
        // --------------------------------------------------------------
        // 这里虽然是ani的animator，是通用的，
        // 但是需要取决于当前阶段是否使用了animator
        if (core.coreState != CoreState.Paused)
            SyncAnimatorSpeed();
    }

    // 就是同步下动画器的播放速度为实际的速度，无关是否正在暂停，
    // 一般在启动是恢复时使用：
    void SyncAnimatorSpeed() => core.SetAnimatorSpeed(realSpeed);

    // 类似AniCore，从对象池取出并初始化：
    internal static Stage Spawn(int index, AniCore ani, string aniName,
        int layer,CondCb until, float duration, float timeout) => Pools.stagePool.Rent()
        .Reset(ani, index, aniName, layer, until, duration, timeout);

    // 这里优化下显示延迟进度：
    public override string ToString() => $"「 阶段 {index} .  {config.updateType}   {playData}   {stageState} ( {(stageState == StageState.Delaying ? core.curDelayProgress : progress):P0} ) 」";

#region Id

    internal void AddTweenId(string name, int tweenIdx)
    {
        if (!cold.tweenIdCfg.tweenDict.TryAdd(name, tweenIdx))
            core.ThrowRepeatId(nameof(Ani.TweenId),nameof(Tween), name);
    }

    internal int LookupTweenIdx(string id, string method) => cold.tweenIdCfg.tweenDict.TryGetValue(id, out var idx) ? idx :
        core.ThrowUnfoundKey(method,nameof(Tween), id);

#endregion

#region Progress

// 这个不能随便设置，需要分清状态：
    // 这里加个guard bool，因为当complete时非paused和playing时
    internal void SetProgress(float progress, bool setStartProgress = true)
    {
        progress = Mathf.Clamp01(progress);

        // 这个方法只有在paused或playing才能生效，在其它状态时
        // 最终都会被start progress覆盖：
        switch (stageState)
        {
            // paused 时不同步播放动画，如果需要，可以用户手动调用API：
            case StageState.Paused:
                // 此时需要处理一个特殊情况，就是core Ready状态下的Paused，
                // 即当前还没有初始化数据，所以此时只走progress那么
                // 这个progress在启动后又会被重新覆盖，所以此时也需要设置
                // start progress：
                if (core.fromFirst && setStartProgress)
                    SetStartProgressOnce(progress);
                break;
            // 这里 play 是重新更新下，因为每次只在开始时播放：
            case StageState.Playing: PlayAnim(progress); break;
            // 如果是重启状态，那么根据需求设置：
            default:
            {
                // 这里默认就是只设置一次初始进度，不需要
                // 提供选择永久的，如果需要，可以手动设置：
                // 这里还剩四种重启状态：
                // Ready, Delaying, Complete, Stopped,
                if (setStartProgress) SetStartProgressOnce(progress);
                break;
            }
        }

        // 都添加：
        this.progress = progress;
    }

    // 这样只会生效一次，任一进度：
    void SetStartProgressOnce(float progress)
    {
        SetStartProgress(progress, true);

        // 这里设置下any，那么任一触发后自动清空两个：
        // 那么这里必定要这样设置，因为为了达到下次启动
        // 也让这个进度生效的目的：
        AnyStartProgressTrigger = true;
    }

    void SetStartProgress(float progress, bool once)
    {
        SetForeStartProgress(progress, once);
        SetBackStartProgress(progress, once);
    }

    // 是否只设置一次？
    internal void SetForeStartProgress(float progress, bool once)
    {
        foreStartProgress = Mathf.Clamp01(progress);
        foreStartOnce = once;
    }

    internal void SetBackStartProgress(float progress, bool once)
    {
        backStartProgress = Mathf.Clamp01(progress);
        backStartOnce = once;
    }

    internal void SetForeCompleteProgress(float progress, bool once)
    {
        foreCompleteProgress = Mathf.Clamp01(progress);
        foreCompleteOnce = once;
    }

    internal void SetBackCompleteProgress(float progress, bool once)
    {
        backCompleteProgress = Mathf.Clamp01(progress);
        backCompleteOnce = once;
    }

#endregion

    public RefList<Tween_>.RefListEnumerator GetEnumerator() => tweens.GetEnumerator();
}