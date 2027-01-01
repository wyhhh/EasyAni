namespace EasyAniLib
{
    // 这里是对 Ani 的工具扩展：
    partial class Tween
    {
        /// <summary>
        /// 在 <paramref name="time"/> 秒内，把 <paramref name="target"/> 的 <c>speed</c>
        /// 从 <paramref name="from"/> 线性插值到 <paramref name="to"/>。
        /// <para/>
        /// 本质是 <c>CustomFloat(from, to, time)</c> + 每帧写 <c>target.speed</c>，
        /// 用于平滑变速（加速、减速或任意速度区间过渡）。
        /// 参数通过 <c>Ctx</c>（<c>a1</c> 存 target、<c>b1</c> 存 includeWiths）传递，避免闭包分配。
        /// <para/>
        /// <paramref name="includeWiths"/> 为 <c>true</c> 时，每帧除了写 <paramref name="target"/> 自身，
        /// 还会通过 <c>ForEachWith</c> 递归地把同一个值写到所有 With 元素（含 Group 展开后的成员）。
        /// 默认 <c>false</c>，只改 <paramref name="target"/> 自身的 speed。
        /// <para/>
        /// 若 <paramref name="target"/> 无效（<see cref="Ani.isInvalid"/>），直接返回 <see cref="Ani.Null"/>，不创建动画。
        /// </summary>
        /// <param name="target">要修改 speed 的目标 Ani。</param>
        /// <param name="from">speed 起始值。</param>
        /// <param name="to">speed 目标值。</param>
        /// <param name="time">插值时长（秒）。</param>
        /// <param name="includeWiths">是否同时把该速度写到所有 With 元素。默认 <c>false</c>。</param>
        /// <returns>执行插值的 Ani；<paramref name="target"/> 无效时返回 <see cref="Ani.Null"/>。</returns>
        public static Ani SpeedLerp(this Ani target, float from, float to, float time = 1f, bool includeWiths = false) =>
            SpeedLerpImpl(target, from, to, time, includeWiths);

        /// <summary>
        /// 在 <paramref name="time"/> 秒内，把 <paramref name="target"/> 的 <c>speed</c>
        /// 从<b>当前值</b>插值到 <paramref name="to"/>。
        /// <para/>
        /// 等价于 <c>SpeedLerp(target, target.speed, to, time, includeWiths)</c>。
        /// 若 <paramref name="target"/> 无效，<c>from</c> 取 0。
        /// </summary>
        /// <param name="target">要修改 speed 的目标 Ani。</param>
        /// <param name="to">speed 目标值。</param>
        /// <param name="time">插值时长（秒）。</param>
        /// <param name="includeWiths">是否同时把该速度写到所有 With 元素。默认 <c>false</c>。</param>
        /// <returns>执行插值的 Ani；<paramref name="target"/> 无效时返回 <see cref="Ani.Null"/>。</returns>
        public static Ani SpeedTo(this Ani target, float to, float time = 1f, bool includeWiths = false) => target.SpeedLerp(target.isInvalid ? 0f : target.speed, to, time, includeWiths);
        
        /// <summary>
        /// 直接以 Tween 的方式启动 SpeedLerp：
        /// </summary>
        public static Ani DOSpeedLerp(this Ani target, float from, float to, float time = 1f, bool includeWiths = false) =>
            SpeedLerpImpl(target, from, to, time, includeWiths).DoRaw();
        
        /// <summary>
        /// 直接以 Tween 的方式启动 SpeedTo：
        /// </summary> 
        public static Ani DOSpeedTo(this Ani target, float to, float time = 1f, bool includeWiths = false) => 
            target.DOSpeedLerp(target.isInvalid ? 0f : target.speed, to, time, includeWiths);
        
    }

}