using EasyAniLib;

partial class AniCore
{
    // 这里是一种前驱式的set，就是只设置上一个元素的下一个元素信息，
    // 因为原始的StageMgr结构没法变，而不是直接保存下一个结点，和传统
    // 链表相比只是把节点数据放到了上一个元素上而不是元素本身：
    // 这里放开，可以添加null作为下一个元素：
    internal void Chain(AniCore next, float relativeOrAfter, bool delay)
    {
        // 初始状态：
        // 如果对第二个元素再次调用Chain，那么这里必然为null，同时会触发SetChainLifetime
        // 中的异常，效果是和正常的一样的，只是逻辑上不太严谨：
        if (lastNode == null)
        {
            SetChainLifetime();
            // 首先设置自己的下标为0：
            nodeIdx = 0;

            // 如果上一个为空，那么说明当前节点是根节点并且没有
            // set还，就是哪怕是它们俩清空必须要同步：
            Assert.That(!nextNode.hasVal);
            // 这里是设置自己为自己的header，即第一次设置时：
            header = this;
            _headerCommon.nodeList.Add(this);

            // 对于next null的判断，在里面有：
            SetNextNode(this, next, relativeOrAfter, delay);
        }
        // 更新chain中最后一个节点的next元素的值和类型即可：
        else lastNode.SetNextNode(this, next, relativeOrAfter, delay);

        // 每次都更新当前builder chain中最后一个元素的值，也就是mgr：
        lastNode = next;
    }

    void SetChainLifetime()
    {
        // 检查是否已经属于某个Chain了：
        if (lifetime == Lifetime.Chain)
            throw Log.NewInvalidOperationException($"当前Ani \"{name}\" 已经属于 Chain Header {header.name}，不能二次使用 Chain，如果需要使用 Chain 嵌套可以考虑用 With 代替或使用 {nameof(Ani.OnChainEnd)} 事件拼接，或者先使用 {nameof(Ani.SplitChain)} 解构原有的 Chain，再二次使用这个 Ani，或者存在当前 Ani 在链中 Chain 了一个 Null 的 Ani 作为子节点，那么此时不能 Chain 其他元素，Null 节点只能作为最后出现");

        // 二次判断：
        if (lifetime != Lifetime.Owned)
            throw Log.NewInvalidOperationException($"当前Ani \"{name}\" 生命周期为 {lifetime}，调用 {nameof(Ani.Chain)} 只能是从 {Lifetime.Owned} 生命周期转换到 {Lifetime.Chain} , 可以先调用 Ani.{nameof(Ani.Owned)} 手动切换生命周期");

        // 最后设置成功：
        SetLifetime(Lifetime.Chain);
    }

    // 设置当前节点的下一个节点信息：
    void SetNextNode(AniCore header, AniCore next, float relativeOrAfter, bool delay)
    {
        if (next == null) return;

        // 首先初始化节点：
        nextNode.Init(next, relativeOrAfter, delay);

        next.header = header;

        next.SetChainLifetime();
        // 这里都是从当前上一个开始调用，然后设置当前的下标
        next.nodeIdx = nodeIdx + 1;

        // 注意这里一定要是nodeList而不是_headerCommon.nodeList，因为主调者可能不是Header
        // 而是next
        nodeList.Add(next);
    }

    // 每次header就是从自己开始：
    // 所谓until inactive就是指开启后只遍历到未激活的元素：
    // 在调用时需要保证Ani没有过期：
    internal ChainEnumerable ChainNodes(bool untilInactive = false) => new(this, untilInactive);

    internal readonly struct ChainEnumerable
    {
        readonly AniCore header;
        readonly bool untilInactive;

        internal ChainEnumerable(AniCore header, bool untilInactive)
        {
            this.header = header;
            this.untilInactive = untilInactive;
        }

        public ChainEnumerator GetEnumerator() => new(header, untilInactive);
    }

    internal struct ChainEnumerator
    {
        AniCore cur;
        readonly bool untilInactive;

        internal ChainEnumerator(AniCore header, bool untilInactive)
        {
            cur = header;
            // 初始化为null，因为本来每次都会set：
            Current = null;
            this.untilInactive = untilInactive;
        }

        // 这里遍历时由Chain的生命周期周期保证任意元素不会过期，因为此时能
        // 过期的手段只有DisposeChain，而一旦这样做了，那么全部运行的元素都会
        // 脱离调度停止，整个链就不存在了，也就不会再次调用发生什么过期的情况了：
        public AniCore Current { get; private set; }

        // 注意这个API只能内部使用，因为需要用到每个元素的
        // active状态，不能出现边遍历边修改这个值，因为这样
        // 可能会出问题：
        public bool MoveNext()
        {
            // 如果当前的不为null，那么第一个必定有元素不为null
            // 返回true：
            if (cur != null)
            {
                // 当当前元素未激活，同时开启了只遍历到未激活元素时，
                // 那么我们返回false
                if (!cur.chainActive && untilInactive)
                    return false;

                Current = cur;
                cur = cur.nextNode.core;
                return true;
            }

            return false;
        }
    }
}