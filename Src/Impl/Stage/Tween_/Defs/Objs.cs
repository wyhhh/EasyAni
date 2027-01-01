using System;
using System.Globalization;
using EasyAniLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal struct Objs
{
    internal ColorObjs color;
    internal AlphaObjs alpha;
    internal CustomObjs custom;
    internal TextObjs text;

    // 用target存储TextSet的provider：
    internal IFormatProvider provider { get => (IFormatProvider)custom.ctx.target; set => custom.ctx.target = value; }
}

internal struct TextObjs
{
    // 如果from不为null，那么set先：
    // origin就是原始的text.text：
    internal string target, from, origin;
    internal Text text;
    // 这里只有在打开这个选项后才能正常工作：
#if EASYANI_TMP
    internal TMP_Text tmp;
#endif

    internal StringInfo stringInfo;

    // 这个format专供TextSet使用，使用时不使用origin，所以可以：
    internal string format { get => origin; set => origin = value; }
    // 专供CustomStr和TextSet使用，那么它们使用时都不使用这个from：
    internal string lastStr { get => from; set => from = value; }

    // 这个专供TextSub使用前缀保存：
    internal string prefix { get => target; set => target = value; }
}

internal struct CustomObjs
{
    // 自定义的应用委托：
    // 这个apply是专供给Custom使用的，或者说当做Capture委托使用：
    internal object apply;
    // 这里的ctx则是全部的Custom包括CustomTypes都在用：
    internal CustomCtx ctx;
    
    // 用于拼凑from / to的getter cb：
    internal object fromCaptured, toCaptured, fromArg, toArg;
    
    // isApply: 是否启用apply而不是setter？专用于customType
    internal bool isApply;

    // from / to 的getter：
    internal GetterCb<V> GetFromGetterCb<V>() => new(ctx.fromGetter, fromArg, (GetterCaptured<V>)fromCaptured);
    internal GetterCb<V> GetToGetterCb<V>() => new(ctx.toGetter, toArg, (GetterCaptured<V>)toCaptured);

    // 设置from getter：
    internal void SetFromGetterCb<V>(GetterCb<V> cb)
    {
        ctx.fromGetter = cb.cb;
        fromCaptured = cb.captured;
        fromArg = cb.arg;  
    }

    // 然后再组装下：
    internal LiteCb liteCb => new(ctx.cb, ctx.target, (LiteCaptured)apply);
    

    internal void SetSetterCb<V>(SetterCb<V> cb)
    {
        apply = cb.captured;
        ctx.cb = cb.cb;
        ctx.target = cb.arg;
    } 
    
    // 这里需要用函数，因为需要声明泛型：
    internal SetterCb<V> GetSetterCb<V>() => new(ctx.cb, ctx.target, (SetterCaptured<V>)apply);
    
    internal void SetApplyCb<V>(ApplyCb<V> cb)
    {
        apply = cb.captured;
        ctx.cb = cb.cb;
        ctx.target = cb.arg;
    } 
    
    internal ApplyCb<V> GetApplyCb<V>() => new(ctx.cb, ctx.target, (ApplyCaptured<V>)apply);
}

// 这个结构体是自定义的参数，即实际保存的数据载体
internal struct CustomCtx
{
    // 原始的apply或setter：
    internal object cb;
    // 这里只能用object装箱保存不同类型：
    internal object target, from, to, 
        fromGetter, toGetter;

    // 下面参数用于构建Ani结构体：
    internal AniCore core;
    // Ani的阶段下标：
    internal int index;

    // 还有这个t也需要set，然后自动获取传递：
    internal float t;
    // 当前是否是第一帧？
    // getter: 是否启用from to的getter？这个就放到arg中，因为编译后就确定了：
    // ResetOnStage：是否每轮都获得from和to一次？默认为false
    // reset：是否已经reset过一次了？
    internal bool stageBegin, swap, reset;
    internal Round onLoop;
}

internal struct AlphaObjs
{
    internal CanvasGroup cg;
}

internal struct ColorObjs
{
    internal Image image;
    internal SpriteRenderer sr;
    internal Light light;
    internal Camera camera;
    internal Shadow shadow;
    internal Graphic graphic;
    internal TextMesh textMesh;
    // 如果是color目标材质，那么需要绑定一个mat对象，而不是
    // 从组件中获得：
    internal Material material;
}