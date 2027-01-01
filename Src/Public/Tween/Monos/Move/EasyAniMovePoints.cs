using UnityEngine;

namespace EasyAniLib
{
    /// <summary>MovePoints 的移动目标类型。</summary>
    public enum MoveTarget
    {
        /// <summary>写 Transform.position / localPosition。</summary>
        Transform,

        /// <summary>走 Rigidbody.MovePosition（FixedUpdate）。</summary>
        Rigidbody,

        /// <summary>走 Rigidbody2D.MovePosition（FixedUpdate，z 被忽略）。</summary>
        Rigidbody2D,

        /// <summary>走 RectTransform.anchoredPosition。</summary>
        RectTransform
    }

    /// <summary>
    /// 在 Inspector 中配置一组点，自动开始 MovePoints 顺序移动。
    /// 支持手动指定点集，或者自动遍历某个父物体下的所有子物体作为点。
    /// 自动模式下按子物体顺序依次作为点，不需要命名。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-MovePoints")]
    public class EasyAniMovePoints : MonoBehaviour
    {
        [Tooltip("是否根据父物体下的子物体自动查找点集？按子物体顺序依次作为点。")]
        public bool autoFind = true;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public Transform parent;

        [Tooltip("手动模式下的点集。至少 3 个点。")]
        public Transform[] points;

        // ---------------- 移动目标 ----------------

        [Tooltip("移动目标类型。Transform：写 position；RectTransform：写 anchoredPosition；Rigidbody / Rigidbody2D：走 MovePosition。")]
        public MoveTarget target = MoveTarget.Transform;

        [Tooltip("target = Rigidbody 时使用。留空则自动从当前物体获取。")]
        public Rigidbody rb;

        [Tooltip("target = Rigidbody2D 时使用。留空则自动从当前物体获取。")]
        public Rigidbody2D rb2d;

        [Tooltip("target = RectTransform 时使用。留空则自动从当前物体获取。")]
        public RectTransform rts;

        // ---------------- 运动参数 ----------------

        [Tooltip("每段移动的持续时间（秒）。")]
        public float time = 1f;

        [Tooltip("循环次数。-1 表示无限循环。")]
        public int rounds = -1;

        [Space(10)]
        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;
        
        [Tooltip("是否使用local本地坐标，在使用 Transform Target 时生效")]
        public bool local;

        [Tooltip("是否闭环，即最后是否再从最后一个点回到第一个点。")]
        public bool close = true;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            if (autoFind) ResolveAutoPoints();
            else EnsureManualPoints();

            var moveTarget = MonoCommon.ResolveMoveTarget(
                this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniMovePoints));

            // MovePoints 本身不是一个 tween set：
            // points 是 Transform[]，走 params 重载：time/rounds/ease/close/target/config/arg 在前，points 在最后。
            ani = this.DoMovePointsTs(points,time, rounds, ease, close, moveTarget, local)
                .MonoSettings(nameof(EasyAniMovePoints), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        // 遍历父物体下的所有子物体作为点集（不需要命名）。
        void ResolveAutoPoints()
        {
            // 如果没有传则是当前元素的 ts：
            var ts = parent == null ? transform : parent;

            var count = ts.childCount;

            points = new Transform[count];

            for (var i = 0; i < count; i++)
                points[i] = ts.GetChild(i);
        }

        // 手动模式下检查点集是否已配置（数量是否 >= 3 交给 MovePoints 内部判断）。
        void EnsureManualPoints()
        {
            if (points == null)
                throw Log.NewMissingReferenceException($"{nameof(EasyAniMovePoints)} ：未配置点集");
        }
    }
}