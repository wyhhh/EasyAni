using EasyAniLib;
using UnityEngine;

internal static class MonoCommon
{
    internal const string AdvancedTooltip = "高级设置"
        , AutoFindParent = "自动查找的父级是？如果为 null 则表示当前物体";
    
    /// <summary>
    /// 按 <see cref="MoveTarget"/> 解析出传给 Ani 的 target 对象。
    /// Transform 返回 null；Rigidbody / Rigidbody2D 返回对应组件。
    /// 引用为空时自动 GetComponent，仍找不到则抛异常。
    /// </summary>
    /// <param name="mono">调用方组件，用于取 GameObject、名字和报错上下文。</param>
    /// <param name="target">移动目标类型。</param>
    /// <param name="rb">Rigidbody 引用，可为空，为空时自动获取。</param>
    /// <param name="rb2d">Rigidbody2D 引用，可为空，为空时自动获取。</param>
    /// <param name="method">调用方方法名，用于报错信息。</param>
    // 在 MonoCommon 里新增重载（保留原签名兼容旧调用）
    internal static object ResolveMoveTarget(MonoBehaviour owner, MoveTarget target,
        ref Rigidbody rb, ref Rigidbody2D rb2d, ref RectTransform rts, string monoName)
    {
        switch (target)
        {
            case MoveTarget.Rigidbody:
                if (rb == null) rb = owner.GetComponent<Rigidbody>();
                if (rb == null) throw Log.NewMissingComponentException($"{monoName} ：target = Rigidbody 但未找到 Rigidbody 组件");
                return rb;

            case MoveTarget.Rigidbody2D:
                if (rb2d == null) rb2d = owner.GetComponent<Rigidbody2D>();
                if (rb2d == null) throw Log.NewMissingComponentException($"{monoName} ：target = Rigidbody2D 但未找到 Rigidbody2D 组件");
                return rb2d;

            case MoveTarget.RectTransform:
                if (rts == null) rts = owner.GetComponent<RectTransform>();
                if (rts == null) throw Log.NewMissingComponentException($"{monoName} ：target = RectTransform 但未找到 RectTransform 组件");
                return rts;

            default:
                return null; // Transform
        }
    }
}