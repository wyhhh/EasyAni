using System;
using EasyAniLib;

// 这个handle的接口也可以让T实现这里的逻辑，换个说法
// 比如叫Update，然后返回一个Req，只是不太自然，并且也
// 需要把AniImpl二次封装成一个结构体来实现Zero Cost，
// 所以抽离出一个第三者是比较科学和自然的：
internal interface IHandler
{
    // 返回有没有完成
    bool Handle(AniCore core);
}

internal enum ListType
{
    Fixed = 1,
    Update = 2,
    Late = 3
}

internal enum CmdType : byte
{
    Play,
    Pause,
    Resume,
    Stop,
    Rewind,
    Complete,
    Dispose,
    // 这个是lifetime的pool需要释放最后空闲元素的cmd：
    DisposePoolMgr,
    DisposeWiths,

    /* Chain： */
    // 以下为Chain专用：
    // 这里是包含条件判断：
    PlayChain,
    // 从header开始启动：
    PlayNode,
    // stop但是不警告的版本：
    PauseChain,
    Resume_NoCheck,
    ResumeChain,
    StopChain,
    CompleteChain,
    RewindChain,
    DisposeChain,

    /* CLoop: */
    BreakCLoop,

    /* 内部使用： */
    // 这就是直接执行一个cb，目前只在Group的Dispose中用到，就是保证
    // 当前调用多个Group元素的Dispose后，再执行这个cmd，那么就可以达到
    // 先释放元素，再切换场景，那么便不会在下一个场景还访问到已经Dispose
    // 的数据：
    GroupOnCtrlEndCb,
}

/*  一个紧凑的列表，支持 O(1) 时间复杂度的任意位置删除。
 * 删除元素时，会将列表尾部的元素移动到被删除的位置以填补空洞。
 * 注意：这不保证元素的插入顺序 (Unordered)。
 * 适用于对顺序不敏感但需要高频增删的场景。(本质就是对RefList的包装)
 *
 * - 示意图：
 * 已占用的元素 (o) 和空闲槽位 (_)
 *
 *      已占用区域        │ 空闲槽位      │ 未使用容量
 *      ──────────        │             │
 *   [0] [1] [2] [3] [4] [5] [6] [7] [8] [9] ... [capacity-1]
 *    o   o   o   o   o   _  _   _   _   _   ...   _
 *                        ↑
 *                    next指针
 *                   (下一个可用位置)
 *
 * 核心逻辑：
 * - next 永远指向第一个空闲位置 (图中索引 5)
 * - 当 Count < next 时，表示有空闲槽位可复用
 * - 当 next == list.Count 时，表示已填满至列表尾部
 * - 当 next == list.Capacity 时，表示整个缓冲区已满
 */
// 所谓idx sync，就是对AniCore进行添加删除操作时会自动维护好对应
// 的下标，本质是一个填洞算法：
internal struct IdxSyncList : ISwapList
{
    internal RefList<AniCore> list;

    public int Count => list.Count;

    public IdxSyncList(int cap) => list = new(cap);

    internal void Clear() => list.Clear();

    public void Add(AniCore ani, SyncType sync)
    {
        AddImpl(ani);
        ani.SyncIdx(sync, Count - 1);
    }

    internal void AddImpl(AniCore ani) => list.Add(ani);

    // 弹出尾部的元素：
    public AniCore Pop() => list.Pop();

    // 指定一个位置，尝试把最后的元素覆盖到这个位置；
    // 如果已经是最后一个元素了，那么这里设置为空，
    // 即设置next到这个位置：
    // 如果是schedule的list，那么需要做对应的操作：
    public void RemoveAt(int holeIdx, SyncType type)
    {
        list.RemoveAt_Unchecked(holeIdx);

        // 或者从删除holdIdx等于count说明这个holeIdx
        // 是最后一个下标：
        if (holeIdx == Count) return;

        // 不是则取出来更新下标：
        list[holeIdx].SyncIdx(type, holeIdx);
    }

    // 直接设置count即可：
    public void SetNextFree(int index) => list.Count = index;

    // *正常来说这里的setter也应该加updateIdx，但只有schedule会用到setter，并且
    // 已经在调度代码中写了，所以这里就做了小优化，不写统一的，但需要知道，因为
    // 万一后面要添加新的类型或老类型需要setter时别忘了：
    public AniCore this[int index] { get => list[index]; set => list[index] = value; }

    // 直接转发到RefList的，因为本来就是：
    public RefList<AniCore>.RefListEnumerator GetEnumerator() => list.GetEnumerator();
}

internal interface ISwapList
{
    int Count { get; }
    AniCore this[int index] { get; set; }

    void Add(AniCore ani, SyncType sync);
    AniCore Pop();

    void RemoveAt(int holeIdx, SyncType type);

    // 设置指定位置为空闲位置，即设置count为这里：
    void SetNextFree(int index);
}

// 定义调用SwapList Add和FillHole的场景
internal enum SyncType
{
    // 正常调度时
    Schedule,
    // 暂停列表时
    Pause,
    // 就是操作生命周期对象池激活的对象：
    PoolMgrRent,
    // 在操作组时
    Group,
}

// 对compact的封装
internal struct FixedSyncList : ISwapList
{
    internal IdxSyncList list;
    internal int unscales { get; private set; } // 维护着这个列表中 使用了unscaled time的数量

    internal FixedSyncList(int cap)
    {
        list = new IdxSyncList(cap);
        unscales = 0;
    }

    public int Count => list.Count;

    public AniCore this[int index]
    {
        get => list[index];
        set
        {
            if (list[index].unscaled) unscales--;
            if (value is { unscaled: true }) unscales++;

            list[index] = value;
        }
    }

    public void Add(AniCore ani, SyncType sync)
    {
        if (ani.unscaled) unscales++;
        list.Add(ani, sync);
    }

    public AniCore Pop()
    {
        var ret = list.Pop();
        if (ret is { unscaled: true }) unscales--;

        return ret;
    }

    public void RemoveAt(int holeIdx, SyncType type) => list.RemoveAt(holeIdx, type);

    public void SetNextFree(int index)
    {
        // 这里说明要覆盖了，所以如果是unscaled的，--：
        if (list[index].unscaled) unscales--;
        list.SetNextFree(index);
    }

    // 如果需要Clear，记录同步清空这里：
    internal void Clear()
    {
        list.Clear();
        unscales = 0;
    }
}

internal struct Cmd
{
    // 当前Ani的版本号，必须记录然后判断，不然可能操作一个已经过期
    // 的Ani，比如在once的stop后：
    internal Ani ani;
    internal PoolMgr poolMgr;

    // Pause参数：
    // 这里相当于把CondCallback拆分成了三个字段，因为cb和arg能和
    // PureCallback复用：
    internal object captured;
    // 原始的until cb
    internal object cb;
    internal object arg;

    // 同时保存group：
    internal Group group;

    internal float duration;
    internal CmdType type;
    // 从哪开始播放的？
    internal PlayFrom playFrom;

    // 基本的四个bool：
    bool b1, b2, b3, b4;
    internal bool includeWiths; // include withs基本很多都要用，并且和4个bool同时使用

    // play专用：
    internal bool activeReplay { get => b1; set => b1 = value; }
    internal bool pausedReplay { get => b2; set => b2 = value; }

    // pause & pause chain专用：
    // 这里重新组装下就行：
    internal CondCb until => new(cb, arg, (CondCaptured)captured);
    internal bool repause { get => b1; set => b1 = value; }

    // rewind专用：
    internal bool pause { get => b1; set => b1 = value; }

    // complete专用：
    internal bool hideGo { get => b1; set => b1 = value; }

    // play chain专用：
    internal bool chainActiveReplay { get => b1; set => b1 = value; }
    internal bool chainPausedReplay { get => b2; set => b2 = value; }
    internal bool subchainActiveReplay { get => b3; set => b3 = value; }
    internal bool subChainPausedReplay { get => b4; set => b4 = value; }

    // cloop专用，这里用Ani做依托：
    internal AniCore sessionHeader { get => ani.core; set => ani = value; }
    // 当前发送时的CLoop下标是？用于检测在发送后是否已经转到新的阶段了：
    internal int curCLoopIdx { get => (int)duration; set => duration = value; }

    // Group专用：
    // 这里null强转是不会报错的，还是null，所以captured可以这么写：
    internal GroupCb groupCb => new(cb, arg, (GroupCaptured)captured);
}

partial class Scheduler
{
    internal static void SendPlayCmd(Ani ani, bool activeReplay, bool pausedReplay, bool includeWiths, PlayFrom playFrom) => SendCmd(new()
    {
        type = CmdType.Play,
        ani = ani,
        activeReplay = activeReplay,
        pausedReplay = pausedReplay,
        includeWiths = includeWiths,
        playFrom =  playFrom
    });

    internal static void SendPauseCmd(Ani ani, float duration, CondCb until,
        bool repause, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Pause,
        ani = ani,

        duration = duration,
        // 重新解构下：
        captured = until.captured,
        cb = until.cond,
        arg = until.arg,

        repause = repause,
        includeWiths = includeWiths
    });

    internal static void SendResumeCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Resume,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendStopCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Stop,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendRewindCmd(Ani ani, bool pause, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Rewind,
        ani = ani,
        pause = pause,
        includeWiths = includeWiths
    });

    internal static void SendCompleteCmd(Ani ani, bool hideGo, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Complete,
        ani = ani,
        hideGo = hideGo,
        includeWiths = includeWiths
    });

    internal static void SendDisposeCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Dispose,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendDisposePoolMgrCmd(PoolMgr poolMgr, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.DisposePoolMgr,
        poolMgr = poolMgr,
        includeWiths = includeWiths
    });

    internal static void SendDisposeWithsCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.DisposeWiths,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendPlayChainCmd(Ani ani, bool chainActiveReplay, bool chainPausedReplay
        , bool subchainActiveReplay, bool subChainPausedReplay, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.PlayChain,
        ani = ani,
        chainActiveReplay = chainActiveReplay,
        chainPausedReplay = chainPausedReplay,
        subchainActiveReplay = subchainActiveReplay,
        subChainPausedReplay = subChainPausedReplay,
        includeWiths = includeWiths
    });

    // Play Node就是play任意的一个Chain中的Node节点：
    internal static void SendPlayNodeCmd(Ani ani) => SendCmd(new()
    {
        type = CmdType.PlayNode,
        ani = ani,
    });

    internal static void SendPauseChainCmd(Ani ani, float duration,
        CondCb until, bool repause, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.PauseChain,
        ani = ani,

        duration = duration,

        captured = until.captured,
        cb = until.cond,
        arg = until.arg,

        repause = repause,
        includeWiths = includeWiths
    });

    internal static void SendResumeNoCheckCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.Resume_NoCheck,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendResumeChainCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.ResumeChain,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendStopChainCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.StopChain,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendCompleteChainCmd(Ani ani, bool hideGo, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.CompleteChain,
        ani = ani,
        hideGo = hideGo,
        includeWiths = includeWiths
    });

    internal static void SendRewindChainCmd(Ani ani, bool pause, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.RewindChain,
        ani = ani,
        pause = pause,
        includeWiths = includeWiths
    });

    internal static void SendDisposeChainCmd(Ani ani, bool includeWiths) => SendCmd(new()
    {
        type = CmdType.DisposeChain,
        ani = ani,
        includeWiths = includeWiths
    });

    internal static void SendBreakCLoopCmd(AniCore sessionHeader, int curCLoopIdx) => SendCmd(new()
    {
        type = CmdType.BreakCLoop,
        sessionHeader = sessionHeader,
        curCLoopIdx = curCLoopIdx
    });

    internal static void SendGroupOnCtrlEndCbCmd(GroupCb cb, Group group) => SendCmd(new()
    {
        type = CmdType.GroupOnCtrlEndCb,

        captured = cb.captured,
        cb = cb.cb,
        arg = cb.arg,

        group = group
    });

    // 专用于执行命令队列中的命令：
    void ExecuteCmds()
    {
        while (cmdQueue.Count != 0)
        {
            var cmd = cmdQueue.Dequeue();

            switch (cmd.type)
            {
                // 如果是pool类型，那么必须拦截提前执行，因为没有Ani
                // 并且不能用使用Ani承载版本号，因为那时Ani必然过期，
                // 此时这个引用都有可能对不上号，所以这里只能保存引用：
                case CmdType.DisposePoolMgr:
                    cmd.poolMgr.Cmd_Dispose(cmd.includeWiths);
                    continue;
                // 直接提前执行cb：
                case CmdType.GroupOnCtrlEndCb:
                    // 对group的过期判断：
                    if (cmd.group.isExpired)
                    {
#if UNITY_EDITOR
                        if (!EasyAni.hideCmdExpired) Log.Warning($"Group 版本过期，Cmd控制指令操作无效：`{cmd.type}`。如果想关闭此提示请在游戏初始化时设置 EasyAni.{nameof(EasyAni.hideCmdExpired)}");
#endif
                        continue;
                    }

                    cmd.group.Cmd_OnCtrlEnd(cmd.groupCb);
                    continue;
            }

            if (cmd.ani.isExpired)
            {
#if UNITY_EDITOR
                if (!EasyAni.hideCmdExpired) Log.Warning($"Ani 版本过期，Cmd控制指令操作无效：`{cmd.type}`。如果想关闭此提示请在游戏初始化时设置 EasyAni.{nameof(EasyAni.hideCmdExpired)}");
#endif
                continue;
            }

            switch (cmd.type)
            {
                case CmdType.Play: cmd.ani.core.Cmd_Play(cmd.activeReplay, cmd.pausedReplay, cmd.includeWiths, cmd.playFrom); break;
                case CmdType.Pause: cmd.ani.core.Cmd_Pause(cmd.duration, cmd.until, cmd.repause, cmd.includeWiths); break;
                case CmdType.Resume: cmd.ani.core.Cmd_Resume(cmd.includeWiths); break;
                case CmdType.Stop: cmd.ani.core.Cmd_Stop(cmd.includeWiths); break;
                case CmdType.Rewind: cmd.ani.core.Cmd_Rewind(cmd.pause, cmd.includeWiths); break;
                case CmdType.Complete: cmd.ani.core.Cmd_Complete(cmd.hideGo, cmd.includeWiths); break;
                case CmdType.Dispose: cmd.ani.core.Cmd_Dispose(cmd.includeWiths); break;
                case CmdType.DisposeWiths: cmd.ani.core.Cmd_includeWiths(cmd.includeWiths); break;

                /* Chain： */
                case CmdType.PlayChain: cmd.ani.core.Cmd_PlayChain(cmd.chainActiveReplay, cmd.chainPausedReplay, cmd.subchainActiveReplay, cmd.subChainPausedReplay, cmd.includeWiths); break;
                case CmdType.PlayNode: cmd.ani.core.Cmd_PlayNode(cmd.includeWiths); break;
                case CmdType.PauseChain: cmd.ani.core.Cmd_PauseChain(cmd.duration, cmd.until, cmd.repause, cmd.includeWiths, true); break;
                case CmdType.Resume_NoCheck: cmd.ani.core.ResumeSelfAndWiths(cmd.includeWiths, false); break;
                // 这里的入口是需要warning的，因为都是正常主调者发起的，不是在启动with的中chain：
                case CmdType.ResumeChain: cmd.ani.core.Cmd_ResumeChain(cmd.includeWiths, true); break;
                case CmdType.StopChain: cmd.ani.core.Cmd_StopChain(cmd.includeWiths, true); break;
                case CmdType.CompleteChain: cmd.ani.core.Cmd_CompleteChain(cmd.hideGo, cmd.includeWiths); break;
                case CmdType.RewindChain: cmd.ani.core.Cmd_RewindChain(cmd.pause, cmd.includeWiths); break;
                case CmdType.DisposeChain: cmd.ani.core.Cmd_DisposeChain(cmd.includeWiths); break;
                case CmdType.BreakCLoop: cmd.sessionHeader.Cmd_BreakCloop(cmd.curCLoopIdx); break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }
    }
}