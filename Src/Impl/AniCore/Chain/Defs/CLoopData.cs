using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    // 这个数据是每个节点绑定的：
    internal struct CLoopData
    {
        internal RefList<CLoop> cLoops;
        int maxIdx;

        internal CLoopData(int _)
        {
            cLoops = new(5);
            maxIdx = 0;
        }

        internal void Reset()
        {
            cLoops.Clear(); // 这里应该在这里做，因为只是把count置为0，而不是清引用
            maxIdx = 0; // 这个可以不写，因为当loop count为0时，会无条件覆盖，但为了逻辑完整性，还是写一下
        }

        // from：当前元素在node list的下标是？
        internal void AddLoop(int begin, int end, int rounds, int from)
        {
            FillBefore(begin, from);

            cLoops.Add(new() { begin = begin, end = end, rounds = rounds });
            maxIdx = Math.Max(maxIdx, end);
        }

        // 检查尾部是否已经Fill了？
        internal void EnsureTail(ref RefList<AniCore> nodeList)
        {
            var lastNodeIndex = nodeList.Count - 1;
            // 最大下标一定小于等于最后的下标：
            Assert.That(maxIdx <= lastNodeIndex);

            if (maxIdx == lastNodeIndex) return;

            AddSingleRound(maxIdx + 1, lastNodeIndex);

            maxIdx = lastNodeIndex; //别忘了更新这里，防止二次进入
        }

        void AddSingleRound(int begin, int end) => cLoops.Add(new() { begin = begin, end = end, rounds = 1 });

        // 填充前面的部分：
        // 所谓from，就是指当前元素的nodeList中下标是，因为此时下标是从from开始，
        // 而不再是0：
        void FillBefore(int begin, int from)
        {
            if (begin == from) return;

            var newEnd = begin - 1;

            //当loops为空时：
            if (cLoops.Count == 0)
            {
                AddSingleRound(from, newEnd);
                maxIdx = newEnd; // 这里不用比较
                return;
            }

            // 当loops不为空时：
            var newBegin = maxIdx + 1;

            if (newBegin <= newEnd)
            {
                AddSingleRound(newBegin, newEnd);
                maxIdx = Mathf.Max(newEnd, maxIdx); // 这里需要比较下最大的，不然用户可能后面传的to比前面的小
            }
        }
    }

    // 就是一个接力的超时控制：
    internal struct RelayTimer
    {
        AniCore curRunner;

        float secs;
        float timer;

        // 是否启用就是不等于-1：
        bool enabled
        {
            get
            {
                Assert.That(secs is -1 or >= 0);
                return secs != -1;
            }
        }

        // 初始化时只设置secs，而runner等待reset时调用：
        internal void Init(float secs) => this.secs = secs;
        
        // 每次重置，同时设置下第一个runner：
        internal void Reset(AniCore firstRunner)
        {
            curRunner = firstRunner;
            timer = 0;
        }

        internal void Relay(AniCore next) => curRunner = next;

        internal bool TryUpdate(AniCore cur)
        {
            if (!enabled) return false;

            // 当启用Timeout当前的runner一定不为null：
            Assert.That(curRunner != null);
            
            if (cur != curRunner) return false;

            // 然后使用当前的实际时间即可：
            // 这里你可能担心同一个对象在一帧中调用两次，实际上不会发生的
            // 因为在on begin时调用和在on progress调用本身就不会同时发生
            // 因为on begin即在start play时处于ready状态时调用的第一帧而已：
            // 当然从整条链第一个元素的on ready时update这个那个时间那一帧是
            // 多余的，但是后面的元素on ready就不是多余的了，因为中间本来就有间隔：
            timer += cur.curStage.effectiveDeltaTime;

            return timer >= secs;
        }
    }

    internal struct CLoop
    {
        // 如果不为null，那么算做无限循环除非return true:
        internal CondCb until;
        // 这里我们使用的是接力timeout：
        internal RelayTimer timer;

        internal int begin, end;
        internal int rounds;
        // 记录着跳出cloop的frame是？用于跳出cloop时发送了cmd的防
        // 重入功能，这个本身是自过期的，所以可以不用在reset时重置：
        // 这个只能绑定在这里，因为当前一帧中有前一个loop和当前的，
        // 那么如果刚好这个前一个loop的元素在后一个执行，同时它的loop
        // 也设定了break，那么就使用了不该它用的frame count就不对了，
        // 所以这里不应该记录在cloop session中：
        internal int breakCLoopFrame;

        internal bool breakLoop, once;

        // 当前这帧是否是跳出cloop的的这帧？
        internal bool isBreakCLoopFrame => breakCLoopFrame == Time.frameCount;

        internal bool useUntil => !until.isNull;
        // 这样until也算无限循环了：
        internal bool infinite => rounds == -1 || !until.isNull;

        // 这里还需要一个判定当前下标是否属于这个loop的函数，用于loop
        // 的break功能：
        internal bool InRange(AniCore core) => core.nodeIdx >= begin && core.nodeIdx <= end;

        public override string ToString() => $"[({begin}-{end}) {{{rounds}}}]";
    }
}