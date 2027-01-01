using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    bool UpdatePaused()
    {
        switch (pauseState.pauseType)
        {
            case PauseType.Duration: return UpdatePauseDuration();
            case PauseType.Until: return UpdatePauseUntil();
            // 这里infinite已经进不来了，因为这些ctrl指令都是在“安全”
            // 非调度时触发的，那么必定已经删去了：
            default: throw new ArgumentOutOfRangeException();
        }
    }

    bool UpdatePauseDuration()
    {
        // 因为不管是delay还是playing时都把fixed放到update中做了，所以一定没有
        Assert.That(curStage.updateType != UpdateType.Fixed, $"当前： {curStageUpdate.ToString()} ");

        pauseState.pauseTimer += GetPauseDt();

        if (pauseState.pauseTimer >= pauseState.pauseDuration)
        {
            // 此时必然是busy的：
            Assert.That(Scheduler.isBusy);
            // 下一个重启的指令，注意这里是chosen，即可能是发送chain的版本，或者正常版本：
            SendResumeCmdChosen();
            // 这里为什么也返回false，因为如果是相同的update type，那么不需要pop
            // 如果是不相同的，等到resume的实现中会正确处理的：
        }

        return false; // 统一都是false，需要哪怕是fixed需要弹出的也得等到手动删除
    }

    float GetPauseDt()
    {
        if (pauseState.tempPauseMoment != -1)
        {
            var dt = curMoment - pauseState.tempPauseMoment;
            pauseState.tempPauseMoment = -1;

            return dt;
        }

        return updateDeltaTime; // 必定不是fixed，所以不需要使用它的dt time
    }


    bool UpdatePauseUntil()
    {
        Assert.That(curStage.updateType != UpdateType.Fixed);

        // 默认为true，那么当发生异常时，会启动resume
        var pauseOver = true;

        try
        {
            pauseOver = pauseState.until.Invoke(CurAni());
        }
        catch (Exception e)
        {
            Log.AniCallbackError(CurAni(), "PauseUntil", e);
        }

        if (pauseOver)
        {
            Assert.That(Scheduler.isBusy);
            SendResumeCmdChosen();
        }

        return false; // 统一都是false，需要哪怕是fixed需要弹出的也得等到手动删除
    }
}