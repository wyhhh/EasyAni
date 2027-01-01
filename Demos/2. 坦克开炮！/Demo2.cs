using System;
using System.Collections;
using EasyAniLib;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Plane = EasyAniLib.Plane;

/*
 * 这个例子很复杂，同时也展示了 EasyAni 强大的动画编排控制能力，
 * 如果你能全部搞懂用法，那你可以出师了 ：）
 */
public class Demo2 : MonoBehaviour
{
    // shellPrefab: 炮弹预制体
    public GameObject body, top, cannon, shellPrefab,
        linkPrefab, tipText;
    public Text speedText;

    public Transform cannonParent, firePoint, leftNodeCenter, rightNodeCenter, // 节点中心
        rightTrack, leftTrack;
    public GameObject[] wheels;
    public float bodyTime, wheelTime, cannonTime;
    public Vector3 shellFireOffset; // 炮弹开火的偏移是？

    // 履带的参数：
    public float trackTime = 5f, trackWidth = 8.5f,
        trackHeight = 3.2f, trackCornerRadius = 85;

    // 每边节点有多少个？
    public float linkCount = 20;

    Ani tank, cannonAni, bodyAni;
    // 记录下大炮的本地坐标，保证某些操作后还是那里：
    Vector3 cannonPos;

    // 我们先创建一个group name：
    const string trackLinksGroup = "TrackLinks";

    // 三种状态，前进，调头中，后退：
    enum State
    {
        Forward,
        TurnAround,
        Backward,
    }

    // 当前状态是？
    State state;

    // 这次我们采用默认初始化参数：
    void Awake() => EasyAni.Init();

    // 更新速度文本：
    void UpdateSpeedText() => speedText.text = $"当前速度：{speed}x";

    // 开始向前：
    void Start()
    {
        UpdateSpeedText();
        // 我们让这个文字一直交替透明显示，自动查找color组件：
        tipText.DOFadeTo(.5f, .8f).EaseOutSine().LoopYoyo();

        StartMoveForward();
    }

    void StartMoveForward()
    {
        /* 履带链节：*/
        var linksGroup = InstantiateTrackLinks(leftNodeCenter, leftTrack);
        // 这里只需要用一个group即可，因为它们都是在一个组：
        InstantiateTrackLinks(rightNodeCenter, rightTrack);

        /* 轮子旋转： */
        var wheelGroup = wheels.Build<Unit>(c =>
            //  注意这里不使用欧拉角，因为用欧拉旋转x轴才能达到效果（z轴本身旋转了90），并且在中间位置会出现摇摆旋转的情况
            Ani.Stage(wheelTime, c.go)
                .RotateSeamless(y: 100, euler: false)
                .EaseInQuad()
                );

        const float BackDist = 1.5f;
        // 此时记录下本地坐标
        cannonPos = cannon.transform.localPosition;

        /* 炮管收缩： */
        cannonAni = Ani.Stage(cannonTime, cannon)
                .Name("Cannon") // 取名方便后面区分
                .Delay(1f)
                .MoveBy(z: BackDist).Local() // 这里需要开启local保证在本地位置相对父级移动
                .EaseOutCubic()
                // 这里我们在炮管开始回退时同步缩放上盖：
                .OnStageStart(static c =>
                {
                    var top = c.arg;

                    /* 上盖缩放： */
                    // 这里我们对top使用cache这样可以复用它：
                    Ani.Cache(.05f, top)
                        .ScaleYoyo(top.transform.localScale * 0.95f) // 这里我们使用相对值
                        .Play();

                    // 然后我们让摄像机抖动下，这里用的是Tween OneShot一次性的
                    // 你也可以用Cache，不过展示用法就这样吧：
                    Camera.main.DOShakePosition(new(0.3f, 0.3f, 0.3f));

                    Camera.main.DOShakeFov(strength: new Vector3(2f, 0, 0), // FOV 抖动
                        vibrato: 4,
                        time: 0.2f);
                }, top)
                .OnStageComplete(Fire)
                .Stage(cannonTime) // 添加一个新的阶段完成后续动作
                .MoveBy(z: -BackDist).Local() // 再回来
                .EaseInCubic()
                .Loop()
            ;

        // 用 ani.ctx 装 Fire 的参数（内置 Ctx，随 ani 归还，放心用，代替闭包不额外alloc）
        cannonAni.ctx.O1(shellPrefab).O2(firePoint).V1(shellFireOffset);

        /* 身体移动 */
        bodyAni = Ani.Stage(bodyTime, body)
            .Name("Body") // 取名方便后面区分
            .MoveBy(z: -10) // 分别设置对应id，方便后续切换，也可以直接用下标
            .ResetOnStage() // 开启reset on loop 实现无限往前走，也可以用CycleIncrease，但是这里就不占cycle的位置了：
            .Loop()
            .OnPlaying(static c =>
            {
                // 每帧同步和车前进，保证炮的父级位置和它一致，这样也就是间接
                // 保证了炮和车同步前进，为什么要这么麻烦，不直接把炮设置为车的
                // 子级？因为车有缩放影响炮的旋转，当然一个解决办法是先设置一个
                // 无缩放Transform的最大父级，这样车body的缩放不会影响到炮，但是
                // 这里为了演示这种可能就这样了：
                c.arg.position = c.ani.ts.position;
            }, cannonParent)
            // 因为我们同步移动了parent，为了在重新播放时正常工作，还需要恢复下原始位置：
            .OnPlay(RecoverCannon)
            .OnRewind(RecoverCannon)
            .OnComplete(RecoverCannon)
            .ctx.O1(cannonParent).V1(cannonParent.position).ani // 也可以在这里捕获
          ;

        // 最后我们创建一个container包含上面的子组件：
        tank = Anis.Container(linksGroup, wheelGroup, cannonAni, bodyAni, "Tank")
            .Play();
    }

    // 实例化履带的每个链节，指定一个center即可：
    Group InstantiateTrackLinks(Transform centerTs, Transform parent)
    {
        const int arcSamples = 300;

        // 我们先创建arc table用于均匀化物体在曲线上的速度：
        using var table = ArcTable.Spawn(static (t, args) => Shape.RoundedRectangleAt(Vector3.zero, args.trackWidth,
                args.trackHeight, args.trackCornerRadius, t, plane: Plane.YZ),
            (trackWidth, trackHeight, trackCornerRadius), arcSamples);
        
        // 再获取当前center一次：
        var center = centerTs.position;

        for (var i = 0; i < linkCount; i++)
        {
            var t = i / linkCount;

            // 我们先使用圆角矩形工具函数生成每点对应的位置：
            var pos = Shape.RoundedRectangleAt(center, trackWidth, trackHeight, trackCornerRadius, table.TAtDistance(t), plane: Plane.YZ);

            // 再实例化新的link，并指定出生位置：
            var linkGo = Instantiate(linkPrefab, parent);
            linkGo.transform.position = pos;

            var link = Ani.Stage(trackTime, linkGo)
                    // 然后编译圆角的配置：
                    .RoundedRectangle(static c => c.arg.position, centerTs,
                        trackWidth, trackHeight, trackCornerRadius, plane: Plane.YZ,
                        arcSamples: arcSamples, useArcTable: true)
                    // 这里我们只要设置好offset对于当前tween就行了，那么每次tween运行时
                    // 都会加上这个值并形成循环  比如 1.1 -> 0.1：
                    .Offset(t)
                    .Loop()
                ;

            // 然后添加进每个group：
            Group.Add(trackLinksGroup, link);
        }

        // 最后再返回Group实例：
        return Group.Get(trackLinksGroup);
    }

    // 恢复大炮相关：
    static void RecoverCannon(AniCtx c)
    {
        var ctx = c.ani.ctx;
        var (cannonParent, initPos) = ((Transform)ctx.o1, ctx.v1);

        cannonParent.position = initPos;
    }

    /* 开火，炮弹飞行： */
    static void Fire(AniCtx c)
    {
        // 然后我们可以直接拿到ctx设置好的参数：
        var ctx = c.ani.ctx;

        var (shellPrefab, firePoint, shellFireOffset) =
            ((GameObject)ctx.o1, (Transform)ctx.o2, ctx.v1);

        // 每次动作完成后自动开炮！
        /* 炮弹飞行： */
        // 这里我们使用Ani.Pool对象池，不重复创建游戏对象，这个速度本来可以不用上Pool
        // 但是如果速度变快了，Pool就有用了：
        Ani.Pool(shellPrefab, .3f, cap: 5)
            .Position(firePoint.position) // 这里需要立即设置位置与旋转，因为后续的jump需要用到：
            .Rotation(firePoint.rotation)
            .Jump(firePoint.position + shellFireOffset, 7)
            .HideOnEnd()
            .Play();
    }

    float speed = 1;

    // 同样的对body开启监控即可控制整个动画：
    void Update()
    {
        tank.ListenCtrlKeys();

        // 加速减速控制：
        if (tank.ListenSpeedKeys(ref speed))
            UpdateSpeedText();

        switch (state)
        {
            case State.Forward: ListenTurnAround(State.Backward); break;
            // 如果已经在这个状态了，所以都不做：
            case State.TurnAround: break;
            case State.Backward: ListenTurnAround(State.Forward); break;
            default: throw new ArgumentOutOfRangeException();
        }
    }

    Coroutine coro;

    // 这里我们用协程来实现减速 + 调头的功能更方便：
    IEnumerator SlowDownAndTurnAround(State target)
    {
        // 先把大炮动画停止：
        cannonAni.Stop();
        // 保证位置不变，防止动画时刚好缩进去了：
        cannon.transform.localPosition = cannonPos;

        // 这里我们在一定时间内把速度减下来，包含with元素：
        yield return tank.DOSpeedLerp(1, 0, 2.5f, true).EaseOutQuad().Await();

        // 这里我们需要关闭body的recover，因为此时不需要恢复位置：
        bodyAni.Recover(false);

        tank.Stop();

        // 然后同步让top和cannon调头：
        top.DORotateBy(y: 180, time: 1f).EaseOutSine();

        // 随便选一个等待即可：
        yield return cannonParent.DORotateBy(y: 180, time: 1f).EaseOutQuad().Await();

        // 然后我们把开炮的offset反向就可以实现反向打炮：
        cannonAni.ctx.v1 = -cannonAni.ctx.v1;

        // 然后恢复自身和with元素的速度为1：
        tank.ForEachWith<Unit>(c =>
            {
                c.ani.speed = 1;

                // 这里需要区分下，body的reverse是用reverseBy修改MoveBy
                // 的符号反向，其他的用BackwardAll即可：
                if (c.ani.name == "Body") c.ani.NegativeBy(!c.ani.negativeBy);
                // 这里要排除cannon，因为它不需要反向：
                else if (c.ani.name != "Cannon") c.ani.BackwardAll(!c.ani.backwardAll);
            })
            .Play()
            // 然后有一个加速启动的效果：
            .DOSpeedLerp(0, 1, 2.5f, true).EaseInQuad();

        state = target;

        // 最后再恢复：
        bodyAni.Recover();
    }

    // 监听调头：
    void ListenTurnAround(State target)
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;

        // 这里我们使用EasyAni内置的扩展工具函数更方便：
        this.StopAndStartCoro(ref coro, SlowDownAndTurnAround(target));

        state = State.TurnAround;
    }
}

[CustomEditor(typeof(Demo1))]
public class Demo2Editor : ListenCtrlKeysEditor
{
}