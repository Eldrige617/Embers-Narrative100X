- **最终预告片**：deliverable/GroupX_Narrative100X_Trailer.mp4（2:05，含证据对峙与 AI 粤语配音）。
- **粤语AI台本**：184 条粤语口语化台词 + 角色/AI 语音分配；见 [Docs/Cantonese_Voice_Script.md](Docs/Cantonese_Voice_Script.md)。
- **文本口语化**：剧情、选项、对峙和部分 UI 提示已改成更自然的口语；见 [Docs/Dialogue_Localization.md](Docs/Dialogue_Localization.md)。
- **音效接入**：已接入 CC0 脚步、门、纸张、磁带、公文包、警笛、心跳、UI、对峙成功/失败、城市/室内环境与音乐床；见 [Docs/Audio_Integration.md](Docs/Audio_Integration.md)。

> **2026-12-25 合并说明**：已用组员最终版 余烬 最终.zip 替换工程，保留组员新增的幽灵/梁/周对峙卡牌与医院自动演出，并按用户选择恢复检查点、4帧待机动画和组员场景布局；同时保留本地 SceneTestWindow、groundMask=2048 修复和场景分组。详见 [Docs/Teammate_Final_Merge.md](Docs/Teammate_Final_Merge.md)。下方 README 中的场景数量/旧流程描述可能仍是组员原稿，以合并记录为准。

# 余烬 · EMBERS

> Narrative 100X · Assignment 8 · Group X  
> 一个以 1990 年代临州为背景的 2D 叙事分支动作游戏原型。

![TMP UI 总览](deliverable/Unity_脚手架_截图/00_总览.jpg)

## 当前状态

这是一个**可玩的 Unity 垂直切片**，不是完整游戏：

- 标题 → 序章 · 残夜 → 第一章 → 第二章 → 第三章 → 三种结局的窄流程已跑通。
- **BETA 观感可玩版**：背景自带地面负责画面，自建地面 Sprite 透明只保留 Collider；人物 Sprite 2 倍并位于画面下半区；头顶名字改为 Canvas UI 标签；第三章地面检测和两个检查点保留。详见 [Docs/BETA_Scene_Requirements.md](Docs/BETA_Scene_Requirements.md)。
- **新增美术已接入**：角色立绘、老幕僚死亡 4 帧、序章剪影、章节卡、赌场道具；详见 [Flow_Placeholders.md](Docs/Flow_Placeholders.md)。
- **流程占位符清单**：见 [Docs/Flow_Placeholders.md](Docs/Flow_Placeholders.md)。缺少的美术已用 【占位：...】 文字标出。
- **本次推进记录**：见 [Docs/Progress_Update_2026-12-12.md](Docs/Progress_Update_2026-12-12.md)。已恢复稳定场景，并加入序章、赌场后台、第二章场景链、第三章条件人物。
- **美术素材整合记录**：见 [Docs/ArtPack_Integration.md](Docs/ArtPack_Integration.md)。
- **组员 BETA 包对比/合并记录**：见 [Docs/Teammate_BETA_Changes.md](Docs/Teammate_BETA_Changes.md)。
- **UI/场景比例**：Canvas 参考分辨率从 1920×1080 调到 1536×864，所有文字/文本框整体放大 25%；立绘框反向缩放保持原大小；场景人物 Sprite 从 0.17 再放大 1.2 倍到 0.204；头顶名字放大到接近人物身高。
- **三章都升级为可走动探索**：
  - 序章：沈家老宅书房，静态剪影演出，不可操作，交代旧左轮来历。
  - 第一章：停车场 → 后巷 → 仓库外；左侧暗门可进入可选赌场后台，拿收条、遇周伯；章末和梁警官对话。
  - 第二章：街边小店 → 敌对货仓 → 医院病房 → 梁警官布场；证物在布场交给梁。
  - 第三章：鸿门宴仓库；最终场景只有沈烬和周伯；其他人物都在上一场布场。
  - 场景角色头顶有名字标签（沈烬/鬼哥/阿七/红姐/梁警官/周伯）。
  - 对话立绘只显示上半身；阿七/红姐/周伯/梁警官使用待机帧，不再用行走动画帧。
- 6 屏 UI 已换成 **TextMeshPro**：标题、HUD、对话、证据、暂停、结局。
- 场景之间加入 **黑屏淡出/淡入转场**（新游戏、章节切换、结局、返回标题），避免硬切。
- 编辑器按 Play 会自动从 Boot 开始；已通关存档点“继续”会重置到序章，不会回到 Ending。
- 已合入队友的 **9 个角色帧动画**；玩家接入待机/行走/空中 Animator，周伯/梁警官/红姐/阿七接入待机 Animator。
- 数据驱动：`StoryChapter` ScriptableObject 控制台词、立绘、选项、信任、证据和 flag。
- **三章剧情已写完**：第一/二/三章主线、三件可选证据、三个结局与独立尾声；B2 需要“持有必要证据 + 左轮上交 + 信任 ≥ 50”。
- 证据 / 信任 / B2 判定 / JSON 存档 / 三结局已接入。

## 快速开始

1. 安装 **Unity 2022.3.62f3c1**（Unity China/Tuanjie 版本即可）。
2. 用 Unity Hub 打开本仓库根目录。
3. 打开 `Assets/Game/Scenes/Boot.unity`。
4. 按 **Play** → 会自动从 **Boot（标题界面）** 开始，再点“开始新游戏”，先进入序章。

### 操作

| 输入 | 行为 |
|---|---|
| `A` / `D` 或方向键 | 第一章走动 |
| `Space` | 第一章跳跃；对话中推进 / 补全打字机 |
| `E` | 靠近鬼哥 / 储物箱时交互 |
| `R` | 探索中回到最近检查点；对话中重置当前节点 |
| 鼠标左键 | 推进对话 |
| `1` / `2` / `3` 或点击 | 选择选项 |
| `Tab` | 证据公文包 |
| `Esc` | 暂停 / 关闭证据 |

## 序章 + 第一章流程

`	ext
Boot（标题）
  └─ 开始新游戏 → Prologue（序章）
       ├─ 沈家老宅书房：沈父、少年沈烬、周伯剪影、杀手
       ├─ 旧左轮来历 / 灭门之夜
       └─ 自动进入 Chapter01_Parking
            ├─ 停车场：走到鬼哥面前，按 E
            ├─ 鬼哥：警告 / 可选「收条」→ ghost_talked → 返回探索
            ├─ 后巷 / 检查点
            ├─ 仓库外：按 E 打开储物箱，拿密信
            ├─ 回到探索，走到仓库外梁警官面前按 E
            ├─ 梁：交信 / 留信；告知周伯异常，请你协助收集证据
            ├─ 章末 → Chapter02_Hospital
            ├─ 可选：赌场后台（周伯短遭遇 / 收条）
            ├─ 第二章：街边小店 → 敌对货仓 → 医院 → 梁警官布场
            │    └─ 阿七真相 / 隐瞒；布场交证物/左轮
            ├─ 第三章：最终场景只有沈烬 + 周伯
            │    └─ 周伯入席 → 三选一
            └─ Ending A 余烬 / B1 灰烬 / B2 生火
`

## 工程结构

```text
Assets/Game/
├── Animation/           # 9 个角色 × 待机/行走/奔跑（队友提供）
├── Art/                 # 背景、角色、道具
├── Audio/               # 雨声、枪声、UI click
├── Data/Evidence/       # 7 个 EvidenceDefinition + EvidenceCatalog
├── Editor/              # ScaffoldBuilder / StoryBranchTest / ScaffoldRender
├── Prefabs/             # GameManager / UIRoot / Player
├── Resources/
│   ├── Fonts/           # Deng / STSong / STZhongsong（运行时动态 TMP 字体）
│   └── Story/           # 3 个 StoryChapter 资产
├── Scenes/
│   ├── Boot.unity
│   ├── Chapter01_Parking.unity
│   ├── Chapter02_Hospital.unity
│   ├── Chapter03_Warehouse.unity
│   └── Ending.unity
└── Scripts/
    ├── Core/            # GameManager / GameState / SaveSystem / SceneFlow / AudioDirector
    ├── Data/            # StoryChapter / EvidenceDefinition / EvidenceCatalog
    ├── Story/           # StoryPlayer / BootController / EndingController
    ├── UI/              # UIRoot / HUD / Dialogue / Evidence / Pause / Ending / FontProvider
    └── World/           # PlayerMotor2D / Interactable / Checkpoint / DeathZone / CameraFollow2D
```

## 编辑器工具

- `Embers / 1. Build Scaffold`：重新生成证据资产、3 章剧情、UI/Player/GameManager 预制体、5 个场景和 Build Settings。
- `Embers / 2. Validate Scaffold`：检查场景、章节、证据目录、状态逻辑和 UI 关键节点。

> **注意**：`Build Scaffold` 会覆盖生成场景和 Prefab。手工改过场景后不要再点它，先备份。

## 已验证

- `Embers / 2. Validate Scaffold`：5 场景、3 章、证据目录、状态逻辑、UI 节点全部通过。
- 运行时冒烟：Boot → Chapter01 玩家/鬼哥/储物箱/检查点/死亡区正常；鬼哥对话结束回探索；储物箱可开启；死亡后回检查点，`deaths +1`。

## 交付物

- [最新 v0.4 Story Complete](https://github.com/Eldrige617/Embers-Narrative100X/releases/tag/v0.4-story)
- [完整剧情大纲](Docs/Story_Outline.md)
- [队友动画合并说明](Docs/Teammate_Animation_Merge.md)

- [脚手架使用与继续制作指南](Docs/Embers_Scaffold_Guide.md)
- [快速说明](deliverable/Unity_脚手架说明.md)
- [UI 设计稿](deliverable/UI_界面设计/)
- [21 格分镜](deliverable/分镜_21镜/)
- [Assignment 8 PDF](deliverable/GroupX_Narrative100X_Assignment%208.pdf)
- [Assignment 8 PPTX](deliverable/GroupX_Narrative100X_Assignment%208.pptx)
- [预告片创作文档](deliverable/余烬_预告片创作文档.md)
- [预告片海报](deliverable/余烬_预告片海报_1920x1080.png)
- [预告片 MP4（3分59秒 · 1080p）](https://github.com/Eldrige617/Embers-Narrative100X/releases/download/v0.3-scaffold/EMBERS_Trailer_3m59s_1080p.mp4)（111MB，未放进 Git 历史）。

## 已知限制

- 第二、三章已接入场景链/条件人物，但商店、货仓、据点目前以过渡场景和短旁白为主，尚未做完整演出。
- 没有战斗、敌人 AI、Tilemap、复杂碰撞或关卡流式加载；三章剧情已完整可通。
- 立绘/美术/音频为课程原型占位素材，未做正式资产管线。
- 9 个角色的动画资源已导入；玩家 + 周伯/梁警官/红姐/阿七已接入 Animator，其余 NPC 仍是静态图。
- TMP 中文字体在运行时动态生成；首次进入标题会有一次性创建开销。
- UI 仍缺手柄导航、按钮动效、多分辨率精修。

## 下一轮

1. 第一章增加更多场景事件与镜头；三章主线已经完成。
2. 第二、三章增加更多房间与可交互物。
3. 战斗原型：最轻的“举枪 / 瞄准 / 一枪”，不先做完整战斗系统。
4. UI 动效、手柄、16:10 / 21:9 适配。

## 素材说明

本项目中的图片、字体、音频和影视素材仅用于课程作业/原型演示，版权归原权利人或课程素材库所有；未经授权请勿商用或再分发。代码与叙事文本为 Group X 课程作业内容。
