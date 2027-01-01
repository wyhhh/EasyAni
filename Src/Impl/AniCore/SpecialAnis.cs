using System;
using UnityEngine;

namespace EasyAniLib
{
    // 特殊的Ani有3类，这里、Timer和Carrier，它们都需要删除Group：
    partial struct Ani
    {
#region Chain

        // 所谓wait node，就是为了实现插入一个wait功能
        // 但是本质还是用Ani承载：
        // 这里只会被chain使用：
        internal static Ani GetWaitNode(float wait)
        {
            // interval必须大于0
            Assert.That(wait > 0);

            // 计算上一个元素的relative相对进度时本身是算的混合的进度
            // 所以理论上用delay或duration都可以，但是这里就用duration了：
            // 其实还有点是duration不能为0，所以只用delay还需要把duration设置一个
            // 很小的值，没必要：
            var ani = Wait(wait);

            ani.core.aniType = AniType.WaitNode;

#if UNITY_EDITOR
            ani.name = $"*ChainWaitNode({wait}s)";
#endif
            return ani;
        }

        // 这里cb可以为null，那么就是不执行，相当于一个空节点： 
        // 是否设置节点类型？如果是with的callback ani使用，那么不需要设置
        // 因为这个设置会导致在调用回调时传参为session header，而with是没有这个
        // 的：
        // 可能被chain和with使用，那么都叫节点也没错：
        // 这个set type在public API中不应该设置，因为本身就是归用户管理了：
        internal static Ani GetCallbackNode(Cb cb)
        {
            var ani = RootCbStage(cb);

            ani.core.aniType = AniType.Callback;

#if UNITY_EDITOR
            ani.name = "*Callback";
#endif

            return ani;
        }

        // 创建任意秒数的 Stage 动画。duration 1仅做占位使用：
        // 用于构造承载特殊功能的 Ani，例如Timer。
        internal static Ani RootMinDuration(GameObject go) => Stage(MinTime, go);

        Ani SubMinDuration() => Stage(MinTime);

        internal static Ani OneShotMinDuration(GameObject go) => OneShot(MinTime, go);

#endregion

#region With

        internal static Ani GetCallbackElm(Cb cb)
        {
            var ani = RootCbStage(cb);

            // cb elm类型：
            ani.core.aniType = AniType.CallbackElm;

#if UNITY_EDITOR
            ani.name = "*CallbackElm";
#endif

            return ani;
        }

#endregion

#region Stage

        // 设置一个最小的时间，这样可以在用户把skip play 关掉后还能生效：
        static Ani RootCbStage(Cb cb, GameObject go = null) => RootMinDuration(go).SetStageCb(cb);

        Ani CbStage(Cb cb) => SubMinDuration().SetStageCb(cb);

        // 这里统一用stage start事件：
        Ani SetStageCb(Cb cb)
        {
            OnStageStartImpl(cb);
            _Stage().skipPlay = true;
            return this;
        }

#endregion

#region Container

        //  容器Ani：
        internal static Ani GetContainerAni(string name)
        {
            var ani = Empty();
            ani.name = name;
            // 特殊的容器类型：
            ani.core.aniType = AniType.Container;

            return ani;
        }

#endregion
    }

    static class Carrier
    {
        // 获得ChainSecs的Carrier：
        // toPlay：需要启动的AniCore：
        // 这里不处理0的情况，应该在外面直接处理：
        // 此时play with传啥都可以，因为用不到，实际chain node运行时使用内部session保存的值：
        internal static Ani StartChainDelay(float delay, Ani toPlay) => StartCarrier(delay, toPlay, AniType.ChainDelayCarrier);

        internal static Ani StartWithDelay(float delay, Ctrl toPlay) => StartCarrier(delay, toPlay, AniType.WithDelayCarrier);

        // group的需要restart 下次启动要用：
        internal static Ani StartGroupDelay(float delay, Ctrl toPlay, Restart restart, bool includeWiths) => StartCarrier(delay, toPlay, AniType.GroupDelayCarrier, restart, includeWiths);

        // 这里就是一个chain secs和with secs的内部实现：
        // 返回carrier：
        static Ani StartCarrier(float delay, Ctrl toPlay, AniType aniType, Restart restart = default, bool includeWiths = true)
        {
            // 首先假定这个delay一定是大于等于0的：
            Assert.That(delay >= 0);

            var carrier = GetEmptyCarrier(delay, aniType);

            // 每次只在Editor中设置：
#if UNITY_EDITOR
            carrier.name = $"{aniType}-{toPlay.name} ";
#endif

            // 只有这三种可能性，设置ctx：
            carrier.core.carrierCtx = aniType switch
            {
                AniType.ChainDelayCarrier => CarrierCtx.FromChainDelay(toPlay),
                AniType.WithDelayCarrier => CarrierCtx.FromWithDelay(toPlay),
                AniType.GroupDelayCarrier => CarrierCtx.FromGroupDelay(toPlay, restart, includeWiths),
                _ => throw new ArgumentOutOfRangeException(nameof(aniType), aniType, null)
            };

            // 然后再把carrier启动即可：
            carrier.core.Play(true, true, false);
            return carrier;
        }

        // 这就是保证这个delay一定不为0，如果为0，那么为了第一时间启动
        // 后续任务，会在调用Carrier上层接口时直接启动，而这里是专为非
        // 0 Delay设计使用的：
        // flag：名字的标志：
        // +delay意思是用阶段Delay来实现的delay延时功能：
        static Ani GetEmptyCarrier(float delay, AniType aniType)
        {
            Assert.That(delay > 0);

            // 注意这里需要支持one shot和永久的：
            var ani = Ani.OneShotMinDuration(null);
            ani.core.aniType = aniType;

            // 获得当前的stage：
            var stage = ani._Stage();

            // 然后我们使用底层实现小小优化下性能：
            // 设置delay：
            Ani.DelayImpl(stage, delay);
            // 然后我们只跳过play，这样不做无用功：
            stage.skipPlay = true;
            return ani;
        }
    }

// 用来记录Carrier的实现：
    internal struct CarrierCtx
    {
        // 当使用chain secs时用的Ani：
        Ctrl payload;
        internal CarrierType type;
        // 这个目前只给group的用，当delay结束后需要传参：
        Restart restart;
        bool includeWiths;

        // 这里为什么需要aniVersion，因为本身这个操作是一个将来时态，很有可能在操作这个
        // aniCore时原先的Ani已经调用了比如Dispose或自动OneShot导致过期了：
        internal static CarrierCtx FromChainDelay(Ctrl ani) => new()
        {
            type = CarrierType.ChainDelay,
            payload = ani
        };

        internal static CarrierCtx FromWithDelay(Ctrl ctrl) => new()
        {
            type = CarrierType.WithDelay,
            payload = ctrl
        };

        internal static CarrierCtx FromGroupDelay(Ctrl group, Restart restart, bool includeWiths) => new()
        {
            type = CarrierType.GroupDelay,
            payload = group,
            restart = restart,
            includeWiths = includeWiths
        };

        internal void OnDelayOver(AniCore core)
        {
            switch (type)
            {
                // 如果没有使用carrier，那么直接返回：
                case CarrierType.None: return;
                case CarrierType.ChainDelay:
                    // 这里一定是ani：
                    Assert.That(payload.isAni);

                    PlayChainNode(core, payload.ani);
                    break;
                case CarrierType.WithDelay: payload.PlayCtrl(); break;
                case CarrierType.GroupDelay:
                    // 这里一定是group：
                    Assert.That(payload.isGroup);
                    // 然后调delay over即可;
                    payload.group.groupCore.OnDelayOver(restart, includeWiths);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }

        // 这里把实现暴露出来，给当delay为0时使用：
        static void PlayChainNode(AniCore core, Ani toPlay)
        {
            if (toPlay.isExpired)
            {
                // 这里给个警告：
                Log.Warning($"Ani \"{core.name}\" 在使用 {nameof(Ani.ChainDelay)} 时 Play 下一个元素时该元素过期，已忽略");
                return;
            }

            // 把PlayChain传递下去：
            // 这里还需要再传aniVersion，因为可能调用时已经Busy了
            // 或者说必定是Busy的，因为就是在Scheduler执行这个Carrier时
            // 调用下一个Core的，比如在正常的Delay不为0时，如果Delay为0
            // 那可能不是Busy的，直接在用户的Update或什么时机中调用了这个
            // 方法ChainSecsOnDelayOver：
            Scheduler.SendPlayNodeCmd(toPlay);
        }
    }

    partial class Timer
    {
#region Create

        // 它的生命周期周期只有这三个：
        enum TimerLifetime
        {
            Owned,
            OneShot,
            Cache
        }

        // 这里还是要用duration实现delay，而不能像carrier一样skip play，因为为了
        // 实现loop，需要用到stage complete，此时就不能再skip了，因为这样就不会走
        // stage后面的逻辑了：
        static Ani GetTimer(float delay, Cb cb, string id, TimerLifetime lifetime, CacheType cacheType) => GetTimerImpl(cb, default, delay, -1, id, lifetime, cacheType);

        // until版：
        static Ani GetTimerUntil(CondCb until, Cb cb, float timeout, string id, TimerLifetime lifetime, CacheType cacheType) => GetTimerImpl(cb, until, -1, timeout, id, lifetime, cacheType);

        static Ani GetTimerImpl(Cb cb, CondCb until, float delay, float timeout, 
            string id, TimerLifetime lifetime, CacheType cacheType)
        {
            // 只有在不为-1时才判断：
            if (delay != -1 && delay <= 0)
                throw Log.NewArgumentOutOfRangeException(nameof(delay), $"在创建 Timer 时 {nameof(delay)} 不能小于等于 0，请检查");

            var first = true;

            // 先区分cache和非cache，再区分one shot：
            var ani = lifetime == TimerLifetime.Cache ?
                Ani.CacheAndSet(out first, null, cacheType, null, 0, until, delay, timeout, id)
                : Ani.RootStage(null, until: until, duration: delay, timeout: timeout);

            // 这个first为了兼容cache，那么它只需要设置一次即可：
            if (first)
            {
                // 然后别忘了设置timer类型：
                ani.core.aniType = AniType.Timer;

                // 如果是one shot，再设置下即可：
                if (lifetime == TimerLifetime.OneShot) ani.OneShotRaw();

                ani.OnStageCompleteImpl(cb);

                // 要么delay不为-1，要么until不为null
                Assert.That(delay != -1 || !until.isNull);

#if UNITY_EDITOR
                // 设置Until Timer名字，这里只要delay不为-1就是until类型：
                ani.name = delay != -1 ? GetTimerName(delay, lifetime) : GetUntilTimerName(lifetime);
#endif
            }

            return ani;
        }

        // 设置Timer名字：
        static string GetTimerName(float delay, TimerLifetime lifetime) => $"*Timer{lifetime}({delay}s)";

        // 这个是获取Until类型的Timer的名字：
        static string GetUntilTimerName(TimerLifetime lifetime) => $"*Timer{lifetime}(Until)";

#endregion
    }
}