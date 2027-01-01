using System;
using System.Collections.Generic;
using EasyAniLib;
using UnityEngine;

partial class Stage
{
#region Cold

    internal class Cold
    {
        internal readonly TweenIdCfg tweenIdCfg = new(0);
        internal ColdConfig config;
        internal ColdEvents events;
        internal ProgressCfg progressCfg;
        internal ColdState state;

        internal void ResetOnSpawn()
        {
            config = default;
            progressCfg = new(0);
            state = default;
        }

        internal void ResetOnRelease()
        {
            tweenIdCfg.ReleaseReset();
            events = default;
        }
    }

    internal struct ColdConfig
    {
        // 当前在每次新阶段时是否需要隐藏go？默认为false
        // 是否只隐藏一次？
        internal bool hideOnStage;
        internal bool hideOnce;

        internal void HideOnStage(bool hide, bool once)
        {
            hideOnStage = hide;
            hideOnce = once;
        }
    }

    internal struct ColdEvents
    {
        internal Event<Cb, Ani> onStageDelayStart ,onStageStart,
            onStageDelayOver, onStageComplete;
    }

    internal struct ColdState
    {
        // 在使用update tweens时是否init过？即firstFrame：
        internal bool stageBeginInit;
    }

    internal readonly struct TweenIdCfg
    {
        internal readonly Dictionary<string, int> tweenDict;

        internal TweenIdCfg(int _) => tweenDict = new(2);

        internal void ReleaseReset() => tweenDict.Clear();
    }

#endregion

#region Config

    internal struct Config
    {
        // 这个字段只能在创建时确定，在运行中不能修改
        internal UpdateType updateType;
        internal float delay;
        internal float speed; // 当前阶段的速度因子是多少？

        internal bool skipDelay, skipPlay; // 是否跳过当前的阶段？(分为跳过delay和跳过播放)
        // delay是否受速度影响？这个init时可以保持默认值，
        // 因为只有你使用delay，必定会传这个参数，不使用不管：
        internal bool delayScaleWithSpeed;
        // 是否启用backward运行？现在挪到Stage中了：
        internal bool backward;

        internal Config(int _)
        {
            updateType = UpdateType.Update;
            delay = EmptyDelay;
            speed = 1;

            skipDelay = false;
            skipPlay = false;
            delayScaleWithSpeed = true;

            backward = false;
        }

        internal void SetDelay(float delay, bool scaleWithSpeed)
        {
            this.delay = delay;
            delayScaleWithSpeed = scaleWithSpeed;
        }
    }

    internal struct ProgressCfg
    {
        // 相应的有fore和back进度：
        internal float foreStartProgress, backStartProgress;
        // 是否只设置起始进度一次？
        internal bool setForeOnce, setBackOnce;
        // 这里就是说当设置了Progress时，无法确定
        // 下一次使用Backward还是正向的，那么需要
        // 任一触发后全部归0：
        internal bool anyStartProgressTrigger;

        internal float foreCompleteProgress, backCompleteProgress;
        // 是否只设置起始进度一次？
        internal bool foreCompleteOnce, backCompleteOnce;

        internal ProgressCfg(int _)
        {
            foreStartProgress = 0;
            // back默认是从1开始的，因为要--：
            backStartProgress = 1;

            // 当上面的值为默认值，下面的值已经不重要了：
            // 因为不管是一次还是多次，都是set默认值：
            setForeOnce = false;
            setBackOnce = false;
            anyStartProgressTrigger = false;

            foreCompleteProgress = 1;
            backCompleteProgress = 0;

            // 这里默认还是false：
            foreCompleteOnce = false;
            backCompleteOnce = false;
        }
    }

#endregion

#region Events

    internal struct StageEvents
    {
        internal Event<Cb, Ani> onStageDelaying, onStagePlaying;
    }

    internal struct OnceEvents
    {
        internal OnceEvent onStageDelayingOnce, onStagePlayingOnce;

        internal void Reset()
        {
            onStageDelayingOnce.Reset();
            onStagePlayingOnce.Reset();
        }
    }

#endregion

#region PlayData

    internal struct PlayData
    {
        internal PlayType playType;
        internal float duration; // 每个动画片段的时长
        internal float clipDuration;
        // 即当是Default和AniName时保存一个长度，用于暴露给用户使用：

        internal string aniName; // 动画可能的名字
        internal int fullHash; // 动画预缓存的hash值
        internal int layer; // 动画的layer是？
        internal CondCb until;

        internal Timeout timeout;

        // 重置：
        internal PlayData(int _)
        {
            playType = PlayType.Duration;
            duration = 0;
            clipDuration = -1; // 这里是-1

            aniName = null;
            fullHash = 0;
            layer = 0;

            until = default;

            timeout = new(0);
        }

        // 注意需要在stage 每次play前清空这个数据：
        internal void ResetOnStageReady() => timeout.Reset();

        public override string ToString()
        {
            return playType switch
            {
                PlayType.Duration => $"{duration:0.##} s",
                PlayType.DefaultAni => "DEFAULT",
                PlayType.AnimName => aniName,
                PlayType.Until => "UNTIL",
                PlayType.DefaultUntil => "DEFAULT_UNTIL",
                PlayType.AnimNameUntil => "ANI_NAME_UNTIL",
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }

    // 这里的顺序是ani -> aniUntil -> duration -> default
    void InitPlayData(string aniName, int layer, CondCb until,
        float duration, float timeout)
    {
        // 按正常流程走：
        if (aniName != null)
        {
            InitAniName(aniName, layer);
            return;
        }

        // 如果不是null，那么设置until：
        if (!until.isNull)
        {
            InitUntil(until, timeout);
            return;
        }

        if (duration != -1)
        {
            InitDuration(duration);
            return;
        }

        InitDefault();
    }

    void InitAniName(string aniName, int layer)
    {
        if (layer < 0)
            throw Log.NewArgumentOutOfRangeException(nameof(layer), "Animator 动画的 layer 不能为负数");

        CheckGoAndAnimator();
        InitAniNameImpl(aniName, layer);
        
        core.anyUseAnimator = true;
    }

    void InitAniNameImpl(string aniName, int layer)
    {
        var hash = Animator.StringToHash(aniName);

        var (fullHash, duration) = GetAniNameInfo(hash, layer, aniName);
        
        playData.fullHash = fullHash;
        playData.duration = duration;
        // 同时记录clip的：
        playData.clipDuration = duration;
        playData.aniName = aniName;
        playData.layer = layer;

        playData.playType = PlayType.AnimName;
    }

    void CheckGoAndAnimator()
    {
        if (core.go is null)
            throw Log.NewArgumentNullException("gameObject", $"Ani \"{core.name}\" 的 Stage 的 {nameof(playType)} 为 {nameof(PlayType.DefaultAni)} 或 {nameof(PlayType.AnimName)} 时，gameObject 不能为 null");

        // 这里做一个lazy，防止单tween每次都获取：
        var a = core.animator ??= core.go.GetComponent<Animator>();

        // 这里用is null而不是== null，因为如果这个对象destroy了
        // 那不是我的问题了，因为这里就算检查了，总会有地方需要再次
        // 用到的：
        if (a == null)
            throw Log.NewArgumentNullException("Animator", $"Ani \"{core.name}\" 设置对应 {nameof(playType)} 时未找到 Animator 组件。请改用 {nameof(PlayType.Duration)} / {nameof(PlayType.Until)}，或为该 GameObject 添加 Animator。");
    }

    (int fullHash, float duration) GetAniNameInfo(int stateHash, int layer, string aniName)
    {
        // 进来时先判定下是否显示，然后结尾对应恢复回去：
        var hide = !core.go.activeSelf;
        if (hide) core.go.SetActive(true);

        // 只有在打开状态下才成功，并且这里就应该检查了
        // 因为下面要play：
        CheckHashAndLayer(layer, stateHash, aniName);

        // 先获得当前状态：
        var (prevHash, prevT) = GetCurState(layer);
        // 临时切到目标State
        SwitchPlay(stateHash, layer, 0);
        // 然后读取：
        var info = GetCurStateFullHash_AndDuration(layer);

        // 切回原来的状态
        SwitchPlay(prevHash, layer, prevT);

        if (hide) core.go.SetActive(false);

        return info;
    }

    (int fullHash, float duration) GetCurStateFullHash_AndDuration(int layer)
    {
        var state = core.animator.GetCurrentAnimatorStateInfo(layer);

        return (state.fullPathHash, state.length);
    }

    void SwitchPlay(int stateHash, int layer, float t)
    {
        core.animator.Play(stateHash, layer, t);
        core.animator.Update(0f);
    }

    (int hash, float t) GetCurState(int layer)
    {
        // 保存当前状态
        var prevState = core.animator.GetCurrentAnimatorStateInfo(layer);
        return (prevState.fullPathHash, prevState.normalizedTime);
    }

    // 这个要放到这里做，因为如果提前在play data中做，
    // 可能会还未显示go，那么本来没问题的都会报错了：
    void CheckHashAndLayer(int layer, int fullHash, string name)
    {
        if (!core.animator.HasState(layer, fullHash))
            throw Log.NewArgumentNullException(nameof(name), $"Animator 找不到 Layer {layer} 和对应动画状态名 {name}，请检查");
    }

    internal void SetAniUntil(CondCb until, float timeout)
    {
        Assert.That(playType is PlayType.AnimName or PlayType.AnimNameUntil);

        SetUntilArgs(until, timeout);

        // 这里只有在是aniName时才++
        if (playType == PlayType.AnimName) core.untilCnt++;

        playType = PlayType.AnimNameUntil;
    }

    // 重置为duration类型：
    internal void ConvertPlayTypeByDuration(float duration, string method)
    {
        switch (playType)
        {
            // 如果是这两个，那么不改变类型，直接set：
            case PlayType.DefaultAni:
            case PlayType.AnimName:
                this.duration = duration;
                return;
            // 这里需要改变类型为Default：
            case PlayType.DefaultUntil:
                DefaultUntil_ToDefault(duration);
                return;
            case PlayType.AnimNameUntil:
                AniNameUntil_ToAniName(duration);
                return;
            // 那么这里也放开，不管raw不raw都可以重新设置Duration：      
            case PlayType.Duration:
                this.duration = duration;
                return;
            case PlayType.Until:
                throw Log.NewInvalidOperationException($"Ani \"{core.name}\" 在设置 {method} 时不支持 {PlayType.Until} 的 {nameof(PlayType)}");
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    void DefaultUntil_ToDefault(float duration)
    {
        Log.Info($"Ani \"{core.name}\" 正在从 {nameof(PlayType.DefaultUntil)} 转换到 {nameof(PlayType.DefaultAni)} 的 {nameof(PlayType)} 类型");
        UntilToNormalCommon(duration);

        playType = PlayType.DefaultAni;
    }

    void AniNameUntil_ToAniName(float duration)
    {
        Log.Info($"Ani \"{core.name}\" 正在从 {nameof(PlayType.AnimNameUntil)} 转换到 {nameof(PlayType.AnimName)}   {nameof(PlayType)} 类型");
        UntilToNormalCommon(duration);

        playType = PlayType.AnimName;
    }

    void UntilToNormalCommon(float duration)
    {
        // 这里并不会duration一定等于-1，因为可能从default到until再到default：
        this.duration = duration;
        core.untilCnt--;
        // 一定是大于等于0的：
        Assert.That(core.untilCnt >= 0);
    }

    void InitDefault()
    {
        CheckGoAndAnimator();
        InitDefaultImpl();
        core.anyUseAnimator = true;
        Log.Info($"use animator:{core.name}");
    }

    void InitDefaultImpl()
    {
        // 直接获取即可：
        var (fullHash, duration) = GetDefaultInfo();

        playData.fullHash = fullHash;
        playData.duration = duration;
        playData.clipDuration = duration;
        playData.layer = 0; // 默认为0层

        playData.playType = PlayType.DefaultAni;

        // 因为在Release中清理过了，并且不能从AniName变到Default
        // 所以这里一定是null：
        Assert.That(playData.aniName == null);
    }

    // 如果本身是隐藏的，那么需要显示后保存之前状态，
    (int fullHash, float duration) GetDefaultInfo()
    {
        // 如果已经是show了，那么直接获取即可：
        if (core.go.activeSelf)
            return GetCurStateFullHash_AndDuration(0);

        // 如果没有，先打开，再获得之前状态，
        core.go.SetActive(true);

        var info = GetCurStateFullHash_AndDuration(0);
        // 这里再检查一下：
        CheckHashAndLayer(0, info.fullHash, "[DEFAULT ANIMATION]");

        core.go.SetActive(false);

        return info;
    }

    internal void SetDefaultUntil(CondCb until, float timeout)
    {
        // 能设置的只有default或defaultUntil，那么已经是until了即再set下until委托：
        Assert.That(playType is PlayType.DefaultAni or PlayType.DefaultUntil);

        SetUntilArgs(until, timeout);

        // 这里只有在是default时才++
        if (playType == PlayType.DefaultAni) core.untilCnt++;

        playType = PlayType.DefaultUntil;
    }

    void SetUntilArgs(CondCb until, float timeout)
    {
        playData.until = until;
        playData.timeout.Init(timeout);
        // 别忘了把duration set -1
        duration = -1;
    }

    void InitDuration(float duration)
    {
        CheckDurationGreaterZero(duration);

        playData.duration = duration;
        // 此时设置duration类型时，需要添加到总的tot：
        playData.playType = PlayType.Duration;

        Assert.That(playData.aniName == null);
    }

    void CheckDurationGreaterZero(float duration)
    {
        if (duration <= 0)
            throw Log.NewArgumentOutOfRangeException(nameof(duration), $"Ani \"{core.name}\" 在设置 {nameof(PlayType)} 的 {PlayType.Duration} 时，持续时间 duration 不能小于等于 0");
    }

    void InitUntil(CondCb until, float timeout)
    {
        playData.until = until;
        InitUntilCommon(timeout);
    }

    void InitUntilCommon(float timeout)
    {
        if (timeout != -1 && timeout < 0)
            throw Log.NewArgumentOutOfRangeException(nameof(timeout), $"Ani \"{core.name}\" Until 类型的动画在设置 timeout 时在不能小于 0");

        playData.timeout.Init(timeout);
        playData.duration = -1; // until的持续时间为-1，表示不知道多少
        // 当设置until时，cnt++
        core.untilCnt++;

        playData.playType = PlayType.Until;
    }

#endregion

#region State

    internal struct State
    {
        internal StageState stageState;
        // 当前阶段是从哪个状态去到pause的？
        // 这个字段属于session类的，就是每次pause一定会set，同时如果resume
        // 那么就会正常恢复，如果不resume，只是stop dispose，那么相当于不用
        // 它了，也没关系：
        internal StageState pauseFrom;
        internal float progress;
    }

    internal struct StepState
    {
        // 这里所谓的snap progress，就是指每次动画播放卡点的进度
        // 维护好这个变量，那么就可以不用计算：
        internal float step, timer, snapProgress;
        internal bool updateLast;

        internal bool useStep => step != 0;

        internal void ResetOnStageReady() => timer = 0;

        internal void SetStep(float step, bool updateLast)
        {
            this.step = step;
            this.updateLast = updateLast;
        }
    }

#endregion

#region Tweens

    internal struct TweensData
    {
        internal RefList<Tween_> tweens;

        internal TweensData(int _)
        {
            // 默认为8cap：
            tweens = new RefList<Tween_>(8);
        }

        // 每帧更新tweens：
        internal void UpdateTweens(AniCore core, float startProgress, bool stageBegin)
        {
            for (var i = 0; i < tweens.Count; i++)
            {
                ref var tween = ref tweens[i];

                if (!tween.ignore)
                    tween.Update(core, startProgress, i, stageBegin);
            }
        }

        // 在release时调用
        internal void Reset()
        {
            // 每次reset时clear所有的tween
            tweens.Clear();
        }
    }

#endregion
}

struct Timeout
{
    // 专供until使用，当前为非-1时表示启用，超时则自动继续结束当前阶段：
    float secs;
    float timer;

    // 初始化一个空的Timeout：
    internal Timeout(int _)
    {
        secs = -1; // 默认不启用：
        timer = 0;
    }

    internal void Init(float secs) => this.secs = secs;

    internal void Reset() => timer = 0;

    // 如果为true，那么说明到时间了，false则是可能没启用或还没到时间：
    // 注意这里就是用的core的 update deltaTime，因为基本不可能
    // 有变数：
    internal bool TryUpdate(AniCore core)
    {
        if (!enabled) return false;

        // 需要先加，因为这里是处于Update的环境，即已经至少从开始起间隔一帧了：
        // 这里要使用当前阶段的实际dt时间，因为不管是Stage的until，还是
        // loop的until，这个计时时都是在Stage对应的UpdateType中进行的，比如在
        // Fixed中，你还用updateDt那就不对了：
        timer += core.curStage.effectiveDeltaTime;

        // 如果已经超时，直接返回true即可：
        return timer >= secs;
    }

    // 是否使用until的timeout功能？这里需要保证在调用时是已经处于Until
    // 调用相关函数的上下文中了：
    bool enabled
    {
        get
        {
            // 要么-1，要么大于等于0：
            Assert.That(secs is -1 or >= 0);

            return secs != -1;
        }
    }
}