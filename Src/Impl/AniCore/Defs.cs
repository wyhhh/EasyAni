using System;
using System.Collections.Generic;
using EasyAniLib;
using UnityEngine;
using UnityEngine.UI;
#if EASYANI_TMP
using TMPro;
#endif

partial class AniCore
{
#region Cold Defs

    // 用于存放不常用的数据的：
    internal sealed class Cold
    {
        // 这是在播放时需要set的属性：
        internal BuilderCheck builderCheck;
        internal ColdState coldState;
        // new Cold时为默认值：
        internal CompoData compos;
        internal ColdConfig config;

        internal IdConfig idConfig = new(0);
        internal InitState initState = new(0);

        internal SetTransform setTransform;
        internal PoolMgrData poolMgrData;
        internal LifetimeData lifeTimeData;


        /* ---------------------Chain数据-------------------------- */
        // 这里还需要一个Chain的LoopData，结构和逻辑和loopData一样：
        // 当然真正用的只有上面的字段，下面四个字段都没用，不过也就4个bool而已
        // 没必要再重新写一个了：
        internal CompileChain compileChain;
        // 必须通过Header访问：
        internal CarrierCtx carrier;
        /* ---------------------Chain数据完-------------------------- */

        // new时为默认值0，当release到pool到自动++即可：
        internal ulong version;

        // 一个是在初始时做的，一个是在release时做的：
        internal void Reset()
        {
            builderCheck = new(0);
            coldState = default;
            config.Reset();

            idConfig.Reset();
            initState.Reset();

            setTransform = default;
        }

        internal void ReturnReset(bool poolElm)
        {
            // 对于pool类型的元素，可能复用这里的compo，
            // 所以可以不清：
            if (!poolElm)
            {
                compos = default;
                // 如果一个pool的元素最后release了，那么说明那个lifetime
                // pool也已经dispose了，那么release每个元素就是最后的操作
                // 所以这里可以放心设置：
                // -----------------------
                // 同样的，这里可以不清，除非需要clear compos：
                poolMgrData.poolMgr = null;
            }

            lifeTimeData = default;

            // 这个也放到release中做，因为有引用：
            compileChain = default;

            carrier = default;
        }
    }

    // 用于存放生命周期数据：
    internal struct LifetimeData
    {
        /* Cache: */
        internal CacheType cacheType;
        internal string id;
        
        /* Global: */
        internal string globalKey; // 如果是global，那么name？
    } 

    // 用于在builder模式中检查是否按照正确的顺序调用：
    internal struct BuilderCheck
    {
        // 判断在链式调用中上一个方法是不是Tween函数
        internal MethodType methodType;
        // 对应的ease type：
        internal TweenType tweenType;

       
        internal BuilderCheck(int _)
        {
            methodType = MethodType.None;
            tweenType = TweenType.Move;
        }
    }

    internal struct ColdConfig
    {
        // 这个ani的name是
        internal string name;
        internal string group; // 当前Ani的group是？

        // 在场景Loaded时的行为是？注意这个不算是Go Events，就是游戏对象事件，因为
        // 是场景的：
        internal Behavior behavior;

        // <Go Events> 在go启动时行为是？
        internal EnableOp enableOp;

        // <Go Events> 在go禁用时行为是？
        internal DisableOp disableOp;

        // <Go Events> 在go销毁时行为是？
        internal DestroyOp destroyOp;

        // 是否在end时隐藏go？
        internal bool hideOnEnd;

        // 是否使用了tween set？
        internal bool isTween;
        
        // 是否在end时停止动画？
        internal bool stopAnimOnEnd;

        // 是否在on end自动调用destroy并把自己Dispose？
        internal bool destroyGoOnFinal;

        // 大锁，优先级最高，如果锁住了那么一定不能编译；
        // 没锁住得看其他条件：
        internal bool compileLock;

        // 对于cached生命周期是否可以重新编译？即打开编译锁：
        // 默认为false：
        internal bool recompilable;

        internal void Reset()
        {
            name = null;
            // 当前group一定为null：
            Assert.That(group == null);
            group = null;
            // 默认值dispose：
            behavior = Behavior.Dispose;

            // 这些都是none默认：
            enableOp = EnableOp.None;
            disableOp = DisableOp.None;
            destroyOp = DestroyOp.None;

            // 默认不隐藏：
            hideOnEnd = false;
            isTween = false;
            
            // 现在改为false：
            stopAnimOnEnd = false;

            destroyGoOnFinal = false;

            compileLock = false;
            recompilable = false;
        }
    }

    internal struct ColdState
    {
        // internal int playTimes; // 当前播放的次数
        internal bool started;
    }

    // 所谓compileChain，就是指只在编译时使用：
    internal struct CompileChain
    {
        internal AniCore last;
    }

    internal struct CompoData
    {
        /* 以下主要用做Color Tween： */
        // 这个倒是可以保存，因为可能后面添加同一个颜色Tween时还要用：
        internal Image image;
        internal SpriteRenderer sr;
        internal Light light;
        internal Camera camera;
        internal Shadow shadow;
        internal TextMesh textMesh;
        internal Graphic graphic;

        /* Alpha：*/
        // 目前alpha只有这个：
        internal CanvasGroup cg;

        /* Text: */
        internal Text text;
        // 这里只有开启tmp才能使用：
#if EASYANI_TMP
        internal TMP_Text tmp;
#endif

        /* Color: */
        // 所谓获得color的自动组件，即在这里自动获取组件，然后返回：
        // 因为材质不是个组件，所以不能在这里获得：
        // throw：是否在找不到的时候抛异常？
        internal void SetColorAutoCompo(GameObject go, ref ColorTarget colorTarget, ref object target)
        {
            // 先检查go：
            if (go is null) throw Log.NewArgumentNullException("gameObject", $"在调用  {nameof(Color)}  Tween时获取  {ColorTarget.Auto}  自动组件时gameObject为null，请手动传入go");

            // 先尝试获得Image：
            if (SetColorCompo(go, ref image, ColorTarget.Image, ref colorTarget, ref target)) return;
            if (SetColorCompo(go, ref sr, ColorTarget.Sprite, ref colorTarget, ref target)) return;
            if (SetColorCompo(go, ref light, ColorTarget.Light, ref colorTarget, ref target)) return;
            if (SetColorCompo(go, ref camera, ColorTarget.Camera, ref colorTarget, ref target)) return;
            if (SetColorCompo(go, ref shadow, ColorTarget.Shadow, ref colorTarget, ref target)) return;
            if (SetColorCompo(go, ref textMesh, ColorTarget.TextMesh, ref colorTarget, ref target)) return;
            if (SetColorCompo(go, ref graphic, ColorTarget.Graphic, ref colorTarget, ref target)) return;

            // 如果能到这里，那么说明没找到对应的Color组件，看bool是否抛异常：
            ThrowCantFindAutoColorCompo(go);
        }

        static bool SetColorCompo<T>(GameObject go, ref T toSet, ColorTarget toSetTarget, ref ColorTarget colorTarget, ref object target) where T : Component
        {
            // 如果传进来的组件字段不为null，那说明已经找到了，那么返回true即可：
            if (toSet is not null)
            {
                // 别忘了虽然已经有这个组件了，但是参数还是要更新的，不然在Target Option中
                // 使用Auto就会还是Auto，然后就报错了：
                colorTarget = toSetTarget;
                target = toSet;
                return true;
            }

            if (go.TryGetComponent<T>(out var compo))
            {
                toSet = compo;
                // 然后重新设置对应类型：
                colorTarget = toSetTarget;
                target = compo;
                return true;
            }

            return false;
        }

        internal Image GetImageCompo(GameObject go) => SetAndGetComp(go, ref image, nameof(Ani.Color));
        internal SpriteRenderer SetSpriteRendererCompo(GameObject go) => SetAndGetComp(go, ref sr, nameof(Ani.Color));
        internal Light GetLightCompo(GameObject go) => SetAndGetComp(go, ref light, nameof(Ani.Color));
        internal Camera GetCameraCompo(GameObject go) => SetAndGetComp(go, ref camera, nameof(Ani.Color));
        internal Shadow GetShadowCompo(GameObject go) => SetAndGetComp(go, ref shadow, nameof(Ani.Color));
        internal TextMesh GetTextMeshCompo(GameObject go) => SetAndGetComp(go, ref textMesh, nameof(Ani.Color));
        internal Graphic GetGraphicCompo(GameObject go) => SetAndGetComp(go, ref graphic, nameof(Ani.Color));

        /* Alpha: */
        internal CanvasGroup GetCanvasGroupCompo(GameObject go) => SetAndGetComp(go, ref cg, nameof(Ani.Alpha));

        /* Text: */
        internal Text GetTextCompo(GameObject go) => SetAndGetComp(go, ref text, "Text");
#if EASYANI_TMP
        internal TMP_Text GetTMPComp(GameObject go) => SetAndGetComp(go, ref tmp, "TMPText");
#endif

        static T SetAndGetComp<T>(GameObject go, ref T component, string tween) where T : Component
        {
            // 快速path，如果已经不为null，那么说明有了：
            if (component is not null) return component;

            ThrowIfGoIsNull<T>(go, tween);

            return component = go.GetCompo<T>(tween);
        }
    }

    // 用于检测go不为null：
    static void ThrowIfGoIsNull<T>(GameObject go, string tweenName) where T : Component
    {
        if (go is null) throw Log.NewArgumentNullException("gameObject", $"在调用  {tweenName}  Tween时获取  {typeof(T).Name}  组件时gameObject为null，请重新传入go");
    }

    // 抛出一个不能找到auto color组件的异常：
    static void ThrowCantFindAutoColorCompo(GameObject go) =>
        throw Log.NewMissingComponentException($"GameObject  {go.name}  在使用Auto自动Color组件时找不到任何期望的组件");

    internal readonly struct IdConfig
    {
        internal readonly Dictionary<string, int> stageDict, loopDict, chainLoopDict;

        internal IdConfig(int _)
        {
            stageDict = new(3);
            loopDict = new(3);
            chainLoopDict = new(3);
        }

        internal void Reset()
        {
            stageDict.Clear();
            loopDict.Clear();
            chainLoopDict.Clear();
        }
    }

    // 在play时需要设置的transform是？
    internal struct SetTransform
    {
        Vector3? pos; // 播放时需要设置的位置是？
        Quaternion? rot;
        Vector3? scale;

        // 是否是local的？
        bool localPos, localRotate;

        // 加个问号，可以取消set：
        internal void SetPos(Vector3? pos, bool local)
        {
            this.pos = pos;
            localPos = local;
        }

        internal void SetRotate(Quaternion? rot, bool local)
        {
            this.rot = rot;
            localRotate = local;
        }

        internal void SetScale(Vector3? scale)
        {
            this.scale = scale;
        }

        // 设置play时需要设置的属性：
        internal void Apply(AniCore core)
        {
            if (pos.HasValue)
            {
                if (localPos) core.ts.localPosition = pos.Value;
                else core.ts.position = pos.Value;
            }

            if (rot.HasValue)
            {
                if (localRotate) core.ts.localRotation = rot.Value;
                else core.ts.rotation = rot.Value;
            }

            if (scale.HasValue)
                core.ts.localScale = scale.Value;
        }
    }

    internal struct PoolMgrData
    {
        internal PoolMgr poolMgr;
        // 这个变量属于天然的Set-Use的模式，就是不Set不会Use
        // 因为一定要先添加，那么维护这个下标；再删除，使用这个
        // 下标，所以一开始更不更新没关系：
        internal int rentIdx;
        // 当前元素是否是pool mgr元素时处于rent状态？这只是单个变量
        // 正确判断还需要先判断是pool生命周期，并且它不需要Spawn时reset
        // 只需要在poolMgr rent / return 时设置即可：
        internal bool poolMgrRented;
    }

    const int NodeListCap = 5;

#endregion

#region Config

    internal struct Config
    {
        // 当前 ani 是什么类型的？
        internal AniType aniType;
        internal Lifetime lifetime;
        internal float speed; // 总速度是？

        internal bool unscaled;
        // 是否强行同步Animator的动画？
        internal bool syncAnim;

        internal Config(int _)
        {
            // 默认是normal：
            aniType = AniType.Normal;
            lifetime = Lifetime.Owned;

            unscaled = false;
            speed = 1;

            syncAnim = false;
        }
    }

#endregion

#region Data

    internal struct GoData
    {
        internal GameObject go;
        internal Transform ts;
        internal Animator animator;

        internal GoData(GameObject go)
        {
            this.go = go;
            // 注意这里go是可能为null的，比如Timer或者纯duration的
            ts = go?.transform;
            // 这里无脑的为null，如果后续阶段需要set，再lazy set：
            animator = null;
        }

        // 重新设置go，必须保证没有go时调用：
        internal void ResetGo(GameObject go)
        {
            Assert.That(this.go == null && go != null);
            
            this.go = go;
            ts = go.transform;
        }
    }

    internal struct StagesData
    {
        // 因为这里有需要提前new的值，
        // 那么暴露一个构造函数和一个reset即可，字段初始化时用new，
        // Reset中时调用这里的Reset
        internal RefList<Stage> stages;
        // 只要有一个使用，那后续都是使用的，并且不会更改
        // 除非从不使用到使用，不会从使用到不使用：
        internal bool anyUseAnimator;

        internal StagesData(int _)
        {
            // 默认为10个stages：
            stages = new RefList<Stage>(10);
            anyUseAnimator = false;
        }

        internal void Reset(AniCore core, string aniName, int layer, CondCb until,
            float duration, float timeout)
        {
            // 记得reset这里：
            anyUseAnimator = false;
            
            Assert.That(stages.Count == 0); // 每次调用这里时必定是空，因为在release时已经清除了
            // 每次这个数据reset时，至少有一个root stage：
            // 初始delay为-1，需要再单独调用
            AddStage(core, aniName, layer, until, duration, timeout);
        }

        internal int AddStage(AniCore core, string aniName, int layer,
            CondCb until, float duration, float timeout)
        {
            var curIndex = stages.Count;

            // 这里guard下：
            if (curIndex == Ani.MaxStageCount)
                throw Log.NewInvalidOperationException($"Ani {core.name} 添加阶段时不能超过最大数量：{Ani.MaxStageCount}");

            var s = Stage.Spawn(curIndex, core, aniName, layer, until, duration, timeout);

            stages.Add(s);
            return curIndex;
        }
    }

    internal struct LoopData
    {
        // 如果count为0，那么不使用loop：
        internal RefList<Loop> loops;
        // 表示当前最大loop中的下标
        int maxIndex;

        internal bool useCLoops
        {
            get
            {
                // 保证是大于等于0的这里：
                Assert.That(loops.Count >= 0);
                return loops.Count != 0;
            }
        }

        internal LoopData(int _)
        {
            loops = new(5);
            maxIndex = 0;
        }

        internal void Reset()
        {
            loops.Clear(); // 这里应该在这里做，因为只是把count置为0，而不是清引用
            maxIndex = 0; // 这个可以不写，因为当loop count为0时，会无条件覆盖，但为了逻辑完整性，还是写一下
        }

        // 这里只有Ani的Loop需要用到，而Chain的Loop是不用的：
        internal void SetLoopMode(int index, bool oddRev, bool evenRev, AniCore core)
        {
            ref var loop = ref loops[index];
            // 这里直接调整，不走下面的了，因为有个更新方向是多余的：
            loop.oddRev = oddRev;
            loop.evenRev = evenRev;

            // 如果是正在运行，那么需要同步设置当前的loop，因为是个拷贝：
            // 不是raw那么直接在编译时使用，必然是init状态，所以不需要：
            // 下标相等表示正在调度这个loop：
            if (core.isRunning && core.loopSession.curLoopIdx == index)
                SetLoopModeInRunning(ref core.curLoop, oddRev, evenRev, core);
        }

        static void SetLoopModeInRunning(ref Loop loop, bool oddRev, bool evenRev, AniCore core)
        {
            loop.oddRev = oddRev;
            loop.evenRev = evenRev;

            // 当我们在更新loop mode后，还需要同步loop session的前进方向
            // 这样才能做到即时调整整体的运行方向：
            core.loopSession.UpdateForwardDir();
        }

        // 检查放在调用处做：
        // 这些下标都是指哪打哪，包括maxIndex，都不是长度：
        internal void AddLoop(int begin, int end, int rounds)
        {
            FillBefore(begin);

            loops.Add(new() { begin = begin, end = end, rounds = rounds });
            maxIndex = Mathf.Max(maxIndex, end);
        }

        // 检查尾部是否已经Fill了？
        internal void EnsureTail(int lastIndex)
        {
            // 最大下标一定小于等于最后的下标：
            Assert.That(maxIndex <= lastIndex);

            if (maxIndex == lastIndex) return;

            loops.Add(new Loop { begin = maxIndex + 1, end = lastIndex, rounds = 1 });

            maxIndex = lastIndex; //别忘了更新这里，防止二次进入
        }

        // 填充前面的部分：
        void FillBefore(int from)
        {
            if (from == 0) return;

            var newTo = from - 1;

            //当loops为空时：
            if (loops.Count == 0)
            {
                loops.Add(new Loop { begin = 0, end = newTo, rounds = 1 });
                maxIndex = newTo; // 这里不用比较
                return;
            }

            // 当loops不为空时：
            var newFrom = maxIndex + 1;

            if (newFrom <= newTo)
            {
                loops.Add(new Loop { begin = newFrom, end = newTo, rounds = 1 });
                maxIndex = Mathf.Max(newTo, maxIndex); // 这里需要比较下最大的，不然用户可能后面传的to比前面的小
            }
        }
    }

    internal struct Loop
    {
        // 如果不为null，那么算做无限循环除非return true:
        internal CondCb until;
        // timeout 模块，这里可以不初始化，因为只有当until启用时
        // 再初始化才有意义：
        internal Timeout timeout;

        internal int begin, end, rounds;
        // 这里区分是否奇数轮反转，还是偶数轮反转，默认为f/f，即forward
        // 这是正确的：
        internal bool oddRev, evenRev;

        // 当前loop是否需要跳出？
        // once就是指是否只需要触发break一次，检查once的前提是
        // exit为true首先：
        internal bool breakLoop, once;

        internal bool useUntil => !until.isNull;
        // 这样until也算无限循环了：
        internal bool infinite => rounds == -1 || !until.isNull;

        public override string ToString() => $"[({begin}-{end}){{{rounds}}}]";
    }

#endregion

#region SkipFrame

    // 记录管理跳帧的信息
    // 这个激活的生命周期的管理就是在
    // 每一个阶段OnNewStage时set false一次，
    // 然后在delay或play触发后清除：
    internal struct SkipFrame
    {
        internal bool active; // 是否激活？
        int toSkip; // 需要跳过的那帧

        internal bool Skip()
        {
            // 如果没激活，不用跳过
            if (!active) return false;

            // 在使用是不可能比原先的小，意思就是必须先set，再调用：
            Assert.That(Time.frameCount >= toSkip);

            // 这里用了一个精简的写法，即如果相等就激活，
            // 同时跳过这帧，当不跳过时，自然也就不激活了：
            return active = Time.frameCount == toSkip;
        }

        // 手动设置当前帧为跳过跳
        internal void SetSkip()
        {
            toSkip = Time.frameCount;
            active = true;
        }

        internal void Reset() => active = false;
    }

#endregion

#region Session

    // 播放会话，用于记录每次从播放开始公有的数据：
    internal struct PlaySession
    {
        // 当前在调度列表中下标是？这个下标会在添加删除等操作时
        // 自动维护：
        internal int scheduleIdx;

        // 当前的播放上下文是？不用重置，会自动在合适的位置重置：
        internal PlayFrom playFrom;

        // 1. 在第一次启动的delaying和playing设置
        // 2. 转阶段时的需要delaying的设置
        // 3. delay后设置
        // 4. resume时设置
        // 会提前设置这个moment，然后得到新的进度：
        internal float startMoment;

        // 当前阶段的delay进度是？
        internal float curDelayProgress;

        // 当前完成了多少个阶段？用于计算总进度，即相当于分子中的整数项：
        // (completes + curProgress) / totStages = 总进度
        internal float stageCompletes;

        // 是否在disposing？只要调用Disposed后，就为true
        internal bool readyToComplete; // 是否准备完成？ 

        internal void Init()
        {
            // 这里也必须设置，防止dispose时没有重置：
            startMoment = -1;

            // 这里置0是为了在出生时设置好这个属性，不让新的core
            // 读到上一个的脏值：
            curDelayProgress = 0;

            // 这里必须写是因为dispose可能不会清这个值，所以在新出生
            // 的core必须重置：
            readyToComplete = false;
        }

        // 在播放时调用：
        internal void Reset()
        {
            stageCompletes = 0;
            // 这里不用set cur delay progress，因为会在更准确的地方set：
        }
    }

    // 每一次线性播放的会话数据：
    internal struct LinearSession
    {
        internal int curStageIdx;
        internal Stage curStage;

        // 等于是出生的默认设置，因为出生后可能需要访问这些数据：
        internal void Init(ref RefList<Stage> stages)
        {
            // 这是在Ani对象刚出来时默认设置为0，实际如果第一个loop的mode
            // 设置为oddRev = true，那么应该是end那个，但是这里不管了，因为还
            // 不知道后续的设置：
            curStageIdx = 0;
            curStage = stages[0];
        }

        // 这里需要传一个初始阶段：
        internal void ResetOnReady(ref RefList<Stage> stages, int bg)
        {
            // 每次启动重置下当前阶段下标
            // 注意哪怕是有loop存在，当前也一定是从0开始的，
            // 因为loop会自动补齐前面的：
            SetCurStage(ref stages, bg);
        }

        internal void SetCurStage(ref RefList<Stage> stages, int index)
        {
            curStage = stages[curStageIdx = index];
            curStage.OnNewStage();
        }

        internal bool curIsLastStage(ref RefList<Stage> stages) => curStageIdx == stages.Count - 1;
    }

    internal struct LoopSession
    {
        // 先第几轮，再第几个Loop下标，再才是当前Loop是哪个：
        internal int curRound; // 进行到第几轮了？
        internal int curLoopIdx; // 当前是第几个loop了？
        internal Loop curLoop; // 当前是哪个loop？ 

        bool forward; // 当前是否是向前调度的？

        // 返回一个初始阶段下标
        // 这个Reset只在开始播放时才调用，至于从对象池中取出来时
        // 脏数据也没关系：
        internal int ResetOnReady(ref LoopData loop)
        {
            // 这里保证每次都reset都设置为，因为当linear时也需要用这个数据
            curRound = 1; // 每次从第一轮开始，注意round是从1开始的

            // 不用loop那么就是linear从0开始
            if (!loop.useCLoops) return 0;

            // 初始时是否向前取决于是不是不是奇数反转
            curLoopIdx = 0;
            SetCurLoop(loop.loops[0]);

            forward = !curLoop.oddRev;

            return forward ? curLoop.begin : curLoop.end;
        }

        // 为什么单独抽出来，因为需要重置下数据：
        void SetCurLoop(Loop loop)
        {
            // 每次重置下：
            loop.timeout.Reset();

            curLoop = loop;
        }

        // 这里要干两个事，一个是更新数组中的，第二个是可能当前loop
        // 即curLoop也是被选择的这个，所以也要同步更新：
        internal void SetBreak(int loopIdx, bool enable, bool once, AniCore core)
        {
            ref var loop = ref core.loops[loopIdx];
            SetBreakImpl(ref loop, enable, once);

            // 只有raw才可能在调度时set：
            // 这里就算播放完cur loop idx指向最后一个，设置了curLoop的数据也
            // 没关系，因为在下次启动时复制CurLoop自然也会携带这个数据的：
            if (core.isRunning && curLoopIdx == loopIdx)
                SetBreakImpl(ref curLoop, enable, once);
        }

        internal void SetUntil(int loopIdx, CondCb until, float timeout, AniCore core)
        {
            Assert.That(timeout is -1 or >= 0);

            ref var loop = ref core.loops[loopIdx];
            SetUntilImpl(ref loop, until, timeout);

            // 只有raw才可能在调度时set：
            if (core.isRunning && curLoopIdx == loopIdx)
                SetUntilImpl(ref curLoop, until, timeout);
        }

        static void SetUntilImpl(ref Loop loop, CondCb until, float timeout)
        {
            loop.until = until;
            loop.timeout.Init(timeout);
        }

        static void SetBreakImpl(ref Loop loop, bool enable, bool once)
        {
            loop.breakLoop = enable;
            loop.once = once;
        }

        // 更新下前进方向：
        internal void UpdateForwardDir() => forward = (curRound & 1) == 1 ? !curLoop.oddRev : !curLoop.evenRev;

        // 每一个阶段的步进，是否+1或者-1？
        internal int stageStep => forward ? 1 : -1; // 如果是向前，那么必然是+1，否则-1

        // 当设置下一轮时，我们就要判断当前阶段是起始还是末尾：
        internal UpdateType UpdateNextRound(AniCore core)
        {
            curRound++;

            UpdateForwardDir();

            // 这里的三目和下面的是否到达终点的判断是个反的，要注意：
            return core.SetCurStage(forward ? curLoop.begin : curLoop.end); // 然后从loop的end开始
        }

        internal UpdateType UpdateNextLoop(ref RefList<Loop> loops, AniCore core)
        {
            SetCurLoop(loops[++curLoopIdx]); // 更新当前的loop数据
            curRound = 1; // 别忘了把loop round置为1

            return core.SetCurStage(curLoop.begin);
        }

        // 是否是一轮中的最后一个阶段了？
        // 是否达到了末尾取决于当前是否是forward的：
        internal bool CurIsLastStage(int curStageIdx) => curStageIdx == (forward ? curLoop.end : curLoop.begin);

        // 是否超过最大rounds：
        // 注意这里要用>=而不是==，因为可能使用了until，
        // 然后set null时已经超过最大rounds，不然就跳不出：
        internal bool overMaxRounds => curRound >= curLoop.rounds;

        // 处于最后一个循环处：
        internal bool isLastLoop(int loopCount) => curLoopIdx == loopCount - 1;
    }

#endregion

#region State

    internal struct State
    {
        internal CoreState coreState;

        // 是否初始化过了？
        internal bool init;

        // 全部的duration，包含loop；如果任一一个阶段是until
        // 或任一loop是死循环，那么返回-1：
        internal float totDuration;

        // 总共有多少个阶段？计算Loop，主要用于Chain中总进度的计算：
        internal float totStages;

        // 这个duration是否脏了？如果是脏值，那么需要再次更新：
        internal bool totalDurationDirty;

        // 那么每次在设置curStage时清空就行了，
        // 最好这样，想象一个场景就是在第一次启动后，
        // 不管是delaying还是playing状态，此时还没有被调度，
        // 同时没有被锁，那么一定是就位了的（即到了对应的列表），
        // 但是这时发起了stop，那么这个moment就没有被清空
        // 当然stop后会重新运行，然后第一次启动时又会设置这个值，
        // 当然最好是清空下。
        internal State(int _)
        {
            coreState = CoreState.Ready;
            init = false;

            totDuration = 0;
            totStages = 0;

            // 默认为true：
            totalDurationDirty = true;
        }
    }

    internal struct FixedState
    {
        /*
         * 只有三种情况会用到，一是fixed的delaying，那么需要设置
         * 二是fixed的pause duration。
         * delaying完后会自动恢复fixed的类型，pause完或resume也会，
         * 第三是当fixed完成后会送到update中等待调用完成
         */

        // delay时从fixed来？
        // 当fixed pause limit时是否从fixed来？
        // 当complete后是否从fixed来？
        // -----------------------------------------------
        // delay from fixed的生命周期是从fixed的delay开始，
        // 一直到delay over恢复；
        // pause limit from fixed的生命周期则是从fixed的
        // pause limit开始，一直到resume恢复。
        // end从ready开始，到end状态结束：
        // 如果中间意外结束，比如stop，那么需要恢复好对应的状态即可：
        internal bool delayFromFixed, pauseLimitFromFixed, readyToCompleteFromFixed;
        // 这里就是说pause limit状态下可能会有delay from fixed了，
        // 不会有这个ready to from fixed，因为pause不让这个状态进入。
        // 那么重置这个pause fixed时 也需要同步重置全部的fixed
        internal int completeFrame; // 当完成时的那帧是多少？

        internal FixedState(int _)
        {
            delayFromFixed = false;
            pauseLimitFromFixed = false;
            readyToCompleteFromFixed = false;
            completeFrame = -1;
        }

        internal void ResetFromFixeds()
        {
            delayFromFixed = false;
            pauseLimitFromFixed = false;
            readyToCompleteFromFixed = false;
        }

        public override string ToString() => $"d: {(delayFromFixed ? 1 : 0)}  p: {(pauseLimitFromFixed ? 1 : 0)}  c: {(readyToCompleteFromFixed ? 1 : 0)} ";
    }

    internal struct GroupData
    {
        internal GroupCore core;
        // 当前成员在core中下标是？
        internal int index;

        // 这里只需要清理core，因为index必须在core存在的前提下：
        internal void Reset() => core = null;
    }

    internal struct GroupSession
    {
        // 是否已经加过完成了？
        internal bool addedComplete;
        
        // 每次play时重置下：
        internal void Reset() => addedComplete = false;
        
        // 当group完成时做什么？
        internal void OnGroupComplete() => addedComplete = true;
    } 

    internal struct PauseState
    {
        internal PauseType pauseType; // 对应每次暂停时的类型
        internal CoreState pauseFrom; // 从哪一个状态pause的？
        // 在pause列表中的下标是：
        internal int pauseIdx;

        internal CondCb until;

        // pause duration的时刻
        // 所谓temp pause moment就是指设置后只用一次的，
        // 下次判断pause duration立马消耗掉：
        internal float pauseDuration, tempPauseMoment, pauseTimer;

        // 这个pause moment会在3种pause中都打点，目的是记录下打点时间，
        // 在stage的moment设置后再次记录这个，那么下次resume时计算进stage
        // moment和pause moment的间隔，这样更准确：
        internal float pauseMoment;

        internal PauseState(int _)
        {
            pauseType = PauseType.Infinite;
            pauseFrom = CoreState.Ready;
            pauseIdx = -1;

            until = default;

            pauseDuration = -1;
            tempPauseMoment = -1;
            pauseTimer = 0;

            pauseMoment = -1;
        }

        internal void SetPauseType(float duration, CondCb until, AniCore core)
        {
            if (!until.isNull)
            {
                this.until = until;

                pauseType = PauseType.Until;
            }
            else if (duration != -1)
            {
                pauseDuration = duration;
                pauseTimer = 0;

                pauseType = PauseType.Duration;
                core.pauseState.tempPauseMoment = core.curMoment;
            }
            else pauseType = PauseType.Infinite;

            // 打点包括上面duration的，都放到这里做，
            // 因为set type就已经开始pause了，就是调用这个方法就是标志着
            // pause的开始：
            core.pauseState.pauseMoment = core.curMoment;
        }
    }

    // 副状态，一些相对没那么重要的属性：
    internal struct SubState
    {
        // 有多少个阶段是until类型的？
        internal int untilCnt;
        // 当前是否处于调用了Complete()指令中？
        internal bool completing;
    }

    // 多个上下文对象结构体：
    internal struct Ctxs
    {
        // 默认两个：
        internal Ctx ctx, ctx2;
        // 如果不够再从list中获取
        internal RefList<Ctx> list;

        // 尝试归还
        internal void TryReturns()
        {
            TryReturnOne(ref ctx);
            TryReturnOne(ref ctx2);

            // 如果不是null，那么清空全部的：
            if (!list.isNull)
            {
                foreach (var c in list)
                {
                    // 既然有，那一定不为null，否则就是逻辑错误：
                    Assert.That(c != null);

                    c!.Return();
                }

                // 最后别忘了clear：
                list.Clear();
            }
        }

        static void TryReturnOne(ref Ctx ctx)
        {
            if (ctx == null) return;

            ctx.Return();
            // 然后清空引用：
            ctx = null;
        }
    }

#endregion

#region Events

    // 把cold events变成class动态alloc
    internal struct Events
    {
        internal Event<Cb, Ani> onDelaying, onPlaying,
            onComplete, onEnd, onReturn, onFinal;
    }

    // 用得比较少的事件封装：
    internal sealed class ColdEvents
    {
        internal Event<Cb, Ani> onInit, onPlay,
            onChainPause, onChainResume, onChainRewind,
            onChainStop, onChainEnd, onChainComplete, onChainDispose,
            onRewind, onPause, onResume, onStop, onDispose,
            onEndOfPlaying;

        // 二次封装once events：
        internal OnceEvents once;
    }

    internal struct OnceEvents
    {
        internal OnceEvent onDelayingOnce, onPlayingOnce;

        internal void Reset()
        {
            onDelayingOnce.Reset();
            onPlayingOnce.Reset();
        }
    }

#endregion
}


internal enum CarrierType
{
    // 未启用Carrier：
    None,
    // 专门给ChainSecs固定时间启动使用的：
    ChainDelay,
    // 专门给With固定时间启动使用的：
    WithDelay,
    
    // 给Group使用的：
    GroupDelay,
}

// 在配置tween时当前函数是什么类型
internal enum MethodType
{
    // None代表当前方法没有需要关注的
    None,

    // 用于给stage取名
    Stage,
    // 刚好是MoveTo，ScaleTo之类的tween或Local，From的设置：
    Tween,

    Loop,
    // 新增一个ChainLoop类型：
    ChainLoop,
}

#region InitState

internal enum LocalOption
{
    None,
    Local,
    Global
}

internal enum ScaleLocal
{
    None,
    Local
}

partial class AniCore
{
    // 游戏物体的初始状态，在第一次play时获取：
    internal struct InitState
    {
        // 在重置move时，是本地还是全局？如果已经是全局，那么
        // 将不用修改为本地，如果只是本地，那么保留：
        LocalOption moveLocal, rotateLocal;
        ScaleLocal scaleLocal;
        // 这里应该是一个list，因为一个go可能有多个需要变换的的目标：
        // 然后Item2是原始的Color保存：
        // 正常来讲应该是dict，这样可以去重，但是因为需要SetLastColorTarget
        // 所以只能用list：
        // 这里还要加一个material，即同时需要恢复对应材质对象原本的颜色：
        // 这里的target就是用户可能传进来的，Material必定不为null：
        RefList<ColorTargetData> colorTargets;
        RefList<AlphaTargetData> alphaTargets;

        /* 实际数据： */
        Vector3 pos, scale;
        Quaternion rotate;
        // 这个参数就是说上一次颜色组件初始化了几个？
        // 那么如果此时的和上一个的不相等，那么需要重新初始化
        // 防止用户使用color raw方法后，没有及时更新组件：
        int lastColorCompoInits, lastAlphaCompoInits;
        // 是否启用？整体的开关，默认为true
        internal bool recover;
        // 单独的恢复开关，就是说只要用了move tween，那么便会保存
        // 初始位置，只是你恢不恢复，可以用这里的开关设置：
        internal bool recoverPos;
        internal bool recoverRotate;
        internal bool recoverScale;
        internal bool recoverColor;
        internal bool recoverAlpha;

        internal InitState(int _)
        {
            moveLocal = LocalOption.None;
            rotateLocal = LocalOption.None;
            // 这里local和其他一样，只是没有Global的选项，那么分为
            // Local和非Local：
            scaleLocal = ScaleLocal.None;

            colorTargets = new(4);
            alphaTargets = new(2);

            pos = default;
            scale = default;
            rotate = default;

            lastColorCompoInits = 0;
            lastAlphaCompoInits = 0;

            // 这里默认都是true，只要你设置了Local，那么
            // 便会恢复：
            recover = false;
            recoverPos = true;
            recoverRotate = true;
            recoverScale = true;
            recoverColor = true;
            recoverAlpha = true;
        }

        // 这里只需要reset flags：
        internal void Reset()
        {
            moveLocal = LocalOption.None;
            rotateLocal = LocalOption.None;
            scaleLocal = ScaleLocal.None;

            colorTargets.Clear();
            alphaTargets.Clear();

            // reset时这里别忘了：
            lastColorCompoInits = 0;
            lastAlphaCompoInits = 0;

            // 像pos scale这种这里可以不用清空了，因为恢复前必须set值，即初始化它们：
            recover = false;
            recoverPos = true;
            recoverRotate = true;
            recoverScale = true;
            recoverColor = true;
        }

        internal void TryUpdateAlphaCompos(AniCore core)
        {
            Assert.That(lastAlphaCompoInits <= alphaTargets.Count);

            if (lastAlphaCompoInits == alphaTargets.Count) return;

            // 我们这里还要同步更新下ColorTween的target对象，因为Tween不止
            // 一种类型，所以需要反向遍历，保证新加的也不会有多余的遍历可能：
            for (var i = lastAlphaCompoInits; i < alphaTargets.Count; i++)
                UpdateTargetAndAlpha(core, i);

            // 别忘了这个：
            lastAlphaCompoInits = alphaTargets.Count;
        }

        void UpdateTargetAndAlpha(AniCore core, int i)
        {
            ref var t = ref alphaTargets[i];

            var target = t.target ?? GetAlphaCompo(core, t.alphaTarget);
            t.initAlpha = GetAlpha(t.alphaTarget, target);
            t.target = target;
        }

        // 这里获取组件或对象能不能放到对应Color Tween update
        // 时再检查：
        internal void TryUpdateColorCompos(AniCore core)
        {
            Assert.That(lastColorCompoInits <= colorTargets.Count);

            if (lastColorCompoInits == colorTargets.Count) return;

            // 我们这里还要同步更新下ColorTween的target对象，因为Tween不止
            // 一种类型，所以需要反向遍历，保证新加的也不会有多余的遍历可能：
            for (var i = lastColorCompoInits; i < colorTargets.Count; i++)
                UpdateTargetAndColor(core, i);

            lastColorCompoInits = colorTargets.Count;
        }

        void UpdateTargetAndColor(AniCore core, int i)
        {
            ref var t = ref colorTargets[i];

            // 这个需要在初始化时做，而不是添加，因为后面可能通过
            // Target()覆盖：
            if (t.colorTarget != ColorTarget.Material)
            {
                // 如果此时是Auto，分两种情况，一是没有设置ColorTarget选项；
                // 二是设置了，但是是Auto，那么会重复找寻一次，因为这种情况本身
                // 几乎不会主动设置，所以哪怕重复了，也没关系，可能性太小了：
                // ----------------------------------------------------------------
                // 这里需要ref t，数据更新下：
                if (t.colorTarget == ColorTarget.Auto)
                {
                    core.cold.compos.SetColorAutoCompo(core.go, ref t.colorTarget, ref t.target);

                    // 必须假定为Color：
                    Assert.That(core.stages[t.stageIdx].tweens[t.tweenIdx].type == TweenType.Color);
                    // 然后我们同步更新对应tween的color target：
                    core.stages[t.stageIdx].tweens[t.tweenIdx].data.color.colorTarget = t.colorTarget;
                }

                // 获取target，如果为null，需要从组件中获取：
                var target = t.target ?? GetColorCompo(core, t.colorTarget);
                t.initColor = GetColor(t.colorTarget, target);
                // 最后再重新赋值：
                t.target = target;
            }
            else
            {
                // 如果是材质，那么此时target一定不为null
                Assert.That(t.target != null);
                t.initColor = (t.target as Material).GetColor();
            }
        }

        static float GetAlpha(AlphaTarget alphaTarget, object target)
        {
            return alphaTarget switch
            {
                AlphaTarget.CanvasGroup => ((CanvasGroup)target).alpha,
                _ => throw new ArgumentOutOfRangeException(nameof(alphaTarget), alphaTarget, null)
            };
        }

        // 通过一个target获得对应组件的初始颜色，如果在Tween中已经有了对应的对象
        // 那么使用tween的：
        static Color GetColor(ColorTarget colorTarget, object target)
        {
            return colorTarget switch
            {
                ColorTarget.Image => (target as Image).GetColor(),
                ColorTarget.Sprite => (target as SpriteRenderer).GetColor(),
                ColorTarget.Light => (target as Light).GetColor(),
                ColorTarget.Camera => (target as Camera).GetColor(),
                ColorTarget.Shadow => (target as Shadow).GetColor(),
                ColorTarget.Graphic => (target as Graphic).GetColor(),
                ColorTarget.TextMesh => (target as TextMesh).GetColor(),
                // 注意这里是没有Material的：
#if UNITY_EDITOR
                _ => throw new ArgumentOutOfRangeException(nameof(colorTarget), colorTarget, null)
#else
                // 如果是release，写default可能会获得更好的优化，
                // 比如先用一个default赋值一个变量，再走剩下的分支：
                _ => default
#endif
            };
        }

        static object GetAlphaCompo(AniCore core, AlphaTarget alphaTarget)
        {
            return alphaTarget switch
            {
                AlphaTarget.CanvasGroup => core.cold.compos.GetCanvasGroupCompo(core.go),
                _ => throw new ArgumentOutOfRangeException(nameof(alphaTarget), alphaTarget, null)
            };
        }

        static object GetColorCompo(AniCore core, ColorTarget target)
        {
            return target switch
            {
                ColorTarget.Image => core.cold.compos.GetImageCompo(core.go),
                ColorTarget.Sprite => core.cold.compos.SetSpriteRendererCompo(core.go),
                ColorTarget.Light => core.cold.compos.GetLightCompo(core.go),
                ColorTarget.Camera => core.cold.compos.GetCameraCompo(core.go),
                ColorTarget.Shadow => core.cold.compos.GetShadowCompo(core.go),
                ColorTarget.TextMesh => core.cold.compos.GetTextMeshCompo(core.go),
                ColorTarget.Graphic => core.cold.compos.GetGraphicCompo(core.go),
                _ => throw new ArgumentOutOfRangeException(nameof(target), target, null)
            };
        }

        void InitRotate(AniCore core)
        {
            if (rotateLocal == LocalOption.Global)
                rotate = core.ts.rotation;
            else if (rotateLocal == LocalOption.Local)
                rotate = core.ts.localRotation;
        }

        void InitScale(AniCore core)
        {
            if (scaleLocal == ScaleLocal.Local) scale = core.ts.localScale;
        }

        void InitPos(AniCore core)
        {
            if (moveLocal == LocalOption.Global)
                pos = core.ts.position;
            else if (moveLocal == LocalOption.Local)
                pos = core.ts.localPosition;
        }

        void RecoverAlpha()
        {
            if (!recoverAlpha) return;

            for (var i = alphaTargets.Count - 1; i >= 0; i--)
                SetAlpha(ref alphaTargets[i]);
        }

        // 和init color一样，只是反向操作：
        void RecoverColor()
        {
            // 不recover直接return
            if (!recoverColor) return;

            // 可以不反向恢复，因为都是保存的初始状态，但是还是反向吧：
            for (var i = colorTargets.Count - 1; i >= 0; i--)
                SetColor(ref colorTargets[i]);
        }

        static void SetAlpha(ref AlphaTargetData data)
        {
            // 同样的，这里也要加：
            if ((Component)data.target == null) return;

            switch (data.alphaTarget)
            {
                case AlphaTarget.CanvasGroup:
                    ((CanvasGroup)data.target).alpha = data.initAlpha;
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }

        static void SetColor(ref ColorTargetData data)
        {
            // 这里因为要访问这个数据，所以加一个guard，有可能这个compo
            // 已经销毁了：
            if ((Component)data.target == null) return;

            switch (data.colorTarget)
            {
                case ColorTarget.Image:
                    (data.target as Image).SetColor(data.initColor);
                    break;
                case ColorTarget.Sprite:
                    (data.target as SpriteRenderer).SetColor(data.initColor);
                    break;
                case ColorTarget.Light:
                    (data.target as Light).SetColor(data.initColor);
                    break;
                case ColorTarget.Camera:
                    (data.target as Camera).SetColor(data.initColor);
                    break;
                case ColorTarget.Shadow:
                    (data.target as Shadow).SetColor(data.initColor);
                    break;
                case ColorTarget.Graphic:
                    (data.target as Graphic).SetColor(data.initColor);
                    break;
                case ColorTarget.TextMesh:
                    (data.target as TextMesh).SetColor(data.initColor);
                    break;
                case ColorTarget.Material:
                    (data.target as Material).SetColor(data.initColor);
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }

        void RecoverRotate(AniCore core)
        {
            if (!recoverRotate) return;

            if (rotateLocal == LocalOption.Global)
                core.ts.rotation = rotate;
            else if (rotateLocal == LocalOption.Local)
                core.ts.localRotation = rotate;
        }

        void RecoverScale(AniCore core)
        {
            if (!recoverScale) return;

            // 只有在scale local下才需要设置：
            if (scaleLocal == ScaleLocal.Local)
                core.ts.localScale = scale;
        }

        void RecoverPos(AniCore core)
        {
            if (!recoverPos) return;

            if (moveLocal == LocalOption.Global)
                core.ts.position = pos;
            else if (moveLocal == LocalOption.Local)
                core.ts.localPosition = pos;
        }

        // 这个reset本身就算不能取消也不会有任何问题，如果说
        // 你需要把一个物体无视恢复移动到什么位置，你可以在事件中设置：
        // 是否强制设置？比如在重新设置Local时应该要强制设置：
        internal void SetRecoverMove(bool local, bool force = false)
        {
            SetResetLocal(ref moveLocal, local, force);
            recoverPos = true;
        }

        // force 默认都是false：
        internal void SetRecoverRotate(bool local, bool force = false)
        {
            SetResetLocal(ref rotateLocal, local, force);
            // 在这里都需要再次打开，因为可以在外面设置关闭
            // 那么再打开才能保证生效：
            recoverRotate = true;
        }

        internal void SetRecoverScale()
        {
            scaleLocal = ScaleLocal.Local;
            recoverScale = true;
        }

        // 每次可以添加一个color target，然后在恢复时全部恢复：
        // 这里所谓的color stage idx和color tween idx，是记录下当前tween的位置，那么在
        // 更新init中color组件时发现如果是Auto的，那么可以及时找到并同步colorTargetEnum数据：
        internal void AddColorTarget(int colorStageIdx, int colorTweenIdx, ColorTarget colorTarget, object target = null) => colorTargets.Add(new(colorStageIdx, colorTweenIdx, colorTarget, target));
        internal void AddAlphaTarget(AlphaTarget alphaTarget) => alphaTargets.Add(new(alphaTarget));

        // 这里是在重新指定颜色目标时调用的，需要修改下最后的target，
        // 这里就是说当添加一个ColorTween后，会调用AddColorTarget，但是当时
        // target为null，此时再更新最后一个tween的target
        // 并且重新初始化：
        // ---------------------------------
        // 直接覆盖掉原始目标，注意mat也需要覆盖，因为也可能是新的：
        internal void SetLastColorTarget(ColorTarget colorTarget, object target)
        {
            // 这里一定不等于auto，因为在设置这个方法时如果是auto会提前得到组件：
            Assert.That(colorTarget != ColorTarget.Auto);
            // 只需要更新这两个数据即可：
            colorTargets.last.colorTarget = colorTarget;
            colorTargets.last.target = target;
        }

        internal void SetLastAlphaTarget(AlphaTarget alphaTarget, object target) => alphaTargets.last = new(alphaTarget, 0, target);

        // 所谓first set就是在第一次播放时设置对应属性
        internal void InitProps(AniCore core)
        {
            // 就是说init只看是否设置local或global，
            // 而不看是否恢复：
            InitPos(core);
            InitScale(core);
            InitRotate(core);
        }

        // 在终止时调用：
        internal void RecoverAll(AniCore core)
        {
            if (!recover) return;

            // 这里如果这个core 的 go已经销毁了，那么直接return：
            if (core.go != null)
            {
                RecoverPos(core);
                RecoverScale(core);
                RecoverRotate(core);
            }

            RecoverColor();
            RecoverAlpha();
        }

        // 这里set没可能是none，因为只有在注册tween或设置local或space时才设置
        // 必然有值;
        static void SetResetLocal(ref LocalOption origin, bool local, bool force)
        {
            // 如果已经是global了，那么返回global，即此时global是不可修改的
            // 就是说global一定是没错的，但是如果只是local，那么你最好原封不动
            // 按local去设置，这样至少是符合语义的：
            // 只有在不是force时才退出：
            if (origin == LocalOption.Global && !force) return;

            origin = local ? LocalOption.Local : LocalOption.Global;
        }

        struct AlphaTargetData
        {
            internal readonly AlphaTarget alphaTarget;
            internal float initAlpha;
            internal object target;

            internal AlphaTargetData(AlphaTarget alphaTarget)
            {
                this.alphaTarget = alphaTarget;
                initAlpha = 0;
                target = null;
            }

            internal AlphaTargetData(AlphaTarget alphaTarget, float initAlpha, object target)
            {
                this.alphaTarget = alphaTarget;
                this.initAlpha = initAlpha;
                this.target = target;
            }
        }

        struct ColorTargetData
        {
            // 当前这个color tween的位置在？
            internal int stageIdx, tweenIdx;
            internal ColorTarget colorTarget;
            internal Color initColor;
            internal object target;

            internal ColorTargetData(int stageIdx, int tweenIdx, ColorTarget colorTarget, object target)
            {
                this.stageIdx = stageIdx;
                this.tweenIdx = tweenIdx;

                this.colorTarget = colorTarget;
                initColor = default;
                this.target = target;
            }
        }
    }
}

namespace EasyAniLib
{
// 这里给color写个扩展，方便调用：
    partial class EasyAni
    {
        internal static Color GetColor(this Image img) => img.color;
        internal static Color GetColor(this SpriteRenderer sr) => sr.color;
        internal static Color GetColor(this Light light) => light.color;
        internal static Color GetColor(this Camera camera) => camera.backgroundColor;
        internal static Color GetColor(this Shadow shadow) => shadow.effectColor;
        internal static Color GetColor(this Graphic graphic) => graphic.color;
        internal static Color GetColor(this TextMesh textMesh) => textMesh.color;
        internal static Color GetColor(this Material mat) => mat.color;

        internal static void SetColor(this Image img, Color color) => img.color = color;
        internal static void SetColor(this SpriteRenderer sr, Color color) => sr.color = color;
        internal static void SetColor(this Light light, Color color) => light.color = color;
        internal static void SetColor(this Camera camera, Color color) => camera.backgroundColor = color;
        internal static void SetColor(this Shadow shadow, Color color) => shadow.effectColor = color;
        internal static void SetColor(this Graphic graphic, Color color) => graphic.color = color;
        internal static void SetColor(this TextMesh textMesh, Color color) => textMesh.color = color;
        internal static void SetColor(this Material mat, Color color) => mat.color = color;
    }
}

#endregion