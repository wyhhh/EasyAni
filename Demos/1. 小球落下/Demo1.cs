using System;
using System.Collections;
using System.Threading.Tasks;
using EasyAniLib;
using UnityEditor;
using UnityEngine;

// 连接方式是？
public enum LinkWay
{
    // 串成链：
    Chain,
    
    // Then：
    Then,

    // 使用 AniGroup 的 OneByOne，内部只是简单修改下 delay 属性实现的：
    OneByOne,

    // 这是 AniGroup 下一种动态创建末尾 Ani 的办法，使用了递归实现：
    // 但这里不支持回环，只能运行一遍：
    Sequence_NotSupportLoop,

    // 事件套娃实现：
    Events,

    // 协程实现：
    Coroutine,

    // 支持 C# async / await
    Async
}

// 主要为了介绍动画紧挨着执行的解决办法以及一些小细节使用方法，
// 还会简单使用 Group 批量控制 Ani：
public class Demo1 : MonoBehaviour
{
    public LinkWay linkWay;
    public GameObject b1, b2, b3, b4, b5;
    public float time1, time2, time3, time4, time5;

    Group group;

    // 推荐手动在 Awake 阶段调用并设置好容量和配置，这样
    // 可以保证在 Start 中启动时一定是初始化了的：
    void Awake()
    {
        // 这里使用按需初始化对象池容量：
        // 因为我们只有 5 个 Ani 句柄，同时都放到Mono的 Update 中调度，也只有 5 个阶段
        // 所以对应参数都设为5，其余为0。正常使用可以不用设置这么细，这里主要是用作演示，
        EasyAni.InitOnDemand(updateCap: 5, coreCap: 5, stageCap: 5);

        // 另外，我们还可以设置一些警告的隐藏，比如这里的 hideGoInactive:
        EasyAni.HideLogs(hideGoInactive: true);
    }

    void Start()
    {
        // 这里我们首先通过 Map 方式把 go -> ani 映射创建了 ani group：
        group = Anis.Build(static c => CreateMoveBall(c.arg[c.index], c.go)
            , new[] { time1, time2, time3, time4, time5 }, b1, b2, b3, b4, b5);

        // 再通过group得到ani数组，但是不dispose它，因为下面要用：
        var anis = group.ToArray(false);

        switch (linkWay)
        {
            case LinkWay.Chain: PlayByChain(anis); break;
            case LinkWay.Then: PlayByThen(anis); break;
            case LinkWay.OneByOne: PlayByOneByOne(anis); break;
            case LinkWay.Sequence_NotSupportLoop: PlayBySequence(anis); break;
            case LinkWay.Events: PlayByEvents(anis); break;
            // 启动协程：
            case LinkWay.Coroutine: StartCoroutine(PlayByCoroutine(anis)); break;
            case LinkWay.Async: _ = PlayByAsync(anis); break;
            default: throw new ArgumentOutOfRangeException();
        }
    }

    // 直接用现成的 Then 去完成也是非常符合它的语义的，
    // 因为它本来就是干这个的，当然 Then 的功能远不止
    // 套 Ani，还可以支持 Group 和 Ani 的混搭，或者直接
    // 用 Ctrl：
    static void PlayByThen(Ani[] anis)
    {
        // 这里直接套用连续then，最后再最后一个ani加入
        // 第一个即可形成环：
        anis[0].Play().Then(anis[1]).Then(anis[2])
            .Then(anis[3]).Then(anis[4]).Then(anis[0]);
    }

    static async Task PlayByAsync(Ani[] anis)
    {
        for (;;)
        {
            // 在C# Task async / await语义下不能像协程一样缓存
            // 异步任务，因为每一个 Task 都是一个无法复用的状态机
            // 所以这里每轮都有新的alloc，所以推荐使用协程以减少
            // 重复分配内存：
            // 这里没有使用硬编码而是使用foreach让代码更简洁一点：
            foreach (var ani in anis)
            {
                await ani.Play().AwaitCompleteAsync();

                // 这里添加一个过期退出的功能：
                if (ani.isExpired) return;
            }
        }
    }

    static IEnumerator PlayByCoroutine(Ani[] anis)
    {
        for (;;)
        {
            // 我们先把播放，然后等待完成即可，注意await协程都是
            // 自动使用对象池，所以在调用时无alloc，随便放心用：
            yield return anis[0].Play().AwaitComplete();
            yield return anis[1].Play().AwaitComplete();
            yield return anis[2].Play().AwaitComplete();
            yield return anis[3].Play().AwaitComplete();
            yield return anis[4].Play().AwaitComplete();
        }
    }

    // 我们可以看到使用事件嵌套非常不方便，可读性也差，不过在
    // 简单场景下还是可以一试的；另外，可以看到事件就是和Then
    // 差不多，只不过这里是手动调用Play的：
    static void PlayByEvents(Ani[] anis)
    {
        // 另外 Then 就是 OnComplete的别名，看你喜好使用：
        anis[0].Play().Then(static c =>
            c.arg[1].Play().Then(static c =>
                c.arg[2].Play().Then(static c =>
                    c.arg[3].Play().Then(static c =>
                        c.arg[4].Play().Then(static c =>
                            // 最后一个我们只要Play即可：
                            c.arg[0].Play(), c.arg), c.arg), c.arg), c.arg), anis);
    }

    static void PlayBySequence(Ani[] anis)
    {
        // Sequence 每次 factory 被调用时创建一个“占位 Ani”，
        // 但这里我们已经有现成的 anis 了，不需要新建，
        // 所以 factory 里直接返回 anis[ctx.index]，并把它 Play 起来。
        Group.Sequence(anis.Length, static c =>
        {
            var ani = c.arg[c.index];

            // 启动当前 Ani，因为这里我们不支持回环，所以干脆设置生命周期
            // 为OneShot一次性的，并且非Cached的可以在Play后设置还能生效：
            ani.Play().OneShot();

            // 返回它，Sequence 内部会监听它的 Then，
            // 完成后自动调用下一个 index 的 factory：
            return ani;
        }, anis, false);
    }

    void Update() => group.ListenCtrlKeys();

    // 然后再通过 ChainMany 的静态扩展把它们 "Chain" 起来了，
    // 再设置无限循环和播放即可：
    static void PlayByChain(Ani[] anis) => anis.MakeChain().ChainLoop().PlayChain();

    // 当然这里的 one by one 也可以简单用ani.Delay(interval * i)来替代：
    static void PlayByOneByOne(Ani[] anis)
    {
        // -1代表挨个执行，然后我们不设置为tween，因为要复用循环；同时不需要
        // 设置group，因为已经设置过了：
        anis.OneByOne(-1, false, false);

        // 然后我们再递归的把这个PlayOneByOne设置到回调中，
        // 当然，你完全可以精简只调用anis.OneByOne(-1, false, false);
        // 这里是为了演示所以故意调用的，这样可以展示compileLock，
        // 事件参数的用法：
        anis[^1].Then(static c => PlayByOneByOne(c.arg), anis)
            // 注意这里调用这个编译锁后那么后续对于这个ani的需要编译的功能便
            // 不再生效，防止二次编译，对于这里就是这个on complete只会添加一次：
            .CompileLock();
    }

    // 这里我们使用Stage也就是Owned生命周期，然后move到零点，并设置Ease：
    static Ani CreateMoveBall(float duration, GameObject go) =>
        Ani.Stage(duration, go).MoveBy(y: -go.transform.position.y).EaseOutBounce().HideOnEnd();
}

[CustomEditor(typeof(Demo1))]
public class ListenCtrlKeysEditor : Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUILayout.HelpBox("调试按键已开启：p = Play, P = Pause, r = Resume, s = Stop, \nR = Rewind, c = Complete d = Dispose\n上下键控制速度",
            MessageType.Info);

        DrawDefaultInspector();
    }
}