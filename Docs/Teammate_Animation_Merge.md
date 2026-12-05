# 队友动画改动合并说明

> 来源：`Embers-Full (2).zip`（基于第一版工程的队友修改）  
> 合并目标：当前 `D:\Unity 2D\Narrative`（TMP UI / 三章剧情 / 黑屏转场之后的版本）

## 结论

队友这次真正需要合入的，是 **角色帧动画资源 + 玩家动画桥接**。

其余代码差异大多是因为队友基于“第一版”开发，**缺少我们后来做的 TMP UI、三章剧情、检查点、黑屏转场和 B2 修正**。这些旧文件不能整包覆盖，否则会把现有版本回退。

## 已合入

### 1. 动画资源

`Assets/Game/Animation/`

- 9 个角色：少年沈烬、周伯、梁警官、红姐、阿七、鬼哥、沈父、老幕僚、帮派龙套
- 每个角色：待机 / 行走 / 奔跑
- 每套动画包含 6 张 PNG 帧 + 循环 GIF + `.anim` / `.controller`
- 共 320 个文件，约 47 MB

### 2. 玩家动画桥接

新增：

`Assets/Game/Scripts/World/PlayerAnimationController.cs`

原文件名为 `Animationcontroller.cs`，类名是 `PlayerAnimationController`。  
Unity 要求 MonoBehaviour 文件名与类名一致，所以合并时**重命名为 `PlayerAnimationController.cs`，并保留原 `.meta` GUID**，避免 Prefab 引用丢失。

职责：

- 读取 `PlayerMotor2D.IsGrounded()` 与水平输入
- 落地且移动 → 播放「沈烬行走」
- 落地且静止 → 播放「沈烬待机」
- 空中 → 使用行走动画
- 根据朝向翻转 SpriteRenderer

### 3. Player.prefab

在 `Player/Sprite` 子物体上增加：

- `Animator`，Controller 指向 `Assets/Game/Animation/少年沈烬/沈状态机.controller`
- `PlayerAnimationController`
- 初始 Sprite 改为待机帧 `少年沈烬_待机_01.png`

没有照搬队友 Prefab 里的**根节点重复 Animator**，只保留 Sprite 子物体上的这一套，避免重复驱动。

### 4. 朝向修正

动画素材默认面朝右，因此 `PlayerMotor2D` 的翻转逻辑改为：

```csharp
horizontal > 0  -> flipX = false
horizontal < 0  -> flipX = true
```

这与 `PlayerAnimationController` 保持一致。

### 5. 四个 NPC 的 Animator

队友只给了帧图，没有给这四个角色生成 .anim / .controller，所以补了：

- 周伯_Idle.anim / 周伯_Idle.controller
- 梁警官_Idle.anim / 梁警官_Idle.controller
- 红姐_Idle.anim / 红姐_Idle.controller
- 阿七_Idle.anim / 阿七_Idle.controller

每个 controller 只有一个默认 Idle 状态，播放 4 张待机帧循环。

场景接入：

| 场景 | NPC |
|---|---|
| Chapter02_Hospital | NPC_阿七、NPC_红姐、NPC_梁警官 |
| Chapter03_Warehouse | NPC_梁警官、NPC_周伯 |

生成工具：[NpcAnimationBuilder.cs](../Assets/Game/Editor/NpcAnimationBuilder.cs)  
菜单：Embers / 5. Build NPC Animations

### 6. 生成器同步

`ScaffoldBuilder.BuildPlayerPrefab()` 现在也会：

- 添加 Animator
- 挂 `PlayerAnimationController`
- 绑定 `沈状态机.controller`
- 设置待机初始帧
- 调整 Sprite 子物体位置到 0.75，让脚底更贴近 Player 根节点

这样以后执行 `Embers / 1. Build Scaffold` 不会把动画配置覆盖掉。

## 没有合入的旧文件

以下文件在队友包里有差异，但那是“第一版 → 当前版”的旧逻辑，已保留我们当前实现：

| 文件 | 队友旧逻辑 | 当前保留 |
|---|---|---|
| `SceneFlow.cs` | 直接 `LoadScene` 硬切 | 异步加载 + 黑屏淡出/淡入 |
| `GameManager.cs` | B2 要求证据已提交 | 持有必要证据 + 最终选择时提交 |
| `StoryPlayer.cs` | 没有 `enterSfx` | 保留枪声/雨停音效钩子 |
| `StoryChapter.cs` | 没有 `enterSfx` | 保留 |
| `EvidenceUI.cs` | 可选证据无状态、无 B2 提示 | 保留已获得/未获得 + B2 条件提示 |
| `TitleUI/PauseUI/EndingUI.cs` | 转场前手动 ShowTitle/ShowGame | 保留黑屏转场、不提前清黑幕 |
| `Chapter01~03.asset` | 第一版短剧情 | 保留完整三章、可选证据、三结局 |

## 验证

- `Embers / 2. Validate Scaffold`：通过
- 运行时动画冒烟：
  - `player=True`
  - `animator=True`
  - `controller=True`
  - `bridge=True`
  - `idleState=True`
  - `sprite=少年沈烬_待机_02`

## 后续可继续做

- 把周伯/梁警官/红姐/阿七的动画接到对应 NPC 上
- 用 Animator 状态机替换 `PlayerAnimationController` 里的字符串 `Play`
- 给玩家加受击/死亡/举枪动画
- 把动画帧的脚底 pivot 再精调一次（当前为 0.75 近似对齐）
