using System;
using UnityEngine;

namespace EasyAniLib
{
#region Ani

    /// <summary>
    /// 更新类型，决定该阶段在哪个调度列表中执行。
    /// </summary>
    public enum UpdateType
    {
        /// <summary>
        /// 在 FixedUpdate 中执行。适合物理相关动画。
        /// </summary>
        Fixed = 1,

        /// <summary>
        /// 在 Update 中执行。最常用的默认类型。
        /// </summary>
        Update = 2,

        /// <summary>
        /// 在 LateUpdate 中执行。适合跟随类、摄像机等需要在 Update 之后执行的动画。
        /// </summary>
        Late = 3,
    }

    /// <summary>
    /// <see cref="Ani"/>的生命周期定义，用于标志着Ani什么时候回收：
    /// </summary>
    public enum Lifetime
    {
        /// <summary>
        /// 用户通过 Stage 静态方法创建的，默认类型，生命周期自己管理。
        /// 虽说是自己管理，但你可以手动在一个Mono脚本的OnDestroy事件中
        /// 添加ani.Dispose()的逻辑，防止资源泄露；或者调用<see cref="Ani.OnGoDestroy"/>
        /// 来自动注册绑定go的一个Dispose的事件。
        /// </summary>
        Owned,

        /// <summary>
        /// 用完即归还给对象池，归还操作对用户来说都是透明、无感知的。
        /// </summary>
        OneShot,

        /// <summary>
        /// 从 go play 和 pooling 衍生出的自动 cache 到 map 的类型，
        /// 长期存在，除非手动 dispose 或设置了绑定的 go 销毁时自动 dispose。
        /// </summary>
        Cache,

        /// <summary>
        /// 全局对象。
        /// </summary>
        Global,

        /// <summary>
        /// 池化对象，自动设置后不能修改，除非手动 DisposePool，即归还对象池。
        /// </summary>
        Pool,

        /// <summary>
        /// Chain 生命周期，只有从 Owned 能转化到 Chain，并且已经是 Chain 不能再次修改。
        /// </summary>
        Chain,
    }

    /// <summary>
    /// Ani 的类型标记，用于记录<b>内部功能性 Ani</b> 的用途。
    /// <para/>
    /// 只能在创建时设置，之后不可更改。用户一般不直接接触这些类型，
    /// 它们由库内部创建（Chain / With / Timer / Carrier 等），用于承载
    /// "等待、回调、延时启动"等非普通动画职责的 Ani。
    /// <para/>
    /// 普通用户创建的动画（Stage / Tween / Group 等）都是 <see cref="Normal"/>。
    /// </summary>
    public enum AniType
    {
        /* Normal: */
        /// <summary>
        /// 普通的 Ani 节点（用户创建的 Stage / Tween / Group 等）。
        /// </summary>
        Normal,

        /* Timer: */
        /// <summary>
        /// 定时器 Ani。由 <see cref="Timer"/> 系列 API 创建，在指定时长或 Until 条件后触发回调。
        /// </summary>
        Timer,

        /* Chain: */
        /// <summary>
        /// Chain 的等待节点。由 <c>Chain(secs)</c> 等内部创建，用于在链中插入"等待若干秒"，
        /// 本质是一个只走时长、不做任何属性修改的 Ani。
        /// </summary>
        WaitNode,

        /// <summary>
        /// 纯回调Ani，可能是 Chain 的回调节点。由 <c>Chain(cb)</c> 等内部创建，跳过 Play、
        /// 在阶段启动时执行回调，用于链中的"事件节点"。
        /// </summary>
        Callback,

        /* With: */
        /// <summary>
        /// With 的回调元素。由 <c>With(cb)</c> 等内部创建，作为伴随元素在指定时机执行回调。
        /// 与 <see cref="Callback"/> 的区别：With 没有 session header，回调参数不是链头。
        /// </summary>
        CallbackElm,

        /* Carrier: */
        /// <summary>
        /// Chain 延时载体。用于实现"延迟固定秒数后启动 Chain 的某个 Ani"：
        /// 自身只走 Delay，Delay 结束时启动目标 Ani。
        /// </summary>
        ChainDelayCarrier,

        /// <summary>
        /// With 延时载体。用于实现"延迟固定秒数后启动 With 的某个元素"：
        /// 自身只走 Delay，Delay 结束时启动目标元素。
        /// </summary>
        WithDelayCarrier,

        /// <summary>
        /// Group 延时载体。用于实现"延迟固定秒数后启动 Group"：
        /// 自身只走 Delay，Delay 结束时启动目标元素。
        /// </summary>
        GroupDelayCarrier,

        /* Container: */
        /// <summary>
        /// 容器 Ani。由 <see cref="Anis.Container"/> 等工厂创建，本质是"空 Ani + With 子元素"。
        /// <para/>
        /// 用于把若干 <see cref="Ctrl"/>（Ani 或 Group）逻辑上"包裹"成一个整体，
        /// 统一 Play / Pause / Dispose，并作为层级树的根（With 支持递归嵌套）。
        /// <para/>
        /// 与 <see cref="Normal"/> 的区别：容器本身不承载任何动画/时长，只负责组织子元素。
        /// </summary>
        Container,
    }

    /// <summary>
    /// 阶段播放类型。
    /// </summary>
    public enum PlayType
    {
        /// <summary>
        /// 持续时间。
        /// </summary>
        Duration,

        /// <summary>
        /// Until 条件。
        /// </summary>
        Until,

        /// <summary>
        /// DefaultUntil。保持这个顺序，这样可以判断 useAnimator。
        /// 默认动画加动态 until：
        /// </summary>
        DefaultUntil,

        /// <summary>
        /// AnimNameUntil。动画名称加动态 until：
        /// </summary>
        AnimNameUntil,

        /// <summary>
        /// 默认动画。
        /// </summary>
        DefaultAni,

        /// <summary>
        /// 指定动画名。即 Animator 编辑器中的片段名：
        /// </summary>
        AnimName,
    }

    /// <summary>
    /// 需要重置的选项。
    /// </summary>
    public enum Option
    {
        /// <summary>
        /// 恢复位置。
        /// </summary>
        RecoverPos,

        /// <summary>
        /// 恢复旋转。
        /// </summary>
        RecoverRotation,

        /// <summary>
        /// 恢复缩放。
        /// </summary>
        RecoverScale,

        /// <summary>
        /// 恢复颜色。
        /// </summary>
        RecoverColor,

        /// <summary>
        /// 恢复Alpha值。
        /// </summary>
        RecoverAlpha,

        /// <summary>
        /// 不恢复位置。
        /// </summary>
        NotRecoverPos,

        /// <summary>
        /// 不恢复旋转。
        /// </summary>
        NotRecoverRotation,

        /// <summary>
        /// 不恢复缩放。
        /// </summary>
        NotRecoverScale,

        /// <summary>
        /// 不恢复颜色。
        /// </summary>
        NotRecoverColor,

        /// <summary>
        /// 不恢复Alpha值。
        /// </summary>
        NotRecoverAlpha,
    }

    /// <summary>
    /// 循环模式。
    /// 决定每一轮循环的播放方向。奇数轮和偶数轮可分别指定是否反向播放。
    /// 例如阶段下标为 0、1、2、3，正向为 0→3，反向为 3→0。
    /// </summary>
    [Serializable]
    public enum LoopType
    {
        /// <summary>
        /// 始终正向播放（0→3）。
        /// 奇数轮正向，偶数轮正向。
        /// </summary>
        Forward,

        /// <summary>
        /// 始终反向播放（3→0）。
        /// 奇数轮反向，偶数轮反向。
        /// </summary>
        Backward,

        /// <summary>
        /// 正向后回放（0→3 后 3→0）。
        /// 奇数轮正向，偶数轮反向。
        /// </summary>
        Rewind,

        /// <summary>
        /// 反向后回放（3→0 后 0→3）。
        /// 奇数轮反向，偶数轮正向。
        /// </summary>
        RewindRev,
    }

    /// <summary>
    /// 是否在设置 Progress 时的重启状态时设置 foreProgress 或 backProgress。
    /// </summary>
    public enum InitMode
    {
        /// <summary>
        /// 只设置一次。
        /// </summary>
        Once,

        /// <summary>
        /// 永久设置。
        /// </summary>
        Set,

        /// <summary>
        /// 不设置。
        /// </summary>
        None,
    }

    /// <summary>
    /// Core 的状态。
    /// </summary>
    public enum CoreState
    {
        /// <summary>
        /// 就绪状态：已创建或已停止，等待 Play 启动。
        /// 该状态可重复出现（Stop 后回到 Ready，可再次 Play）。
        /// </summary>
        Ready,

        /// <summary>
        /// 已调度：已发送到调度列表，等待第一帧执行（预备帧）。
        /// 每次 Play 后短暂出现，随后进入 Delaying / Playing。
        /// </summary>
        First,

        /// <summary>
        /// 延迟中。
        /// <para/>
        /// Play 后会直接进入 Delaying、Playing 或 ReadyToEnd 状态。
        /// </summary>
        Delaying,

        /// <summary>
        /// 播放中。
        /// </summary>
        Playing,

        /// <summary>
        /// 已暂停。
        /// </summary>
        Paused,

        /// <summary>
        /// 已停止。此时不在调度中。
        /// </summary>
        Stopped,

        /// <summary>
        /// 已完成。
        /// <para/>
        /// 处于 Complete 时还需要执行隐藏等收尾操作。
        /// 正常结束则对应 End。
        /// </summary>
        Complete,
    }

    /// <summary>
    /// 暂停类型。
    /// </summary>
    public enum PauseType
    {
        /// <summary>
        /// 无限暂停，直到手动恢复。
        /// </summary>
        Infinite,

        /// <summary>
        /// 暂停指定时长后自动恢复。
        /// </summary>
        Duration,

        /// <summary>
        /// 暂停直到条件满足后恢复。
        /// </summary>
        Until,
    }

    /// <summary>
    /// Stage 的状态。
    /// </summary>
    public enum StageState
    {
        /// <summary>
        /// 准备就绪，等待启动。
        /// <para/>
        /// 这里只有 Ready 而没有 Init，是因为 Stage 只有在大状态（即 Core 状态）下才有意义。
        /// 可以理解为 Core 的 Init 状态对 Stage 来说没有意义，因为此时 Stage 本身没有启动。
        /// 所以 Ready 就代表阶段随时准备好，可以启动，不需要再分未启动的 Init 和刚启动的 Core Ready。
        /// </summary>
        Ready,

        /// <summary>
        /// 正在延迟。
        /// </summary>
        Delaying,

        /// <summary>
        /// 正在播放。
        /// </summary>
        Playing,

        /// <summary>
        /// 已暂停。
        /// </summary>
        Paused,

        /// <summary>
        /// 已停止。
        /// </summary>
        Stopped,

        /// <summary>
        /// 已完成。
        /// </summary>
        Complete,
    }

    /// <summary>
    /// 跳过模式。
    /// </summary>
    public enum SkipMode
    {
        /// <summary>
        /// 取消跳过，正常运行。
        /// </summary>
        None,

        /// <summary>
        /// 只跳过延迟。
        /// </summary>
        Delay,

        /// <summary>
        /// 只跳过播放。
        /// </summary>
        Play,

        /// <summary>
        /// 全部跳过。
        /// </summary>
        Both,
    }

    /// <summary>
    /// 播放时的重启策略。只是标注的是否重新播放，任何选项都会保底播放的。
    /// </summary>
    public enum Restart
    {
        /// <summary>
        /// 总是重放。
        /// </summary>
        Always,

        /// <summary>
        /// 如果是 Delaying & Playing ，那么重放，Paused 时 Resume，其余状态正常播放。
        /// </summary>
        IfActive,

        /// <summary>
        /// 如果是 Paused 状态，那么重放，Active 时跳过，其余状态正常播放。
        /// </summary>
        IfPaused,

        /// <summary>
        /// 即 Active 活跃时跳过，Paused 时 Resume，其余正常播放。
        /// </summary>
        Never,
    }

    /// <summary>
    /// 场景加载后，对当前 Ani 的处理行为。
    /// </summary>
    public enum Behavior
    {
        /// <summary>
        /// 销毁，彻底回收。默认值。
        /// </summary>
        Dispose,

        /// <summary>
        /// 停止，但对象保留，可重新 Play。
        /// </summary>
        Stop,

        /// <summary>
        /// 无限暂停除非调用Play或Resume等等重启
        /// </summary>
        Paused,

        /// <summary>
        /// 什么都不做，继续运行。
        /// </summary>
        None,
    }

    /// <summary>
    /// GameObject 销毁时，对绑定的 Ani 执行的行为。
    /// </summary>
    public enum DestroyOp
    {
        /// <summary>
        /// 什么都不做。
        /// 此时如果 Ani 还访问该 GameObject，属于未定义行为。
        /// </summary>
        None,

        /// <summary>
        /// 释放 Ani，避免继续访问已销毁的宿主。
        /// </summary>
        Dispose,
    }

    /// <summary>
    /// GameObject 启用时，对绑定的 Ani 执行的行为。
    /// </summary>
    public enum EnableOp
    {
        /// <summary>
        /// 什么都不做。默认值。
        /// </summary>
        None,

        /// <summary>
        /// 播放。任何状态下都重放。
        /// </summary>
        PlayRestartAlways,

        /// <summary>
        /// 播放。仅当处于 Playing 状态时重放。如果是暂停状态，那么 Resume。
        /// </summary>
        PlayRestartIfPlaying,

        /// <summary>
        /// 播放。仅当处于 Paused 状态时重放，
        /// </summary>
        PlayRestartIfPaused,

        /// <summary>
        /// 播放。从不重放，正在播放则跳过。
        /// </summary>
        PlayRestartNever,

        /// <summary>
        /// 恢复。仅当处于暂停状态时恢复，其他状态不做处理。
        /// </summary>
        Resume,

        /// <summary>
        /// 直接完成当前 Ani，走到终点。到启用后如果看不到Tween走向最终结果，那么
        /// 可以打开<see cref="Ani.TweenSetCfg"/> 或 <see cref="Ani.Recover(bool)"/> false
        /// 关闭在End时恢复初始状态。
        /// </summary>
        Complete,

        /// <summary>
        /// 倒带当前 Ani，回到起点。
        /// </summary>
        Rewind,
    }

    /// <summary>
    /// GameObject 禁用时，对绑定的 Ani 执行的行为。
    /// </summary>
    public enum DisableOp
    {
        /// <summary>
        /// 什么都不做。默认值。
        /// </summary>
        None,

        /// <summary>
        /// 暂停当前 Ani。
        /// </summary>
        Pause,

        /// <summary>
        /// 释放当前 Ani。
        /// </summary>
        Dispose,

        /// <summary>
        /// 直接完成当前 Ani，走到终点。到启用后如果看不到Tween走向最终结果，那么
        /// 可以打开<see cref="Ani.TweenSetCfg"/> 或 <see cref="Ani.Recover(bool)"/> false
        /// 关闭在End时恢复初始状态。
        /// </summary>
        Complete,

        /// <summary>
        /// 先完成当前 Ani，再释放。
        /// </summary>
        CompleteDispose,

        /// <summary>
        /// 倒带当前 Ani，回到起点。
        /// </summary>
        Rewind,

        /// <summary>
        /// 先倒带回到起点，再释放当前 Ani。
        /// </summary>
        RewindDispose,
    }

    /// <summary>
    /// OneByOne 的构建上下文。
    /// </summary>
    public readonly struct BuilderCtx
    {
        /// <summary>
        /// 当前的 GameObject 。
        /// </summary>
        public readonly GameObject go;

        /// <summary>
        /// 当前下标。
        /// </summary>
        public readonly int index;

        /// <summary>
        /// 构造 BuilderCtx。
        /// </summary>
        /// <param name="go">当前的 GameObject。</param>
        /// <param name="index">当前下标。</param>
        public BuilderCtx(GameObject go, int index)
        {
            this.go = go;
            this.index = index;
        }
    }

    /// <summary>
    /// Stage 引用：可以传下标，也可以传 ID。
    /// </summary>
    public struct StageRef
    {
        internal enum StageRefType
        {
            Bind, // 默认值，当前 Ani 绑定的阶段
            Index, // 下标
            ID, // ID
            Cur, // 当前正在运行的阶段
        }

        internal readonly string id;
        internal readonly int idx;
        internal StageRefType type;

        // 绑定当前阶段使用 default 即可：
        public static StageRef bind => default;

        // 指代当前阶段：
        public static StageRef cur => new() { type = StageRefType.Cur, };

        // 第一个永远是下标0：
        public static StageRef first => new(0);

        // 最后一个用 -1 或 null 即可：
        public static StageRef last => new(-1);

        public StageRef(int idx)
        {
            id = null;
            this.idx = idx;
            type = StageRefType.Index;
        }

        public StageRef(string id)
        {
            this.id = id;
            idx = 0;
            type = StageRefType.ID;
        }

        // 这里可以传下标 int 或 string id，会自动转换为对应的 Ref 类型：
        public static implicit operator StageRef(int idx) => new(idx);

        public static implicit operator StageRef(string id) => new(id);
    }

    /// <summary>
    /// Tween 引用：可以传下标，也可以传 ID。
    /// </summary>
    public readonly struct TweenRef
    {
        internal enum TweenRefType
        {
            Last, // 当前阶段的最后一个 Tween
            Index, // 下标
            ID // ID
        }

        internal readonly string id;
        internal readonly int idx;
        internal readonly TweenRefType type;

        // 一个阶段第一个 Tween：
        public static TweenRef first => new(0);

        // 一个阶段最后一个 Tween，其中 default，-1 和 null 都代表最后一个：
        public static TweenRef last => default;

        public TweenRef(int idx)
        {
            id = null;
            this.idx = idx;
            type = TweenRefType.Index;
        }

        public TweenRef(string id)
        {
            this.id = id;
            idx = 0;
            type = TweenRefType.ID;
        }

        public static implicit operator TweenRef(int idx) => new(idx);

        public static implicit operator TweenRef(string id) => new(id);
    }

    /// <summary>
    /// 一对颜色（start / end），用于 LineRenderer / TrailRenderer 等有“起点色 + 终点色”的组件。
    /// </summary>
    public struct Color2
    {
        /// <summary>起始颜色（对应 LineRenderer.startColor）。</summary>
        public Color ca;

        /// <summary>终点颜色（对应 LineRenderer.endColor）。</summary>
        public Color cb;

        public Color2(Color ca, Color cb)
        {
            this.ca = ca;
            this.cb = cb;
        }

        /// <summary>
        /// 对 +、-、* 进行符号重载：
        /// </summary>
        public static Color2 operator +(Color2 c1, Color2 c2) => new(c1.ca + c2.ca, c1.cb + c2.cb);

        public static Color2 operator -(Color2 c1, Color2 c2) => new(c1.ca - c2.ca, c1.cb - c2.cb);

        public static Color2 operator *(Color2 c1, float f) => new(c1.ca * f, c1.cb * f);
    }

    /// <summary>
    /// 批量操作时的过滤条件，用于指定操作哪些 Ani。
    /// <para/>
    /// 注意：Timer 也是 Ani 的一种（<see cref="Ani.isTimer"/> 为 true），
    /// 且出生即归入 "DefaultTimer" 分组，所以需要显式过滤。
    /// <para/>
    /// 本枚举不限于 <c>PlayAll</c>，将来所有“批量操作”类 API
    /// （PauseAll / StopAll / DisposeAll / 自定义批量遍历等）都可复用。
    /// </summary>
    public enum Filter
    {
        /// <summary>
        /// 普通 Ani 和 Timer 都包含。
        /// </summary>
        All,

        /// <summary>
        /// 只操作普通 Ani，排除 Timer。
        /// <para/>
        /// 这是 <c>PlayAll</c> 等批量 API 的默认行为
        /// </summary>
        Ani,

        /// <summary>
        /// 只操作 Timer，排除普通 Ani。
        /// <para/>
        /// Timer 出生即归入 "DefaultTimer" 分组，
        /// 通常用 <see cref="AniGroup"/> 系列 API 统一管理。
        /// </summary>
        Timer,
    }

#endregion

#region Delegates

    /// <summary>
    /// Getter 委托。用于动态获取值。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    /// <typeparam name="T">委托参数类型。</typeparam>
    public delegate V Getter<T, out V>(AniCtx<T> ctx);

    /// <summary>
    /// RawGetter 委托，即没有 Ani 参数的：
    /// </summary>
    /// <typeparam name="T">委托参数。</typeparam>
    /// <typeparam name="V">返回值。</typeparam>
    public delegate V RawGetter<in T, out V>(T arg);

    /// <summary>
    /// Getter 的 object 参数版：
    /// </summary>
    public delegate V Getter<out V>(AniCtx ctx);

    /// <summary>
    /// Apply 委托。用于手动插值计算。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    /// <typeparam name="T">委托参数。</typeparam>
    /// <param name="ctx">Apply 上下文。</param>
    public delegate void Apply<V, T>(ApplyCtx<V, T> ctx);

    /// <summary>
    /// Apply 的 object 参数版：
    /// </summary>
    public delegate void Apply<V>(ApplyCtx<V> ctx);

    /// <summary>
    /// 标准的 AniAction&lt;T&gt; 委托定义：
    /// </summary>
    public delegate void AniAction<T>(AniCtx<T> ctx);

    /// <summary>
    /// 标准的 AniAction 委托定义：
    /// </summary>
    public delegate void AniAction(AniCtx ctx);
    
    /// <summary>
    /// Ctrl Action 的委托定义：
    /// </summary>
    public delegate void CtrlAction<T>(CtrlCtx<T> ctx);

    /// <summary>
    /// Ctrl Action object 参数版的委托定义：
    /// </summary>
    public delegate void CtrlAction(CtrlCtx ctx);
    
    /// <summary>
    /// 任意主类型的委托定义：
    /// </summary>
    public delegate void TypeAction<T, U>(TypeCtx<T, U> ctx);

    /// <summary>
    /// 任意主类型的委托定义 object 版：
    /// </summary>
    public delegate void TypeAction<T>(TypeCtx<T> ctx);

    /// <summary>
    /// 用于支持 Group 控制指令执行后的回调泛型版：
    /// </summary>
    public delegate void GroupAction<T>(GroupCtx<T> ctx);

    /// <summary>
    /// 用于支持 Group 控制指令执行后的回调：
    /// </summary>
    public delegate void GroupAction(GroupCtx ctx);

    /// <summary>
    /// IndexAction委托带泛型参数版：
    /// </summary> 
    public delegate void IndexAction<T>(IndexCtx<T> ctx);

    /// <summary>
    /// 标准的 IndexAction委托定义：
    /// </summary>
    public delegate void IndexAction(IndexCtx ctx);

    /// <summary>
    /// AniFunc委托带泛型参数，返回一个Ani：
    /// </summary> 
    public delegate Ani AniFunc<T>(AniCtx<T> ctx);

    /// <summary>
    /// 一次性条件委托泛型版：
    /// </summary>
    public delegate bool AniCond<T>(AniCtx<T> ctx);

    /// <summary>
    /// 一次性条件委托：满足时触发一次，之后不再触发。
    /// 用于 Once / Until 事件的过滤。
    /// </summary>
    public delegate bool AniCond(AniCtx ctx);

    /// <summary>
    /// 动态缓动委托（泛型参数版）：接收缓动上下文，返回缓动后的进度值。
    /// <para/>
    /// 与 <see cref="Ease"/> 静态缓动不同，本委托可访问 <see cref="EaseCtx{T}.ani"/>、
    /// 当前进度 <see cref="EaseCtx{T}.t"/>、Tween 下标 <see cref="EaseCtx{T}.tweenIdx"/>
    /// 以及参数 <see cref="EaseCtx{T}.arg"/>，用于编写依赖上下文的动态缓动。
    /// </summary>
    /// <typeparam name="T">委托参数类型。</typeparam>
    /// <param name="cb">缓动上下文，包含 Ani、进度、Tween 下标与参数。</param>
    /// <returns>缓动后的进度值（通常仍映射到 0-1，但不强制）。</returns>
    public delegate float EaseAction<T>(EaseCtx<T> cb);

    /// <summary>
    /// 动态缓动委托（object 参数版）：接收缓动上下文，返回缓动后的进度值。
    /// </summary>
    /// <param name="cb">缓动上下文，包含 Ani、进度、Tween 下标与 object 参数。</param>
    /// <returns>缓动后的进度值（通常仍映射到 0-1，但不强制）。</returns>
    public delegate float EaseAction(EaseCtx cb);

    /// <summary>
    /// 动态缓动的上下文（泛型参数版）。
    /// <para/>
    /// 传入 <see cref="EaseAction{T}"/>，用于在缓动计算中访问 Ani、当前进度、
    /// Tween 下标与额外参数。
    /// </summary>
    /// <typeparam name="T">委托参数类型。</typeparam>
    public readonly struct EaseCtx<T>
    {
        /// <summary>当前正在运行的 Ani（可访问其状态、属性等）。</summary>
        public readonly Ani ani;

        /// <summary>当前进度（0-1），缓动计算的输入。</summary>
        public readonly float t;

        /// <summary>当前 Tween 在所属阶段中的下标，用于区分多 Tween 场景。</summary>
        public readonly int tweenIdx;

        /// <summary>委托参数，原样透传。</summary>
        public readonly T arg;

        /// <summary>
        /// 构造缓动上下文。
        /// </summary>
        /// <param name="ani">当前正在运行的 Ani。</param>
        /// <param name="t">当前进度（0-1）。</param>
        /// <param name="tweenIdx">当前 Tween 下标。</param>
        /// <param name="arg">委托参数。</param>
        public EaseCtx(Ani ani, float t, int tweenIdx, T arg)
        {
            this.ani = ani;
            this.t = t;
            this.tweenIdx = tweenIdx;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 动态缓动的上下文（object 参数版）。
    /// </summary>
    public readonly struct EaseCtx
    {
        /// <summary>当前正在运行的 Ani（可访问其状态、属性等）。</summary>
        public readonly Ani ani;

        /// <summary>当前进度（0-1），缓动计算的输入。</summary>
        public readonly float t;

        /// <summary>当前 Tween 在所属阶段中的下标，用于区分多 Tween 场景。</summary>
        public readonly int tweenIdx;

        /// <summary>委托参数（object），原样透传。</summary>
        public readonly object arg;

        /// <summary>
        /// 构造缓动上下文。
        /// </summary>
        /// <param name="ani">当前正在运行的 Ani。</param>
        /// <param name="t">当前进度（0-1）。</param>
        /// <param name="tweenIdx">当前 Tween 下标。</param>
        /// <param name="arg">委托参数。</param>
        public EaseCtx(Ani ani, float t, int tweenIdx, object arg)
        {
            this.ani = ani;
            this.t = t;
            this.tweenIdx = tweenIdx;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 专用于setter委托的参数：
    /// </summary>
    public readonly struct SetterCtx<V, T>
    {
        /// <summary>
        /// 当前运行阶段的Ani：
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 每次需要插值的值：
        /// </summary>
        public readonly V val;

        /// <summary>
        /// 参数：
        /// </summary>
        public readonly T arg;

        public SetterCtx(Ani ani, V val, T arg)
        {
            this.ani = ani;
            this.val = val;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 专用于setter委托的参数 object 版：
    /// </summary>
    public readonly struct SetterCtx<V>
    {
        public readonly Ani ani;
        public readonly V val;
        public readonly object arg;

        public SetterCtx(Ani ani, V val, object arg)
        {
            this.ani = ani;
            this.val = val;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 同时支持 Setter 和 Apply 的构建器。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    public readonly struct SetterOrApply<V>
    {
        /// <summary>
        /// 绑定的 Ani。
        /// </summary>
        readonly Ani ani;

        internal SetterOrApply(Ani ani) => this.ani = ani;

        /// <summary>
        /// 添加 Setter 回调。Setter 不像 Apply，需要你手动插值，
        /// Setter 只需要把 value set 到你需要的 target 中。
        /// </summary>
        /// <param name="setter">Setter 回调。</param>
        /// <param name="arg">需要传的参数。</param>
        public Ani Setter<T>(Setter<V, T> setter, T arg) =>
            ani.cantCompile ? ani.LogCantCompile(nameof(Setter)) : ani.Setter(SetterCb<V>.From(setter, arg, nameof(Setter)));

        /// <summary>
        /// Setter 的 object 参数版：
        /// </summary>
        public Ani Setter(Setter<V> setter, object arg = null) =>
            ani.cantCompile ? ani.LogCantCompile(nameof(Setter)) : ani.Setter(SetterCb<V>.From(setter, arg, nameof(Setter)));

        /// <summary>
        /// 添加 Apply 回调。Apply 需要你手动插值计算。
        /// </summary>
        /// <param name="apply">Apply 回调。</param>
        /// <param name="arg">需要传的参数。</param>
        public Ani Apply<T>(Apply<V, T> apply, T arg) => ani.cantCompile ? ani.LogCantCompile(nameof(Apply)) :
            ani.Apply(ApplyCb<V>.From(apply, arg, nameof(Apply)));

        /// <summary>
        /// Apply 的 object 参数版：
        /// </summary>
        public Ani Apply(Apply<V> apply, object arg = null) => ani.cantCompile ? ani.LogCantCompile(nameof(Apply)) :
            ani.Apply(ApplyCb<V>.From(apply, arg, nameof(Apply)));
    }

    /// <summary>
    /// Apply 回调的上下文。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    /// <typeparam name="T">委托参数。</typeparam>
    public readonly struct ApplyCtx<V, T>
    {
        /// <summary>
        /// 当前正在运行阶段的 Ani。
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 起始值。
        /// </summary>
        public readonly V from;

        /// <summary>
        /// 目标值。
        /// </summary>
        public readonly V to;

        /// <summary>
        /// 当前的进度 t（0-1）。
        /// </summary>
        public readonly float t;

        /// <summary>
        /// 委托的参数。
        /// </summary>
        public readonly T arg;

        /// <summary>
        /// 构造 Ctx。
        /// </summary>
        /// <param name="ani">当前阶段的 Ani。</param>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        /// <param name="t">当前的进度 t（0-1）。</param>
        /// <param name="arg">委托参数。</param>
        public ApplyCtx(Ani ani, V from, V to, float t, T arg)
        {
            this.ani = ani;
            this.from = from;
            this.to = to;
            this.t = t;
            this.arg = arg;
        }
    }

    /// <summary>
    /// Apply 回调的上下文。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    public readonly struct ApplyCtx<V>
    {
        /// <summary>
        /// 当前正在运行阶段的 Ani。
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 起始值。
        /// </summary>
        public readonly V from;

        /// <summary>
        /// 目标值。
        /// </summary>
        public readonly V to;

        /// <summary>
        /// 当前的进度 t（0-1）。
        /// </summary>
        public readonly float t;

        /// <summary>
        /// 委托的参数。
        /// </summary>
        public readonly object arg;

        /// <summary>
        /// 构造 Ctx。
        /// </summary>
        /// <param name="ani">当前阶段的 Ani。</param>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        /// <param name="t">当前的进度 t（0-1）。</param>
        /// <param name="arg">委托参数。</param>
        public ApplyCtx(Ani ani, V from, V to, float t, object arg)
        {
            this.ani = ani;
            this.from = from;
            this.to = to;
            this.t = t;
            this.arg = arg;
        }
    }

    /// <summary>
    /// Setter 委托。用于将插值结果设置到目标。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    /// <typeparam name="T">参数T。</typeparam>
    public delegate void Setter<V, T>(SetterCtx<V, T> ctx);

    /// <summary>
    /// Setter 的 object 参数版：
    /// </summary>
    public delegate void Setter<V>(SetterCtx<V> ctx);

    /// <summary>
    /// Custom Lite 的 Apply 委托。
    /// </summary>
    /// <param name="ctx">Apply 上下文。</param>
    public delegate void LiteApply<T>(LiteCtx<T> ctx);

    /// <summary>
    /// Custom Lite 的 Apply 委托。
    /// </summary>
    /// <param name="ctx">Apply 上下文。</param>
    public delegate void LiteApply(LiteCtx ctx);

    /// <summary>
    /// Custom Lite 的 Apply 回调上下文。
    /// </summary>
    public readonly struct LiteCtx<T>
    {
        /// <summary>
        /// 当前 ani 是？
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 当前的进度 t（0-1）。
        /// </summary>
        public readonly float t;

        /// <summary>
        /// begin 表示当前是否是阶段每轮的第一帧。
        /// </summary>
        public readonly bool begin;

        /// <summary>
        /// swap 表示是否需要交换 from 和 to 以实现 Cycle Mode 的功能。
        /// </summary>
        public readonly bool swap;

        /// <summary>
        /// 委托的参数是？
        /// </summary>
        public readonly T arg;

        /// <summary>
        /// 构造 Ctx。
        /// </summary>
        /// <param name="ani">当前 Ani。</param>
        /// <param name="t">当前的进度 t（0-1）。</param>
        /// <param name="begin">是否是阶段每轮的第一帧。</param>
        /// <param name="swap">是否需要交换 from 和 to。</param>
        /// <param name="arg">委托参数。</param>
        public LiteCtx(Ani ani, float t, bool begin, bool swap, T arg)
        {
            this.ani = ani;
            this.t = t;
            this.begin = begin;
            this.swap = swap;
            this.arg = arg;
        }
    }

    /// <summary>
    /// Custom Lite 的 Apply 回调上下文。
    /// </summary>
    public readonly struct LiteCtx
    {
        /// <summary>
        /// 当前 ani 是？
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 当前的进度 t（0-1）。
        /// </summary>
        public readonly float t;

        /// <summary>
        /// begin 表示当前是否是阶段每轮的第一帧。
        /// </summary>
        public readonly bool begin;

        /// <summary>
        /// swap 表示是否需要交换 from 和 to 以实现 Cycle Mode 的功能。
        /// </summary>
        public readonly bool swap;

        /// <summary>
        /// 委托的参数是？
        /// </summary>
        public readonly object arg;

        /// <summary>
        /// 构造 Ctx。
        /// </summary>
        /// <param name="ani">当前 Ani。</param>
        /// <param name="t">当前的进度 t（0-1）。</param>
        /// <param name="begin">是否是阶段每轮的第一帧。</param>
        /// <param name="swap">是否需要交换 from 和 to。</param>
        /// <param name="arg">委托参数。</param>
        public LiteCtx(Ani ani, float t, bool begin, bool swap, object arg)
        {
            this.ani = ani;
            this.t = t;
            this.begin = begin;
            this.swap = swap;
            this.arg = arg;
        }
    }

    /// <summary>
    /// AniCtx 定义，用于委托传参，包含一个 Ani 结构和一个参数 arg：
    /// </summary>
    public readonly struct AniCtx
    {
        public readonly Ani ani;
        public readonly object arg;

        public AniCtx(Ani ani, object arg)
        {
            this.ani = ani;
            this.arg = arg;
        }
    }

    /// <summary>
    /// CtrlCtx定义，用于委托传参，包含一个 Ctrl 结构和一个参数 arg：
    /// </summary>
    public readonly struct CtrlCtx
    {
        public readonly Ctrl ctrl;
        public readonly object arg;

        public CtrlCtx(Ctrl ctrl, object arg)
        {
            this.ctrl = ctrl;
            this.arg = arg;
        }
    }

    /// <summary>
    ///  AniCtx&lt;T&gt;定义，用于委托传参，包含一个Ani结构和一个参数arg：
    /// </summary>
    public readonly struct AniCtx<T>
    {
        public readonly Ani ani;
        public readonly T arg;

        public AniCtx(Ani ani, T arg)
        {
            this.ani = ani;
            this.arg = arg;
        }
    }

    /// <summary>
    ///  CtrlCtx&lt;T&gt;定义，用于委托传参，包含一个Ani结构和一个参数arg：
    /// </summary>
    public readonly struct CtrlCtx<T>
    {
        public readonly Ctrl ctrl;
        public readonly T arg;

        public CtrlCtx(Ctrl ctrl, T arg)
        {
            this.ctrl = ctrl;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 可以指定任意主类型的上下文：
    /// </summary>
    /// <typeparam name="T">需要指定的类型。</typeparam>
    /// <typeparam name="U">委托参数。</typeparam>
    public readonly struct TypeCtx<T, U>
    {
        public readonly Ani ani;
        public readonly T type;
        public readonly U arg;

        public TypeCtx(Ani ani, T type, U arg)
        {
            this.ani = ani;
            this.type = type;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 可以指定任意主类型的上下文的 object 版：
    /// </summary>
    /// <typeparam name="T">需要指定的类型。</typeparam>
    public readonly struct TypeCtx<T>
    {
        public readonly Ani ani;
        public readonly T type;
        public readonly object arg;

        public TypeCtx(Ani ani, T type, object arg)
        {
            this.ani = ani;
            this.type = type;
            this.arg = arg;
        }
    }

    /// <summary>
    /// GroupCtx 定义，用于委托传参，包含一个Group结构和一个参数arg：
    /// </summary>
    public readonly struct GroupCtx
    {
        public readonly Group group;
        public readonly object arg;

        public GroupCtx(Group group, object arg)
        {
            this.group = group;
            this.arg = arg;
        }
    }

    /// <summary>
    ///  GroupCtx&lt;T&gt;定义，用于委托传参，包含一个Group结构和一个参数arg：
    /// </summary>
    public readonly struct GroupCtx<T>
    {
        public readonly Group group;
        public readonly T arg;

        public GroupCtx(Group group, T arg)
        {
            this.group = group;
            this.arg = arg;
        }
    }

    /// <summary>
    /// IndexCtx&lt;T&gt;定义，用于委托传参，包含一个Ani结构、下标和一个参数T arg：
    /// </summary>
    public readonly struct IndexCtx<T>
    {
        public readonly Ani ani;
        public readonly int index;
        public readonly T arg;

        public IndexCtx(Ani ani, int index, T arg)
        {
            this.ani = ani;
            this.index = index;
            this.arg = arg;
        }
    }

    /// <summary>
    /// 用于<see cref="IndexCtx"/>函数闭包参数：
    /// </summary>
    public readonly struct IndexCtx
    {
        public readonly Ani ani;

        // 对应上下文的下标：
        public readonly int index;
        public readonly object arg;

        public IndexCtx(Ani ani, int index, object arg)
        {
            this.ani = ani;
            this.index = index;
            this.arg = arg;
        }
    }

    /// <summary>
    /// Custom 的 Apply 构建器。用于对 from/to 进行手动插值计算。
    /// </summary>
    /// <typeparam name="T">目标类型。</typeparam>
    /// <typeparam name="V">值类型。</typeparam>
    public readonly struct ApplyBuilder<T, V>
    {
        readonly Ani ani;

        /// <summary>
        /// 添加 Apply 回调。所谓 Apply 是需要你对 from/to 进行手动插值计算的，而 Setter 不需要。
        /// </summary>
        /// <param name="apply">Apply 回调。</param>
        public Ani Apply(TargetApply<T, V> apply) => ani.cantCompile ? ani : ani.AddApply(apply);

        internal ApplyBuilder(Ani ani)
        {
            this.ani = ani;
        }
    }

    /// <summary>
    /// Getter 委托。用于动态获取 Custom 的 from/to 值。
    /// </summary>
    /// <typeparam name="T">目标类型。</typeparam>
    /// <typeparam name="V">值类型。</typeparam>
    /// <param name="ctx">Getter 上下文。</param>
    public delegate V TargetGetter<T, out V>(AniCtx<T> ctx);

    /// <summary>
    /// Apply 委托。用于对 有Target T 泛型的 from/to 进行手动插值计算。
    /// </summary>
    /// <typeparam name="T">目标类型。</typeparam>
    /// <typeparam name="V">值类型。</typeparam>
    /// <param name="ctx">Apply 上下文。</param>
    public delegate void TargetApply<T, V>(TargetCtx<T, V> ctx);

    /// <summary>
    /// Apply 回调的上下文。
    /// </summary>
    /// <typeparam name="T">目标类型。</typeparam>
    /// <typeparam name="V">值类型。</typeparam>
    public readonly struct TargetCtx<T, V>
    {
        /// <summary>
        /// 当前的 Ani 对象。
        /// </summary>
        public readonly Ani ani;

        /// <summary>
        /// 目标对象。
        /// </summary>
        public readonly T target;

        /// <summary>
        /// 起始值。
        /// </summary>
        public readonly V from;

        /// <summary>
        /// 目标值。
        /// </summary>
        public readonly V to;

        /// <summary>
        /// 当前的进度 t（0-1）。
        /// </summary>
        public readonly float t;

        public TargetCtx(Ani ani, T target, V from, V to, float t)
        {
            this.ani = ani;
            this.target = target;
            this.from = from;
            this.to = to;
            this.t = t;
        }
    }

    /// <summary>
    /// 只支持 Setter 的构建器。
    /// </summary>
    /// <typeparam name="V">值类型。</typeparam>
    public readonly struct SetterBuilder<V>
    {
        /// <summary>
        /// 绑定的 Ani。
        /// </summary>
        readonly Ani ani;

        /// <summary>
        /// 添加 Setter 回调。
        /// </summary>
        /// <param name="setter">Setter 回调。</param>
        /// <param name="arg">回调的参数。</param>
        public Ani Setter<T>(Setter<V, T> setter, T arg) =>
            ani.cantCompile ? ani.LogCantCompile(nameof(Setter)) : ani.Setter(SetterCb<V>.From(setter, arg, nameof(Setter)));

        /// <summary>
        /// Setter 的 object 参数版：
        /// </summary>
        public Ani Setter(Setter<V> setter, object arg = null) =>
            ani.cantCompile ? ani.LogCantCompile(nameof(Setter)) : ani.Setter(SetterCb<V>.From(setter, arg, nameof(Setter)));

        internal SetterBuilder(Ani ani) => this.ani = ani;
    }

#endregion

#region Tween

    public enum TweenType
    {
        // 保证类型不要乱动，因为需要和TweenKindType对应：
        /* Normal: */
        Move,
        Scale,
        Rotate,
        RotateEuler,
        Color,
        Alpha, // 目前只有CanvasGroup

        /* Text: */
        TextAdd,
        TextSub,
        TextSetInt,
        TextSetLong,
        TextSetULong,
        TextSetFloat,
        TextSetDouble,
        TextSetDecimal,

        // 必须要保证custom的放到最后，因为CfgTween需要对应：
        // 而不使用以下类型：
        /* Custom: */
        Custom,
        CustomLite,

        /* CustomType: */
        CustomByte,
        CustomSByte,
        CustomChar,
        CustomShort,
        CustomUShort,
        CustomInt,
        CustomUInt,
        CustomLong,
        CustomULong,
        CustomFloat,
        CustomDouble,
        CustomDecimal,

        // 复合自定义类型：
        /* CustomType-Compound: */
        CustomVec2,
        CustomVec3,
        CustomVec4,
        CustomColor,
        CustomQuat,
        CustomRect,

        // 这里没有set，因为set直接用int版就行：
        /* String: */
        CustomStrAdd,
        CustomStrSub,

        // str set，和text set共用data结构：
        CustomStrSetInt,
        CustomStrSetLong,
        CustomStrSetULong,
        CustomStrSetFloat,
        CustomStrSetDouble,
        CustomStrSetDecimal,
    }

    /// <summary>
    /// Alpha 目标类型。目前只有 CanvasGroup。
    /// </summary>
    public enum AlphaTarget
    {
        /// <summary>
        /// CanvasGroup 组件。
        /// </summary>
        CanvasGroup,
    }

    /// <summary>
    /// 选择改动颜色目标的组件类型。
    /// </summary>
    public enum ColorTarget
    {
        /// <summary>
        /// 自动查找Color Tween所需的组件，如果找不到则报错。
        /// 这是默认值。
        /// </summary>
        Auto,

        /// <summary>
        /// Image 组件。
        /// </summary>
        Image,

        /// <summary>
        /// SpriteRenderer 组件。
        /// </summary>
        Sprite,

        /// <summary>
        /// Light 组件。
        /// </summary>
        Light,

        /// <summary>
        /// Camera 组件。
        /// </summary>
        Camera,

        /// <summary>
        /// Shadow 组件。
        /// </summary>
        Shadow,

        /// <summary>
        /// TextMesh 组件。
        /// </summary>
        TextMesh,

        /// <summary>
        /// 特定的材质类，需要单独指定对象。
        /// 保证这个类型一定在最后一个，因为 Color Drawer 需要以它为末尾。
        /// </summary>
        Material,

        /// <summary>
        /// 抽象基类，所有继承自它的组件都使用这个目标。
        /// </summary>
        Graphic,
    }

    /// <summary>
    /// 文本方向。
    /// </summary>
    public enum TextDir
    {
        /// <summary>
        /// 正向。
        /// </summary>
        Forward,

        /// <summary>
        /// 反向。
        /// </summary>
        Backward,
    }

    /// <summary>
    /// 坐标系类型。
    /// </summary>
    public enum SpaceType
    {
        /// <summary>
        /// 世界空间。
        /// </summary>
        World,

        /// <summary>
        /// 局部空间。
        /// </summary>
        Self,
    }

    /// <summary>
    /// 文本对象目标。目前支持传统的 Text 和 TMP。
    /// </summary>
    public enum TextTarget
    {
        /// <summary>
        /// 传统 Text。
        /// </summary>
        Text,

        /// <summary>
        /// TMP_Text。
        /// </summary>
        TMP,
    }

    /// <summary>
    /// Quat Snap 的类型。
    /// </summary>
    public enum QuatSnap
    {
        /// <summary>
        /// 这个版本纯用 Vec3 转换的，理论上性能最好，
        /// 但可能在某些时候有万向锁问题。
        /// </summary>
        Vec3,

        /// <summary>
        /// 传统的欧拉角版本。
        /// </summary>
        Euler,

        /// <summary>
        /// 这个是先转成 Axis + Angle 的模式，对角度 Snap，
        /// 再转成 Quaternion。
        /// </summary>
        Angle,
    }

    /*
     * 以下为对照表格，括号内Ease（奇偶）和Tween（奇偶）是否反转：
     *              Ease(奇/偶)           Tween(奇/偶)
     *  Restart        f/f                     f/f
     *  Increase       f/f                     f/f
     *  Yoyo           f/f                     f/t
     *  YoyoRev        f/f                     t/f
     *  YoyoBoth       f/f                     t/t
     *  Rewind         f/t                     f/f
     *  Mirror         f/t                     f/t
     *  CrossRev       f/t                     t/f
     *  CrossMirror    f/t                     t/t
     *  RewindRev      t/f                     f/f
     *  CrossYoyo      t/f                     f/t
     *  MirrorRev      t/f                     t/f
     *  MirrorYoyo     t/f                     t/t
     *  RewindBoth     t/t                     f/f
     *  RewindMirror   t/t                     f/t
     *  MirrorRewind   t/t                     t/f
     *  MirrorBoth     t/t                     t/t
     */
    // 下面每个enum的作用可以参照上面的真值表：
    /// <summary>
    /// 循环模式。
    /// 用于控制多轮循环时，奇数轮和偶数轮的 Ease 与 Tween 是否反向。
    /// 所谓 Ease 反向，是指缓动曲线被翻转，即把 t 映射为 1 - t。
    /// 所谓 Tween 反向，是指交换 from 和 to。
    /// </summary>
    public enum CycleMode
    {
        /// <summary>
        /// 默认模式。每一轮都完全重新开始，不反转 Ease，也不反转 Tween。
        /// </summary>
        Restart,

        /// <summary>
        /// 增量模式。基本行为与 Restart 类似，但语义上强调连续累积。
        /// </summary>
        Increase,

        /// <summary>
        /// 悠悠模式。偶数轮反转 Tween，即交换 from 和 to。
        /// 注意yoyo是在偶数轮把 from to 交换，这和在偶数轮把 t 换成 1-t
        /// 的 Rewind 基本上一个效果，但在某些情况下不同：
        /// </summary>
        Yoyo,

        /// <summary>
        /// 倒带模式。偶数轮反转 Ease，即把 t 映射为 1 - t。
        /// </summary>
        Rewind,

        /// <summary>
        /// 镜像模式。偶数轮同时反转 Ease 和 Tween。
        /// </summary>
        Mirror,

        /// <summary>
        /// 反向悠悠模式。奇数轮反转 Tween，偶数轮不反转。
        /// </summary>
        YoyoRev,

        /// <summary>
        /// 反向倒带模式。奇数轮反转 Ease，偶数轮不反转。
        /// </summary>
        RewindRev,

        /// <summary>
        /// 反向镜像模式。奇数轮同时反转 Ease 和 Tween，偶数轮不反转。
        /// </summary>
        MirrorRev,

        // 新增的9种：
        /// <summary>
        /// 双向悠悠模式。奇数轮和偶数轮都反转 Tween。
        /// </summary>
        YoyoBoth,

        /// <summary>
        /// 交叉倒带模式。奇数轮反转 Ease，偶数轮反转 Tween。
        /// </summary>
        CrossRev,

        /// <summary>
        /// 交叉镜像模式。奇数轮反转 Ease，偶数轮同时反转 Ease 和 Tween。
        /// </summary>
        CrossMirror,

        /// <summary>
        /// 交叉悠悠模式。奇数轮反转 Ease，偶数轮反转 Tween。
        /// </summary>
        CrossYoyo,

        /// <summary>
        /// 镜像悠悠模式。奇数轮同时反转 Ease 和 Tween，偶数轮反转 Tween。
        /// </summary>
        MirrorYoyo,

        /// <summary>
        /// 双向倒带模式。奇数轮和偶数轮都反转 Ease。
        /// </summary>
        RewindBoth,

        /// <summary>
        /// 倒带镜像模式。奇数轮和偶数轮都反转 Ease，偶数轮额外反转 Tween。
        /// </summary>
        RewindMirror,

        /// <summary>
        /// 镜像倒带模式。奇数轮和偶数轮都反转 Tween，奇数轮额外反转 Ease。
        /// </summary>
        MirrorRewind,

        /// <summary>
        /// 全镜像模式。奇数轮和偶数轮都同时反转 Ease 和 Tween。
        /// </summary>
        MirrorBoth,
    }

#endregion

#region With

    /// <summary>
    /// With 元素的配置结构体。封装 Ani、相对进度或延迟秒数、是否为延迟。
    /// </summary>
    public struct Mate
    {
        internal Ctrl ctrl;
        internal float relativeOrDelay;
        internal bool delay;

        /// <summary>
        /// 隐式转换：Ani → Mate，使用默认的 End 时机。
        /// </summary>
        public static implicit operator Mate(Ctrl ctrl) => (ctrl, Point.End);

        /// <summary>
        /// 隐式转换：(Ani, float) → Mate，指定相对进度。
        /// </summary>
        public static implicit operator Mate((Ctrl ctrl, float relative) tuple) => new()
        {
            ctrl = tuple.ctrl,
            relativeOrDelay = tuple.relative
        };

        /// <summary>
        /// 隐式转换：(Ani, Secs) → Mate，指定延迟秒数。
        /// </summary>
        public static implicit operator Mate((Ctrl ctrl, Secs delay) tuple) => new()
        {
            ctrl = tuple.ctrl,
            relativeOrDelay = tuple.delay,
            delay = true,
        };

        /// <summary>
        /// 从泛型委托构造，时机为 OnEnd 启动：
        /// </summary>
        public static Mate From<T>(AniAction<T> cb, T arg) => From(cb, arg, Point.End);

        /// <summary>
        /// 从泛型委托构造，可以指定 relative：
        /// </summary>
        public static Mate From<T>(AniAction<T> cb, T arg, float relative)
        {
            return new()
            {
                ctrl = Ani.GetCallbackElm(Cb.From(cb, arg, nameof(From))),
                relativeOrDelay = relative
            };
        }

        /// <summary>
        /// 从泛型委托构造，可以指定 secs：
        /// </summary>
        public static Mate From<T>(AniAction<T> cb, T arg, Secs after)
        {
            return new()
            {
                ctrl = Ani.GetCallbackElm(Cb.From(cb, arg, nameof(From))),
                relativeOrDelay = after,
                delay = true,
            };
        }

        /// <summary>
        /// 隐式转换：AniAction → Mate。
        /// 注意这里的 set node type 为 false，因为 With 系列没有 session header。
        /// </summary>
        public static implicit operator Mate(AniAction cb) => (cb, Point.End);

        /// <summary>
        /// 隐式转换：(AniAction, float) → Mate，指定相对进度。
        /// </summary>
        public static implicit operator Mate((AniAction cb, float relative) tuple) => new()
        {
            ctrl = Ani.GetCallbackElm(Cb.From(tuple.cb, null, nameof(Mate))),
            relativeOrDelay = tuple.relative
        };

        /// <summary>
        /// 隐式转换：(AniAction, Secs) → Mate，指定延迟秒数。
        /// </summary>
        public static implicit operator Mate((AniAction cb, Secs after) tuple) => new()
        {
            ctrl = Ani.GetCallbackElm(Cb.From(tuple.cb, null, nameof(Mate))),
            relativeOrDelay = tuple.after,
            delay = true,
        };

        /// <summary>
        /// 隐式转换：(AniAction, object) → Mate，带参数，使用默认的 End 时机。
        /// </summary>
        public static implicit operator Mate((AniAction cb, object arg) tuple) => (tuple.cb, tuple.arg, Point.End);

        /// <summary>
        /// 隐式转换：(AniAction, float, object) → Mate，带参数，指定相对进度。
        /// </summary>
        public static implicit operator Mate((AniAction cb, object arg, float relative) tuple) => new()
        {
            ctrl = Ani.GetCallbackElm(Cb.From(tuple.cb, tuple.arg, nameof(Mate))),
            relativeOrDelay = tuple.relative
        };

        /// <summary>
        /// 隐式转换：(AniAction, Secs, object) → Mate，带参数，指定延迟秒数。
        /// </summary>
        public static implicit operator Mate((AniAction cb, object arg, Secs after) tuple) => new()
        {
            ctrl = Ani.GetCallbackElm(Cb.From(tuple.cb, tuple.arg, nameof(Mate))),
            relativeOrDelay = tuple.after,
            delay = true,
        };
    }

#endregion

#region Chain

    /// <summary>
    /// 用于 Chain 的 Timing 选择。特殊值只有下面两个合法。
    /// </summary>
    public static class Point
    {
        /// <summary>
        /// 上一个节点启动时。
        /// </summary>
        public const float Start = -1;

        /// <summary>
        /// 上一个节点 OnEnd 时。
        /// </summary>
        public const float End = 2;
    }

    /// <summary>
    /// Chain的启动类型时？
    /// </summary>
    public enum StartType
    {
        // 这个Delay在Header启动时首先启动：
        Delay, // 绝对值秒
        Start, // 同步启动
        Progress, // 百分比，[0,1]的值
        End, // 顺序，即末尾执行
    }

    /// <summary>
    /// 在播放时或未播放时整个Chain的状态是，只用于Session Header
    /// （需要先运行才有Session Header），其余情况都是返回都都是
    /// <see cref="ChainState.Unstarted"/>
    /// </summary>
    public enum ChainState
    {
        /// <summary>
        /// 链未启动时，对于播放结束后无效知道是Stop还是Complete，只有
        /// 统一的Unstarted：
        /// </summary>
        Unstarted,

        /// <summary>
        /// 正在运行中：
        /// </summary>
        Playing,

        /// <summary>
        /// 整条处于链暂状态：
        /// </summary>
        Paused,
    }

    /// <summary>
    /// 表示秒数的只读结构体。
    /// </summary>
    public readonly struct Secs
    {
        /// <summary>
        /// 秒数值。
        /// </summary>
        public readonly float val;

        /// <summary>
        /// 构造 Secs。
        /// </summary>
        /// <param name="after">秒数。</param>
        public Secs(float after) => val = after;

        /// <summary>
        /// 隐式转换到 float：
        /// </summary>
        public static implicit operator float(Secs secs) => secs.val;
    }

    /// <summary>
    /// 提供创建 <see cref="Secs"/> 的扩展方法。
    /// </summary>
    public static partial class EasyAni
    {
        /// <summary>
        /// 将 double 秒数转换为 <see cref="Secs"/>。
        /// </summary>
        public static Secs s(this double v) => new((float)v);

        /// <summary>
        /// 将 float 秒数转换为 <see cref="Secs"/>。
        /// </summary>
        public static Secs s(this float v) => new(v);

        /// <summary>
        /// 将 int 秒数转换为 <see cref="Secs"/>。
        /// </summary>
        public static Secs s(this int v) => new(v);

        /// <summary>
        /// 将 double 毫秒数转换为 <see cref="Secs"/>。
        /// </summary>
        public static Secs ms(this double v) => new((float)v / 1000f);

        /// <summary>
        /// 将 float 毫秒数转换为 <see cref="Secs"/>。
        /// </summary>
        public static Secs ms(this float v) => new(v / 1000f);

        /// <summary>
        /// 将 int 毫秒数转换为 <see cref="Secs"/>。
        /// </summary>
        public static Secs ms(this int v) => new(v / 1000f);
    }

    /// <summary>
    /// Chain 节点的配置结构体。封装 Ani、相对进度或延迟秒数、是否为延迟。
    /// </summary>
    public struct Node
    {
        internal Ani val;
        internal float relativeOrDelay;
        internal bool delay;

        /// <summary>
        /// 隐式转换：Ani → Node，使用默认的 End 时机。
        /// </summary>
        public static implicit operator Node(Ani ani) => (ani, Point.End);

        /// <summary>
        /// 隐式转换：(Ani, float) → Node，指定相对进度或指定启动点为 Start 或 End。
        /// </summary>
        public static implicit operator Node((Ani ani, float relative) tuple) => new()
        {
            val = tuple.ani,
            relativeOrDelay = tuple.relative
        };

        /// <summary>
        /// 隐式转换：(Ani, Secs) → Node，指定延迟秒数。
        /// </summary>
        public static implicit operator Node((Ani ani, Secs delay) tuple) => new()
        {
            val = tuple.ani,
            relativeOrDelay = tuple.delay,
            delay = true,
        };

        /// <summary>
        /// 隐式转换：float → Node（间隔）。
        /// 通过检查这里和调用 Create Node，在构造上就和原始的 Chain API 保持一致了。
        /// </summary>
        public static implicit operator Node(float wait) => (wait, Point.End);

        /// <summary>
        /// 隐式转换：(float, float) → Node（间隔 + 相对进度）。
        /// </summary>
        public static implicit operator Node((float wait, float relative) tuple)
        {
            Ani.CheckNodeWaitStatic(tuple.wait);

            return new Node
            {
                val = Ani.GetWaitNode(tuple.wait),
                relativeOrDelay = tuple.relative
            };
        }

        /// <summary>
        /// 隐式转换：(float, Secs) → Node（间隔 + 绝对秒数）。
        /// </summary>
        public static implicit operator Node((float wait, Secs after) tuple)
        {
            Ani.CheckNodeWaitStatic(tuple.wait);

            return new Node
            {
                val = Ani.GetWaitNode(tuple.wait),
                relativeOrDelay = tuple.after,
                delay = true,
            };
        }

        /// <summary>
        /// 从泛型委托构造 Node，启动时机和 OnEnd：
        /// </summary>
        public static Node From<T>(AniAction<T> cb, T arg) => From(cb, arg, Point.End);

        /// <summary>
        /// 从泛型委托构造 Node，指定启动时机 relative：
        /// </summary>
        public static Node From<T>(AniAction<T> cb, T arg, float relative) => new()
        {
            val = Ani.GetCallbackNode(Cb.From(cb, arg, nameof(From))),
            relativeOrDelay = relative
        };

        /// <summary>
        /// 从泛型委托构造 Node，指定启动时机 secs：
        /// </summary>
        public static Node From<T>(AniAction<T> cb, T arg, Secs after) => new()
        {
            val = Ani.GetCallbackNode(Cb.From(cb, arg, nameof(From))),
            relativeOrDelay = after,
            delay = true,
        };

        /// <summary>
        /// 隐式转换：AniAction → Node。
        /// </summary>
        public static implicit operator Node(AniAction cb) => (cb, Point.End);

        /// <summary>
        /// 隐式转换：(AniAction, float) → Node，指定相对进度。
        /// </summary>
        public static implicit operator Node((AniAction cb, float relative) tuple) => new()
        {
            val = Ani.GetCallbackNode(Cb.From(tuple.cb, null, nameof(Node))),
            relativeOrDelay = tuple.relative
        };

        /// <summary>
        /// 隐式转换：(AniAction, Secs) → Node，指定延迟秒数。
        /// </summary>
        public static implicit operator Node((AniAction cb, Secs after) tuple) => new()
        {
            val = Ani.GetCallbackNode(Cb.From(tuple.cb, null, nameof(Node))),
            relativeOrDelay = tuple.after,
            delay = true,
        };

        /// <summary>
        /// 隐式转换：(AniAction, object) → Node，带参数，使用默认的 End 时机。
        /// </summary>
        public static implicit operator Node((AniAction cb, object arg) tuple) => (tuple.cb, Point.End, tuple.arg);

        /// <summary>
        /// 隐式转换：(AniAction, float, object) → Node，带参数，指定相对进度。
        /// </summary>
        public static implicit operator Node((AniAction cb, float relative, object arg) triple) => new()
        {
            val = Ani.GetCallbackNode(Cb.From(triple.cb, triple.arg, nameof(Node))),
            relativeOrDelay = triple.relative
        };

        /// <summary>
        /// 隐式转换：(AniAction, Secs, object) → Node，带参数，指定延迟秒数。
        /// </summary>
        public static implicit operator Node((AniAction cb, Secs after, object arg) triple) => new()
        {
            val = Ani.GetCallbackNode(Cb.From(triple.cb, triple.arg, nameof(Node))),
            relativeOrDelay = triple.after,
            delay = true,
        };
    }

#endregion

#region Group

    /// <summary>
    /// Group 的状态。
    /// <para/>
    /// <b>状态维护完全由指令调用驱动</b>，不跟踪每个成员的状态：
    /// <see cref="PlayCtrl"/> 把状态切到 <see cref="Playing"/>，
    /// <see cref="PauseCtrl"/> 切到 <see cref="Paused"/>，
    /// <see cref="StopCtrl"/> 切到 <see cref="Stopped"/>，
    /// <see cref="CompleteCtrl"/> 切到 <see cref="Complete"/>。
    /// <para/>
    /// 也就是说，<c>GroupState</c> 是“对 Group 最后一次指令的结果”，
    /// 不是“成员状态的汇总”。如果成员被单独控制（比如某个 Ani 自己被 Stop），
    /// Group 的状态不会自动变化，除非再次对 Group 下指令。
    /// </summary>
    public enum GroupState
    {
        /// <summary>就绪：Group 已创建，尚未收到 Play 指令。</summary>
        Ready,

        /// <summary>延迟中：Group 收到 Play 指令，但还在 Delay 阶段，尚未真正开始播放。</summary>
        Delaying,

        /// <summary>播放中：Group 收到 Play 指令，成员正在播放。</summary>
        Playing,

        /// <summary>暂停中：Group 收到 Pause 指令，成员被暂停。</summary>
        Paused,

        /// <summary>已停止：Group 收到 Stop 指令，成员被停止（不触发 Complete）。</summary>
        Stopped,

        /// <summary>已完成：Group 收到 Complete 指令，成员被直接推到终点（触发 Complete/End）。</summary>
        Complete,
    }

#endregion

#region MonoScripts

    // 专供于mono脚本使用的通用设置：
    [Serializable]
    public class MonoAdvanced
    {
        // 这里默认是try play，就是没有播放时播放，已经播放或暂停就跳过或重启：
        [Tooltip("当 go / EventsListener enable时操作是？")]
        public EnableOp enableOp;

        // Disable时直接暂停：
        [Tooltip("当 go / EventsListener disable时操作是？")]
        public DisableOp disableOp;

        // destroy了自动Dispose：
        [Tooltip("当 go / EventsListener destroy时操作是？")]
        public DestroyOp destroyOp;
    }

#endregion
}