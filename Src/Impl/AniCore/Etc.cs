using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
#region BuilderCheck

    internal AniCore SetLastMethodType(MethodType methodType)
    {
        lastMethodType = methodType;
        return this;
    }

    // 设置当前函数为tween
    internal void CheckAndSetTween(TweenType tweenType)
    {
        // 每次判断下：
        ThrowIfAnyRunUntilWhenAddTween();

        // 相当于每次开启一个新的上下文：
        lastMethodType = MethodType.Tween;
        lastTweenMethod = tweenType;
    }

    void ThrowIfAnyRunUntilWhenAddTween()
    {
        if (anyRunUntil)
            throw Log.NewInvalidOperationException($"Ani \"{name}\" 不支持的操作，当存在 Stage 的 {nameof(PlayType)} 为 Until 系列时，不能添加 Tween");
    }



    internal void CheckOneOfTwoLoopsEmpty(int loopCnt, string method)
    {
        if (loopCnt == 0)
            throw Log.NewArgumentOutOfRangeException(nameof(loopCnt), $"Ani \"{name}\" 当 Loop 为空时不能调用 {method} 方法");
    }

#endregion

#region GetTotal

    internal float GetTotDuration()
    {
        // fast path:
        // 如果有任意一个run until，那么必然是-1
        // 同时注意这个变量也是动态维护的：
        if (anyRunUntil) return -1;

        // 如果没有脏，那么直接返回，不需要计算
        // 注意这里如果tot是-1，同时dirty了，还是需要计算
        // 因为可以从tot-1变到非-1，比如先Stage().Until()
        // 再Duration(stageIdx)
        if (!state.totalDurationDirty) return state.totDuration;

        state.totDuration = GetTotDurationImpl();
        state.totalDurationDirty = false;

        return state.totDuration;
    }

    // 基本上就sub stage和添加loop时需要mark dirty：
    internal void MarkTotalDurationDirty() => state.totalDurationDirty = true;

    // 获得总共的持续时长，其中如果有until类型或无限循环，那么返回-1
    float GetTotDurationImpl() => useLinear ?
        GetLinearDuration(0, stageCount - 1) : GetLoopDuration();

    float GetLoopDuration()
    {
        // 每次get前需要先检查是否已经set last loop：
        CheckLastLoop();

        var sum = 0f;

        for (var i = 0; i < loopCnt; i++)
        {
            // 对于loop，我们需要先获得一轮的总duration，
            // 再乘以rounds：
            ref var loop = ref loops[i];
            // 如果是无限的，那么也返回-1：
            if (loop.infinite) return -1;

            var roundDuration = GetRoundDuration(loop.begin, loop.end);

            // 因为上面已经判断了，所以这里一定不会有-1：
            Assert.That(roundDuration != -1);
#if UNITY_EDITOR
            // 如果有，直接返回-1
            if (roundDuration == -1) return -1;
#endif

            // 然后让一轮的乘以rounds：
            sum += roundDuration * loop.rounds;
        }

        return sum;
    }

    // get round就是get linear一样的：
    float GetRoundDuration(int loopBg, int loopEnd) => GetLinearDuration(loopBg, loopEnd);

    // 注意to是包含的：
    float GetLinearDuration(int from, int to)
    {
        var sum = 0f;

        for (var i = from; i <= to; i++)
        {
            var d = stages[i].duration;

            // 这里加个guard，就是当stage是run until时，duration一定是-1：
            Assert.That(!stages[i].runUntil || (stages[i].runUntil && stages[i].duration == -1));

            // 那么一定不会再有d为-1了：
            Assert.That(d != -1);
#if UNITY_EDITOR
            if (d == -1)
            {
                // 只有在until系列下才是-1
                Assert.That(stages[i].runUntil);
                return -1;
            }
#endif

            sum += d;
        }

        return sum;
    }

    // 获取总阶段数，包含循环计算的轮数，比如2轮那么这个loop的阶段数就要
    // 乘以2：
    internal float GetTotStageCnt()
    {
        if (!state.totalDurationDirty) return state.totStages;

        state.totStages = GetTotStageCntImpl();
        state.totalDurationDirty = false;

        return state.totStages;
    }

    float GetTotStageCntImpl() => useLinear ? stageCount : GetLoopStages();

    float GetLoopStages()
    {
        // 每次get前需要先检查是否已经set last loop：
        CheckLastLoop();

        var sum = 0f;

        for (var i = 0; i < loopCnt; i++)
        {
            // 对于loop，我们需要先获得一轮的总duration，
            // 再乘以rounds：
            ref var loop = ref loops[i];
            // 如果是无限的，那么也返回-1：
            if (loop.infinite) return -1;

            // 这里别忘了乘以rounds：
            sum += (loop.end - loop.begin + 1) * loop.rounds;
        }

        return sum;
    }

    // 获得当前全部阶段的总进度：
    internal float GetTotProgress()
    {
        // 首先判定是否有until的，直接返回-1即可：
        if (anyRunUntil) return -1;

        // 首先获取分母：
        var totStages = GetTotStageCnt();
        // 如果当前分母总阶段数为-1，那么说明有无限循环或任意的
        // Until PlayType，直接返回-1，给上层处理：
        if (totStages == -1) return -1;

        // 最后这里取最小值是因为在最后一个阶段完成后completes也会++
        // 此时再加上完成的进度1就多了一个阶段，即分子除分母溢出了1
        // 所以需要再减：
        return Mathf.Min((playSession.stageCompletes + GetCurBlendedProgress()) / totStages, 1);
    }

    // 所谓Blended Progress就是指delay和运行的进度的相加：
    internal float GetCurBlendedProgress()
    {
        // 正常讲这里的算法对于动态变化delay和duration是有问题的，但是问题不大
        // 又或者在立马设置delay为0时，整体进度重新只计算playing的(注意此时就不算useDelay了)，
        // 因为delay的权重为0了 // 之前计算的delay进度不算了，这些都是意料之的，
        // 因为真实计算开销太大（虽然没有认真想过）也没必要，为了这1%的corner case浪费性能，
        // 实属没必要：
        if (curStage.useDelay)
        {
            // 我们保证delay在任意状态下都是正确的，只要使用了delay
            // 那么正在delay中，那么是实时的，delay完了Playing，那么
            // 就是大于等于1的数：
            // 这里我们使用min 1也同时能处理当delay动态设置为0时这个值
            // 变成了正无穷，那么也是返回1，正确，并且当前直接设置为0表示结束
            // delay，那么也就是这个进度变为1了，也是符合逻辑的，并且config.delay
            // 不能设置0，没问题：
            // 我们先找到delay Weight和duration Weight，然后再加权即可：
            var delayWeight = curStage.delay / (curStage.delay + curStage.duration);
            var durationWeight = 1 - delayWeight;

            var delayProgress = Mathf.Min(1, curDelayProgress);

            return delayProgress * delayWeight + GetCurElapsedProgress() * durationWeight;
        }

        return GetCurElapsedProgress();
    }

    // 这里是计算了前进或后退的进度的：
    float GetCurElapsedProgress()
    {
        // 先获取当前运行阶段的进度，这个值保证在任意时刻都是正确的：
        var elapsedProgress = curStageProgress;
        // 如果是backward，那么用1去减算减进度：
        if (curStage.backward) elapsedProgress = 1 - elapsedProgress;

        return elapsedProgress;
    }

#endregion

#region ID

    internal void AddStageID(string id, int stageIdx)
    {
        // 先假定一定在范围内：
        Assert.That(stageIdx < stageCount);

        // 那么添加stage时跟在后面必定是count - 1的下标：
        if (!cold.idConfig.stageDict.TryAdd(id, stageIdx))
            ThrowRepeatId(nameof(Ani.StageId), nameof(Ani.Stage), id);
    }

    internal int LookupStageIdx(string id, string method) => cold.idConfig.stageDict.TryGetValue(id, out var idx) ? idx :
        ThrowUnfoundKey(method, nameof(Ani.Stage), id);

    internal void AddLoopID(string id)
    {
        Assert.That(loopCnt > 0);

        if (!cold.idConfig.loopDict.TryAdd(id, loopCnt - 1))
            ThrowRepeatId(nameof(Ani.Id), nameof(Ani.Loop), id);
    }

    internal int LookupLoopIdx(string id, string method) => cold.idConfig.loopDict.TryGetValue(id, out var idx) ? idx :
        ThrowUnfoundKey(method, nameof(Ani.Loop), id);

    internal void AddCLoopID(string id)
    {
        // 一定有元素，因为必须要先有ChainLoop调用才能使用这里：
        Assert.That(_nodeData.cLoopData.cLoops.Count > 0);

        // 这里访问的是当前元素的cloops，而不是session header的：
        if (!cold.idConfig.chainLoopDict.TryAdd(id, _nodeData.cLoopData.cLoops.Count - 1))
            ThrowRepeatId(nameof(Ani.Id), nameof(Ani.ChainLoop), id);
    }

    internal int LookupCLoopIdx(string id, string method) => cold.idConfig.chainLoopDict.TryGetValue(id, out var idx) ? idx :
        ThrowUnfoundKey(method, nameof(Ani.ChainLoop), id);

    internal int ThrowUnfoundKey(string method, string idType, string key) =>
        throw Log.NewKeyNotFoundException($"Ani \"{name}\" 在调用 {method} 查找 {idType} ID 时，找不到相应的 Key：`{key}`");

    internal void ThrowRepeatId(string method, string idType, string key) =>
        throw Log.NewArgumentException($"Ani \"{name}\" 在调用 {method} 添加 {idType} ID 时，已存在重复的 Key：`{key}`");

#endregion

#region Lifetime

    internal void ClearAndSetLifetime(Lifetime lifetime)
    {
        // 这个不能提前返回，因为像Pool、Chain的二次设置就是报错
        // if (lifetime == this.lifetime) return;

        switch (config.lifetime)
        {
            // 什么新的都可以覆盖
            case Lifetime.Owned: break;

            // 如果是这两种生命周期，那么不能更改：
            case Lifetime.Cache:
                // Log.Info($"Ani \"{name}\" 正在从 {nameof(Lifetime.Cache)} 生命周期切换到 {lifetime} ，原有的Cache将被删除");

                RemoveCacheImpl();
                break;

            case Lifetime.Pool:
                throw Log.NewInvalidOperationException($"Ani \"{name}\" 不能修改已经是 {nameof(Lifetime.Pool)} 的生命周期，请使用 {nameof(PoolMgr)}.{nameof(PoolMgr.Dispose)} 统一清理");

            case Lifetime.OneShot:
                // Log.Info($"Ani \"{name}\" 正在从 {nameof(Lifetime.OneShot)} 生命周期切换到 {lifetime} ");
                break;

            // 如果是global的，我们需要先把原先的删除：
            case Lifetime.Global:
                // Log.Info($"Ani \"{name}\" 正在从 {nameof(Lifetime.Chain)} 生命周期 {cold.config.globalKey} 切换到 {lifetime} ，原有的 Global Key 将被删除");

                // 这里只是删除，因为覆盖的就是当前元素：
                RemoveGlobalRaw();
                break;

            case Lifetime.Chain:
                throw Log.NewInvalidOperationException($"Ani \"{name}\" 不能修改已经是 {nameof(Lifetime.Chain)} 的生命周期，请先使用 {nameof(Ani.DetachNode)} / {nameof(Ani.SplitChain)} 解构或释放链上的所有元素");

#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }

        config.lifetime = lifetime;
    }

    internal void SetLifetime(Lifetime lifetime) => config.lifetime = lifetime;

    internal void SetCacheData(CacheType cacheType, string id)
    {
        // 这个数据属于core级别的了，所以需要放到这里：
        cold.lifeTimeData.cacheType = cacheType;
        cold.lifeTimeData.id = id;
    }

    // 这里直接使用remove，不dispose：
    void RemoveGlobalRaw()
    {
        var removed = Ani.globalDict.Remove(cold.lifeTimeData.globalKey);
        Assert.That(removed);
    }

    void RemoveCacheImpl()
    {
        var root = GetRootStage();

        // 注意这里只有duration是不变的，其它的play类型都要变这个duration
        var duration = GetCacheDuration(root);

        // 然后我们直接调用即可，注意playData是取的root的：
        var removed = Ani.RemoveCacheImpl(out _, go, cold.lifeTimeData.cacheType,
            root.playData.aniName, root.playData.layer, root.playData.until.cond,
            duration, cold.lifeTimeData.id);

        Assert.That(removed);
    }

    internal static float GetCacheDuration(Stage root) => root.playType == PlayType.Duration ? root.duration : -1;

#endregion
}

internal struct RefList<T>
{
    internal T[] arr;
    // 我们可以直接设置这个count，但是要保证不能越界：
    internal int Count { get; set; }

    int cap => arr.Length;

    // 或者最后一个元素，caller保证cnt不为0：
    internal ref T last => ref arr[Count - 1];
    internal bool isNull => arr == null;

    // 构造函数
    internal RefList(int cap)
    {
        arr = cap == 0 ? Array.Empty<T>() : new T[cap];
        Count = 0;
    }

    // 这个没有检查，用于遍历：
    internal T Get(int index) => arr[index];

    // 索引器：返回 ref 引用
    internal ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
#if UNITY_EDITOR
            // 这里需要判断的是cnt，而不是cap：
            ThrowIfOutOfRange(index);
#endif
            return ref arr[index];
        }
    }

    // 添加元素
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Add(in T item)
    {
        GrowOnAddOne();
        arr[Count++] = item;
    }

    // 移除元素（交换到末尾，O(1)）
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RemoveAt(int index)
    {
        ThrowIfOutOfRange(index);
        RemoveAt_Unchecked(index);
    }

    internal T Pop()
    {
        /* 这里假定使用时至少有一个元素，由caller保证：*/
        Assert.That(Count > 0);
        var last = Count - 1;

        // 获得最后一个，然后覆盖：
        var ret = arr[last];

        // 可以不设置，因为是结构体，本身不需要设置；
        // 如果是引用，一般都是用的对象池的，本身就是要
        // 复用的，所以这里偷一点：
        // arr[last] = default;

        Count--;
        return ret;
    }

    internal void RemoveAt_Unchecked(int index)
    {
        Count--;

        if (index < Count)
            arr[index] = arr[Count];
    }

    // 追加 T[] 全量：
    internal void CopyFrom(T[] src)
    {
        Assert.That(src != null);
        CopyFromImpl(src, src!.Length);
    }

    // 追加另一个 RefList（保留原有断言）：
    internal void CopyFrom(ref RefList<T> src)
    {
        Assert.That(!isNull && !src.isNull);

        CopyFromImpl(src.arr, src.Count);
    }

    // 追加一段 T[]（从 src 的 0 开始，拷贝 srcCount 个）：
    void CopyFromImpl(T[] src, int srcCount)
    {
        if (srcCount <= 0) return;

        Assert.That(src != null && srcCount <= src.Length);

        EnsureExtra(srcCount);
        Array.Copy(src!, 0, arr, Count, srcCount);
        Count += srcCount;
    }

    // 提供对span的支持：
    internal Span<T> AsSpan() => arr.AsSpan(0, Count);
    internal ReadOnlySpan<T> AsReadOnlySpan() => arr.AsSpan(0, Count);

    /// <summary>
    /// 从任意 IEnumerable&lt;T&gt; 高效追加（Clear 后调用）。
    /// 按运行时类型分派：数组 Array.Copy / List 索引 / IReadOnlyList 索引 /
    /// IReadOnlyCollection 预分配 + foreach / 纯 IEnumerable foreach。
    /// 引用类型不装箱；值类型走具体 struct 的 foreach（不装箱）。
    /// </summary>
    internal void FillFrom<I>(I src) where I : IEnumerable<T>
    {
        Assert.That(src != null);
        // if (src == null) return;

        if (Utils.IsRef<I>())
        {
            switch (src)
            {
                case T[] arr: CopyFrom(arr); break;

                case List<T> list:
                    EnsureExtra(list.Count);

                    foreach (var t in list)
                        Add(t);

                    break;

                case IReadOnlyList<T> rol:
                    EnsureExtra(rol.Count);

                    for (var i = 0; i < rol.Count; i++)
                        Add(rol[i]);
                    break;

                case IReadOnlyCollection<T> roc:
                    EnsureExtra(roc.Count);

                    foreach (var item in src)
                        Add(item);
                    break;

                default:
                    foreach (var item in src)
                        Add(item);
                    break;
            }
        }
        else
        {
            // 值类型：不 switch（避免装箱），直接 foreach（TEnumerable 是具体 struct，foreach 不装箱）
            foreach (var item in src)
                Add(item);
        }
    }

    /// <summary>
    /// 确保容量 >= <c>Count + extra</c>，不够则扩容。
    /// <para/>
    /// 用于“再添加 <paramref name="extra"/> 个元素”前确保容量。
    /// </summary>
    /// <param name="extra">额外需要的元素数（相对于当前 Count）。</param>
    internal void EnsureExtra(int extra)
    {
        var requiredCap = Count + extra;

        if (cap >= requiredCap) return;

        var newCap = Mathf.NextPowerOfTwo(Mathf.Max(requiredCap, 4));

        var newBuffer = new T[newCap];

        if (Count > 0)
            Array.Copy(arr, newBuffer, Count);

        arr = newBuffer;
    }

    // 清空
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Clear()
    {
        // 可以不写，因为对象池用得多，元素会相互覆盖：
        // if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
        //     Array.Clear(arr, 0, cap);
        Count = 0;
    }

    // 扩容
    void GrowOnAddOne()
    {
        // count一定是小于等于cap的，因为是一个个加的：
        Assert.That(Count <= cap);

        if (Count != cap) return;

        // 如果为空那么返回4的new cap：
        var newCap = cap == 0 ? 4 : cap << 1;
        var newBuffer = new T[newCap];

        if (Count > 0)
            Array.Copy(arr, newBuffer, arr.Length);

        arr = newBuffer;
    }

    void ThrowIfOutOfRange(int index)
    {
        if ((uint)index >= (uint)Count)
            throw new IndexOutOfRangeException();
    }

    // ===== 结构体枚举器： =====
    public RefListEnumerator GetEnumerator() => new(arr, Count);

    internal struct RefListEnumerator
    {
        readonly T[] arr;
        readonly int count;
        int index;

        internal RefListEnumerator(T[] arr, int count)
        {
            this.arr = arr;
            this.count = count;
            index = -1;
        }

        // 提供ref版本更强：
        public ref T Current => ref arr[index];
        // public T Current => arr[index];

        public bool MoveNext()
        {
            index++;
            return index < count;
        }

        public void Reset() => index = -1;
    }

    /// <summary>
    /// 反向遍历枚举器。
    /// </summary>
    public RefListReverseEnumerable Rev() => new(arr, Count);

    /// <summary>
    /// 反向可枚举结构体。
    /// </summary>
    internal readonly struct RefListReverseEnumerable
    {
        readonly T[] arr;
        readonly int count;

        internal RefListReverseEnumerable(T[] arr, int count)
        {
            this.arr = arr;
            this.count = count;
        }

        public RefListReverseEnumerator GetEnumerator() => new(arr, count);
    }

    /// <summary>
    /// 反向遍历枚举器。
    /// </summary>
    internal struct RefListReverseEnumerator
    {
        readonly T[] arr;
        readonly int count;
        int index;

        internal RefListReverseEnumerator(T[] arr, int count)
        {
            this.arr = arr;
            this.count = count;
            index = count;
        }

        /// <summary>
        /// 当前元素的 ref 引用。
        /// </summary>
        public ref T Current => ref arr[index];

        /// <summary>
        /// 向前移动到下一个元素（倒序遍历）。
        /// </summary>
        public bool MoveNext()
        {
            index--;
            return index >= 0;
        }

        /// <summary>
        /// 重置到起始位置。
        /// </summary>
        public void Reset() => index = count;
    }

    public override string ToString()
    {
        var buf = new StringBuilder();
        buf.Append("[");

        for (var i = 0; i < Count; i++)
        {
            buf.Append(this[i]);

            if (i < Count - 1)
                buf.Append(", ");
        }

        buf.Append("]");
        return buf.ToString();
    }
}