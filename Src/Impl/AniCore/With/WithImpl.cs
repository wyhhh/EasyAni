using System;
using EasyAniLib;
using UnityEngine;

partial class AniCore
{
    // 直接对底层的每个ani进行遍历：
    internal void ForEachWith<T>(AniAction<T> cb, T arg, bool recursive, bool includeSelf, bool excludeContainer, string method)
    {
        Assert.That(cb != null);

        // 这里也是，只有在不是container 或者 没有开启排除container下才调用：
        if (includeSelf && (!isContainer || !excludeContainer))
            cb(new(this, arg));

        // 直接用这个方法，内部自动跳过过期元素：
        foreach (ref var elm in WithElms(method))
        {
            ref var ctrl = ref elm.ctrl;

            switch (ctrl.type)
            {
                // 直接对Ani调用：
                case CtrlType.Ani:
                    // 只有在不是container或没有开启排除下，才调用：
                    if (!ctrl.ani.isContainer || !excludeContainer)
                        cb(new(ctrl.ani, arg));

                    break;
                case CtrlType.Group:
                    foreach (var core in ctrl.group.groupCore.members)
                        if (!core.isContainer || !excludeContainer)
                            cb(new(core, arg));
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            if (!recursive) continue;

            switch (ctrl.type)
            {
                // 如果是ani，直接再次遍历：
                case CtrlType.Ani: ctrl.ani.core.ForEachWith(cb, arg, true, false, excludeContainer, method); break;
                case CtrlType.Group:
                    // 如果是group，我们再对它每个成员进行for each操作：
                    // 这里使用members的Foreach 更宽松，没有group的二次循环检查：
                    foreach (var core in ctrl.group.groupCore.members)
                        core.ForEachWith(cb, arg, true, false, excludeContainer, method);

                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }
    }

    // 对每个ani都展开，即在for each with基础上把链再次展开：
    // 这里加一个include withs给比如speedCtrl用，从语义上一定要遍历withs，因为本来就是干这个的，但是
    // 在speedCtrl时需要先设置自己的然后选择性的设置withs，所以暴露出来：
    internal void ForEachWithFlat<T>(AniAction<T> cb, T arg, bool recursive, bool includeSelf, bool excludeContainer, string method, bool includeWiths = true)
    {
        Assert.That(cb != null);

        // 先展平自身：
        if (includeSelf)
            FlatChainOrSelf(cb, arg, excludeContainer);

        // 如果不包含withs，直接跳过：
        if (!includeWiths) return;

        // 直接用这个方法，内部自动跳过过期元素：
        foreach (ref var elm in WithElms(method))
        {
            ref var ctrl = ref elm.ctrl;

            switch (ctrl.type)
            {
                // 直接对Ani调用：
                case CtrlType.Ani:
                    // 如果是chain那么再次展开：
                    ctrl.ani.core.FlatChainOrSelf(cb, arg, excludeContainer);

                    break;
                case CtrlType.Group:
                    foreach (var core in ctrl.group.groupCore.members)
                    {
                        // Log.Info($"「{Time.frameCount}」          -group: {core.name}");
                        // 这里内部会自动排除container：
                        core.FlatChainOrSelf(cb, arg, excludeContainer);
                    }
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }

            if (!recursive) continue;

            switch (ctrl.type)
            {
                // 如果是ani，直接再次遍历：
                case CtrlType.Ani:
                    var ani = ctrl.ani;

                    // 同样的，对每个chain节点也要遍历递归：
                    if (ani.isChain)
                        // 注意以下都不应该再包含self了，因为如果没开，那么本来就是false，如果开了
                        // 那么上面已经做了：
                        foreach (var node in ani.core.ChainNodes())
                            node.ForEachWithFlat(cb, arg, true, false, excludeContainer, method);

                    else ani.core.ForEachWithFlat(cb, arg, true, false, excludeContainer, method);
                    break;
                case CtrlType.Group:
                    // 如果是group，我们再对它每个成员进行for each操作：
                    // 这里使用members的Foreach 更宽松，没有group的二次循环检查：
                    foreach (var core in ctrl.group.groupCore.members)
                        core.ForEachWithFlat(cb, arg, true, false, excludeContainer, method);

                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }
    }

    internal void ForEachWithCtrl<T>(TypeAction<Ctrl, T> cb, T arg, bool recursive, bool includeSelf, bool excludeContainer, string method)
    {
        Assert.That(cb != null);

        // 这里第一个是ani参数，那么是this，第二个是ctrl，此时也是this
        if (includeSelf && (!isContainer || !excludeContainer))
            cb(new(this, CurAni(), arg));

        // 直接用这个方法，内部自动跳过过期元素：
        foreach (ref var elm in WithElms(method))
        {
            ref var ctrl = ref elm.ctrl;

            if (!ctrl.isContainer || !excludeContainer)
                cb!(new(this, ctrl, arg));

            if (!recursive) continue;

            // 如果是递归，我们需要对单个元素再次foreach：
            switch (ctrl.type)
            {
                // 如果是ani，直接再次遍历：
                case CtrlType.Ani: ctrl.ani.core.ForEachWithCtrl(cb, arg, true, false, excludeContainer, method); break;
                case CtrlType.Group:
                    // 如果是group，我们再对它每个成员进行for each操作：
                    foreach (var core in ctrl.group.groupCore.members)
                        core.ForEachWithCtrl(cb, arg, true, false, excludeContainer, method);

                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException();
#endif
            }
        }
    }

    // 展平自身和chain：
    internal void FlatChainOrSelf<T>(AniAction<T> cb, T arg, bool excludeContainer)
    {
        if (isChain)
        {
            // 这里参数给到node的：
            foreach (var node in ChainNodes())
                // 这里也要判断，即chain元素也可能是container：
                if (!node.isContainer || !excludeContainer)
                    cb(new(node, arg));
        }
        // 只有在不是container或没有开启排除下，才调用：
        else if (!isContainer || !excludeContainer)
            cb(new(this, arg));
    }

    // 全部清除withs元素：
    internal void ClearWiths() => withElms.Clear();

    internal void RemoveWith(Ctrl toRemove)
    {
        if (withElmsCnt == 0) return;

        var i = 0;

        // 这里的比较并不能删除过期的，所以一样检查过期，需要用单独的方法去清除
        // 过期元素：
        foreach (ref var elm in WithElms(nameof(RemoveWith)))
        {
            if (toRemove == elm.ctrl)
            {
                // 找到后直接删除即可：
                withElms.RemoveAt_Unchecked(i);

                Log.Info($"Ani \"{elm.ctrl.name}\"({elm.type}) 已在Ani \"{name}\" 的 With 列表中删除。");
                break;
            }

            i++;
        }

        // 记得这个：
        withElmsSorted = false;
    }

    internal void With(Ctrl ctrl, float relativeOrAfter, bool delay) =>
        withElms.Add(WithElm.Create(withElmsCnt, ctrl, relativeOrAfter, delay));

    static void SetStartTiming(ref StartType type, ref float relative, float relativeOrAfter, bool delay)
    {
        if (delay)
        {
            // 当是secs时必须大于等于0：
            Assert.That(relativeOrAfter >= 0);

            type = StartType.Delay;
            // 此时都是relative变量这里：
            relative = relativeOrAfter;
        }
        else
        {
            // 当是t时，那么有以下这些值可选：
            Assert.That(relativeOrAfter is Point.Start or >= 0 and <= 1 or Point.End);

            // 只有3种类型：
            switch (relativeOrAfter)
            {
                case Point.Start: type = StartType.Start; break;
                case Point.End: type = StartType.End; break;
                default:
                    type = StartType.Progress;
                    relative = relativeOrAfter;
                    break;
            }
        }
    }

    // 如果methodName为null，表示不进行过期检查，比如在RemoveWith时可以启用：
    WithsEnumerable WithElms(string method) => new(this, method);

    internal readonly struct WithsEnumerable
    {
        readonly AniCore core;
        readonly string method;

        internal WithsEnumerable(AniCore core, string method)
        {
            this.core = core;
            this.method = method;
        }

        public WithsEnumerator GetEnumerator() => new(core, method);
    }

    internal struct WithsEnumerator
    {
        readonly AniCore core;
        readonly string method;
        int index, currentCachedIdx; // 当前缓存的下标，用来找寻当前元素

        internal WithsEnumerator(AniCore core, string method)
        {
            this.core = core;
            index = 0;
            // 随意什么值都可以初始时：
            currentCachedIdx = 0;

            this.method = method;
        }

        public ref WithElm Current => ref core.withElms[currentCachedIdx];

        public bool MoveNext()
        {
            // 就是简单的数组遍历：
            while (index < core.withElmsCnt)
            {
                currentCachedIdx = index++;

                // 然后再获得 ctrl 引用：
                ref var ctrl = ref Current.ctrl;

                // 这里要检查下是否过期，同时方法名不为null，否则不进行检查：
                // 这里只有是Ani时才需要检查，因为Group存在，其元素一定没有过期：
                if (ctrl.isExpired && method != null)
                {
                    string type = ctrl.type switch
                    {
                        CtrlType.Ani => "Ani",
                        CtrlType.Group => "Group",
                        _ => throw new ArgumentOutOfRangeException()
                    };

                    Log.Warning($"当前 {type} 在执行 {method} 时已经过期，将跳过当前元素");
                    // 如果已经过期，那么将继续循环：
                    continue;
                }

                return true;
            }

            return false;
        }
    }
}