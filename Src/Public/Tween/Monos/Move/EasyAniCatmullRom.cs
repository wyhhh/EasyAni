using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 在 Inspector 中配置一条 Catmull-Rom 样条（用 Transform 作为控制点），
    /// 自动开始沿其移动。支持自动遍历某个父物体下的所有子物体作为控制点。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-CatmullRom")]
    public class EasyAniCatmullRom : MonoBehaviour
    {
        [Tooltip("是否根据父物体下的子物体自动查找控制点？按子物体顺序依次作为控制点。")]
        public bool autoFind = true;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public Transform parent;

        [Tooltip("手动模式下的控制点。至少 2 个。")]
        public Transform[] points;

        [Tooltip("是否闭环。")]
        public bool closed;

        [Tooltip("张力。默认 0.5（标准 Catmull-Rom）。0 更平，越大越甩。")]
        public float tension = 0.5f;

        // ---------------- 移动目标 ----------------

        [Tooltip("移动目标类型。Transform：写 position；RectTransform：写 anchoredPosition；Rigidbody / Rigidbody2D：走 MovePosition。")]
        public MoveTarget target = MoveTarget.Transform;

        [Tooltip("target = Rigidbody 时使用。留空则自动从当前物体获取。")]
        public Rigidbody rb;

        [Tooltip("target = Rigidbody2D 时使用。留空则自动从当前物体获取。")]
        public Rigidbody2D rb2d;

        [Tooltip("target = RectTransform 时使用。留空则自动从当前物体获取。")]
        public RectTransform rts;

        // ---------------- 采样参数 ----------------

        [Tooltip("弧长表采样段数。用于匀速版。默认 200。")]
        public int arcSamples = Shape.ArcSamples;

        [Space(10)]
        [Tooltip("是否使用参数版（非匀速）。勾上则不走弧长表，按参数 t 走。")]
        public bool useArcTable;

        // ---------------- 运动参数 ----------------

        [Tooltip("每段移动的持续时间（秒）。")]
        public float time = 1f;

        [Tooltip("循环次数。-1 表示无限循环。")]
        public int rounds = -1;

        [Space(10)]
        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;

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
            if (autoFind) ResolveAutoPoints();
            else EnsureManualPoints();

            var moveTarget = MonoCommon.ResolveMoveTarget(this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniCatmullRom));

            ani = BuildAni(moveTarget).TweenSetRaw(false)
                .EaseMode(ease).Loop(rounds).Backwards(reverse)
                .MonoSettings(nameof(EasyAniCatmullRom), advanced);
            Log.Info($"1");
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        Ani BuildAni(object moveTarget) => this.DOCatmullRomTs(points, closed, arcSamples, tension, useArcTable, local, moveTarget, time);

        // 遍历父物体下的所有子物体作为控制点（不需要命名）。
        void ResolveAutoPoints()
        {
            var ts = parent == null ? transform : parent;

            var count = ts.childCount;

            points = new Transform[count];

            for (var i = 0; i < count; i++)
                points[i] = ts.GetChild(i);
        }

        // 手动模式下检查点集是否已配置。
        void EnsureManualPoints()
        {
            if (points == null)
                throw Log.NewMissingReferenceException($"{nameof(EasyAniCatmullRom)} ：未配置控制点");
        }
    }
}