using System;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    /// <summary>
    /// 这个就是承载操作控制池化的 Ani 的管理者。
    /// </summary>
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public partial class PoolMgr : IDisposable
    {
        /// <summary>
        /// 当前在 Pool 中空闲的元素数量。
        /// </summary>
        public int idleCnt => idleList.Count + (recent != null ? 1 : 0);

        /// <summary>
        /// 当前正在场上使用的元素数量。
        /// </summary>
        public int rentsCnt => rentList.Count;

        /// <summary>
        /// 当前总共有多少个元素。
        /// </summary>
        public int total => idleCnt + rentsCnt;

        /// <summary>
        /// 返回可迭代的借出去的对象。
        /// *注意不能此时不能再对当前PoolMgr进行一些集合操作，否则会出现集合操作异常。
        /// </summary>
        public RentsEnumerable Rents() => new(this);

        /// <summary>
        /// 遍历每个激活的 Ani。不带参数版本。
        /// *注意不能此时不能再对当前PoolMgr进行一些集合操作，否则会出现集合操作异常。
        /// </summary>
        /// <param name="cb">遍历回调。</param>
        /// <param name="arg">回调参数。</param>
        public void ForEach<T>(AniAction<T> cb, T arg )
        {
            if (disposed || cb == null) return;
            
            foreach (var ani in Rents())
                cb.Invoke(new(ani, arg));
        }

        /// <summary>
        /// 遍历每个激活的 Ani。带参数版本。
        /// *注意不能此时不能再对当前PoolMgr进行一些集合操作，否则会出现集合操作异常。
        /// </summary>
        /// <param name="cb">遍历回调。</param>
        public void ForEach(Action<Ani> cb)
        {
            if (disposed || cb == null) return;
            
            foreach (var ani in Rents())
                cb.Invoke(ani);
        }

        /// <summary>
        /// 清空场上和空闲的元素，并从字典中删除存在。
        /// </summary>
        public void Dispose() => Dispose(true);
        
        /// <summary>
        /// 清空场上和空闲的元素，并从字典中删除存在。
        /// 是否同步 dispose 每个元素的 withs 元素？
        /// </summary>
        public void Dispose(bool includeWiths) => DisposeImpl(includeWiths);
  }

    /// <summary>
    /// Actives 的可枚举结构体。
    /// </summary>
    public readonly struct RentsEnumerable
    {
        readonly PoolMgr poolMgr;

        internal RentsEnumerable(PoolMgr poolMgr) => this.poolMgr = poolMgr;

        /// <summary>
        /// 获取枚举器。
        /// </summary>
        public RentsEnumerator GetEnumerator() => new(poolMgr);
    }

    /// <summary>
    /// Actives 的枚举器。
    /// </summary>
    public struct RentsEnumerator
    {
        readonly PoolMgr poolMgr;
        int index;

        internal RentsEnumerator(PoolMgr poolMgr)
        {
            this.poolMgr = poolMgr;
            // 当创建的时候我们就让它为 true：
            // poolMgr.enumeratingActives = true;
            index = 0;
            Current = default;
        }

        /// <summary>
        /// 当前元素。这里要支持迭代器必须是 Property。
        /// </summary>
        public Ani Current { get; private set; }

        /// <summary>
        /// 移动到下一个元素。
        /// </summary>
        public bool MoveNext()
        {
            if (poolMgr.disposed)
            {
                // 当已经dispose后，不能再操作：
                Log.Warning($"当前 {nameof(RentsEnumerator)} 的 {nameof(poolMgr)} 已经 {nameof(PoolMgr.Dispose)} 了，不能再执行迭代操作，已忽略");
                return false;
            }

            if (index == poolMgr.rentList.Count) return false;

            Current = poolMgr.rentList[index++];
            return true;
        }
    }
}