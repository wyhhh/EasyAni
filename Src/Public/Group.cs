using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    /// <summary>
    /// 用于对 Ani 进行分组管理。Group 本质只是若干个 Ani 的
    /// 代理，本身没有额外的状态。
    /// 同一个 Ani 在同一组内不会重复添加。
    /// </summary>
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public readonly partial struct Group : IEnumerable<Ani>, ICtrl<Group>, IName,
        IEquatable<Group>, IDisposable
    {
        /// <summary>
        /// 核心实现：
        /// </summary>
        internal readonly GroupCore groupCore;

        /// <summary>
        /// 当前句柄的版本号：
        /// </summary>
        readonly ulong version;

        /// <summary>
        /// 保留的内部使用的临时组名，用户不要使用，在某些 API
        /// 会先检查是否已经存在该组，存在则报错，比如 <see cref="Anis.BuildChain"/>：
        /// </summary>
        public const string ReservedTempUseGroup = "__ReservedTempUseGroup__";

        /// <summary>
        /// 内部生成的 Group Name 使用的前缀：
        /// </summary>
        public const string InternalPrefix = "EasyAni.";

        /// <summary>
        /// Group 名字是？
        /// </summary>
        public string name => groupCore?.name ?? "<NullGroup>";

        /// <summary>
        /// 当前 Group 是否合法，不为 null 同时没有过期：
        /// </summary>
        public bool isValid => !isNull && !isExpired;

        /// <summary>
        /// 当前 Group 是否非法，即 !isValid：
        /// </summary>
        public bool isInvalid => !isValid;

        /// <summary>
        /// 当前 Group 是否过期：
        /// </summary>
        public bool isExpired => version != groupCore.version;

        /// <summary>
        /// 当前是否为空组？
        /// </summary>
        public bool isNull => groupCore == null;

        /// <summary>
        /// 当前组中有多少个元素？
        /// </summary>
        public int count => groupCore.curMembers;

        /// <summary>
        /// 当前 Group 的运行进度是？等价于遍历每个成员对
        /// <see cref="Ani.totalProgress"/> 求和再除以成员总数，
        /// 注意如果有无限循环或任意的 Until PlayType，返回 -1，
        /// 如果当前 Group 未启动则返回 0：
        /// </summary>
        public float progress => groupCore.GetProgress();

        /// <summary>
        /// 本次 <see cref="Group.PlayCtrl"/> 播放的“成员完成计数比例”：
        /// 已完成（OnEnd）的成员数 / 本次播放开始时的成员数。
        /// <para/>
        /// <b>注意：</b>只在通过 <see cref="Group.PlayCtrl"/> 启动播放后才有效；
        /// 其他时间（未播放、已结束、通过其他方式启动/停止等）则不计算，所以可能
        /// 读到上次的值：
        /// </summary>
        public float completeRatio => groupCore.completeRatio;

        /// <summary>
        /// 当前 Group 的状态是？
        /// </summary>
        public GroupState state => groupCore.groupState;

        /// <summary>
        /// 当前 Group 是否已经启动？
        /// </summary>
        public bool isStarted => !groupCore.unstarted;

        /// <summary>
        /// 当前 Group 是否处于 Ready 状态？
        /// </summary>
        public bool isReady => state == GroupState.Ready;

        /// <summary>
        /// 当前 Group 是否正在 Delaying 中？
        /// </summary>
        public bool isDelaying => state == GroupState.Delaying;

        /// <summary>
        /// 当前 Group 是否正在 Playing 中？
        /// </summary>
        public bool isPlaying => state == GroupState.Playing;

        /// <summary>
        /// 当前 Group 是否已经暂停了？
        /// </summary>
        public bool isPaused => state == GroupState.Paused;

        /// <summary>
        /// 当前 Group 是否已经停止了？
        /// </summary>
        public bool isStopped => state == GroupState.Stopped;

        /// <summary>
        /// 当前 Group 是否已经完成？
        /// </summary>
        public bool isComplete => state == GroupState.Complete;

#region Static Methods

        /// <summary>
        /// 自动生成一个 Group ID，格式为：_EasyAni.GroupN，其中
        /// N 为数字，注意，每次调用生成的 ID 都不同：
        /// </summary>
        /// <returns></returns>
        public static string Generate() => GetAutoGroupName();

        /// <summary>
        /// 将 Ani 添加到指定分组。如果已经属于其他分组，会先从旧分组移除。
        /// 如果传入的 group 为 null，那么等价于调用 <see cref="Ani.RemoveGroup"/>：
        /// </summary>
        /// <returns>返回是否添加成功</returns>
        public static Group Add(string groupName, Ani ani) => AddImpl(groupName, ani);

        /// <summary>
        /// 先自动生成一个 Group，再把 Ani 添加进去，最后返回
        /// 这个 Group，等价于 <see cref="Ani.AutoGroup"/>
        /// </summary>
        /// <param name="ani">要添加的 Ani。</param>
        public static Group AddAuto(Ani ani) => Add(Generate(), ani);

        /// <summary>
        /// 移除指定分组中的某个 Ani。
        /// 同时清除 AniCore 上的 group 引用。
        /// </summary>
        public static bool Remove(string groupName, Ani ani) => RemoveImpl(groupName, ani);

        /// <summary>
        /// 遍历所有分组中的所有 Ani 泛型版。注意内部不要使用修改Group的操作，否则会边遍历边修改集合。
        /// </summary>
        public static void ForEachAll<T>(AniAction<T> action, T arg)
        {
            foreach (var groupCore in groupCoreDict.Values)
            {
                foreach (var ani in groupCore.members)
                    action(new(ani, arg));
            }
        }

        /// <summary>
        /// 遍历所有分组中的所有 Ani。注意内部不要使用修改Group的操作，否则会边遍历边修改集合。
        /// </summary>
        public static void ForEachAll(Action<Ani> action)
        {
            foreach (var groupCore in groupCoreDict.Values)
            {
                foreach (var ani in groupCore.members)
                    action(ani);
            }
        }

        /// <summary>
        /// 遍历所有分组中的所有 Ani。
        /// 内部会先把所有元素缓存到临时列表，再统一遍历，
        /// 因此允许在遍历过程中修改分组（增删元素）。
        /// </summary>
        /// <param name="action">对每个 Ani 执行的操作。</param>
        public static void ForEachAllSafe(Action<Ani> action)
        {
            using var _ = new NestingGuard(GuardType.GroupForEachAllSafe, nameof(ForEachAllSafe));

            foreach (var ani in Cache.Get_GroupForEachAllSafe_Cache())
                action(ani);
        }

        /// <summary>
        /// 遍历所有分组中的所有 Ani 泛型版。
        /// 内部会先把所有元素缓存到临时列表，再统一遍历，
        /// 因此允许在遍历过程中修改分组（增删元素）。
        /// </summary>
        /// <param name="action">对每个 Ani 执行的操作。</param>
        /// <param name="arg">回调参数。</param>
        public static void ForEachAllSafe<T>(AniAction<T> action, T arg)
        {
            using var _ = new NestingGuard(GuardType.GroupForEachAllSafe, nameof(ForEachAllSafe));

            foreach (var ani in Cache.Get_GroupForEachAllSafe_Cache())
                action(new(ani, arg));
        }

        /// <summary>
        /// 获取所有分组中的所有 Anis 串成一个大的迭代器：
        /// </summary>
        public static IEnumerable<Ani> GetAllAnis() => from groupCore in groupCoreDict.Values from ani in (Group)groupCore select ani;

        /// <summary>
        /// 获取所有分组中的 Ani 总数：
        /// </summary>
        public static int TotalCount() => groupCoreDict.Values.Sum(groupCore => groupCore.curMembers);

        /// <summary>
        /// 通过名字获得对应的组。若组不存在，返回 <c>null</c>（可通过 <see cref="isNull"/> 判断）。
        /// </summary>
        /// <param name="groupName">组名。</param>
        /// <returns>对应的 <see cref="Group"/>；不存在时为空 <see cref="Group"/>。</returns>
        public static Group Get(string groupName) => groupName == null ? null : groupCoreDict.GetValueOrDefault(groupName);

        /// <summary>
        /// 当前 groupName 是否存在？等价于 <see cref="Get"/> 取反：
        /// </summary>
        public static bool Exists(string groupName) => !Get(groupName).isNull;

#endregion

        // 此区域用来配置 Group：

#region Methods

        /// <summary>
        /// 对指定分组中的所有 Ani 执行操作。
        /// <para/>
        /// *注意不能在回调中对当前组添加元素的操作，否则会集合操作异常。
        /// </summary>
        /// <param name="cb">对每个成员执行的回调。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不遍历。</returns>
        public Group ForEach(Action<Ani> cb) => isExpired ? LogExpired(nameof(ForEach)) : ForEachImpl(cb);

        /// <summary>
        /// 对指定分组中的所有 Ani 执行带参数的回调（泛型参数版）。
        /// <para/>
        /// *注意不能在回调中对当前组添加元素的操作，否则会集合操作异常。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个成员执行的回调，参数为 <paramref name="arg"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不遍历。</returns>
        public Group ForEach<T>(AniAction<T> cb, T arg) => isExpired ? LogExpired(nameof(ForEach)) : ForEachImpl(cb, arg);

        /// <summary>
        /// 对指定分组中的所有 Ani 执行操作，带嵌套守卫（防止回调中嵌套遍历同一组）。
        /// <para/>
        /// </summary>
        /// <param name="cb">对每个成员执行的回调。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不遍历。</returns>
        public Group ForEachSafe(Action<Ani> cb) => isExpired ? LogExpired(nameof(ForEachSafe)) : ForEachSafeImpl(cb);

        /// <summary>
        /// 对指定分组中的所有 Ani 执行带参数的回调（泛型参数版），带嵌套守卫（防止回调中嵌套遍历同一组）。
        /// <para/>
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个成员执行的回调，参数为 <paramref name="arg"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不遍历。</returns>
        public Group ForEachSafe<T>(AniAction<T> cb, T arg) => isExpired ? LogExpired(nameof(ForEachSafe)) : ForEachSafeImpl(cb, arg);

        /// <summary>
        /// 检查是否所有成员都满足指定条件。
        /// </summary>
        /// <typeparam name="T">条件参数的类型。</typeparam>
        /// <param name="pred">带参数的条件谓词。</param>
        /// <param name="arg">传递给谓词的参数。</param>
        /// <returns>
        /// 当 Group 未过期且所有成员均满足条件时返回 true；
        /// 若 Group 已过期、谓词为 null 或存在任一成员不满足条件，则返回 false。
        /// 注意：若 Group 未过期但成员为空，遵循空真（vacuous truth）语义返回 true。
        /// </returns>
        public bool All<T>(AniCond<T> pred, T arg)
        {
            if (isExpired)
            {
                LogExpired(nameof(All));
                return false;
            }

            return AllOrAnyImpl(pred, arg, true);
        }

        /// <summary>
        /// 检查是否所有成员都满足指定条件。
        /// </summary>
        /// <param name="pred">无参条件谓词。</param>
        /// <returns>
        /// 当 Group 未过期且所有成员均满足条件时返回 true；
        /// 若 Group 已过期、谓词为 null 或存在任一成员不满足条件，则返回 false。
        /// 注意：若 Group 未过期但成员为空，遵循空真（vacuous truth）语义返回 true。
        /// </returns>
        public bool All(Func<Ani, bool> pred)
        {
            if (isExpired)
            {
                LogExpired(nameof(All));
                return false;
            }

            return AllOrAnyImpl(pred, true);
        }

        /// <summary>
        /// 检查是否存在任一成员满足指定条件。
        /// </summary>
        /// <typeparam name="T">条件参数的类型。</typeparam>
        /// <param name="pred">带参数的条件谓词。</param>
        /// <param name="arg">传递给谓词的参数。</param>
        /// <returns>
        /// 当 Group 未过期且存在至少一个成员满足条件时返回 true；
        /// 若 Group 已过期、谓词为 null 或无任何成员满足条件，则返回 false。
        /// 注意：若 Group 未过期但成员为空，返回 false。
        /// </returns>
        public bool Any<T>(AniCond<T> pred, T arg)
        {
            if (isExpired)
            {
                LogExpired(nameof(Any));
                return false;
            }

            return AllOrAnyImpl(pred, arg, false);
        }

        /// <summary>
        /// 检查是否存在任一成员满足指定条件。
        /// </summary>
        /// <param name="pred">无参条件谓词。</param>
        /// <returns>
        /// 当 Group 未过期且存在至少一个成员满足条件时返回 true；
        /// 若 Group 已过期、谓词为 null 或无任何成员满足条件，则返回 false。
        /// 注意：若 Group 未过期但成员为空，返回 false。
        /// </returns>
        public bool Any(Func<Ani, bool> pred)
        {
            if (isExpired)
            {
                LogExpired(nameof(Any));
                return false;
            }

            return AllOrAnyImpl(pred, false);
        }

        /// <summary>
        /// 是否全部成员都已完成（isComplete）。
        /// </summary>
        /// <returns>
        /// 等价于 All(ani => ani.isComplete)。
        /// Group 已过期时返回 false；未过期且成员为空时返回 true。
        /// </returns>
        public bool AllComplete() => All(ani => ani.isComplete);

        /// <summary>
        /// 是否全部成员都已结束（isEnded）。
        /// </summary>
        /// <returns>
        /// 等价于 All(ani => ani.isEnded)。
        /// Group 已过期时返回 false；未过期且成员为空时返回 true。
        /// </returns>
        public bool AllEnded() => All(ani => ani.isEnded);

        /// <summary>
        /// 将 <paramref name="ani"/> 加入当前分组。若已在当前组，返回 <c>false</c>。
        /// </summary>
        /// <param name="ani">要加入的 Ani。</param>
        /// <returns>是否加入成功。</returns>
        public bool AddMember(Ani ani) => AddMemberImpl(ani);

        /// <summary>
        /// 从当前分组移除 <paramref name="ani"/>。若不在当前组，返回 <c>false</c>。
        /// </summary>
        /// <param name="ani">要移除的 Ani。</param>
        /// <returns>是否移除成功。</returns>
        public bool RemoveMember(Ani ani) => RemoveMemberImpl(ani);

        /// <summary>
        /// 返回组内成员的枚举器。
        /// <para/>
        /// <see cref="GroupCore"/> 是 <c>class</c>，返回引用，零装箱。
        /// </summary>
        public IEnumerator<Ani> GetEnumerator() => GetEnumeratorImpl();

        /// <summary>
        /// 接口实现：
        /// </summary>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// 将当前组成员复制成数组。
        /// <para/>
        /// 若已过期，返回 <see cref="Array.Empty{T}"/>（空数组），不抛异常。
        /// </summary>
        /// <param name="dispose">是否在获得数组后就 dispose 自身？默认为 true。</param>
        /// <returns>组成员数组；过期时为空数组。</returns>
        public Ani[] ToArray(bool dispose = true) => ToArrayImpl(dispose);

        /// <summary>释放当前分组（释放组内所有成员 + 从字典移除 + 归还池）。</summary>
        public void Dispose() => DisposeImpl();

        /// <summary>
        /// 当前Group整体启动时每次的延迟是？
        /// </summary>
        public Group Delay(float delay) => isExpired ? LogExpired(nameof(Delay)) : DelayImpl(delay);

        /// <summary>
        /// delay 属性的设置：
        /// </summary>
        public float delay { get => groupCore.delay; set => Delay(value); }

        /// <summary>
        /// 清除 Group 延迟，即设置为0：
        /// </summary>
        /// <returns></returns>
        public Group ClearDelay() => isExpired ? LogExpired(nameof(ClearDelay)) : DelayImpl(0);

        /// <summary>
        /// 类似 Ani 的 <see cref="Ani.core"/> ，获得核心实现 groupCore
        /// 对象，方便在闭包中 0 装箱传参：
        /// </summary>
        public object coreObj => isExpired ? null : groupCore;

        /// <summary>
        /// 从一个 groupCore 中得到 Group，用于在委托中不装箱得到 Group：
        /// </summary>
        public static Group From(object groupCore) => groupCore is GroupCore core ? core : default(Group);

        /// <summary>
        /// 注册“控制指令执行完成后”的回调（泛型参数版）。
        /// <para/>
        /// 本方法可以单独调用，但通常配合 <see cref="PlayCtrl"/> / <see cref="PauseCtrl"/> 等控制指令使用，
        /// 例如 <c>group.PlayCtrl().OnCtrlEnd(cb)</c>：在控制指令（含调度器 Busy 时排队的指令）执行完成后，
        /// 再触发 <paramref name="cb"/>，保证“指令 → 回调”的顺序。
        /// <para/>
        /// 若单独调用（不紧跟控制指令），回调仍会被注册，但语义上“在哪个控制之后”不明确，
        /// 可能没有实际意义，建议总是跟在控制指令后面使用。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">控制完成后执行的回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        /// <returns>当前 Group，支持链式调用。若 Group 为 null，直接返回自身，不注册。</returns>
        public Group OnCtrlEnd<T>(GroupAction<T> cb, T arg)
            => isExpired ? LogExpired(nameof(OnCtrlEnd)) : OnCtrlEndImpl(GroupCb.From(cb, arg, nameof(OnCtrlEnd)));

        /// <summary>
        /// 注册“控制指令执行完成后”的回调（object 参数版）。
        /// <para/>
        /// 本方法可以单独调用，但通常配合 <see cref="PlayCtrl"/> / <see cref="PauseCtrl"/> 等控制指令使用，
        /// 例如 <c>group.PlayCtrl().OnCtrlEnd(cb)</c>：在控制指令（含调度器 Busy 时排队的指令）执行完成后，
        /// 再触发 <paramref name="cb"/>，保证“指令 → 回调”的顺序。
        /// <para/>
        /// 若单独调用（不紧跟控制指令），回调仍会被注册，但语义上“在哪个控制之后”不明确，
        /// 可能没有实际意义，建议总是跟在控制指令后面使用。
        /// </summary>
        /// <param name="cb">控制完成后执行的回调。</param>
        /// <param name="arg">传给回调的参数。</param>
        /// <returns>当前 Group，支持链式调用。若 Group 为 null，直接返回自身，不注册。</returns>
        public Group OnCtrlEnd(GroupAction cb, object arg = null)
            => isExpired ? LogExpired(nameof(OnCtrlEnd)) : OnCtrlEndImpl(GroupCb.From(cb, arg, nameof(OnCtrlEnd))); // 执行终点的回调，即在操作完成后再执行：

        /// <summary>
        /// 当 Group 整体播放完成时触发的回调，因为对于组而言只要元素完成
        /// 或停止都算完成，所以这里在全部组员都停止后也会调用，但是 Dispose
        /// 则不会调用。
        /// *注意 OnComplete的触发需要从 group 的 PlayCtrl 入口调用，单个调用
        /// Play 启动的则不会触发：
        /// </summary>
        public Group OnComplete<T>(GroupAction<T> cb, T arg)
            => isExpired ? LogExpired(nameof(OnComplete)) : OnCompleteImpl(GroupCb.From(cb, arg, nameof(OnComplete)));

        /// <summary>
        /// 当 Group 整体播放完成时触发的回调 object 参数版：
        /// </summary>
        public Group OnComplete(GroupAction cb, object arg = null)
            => isExpired ? LogExpired(nameof(OnComplete)) : OnCompleteImpl(GroupCb.From(cb, arg, nameof(OnComplete)));

        /// <summary>
        /// 在 Group 回收到对象池时触发的事件：
        /// </summary>
        public Group OnReturn<T>(GroupAction<T> cb, T arg)
            => isExpired ? LogExpired(nameof(OnReturn)) : OnReturnImpl(GroupCb.From(cb, arg, nameof(OnReturn)));

        /// <summary>
        /// OnReturn 的 object 参数版：
        /// </summary>
        public Group OnReturn(GroupAction cb, object arg = null)
            => isExpired ? LogExpired(nameof(OnReturn)) : OnReturnImpl(GroupCb.From(cb, arg, nameof(OnReturn)));

        /// <summary>
        /// OnComplete 的语义化表达：
        /// </summary>
        public Group Then<T>(GroupAction<T> cb, T arg) => OnComplete(cb, arg);

        /// <summary>
        /// Then 的 object 参数版：
        /// </summary>
        /// <param name="cb"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        public Group Then(GroupAction cb, object arg = null) => OnComplete(cb, arg);

        /// <summary>
        /// 删除 OnComplete 事件：
        /// </summary>
        public Group RemoveOnComplete(object cb) => isExpired ? LogExpired(nameof(RemoveOnComplete)) : RemoveOnCompleteImpl(cb);

        /// <summary>
        /// 删除 OnReturn 事件：
        /// </summary>
        public Group RemoveOnReturn(object cb) => isExpired ? LogExpired(nameof(RemoveOnReturn)) : RemoveOnReturnImpl(cb);

        /// <summary>
        /// 轮询当前 Group 的 <see cref="overallProgress"/>（整体进度），
        /// 达到 <paramref name="targetProgress"/> 时触发 <paramref name="cb"/> 并结束内部 Tick。
        /// <para/>
        /// 与 <see cref="WaitRatio"/> 的区别：本方法等待的是“整体进度”
        /// （Group 是成员计数完成度，含已退出按 1 计入），不是静态完成计数比例。
        /// <para/>
        /// 返回驱动轮询的 Ani Tick 句柄，可手动 Stop/Dispose。
        /// 若当前 Group 已过期，记录过期日志并返回 default。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="targetProgress">目标整体进度（0~1）。</param>
        /// <param name="cb">达到进度时的回调，参数为 <see cref="GroupAction{T}"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>驱动轮询的 Ani Tick 句柄。</returns>
        public Ani WaitProgress<T>(float targetProgress, GroupAction<T> cb, T arg)
        {
            if (isExpired)
            {
                LogExpired(nameof(WaitProgress));
                return default;
            }

            return WaitRatioOrProgress(targetProgress, cb, arg, true);
        }

        /// <summary>
        /// 轮询当前 Group 的 <see cref="overallProgress"/>，达到 <paramref name="targetProgress"/> 时触发 <paramref name="cb"/> 并结束 Tick。
        /// object 参数版。
        /// </summary>
        /// <param name="targetProgress">目标整体进度（0~1）。</param>
        /// <param name="cb">达到进度时的回调。</param>
        /// <param name="arg">传给回调的额外参数，可为 null。</param>
        /// <returns>驱动轮询的 Ani Tick 句柄。</returns>
        public Ani WaitProgress(float targetProgress, GroupAction cb, object arg = null)
        {
            if (isExpired)
            {
                LogExpired(nameof(WaitProgress));
                return default;
            }

            return WaitRatioOrProgress(targetProgress, cb, arg, true);
        }

        /// <summary>
        /// 轮询当前 Group 的完成比例，达到 <paramref name="targetRatio"/> 时触发 <paramref name="cb"/>，
        /// 并自动结束内部 Tick。*这个的正确作用也需要从 Group 的 PlayCtrl 入口进入：
        /// <para/>
        /// 内部用 <see cref="Ani.Tick"/> 每帧检查 <see cref="Group.completeRatio"/>；
        /// 达到阈值后调用回调并把 Tick Kill 掉。返回驱动轮询的 Ani 句柄，可手动 Stop/Dispose。
        /// <para/>
        /// 注意：
        /// <list type="bullet">
        /// <item><see cref="Group.completeRatio"/> 只在通过 <see cref="Group.PlayCtrl"/> 启动播放后有效；</item>
        /// <item>Group 提前结束/被 Dispose 时，比例可能不再更新，Tick 可能等不到阈值；</item>
        /// <item>内部用 <see cref="Ctx"/> 透传 <paramref name="cb"/> 和 <paramref name="arg"/>，并通过
        /// <c>SetReturnCtx</c> 在 Tick 回收时归还 Ctx；</item>
        /// <item><paramref name="arg"/> 是值类型时会装箱进 <see cref="Ctx.o2"/>。</item>
        /// </list>
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="targetRatio">目标完成比例（0~1）。</param>
        /// <param name="cb">达到比例时的回调，参数为 <see cref="GroupAction{T}"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>驱动轮询的 Ani Tick 句柄。</returns>
        public Ani WaitRatio<T>(float targetRatio, GroupAction<T> cb, T arg)
        {
            if (isExpired)
            {
                LogExpired(nameof(WaitRatio));
                return default;
            }

            return WaitRatioOrProgress(targetRatio, cb, arg, false);
        }

        /// <summary>
        /// 轮询当前 Group 的完成比例，达到 <paramref name="targetRatio"/> 时触发 <paramref name="cb"/> 并结束 Tick。
        /// object 参数版。
        /// </summary>
        /// <param name="targetRatio">目标完成比例（0~1）。</param>
        /// <param name="cb">达到比例时的回调。</param>
        /// <param name="arg">传给回调的额外参数，可为 null。</param>
        /// <returns>驱动轮询的 Ani Tick 句柄。</returns>
        public Ani WaitRatio(float targetRatio, GroupAction cb, object arg = null)
        {
            if (isExpired)
            {
                LogExpired(nameof(WaitRatio));
                return default;
            }

            return WaitRatioOrProgress(targetRatio, cb, arg, false);
        }
 /// <summary>
        /// 当前 Group 播放完成后（或达到指定进度/比例后），自动播放下一个 Ani。
        /// <para/>
        /// <paramref name="relative"/> 与 <paramref name="useProgress"/>：
        /// <list type="bullet">
        /// <item><paramref name="relative"/> &lt; 0（默认 -1）：等当前 Group 完全结束后再播放；</item>
        /// <item><paramref name="relative"/> &gt;= 0 且 <paramref name="useProgress"/> = <c>true</c>：
        /// 按“整体进度”判断（Group 的 <see cref="overallProgress"/> / <c>progress</c>），达到 <paramref name="relative"/> 时播放；</item>
        /// <item><paramref name="relative"/> &gt;= 0 且 <paramref name="useProgress"/> = <c>false</c>：
        /// 按“完成计数比例”判断（Group 的 <see cref="completeRatio"/>），达到 <paramref name="relative"/> 时播放。</item>
        /// </list>
        /// <para/>
        /// <paramref name="restart"/> / <paramref name="includeWiths"/> 会透传给下一个 Ani 的播放。
        /// 若当前 Group 已过期，记录过期日志并返回 <paramref name="ani"/>。
        /// </summary>
        /// <param name="ani">当前 Group 完成/达到进度后要播放的下一个 Ani。</param>
        /// <param name="relative">触发阈值。默认 <c>-1</c> 表示等当前 Group 完全结束。</param>
        /// <param name="useProgress">当 <paramref name="relative"/> &gt;= 0 时有效：<c>true</c> 用整体进度，<c>false</c> 用完成计数比例。默认 <c>false</c>。</param>
        /// <param name="restart">下一个 Ani 的重启策略，透传给其播放。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">下一个 Ani 是否包含 With 元素一起播放，透传给其播放。默认 <c>true</c>。</param>
        /// <returns>下一个 Ani，支持链式调用。</returns>
        public Ani Then(Ani ani, float relative = -1, bool useProgress = false, Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(Then));
                return ani;
            }

            return ThenAni(ani, relative, useProgress, restart, includeWiths);
        }

        /// <summary>
        /// 当前 Group 播放完成后（或达到指定进度/比例后），自动播放下一个 Group。
        /// <para/>
        /// <paramref name="relative"/> / <paramref name="useProgress"/> 的语义与
        /// <see cref="Then(Ani, float, bool, Restart, bool)"/> 一致：
        /// <c>relative &lt; 0</c> 等当前 Group 完全结束；
        /// <c>relative &gt;= 0</c> 时按 <paramref name="useProgress"/> 选择整体进度或完成计数比例判断。
        /// <para/>
        /// <paramref name="restart"/> / <paramref name="includeWiths"/> 会透传给下一个 Group 的播放。
        /// 若当前 Group 已过期，记录过期日志并返回 <paramref name="group"/>。
        /// </summary>
        /// <param name="group">当前 Group 完成/达到进度后要播放的下一个 Group。</param>
        /// <param name="relative">触发阈值。默认 <c>-1</c> 表示等当前 Group 完全结束。</param>
        /// <param name="useProgress">当 <paramref name="relative"/> &gt;= 0 时有效：<c>true</c> 用整体进度，<c>false</c> 用完成计数比例。默认 <c>false</c>。</param>
        /// <param name="restart">下一个 Group 的重启策略，透传给其播放。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">下一个 Group 是否包含 With 元素一起播放，透传给其播放。默认 <c>true</c>。</param>
        /// <returns>下一个 Group，支持链式调用。</returns>
        public Group Then(Group group, float relative = -1, bool useProgress = false,
            Restart restart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(Then)) : ThenGroup(group, relative, useProgress, restart, includeWiths);


#endregion

#region ICtrl

        /// <summary>
        /// 接口的总进度定义等价于 progress：
        /// </summary>
        public float overallProgress => progress;

        /// <summary>
        /// completion 完成度等价于 completeRation：
        /// </summary>
        public float completion => completeRatio;

        /// <summary>
        /// 设置当前 Group 的 Delay，Group 单独实现的 Delay 不支持 scale 和 includeWiths：
        /// 如果需要可以 ForEach 遍历单独设置每个成员的 delay：
        /// </summary>
        public Group DelayCtrl(float delay, bool scaleWithSpeed = true, bool includeWiths = true) => Delay(delay);

        /// <summary>
        /// delayCtrl 的属性设置，等价于 delay：
        /// </summary>
        public float delayCtrl { get => delay; set => delay = value; }

        /// <summary>
        /// 对每个 Ani 成员设置速度，可同时设置每个成员的 withs：
        /// </summary>
        public Group SpeedCtrl(float speed, bool includeWiths = true) => isExpired ? LogExpired(nameof(SpeedCtrl)) : SpeedCtrlImpl(speed, includeWiths);

        /// <summary>
        /// speedCtrl 的属性实现：
        /// </summary>
        public float speedCtrl { set => SpeedCtrl(value); }

        /// <summary>
        /// 对每个成员设置 backwardAll，可包含 Chain 元素或同时设置 withs：
        /// </summary>
        public Group BackwardAllCtrl(bool backward, bool includeWiths = true) => isExpired ? LogExpired(nameof(BackwardAllCtrl)) : BackwardAllCtrlImpl(backward, includeWiths);

        /// <summary>
        /// backwardAllCtrl 的属性实现：
        /// </summary>
        public bool backwardAllCtrl { set => BackwardAllCtrl(value); }

        /// <summary>
        /// 对于每个 Group 成员，对当前 Ani 及其 Withs 元素进行遍历并执行回调，展开到 Ani 这一级（可能是Chain）：
        /// </summary>
        public Group ForEachCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true) =>
            isExpired ? LogExpired(nameof(ForEachCtrl)) : ForEachCtrlImpl(cb, arg, excludeContainer);

        /// <summary>
        /// 对于每个 Group 成员，对当前 Ani 及其 Withs 元素进行遍历并执行回调，展开到 Chain 这一级，
        /// 是最彻底的展开：
        /// </summary>
        public Group ForEachFlatCtrl<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true) =>
            isExpired ? LogExpired(nameof(ForEachFlatCtrl)) : ForEachFlatCtrlImpl(cb, arg, excludeContainer);

        /// <summary>
        /// 对于每个 Group 成员，对当前 Ani 及其 Withs 元素进行遍历并执行回调，展开到 Ctrl 这一级，即 Group 不
        /// 展开：
        /// </summary>
        public Group ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg = default, bool excludeContainer = true) =>
            isExpired ? LogExpired(nameof(ForEachCtrlCtrl)) : ForEachCtrlCtrlImpl(cb, arg, excludeContainer);

        /// <summary>
        /// 播放指定分组中的所有 Ani。
        /// 播放操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="restart">
        /// 如果正在播放，是否从头开始？如果正在暂停，是否重新开始？
        /// Restart 和 Resume 分别指在 Playing 和 Paused 时是否从头播放。
        /// </param>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group PlayCtrl(Restart restart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(PlayAny)) :
            PlayCtrlImpl(restart, includeWiths);

        /// <summary>
        /// 永久暂停指定分组中的所有 Ani（直到手动 Resume）。
        /// <para/>
        /// 暂停操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <returns>当前 Group，支持链式调用。</returns>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group PauseCtrl(bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseAny)) : PauseCtrlImpl(-1, default, false, includeWiths);

        /// <summary>
        /// 暂停指定分组中的所有 Ani，持续 <paramref name="duration"/> 秒后自动恢复。
        /// <para/>
        /// 暂停操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="repause">
        /// 如果 Ani 已经处于暂停状态，是否重新计算暂停时长。
        /// <c>true</c>（默认）表示重新暂停，<c>false</c> 表示保持原暂停。
        /// </param>
        /// <returns>当前 Group，支持链式调用。</returns>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group PauseCtrl(float duration, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseAny)) : PauseCtrlImpl(duration, default, repause, includeWiths);

        /// <summary>
        /// 暂停指定分组中的所有 Ani，直到 <paramref name="until"/> 条件满足后自动恢复（泛型条件版）。
        /// <para/>
        /// 暂停操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <typeparam name="T">条件参数类型。</typeparam>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="repause">
        /// 如果 Ani 已经处于暂停状态，是否重新计算暂停条件。
        /// <c>true</c>（默认）表示重新暂停，<c>false</c> 表示保持原暂停。
        /// </param>
        /// <returns>当前 Group，支持链式调用。</returns>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group PauseCtrl<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseAny)) : PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseAny)), repause, includeWiths);

        /// <summary>
        /// 暂停指定分组中的所有 Ani，直到 <paramref name="until"/> 条件满足后自动恢复（object 条件版）。
        /// <para/>
        /// 暂停操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="until">恢复条件。每帧检查，返回 <c>true</c> 时恢复。</param>
        /// <param name="repause">
        /// 如果 Ani 已经处于暂停状态，是否重新计算暂停条件。
        /// <c>true</c>（默认）表示重新暂停，<c>false</c> 表示保持原暂停。
        /// </param>
        /// <param name="arg">传给条件的参数。</param>
        /// <returns>当前 Group，支持链式调用。</returns>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group PauseCtrl(AniCond until, bool repause = true, object arg = null, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseCtrl)) : PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseAny)), repause, includeWiths);

        /// <summary>
        /// 恢复指定分组中的所有 Ani。
        /// 恢复操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group ResumeCtrl(bool includeWiths = true) => isExpired ? LogExpired(nameof(ResumeCtrl)) : ResumeCtrlImpl(includeWiths);

        /// <summary>
        /// 停止指定分组中的所有 Ani。
        /// 停止操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group StopCtrl(bool includeWiths = true) => isExpired ? LogExpired(nameof(StopCtrl)) : StopCtrlImpl(includeWiths);

        /// <summary>
        /// 完成指定分组中的所有 Ani。
        /// 完成操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="hideGo">完成后是否隐藏 GameObject。默认 false。</param>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group CompleteCtrl(bool hideGo = false, bool includeWiths = true) => isExpired ? LogExpired(nameof(CompleteCtrl)) : CompleteCtrlImpl(hideGo, includeWiths);

        /// <summary>
        /// 倒带指定分组中的所有 Ani。
        /// 倒带操作会通过 Cmd 队列延迟执行，不会立即生效。
        /// </summary>
        /// <param name="pause">倒带完成后是否暂停。默认 true。</param>
        /// <param name="includeWiths">是否包含每个成员的 withs 元素？</param>
        public Group RewindCtrl(bool pause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(RewindCtrl)) : RewindCtrlImpl(pause, includeWiths);

        /// <summary>
        /// Dispose 当前分组中的全部 Ani，并在最后执行回调。
        /// <para/>
        /// 可用场景：
        /// 在切换场景前调用，例如：
        /// <code>AniGroup.Dispose( () => SceneManager.LoadScene("02-Level"));</code>
        /// 这样可以防止切换场景后 Ani 继续操作已经被销毁的组件。
        /// <para/>
        /// 实现会自动识别生命周期并分别处理：
        /// <list type="bullet">
        /// <item>Pool：找到对应的 PoolMgr 并调用 Dispose，PoolMgr 自身保证幂等。</item>
        /// <item>Chain：只对 Header 调用 DisposeChain，非 Header 元素不单独处理。</item>
        /// <item>其他：直接对根 Ani 调用 Dispose。</item>
        /// </list>
        /// Dispose 完成后，该分组的集合会被清空。
        /// </summary>
        /// <param name="includeWiths">是否同步释放对应 Ani 的 With 元素？</param>
        public void DisposeCtrl(bool includeWiths = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(DisposeCtrl));
                return;
            }

            DisposeCtrlImpl(includeWiths);
        }

        /// <summary>
        /// 对组内所有 Ani 统一设置循环（非 Chain 走 <c>Loop</c>，Chain 走 <c>ChainLoop</c>）。
        /// </summary>
        /// <param name="begin">起始下标（含）。默认 0。</param>
        /// <param name="end">结束下标（含）。默认 -1 表示到末尾。</param>
        /// <param name="rounds">循环轮数。-1 表示无限循环。默认 -1。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不操作。</returns>
        public Group LoopCtrl(int begin = 0, int end = -1, int rounds = -1)
            => isExpired ? LogExpired(nameof(LoopCtrl)) : LoopCtrlImpl(begin, end, rounds);

        /// <summary>
        /// 清空组内所有 Ani 的循环设置（非 Chain 走 <c>ClearLoop</c>，Chain 走 <c>ClearCLoop</c>）。
        /// </summary>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不操作。</returns>
        public Group ClearLoopCtrl() => isExpired ? LogExpired(nameof(ClearLoopCtrl)) : ClearLoopCtrlImpl();

        /// <summary>
        /// 对组内所有 Ani 设置循环跳出（非 Chain 走 <c>Break</c>，Chain 走 <c>BreakCLoop</c>）。
        /// </summary>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <param name="break">是否跳出。默认 <c>true</c>。</param>
        /// <param name="once">是否只跳出一次。默认 <c>true</c>。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不操作。</returns>
        public Group BreakCtrl(string id = null, bool @break = true, bool once = true) =>
            isExpired ? LogExpired(nameof(BreakCtrl)) : BreakCtrlImpl(id, @break, once);

        /// <summary>
        /// 对组内所有 Ani 的 Loop 或 ChainLoop 设置 Until 条件（泛型条件版）。
        /// 条件满足后循环提前结束；设置后循环变为无限循环，除非条件返回 <c>true</c> 或达到 <paramref name="timeout"/>。
        /// </summary>
        /// <typeparam name="U">条件参数类型。</typeparam>
        /// <param name="until">跳出条件。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <param name="timeout">超时秒数。-1 表示不启用。默认 -1。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不操作。</returns>
        public Group UntilCtrl<U>(AniCond<U> until, U arg, string id = null, float timeout = -1) =>
            isExpired ? LogExpired(nameof(UntilCtrl)) : UntilCtrlImpl(until, arg, id, timeout);

        /// <summary>
        /// 对组内所有 Ani 的 Loop 或 ChainLoop 设置 Until 条件（object 条件版）。
        /// 条件满足后循环提前结束；设置后循环变为无限循环，除非条件返回 <c>true</c> 或达到 <paramref name="timeout"/>。
        /// </summary>
        /// <param name="until">跳出条件。</param>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <param name="timeout">超时秒数。-1 表示不启用。默认 -1。</param>
        /// <param name="arg">传给条件的参数。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不操作。</returns>
        public Group UntilCtrl(AniCond until, string id = null, float timeout = -1, object arg = null) =>
            isExpired ? LogExpired(nameof(UntilCtrl)) : UntilCtrlImpl(until, id, timeout, arg);

        /// <summary>
        /// 清空组内所有 Ani 的 Loop 或 ChainLoop 的 Until 设置。
        /// </summary>
        /// <param name="id">循环 ID。默认 <c>null</c> 表示最后一个循环。</param>
        /// <returns>当前 <see cref="Group"/>，支持链式调用。若已过期，直接返回自身，不操作。</returns>
        public Group ClearLoopUntilCtrl(string id = null) => isExpired ? LogExpired(nameof(ClearLoopUntilCtrl)) : ClearLoopUntilCtrlImpl(id);

               /* 以下为对接口的实现，转发到 Group： */
        /// <summary>
        /// 当前 Group 名字是？
        /// </summary>
        public string GetName() => name;

        // ================= 显式接口实现（返回 void，转发到公开方法） =================
        // 注意：C# 显式接口实现不允许写默认参数，默认值来自接口声明。
        void ICtrl.DelayCtrl(float delay, bool scaleWithSpeed, bool includeWiths) => DelayCtrl(delay, scaleWithSpeed, includeWiths);

        void ICtrl.SpeedCtrl(float speed, bool includeWiths) => SpeedCtrl(speed, includeWiths);

        void ICtrl.BackwardAllCtrl(bool backward, bool includeWiths) => BackwardAllCtrl(backward, includeWiths);

        void ICtrl.ForEachCtrl<T>(AniAction<T> cb, T arg, bool excludeContainer) => ForEachCtrl(cb, arg, excludeContainer);

        void ICtrl.ForEachFlatCtrl<T>(AniAction<T> cb, T arg, bool excludeContainer) => ForEachFlatCtrl(cb, arg, excludeContainer);

        void ICtrl.ForEachCtrlCtrl<T>(TypeAction<Ctrl, T> cb, T arg, bool excludeContainer) => ForEachCtrlCtrl(cb, arg, excludeContainer);

        void ICtrl.PlayCtrl(Restart restart, bool includeWiths) => PlayCtrl(restart, includeWiths);

        void ICtrl.PauseCtrl(bool includeWiths) => PauseCtrl(includeWiths);

        void ICtrl.PauseCtrl(float duration, bool repause, bool includeWiths) => PauseCtrl(duration, repause, includeWiths);

        void ICtrl.PauseCtrl<T>(AniCond<T> until, T arg, bool repause, bool includeWiths) => PauseCtrl(until, arg, repause, includeWiths);

        void ICtrl.PauseCtrl(AniCond until, bool repause, object arg, bool includeWiths) => PauseCtrl(until, repause, arg, includeWiths);

        void ICtrl.ResumeCtrl(bool includeWiths) => ResumeCtrl(includeWiths);

        void ICtrl.StopCtrl(bool includeWiths) => StopCtrl(includeWiths);

        void ICtrl.RewindCtrl(bool pause, bool includeWiths) => RewindCtrl(pause, includeWiths);

        void ICtrl.CompleteCtrl(bool hideGo, bool includeWiths) => CompleteCtrl(hideGo, includeWiths);

        void ICtrl.DisposeCtrl(bool includeWiths) => DisposeCtrl(includeWiths);

        void ICtrl.LoopCtrl(int begin, int end, int rounds) => LoopCtrl(begin, end, rounds);

        void ICtrl.ClearLoopCtrl() => ClearLoopCtrl();

        void ICtrl.BreakCtrl(string id, bool @break, bool once) => BreakCtrl(id, @break, once);

        void ICtrl.UntilCtrl<T>(AniCond<T> until, T arg, string id, float timeout) => UntilCtrl(until, arg, id, timeout);

        void ICtrl.UntilCtrl(AniCond until, string id, float timeout, object arg) => UntilCtrl(until, id, timeout, arg);

        void ICtrl.ClearLoopUntilCtrl(string id) => ClearLoopUntilCtrl(id);

        /// <summary>
        /// 安全播放：Ani 无效时直接返回，否则执行 <see cref="PlayCtrl"/> 的逻辑。
        /// </summary>
        public void SafePlayCtrl(Restart restart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayCtrlImpl(restart, includeWiths);
        }

        /// <summary>
        /// 安全永久暂停：Ani 无效时直接返回，否则执行 <see cref="PauseCtrl"/> 的逻辑。
        /// </summary>
        public void SafePauseCtrl(bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseCtrlImpl(-1, default, false, includeWiths);
        }

        /// <summary>
        /// 安全暂停指定时长：Ani 无效时直接返回，否则执行 <see cref="PauseCtrl(float, bool, bool)"/> 的逻辑。
        /// </summary>
        public void SafePauseCtrl(float duration, bool repause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseCtrlImpl(duration, default, repause, includeWiths);
        }

        /// <summary>
        /// 安全暂停直到条件满足（泛型条件版）：Ani 无效时直接返回，否则执行 <see cref="PauseCtrl{T}"/> 的逻辑。
        /// </summary>
        public void SafePauseCtrl<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseAny)), repause, includeWiths);
        }

        /// <summary>
        /// 安全暂停直到条件满足（object 条件版）：Ani 无效时直接返回，否则执行 <see cref="PauseCtrl(AniCond, bool, object, bool)"/> 的逻辑。
        /// </summary>
        public void SafePauseCtrl(AniCond until, bool repause = true, object arg = null, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseCtrlImpl(-1, CondCb.From(until, arg, nameof(PauseAny)), repause, includeWiths);
        }

        /// <summary>
        /// 安全恢复：Ani 无效时直接返回，否则执行 <see cref="ResumeCtrl"/> 的逻辑。
        /// </summary>
        public void SafeResumeCtrl(bool includeWiths = true)
        {
            if (isInvalid) return;

            ResumeCtrlImpl(includeWiths);
        }

        /// <summary>
        /// 安全停止：Ani 无效时直接返回，否则执行 <see cref="StopCtrl"/> 的逻辑。
        /// </summary>
        public void SafeStopCtrl(bool includeWiths = true)
        {
            if (isInvalid) return;

            StopCtrlImpl(includeWiths);
        }

        /// <summary>
        /// 安全完成：Ani 无效时直接返回，否则执行 <see cref="CompleteCtrl"/> 的逻辑。
        /// </summary>
        public void SafeCompleteCtrl(bool hideGo = false, bool includeWiths = true)
        {
            if (isInvalid) return;

            CompleteCtrlImpl(hideGo, includeWiths);
        }

        /// <summary>
        /// 安全倒带：Ani 无效时直接返回，否则执行 <see cref="RewindCtrl"/> 的逻辑。
        /// </summary>
        public void SafeRewindCtrl(bool pause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            RewindCtrlImpl(pause, includeWiths);
        }

        /// <summary>
        /// 安全释放：Ani 无效时直接返回，否则执行 <see cref="DisposeCtrl"/> 的逻辑。
        /// </summary>
        public void SafeDisposeCtrl(bool includeWiths = true)
        {
            if (isInvalid) return;

            DisposeCtrlImpl(includeWiths);
        }

#endregion

#region Make

        /// <summary>
        /// 把一个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        /// <param name="a1">要归组的 Ani。</param>
        /// <param name="group">分组名，为 null 时自动生成。</param>
        /// <returns>实际使用的分组名。</returns>
        public static Group Make(Ani a1, string group = null) => MakeImpl(group, a1);

        /// <summary>
        /// 把两个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, string group = null) => MakeImpl(group, a1, a2);

        /// <summary>
        /// 把三个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, Ani a3, string group = null) => MakeImpl(group, a1, a2, a3);

        /// <summary>
        /// 把四个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, Ani a3, Ani a4, string group = null) => MakeImpl(group, a1, a2, a3, a4);

        /// <summary>
        /// 把五个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, string group = null) => MakeImpl(group, a1, a2, a3, a4, a5);

        /// <summary>
        /// 把六个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, string group = null) => MakeImpl(group, a1, a2, a3, a4, a5, a6);

        /// <summary>
        /// 把七个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, string group = null) => MakeImpl(group, a1, a2, a3, a4, a5, a6, a7);

        /// <summary>
        /// 把八个 Ani 归入分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, Ani a8, string group = null) => MakeImpl(group, a1, a2, a3, a4, a5, a6, a7, a8);

        /// <summary>
        /// 把一组 Ani（数组）归入指定分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group Make(string group, params Ani[] anis) => MakeImpl(anis.AsSpan(), group);

#endregion

#region Then

        /// <summary>
        /// 动态创建一个 Then 分组，带自定义参数。
        /// 每次上一个 Ani 完成后，再调用 <paramref name="factory"/> 生成下一个，直到 factory 返回 default。
        /// <para/>
        /// <paramref name="factory"/> 收到的 <see cref="IndexCtx{T}"/> 包含：
        /// <c>index</c>（当前第几个，从 0 开始）、<c>arg</c>（传入的 <paramref name="arg"/>）、
        /// <c>ani</c>（创建阶段为 default）。
        /// <para/>
        /// 使用示例（无限，直到 factory 返回 default）：
        /// <code>
        /// var count = 5;
        ///
        /// var group = Preset.Then&lt;Unit&gt;(ctx =&gt;
        /// {
        ///     // 由外部状态决定是否结束：
        ///     if (count-- &lt;= 0) return default;
        ///
        ///     return Ani.Stage(2f, cube).MoveBy(x: ctx.index + 1).Do();
        /// }, Unit.Default);
        /// </code>
        /// 使用示例（用 arg 传外部状态，避免闭包）：
        /// <code>
        /// var group = Preset.Then&lt;int&gt;(ctx =&gt;
        /// {
        ///     if (ctx.arg &lt;= 0) return default;
        ///
        ///     return Ani.Stage(2f, ctx.argBox).MoveBy(x: ctx.index + 1).Do();
        /// }, 5);
        /// </code>
        /// </summary>
        /// <param name="factory">Ani 工厂，参数为 <see cref="IndexCtx{T}"/>。返回 default 表示结束。</param>
        /// <param name="arg">传给工厂的额外参数。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <returns>返回分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group Sequence<T>(Func<IndexCtx<T>, Ani> factory, T arg, bool setGroup = true)
            => Sequence(-1, factory, arg, setGroup);

        /// <summary>
        /// 动态创建一个 Sequence 分组，最多重复 <paramref name="times"/> 次，带自定义参数。
        /// 每次上一个 Ani 完成后，再调用 <paramref name="factory"/> 生成下一个。
        /// <para/>
        /// <paramref name="factory"/> 收到的 <see cref="IndexCtx{T}"/> 包含：
        /// <c>index</c>（当前第几个，从 0 开始）、<c>arg</c>（传入的 <paramref name="arg"/>）、
        /// <c>ani</c>（创建阶段为 default）。
        /// <para/>
        /// 使用示例（固定 5 次）：
        /// <code>
        /// var group = Group.Sequence(5, ctx =&gt;
        ///     Ani.Stage(2f, ctx.arg).MoveBy(x: ctx.index + 1).Do(), cube);
        /// </code>
        /// </summary>
        /// <param name="times">重复次数。传 <c>-1</c> 表示不限制，直到 factory 返回 default。</param>
        /// <param name="factory">Ani 工厂，参数为 <see cref="IndexCtx{T}"/>。</param>
        /// <param name="arg">传给工厂的额外参数。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <returns>返回分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group Sequence<T>(int times, Func<IndexCtx<T>, Ani> factory, T arg, bool setGroup = true) => SequenceImpl(factory, arg, times, setGroup);

#endregion

        // 隐式转换：
        // public static implicit operator string(Group g) => g.name;
        public static implicit operator Group(string s) => Get(s);

        // == 和 !=：
        public static bool operator ==(Group a, Group b) => a.groupCore == b.groupCore && a.version == b.version;

        public static bool operator !=(Group a, Group b) => !(a == b);

        // equals：
        public bool Equals(Group other) => this == other;

        public override bool Equals(object obj) => obj is Group g && Equals(g);

        public override int GetHashCode() => name?.GetHashCode() ?? 0;

        public override string ToString() => name;
    }

    partial class EasyAni
    {
        /// <summary>
        /// <see cref="Group.Get"/> 的扩展方法：
        /// </summary>
        public static Group GetGroup(this string group) => Group.Get(group);

        /// <summary>
        /// <see cref="Group.Exists"/> 的扩展方法：
        /// </summary>
        public static bool ExistGroup(this string group) => Group.Exists(group);

        /// <summary>
        /// 通过监控键盘输入事件执行对应控制指令，主要用于调试。
        /// <para/>
        /// 按键映射：
        /// <list type="bullet">
        /// <item><c>p</c>：<see cref="ICtrl.PlayCtrl"/></item>
        /// <item><c>P</c>：<see cref="ICtrl.PauseCtrl"/></item>
        /// <item><c>r</c>：<see cref="ICtrl.ResumeCtrl"/></item>
        /// <item><c>s</c>：<see cref="ICtrl.StopCtrl"/></item>
        /// <item><c>R</c>：<see cref="ICtrl.RewindCtrl"/></item>
        /// <item><c>c</c>：<see cref="ICtrl.CompleteCtrl"/></item>
        /// <item><c>d</c>：<see cref="ICtrl.DisposeCtrl"/></item>
        /// </list>
        /// 注意：本方法依赖 <see cref="Input.GetKeyDown(KeyCode)"/>，应在 <c>Update</c> 中每帧调用。
        /// 仅用于调试，发布版本建议移除或条件编译。
        /// </summary>
        /// <param name="c">要控制的对象。</param>
        public static void ListenCtrlKeys<C>(this C c) where C : ICtrl
        {
#if UNITY_EDITOR
            if (!ctrlKeysHinted)
            {
                Log.Info($"🎹 当前 {c.GetName()} 调试按键已开启：p=Play, P=Pause, r=Resume, s=Stop, R=Rewind, c=Complete, d=Dispose");
                ctrlKeysHinted = true;
            }
#endif

            if (Input.GetKeyDown(KeyCode.P))
            {
                // 区分大小写：Shift 按下时 KeyCode.P 仍是 P，需要看 shift：
                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) c.PauseCtrl();
                else c.PlayCtrl();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) c.RewindCtrl();
                else c.ResumeCtrl();
            }

            if (Input.GetKeyDown(KeyCode.S)) c.StopCtrl();
            if (Input.GetKeyDown(KeyCode.C)) c.CompleteCtrl();
            if (Input.GetKeyDown(KeyCode.D)) c.DisposeCtrl();
        }

        /// <summary>
        /// 当按下上下键实现对 ICtrl 的速度控制：
        /// </summary>
        /// <param name="c">要控制的对象。</param>
        /// <param name="speed">保存的速度引用。</param>
        /// <param name="scale">每次加减的速度刻度是？</param>
        public static bool ListenSpeedKeys<C>(this C c, ref float speed, float scale = 0.5f) where C : ICtrl
        {
#if UNITY_EDITOR
            if (!speedKeysHinted)
            {
                Log.Info($"🎹 当前 {c.GetName()} 调试速度按键已开启：上下方向键控制速度加减");
                speedKeysHinted = true;
            }
#endif

            var delta = 0f;

            // 加速减速控制：
            if (Input.GetKeyDown(KeyCode.UpArrow)) delta = scale;
            else if (Input.GetKeyDown(KeyCode.DownArrow)) delta = -scale;

            if (delta != 0)
            {
                c.SpeedCtrl(speed += delta);
                Log.Info($" 当前 {c.GetName()} 调试速度为: {speed}x");
                return true;
            }

            return false;
        }

#if UNITY_EDITOR
        static bool ctrlKeysHinted, speedKeysHinted;
#endif
    }
}