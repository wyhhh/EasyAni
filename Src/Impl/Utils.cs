using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyAniLib
{
    partial class Utils
    {
        static T RandomDiffCore<L, T>(this L list, ref T last, int from = 0, int to = -1)
            where L : IList<T>
        {
            // 这里都需要设置last：
            if (list == null || list.Count == 0) return last = default;

            // 如果只有一个，那么返回第一个：
            // 这里可以不写，因为如果from / to是正确的，自然会走from == to：
            // if (list.Count == 1) return last = list[0];

            if (!ClampRange(list.Count, ref from, ref to, nameof(RandomDiff))) return last = default;

            // 这里就是只生成一个时，返回第一个，防止死循环：
            if (from == to) return last = list[0];

            var eq = EqualityComparer<T>.Default;
            T pick;

            do
            {
                pick = list[rng.Next(from, to + 1)];
            } while (eq.Equals(pick, last));

            return last = pick;
        }

        static T RandomCore<L, T>(this L list, int from = 0, int to = -1) where L : IList<T>
        {
            if (list == null || list.Count == 0)
                return default;

            return !ClampRange(list.Count, ref from, ref to, nameof(Random)) ? default :
                list[rng.Next(from, to + 1)];
        }

        static void ShuffleCore<L, T>(this L list, int from = 0, int to = -1)
            where L : IList<T>
        {
            if (list == null) return;
            if (!ClampRange(list.Count, ref from, ref to, nameof(Shuffle))) return;

            for (var i = to; i > from; i--)
            {
                var j = rng.Next(from, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        static int PartialShuffleCore<L, T>(this L list, int count, int from = 0, int to = -1)
            where L : IList<T>
        {
            if (list == null) return 0;
            if (!ClampRange(list.Count, ref from, ref to, nameof(PartialShuffle))) return 0;

            var rangeLen = to - from + 1;
            count = Mathf.Clamp(count, 0, rangeLen);

            for (var i = 0; i < count; i++)
            {
                var j = from + i + rng.Next(rangeLen - i);
                (list[from + i], list[j]) = (list[j], list[from + i]);
            }

            return count;
        }

        static T RandomWhereCore<L, T>(this L list, Func<T, bool> predicate, int from = 0, int to = -1)
            where L : IList<T>
        {
            if (list == null) return default;
            if (!ClampRange(list.Count, ref from, ref to, nameof(RandomWhere))) return default;

            int count = 0;

            for (var i = from; i <= to; i++)
                if (predicate(list[i]))
                    count++;

            if (count == 0) return default;

            int pick = rng.Next(count);

            for (var i = from; i <= to; i++)
            {
                var item = list[i];
                if (!predicate(item)) continue;

                if (pick-- == 0) return item;
            }

            return default;
        }

        /// <summary>
        /// 把 [from, to] 夹到合法范围；范围无效返回 false。
        /// <paramref name="to"/> 为 -1 时表示最后一个下标。
        /// </summary>
        static bool ClampRange(int count, ref int from, ref int to, string method)
        {
            if (count <= 0) return false;

            if (to < 0) to = count - 1;
            
            var (oldFrom, oldTo) = (from, to);

            from = Mathf.Clamp(from, 0, count - 1);
            to = Mathf.Clamp(to, 0, count - 1);

            // 如果不相等，给一个提示，说明clamp生效了：
            if (oldFrom != from || oldTo != to) 
                Log.Warning($"在调用 {nameof(Utils)}.{method} 时 {nameof(from)} 或 {nameof(to)} 超出范围，已修正到 0 和 count - 1");
            

            return from <= to;
        }

#region CameraInterpolate

        static (Transform camTs, Vector3 from, Vector3 to) AdjustZ(Camera cam, Vector3 to, Vector2? deadZone)
        {
            var camTs = cam.transform;
            var from = camTs.position;

            // 保持相机原有 Z 轴，避免 2D 场景中相机飞到奇怪的位置
            to.z = from.z;

            // 如果设置了死区，则在跟随前先应用死区
            if (deadZone.HasValue) to = ApplyDeadZone(from, to, deadZone.Value);

            return (camTs, from, to);
        }

        static Vector3 ApplyDeadZone(Vector3 from, Vector3 to, Vector2 deadZone)
        {
            var res = to;
            var delta = to - from;

            // X 轴死区：如果水平距离小于死区，则保持 X 不变
            if (Mathf.Abs(delta.x) < deadZone.x) res.x = from.x;

            // Y 轴死区：如果垂直距离小于死区，则保持 Y 不变
            if (Mathf.Abs(delta.y) < deadZone.y) res.y = from.y;
            return res;
        }

#endregion
    }
}