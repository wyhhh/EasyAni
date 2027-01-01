using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    internal void Complete(bool hideGo, bool includeWiths)
    {
        ResetStates();

        if (Scheduler.isBusy) Scheduler.SendCompleteCmd(this, hideGo,includeWiths);
        else Cmd_Complete(hideGo,includeWiths);
    }

    internal void Cmd_Complete(bool hideGo, bool includeWiths)
    {
        if (CheckSelfOrWithElmRunningInChain(nameof(Ani.Complete))) return;

        CompleteSelf(hideGo);
        
        if (includeWiths) CompleteWiths(hideGo);
    }

    void CompleteSelf(bool hideGo)
    {
        CompletePrepare(hideGo);
        // 这里还是不能重播放，因为之前设置的进度如果当前阶段正在运行
        // 那么不会设置初始进度了，只有在未播放时才设置，只会设置当前
        // 进度，所以此时重新播放反而不会立马结束当前阶段，比如第一阶段
        // 正在运行时，那么只会设置它的progress，但是又因为重新播放了
        // 此时初始进度没变，还是0，所以第一阶段会从头开始播放，这就不
        // 对了：
        // 然后无条件启动即可，因为需要走流程触发事件啥的：
        PlayImpl(false, false, false, PlayFrom.Normal);
    }

    // 注意这里只是配置，并不启动：
    void CompleteWiths(bool hideGo)
    {
        // 如果已经上锁，那么也不启动：
        if (!withActive) return;

        foreach (ref var elm in WithElms(nameof(CompleteWiths)))
        {
            // 对于carrier在complete时我们只需要safe dispose即可，因为
            // 和它没相关了：
            elm.delayCarrier.SafeDispose(false);
            // 直接调用这里即可：
            elm.ctrl.CompleteCtrl(hideGo);
        }
    }

    // 这里只是简单的配置进度，因为它能同时给chain的complete使用：
    void CompletePrepare(bool hideGo)
    {
        InitUpdateTweens();

        // 这里先判断下是否已经启动获得初始下标：
        // 对于loop mode我们可以实现从3-2-1这种反向阶段播放，但是这里从头开始遍历
        // 也不影响，因为我们最终都要播放的：
        // 这里要用isRunning而不是isStarted，因为可能是Ready状态，那么意味着数据都
        // 没有初始化，从而获得的curStageIdx可能是上个状态比如Complete了最后留下的
        // 最后一个下标，那么就不对了，所以需要使用running，否则就是从0开始：
        // 同时还需要判断是否从Ready中来：
        for (var i = isRunning ? curStageIdx : 0; i < stageCount; i++)
        {
            var stage = stages[i];
            // 目标进度：
            var target = stage.backward ? 0 : 1;

            stage.SetProgress(target);

            // 如果隐藏go，那么关闭这个选项：
            // 这里只隐藏一次，并且因为在on end时
            // 这个once不管用不用 都会清掉，所以这个功能
            // 不会让这个状态残留：
            if (hideGo) stage.cold.config.HideOnStage(true, true);
        }

        // 这里隐藏
        if (hideGo) go?.SetActive(false);

        // 只有在需要已经启动或者play时才设置completing：
        completing = true; // 正在完成中       
    }
}