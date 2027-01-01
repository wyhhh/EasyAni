using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EasyAniLib;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

#if UNITY_7000_0_OR_NEWER
[AutoStaticsCleanup]
#endif
internal static partial class Pools
{
    internal static Pool<AniCore> corePool => _corePool ??= new(CoreCap, true);
    internal static Pool<Stage> stagePool => _stagePool ??= new(StageCap, UseRentSet); // 如果用debug，即编译器下，则true

    // 专供core的cold events pool：
    internal static Pool<AniCore.ColdEvents> coreEventsPool => _coreEventsPool ??= new(CoreEventsCap, UseRentSet);
    internal static Pool<GroupCore> groupCorePool => _groupCorePool ??= new(GroupCoreCap, UseRentSet);
    // 弧长表对象池：
    internal static Pool<ArcTable> arcTablePool => _arcTablePool ??= new(ArcTableCap, UseRentSet);
    // Cubic Spline 预计算数据对象池：
    internal static Pool<CubicSplineData> cubicSplinePool => _cubicSplinePool ??= new(CubicSplineCap, UseRentSet);
    internal static Pool<Ctx> ctxPool => _ctxPool ??= new(CtxCap, UseRentSet);
    internal static Pool<List<Vector3>> vec3ListPool => _vec3ListPool ??= new(Vec3ListCap, UseRentSet);
    internal static Pool<CtrlYield> yieldPool => _yieldPool ??= new(YieldCap, UseRentSet);

    // 用来查找是否存在：
    internal static Dictionary<string, GroupCore> groupCoreDict => _groupCoreDict ??= new(GroupCoreCap);

    // 提前准备对应数量的对象，最好在游戏一开始就调用：
    internal static void AllocAndFillPools(int coreCap, int stageCap, int arcTableCap,
        int cubicSplineCap, int vec3ListCap, int yieldCap)
    {
        AllocAndFill(ref _corePool, coreCap, true);
        AllocAndFill(ref _stagePool, stageCap, UseRentSet);
        AllocAndFill(ref _coreEventsPool, coreCap / CoreEventsDivisor, UseRentSet);
        AllocAndFill(ref _groupCorePool, coreCap / GroupCoreDivisor, UseRentSet);
        AllocAndFill(ref _arcTablePool, arcTableCap, UseRentSet);
        AllocAndFill(ref _cubicSplinePool, cubicSplineCap, UseRentSet);
        AllocAndFill(ref _ctxPool, coreCap / CtxDivisor, UseRentSet);
        AllocAndFill(ref _vec3ListPool, vec3ListCap, UseRentSet);
        AllocAndFill(ref _yieldPool, yieldCap, UseRentSet);

        // 这里我们需要同步初始化group core dict，没有fill，因为字典需要key：
        _groupCoreDict ??= new(coreCap / GroupCoreDivisor);

        // 修改，后面GroupCore初始化list时要用：
        CoreCapVar = coreCap;
    }

    // 首先填充pool：
    static void AllocAndFill<T>(ref Pool<T> pool, int cnt, bool useSet) where T : class, new()
    {
        // 保证不超过最大数量，多了会直接忽略掉：
        cnt = Mathf.Min(MaxCount, cnt);
        // 初始化pool, 非覆盖：
        pool ??= new(cnt, useSet);

        // 当cnt为负数时，直接忽略：
        while (pool.idleCnt < cnt)
            pool.AddIdle(new T());
    }

    internal static void ClearStatics()
    {
        _stagePool?.Clear();
        _corePool?.Clear();
        _coreEventsPool?.Clear();
        _groupCorePool?.Clear();
        _arcTablePool?.Clear();
        _cubicSplinePool?.Clear();
        _ctxPool?.Clear();
        _vec3ListPool?.Clear();
        _yieldPool?.Clear();

        _groupCoreDict?.Clear();
    }

    static Pool<Stage> _stagePool;
    static Pool<AniCore> _corePool;
    static Pool<AniCore.ColdEvents> _coreEventsPool;
    static Pool<GroupCore> _groupCorePool;
    static Pool<ArcTable> _arcTablePool;
    static Pool<CubicSplineData> _cubicSplinePool;
    static Pool<Ctx> _ctxPool;
    static Pool<List<Vector3>> _vec3ListPool;
    static Pool<CtrlYield> _yieldPool;

    // 这个也放这里是因为需要同步开辟大小：
    static Dictionary<string, GroupCore> _groupCoreDict; // 组core字典

    // 事件这里我们取1/4吧
    const int MaxCount = 10000, CoreEventsDivisor = 4, GroupCoreDivisor = 4,
        CtxDivisor = 12;

    /* Cap: */
    internal const int CoreCap = 32, StageCap = CoreCap * 2,
        ArcTableCap = 6, CubicSplineCap = 2, Vec3ListCap = 4, YieldCap = 8; 

    const int CoreEventsCap = CoreCap / CoreEventsDivisor,
        GroupCoreCap = CoreCap / GroupCoreDivisor,
        CtxCap = CoreCap / CtxDivisor;

    // 我们先让这个var等于初始值，然后再用户调用Init后再修改就
    // 可以正确维护它了：
    internal static int CoreCapVar = CoreCap;
    
    // 同时填满的重载：
    internal static List<Vector3> SpawnVec3ListFrom<T>(T src, int defaultCap = Shape.SplineCap)
        where T : IEnumerable<Vector3>
    {
        // 和 SpawnVec3ListFrom<I, T> 同构，但元素就是 Vector3，无需 map
        var isRef = Utils.IsRef<T>();

        var cap = isRef ? src is IReadOnlyCollection<Vector3> c ? c.Count : defaultCap : defaultCap;

        var result = SpawnVec3List(cap);

        if (isRef)
        {
            switch (src)
            {
                case Vector3[] arr:
                    result.AddRange(arr);   // List<T>.AddRange(T[]) 内部 Array.Copy，最快
                    break;
                case List<Vector3> list:
                    result.AddRange(list);  // List<T>.AddRange(List<T>) 内部 Array.Copy，快
                    break;
                case IReadOnlyList<Vector3> rol:
                    for (var i = 0; i < rol.Count; i++)
                        result.Add(rol[i]);
                    break;
                default:
                    foreach (var v in src) result.Add(v);
                    break;
            }
        }
        else foreach (var v in src)
                result.Add(v);

        return result;
    }
    // 从src中拷贝：
    internal static List<Vector3> SpawnVec3ListFrom<I>(I src, Func<Transform, Vector3> map, int defaultCap = Shape.SplineCap)
        where I : IEnumerable<Transform>
    {
        var isRef = Utils.IsRef<I>();

        // 容量：数组/List/ICollection 直接 Count，否则默认
        var cap = isRef ? src is IReadOnlyCollection<Transform> c ? c.Count : defaultCap : defaultCap;

        var result = SpawnVec3List(cap);

        if (isRef)
        {
            switch (src)
            {
                case Transform[] arr:
                    foreach (var t in arr)
                        result.Add(map(t));
                    break;
                case List<Transform> list:
                    foreach (var ts in list)
                        result.Add(map(ts));
                    break;
                case IReadOnlyList<Transform> rol:
                    for (var i = 0; i < rol.Count; i++)
                        result.Add(map(rol[i]));
                    break;
                default:
                    // T 具体类型（HashSet 等）：struct 枚举器不装箱；
                    // T 接口且运行时非 List/数组/IReadOnlyList：接口 foreach 装箱一次（低频可接受）
                    foreach (var t in src) result.Add(map(t));
                    break;
            }
        }
        else foreach (var t in src)
                result.Add(map(t));

        return result;
    }

    // 产生vec3 list
    internal static List<Vector3> SpawnVec3List(int cap)
    {
        var list = vec3ListPool.Rent();

        // 因为这里没有引用，所以在spawn时clear，不需要在return
        list.ClearAndEnsureCap(cap);

        return list;
    }

    // 返还：
    internal static void ReturnVec3List(List<Vector3> list) => vec3ListPool.Return(list);

    static bool UseRentSet =>
#if UNITY_EDITOR
        true;
#else
        false;
#endif
}

namespace EasyAniLib
{
    partial class EasyAni
    {
        // 给list的扩展，如果大于就重新设置容量：
        internal static void ClearAndEnsureCap<T>(this List<T> list, int cap)
        {
            list.Clear();
            // 只有在大于时才设置：
            if (cap > list.Capacity) list.Capacity = cap;
        }
    }
}

internal class Pool<T> : IDisposable where T : class, new()
{
    /* 池中数据： */
    RefList<T> idles;
    T recent;

    /* 池外元素： */
    // 这里用set而不是list是因为return时查找会快一点：
    internal readonly HashSet<T> rentSet;
    // 是否使用rent set？
    readonly bool useSet;

    internal int allCnt => idleCnt + rentCnt;
    // 对象池的空闲count：
    internal int idleCnt => idles.Count + (recent != null ? 1 : 0);
    internal int rentCnt => rentSet.Count;

    internal Pool(int cap, bool useSet)
    {
        idles = new(cap);

        // 这里应该+1，因为还有recent的可以送出去：
        // 只有在使用set时才用：
        if (useSet) rentSet = new(cap + 1);

        this.useSet = useSet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal T Rent()
    {
        T obj;

        if (recent != null)
        {
            obj = recent;
            recent = null;
        }
        else if (idles.Count == 0) obj = new();
        else
        {
            var index = idles.Count - 1;

            // 从末尾获得元素：
            obj = idles[index];
            // 然后从列表中删除：
            idles.RemoveAt(index);
        }

        if (useSet)
        {
            // 加入到借出的set中：
            var success = rentSet.Add(obj);
            // 这个在BezierSO编辑器功能时 可能有缓存啥的，因为会重复添加，这里先不
            // assert了：
            // 一定成功：
            // Assert.That(success);
        }

        return obj;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Return(T elm)
    {
        // 假定一定不为null，至于null的情况caller去调用：
        Assert.That(elm != null);
        AddIdle(elm);

        if (useSet)
        {
            var success = rentSet.Remove(elm);
            // 这里也是一定删除成功：
            // Assert.That(success);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void AddIdle(T element)
    {
        if (recent is null) recent = element;
        else idles.Add(element);
    }

    internal void Clear()
    {
        recent = null;
        idles.Clear();

        if (useSet) rentSet.Clear();
    }

    public void Dispose() => Clear();
}