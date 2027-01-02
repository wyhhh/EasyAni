using System;
using System.Collections.Generic;
using EasyAniLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cache = EasyAniLib.Cache;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

#if UNITY_7000_0_OR_NEWER
[AutoStaticsCleanup]
#endif
internal sealed partial class Scheduler : MonoBehaviour
{
    // 三个核心调度列表：
    internal FixedSyncList fixedList;
    internal IdxSyncList updateList, lateList;

    // 一个暂停列表，存储着正在暂停的动画：
    internal IdxSyncList pauseList;
    Queue<Cmd> cmdQueue; // 命令队列，专用于执行最后一些比如play resume的命令
    internal static Scheduler _ins;
    internal static Scheduler ins => isInit ? _ins : Init();

    // 当前实例是否初始化？
    internal static bool isInit => _ins is not null;

    // 当前是否没有在调度？ busy不算cmd：
    internal static bool isBusy { get; private set; }
    internal const int FixedCap = 10, UpdateCap = 40, LateCap = 20;

    internal static Scheduler Init(int fixedCap = FixedCap, int updateCap = UpdateCap,
        int lateCap = LateCap)
    {
        // 仅仅在没有初始化时初始化：
        // 这里不要直接返回，因为可能重新加载当前场景，那么需要
        // 重新初始化数据：
        // if (isInit) return _ins;

        // 创建Mono：
        var s = CreateScheduler();

        s.fixedList = new(fixedCap);
        s.updateList = new(updateCap);
        s.lateList = new(lateCap);

        var sum = fixedCap + updateCap + lateCap;

        // 取它们的关系：
        s.pauseList = new(sum / 10);
        s.cmdQueue = new(sum / 10);
        s.fixedLastTime = Time.realtimeSinceStartup;

        // 这里需要每次都先删除，因为可能会重新加载场景，那么不能有两个：
        SceneManager.sceneLoaded -= OnSceneLoaded;

        // 最后再把loaded事件添加：
        // 这个委托可以不先提出来成为一个静态委托，因为都是要new一次
        // 哪怕是静态的，只是先new而已：
        return _ins = s;
    }

    // 我们在start这里做这个，这样可以防止比如在Game的Awake中创建
    // Ani后立马调用loaded，把刚创建的Ani dispose掉，就是可以防止
    // 初始场景的这个事件调用：
    void Start() => SceneManager.sceneLoaded += OnSceneLoaded;

    // 这里就是新场景加载完成在生命周期事件Start前执行的逻辑，所以
    // 保证不会在任何Update中或后执行：
    static void OnSceneLoaded(Scene _, LoadSceneMode mode)
    {
        // 如果是叠加式的，那么不需要处理上一个场景中的Ani，因为没有销毁go：
        if (mode == LoadSceneMode.Additive) return;

        // 给一个友好的提示：
        Log.Info($"{nameof(EasyAni)}：加载新场景时，正在 {nameof(Ani.Dispose)} 全部的 Ani，除非设置 {nameof(Ani.OnSceneLoaded)} 选项。");

        // *注意此时cmd中还是可能有元素的，因为在late后也会响应事件，比如
        // on pointer exit，所以这时我们完全可以先清空cmd队列，再调用dispose now
        // 或stop now；如果cmd中还有得执行，那么其实也没问题，因为那时候的操作已经
        // 过期了：
        // 我们可以在这里先清空cmd，但是这个操作是多余的，因为会立马dispose掉，所以
        // 最好就不要这么搞，直接让它们自己过期就行：

        // 直接从这里遍历便可以找到当前场上全部的元素：
        foreach (var active in Cache.Get_OnSceneLoaded_Cache(Pools.corePool.rentSet))
            LoadedHandler(active);
    }

    static void LoadedHandler(AniCore core)
    {
        switch (core.cold.config.behavior)
        {
            // 如果是dispose ，那么调用通用的dispose any + now即可：
            // 这里不用清理with元素，因为接下来会清理的：
            case Behavior.Dispose: Group.DisposeAny(core, false); break;
            case Behavior.Stop: Group.StopAny(core, false); break;
            case Behavior.Paused: Group.PauseAny(core, -1, default, false, false); break;
            // 如果是none，那么什么都不做：
            case Behavior.None: return;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    static Scheduler CreateScheduler()
    {
        // 这里需要先find，防止二次创建scheduler：
        var scheduler = FindAnyObjectByType<Scheduler>();

        if (scheduler != null)
        {
            Log.Warning($"在调用 {nameof(EasyAni)}.{nameof(Init)}() 时，当前调度器 {nameof(Scheduler)} 已经存在，请检查是否存在二次初始化");
            return scheduler;
        }

        var go = new GameObject("[EasyAni Scheduler]");

#if UNITY_EDITOR
        // 现在默认添加一个ctrler，不过仅在编辑器下：
        go.AddComponent<EasyAniCtrler>();
#endif

        DontDestroyOnLoad(go);
        return go.AddComponent<Scheduler>();
    }

    void FixedUpdate()
    {
        isBusy = true;
        fixedList.Schedule(aniHandler);
        isBusy = false;

        // 每次在fixed后面记录下当前的时间：
        fixedLastTime = Time.realtimeSinceStartup;
    }

    // 我们需要保证每次schedule时设置好当前的调度类型
    // 并在它结束后设置回来达到高度的一致性：
    void Update()
    {
        FixedUnscaledSchedule();

        isBusy = true;
        updateList.Schedule(aniHandler);
        isBusy = false;
    }

    void LateUpdate()
    {
        isBusy = true;
        lateList.Schedule(aniHandler);
        isBusy = false;

        ExecuteCmds();
    }

    internal static void Add(AniCore core) => ins.AddList(core.curScheduleList, core);

    internal static void Remove(AniCore core)
    {
        switch (core.curScheduleList)
        {
            case ListType.Fixed:
                ins.fixedList.RemoveAt(core.scheduleIdx, SyncType.Schedule);
                break;
            case ListType.Update:
                ins.updateList.RemoveAt(core.scheduleIdx, SyncType.Schedule);
                break;
            case ListType.Late:
                ins.lateList.RemoveAt(core.scheduleIdx, SyncType.Schedule);
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    static void SendCmd(Cmd cmd) => ins.cmdQueue.Enqueue(cmd);

    // 返回一个添加位置的下标：
    internal static void AddPaused(AniCore core) => ins.pauseList.Add(core, SyncType.Pause);

    internal static void RemovePaused(AniCore core) => ins.pauseList.RemoveAt(core.pauseIdx, SyncType.Pause);

    // 封装的直接添加到对应列表中：
    internal static void AddFixed(AniCore core) => ins.fixedList.Add(core, SyncType.Schedule);

    internal static void AddUpdate(AniCore core) => ins.updateList.Add(core, SyncType.Schedule);

    internal static void RemoveFixed(AniCore core) => ins.fixedList.RemoveAt(core.scheduleIdx, SyncType.Schedule);

    internal static void RemoveUpdate(AniCore core) => ins.updateList.RemoveAt(core.scheduleIdx, SyncType.Schedule);

    // 这里专给调度列表使用，因为都是update list：
    void AddList(ListType type, AniCore core)
    {
        switch (type)
        {
            case ListType.Fixed:
                fixedList.Add(core, SyncType.Schedule);
                break;
            case ListType.Update:
                updateList.Add(core, SyncType.Schedule);
                break;
            case ListType.Late:
                lateList.Add(core, SyncType.Schedule);
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException(nameof(type), $"{core.name} - {type} ");
#endif
        }
    }
}

#if UNITY_7000_0_OR_NEWER
[AutoStaticsCleanup]
#endif
internal static partial class ScheduleImpl
{
    //  类似于List的RemoveAll的双指针，但是这个是会把顺序颠倒的。
    // 补洞算法的实现，就是当中间出现空缺时，
    // 我们把最后一个候补过来，这样就可以实现每次遍历都是O(n)
    // 而不会多遍历：
    internal static void Schedule<L, H>(this ref L list, H h)
        where L : struct, ISwapList where H : struct, IHandler
    {
#if UNITY_EDITOR
        DebugListDuplicates(ref list);
#endif

        for (var i = 0; i < list.Count; i++)
        {
            // 没有完成继续：
            var cur = list[i];

            if (!h.Handle(cur)) continue;

            // 当一个任务完成后，我们需要把他用补洞法换成最后面的元素：
            // 先循环, 当当前的元素不是最后一个时，继续循环：
            while (i != list.Count - 1)
            {
                var last = list.Pop();

                // 如果取出的元素也没有完成，那么覆盖i个元素即可：
                if (!h.Handle(last))
                {
                    list[i] = last;

                    // 注意这里就说明last没有完成，
                    // 同时会被覆盖到已完成的元素上，自然下标就要更改
                    last.scheduleIdx = i;

                    goto NEXT_ROUND; // 这里跳过赋值
                }

                // 如果已经完成，那么自然pop了就不用管，继续while：
            }

            // 可以不设置，因为这些引用本来就是对象池的，全身
            // 就是要复用的，只要正确维护好count，就没问题，所以
            // 不存在需要置null让gc清理的情况：
            // list[i] = null; 

            // 注意这里需要更新next free，能到这里都是消消乐，即可能
            // 从当前i开始后续0个（没有元素了）或多个一直成功，然后直到
            // i位置，所以需要设置count为i：
            list.SetNextFree(i);

            NEXT_ROUND: ;
        }
    }

#if UNITY_EDITOR
    static readonly HashSet<object> debugSet = new();
    static void DebugListDuplicates<L>(ref L list)
        where L : struct, ISwapList
    {
        debugSet.Clear();

        for (var i = 0; i < list.Count; i++)
            if (!debugSet.Add(list[i]))
                throw new Exception("Duplicate element detected： " + list[i].name);
    }
#endif
}