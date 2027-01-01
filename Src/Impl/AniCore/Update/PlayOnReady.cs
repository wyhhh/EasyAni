using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    // 所谓first play，就是指Ani对象出生后，从init状态下play：
    bool StartOnReady()
    {
        bool pop;

        // 没init时多做一些事：
        if (!init)
        {
            // 仅仅设置第一次play
            SetFirstPlay();
            pop = StartPlay();

            // 这个最好在后面做，因为可能访问这些属性：
            InvokeInit();
            init = true;
        }
        // 否则直接播放即可：
        else pop = StartPlay();

        // 在这里一定是在运行中的：
        Assert.That(Scheduler.isBusy);

        // 在这里先尝试启动Secs的Chain或Start的Chart：
        PlayNextAndWiths_OnReady();

        return pop;
    }

    // 目前set first只有这个init state：
    void SetFirstPlay() => initState.InitProps(this);

    bool StartPlay()
    {
        var pop = false;
        
        ResetPlay();
        // 如果不是delay，那么就set playing
        if (TrySetDelay())
        {
            // 这里是新加的，意思是如果在Start时设置了delay from fixed，那么需要
            // 跳转到新的Update列表中调度：
            if (fixedState.delayFromFixed)
            {
                skipFrame.SetSkip();
                Scheduler.Add(this); // 最后直接send即可

                // 这里提示要pop：
                pop = true;
            }
        }
        else StageStartPlay();

        // 最后做  
        OnPlayEnd();
        return pop;
    }

    void OnPlayEnd()
    {
        // 每次在启动时调用这个：
        // 为什么一个start要在start play末尾调用？因为
        // 比如在上面调用时，你在里面调一个pause，是不行的，
        // 因为此时还是init状态；并且就算你不调pause，但是
        // 因为下面状态会改变，那么就不是原子的，就是在一定会生效，
        // 我觉得正确的状态应该是Playing，而不是init，
        // 所以最好放到最后执行：
        // -----------------------------------------------------------------
        // 这里如果是回调节点，那么Ani的参数为sessionHeader：
        // 这里可以这么写，但是最好还是先判断一下是否是Chain生命周期，当然结果是一样的：
        coldEvents?.onPlay.Invoke(aniType == AniType.Callback ? sessionHeader.CurAni() : CurAni(), nameof(Ani.OnPlay));
    }

    // 三个场景需要用，一是第一次启动时，二是在转阶段时，三是replay时：
    // 返回是否set delay成功？
    bool TrySetDelay()
    {
        // 如果没有delay或者跳过delay，那么返回false，
        // 因为没有delay概率比设置跳过delay高，所以把它
        // 放前面，这样短路更容易命中：
        if (!curStage.useDelay || curStage.skipDelay)
            return false;

        SetDelayFromFixed();
        SetDelayStats();
        // 然后在这个设置的位置调用即可，后面一帧会正式开始执行
        // delay：
        InvokeOnStageDelayStart();
        
        return true;
    }

    void InvokeOnStageDelayStart() =>
        curStage.cold.events.onStageDelayStart.Invoke(CurAni(), nameof(Ani.OnStageDelayStart));

    void StageStartPlay()
    {
        // 这里可能先写这个好一点，因为可能在下面Stage中事件需要
        // 访问这个状态：
        coreState = CoreState.Playing;

        // 注意这里如果是skip的阶段，那么跳过以下start：
        if (!curStage.skipPlay)
            // 注意要先打开，再stage start play，不然会警告：
            // 第一次播放时先调用当前阶段play动画，然后等待lock：
            curStage.StartPlay();
    }

    // 设置从fixed的delay
    void SetDelayFromFixed()
    {
        // 如果当前是fixed类型：
        if (curStageUpdate != UpdateType.Fixed) return;

        // 这里注意，因为这里是在调度器中运行的，所以需要把
        // 当前Fixed移到Update列表中：

        // 我们就把修改为update fixed，因为需要把它移到这里
        Assert.That(!fixedState.delayFromFixed);

        curStageUpdate = UpdateType.Update;
        fixedState.delayFromFixed = true;
    }

    void SetDelayStats()
    {
        coreState = CoreState.Delaying; // 那么设置当前状态为delaying
        curStage.stageState = StageState.Delaying;

        curDelayProgress = 0; // 初始化当前阶段delay的进度
    }

    void InvokeInit()
    {
        if (!useColdEvents) return;

        coldEvents.onInit.Invoke(CurAni(), nameof(Ani.OnInit));
        coldEvents.onInit = default; // 调用一次后直接设置为空
    }

    void ResetPlay()
    {
        // 检查定制Tween是否正确设置了Setter或Apply：
        CheckCustomSetterApply();
        ResetData();

        // 因为有from或Raw方法的存在，所以需要在每次play前都确认下
        InitTweenCompos();
        cold.setTransform.Apply(this);
    }

    // 所谓必要的，就是在发送play指令时也会做的初始化工作，主要是
    // 防止在Ready后立马接pause，此时没有更新cur stage等等必要的数据，
    // 而逻辑混乱：
    void ResetData()
    {
        // 这里理论上stop后启动不用再次check，
        // 但是如果在stop后又再添加loop，那么需要再次check，
        // 所以算是设置的一种特殊需求，每次启动前都要检查一次：
        // 现在把这个放开，那么对于loop raw也可以在静止时添加：
        CheckLastLoop();

        // 需要先初始化loop获得初始的下标：
        var bgStageIdx = loopSession.ResetOnReady(ref loopData);
        // 正常也应该这样，因为如果有loop的话，需要知道第一个loop
        // 第一轮的第一个阶段是哪个：
        linearSession.ResetOnReady(ref stages, bgStageIdx);

        // 只有在不为null时才reset：
        coldEvents?.once.Reset();

        // 在每次启动前设置播放会话：
        playSession.Reset();
    }

    // 每次play前确保颜色组件是初始化了的：
    void InitTweenCompos()
    {
        initState.TryUpdateColorCompos(this);
        // 同时初始化这个：
        initState.TryUpdateAlphaCompos(this);
    }

    void CheckLastLoop()
    {
        // 把这个判断和里面的实现分离下，因为Chain Loop的这个判断需要
        // 提前：
        if (!useLoops) return;

        loopData.EnsureTail(stageCount - 1);
    }

    void CheckCustomSetterApply()
    {
        foreach (var stage in stages)
        {
            foreach (ref var tween in stage)
            {
                switch (tween.type)
                {
                    case TweenType.Custom:
                        if (tween.objs.custom.apply == null)
                            throw Log.NewCustomTweenException($"Ani \"{name}\" 在添加 {tween.type} Tween 时必须设置 Apply，将自动 Dispose 该 Ani");

                        break;
                    // 这个可以不检查，因为必须传：
                    // case TweenType.CustomLite: break;
                    case TweenType.CustomByte: break;
                    case TweenType.CustomSByte: break;
                    case TweenType.CustomChar: break;
                    case TweenType.CustomShort: break;
                    case TweenType.CustomUShort: break;
                    case TweenType.CustomInt: break;
                    case TweenType.CustomUInt: break;
                    case TweenType.CustomLong: break;
                    case TweenType.CustomULong: break;
                    case TweenType.CustomFloat: break;
                    case TweenType.CustomDouble: break;
                    case TweenType.CustomDecimal: break;
                    case TweenType.CustomVec2: break;
                    case TweenType.CustomVec3: break;
                    case TweenType.CustomVec4: break;
                    case TweenType.CustomColor: break;
                    case TweenType.CustomQuat: break;
                    case TweenType.CustomRect:
                        // 使用setter或apply：
                        if (tween.objs.custom.ctx.cb == null)
                            throw Log.NewCustomTweenException($"Ani \"{name}\" 在添加 {tween.type} Tween 时必须设置 Setter 或 Apply，将自动 Dispose 该 Ani");

                        break;
                    case TweenType.CustomStrAdd:
                    case TweenType.CustomStrSub:
                    case TweenType.CustomStrSetInt:
                    case TweenType.CustomStrSetLong:
                    case TweenType.CustomStrSetULong:
                    case TweenType.CustomStrSetFloat:
                    case TweenType.CustomStrSetDouble:
                    case TweenType.CustomStrSetDecimal:
                        // 如果此时setter为null，则抛异常
                        if (tween.objs.custom.ctx.cb == null)
                            throw Log.NewCustomTweenException($"Ani \"{name}\" 在添加 {tween.type} Tween 时必须设置 Setter，将自动 Dispose 该 Ani");

                        break;
                    // 其他不用检查：
                }
            }
        }
    }
}