using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
        // Custom系列可使用 ResetOnStage()

#region Custom

        /// <summary>
        /// 这个版本是库侧 Anti-Closure 的，即库内部不产生闭包，只会有：
        /// 1) 首次静态方法组转委托的一次性 alloc；
        /// 2) V 为值类型时，首次 reset（以及开启 ResetOnStage 后每轮 reset） 2 次装箱；
        /// 3) 运行期每帧 2 次拆箱/强转（不分配，但属于热路径固定开销）。
        /// V 为引用类型时无装箱；用户传入的 Apply 若为捕获 lambda 仍会产生闭包。
        /// 相对 Lite 版本传参更多、运行期有拆箱开销，但库侧无闭包，看需求选择。
        /// 基本使用：
        /// <code>
        /// Ani.Stage()
        ///    .Custom(check.transform, c => c.target.position, c => c.target.position + new Vector3(3, 3, 3))
        ///    .Apply(c => c.target.position = Vector3.LerpUnclamped(c.from, c.to, c.t))
        ///    .Play();
        /// </code>
        /// </summary>
        /// <typeparam name="T">目标类型。</typeparam>
        /// <typeparam name="V">值类型。</typeparam>
        /// <param name="target">目标对象。</param>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public ApplyBuilder<T, V> Custom<T, V>(T target, V from = default, V to = default) => new(cantCompile ? LogCantCompile(nameof(CustomLite)) : CustomAndSet(target, from, to, false));

        /// <summary>
        /// Getter 版本的 Custom，可以动态获取 from 和 to。
        /// </summary>
        /// <typeparam name="T">目标类型。</typeparam>
        /// <typeparam name="V">值类型。</typeparam>
        /// <param name="target">目标对象。</param>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        public ApplyBuilder<T, V> Custom<T, V>(T target, TargetGetter<T, V> from, TargetGetter<T, V> to) => new(cantCompile ? LogCantCompile(nameof(CustomLite)) : CustomAndSet(target, from, to, true));

#endregion
        
        // CustomLite系列可使用 ResetOnStage()
#region CustomLite

        /// <summary>
        /// Lite 版 Custom Tween：
        /// <para/>
        /// 特点：运行期性能最好（<see cref="TargetCtx{T,V}"/> 为 struct，无装箱/拆箱），
        /// 相比泛型 <see cref="Custom{T,V}(T, TargetGetter{T,V}, TargetGetter{T,V})"/> 更裸，
        /// 需要自己实现 begin 和 swap 的逻辑。闭包与 alloc 取决于传入的 <paramref name="apply"/>，
        /// 库侧无闭包。
        /// <para/>
        /// 回调参数：
        /// <list type="bullet">
        /// <item><description><c>t</c>：当前进度（0-1）。</description></item>
        /// <item><description><c>begin</c>：是否为本轮阶段的第一帧。每轮只会在开始时为 <c>true</c> 一次，可用于懒初始化 from/to。</description></item>
        /// <item><description><c>swap</c>：是否需要交换 from 和 to，用于实现 Cycle Mode 的往返效果。</description></item>
        /// </list>
        /// 若不需要 swap、begin 等能力，可以完全忽略这些参数。
        /// <para/>
        /// 典型用法：
        /// <code>
        /// var from = default(V); var to = default(V);
        /// var inited = false; // 若希望整个 Ani 生命周期只初始化一次（而非每轮），用这个标志位
        /// <br/><br/>
        /// ani.CustomLite(ctx => {
        ///     if (!inited &amp;&amp; ctx.begin) {
        ///         from = GetDynamicFrom();
        ///         to = GetDynamicTo();
        ///         inited = true;
        ///     }
        /// 
        ///     var newFrom = ctx.swap ? to : from;
        ///     var newTo = ctx.swap ? from : to;
        ///     target.value = Lerp(newFrom, newTo, ctx.t);
        /// });
        /// </code>
        /// </summary>
        /// <param name="apply">Apply 回调。</param>
        /// <param name="arg">传入回调的参数。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani CustomLite<T>(LiteApply<T> apply, T arg) => cantCompile ? LogCantCompile(nameof(CustomLite)) : CustomLiteAndSet(LiteCb.From(apply, arg, nameof(CustomLite)));

        /// <summary>
        /// 显式选择 Lite 版本的 Custom Tween。
        /// <para/>
        /// 区别仅在于调用时能明确表达"我选用 Lite 路径"的意图，
        /// 便于代码 review 和阅读时区分走的是泛型 Custom 还是 Lite Custom。
        /// <para/>
        /// Lite 版特点：只传 <see cref="LiteApply"/>，<see cref="LiteCtx"/> 是 struct，
        /// 运行期无装箱/拆箱；闭包与 alloc 取决于用户传入的 <paramref name="apply"/>，
        /// 传静态方法则库侧无闭包。功能相对泛型 Custom 更裸（不内置 reverse、
        /// firstFrame 初始化等），需要用户自行在 Apply 中处理。
        /// </summary>
        /// <param name="apply">Apply 回调。</param>
        /// <param name="arg">传入回调的参数。</param>
        /// <returns>当前 Ani，支持链式调用。</returns>
        public Ani CustomLite(LiteApply apply, object arg = null) => cantCompile ? LogCantCompile(nameof(CustomLite)) : CustomLiteAndSet(LiteCb.From(apply, arg, nameof(CustomLite)));

#endregion

        // 最简版本，直接获得进度，等于 Custom01，可使用Snap(d).ResetOnStage()

#region CustomProgress

        /// <summary>
        /// 只获得一个进度进行插值计算，等价于 <see cref="Custom01"/>：
        /// </summary>
        /// <param name="setter">Setter 回调。</param>
        /// <param name="arg">回调的参数。</param>
        public Ani Custom<T>(Setter<float, T> setter, T arg) => Custom01(setter, arg);

        /// <summary>
        /// Custom 的 object 参数版：
        /// </summary>
        public Ani Custom(Setter<float> setter, object arg = null) => Custom01(setter, arg);

#endregion

        // CustomByte系列可使用 Snap(d).ResetOnStage()

#region CustomByte

        /// <summary>
        /// byte 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<byte> CustomByte(byte from = 0, byte to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomByte)) : CustomByteAndSet(from, to));

        /// <summary>
        /// byte 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<byte> CustomByte<T1, T2>(Getter<T1, byte> from, Getter<T2, byte> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomByte)) : CustomTypeGetter(TweenType.CustomByte, GetterCb<byte>.From(from, arg1, nameof(CustomByte)), GetterCb<byte>.From(to, arg2, nameof(CustomByte))));

        /// <summary>
        /// CustomByte 的 object 参数版：  
        /// </summary>
        public SetterOrApply<byte> CustomByte(Getter<byte> from, Getter<byte> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomByte)) : CustomTypeGetter(TweenType.CustomByte, GetterCb<byte>.From(from, arg1, nameof(CustomByte)), GetterCb<byte>.From(to, arg2, nameof(CustomByte))));

#endregion

        // CustomSByte系列可使用 Snap(d).ResetOnStage()

#region CustomSByte

        /// <summary>
        /// sbyte 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<sbyte> CustomSByte(sbyte from = 0, sbyte to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomSByte)) : CustomSByteAndSet(from, to));

        /// <summary>
        /// sbyte 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<sbyte> CustomSByte<T1, T2>(Getter<T1, sbyte> from, Getter<T2, sbyte> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomSByte)) : CustomTypeGetter(TweenType.CustomSByte, GetterCb<sbyte>.From(from, arg1, nameof(CustomSByte)), GetterCb<sbyte>.From(to, arg2, nameof(CustomSByte))));

        /// <summary>
        /// CustomByte 的 object 参数版：  
        /// </summary>
        public SetterOrApply<sbyte> CustomSByte(Getter<sbyte> from, Getter<sbyte> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomSByte)) : CustomTypeGetter(TweenType.CustomSByte, GetterCb<sbyte>.From(from, arg1, nameof(CustomSByte)), GetterCb<sbyte>.From(to, arg2, nameof(CustomSByte))));

#endregion

        // CustomChar系列可使用 Snap(d).ResetOnStage()

#region CustomChar

        /// <summary>
        /// char 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 '\0'。</param>
        /// <param name="to">目标值。默认 '\0'。</param>
        public SetterOrApply<char> CustomChar(char from = '\0', char to = '\0') => new(cantCompile ? LogCantCompile(nameof(CustomChar)) : CustomCharAndSet(from, to));

        /// <summary>
        /// char 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        public SetterOrApply<char> CustomChar<T1, T2>(Getter<T1, char> from, Getter<T2, char> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomChar)) : CustomTypeGetter(TweenType.CustomChar, GetterCb<char>.From(from, arg1, nameof(CustomChar)), GetterCb<char>.From(to, arg2, nameof(CustomChar))));

        /// <summary>CustomChar 的 object 参数版。</summary>
        public SetterOrApply<char> CustomChar(Getter<char> from, Getter<char> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomChar)) : CustomTypeGetter(TweenType.CustomChar, GetterCb<char>.From(from, arg1, nameof(CustomChar)), GetterCb<char>.From(to, arg2, nameof(CustomChar))));

#endregion

        // CustomShort系列可使用 Snap(d).ResetOnStage()

#region CustomShort

        /// <summary>
        /// short 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<short> CustomShort(short from = 0, short to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomShort)) : CustomShortAndSet(from, to));

        /// <summary>
        /// short 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<short> CustomShort<T1, T2>(Getter<T1, short> from, Getter<T2, short> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomShort)) : CustomTypeGetter(TweenType.CustomShort, GetterCb<short>.From(from, arg1, nameof(CustomShort)), GetterCb<short>.From(to, arg2, nameof(CustomShort))));

        /// <summary>CustomShort 的 object 参数版。</summary>
        public SetterOrApply<short> CustomShort(Getter<short> from, Getter<short> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomShort)) : CustomTypeGetter(TweenType.CustomShort, GetterCb<short>.From(from, arg1, nameof(CustomShort)), GetterCb<short>.From(to, arg2, nameof(CustomShort))));

#endregion

// CustomUShort系列可使用Snap(d).ResetOnStage()

#region CustomUShort

        /// <summary>
        /// ushort 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<ushort> CustomUShort(ushort from = 0, ushort to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomUShort)) : CustomUshortAndSet(from, to));

        /// <summary>
        /// ushort 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<ushort> CustomUShort<T1, T2>(Getter<T1, ushort> from, Getter<T2, ushort> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomUShort)) : CustomTypeGetter(TweenType.CustomUShort, GetterCb<ushort>.From(from, arg1, nameof(CustomUShort)), GetterCb<ushort>.From(to, arg2, nameof(CustomUShort))));

        /// <summary>CustomUShort 的 object 参数版。</summary>
        public SetterOrApply<ushort> CustomUShort(Getter<ushort> from, Getter<ushort> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomUShort)) : CustomTypeGetter(TweenType.CustomUShort, GetterCb<ushort>.From(from, arg1, nameof(CustomUShort)), GetterCb<ushort>.From(to, arg2, nameof(CustomUShort))));

#endregion

// CustomInt系列可使用Snap(d).ResetOnStage()

#region CustomInt

        /// <summary>
        /// 指定 from 和 to，加 Setter，然后就可以了。int 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<int> CustomInt(int from = 0, int to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomInt)) : CustomIntAndSet(from, to));

        /// <summary>
        /// int 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<int> CustomInt<T1, T2>(Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomInt)) : CustomTypeGetter(TweenType.CustomInt, GetterCb<int>.From(from, arg1, nameof(CustomInt)), GetterCb<int>.From(to, arg2, nameof(CustomInt))));

        /// <summary>CustomInt 的 object 参数版。</summary>
        public SetterOrApply<int> CustomInt(Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomInt)) : CustomTypeGetter(TweenType.CustomInt, GetterCb<int>.From(from, arg1, nameof(CustomInt)), GetterCb<int>.From(to, arg2, nameof(CustomInt))));

#endregion

// CustomUint系列可使用Snap(d).ResetOnStage()

#region CustomUInt

        /// <summary>
        /// uint 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<uint> CustomUInt(uint from = 0, uint to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomUInt)) : CustomUIntAndSet(from, to));

        /// <summary>
        /// uint 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<uint> CustomUInt<T1, T2>(Getter<T1, uint> from, Getter<T2, uint> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomUInt)) : CustomTypeGetter(TweenType.CustomUInt, GetterCb<uint>.From(from, arg1, nameof(CustomUInt)), GetterCb<uint>.From(to, arg2, nameof(CustomUInt))));

        /// <summary>CustomUInt 的 object 参数版。</summary>
        public SetterOrApply<uint> CustomUInt(Getter<uint> from, Getter<uint> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomUInt)) : CustomTypeGetter(TweenType.CustomUInt, GetterCb<uint>.From(from, arg1, nameof(CustomUInt)), GetterCb<uint>.From(to, arg2, nameof(CustomUInt))));

#endregion

        // CustomLong系列可使用 Snap(d).ResetOnStage()

#region CustomLong

        /// <summary>
        /// long 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<long> CustomLong(long from = 0, long to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomLong)) : CustomLongAndSet(from, to));

        /// <summary>
        /// long 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<long> CustomLong<T1, T2>(Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomLong)) : CustomTypeGetter(TweenType.CustomLong, GetterCb<long>.From(from, arg1, nameof(CustomLong)), GetterCb<long>.From(to, arg2, nameof(CustomLong))));

        /// <summary>CustomLong 的 object 参数版。</summary>
        public SetterOrApply<long> CustomLong(Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomLong)) : CustomTypeGetter(TweenType.CustomLong, GetterCb<long>.From(from, arg1, nameof(CustomLong)), GetterCb<long>.From(to, arg2, nameof(CustomLong))));

#endregion

// CustomULong系列可使用Snap(d).ResetOnStage()

#region CustomULong

        /// <summary>
        /// ulong 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0。</param>
        /// <param name="to">目标值。默认 0。</param>
        public SetterOrApply<ulong> CustomULong(ulong from = 0, ulong to = 0) => new(cantCompile ? LogCantCompile(nameof(CustomULong)) : CustomULongAndSet(from, to));

        /// <summary>
        /// ulong 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<ulong> CustomULong<T1, T2>(Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomULong)) : CustomTypeGetter(TweenType.CustomULong, GetterCb<ulong>.From(from, arg1, nameof(CustomULong)), GetterCb<ulong>.From(to, arg2, nameof(CustomULong))));

        /// <summary>CustomULong 的 object 参数版。</summary>
        public SetterOrApply<ulong> CustomULong(Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomULong)) : CustomTypeGetter(TweenType.CustomULong, GetterCb<ulong>.From(from, arg1, nameof(CustomULong)), GetterCb<ulong>.From(to, arg2, nameof(CustomULong))));

#endregion

        // CustomFloat系列可使用Snap(d).ResetOnStage()

#region CustomFloat

        /// <summary>
        /// float 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0f。</param>
        /// <param name="to">目标值。默认 0f。</param>
        public SetterOrApply<float> CustomFloat(float from = 0f, float to = 0f) => new(cantCompile ? LogCantCompile(nameof(CustomFloat)) : CustomFloatAndSet(from, to));

        /// <summary>
        /// float 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<float> CustomFloat<T1, T2>(Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomFloat)) : CustomTypeGetter(TweenType.CustomFloat, GetterCb<float>.From(from, arg1, nameof(CustomFloat)), GetterCb<float>.From(to, arg2, nameof(CustomFloat))));

        /// <summary>CustomFloat 的 object 参数版。</summary>
        public SetterOrApply<float> CustomFloat(Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomFloat)) : CustomTypeGetter(TweenType.CustomFloat, GetterCb<float>.From(from, arg1, nameof(CustomFloat)), GetterCb<float>.From(to, arg2, nameof(CustomFloat))));

        /// <summary>
        /// 就是对 float 单独的封装，注意此时参数直接传一个 Setter 即可。
        /// 从 0 插值到 1。
        /// </summary>
        /// <param name="setter">Setter 回调。</param>
        /// <param name="arg">回调的参数。</param>
        public Ani Custom01<T>(Setter<float, T> setter, T arg) => CustomFloat(0, 1).Setter(setter, arg);

        /// <summary>
        /// Custom01 的 object 参数版：
        /// </summary>
        public Ani Custom01(Setter<float> setter, object arg = null) => CustomFloat(0, 1).Setter(setter, arg);

        /// <summary>
        /// 就是对 float 单独的封装，注意此时参数直接传一个 Setter 即可。
        /// 从 1 插值到 0。
        /// </summary>
        /// <param name="setter">Setter 回调。</param>
        /// <param name="arg">回调的参数。</param>
        public Ani Custom10<T>(Setter<float, T> setter, T arg) => CustomFloat(1).Setter(setter, arg);

        /// <summary>
        /// Custom10 的 object 参数版：
        /// </summary>
        public Ani Custom10(Setter<float> setter, object arg = null) => CustomFloat(1).Setter(setter, arg);

#endregion

// CustomDouble系列可使用Snap(d).ResetOnStage()

#region CustomDouble

        /// <summary>
        /// double 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0.0。</param>
        /// <param name="to">目标值。默认 0.0。</param>
        public SetterOrApply<double> CustomDouble(double from = 0.0, double to = 0.0) => new(cantCompile ? LogCantCompile(nameof(CustomDouble)) : CustomDoubleAndSet(from, to));

        /// <summary>
        /// double 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<double> CustomDouble<T1, T2>(Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomDouble)) : CustomTypeGetter(TweenType.CustomDouble, GetterCb<double>.From(from, arg1, nameof(CustomDouble)), GetterCb<double>.From(to, arg2, nameof(CustomDouble))));

        /// <summary>CustomDouble 的 object 参数版。</summary>
        public SetterOrApply<double> CustomDouble(Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomDouble)) : CustomTypeGetter(TweenType.CustomDouble, GetterCb<double>.From(from, arg1, nameof(CustomDouble)), GetterCb<double>.From(to, arg2, nameof(CustomDouble))));

#endregion

// CustomDecimal系列可使用Snap(d).ResetOnStage()

#region CustomDecimal

        /// <summary>
        /// decimal 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 0m。</param>
        /// <param name="to">目标值。默认 0m。</param>
        public SetterOrApply<decimal> CustomDecimal(decimal from = 0m, decimal to = 0m) => new(cantCompile ? LogCantCompile(nameof(CustomDecimal)) : CustomDecimalAndSet(from, to));

        /// <summary>
        /// decimal 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<decimal> CustomDecimal<T1, T2>(Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomDecimal)) : CustomTypeGetter(TweenType.CustomDecimal, GetterCb<decimal>.From(from, arg1, nameof(CustomDecimal)), GetterCb<decimal>.From(to, arg2, nameof(CustomDecimal))));

        /// <summary>CustomDecimal 的 object 参数版。</summary>
        public SetterOrApply<decimal> CustomDecimal(Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomDecimal)) : CustomTypeGetter(TweenType.CustomDecimal, GetterCb<decimal>.From(from, arg1, nameof(CustomDecimal)), GetterCb<decimal>.From(to, arg2, nameof(CustomDecimal))));

#endregion

        // CustomColor系列可使用Snap(f/vec2).ResetOnStage()

#region CustomVec2

        /// <summary>
        /// Vector2 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public SetterOrApply<Vector2> CustomVec2(Vector2 from = default, Vector2 to = default) => new(cantCompile ? LogCantCompile(nameof(CustomVec2)) : CustomVec2AndSet(from, to));

        /// <summary>
        /// Vector2 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<Vector2> CustomVec2<T1, T2>(Getter<T1, Vector2> from, Getter<T2, Vector2> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomVec2)) : CustomTypeGetter(TweenType.CustomVec2, GetterCb<Vector2>.From(from, arg1, nameof(CustomVec2)), GetterCb<Vector2>.From(to, arg2, nameof(CustomVec2))));

        /// <summary>CustomVec2 的 object 参数版。</summary>
        public SetterOrApply<Vector2> CustomVec2(Getter<Vector2> from, Getter<Vector2> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomVec2)) : CustomTypeGetter(TweenType.CustomVec2, GetterCb<Vector2>.From(from, arg1, nameof(CustomVec2)), GetterCb<Vector2>.From(to, arg2, nameof(CustomVec2))));

#endregion

        // CustomVec3系列可使用Snap(f/Vec3).ResetOnStage().Slerp() 

#region CustomVec3

        /// <summary>
        /// Vector3 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public SetterOrApply<Vector3> CustomVec3(Vector3 from = default, Vector3 to = default) => new(cantCompile ? LogCantCompile(nameof(CustomVec3)) : CustomVec3AndSet(from, to));

        /// <summary>
        /// Vector3 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<Vector3> CustomVec3<T1, T2>(Getter<T1, Vector3> from, Getter<T2, Vector3> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomVec3)) : CustomTypeGetter(TweenType.CustomVec3, GetterCb<Vector3>.From(from, arg1, nameof(CustomVec3)), GetterCb<Vector3>.From(to, arg2, nameof(CustomVec3))));

        /// <summary>CustomVec3 的 object 参数版。</summary>
        public SetterOrApply<Vector3> CustomVec3(Getter<Vector3> from, Getter<Vector3> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomVec3)) : CustomTypeGetter(TweenType.CustomVec3, GetterCb<Vector3>.From(from, arg1, nameof(CustomVec3)), GetterCb<Vector3>.From(to, arg2, nameof(CustomVec3))));

#endregion

// CustomVec4系列可使用Snap(f/Vec4).ResetOnStage()

#region CustomVec4

        /// <summary>
        /// Vector4 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public SetterOrApply<Vector4> CustomVec4(Vector4 from = default, Vector4 to = default) => new(cantCompile ? LogCantCompile(nameof(CustomVec4)) : CustomVec4AndSet(from, to));

        /// <summary>
        /// Vector4 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>        
        public SetterOrApply<Vector4> CustomVec4<T1, T2>(Getter<T1, Vector4> from, Getter<T2, Vector4> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomVec4)) : CustomTypeGetter(TweenType.CustomVec4, GetterCb<Vector4>.From(from, arg1, nameof(CustomVec4)), GetterCb<Vector4>.From(to, arg2, nameof(CustomVec4))));

        /// <summary>CustomVec4 的 object 参数版。</summary>
        public SetterOrApply<Vector4> CustomVec4(Getter<Vector4> from, Getter<Vector4> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomVec4)) : CustomTypeGetter(TweenType.CustomVec4, GetterCb<Vector4>.From(from, arg1, nameof(CustomVec4)), GetterCb<Vector4>.From(to, arg2, nameof(CustomVec4))));

#endregion

// CustomColor系列可使用Snap(f/Color)/SnapRGBA().ResetOnStage()

#region CustomColor

        /// <summary>
        /// Color 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public SetterOrApply<Color> CustomColor(Color from = default, Color to = default) => new(cantCompile ? LogCantCompile(nameof(CustomColor)) : CustomColorAndSet(from, to));

        /// <summary>
        /// Color 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<Color> CustomColor<T1, T2>(Getter<T1, Color> from, Getter<T2, Color> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomColor)) : CustomTypeGetter(TweenType.CustomColor, GetterCb<Color>.From(from, arg1, nameof(CustomColor)), GetterCb<Color>.From(to, arg2, nameof(CustomColor))));

        /// <summary>CustomColor 的 object 参数版。</summary>
        public SetterOrApply<Color> CustomColor(Getter<Color> from, Getter<Color> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomColor)) : CustomTypeGetter(TweenType.CustomColor, GetterCb<Color>.From(from, arg1, nameof(CustomColor)), GetterCb<Color>.From(to, arg2, nameof(CustomColor))));

#endregion

        // CustomRect可使用Snap(f/Rect).ResetOnStage()

#region CustomRect

        /// <summary>
        /// Rect 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public SetterOrApply<Rect> CustomRect(Rect from = default, Rect to = default) => new(cantCompile ? LogCantCompile(nameof(CustomRect)) : CustomRectAndSet(from, to));

        /// <summary>
        /// Rect 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<Rect> CustomRect<T1, T2>(Getter<T1, Rect> from, Getter<T2, Rect> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomRect)) : CustomTypeGetter(TweenType.CustomRect, GetterCb<Rect>.From(from, arg1, nameof(CustomRect)), GetterCb<Rect>.From(to, arg2, nameof(CustomRect))));

        /// <summary>CustomRect 的 object 参数版。</summary>
        public SetterOrApply<Rect> CustomRect(Getter<Rect> from, Getter<Rect> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomRect)) : CustomTypeGetter(TweenType.CustomRect, GetterCb<Rect>.From(from, arg1, nameof(CustomRect)), GetterCb<Rect>.From(to, arg2, nameof(CustomRect))));

#endregion

// CustomQuat系列可使用Snap(f/xyz/Vec3).ResetOnStage().Slerp()

#region CustomQuat

        /// <summary>
        /// Quaternion 类型的 Custom 插值。
        /// </summary>
        /// <param name="from">起始值。默认 default。</param>
        /// <param name="to">目标值。默认 default。</param>
        public SetterOrApply<Quaternion> CustomQuat(Quaternion from = default, Quaternion to = default) => new(cantCompile ? LogCantCompile(nameof(CustomQuat)) : CustomQuatAndSet(from, to));

        /// <summary>
        /// Quaternion 类型的 Custom 插值。Getter 版本。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">委托参数1。</param>
        /// <param name="arg2">委托参数2。</param>
        public SetterOrApply<Quaternion> CustomQuat<T1, T2>(Getter<T1, Quaternion> from, Getter<T2, Quaternion> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomQuat)) : CustomTypeGetter(TweenType.CustomQuat, GetterCb<Quaternion>.From(from, arg1, nameof(CustomQuat)), GetterCb<Quaternion>.From(to, arg2, nameof(CustomQuat))));

        /// <summary>CustomQuat 的 object 参数版。</summary>
        public SetterOrApply<Quaternion> CustomQuat(Getter<Quaternion> from, Getter<Quaternion> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomQuat)) : CustomTypeGetter(TweenType.CustomQuat, GetterCb<Quaternion>.From(from, arg1, nameof(CustomQuat)), GetterCb<Quaternion>.From(to, arg2, nameof(CustomQuat))));

#endregion

        // Custom系列可使用Snap(d).Dir()

#region CustomStrAdd

        /// <summary>
        /// 给定一个目标字符串，然后自动获得每次插值的子串。
        /// </summary>
        /// <param name="target">目标字符串。</param>
        public SetterBuilder<string> CustomStrAdd(string target) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrAdd)) : CustomStrAndSet(target, true, nameof(CustomStrAdd)));

        /// <summary>
        /// 给定一个目标字符串 Getter，然后自动获得每次插值的子串。Getter 版本。
        /// </summary>
        /// <param name="target">目标字符串 Getter。</param>
        /// <param name="arg">回调的参数。</param>
        public SetterBuilder<string> CustomStrAdd<T>(Getter<T, string> target, T arg) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrAdd)) : TargetGetterAndSet(TweenType.CustomStrAdd, GetterCb<string>.From(target, arg, nameof(CustomStrAdd))));

        /// <summary>
        /// CustomStrAdd 的 object 参数版：
        /// </summary>
        public SetterBuilder<string> CustomStrAdd(Getter<string> target, object arg = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrAdd)) : TargetGetterAndSet(TweenType.CustomStrAdd, GetterCb<string>.From(target, arg, nameof(CustomStrAdd))));

#endregion

        // CustomStrSub系列可使用Snap(d).Dir()

#region CustomStrSub

        /// <summary>
        /// 给定一个目标字符串，每次获得一个不断减去的字符串。
        /// </summary>
        /// <param name="target">目标字符串。</param>
        public SetterBuilder<string> CustomStrSub(string target) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSub)) : CustomStrAndSet(target, false, nameof(CustomStrSub)));

        /// <summary>
        /// 给定一个目标字符串 Getter，每次获得一个不断减去的字符串。Getter 版本。
        /// </summary>
        /// <param name="target">目标字符串 Getter。</param>
        /// <param name="arg">回调的参数。</param>
        public SetterBuilder<string> CustomStrSub<T>(Getter<T, string> target, T arg) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSub)) : TargetGetterAndSet(TweenType.CustomStrSub, GetterCb<string>.From(target, arg, nameof(CustomStrSub))));

        /// <summary>
        /// CustomStrSub 的 object 参数版：
        /// </summary>
        public SetterBuilder<string> CustomStrSub(Getter<string> target, object arg = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSub)) : TargetGetterAndSet(TweenType.CustomStrSub, GetterCb<string>.From(target, arg, nameof(CustomStrSub))));

#endregion

// CustomStrSet系列可使用Format().Snap(d)

#region CustomStrSet

        /// <summary>
        /// 没有 ResetOnStage 是因为没有 target，每轮开始时没有目标去 set from 动态调整。
        /// int 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public SetterBuilder<string> CustomStrSet(int from, int to) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomStrSetIntAndSet(from, to));

        /// <summary>
        /// long 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public SetterBuilder<string> CustomStrSet(long from, long to) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomStrSetLongAndSet(from, to));

        /// <summary>
        /// ulong 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public SetterBuilder<string> CustomStrSet(ulong from, ulong to) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomStrSetULongAndSet(from, to));

        /// <summary>
        /// float 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public SetterBuilder<string> CustomStrSet(float from, float to) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomStrSetFloatAndSet(from, to));

        /// <summary>
        /// double 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public SetterBuilder<string> CustomStrSet(double from, double to) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomStrSetDoubleAndSet(from, to));

        /// <summary>
        /// decimal 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public SetterBuilder<string> CustomStrSet(decimal from, decimal to) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomStrSetDecimalAndSet(from, to));

        /// <summary>
        /// int Getter 版本的 CustomStrSet。
        /// </summary>
        /// <param name="from">起始值 Getter。</param>
        /// <param name="to">目标值 Getter。</param>
        /// <param name="arg1">回调参数1。</param>
        /// <param name="arg2">回调参数2。</param>
        public SetterBuilder<string> CustomStrSet<T1, T2>(Getter<T1, int> from, Getter<T2, int> to,
            T1 arg1, T2 arg2) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetInt, GetterCb<int>.From(from, arg1, nameof(CustomStrSet)), GetterCb<int>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>
        /// CustomStrSet 的 object 参数版：
        /// </summary>
        public SetterBuilder<string> CustomStrSet(Getter<int> from, Getter<int> to,
            object arg1 = null, object arg2 = null) => new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetInt, GetterCb<int>.From(from, arg1, nameof(CustomStrSet)), GetterCb<int>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSet 的 long 版本。Getter 版本。</summary>
        public SetterBuilder<string> CustomStrSet<T1, T2>(Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetLong, GetterCb<long>.From(from, arg1, nameof(CustomStrSet)), GetterCb<long>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSetLong 的 object 参数版。</summary>
        public SetterBuilder<string> CustomStrSet(Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetLong, GetterCb<long>.From(from, arg1, nameof(CustomStrSet)), GetterCb<long>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSet 的 ulong 版本。Getter 版本。</summary>
        public SetterBuilder<string> CustomStrSet<T1, T2>(Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetULong, GetterCb<ulong>.From(from, arg1, nameof(CustomStrSet)), GetterCb<ulong>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSetULong 的 object 参数版。</summary>
        public SetterBuilder<string> CustomStrSet(Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetULong, GetterCb<ulong>.From(from, arg1, nameof(CustomStrSet)), GetterCb<ulong>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSet 的 float 版本。Getter 版本。</summary>
        public SetterBuilder<string> CustomStrSet<T1, T2>(Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetFloat, GetterCb<float>.From(from, arg1, nameof(CustomStrSet)), GetterCb<float>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSetFloat 的 object 参数版。</summary>
        public SetterBuilder<string> CustomStrSet(Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetFloat, GetterCb<float>.From(from, arg1, nameof(CustomStrSet)), GetterCb<float>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSet 的 double 版本。Getter 版本。</summary>
        public SetterBuilder<string> CustomStrSet<T1, T2>(Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetDouble,
                GetterCb<double>.From(from, arg1, nameof(CustomStrSet)), GetterCb<double>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSetDouble 的 object 参数版。</summary>
        public SetterBuilder<string> CustomStrSet(Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetDouble, GetterCb<double>.From(from, arg1, nameof(CustomStrSet)), GetterCb<double>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSet 的 decimal 版本。Getter 版本。</summary>
        public SetterBuilder<string> CustomStrSet<T1, T2>(Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetDecimal, GetterCb<decimal>.From(from, arg1, nameof(CustomStrSet)), GetterCb<decimal>.From(to, arg2, nameof(CustomStrSet))));

        /// <summary>CustomStrSetDecimal 的 object 参数版。</summary>
        public SetterBuilder<string> CustomStrSet(Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null) =>
            new(cantCompile ? LogCantCompile(nameof(CustomStrSet)) : CustomTypeGetter(TweenType.CustomStrSetDecimal, GetterCb<decimal>.From(from, arg1, nameof(CustomStrSet)), GetterCb<decimal>.From(to, arg2, nameof(CustomStrSet))));

#endregion
    }

    partial class Tween
    {
#region Custom

        /// <summary>自动播放的泛型 Custom，需要手动通过 Apply 进行插值计算。</summary>
        public static Ani DOCustom<T, V>(this T target, V from, V to, float time, TargetApply<T, V> apply)
            => Ani.TweenSet(time).Custom(target, from, to).Apply(apply).PlayTweenLike();

        /// <summary>自动播放的泛型 Custom 的 Getter 版本。</summary>
        public static Ani DOCustom<T, V>(this T target, TargetGetter<T, V> from, TargetGetter<T, V> to, float time, TargetApply<T, V> apply)
            => Ani.TweenSet(time).Custom(target, from, to).Apply(apply).PlayTweenLike();

#endregion

#region CustomLite

        /// <summary>自动播放的 Custom Lite Tween。</summary>
        public static Ani DOCustomLite<T>(LiteApply<T> apply, T arg, float time = 1)
            => Ani.TweenSet(time).CustomLite(apply, arg).PlayTweenLike();

        /// <summary>DOCustom Lite 的 object 参数版。</summary>
        public static Ani DOCustomLite(LiteApply apply, float time = 1, object arg = null)
            => Ani.TweenSet(time).CustomLite(apply, arg).PlayTweenLike();

#endregion

#region CustomProgress

        /// <summary>
        /// 直接执行 Custom Progress：
        /// </summary>
        public static Ani DOCustom<T>(Setter<float, T> setter, T arg, float time = 1) =>
            Ani.TweenSet(time).Custom(setter, arg).PlayTweenLike();

        /// <summary>
        /// Custom Progress 的 object 参数版：
        /// </summary>
        public static Ani DOCustom(Setter<float> setter, object arg = null, float time = 1) =>
            Ani.TweenSet(time).Custom(setter, arg).PlayTweenLike();

#endregion

#region CustomTypes

// ================= byte =================
        /// <summary>自动播放：byte 的 Custom Tween。</summary>
        public static SetterOrApply<byte> DOCustomByte(byte from = 0, byte to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomByte(from, to);

        /// <summary>自动播放：byte 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<byte> DOCustomByte<T1, T2>(Getter<T1, byte> from, Getter<T2, byte> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomByte(from, to, arg1, arg2);

        /// <summary>自动播放：byte 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<byte> DOCustomByte(Getter<byte> from, Getter<byte> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomByte(from, to, arg1, arg2);

// ================= sbyte =================
        /// <summary>自动播放：sbyte 的 Custom Tween。</summary>
        public static SetterOrApply<sbyte> DOCustomSByte(sbyte from = 0, sbyte to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomSByte(from, to);

        /// <summary>自动播放：sbyte 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<sbyte> DOCustomSByte<T1, T2>(Getter<T1, sbyte> from, Getter<T2, sbyte> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomSByte(from, to, arg1, arg2);

        /// <summary>自动播放：sbyte 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<sbyte> DOCustomSByte(Getter<sbyte> from, Getter<sbyte> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomSByte(from, to, arg1, arg2);

// ================= char =================
        /// <summary>自动播放：char 的 Custom Tween。</summary>
        public static SetterOrApply<char> DOCustomChar(char from = '\0', char to = '\0', float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomChar(from, to);

        /// <summary>自动播放：char 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<char> DOCustomChar<T1, T2>(Getter<T1, char> from, Getter<T2, char> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomChar(from, to, arg1, arg2);

        /// <summary>自动播放：char 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<char> DOCustomChar(Getter<char> from, Getter<char> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomChar(from, to, arg1, arg2);

// ================= short =================
        /// <summary>自动播放：short 的 Custom Tween。</summary>
        public static SetterOrApply<short> DOCustomShort(short from = 0, short to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomShort(from, to);

        /// <summary>自动播放：short 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<short> DOCustomShort<T1, T2>(Getter<T1, short> from, Getter<T2, short> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomShort(from, to, arg1, arg2);

        /// <summary>自动播放：short 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<short> DOCustomShort(Getter<short> from, Getter<short> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomShort(from, to, arg1, arg2);

// ================= ushort =================
        /// <summary>自动播放：ushort 的 Custom Tween。</summary>
        public static SetterOrApply<ushort> DOCustomUShort(ushort from = 0, ushort to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomUShort(from, to);

        /// <summary>自动播放：ushort 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<ushort> DOCustomUShort<T1, T2>(Getter<T1, ushort> from, Getter<T2, ushort> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomUShort(from, to, arg1, arg2);

        /// <summary>自动播放：ushort 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<ushort> DOCustomUShort(Getter<ushort> from, Getter<ushort> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomUShort(from, to, arg1, arg2);

// ================= int =================
        /// <summary>自动播放：int 的 Custom Tween。</summary>
        public static SetterOrApply<int> DOCustomInt(int from = 0, int to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomInt(from, to);

        /// <summary>自动播放：int 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<int> DOCustomInt<T1, T2>(Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomInt(from, to, arg1, arg2);

        /// <summary>自动播放：int 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<int> DOCustomInt(Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomInt(from, to, arg1, arg2);

// ================= uint =================
        /// <summary>自动播放：uint 的 Custom Tween。</summary>
        public static SetterOrApply<uint> DOCustomUInt(uint from = 0, uint to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomUInt(from, to);

        /// <summary>自动播放：uint 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<uint> DOCustomUInt<T1, T2>(Getter<T1, uint> from, Getter<T2, uint> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomUInt(from, to, arg1, arg2);

        /// <summary>自动播放：uint 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<uint> DOCustomUInt(Getter<uint> from, Getter<uint> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomUInt(from, to, arg1, arg2);

// ================= long =================
        /// <summary>自动播放：long 的 Custom Tween。</summary>
        public static SetterOrApply<long> DOCustomLong(long from = 0, long to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomLong(from, to);

        /// <summary>自动播放：long 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<long> DOCustomLong<T1, T2>(Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomLong(from, to, arg1, arg2);

        /// <summary>自动播放：long 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<long> DOCustomLong(Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomLong(from, to, arg1, arg2);

// ================= ulong =================
        /// <summary>自动播放：ulong 的 Custom Tween。</summary>
        public static SetterOrApply<ulong> DOCustomULong(ulong from = 0, ulong to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomULong(from, to);

        /// <summary>自动播放：ulong 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<ulong> DOCustomULong<T1, T2>(Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomULong(from, to, arg1, arg2);

        /// <summary>自动播放：ulong 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<ulong> DOCustomULong(Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomULong(from, to, arg1, arg2);

// ================= float =================
        /// <summary>自动播放：float 的 Custom Tween。</summary>
        public static SetterOrApply<float> DOCustomFloat(float from = 0, float to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomFloat(from, to);

        /// <summary>自动播放：float 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<float> DOCustomFloat<T1, T2>(Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomFloat(from, to, arg1, arg2);

        /// <summary>自动播放：float 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<float> DOCustomFloat(Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomFloat(from, to, arg1, arg2);

// ================= double =================
        /// <summary>自动播放：double 的 Custom Tween。</summary>
        public static SetterOrApply<double> DOCustomDouble(double from = 0, double to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomDouble(from, to);

        /// <summary>自动播放：double 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<double> DOCustomDouble<T1, T2>(Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomDouble(from, to, arg1, arg2);

        /// <summary>自动播放：double 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<double> DOCustomDouble(Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomDouble(from, to, arg1, arg2);

// ================= decimal =================
        /// <summary>自动播放：decimal 的 Custom Tween。</summary>
        public static SetterOrApply<decimal> DOCustomDecimal(decimal from = 0, decimal to = 0, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomDecimal(from, to);

        /// <summary>自动播放：decimal 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<decimal> DOCustomDecimal<T1, T2>(Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomDecimal(from, to, arg1, arg2);

        /// <summary>自动播放：decimal 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<decimal> DOCustomDecimal(Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomDecimal(from, to, arg1, arg2);

// ================= Vector2 =================
        /// <summary>自动播放：Vector2 的 Custom Tween。</summary>
        public static SetterOrApply<Vector2> DOCustomVec2(Vector2 from = default, Vector2 to = default, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec2(from, to);

        /// <summary>自动播放：Vector2 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<Vector2> DOCustomVec2<T1, T2>(Getter<T1, Vector2> from, Getter<T2, Vector2> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec2(from, to, arg1, arg2);

        /// <summary>自动播放：Vector2 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<Vector2> DOCustomVec2(Getter<Vector2> from, Getter<Vector2> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec2(from, to, arg1, arg2);

// ================= Vector3 =================
        /// <summary>自动播放：Vector3 的 Custom Tween。</summary>
        public static SetterOrApply<Vector3> DOCustomVec3(Vector3 from = default, Vector3 to = default, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec3(from, to);

        /// <summary>自动播放：Vector3 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<Vector3> DOCustomVec3<T1, T2>(Getter<T1, Vector3> from, Getter<T2, Vector3> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec3(from, to, arg1, arg2);

        /// <summary>自动播放：Vector3 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<Vector3> DOCustomVec3(Getter<Vector3> from, Getter<Vector3> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec3(from, to, arg1, arg2);

// ================= Vector4 =================
        /// <summary>自动播放：Vector4 的 Custom Tween。</summary>
        public static SetterOrApply<Vector4> DOCustomVec4(Vector4 from = default, Vector4 to = default, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec4(from, to);

        /// <summary>自动播放：Vector4 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<Vector4> DOCustomVec4<T1, T2>(Getter<T1, Vector4> from, Getter<T2, Vector4> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec4(from, to, arg1, arg2);

        /// <summary>自动播放：Vector4 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<Vector4> DOCustomVec4(Getter<Vector4> from, Getter<Vector4> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomVec4(from, to, arg1, arg2);

// ================= Color =================
        /// <summary>自动播放：Color 的 Custom Tween。</summary>
        public static SetterOrApply<Color> DOCustomColor(Color from = default, Color to = default, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomColor(from, to);

        /// <summary>自动播放：Color 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<Color> DOCustomColor<T1, T2>(Getter<T1, Color> from, Getter<T2, Color> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomColor(from, to, arg1, arg2);

        /// <summary>自动播放：Color 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<Color> DOCustomColor(Getter<Color> from, Getter<Color> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomColor(from, to, arg1, arg2);

// ================= Rect =================
        /// <summary>自动播放：Rect 的 Custom Tween。</summary>
        public static SetterOrApply<Rect> DOCustomRect(Rect from = default, Rect to = default, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomRect(from, to);

        /// <summary>自动播放：Rect 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<Rect> DOCustomRect<T1, T2>(Getter<T1, Rect> from, Getter<T2, Rect> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomRect(from, to, arg1, arg2);

        /// <summary>自动播放：Rect 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<Rect> DOCustomRect(Getter<Rect> from, Getter<Rect> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomRect(from, to, arg1, arg2);

// ================= Quaternion =================
        /// <summary>自动播放：Quaternion 的 Custom Tween。</summary>
        public static SetterOrApply<Quaternion> DOCustomQuat(Quaternion from = default, Quaternion to = default, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomQuat(from, to);

        /// <summary>自动播放：Quaternion 的 Custom Tween（Getter 版，泛型参数）。</summary>
        public static SetterOrApply<Quaternion> DOCustomQuat<T1, T2>(Getter<T1, Quaternion> from, Getter<T2, Quaternion> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomQuat(from, to, arg1, arg2);

        /// <summary>自动播放：Quaternion 的 Custom Tween（Getter 版，object 参数）。</summary>
        public static SetterOrApply<Quaternion> DOCustomQuat(Getter<Quaternion> from, Getter<Quaternion> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomQuat(from, to, arg1, arg2);

#endregion

#region CustomStr

// Add
        /// <summary>自动播放：string 的 Custom Tween（自动插值拼接）。</summary>
        public static SetterBuilder<string> DOCustomStrAdd(string target, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrAdd(target);

        /// <summary>自动播放：string 的 Custom Tween（自动插值拼接，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrAdd<T>(Getter<T, string> target, T arg, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrAdd(target, arg);

        /// <summary>自动播放：string 的 Custom Tween（自动插值拼接，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrAdd(Getter<string> target, object arg = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrAdd(target, arg);

// Sub
        /// <summary>自动播放：string 的 Custom Tween（自动插值递减）。</summary>
        public static SetterBuilder<string> DOCustomStrSub(string target, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSub(target);

        /// <summary>自动播放：string 的 Custom Tween（自动插值递减，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSub<T>(Getter<T, string> target, T arg, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSub(target, arg);

        /// <summary>自动播放：string 的 Custom Tween（自动插值递减，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSub(Getter<string> target, object arg = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSub(target, arg);

// Set: int
        /// <summary>自动播放：string 的 Custom Tween（int → 字符串）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(int from, int to, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to);

        /// <summary>自动播放：string 的 Custom Tween（int → 字符串，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet<T1, T2>(Getter<T1, int> from, Getter<T2, int> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

        /// <summary>自动播放：string 的 Custom Tween（int → 字符串，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(Getter<int> from, Getter<int> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

// Set: long
        /// <summary>自动播放：string 的 Custom Tween（long → 字符串）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(long from, long to, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to);

        /// <summary>自动播放：string 的 Custom Tween（long → 字符串，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSetLong<T1, T2>(Getter<T1, long> from, Getter<T2, long> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

        /// <summary>自动播放：string 的 Custom Tween（long → 字符串，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(Getter<long> from, Getter<long> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

// Set: ulong
        /// <summary>自动播放：string 的 Custom Tween（ulong → 字符串）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(ulong from, ulong to, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to);

        /// <summary>自动播放：string 的 Custom Tween（ulong → 字符串，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet<T1, T2>(Getter<T1, ulong> from, Getter<T2, ulong> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

        /// <summary>自动播放：string 的 Custom Tween（ulong → 字符串，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(Getter<ulong> from, Getter<ulong> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

// Set: float
        /// <summary>自动播放：string 的 Custom Tween（float → 字符串）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(float from, float to, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to);

        /// <summary>自动播放：string 的 Custom Tween（float → 字符串，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet<T1, T2>(Getter<T1, float> from, Getter<T2, float> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

        /// <summary>自动播放：string 的 Custom Tween（float → 字符串，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(Getter<float> from, Getter<float> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

// Set: double
        /// <summary>自动播放：string 的 Custom Tween（double → 字符串）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(double from, double to, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to);

        /// <summary>自动播放：string 的 Custom Tween（double → 字符串，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet<T1, T2>(Getter<T1, double> from, Getter<T2, double> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

        /// <summary>自动播放：string 的 Custom Tween（double → 字符串，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(Getter<double> from, Getter<double> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

// Set: decimal
        /// <summary>自动播放：string 的 Custom Tween（decimal → 字符串）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(decimal from, decimal to, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to);

        /// <summary>自动播放：string 的 Custom Tween（decimal → 字符串，Getter 版，泛型参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet<T1, T2>(Getter<T1, decimal> from, Getter<T2, decimal> to, T1 arg1, T2 arg2, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

        /// <summary>自动播放：string 的 Custom Tween（decimal → 字符串，Getter 版，object 参数）。</summary>
        public static SetterBuilder<string> DOCustomStrSet(Getter<decimal> from, Getter<decimal> to, object arg1 = null, object arg2 = null, float time = 1)
            => Ani.TweenSet(time).PlayTweenLike().CustomStrSet(from, to, arg1, arg2);

#endregion
    }
}