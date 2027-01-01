using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// 简单的旋转组件。
    /// 在 Start 时自动开始，每 time 秒绕指定轴旋转 angle 度，并指定旋转轮数。
    /// </summary>
    [AddComponentMenu("EasyAni/Rotate/EasyAni-RotateSeamless")]
    public class EasyAniRotateSeamless : MonoBehaviour
    {
        [Tooltip("每轮旋转的角度。每个轴独立配置。")]
        public Vector3 offset = new(0, 0, 100);

        [Tooltip("每次转动的时间（秒）。")]
        public float time = 0.2f;

        [Tooltip("需要转动多少轮？-1 为无限转动。")]
        public int rounds = -1;

        [Tooltip("转动的缓动类型是？")]
        public Ease ease = Ease.Linear;

        [Tooltip("是否使用欧拉角进行旋转？默认为 true。")]
        public bool euler = true;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            ani = this.DORotateSeamless(offset, rounds, ease, euler, time)
                .TweenSet(false).MonoSettings(nameof(EasyAniRotateSeamless), advanced);
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();
    }
}