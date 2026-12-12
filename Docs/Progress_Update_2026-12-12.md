# 《余烬》阶段性推进记录

> 2026-12-12 追加：完整流程已跑通，缺少美术的位置用文字占位。清单见 [Flow_Placeholders.md](Flow_Placeholders.md)。


> 注：之后按反馈做了 BETA 观感可玩版：背景地面负责画面、透明 Collider 防掉、人物 Sprite 2 倍并位于下半区、Canvas 名字标签、第三章 groundMask 和两个检查点恢复。详见 [BETA_Scene_Requirements.md](BETA_Scene_Requirements.md)。

- 日期：2026-12-12
- 工程：`D:\Unity 2D\Narrative`
- 阶段目标：用现有美术资源，把目标流程中能落地的部分先做出来
- 结论：已完成 **序章、第一章赌场后台、第二章场景链、第三章条件人物** 四块；三章主线仍可完整通关。

---

## 0. 先说明一个必要处理

之前按“直接合并组员 BETA 场景”的要求，把三章的组员手调场景全部覆盖了进来。那版场景存在：

- 地面下移到相机下方
- 玩家/NPC 被放大到 3 倍以上
- 第三章 `groundMask = 0`
- 第一章 `Checkpoint_B` 被删除
- 人物位置/脚底不一致

为了让这次新增内容能实际试玩，本次先把三章恢复到稳定基线：

```text
452b107 merge: keep boundary walls from teammate BETA...
```

然后在此基础上：

- 第一章由生成器重建为稳定版
- 第二、三章恢复 `452b107` 场景
- 再往里面加序章、赌场后台、第二章场景链、第三章条件人物

组员 BETA 场景仍保留在 Git 历史中（`bc70ca1`、`4a99fd1`），需要回看可以切 commit。

---

## 1. 序章 · 残夜

### 新增

- `Assets/Game/Scenes/Prologue.unity`
- `Assets/Game/Resources/Story/Prologue.asset`

### 内容

- 背景：新版 `bg_study` 沈家老宅书房
- 静态人物：
  - 沈父
  - 少年沈烬
  - 周伯剪影
  - 杀手龙套
- 15 段对话：
  - 旧左轮来历
  - “枪不是用来报仇的”
  - 周伯带和胜联的人来
  - 枪响、父亲倒下
  - 十年后沈烬的自白
- 不可操作：
  - 没有 Player
  - HUD 隐藏
  - Tab/Esc 被屏蔽
  - 只能 Space/点击推进
- 播完自动进入 `Chapter01_Parking`

### 代码

- `StoryPlayer.hideHud`
- `UIRoot.ShowCinematic()`
- `SceneNames.Prologue`
- `SceneFlow.NextChapter("Prologue") → Chapter01`
- `GameManager.NewGame()` 初始章节改为 Prologue
- `TitleUI` / `EndingUI` 的新游戏入口改为 Prologue

### 验证

```text
[PrologueSmoke] scene=Prologue
story=True playing=True hud=False dialogue=True player=False
father=True young=True zhou=True killer=True

[PrologueSmoke] after scene=Chapter01_Parking
hud=True chapter=Chapter01_Parking
```

---

## 2. 第一章 · 赌场后台

### 新增场景

```text
Assets/Game/Scenes/Chapter01_Casino.unity
```

使用新版美术：

```text
bg_casino.png
```

### 进入方式

第一章停车场左侧增加一个暗门/入口：

```text
Parking_CasinoDoor
位置约 x = -8.2
按 E → Chapter01_Casino
```

赌场后台右侧有出口：

```text
Casino_Exit
按 E → Chapter01_Parking
```

### 内容

- 周伯在后台：
  - “你不该来这儿。”
  - “有些人，拿了东西就再也走不出去。”
- 帮派龙套静态人物
- 桌角收条可拾取：
  - `receipt`
  - 按 E 拿取，进入背包
- 这是可选子地图，不推进章节；玩家可以只逛一圈就回停车场

### 新增剧情资产

```text
Assets/Game/Resources/Story/Chapter01_Casino.asset
```

### 代码

- `SceneDoor.cs`：场景门，按 E 切换场景
- `BuildCasinoStory()`
- `BuildCasinoExploration()`
- `CreateSceneDoor()`
- `CreateEvidencePickup()`
- `ScaffoldBuilder.BuildChapter01AndCasino()`

### 验证

```text
[CasinoSmoke] centerDoor=Chapter01_Casino
[CasinoSmoke] casino scene=Chapter01_Casino
player=True hud=True zhou=True receipt=True exit=True auto=False
[CasinoSmoke] receiptOwned=True dialogue=True
```

---

## 3. 第二章 · 场景链

目标流程：

```text
街边小店 → 敌对货仓 → 医院病房 → 和胜联据点
```

本次已接成：

```text
Chapter01_Parking
  └─ Chapter02_Shop
       └─ Chapter02_Storehouse
            └─ Chapter02_Hospital（原医院剧情）
                 └─ Chapter02_Stronghold
                      └─ Chapter03_Warehouse
```

### 新增场景

| 场景 | 背景 | 作用 |
|---|---|---|
| `Chapter02_Shop` | `bg_shop` | 过渡探索，按 E 去货仓 |
| `Chapter02_Storehouse` | `bg_hostile_warehouse` | 过渡探索，按 E 去医院 |
| `Chapter02_Stronghold` | `bg_stronghold` | 自动播放的据点短演出，播完进第三章 |

### 新增剧情资产

```text
Chapter02_Shop.asset
Chapter02_Storehouse.asset
Chapter02_Stronghold.asset
```

- 小店/货仓：只有一段环境旁白，不自动播放，HUD 绑定章节
- 据点：3 段旁白，自动播放，结束调用 `CompleteChapter("Chapter02_Stronghold")`

### 代码

- `SceneNames.Chapter02Shop / Storehouse / Stronghold`
- `SceneFlow.ForChapter / NextChapter` 更新：

```text
Chapter01_Parking → Chapter02_Shop
Chapter02_Shop → Chapter02_Storehouse
Chapter02_Storehouse → Chapter02_Hospital
Chapter02_Hospital → Chapter02_Stronghold
Chapter02_Stronghold → Chapter03_Warehouse
```

- `BuildLinkExploration()`：过渡场景的玩家/地面/相机/门
- `BuildStrongholdActors()`
- `ScaffoldBuilder.BuildChapter02ChainOnly()`

### 验证

```text
[ChainSmoke] shop scene=Chapter02_Shop player=True door=Chapter02_Storehouse
[ChainSmoke] store scene=Chapter02_Storehouse player=True door=Chapter02_Hospital
[ChainSmoke] strong scene=Chapter02_Stronghold playing=True hud=True
[ChainSmoke] after=Chapter03_Warehouse chapter=Chapter03_Warehouse
```

---

## 4. 第三章 · 条件人物

### 新增

- `Chapter03Cast.cs`
- `BuildWarehouseExploration()` 增加：
  - 鬼哥（必出）
  - 帮派龙套（必出）
  - 阿七（`trust >= 50` 才出现）
  - 红姐（`trust >= 50` 才出现）

### 规则

```text
信任 >= 50：阿七、红姐到场
信任 < 50：阿七、红姐缺席
```

鬼哥、帮派龙套始终在场。

### 代码

- `Chapter03Cast` 在场景开始时读取 `GameManager.State.trust`
- 场景重建方法：

```text
Embers / 1d. Build Chapter03 Only
```

### 验证

```text
[CastSmoke] scene=Chapter03_Warehouse trust0
ghost=True gang=True qi=False hong=False trust=0
```

说明：`Chapter03Cast` 只在场景加载时计算一次；如果已经在第三章里临时改信任值，需要重新加载第三章才会刷新。正常流程中信任在第二章结束前已经确定，因此没有问题。

---

## 5. 美术资源使用

本次新增场景全部使用现有美术：

| 用途 | 资源 |
|---|---|
| 序章书房 | `bg_study` |
| 赌场后台 | `bg_casino` |
| 街边小店 | `bg_shop` |
| 敌对货仓 | `bg_hostile_warehouse` |
| 和胜联据点 | `bg_stronghold` |
| 医院 | `bg_hospital` |
| 鸿门宴 | `bg_warehouse` |
| 沈父/少年/鬼哥/梁/龙套 | 新版角色立绘 |
| 沈烬表情 | 新版 6 张表情差分 |
| 旧左轮 | 新版 `gun.png` |

未直接使用的：

- `06_角色动作四帧` 仍作为参考图，未替换现有透明单帧动画
- `04_角色设定参考` 仅参考
- `01_场景原图` 仅构图参考

---

## 6. Build Settings

当前顺序：

```text
Boot
Prologue
Chapter01_Parking
Chapter01_Casino
Chapter02_Shop
Chapter02_Storehouse
Chapter02_Hospital
Chapter02_Stronghold
Chapter03_Warehouse
Ending
```

共 **10 个场景、8 个剧情资产**：

```text
Prologue
Chapter01_Parking
Chapter01_Casino
Chapter02_Shop
Chapter02_Storehouse
Chapter02_Hospital
Chapter02_Stronghold
Chapter03_Warehouse
```

`Embers / 2. Validate Scaffold` 已通过。

---

## 7. 当前完整流程

```text
Boot（标题）
  └─ 开始新游戏
       └─ Prologue（序章 · 残夜）
            └─ Chapter01_Parking
                 ├─ 可选：Chapter01_Casino（赌场后台）
                 ├─ 鬼哥 → 储物箱 → 梁警官
                 └─ Chapter02_Shop
                      └─ Chapter02_Storehouse
                           └─ Chapter02_Hospital
                                └─ Chapter02_Stronghold
                                     └─ Chapter03_Warehouse
                                          └─ Ending A / B1 / B2
```

---

## 8. 本次没有完成的部分

以下仍属于后续任务：

1. **第二章商店/货仓的正式剧情内容**
   - 目前是过渡探索场景，只有环境旁白
   - 还没有老幕僚战死演出
   - 还没有阿七“正常/重伤”状态切换
2. **证据阶段 0→1 / 2→3 的显式标记**
   - 目前仍靠 `evidenceOwned`
   - HUD 没有“阶段”文本
3. **章节解锁按持有道具检查**
   - 目前由章节完成自动推进；证据是自动入包，所以实际不会卡章
4. **第三章梁警官“场外布控”**
   - 当前仍是场内先谈证据/左轮
5. **阿七/红姐条件出场的台词差异**
   - 现在只控制 GameObject 显隐，结局文本没有按缺席分叉
6. **赌场后台的更多交互**
   - 目前只有周伯短对话 + 收条

---

## 9. 验证记录

```text
PrologueSmoke:
scene=Prologue story=True playing=True hud=False dialogue=True player=False
father=True young=True zhou=True killer=True
after=Chapter01_Parking hud=True chapter=Chapter01_Parking

CasinoSmoke:
centerDoor=Chapter01_Casino
casino player=True hud=True zhou=True receipt=True exit=True auto=False
receiptOwned=True dialogue=True

ChainSmoke:
shop player=True door=Chapter02_Storehouse
store player=True door=Chapter02_Hospital
strong playing=True hud=True
after=Chapter03_Warehouse chapter=Chapter03_Warehouse

CastSmoke:
trust0 ghost=True gang=True qi=False hong=False
```

`Embers / 2. Validate Scaffold`：通过。

---

## 10. 相关文件

### 新增

```text
Assets/Game/Scenes/Prologue.unity
Assets/Game/Scenes/Chapter01_Casino.unity
Assets/Game/Scenes/Chapter02_Shop.unity
Assets/Game/Scenes/Chapter02_Storehouse.unity
Assets/Game/Scenes/Chapter02_Stronghold.unity

Assets/Game/Resources/Story/Prologue.asset
Assets/Game/Resources/Story/Chapter01_Casino.asset
Assets/Game/Resources/Story/Chapter02_Shop.asset
Assets/Game/Resources/Story/Chapter02_Storehouse.asset
Assets/Game/Resources/Story/Chapter02_Stronghold.asset

Assets/Game/Scripts/World/SceneDoor.cs
Assets/Game/Scripts/World/Chapter03Cast.cs
```

### 修改

```text
Assets/Game/Scripts/Core/SceneFlow.cs
Assets/Game/Scripts/Core/GameManager.cs
Assets/Game/Scripts/Story/StoryPlayer.cs
Assets/Game/Scripts/UI/UIRoot.cs
Assets/Game/Scripts/UI/TitleUI.cs
Assets/Game/Scripts/UI/EndingUI.cs
Assets/Game/Editor/ScaffoldBuilder.cs
ProjectSettings/EditorBuildSettings.asset
```

### 文档

```text
Docs/Game_Flow_Gap_Analysis.md
Docs/ArtPack_Integration.md
Docs/Teammate_BETA_Changes.md
Docs/Story_Outline.md
Docs/Embers_Scaffold_Guide.md
README.md
```

---

## 11. 建议下一阶段

优先级从高到低：

1. 第二章商店/货仓的正式剧情（老幕僚死亡、阿七状态）
2. 证据阶段/章节门槛的显式 UI
3. 第三章条件同伴的缺席台词
4. 第三章梁警官场外布控
5. 赌场后台增加更多可选交互


---

## 12. 布场与最终场景调整

- 上交证物从最终场景移到 Chapter02_Stronghold（梁警官布场）
- 布场集中所有非周伯角色：梁、鬼哥、龙套、阿七、红姐
- 梁警官交互节点 liang_pre 负责三选一交付
- 最终 Chapter03_Warehouse 只保留 Player + 周伯
- 任务提示只显示在布场；最终章节目标为空
- 所有探索场景 CameraFollow2D.fixedY = 1.2，人物整体下移


---

## 13. 新增美术接入

已接入：

- 4 张角色立绘：阿七正常/重伤、红姐、周伯
- 老幕僚死亡演出 4 帧
- 序章剪影 5 张 + 枪火/血迹
- 章节卡 4 张
- 赌场道具 6 个

技术改动：

- StoryLine.fullscreen：支持每句台词切换全屏 CG
- DialogueUI 自动创建全屏 CG 层，放在 HUD/对话框下方
- 新增 Assets/Game/Art/Portraits、CG，并扩充 ScaffoldBuilder.ImportArt
- 角色对话立绘切换到新立绘，场景待机帧保持不变

验证：

`	ext
[CgSmoke] prologue cg=True sprite=chapter_card_00
[CgSmoke] ch1 cg=True sprite=chapter_card_01
[CgSmoke] store cg=True sprite=advisor_death_01
Validation passed: 10 scenes, 8 chapters...
`


---

## 14. 场景层级整理

- Room_B/Room_C/Room_梁 是 HUD 区域触发器，不是美术。
- 已重命名为 区域_后巷、区域_仓库外、区域_梁警官_停车场、区域_梁警官_医院、区域_过渡、区域_布场。
- 给 Player/NPC/静态人物根节点加 [SelectionBase]，点角色优先选中根节点。
- Animator.applyRootMotion = false，动画只切 Sprite 帧，不再拉根节点。
- 移动角色时请移动 Player / NPC_xxx 根节点，不要移动 Sprite 子物体。
- 验证：NPC 根节点移动后位置保持（PosSmoke）。


---

## 15. 所有场景统一整理

- 所有场景根节点统一为 场景，下分 环境 / 人物 / 交互 / 区域 / 系统。
- 第一章重复背景改名为 背景_后巷 / 背景_仓库外。
- 赌场后台删除 6 个叠加道具，只保留背景自带桌面。
- 所有场景重新生成，10 个场景逐一加载测试通过。
- Validation passed: 10 scenes, 8 chapters...


---

## 16. 场景测试窗口

新增编辑器菜单：

`	ext
Embers / 测试 / 场景测试窗口
`

- 任意场景直接播放，不经过序章
- 带状态播放：自动填证据/信任/flag
- 带状态播放会备份存档，退出 Play 后恢复
- 另有 恢复测试前存档 菜单
- 未修改相机逻辑
