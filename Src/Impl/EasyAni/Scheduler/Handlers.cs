using System;
using EasyAniLib;
using UnityEngine;

partial class Scheduler
{
    static readonly FUHandler fusHandler = new();
    float fixedLastTime;

    // FUS = Fixed Unscaled Schedule
    // 我们在这里封装下实现的逻辑：
    void FixedUnscaledSchedule()
    {
        // 如果time scale不等于0，直接return：
        if (fixedList.unscales == 0 || Time.timeScale != 0) return;

        TryFUScheduling();
    }

    bool NoReachedTime(float curTime) => curTime - fixedLastTime < Time.fixedUnscaledDeltaTime;

    void TryFUScheduling()
    {
        var curTime = Time.realtimeSinceStartup;

        // 当没有达到时间时跳过
        if (NoReachedTime(curTime)) return;

        fixedLastTime = curTime; // 达到了则更新这个值

#if UNITY_EDITOR
        fusTempAniCnt = fixedList.unscales;
        fusUpdatedCnt = 0;
#endif

        isBusy = true;

        /* 实现： */
        fixedList.Schedule(fusHandler);

#if UNITY_EDITOR
        // 保证说它们俩相等：
        Assert.That(fusUpdatedCnt == fusTempAniCnt);
#endif

        // 最后不用再次设置为isBusy为false，因为在下面会重置这个字段：
    }

    static readonly AniHandler aniHandler = new();
    
#if UNITY_EDITOR
    // 这两个变量仅仅做debug用：
    static int fusTempAniCnt;
    internal static int fusUpdatedCnt;
#endif
}

internal struct FUHandler : IHandler
{
    // 处理Ani update的逻辑已经封装在update中了：
    public bool Handle(AniCore core)
    {
        // 只有在用户设置了unscaled时才进行正常的调用，否则跳过：
        if (core.unscaled)
        {
#if UNITY_EDITOR
            Scheduler.fusUpdatedCnt++;
#endif
            return AniHandler.SafeUpdate(core);
        }

        return false;
    }
}

internal struct AniHandler : IHandler
{
    // 处理Ani update的逻辑已经封装在update中了：
    public bool Handle(AniCore core)
    {
#if UNITY_EDITOR
        return SafeUpdate(core);
#else
        return UpdateOrSafe(core);
#endif
    }

    internal static bool UpdateOrSafe(AniCore core) => EasyAni.safeMode ? SafeUpdate(core) : core.Update();

    // 捕获下未定义的异常行为：
    internal static bool SafeUpdate(AniCore core)
    {
        // 这里需要加unity editor是因为开启safeMode后也会跑这里，但是这个warning不需要了；
        // 同时如果只是warning是条件编译，这个if并不会被剔除，所以还是需要加上这个unity editor
        // 的条件编译：
#if UNITY_EDITOR
        // 当go没有显示时，还在操作，我们可以给一个warning：
        if (core.go != null && core.lastActive_editor != core.go.activeInHierarchy)
        {
            if (!(core.lastActive_editor = core.go.activeInHierarchy) && !EasyAni.hideGoInactive)
                Log.Warning($"Ani \"{core.name}\" 正在运行，但 GameObject 已在层级中隐藏。如需在隐藏时自动处理，可设置 {nameof(Ani.OnGoDisable)} / {nameof(Ani.OnGoEnable)}。如需关闭这个提示，可以设置 {nameof(EasyAni)}.{nameof(EasyAni.hideGoInactive)}");
        }

#endif

        try
        {
            return core.Update();
        }
        // 对于定制异常，我们只打印下信息，然后一样的Dispose：
        catch (Exception e) when (e is CustomTweenException or ChainException)
        {
            Log.ErrorImpl(e.Message);
            Log.Warning($"出现运行时异常 {e.GetType().Name}，我们将自动 {nameof(Ani.Dispose)} 该 Ani。");
        }
        catch (MissingReferenceException e)
        {
            // 这里使用impl强制打印error：
            Log.ErrorImpl($"Ani \"{core.name}\" 在调度器 Update 时访问了已销毁的对象。 *这属于未定义的行为，将自动 Dispose 该 Ani。请参考文档《未定义行为》一章，或为这个 Ani 设置 {nameof(Ani.OnGoDestroy)} / {nameof(Ani.OnSceneLoaded)} 。异常：\n{e} ");
        }
        catch (Exception e)
        {
            Log.ErrorImpl($"Ani \"{core.name}\" 在调度器 Update 时发生异常。 *这属于未定义的行为，将自动 Dispose 该 Ani。异常：\n{e} ");
        }

        core.Dispose(true);
        // 这里不能返回true，因为dispose时本身还记录着在调度中的下标
        // 如果没有在调度列表中了，那么就会找不这个元素或是别的元素：
        return false;
    }
}