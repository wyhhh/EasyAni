using EasyAniLib;

partial class Stage
{
    /* 常量区： */
    internal const float EmptyDelay = 0;
    internal ref UpdateType updateType => ref config.updateType;
    // 0就是空delay：
    internal bool useDelay => config.delay != EmptyDelay;
    internal ref float delay => ref config.delay;
    internal ref float duration => ref playData.duration;
    internal ref float speed => ref config.speed;
    
    internal ref StageState stageState  =>ref  state.stageState; 
    internal bool skipDelay { get => config.skipDelay; set => config.skipDelay = value; }
    internal bool skipPlay { get => config.skipPlay; set => config.skipPlay = value; }
    internal float clipDuration => playData.clipDuration;
    // 是否是backward？
    internal ref bool backward => ref config.backward;

    /* Tween: */
    internal ref RefList<Tween_> tweens => ref tweensData.tweens;
    
    internal ref Tween_ lastTween => ref tweens.last;
    internal int tweenCnt => tweens.Count;

    // 当前阶段的进度：
    internal ref float progress => ref state.progress;
    
    internal ref float foreStartProgress => ref cold.progressCfg.foreStartProgress;
    internal ref float backStartProgress => ref cold.progressCfg.backStartProgress;
    ref bool foreStartOnce => ref cold.progressCfg.setForeOnce;
    ref bool backStartOnce => ref cold.progressCfg.setBackOnce;
    // 就是说不管当前是backward与否，只设置一次，设置后就把对面的进度
    // 重置为正常：
    internal ref bool AnyStartProgressTrigger => ref cold.progressCfg.anyStartProgressTrigger;
    
    internal ref float foreCompleteProgress => ref cold.progressCfg.foreCompleteProgress;
    internal ref float backCompleteProgress => ref cold.progressCfg.backCompleteProgress;
    ref bool foreCompleteOnce => ref cold.progressCfg.foreCompleteOnce;
    ref bool backCompleteOnce => ref cold.progressCfg.backCompleteOnce;


    // 所谓effective，就是指实际的dt，即考虑了Fixed的情况：
    internal float effectiveDeltaTime => updateType == UpdateType.Fixed ? core.fixedDeltaTime : core.updateDeltaTime;

    // 这是专属当前阶段是否使用Animator：
    bool useAnimator => playType >= PlayType.DefaultUntil;
    // 流逝的时间，按速度为1算，进度*duration代表逻辑上过了多久：
    internal float elapsed => duration * progress;
    // 当前阶段的剩余时间等于1-进度再乘以duration：
    public float remainTime => duration * (1-progress);

    // 这里的until是说是否需要执行until回调：
    internal bool runUntil => playData.playType is PlayType.Until or PlayType.DefaultUntil or PlayType.AnimNameUntil;

    // 所谓real，就是指真实，即实时的意思：
    float realSpeed => core.speed * speed; // 这个speed是当前的动画真正的速度，等于share.aniSpeed * stage.aniSpeed

    // 如果是fixed，那么需要返回对应的deltaTime，并同时判断是否是unscaled：
    float realtimeDuration => duration / realSpeed; // speed相当于是一个dt的倍数，那么用duration除以倍数等于每一份需要多少时间？
    
    // 这里加一个guard，只有在使用速度下才除以速度，否则为1：
    internal float realtimeDelay => delay / (config.delayScaleWithSpeed ? realSpeed : 1);

    internal bool isCurStage => index == core.curStageIdx; // 当前阶段是否正在运行？包含ani和当前阶段任何状态
    // 当前就是正在运行的阶段：
    // 这里在确定是当前阶段后用aniState或stageStage结果一样：
    internal bool isCurStageStarted => isCurStage && core.isStarted;
    // 是不是playing阶段是指正在播放同时是当前阶段：
    internal bool isPlayingStage => stageState == StageState.Playing && isCurStage;

    // 所谓不重启状态就是指接下来不会调用start play，是正在设置进度的状态：
    internal bool NoResumeState => stageState is StageState.Paused or StageState.Playing;

    internal PlayType playType { get => playData.playType; private set => playData.playType = value; }
}