using EasyAniLib;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

sealed class Roulette : MonoBehaviour
{
    public GameObject pointer;
    public Text text; 
    // 每一圈有多少时间，多少秒后开始执行减速（最终时间会加上加速时间）：
    public float roundTime, maxRotationTime;

    // 先初始化：
    void Awake() => EasyAni.Init();
    Ani rotAni;
    Group rouletteGroup;

    void Start()
    {
        // 开始播放：
        rouletteGroup = RouletteGroup().PlayCtrl();
    }

    Group RouletteGroup()
    {
        const float speedUpTime = 4f;
        const string groupName = "RouletteGroup";

        // 基础 tween 我们使用 rotate 360，很贴切，因为就是
        // 要旋转若干圈，但是 ease 只能对每轮生效，所以这里我们
        // 不用ease，转而使用 Speed Lerp 实现这个效果：
        rotAni = Ani.Stage(roundTime, pointer).Rotate360()
            // 开启reset on loop刷新每次的起始旋转值：
            .ResetOnStage()
            .OnPlay(_ => Log.Info($"「{Time.frameCount}」 开始轮盘！"))
            // 添加到group中方便统一控制
            .Group(groupName)
            // 然后我们让这个字体yoyo的效果：
            .WithStart(Ani.Stage(0.25f).FontSize(text, 42, 60).LoopYoyo());

        // 开始时执行加速：
        // 这里需要改到Owned防止过期：
        return rotAni.SpeedLerp(0, 4, speedUpTime).EaseInSine()
            // 然后我们再新建一个阶段开始随机中间的持续旋转时间：
            .Stage(Ani.MinTime)
            .OnStageStart(c =>
            {
                // 在阶段开始时随机下delay，以达到中间持续时间随机的效果：
                c.ani.duration = Random.Range(Ani.MinTime, c.arg.maxRotationTime);
                Log.Info($"「{Time.frameCount}」 中间旋转随机时间为：{c.ani.duration:f2}");
            }, this)
            // 这里我们不用自带的完成事件而用With方便统一控制：
            .With(
                // 开始减速：
                rotAni.SpeedLerp(4, 0, speedUpTime)
                    .Name("speed lerp1")
                    .EaseOutSine().OnComplete(c_ =>
                
                {
                    // 这个减速完成后停止轮盘：
                    c_.arg.rotAni.Stop();
                    var angles = c_.arg.rotAni.ts.eulerAngles.z;
                    Log.Info($"「{Time.frameCount}」 最终随机的角度是：{angles:f2}°");

                    switch (angles)
                    {
                        case < 30: Log.Info($"「{Time.frameCount}」 恭喜你获得大奖！"); break;
                        case < 90: Log.Info($"「{Time.frameCount}」 恭喜你获得二等奖！"); break;
                        case < 180: Log.Info($"「{Time.frameCount}」 恭喜你获得三等奖！"); break;
                        default: Log.Info($"「{Time.frameCount}」 恭喜你获得安慰奖！"); break;
                    }

                }, this).Name("PointerSpeedDown"))
            .Group(groupName)
            .Name("SpeedCtrler").group;
    }

    float speed = 1;

    void Update()
    {
        // 同时监控控制和速度：
        rouletteGroup.ListenCtrlKeys();
        rouletteGroup.ListenSpeedKeys(ref speed);
    }
}