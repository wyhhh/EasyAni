using System;
using System.Collections.Generic;
using EasyAniLib;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

partial class AniCore
{
    // 在play时with的会话数据是？
    internal struct WithSession
    {
        // 下一个需要播放的entry下标是？
        internal int nextElmIdx;

        internal void ResetOnPlay() => nextElmIdx = 0;
    }

    // 这个数据是每个节点绑定的：
    internal struct WithData
    {
        // withElm存的是Ani，因为需要判断是否过期等等：
        internal RefList<WithElm> withElms;

        // 当前entries是否已经排序？
        internal bool sorted;

        // 当前core的with系统是否激活？
        internal bool active;

        // 是否在Play时启动withs元素？主要用于rewind & complete时不启动它们：
        internal bool startWiths;

        internal WithData(int _)
        {
            withElms = new(5);
            sorted = false;
            active = true;
            startWiths = true;
        }

        internal void Reset()
        {
            withElms.Clear();
            sorted = false;
            active = true;
            // 可以不写，因为每次都要set：
            // startWiths = true;
        }

        // 每次从0到count开始排序：
        internal void SortEntries() =>
            Array.Sort(withElms.arr, 0, withElms.Count, entryComparer);
    }

    internal struct WithElm : IEquatable<WithElm>
    {
        // 创建时索引是？用于排序：
        internal int index;
        internal Ctrl ctrl;

        // 同样的，延迟carrier是？
        internal Ani delayCarrier;

        internal StartType type;
        internal float relative;

        // 和chain 的next node一样，delay就是relative：
        internal float delay => relative;

        internal static WithElm Create(int index, Ctrl ctrl, float relativeOrAfter, bool delay)
        {
            var elm = new WithElm
            {
                index = index,
                ctrl = ctrl,
            };

            // 设置好类型：
            SetStartTiming(ref elm.type, ref elm.relative, relativeOrAfter, delay);

            return elm;
        }

        internal void PlayCtrl() => ctrl.PlayCtrl();

        public override string ToString() => $"[{index} - {ctrl} - {type}]";

        public bool Equals(WithElm other) => index == other.index && ctrl.Equals(other.ctrl) && delayCarrier.Equals(other.delayCarrier) && type == other.type && relative.Equals(other.relative);
        public override bool Equals(object obj) => obj is WithElm other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(index, ctrl, delayCarrier, (int)type, relative);
    }

    // 全局的一个comparer：
#if UNITY_7000_0_OR_NEWER
    [NoAutoStaticsCleanup]
#endif
    static readonly EntryComparer entryComparer = new();

    internal class EntryComparer : IComparer<WithElm>
    {
        public int Compare(WithElm a, WithElm b)
        {
            var groupA = GetGroup(a);
            var groupB = GetGroup(b);

            if (groupA != groupB)
                return groupA < groupB ? -1 : 1;

            // 此时如果二者start类型相同，那么那进一步比较
            // 下标或relative：
            return a.type switch
            {
                StartType.Delay or StartType.Start or StartType.End => a.index - b.index,
                StartType.Progress => 
                    a.relative == b.relative ? a.index - b.index : a.relative < b.relative ? -1 : 1,
                _ => 0
            };
        }

        static int GetGroup(WithElm e)
        {
            return e.type switch
            {
                StartType.Delay => 0,
                StartType.Start => 0, // 和 Secs 同组
                StartType.Progress => 1,
                StartType.End => 2,
                _ => throw new Exception("unexpected path")
            };
        }
    }
}