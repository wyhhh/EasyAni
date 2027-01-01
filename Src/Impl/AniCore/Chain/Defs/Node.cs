using EasyAniLib;

partial class AniCore
{
    internal struct Node
    {
        // 当前节点中的元素是？这里一般只用作当前mgr的next节点
        internal AniCore core;

        internal StartType type;
        
   
        
        // 相对于当前元素进度而言，在这个时候启动下一个节点：
        internal float relative;

        // 这个flag用于记录总的是否应该跳过这个节点
        // 比如一开始计算后没有next，那么skip；或者一开始就已经
        // secs启动了，skip；或者中途进度启动了，也skip，那么只需要
        // 一个条件就整体跳过：
        internal bool skipThis;

        // 在开端是否需要立马启动？主要用于跳出循环后立马启动下一个元素：
        // internal bool forceStartOnBegin;
        // 这是个特殊的标志，就是说在使用cloop时是否是一轮的最后一个
        // 元素转到第一个元素中：
        // 或者是本身作为回调节点需要把下一个元素在末尾启动：
        internal bool forceStartOnEnd;
        // 下一个元素是否正处于转loop过程中？
        internal bool transitionLoop;

        /* 属性： */
        // 在多少秒后执行？注意这个变量就是用的relative：
        internal float delay => relative;
        internal bool hasVal => core != null;

        // 清除节点数据：
        internal void Clear()
        {
            core = null;
        }

        // 初始化这个Node节点：
        internal void Init(AniCore core, float relativeOrAfter, bool delay)
        {
            SetStartTiming(ref type, ref relative, relativeOrAfter, delay);
            this.core = core; 
        }
    }
}