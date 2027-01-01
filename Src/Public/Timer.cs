using System.Threading.Tasks;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
// 用Ani做底层封装实现的一个定时器：
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public static partial class Timer
    {
#region Create

        /// <summary>
        /// 创建一个用户手动管理生命周期的 Timer。
        /// 创建后不会自动启动，需要手动调用 Run()。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="cb">完成回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani Create<T>(float delay, AniAction<T> cb, T arg) => GetTimer(delay, Cb.From(cb, arg, nameof(Create)), null, TimerLifetime.Owned, default);

        /// <summary>
        /// 创建 Timer 的 object 版本：
        /// </summary>
        public static Ani Create(float delay, AniAction cb = null, object arg = null) => GetTimer(delay, Cb.From(cb, arg, null), null, TimerLifetime.Owned, default);

        /// <summary>
        /// 创建一个用户手动管理生命周期的事件型 Timer。
        /// 创建后不会自动启动，需要手动调用 Run()。
        /// 每次 root 阶段是否完成由 until 判断。
        /// </summary>
        /// <param name="until">阶段完成条件委托。返回 true 表示当前 root 阶段完成，触发回调。</param>
        /// <param name="cb">阶段完成后的回调。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="untilArg">传给 until 的参数。</param>
        /// <param name="arg">传给 cb 的参数。</param>
        public static Ani Create<T, U>(AniCond<T> until, AniAction<U> cb, T untilArg, U arg, float timeout = -1) => GetTimerUntil(CondCb.From(until, untilArg, nameof(Create)), Cb.From(cb, arg, nameof(Create)), timeout, null, TimerLifetime.Owned, default);

        /// <summary>
        /// Timer Until 创建的 object 版本：
        /// </summary>
        /// <returns></returns>
        public static Ani Create(AniCond until, AniAction cb = null, float timeout = -1, object untilArg = null, object arg = null) => GetTimerUntil(CondCb.From(until, untilArg, nameof(Create)), Cb.From(cb, arg, null), timeout, null, TimerLifetime.Owned, default);

        /// <summary>
        /// 创建一个用户手动管理生命周期的循环 Timer。
        /// 本质是 Create + Loop，每隔 delay 秒触发一次回调。
        /// 注意后续的Loop都没有until的版本，因为当条件满足后，就
        /// 反复为真，反复循环，每个Root阶段瞬间解开，当然你可以通过
        /// 某种方式再次锁上，但是实际中好像用到很少。如果需要用这种
        /// 功能，也可以后续自行调用即可：
        /// <code>Timer.Create(until, cb, untilArg, cbArg).Loop(rounds, out _);</code>
        /// </summary>
        /// <param name="delay">每次回调之间的延迟秒数。</param>
        /// <param name="cb">每次循环完成时的回调。</param>
        /// <param name="rounds">循环次数。-1 表示无限循环。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani Every<T>(float delay, AniAction<T> cb, T arg, int rounds = -1) => Create(delay, cb, arg).Loop(rounds);

        /// <summary>
        /// Repeat 的 object 参数版：
        /// </summary>
        public static Ani Every(float delay, AniAction cb, int rounds = -1, object arg = null) => Create(delay, cb, arg).Loop(rounds);

        /// <summary>
        /// 创建一个每秒触发一次的回调 Timer。
        /// </summary>
        /// <param name="cb">每秒触发的回调。</param>
        /// <param name="rounds">触发次数。-1 表示无限循环。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani EverySec<T>(AniAction<T> cb, T arg, int rounds = -1) => Every(1f, cb, arg, rounds);

        /// <summary>
        /// EverySec 的 object 参数版：
        /// </summary>
        public static Ani EverySec(AniAction cb, int rounds = -1, object arg = null) => Every(1f, cb, rounds, arg);

        /// <summary>
        /// 创建一个结束后就自动回收的 Timer。
        /// 创建后不会自动启动，需要手动调用 Run()。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="cb">完成回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani OneShot<T>(float delay, AniAction<T> cb, T arg) => GetTimer(delay, Cb.From(cb, arg, nameof(OneShot)), null, TimerLifetime.OneShot, default);

        /// <summary>
        /// OneShot 的 object 参数版：
        /// </summary>
        public static Ani OneShot(float delay, AniAction cb = null, object arg = null) => GetTimer(delay, Cb.From(cb, arg, null), null, TimerLifetime.OneShot, default);

        /// <summary>
        /// 创建一个结束后就自动回收的事件型 Timer。
        /// 创建后不会自动启动，需要手动调用 Run()。
        /// 每次 root 阶段是否完成由 until 判断。
        /// </summary>
        /// <param name="until">阶段完成条件委托。返回 true 表示当前 root 阶段完成，触发回调。</param>
        /// <param name="cb">阶段完成后的回调。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="untilArg">传给 until 的参数。</param>
        /// <param name="arg">传给 cb 的参数。</param>
        public static Ani OneShot<T, U>(AniCond<T> until, AniAction<U> cb, T untilArg, U arg, float timeout = -1) => GetTimerUntil(CondCb.From(until, untilArg, nameof(OneShot)), Cb.From(cb, arg, nameof(OneShot)), timeout, null, TimerLifetime.OneShot, default);

        /// <summary>
        /// OneShot 的 object 参数版：
        /// </summary> 
        public static Ani OneShot(AniCond until, AniAction cb = null, float timeout = -1, object untilArg = null, object arg = null) => GetTimerUntil(CondCb.From(until, untilArg, nameof(OneShot)), Cb.From(cb, arg, null), timeout, null, TimerLifetime.OneShot, default);

        /// <summary>
        /// 返回绑定持续时间的缓存 Timer。
        /// </summary>
        public static Ani Cache<T>(float duration, AniAction<T> cb, T arg, string id = null) => GetTimer(duration, Cb.From(cb, arg, nameof(Cache)), id, TimerLifetime.Cache, CacheType.Duration);

        /// <summary>
        /// 返回绑定持续时间的缓存 Timer 的 object 版：
        /// </summary>
        public static Ani Cache(float duration, AniAction cb = null, string id = null, object arg = null) => GetTimer(duration, Cb.From(cb, arg, null), id, TimerLifetime.Cache, CacheType.Duration);

        /// <summary>
        /// 返回绑定 <paramref name="until"/> 条件的缓存 Timer。
        /// </summary>
        public static Ani Cache<T, U>(AniCond<T> until, AniAction<U> cb, T untilArg, U arg, float timeout = -1, string id = null) => GetTimerUntil(CondCb.From(until, untilArg, nameof(Cache)), Cb.From(cb, arg, nameof(Cache)), timeout, id, TimerLifetime.Cache, CacheType.Until);

        /// <summary>
        /// Cache until 的 object 版：
        /// </summary>
        public static Ani Cache(AniCond until, AniAction cb = null, float timeout = -1, string id = null, object untilArg = null, object arg = null) => GetTimerUntil(CondCb.From(until, untilArg, nameof(Cache)), Cb.From(cb, arg, null), timeout, id, TimerLifetime.Cache, CacheType.Until);

#endregion

        // 注意，直接Run的都是OneShot的（除非是RunCache），这点在函数名中没有体现，因为如果是Owned生命周期，
        // 那么一般临时使用下Time.Run不会再管这个返回值了，所以可能会泄露，那么默认的Run系列都是OneShot的，
        // 这点要特别注意：

#region Run

        /// <summary>
        /// 直接启动一个 OneShot 的 Timer。
        /// 等价于 OneShot(delay, cb, arg).Run()。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="cb">完成回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani Run<T>(float delay, AniAction<T> cb, T arg) => OneShot(delay, cb, arg).Run();

        /// <summary>
        /// Run 的 object 参数版：
        /// </summary>  
        public static Ani Run(float delay, AniAction cb = null, object arg = null) => OneShot(delay, cb, arg).Run();

        /// <summary>
        /// 直接启动一个事件型 OneShot Timer。
        /// 等价于 OneShot(until, cb, timeout, untilArg, cbArg).Run()。
        /// </summary>
        /// <param name="until">阶段完成条件委托。返回 true 表示当前 root 阶段完成，触发回调。</param>
        /// <param name="cb">阶段完成后的回调。</param>
        /// <param name="timeout">until的超时控制是？-1 表示不启用。</param>
        /// <param name="untilArg">传给 until 的参数。</param>
        /// <param name="arg">传给 cb 的参数。</param>
        public static Ani Run<T, U>(AniCond<T> until, AniAction<U> cb, T untilArg, U arg, float timeout = -1) => OneShot(until, cb, untilArg, arg, timeout).Run();

        /// <summary>
        /// Run until 的 object 参数版：
        /// </summary>   
        public static Ani Run(AniCond until, AniAction cb = null, float timeout = -1, object untilArg = null, object cbArg = null) => OneShot(until, cb, timeout, untilArg, cbArg).Run();

        /// <summary>
        /// 直接启动一个 OneShot 的循环 Timer。
        /// 等价于 OneShotLoop(delay, cb, rounds, arg).Run()。
        /// </summary>
        /// <param name="delay">每次回调之间的延迟秒数。</param>
        /// <param name="cb">每次循环完成时的回调。</param>
        /// <param name="rounds">循环次数。-1 表示无限循环。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani RunEvery<T>(float delay, AniAction<T> cb, T arg, int rounds = -1) => Every(delay, cb, arg, rounds).OneShotRaw().Run();

        /// <summary>
        /// RunLoop 的 object 参数版：
        /// </summary>    
        public static Ani RunEvery(float delay, AniAction cb, int rounds = -1, object arg = null) => Every(delay, cb, rounds, arg).OneShotRaw().Run();

        /// <summary>
        /// 直接启动一个每秒触发一次的 Timer。
        /// </summary>
        /// <param name="cb">每秒触发的回调。</param>
        /// <param name="rounds">触发次数。-1 表示无限循环。</param>
        /// <param name="arg">传给回调的参数。</param>
        public static Ani RunEverySec<T>(AniAction<T> cb, T arg, int rounds = -1) => EverySec(cb, arg, rounds).OneShotRaw().Run();

        /// <summary>
        /// RunEverySec 的 object 参数版：
        /// </summary>     
        public static Ani RunEverySec(AniAction cb, int rounds = -1, object arg = null) => EverySec(cb, rounds, arg).OneShotRaw().Run();

        /// <summary>
        /// 直接启动一个 Cache Timer（按 duration 缓存）。
        /// 等价于 <c>Cache(duration, cb, arg, id).Run(restart)</c>。
        /// 同一 <paramref name="duration"/> + <paramref name="id"/> 复用同一个缓存 Timer。
        /// </summary>
        /// <param name="duration">持续时间（秒）。</param>
        /// <param name="cb">完成回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        /// <param name="id">缓存区分 id，同一 duration 下用于开多个独立缓存。默认 null。</param>
        public static Ani RunCache<T>(float duration, AniAction<T> cb, T arg, string id = null)
            => Cache(duration, cb, arg, id).Run();

        /// <summary>
        /// RunCache 的 object 参数版：
        /// </summary>
        public static Ani RunCache(float duration, AniAction cb = null, string id = null, object arg = null)
            => Cache(duration, cb, id, arg).Run();

        /// <summary>
        /// 直接启动一个 Cache Timer（按 until 条件缓存）。
        /// 等价于 <c>Cache(until, cb, untilArg, arg, timeout, id).Run(restart)</c>。
        /// 同一 <paramref name="until"/> + <paramref name="timeout"/> + <paramref name="id"/> 复用同一个缓存 Timer。
        /// </summary>
        /// <param name="until">阶段完成条件委托。返回 true 表示当前 root 阶段完成，触发回调。</param>
        /// <param name="cb">阶段完成后的回调。</param>
        /// <param name="untilArg">传给 until 的参数。</param>
        /// <param name="arg">传给 cb 的参数。</param>
        /// <param name="timeout">until 的超时控制；-1 表示不启用。</param>
        /// <param name="id">缓存区分 id，默认 null。</param>
        public static Ani RunCache<T, U>(AniCond<T> until, AniAction<U> cb, T untilArg, U arg, float timeout = -1, string id = null)
            => Cache(until, cb, untilArg, arg, timeout, id).Run();

        /// <summary>
        /// RunCache until 的 object 参数版：
        /// </summary>
        public static Ani RunCache(AniCond until, AniAction cb = null, float timeout = -1, string id = null, object untilArg = null, object arg = null)
            => Cache(until, cb, timeout, id, untilArg, arg).Run();

#endregion

#region Async

        /// <summary>
        /// 创建一个等待若干秒的协程指令（供 <c>yield return</c> 使用）。
        /// <para/>
        /// 内部创建一个一次性 Timer Ani 并自动开始播放，返回的指令在其完成时结束等待。
        /// 等价于 <c>GetTimer(secs, default, true).Run().AwaitComplete()</c>。
        /// <para/>
        /// 使用示例：<c>yield return EasyAni.Wait(1f);</c>
        /// </summary>
        /// <param name="secs">等待秒数。</param>
        public static CustomYieldInstruction Wait(float secs) => GetTimer(secs, default, null, TimerLifetime.OneShot, default).Run().AwaitExpired();

        /// <summary>
        /// 创建一个等待若干秒的异步任务（供 <c>await</c> 使用）。
        /// <para/>
        /// 内部创建一个一次性 Timer Ani 并自动开始播放，返回的 Task 在其完成时完成。
        /// 等价于 <c>GetTimer(secs, default, true).Run().AwaitCompleteAsync()</c>。
        /// <para/>
        /// 使用示例：<c>await EasyAni.WaitAsync(1f);</c>
        /// </summary>
        /// <param name="secs">等待秒数。</param>
        public static Task WaitAsync(float secs) => GetTimer(secs, default, null, TimerLifetime.OneShot, default).Run().AwaitCompleteAsync();

#endregion
    }

    partial struct Ani
    {
        /// <summary>
        /// 当前 OneShot Timer 是否正在运行？等价于 isAlive，等待的
        /// 语义化表达：
        /// </summary>
        public bool isWaiting => isAlive;

        /// <summary>
        /// 是否正在冷却中？用于设置一个Timer是否正在冷却的语义化表达：
        /// <code>
        /// if (cdTimer.coolingDown) return;
        /// 
        /// cdTimer = Timer.Run(cd);
        /// </code>
        /// </summary>
        public bool coolingDown => isAlive;

        /// <summary>
        /// 语义化函数，Run 就是 Ani 的 Play，一般用于 Timer 的语义化启动。
        /// </summary>
        /// <param name="restart">播放时的重启策略。</param>
        public Ani Run(Restart restart = Restart.Always) => Play(restart);

        /// <summary>
        /// Run 的 Safe 版本，可以处理 Null 的 Timer。见 <see cref="Ani.SafeRun"/>
        /// </summary>
        /// <param name="restart"></param>
        /// <returns></returns>
        public void SafeRun(Restart restart = Restart.Always) => SafePlay(restart);
    }
}