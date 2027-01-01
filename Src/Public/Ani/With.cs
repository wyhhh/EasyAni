using System;
using System.Collections.Generic;

namespace EasyAniLib
{
    partial struct Ani
    {
#region With

        /// <summary>
        /// With 一个从上一个末尾启动的元素。
        /// 伴随元素。主 Ani 播放时，With 元素一起播放；主 Ani 结束时，With 元素也纳入生命周期管理。
        /// <para/>
        /// <b>With 是四种结构（Stage / With / Group / Chain）中唯一支持递归嵌套的</b>：
        /// With 元素可以是 Chain，Chain 节点可再挂 With，<c>ForEachWith</c> 可递归遍历所有子孙。
        /// 因此可用 <c>Ani.Empty().WithMany(...)</c> 构建"总 Ani → 子元素"的层级容器
        /// （如 Tracks → links / wheels）。
        /// <para/>
        /// 与 <see cref="Group"/> 的区别：Group 是<b>集合</b>（成员平铺，不是树），
        /// 用于统一管理；With 是<b>伴随 + 可嵌套</b>，用于层级与生命周期绑定。
        /// </summary>
        /// <param name="ctrl">要添加的 Ctrl 类型。</param>
        public Ani With(Ctrl ctrl) => With(ctrl, Point.End);

        /// <summary>
        /// With 一个 Ani，可以选定相对进度。
        /// </summary>
        /// <param name="ctrl">要添加的 Ctrl 类型。</param>
        /// <param name="relative">相对进度。</param>
        public Ani With(Ctrl ctrl, float relative) => cantCompile ? LogCantCompile(nameof(With)) : WithAndSet(ctrl, relative, false);

        /// <summary>
        /// With 一个 Ani，指定延迟启动。
        /// </summary>
        /// <param name="ctrl">要添加的 Ctrl 类型。</param>
        /// <param name="delay">延迟秒数。</param>
        public Ani With(Ctrl ctrl, Secs delay) => cantCompile ? LogCantCompile(nameof(With)) : WithAndSet(ctrl, delay.val, true);

        /// <summary>
        /// With 一个 Ani，手动指定浮点数的延迟秒数。
        /// </summary>
        /// <param name="ctrl">要添加的 Ctrl 类型。</param>
        /// <param name="delay">延迟秒数。</param>
        public Ani WithDelay(Ctrl ctrl, float delay) => With(ctrl, delay.s());

        /// <summary>
        /// With 一个 Ani，与当前元素同时启动。
        /// </summary>
        /// <param name="ctrl">要添加的 Ctrl 类型。</param>
        public Ani WithStart(Ctrl ctrl) => With(ctrl, Point.Start);

        /// <summary>
        /// With 的别名，在当前元素结束后启动。
        /// </summary>
        /// <param name="ctrl">要添加的 Ctrl 类型。</param>
        public Ani WithEnd(Ctrl ctrl) => With(ctrl);

        /// <summary>
        /// With 一个回调元素，从上一个末尾启动。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani With<T>(AniAction<T> cb, T arg) => With(GetCallbackElm(Cb.From(cb, arg, nameof(With))));

        /// <summary>
        /// With 的 object 参数版：
        /// </summary>
        public Ani With(AniAction cb, object arg = null) => With(GetCallbackElm(Cb.From(cb, arg, nameof(With))));

        /// <summary>
        /// With 一个回调元素，可以选定相对进度。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="relative">相对进度。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani With<T>(AniAction<T> cb, T arg, float relative) => With(GetCallbackElm(Cb.From(cb, arg, nameof(With))), relative);

        /// <summary>
        /// With 的 object 参数版：
        /// </summary> 
        public Ani With(AniAction cb, float relative, object arg = null) => With(GetCallbackElm(Cb.From(cb, arg, nameof(With))), relative);

        /// <summary>
        /// With 一个回调元素，指定延迟启动。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani With<T>(AniAction<T> cb, T arg, Secs delay) => With(GetCallbackElm(Cb.From(cb, arg, null)), delay);

        /// <summary>
        /// With 的 object 参数版：
        /// </summary>  
        public Ani With(AniAction cb, Secs delay, object arg = null) => With(GetCallbackElm(Cb.From(cb, arg, null)), delay);

        /// <summary>
        /// With 一个回调元素，手动指定浮点数的延迟秒数。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani WithDelay<T>(AniAction<T> cb, T arg, float delay) => With(cb, arg, delay.s());

        /// <summary>
        /// WithDelay 的 object 参数版：
        /// </summary>  
        public Ani WithDelay(AniAction cb, float delay, object arg = null) => With(cb, delay.s(), arg);

        /// <summary>
        /// With 一个回调元素，与当前元素同时启动。
        /// </summary>
        /// <param name="cb">回调委托。</param>
        /// <param name="arg">传给回调的参数。</param>
        public Ani WithStart<T>(AniAction<T> cb, T arg) => With(cb, arg, Point.Start);

        /// <summary>
        /// WithStart 的 object 参数版：
        /// </summary>  
        public Ani WithStart(AniAction cb, object arg = null) => With(cb, Point.Start, arg);

#endregion

#region WithMany

        /// <summary>
        /// 批量添加一个 With 元素。
        /// </summary>
        /// <param name="m1">要添加的 Mate。</param>
        public Ani WithMany(Mate m1) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1);

        /// <summary>
        /// 批量添加两个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2);

        /// <summary>
        /// 批量添加三个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        /// <param name="m3">第三个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2, Mate m3) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2).WithAndSet(m3);

        /// <summary>
        /// 批量添加四个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        /// <param name="m3">第三个 Mate。</param>
        /// <param name="m4">第四个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2, Mate m3, Mate m4) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2).WithAndSet(m3).WithAndSet(m4);

        /// <summary>
        /// 批量添加五个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        /// <param name="m3">第三个 Mate。</param>
        /// <param name="m4">第四个 Mate。</param>
        /// <param name="m5">第五个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2, Mate m3, Mate m4, Mate m5) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2).WithAndSet(m3).WithAndSet(m4).WithAndSet(m5);

        /// <summary>
        /// 批量添加六个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        /// <param name="m3">第三个 Mate。</param>
        /// <param name="m4">第四个 Mate。</param>
        /// <param name="m5">第五个 Mate。</param>
        /// <param name="m6">第六个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2, Mate m3, Mate m4, Mate m5, Mate m6) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2).WithAndSet(m3).WithAndSet(m4).WithAndSet(m5).WithAndSet(m6);

        /// <summary>
        /// 批量添加七个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        /// <param name="m3">第三个 Mate。</param>
        /// <param name="m4">第四个 Mate。</param>
        /// <param name="m5">第五个 Mate。</param>
        /// <param name="m6">第六个 Mate。</param>
        /// <param name="m7">第七个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2, Mate m3, Mate m4, Mate m5, Mate m6, Mate m7) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2).WithAndSet(m3).WithAndSet(m4).WithAndSet(m5).WithAndSet(m6).WithAndSet(m7);

        /// <summary>
        /// 批量添加八个 With 元素。
        /// </summary>
        /// <param name="m1">第一个 Mate。</param>
        /// <param name="m2">第二个 Mate。</param>
        /// <param name="m3">第三个 Mate。</param>
        /// <param name="m4">第四个 Mate。</param>
        /// <param name="m5">第五个 Mate。</param>
        /// <param name="m6">第六个 Mate。</param>
        /// <param name="m7">第七个 Mate。</param>
        /// <param name="m8">第八个 Mate。</param>
        public Ani WithMany(Mate m1, Mate m2, Mate m3, Mate m4, Mate m5, Mate m6, Mate m7, Mate m8) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithAndSet(m1).WithAndSet(m2).WithAndSet(m3).WithAndSet(m4).WithAndSet(m5).WithAndSet(m6).WithAndSet(m7).WithAndSet(m8);

        /// <summary>
        /// 批量添加 With 元素。
        /// </summary>
        /// <param name="mates">Mate 数组。</param>
        public Ani WithMany(params Mate[] mates) => WithMany(mates.AsSpan());

        /// <summary>
        /// 批量添加 With 元素。
        /// </summary>
        /// <param name="mates">Mate List。</param>
        /// <param name="from">mates 的起始坐标是？</param>
        /// <param name="to">mates 的终点坐标是？-1 代表最后一个下标</param>
        public Ani WithMany(List<Mate> mates, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithManyAndSet(mates, from, to);

        /// <summary>
        /// 批量添加 With 元素。
        /// </summary>
        /// <param name="mates">Mate 迭代器。</param>
        public Ani WithManyI<I>(I mates) where I : IEnumerable<Mate> => cantCompile ? LogCantCompile(nameof(WithMany)) : WithManyAndSet(mates);

        /// <summary>
        /// 批量添加 With 元素。
        /// </summary>
        /// <param name="mates">Mate 集合。</param>
        public Ani WithMany(ReadOnlySpan<Mate> mates) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithManyAndSet(mates);

        /* 时机相同版本： */
        /// <summary>
        /// 以相同相对进度批量添加两个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2) => WithMany((c1, relative), (c2, relative));

        /// <summary>
        /// 以相同相对进度批量添加三个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2, Ctrl c3) => WithMany((c1, relative), (c2, relative), (c3, relative));

        /// <summary>
        /// 以相同相对进度批量添加四个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4) => WithMany((c1, relative), (c2, relative), (c3, relative), (c4, relative));

        /// <summary>
        /// 以相同相对进度批量添加五个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5) => WithMany((c1, relative), (c2, relative), (c3, relative), (c4, relative), (c5, relative));

        /// <summary>
        /// 以相同相对进度批量添加六个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6) => WithMany((c1, relative), (c2, relative), (c3, relative), (c4, relative), (c5, relative), (c6, relative));

        /// <summary>
        /// 以相同相对进度批量添加七个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7) => WithMany((c1, relative), (c2, relative), (c3, relative), (c4, relative), (c5, relative), (c6, relative), (c7, relative));

        /// <summary>
        /// 以相同相对进度批量添加八个 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        /// <param name="c8">第八个 Ctrl。</param>
        public Ani WithMany(float relative, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, Ctrl c8) => WithMany((c1, relative), (c2, relative), (c3, relative), (c4, relative), (c5, relative), (c6, relative), (c7, relative), (c8, relative));

        /// <summary>
        /// 以相同相对进度批量添加 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani 数组。</param>
        public Ani WithManys(float relative, params Ani[] anis) => WithMany(relative, anis.AsSpan());

        /// <summary>
        /// 以相同相对进度批量添加 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">mates 的起始坐标是？</param>
        /// <param name="to">mates 的终点坐标是？-1 代表最后一个下标</param>
        public Ani WithMany(float relative, List<Ani> anis, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithMany_RelativeOrDelay_AndSet(relative, anis, from, to, false);

        /// <summary>
        /// 以相同相对进度批量添加 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani WithMany<I>(float relative, I anis) where I : IEnumerable<Ani> => cantCompile ? LogCantCompile(nameof(WithMany)) : WithMany_RelativeOrDelay_AndSet(relative, anis, false);

        /// <summary>
        /// 以相同相对进度批量添加 With 元素（Ctrl）。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="ctrls">Ctrl 迭代器。</param> 
        public Ani WithManyCtrl<I>(float relative, I ctrls) where I : IEnumerable<Ctrl> => cantCompile ? LogCantCompile(nameof(WithManyCtrl)) : WithManyCtrl_RelativeOrDelay_AndSet(relative, ctrls, false);

        /// <summary>
        /// 以相同相对进度批量添加 With 元素。
        /// </summary>
        /// <param name="relative">相对进度。</param>
        /// <param name="anis">Ani 集合。</param>
        public Ani WithMany(float relative, ReadOnlySpan<Ani> anis) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithMany_RelativeOrDelay_AndSet(relative, anis, false);

        /// <summary>
        /// 以相同延迟秒数批量添加两个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2) => WithMany((c1, delay), (c2, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加三个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2, Ctrl c3) => WithMany((c1, delay), (c2, delay), (c3, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加四个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4) => WithMany((c1, delay), (c2, delay), (c3, delay), (c4, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加五个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5) => WithMany((c1, delay), (c2, delay), (c3, delay), (c4, delay), (c5, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加六个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6) => WithMany((c1, delay), (c2, delay), (c3, delay), (c4, delay), (c5, delay), (c6, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加七个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7) => WithMany((c1, delay), (c2, delay), (c3, delay), (c4, delay), (c5, delay), (c6, delay), (c7, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加八个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        /// <param name="c8">第八个 Ctrl。</param>
        public Ani WithMany(Secs delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, Ctrl c8) => WithMany((c1, delay), (c2, delay), (c3, delay), (c4, delay), (c5, delay), (c6, delay), (c7, delay), (c8, delay));

        /// <summary>
        /// 以相同延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 数组。</param>
        public Ani WithManys(Secs delay, params Ani[] anis) => WithMany(delay, anis.AsSpan());

        /// <summary>
        /// 以相同延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">mates 的起始坐标是？</param>
        /// <param name="to">mates 的终点坐标是？-1 代表最后一个下标</param>
        public Ani WithMany(Secs delay, List<Ani> anis, int from = 0, int to = -1) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithMany_RelativeOrDelay_AndSet(delay.val, anis, from, to, true);

        /// <summary>
        /// 以相同延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani WithMany<I>(Secs delay, I anis) where I : IEnumerable<Ani> => cantCompile ? LogCantCompile(nameof(WithMany)) : WithMany_RelativeOrDelay_AndSet(delay.val, anis, true);

        /// <summary>
        /// 以相同延迟秒数批量添加 With 元素（Ctrl）。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="ctrls">Ctrl 迭代器。</param>
        public Ani WithManyCtrl<I>(Secs delay, I ctrls) where I : IEnumerable<Ctrl> => cantCompile ? LogCantCompile(nameof(WithManyCtrl)) : WithManyCtrl_RelativeOrDelay_AndSet(delay.val, ctrls, true);

        /// <summary>
        /// 以相同延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 集合。</param>
        public Ani WithMany(Secs delay, ReadOnlySpan<Ani> anis) => cantCompile ? LogCantCompile(nameof(WithMany)) : WithMany_RelativeOrDelay_AndSet(delay.val, anis, true);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加两个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2) => WithMany(delay.s(), c1, c2);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加三个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2, Ctrl c3) => WithMany(delay.s(), c1, c2, c3);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加四个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4) => WithMany(delay.s(), c1, c2, c3, c4);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加五个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5) => WithMany(delay.s(), c1, c2, c3, c4, c5);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加六个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6) => WithMany(delay.s(), c1, c2, c3, c4, c5, c6);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加七个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7) => WithMany(delay.s(), c1, c2, c3, c4, c5, c6, c7);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加八个 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        /// <param name="c8">第八个 Ctrl。</param>
        public Ani WithManyDelay(float delay, Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, Ctrl c8) => WithMany(delay.s(), c1, c2, c3, c4, c5, c6, c7, c8);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 数组。</param>
        public Ani WithManyDelays(float delay, params Ani[] anis) => WithManyDelay(delay, anis.AsSpan());

        /// <summary>
        /// 以相同浮点延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">mates 的起始坐标是？</param>
        /// <param name="to">mates 的终点坐标是？-1 代表最后一个下标</param>
        public Ani WithManyDelay(float delay, List<Ani> anis, int from = 0, int to = -1) => WithMany(delay.s(), anis, from, to);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani WithManyDelay<I>(float delay, I anis) where I : IEnumerable<Ani> => WithMany(delay.s(), anis);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加 With 元素（Ctrl）。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="ctrls">Ctrl 迭代器。</param>
        public Ani WithManyCtrlDelay<I>(float delay, I ctrls) where I : IEnumerable<Ctrl> => WithManyCtrl(delay.s(), ctrls);

        /// <summary>
        /// 以相同浮点延迟秒数批量添加 With 元素。
        /// </summary>
        /// <param name="delay">延迟秒数。</param>
        /// <param name="anis">Ani 集合。</param>
        public Ani WithManyDelay(float delay, ReadOnlySpan<Ani> anis) => WithMany(delay.s(), anis);

        /// <summary>
        /// 全部同时启动，批量添加两个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2) => WithMany(Point.Start, c1, c2);

        /// <summary>
        /// 全部同时启动，批量添加三个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2, Ctrl c3) => WithMany(Point.Start, c1, c2, c3);

        /// <summary>
        /// 全部同时启动，批量添加四个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4) => WithMany(Point.Start, c1, c2, c3, c4);

        /// <summary>
        /// 全部同时启动，批量添加五个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5) => WithMany(Point.Start, c1, c2, c3, c4, c5);

        /// <summary>
        /// 全部同时启动，批量添加六个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6) => WithMany(Point.Start, c1, c2, c3, c4, c5, c6);

        /// <summary>
        /// 全部同时启动，批量添加七个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7) => WithMany(Point.Start, c1, c2, c3, c4, c5, c6, c7);

        /// <summary>
        /// 全部同时启动，批量添加八个 With 元素。
        /// </summary>
        /// <param name="c1">第一个 Ctrl。</param>
        /// <param name="c2">第二个 Ctrl。</param>
        /// <param name="c3">第三个 Ctrl。</param>
        /// <param name="c4">第四个 Ctrl。</param>
        /// <param name="c5">第五个 Ctrl。</param>
        /// <param name="c6">第六个 Ctrl。</param>
        /// <param name="c7">第七个 Ctrl。</param>
        /// <param name="c8">第八个 Ctrl。</param>
        public Ani WithManyStart(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, Ctrl c8) => WithMany(Point.Start, c1, c2, c3, c4, c5, c6, c7, c8);

        /// <summary>
        /// 全部同时启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani 数组。</param>
        public Ani WithManyStarts(params Ani[] anis) => WithManyStart(anis.AsSpan());

        /// <summary>
        /// 全部同时启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">mates 的起始坐标是？</param>
        /// <param name="to">mates 的终点坐标是？-1 代表最后一个下标</param>
        public Ani WithManyStart(List<Ani> anis, int from = 0, int to = -1) => WithMany(Point.Start, anis, from, to);

        /// <summary>
        /// 全部同时启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani WithManyStart<I>(I anis) where I : IEnumerable<Ani> => WithMany(Point.Start, anis);

        /// <summary>
        /// 全部同时启动，批量添加 With 元素（Ctrl）。
        /// </summary>
        /// <param name="ctrls">Ctrl 迭代器。</param>
        public Ani WithManyCtrlStart<I>(I ctrls) where I : IEnumerable<Ctrl> => WithManyCtrl(Point.Start, ctrls);

        /// <summary>
        /// 全部同时启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani 集合。</param>
        public Ani WithManyStart(ReadOnlySpan<Ani> anis) => WithMany(Point.Start, anis);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary>
        public Ani WithMany(Ctrl c1, Ctrl c2) => WithMany(Point.End, c1, c2);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary> 
        public Ani WithMany(Ctrl c1, Ctrl c2, Ctrl c3) => WithMany(Point.End, c1, c2, c3);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary> 
        public Ani WithMany(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4) => WithMany(Point.End, c1, c2, c3, c4);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary>
        public Ani WithMany(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5) => WithMany(Point.End, c1, c2, c3, c4, c5);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary>
        public Ani WithMany(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6) => WithMany(Point.End, c1, c2, c3, c4, c5, c6);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary>
        public Ani WithMany(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7) => WithMany(Point.End, c1, c2, c3, c4, c5, c6, c7);

        /// <summary>
        /// WithMany 在 OnEnd 时启动的数量版：
        /// </summary>
        public Ani WithMany(Ctrl c1, Ctrl c2, Ctrl c3, Ctrl c4, Ctrl c5, Ctrl c6, Ctrl c7, Ctrl c8) => WithMany(Point.End, c1, c2, c3, c4, c5, c6, c7, c8);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani 数组。</param>
        public Ani WithManys(params Ani[] anis) => WithMany(anis.AsSpan());

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani List。</param>
        /// <param name="from">mates 的起始坐标是？</param>
        /// <param name="to">mates 的终点坐标是？-1 代表最后一个下标</param>
        public Ani WithMany(List<Ani> anis, int from = 0, int to = -1) => WithMany(Point.End, anis, from, to);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani 迭代器。</param>
        public Ani WithMany<I>(I anis) where I : IEnumerable<Ani> => WithMany(Point.End, anis);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 With 元素（Ctrl）。
        /// </summary>
        /// <param name="ctrls">Ctrl 迭代器。</param>
        public Ani WithManyCtrl<I>(I ctrls) where I : IEnumerable<Ctrl> => WithManyCtrl(Point.End, ctrls);

        /// <summary>
        /// 全部从上一个末尾启动，批量添加 With 元素。
        /// </summary>
        /// <param name="anis">Ani 集合。</param>
        public Ani WithMany(ReadOnlySpan<Ani> anis) => WithMany(Point.End, anis);

#endregion

#region With Functions

        /// <summary>
        /// 遍历当前 Ani 的全部 With 元素，对每个元素执行回调。
        /// <para/>
        /// 回调参数为 <see cref="Ctrl"/>，因此 With 元素是 Ani 还是 Group 都能统一处理：
        /// 若 With 元素是 Group，会对组内每个成员分别执行回调。
        /// <para/>
        /// 当 <paramref name="recursive"/> 为 <c>true</c> 时，会递归遍历每个 With 元素自身的 With 元素。
        /// <para/>
        /// <b>注意：</b>遍历过程中对 With 集合进行增删（如 <c>With</c> / <c>RemoveWith</c> 等）属于
        /// <b>未定义行为</b>，等价于一般集合的「边遍历边删除」。如需修改，请先收集再在遍历后处理。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个 With 元素执行的回调。为 null 时直接返回。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <param name="recursive">是否递归遍历每个 With 元素自身的 With 元素。默认 <c>true</c>。</param>
        /// <param name="includeSelf"> 是否在遍历 With 元素之前，先对当前 Ani 自身执行一次回调。默认 <c>false</c>。</param>
        /// <param name="excludeContainer">是否排除 <see cref="AniType.Container"/> 的类型？默认为 true。</param>
        public Ani ForEachWith<T>(AniAction<T> cb, T arg = default, bool recursive = true, bool includeSelf = false, bool excludeContainer = true)
            => cantCompile ? LogCantCompile(nameof(ForEachWith)) : ForEachWithAndSet(cb, arg, recursive, includeSelf, excludeContainer);

        /// <summary>
        /// 遍历当前 Ani 的全部 With 元素，并在 <see cref="ForEachWith{T}"/> 的基础上<b>把 Chain 再次展开</b>，
        /// 保证回调拿到的是<b>叶子 Ani</b>（不包含 Chain 本身，而是 Chain 的每个节点）。
        /// <para/>
        /// 与 <see cref="ForEachWith{T}"/> 的区别：
        /// <list type="bullet">
        /// <item><see cref="ForEachWith{T}"/>：With 元素是 Chain 时，回调整个 Chain（或按 Chain 内部逻辑处理）。</item>
        /// <item><see cref="ForEachWithFlat{T}"/>：With 元素是 Chain 时，<b>逐个展开 Chain 的节点</b>，每个节点回调一次。</item>
        /// </list>
        /// <para/>
        /// 回调参数为 <see cref="Ani"/>；Group 会展开到每个成员；Chain 会展开到每个节点。
        /// <para/>
        /// <paramref name="includeSelf"/> 为 <c>true</c> 时，先对当前 Ani 自身执行一次回调。
        /// <paramref name="excludeContainer"/> 为 <c>true</c>（默认）时，跳过 Container 类型的 Ani。
        /// <paramref name="recursive"/> 为 <c>true</c> 时，递归遍历每个 With 元素自身的 With 元素（Chain 节点也会递归）。
        /// <para/>
        /// <b>注意：</b>遍历过程中对 With / Chain 集合进行增删属于<b>未定义行为</b>，
        /// 等价于一般集合的「边遍历边删除」。如需修改，请先收集再在遍历后处理。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个叶子 Ani 执行的回调。不能为 null。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <param name="recursive">是否递归遍历每个 With 元素自身的 With 元素（Chain 节点也会递归）。默认 <c>true</c>。</param>
        /// <param name="includeSelf">是否先对当前 Ani 自身执行一次回调。默认 <c>false</c>。</param>
        /// <param name="excludeContainer">是否跳过 Container 类型的 Ani。默认 <c>true</c>。</param>
        public Ani ForEachWithFlat<T>(AniAction<T> cb, T arg = default, bool recursive = true, bool includeSelf = false, bool excludeContainer = true)
            => cantCompile ? LogCantCompile(nameof(ForEachWithFlat)) : ForEachWithFlatAndSet(cb, arg, recursive, includeSelf, excludeContainer);

        /// <summary>
        /// 遍历当前 Ani 的全部 With 元素，对每个元素执行回调。
        /// <para/>
        /// 回调参数为 <see cref="Ctrl"/>，因此 With 元素是 Ani 还是 Group 都能统一处理。
        /// 当 <paramref name="recursive"/> 为 <c>true</c> 时，会递归遍历每个 With 元素自身的 With 元素。
        /// <para/>
        /// <b>注意：</b>遍历过程中对 With 集合进行增删（如 <c>With</c> / <c>RemoveWith</c> 等）属于
        /// <b>未定义行为</b>，等价于一般集合的「边遍历边删除」。如需修改，请先收集再在遍历后处理。
        /// </summary>
        /// <typeparam name="T">回调参数类型。</typeparam>
        /// <param name="cb">对每个 With 元素执行的回调。</param>
        /// <param name="arg">传给回调的额外参数。</param>
        /// <param name="recursive">是否递归遍历每个 With 元素自身的 With 元素。默认 <c>true</c>。</param>
        /// <param name="includeSelf"> 是否在遍历 With 元素之前，先对当前 Ani 自身执行一次回调。默认 <c>false</c>。</param>
        /// <param name="excludeContainer">是否排除 <see cref="AniType.Container"/> 的类型？默认为 true。</param>
        public Ani ForEachWithCtrl<T>(TypeAction<Ctrl, T> cb, T arg = default, bool recursive = true, bool includeSelf = false, bool excludeContainer = true)
            => cantCompile ? LogCantCompile(nameof(ForEachWithCtrl)) : ForEachWithCtrlAndSet(cb, arg, recursive, includeSelf, excludeContainer);

        /// <summary>
        /// 从 With 列表中移除指定的 Ani。
        /// </summary>
        /// <param name="ctrl">要移除的 ctrl。</param>
        public Ani RemoveWith(Ctrl ctrl) => isExpired ? LogExpired(nameof(RemoveWith)) : RemoveWithImpl(ctrl);

        /// <summary>
        /// 清空所有 With 元素。
        /// </summary>
        public Ani ClearWiths() => isExpired ? LogExpired(nameof(RemoveWith)) : ClearWithsImpl();

        /// <summary>
        /// 从 <paramref name="src"/> 追加它的 Withs 元素到当前 Ani。
        /// <para/>
        /// 当前 Ani 已有的 Withs 会保留，<paramref name="src"/> 的 Withs 追加到末尾。
        /// <paramref name="src"/> 为 null 或已过期时，抛出异常（由 <see cref="CopyWithsImpl"/> 内部检查）。
        /// 当前 Ani 已过期时，打印警告并返回，不执行追加。
        /// </summary>
        /// <param name="src">源 Ani，其 Withs 会被追加到当前 Ani。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani CopyWiths(Ani src) => isExpired ? LogExpired(nameof(CopyWiths)) : CopyWithsImpl(src);

        /// <summary>
        /// 设置是否激活当前 Ani 的 With 功能。
        /// 如果没有激活，相关的比如 Play、Pause 时启动 With 元素都会失效。
        /// </summary>
        /// <param name="active">是否激活。</param>
        public Ani WithActive(bool active) => isExpired ? LogExpired(nameof(WithActive)) : WithActiveImpl(active);

        /// <summary>
        /// 当前 AniCore 是否开启 With 功能。
        /// 读取时返回当前状态；写入时等价于调用 <see cref="WithActive(bool)"/>。
        /// </summary>
        public bool withActive { get => core.withActive; set => WithActive(value); }

#endregion
    }
}