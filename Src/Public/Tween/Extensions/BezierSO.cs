using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 切线模式（和 Unity / Maya / Unity Splines 保持一致）。
    /// </summary>
    public enum AniTangentMode
    {
        /// <summary>连续：入 / 出切线方向相反、长度独立。默认值。</summary>
        Continuous,
        /// <summary>自由：切线由用户指定，不自动计算。</summary>
        Free,
        /// <summary>镜像：入 / 出切线方向相反、长度相等（对称）。</summary>
        Mirrored,
        /// <summary>自动平滑：切线由邻居自动算（类似 Catmull-Rom）。</summary>
        Auto,
        /// <summary>自动平滑 + 防过冲：Auto 后限制在相邻极值内。</summary>
        Clamped,
        /// <summary>线性：切线指向邻居，接近折线。</summary>
        Linear,
        /// <summary>常量 / 阶梯：切线为 0，保持当前值到下一关键帧。</summary>
        Constant,
        /// <summary>水平：切线为 0，在关键帧处悬停。</summary>
        Flat,
        /// <summary>断开：入 / 出切线完全独立。</summary>
        Broken,
        /// <summary>固定：编辑值时切线角度不变。</summary>
        Fixed,
        /// <summary>高原：值保持一段再变化。</summary>
        Plateau,
    }

    /// <summary>
    /// 控制点数据（可序列化）。
    /// </summary>
    [Serializable]
    public struct AniControlPoint
    {
        /// <summary>点的位置。</summary>
        public Vector3 position;
        /// <summary>入控制柄（相对于 position）。</summary>
        public Vector3 inTangent;
        /// <summary>出控制柄（相对于 position）。</summary>
        public Vector3 outTangent;
        /// <summary>入切线模式。</summary>
        public AniTangentMode inMode;
        /// <summary>出切线模式。</summary>
        public AniTangentMode outMode;

        public AniControlPoint(Vector3 pos, float tangentLength = 1f)
        {
            position = pos;
            inTangent = -Vector3.right * tangentLength;
            outTangent = Vector3.right * tangentLength;
            inMode = AniTangentMode.Continuous;
            outMode = AniTangentMode.Continuous;
        }
    }
    /// <summary>
    /// 贝塞尔曲线数据（ScriptableObject）。
    /// 支持全部切线模式，弧长参数化用 ArcTable（二分 + 插值）。
    /// </summary>
    [CreateAssetMenu(fileName = "BezierSO", menuName = "EasyAni/BezierSO")]
    public class BezierSO : ScriptableObject, IDisposable
    {
        [Tooltip("控制点。至少 2 个。")]
        public List<AniControlPoint> points = new();
        [Tooltip("是否闭环。")]
        public bool closed;

        // 最近一次获取/构建的弧长表，方便高频访问：
        public ArcTable arcTable { get; private set; }

        // 曲线颜色（编辑器用）：
        public Color curveColor = new(0, 1, 0, 0.8f);
        public Color pointColor = Color.white;

        // ---------------- 脏标记 / 弧长表缓存 ----------------
        [NonSerialized]
        bool _tangentDirty = true;
        [NonSerialized]
        int _lastArcSamples = -1;

        // 按 arcSamples 缓存的弧长表：
        [NonSerialized]
        readonly Dictionary<int, ArcTable> _arcTables = new(1);
        
        /// <summary>
        /// 初始位置是？如果数据为空那么将抛出异常：
        /// </summary>
        public Vector3 initPos => points[0].position;

        /// <summary>
        /// 获得当前的总弧长，会先构建弧长表：
        /// </summary>
        public float  GetTotalLen(int arcSamples = Shape.ArcSamples)
        {
            BuildArcTable(arcSamples);
            return arcTable.totalLen;
        }

        /// <summary>
        /// 直接构建弧长表，如果已经有了对应 samples 的版本，那么
        /// 直接返回：
        /// </summary>
        public void BuildArcTable(int arcSamples = Shape.ArcSamples) => GetOrBuildArcTable(arcSamples);

        /// <summary>标记切线脏，并清空所有弧长表缓存（下次按需重建）。</summary>
        public void MarkDirty()
        {
            _tangentDirty = true;
            ClearArcTables();
        }
        // ---------- 驱动层：泛型 arg 透传，回调是静态方法（无闭包） ----------

        /// <summary>按参数 t / 弧长遍历，每个采样点回调 (index, position, arg)。状态通过泛型显式传入，避免闭包。</summary>
        public void SampleCore<T>(Action<int, Vector3, T> cb, T arg, int resolution = Shape.ArcSamples,
            bool useArcTable = true, int arcSamples = Shape.ArcSamples)
        {
            var table = useArcTable ? GetOrBuildArcTable(arcSamples) : null;

            for (var i = 0; i <= resolution; i++)
            {
                var t = table?.TAtDistance(i / (float)resolution) ?? i / (float)resolution;

                cb(i, Eval(t), arg);
            }
        }

        /// <summary>
        /// 同上，额外把切线一起回调出来；normalized 由驱动决定，不进 arg。
        /// 参数为(index, pos, tan, arg)：
        /// </summary>
        public void SampleCoreWithTangent<T>(Action<int, Vector3, Vector3, T> cb, T arg,
            int resolution = Shape.ArcSamples, bool useArcTable = true, int arcSamples = Shape.ArcSamples, bool normalized = false)
        {
            var table = useArcTable ? GetOrBuildArcTable(arcSamples) : null;

            for (var i = 0; i <= resolution; i++)
            {
                var t = table?.TAtDistance(i / (float)resolution) ?? i / (float)resolution;

                var pos = Eval(t);
                var tan = normalized ? EvalTangentNormalized(t) : EvalTangent(t);

                cb(i, pos, tan, arg);
            }
        }

        /// <summary>
        /// 根据 samples 获得位置样本数组：
        /// </summary>
        public Vector3[] GetSamples(int resolution = Shape.ArcSamples, bool useArcTable = true, int arcSamples = Shape.ArcSamples)
        {
            var samples = new Vector3[resolution + 1];

            SampleCore(static (i, pos, arr) => arr[i] = pos, samples, resolution, useArcTable, arcSamples);

            return samples;
        }

        /// <summary>
        /// 根据 samples 获得位置和切线样本数组：
        /// </summary>
        public (Vector3 position, Vector3 tangent)[] GetSamplesWithTangents(int resolution = Shape.ArcSamples,
            bool useArcTable = true, int arcSamples = Shape.ArcSamples, bool normalized = false)
        {
            var samples = new (Vector3 position, Vector3 tangent)[resolution + 1];

            SampleCoreWithTangent(static (i, pos, tan, arr) => arr[i] = (pos, tan), samples,
                resolution, useArcTable, arcSamples, normalized);

            return samples;
        }

        /// <summary> 自动按弧长表计算点坐标：</summary>
        public Vector3 EvalAtDistance(float t, int arcSamples = Shape.ArcSamples) =>
            Eval(GetOrBuildArcTable(arcSamples).TAtDistance(t));

        /// <summary>获取曲线上参数 t（0-1）处的点。非匀速。</summary>
        public Vector3 Eval(float t)
        {
            EnsureTangents();

            if (points.Count < 2) return Vector3.zero;

            if (closed)
            {
                var segCount = points.Count;
                var segLen = 1f / segCount;
                var seg = Mathf.FloorToInt(t * segCount);
                var segT = (t - seg * segLen) / segLen;

                var p1 = seg % points.Count;
                var p2 = (seg + 1) % points.Count;

                return GetSegmentPoint(p1, p2, segT);
            }
            else
            {
                switch (t)
                {
                    case <= 0f: return points[0].position;
                    case >= 1f: return points[^1].position;
                }

                var segCount = points.Count - 1;
                var segLen = 1f / segCount;
                var seg = Mathf.FloorToInt(t * segCount);
                var segT = (t - seg * segLen) / segLen;

                return GetSegmentPoint(seg, seg + 1, segT);
            }
        }

        /// <summary>
        /// 获取曲线上参数 t（0-1）处的切线（未归一化，长度是“速度”）。
        /// 解析导数，精确。
        /// </summary>
        public Vector3 EvalTangent(float t)
        {
            EnsureTangents();

            if (points.Count < 2) return Vector3.zero;

            if (closed)
            {
                var segCount = points.Count;
                var segLen = 1f / segCount;
                var seg = Mathf.FloorToInt(t * segCount);
                var segT = (t - seg * segLen) / segLen;

                var p1 = seg % points.Count;
                var p2 = (seg + 1) % points.Count;

                return GetSegmentTangent(p1, p2, segT);
            }
            else
            {
                switch (t)
                {
                    case <= 0f: return GetSegmentTangent(0, 1, 0f);
                    case >= 1f: return GetSegmentTangent(points.Count - 2, points.Count - 1, 1f);
                }

                var segCount = points.Count - 1;
                var segLen = 1f / segCount;
                var seg = Mathf.FloorToInt(t * segCount);
                var segT = (t - seg * segLen) / segLen;

                return GetSegmentTangent(seg, seg + 1, segT);
            }
        }

        /// <summary>
        /// 获取曲线上参数 t（0-1）处的切线（归一化，单位向量）。
        /// 切线长度为 0 时返回 <see cref="Vector3.zero"/>。
        /// </summary>
        public Vector3 EvalTangentNormalized(float t)
        {
            var tangent = EvalTangent(t);

            return tangent.sqrMagnitude < 1e-10f ? Vector3.zero : tangent.normalized;
        }

        /// <summary>
        /// 获取曲线上参数 t 处的“上向量”（垂直于切线，用于 3D 沿曲线排列）。
        /// 用切线 × 世界 up 叉乘，便宜但曲线接近垂直时退化。
        /// 如果需要更稳的 up，让用户传参考方向。
        /// </summary>
        public Vector3 EvalUpVector(float t, Vector3 referenceUp = default)
        {
            if (referenceUp == default) referenceUp = Vector3.up;

            var tangent = EvalTangentNormalized(t);
            if (tangent.sqrMagnitude < 1e-10f) return referenceUp;

            // right = tangent × up
            var right = Vector3.Cross(tangent, referenceUp);

            if (right.sqrMagnitude < 1e-10f)
            {
                // tangent 和 referenceUp 平行，换一个参考方向
                referenceUp = Mathf.Abs(tangent.y) > 0.99f ? Vector3.right : Vector3.up;
                right = Vector3.Cross(tangent, referenceUp);
            }

            // up = right × tangent（重新正交化）
            return Vector3.Cross(right.normalized, tangent).normalized;
        }

        Vector3 GetSegmentTangent(int i1, int i2, float t)
        {
            var p1 = points[i1];
            var p2 = points[i2];

            var p0 = p1.position;
            var p3 = p2.position;
            var p1Out = p1.position + p1.outTangent;
            var p2In = p2.position + p2.inTangent;

            var u = 1f - t;

            // B'(t) = 3u²(P1-P0) + 6ut(P2-P1) + 3t²(P3-P2)
            return 3f * u * u * (p1Out - p0) +
                   6f * u * t * (p2In - p1Out) +
                   3f * t * t * (p3 - p2In);
        }

        /// <summary>
        /// Dispose 主要用于清空 ArcTables：
        /// </summary>
        public void Dispose() => ClearArcTables();

        /// <summary>
        /// 重新构建设定的切线模式：
        /// </summary>
        public void RebuildTangents()
        {
            var n = points.Count;

            if (n < 2)
            {
                _tangentDirty = false;
                return;
            }

            for (var i = 0; i < n; i++)
            {
                var cur = points[i];
                var prev = points[GetPrevIndex(i)];
                var next = points[GetNextIndex(i)];

                var outT = ComputeOutTangent(cur, prev, next);
                var inT = ComputeInTangent(cur, prev, next);

                (inT, outT) = ApplyRelation(cur, inT, outT);

                cur.inTangent = inT;
                cur.outTangent = outT;
                points[i] = cur;
            }

            _tangentDirty = false;
        }

        public void EnsureTangents()
        {
            if (_tangentDirty) RebuildTangents();
        }

        void ClearArcTables()
        {
            if (_arcTables.Count == 0)
            {
                arcTable = null;
                _lastArcSamples = -1;
                return;
            }

            foreach (var t in _arcTables.Values)
                t.Return();

            _arcTables.Clear();

            arcTable = null;
            _lastArcSamples = -1;
        }

        // ---------------- 弧长表（SO 缓存） ----------------

        /// <summary>
        /// 获取（或按需构建）指定 <paramref name="arcSamples"/> 的弧长表。
        /// <para/>表归 SO 所有，Tween 不要归还；切线/控制点变化由 <see cref="MarkDirty"/> 清空。
        /// </summary>
        internal ArcTable GetOrBuildArcTable(int arcSamples = Shape.ArcSamples)
        {
            // 先看“最近使用的表”是否就是这次要的：
            if (arcTable != null && _lastArcSamples == arcSamples)
                return arcTable;

            if (_arcTables.TryGetValue(arcSamples, out var table))
            {
                arcTable = table;
                _lastArcSamples = arcSamples;
                return table;
            }

            EnsureTangents();

            table = ArcTable.Spawn((t, c) => c.Eval(t), this, arcSamples);
            _arcTables[arcSamples] = table;

            arcTable = table;
            _lastArcSamples = arcSamples;

            return table;
        }

        static Vector3 ComputeOutTangent(in AniControlPoint cur, in AniControlPoint prev, in AniControlPoint next)
        {
            return cur.outMode switch
            {
                AniTangentMode.Auto => (next.position - prev.position) * 0.5f,
                AniTangentMode.Free => cur.outTangent,
                AniTangentMode.Clamped => ComputeClamped(cur, prev, next, true),
                AniTangentMode.Linear => next.position - cur.position,
                AniTangentMode.Constant => Vector3.zero,
                AniTangentMode.Flat => Vector3.zero,
                AniTangentMode.Fixed => cur.outTangent,
                AniTangentMode.Plateau => ComputePlateau(cur, prev, next, true),
                _ => cur.outTangent,
            };
        }

        static Vector3 ComputeInTangent(in AniControlPoint cur, in AniControlPoint prev, in AniControlPoint next)
        {
            return cur.inMode switch
            {
                AniTangentMode.Auto => (prev.position - next.position) * 0.5f,
                AniTangentMode.Free => cur.inTangent,
                AniTangentMode.Clamped => ComputeClamped(cur, prev, next, false),
                AniTangentMode.Linear => prev.position - cur.position,
                AniTangentMode.Constant => Vector3.zero,
                AniTangentMode.Flat => Vector3.zero,
                AniTangentMode.Fixed => cur.inTangent,
                AniTangentMode.Plateau => ComputePlateau(cur, prev, next, false),
                _ => cur.inTangent,
            };
        }

        static Vector3 ComputeClamped(in AniControlPoint cur, in AniControlPoint prev, in AniControlPoint next, bool isOut)
        {
            var auto = isOut
                ? (next.position - prev.position) * 0.5f
                : (prev.position - next.position) * 0.5f;

            var dPrev = cur.position - prev.position;
            var dNext = next.position - cur.position;

            if (Vector3.Dot(dPrev, dNext) >= 0f)
                return Vector3.zero;

            return auto;
        }

        static Vector3 ComputePlateau(in AniControlPoint cur, in AniControlPoint prev, in AniControlPoint next, bool isOut)
        {
            var auto = isOut
                ? (next.position - prev.position) * 0.5f
                : (prev.position - next.position) * 0.5f;

            return auto * 0.5f;
        }

        static (Vector3 inT, Vector3 outT) ApplyRelation(in AniControlPoint cur, Vector3 inT, Vector3 outT)
        {
            switch (cur.outMode)
            {
                case AniTangentMode.Mirrored:
                    if (inT.sqrMagnitude > 1e-10f) outT = -inT;
                    else inT = -outT;
                    break;

                case AniTangentMode.Continuous:
                    if (outT.sqrMagnitude > 1e-10f && inT.sqrMagnitude > 1e-10f)
                    {
                        var inLen = inT.magnitude;
                        var outLen = outT.magnitude;
                        var dir = outT.normalized;
                        inT = -dir * inLen;
                        outT = dir * outLen;
                    }

                    break;

                case AniTangentMode.Broken:
                    break;
            }

            return (inT, outT);
        }

        int GetPrevIndex(int i)
        {
            var n = points.Count;
            if (i > 0) return i - 1;

            return closed ? n - 1 : 0;
        }

        int GetNextIndex(int i)
        {
            var n = points.Count;
            if (i < n - 1) return i + 1;

            return closed ? 0 : n - 1;
        }

        Vector3 GetSegmentPoint(int i1, int i2, float t)
        {
            var p1 = points[i1];
            var p2 = points[i2];

            var p0 = p1.position;
            var p3 = p2.position;
            var p1Out = p1.position + p1.outTangent;
            var p2In = p2.position + p2.inTangent;

            var u = 1f - t;
            var tt = t * t;
            var uu = u * u;
            var uuu = uu * u;
            var ttt = tt * t;

            return uuu * p0 +
                   3f * uu * t * p1Out +
                   3f * u * tt * p2In +
                   ttt * p3;
        }
        
        void OnEnable() => MarkDirty();
        void OnValidate() => MarkDirty();
        void OnDisable() => ClearArcTables();
    }
}