using System;
using EasyAniLib;

internal struct CycleSet
{
    // 这里只需要记录一个increase + 下面的四种情况
    // 并且默认下都为false，那么就是Restart：
    internal bool increase;
    // 本质就是四个bool的判断, 默认值全false刚好是Restart:
    internal bool oddEaseRev, evenEaseRev, oddTweenRev, evenTweenRev;

    // 手动设置对应bool：
    internal void SetCustom(bool oddEaseRev, bool evenEaseRev,
        bool oddTweenRev, bool evenTweenRev)
    {
        this.oddEaseRev = oddEaseRev;
        this.evenEaseRev = evenEaseRev;
        this.oddTweenRev = oddTweenRev;
        this.evenTweenRev = evenTweenRev;
    }

    internal void SetCycle(CycleMode cycleMode)
    {
        switch (cycleMode)
        {
            case CycleMode.Restart:
                oddEaseRev = false;
                evenEaseRev = false;
                oddTweenRev = false;
                evenTweenRev = false;
                break;
            case CycleMode.Increase:
                increase = true;
                return ;
            case CycleMode.Yoyo:
                oddEaseRev = false;
                evenEaseRev = false;
                oddTweenRev = false;
                evenTweenRev = true;
                break;
            case CycleMode.Rewind:
                oddEaseRev = false;
                evenEaseRev = true;
                oddTweenRev = false;
                evenTweenRev = false;
                break;
            case CycleMode.Mirror:
                oddEaseRev = false;
                evenEaseRev = true;
                oddTweenRev = false;
                evenTweenRev = true;
                break;
            case CycleMode.YoyoRev:
                oddEaseRev = false;
                evenEaseRev = false;
                oddTweenRev = true;
                evenTweenRev = false;
                break;
            case CycleMode.RewindRev:
                oddEaseRev = true;
                evenEaseRev = false;
                oddTweenRev = false;
                evenTweenRev = false;
                break;
            case CycleMode.MirrorRev:
                oddEaseRev = true;
                evenEaseRev = false;
                oddTweenRev = true;
                evenTweenRev = false;
                break;
            case CycleMode.YoyoBoth:
                oddEaseRev = false;
                evenEaseRev = false;
                oddTweenRev = true;
                evenTweenRev = true;
                break;
            case CycleMode.CrossRev:
                oddEaseRev = false;
                evenEaseRev = true;
                oddTweenRev = true;
                evenTweenRev = false;
                break;
            case CycleMode.CrossMirror:
                oddEaseRev = false;
                evenEaseRev = true;
                oddTweenRev = true;
                evenTweenRev = true;
                break;
            case CycleMode.CrossYoyo:
                oddEaseRev = true;
                evenEaseRev = false;
                oddTweenRev = false;
                evenTweenRev = true;
                break;
            case CycleMode.MirrorYoyo:
                oddEaseRev = true;
                evenEaseRev = false;
                oddTweenRev = true;
                evenTweenRev = true;
                break;
            case CycleMode.RewindBoth:
                oddEaseRev = true;
                evenEaseRev = true;
                oddTweenRev = false;
                evenTweenRev = false;
                break;
            case CycleMode.RewindMirror:
                oddEaseRev = true;
                evenEaseRev = true;
                oddTweenRev = false;
                evenTweenRev = true;
                break;
            case CycleMode.MirrorRewind:
                oddEaseRev = true;
                evenEaseRev = true;
                oddTweenRev = true;
                evenTweenRev = false;
                break;
            // 如果需要一直swap，即交换from to，那么使用这个就行了，所以不需要
            // 再搞一个swap bool设置。同样的invert也可以用cycle mode实现：
            case CycleMode.MirrorBoth:
                oddEaseRev = true;
                evenEaseRev = true;
                oddTweenRev = true;
                evenTweenRev = true;
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException(nameof(cycleMode), cycleMode, null);
#endif
        }

        // 默认false，这里最好写一下，因为可能调用两次这个方法，然后
        // 需要覆盖掉原值：
        increase = false;
    }

    public override string ToString() => $"[ {oddEaseRev} - {evenEaseRev} - {oddTweenRev} - {evenTweenRev} ]";
}
