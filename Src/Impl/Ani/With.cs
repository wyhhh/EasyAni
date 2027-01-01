using System;
using System.Collections.Generic;

namespace EasyAniLib
{
    // 普通 Ani 不等 With 完成，即没有设置单个Ani和with元素一起完成的
    // 功能，如果需要，请使用ani.Chain().WaitForWiths(true).OnChainComplete(...);
    // 即把这个ani变成一个链一个空节点的header，同时打开wait功能，当然这个功能默认
    // 是打开的，所以可以不调，也就是说这个wait for的功能只在chain元素上生效：
    partial struct Ani
    {
#region With
        Ani ForEachWithAndSet<T>(AniAction< T> cb, T arg, bool recursive, bool includeSelf, bool excludeContainer)
        {
            if (cb == null) return this;

            core.ForEachWith(cb, arg, recursive, includeSelf, excludeContainer,nameof(ForEachWith));
            return this;
        }

        Ani ForEachWithFlatAndSet<T>(AniAction< T> cb, T arg, bool recursive, bool includeSelf, bool excludeContainer)
        {
            if (cb == null) return this;

            core.ForEachWithFlat(cb, arg, recursive, includeSelf, excludeContainer,nameof(ForEachWithFlat));
            return this;
        } 
        
        Ani ForEachWithCtrlAndSet<T>(TypeAction<Ctrl, T> cb, T arg, bool recursive, bool includeSelf, bool excludeContainer)
        {
            // 如果为null直接退出：
            if (cb == null) return this;

            core.ForEachWithCtrl(cb, arg, recursive, includeSelf,excludeContainer,nameof(ForEachWith));
            return this;
        }

       

        Ani ClearWithsImpl()
        {
            if (CheckRunningInChain(nameof(ClearWiths)) ||
                CheckRunning(nameof(ClearWiths))) return this;

            core.ClearWiths();
            return this;
        }

        Ani RemoveWithImpl(Ctrl ctrl)
        {
            // 首先不能是running状态同时不能是running in chain：
            if (CheckRunningInChain(nameof(RemoveWith)) ||
                CheckRunning(nameof(RemoveWith))) return this;

            core.RemoveWith(ctrl);
            return this;
        }

        bool CheckRunning(string method)
        {
            if (core.isRunning)
            {
                Log.Warning($"Ani \"{name}\" 正在运行时不能操作 {method} ，已忽略");
                return true;
            }

            return false;
        }

        Ani CopyWithsImpl(Ani src)
        {
            CheckCtrlInvalid(src, nameof(CopyWiths));

            if (CheckRunningInChain(nameof(CopyWiths)) ||
                CheckRunning(nameof(CopyWiths))) return this;

            // 如果是raw，同时记得把sorted重置下：
            core.withElmsSorted = false;

            // 然后直接拷贝即可：
            core.withElms.CopyFrom(ref src.core.withElms);
            return this;
        }

        Ani WithAndSet(Ctrl ctrl, float relativeOrDelay, bool delay)
        {
            CheckCtrlInvalid(ctrl, nameof(With));
            CheckSecs(relativeOrDelay, delay, nameof(With));

            // 同时需要检查是否running in chain，就是虽然没有running，但可能是
            // running中下一轮就开始到它了，那么此时也是不能修改的：
            if (CheckRunningInChain(nameof(With)) ||
                CheckRunning(nameof(With))) return this;

            // 如果是raw，同时记得把sorted重置下：
            core.withElmsSorted = false;

            // 这里先对当前列表进行一个去重的检查，因为在实现complete时使用了事件
            // 机制，那么如果出现重复元素会少调一个OnEnd事件逻辑，所以需要避免：
            // 这个可以不用，因为withs header用的是queue结构，就算是一个链上同时
            // 包含两个相同的ani，也能正确的回调：
            // 这里可以不用检查去重了，因为相同的Ani在处理ChainOnEnd时也能正确处理：
            core.With(ctrl, relativeOrDelay, delay);
            return this;
        }

#endregion

#region WithMany

        Ani WithMany_RelativeOrDelay_AndSet(float relativeOrDelay, List<Ani> anis,int from, int to, bool delay)
        {
            CheckListFromTo(anis.Count, from, ref to, nameof(WithMany), name);
            
            for (var i = from; i < to; i++) 
                WithAndSet(delay ? (anis[i], relativeOrDelay.s()) : (anis[i], relativeOrDelay));

            return this;
        }
        
        Ani WithManyCtrl_RelativeOrDelay_AndSet<I>(float relativeOrDelay, I anis, bool delay) where I : IEnumerable<Ctrl>
        {
            foreach (var ctrl in anis)
                WithAndSet(delay ? (ani: ctrl, relativeOrDelay.s()) : (ani: ctrl, relativeOrDelay));

            return this;
        }
        Ani WithMany_RelativeOrDelay_AndSet<I>(float relativeOrDelay, I anis, bool delay) where I : IEnumerable<Ani>
        {
            foreach (var ani in anis)
                WithAndSet(delay ? (ani, relativeOrDelay.s()) : (ani, relativeOrDelay));

            return this;
        }

        Ani WithMany_RelativeOrDelay_AndSet(float relativeOrDelay, ReadOnlySpan<Ani> anis, bool delay)
        {
            foreach (var ani in anis)
                WithAndSet(delay ? (ani, relativeOrDelay.s()) : (ani, relativeOrDelay));

            return this;
        }

        Ani WithManyAndSet(List<Mate> mates, int from, int to)
        {
            CheckListFromTo(mates.Count, from, ref to, nameof(WithMany), name);
            
            for (var i = from; i < to; i++) 
                WithAndSet(mates[i]);
            return this;
        }

        Ani WithManyAndSet<I>(I mates) where I : IEnumerable<Mate>
        {
            foreach (var mate in mates) WithAndSet(mate);
            return this;
        }

        Ani WithManyAndSet(ReadOnlySpan<Mate> mates)
        {
            foreach (var mate in mates) WithAndSet(mate);
            return this;
        }

        Ani WithAndSet(Mate mate) => WithAndSet(mate.ctrl, mate.relativeOrDelay, mate.delay);

#endregion

#region WithActive

        Ani WithActiveImpl(bool active)
        {
            core.withActive = active;
            return SetLastMethodNone();
        }

#endregion
    }
}