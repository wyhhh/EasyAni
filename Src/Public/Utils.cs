#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace EasyAniLib
{
    /// <summary>
    /// EasyAni 各种扩展的工具包。
    /// </summary>
    public static partial class Utils
    {
        /// <summary>
        /// 当前T是否是引用类型。
        /// </summary>
        public static bool IsRef<T>() => !typeof(T).IsValueType;

        // 和 Ani 相关的扩展：

#region Ani

        /// <summary>
        /// 获取动画流逝的插值时间，用于在覆盖式 Tween 切换时保持视觉速度连续。
        /// 若动画已失效（完成/销毁），返回原始时长；否则按当前进度折算剩余时间。
        /// 如果此时进度为0，那么返回 <see cref="Ani.MinTime"/>：
        /// <code>
        /// // 鼠标悬停纸牌旋转归零(0.3s)，中途离开时进度为40%
        /// void OnMouseEnter()
        /// {
        ///     _hoverAni = this.DORotateTo(Quaternion.identity, 0.3f)
        ///         .SafeDispose(_hoverAni);
        /// }
        /// void OnMouseExit()
        /// {
        ///     // 恢复时长 = 0.3 × (1 - 0.4) = 0.18s，顺着当前惯性继续转
        ///     var time = _hoverAni.GetElapsedTime(0.3f);
        ///     _hoverAni = transform.DORotateTo(_handRot, time).SafeDispose(_hoverAni);
        /// }
        /// </code>
        /// </summary>
        /// <param name="ani">当前正在运行的动画包装对象</param>
        /// <param name="originTime">新 Tween 的完整目标时长</param>
        /// <returns>为使新 Tween 起始速度与旧 Tween 中断时一致，应使用的时长</returns>
        public static float GetElapsedTime(this Ani ani, float originTime) =>
            ani.isInvalid ? originTime : ani.progress == 0 ? Ani.MinTime : originTime * ani.progress;

#endregion

#region IList

        /// <summary>
        /// 在 <paramref name="list"/> 中查找第一个满足 <paramref name="match"/> 的元素下标。
        /// <para/>
        /// <paramref name="match"/> 是 <c>(list[i], item) => bool</c>，返回 <c>true</c> 表示匹配。
        /// <paramref name="item"/> 的类型可以和元素类型 <typeparamref name="T"/> 不同（如按 ID、按子对象匹配）。
        /// 找不到返回 -1。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <typeparam name="U">查找目标类型，可以和 <typeparamref name="T"/> 不同。</typeparam>
        /// <typeparam name="L">需要操作的 list。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="item">要查找的目标。</param>
        /// <param name="match">比较委托，参数为 <c>(list[i], item)</c>。</param>
        /// <returns>下标；找不到返回 -1。</returns>
        public static int FindIndex<L, T, U>(this L list, U item, Func<T, U, bool> match) where L : IList<T>
        {
            if (list == null || match == null) return -1;

            for (var i = 0; i < list.Count; i++)
            {
                if (match(list[i], item))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// 在 <paramref name="list"/> 中按“引用”查找 <paramref name="item"/> 的下标。
        /// <para/>
        /// 等价于 <c>FindIndexBy(list, item, (a, b) =&gt; ReferenceEquals(a, b))</c>。
        /// 和 <see cref="List{T}.IndexOf"/> 的区别：<c>IndexOf</c> 用 <c>Equals</c>（值相等），
        /// 本方法只认“同一个引用”。
        /// <para/>
        /// 值类型请用 <see cref="List{T}.IndexOf"/>（<c>ReferenceEquals</c> 对值类型永远 false）。
        /// </summary>
        public static int FindIndex<L, T>(this L list, T item) where L : IList<T> where T : class
            => list.FindIndex<L, T, T>(item, static (a, b) => ReferenceEquals(a, b));

#endregion

#region Random

#if UNITY_7000_0_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static readonly Random rng = new();

        /// <summary>
        /// 按给定概率判定是否成功：<paramref name="chance"/> &lt;= 0 恒 false，
        /// 其余按 <c>rng.NextDouble() &lt; chance</c> 判定。
        /// chance &gt;= 1 时恒 true。
        /// </summary>
        public static bool Roll(this float chance)
        {
            return chance switch
            {
                <= 0f => false,
                >= 1f => true,
                _ => rng.NextDouble() < chance
            };
        }

        /// <summary>
        /// 从列表的 [from, to] 范围内随机返回一个元素。
        /// 如果列表为空或范围无效，则返回 default。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。-1 表示最后一个下标。</param>
        /// <returns>随机选中的元素，或 default。</returns>
        public static T Random<T>(this List<T> list, int from = 0, int to = -1) => list.RandomCore<List<T>, T>(from, to);

        /// <summary> 数组版：</summary>
        public static T Random<T>(this T[] arr, int from = 0, int to = -1) => arr.RandomCore<T[], T>(from, to);

        /// <summary>
        /// 随机返回一个与 <paramref name="last"/> 不同的元素。
        /// <para/>
        /// 比较使用 <see cref="EqualityComparer{T}.Default"/>：
        /// <list type="bullet">
        /// <item>引用类型（class）：默认是引用相等（比较地址），同一实例才视为相同；</item>
        /// <item>值类型（struct）：默认是逐字段值相等，除非该类型实现了 <see cref="IEquatable{T}"/>；</item>
        /// <item>实现了 <see cref="IEquatable{T}"/> 的类型：走其 <c>Equals</c> 实现。</item>
        /// </list>
        /// 如果你要“引用比较地址”，用 <c>ReferenceEquals</c> 更直接；如果你要“值比较”，用 <see cref="IEquatable{T}"/> 或重写 <c>Equals</c>。
        /// <para/>
        /// <b>注意：</b>
        /// 如果 [from, to] 范围内所有元素都等于 last，
        /// 会无限循环。调用方必须保证范围内至少存在一个与 last 不同的元素。
        /// </summary>
        public static T RandomDiff<T>(this List<T> list, ref T last, int from = 0, int to = -1)
            => list.RandomDiffCore(ref last, from, to);

        /// <summary>
        /// 数组版：随机返回一个与 <paramref name="last"/> 不同的元素。
        /// <para/>
        /// <b>注意：</b>范围内所有元素都等于 last 时会无限循环，
        /// 调用方必须保证范围内至少存在一个与 last 不同的元素。
        /// </summary>
        public static T RandomDiff<T>(this T[] arr, ref T last, int from = 0, int to = -1)
            => arr.RandomDiffCore(ref last, from, to);

        /// <summary>
        /// 按权重随机返回一个值。如果总概率为 0 则返回默认值。
        /// 权重不需要归一化，内部按总和归一；总和超过 1 也按比例处理。
        /// 支持直接传 (weight, value) 元组。
        /// <para/>
        /// 示例：
        /// <code>
        /// // 70% 返回 3，25% 返回 4，5% 返回 5：
        /// int count = RandomWeighted((0.7f, 3), (0.25f, 4), (0.05f, 5));
        ///
        /// // 权重不必和为 1，按比例：
        /// int color = RandomWeighted((3f, 0), (1f, 1)); // 75% 0，25% 1
        ///
        /// // 热路径缓存数组，避免 params 分配：
        /// static readonly ProbEntry&lt;int&gt;[] Table =
        /// {
        ///     new(0.7f, 3), new(0.25f, 4), new(0.05f, 5),
        /// };
        /// int n = RandomWeighted(Table);
        /// </code>
        /// </summary>
        public static T RandomWeighted<T>(params ProbEntry<T>[] entries)
        {
            if (entries == null || entries.Length == 0) return default;

            var total = 0f;

            for (var i = 0; i < entries.Length; i++)
            {
                var w = entries[i].weight;
                if (w > 0f) total += w; // 忽略负/零权重
            }

            if (total <= 0f) return default;

            var r = UnityEngine.Random.value * total;
            var acc = 0f;

            for (var i = 0; i < entries.Length; i++)
            {
                var w = entries[i].weight;
                if (w <= 0f) continue;

                acc += w;
                if (r < acc) return entries[i].value;
            }

            return entries[^1].value;
        }

        /// <summary>
        /// 以 <paramref name="center"/> 为中心，在矩形 [center - size/2, center + size/2] 内随机一个点。
        /// X/Y 独立随机，落在矩形内部（含边界）。
        /// </summary>
        /// <param name="center">矩形中心。</param>
        /// <param name="size">矩形尺寸（宽、高）。</param>
        public static Vector2 RandomInRect(this Vector2 center, Vector2 size)
        {
            var half = size * 0.5f;

            return center + new Vector2(UnityEngine.Random.Range(-half.x, half.x),
                UnityEngine.Random.Range(-half.y, half.y));
        }

        /// <summary>
        /// 以 <paramref name="center"/> 为中心，在矩形 [center - size/2, center + size/2] 的线框上随机一个点。
        /// 按周长均匀分布（不是按边均匀）。
        /// </summary>
        /// <param name="center">矩形中心。</param>
        /// <param name="size">矩形尺寸（宽、高）。</param>
        public static Vector2 RandomOnRect(this Vector2 center, Vector2 size)
        {
            var half = size * 0.5f;
            var w = size.x;
            var h = size.y;

            var perimeter = 2f * (w + h);
            if (perimeter <= 0f) return center;

            var t = UnityEngine.Random.Range(0f, perimeter);

            if (t < w) return center + new Vector2(-half.x + t, half.y); // 上边，从左到右

            t -= w;
            if (t < h) return center + new Vector2(half.x, half.y - t); // 右边，从上到下

            t -= h;
            if (t < w) return center + new Vector2(half.x - t, -half.y); // 下边，从右到左

            t -= w;
            return center + new Vector2(-half.x, -half.y + t); // 左边，从下到上
        }

        /// <summary>
        /// 以 <paramref name="center"/> 为中心，在半径 <paramref name="radius"/> 的圆内均匀随机一个点。
        /// 用 sqrt 保证面积均匀。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。</param>
        public static Vector2 RandomInCircle(this Vector2 center, float radius)
        {
            var angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            var r = radius * Mathf.Sqrt(UnityEngine.Random.value);
            return center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
        }

        /// <summary>
        /// 以 <paramref name="center"/> 为中心，在半径 <paramref name="radius"/> 的圆周上随机一个点。
        /// </summary>
        /// <param name="center">圆心。</param>
        /// <param name="radius">半径。</param>
        public static Vector2 RandomOnCircle(this Vector2 center, float radius)
        {
            var angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            return center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        /// <summary>
        /// 从列表的 [from, to] 范围内随机返回一个满足条件的元素。
        /// 如果没有任何元素满足条件，则返回 default。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="predicate">筛选条件。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。-1 表示最后一个下标。</param>
        /// <returns>随机选中的元素，或 default。</returns>
        public static T RandomWhere<T>(this List<T> list, Func<T, bool> predicate, int from = 0, int to = -1)
            => list.RandomWhereCore(predicate, from, to);

        /// <summary> 数组版：</summary>
        public static T RandomWhere<T>(this T[] arr, Func<T, bool> predicate, int from = 0, int to = -1)
            => arr.RandomWhereCore(predicate, from, to);

        /// <summary>
        /// 原地洗牌：把列表 [from, to] 范围内的元素随机打乱（Fisher–Yates / Knuth shuffle）。
        /// <para/>
        /// 原地修改 <paramref name="list"/>，O(n)，均匀分布（每个排列概率相等）。
        /// 范围长度为 0 或 1 时无操作。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。-1 表示最后一个下标。</param>
        public static void Shuffle<T>(this List<T> list, int from = 0, int to = -1)
            => list.ShuffleCore<List<T>, T>(from, to);

        /// <summary> 数组版：</summary>
        public static void Shuffle<T>(this T[] arr, int from = 0, int to = -1)
            => arr.ShuffleCore<T[], T>(from, to);

        /// <summary>
        /// 部分洗牌：只打乱 [from, to] 范围内的前 <paramref name="count"/> 个元素，
        /// 返回实际选出的数量（这些元素会落在 [from, from + count) 位置）。
        /// <para/>
        /// 原地修改 <paramref name="list"/>，O(count)，均匀分布。
        /// 常用于“从 N 个元素里随机抽 K 个不重复”（洗牌后取前 K 个）。
        /// <paramref name="count"/> 会被限制在 <c>0..=范围长度</c>。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="count">要选出的元素数量。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。-1 表示最后一个下标。</param>
        /// <returns>实际选出的数量（<c>min(count, 范围长度)</c>）。</returns>
        public static int PartialShuffle<T>(this List<T> list, int count, int from = 0, int to = -1)
            => list.PartialShuffleCore<List<T>, T>(count, from, to);

        /// <summary> 数组版：</summary>
        public static int PartialShuffle<T>(this T[] arr, int count, int from = 0, int to = -1)
            => arr.PartialShuffleCore<T[], T>(count, from, to);

        /// <summary>
        /// 抽牌：从列表的 [from, to] 范围内随机选一个元素并删除，返回被抽出的元素。
        /// 空列表或范围无效返回 <c>default</c>。
        /// <para/>
        /// <b>不保序</b>：用“交换到末尾再删最后一个”，O(1)，但会打乱剩余元素的顺序。
        /// 大多数卡牌游戏“抽牌”不关心剩余牌堆顺序，用这个最快。
        /// 如果需要保持剩余元素顺序，用 <see cref="DrawOrdered{T}"/>（O(n)）。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。-1 表示最后一个下标。</param>
        /// <returns>被抽出的元素；空列表或范围无效返回 <c>default</c>。</returns>
        public static T Draw<T>(this List<T> list, int from = 0, int to = -1)
        {
            if (list == null || list.Count == 0) return default;

            if (!ClampRange(list.Count, ref from, ref to, nameof(Draw))) return default;

            var index = rng.Next(from, to + 1);
            var card = list[index];

            var last = list.Count - 1;
            (list[index], list[last]) = (list[last], list[index]);

            list.RemoveAt(last);
            return card;
        }

        /// <summary>
        /// 抽牌（保序）：从列表的 [from, to] 范围内随机选一个元素并删除，返回被抽出的元素。
        /// 空列表或范围无效返回 <c>default</c>。
        /// <para/>
        /// <b>保序</b>：用 <c>RemoveAt(index)</c>，O(n)，但剩余元素保持原顺序。
        /// 如果剩余牌堆顺序重要（比如“下一张牌”“牌堆预览”依赖顺序），用这个；
        /// 否则用 <see cref="Draw{T}"/>（O(1)，不保序）。
        /// </summary>
        /// <typeparam name="T">元素类型。</typeparam>
        /// <param name="list">目标列表。</param>
        /// <param name="from">起始下标（含）。默认 0。</param>
        /// <param name="to">结束下标（含）。-1 表示最后一个下标。</param>
        /// <returns>被抽出的元素；空列表或范围无效返回 <c>default</c>。</returns>
        public static T DrawOrdered<T>(this List<T> list, int from = 0, int to = -1)
        {
            if (list == null || list.Count == 0) return default;

            if (!ClampRange(list.Count, ref from, ref to, nameof(DrawOrdered))) return default;

            var index = rng.Next(from, to + 1);
            var card = list[index];

            list.RemoveAt(index);
            return card;
        }

#endregion

#region Vector2

        /// <summary>
        /// 方向向量的角度，单位为弧度，区间 (-π, π]。等价于 <c>Mathf.Atan2(dir.y, dir.x)</c>。
        /// <para/>
        /// 与 <see cref="Vector2.Angle"/> 的区别：<c>Vector2.Angle</c> 算“两个向量的夹角”（无符号 0~180°），
        /// 本方法算“一个向量的方向角”（有符号 -π~π，相对于 +X 轴）。
        /// </summary>
        public static float DirAngleRad(this Vector2 dir) => Mathf.Atan2(dir.y, dir.x);

        /// <summary>
        /// 方向向量的角度，单位为度，区间 (-180, 180]。等价于 <c>Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg</c>。
        /// <para/>
        /// 用途：把“从 A 指向 B 的向量”转成“角度”，用于设置旋转、映射方向枚举等。
        /// </summary>
        public static float DirAngle(this Vector2 dir) => Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        /// <summary>
        /// 从 <paramref name="from"/> 指向 <paramref name="to"/> 的方向角（度，-180 ~ 180）。
        /// 等价于 <c>DirAngle(to - from)</c>。
        /// </summary>
        public static float DirAngle(Vector2 from, Vector2 to) => (to - from).DirAngle();

        /// <summary>方向向量的角度（度，0 ~ 360）。等价于 <c>DirAngle(dir)</c> 的负角度 +360。</summary>
        public static float DirAngle360(this Vector2 dir)
        {
            var angle = dir.DirAngle(); // (-180, 180]
            return angle < 0 ? angle + 360f : angle; // [0, 360]
        }

        /// <summary>
        /// 求 2D 向量的垂直向量（把向量旋转 90°）。
        /// <para/>
        /// <paramref name="clockwise"/> 为 <c>false</c>（默认）时逆时针 90°：<c>(x, y) → (-y, x)</c>；
        /// 为 <c>true</c> 时顺时针 90°：<c>(x, y) → (y, -x)</c>。
        /// <para/>
        /// 结果长度不变（只旋转，不缩放）。零向量返回零向量。
        /// <para/>
        /// 注意：Unity 2021.2+ 内置 <c>Vector2.Perpendicular(v)</c>，等价于本方法 <paramref name="clockwise"/> = <c>false</c>
        /// （逆时针）。本方法额外支持顺时针，并统一了方向参数。
        /// </summary>
        /// <param name="v">源向量。</param>
        /// <param name="clockwise">是否顺时针。默认 <c>false</c>（逆时针）。</param>
        /// <returns>垂直向量，长度与 <paramref name="v"/> 相同。</returns>
        public static Vector2 Perpendicular(this Vector2 v, bool clockwise = false)
            => clockwise ? new Vector2(v.y, -v.x) : new Vector2(-v.y, v.x);

#endregion

#region Transform2D

        /// <summary>
        /// 切换水平朝向：把 <c>localScale.x</c> 取反（<c>+1 ↔ -1</c>），即“翻个面”。
        /// <para/>
        /// 这是<b>切换</b>语义：每次调用都翻转一次，不关心当前朝哪。
        /// 连续调用两次会回到原朝向。
        /// <para/>
        /// 如果需要“设置到指定朝向”（而不是切换），请用带 <c>faceLeft</c> 参数的重载，
        /// 它用 <c>Mathf.Abs(localScale.x) * (faceLeft ? -1 : 1)</c> 保证方向确定。
        /// <para/>
        /// 保持 <c>localScale.y</c> / <c>localScale.z</c> 不变，只改 <c>x</c> 的符号。
        /// 注意：如果物体同时用了 <c>SpriteRenderer.flipX</c>，两者会叠加（翻两次变回原样），
        /// 选其中一种即可。
        /// </summary>
        /// <param name="ts">目标 Transform。</param>
        public static void Flip(this Transform ts)
        {
            var s = ts.localScale;
            s.x = -s.x;
            ts.localScale = s;
        }

        /// <summary>
        /// 设置水平朝向：<paramref name="faceLeft"/> 为 true 时朝左（scale.x 为负），false 时朝右（scale.x 为正）。
        /// 保持 scale.y / scale.z 不变，只改 scale.x 的符号，绝对值不变（放大倍数不变）。
        /// </summary>
        /// <param name="ts">目标 Transform。</param>
        /// <param name="faceLeft">true 朝左，false 朝右。</param>
        public static void Flip(this Transform ts, bool faceLeft)
        {
            var s = ts.localScale;
            var change = Mathf.Abs(s.x) * (faceLeft ? -1f : 1f);

            if (s.x == change) return;

            s.x = change;
            ts.localScale = s;
        }

        /// <summary>
        /// 是否面向左边？在 2D 中需要保证默认精灵图是朝右的。
        /// </summary>
        public static bool faceLeft(this Transform ts) => ts.localScale.x < 0f;

        /// <summary>
        /// 把自己 localScale.x 的符号设置为和 other 一致，用于需要同步朝向的场景。
        /// 绝对值保持不变（不改变缩放大小），只改符号。
        /// </summary>
        public static void SetScaleXDir(this Transform ts, Transform other)
            => ts.Flip(other.localScale.x < 0);

#endregion

#region Transform3D

        /// <summary>
        /// 让 Transform 只在水平面上朝向目标，忽略目标与自身的 Y 高度差。
        /// 等价于把目标点压到自身高度后调用 LookAt。
        /// </summary>
        public static void LookAtFlat(this Transform ts, Vector3 target)
        {
            target.y = ts.position.y;
            ts.LookAt(target);
        }

        /// <summary>
        /// 让 Transform 只在水平面上朝向目标物体，忽略高度差。
        /// </summary>
        public static void LookAtFlat(this Transform ts, Transform target) => ts.LookAtFlat(target.position);

        /// <summary>
        /// 只设置 Rigidbody 的水平速度（X/Z），保留当前 Y 速度（重力/跳跃）。
        /// </summary>
        public static void SetMoveVelocity(this Rigidbody rb, Vector3 horizontal)
        {
            var v = rb.linearVelocity;
            v.x = horizontal.x;
            v.z = horizontal.z;

            rb.linearVelocity = v;
        }

        /// <summary>
        /// 只设置 Rigidbody 的水平速度（X/Z），保留当前 Y 速度（重力/跳跃）。
        /// 只取 horizontal 的 X/Z，Y 分量忽略。
        /// </summary>
        public static void SetMoveVelocity(this Rigidbody rb, float x, float z)
        {
            var v = rb.linearVelocity;
            v.x = x;
            v.z = z;

            rb.linearVelocity = v;
        }

        /// <summary>
        /// 停止移动，即把 xz 分量都设置为0，y 值保留：
        /// </summary>
        /// <param name="rb"></param>
        public static void StopHorizontal(this Rigidbody rb) => rb.SetMoveVelocity(Vector3.zero);

#endregion

        // go的一些扩展方法：

#region GameObject

        /// <summary>
        /// 激活 GameObject。
        /// 等价于 SetActive(true)。
        /// </summary>
        public static void Show(this GameObject go) => go.SetActive(true);

        /// <summary>
        /// 停用 GameObject。
        /// 等价于 SetActive(false)。
        /// </summary>
        public static void Hide(this GameObject go) => go.SetActive(false);

        /// <summary>
        /// 当前go是否已经激活。
        /// </summary>
        public static bool isShown(this GameObject go) => go.activeSelf;

        /// <summary>
        /// 安全激活 GameObject。
        /// 若对象为 null 则忽略。
        /// </summary>
        public static void SafeShow(this GameObject go)
        {
            if (go != null) go.Show();
        }

        /// <summary>
        /// 安全停用 GameObject。
        /// 若对象为 null 则忽略。
        /// </summary>
        public static void SafeHide(this GameObject go)
        {
            if (go != null) go.Hide();
        }

        /// <summary>
        /// 获取 GameObject 的调试名称，格式为：物体名-标记。
        /// 常用于给 Ani 命名，方便在调试面板中识别来源。
        /// </summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="mark">调试标记，一般是调用方名字或功能名。</param>
        public static string GetDebugName(this GameObject go, string mark) => $"{(go == null ? "<null>" : go.name)}-*{mark}";

        /// <summary>
        /// 获取 MonoBehaviour 的调试名称，格式为：物体名-标记。
        /// 常用于给 Ani 命名，方便在调试面板中识别来源。
        /// </summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="mark">调试标记，一般是调用方名字或功能名。</param>
        public static string GetDebugName(this MonoBehaviour mb, string mark) => mb.gameObject.GetDebugName(mark);

        /// <summary>
        /// 在自身及其子物体中查找第一个不属于当前 GameObject 的指定类型组件。
        /// </summary>
        /// <typeparam name="T">组件类型。</typeparam>
        /// <param name="go">目标 GameObject。</param>
        public static T GetChildComponent<T>(this GameObject go) where T : Component
        {
            var components = go.GetComponentsInChildren<T>();

            foreach (var c in components)
            {
                if (c.gameObject != go)
                    return c;
            }

            return null;
        }

        /// <summary>
        /// 在自身及其子物体中查找所有不属于当前 GameObject 的指定类型组件。
        /// </summary>
        /// <typeparam name="T">组件类型。</typeparam>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="list">可选传入的缓存 list。</param>
        public static List<T> GetChildComponents<T>(this GameObject go, List<T> list = null) where T : Component
        {
            list ??= new List<T>();
            list.Clear();

            var components = go.GetComponentsInChildren<T>();

            foreach (var c in components)
            {
                if (c.gameObject != go)
                    list.Add(c);
            }

            return list;
        }

        /// <summary>
        /// 在自身及其子物体中查找第一个不属于当前 GameObject 的指定类型组件。
        /// </summary>
        /// <typeparam name="T">组件类型。</typeparam>
        /// <param name="mb">目标 MonoBehaviour。</param>
        public static T GetChildComponent<T>(this MonoBehaviour mb) where T : Component => mb.gameObject.GetChildComponent<T>();

        /// <summary>
        /// 在自身及其子物体中查找所有不属于当前 GameObject 的指定类型组件。
        /// </summary>
        /// <typeparam name="T">组件类型。</typeparam>
        /// <param name="mb">目标 MonoBehaviour。</param>
        public static List<T> GetChildComponents<T>(this MonoBehaviour mb) where T : Component => mb.gameObject.GetChildComponents<T>();

#endregion

        // 动画器的扩展：

#region Animator

        /// <summary>
        /// 同步 Animator 播放速度与移动速度：<c>Animator.speed = curSpeed / baseSpeed</c>。
        /// <para/>
        /// <paramref name="baseSpeed"/> 是“动画以正常速度（<c>Animator.speed = 1</c>）播放时对应的移动速度”。
        /// 例如 <c>baseSpeed = 5</c>、<c>curSpeed = 10</c> 时 <c>Animator.speed = 2</c>，跑步动画播两倍速。
        /// <para/>
        /// 用于避免跑步动画与位移不同步（移动快但动画慢 → 滑步；移动慢但动画快 → 原地跑）。
        /// <para/>
        /// 注意：
        /// <list type="bullet">
        /// <item><paramref name="curSpeed"/> 应为非负的速度大小；若传带符号的 <c>velocity.x</c>，先取 <c>Mathf.Abs</c>，否则负值会让动画倒放。</item>
        /// <item><paramref name="baseSpeed"/> 必须 &gt; 0，否则除零得到 <c>Infinity</c>/<c>NaN</c>。</item>
        /// <item><paramref name="curSpeed"/> 为 0 时 <c>Animator.speed = 0</c> 会定格动画；速度为 0 时应切 Idle，而不是靠 <c>speed = 0</c>。</item>
        /// </list>
        /// </summary>
        /// <param name="animator">目标 Animator。</param>
        /// <param name="baseSpeed">动画以正常速度播放时对应的移动速度，必须 &gt; 0。</param>
        /// <param name="curSpeed">当前移动速度大小（非负）。</param>
        public static void SyncSpeed(this Animator animator, float baseSpeed, float curSpeed) =>
            animator.speed = curSpeed / baseSpeed;

#endregion

        // 相机插值，用于自动给相机进行插值计算的简便方法：

#region Camera

        /// <summary>
        /// 把屏幕坐标转成世界坐标（2D：<c>z = 0</c>）。
        /// <para/>
        /// <c>Camera.ScreenToWorldPoint</c> 返回的 <c>z</c> 是“到相机的距离”，
        /// 2D 游戏通常把 <c>z</c> 归零，避免物体被推到相机附近。
        /// </summary>
        /// <param name="screenPos">屏幕坐标（<c>Input.mousePosition</c> 之类）。</param>
        /// <param name="camera">目标相机。null 时用 <see cref="Camera.main"/>。</param>
        /// <returns>世界坐标，<c>z = 0</c>。</returns>
        public static Vector3 ScreenToWorld(Vector2 screenPos, Camera camera = null)
        {
            var world = (camera ?? Camera.main)!.ScreenToWorldPoint(new(screenPos.x, screenPos.y, 0f));
            world.z = 0f;

            return world;
        }

        /// <summary>
        /// 把屏幕坐标转成世界坐标（3D：保留 <c>z</c>，即到相机的距离）。
        /// <para/>
        /// <paramref name="z"/> 是“从相机沿视线方向的距离”，通常用 <c>camera.nearClipPlane</c>
        /// 或“目标平面到相机的距离”。不传时用 <c>camera.nearClipPlane</c>。
        /// </summary>
        /// <param name="screenPos">屏幕坐标。</param>
        /// <param name="z">到相机的距离。默认 <c>camera.nearClipPlane</c>。</param>
        /// <param name="camera">目标相机。null 时用 <see cref="Camera.main"/>。</param>
        /// <returns>世界坐标。</returns>
        public static Vector3 ScreenToWorld(Vector2 screenPos, float z, Camera camera = null) =>
            (camera ?? Camera.main)!.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, z));

        /// <summary>
        /// 把当前鼠标位置转成世界坐标（2D：<c>z = 0</c>）。
        /// 等价于 <c>ScreenToWorld(Input.mousePosition)</c>。
        /// </summary>
        /// <param name="camera">目标相机。null 时用 <see cref="Camera.main"/>。</param>
        /// <returns>鼠标位置的世界坐标，<c>z = 0</c>。</returns>
        public static Vector3 MouseToWorld(Camera camera = null)
            => ScreenToWorld(Input.mousePosition, camera);

        /// <summary>
        /// 把当前鼠标位置转成世界坐标（3D：保留 <c>z</c>，即到相机的距离）。
        /// 等价于 <c>ScreenToWorld(Input.mousePosition, z)</c>。
        /// </summary>
        /// <param name="z">到相机的距离。默认 <c>camera.nearClipPlane</c>。</param>
        /// <param name="camera">目标相机。null 时用 <see cref="Camera.main"/>。</param>
        /// <returns>鼠标位置的世界坐标。</returns>
        public static Vector3 MouseToWorld(float z, Camera camera = null)
            => ScreenToWorld(Input.mousePosition, z, camera);

        /// <summary>
        /// 平滑跟随（使用 SmoothDamp，最平滑，推荐）
        /// </summary>
        /// <param name="camera">目标相机</param>
        /// <param name="target">要跟随的世界坐标</param>
        /// <param name="velocity">速度引用（需要在调用方持续保存）</param>
        /// <param name="deadZone">死区大小（x,y），null 表示无死区</param>
        /// <param name="time">平滑时间，值越大跟随越慢（建议 0.1~0.3）</param>
        /// <example>
        /// <code>
        /// Vector3 velocity = Vector3.zero;
        /// void LateUpdate() {
        ///     camera.SmoothFollow(target.position, ref velocity, new Vector2(1f, 1f));
        /// }
        /// </code>
        /// </example>
        public static void SmoothFollow(this Camera camera, Vector3 target, ref Vector3 velocity,
            Vector2? deadZone = null, float time = 0.15f)
        {
            // 调整 Z 轴并应用死区
            var (camTs, from, to) = AdjustZ(camera, target, deadZone);

            // 使用 SmoothDamp 进行平滑跟随
            camTs.position = Vector3.SmoothDamp(from, to, ref velocity, time);
        }

        /// <summary>
        /// 指数平滑跟随（帧率无关，适合快速响应）
        /// </summary>
        /// <param name="camera">目标相机</param>
        /// <param name="target">要跟随的世界坐标</param>
        /// <param name="deadZone">死区大小（x,y），null 表示无死区</param>
        /// <param name="speed">跟随速度，值越大跟随越快（建议 3~10）</param>
        /// <example>
        /// <code>
        /// void LateUpdate() {
        ///     camera.ExpFollow(target.position, null, 8f);
        /// }
        /// </code>
        /// </example>
        public static void ExpFollow(this Camera camera, Vector3 target, Vector2? deadZone = null, float speed = 5f)
        {
            // 调整 Z 轴并应用死区
            var (camTs, from, to) = AdjustZ(camera, target, deadZone);

            // 使用帧率无关的指数平滑插值
            float t = 1f - Mathf.Exp(-speed * Time.deltaTime);
            camTs.position = Vector3.Lerp(from, to, t);
        }

        /// <summary>
        /// 线性跟随（匀速插值，适合固定速度移动的场景）
        /// </summary>
        /// <param name="camera">目标相机</param>
        /// <param name="target">要跟随的世界坐标</param>
        /// <param name="deadZone">死区大小（x,y），null 表示无死区</param>
        /// <param name="speed">跟随速度，值越大跟随越快（建议 1~10）</param>
        /// <example>
        /// <code>
        /// void LateUpdate() {
        ///     camera.LinearFollow(target.position, new Vector2(0.5f, 0.5f), 3f);
        /// }
        /// </code>
        /// </example>
        public static void LinearFollow(this Camera camera, Vector3 target, Vector2? deadZone = null, float speed = 5f)
        {
            // 调整 Z 轴并应用死区
            var (camTs, from, to) = AdjustZ(camera, target, deadZone);

            // 使用线性插值（注意：可能因帧率波动导致速度不稳定）
            camTs.position = Vector3.Lerp(from, to, speed * Time.deltaTime);
        }

#endregion

        // 一些2D刚体的工具方法：

#region RigidBody2D

        /// <summary>
        /// 给 2D 刚体施加一个水平方向的“受击力”。
        /// 根据攻击来源的位置判断击退方向（向左或向右），
        /// 同时抵消当前垂直速度，使角色在受击瞬间不会有异常的向上或向下飘移。
        /// </summary>
        /// <param name="rb">要受力的 2D 刚体</param>
        /// <param name="from">攻击来源的世界坐标 X 轴位置，用于判断击退方向</param>
        /// <param name="hitForce">水平击退力的大小，默认 50</param>
        public static void AddHitForce(this Rigidbody2D rb, Vector2 from, float hitForce = 50)
        {
            // 如果刚体在攻击来源的左侧，则向右击退；否则向左击退
            var leftwards = rb.transform.position.x <= from.x;

            // 水平方向：根据方向乘以力的大小
            // 垂直方向：设为 -rb.linearVelocityY，抵消当前垂直速度，防止受力后飞起来或砸下去
            rb.AddForce(new((leftwards ? -1 : 1) * hitForce, -rb.linearVelocityY), ForceMode2D.Impulse);
        }

#endregion

#region CanvasGroup

        /// <summary>
        /// 隐藏 CanvasGroup：透明、不可交互、不阻挡射线。
        /// </summary>
        /// <param name="group">目标 CanvasGroup。</param>
        public static void Hide(this CanvasGroup group)
        {
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        /// <summary>
        /// 显示 CanvasGroup：不透明、可交互、阻挡射线。
        /// </summary>
        /// <param name="group">目标 CanvasGroup。</param>
        public static void Show(this CanvasGroup group)
        {
            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;
        }

#endregion

#region Color

        /// <summary>
        /// 创建一个灰度颜色。
        /// </summary>
        /// <param name="g">灰度值，三通道相同。默认 0.5。</param>
        /// <param name="a">Alpha 值。默认 1。</param>
        public static Color Gray(float g = 0.5f, float a = 1) => new Color(g, g, g, a);

#endregion

#region MoveInput

        // ===== 8 方向向量（斜向已归一化）=====
        public static readonly Vector2 Right = new(1, 0);
        public static readonly Vector2 UpRight = new Vector2(1, 1).normalized;
        public static readonly Vector2 Up = new(0, 1);
        public static readonly Vector2 UpLeft = new Vector2(-1, 1).normalized;
        public static readonly Vector2 Left = new(-1, 0);
        public static readonly Vector2 DownLeft = new Vector2(-1, -1).normalized;
        public static readonly Vector2 Down = new(0, -1);
        public static readonly Vector2 DownRight = new Vector2(1, -1).normalized;

        /// <summary>
        /// 按 4 方向移动 Transform（只正交方向，无斜向）。
        /// 默认使用方向键。
        /// </summary>
        public static void MoveDir4(this Transform ts, float speed,
            DirKeys keys, Space relativeTo = Space.World)
        {
            var dir = InputDir4(keys);
            if (dir == Vector2.zero) return;

            ts.Translate(dir * (speed * Time.deltaTime), relativeTo);
        }

        /// <summary>
        /// 按 4 方向移动 Transform（默认方向键）。
        /// </summary>
        public static void MoveDir4(this Transform ts, float speed, Space relativeTo = Space.World)
            => ts.MoveDir4(speed, DirKeys.Arrows, relativeTo);

        /// <summary>
        /// 读取按键输入，返回 4 方向向量（已归一化，无斜向）。
        /// </summary>
        /// <param name="keys">使用要输入的键位是。</param>
        /// <param name="useDown">是否使用 GetKeyDown？</param>
        public static Vector2 InputDir4(DirKeys keys, bool useDown = false)
        {
            var l = useDown ? Input.GetKeyDown(keys.left) : Input.GetKey(keys.left);
            var r = useDown ? Input.GetKeyDown(keys.right) : Input.GetKey(keys.right);
            var u = useDown ? Input.GetKeyDown(keys.up) : Input.GetKey(keys.up);
            var d = useDown ? Input.GetKeyDown(keys.down) : Input.GetKey(keys.down);

            return GetDir4(l, r, u, d);
        }

        /// <summary>
        /// 读取方向键输入，返回 4 方向向量（已归一化，无斜向）。
        /// 默认使用上下左右方向键。
        /// </summary>
        /// <param name="useDown">是否使用 GetKeyDown？</param>
        public static Vector2 InputDir4(bool useDown = false) => InputDir4(DirKeys.Arrows, useDown);

        /// <summary>
        /// 根据四个方向的 bool，返回 4 方向向量（已归一化，无斜向）。
        /// 左右/上下同时按视为无输入，返回 zero。
        /// </summary>
        public static Vector2 GetDir4(bool left, bool right, bool up, bool down)
        {
            var mask = 0;

            if (left) mask |= 1;
            if (right) mask |= 2;
            if (up) mask |= 4;
            if (down) mask |= 8;

            return Dir4Table[mask];
        }

        // ===== mask 查表（4 方向，斜向 mask 归 zero）=====
        // 位：left=1, right=2, up=4, down=8
        public static readonly Vector2[] Dir4Table =
        {
            Vector2.zero, // 0  无输入
            Left, // 1  左
            Right, // 2  右
            Vector2.zero, // 3  左右同时按
            Up, // 4  上
            Up, // 5  左上 → 优化，这里算上体验更好
            Up, // 6  右上 → 优化，这里算上体验更好
            Vector2.zero, // 7
            Down, // 8  下
            Down, // 9  左下 → 优化，这里算下体验更好
            Down, // 10 右下 → 优化，这里算下体验更好
            Vector2.zero, // 11
            Vector2.zero, // 12 上下同时按
            Vector2.zero, // 13
            Vector2.zero, // 14
            Vector2.zero, // 15
        };

        /// <summary>
        /// 按 8 方向移动 Transform。
        /// 默认使用方向键。
        /// </summary>
        public static void MoveDir8(this Transform ts, float speed,
            DirKeys keys, Space relativeTo = Space.World)
        {
            var dir = InputDir8(keys);
            if (dir == Vector2.zero) return;

            ts.Translate(dir * (speed * Time.deltaTime), relativeTo);
        }

        /// <summary>
        /// 按 8 方向移动 Transform（默认方向键）。
        /// </summary>
        public static void MoveDir8(this Transform ts, float speed, Space relativeTo = Space.World) => ts.MoveDir8(speed, DirKeys.Arrows, relativeTo);

        /// <summary>
        /// 读取按键输入，返回 8 方向向量（已归一化）。
        /// </summary>
        public static Vector2 InputDir8(DirKeys keys, bool useDown = false)
        {
            var l = useDown ? Input.GetKeyDown(keys.left) : Input.GetKey(keys.left);
            var r = useDown ? Input.GetKeyDown(keys.right) : Input.GetKey(keys.right);
            var u = useDown ? Input.GetKeyDown(keys.up) : Input.GetKey(keys.up);
            var d = useDown ? Input.GetKeyDown(keys.down) : Input.GetKey(keys.down);

            return GetDir8(l, r, u, d);
        }

        /// <summary>
        /// 读取方向键输入，返回 8 方向向量（已归一化）。
        /// 默认使用上下左右方向键。
        /// </summary>
        public static Vector2 InputDir8() => InputDir8(DirKeys.Arrows);

        /// <summary>
        /// 根据四个方向的 bool，返回 8 方向向量（已归一化）。
        /// 左右/上下同时按视为无输入，返回 zero。
        /// </summary>
        public static Vector2 GetDir8(bool left, bool right, bool up, bool down)
        {
            var mask = 0;

            if (left) mask |= 1;
            if (right) mask |= 2;
            if (up) mask |= 4;
            if (down) mask |= 8;

            return Dir8Table[mask];
        }

        // ===== mask 查表 =====
        // 位：left=1, right=2, up=4, down=8
        public static readonly Vector2[] Dir8Table =
        {
            Vector2.zero, // 0  无输入
            Left, // 1  左
            Right, // 2  右
            Vector2.zero, // 3  左右同时按
            Up, // 4  上
            UpLeft, // 5  左上
            UpRight, // 6  右上
            Vector2.zero, // 7
            Down, // 8  下
            DownLeft, // 9  左下
            DownRight, // 10 右下
            Vector2.zero, // 11
            Vector2.zero, // 12 上下同时按
            Vector2.zero, // 13
            Vector2.zero, // 14
            Vector2.zero, // 15
        };

#endregion

#region DirectionMapping

        /// <summary>
        /// 8 方向的基准轴向量数组（逆时针顺序：0右, 1右上, 2上, 3左上, 4左, 5左下, 6下, 7右下）。
        /// 复用自 <see cref="MoveInput"/> 中定义的单位向量。
        /// </summary>
        public static readonly Vector2[] Dir8Axes =
        {
            Right, UpRight, Up, UpLeft, Left, DownLeft, Down, DownRight
        };

        /// <summary>
        /// 将任意 2D 方向向量映射为 8 方向索引 (0-7)。
        /// <para/>
        /// 使用点积 (Dot Product) 算法，性能优于 Atan2，适合高频调用（如每帧更新）。
        /// <b>注意：输入向量不需要 Normalize</b>，零向量返回 -1。
        /// 索引对应 <see cref="Dir8Axes"/> 的顺序（逆时针）。
        /// </summary>
        /// <param name="dir">输入方向向量（无需归一化）。</param>
        /// <returns>0-7 的方向索引，若为零向量则返回 -1。</returns>
        public static int Dir8IndexDot(this Vector2 dir)
        {
            // 零向量判断 (0.0001f 约等于 0.01 的长度，避免极小向量引起浮点误差)
            if (dir.sqrMagnitude < 0.0001f) return -1;

            float maxDot = -2f; // 点积最小可能值是 -1，初始化为 -2 保证必定被替换
            int bestIndex = 0;

            // 展开循环或保持 for，JIT/AOT 都会优化。
            // 手动内联点积计算 (dir.x * axis.x + dir.y * axis.y)，
            // 避免 Unity 原生 Vector2.Dot 内部 float->double->float 的转换开销。
            for (int i = 0; i < 8; i++)
            {
                float dot = dir.x * Dir8Axes[i].x + dir.y * Dir8Axes[i].y;

                if (dot > maxDot)
                {
                    maxDot = dot;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        /// <summary>
        /// 将 2D 方向向量映射为 N 方向索引 (0 到 N-1)。
        /// <para/>
        /// 使用 Atan2 算法，支持任意等分方向数量（如 4, 8, 16）。
        /// 若只需 8 方向且追求极致性能，推荐使用 <see cref="Dir8IndexDot"/>。
        /// </summary>
        /// <param name="dir">输入方向向量。</param>
        /// <param name="count">方向等分数量（必须 > 0）。</param>
        /// <param name="startAngleOffset">起始角度偏移（度），用于微调扇区中心。</param>
        /// <returns>0 到 count-1 的索引，若为零向量则返回 0。</returns>
        public static int DirNIndexAtan(this Vector2 dir, int count, float startAngleOffset = 0f)
        {
            if (dir.sqrMagnitude < 0.0001f) return 0;

            var angle = dir.DirAngle360();

            float step = 360f / count;
            float offset = step * 0.5f + startAngleOffset;

            return Mathf.FloorToInt((angle + offset) / step) % count;
        }

        /// <summary>
        /// 通用 N 方向解析器（基于 Atan2）。
        /// <para/>
        /// 作为 <see langword="readonly struct"/>，实例化时 0 GC Alloc。
        /// 适合在初始化时创建一次，后续在 Update 中反复调用 <see cref="Resolve"/>。
        /// </summary>
        public readonly struct DirResolver
        {
            /// <summary>方向等分数量。</summary>
            public readonly int Count;

            /// <summary>每个扇区的角度跨度（度）。</summary>
            public readonly float Step;

            /// <summary>角度偏移量（度），包含半个扇区和用户自定义偏移。</summary>
            public readonly float Offset;

            /// <summary>
            /// 创建一个 N 方向解析器。
            /// </summary>
            /// <param name="count">方向等分数量（如 4, 8, 16）。</param>
            /// <param name="startAngleOffset">起始角度偏移（度），用于微调扇区中心。</param>
            public DirResolver(int count, float startAngleOffset = 0f)
            {
                Count = count;
                Step = 360f / count;
                Offset = (Step * 0.5f) + startAngleOffset;
            }

            /// <summary>
            /// 将 2D 方向向量映射为 0 到 Count-1 的索引。
            /// </summary>
            /// <param name="dir">输入方向向量。</param>
            /// <returns>方向索引，若为零向量则返回 0。</returns>
            public int Resolve(Vector2 dir)
            {
                if (dir.sqrMagnitude < 0.0001f) return 0;

                var angle = dir.DirAngle360();

                return Mathf.FloorToInt((angle + Offset) / Step) % Count;
            }
        }

#endregion

#region Coroutine

        /// <summary>
        /// 先停止 <paramref name="coro"/> 引用的旧协程（若非 null），再启动 <paramref name="routine"/>，
        /// 并把新协程回写到 <paramref name="coro"/>。
        /// <para/>
        /// 这是协程版的「替换模式」，适合反复启动同一类协程（如按钮悬停、状态切换），
        /// 避免旧协程仍在运行导致逻辑冲突。
        /// <para/>
        /// 使用示例：
        /// <code>
        /// Coroutine coro;
        ///
        /// void OnPointerEnter() => this.StopAndStartCoro(ref coro, FadeIn());
        /// void OnPointerExit()  => this.StopAndStartCoro(ref coro, FadeOut());
        /// </code>
        /// </summary>
        /// <param name="mb">启动/停止协程的 MonoBehaviour。</param>
        /// <param name="coro">旧协程引用。非 null 时会被停止，并被新协程覆盖。</param>
        /// <param name="routine">要启动的新协程。</param>
        /// <returns>新启动的协程，等价于回写后的 <paramref name="coro"/>。</returns>
        public static Coroutine StopAndStartCoro(this MonoBehaviour mb, ref Coroutine coro, IEnumerator routine)
        {
            if (coro != null) mb.StopCoroutine(coro);
            coro = mb.StartCoroutine(routine);

            return coro;
        }

#endregion
    }

    /// <summary>
    /// 一组 8 方向输入按键。
    /// </summary>
    [Serializable]
    public struct DirKeys
    {
        public KeyCode left, right, up, down;

        /// <summary>
        /// 方向键（上下左右）。
        /// </summary>
        public static DirKeys Arrows => new()
        {
            left = KeyCode.LeftArrow,
            right = KeyCode.RightArrow,
            up = KeyCode.UpArrow,
            down = KeyCode.DownArrow,
        };

        /// <summary>
        /// WASD。
        /// </summary>
        public static DirKeys WASD => new()
        {
            left = KeyCode.A,
            right = KeyCode.D,
            up = KeyCode.W,
            down = KeyCode.S,
        };
    }

    /// <summary>
    /// 概率表条目：权重 + 值。权重不需要归一化，内部按总和归一。
    /// </summary>
    [Serializable]
    public struct ProbEntry<T>
    {
        public float weight;
        public T value;

        public ProbEntry(float weight, T value)
        {
            this.weight = weight;
            this.value = value;
        }

        // 元组隐式转换：支持 ("权重, 值") 直接写：
        public static implicit operator ProbEntry<T>((float weight, T value) e) => new(e.weight, e.value);
    }
}