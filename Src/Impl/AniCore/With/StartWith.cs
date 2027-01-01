using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    // 在开始时启动：
    // 这里需要承载每个Ani初始化With和启动on begin和secs的任务：
    void PlayWiths_OnReady()
    {
        // 如果没有启动，直接return：
        // 这里上锁了也不执行：
        if (!shouldPlayWiths) return;

        // 首先我们先sort entries：
        SortEntries();
        // 然后重置下状态：
        withSession.ResetOnPlay();

        // 最后再正式开始播放即可：
        PlayWiths(WithsTiming.OnBegin);
    }

    // 每次在start play时设置下with元素
    // static void SetWithOnStartPlay(AniCore node, AniCore sessionHeader) => node.withSessionHeader = sessionHeader;

    // 正式播放with
    // 对于With的元素，我们播放因为本身没有生命周期的管理，可能是普通的
    // 也可能是Chain的，我们分开调用对应的即可：
    void PlayWiths(WithsTiming timing)
    {
        // 我们每次直接从nextEntryIdx开始，然后++即可：
        for (; nextWithIdx < withElmsCnt; nextWithIdx++)
        {
            ref var elm = ref withElms[nextWithIdx];

            switch (timing)
            {
                case WithsTiming.OnBegin:
                    if (PlayWithOnBegin(ref elm)) continue;

                    goto END;
                case WithsTiming.OnRunning:
                    if (PlayWithOnPlaying(ref elm)) continue;

                    goto END;

                case WithsTiming.OnEnd:
                    PlayWithOnEnd(ref elm);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(timing), timing, null);
#endif
            }
        }

        END: ;
    }

    void PlayWiths_OnPlaying()
    {
        if (!shouldPlayWiths) return;

        PlayWiths(WithsTiming.OnRunning);
    }

    void PlayWiths_OnEnd()
    {
        if (!shouldPlayWiths) return;

        PlayWiths(WithsTiming.OnEnd);
    }

    static void PlayWithOnEnd(ref WithElm e)
    {
        // 能到这里的必然是end，然后无脑启动即可：
        Assert.That(e.type == StartType.End);
        e.PlayCtrl();
    }

    bool PlayWithOnPlaying(ref WithElm e)
    {
        switch (e.type)
        {
            case StartType.Progress: return StartWithByProgress(ref e);
            case StartType.End: return false;
            // 在playing时剩下的不会出现，否则就是bug：
            default: throw new Exception("unexpected path");
        }
    }

    // 返回是否启动成功：
    bool StartWithByProgress(ref WithElm w)
    {
        var totProgress = GetTotProgress();
        // 当获取到-1，抛出异常
        ThrowIfNegativeOne(totProgress, "PlayWith");

        // 满足条件：
        if (totProgress >= w.relative)
        {
            w.PlayCtrl();
            return true;
        }

        return false;
    }

    // 返回是否需要继续启动：
    static bool PlayWithOnBegin(ref WithElm e)
    {
        switch (e.type)
        {
            case StartType.Delay:
                // 维护好这个变量：
                e.delayCarrier = Carrier.StartWithDelay(e.delay, e.ctrl);
                return true;
            // start直接启动即可：
            case StartType.Start: e.PlayCtrl(); return true;
            // 如果遇到不是secs和start的，直接返回false，表明到了下一个位置：
            case StartType.Progress:
            case StartType.End: break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }

        return false;
    }

    void SortEntries()
    {
        if (withElmsSorted) return;

        // 直接排序即可：
        withData.SortEntries();
        withElmsSorted = true;
    }

    // 在启动withs的时机是？
    enum WithsTiming
    {
        OnBegin,
        OnRunning,
        OnEnd,
    }
}

namespace EasyAniLib
{
    partial struct Ani
    {
        // 自动选择播放哪个：
        internal void PlayWithElm()
        {
            // 这里多判断下说明是with元素更友好：
            if (isExpired)
            {
                Log.Warning("With 元素在播放时已过期，已忽略");
                return;
            }

            // 此时restart都是always，但是Play With根据选择：
            if (isChain) PlayChain();
            // 其他任意生命周期都是Play:
            else Play();
        }
    }
}