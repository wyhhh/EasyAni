# 目录

<details>
<summary>📖 目录（点击展开）</summary>

- [简介](#简介)
  - [特性](#特性)
- [基本概念](#基本概念)
  - [核心 AniCore](#核心-anicore)
  - [阶段 Stage](#阶段-stage)
    - [PlayType](#playtype)
      - [六种 PlayType](#六种-playtype)
      - [Until 如何切换 PlayType](#until-如何切换-playtype)
      - [Duration 如何切换 PlayType](#duration-如何切换-playtype)
      - [对 Loop 和 ChainLoop 的语义](#对-loop-和-chainloop-的语义)
      - [注意事项](#注意事项)
      - [小结](#小结)
  - [分组 Group](#分组-group)
  - [伴随 With](#伴随-with)
  - [链 Chain](#链-chain)
  - [关系图](#关系图)
  - [小结](#小结-1)
- [快速上手](#快速上手)
  - [1. 最简单的 Tween](#1-最简单的-tween)
  - [2. 手动控制的 Tween](#2-手动控制的-tween)
  - [3. Stage 与多阶段](#3-stage-与多阶段)
  - [4. Loop 与 LoopMode](#4-loop-与-loopmode)
  - [5. Group 分组管理](#5-group-分组管理)
  - [6. With 伴随元素](#6-with-伴随元素)
  - [7. Chain 链式播放](#7-chain-链式播放)
  - [8. ChainLoop 与 Until](#8-chainloop-与-until)
  - [9. Timer](#9-timer)
  - [10. PingPong 往复运动](#10-pingpong-往复运动)
  - [11. 颜色与 Alpha](#11-颜色与-alpha)
  - [12. 动画控制与 Animator](#12-动画控制与-animator)
  - [13. Pool 对象池](#13-pool-对象池)
  - [14. 生命周期绑定](#14-生命周期绑定)
  - [15. 场景加载行为](#15-场景加载行为)
  - [16. MonoScripts 的使用](#16-monoscripts-的使用)
  - [小结](#小结-2)
- [生命周期 Lifetime](#生命周期-lifetime)
  - [Owned](#owned)
  - [Cache](#cache)
  - [Pool](#pool)
  - [OneShot](#oneshot)
  - [Global](#global)
  - [Chain](#chain)
  - [过期 Expire](#过期-expire)
  - [生命周期与场景加载](#生命周期与场景加载)
  - [小结](#小结-3)
- [惯用模式](#惯用模式)
  - [初始化](#初始化)
  - [Cached 动态编译](#cached-动态编译)
  - [Guard防御模式](#guard防御模式)
  - [Replace替换模式](#replace替换模式)
  - [多段动画模式](#多段动画模式)
- [性能优化](#性能优化)
  - [先分清成本来源](#先分清成本来源)
  - [策略一：用缓存替代一次性创建（收益最大）](#策略一用缓存替代一次性创建收益最大)
  - [策略二：把 OneShot 提升为可复用的 Owned](#策略二把-oneshot-提升为可复用的-owned)
  - [策略三：需要传参时用 Ctx，而不是闭包](#策略三需要传参时用-ctx而不是闭包)
  - [策略四：优先基础 Tween，其次扩展 Tween（Ctx），最后 Custom](#策略四优先基础-tween其次扩展-tweenctx最后-custom)
  - [策略五：预热对象池](#策略五预热对象池)
  - [策略六：同类高频特效用 Ani.Pool](#策略六同类高频特效用-anipool)
  - [策略七：避免运行中改配置（Cache/Global 用 Recompile）](#策略七避免运行中改配置cacheglobal-用-recompile)
  - [策略八：同属性动画用替换模式，而不是并存](#策略八同属性动画用替换模式而不是并存)
  - [什么时候不用优化](#什么时候不用优化)
  - [小结](#小结-4)
- [未定义行为（UB）](#未定义行为ub)
  - [生命周期与未定义行为（UB）](#生命周期与未定义行为ub)
  - [Null Ani](#null-ani)
- [交流群](#交流群)

</details>



# 简介

什么是 EasyAni？我最初的目的是设计一个方便控制 Animator 2D 动画的容器。
因为之前做游戏时，每次都要在动画结束后，在编辑器的动画窗口里把序列帧拖到最后，再添加一个事件方法。
于是我想，能不能用代码来解决这个问题。于是慢慢就有了 EasyAni，当时我还不知道什么是Tween库。

实际上写了很多版。最初的原型是用协程实现的，后来参考 DOTween、PrimeTween 等 Tween 库，思路大开，于是改成 Update 每帧遍历，才有了现在的样子。

另外，我们先回答最核心的问题，**Ani 是什么**？它可以是一个多对一个的`句柄`，即多个 Ani 对应一个 GameObject 游戏对象，也可以不对应 GameObject，仅作为计时（Timer），回调（Callback）等特殊用途；同时每个 Ani 都有一个生命周期，你可以手动创建（`Owned`生命周期），自行选择什么时候解构它（`Dispose`），或者使用 `OneShot` 生命周期用一次就“扔”，即回收给对象池从而能够无损耗复用，或者是组成一个“链”（`Chain`）按一定的先后顺序执行；又或者你可以把多个零散的 Ani 组成一个 `Group` 从而可以统一的播放（`Play`）暂停（`Pause`）等等功能，总之， Ani 是一切的基础，也是一切复杂结构的原子化存在。



## 特性

- **API 简洁易用，链式调用方便清晰；运行时 0 Alloc**[^1]：
  
  - **基础 Tween**（`Move` / `Scale` / `Rotate` / `RotateEuler` / `Color` / `Alpha` / `Text` 系列）：启动与运行均无 Alloc（字符串拼接除外）。
  - **扩展 Tween**（`CustomFloat` / `CustomVec3` / `CustomColor`、形状类 `Circle` / `Arc` / `Sector` / `Ellipse` / `Spiral` 等）：**用 `Ctx` 传参后无闭包开销**，启动仅首次的静态委托创建（一次性，委托本身可复用），运行时无 Alloc（字符串拼接除外）；形状类所需的 `ArcTable` / `CubicSplineData` 等也走对象池，不额外分配。
  - **`Custom`（Anti-Closure）**：库侧无闭包，首次有一次性委托 Alloc；`V` 为值类型时，首次 reset 及开启 `ResetOnLoop` 后每轮 reset 有装箱，运行期有拆箱（不分配）。
  
  > 扩展 Tween 的传参现在推荐用 `Ctx`（见《性能优化》策略三），它从对象池领取、随 Ani 自动归还，替代闭包捕获，从而把「启动闭包」成本降到 0。
- **功能丰富、种类齐全、极度灵活**：支持协程 / 异步、各种 Tween、Tween 扩展、Tween 预设、Mono 脚本，以及检视器、控制器。EasyAni 不只是 Tween / 动画库，更是一套完整工具包，方便制作与调试简单动画。
- **动画编排组合能力极其强大**：支持Stage，With，Group，Chain，Ctrl等等抽象原语，应有尽有，满足各种编排组合需求。
- **作者自用、持续维护**：文档示例友好，持续更新完善中，现已支持 `Unity7`。
- **目标**：成为最好用、功能最全，同时兼具性能的 Tween / 动画库。



# 基本概念

接下来我会按从小到大的顺序，一一讲解 EasyAni 中的基本元素和概念。先看一个 Ani 结构体（或者说句柄）的字段构成：

```c#
public struct Ani
{
    AniCore core;
    int index;
    long version;
}
```

Ani 的字段可以基本看成上面简化后的形式：一个由多个 Ani 共享的 Core 对象，一个下标 Index，以及一个 version。version 用来判断当前 Ani 是否已经过期。过期的 Ani 是非法的，不能进行任何操作。



## 核心 AniCore

```c#
class AniCore
{
    List<Stage> stages;
    // ...各类状态
}
```

整体 Core 的简化结构就是一个 `Stage` 的 List。

所以整体 Core 代表多个 Ani 共享的数据容器，是整个动画体系真正的实现，维护各类整体控制状态等等。一个 Core 可以承载多个阶段，每个阶段对应一个 `Ani` 句柄。



## 阶段 Stage

一个 Ani 代表一个阶段 + 一个 Core。看下面的代码：

```c#
Ani.Stage(...) // 此时返回一个下标为 0 的 Ani，version 为 V，core 为 C
   .Stage(...) // 此时返回一个下标为 1 的 Ani，version 为 V，core 为 C
   .Stage(...) // 此时返回一个下标为 2 的 Ani，version 为 V，core 为 C
   ...
   .Stage(...) // 此时返回一个下标为 n-1（n 为阶段数）的 Ani，version 为 V，core 为 C
```

每个 `Stage` 返回的是同一个 Core，但 Index 不同。这样它们共享同一份动画数据，只是指向不同阶段。

**所以准确的说一个Ani代表的是绑定对应下标的阶段 + Core。**



那么我们可以通过 `索引器` 或 `Get` 访问到绑定对应阶段的 Ani：

```c#
ani[2].duration = 2f;
```



如果你对某个阶段注册了 id，还可以通过 id 访问：

```c#
var moveAni = ani.Id("moveStage");

ani["moveStage"].SkipPlay();
```



当然，很多方法本身支持传入哪个阶段信息，所以你也可以：

```c#
ani.SkipPlay("moveStage");
```



**两种调用风格共存的好处就是不再只有 “主人翁” 思维，而是把 ani 纯粹的充当一个 “控制者” ctrler，再选择对哪个阶段操控，看你喜欢。**不过实际中需要 Ani 选择哪个阶段进行设置的情况较少。



### PlayType

`PlayType` 描述一个阶段"如何决定何时结束"，是使用 Animator 动画还是只是传统的 duration 等。每个阶段在创建时都有一个 `PlayType`，它决定了这个阶段是靠**持续时长**、**Until 条件**，还是**Animator 动画**来驱动。

```csharp
public enum PlayType
{
    Duration,        // 持续时间
    Until,           // Until 条件
    DefaultUntil,    // 默认动画 + 动态 Until
    AnimNameUntil,   // 指定动画名 + 动态 Until
    Default,         // 默认动画
    AnimName,        // 指定动画名
}
```

#### 六种 PlayType

##### Duration

靠**持续时间**结束。阶段有一个 `duration`，进度从 0 走到 1 即完成。

```csharp
Ani.Stage(1f).MoveTo(target);
```

这是最常见的类型，Tween 本质上都是 `Duration`。



##### Until

靠**Until 条件**结束。阶段没有固定时长，每帧调用 `until` 委托，返回 `true` 时阶段完成。

```csharp
Ani.Stage(until: ctx => someCondition).MoveTo(target);
```

Until 阶段不参与 Tween 的进度更新（没有 `duration` 可走），适合"等待某件事发生"的场景。



##### Default

靠 **Animator 的默认动画**结束。不传动画名时，使用 Animator 第 0 层的当前动画状态。

```csharp
Ani.Stage(go);  // 播放默认动画
```



##### AnimName

靠 **Animator 的指定动画名**结束。传完整路径名（如 `"Base Layer.Walk"`）或简短状态名。

```csharp
Ani.Stage(go, "Run");
```



##### DefaultUntil

`Default` + 动态 Until：播放默认动画，同时每帧检查 `until`，满足条件提前结束。



##### AnimNameUntil

`AnimName` + 动态 Until：播放指定动画，同时每帧检查 `until`，满足条件提前结束。

> **注意**：`DefaultUntil` 和 `AnimNameUntil` 是"动画 + Until"的组合类型，不是独立的新驱动方式。它们由 `Default` / `AnimName` 通过 `Until()` 切换而来（见下文）。



#### Until 如何切换 PlayType

`Until(until, id, timeout, arg)` 可以作用于三种目标：**Stage**、**Loop**、**ChainLoop**。对 Stage 而言，它的作用是**把 `Default` / `AnimName` 切换到对应的 Until 类型**：

| 原 PlayType     | 调用 `Until` 后             |
| --------------- | --------------------------- |
| `Default`       | `DefaultUntil`              |
| `AnimName`      | `AnimNameUntil`             |
| `DefaultUntil`  | `DefaultUntil`（保持不变）  |
| `AnimNameUntil` | `AnimNameUntil`（保持不变） |
| `Duration`      | **不支持**，抛异常          |
| `Until`         | **不支持**，抛异常          |

也就是说：

- `Duration` 和 `Until` 是"纯时长"和"纯条件"两种独立类型，不能再叠加 Until。
- `Default` / `AnimName` 是"纯动画"类型，可以通过 `Until()` 升级为"动画 + 条件"。
- 已经是 `DefaultUntil` / `AnimNameUntil` 的，再次调用 `Until()` 只是更新条件，类型不变。

```csharp
// Default → DefaultUntil
Ani.Stage(go).Until(ctx => ready).Play();

// AnimName → AnimNameUntil
Ani.Stage(go, "Run").Until(ctx => ready).Play();
```

如果 `until` 传 `null`，表示**清除 Until 条件**，阶段退回原来的 `Default` / `AnimName` 行为。



#### Duration 如何切换 PlayType

`Duration(time, stage)` 用于设置阶段时长，同时可能**转换 PlayType**：

| 原 PlayType            | 调用 `Duration` 后                   |
| ---------------------- | ------------------------------------ |
| `Duration`             | 直接更新 `duration`，类型不变        |
| `Default` / `AnimName` | 不改变类型，只更新 `duration`        |
| `DefaultUntil`         | 转换成 `Default`，并设置 `duration`  |
| `AnimNameUntil`        | 转换成 `AnimName`，并设置 `duration` |
| `Until`                | **不支持**，抛异常                   |

也就是说：

- `Duration` / `Default` / `AnimName` 设置时长不改变"驱动方式"，只改数值。
- `DefaultUntil` / `AnimNameUntil` 设置时长会**退回纯动画类型**（`Default` / `AnimName`），因为有了固定时长就不再需要 Until 条件。
- `Until` 是纯条件类型，没有时长概念，不支持设置 `Duration`。

```csharp
// DefaultUntil → Default，并设置 duration
Ani.Stage(go).Until(ctx => ready).Duration(1f);

// 纯动画类型只更新时长，类型不变
Ani.Stage(go, "Run").Duration(2f);
```

> **动态修改的边界**：在阶段运行中（Running）修改 `Duration`，可能需要下一轮才能完全生效。例如阶段处于 Delay 中时先设为 `DefaultUntil`，Delay 结束后进入 Playing 时又设为 `Duration`（`Default` 类型），那么 `stageBegin` 不会再更新，即本轮不会再做初始化。这是有意的取舍，不为这个 corner case 维护额外状态。



#### 对 Loop 和 ChainLoop 的语义

`Until()` 作用在 `Loop` / `ChainLoop` 上时，语义和 Stage 不同：

- **Loop 的 Until**：让 Loop 在满足条件时跳出。**设置后 Loop 自动变成无限循环**，除非 `until` 返回 `true` 或达到 `timeout`。
- **ChainLoop 的 Until**：作用于整条链。**传入回调的 `Ani` 是 session header**，不一定是当前主调的 Ani。

```csharp
ani.Loop().Until(ctx => done);          // Loop 无限循环直到 done
ani.ChainLoop().Until(ctx => done);     // ChainLoop 直到 done
```



#### 注意事项

##### 在运行中设置 Stage 的 Until

可以在阶段运行中给 `Default` / `AnimName` 阶段设置 `Until`，但**设置后该阶段上的 Tween 将不再更新**。因为 Until 阶段没有 `duration` 推进 Tween 进度。编辑器下会打印警告提示。



##### Until 与 Progress / Step 的冲突

`Until` 类型没有 `duration`，因此：

- `Progress()` 无法生效（进度不是 0-1 的时长比例）；
- `Step()` 无法生效（没有可步进的进度）；
- `Goto()` 不支持（没有可定位的进度点）。

编辑器下这些调用会打印警告。



##### `PlayType` 的枚举顺序

`DefaultUntil` / `AnimNameUntil` 必须排在 `Default` / `AnimName` 之前（当前枚举顺序已保证），内部依赖这个顺序判断"是否使用 Animator"。**不要随意调整枚举顺序**。



#### 小结

| 操作            | 对 PlayType 的影响                                           |
| --------------- | ------------------------------------------------------------ |
| `Until(...)`    | `Default` → `DefaultUntil`；`AnimName` → `AnimNameUntil`；`Duration` / `Until` 不支持 |
| `Duration(...)` | `DefaultUntil` → `Default`；`AnimNameUntil` → `AnimName`；`Default` / `AnimName` / `Duration` 只更新时长；`Until` 不支持 |

**一句话**：`PlayType` 决定阶段"怎么结束"；`Until` 和 `Duration` 是两个会**改变 PlayType 的配置入口**——`Until` 把纯动画升级为"动画 + 条件"，`Duration` 把"动画 + 条件"退回纯动画并设时长，二者对 `Duration` / `Until` 这两个纯类型都不支持。





## 分组 Group

Group 用于把多个 Ani 归到同一组，方便统一 Pause / Resume / Stop / Dispose 等。

默认情况下，所有 Ani 都会被归到默认分组：

```csharp
public const string DefaultGroup = "Default";
```



如果不想让某个 Ani 进入默认分组，可以手动指定：

```csharp
ani.Group("UI");

// 或：
ani.group = "UI";
```



Group 的特点：

- 同一个 Ani 在同一组内不会重复添加
- 一个 Ani 同一时间只属于一个组，换组会先从旧组移除
- 可以通过 `AniGroup.ForEach`、`AniGroup.Pause` 等统一操作整组
- 特殊时机可以用 `AniGroup.Dispose` 统一清理



> 注意，Timer默认的分组为"DefaultTimer"，二者区分方便单独控制。什么是Timer？见 [Timer](#Timer)



## 伴随 With

With 表示一个 Ani 伴随另一个 Ani 一起播放。

也就是说：

> 主 Ani 播放时，With 元素也跟着一起播放；主 Ani 结束时，With 元素也被纳入生命周期管理。

With 的特点：

- 一个 Ani 可以挂多个 With 元素
- With 元素本身也可以是 [Chain](##链 chain)
- Chain 默认会等待所有 With 元素一起结束，才触发完成回调
- With 元素的结束通过事件通知 Session Header，而不是轮询

With 适合用来表达：

- 主动画播放时，附带播放的特效

- 主动画结束时，一起收尾的辅助动画

- 需要和主动画共享生命周期的伴随元素

  

"**With 是唯一支持递归嵌套的结构**，可用于构建父子层级（如 Tracks → links/wheels），`ForEachWith` 可递归遍历所有子孙；



## 链 Chain

Chain 表示多个 Ani 按顺序串联。

也就是说：

> 一个 Chain 由多个节点组成，节点按顺序依次播放。

Chain 的特点：

- 每个节点有自己的启动时机，可以是 Delay、Start、Progress、End 等
- 节点可以重叠启动，不要求严格串行
- Chain 支持 ChainLoop，可以整体循环
- Chain 支持 Until、Break，可以在运行时控制跳出
- Chain 的生命周期是整体的，单个元素不能单独 Dispose
- Chain 中的元素通过 `sessionHeader` 关联到整条链

Chain 适合用来表达：

- 多段动画按顺序播放
- 带延迟、进度触发的复杂编排
- 需要整体循环或整体结束的动画流程



## 关系图

```text
Core（整体）
 ├─ Stage 0 ── Ani
 ├─ Stage 1 ── Ani
 ├─ Stage 2 ── Ani
 └─ ...

Ani
 ├─ Group（分组）
 ├─ With（伴随元素）
 └─ Chain（链式播放）
```



## 小结

- Core：整体，承载多个阶段，是真正的实现
- Ani：句柄，代表 Core 中的某个阶段
- Group：分组，用于统一管理
- With：伴随，用于和主 Ani 共享生命周期
- Chain：链，用于多个 Ani 的顺序编排



# 快速上手

这一章会用尽量短的例子，把 EasyAni 的主要功能串一遍。

每个例子只展示最核心的用法，方便你快速上手。

### 1. 最简单的 Tween

```csharp
gameObject.DOMoveTo(new Vector3(10, 10), 1f);
```

从当前位置移动到 `(10, 10)`，耗时 1 秒，自动播放。



### 2. 手动控制的 Tween

```csharp
var ani = gameObject.MoveTo(new Vector3(10, 10), 1f).Play();
```

`MoveTo` 只创建，不自动播放，返回的 `Ani` 可以继续控制：

```csharp
ani.Pause();
ani.Resume();
ani.Stop();
ani.Dispose();
```



### 3. Stage 与多阶段

```csharp
Ani.Stage(1f).MoveTo(new Vector3(10, 0))
   .Stage(1f).MoveTo(new Vector3(10, 10))
   .Play();
```

两个阶段按顺序播放。



### 4. Loop 与 LoopMode

```csharp
Ani.Stage(1f).MoveTo(b)
   .Stage(1f).MoveTo(a)
   .CycleYoyo()
   .Loop()
   .Play();
```

在两点之间来回循环。



### 5. Group 分组管理

```csharp
Ani.Stage(go).MoveTo(target).Group("UI").Play();

AniGroup.Pause("UI");
AniGroup.Resume("UI");
AniGroup.Dispose("UI");
```

同一组的 Ani 可以统一控制。



### 6. With 伴随元素

```csharp
mainAni.With(effectAni);
```

主 Ani 播放时，`effectAni` 一起播放；主 Ani 结束时，`effectAni` 也纳入生命周期管理。



### 7. Chain 链式播放

```csharp
Ani.Stage(1f).MoveTo(a)
   .ChainStart(Ani.Stage(1f).MoveTo(b))
   .ChainStart(Ani.Stage(1f).MoveTo(c))
   .PlayChain();
```

多个 Ani 按顺序串联。



### 8. ChainLoop 与 Until

```csharp
ani.ChainLoop().Until(_ => someCondition);
```

Chain 可以整体循环，也可以通过 `Until` 在满足条件时跳出。



### 9. Timer

```csharp
Timer.Run(2f, () => Debug.Log("2 秒后执行"));
Timer.EverySec(() => Debug.Log("每秒一次"), 60);
Timer.Loop(1f, () => Debug.Log("每秒一次"));
```

Timer 是基于 Ani 封装的定时器，支持一次性、循环、事件型。



### 10. PingPong 往复运动

```csharp
gameObject.DoPingPong(a, b, 1f);
```

在 `a`、`b` 两点之间往复运动，起点可以是任意位置。



### 11. 颜色与 Alpha

```csharp
img.DOColor(from, to, 0.2f);
cg.DOFade(1f, 0.2f);
```

颜色和 Fade 支持自动查找组件。



### 12. 动画控制与 Animator

EasyAni 也可以直接控制 Animator 动画。

不传 `aniName` 时，播放当前默认动画：

```csharp
Ani.Stage(go).Play();
```

传入 `aniName` 时，播放指定名字的动画：

```csharp
Ani.Stage(go, "Run").Play();
```



这样可以统一用 Ani 的方式管理 Animator 动画，包括：

- 播放、暂停、恢复
- 循环、Until 跳出
- 分组、场景清理
- 生命周期绑定



### 13. Pool 对象池

EasyAni 支持池化对象，适合高频创建和销毁的动画。

```csharp
Ani.Pool(go).Play();
```

使用 `Pool` 生命周期后：

- 自动由 `PoolMgr` 管理
- 结束后归还对象池
- 不需要手动 Dispose
- 支持批量清理

也可以通过任意pool元素的 PoolMgr 统一控制：

```csharp
ani.poolMgr.Dispose();
```



### 14. 生命周期绑定

```csharp
ani.DisposeOnGoDestroy();
```

宿主销毁时自动释放当前 Ani。



### 15. 场景加载行为

```csharp
ani.LoadedBehavior(Behavior.None);
```

场景加载时保留这个 Ani，不自动清理。



### 16. MonoScripts 的使用

EasyAni 提供了一些可以直接拖到物体上的 Mono 组件，用来快速实现常见效果。



#### EasyAniButtonHoverFx

挂在 Button 上，鼠标悬停时对 Image 和子物体 Graphic 做颜色渐变。

```text
Button
 ├─ Image
 └─ Text
```

挂上后配置：

- `imgFrom` / `imgTo`
- `textFrom` / `textTo`
- `time`



#### EasyAniColorHoverFx

挂在 Image 或其他颜色组件上，鼠标悬停时做颜色渐变。



#### EasyAniPingPong

挂在物体上，配置 `a`、`b` 两个 Transform，自动开始 PingPong 往复。



#### EasyAniRotate

挂在物体上，配置轴、角度、时间，自动开始旋转循环。

这些 Mono 组件都支持：

- `group`：指定分组
- `disposeWithGo`：宿主销毁时是否自动释放 Ani

使用方式就是拖到物体上，填好参数，运行即可。



### 小结

- Tween：最基础的单段动画
- Stage：多阶段串行
- Loop：循环控制
- Group：统一管理
- With：伴随元素
- Chain：链式编排
- Timer：定时器
- PingPong：往复运动
- Animator：默认 / 命名动画控制
- Pool：对象池
- MonoScripts：即拖即用的组件

这些功能可以单独用，也可以组合用，覆盖大部分常见动画需求。



# 生命周期 Lifetime

在 EasyAni 中，每一个 Ani 都有自己的生命周期类型，用来决定它什么时候被创建、什么时候被回收、以及由谁负责管理。

生命周期不是“动画播放阶段”，而是“这个 Ani 从生到死的管理方式”。

```csharp
public enum Lifetime
{
    Owned, // 用户通过Stage静态方法创建的，默认类型，生命周期自己管理
    Cache, // 这是从go play和pooling衍生出的自动cache到map的类型，长期存在，除非手动dispose或设置了绑定的go销毁时自动dispose
    Pool, // 池化对象，自动设置后不能修改，除非手动DisposePool，即归还对象池
    OneShot, // 用完即归还给对象池，归还操作对用户来说都是透明、无感知的
    Global, // 全局对象
    Chain, // Chain生命周期，只有从Owned能转化到Chain，并且已经是Chain不能再次修改
} 
```



## Owned

用户通过 `Stage` 等静态方法创建的 Ani，默认就是这个类型。

特点：

- 生命周期由用户自己管理
- 需要手动 `Dispose`，否则不会自动回收
- 可以在 MonoBehaviour 的 `OnDestroy` 中手动 Dispose
- 也可以用 `OnGoDispose` 绑定宿主生命周期

适合：

- 用户明确知道什么时候该释放的动画
- 需要长期持有、反复控制的动画



**通过Stage创建的都属于Owned生命周期：**

```c#
var ani = Ani.Stage(...);
```





## Cache

从 `Go Play` 和池化机制衍生出的自动缓存类型。

特点：

- 会自动缓存到 Map 中
- 长期存在
- 除非手动 Dispose，或者绑定了 `OnGoDispose`
- 可以被复用，避免重复创建

适合：

- 需要复用的动画
- 生命周期较长的对象



**通过Cache创建的都属于Cache生命周期：**

```c#
Ani.Cache(...).Play();
```



## Pool

池化对象。

特点：

- 自动设置后不能修改
- 只能通过 `DisposePool` 归还对象池
- 由 `PoolMgr` 统一管理
- 支持批量 Dispose

适合：

- 高频创建和销毁的动画
- 需要极致性能的场景



**通过Pool创建的都属于Pool生命周期：**

```c#
Ani.Pool(...).Play();
```



## OneShot

用完即归还给对象池。

特点：

- 归还操作对用户透明、无感知
- 通常用于临时动画
- 不需要用户手动管理

适合：

- 一次性的 Tween

- `DOxxx` 系列的默认生命周期（**注意大小写，是DO，不是Do**）

- 不需要复用的临时动画

  

**通过以下创建的都属于OneShot生命周期：**

```c#
Ani.OneShot(...).Play();
// 或静态方法AsTween，不过此时Ani是TweenSet定义（见下一小节）：
Ani.AsTween(...).Play();

// 或调用OneShot方法变成一个：
ani.OneShot();
```





## Global

全局对象。

特点：

- 长期存在
- 通过 Key 管理
- 手动 `RemoveKey` 后才会释放
- 可以跨场景使用

适合：

- 全局音效

- 全局 UI 动画

- 需要跨场景保留的动画

  

**通过SetGlobal创建的都属于Global生命周期：**

```c#
// 需要先Set一个Ani，自动属于Global生命周期：
Ani.SetGlobal("global", ani);

// 然后通过Global key去访问即可：
Ani.Global("global").Play();
```



## Chain

Chain 生命周期。

特点：

- 只有从 `Owned` 能转化到 `Chain`
- 已经是 Chain 后不能再次修改
- 单个元素不能 Dispose，必须整体 `DisposeChain`
- 运行元素之间通过 `sessionHeader` 关联

适合：

- 多段动画编排
- 需要整体管理的动画流程



**通过Chain创建的都属于Chain生命周期：**

```c#
// 使用Chain API后全部元素都自动变为Chain生命周期：
ani.Chain(ani2).Chain(ani3)/* ... */.PlayChain();
```





## 过期 Expire

当 Ani 被 Dispose 后，会进入过期状态。

过期后：

- `version` 会自增
- 任何操作都会被拒绝
- 不能继续使用

过期的入口包括：

- `Owned` 手动 Dispose
- `Cache` 调用 Remove
- `Pool` 调用 `PoolMgr.Dispose`
- `OneShot` 在 OnEnd 时自动回收
- `Global` 移除 Key
- `Chain` 调用 `DisposeChain`

因为 `version++` 的入口很多，所以在 Cmd 执行时，每个 Ani 都需要判断是否过期。



## 生命周期与场景加载

场景加载时，默认行为是 `Behavior.Dispose`：

- 所有未标记保留的 Ani 会被统一清理
- 可以通过 `LoadedBehavior` 修改：

```c#
ani.LoadedBehavior(Behavior.None);
ani.LoadedBehavior(Behavior.Stop);
```

这样可以实现跨场景保留。



## 小结

| 生命周期 | 管理方式     | 典型场景 |
| -------- | ------------ | -------- |
| Owned    | 用户手动管理 | 长期持有 |
| Cache    | 自动缓存     | 需要复用 |
| Pool     | 对象池管理   | 高频创建 |
| OneShot  | 用完即回收   | 临时动画 |
| Global   | 全局 Key     | 跨场景   |
| Chain    | 整体管理     | 多段编排 |





# 惯用模式



## 初始化

EasyAni 在使用前需要初始化一次。

初始化的作用是：

- 创建常驻的 Scheduler
- 注册场景加载回调
- 准备对象池
- 初始化全局状态



### 自动初始化

大多数情况下，你不需要手动调用初始化。

当你第一次使用 EasyAni 时，它会自动完成初始化：

```csharp
gameObject.DOMoveTo(target, 1f);
```

第一次调用时，内部会自动创建 Scheduler。



### 手动初始化

如果你想更早初始化，可以在单例的`GameManager` 的`Awake` 中显式调用：

```csharp
void Awake()
{
    EasyAni.Init();
}
```

推荐放在 `Awake`，而不是 `Start`，因为它算是EasyAni全局需要第一时间初始化调用的函数，后续的Ani的创建便可顺便放到`Start` 中，保证Init是最优先的。



### 可选参数

`Init` 可以指定初始容量，提前准备对象池：

```csharp
EasyAni.Init(fixedCap, updateCap, lateCap);
```

这样在游戏一开始就准备好对应数量的对象，避免运行时扩容。



### 初始化后

初始化完成后：

- Scheduler 常驻，跨场景不销毁
- 对象池可用
- 场景加载回调已注册
- 所有 Ani 可以正常运行



## Cached 动态编译

EasyAni 的“编译”机制，核心目的是：

> 让配置可以复用。



### 编译是什么

这里的“编译”不是 C# 的语法编译，而是：

> 把已经写好的配置，写入 Ani 的内部结构，让它变成一个可以被反复播放的阶段结构。

可以理解为两步：

1. **写配置**：调用 `MoveTo`、`Ease`、`Delay` 等方法就已经生效，即把参数写入了Ani结构体中。
3. **播放**：用已经编译好的结构运行，可以反复播放

编译之后：

- 配置不再需要每次重建
- 可以反复播放
- 性能更好，运行时基本 0 alloc

但它不等于 `Freeze`：

- 有些配置运行中也能改
- 有些配置停止后可以改
- 只有 `Cache` 和 `Global` 会被锁住，防止重复编译。**（但是可以使用`Recompile`重新编译生效）**



### 为什么叫“编译”

因为它和编程语言的编译有点像：

- 先写源码（配置）
- 再编译成可执行结构（阶段结构）
- 然后反复执行（播放）

不同的是：

- 它不是语法层面的编译
- 只是把配置固化成 Ani 的内部结构



### 为什么需要动态编译

看一个常见的点击场景：

```csharp
void OnClick()
{
    Ani.Cache(gameObject)
        .MoveTo(target, 0.3f) // 只会生效一次这里
        .Play()               // 调用Play后就会上 “编译锁”，这样对于Cached生命周期来说
    						  // 后续配置不会生效，这样保证不会重复编译
        .RotateTo(target)     // ！无效
}
```

每次点击都会调用 `OnClick`，如果每次都重新构建配置，就会重复创建。所以对于当下 `Cache` 的语义是不对的，我们只希望它能编译一次，所以这时内部你在调用任何配置相关的方法时就会自动生效，`Gloabl` 生命周期也是一样。



> 对于非 Cached 生命周期（即 Cache 和 Global ）的，默认都是无限编译的，即不会有配置项只生效一次。它们为什么可以？
>
> 因为对于链式调用，静态的比如一个 Owned 生命周期 或 OneShot一次性的生命周期每次创建都是一个全新的，所以在这种
>
> 链式调用下，不可能出现重复编译的问题，所以我们默认不对它们加上 “编译锁”，即在第一次 Play 后就不能二次编译了。



**非Cached的每次都会生效：**

```c#
Ani ani;

void CallCreateNewAniEachTime()
{
    ani = Ani.Stage(3f, gameObject) // 或剩下的非Cached的静态工厂方法
        .MoveTo(target)             // 没有任何编译限制，所见即所得
        .Play()                     // 非Cache生命周期的没有所谓的 “编译锁”
    	.RotateTo(target);          // OK. 可以生效
}
```

所以上面的代码每次调用都会创建一个新的 Ani 同时会生效配置，并且对于这个 Ani 后续任何时候配置都是生效的：

```c#
ani.Stage(2f).ScaleTo(target);
```



 `Ani.Cache`，配置只会生效一次，**但是好处是你可以和上下文完全解耦**，可以不用声明一个变量，即：

> 不声明任何变量，直接在源位置写完整代码。



### 对比手动缓存

不编译的写法：

```csharp
Ani moveAni;

void OnClick()
{
    if (moveAni.isNull) moveAni = Ani.Stage(gameObject).MoveTo(target, 0.3f);
    moveAni.Play();
}
```

编译的写法：

```csharp
void OnClick()
{
    Ani.Cache(gameObject)
        .MoveTo(target, 0.3f)
        .Play();
}
```

省掉了字段声明，也省掉了手动判断。



### 编译后的好处

- 配置可复用
- 重复播放不需要重建
- 生命周期更清晰
- 性能更好，运行时基本 0 alloc
- 可以就地写配置，不用额外变量





### 临时编译锁 Recompile

编译之后，只有两类生命周期需要防止重复编译：

- `Cache`
- `Global`

**那么它们会在第一次调用`Play`后就不能再次写配置**，防止对一个Ani重复配置参数，除非使用`Recompile` 系列API。



因为它们是**同一份 Ani 被反复使用**，如果再次配置，会破坏已经编译好的结构。

其他生命周期：

- `Owned`
- `OneShot`
- `Pool`
- `Chain`

每次创建的都是新的 Ani，所以不存在重复编译的问题。

所以现在没有 `_Raw` 系列 API（之前的解决方案，即每个API都有对应的Raw版本，比如MoveTo对应MoveTo_Raw，现在换成新的动态编译思路了），所有配置方法都只有一套。

### 临时重新编译

如果确实需要修改一个已经编译过的 `Cache` 或 `Global`，可以使用：



#### Recompile

```csharp
cacheAni.Recompile(a =>
{
    a.Delay(2f);
    a.MoveTo(target);
});

```



在作用域内允许重新编译，出了作用域自动恢复锁定。



#### Recompilable

也可以用 RAII 风格：

```csharp
using (new Recompilable(cacheAni))
{
    cacheAni.Delay(2f);
    cacheAni.MoveTo(target);
}
```

两者语义相同，只是写法不同。



#### 小结

编译不是语法层面的编译，而是：

> 把 Ani 的配置固化成可复用的阶段结构。

它的目的只有一个：

> 让配置可以复用。

默认情况下，只有 `Cache` 和 `Global` 会阻止重复编译。

如果确实需要修改，用 `Recompile` 或 `Recompilable` 临时解锁即可。



### 强制编译锁 CompileLock

除了 `Cache` / `Global` 的“首次 `Play` 后自动锁定”，EasyAni 还提供了一个**手动强制锁**：`CompileLock(bool locked = true)`。

它作用于**所有生命周期**，语义分两层：

| 生命周期 | `CompileLock(true)` | `CompileLock(false)` |
|---|---|---|
| **非 `Cache` / `Global`**（`Owned` / `OneShot` / `Pool` / `Chain`） | 不能编译 | **能编译**（只看 `CompileLock`） |
| **`Cache` / `Global` 未启动** | 不能编译 | **能编译**（只看 `CompileLock`） |
| **`Cache` / `Global` 已启动** | 不能编译 | **不能编译**（`started` 锁定，`CompileLock(false)` 无效） |
| **`Cache` / `Global` 已启动 + `Recompilable`** | **不能编译**（强制锁优先） | **能编译**（`Recompilable` 临时解锁） |

关键点：

1. **`CompileLock(true)` 优先级最高**：不管什么生命周期、是否已启动、是否在 `Recompilable` 作用域内，一律禁止编译。
2. **`CompileLock(false)` 不等于“一定能编译”**：对已启动的 `Cache` / `Global`，`started` 仍然锁定，需要配合 `Recompilable` 作用域才能临时改配置。
3. **非 `Cache` / `Global`**：`CompileLock(false)` 后完全回到“无限编译”，和没有锁一样。

用法：

```csharp
// 锁住，后续配置修改无效：
ani.CompileLock();

// 解锁：
ani.CompileLock(false);

// 属性读写：
ani.compileLock = true;
ani.compileLock = false;

// 链式：
ani.MoveTo(target).CompileLock().Play();

```
典型场景：

- **配置好后冻结**：防止后续代码误改一个已经调好的 Ani。
- **`OnComplete` 只注册一次**：在 `OnComplete` 后 `CompileLock()`，防止递归/重复注册（如 `Sequence` / `OneByOne` 的循环回调）。
- **调试时锁定**：临时锁住某个 Ani，验证“锁住后配置修改是否真的不生效”。

> **注意**：`CompileLock(false)` 对已启动的 `Cache` / `Global` **无效**。它们需要 `Recompilable` 作用域才能临时改配置：
>
> csharp
>
> ```
> using (new Ani.Recompilable(cacheAni))
> {
>     cacheAni.Delay(2f).MoveTo(target);
> }
> ```
>
> 
>
> 而 `CompileLock(true)` 时，`Recompilable` 也无法绕过——强制锁优先。





## Guard防御模式

```c#
Ani ani；

void Update()
{
    if (Input.GetKeyDown(KeyCode.Space))
    {
        if (!ani.isAlive) ani = cube.DOMoveTo(new Vector3(10, 10), 11);
    }
}
```

主要用于当只需要启动一次，下次启动需要等待这个Ani结束或停止的情况，同时 `isAlive` 能应对 Null 的 ani。

**注意此模式主要用于 `OneShot` 生命周期，因为如果是 Owned 或其他没有一次自动 Kill 的情况，这个 ani 并不会立马死亡。**





## Replace替换模式

有些动画需要在同一个目标上反复替换，比如：

- 鼠标进入 / 离开
- 按钮悬停
- UI 状态切换

这种场景下，经常会出现：

> 上一个动画还没播完，新的动画就开始了。

如果不处理，两个动画会同时操作同一个属性，导致冲突。



### （！错误）问题示例

```csharp
void OnPointerEnter() => img.DOColor(black, white, 0.1f);

void OnPointerExit() => img.DOColor(white, black, 0.1f);
```

如果鼠标快速进入又离开，就会同时存在两个 Color 动画，互相覆盖。



### 用 SafeDispose 替换

```csharp
Ani imgAni;

void OnPointerEnter() => imgAni = img.DOColor(black, white, 0.1f).SafeDispose(imgAni);

void OnPointerExit() => imgAni = img.DOColor(white, black, 0.1f).SafeDispose(imgAni);
```

`SafeDispose` 会：

- 如果 `imgAni` 还在运行，先杀掉它
- 然后返回新的 Ani

这样任何时刻只有一个动画在操作 `img`。



### 在 MonoScript 中的实际用法

```csharp
void ButtonFade(Color imgFrom, Color imgTo)
{
    imgAni = img.DOColor(imgFrom, imgTo, time)
        .SafeDispose(imgAni);
}
```

这就是 `EasyAniButtonHoverFx`、`EasyAniImageHoverFx` 内部使用的替换模式。



### 为什么要 SafeDispose

- 防止多个动画同时操作同一属性
- 保证状态切换干净
- 让 Enter / Exit 这类高频事件不会冲突



### 小结

替换模式的核心就是：

> 每次新动画开始前，先杀掉旧动画。

配合 `SafeDispose`，可以让 Enter / Exit 这类场景保持稳定。



## 多段动画模式

```c#
hit = go.Stage("Hit").Stage("Disappear").Play();
```

在这里，我们使用扩展方法Stage先创建了一个Root阶段Hit，即Animator动画名为Hit，当这个阶段完成后自动播放下一阶段Disappear，那么通过简单一行代码就可实现时序上播放，如果使用传统的办法可能需要在动画剪辑编辑器末尾中插入事件函数或动画状态机牵线转移，费时又费力。所以推荐大家使用自带的多段Stage实现各种特定的需求。





# 性能优化

这一章讲怎么在高频场景下减少 GC 和 CPU 开销。先给结论：

> **低频场景不用管；高频场景优先"复用"而不是"优化单次启动"；需要传参时优先 `Ctx` 而不是闭包。**



## 先分清成本来源

EasyAni 的成本分五块：

| 成本                                      | 何时产生                                         | 是否每帧   |
| ----------------------------------------- | ------------------------------------------------ | ---------- |
| 启动闭包（扩展 Tween 用闭包捕获参数）     | 每次创建扩展 Tween（**用 `Ctx` 可消除**）        | 否，一次性 |
| 启动委托（`Custom` 的静态方法组转委托）   | 首次                                             | 否，一次性 |
| 装箱/拆箱（`Custom` 的 `object from/to`） | `Custom` 首次 + `resetOnLoop` 每轮装箱；每帧拆箱 | 拆箱是每帧 |
| `Ctx` 池扩容 / 租还                       | 首次 / 超出容量；租还本身 0 alloc（池化后）      | 否         |
| 对象池扩容                                | 首次 / 超出容量                                  | 否         |

**关键认知**：启动成本是**一次性**的，运行成本是**每帧**的。高频场景下，"减少创建次数"比"优化单次创建"收益大得多。而「一次性闭包」在 `Ctx` 出现后**不再是必然成本**——需要传参时用 `Ctx` 替代闭包，扩展 Tween 也能做到启动 0 闭包。



## 策略一：用缓存替代一次性创建（收益最大）

`DO` 系列默认是 `OneShot` 生命周期：每次调用都创建一个新 Ani，播完回收，**每次都有启动闭包**。

高频场景（按钮悬停、每帧触发的 UI 反馈、循环播放的特效）应改成**缓存复用**：

```csharp
// 不推荐：每次调用都新建 OneShot，每次启动都有闭包
void OnHover() => img.DOColor(from, to, 0.2f);

// 推荐：Cache 生命周期，配置只编译一次，重复 Play 不再创建
void OnHover() => Ani.Cache(img).Color(from, to, 0.2f).Play();
```



`Ani.Cache` 的语义是"配置固化、反复播放"，**第一次 `Play` 后配置被锁住，后续 `Play` 复用同一份结构**，启动闭包只付一次。这是高频场景最直接的优化。

同类写法：



```csharp
Ani.Cache(go).MoveTo(target, 0.3f).Play();
Ani.Cache(go).Color(from, to, 0.2f).Play();
```



## 策略二：把 OneShot 提升为可复用的 Owned

`DO` 系列是 `OneShot`，用完即回收。如果你需要"创建一次、多次控制"（如反复 `Play`/`Pause`/`Restart`），用 `Stage` 或 `.Owned()` 把它变成 `Owned` 生命周期：



```csharp
// OneShot：播完回收，每次都要重建
go.DOMoveTo(target, 1f);

// Owned：Ani.Stage 静态创建默认就是 Owned，直接 Play 即可
var ani = Ani.Stage(go).MoveTo(target).Play();

// 或：go.MoveTo(...) 是 Tween 静态类扩展方法，本质 TweenSet，
// 通过 .Owned() 转回 Owned 生命周期
var ani = go.MoveTo(target, 1f).Owned().Play();
```



`Owned` 的生命周期由你管理（`Dispose` 或 `OnGoDispose`），**适合"同一个动画反复播"的场景**。代价是要自己管释放。



## 策略三：需要传参时用 `Ctx`，而不是闭包

扩展 Tween（`Circle` / `Arc` / `Sector` / `Ellipse` / `Spiral` / `Custom` 等）在运行时需要携带一批参数（中心点、半径、目标组件、弧长表等）。**用闭包捕获这些参数**是最直观的写法，但每次创建 Tween 都会产生一次闭包分配。

`Ctx` 是 EasyAni 提供的**可复用参数容器**：参数写进 `Ctx` 的字段，Tween 的 setter 只持有 `Ctx` 引用，运行时从字段读取，**创建时零闭包、运行时零分配**。



```csharp
// 不推荐：闭包捕获 center / radius / target，每次创建都 alloc
go.Circle(center, radius, target: (c, pos) => { ... });

// 推荐：参数写进 Ctx，setter 只持引用
var ctx = ani.ctx.V1(center).F1(radius).O1(target);
go.Circle(ctx);   // 内部 static setter 读 ctx 字段，0 闭包
```



`Ctx` 的要点：

- **从 Ani 领取**：`ani.ctx` / `ani.ctx2` / `ani.SpawnCtx(out int index)`。
- **随 Ani 自动归还**：Ani 结束（`Stop` / `Complete` / `Dispose`）时库统一归还，**用户无需手动归还**。
- **归还时自动清空**：`Return` 会 `Reset`，引用槽置 `null`（帮助 GC），值类型槽清零；因此下次领取到的 `Ctx` 字段是默认值。
- **不要跨 Ani 持有**：归还后 `Ctx` 可能被复用给别的 Ani，不可再访问（属未定义行为）。
- **`Ctx` 是 class 引用**：传给 setter 不装箱，`OnReturn` 归还时也不需要装箱。



**什么时候用 `Ctx` 而不是闭包**：

| 场景                                    | 选择       |
| :-------------------------------------- | :--------- |
| 扩展 Tween 需要携带参数（形状、目标等） | `Ctx`      |
| 一次性、低频、参数简单                  | 闭包可接受 |
| 需要跨多个 Tween 共享同一组参数         | `Ctx`      |

`Ctx` 让「扩展 Tween」从"有一次性闭包"变成"启动 0 闭包"，是这一版最重要的性能改进。



## 策略四：优先基础 Tween，其次扩展 Tween（`Ctx`），最后 `Custom`

基础 Tween（`Move/Scale/Rotate/RotateEuler/Color/Alpha` 等）都是**硬编码 setter**，启动 + 运行都 0 alloc。

扩展 Tween（形状轨迹等）用 `Ctx` 后，**启动 0 闭包、运行 0 alloc**；若仍用闭包，则启动有一次性闭包。

`Custom` 走 Anti-Closure，**启动 0 闭包但运行有装箱/拆箱**（`object from/to`）。

所以：

- 能用基础 Tween 表达的，**优先基础 Tween**；
- 需要传参的扩展 Tween，**用 `Ctx`**，避免闭包；
- 高频 + 值类型 + 每帧运行，**扩展 Tween（`Ctx`，0 闭包 0 运行 alloc）优于 `Custom`（每帧拆箱）**；
- 高频创建 + 短命 + 引用类型 `V`，`Custom` 可能更省（无装箱）。



## 策略五：预热对象池

首次扩容有 alloc。如果知道大概数量，在初始化时预留：

csharp

```
EasyAni.Init(fixedCap, updateCap, lateCap);
```



避免运行时扩容。对帧率敏感的场景，**在 Loading 阶段预热**比运行时扩容更稳。

`Ctx` 池同理：高频使用 `Ctx` 的场景，可在初始化时预留 `Ctx` 池容量（`AllocAndFillPools` 的 `ctxCap`），避免首次 `Spawn` 扩容。



## 策略六：同类高频特效用 `Ani.Pool`

`DO` 系列每次调用都新建一个 `OneShot`，播完回收；如果对象本身也是每次 `Instantiate`/`Destroy`，那"创建对象 + 创建 Ani"两份成本都在付。**同类高频、短命的特效**（爆炸、伤害数字、命中飘字、拾取光效）应该用 `Ani.Pool`：

csharp

```
// 不推荐：每次爆炸都 Instantiate 一个新对象 + 新建 OneShot
void SpawnExplosion(Vector3 pos)
{
    var go = Instantiate(explosionPrefab, pos, Quaternion.identity);
    go.DOScale(Vector3.one * 2, 0.5f).OnComplete(() => Destroy(go));
}

// 推荐：同一个 prefab 共享对象池，播完自动归还，下次直接取
void SpawnExplosion(Vector3 pos)
{
    Ani.Pool(explosionPrefab).Position(pos).Play();
}
```



`Ani.Pool` 的特点：

- **按 prefab 共享池**：同一个 `prefab` 的多次调用复用同一个对象池，池满后自动扩容（容量由 `cap` 指定，默认 64）。
- **播完自动归还**：不需要手动 `Destroy`，归还对用户透明。
- **支持分组统一清理**：`poolMgr.Stop()` 可以批量归还。
- **生命周期是 `Pool`**：自动设置后自己调用 `Dispose` 将转向 `Stop`，只能由 `poolMgr` 统一管理。

带参数的版本：



```c#
// 指定容量、父级
Ani.Pool(explosionPrefab, parent: fxRoot, cap: 128).MoveTo(pos).Play();

// 指定动画名 / Until / duration / Cfg
Ani.Pool(damageTextPrefab, "Pop").MoveTo(pos).Play();
Ani.Pool(damageTextPrefab, 0.8f).MoveTo(pos).Play();
```



**什么时候用 `Pool` 而不是 `Cache`**：

| 场景                             | 选择     | 理由                                       |
| :------------------------------- | :------- | :----------------------------------------- |
| 同一个 GameObject 上的动画反复播 | `Cache`  | 对象不销毁，只复用 Ani 配置                |
| 同类特效反复生成/消失            | `Pool`   | 对象本身也要复用，避免 Instantiate/Destroy |
| 跨场景保留                       | `Global` | Key 管理，跨场景                           |

`Cache` 复用"配置"，`Pool` 复用"对象 + 配置"，两者解决的是不同层次的创建成本。高频特效优先 `Pool`。

**注意**：`Pool` 的生命周期不能改回 `Owned`/`OneShot`，归还由池管理；如果需要"取出来后长期持有、不自动归还"，不要用 `Pool`，用 `Cache` 或 `Owned`。



## 策略七：避免运行中改配置（Cache/Global 用 Recompile）

`Cache`/`Global` 第一次 `Play` 后配置锁定。若运行中要改，用 `Recompile` 临时解锁，**不要为了改配置而重建 Ani**：



```csharp
cacheAni.Recompile(a => a.Delay(2f).MoveTo(newTarget));
```



重建 Ani 意味着重新付启动成本；`Recompile` 只改配置结构，不重建。



## 策略八：同属性动画用替换模式，而不是并存

高频 Enter/Exit 场景，多个动画同时操作同一属性会冲突，且**每个都在付启动成本**。新动画开始前先释放旧动画，保证同时只有一个。

推荐用 `SafeDispose`（它会先安全释放旧的 Ani，再返回新的 Ani）：



```csharp
Ani imgAni;

void OnPointerEnter() => imgAni = img.DOColor(from, to, 0.1f).SafeDispose(imgAni);

void OnPointerExit() => imgAni = img.DOColor(to, from, 0.1f).SafeDispose(imgAni);
```



也可以手动「先 `Dispose` 再赋新值」：



```csharp
void OnPointerEnter()
{
    if (!imgAni.isNull)
    	imgAni.Dispose();
    
    imgAni = img.DOColor(from, to, 0.1f);
}
```



这既是正确性要求（避免同属性竞争），也间接减少"同时活跃的 Ani 数量"。



## 什么时候不用优化

- **一次性/低频**（过场、点击反馈）：闭包 alloc 可忽略，不用为它改写法。
- **数量少**（同屏几个动画）：GC 压力微乎其微。
- **桌面端**：GC 尖峰不敏感，优先可读性。

优化的目标是**高频 + 大量 + 移动端/低端机**，不是所有场景。



## 小结

| 场景                     | 策略                                                  |
| :----------------------- | :---------------------------------------------------- |
| 反复播放同一动画         | `Ani.Cache` 替代 `DO`，或 `Stage(...)`                |
| 需要长期控制             | `Owned` 生命周期 + 手动 `Dispose` / `OnGoDispose`     |
| 扩展 Tween 需要传参      | **用 `Ctx` 替代闭包**（启动 0 闭包）                  |
| 高频、值类型、每帧运行   | 扩展 Tween（`Ctx`，0 闭包 0 运行 alloc）优于 `Custom` |
| 高频创建、短命、引用类型 | `Custom` 可能更省                                     |
| 数量可预估               | `EasyAni.Init` 预热对象池（含 `Ctx` 池）              |
| 运行中改配置             | `Recompile`，不要重建 Ani                             |
| 同属性高频切换           | `SafeDispose` / 先 `Dispose` 旧动画，再启动新动画     |

**一句话**：高频场景先想"能不能复用"（Cache / Owned / 预热），再想"参数怎么传"（优先 `Ctx` 而不是闭包），最后才是单次启动的微优化。



# 未定义行为（UB）



## 生命周期与未定义行为（UB）

EasyAni 为了性能，不会在每次访问目标组件（`GameObject`、`Transform`、`Animator` 等）时检查其是否已被销毁（**但在调度时会有Warning**）。

如果目标组件在 Ani 运行期间被销毁，而 Ani 仍在访问它，这属于**未定义行为**。

可能表现为：

- 空引用异常
- 访问已销毁对象
- 逻辑错乱
- 静默失败





### 为什么不做检查

如果在每个访问点都加判空：

- 热路径会变慢
- 代码会散落大量防御逻辑
- Dispose 可能被重复浪费触发

所以本库选择：

> 只在明确必要的路径检查，其他情况交给使用者保证。





### 正确用法

如果目标可能在 Ani 结束前被销毁，请使用以下方式之一。



#### 1. 绑定生命周期

```csharp
ani.OnGoDispose();
```

宿主销毁时自动释放当前 Ani。

注意：`OnGoDispose()` 绑定的是当前 Ani 所归属的 `GameObject`。
如果该 Ani 是通过不绑定 `GameObject` 的方式创建的，则无法生效。
单独使用 Tween 扩展时通常是 OneShot，生命周期较短，一般不需要考虑这个问题。

**但是不是绑定这个就万事大吉了？不是的。**

如果你使用的是 `DestroyImmediate`，它会立即销毁对象并触发 `OnDestroy`。
但 Ani 可能仍在调度列表中，同一帧后续还可能访问它。
所以必须先同步停止 Ani：

```csharp
void Start()
{
    ani = Ani.Stage(20f, go).MoveTo(new Vector3(10, 10))
        .OnGoDispose().Play();
}

void Update()
{
    if (Input.GetKeyDown(KeyCode.D))
    {
        ani.Stop(); // 或 Dispose
        DestroyImmediate(go);
    }
}
```

如果你使用的是 `Destroy`，则不需要手动 `Stop`。因为 `Destroy` 是延迟销毁，当前帧内对象仍然存活，Ani 不会访问到已销毁对象；而帧末尾 `OnDestroy` 触发时，`OnGoDispose` 会同步释放 Ani，所以是安全的。

**当然，你也可以开启安全模式`EasyAni.safeMode = true`，这样在发布后也能自动捕获调度时的异常并自动`Dispose`。**



#### 2. 跨场景保留

如果 Ani 需要跨场景继续运行，显式设置：

```csharp
ani.LoadedBehavior(Behavior.None);
```

或：

```csharp
ani.LoadedBehavior(Behavior.Stop);
```

此时同样由用户保证绑定的 `go` 或任意使用到的组件不被销毁，否则同样是未定义行为。

除非使用默认选项 `Behavior.Dispose`，此时场景加载时会统一清理 Ani，`go` 被销毁的情况已经得到妥善处理。



#### 3. 创建与启动时机

建议将 Ani 的创建和启动放在 `Start` 中，而不是 `Awake` 中。

因为 `EasyAni.Init()` 如果在 `Awake` 中调用，可能会与其它 `Awake` 中的 Ani 创建产生顺序问题。
放到 `Start` 中更保险。





### 例外

场景加载等明确需要判定的路径中，仍会检查目标是否有效。

其他路径不保证。



### 责任边界

- 库保证：正确用法下性能最佳
- 使用者保证：目标生命周期与 Ani 生命周期匹配，或显式绑定

不绑定、不清理、目标又提前销毁，属于未定义行为。



## Null Ani

对于 Null Ani（即用 `default` 创建的 Ani），绝大多数 API 都不会检查 `isNull`。

原因很简单：要么全部检查，要么全部不检查。

- 如果全部检查，像属性这种简单的值读取也要加判断，会显得非常啰嗦。
- 如果不全部检查，那在部分 API 上做判断也没有意义。

所以 EasyAni 这里的选择是：

> 统一不检查，类似大多数语言里的 `NullPointerException`。
> 当一个 Null Ani 调用属性或方法时，就会出现对应的异常。



这同样属于未定义行为的一种。

# 版本规则

本项目在 `1.0.0` 之前为测试版，版本号遵循 `0.x.y`：

- `0`：测试版，API 尚不稳定；
- `x`（MINOR）：**break change**，如修改/删除/重命名既有 API、改变行为等；
- `y`（PATCH）：向后兼容的小改动，如新增 API、修复 bug、文档更新等；
- `1.0.0`：正式版，API 趋于稳定。

示例：

- `0.1.0`：首个测试版；
- `0.1.1`：兼容追加（如新增 `DORadius`/`DOHeight`）；
- `0.2.0`：break change（如重命名/删除 API）；
- `1.0.0`：正式版。

# 交流群

如果觉得这个库对你有帮助，那请我喝杯茶吧！咖啡也行 ：）。**您的支持是我更新与前进的最大动力！**

另外，如果有任何的问题或建议，请加入QQ交流群：612406014，我看到后将耐心解答，感谢各位的支持！

|          支付宝           |            微信            |
|:----------------------:|:------------------------:|
| ![支付宝](Res/alipay.png) | ![微信](Res/wechatpay.png) |





[^1]: 某些高级功能或首次初始化时会产生分配，例如：

    - 对象池首次扩容
    - 迭代器（yield）创建
    - 委托缓存未命中、必要的委托使用
    - 编辑器调试 API
      常规播放与调度路径不产生额外 GC 分配。
    - 各种字符串操作
