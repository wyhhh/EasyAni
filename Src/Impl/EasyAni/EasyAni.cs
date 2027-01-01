using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EasyAniLib
{
    partial class EasyAni
    {
#region Anis

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void InitImpl(int fixedCap, int updateCap, int lateCap,
            int coreCap, int stageCap, int arcTableCap, int cubicSplineCap, int vec3ListCap,
            int yieldCap, bool safeMode, string method)
        {
            if (fixedCap < 0 || updateCap < 0 || lateCap < 0 || coreCap < 0 || stageCap < 0
                || arcTableCap < 0 || cubicSplineCap < 0 || vec3ListCap < 0 || yieldCap < 0)
                throw Log.NewArgumentOutOfRangeException(null,
                    $"在设置 {nameof(EasyAni)}.{method} 时对象池容量参数不能小于0");

#if UNITY_EDITOR && !UNITY_7000_0_OR_NEWER
            CleatStatics();
#endif
            // 这里就是不能二次初始化，不管是已经访问了任何的使用Scheduler的操作
            // 或者已经初始化Init过一次，都算报错：
            if (Scheduler.isInit) throw Log.NewInvalidOperationException($"{nameof(EasyAni)}.{nameof(Init)} 不能二次初始化或在访问了 {nameof(Scheduler)} 的任何操作后初始化，请检查");

            EasyAni.safeMode = safeMode;

            Scheduler.Init(fixedCap, updateCap, lateCap);

            Pools.AllocAndFillPools(coreCap, stageCap, arcTableCap,
                cubicSplineCap, vec3ListCap, yieldCap);

            Log.Info($"🍓 EasyAni 初始化完毕 =>（{method}）");
        }

        // 在Unity7版本加上特性就可以自动清理了：
#if UNITY_EDITOR && !UNITY_7000_0_OR_NEWER
        /// <summary>
        /// 当 Unity 设置在每次 Play 时不加载 Domain 时，那么静态变量便不会清除，所以需要手动调用下。
        /// 但是发布后就没这个问题，所以只在编辑器中使用。
        /// </summary>
        static void CleatStatics()
        {
            /* EasyAni: */
            ctrlKeysHinted = false;
            speedKeysHinted = false;
            ctxClearOnReset = false;

            /* Cache: */
            Cache.Group_ForEachSafe_InUse = false;
            Cache.Group_ForEachAllSafe_InUse = false;
            Cache.EasyAni_ForEachAll_InUse = false;

            /* Scheduler: */
            Scheduler._ins = null;

            /* Pools: */
            Pools.ClearStatics();

            /* Ani: */
            Ani.cacheDict.Clear();
            Ani.globalDict.Clear();
            
            /* PoolMgr： */
            PoolMgr.poolMgrDict.Clear();

            /* Group: */
            // 每次清空sn：
            Group.oneByOneSn = 0;
            Group.sequenceSn = 0;
            Group.groupSn = 0;

            /* Events Listener: */
            listenerDict_editor.Clear();

            /* Ctrler Editor: */
            EasyAniCtrlerEditor.ClearStatics();

            /* Scheduler Editor: */
            SchedulerEditor.ClearStatics();

            /* Preset: */
            NumCache.cache = null;
        }

#endif

        static int PauseAllImpl(Filter filter)
        {
            Log.Info($"{nameof(EasyAni)}: {nameof(PauseAll)} 会永久暂停所有匹配的 Ani，直到手动 {nameof(ResumeAll)}。" +
                     $"如果只想暂停某一组，用 {nameof(Filter)} 缩小范围。");
            return ForEachAllImpl(static ani => Group.PauseAny(ani, -1, default, false, false), filter);
        }

        static int PauseAllImpl(float duration, Filter filter, bool repause)
        {
            Log.Info($"{nameof(EasyAni)}: {nameof(PauseAll)} 会暂停所有匹配的 Ani {duration} 秒后自动恢复。" +
                     $"已暂停的 Ani 是否重新计时由 repause={repause} 决定。" +
                     $"如果只想暂停某一组，用 {nameof(Filter)} 缩小范围。");
            return ForEachAllImpl(static c => Group.PauseAny(c.ani, c.arg.duration, default, c.arg.repause, false), (duration, repause), filter);
        }

        static int PauseAllImpl<T>(AniCond<T> until, T arg, Filter filter, bool repause)
        {
            Log.Info($"{nameof(EasyAni)}: {nameof(PauseAll)} 会暂停所有匹配的 Ani，直到 until 条件满足后恢复。" +
                     $"已暂停的 Ani 是否重新计算条件由 repause={repause} 决定。" +
                     $"如果只想暂停某一组，用 {nameof(Filter)} 缩小范围。");
            return ForEachAllImpl(static c => Group.PauseAny(c.ani, -1, c.arg.Item1, c.arg.repause, false), (CondCb.From(until, arg, nameof(PauseAll)), repause), filter);
        }

        static int PlayAllImpl(Restart restart, Filter filter)
        {
            Log.Info($"{nameof(EasyAni)}: {nameof(PlayAll)} 会重启所有匹配的 Ani（包括已在播放的）。" +
                     $"如果只想播放未启动的，用 {nameof(Filter)} 缩小范围（如 {nameof(Filter)}.{nameof(Filter.Ani)}）。");

            return restart switch
            {
                // 虽然说遍历的元素都是在调度列表中的，但是不代表你调这个方法时
                // 处于调度中，所以还是用Auto就行：
                Restart.Always => ForEachAllImpl(static ani => Group.PlayAny(ani, Restart.Always, false), filter),
                Restart.IfActive => ForEachAllImpl(static ani => Group.PlayAny(ani, Restart.IfActive, false), filter),
                Restart.IfPaused => ForEachAllImpl(static ani => Group.PlayAny(ani, Restart.IfPaused, false), filter),
                Restart.Never => ForEachAllImpl(static ani => Group.PlayAny(ani, Restart.Never, false), filter),
                _ => 0
            };
        }

        static int PauseAllImpl(AniCond until, Filter filter, bool repause, object arg)
        {
            Log.Info($"{nameof(EasyAni)}: {nameof(PauseAll)} 会暂停所有匹配的 Ani，直到 until 条件满足后恢复。" +
                     $"已暂停的 Ani 是否重新计算条件由 repause={repause} 决定。" +
                     $"如果只想暂停某一组，用 {nameof(Filter)} 缩小范围。");
            return ForEachAllImpl(static c => Group.PauseAny(c.ani, -1, c.arg.Item1, c.arg.repause, false), (CondCb.From(until, arg, nameof(PauseAll)), repause), filter);
        }

        static int ResumeAllImpl(Filter filter)
        {
            Log.Info($"{nameof(EasyAni)}: {nameof(ResumeAll)} 会恢复所有匹配的 Ani（包括未暂停的，对未暂停的无影响）。" +
                     $"如果只想恢复某一组，用 {nameof(Filter)} 缩小范围。");
            return ForEachAllImpl(static ani => Group.ResumeAny(ani, false), filter);
        }

        static int StopAllImpl(Filter filter)
        {
            Log.Warning($"{nameof(EasyAni)}: {nameof(StopAll)} 会停止所有匹配的 Ani（包括正在运行的）。" +
                        $"已 Stop 的 Ani 不会自动 Dispose，需要 {nameof(DisposeAll)} 或手动 Dispose。" +
                        $"如果只想停某一组，用 {nameof(Filter)} 缩小范围（如 {nameof(Filter)}.{nameof(Filter.Ani)}）。 *全部 {nameof(Ani.Stop)} 可能会改变程序逻辑，慎用。");
            return ForEachAllImpl(static ani => Group.StopAny(ani, false), filter);
        }

        static int CompleteAllImpl(Filter filter, bool hideGo)
        {
            Log.Warning($"{nameof(EasyAni)}: {nameof(CompleteAll)} 会直接把所有匹配的 Ani 走到终点并触发 OnComplete/OnEnd（hideGo={hideGo} 时隐藏宿主）。" +
                        $"依赖进度的逻辑会被跳过，可能触发本不该触发的完成回调。" +
                        $"如果只想完成某一组，用 {nameof(Filter)} 缩小范围。 *全部 {nameof(Ani.Complete)} 可能会改变程序逻辑，慎用。");
            return ForEachAllImpl(static c => Group.CompleteAny(c.ani, c.arg, false), hideGo, filter);
        }

        static int RewindAllImpl(Filter filter, bool pause)
        {
            Log.Warning($"{nameof(EasyAni)}: {nameof(RewindAll)} 会把所有匹配的 Ani 倒带到起点（pause={pause} 时倒带后暂停）。" +
                        $"正在运行的 Ani 会被重置到起点，可能影响依赖其进度的逻辑。" +
                        $"如果只想倒带某一组，用 {nameof(Filter)} 缩小范围。");
            return ForEachAllImpl(static c => Group.RewindAny(c.ani, c.arg, false), pause, filter);
        }

        // 如果为null，提前退出：
        static int ForEachAllImpl(Action<Ani> cb, Filter filter)
        {
            if (cb == null) return 0;

            using var _ = new NestingGuard(GuardType.EasyAniForEachAll, nameof(ForEachAll));

            return ForEachAllRaw(cb, filter);
        }

        static int DisposeAllImpl(Filter filter)
        {
            Log.Warning($"{nameof(EasyAni)}: {nameof(DisposeAll)} 会销毁所有匹配的 Ani。" +
                        $"销毁后 Ani 句柄过期，再操作是未定义行为；正在运行的 Ani 不会触发 OnComplete。" +
                        $"如果只想销毁某一组，用 {nameof(Filter)} 缩小范围（如 {nameof(Filter)}.{nameof(Filter.Ani)}）。 *全部 {nameof(Ani.Dispose)} 可能会改变程序逻辑，慎用。");

            // 同步清理以下：
            Ani.ClearCaches();
            Ani.ClearGlobals();
            Ani.ClearPoolMgrs();

            return ForEachAllImpl(static ani =>
            {
                // 这里不能包含withs，因为这些元素是从core中维护的
                // 所以导致会重复dispose：
                Group.DisposeAny(ani, false);
            },  filter);
        }

        static int ForEachAllImpl<T>(AniAction<T> cb, T arg, Filter filter)
        {
            if (cb == null) return 0;

            using var _ = new NestingGuard(GuardType.EasyAniForEachAll, nameof(ForEachAll));
            return ForEachAllRaw(cb, arg, filter);
        }

        static int ForEachAllRaw<T>(AniAction<T> cb, T arg, Filter filter)
        {
            var processed = 0;

            foreach (var active in Cache.Get_EasyAniForEachAll_Cache(Pools.corePool.rentSet))
                if (ShouldProcess(active, filter))
                    InvokeAndAddProcessed(active, cb, arg, ref processed);

            return processed;
        }

        // 返回生效多少个：
        static int ForEachAllRaw(Action<Ani> cb, Filter filter)
        {
            var processed = 0;

            foreach (var active in Cache.Get_EasyAniForEachAll_Cache(Pools.corePool.rentSet))
                if (ShouldProcess(active, filter))
                    InvokeAndAddProcessed(active, cb, ref processed);

            return processed;
        }

        static bool ShouldProcess(AniCore active, Filter filter) => filter switch
        {
            Filter.Ani => !active.isTimer,
            Filter.Timer => active.isTimer,
            Filter.All => true,
#if UNITY_EDITOR
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, null),
#else
             _ => true,
#endif
        };

        static void InvokeAndAddProcessed<T>(AniCore active, AniAction<T> cb, T arg, ref int processed)
        {
            cb(new(active, arg));
            processed++;
        }

        static void InvokeAndAddProcessed(AniCore active, Action<Ani> cb, ref int processed)
        {
            cb(active);
            processed++;
        }

#endregion

        // 这里用来记录go事件监听器情况：

#region EventsListener

#if UNITY_EDITOR
        // key是go的instanceID，对应着唯一一个listener
        internal static readonly Dictionary<int, __EventsListener__> listenerDict_editor = new();

        // 这里实现全部加上这个标记，这样caller不用再加了也会在发布后被剔除了：
        // 这里用hash 而不用 instantID，因为那会多一个判断：
        static void AddListenerToDict_Editor(__EventsListener__ listener) => listenerDict_editor.Add(listener.gameObject.GetHashCode(), listener);
        static void RemoveListenerFromDict_Editor(__EventsListener__ listener) => listenerDict_editor.Remove(listener.gameObject.GetHashCode());
#endif

        // 挂载在 GameObject 上，用于在该物体销毁时释放所有注册的 Ani。
        // 对于这个绑定在go上的mb，是一个一对多的关系，就是一个这个listener
        // 可以在这个go销毁时让在上面设置了的全部删除：
        // 下划线表示不直接使用这个类：
        internal sealed class __EventsListener__ : MonoBehaviour
        {
            // 我们先初始化三个空的数组，这样不需要额外alloc：
            internal RefList<AniCore> enableList = new(0),
                disableList = new(0),
                destroyList = new(0);

            // 订阅者数量，即全list的counts之和：
            internal int subscriberCount => enableList.Count + disableList.Count + destroyList.Count;

            internal void RegisterEnable(AniCore core)
            {
#if UNITY_EDITOR
                // 保证不重复：
                Assert.That(!Contains(ref enableList, core) && core.lifetime is not Lifetime.Pool);
#endif

                enableList.Add(core);
            }

            internal void RegisterDisable(AniCore core)
            {
#if UNITY_EDITOR
                Assert.That(!Contains(ref disableList, core) && core.lifetime is not Lifetime.Pool);
#endif

                disableList.Add(core);
            }

            internal void RegisterDestroy(AniCore core)
            {
#if UNITY_EDITOR
                // 这里一定不会重复添加：
                // 同时生命周期一定不是Pool和Chain，因为它们的Dispose不能单独调用：
                Assert.That(!Contains(ref destroyList, core) && core.lifetime is not Lifetime.Pool);
#endif

                destroyList.Add(core);
            }

            // 三个反注册的方法，它们在调用时一定都有，因为前三个维护了变量记录着有无，
            // 最后一个在编辑器下必然有：
            internal void UnregisterEnable(AniCore core) => UnregisterList(ref enableList, core);
            internal void UnregisterDisable(AniCore core) => UnregisterList(ref disableList, core);
            internal void UnregisterDestroy(AniCore core) => UnregisterList(ref destroyList, core);

            void UnregisterList(ref RefList<AniCore> list, AniCore core)
            {
                // 这里我们需要遍历找到对于下标先：
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i].Equals(core))
                    {
                        // 然后调用这个O1的删除方法即可：
                        list.RemoveAt_Unchecked(i);
                        return;
                    }
                }

#if UNITY_EDITOR
                // 这里就是说一定能找到要删除的元素，不然就会到这里报错：
                throw new Exception($"GameObject \"{gameObject.name}\" 在调用 {nameof(UnregisterList)} 找不到要删除的元素");
#endif
            }

#if UNITY_EDITOR
            // 每次启动时添加到这个map中方便Debug：
            void Awake() => AddListenerToDict_Editor(this);
#endif
            // 启用事件：
            void OnEnable()
            {
                foreach (var core in enableList)
                {
                    // 一定不会过期，因为会自动删除：
                    Assert.That(core.lifetime != Lifetime.Pool);

                    // 直接操作对应的函数即可：
                    switch (core.enableOp)
                    {
                        case EnableOp.PlayRestartAlways: Group.PlayAny(core, Restart.Always, true); break;
                        case EnableOp.PlayRestartIfPlaying: Group.PlayAny(core, Restart.IfActive, true); break;
                        case EnableOp.PlayRestartIfPaused: Group.PlayAny(core, Restart.IfPaused, true); break;
                        case EnableOp.PlayRestartNever: Group.PlayAny(core, Restart.Never, true); break;
                        case EnableOp.Resume: Group.ResumeAny(core, true); break;
                        case EnableOp.Complete: Group.CompleteAny(core, false, true); break;
                        case EnableOp.Rewind: Group.RewindAny(core, true, true); break;
                        // 剩下的比如None都是未被期待的情况：
                        default: throw new Exception("unexpected path");
                    }
                }
            }

            // 启用事件：
            void OnDisable()
            {
                foreach (var core in disableList)
                {
                    Assert.That(core.lifetime != Lifetime.Pool);

                    switch (core.disableOp)
                    {
                        case DisableOp.Pause: Group.PauseAny(core, -1, default, false, true); break;
                        case DisableOp.Dispose: Group.DisposeAny(core, true); break;
                        case DisableOp.Complete: Group.CompleteAny(core, false, true); break;
                        // 这里是先complete再dispose：
                        case DisableOp.CompleteDispose:
                            Group.CompleteAny(core, false, true);
                            Group.DisposeAny(core, true);
                            break;
                        case DisableOp.Rewind: Group.RewindAny(core, true, true); break;
                        case DisableOp.RewindDispose:
                            Group.RewindAny(core, true, true);
                            Group.DisposeAny(core, true);
                            break;
                        default: throw new Exception("unexpected path");
                    }
                }
            }

            void OnDestroy()
            {
                // 使用通用的dispose any：
                foreach (var core in destroyList)
                {
                    // 其次必然不是Pool，但是添加时就没有，然后对于Pool元素
                    // 只能由对象池生成，就是说出身是Pool元素，终身是，不可能
                    // 由一个非Pool的转变而来：
                    // 然后一定是这个行为：
                    Assert.That(core.lifetime is not Lifetime.Pool &&
                                // 目前只有Dispose：
                                core.destroyOp == DestroyOp.Dispose);

                    // 如果是正常的Destroy或load scene一类的，那么只会在帧末尾调用这个方法，
                    // 但是如果是Destroy Immediate，那么这个方法会立马调用，所以还得用Auto：
                    Group.DisposeAny(core, true);
                }

#if UNITY_EDITOR
                // Destroy 了就清除这个 list，因为 go 已经不存在，这个列表也没必要维护了：
                // 正常说 go 销毁后不能再通过检视器访问了，但出于逻辑的完整性还是写上：
                // goAniList_editor.Clear();

                RemoveListenerFromDict_Editor(this); // 销毁后从map删除：
#endif
            }

#if UNITY_EDITOR
            // 这里的比较不应该直接用==，因为可能core相等但stage idx不等，
            static bool Contains(ref RefList<AniCore> list, AniCore core)
            {
                foreach (var aniCore in list)
                    if (aniCore.Equals(core))
                        return true;

                return false;
            }
#endif
        }

#endregion
    }
}