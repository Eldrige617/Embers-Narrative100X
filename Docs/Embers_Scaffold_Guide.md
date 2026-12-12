# 《余烬》Unity 可玩脚手架 · 使用与继续制作指南

> 版本：2026-12-01｜Engine：Unity 2022.3.62f3c1（Tuanjie/Unity 2022.3 LTS）
> 场景：`Assets/Game/Scenes/Boot.unity`
> 入口菜单：`Embers / 1. Build Scaffold`、`Embers / 2. Validate Scaffold`

---

## 1. 这版脚手架已经做了什么

这不是“空工程 + 几个脚本”，而是一个能跑通 **标题 → 第一章 → 第二章 → 第三章 → 三种结局** 的窄流程原型：

- **数据驱动剧情**：`StoryChapter` ScriptableObject 保存节点、台词、立绘、选项和效果；加剧情不需要改代码。
- **证据系统**：7 件证据定义（4 必要 + 3 可选），背包/提交/左轮上交分开记录；`持有 ≠ 提交`。
- **信任值与结局判定**：信任 0–100；B2《生火》需要“持有密信/账本/磁带 + 左轮上交 + 信任 ≥ 50 + 鸿门宴选择配合警方”，最终选择时统一提交。
- **存档**：JSON 自动存档到 `Application.persistentDataPath/embers_save.json`；标题界面支持“继续”。
- **常驻 UI（TMP）**：标题、HUD、对话框、证据公文包、暂停、结局卡；切场景不销毁，中文用运行时动态 TMP 字体。
- **第一章探索层（双房间 + NPC）**：A/D 移动、Space 跳跃、E 交互；先和停车场里的鬼哥说话解锁 `ghost_talked`，再去仓库外开储物箱；两段深坑会把玩家送回最近检查点；相机跟随并在背景边界内停住。
- **开场自白**：第一章进入后先播沈烬自白（父亲被下属谋杀、沈家灭门、隐忍十年、终于找到周伯尾巴），播完回到探索。
- **三章主线**：雨夜停车场（密信）→ 医院（阿七/账本/磁带/红姐）→ 鸿门宴（先和梁警官交接证物/左轮，再和周伯入席）；梁警官的剧情全部放在梁警官交互节点里。
- **一键重建工具**：`Embers / 1. Build Scaffold` 重新生成数据、Prefab、5 个场景和 Build Settings。
- **验证工具**：`Embers / 2. Validate Scaffold` 检查 5 个场景、3 章数据、证据目录、UI 关键节点和状态逻辑。

---

## 2. 第一次打开 / 运行

1. 用 Unity 打开 `D:\Unity 2D\Narrative`（版本 2022.3.62f3c1）。
2. 等待脚本编译完成；如 Console 有报错，先解决报错再继续。
3. 打开 `Assets/Game/Scenes/Boot.unity`。
4. 按 **Play**：编辑器会自动从 Boot（标题界面）开始，而不受当前打开的是哪个场景影响。
5. 点击“开始新游戏”。

### 操作

| 输入 | 行为 |
|---|---|
| A / D 或方向键 | 第一章走动 |
| Space | 第一章跳跃；对话中推进/补全文本 |
| E | 靠近鬼哥/阿七/周伯/梁警官/储物箱时交互 |
| R | 探索中回最近检查点；对话中重置当前节点 |
| 鼠标左键 | 推进对话 |
| 鼠标点击选项 / 1 2 3 | 选择选项 |
| Tab | 打开/关闭证据公文包 |
| Esc | 暂停 / 关闭证据 |

### UI 与角色比例

- CanvasScaler 参考分辨率：1536×864，在 1920×1080 下整体放大 25%。
- 立绘框 PortraitFrame 反向 localScale = 0.8，视觉大小/底部位置保持原样。
- 场景人物 Sprite：scale = 0.204（在 0.17 基础上 1.2 倍），脚底 y = 1.224（半高）。
- 头顶名字：ontSize = 12、labelScale = 0.18、高度 3.62；文字高度约 2.16，接近人物 2.45。

### 初始页面 / 继续

- 编辑器里按 Play 会自动从 Boot 开始；也可以点菜单 Embers / 0. Play From Title。
- 打包后的第一个启动场景仍然是 Build Settings 里的 Boot。
- 如果存档已经通关（currentChapter == Ending），标题界面的“继续”会重置到第一章，不会再次进入 Ending。

### 场景转场

- 新游戏 / 继续、章节切换、结局、返回标题都会经过黑屏转场。
- 节奏：**淡出 0.35 秒 → 异步加载到 90% → 激活场景 → 等一帧 → 淡入 0.5 秒**。
- UIRoot 常驻，转场期间不会提前清掉黑屏，所以不会闪出新场景的 HUD 或标题。
- 转场由 Assets/Game/Scripts/Core/SceneFlow.cs 统一处理；ScreenFader 在 UIRoot/FadePanel 上。
- 在 GameManager 的 SceneFlow 组件上可调 useFade / adeOutDuration / adeInDuration。

### 角色动画

- 队友的帧动画已导入 Assets/Game/Animation/：9 个角色 × 待机/行走/奔跑。
- 玩家：Player.prefab/Sprite 上有 Animator + PlayerAnimationController。
- 周伯/梁警官/红姐/阿七：已生成 *_Idle.anim / *_Idle.controller，接到 Chapter02/03 的 NPC_* 物体上。
- 动画素材默认面朝右，PlayerMotor2D 与 PlayerAnimationController 都按这个方向翻转。
- 执行 Embers / 1. Build Scaffold 会保留玩家与四个 NPC 的动画配置；鬼哥/沈父/老幕僚/帮派龙套的接入是后续工作。

### 已实现的流程

```
Boot（标题）
 └─ 开始新游戏 → Prologue（序章）
      ├─ 书房剪影演出，不可操作
      └─ 自动进入 Chapter01_Parking
      ├─ 可走动：A/D 移动、Space 跳跃
      ├─ 靠近储物箱按 E → 观察四周 / 打开储物箱
      ├─ 获得「周伯手写密信」；可交给梁警官
      └─ 章末 → Chapter02_Hospital
           ├─ 对阿七坦白 / 隐瞒（信任 ±）
           ├─ 获得「账本残页」「录音磁带」；可提交
           └─ 章末 → Chapter03_Warehouse
                ├─ 先和梁警官谈：交证据+左轮 / 只交证据 / 都不交
                ├─ 再走到周伯面前按 E 入席
                ├─ 最终三选一：配合警方 / 私刑 / 出卖同伴
                └─ Ending（A / B1 / B2 三种结局卡）
```

---

## 3. 工程目录

```text
Assets/Game/
├── Animation/           # 9 个角色 × 待机/行走/奔跑（队友提供）
├── Art/
│   ├── Backgrounds/      # 停车场、医院、仓库、小店、书房、公文包
│   ├── Characters/       # 梁警官、鬼哥、阿七、红姐、周伯、沈烬表情等
│   ├── Props/            # 左轮、磁带、纸张
│   └── UI/               # logo
├── Audio/                # rain_loop / gunshot / ui_click
├── Resources/Fonts/     # Deng / STSong / STZhongsong（运行时 TMP 动态字体）
├── Data/
│   ├── Evidence/         # 7 个 EvidenceDefinition
│   └── EvidenceCatalog.asset
├── Resources/Story/      # 3 个 StoryChapter（运行时 Resources.Load）
├── Prefabs/
│   ├── GameManager.prefab
│   ├── Player.prefab
│   └── UIRoot.prefab
├── Scenes/
│   ├── Boot.unity
│   ├── Prologue.unity
│   ├── Chapter01_Parking.unity
│   ├── Chapter01_Casino.unity
│   ├── Chapter02_Shop.unity
│   ├── Chapter02_Storehouse.unity
│   ├── Chapter02_Hospital.unity
│   ├── Chapter02_Stronghold.unity
│   ├── Chapter03_Warehouse.unity
│   └── Ending.unity
├── Scripts/
│   ├── Core/             # GameManager / GameState / SaveSystem / SceneFlow / AudioDirector
│   ├── Data/             # EvidenceDefinition / EvidenceCatalog / StoryChapter
│   ├── Story/            # StoryPlayer / BootController / EndingController
│   ├── World/            # PlayerMotor2D / PlayerAnimationController / Interactable / CameraFollow2D / Checkpoint / DeathZone / RoomZone
│   └── UI/               # UIRoot / TitleUI / HUDUI / DialogueUI / EvidenceUI / PauseUI / EndingUI / ToastUI / FontProvider / ScreenFader
└── Editor/
    ├── ScaffoldBuilder.cs   # 一键生成 + 验证
    ├── StoryBranchTest.cs   # B2/B1/A 三条线自动测试
    └── ScaffoldRender.cs    # 仅用于自动截图 QA
```

---

## 4. 继续制作：先做哪三件事（UI PASS 后更新）

### 已完成：任务 A｜TMP 正式 UI

- 6 屏已从占位 uGUI Text 升级为 **TextMeshPro**：标题、HUD、对话/选择、证据公文包、暂停、结局。
- 视觉按 deliverable/UI_界面设计/ 的 6 张概念图重排：标题菜单编号 + 红色激活条、对话黑边 + 纸感面板、证据 4 行结构化列表、暂停右侧记录卡、结局红色印章。
- 中文字体改为运行时动态 TMP 字体：Resources/Fonts/Deng.ttf（正文/UI）、STSONG.TTF（对话/正文衬线）、STZHONGS.TTF（标题）。不再使用旧版 Text + SimHei。
- 证据界面不再是单一文本块，而是 4 行「序号 / 名称 / 来源 / 状态」结构，EvidenceUI 直接更新每行。

**下一步不需要重做 UI**，只需要做动效、分辨率适配和手柄导航（见任务 C）。

### 已完成：任务 B｜第一章探索层（含检查点/死亡重生）

- Assets/Game/Scripts/World/PlayerMotor2D.cs：A/D 或方向键移动、Space 跳跃、土狼时间/跳跃缓冲、地面检测（Layer 11 Ground）、掉落重生。
- Assets/Game/Scripts/World/Interactable.cs：玩家进入触发器显示“按 E 查看储物箱”，按 E 锁定玩家输入并启动 StoryPlayer.BeginAtNode(start)。
- Assets/Game/Scripts/World/CameraFollow2D.cs：只跟 X、Y 固定、限制在背景安全区。
- Assets/Game/Prefabs/Player.prefab：Rigidbody2D + BoxCollider2D + SpriteRenderer（使用 char_shen_sprite）。
- Chapter01_Parking 已加入连续 Ground、Player、StorageBox、梁警官、两个 Checkpoint、RoomZone；StoryPlayer.autoStart = false，由鬼哥/储物箱/梁警官交互启动。
- Chapter02/03 已加入单屏 Ground、Player、可对话 NPC；对话结束后回到探索，再找梁警官/周伯继续。
- 检查点会记录重生点并点亮灯；死亡会淡出，GameState.deaths +1，再从最近检查点淡入。第一章已经没有深坑。
- 第二章/第三章已套用同一套探索结构；角色头顶名字用 NpcNameLabel 生成。

### 任务 C｜UI 动效与适配（约 0.5 天）

1. 标题菜单/按钮加 hover 与选中态（左侧红条移动、英文小字变亮）。
2. 对话选项支持手柄/键盘焦点；当前鼠标 + 1/2/3 已可用。
3. 分辨率适配：CanvasScaler 已用 1920×1080 + match 0.5；补 16:10 / 21:9 的安全区检查。
4. 证据行状态变化加 0.15s 淡入；Toast 加轻微上浮。
5. 若需要更精细的中文字体，可把运行时动态字体换成本地 TMP Font Asset（注意 3.0.7 的持久化图集坑，建议直接用运行时动态）。

### 任务 D｜第一章完整可玩（约 2 天）

1. 停车场 → 鬼哥 → 储物箱 → 梁警官 → 章末已串起；下一步补停车场到仓库之间的过渡镜头。
2. R 重置当前节点已可用；再补对话后 NPC/交互的软锁边界情况。
3. 给第二/三章增加更多房间与可选证据。
4. 做一次 3–5 分钟完整试玩录制，作为下一次评审的 demo。

## 5. 如何加一章新剧情（不改代码）

1. 复制 `Assets/Game/Resources/Story/Chapter01_Parking.asset`，重命名为 `Chapter04_XXX.asset`。
2. 在 Inspector 改：
   - `chapterId`：唯一 ID，例如 `Chapter04_XXX`
   - `title` / `location` / `objective`
   - `startNodeId`（通常是 `start`）
   - `nodes`：每个节点有 `id`、`lines`、`choices`、`nextNodeId`
3. 台词 `StoryLine`：`speaker`、`text`、`portrait`（拖入 Sprite）、`portraitRight`。
4. 选项 `StoryChoice`：
   - `nextNodeId`：下一个节点；空字符串表示本章结束
   - `trustDelta`：信任增减
   - `submitEvidenceIds`：提交哪些证据（填 EvidenceDefinition 的 `id`）
   - `submitRevolver`：是否上交左轮
   - `setFlag`：设置结局/剧情 flag
   - `requiresB2`：勾选后，只有 `CanUnlockB2()` 为真才允许选择
5. 节点进入效果：
   - `enterGrantEvidenceIds`：进入节点自动获得证据
   - `enterTrustDelta` / `enterSetFlag`
6. 新章节接入：
   - 在 `SceneNames.ForChapter` / `NextChapter` 增加映射（或用 `Resources.Load` + 新场景）。
   - 新建场景，放 `GameManager` / `UIRoot` 预制体 + `StoryPlayer`，`chapterId` 填新 ID。
   - 把场景加入 Build Settings。

> ⚠️ `Embers / 1. Build Scaffold` 会重建 5 个场景和 Prefab，**会覆盖手工改动**。正式改场景后不要再点它；需要重建时先备份。

---

## 6. 如何加一件证据

1. 右键 `Assets/Game/Data/Evidence` → `Create → Embers → Evidence Definition`。
2. 填 `id`（代码里用，英文小写）、`displayName`、`description`、`source`、`required`、`order`。
3. 打开 `EvidenceCatalog.asset`，把它加进 `evidence` 列表。
4. 在剧情里用 `enterGrantEvidenceIds` 或选项 `submitEvidenceIds` 引用这个 `id`。

---

## 7. 关键代码入口

| 需求 | 文件 |
|---|---|
| 新游戏 / 读档 / 证据 / 信任 / B2 判定 | `Scripts/Core/GameManager.cs` |
| 存档字段 | `Scripts/Core/GameState.cs` |
| 章节流转 | `Scripts/Core/SceneFlow.cs` |
| 对话推进 / 选项效果 | `Scripts/Story/StoryPlayer.cs` |
| 对话 UI / 打字机 / 选项 | `Scripts/UI/DialogueUI.cs` |
| 证据公文包 | `Scripts/UI/EvidenceUI.cs` |
| 标题 / 暂停 / 结局 | `Scripts/UI/TitleUI.cs`、`PauseUI.cs`、`EndingUI.cs` |
| 一键生成 / 验证 | `Editor/ScaffoldBuilder.cs` |

### 常用扩展点

```csharp
// 获得证据
GameManager.Instance.AddEvidence("letter");
// 提交证据
GameManager.Instance.SubmitEvidence("letter");
// 信任
GameManager.Instance.AddTrust(10);
// 结局条件
bool canB2 = GameManager.Instance.CanUnlockB2();
// 设置 flag
GameManager.Instance.SetFlag("ending_b2");
// 提示
GameManager.Instance.Toast("获得证据：手写密信");
```

---

## 8. 已知限制（下一轮要补）

- **三章都能走动**：第一/二/三章都有玩家、地板和可对话 NPC；第二、三章目前是单屏，房间与可交互物比第一章少。
- **UI 已完成 TMP 第一轮**：仍缺按钮动效、手柄/键盘焦点、9-slice 面板、多分辨率适配。
- **TMP 字体是运行时生成**：首次进入标题会创建 3 个动态字体资产，有一次性开销；正式版可改为预生成 Asset（注意 TMP 3.0.7 持久化图集 bug）。
- **立绘不完整**：沈烬只有表情特写和霓虹海报，没有透明全身立绘；阿七/红姐/周伯只有行走切片。正式版需要补立绘。
- **没有配音/音乐**：只有雨声、枪声、UI click；BGM、环境层、混音待做。
- **场景仍是拼装背景板**：第一章三块镜像背景、连续地面、检查点、鬼哥/梁警官；第二/三章单屏地板与 NPC。还没有 Tilemap、复杂碰撞、更多房间与战斗。
- **Resources 加载**：剧情资产放在 `Resources/Story` 便于脚手架；正式版建议 Addressables。
- **没有本地化**：中文硬编码在 StoryChapter 里；多语言需要 key 表。
- **没有自动测试**：目前只有 `ValidateAll` 的静态检查；正式版应加 EditMode/PlayMode 测试。

---

## 9. 下一轮建议排期

| 顺序 | 内容 | 产出 | 预计 |
|---|---|---|---|
| 1 | 第一章完整可玩 | 走动 → 对话 → 开箱 → 密信 → 梁警官 → 章末 | 1–2 天 |
| 2 | 第二、三章扩充 | 增加更多房间与可交互物 | 2–3 天 |
| 3 | UI 动效/适配 | 手柄、hover、分辨率 | 0.5 天 |
| 4 | 音频/配音/混音 | 预告片级声音 | 1–2 天 |
| 5 | 打包 / 真机测试 | Windows build | 0.5 天 |

## 10. 验收检查清单

- [ ] 打开 Boot，Play，Console 无红色报错。
- [ ] 点“开始新游戏”，先进入 Prologue，看完序章后自动进入 Chapter01。
- [ ] 序章 HUD 隐藏、不可操作，看完自动进第一章。
- [ ] 第一章左侧暗门可进赌场后台，拿收条后回停车场。
- [ ] 第二章按 小店 → 货仓 → 医院 → 据点 顺序推进。
- [ ] 第三章鬼哥/龙套必出；信任 ≥ 50 时阿七/红姐到场。
- [ ] 三章 A/D 能走动、Space 能跳跃；第一章检查点可激活，死亡后回最近检查点。
- [ ] 先和鬼哥说话后，储物箱才可交互；开箱后回探索，走到梁警官面前按 E。
- [ ] 第二章走到阿七面前按 E 开始对话；结束后回探索，再到梁警官面前按 E。
- [ ] 第三章先和梁警官谈，再走到周伯面前按 E 入席。
- [ ] 对话中按 R 能重置当前节点，且不会重复加信任/证据。
- [ ] 靠近储物箱按 E 才进入对话；按 Space 不会在探索状态误开对话。
- [ ] Space/点击能推进对话；打字机未完成时先补全。
- [ ] 选项可以用鼠标或 1/2/3 选择。
- [ ] Tab 打开证据公文包；Esc 关闭/暂停。
- [ ] 第一章拿到密信；走到梁警官面前选择提交后状态为“已提交”。
- [ ] 第二章拿到账本/磁带；持有三件必要证据、上交左轮、信任 ≥ 50 时 B2 选项不再显示“条件不足”。
- [ ] 第三章鸿门宴三选一可分别进入 A / B1 / B2 结局卡；B1 有枪声，B2 雨停。
- [ ] 退出 Play 再进，标题“继续”可读档回到当前章节。
- [ ] `Embers / 2. Validate Scaffold` 输出 Validation passed。
