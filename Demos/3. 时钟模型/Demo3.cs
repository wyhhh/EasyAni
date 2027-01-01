using EasyAniLib;
using UnityEngine;
using UnityEngine.UI;

/*
 * 这个的实现比较简单，我们有snap，可以设置好对应数值
 * 即可达到时针的效果：
 */
public class Demo3 : MonoBehaviour
{
    // 秒针、分针
    public GameObject secHand, minHand;
    public Text secText, minText;
    void Awake() => EasyAni.Init();

    // 总的控制器：
    Group ctrler;

    void Start()
    {
        // 先重置：
        minHand.transform.rotation = Quaternion.identity;
        secText.text = "00";
        minText.text = "00";

        // 我们秒针算60秒，那么相当于60秒把360°跑完，那么每
        // 6°就是1秒：
        var secAni = secHand.DORotate360(Axis.NegZ, time: 60).Snap(z: 6);

        // 分针是12分钟总计720秒，那么每分钟就是360 / 12 = 30°:
        var minAni = minHand.DORotate360(Axis.NegZ, time: 720).Snap(z: 30);

        // 然后我们启动一个Timer每秒更新字样：
        var secTextTimer = Timer.RunEverySec(static c =>
        {
            // 先更新数字，再更新text：
            c.arg.text = $"{(++c.ani.ctx.i1) % 60:D2}";
        }, secText).ctx.I1(0).ani; // 这里用ctx保存变量

        // 对于分针，我们用text set 演示，从0-11插值，每一分钟一次
        // 因为是整数插值，所以不需要snap，同样的，设置format为D2：
        var minTextAni = minText.DOTextSet(0, 12, time: 12 * 60).Format("D2").Loop();

        // 这里我们用Group来装载整体，注意 Group 只能添加 Ani：
        ctrler = Group.Make(secAni, minAni, secTextTimer, minTextAni);

        // 或者用Container：
        // Ani ctrler = Anis.Container(secAni, minAni, secTextTimer, minTextAni);
    }

    float speed = 1;

    // 监听速度：
    void Update() => ctrler.ListenSpeedKeys(ref speed);
}