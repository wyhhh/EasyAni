using System;
using System.Collections;
using System.Collections.Generic;
using EasyAniLib;

sealed class GroupCore : IEnumerator<Ani>
{
    internal string name; // 当前组的名字是？

    // 组内成员，因为将来需要O1删除组内成员，
    // 所以AniCore都在维护着组内下标：
    // 这个cap等于core cap var：
    internal IdxSyncList members = new(Pools.CoreCapVar / 15 + 2);
    IterData iterData;
    Config cfg;
    State state;
    PlaySession playSession;
    internal Events events;

    // 当前版本号？
    internal ulong version;

#region Props

    public Ani Current => members[iterData.enumIndex];
    object IEnumerator.Current => Current;

    // 当前组员数量是？因为在运行中可能会return从而减少：
    internal int curMembers => members.Count;

    // 完成的比率是？这里倒不用这么严格的未启动就为0，chain那是因为需要一个
    // session header，因为它的session header是能变的 不像这里和普通ani 这个
    // 管理者都是固定的：
    internal float completeRatio => (float)playSession.completes / playSession.startMemberCnt;

    // 当前group的状态是？
    internal ref GroupState groupState => ref state.groupState;
    internal ref float delay => ref cfg.delay;
    ref Ani delayCarrier => ref playSession.delayCarrier;
    internal bool unstarted => groupState is GroupState.Ready or GroupState.Stopped or GroupState.Complete;

    // 是否有延迟？
    bool hasDelay
    {
        get
        {
            Assert.That(delay >= 0);
            return delay != 0;
        }
    }

#endregion

#region Defs

    // group的配置信息：
    struct Config
    {
        // 当前group的延迟是？如果为0则没有：
        internal float delay;

        internal void Reset() => delay = 0;
    }

    // 常驻的状态数据：
    struct State
    {
        internal GroupState groupState;
    }

    // group的播放会话数据：
    struct PlaySession
    {
        // 实现Delay功能的carrier：
        // 注意这里用Ani而不是Core是因为它可能过期，因为可以通过比如
        // DisposeAll之类的方法结束：
        internal Ani delayCarrier;

        // 当前paused状态是从哪个状态来的？
        internal GroupState pausedFrom;

        // 当前会话完成数有多少？实际是统计的每个成员OnEnd时的数量，因为
        // 有些可能会中止，有些会正常完成，所以统一的只能是OnEnd：
        // 为什么叫动态的，因为如果这个成员return了，那么这个值会减少：
        // 不加dynamic的是恒定的完成数，start member cnt则是快照，只在
        // reset时记录：
        internal int dynamicCompletes, completes, startMemberCnt;

        internal void Reset(int startMemberCnt)
        {
            dynamicCompletes = 0;
            completes = 0;
            // 然后记录：
            this.startMemberCnt = startMemberCnt;
        }

        // 在return时清掉carrier的引用：
        internal void ResetOnReturn() => delayCarrier = default;
    }

    internal struct Events
    {
        internal Event<GroupCb, Group> onComplete, onReturn;
    }

#endregion

    GroupCore Reset(string groupName)
    {
        // 每次重置设置好组名：
        name = groupName;

        iterData.Reset();
        // 当前成员一定为空：
        Assert.That(members.Count == 0);

        state = default;
        // playSession = default;
        cfg.Reset();

        return this;
    }

    // 把自身返回给对象池：
    void ReturnToPool()
    {
        // 调用on return 事件：
        events.onReturn.Invoke(this, nameof(Group.OnReturn));

        playSession.ResetOnReturn();
        // 清空事件：
        events = default;

        // 同时version++ 标志着外部句柄过期：
        version++;
        Pools.groupCorePool.Return(this);
    }

    // 当前当前的进度：
    internal float GetProgress()
    {
        // 如果未启动则返回0，因为需要计算removed的，此时
        // startedCnt为0，减去真实的成员数则为负数了：
        if (unstarted) return 0;

        // 删除的等于初始成员数减去当前的：
        var removed = playSession.startMemberCnt - curMembers;
        var sum = 0f;

        foreach (var member in members)
        {
            var totProgress = member.GetTotProgress();
            // 如果有一个－1的，那么返回－1：
            if (totProgress == -1) return -1;

            sum += totProgress;
        }

        // 分母初始数量总是不变的：
        return (sum + removed) / playSession.startMemberCnt;
    }

    internal void PlayCtrl(Restart restart, bool includeWiths)
    {
        // 这里需要判断下是否有delay以及状态：
        switch (groupState)
        {
            // 以下三个都是一样的：
            case GroupState.Ready:
            case GroupState.Stopped:
            case GroupState.Complete:
                PlayOnReady(restart, includeWiths); break;

            /* Active时： */
            case GroupState.Delaying:
            case GroupState.Playing:
                PlayOnActive(restart, includeWiths); break;

            case GroupState.Paused: PlayOnPaused(restart, includeWiths); break;

#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    // 在group成员on end时调用：
    internal void OnMemberEnd(AniCore member)
    {
        // 如果不是从Group的入口play的，那么不用管：
        if (!member.playFromGroup) return;

        // 能进来一定是没有added的，因为一次Group play只能添加
        // 一次：
        Assert.That(!member.groupSession.addedComplete);

        playSession.dynamicCompletes++;
        // 这个不会减少：
        playSession.completes++;

        member.groupSession.OnGroupComplete();
        // 一定是小于等于这个count的：
        // 同时不能减为负数：
        Assert.That(playSession.dynamicCompletes <= curMembers && playSession.dynamicCompletes > 0);
        
        // 在完成时做什么：
        if (playSession.dynamicCompletes == curMembers)
            OnPlayComplete();
    }

    // 当成员dispose时我们应该视情况减去completes：
    internal void OnMemberReturn(AniCore member)
    {
        // 如果不是从group中play的，那么不用减completes，这里
        // 为什么没有直接只判断这个from group，因为它只有每次
        // play时set，group结束时并没有把每个成员都 清空，需要
        // 遍历一次，这个可以省，那我们就按当前member的play 状态
        // 来确认，一样的效果： 同样的，也需要判断是否added，如果
        // 没有，那也不用管：
        if (!member.playFromGroup || !member.groupSession.addedComplete) return;

        // --即可
        playSession.dynamicCompletes--;

        Assert.That(playSession.dynamicCompletes >= 0);
    }

    void OnPlayComplete()
    {
        // 完成后调用事件：
        events.onComplete.Invoke(this, nameof(Group.OnComplete));
        // 别忘了这个：
        groupState = GroupState.Complete;
    }

    internal void StopCtrl(bool includeWiths)
    {
        // 静态状态不需要stop：
        // 对于group 不需要这些判断，因为可能不通过这里的play ctrl
        // 等等启动，如果靠这个状态，那么停止不了了，有时候只是让它
        // 以一个集合形式维护：
        // if (isStatic) return;

        SafeDisposeCarrier();
        StopMembers(includeWiths);

        groupState = GroupState.Stopped;
    }

    void StopMembers(bool includeWiths)
    {
        foreach (var core in members)
            Group.StopAny(core, includeWiths);
    }

    internal void ResumeCtrl(bool includeWiths)
    {
        // 只有在paused时需要resume：
        // if (groupState != GroupState.Paused) return;

        // 同样需要resume carrier，因为可能是先delay，再pause，那么
        // 此时就需要resume了：
        delayCarrier.SafeResume();
        ResumeMembers(includeWiths);

        // 然后轮转状态：
        groupState = playSession.pausedFrom;
    }

    void ResumeMembers(bool includeWiths)
    {
        foreach (var ani in members)
            Group.ResumeAny(ani, includeWiths);
    }

    internal void RewindCtrl(bool pause, bool includeWiths)
    {
        SafeDisposeCarrier();

        // 注意，因为我们group可能有delay的流程，所以
        // 正常来说是不能启动的，但是因为里面牵扯太多
        // 不能不好留接口不让它play，但是我们可以强行让它
        // pause，然后我们再在下面走group的play pause流程，
        // 这样就能完美支持delay了：
        foreach (var core in members)
            Group.RewindAny(core, true, includeWiths);

        // 相当于从头开始播放，强制restart：
        PlayOnReady(Restart.Always, includeWiths);

        // 然后再走pause ctrl：
        if (pause) PauseCtrl(-1, default, false, includeWiths);
    }

    internal void CompleteCtrl(bool hideGo, bool includeWiths)
    {
        // 当complete时我们也需要让carrier dispose掉：
        SafeDisposeCarrier();

        foreach (var ani in members)
            Group.CompleteAny(ani, hideGo, includeWiths);

        // 手动完成的也算是complete：
        groupState = GroupState.Complete;
    }

    internal void PauseCtrl(float duration, CondCb until, bool repause, bool includeWiths)
    {
        switch (groupState)
        {
            // 三个静止状态直接不是直接return，还是正常Pause Members：
            case GroupState.Ready:
            case GroupState.Stopped:
            case GroupState.Complete:
                PauseMembers(duration, until, true, includeWiths);

                return;

            // 如果是paused了，需要在repause时再次执行下：
            case GroupState.Paused:
                if (repause)
                    PauseMembers(duration, until, true, includeWiths);

                // 注意这里paused重新pause不需要设置pausedFrom，即原先从哪里来
                // 的，现在还是一样：
                return;
            // delaying时pause carrier即可，不过都是使用safe版本的：
            case GroupState.Delaying: delayCarrier.SafePause(); break;
            case GroupState.Playing: PauseMembers(duration, until, repause, includeWiths); break;

#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }

        // 先记录要么是delay，要么是play：
        playSession.pausedFrom = groupState;
        // 最后切换到paused状态：
        groupState = GroupState.Paused;
    }

    void PauseMembers(float duration, CondCb until, bool repause, bool includeWiths)
    {
        foreach (var ani in members)
            Group.PauseAny(ani, duration, until, repause, includeWiths);
    }

    void PlayOnPaused(Restart restart, bool includeWiths)
    {
        // 如果不是always或if paused，那么不用做：
        if (restart is not (Restart.Always or Restart.IfPaused)) return;

        // 也就是说，到这里是需要重放的，那么我们从头开始即可：
        PlayOnReady(restart, includeWiths);
    }

    // 当前已经是 active 中，那么我们需要先Dispose carrier：
    void PlayOnActive(Restart restart, bool includeWiths)
    {
        // 如果是always和active，那么都重放：
        // 其实这个restart等于是用了两次，第一次是对于group而言
        // 第二次是给group的每个成员的，那么它们都是相等的情况：
        if (restart is Restart.Always or Restart.IfActive)
            Replay(restart, includeWiths);
    }

    void Replay(Restart restart, bool includeWiths)
    {
        // 静默解构：
        SafeDisposeCarrier();

        // 然后再play on static即可：
        PlayOnReady(restart, includeWiths);
    }

    // 经常需要先解构carrier：
    void SafeDisposeCarrier() => delayCarrier.SafeDispose(false);

    // 在静止时播放，包含ready、stopped和complete：
    void PlayOnReady(Restart restart, bool includeWiths)
    {
        // 如果有delay，我们先启动delay：
        if (hasDelay) StartDelay(restart, includeWiths);
        // 否则 播放每个即可：
        else StartPlay(restart, includeWiths);
    }

    void StartDelay(Restart restart, bool includeWiths)
    {
        // 然后启动一个carrier：
        delayCarrier = Carrier.StartGroupDelay(delay, (Group)this, restart, includeWiths);

        // 然后设置状态即可：
        groupState = GroupState.Delaying;
    }

    // 解构组，不解构成员：
    internal void DisposeGroup()
    {
        // 1. 遍历成员，每个 AniCore 清 groupCore / groupIdx：
        foreach (var core in members)
            core.OnRemoveGroup();

        // 2. 清空 members（Count = 0，不移动元素）：
        members.Clear();

        // 3. 从字典移除 key：
        var ok = RemoveFromDict();
        // 一定ok：
        Assert.That(ok);

        // 4. 归还池：
        ReturnToPool();
    }

    // 当延迟结束后要做的：
    internal void OnDelayOver(Restart restart, bool includeWiths) => StartPlay(restart, includeWiths);

    void StartPlay(Restart restart, bool includeWiths)
    {
        foreach (var core in members)
        {
            // 这里是从group来的：
            Group.PlayAny(core, restart, includeWiths, PlayFrom.Group);
            // 然后设置这个：
            core.ResetOnGroupPlay();
        }

        // 重置play session数据：
        playSession.Reset(curMembers);
        // 状态为playing：
        groupState = GroupState.Playing;
    }

    bool RemoveFromDict() => groupCoreDict.Remove(name);

    public bool MoveNext()
    {
        iterData.enumIndex++;
        return iterData.enumIndex < members.Count;
    }

    public void Reset()
    {
        // 如果已经在枚举中，抛异常，防止重入：
        if (iterData.iterating)
            throw Log.NewInvalidOperationException($"{nameof(Group)} \"{name}\" 正在枚举中，不支持嵌套 / 并发枚举");

        iterData.enumIndex = -1;
        iterData.iterating = true;
    }

    // 这里的dispose是给迭代器接口要求实现的：
    public void Dispose() => iterData.iterating = false;

    static Dictionary<string, GroupCore> groupCoreDict => Pools.groupCoreDict;

    internal void Add(AniCore core)
    {
        members.Add(core, SyncType.Group);
        core.OnAddGroup(this);
    }

    // 删除组内的成员：
    internal bool Remove(AniCore core)
    {
        // 如果这个aniCore没有组，那么返回false：
        // 或者当前这个组和ocre原先的组不同，也返回false：
        if (!core.hasGroup || this != core.groupCore) return false;

        return RemoveRaw(core);
    }

    internal bool RemoveRaw(AniCore core)
    {
        // 那么到这里就是存在：
        members.RemoveAt(core.groupIdx, SyncType.Group);

        // 同时别忘了调用core的更新逻辑：
        core.OnRemoveGroup();

        // 如果此时成员已经为空了，那么把key从字典中清空：
        if (members.Count == 0)
        {
            var ok = RemoveFromDict();

            Assert.That(ok);
            ReturnToPool();
        }

        return true;
    }

    // 添加元素到group或者创建新的再添加：
    internal static Group AddOrCreateGroup(string groupName, Ani ani)
    {
        Assert.That(groupName != null);
        // 如果当前group已经和参数一样了，那么返回原先的：
        // 注意这里如果ani没有group，那么groupName为null，同时可以处理：
        if (groupName == ani.groupName) return ani.group;

        // 先尝试删除当前分组：
        ani.core.TryRemoveGroup();

        // 如果没有core，没有从对象池获得一个：
        if (!groupCoreDict.TryGetValue(groupName!, out var groupCore))
        {
            // 这里使用这个comparer对Ani的core进行比较，而不用默认的：
            groupCore = Spawn(groupName);
            groupCoreDict[groupName] = groupCore;
        }

        // 然后添加到member中：
        groupCore.Add(ani);
        return groupCore;
    }

    // 产生一个core：
    static GroupCore Spawn(string groupName) => Pools.groupCorePool.Rent().Reset(groupName);

    // core到group的隐式转换，暂定直接转换：
    // 这里加一个core null的判断，AniCore的隐式转换不需要是因为
    // 没有null的AniCore传参在内部使用时，但是这里因为从字典中取出来时
    // 会null的GroupCore，所以这里还是加上吧：
    public static implicit operator Group(GroupCore core) => new(core, core?.version ?? 0);

    public static implicit operator GroupCore(Group group) => group.groupCore;
}

struct IterData
{
    internal int enumIndex;
    internal bool iterating;

    // 这里reset还是把iterating 清空下，因为可能用户没有调
    // Dispose，那么在下次从对象池获得时还是要设置下，因为
    // 你在上个core对象使用时其实是没有二次使用迭代器的，
    // 所以不Dispose问题不大，但这时你应该清空保证可使用，本身
    // 也没问题：
    internal void Reset() => iterating = false;
}