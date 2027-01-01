using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    internal bool Update()
    {
        // 这里真正运行一定是Scheduler的列表中，像Cmd只是发指令
        // Play，即SendTask，但是像Pause Resume这种只是增删改查
        // 相当于把元素从一个列表换到另一个列表：
        Assert.That(coreState != CoreState.Ready);

        return coreState switch
        {
            // 所以说这里一定在列表中运行，那么我们可以把Chain的运行放到ready时开始
            // 如果只是放到SendTask那一级，那么因为FillHole的机制可能会把后面的
            // 元素提前运行，这样就违背了Chain的按逻辑顺序执行的初衷：
            CoreState.First => StartOnReady(),
            
            /* 这里都算running： */
            CoreState.Delaying => UpdateDelay(),
            CoreState.Playing => UpdatePlay(),

            /* 单独的pause： */
            CoreState.Paused => UpdatePaused(),
            
            /* 其他算是error： */
            _ => throw new ArgumentOutOfRangeException($"{name} : {coreState} ")
        };
    }
}