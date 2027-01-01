using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 从当前旋转出发，在 from 和 to 两个欧拉角之间做往返旋转。
    /// </summary>
    [AddComponentMenu("EasyAni/Rotate/EasyAni-RotatePingPong")]
    public class EasyAniRotatePingPong : MonoBehaviour
    {
        [Tooltip("起始欧拉角是？")]
        public Vector3 from;

        [Tooltip("目标欧拉角是？")]
        public Vector3 to;

        [Tooltip("缓动类型是？")]
        public Ease ease = Ease.InOutSine;

        [Tooltip("往复次数。-1 表示无限循环。")]
        public int times = -1;

        [Tooltip("从一个端点到另一个端点的持续时间（秒）。")]
        public float time = 1f;

        /// <summary>
        /// 是否只做 from ↔ to 的 Yoyo 往复，而不处理“从当前旋转先补到 from”的过程，
        /// 因为这个过程本质是使用<see cref="Quaternion.Angle"/>获得最短路径，所以在
        /// 角度不同终边相同时不能正确处理方向，这时可以开启这个模式直接从A点开始运动。
        /// true：直接从 from 开始往返。
        /// false：若当前不在 from，会先转到 from，再开始往返。
        /// </summary>
        [Tooltip("是否只做 from ↔ to 的 Yoyo 往复，不处理从当前旋转先补到 from 的过程？如果第一段不准确，那么请勾选这项。")]
        public bool yoyoOnly;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            if (yoyoOnly)
                ani = this.DORotateYoyo(from, to, ease, times, time)
                    .TweenSet(false).MonoSettings(nameof(EasyAniRotatePingPong), advanced);
            else
                ani = this.DoRotatePingPong(from, to, ease, times, time)
                    .MonoSettings(nameof(EasyAniRotatePingPong), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();
    }
}