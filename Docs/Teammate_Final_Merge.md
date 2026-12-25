# 组员最终版合并记录

- 日期：2026-12-25
- 来源：`C:\Users\Mortis\Downloads\余烬 最终.zip\余烬 最终.zip`
- 解压目录：`D:\Unity 2D\Teammate_Final_Extract\余烬 最终`
- 本地备份：`D:\Unity 2D\Narrative_Backup_Before_TeamFinal`
- 结论：组员最终版已替换本地工程；按用户确认保留组员的新玩法、检查点、4 帧待机动画、场景布局，同时补回本地 SceneTestWindow、groundMask 修复和场景分组。

---

## 1. 组员做了什么

### 1.1 证据对峙卡牌玩法

新增 3 个对峙：

```text
Confrontation_01_Ghost   对手：鬼哥
Confrontation_02_Liang   对手：梁警官
Confrontation_03_Zhou    对手：周伯
```

相关目录：

```text
Assets/Game/Confrontation/
├─ Data/Confrontation_Ghost.asset
├─ Data/Confrontation_Liang.asset
├─ Data/Confrontation_Zhou.asset
└─ Prefabs/ConfrontationUI.prefab
   Prefabs/EvidenceCard.prefab

Assets/Game/Scenes/Confrontation/
Assets/Game/Scripts/Confrontation/
```

新增代码：

```text
ConfrontationController
ConfrontationDefinition
ConfrontationUI
EvidenceCardView
ConfrontationStoryReturn
```

对峙数据：

- 鬼哥：目标 50 分，最多出 2 张证据
- 梁警官：目标 70 分，最多出 3 张证据
- 周伯：目标 75 分，最多出 3 张证据

### 1.2 医院自动演出

新增：

```text
HospitalCinematicDirector
```

组员把第二章医院改成纯背景剧情：

1. 自动播放医院主线对白
2. 锁定探索、隐藏人物
3. 发放账本（ledger）和磁带（tape）
4. 自动进入梁警官布场

### 1.3 流程接入

组员版主线：

```text
第一章停车场
  → 鬼哥对话
  → Confrontation_01_Ghost 证据追问
  → 通过后才能打开储物箱
  → 梁警官
  → 第二章街边小店
  → 敌对货仓
  → 第二章医院（自动演出）
  → 第二章梁警官布场
  → Confrontation_02_Liang
  → 第三章鸿门宴
  → Confrontation_03_Zhou
  → final 三选一
  → 结局 A / B1 / B2
```

### 1.4 新音频、灯光、测试场景

新增：

- 对峙音效：card-place、card-slide
- 医院灯光：character_contact_shadow、hospital_vignette、soft_radial_glow
- `briefcase_noir` 背景
- `Whitebox_NarrativeLab`
- `MCP_Connection_Test`
- 若干 `ConfrontationSceneBuilder` / `HospitalCinematicSceneBuilder` 编辑器脚本

Build Settings 从 10 个场景增加到 13 个：

```text
10 个原有场景
+ Confrontation_01_Ghost
+ Confrontation_02_Liang
+ Confrontation_03_Zhou
```

---

## 2. 与本地最新版的冲突

组员版是从较早的本地状态继续做的，所以没有包含本地后面的这些改动：

| 内容 | 组员版 | 本地最新版 |
|---|---|---|
| 第一章检查点 | 有 Checkpoint_A / B | 已删除 |
| 待机动画 | 4 帧，含 03 | 删除 03，2 帧 |
| 场景位置 | 组员版位置 | 手调位置 |
| NPC Sprite 旋转 | 组员版 | 部分手调旋转 |
| 场景分组 | 无 | 场景/环境/人物/交互/区域/系统 |
| groundMask | Stronghold/Ch3 为 0 | 已修复为 2048 |
| 编辑器工具 | 没有 SceneTestWindow | 有 SceneTestWindow |
| 文档 | 未同步对峙/医院改动 | 有本地新增文档 |

用户确认后的处理：

```text
证据对峙 + 医院自动演出     → 保留组员版
第一章检查点                → 使用组员版 A/B
待机动画                    → 使用组员版 4 帧
场景位置 / NPC 旋转         → 使用组员版布局
SceneTestWindow             → 保留本地
groundMask=2048 修复        → 保留本地
场景分组                    → 保留本地分组
```

---

## 3. 本次实际替换/补回的内容

### 3.1 已从组员版替换

```text
Assets
ProjectSettings
Packages
Library
Docs（组员文档）
README.md
.gitignore
.gitattributes
```

### 3.2 已补回本地内容

```text
Assets/Game/Editor/SceneTestWindow.cs
Assets/Game/Editor/SceneTestWindow.cs.meta
Assets/Game/Scripts/World/SceneActorMarker.cs
Assets/Game/Scripts/World/SceneActorMarker.cs.meta
Docs/Scene_Hierarchy_Guide.md
Docs/Scene_Test_Window.md
Docs/Story_Text_For_Word.txt
```

`SceneTestWindow` 已扩展到 13 个构建场景，并加入组员版对峙场景入口。

### 3.3 已补回本地修复

- `Chapter02_Stronghold`、`Chapter03_Warehouse` 的 Player `groundMask` 从 0 改回 2048（Ground = Layer 11）
- 10 个原场景根层级重新整理为 `场景/环境/人物/交互/区域/系统`
- 静态人物补 `SceneActorMarker`
- `PlayerMotor2D` / `NpcNameLabel` 补 `[SelectionBase]`
- 修复组员版 `ScaffoldBuilder.ValidateAll` 的 Toast 路径校验：
  - 兼容 `Toast/ToastText`
  - 兼容 `Toast/NoticeGroup/ToastText`

---

## 4. 验证

组员版校验：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

合并后全部场景加载冒烟：

```text
[TeamFinal] Prologue            gm=True ui=True player=False story=True
[TeamFinal] Chapter01_Parking   gm=True ui=True player=True  story=True
[TeamFinal] Chapter01_Casino    gm=True ui=True player=True  story=True
[TeamFinal] Chapter02_Shop      gm=True ui=True player=True  story=True
[TeamFinal] Chapter02_Storehouse gm=True ui=True player=True story=True
[TeamFinal] Chapter02_Hospital  gm=True ui=True player=False story=True
[TeamFinal] Chapter02_Stronghold gm=True ui=True player=True story=True
[TeamFinal] Chapter03_Warehouse gm=True ui=True player=True  story=True
[TeamFinal] Confrontation_01_Ghost  gm=True ui=True confrontation=True
[TeamFinal] Confrontation_02_Liang  gm=True ui=True confrontation=True
[TeamFinal] Confrontation_03_Zhou   gm=True ui=True confrontation=True
[TeamFinal] Ending              gm=True ui=True story=False
```

- 原有 10 个场景已分组
- 3 个对峙场景保持组员原始层级
- 医院场景按组员设计为自动演出，因此 `player=False`
- 第三章仍有玩家和周伯

---

## 5. 仍需要注意

1. **组员的 README / Docs 没同步新玩法**
   - README 仍写 5 场景、旧流程
   - 本次新增了 3 个对峙场景、证据卡牌、医院自动演出
   - 需要后续统一更新

2. **Stronghold 的流程与本地旧版不同**
   - 本地旧版：直接和梁警官三选一交接证据
   - 组员版：先进入 `Confrontation_02_Liang`，成功后回到 `liang_case_success/failure`
   - 旧的 `liang_pre` 节点仍在资产中，但场景交互以对峙入口为主

3. **第三章最终选择前有周伯对峙**
   - 组员版：先 `Confrontation_03_Zhou`，再回到 `final` 三选一
   - 周伯对峙中左轮会触发 `ending_b1` 的立即结局逻辑，需实际试玩确认是否符合预期

4. **组员版有 `com.coplaydev.unity-mcp` 包**
   - 来自组员的 MCP 开发工具依赖
   - 不影响剧情流程，但会在首次打开时触发包解析
   - 本次保留，尚未删除

5. **旧的 `StoryBranchTest` 仍是旧流程测试**
   - 未覆盖新的卡牌对峙与医院自动演出
   - 不要把它当作新流程的完整回归测试

6. **本地 `Docs/Story_Text_For_Word.txt` 是合并前文本**
   - 还没有补入“证据对峙”“医院自动演出”等组员新流程
