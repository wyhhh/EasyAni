

using EasyAniLib;

partial class AniCore
{
    // 专属于每个节点的数据：
    internal struct NodeData
    {
        // 用于chain loop功能实现：
        internal CLoopData cLoopData;
        // 当前的延迟carrier是？
        internal Ani delayCarrier;
        
        // 当前元素处于哪个下标？
        internal int index;
        
        // 是否使用Chain？
        internal bool chainActive;
        // 是否启用等待withs一起完成的功能？
        internal bool waitForWiths;
        
        // 当前元素是否正在完成chain状态中？
        internal bool completingChain;
        
        internal NodeData(int _)
        {
            cLoopData = new(0);
            delayCarrier = default;
            // 默认激活chain功能：
            index = 0;
            
            chainActive = true;
            waitForWiths = true;
            completingChain = false;
        }

        // Reset时每次clear cloops：
        internal void Reset()
        {
            cLoopData.Reset();
            delayCarrier = default;
            
            index = 0;
            
            // 默认激活chain功能：
            chainActive = true;
            waitForWiths = true;
            completingChain = false;
        }
    }
}