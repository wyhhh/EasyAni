using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyAniLib
{
    public static partial class Anis
    {
        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            return Group.Add(groupName, factory(new(go1, 0, arg)));
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));
            group.AddMember(factory(new(go3, 2, arg)));

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));
            group.AddMember(factory(new(go3, 2, arg)));
            group.AddMember(factory(new(go4, 3, arg)));

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));
            group.AddMember(factory(new(go3, 2, arg)));
            group.AddMember(factory(new(go4, 3, arg)));
            group.AddMember(factory(new(go5, 4, arg)));

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, GameObject go6, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));
            group.AddMember(factory(new(go3, 2, arg)));
            group.AddMember(factory(new(go4, 3, arg)));
            group.AddMember(factory(new(go5, 4, arg)));
            group.AddMember(factory(new(go6, 5, arg)));

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, GameObject go6, GameObject go7, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));
            group.AddMember(factory(new(go3, 2, arg)));
            group.AddMember(factory(new(go4, 3, arg)));
            group.AddMember(factory(new(go5, 4, arg)));
            group.AddMember(factory(new(go6, 5, arg)));
            group.AddMember(factory(new(go7, 6, arg)));

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, GameObject go1, GameObject go2, GameObject go3, GameObject go4, GameObject go5, GameObject go6, GameObject go7, GameObject go8, string groupName)
        {
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(go1, 0, arg)));
            group.AddMember(factory(new(go2, 1, arg)));
            group.AddMember(factory(new(go3, 2, arg)));
            group.AddMember(factory(new(go4, 3, arg)));
            group.AddMember(factory(new(go5, 4, arg)));
            group.AddMember(factory(new(go6, 5, arg)));
            group.AddMember(factory(new(go7, 6, arg)));
            group.AddMember(factory(new(go8, 7, arg)));

            return group;
        }

        static Group BuildImpl<T>(ReadOnlySpan<GameObject> gos, Func<MapCtx<T>, Ani> factory, T arg, string groupName)
        {
            CheckMapArg(factory, nameof(factory));

            if (gos.Length == 0) return default; // Group 的 Null

            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(gos[0], 0, arg)));

            for (var i = 1; i < gos.Length; i++)
                group.AddMember(factory(new(gos[i], i, arg)));

            return group;
        }

        static Group BuildImpl<T>(List<GameObject> gos, Func<MapCtx<T>, Ani> factory, T arg, string groupName)
        {
            CheckMapArg(gos, nameof(gos));
            CheckMapArg(factory, nameof(factory));

            if (gos.Count == 0) return default; // Group 的 Null

            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(gos[0], 0, arg)));

            for (var i = 1; i < gos.Count; i++)
                group.AddMember(factory(new(gos[i], i, arg)));

            return group;
        }

        static Group BuildImpl<T, I>(I gos, Func<MapCtx<T>, Ani> factory, T arg, string groupName)
            where I : IEnumerable<GameObject>
        {
            CheckMapArg(gos, nameof(gos));
            CheckMapArg(factory, nameof(factory));
            groupName ??= Group.Generate();

            Group group = default;
            var index = 0;

            foreach (var go in gos)
            {
                var ani = factory(new(go, index++, arg));

                // 第一个用 Group.Add 建组，后续用 AddMember：
                if (group.isNull) group = Group.Add(groupName, ani);
                else group.AddMember(ani);
            }

            return group;
        }

        static Group BuildImpl<T>(Func<MapCtx<T>, Ani> factory, T arg, int count, string groupName)
        {
            CheckMapArg(factory, nameof(factory));

            if (count <= 0) return default; // Group 的 Null

            groupName ??= Group.Generate();

            var group = Group.Add(groupName, factory(new(null, 0, arg)));

            for (var i = 1; i < count; i++)
                group.AddMember(factory(new(null, i, arg)));

            return group;
        }

        static T CheckMapArg<T>(T arg, string argName) => arg ?? throw Log.NewArgumentNullException(argName, $"在调用 {nameof(Anis)}.{nameof(Build)} 时，参数 {argName} 不能为 null");

        // List 的底层：走 Ani.ChainMany(relative/delay, List, from) 的公开接口：
        static Ani ChainManyListImpl(List<Ani> anis, float relativeOrDelay, bool delay)
        {
            CheckChainManyAnis(anis);

            if (anis.Count == 0) return default;

            // 只有一个：把它变成 Chain 生命周期（用 Null 占位）：
            if (anis.Count == 1)
                return ChainSingle(anis[0], relativeOrDelay, delay);

            // 第一个作为 Header，剩余走已有的 List + from/to 的 ChainMany：
            return delay
                ? anis[0].ChainMany(relativeOrDelay.s(), anis, 1)
                : anis[0].ChainMany(relativeOrDelay, anis, 1);
        }

        static Ani BuildChainImpl<T, I>(I gos, Func<MapCtx<T>, Ani> factory, float relative, T arg) where I : IEnumerable<GameObject>
        {
            // 如果临时组已经存在，那么报错：
            ThrowIfExitsTempGroup();

            // 我们先创建一个group，这里使用using，那么会自动释放group，在本函数中：
            using var group = gos.Build(factory, arg, Group.ReservedTempUseGroup);
            // 再make chain：
            return group.MakeChain(relative);
        }

        static void ThrowIfExitsTempGroup()
        {
            if (Group.ReservedTempUseGroup.ExistGroup())
                throw Log.NewInvalidOperationException($"在调用 {nameof(BuildChain)} 时，临时保留组 {Group.ReservedTempUseGroup} 已经存在，不能继续使用该 API");
        }

        static Ani BuildChainImpl<T, I>(I gos, Func<MapCtx<T>, Ani> factory, T arg, Secs delay) where I : IEnumerable<GameObject>
        {
            ThrowIfExitsTempGroup();

            using var group = gos.Build(factory, arg, Group.ReservedTempUseGroup);
            return group.MakeChain(delay);
        }

        static Ani MakeChainImpl<I>(I anis, float relativeOrDelay, bool delay) where I : IEnumerable<Ani>
        {
            CheckChainManyAnis<object>(anis);

            // 一遍遍历，不物化数组、不用 Skip/Take（它们会 alloc 迭代器）：
            using var e = anis.GetEnumerator();

            if (!e.MoveNext()) return default;

            var root = e.Current;

            // 只有一个：把它变成 Chain 生命周期（用 Null 占位）：
            if (!e.MoveNext())
                return ChainSingle(root, relativeOrDelay, delay);

            do
            {
                if (delay) root.Chain(e.Current, relativeOrDelay.s());
                else root.Chain(e.Current, relativeOrDelay);
            } while (e.MoveNext());

            return root;
        }

        // ================= 共用小函数 =================

        /// <summary>
        /// 单元素时，把它转成 Chain 生命周期（用 <see cref="Ani.Null"/> 占位）。
        /// </summary>
        static Ani ChainSingle(Ani ani, float relativeOrDelay, bool delay)
            => delay ? ani.Chain(Ani.Null, relativeOrDelay.s())
                : ani.Chain(Ani.Null, relativeOrDelay);

        // ================= 参数检查 =================

        static I CheckChainManyAnis<I>(I anis) => 
            anis ?? throw Log.NewArgumentNullException(nameof(anis), $"在调用 {nameof(Anis)}.{nameof(MakeChain)} 时，集合 {nameof(anis)} 不能为 null");

        static Ani MakeChainSpanImpl(ReadOnlySpan<Ani> anis, float relativeOrDelay, bool delay)
        {
            if (anis.Length == 0) return default;

            // 只有一个：把它变成 Chain 生命周期（用 Null 占位）：
            if (anis.Length == 1)
                return ChainSingle(anis[0], relativeOrDelay, delay);

            // 第一个作为 Header，剩余走已有的 Span + 相对进度/延迟的 ChainMany：
            return delay
                ? anis[0].ChainMany(relativeOrDelay.s(), anis[1..])
                : anis[0].ChainMany(relativeOrDelay, anis[1..]);
        }
    }
}