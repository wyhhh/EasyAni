using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    /// <summary>
    /// 空类型占位符。
    /// <para/>
    /// 用于泛型参数“不需要任何额外数据”时的补位，避免用 <c>object</c> / <c>null</c> 造成装箱或语义模糊。
    /// 只有一个值：<see cref="Default"/>。也可通过 <c>default(Unit)</c> 获取。
    /// </summary>
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    public readonly partial struct Unit : IEquatable<Unit>
    {
        /// <summary>
        /// 唯一的 <see cref="Unit"/> 值。
        /// </summary>
        public static readonly Unit Default = default;

        /// <summary>
        /// 已经分配好的 UnitObj Object类型，那么可以在每次
        /// <code>object arg; arg = UnitObj;</code> 时实现 0
        /// 装箱：
        /// </summary>
#if UNITY_7000_0_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        public static readonly object UnitObj = Default;

        /// <summary>
        /// 将 <paramref name="arg"/> 转为 <see cref="object"/>。
        /// <para/>
        /// 对 <see cref="Unit"/> 特化：返回预分配的 <see cref="UnitObj"/>，避免每次装箱分配。
        /// 其他类型正常装箱（值类型分配 boxed 对象，引用类型直接返回）。
        /// <para/>
        /// 注意：只对 <see cref="Unit"/> 有缓存优化，其他值类型每次调用仍会装箱。
        /// </summary>
        /// <typeparam name="T">参数类型。</typeparam>
        /// <param name="arg">要转为 <see cref="object"/> 的值。</param>
        /// <returns>
        /// <typeparamref name="T"/> 为 <see cref="Unit"/> 时返回 <see cref="UnitObj"/>；
        /// 否则返回 <paramref name="arg"/>（值类型装箱，引用类型直接返回）。
        /// </returns>
        public static object BoxCache<T>(T arg) => typeof(T) == typeof(Unit) ? UnitObj : arg;

        /// <summary>
        /// 所有 <see cref="Unit"/> 都相等，始终返回 <c>true</c>。
        /// </summary>
        public bool Equals(Unit other) => true;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Unit;

        /// <inheritdoc/>
        public override int GetHashCode() => 0;

        /// <inheritdoc/>
        public override string ToString() => "()";

        /// <summary>
        /// 所有 <see cref="Unit"/> 都相等，始终返回 <c>true</c>。
        /// </summary>
        public static bool operator ==(Unit a, Unit b) => true;

        /// <summary>
        /// 所有 <see cref="Unit"/> 都相等，始终返回 <c>false</c>。
        /// </summary>
        public static bool operator !=(Unit a, Unit b) => false;
    }

    public static partial class Anis
    {
        // 批量配置：

#region Build

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// <para/>
        /// <paramref name="factory"/> 收到的 <see cref="MapCtx{T}"/> 包含：
        /// <c>go</c>（当前 GameObject）、<c>index</c>（当前下标）、<c>arg</c>（传入的额外参数）。
        /// <para/>
        /// 使用示例（每个 go 按 index 错开时长移动）：
        /// <code>
        /// var anis = AniBatch.Build(
        ///     ctx =&gt; Ani.Stage(ctx.arg[ctx.index], ctx.go).MoveBy(x: ctx.index + 1).Do(),
        ///     new[] { 1f, 1.5f, 2f },
        ///     go1, go2, go3);
        /// </code>
        /// 使用示例（用 arg 传共享配置，避免闭包）：
        /// <code>
        /// var cfg = new MoveCfg { target = Vector3.zero };
        /// var anis = AniBatch.Map(
        ///     ctx =&gt; Ani.Stage(ctx.go).Move(cfg).Do(),
        ///     cfg,
        ///     go1, go2);
        /// </code>
        /// </summary>
        /// <param name="factory">工厂委托，参数为 <see cref="MapCtx{T}"/>。</param>
        /// <param name="arg">传给工厂的额外参数（如时间、配置等）。</param>
        /// <param name="go1">第一个 GameObject。</param>
        /// <param name="groupName">组名是？</param>
        /// <returns>与输入等长的 Ani 数组。</returns>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, string groupName = null) => BuildImpl(factory, arg, go1, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, string groupName = null) => BuildImpl(factory, arg, go1, go2, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, string groupName = null) => BuildImpl(factory, arg, go1, go2, go3, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, string groupName = null) => BuildImpl(factory, arg, go1, go2, go3, go4, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, string groupName = null) => BuildImpl(factory, arg, go1, go2, go3, go4, go5, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, GameObject go6, string groupName = null) => BuildImpl(factory, arg, go1, go2, go3, go4, go5, go6, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, GameObject go6, GameObject go7, string groupName = null) => BuildImpl(factory, arg, go1, go2, go3, go4, go5, go6, go7, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, GameObject go6, GameObject go7, GameObject go8, string groupName = null) => BuildImpl(factory, arg, go1, go2, go3, go4, go5, go6, go7, go8, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, string groupName = null, params GameObject[] gos) => gos.Build(factory, arg, groupName);

        /// <summary>
        /// 数组扩展方法版本，方便链式调用：<c>gos.Map(factory, arg)</c>。
        /// </summary>
        public static Group Build<T>(this GameObject[] gos, Func<MapCtx<T>, Ani> factory, T arg = default, string groupName = null) => Build(CheckMapArg(gos, nameof(gos)).AsSpan(), factory, arg, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// </summary>
        public static Group Build<T>(this List<GameObject> gos, Func<MapCtx<T>, Ani> factory, T arg = default, string groupName = null) => BuildImpl(gos, factory, arg, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani。
        /// <para/>
        /// 由于输入是任意 <see cref="IEnumerable{T}"/>，无法预知数量，返回 <see cref="List{T}"/> 而非数组。
        /// </summary>
        public static Group Build<T, I>(this I gos, Func<MapCtx<T>, Ani> factory, T arg = default, string groupName = null) where I : IEnumerable<GameObject> => BuildImpl(gos, factory, arg, groupName);

        /// <summary>
        /// 对每个 GameObject 调用 <paramref name="factory"/>，创建一个 Ani，返回与输入等长的数组。
        /// <para/>
        /// <see cref="ReadOnlySpan{T}"/> 版本不产生额外分配，适合从数组切片或已有 Span 直接传入。
        /// </summary>
        public static Group Build<T>(this ReadOnlySpan<GameObject> gos, Func<MapCtx<T>, Ani> factory, T arg = default, string groupName = null) => BuildImpl(gos, factory, arg, groupName);

        /// <summary>
        /// 按指定次数调用 <paramref name="factory"/>，创建等长的 Ani 数组。
        /// <para/>
        /// 适合“不需要具体 GameObject、只需按次数批量创建”的场景。
        /// <paramref name="factory"/> 收到的 <see cref="MapCtx{T}"/> 中 <c>go</c> 为 null，
        /// <c>index</c> 为当前次数，<c>arg</c> 为传入的 <paramref name="arg"/>。
        /// </summary>
        /// <param name="factory">工厂委托，参数为 <see cref="MapCtx{T}"/>。</param>
        /// <param name="arg">传给工厂的额外参数。</param>
        /// <param name="count">要创建的数量。</param>
        /// <param name="groupName">GroupName 是？</param>
        /// <returns>长度为 <paramref name="count"/> 的 Ani 数组；若 <paramref name="count"/> 非正，返回 null。</returns>
        public static Group Build<T>(Func<MapCtx<T>, Ani> factory, T arg, int count, string groupName = null) => BuildImpl(factory, arg, count, groupName);

#endregion

        // 对于 Node 的 Chain 批量操作：

#region MakeChain-Nodes

        /* 静态方法版的，注意第一个参数是 Ani： */
        /// <summary>
        /// 创建一个第二个元素为空节点的 Chain。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        public static Ani MakeChain(Ani header) => MakeChain(header, Ani.Null);

        /// <summary>
        /// 以 header 为头节点，批量添加一个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        public static Ani MakeChain(Ani header, Node n1) => header.CheckNonNone().ChainMany(n1);

        /// <summary>
        /// 以 header 为头节点，批量添加两个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        public static Ani MakeChain(Ani header, Node n1, Node n2) => header.CheckNonNone().ChainMany(n1, n2);

        /// <summary>
        /// 以 header 为头节点，批量添加三个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        public static Ani MakeChain(Ani header, Node n1, Node n2, Node n3) => header.CheckNonNone().ChainMany(n1, n2, n3);

        /// <summary>
        /// 以 header 为头节点，批量添加四个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        public static Ani MakeChain(Ani header, Node n1, Node n2, Node n3, Node n4) => header.CheckNonNone().ChainMany(n1, n2, n3, n4);

        /// <summary>
        /// 以 header 为头节点，批量添加五个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        public static Ani MakeChain(Ani header, Node n1, Node n2, Node n3, Node n4, Node n5) => header.CheckNonNone().ChainMany(n1, n2, n3, n4, n5);

        /// <summary>
        /// 以 header 为头节点，批量添加六个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        /// <param name="n6">第六个节点。</param>
        public static Ani MakeChain(Ani header, Node n1, Node n2, Node n3, Node n4, Node n5, Node n6) => header.CheckNonNone().ChainMany(n1, n2, n3, n4, n5, n6);

        /// <summary>
        /// 以 header 为头节点，批量添加七个 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        /// <param name="n6">第六个节点。</param>
        /// <param name="n7">第七个节点。</param>
        public static Ani MakeChain(Ani header, Node n1, Node n2, Node n3, Node n4, Node n5, Node n6, Node n7) => header.CheckNonNone().ChainMany(n1, n2, n3, n4, n5, n6, n7);

        /// <summary>
        /// 以 header 为头节点，批量添加 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="nodes">节点数组。</param>
        public static Ani MakeChain(Ani header, params Node[] nodes) => MakeChain(header, nodes.AsSpan());

        /// <summary>
        /// 以 header 为头节点，批量添加 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="nodes">List版本。</param>
        public static Ani MakeChain(Ani header, List<Node> nodes) => header.CheckNonNone().ChainMany(nodes);

        /// <summary>
        /// 以 header 为头节点，批量添加 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="nodes">迭代器版本。</param>
        public static Ani MakeChain<I>(Ani header, I nodes) where I : IEnumerable<Node> => header.CheckNonNone().ChainManyI(nodes);

        /// <summary>
        /// 以 header 为头节点，批量添加 Chain 节点。
        /// </summary>
        /// <param name="header">Chain 的头节点。</param>
        /// <param name="nodes">节点集合。</param>
        public static Ani MakeChain(Ani header, ReadOnlySpan<Node> nodes) => header.CheckNonNone().ChainMany(nodes);

#endregion

        // 对于 Ani 的 Chain 批量操作：

#region MakeChain-Anis

        /// <summary>
        /// 把一组 Ani 串成一条 Chain。等价于 <c>anis.AsSpan().ChainMany(relative)</c>。
        /// </summary>
        /// <param name="anis">要串成 Chain 的 Ani 数组。</param>
        /// <param name="relative">统一的相对启动进度。默认 <see cref="Point.End"/>。</param>
        /// <returns>链的 Ani；空数组返回 default。</returns>
        public static Ani MakeChain(this Ani[] anis, float relative = Point.End)
            => MakeChain(CheckChainManyAnis(anis).AsSpan(), relative);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一延迟启动。
        /// </summary>
        public static Ani MakeChain(this Ani[] anis, Secs delay)
            => MakeChain(CheckChainManyAnis(anis).AsSpan(), delay);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，全部同时启动。
        /// </summary>
        public static Ani MakeChainStart(this Ani[] anis)
            => MakeChainStart(CheckChainManyAnis(anis).AsSpan());

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一使用浮点延迟秒数。
        /// </summary>
        public static Ani MakeChainDelay(this Ani[] anis, float delay)
            => MakeChainDelay(CheckChainManyAnis(anis).AsSpan(), delay);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain。
        /// <para/>
        /// 第一个元素作为 Header，剩余元素走 <c>Ani.ChainMany(relative, List, from)</c> 的批量接口。
        /// </summary>
        public static Ani MakeChain(this List<Ani> anis, float relative = Point.End)
            => ChainManyListImpl(anis, relative, false);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一延迟启动。
        /// </summary>
        public static Ani MakeChain(this List<Ani> anis, Secs delay)
            => anis.MakeChainDelay(delay.val);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，全部同时启动。
        /// </summary>
        public static Ani MakeChainStart(this List<Ani> anis)
            => anis.MakeChain(Point.Start);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一使用浮点延迟秒数。
        /// </summary>
        public static Ani MakeChainDelay(this List<Ani> anis, float delay)
            => ChainManyListImpl(anis, delay, true);

        // ================= ReadOnlySpan =================

        /// <summary>
        /// 把一组 Ani 串成一条 Chain。
        /// <para/>
        /// 第一个元素作为 Header，剩余元素走 <c>Ani.ChainMany(relative, ReadOnlySpan)</c> 的批量接口。
        /// </summary>
        public static Ani MakeChain(this ReadOnlySpan<Ani> anis, float relative = Point.End)
            => MakeChainSpanImpl(anis, relative, false);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一延迟启动。
        /// </summary>
        public static Ani MakeChain(this ReadOnlySpan<Ani> anis, Secs delay)
            => anis.MakeChainDelay(delay.val);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，全部同时启动。
        /// </summary>
        public static Ani MakeChainStart(this ReadOnlySpan<Ani> anis)
            => anis.MakeChain(Point.Start);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一使用浮点延迟秒数。
        /// </summary>
        public static Ani MakeChainDelay(this ReadOnlySpan<Ani> anis, float delay)
            => MakeChainSpanImpl(anis, delay, true);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain。
        /// <para/>
        /// 由于输入是任意 <see cref="IEnumerable{T}"/>，无法零分配切片，
        /// 内部用一遍 <c>GetEnumerator</c> 遍历，逐个追加，不物化数组、不用 Skip/Take。
        /// </summary>
        public static Ani MakeChain<I>(this I anis, float relative = Point.End) where I : IEnumerable<Ani>
            => MakeChainImpl(anis, relative, false);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一延迟启动。
        /// </summary>
        public static Ani MakeChain<I>(this I anis, Secs delay) where I : IEnumerable<Ani>
            => anis.MakeChainDelay(delay.val);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，全部同时启动。
        /// </summary>
        public static Ani MakeChainStart<I>(this I anis) where I : IEnumerable<Ani>
            => anis.MakeChain(Point.Start);

        /// <summary>
        /// 把一组 Ani 串成一条 Chain，统一使用浮点延迟秒数。
        /// </summary>
        public static Ani MakeChainDelay<I>(this I anis, float delay) where I : IEnumerable<Ani>
            => MakeChainImpl(anis, delay, true);

#endregion

#region BuildChain

        /// <summary>
        /// 构建链，通过一个 GameObject 的迭代器构建出一条链，参数
        /// 为 relative 相对进度：
        /// </summary>
        public static Ani BuildChain<T, I>(this I gos, Func<MapCtx<T>, Ani> factory, float relative = Point.End, T arg = default) where I : IEnumerable<GameObject>
            => BuildChainImpl(gos, factory,  relative, arg);

        /// <summary>
        /// 构建链，通过一个 GameObject 的迭代器构建出一条链，参数
        /// 为 delay 延迟：
        /// </summary>
        public static Ani BuildChain<T, I>(this I gos, Func<MapCtx<T>, Ani> factory, Secs delay, T arg = default) where I : IEnumerable<GameObject>
            => BuildChainImpl(gos, factory, arg, delay);
        
        /// <summary>
        /// 无闭包参数版：
        /// </summary>
        public static Ani BuildChain<I>(this I gos, Func<MapCtx<Unit>, Ani> factory, float relative = Point.End) where I : IEnumerable<GameObject>
            => BuildChainImpl(gos, factory,relative, default);

        /// <summary>
        /// 无闭包参数版：
        /// </summary>
        public static Ani BuildChain<I>(this I gos, Func<MapCtx<Unit>, Ani> factory, Secs delay) where I : IEnumerable<GameObject>
            => BuildChainImpl(gos, factory, default, delay);
#endregion

#region Group

        /// <summary>
        /// 把一组 Ani（数组）归入指定分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        public static Group MakeGroup(this Ani[] anis, string group = null) => Group.Make(group, anis);

        /// <summary>
        /// 把一组 Ani（<see cref="List{T}"/>）归入同一个分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        /// <param name="anis">要归组的 Ani 列表。</param>
        /// <param name="group">分组名，为 null 时自动生成。</param>
        /// <returns>实际使用的分组名。</returns>
        public static Group MakeGroup(this List<Ani> anis, string group = null) => Group.MakeImpl(anis, group);

        /// <summary>
        /// 把一组 Ani（<see cref="IEnumerable{T}"/>）归入同一个分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// </summary>
        /// <param name="anis">要归组的 Ani 可枚举集合。</param>
        /// <param name="group">分组名，为 null 时自动生成。</param>
        /// <returns>实际使用的分组名。</returns>
        public static Group MakeGroup<I>(this I anis, string group = null) where I : IEnumerable<Ani> => Group.MakeImpl(anis, group);

        /// <summary>
        /// 把一组 Ani（<see cref="ReadOnlySpan{T}"/>）归入同一个分组。若 <paramref name="group"/> 为 null，则自动生成一个内部分组名。
        /// <para/>
        /// <see cref="ReadOnlySpan{T}"/> 不产生额外分配，适合从数组 / <c>stackalloc</c> / 切片直接传入。
        /// </summary>
        /// <param name="anis">要归组的 Ani 集合。</param>
        /// <param name="group">分组名，为 null 时自动生成。</param>
        /// <returns>实际使用的分组名。</returns>
        public static Group MakeGroup(this ReadOnlySpan<Ani> anis, string group = null) => Group.MakeImpl(anis, group);

#endregion

#region OneByOne

        // 这里的OneByOne的实现只是简单的 Delay 叠加，主要是应对一些简单的场景，
        // 使用这个语义化更好。如果需要在定义后还能加以控制，请使用Chain，Chain 
        // 系列 API 提供强大的功能和控制。同时要注意这里会修改Ani原本的 Delay，
        // 所以最好不要使用已经有 Delay 的 Ani，并且返回的 Group 也是一个句柄能够
        // 刚好控制当前的元素：
        /// <summary>
        /// 对指定分组中的所有 Ani 执行 OneByOne 操作。
        /// <para/>
        /// 需要提前设置好元素的 Group，并且内部不会再改变它们的分组。
        /// </summary>
        /// <param name="group">目标分组。</param>
        /// <param name="interval">间隔秒数。默认 -1。</param>
        /// <param name="tweenSet">是否强制转成 TweenSet 模式。默认 true。</param>
        /// <returns>返回该分组本身。若分组名为 null，则返回 null。</returns>
        public static Group OneByOneGroup(this Group group, float interval = -1, bool tweenSet = false)
        {
            if (!group.isValid)
            {
                Log.Warning($"在调用 {nameof(OneByOneGroup)} 时 {nameof(group)} 为 Null 或过期");
                return group;
            }

            // 这里直接调用实现，因为需要设置 setGroup 为 false：
            Group.OneByOneImpl(group, interval, tweenSet, false);
            return group;
        }

        /// <summary>
        /// 依次播放多个 Ani。
        /// </summary>
        /// <param name="interval">间隔秒数。默认 -1。</param>
        /// <param name="tweenSet">是否强制转成 TweenSet 模式。默认 true。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <param name="anis">Ani 数组。</param>
        /// <returns>返回内部自动创建的分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group OneByOne(float interval = -1, bool tweenSet = false, bool setGroup = true, params Ani[] anis)
            => OneByOne(anis.AsSpan(), interval, tweenSet, setGroup);

        /// <summary>
        /// 依次播放一个 Ani 数组。
        /// 间隔为 -1 时，自动在上一个结束后启动下一个；否则按指定间隔错开启动。
        /// <para/>
        /// 数组版直接转发到 <see cref="OneByOne(ReadOnlySpan{Ani}, float, bool, bool)"/>，不产生额外分配。
        /// </summary>
        /// <param name="anis">Ani 数组。</param>
        /// <param name="interval">间隔秒数。默认 -1。</param>
        /// <param name="tweenSet">是否强制转成 TweenSet 模式。默认 true。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <returns>返回内部自动创建的分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group OneByOne(this Ani[] anis, float interval = -1, bool tweenSet = false, bool setGroup = true)
            => OneByOne(interval, tweenSet, setGroup, anis);

        /// <summary>
        /// 依次播放一个 Ani List，支持 from / to 切片。
        /// 间隔为 -1 时，自动在上一个结束后启动下一个；否则按指定间隔错开启动。
        /// </summary>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。默认 -1 表示到末尾。</param>
        /// <param name="interval">间隔秒数。默认 -1。</param>
        /// <param name="tweenSet">是否强制转成 TweenSet 模式。默认 true。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <returns>返回内部自动创建的分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group OneByOne(this List<Ani> anis, int from = 0, int to = -1, float interval = -1, bool tweenSet = false, bool setGroup = true)
            => Group.OneByOneImpl(anis, from, to, interval, tweenSet, setGroup);

        /// <summary>
        /// 依次播放一个 Ani 集合。
        /// 间隔为 -1 时，自动在上一个结束后启动下一个；否则按指定间隔错开启动。
        /// </summary>
        /// <param name="iter">Ani 集合。</param>
        /// <param name="interval">间隔秒数。默认 -1。</param>
        /// <param name="tweenSet">是否强制转成 TweenSet 模式。默认 true。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <returns>返回内部自动创建的分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group OneByOne<I>(this I iter, float interval = -1, bool tweenSet = false, bool setGroup = true)
            where I : IEnumerable<Ani> => Group.OneByOneImpl(iter, interval, tweenSet, setGroup);

        /// <summary>
        /// 依次播放一个 Ani 的 <see cref="ReadOnlySpan{T}"/>。
        /// 间隔为 -1 时，自动在上一个结束后启动下一个；否则按指定间隔错开启动。
        /// <para/>
        /// <see cref="ReadOnlySpan{T}"/> 版本不产生额外分配，适合从数组切片或已有 Span 直接传入。
        /// </summary>
        /// <param name="anis">Ani 只读 Span。</param>
        /// <param name="interval">间隔秒数。默认 -1。</param>
        /// <param name="tweenSet">是否强制转成 TweenSet 模式。默认 true。</param>
        /// <param name="setGroup">是否自动创建并返回分组。默认 true。传 false 则不建组，返回 default。</param>
        /// <returns>返回内部自动创建的分组；<paramref name="setGroup"/> 为 false 时返回 default。</returns>
        public static Group OneByOne(this ReadOnlySpan<Ani> anis, float interval = -1, bool tweenSet = false, bool setGroup = true)
            => Group.OneByOneImpl(anis, interval, tweenSet, setGroup);

#endregion

#region Container

        /// <summary>
        /// 把 1 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。
        /// <para/>
        /// 容器本质是"空 Ani + With 子元素"，用于统一控制（Play / Pause / Dispose）
        /// 并支持层级嵌套（With 可递归）。
        /// </summary>
        /// <param name="c1">要包裹的控制目标（Ani 或 Group）。</param>
        /// <param name="name">容器名（调试用，可为 null）。</param>
        public static Ani Container(Ctrl c1, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1);
            return container;
        }

        /// <summary>把 2 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2);
            return container;
        }

        /// <summary>把 3 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, Ctrl c3, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2).WithStart(c3);
            return container;
        }

        /// <summary>把 4 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2).WithStart(c3).WithStart(c4);
            return container;
        }

        /// <summary>把 5 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2).WithStart(c3).WithStart(c4).WithStart(c5);
            return container;
        }

        /// <summary>把 6 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2).WithStart(c3).WithStart(c4).WithStart(c5).WithStart(c6);
            return container;
        }

        /// <summary>把 7 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2).WithStart(c3).WithStart(c4).WithStart(c5).WithStart(c6).WithStart(c7);
            return container;
        }

        /// <summary>把 8 个 <see cref="Ctrl"/> 包裹成一个容器 Ani。</summary>
        public static Ani Container(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, Ctrl c8, string name = null)
        {
            var container = Ani.GetContainerAni(name);
            container.WithStart(c1).WithStart(c2).WithStart(c3).WithStart(c4).WithStart(c5).WithStart(c6).WithStart(c7).WithStart(c8);
            return container;
        }

        /// <summary>
        /// 把若干 <see cref="Ani"/> 包裹成一个容器 Ani（params 版）。
        /// <para/>
        /// 等价于 <c>Ani.GetContainerAni(name).WithManyStart(anis)</c>。
        /// </summary>
        /// <param name="name">容器名（调试用，可为 null）。</param>
        /// <param name="anis">要包裹的 Ani 集合。</param>
        public static Ani Container(string name = null, params Ani[] anis)
        {
            var container = Ani.GetContainerAni(name);
            container.WithManyStart(anis);
            return container;
        }

        /// <summary>
        /// 把任意 <see cref="IEnumerable{Ani}"/> 包裹成一个容器 Ani（可传 List / 数组 / 迭代器等）。
        /// <para/>
        /// 等价于 <c>Ani.GetContainerAni(name).WithManyStart(anis)</c>。
        /// </summary>
        /// <typeparam name="I">Ani 的可枚举集合类型。</typeparam>
        /// <param name="anis">要包裹的 Ani 集合。</param>
        /// <param name="name">容器名（调试用，可为 null）。</param>
        public static Ani ContainerI<I>(this I anis, string name = null) where I : IEnumerable<Ani>
        {
            var container = Ani.GetContainerAni(name);
            container.WithManyStart(anis);
            return container;
        }

        /// <summary>
        /// 把任意 <see cref="IEnumerable{Ctrl}"/> 包裹成一个容器 Ctrl（可传 List / 数组 / 迭代器等）。
        /// <para/>
        /// 等价于 <c>Ani.GetContainerAni(name).WithManyStart(ctrls)</c>。
        /// </summary>
        /// <typeparam name="I">Ctrl 的可枚举集合类型。</typeparam>
        /// <param name="ctrls">要包裹的 Ctrl 集合。</param>
        /// <param name="name">容器名（调试用，可为 null）。</param>
        public static Ani ContainerCtrl<I>(this I ctrls, string name = null) where I : IEnumerable<Ctrl>
        {
            var container = Ani.GetContainerAni(name);
            container.WithManyCtrlStart(ctrls);
            return container;
        }

#endregion
    }

    /// <summary>
    /// <see cref="Anis.Build"/> 系列方法的映射上下文。
    /// 在“对每个 GameObject 创建一个 Ani”时，传给工厂委托，
    /// 提供当前元素、下标和共享参数。
    /// <para/>
    /// 与 <see cref="IndexCtx{T}"/> 的区别：<see cref="IndexCtx{T}"/> 用于“已有 Ani + 下标 + 参数”
    /// 的回调（如 <c>ForEach</c>、<c>IndexAction</c>），而本结构用于“创建阶段”，
    /// 此时 Ani 还没生成，所以不含 <c>ani</c> 字段，只含 <c>go</c> / <c>index</c> / <c>arg</c>。
    /// </summary>
    /// <typeparam name="T">共享参数的类型。可以是元组、结构体或任意自定义类型，用于承载时间、配置等。</typeparam>
    public readonly struct MapCtx<T>
    {
        /// <summary>
        /// 当前正在处理的 GameObject。
        /// <para/>
        /// 按次数创建（<c>Map(factory, arg, count)</c>）时为 <c>null</c>，
        /// 因为此时没有具体 GameObject。
        /// </summary>
        public readonly GameObject go;

        /// <summary>
        /// 当前元素在输入集合中的下标，从 0 开始。
        /// 按次数创建时，表示第几次调用（0 ~ count-1）。
        /// </summary>
        public readonly int index;

        /// <summary>
        /// 传给工厂的共享参数，类型由调用方决定。
        /// <para/>
        /// 所有 <see cref="MapCtx{T}"/> 实例共享同一个 <c>arg</c> 值。
        /// 需要 per-go 差异时，把“共享部分 + 按 go 查找/计算的部分”
        /// 打包进 <c>arg</c> 的元组或结构体，在工厂里用 <see cref="go"/> / <see cref="index"/> 解包。
        /// </summary>
        public readonly T arg;

        /// <summary>
        /// 构造 <see cref="MapCtx{T}"/>。
        /// </summary>
        /// <param name="go">当前 GameObject，按次数创建时可为 <c>null</c>。</param>
        /// <param name="index">当前下标，从 0 开始。</param>
        /// <param name="arg">传给工厂的共享参数。</param>
        public MapCtx(GameObject go, int index, T arg = default)
        {
            this.go = go;
            this.index = index;
            this.arg = arg;
        }
    }
}