using System;
using System.Collections.Generic;

namespace EasyAniLib
{
    /* Chain 配置： */
    partial struct Ani
    {
#region Chain 配置区：

#region ChainNull

        /// <summary>
        /// 把当前元素变成 Chain 的生命周期，从而可以使用某些特殊功能。
        /// 注意这个Null Ani的空节点只能作为最后一个元素出现，否则后续
        /// 元素不能再Chain：
        /// </summary>
        public Ani Chain() => Chain(Null);

#endregion

        /*
         *   P.S. 基于 Chain 的复杂性，对于本身是 Chain 类型的 Ani 不能再作为 Chain
         * 的元素了，即不支持 Chain 的嵌套，如果需要使用类似功能，可以使用 With 代替（
         * With 支持携带 Chain Ani），或使用事件拼接，或者把需要作为 Chain元素的换成
         * 一个 Callback 节点替代，然后在这个 Callback 中启动这个 Chain。
         */

#region Chain Ani

        /// <summary>
        /// 默认从上一个元素的末尾开始 Chain。
        /// 即在调用上一个 Ani 的 OnEnd 时启动。
        /// </summary>
        /// <param name="next">下一个 Ani。</param>
        public Ani Chain(Ani next) => Chain(next, Point.End);

        /// <summary>
        /// 在相对于上一个节点的指定进度启动 Chain。
        /// 例如 0.5 表示上一个整体运行到 0.5 进度时启动。
        /// 有两个特殊值 <see cref="Point.Start"/> 和 <see cref="Point.End"/>，
        /// 分别代表上一个启动时和上一个在 OnEnd 时调用。
        /// </summary>
        /// <param name="next">下一个 Ani。</param>
        /// <param name="relative">相对进度。</param>
        public Ani Chain(Ani next, float relative) => cantCompile ? LogCantCompile(nameof(Chain)) : ChainAndSet(next, relative, false);

        /// <summary>
        /// 指定 Chain 相对于上一个元素的绝对秒数启动。
        /// 用法：<c>a.Chain(a2, 2.s())</c> 使用扩展方法即可。
        /// </summary>
        /// <param name="next">下一个 Ani。</param>
        /// <param name="delay">延迟秒数。</param>
        public Ani Chain(Ani next, Secs delay) => cantCompile ? LogCantCompile(nameof(Chain)) : ChainAndSet(next, delay.val, true);

        /// <summary>
        /// ChainSecs 就是 Chain 第二个参数为 Secs 重载的封装。
        /// </summary>
        /// <param name="next">下一个 Ani。</param>
        /// <param name="delay">延迟秒数。</param>
        public Ani ChainDelay(Ani next, float delay) => Chain(next, delay.s());

        /// <summary>
        /// ChainStart 就是 <c>Chain(next, Timing.Start)</c>，即同时启动。
        /// </summary>
        /// <param name="next">下一个 Ani。</param>
        public Ani ChainStart(Ani next) => Chain(next, Point.Start);

#endregion

#region Chain Wait

        /// <summary>
        /// 在上一个节点结束后插入一段间隔时间。
        /// </summary>
        /// <param name="wait">间隔秒数。</param>
        public Ani Chain(float wait) => Chain(wait, Point.End);

        /// <summary>
        /// 插入一段间隔时间，同样可以指定相对进度。
        /// </summary>
        /// <param name="wait">间隔秒数。</param>
        /// <param name="relative">相对进度。</param>
        public Ani Chain(float wait, float relative) => cantCompile ? LogCantCompile(nameof(Chain)) : ChainWaitAndSet(wait, relative, false);

        /// <summary>
        /// 在上一个节点固定秒数后再停止一段时间。
        /// </summary>
        /// <param name="wait">间隔秒数。</param>
        /// <param name="delay">延迟秒数。</param>
        public Ani Chain(float wait, Secs delay) => cantCompile ? LogCantCompile(nameof(Chain)) : ChainWaitAndSet(wait, delay.val, true);

        /// <summary>
        /// 等价于 <c>Chain(wait, after)</c>。
        /// </summary>
        /// <param name="wait">间隔秒数。</param>
        /// <param name="delay">延迟秒数。</param>
        public Ani ChainDelay(float wait, float delay) => Chain(wait, delay.s());

        /// <summary>
        /// 在上一个节点启动时插入一段间隔时间。
        /// </summary>
        /// <param name="wait">间隔秒数。</param>
        public Ani ChainStart(float wait) => Chain(wait, Point.Start);

#endregion

#region Chain Callback

        /// <summary>
        /// Chain 一个回调，实现就是插入一个特殊的节点。
        /// 注意此时的 AniEvent 的 Ani 是 session header，而不是当前承载 Callback 的 Ani。
        /// 需要注意的是，当 Callback 节点后面不管设置什么相对进度，
        /// 都是按这个节点完成后调用的，因为它本身没有进度（其他类型设置不受影响）。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani Chain<T>(AniAction<T> cb, T arg) => Chain(GetCallbackNode(Cb.From(cb, arg, null)));

        /// <summary>
        /// Chain 的 object 参数版：
        /// </summary>
        public Ani Chain(AniAction cb, object arg = null) => Chain(GetCallbackNode(Cb.From(cb, arg, null)));

        /// <summary>
        /// Chain 一个回调，指定相对进度。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="relative">相对进度。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani Chain<T>(AniAction<T> cb, T arg, float relative) => Chain(GetCallbackNode(Cb.From(cb, arg, nameof(Chain))), relative);

        /// <summary>
        /// Chain 的 object 参数版：
        /// </summary>
        public Ani Chain(AniAction cb, float relative, object arg = null) => Chain(GetCallbackNode(Cb.From(cb, arg, nameof(Chain))), relative);

        /// <summary>
        /// Chain 一个回调，指定延迟秒数。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani Chain<T>(AniAction<T> cb, T arg, Secs delay) => Chain(GetCallbackNode(Cb.From(cb, arg, nameof(Chain))), delay);

        /// <summary>
        /// Chain 的 object 参数版：
        /// </summary> 
        public Ani Chain(AniAction cb, Secs delay, object arg = null) => Chain(GetCallbackNode(Cb.From(cb, arg, nameof(Chain))), delay);

        /// <summary>
        /// Chain 一个回调，指定浮点延迟秒数。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani ChainDelay(AniAction cb, float delay, object arg = null) => Chain(cb, delay.s(), arg);

        /// <summary>
        /// Chain 一个回调，同时启动。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani ChainStart(AniAction cb, object arg = null) => Chain(cb, Point.Start, arg);

#endregion

#region ChainMany

        /// <summary>
        /// 无参时填入一个空的节点，此时总节点数还是为 2，只是这个节点为Null Ani，不产生实际效果
        /// 只做占位使用：
        /// </summary>
        public Ani ChainMany() => Chain();

        /// <summary>
        /// 批量添加一个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        public Ani ChainMany(Node n1) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1);

        /// <summary>
        /// 批量添加两个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        public Ani ChainMany(Node n1, Node n2) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2);

        /// <summary>
        /// 批量添加三个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        public Ani ChainMany(Node n1, Node n2, Node n3) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2).ChainAndSet(n3);

        /// <summary>
        /// 批量添加四个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        public Ani ChainMany(Node n1, Node n2, Node n3, Node n4) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2).ChainAndSet(n3).ChainAndSet(n4);

        /// <summary>
        /// 批量添加五个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        public Ani ChainMany(Node n1, Node n2, Node n3, Node n4, Node n5) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2).ChainAndSet(n3).ChainAndSet(n4).ChainAndSet(n5);

        /// <summary>
        /// 批量添加六个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        /// <param name="n6">第六个节点。</param>
        public Ani ChainMany(Node n1, Node n2, Node n3, Node n4, Node n5, Node n6) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2).ChainAndSet(n3).ChainAndSet(n4).ChainAndSet(n5).ChainAndSet(n6);

        /// <summary>
        /// 批量添加七个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        /// <param name="n6">第六个节点。</param>
        /// <param name="n7">第七个节点。</param>
        public Ani ChainMany(Node n1, Node n2, Node n3, Node n4, Node n5, Node n6, Node n7) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2).ChainAndSet(n3).ChainAndSet(n4).ChainAndSet(n5).ChainAndSet(n6).ChainAndSet(n7);

        /// <summary>
        /// 批量添加八个 Chain 节点。
        /// </summary>
        /// <param name="n1">第一个节点。</param>
        /// <param name="n2">第二个节点。</param>
        /// <param name="n3">第三个节点。</param>
        /// <param name="n4">第四个节点。</param>
        /// <param name="n5">第五个节点。</param>
        /// <param name="n6">第六个节点。</param>
        /// <param name="n7">第七个节点。</param>
        /// <param name="n8">第八个节点。</param>
        public Ani ChainMany(Node n1, Node n2, Node n3, Node n4, Node n5, Node n6, Node n7, Node n8) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainAndSet(n1).ChainAndSet(n2).ChainAndSet(n3).ChainAndSet(n4).ChainAndSet(n5).ChainAndSet(n6).ChainAndSet(n7).ChainAndSet(n8);

        /// <summary>
        /// 批量添加 Chain 节点。
        /// </summary>
        /// <param name="nodes">节点数组。</param>
        public Ani ChainMany(params Node[] nodes) => ChainMany(nodes.AsSpan());

        /// <summary>
        /// 批量添加 Chain 节点。
        /// </summary>
        /// <param name="nodes">List版本。</param>
        /// <param name="from">nodes 的起始坐标是？</param>
        /// <param name="to">node 的终点坐标是？-1 代表最后一个下标</param>
        public Ani ChainMany(List<Node> nodes, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainManyAndSet(nodes, from, to);

        /// <summary>
        /// 批量添加 Chain 节点。
        /// </summary>
        /// <param name="nodes">迭代器版本。</param>
        public Ani ChainManyI<I>(I nodes) where I : IEnumerable<Node>
            => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainManyAndSet(nodes);

        /// <summary>
        /// 批量添加 Chain 节点。
        /// </summary>
        /// <param name="nodes">节点集合。</param>
        public Ani ChainMany(ReadOnlySpan<Node> nodes) => cantCompile ? LogCantCompile(nameof(ChainMany)) : ChainManyAndSet(nodes);

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加两个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2) => ChainMany((a1, relative), (a2, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加三个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2, Ani a3) => ChainMany((a1, relative), (a2, relative), (a3, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加四个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2, Ani a3, Ani a4) => ChainMany((a1, relative), (a2, relative), (a3, relative), (a4, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加五个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5) => ChainMany((a1, relative), (a2, relative), (a3, relative), (a4, relative), (a5, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加六个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6) => ChainMany((a1, relative), (a2, relative), (a3, relative), (a4, relative), (a5, relative), (a6, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加七个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7) => ChainMany((a1, relative), (a2, relative), (a3, relative), (a4, relative), (a5, relative), (a6, relative), (a7, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加八个 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        /// <param name="a8">第八个 Ani。</param>
        public Ani ChainMany(float relative, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, Ani a8) => ChainMany((a1, relative), (a2, relative), (a3, relative), (a4, relative), (a5, relative), (a6, relative), (a7, relative), (a8, relative));

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani 数组。</param>
        public Ani ChainMany(float relative, params Ani[] anis) => ChainMany(relative, anis.AsSpan());

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">nodes 的起始坐标是？</param>
        /// <param name="to">node 的终点坐标是？-1 代表最后一个下标</param>
        public Ani ChainMany(float relative, List<Ani> anis, int from = 0, int to = -1) => ChainManyRelativeOrDelay(relative, anis, false, from, to);

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani ChainMany<I>(float relative, I anis) where I : IEnumerable<Ani> => ChainManyRelativeOrDelay(relative, anis, false);

        /// <summary>
        /// 指定一个 relative 相对进度参数，后续的元素都按这个参数启动。批量添加 Chain 节点。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani 集合。</param>
        public Ani ChainMany(float relative, ReadOnlySpan<Ani> anis) => ChainManyRelativeOrDelay(relative, anis, false);

        /// <summary>
        /// 指定相同延迟秒数，批量添加两个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2) => ChainMany((a1, delay), (a2, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加三个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2, Ani a3) => ChainMany((a1, delay), (a2, delay), (a3, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加四个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2, Ani a3, Ani a4) => ChainMany((a1, delay), (a2, delay), (a3, delay), (a4, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加五个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5) => ChainMany((a1, delay), (a2, delay), (a3, delay), (a4, delay), (a5, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加六个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6) => ChainMany((a1, delay), (a2, delay), (a3, delay), (a4, delay), (a5, delay), (a6, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加七个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7) => ChainMany((a1, delay), (a2, delay), (a3, delay), (a4, delay), (a5, delay), (a6, delay), (a7, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加八个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        /// <param name="a8">第八个 Ani。</param>
        public Ani ChainMany(Secs delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, Ani a8) => ChainMany((a1, delay), (a2, delay), (a3, delay), (a4, delay), (a5, delay), (a6, delay), (a7, delay), (a8, delay));

        /// <summary>
        /// 指定相同延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 数组。</param>
        public Ani ChainMany(Secs delay, params Ani[] anis) => ChainMany(delay, anis.AsSpan());

        /// <summary>
        /// 指定相同延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">nodes 的起始坐标是？</param>
        /// <param name="to">node 的终点坐标是？-1 代表最后一个下标</param>
        public Ani ChainMany(Secs delay, List<Ani> anis, int from = 0, int to = -1) => ChainManyRelativeOrDelay(delay.val, anis, true, from, to);

        /// <summary>
        /// 指定相同延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani ChainMany<I>(Secs delay, I anis) where I : IEnumerable<Ani> => ChainManyRelativeOrDelay(delay.val, anis, true);

        /// <summary>
        /// 指定相同延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 集合。</param>
        public Ani ChainMany(Secs delay, ReadOnlySpan<Ani> anis) => ChainManyRelativeOrDelay(delay.val, anis, true);

        /// <summary>
        /// 全部同时启动，批量添加两个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2) => ChainMany(Point.Start, a1, a2);

        /// <summary>
        /// 全部同时启动，批量添加三个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2, Ani a3) => ChainMany(Point.Start, a1, a2, a3);

        /// <summary>
        /// 全部同时启动，批量添加四个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2, Ani a3, Ani a4) => ChainMany(Point.Start, a1, a2, a3, a4);

        /// <summary>
        /// 全部同时启动，批量添加五个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5) => ChainMany(Point.Start, a1, a2, a3, a4, a5);

        /// <summary>
        /// 全部同时启动，批量添加六个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6) => ChainMany(Point.Start, a1, a2, a3, a4, a5, a6);

        /// <summary>
        /// 全部同时启动，批量添加七个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7) => ChainMany(Point.Start, a1, a2, a3, a4, a5, a6, a7);

        /// <summary>
        /// 全部同时启动，批量添加八个 Chain 节点。
        /// </summary>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        /// <param name="a8">第八个 Ani。</param>
        public Ani ChainManyStart(Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, Ani a8) => ChainMany(Point.Start, a1, a2, a3, a4, a5, a6, a7, a8);

        /// <summary>
        /// 全部同时启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani 数组。</param>
        public Ani ChainManyStart(params Ani[] anis) => ChainManyStart(anis.AsSpan());

        /// <summary>
        /// 全部同时启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">nodes 的起始坐标是？</param>
        /// <param name="to">node 的终点坐标是？-1 代表最后一个下标</param>
        public Ani ChainManyStart(List<Ani> anis, int from = 0, int to = -1) => ChainMany(Point.Start, anis, from, to);

        /// <summary>
        /// 全部同时启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani ChainManyStart<I>(I anis) where I : IEnumerable<Ani> => ChainMany(Point.Start, anis);

        /// <summary>
        /// 全部同时启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani 集合。</param>
        public Ani ChainManyStart(ReadOnlySpan<Ani> anis) => ChainMany(Point.Start, anis);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani 数组。</param>
        public Ani ChainMany(params Ani[] anis) => ChainMany(anis.AsSpan());

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">nodes 的起始坐标是？</param>
        /// <param name="to">node 的终点坐标是？-1 代表最后一个下标</param>
        public Ani ChainMany(List<Ani> anis, int from = 0, int to = -1) => ChainMany(Point.End, anis, from, to);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani 集合。</param>
        public Ani ChainMany<I>(I anis) where I : IEnumerable<Ani> => ChainMany(Point.End, anis);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 Chain 节点。
        /// </summary>
        /// <param name="anis">Ani 集合。</param>
        public Ani ChainMany(ReadOnlySpan<Ani> anis) => ChainMany(Point.End, anis);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加两个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2) => ChainMany(delay.s(), a1, a2);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加三个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2, Ani a3) => ChainMany(delay.s(), a1, a2, a3);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加四个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2, Ani a3, Ani a4) => ChainMany(delay.s(), a1, a2, a3, a4);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加五个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5) => ChainMany(delay.s(), a1, a2, a3, a4, a5);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加六个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6) => ChainMany(delay.s(), a1, a2, a3, a4, a5, a6);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加七个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7) => ChainMany(delay.s(), a1, a2, a3, a4, a5, a6, a7);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加八个 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="a1">第一个 Ani。</param>
        /// <param name="a2">第二个 Ani。</param>
        /// <param name="a3">第三个 Ani。</param>
        /// <param name="a4">第四个 Ani。</param>
        /// <param name="a5">第五个 Ani。</param>
        /// <param name="a6">第六个 Ani。</param>
        /// <param name="a7">第七个 Ani。</param>
        /// <param name="a8">第八个 Ani。</param>
        public Ani ChainManyDelay(float delay, Ani a1, Ani a2, Ani a3, Ani a4, Ani a5, Ani a6, Ani a7, Ani a8) => ChainMany(delay.s(), a1, a2, a3, a4, a5, a6, a7, a8);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 数组。</param>
        public Ani ChainManyDelay(float delay, params Ani[] anis) => ChainManyDelay(delay, anis.AsSpan());

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">nodes 的起始坐标是？</param>
        /// <param name="to">node 的终点坐标是？-1 代表最后一个下标</param>
        public Ani ChainManyDelay(float delay, List<Ani> anis, int from = 0, int to = -1) => ChainMany(delay.s(), anis, from, to);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani ChainManyDelay<I>(float delay, I anis) where I : IEnumerable<Ani> => ChainMany(delay.s(), anis);

        /// <summary>
        /// 指定相同浮点延迟秒数，批量添加 Chain 节点。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 集合。</param>
        public Ani ChainManyDelay(float delay, ReadOnlySpan<Ani> anis) => ChainMany(delay.s(), anis);

#endregion

#region ChainActive

        /// <summary>
        /// 设置是否开启当前 AniCore 的 Chain 功能。
        /// 如果没有开启，当前节点只会按正常播放运行。例如 A → B → C 是一个 Chain 链，
        /// 那么 C 关闭了，只会运行到 A → B，这样方便动态灵活控制链中中断。
        /// 如果 A 也关闭了，那么一个都不会运行。
        /// </summary>
        /// <param name="active">是否激活 Chain 功能。默认 <c>true</c>。</param>
        public Ani ChainActive(bool active = true) => isExpired ? LogExpired(nameof(ChainActive)) : ChainActiveImpl(active);

        /// <summary>
        /// 当前 AniCore 是否开启 Chain 功能。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="ChainActive(bool)"/>。
        /// </summary>
        public bool chainActive { get => core.chainActive; set => ChainActive(value); }

#endregion

#region ForEachNode

        /// <summary>
        /// 从当前节点开始，对 Chain 的当前节点及后续节点进行遍历。
        /// <para/>
        /// 即使当前 Ani 尚未激活 Chain 功能（未调用 <c>Chain</c> / <c>ChainLoop</c> 等），
        /// 也能正常遍历，遍历范围按节点顺序推进。
        /// <para/>
        /// <b>注意：</b>遍历过程中对 Chain 节点进行增删属于<b>未定义行为</b>，
        /// 等价于一般集合的「边遍历边删除」。如需修改，请先收集再在遍历后处理。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个节点执行的回调。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        public Ani ForEachNode<T>(AniAction<T> cb, T arg) => cantCompile ? LogCantCompile(nameof(ForEachNode)) : ForEachNodeAndSet(cb, arg);

        /// <summary>
        /// 从当前节点开始，对 Chain 的当前节点及后续节点进行遍历。
        /// <para/>
        /// 即使当前 Ani 尚未激活 Chain 功能（未调用 <c>Chain</c> / <c>ChainLoop</c> 等），
        /// 也能正常遍历，遍历范围按节点顺序推进。
        /// <para/>
        /// <b>注意：</b>遍历过程中对 Chain 节点进行增删属于<b>未定义行为</b>，
        /// 等价于一般集合的「边遍历边删除」。如需修改，请先收集再在遍历后处理。
        /// </summary>
        /// <param name="cb">对每个节点执行的回调。</param>
        public Ani ForEachNode(Action<Ani> cb) => cantCompile ? LogCantCompile(nameof(ForEachNode)) : ForEachNodeAndSet(cb);

        /// <summary>
        /// 展平 Chain：若当前 Ani 是 Chain，则<b>逐个回调 Chain 的每个节点</b>；否则回调当前 Ani 自身。
        /// <para/>
        /// 注意：回调拿到的是<b>叶子 Ani</b>，不包含 Chain 本身，也不包含 Container（若排除）。
        /// <para/>
        /// <paramref name="excludeContainer"/> 为 <c>true</c>（默认）时，跳过 Container 类型的 Ani。
        /// <para/>
        /// <b>注意：</b>遍历过程中对 Chain 节点进行增删属于<b>未定义行为</b>，
        /// 等价于一般集合的「边遍历边删除」。如需修改，请先收集再在遍历后处理。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个展平后的 Ani 执行的回调。不能为 null。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <param name="excludeContainer">是否跳过 Container 类型的 Ani。默认 <c>true</c>。</param>
        public Ani FlatChain<T>(AniAction<T> cb, T arg = default, bool excludeContainer = true)
            => cantCompile ? LogCantCompile(nameof(FlatChain)) : FlatChainAndSet(cb, arg, excludeContainer);

#endregion

#region Wait

        /// <summary>
        /// 启动一个 <see cref="Ani.Tick"/> 任务开始轮询，真正开始询问进度需要先等待
        /// Chain 运行；
        /// 轮询当前 Chain 的 <see cref="overallProgress"/>（链节点计数完成度），
        /// 达到 <paramref name="targetProgress"/> 时触发 <paramref name="cb"/> 并结束内部 Tick。
        /// <para/>
        /// 返回驱动轮询的 Ani Tick 句柄，可手动 Stop/Dispose。
        /// 若当前 Ani 已过期，记录过期日志并返回 default。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="targetProgress">目标整体进度（0~1）。</param>
        /// <param name="cb">达到进度时的回调，参数为 <see cref="AniAction{T}"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>驱动轮询的 Ani Tick 句柄；非 Chain/未运行时返回当前 Ani。</returns>
        public Ani WaitChainProgress<T>(float targetProgress, AniAction<T> cb, T arg) =>
            isExpired ? LogExpired(nameof(WaitChainProgress)) : WaitChainRatioOrProgress(targetProgress, cb, arg, true);

        /// <summary>
        /// 轮询当前 Chain 的 <see cref="overallProgress"/>，达到 <paramref name="targetProgress"/> 时触发 <paramref name="cb"/> 并结束 Tick。object 参数版。
        /// </summary>
        public Ani WaitChainProgress(float targetProgress, AniAction cb, object arg = null) =>
            isExpired ? LogExpired(nameof(WaitChainProgress)) : WaitChainRatioOrProgress(targetProgress, cb, arg, true);

        /// <summary>
        /// 轮询当前 Chain 的 <see cref="chainCompleteRatio"/>（静态完成计数比例），
        /// 达到 <paramref name="targetRatio"/> 时触发 <paramref name="cb"/> 并结束内部 Tick。
        /// <para/>
        /// 与 <see cref="WaitChainProgress"/> 的区别：本方法等待“静态完成计数比例”
        /// （已完成节点数 / 总节点数），不是含动态计算的整体进度。
        /// <para/>
        /// 仅在当前 Ani 是 Chain 且正在运行时有效；否则返回当前 Ani（无效果）。
        /// 返回驱动轮询的 Ani Tick 句柄，可手动 Stop/Dispose。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="targetRatio">目标完成计数比例（0~1）。</param>
        /// <param name="cb">达到比例时的回调，参数为 <see cref="AniAction{T}"/>。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <returns>驱动轮询的 Ani Tick 句柄；非 Chain/未运行时返回当前 Ani。</returns>
        public Ani WaitChainRatio<T>(float targetRatio, AniAction<T> cb, T arg) =>
            isExpired ? LogExpired(nameof(WaitChainRatio)) : WaitChainRatioOrProgress(targetRatio, cb, arg, false);

        /// <summary>
        /// 轮询当前 Chain 的 <see cref="chainCompleteRatio"/>，达到 <paramref name="targetRatio"/> 时触发 <paramref name="cb"/> 并结束 Tick。object 参数版。
        /// </summary>
        public Ani WaitChainRatio(float targetRatio, AniAction cb, object arg = null) =>
            isExpired ? LogExpired(nameof(WaitChainRatio)) : WaitChainRatioOrProgress(targetRatio, cb, arg, false);

#endregion

#region GetChainLast

        /// <summary>
        /// 获得当前链 header 的最后一个元素。
        /// 参数是是否直到未激活的元素？默认为 false，即直接到最后面的元素。
        /// 如果开启，则返回未激活元素的前一个；如果 header 已经是未激活的，
        /// 则返回一个 null 的 Ani，请注意。
        /// 这里不要求当前元素必须是 Chain 的 header，只是从当前元素开始遍历查找。
        /// </summary>
        /// <param name="untilInactive">是否直到未激活的元素。默认 <c>false</c>。</param>
        public Ani GetChainLast(bool untilInactive = false) => isExpired ? LogExpired(nameof(GetChainLast)) : GetChainLastImpl(untilInactive);

#endregion

#region WaitForWiths

        /// <summary>
        /// 设置是否启用等待每个链元素的 Withs 元素一起完成。
        /// 开启后，调用 OnChainComplete 的时机就会等到它们一起完成。
        /// 默认为打开状态。
        /// </summary>
        /// <param name="wait">是否等待。默认 <c>true</c>。</param>
        public Ani WaitForWiths(bool wait = true) => isExpired ? LogExpired(nameof(WaitForWiths)) : WaitForWithsAndSet(wait);

        /// <summary>
        /// 设置是否启用等待每个链元素的 Withs 元素一起完成的属性。
        /// 开启后，调用 OnChainComplete 的时机就会等到它们一起完成。
        /// 默认为打开状态。
        /// </summary>
        public bool waitForWiths { get => core.waitForWiths; set => WaitForWiths(value); }

#endregion

#region SplitChain

        /// <summary>
        /// 分离 Chain。
        /// 可以任选一个节点作为新的 Header，把它和后面的部分从原链中切出来，分成两条链。
        /// 即当前的 Ani 作为新的 Header 产生一条新链，前面链的保留部分。
        /// <para/>
        /// 注意：此方法会立即执行。但如果需要先停止 Chain，而调度器正在 Busy，
        /// 那么会打印警告而不会执行。执行操作后会把新链 CLoop 数据清空。
        /// </summary>
        /// <param name="stopIfRunning">如果正在运行是否停止。默认 <c>true</c>。</param>
        /// <returns>返回是否执行成功。</returns>
        public bool SplitChain(bool stopIfRunning = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(SplitChain));
                return false;
            }

            return SplitChainImpl(stopIfRunning);
        }

#endregion

#region DetachNode

        /// <summary>
        /// 把当前节点从链中分离出来。
        /// <para/>
        /// 规则：
        /// <list type="bullet">
        /// <item>如果当前节点在中间，前后会各自成为一条链，通过 <paramref name="front"/> 和 <paramref name="back"/> 返回。</item>
        /// <item>如果当前节点在两端，剩余节点会继续维持一条新链。</item>
        /// <item>如果 <paramref name="front"/> 或 <paramref name="back"/> 为 default（即 isNull），表示该位置没有链。</item>
        /// </list>
        /// <para/>
        /// 分离后当前节点的生命周期会变成 <see cref="Lifetime.Owned"/>。
        /// <para/>
        /// 注意：此方法会立即执行。但如果需要先停止 Chain，而调度器正在 Busy，
        /// 那么会打印警告而不会执行。执行操作后会把新链 CLoop 数据清空。
        /// </summary>
        /// <param name="front">输出：分离后前面的链。若没有则为 default。</param>
        /// <param name="back">输出：分离后后面的链。若没有则为 default。</param>
        /// <param name="stopIfRunning">如果正在运行是否停止。默认 <c>true</c>。</param>
        /// <returns>返回是否执行成功。</returns>
        public bool DetachNode(out Ani front, out Ani back, bool stopIfRunning = true)
        {
            if (isExpired)
            {
                front = default;
                back = default;
                LogExpired(nameof(DetachNode));
                return false;
            }

            return DetachNodeImpl(out front, out back, stopIfRunning);
        }

#endregion

#region MergeChain

        /// <summary>
        /// 融合两条 Chain，结果变成一条完整的链。
        /// <para/>
        /// 要求：
        /// <list type="bullet">
        /// <item>当前 Ani 和 <paramref name="chain"/> 都必须是 <see cref="Lifetime.Chain"/> 生命周期。</item>
        /// <item>双方都必须是 Header。</item>
        /// </list>
        /// 注意：此方法会立即执行。但如果需要先停止 Chain，而调度器正在 Busy，
        /// 那么会打印警告而不会执行。执行操作后会把原有链 CLoop 数据清空。
        /// </summary>
        /// <param name="chain">要融合的另一条 Chain。</param>
        /// <param name="relative">
        /// 新链相对于上一条链最后一个元素的启动时机（相对进度）。
        /// 默认 <see cref="Point.End"/>，即上一条链结束时启动。
        /// </param>
        /// <param name="stopIfRunning">如果正在运行是否停止。默认 <c>true</c>。</param>
        /// <returns>返回是否执行成功。</returns>
        public bool MergeChain(Ani chain, float relative = Point.End, bool stopIfRunning = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(MergeChain));
                return false;
            }

            return MergeChainImpl(chain, relative, false, stopIfRunning);
        }

        /// <summary>
        /// 融合两条 Chain，结果变成一条完整的链。
        /// 使用绝对秒数指定新链的启动时机。
        /// <para/>
        /// 要求：
        /// <list type="bullet">
        /// <item>当前 Ani 和 <paramref name="chain"/> 都必须是 <see cref="Lifetime.Chain"/> 生命周期。</item>
        /// <item>双方都必须是 Header。</item>
        /// </list>
        /// 注意：此方法会立即执行。但如果需要先停止 Chain，而调度器正在 Busy，
        /// 那么会打印警告而不会执行。执行操作后会把原有链 CLoop 数据清空。
        /// </summary>
        /// <param name="chain">要融合的另一条 Chain。</param>
        /// <param name="delay">新链相对于上一条链最后一个元素的延迟秒数。</param>
        /// <param name="stopIfRunning">如果正在运行是否停止。默认 <c>true</c>。</param>
        /// <returns>返回是否执行成功。</returns>
        public bool MergeChain(Ani chain, Secs delay, bool stopIfRunning = true)
        {
            if (isExpired)
            {
                LogExpired(nameof(MergeChain));
                return false;
            }

            return MergeChainImpl(chain, delay.val, true, stopIfRunning);
        }

#endregion

#endregion

        /* Chain 控制： */

#region Chain 控制区：

#region PlayChain

        /// <summary> 
        /// 开启 Play Chain 模式。
        /// 第一个 restart 是指整条链的状况，从 header 出发（如果当前元素是的话）进行设置；
        /// sub 的是说当前元素作为子元素所在的链已经在运行或后续元素中有运行的怎么样。
        /// Chain 启动后会对所有 Chain 中元素设置为不能编译，包括未激活的元素。
        /// </summary>
        /// <param name="restart">整条链的重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="subRestart">子元素的重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步启动每个节点的 withs 元素？</param>
        public Ani PlayChain(Restart restart = Restart.Always, Restart subRestart = Restart.Always, bool includeWiths = true) => isExpired ? LogExpired(nameof(PlayChain)) : PlayChainImpl(restart, subRestart, includeWiths);

        /// <summary>
        /// 安全播放 Chain。能同时处理 null 的情况。
        /// 等价于 <see cref="PlayChain"/>。
        /// </summary>
        /// <param name="restart">整条链的重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="subRestart">子元素的重启策略。默认 <see cref="Restart.Always"/>。</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步启动每个节点的 withs 元素？</param>
        public void SafePlayChain(Restart restart = Restart.Always, Restart subRestart = Restart.Always, bool includeWiths = true)
        {
            if (isInvalid) return;

            PlayChainImpl(restart, subRestart, includeWiths);
        }

#endregion

#region PauseChain

        /// <summary>
        /// 无限暂停 Chain。
        /// </summary>
        public Ani PauseChain(bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseChain)) : PauseChainImpl(-1, default, false, includeWiths);

        /// <summary>
        /// 暂停 Chain 一段时间。
        /// </summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="repause">是否重新设置 Pause 属性？</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public Ani PauseChain(float duration, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseChain)) : PauseChainImpl(duration, default, repause, includeWiths);

        /// <summary>
        /// 暂停 Chain 直到 Until 条件返回 true 时结束暂停。
        /// </summary>
        /// <param name="until">暂停结束条件委托。</param>
        /// <param name="arg">传给 until 的参数。</param>
        /// <param name="repause">是否重新设置 Pause 属性？</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public Ani PauseChain<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseChain)) : PauseChainImpl(-1, CondCb.From(until, arg, nameof(PauseChain)), repause, includeWiths);

        /// <summary>
        /// PauseChain 的 object 参数版：
        /// </summary>
        public Ani PauseChain(AniCond until, bool repause = true, object arg = null, bool includeWiths = true) => isExpired ? LogExpired(nameof(PauseChain)) : PauseChainImpl(-1, CondCb.From(until, arg, nameof(PauseChain)), repause, includeWiths);

        /// <summary>
        /// 对 Chain 的 Pause 状态进行自动切换。
        /// </summary>
        public Ani TogglePauseChain(bool includeWiths = true) => isExpired ? LogExpired(nameof(TogglePauseChain)) : TogglePauseChainImpl(includeWiths);

        /// <summary>
        /// 安全无限暂停 Chain。能同时处理 null 的情况。
        /// 等价于 <see cref="PauseChain"/>。
        /// </summary>
        public void SafePauseChain(bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseChainImpl(-1, default, false, includeWiths);
        }

        /// <summary>
        /// 安全暂停 Chain 一段时间。能同时处理 null 的情况。
        /// </summary>
        /// <param name="duration">暂停时长（秒）。</param>
        /// <param name="repause">是否重新设置 Pause 属性？</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public void SafePauseChain(float duration, bool repause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseChainImpl(duration, default, repause, includeWiths);
        }

        /// <summary>
        /// 安全暂停 Chain 直到 Until 条件返回 true。能同时处理 null 的情况。
        /// </summary>
        /// <param name="until">暂停结束条件委托。</param>
        /// <param name="arg">传给 until 的参数。</param>
        /// <param name="repause">是否重新设置 Pause 属性？</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public void SafePauseChain<T>(AniCond<T> until, T arg, bool repause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseChainImpl(-1, CondCb.From(until, arg, nameof(SafePauseChain)), repause, includeWiths);
        }

        /// <summary>
        /// SafePauseChain 的 object 参数版：
        /// </summary>
        public void SafePauseChain(AniCond until, bool repause = true, object arg = null, bool includeWiths = true)
        {
            if (isInvalid) return;

            PauseChainImpl(-1, CondCb.From(until, arg, nameof(SafePauseChain)), repause, includeWiths);
        }

        /// <summary>
        /// 安全切换 Chain 的 Pause 状态。能同时处理 null 的情况。
        /// </summary>
        public void SafeTogglePauseChain(bool includeWiths = true)
        {
            if (isInvalid) return;

            TogglePauseChainImpl(includeWiths);
        }

#endregion

#region ResumeChain

        /// <summary>
        /// 恢复 Chain 播放。
        /// </summary>
        public Ani ResumeChain(bool includeWiths = true) => isExpired ? LogExpired(nameof(ResumeChain)) : ResumeChainImpl(includeWiths);

        /// <summary>
        /// 安全恢复 Chain 播放。能同时处理 null 的情况。
        /// 等价于 <see cref="ResumeChain"/>。
        /// </summary>
        public void SafeResumeChain(bool includeWiths = true)
        {
            if (isInvalid) return;

            ResumeChainImpl(includeWiths);
        }

#endregion

#region StopChain

        /// <summary>
        /// 停止 Chain 播放。
        /// </summary>
        public Ani StopChain(bool includeWiths = true) => isExpired ? LogExpired(nameof(StopChain)) : StopChainImpl(includeWiths);

        /// <summary>
        /// 安全停止 Chain 播放。能同时处理 null 的情况。
        /// 等价于 <see cref="StopChain"/>。
        /// </summary>
        public void SafeStopChain(bool includeWiths = true)
        {
            if (isInvalid) return;

            StopChainImpl(includeWiths);
        }

#endregion

#region RewindChain

        /// <summary>
        /// 倒带 Chain，即 Goto 0 + Pause。
        /// </summary>
        /// <param name="pause">倒带后是否暂停。默认为 true 。</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public Ani RewindChain(bool pause = true, bool includeWiths = true) => isExpired ? LogExpired(nameof(RewindChain)) : RewindChainImpl(pause, includeWiths);

        /// <summary>
        /// 安全倒带 Chain。能同时处理 null 的情况。
        /// 等价于 <see cref="RewindChain"/>。
        /// </summary>
        /// <param name="pause">倒带后是否暂停。默认 <c>true</c>。</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public void SafeRewindChain(bool pause = true, bool includeWiths = true)
        {
            if (isInvalid) return;

            RewindChainImpl(pause, includeWiths);
        }

#endregion

#region CompleteChain

        /// <summary>
        /// 立刻完成当前 Chain，并更新全部的 Tweens。
        /// </summary>
        /// <param name="hideGo">在完成时是否隐藏对象。默认 <c>false</c>。</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public Ani CompleteChain(bool hideGo = false, bool includeWiths = true) => isExpired ? LogExpired(nameof(CompleteChain)) : CompleteChainImpl(hideGo, includeWiths);

        /// <summary>
        /// 安全完成 Chain。能同时处理 null 的情况。
        /// 等价于 <see cref="CompleteChain(bool, bool)"/>。
        /// </summary>
        /// <param name="hideGo">在完成时是否隐藏对象。默认 <c>false</c>。</param>
        /// <param name="includeWiths">是否在启动 Chain 时同步每个节点的 withs 元素？</param>
        public void SafeCompleteChain(bool hideGo = false, bool includeWiths = true)
        {
            if (isInvalid) return;

            CompleteChainImpl(hideGo, includeWiths);
        }

#endregion

#region DisposeChain

        /// <summary>
        /// 释放整个 Chain。
        /// </summary>
        /// <param name="includeWiths">是否同时释放 Chain 每个元素的 Withs？</param>
        public Ani DisposeChain(bool includeWiths = true) => isExpired ? LogExpired(nameof(DisposeChain)) : DisposeChainImpl(includeWiths);

        /// <summary>
        /// 安全释放整个 Chain。能同时处理 null 的情况。
        /// 等价于 <see cref="DisposeChain"/>。
        /// </summary>
        /// <param name="includeWiths">是否同时释放 Chain 每个元素的 Withs？</param>
        public void SafeDisposeChain(bool includeWiths = true)
        {
            if (isInvalid) return;

            DisposeChainImpl(includeWiths);
        }

#endregion

#endregion

        /* Chain Loop： */

#region Chain Loop区：

        /// <summary>
        /// 设置 ChainLoop。可使用.Id().Until()
        /// 这个是在 Chain 生命周期中永久生效的，可以基于一条链中任意元素设置，
        /// 那么每次调用 PlayChain 时读取当前 Header 的这个配置选择是否启用 Loop 功能。
        /// 如果 begin 为 -1，表明从当前节点开始。比如从一条链的第二个节点设置的
        /// ChainLoop，那么 begin 就会转换为 1，即第二个元素下标。
        /// </summary>
        /// <param name="begin">起始下标。-1 代表最后一个节点。</param>
        /// <param name="end">结束下标。-1 代表最后一个节点。</param>
        /// <param name="rounds">循环次数。-1 代表无限循环。</param>
        public Ani ChainLoop(int begin = 0, int end = -1, int rounds = -1) => cantCompile ? LogCantCompile(nameof(ChainLoop)) : ChainLoopAndSet(begin, end, rounds);

        /// <summary>
        /// 便捷重载：为当前 Chain 设置一个 ChainLoop。
        /// 默认从第一个节点开始，循环到当前 Chain 的最后一个节点。
        /// </summary>
        /// <param name="rounds">循环次数。-1 表示无限循环。</param>
        public Ani ChainLoop(int rounds) => ChainLoop(0, -1, rounds);

        /// <summary>
        /// 只对当前最后一个阶段设置循环。
        /// </summary>
        /// <param name="rounds">循环次数。若为 -1，表示无限循环。</param>
        public Ani ChainLoopLast(int rounds = -1) => ChainLoop(-1, -1, rounds);

        /// <summary>
        /// 清除当前 AniCore 的 ChainLoop 设置。
        /// </summary>
        public Ani ClearCLoop() => isExpired ? LogExpired(nameof(ClearCLoop)) : ClearCLoopAndSet();

        /// <summary>
        /// 直接指定 ID 跳过对应的 ChainLoop。
        /// </summary>
        /// <param name="cLoopId">ChainLoop 的 ID。若为 null，表示最后一个 ChainLoop。</param>
        /// <param name="break">是否跳出。默认 <c>true</c>。</param>
        /// <param name="once">是否只跳出一次。默认 <c>true</c>。</param>
        public Ani BreakCLoop(string cLoopId = null, bool @break = true, bool once = true) => isExpired ? LogExpired(nameof(BreakCLoop)) : BreakCLoopAndSet(ToCLoopIdx(cLoopId, nameof(BreakCLoop)), @break, once);

#endregion

        // 类似别的库的 Sequence 的 Insert 功能，本质是用 With 实现，当前 Ani 是
        // 哪个就添加 With元素 到哪个上：

#region Insert 区：

        /// <summary>
        /// 在指定延迟后启动一个 Ani，类似其它 Tween 库的 Sequence.Insert。
        /// <para/>
        /// 本质等价于 <see cref="WithDelay"/>：
        /// 即"带 Delay 的 With 元素"，<paramref name="ani"/> 会在当前元素启动后
        /// <paramref name="delay"/> 秒启动，并作为 With 元素纳入当前 Ani 的生命周期管理
        /// （Pause / Resume / Dispose / WaitForWiths 等统一生效）。
        /// <para/>
        /// 注意：With 元素默认绑定在调用者（当前 Ani）上。若当前 Ani 是 Chain 中被选为
        /// SessionHeader 启动的元素而非 Header，需要先
        /// <c>sessionHeader.CopyWiths(header)</c> 继承 Header 的 Withs，Insert 才会随之生效。
        /// </summary>
        /// <param name="delay">延迟秒数，从当前元素启动时开始计算。</param>
        /// <param name="ani">要延迟启动的 Ani。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani Insert(float delay, Ani ani) => WithDelay(ani, delay);

        /// <summary>
        /// 在指定延迟后启动一个回调元素，类似其它 Tween 库的 Sequence.InsertCallback。
        /// <para/>
        /// 本质等价于 <see cref="WithDelay(AniAction, float, object)"/>：
        /// 即"带 Delay 的 With 回调元素"，<paramref name="cb"/> 会在当前元素启动后
        /// <paramref name="delay"/> 秒触发，并作为 With 元素纳入当前 Ani 的生命周期管理。
        /// <para/>
        /// 注意：与 <see cref="Insert(float, Ani)"/> 相同，With 元素默认绑定在调用者上；
        /// 若当前 Ani 是 Chain 中非 Header 的 SessionHeader，需先
        /// <c>sessionHeader.CopyWiths(header)</c> 继承 Header 的 Withs 才会生效。
        /// </summary>
        /// <param name="delay">延迟秒数，从当前元素启动时开始计算。</param>
        /// <param name="cb">延迟触发的回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani Insert(float delay, AniAction cb, object arg = null) => WithDelay(cb, delay, arg);

#endregion
    }
}