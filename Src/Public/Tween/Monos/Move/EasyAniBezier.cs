using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 在 Inspector 中配置一条贝塞尔曲线（引用 BezierSO），自动开始沿其移动。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-Bezier")]
    public class EasyAniBezier : MonoBehaviour
    {
        [Tooltip("贝塞尔曲线资产。")]
        public BezierSO curve;

        [Tooltip("是否使用参数版（非匀速）。勾上则不走弧长表，按参数 t 走。")]
        public bool useArcTable;

        [Tooltip("弧长表采样段数。用于匀速版。默认 200。")]
        public int arcSamples = Shape.ArcSamples;

        // ---------------- 移动目标 ----------------
        [Space(10)]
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

        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;

        [Space(10)]
        [Tooltip("是否使用局部坐标（localPosition）。")]
        public bool local;

        [Tooltip("是否反向。")]
        public bool reverse;

        // ---------------- 其他 ----------------

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            if (curve == null)
                throw Log.NewMissingReferenceException($"{nameof(EasyAniBezier)} ：未配置 {nameof(curve)}");

            var moveTarget = MonoCommon.ResolveMoveTarget(this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniBezier));

            ani = BuildAni(moveTarget).TweenSetRaw(false)
                .EaseMode(ease).Loop(rounds)
                .Backwards(reverse)
                .MonoSettings(nameof(EasyAniBezier), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        Ani BuildAni(object moveTarget) => this.DOBezier(curve, arcSamples, useArcTable,local, moveTarget, time);
    }
}