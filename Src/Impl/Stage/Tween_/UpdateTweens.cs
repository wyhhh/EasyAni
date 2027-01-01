using EasyAniLib;

partial class Stage
{
    // 就是在任何stage的任何状态下都可以调用：
    internal void UpdateTweensOnceInAnyState()
    {
        // 需要先把tween可能用到的compo初始化：
        core.InitUpdateTweens();
        UpdateTweensOnceManually();
    }

    // 所谓Manually，就是指可以不用在正常播放流中：
    // 手动的更新一帧：
    // 这里为什么需要stageBegin在同一周期内只更新一次，比如说move 开启了reset on play
    // 并且是相对起点，如果每次都是begin，那么当前位置就会偏移一帧，比如刚开始是0进度，
    // 那么如果本来在p0位置，更新后from变成了p0，因为是相对起点，lerp后位置还是p0，那么
    // 此时如果再初始化一次其实也不会变啦；但假如刚开始在p0，设置反向后初始进度
    // 是1，那么更新后from变成p1，除非p0p1相等，因为进度1更新后是到了to的位置，
    // 所以如果此时再调用一次move，from变成了p1，to还是p1，那么感觉就不对了，
    // 因为一开始你from只是在p0：
    // 同样的，像text add虽然每次新一轮时都需要依赖begin初始化数据，但是你连续update tweens
    // 两次为了达到更新到初始状态时也不需要两次都初始化数据，因为它们是幂等的，至于
    // 后面有没有tween或情况需要在连续两次update两次begin，那不暂不可知了，所以先这样：
    internal void UpdateTweensOnceManually() => UpdateTweensOnce(!cold.state.stageBeginInit);

}

partial class AniCore
{
    // 当需要调用update tweens时需要初始化的东西，因为是core上的初始化，所以
    // 放到core里：
    internal void InitUpdateTweens()
    {
        if (coreState == CoreState.Ready) InitTweenCompos();
    }
}