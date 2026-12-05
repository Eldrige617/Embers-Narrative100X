# 《余烬》Unity 可玩脚手架 · 快速说明

> 工程：`D:\Unity 2D\Narrative`｜Unity 2022.3.62f3c1
> 入口场景：`Assets/Game/Scenes/Boot.unity`
> 详细指南：[Docs/Embers_Scaffold_Guide.md](Docs/Embers_Scaffold_Guide.md)

## 已经能跑什么

- **标题 → 第一章 → 第二章 → 第三章 → 三种结局** 的完整窄流程。
- **黑屏转场**：新游戏/继续、章节切换、结局、返回标题都有 0.35 秒淡出 + 0.5 秒淡入，不再硬切。
- **初始页面**：编辑器按 Play 会强制从 Boot 标题开始；通关后点“继续”会重置到第一章。
- **角色动画**：队友的 9 个角色帧动画已导入；玩家接入待机/行走/空中 Animator，周伯/梁警官/红姐/阿七接入待机 Animator。
- **第一章探索层（双房间 + 鬼哥 NPC）**：A/D 走动、Space 跳跃、E 交互；先和鬼哥说话，再到仓库外开储物箱；两段深坑会送回最近检查点；进入新区域会更新 HUD 地点。
- **数据驱动剧情**：`StoryChapter` 资产控制台词、立绘、选项、信任、证据与 flag；加剧情主要改资产。
- **证据系统**：4 件必要 + 3 件可选；持有 / 提交 / 左轮上交分开记录。
- **信任与 B2 判定**：持有密信/账本/磁带 + 左轮上交 + 信任 ≥ 50 + 鸿门宴选择配合警方；最终选择时统一提交。
- **完整三章剧情**：三件可选证据、三个结局与独立尾声；Embers / 4. Test Story Branches 自动跑 B2/B1/A。
- **存档 / 读档**：JSON 自动存到 `Application.persistentDataPath/embers_save.json`。
- **TMP 正式 UI**：标题、HUD、对话、证据公文包、暂停、结局卡；中文用运行时动态 TMP 字体。
- **一键生成 / 验证**：Unity 菜单 `Embers / 1. Build Scaffold`、`Embers / 2. Validate Scaffold`。

## 打开方式

1. 回到 Unity，等待 `Assets/Game`、`Assets/TextMesh Pro` 导入并编译完成（必要时 `Ctrl+R`）。
2. 打开 `Assets/Game/Scenes/Boot.unity`。
3. 按 **Play**，会自动从 **Boot（标题界面）** 开始；点“开始新游戏”。

### 操作

| 输入 | 行为 |
|---|---|
| `A` / `D` 或方向键 | 第一章走动 |
| `Space` | 第一章跳跃；对话中推进 / 补全文本 |
| `E` | 靠近鬼哥 / 储物箱时交互 |
| `R` | 探索中回检查点；对话中重置当前节点 |
| 鼠标左键 | 推进对话 |
| 点击选项 / `1` `2` `3` | 选择 |
| `Tab` | 证据公文包 |
| `Esc` | 暂停 / 关闭证据 |

## 目前还是“第一章探索 + 后两章对话”的窄流程

还没有：

- 战斗；
- 第二、三章的探索结构与更多可交互物件；
- 更完整的第一章关卡（更多房间、敌人/战斗）；
- 完整立绘、配音、BGM、混音；
- 第二、三章的走动探索（目前是对话 + 选择，剧情已完整）；
- 鬼哥/沈父/老幕僚/帮派龙套的动画接入（资源已导入）；
- 手柄导航、UI 动效、多分辨率精修。

完整剧情见：[Story_Outline.md](../Docs/Story_Outline.md)

## 下一轮最值得做的 3 件事

1. **第一章叙事补完**：在停车场到仓库之间加更多剧情事件、镜头和梁警官电话，把流程做成 3–5 分钟 demo。
2. **第二、三章探索化**：医院、仓库也改成可走动场景，复用 `PlayerMotor2D` + `Interactable`。
3. **UI 动效/适配**：hover、手柄焦点、16:10/21:9 安全区、证据状态淡入。

## 重要提醒

- `Embers / 1. Build Scaffold` 会**重建** 5 个场景、UIRoot 和 Player 预制体；手工改过场景后不要再点它（先备份）。
- 剧情资产在 `Assets/Game/Resources/Story/`；证据定义在 `Assets/Game/Data/Evidence/`，证据总表是 `EvidenceCatalog.asset`。
- 节点名（TitlePanel / DialoguePanel / Choices/Choice0、Row0/Name 等）被 UI 脚本按名字查找；改名要同步改脚本。
- UI 截图：`deliverable/Unity_脚手架_截图/`。
