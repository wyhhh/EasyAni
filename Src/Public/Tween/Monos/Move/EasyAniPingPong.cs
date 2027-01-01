using System;
using UnityEngine;

// Mono文件夹下的文件都是可以直接拖动到一个游戏物体上的，然后直接配置方便使用：
namespace EasyAniLib
{
    /// <summary>
    /// 在 Inspector 中配置 A、B 两点和时间，自动开始 PingPong 往返运动。
    /// 支持手动指定 Transform，或者通过子物体名字自动查找。
    /// </summary>
    [AddComponentMenu("EasyAni/Move/EasyAni-PingPong")]
    public class EasyAniPingPong : MonoBehaviour
    {
        [Tooltip("是否根据子物体名字自动查找 A、B 点？")]
        public bool autoFind = true;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public Transform parent;

        [Tooltip("端点 A。")]
        public Transform a;

        [Tooltip("端点 B。")]
        public Transform b;

        // ---------------- 移动目标 ----------------

        [Tooltip("移动目标类型。Transform：写 position；RectTransform：写 anchoredPosition；Rigidbody / Rigidbody2D：走 MovePosition。")]
        public MoveTarget target = MoveTarget.Transform;

        [Tooltip("target = Rigidbody 时使用。留空则自动从当前物体获取。")]
        public Rigidbody rb;

        [Tooltip("target = Rigidbody2D 时使用。留空则自动从当前物体获取。")]
        public Rigidbody2D rb2d;

        [Tooltip("target = RectTransform 时使用。留空则自动从当前物体获取。")]
        public RectTransform rts;

        [Space(10)]
        [Tooltip("缓动类型。")]
        public Ease ease = Ease.Linear;

        [Tooltip("循环次数。-1 表示无限循环。")]
        public int rounds = -1;

        [Tooltip("从 A 到 B 的持续时间（秒）。")]
        public float time = 1f;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Start()
        {
            if (autoFind) ResolveAutoPoints();
            else EnsureManualPoints();

            var moveTarget = MonoCommon.ResolveMoveTarget(
                this, target, ref rb, ref rb2d, ref rts, nameof(EasyAniPingPong));

            // 这里注意ping pong本身不是一个tween set的：
            ani = this.DoPingPong(a.position, b.position, ease, rounds, time, moveTarget)
                .MonoSettings(nameof(EasyAniPingPong), advanced);
        }

        /// <summary>
        /// 在 enable / disable 事件时默认都是 暂停 / 重启：
        /// </summary>
        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        // 通过子物体名字自动查找 A、B 点。
        void ResolveAutoPoints()
        {
            // 如果没有传则是当前元素的ts：
            var ts = parent == null ? transform : parent;

            var aTs = ts.Find("A");
            if (aTs == null) throw Log.NewMissingReferenceException($"{nameof(EasyAniPingPong)} ：在 游戏物体 {ts.name} 中找不到A点");

            var bTs = ts.Find("B");
            if (bTs == null) throw Log.NewMissingReferenceException($"{nameof(EasyAniPingPong)} ：在 游戏物体 {ts.name} 中找不到B点");

            a = aTs;
            b = bTs;
        }

        // 手动模式下检查 A、B 是否已配置。
        void EnsureManualPoints()
        {
            if (a == null) throw Log.NewMissingReferenceException($"{nameof(EasyAniPingPong)} ：未配置端点 A");
            if (b == null) throw Log.NewMissingReferenceException($"{nameof(EasyAniPingPong)} ：未配置端点 B");
        }
    }
}