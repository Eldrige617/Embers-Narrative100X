# 《余烬》美术素材整合记录

- 日期：2026-12-12
- 素材包：`余烬_美术素材整合.zip`
- 素材包大小：78.9 MB，63 个文件
- 整理说明：`00_素材说明.txt` / `00_文件清单.csv`
- 当前工程：`D:\Unity 2D\Narrative`

## 1. 本次实际接入到游戏的美术

### 1.1 场景背景

替换当前同名背景，保留原 `.meta` GUID，所以现有场景不需要改引用：

| 工程文件 | 来源 |
|---|---|
| `Assets/Game/Art/Backgrounds/bg_parking.png` | `02_无人物场景背景/场景_雨夜停车场_无人物.png` |
| `Assets/Game/Art/Backgrounds/bg_hospital.png` | `02_无人物场景背景/场景_医院病房_无人物.png` |
| `Assets/Game/Art/Backgrounds/bg_warehouse.png` | `02_无人物场景背景/场景_鸿门宴仓库_无人物.png` |
| `Assets/Game/Art/Backgrounds/bg_study.png` | `02_无人物场景背景/场景_沈家老宅书房_无人物.png` |
| `Assets/Game/Art/Backgrounds/bg_shop.png` | `02_无人物场景背景/场景_街边小店_无人物.png` |

新增，供后续新流程使用：

| 工程文件 | 来源 |
|---|---|
| `Assets/Game/Art/Backgrounds/bg_casino.png` | `02_无人物场景背景/场景_赌场后台_无人物.png` |
| `Assets/Game/Art/Backgrounds/bg_stronghold.png` | `02_无人物场景背景/场景_和胜联据点_无人物.png` |
| `Assets/Game/Art/Backgrounds/bg_hostile_warehouse.png` | `02_无人物场景背景/场景_敌对货仓_无人物.png` |

### 1.2 角色立绘

| 工程文件 | 来源 | 状态 |
|---|---|---|
| `char_liang.png` | `角色_梁警官_立绘.png` | 替换，现有梁警官对话直接生效 |
| `char_shen_young.png` | `角色_少年沈烬_立绘.png` | 替换，序章备用 |
| `char_father.png` | `角色_沈父_立绘.png` | 替换，序章备用 |
| `char_advisor.png` | `角色_老幕僚_立绘.png` | 替换，第二章备用 |
| `char_shen_hero.png` | `角色_沈烬_立绘.png` | 替换 |
| `char_gang.png` | `角色_帮派龙套_立绘.png` | 新增 |
| `char_gui_portrait.png` | `角色_鬼哥_立绘.png` | 新增 |
| `char_shen_2d.png` | `角色_2D小人_立绘.png` | 新增 |

说明：

- `char_liang.png`、`char_shen_young.png` 等是**同名替换**，GUID 不变，剧情资产无需重连。
- 鬼哥的场景小人不换，仍然是 `char_gui.png`（待机帧），避免场景里的鬼哥突然变成大立绘。
- 新增的 `char_gui_portrait.png` 供后续对话框/立绘使用。

### 1.3 主角表情差分

以下文件全部同名替换，现有对话立绘直接使用新图：

```text
face_calm.png    ← 沈烬_表情_常态冷峻.png
face_sad.png     ← 沈烬_表情_悲伤.png
face_angry.png   ← 沈烬_表情_愤怒.png
face_alert.png   ← 沈烬_表情_警觉.png
face_smile.png   ← 沈烬_表情_释然微笑.png
face_shock.png   ← 沈烬_表情_震惊.png
```

新增：

```text
face_blank.png   ← 沈烬_面部_无表情白模.png
```

### 1.4 道具

| 工程文件 | 来源 |
|---|---|
| `Assets/Game/Art/Props/gun.png` | `03_角色立绘与道具/道具_旧左轮.png` |

## 2. 未接入运行时的素材

以下素材只作为参考资料保存，不参与当前场景/构建：

```text
Docs/ArtPack/01_场景原图/
Docs/ArtPack/04_角色设定参考/
Docs/ArtPack/05_主角表情差分/
Docs/ArtPack/06_角色动作四帧/
```

其中：

- `01_场景原图` 是带人物的整图，用于构图参考；
- `04_角色设定参考` 是设定图；
- `05` 包含表情总览和白模；
- `06_角色动作四帧` 是 2346×1005 白底四帧动作图，**不能直接替换当前透明单帧动画**，只作为后续重切帧/补动作的参考。

## 3. 导入设置

新增的 7 个 Sprite 由：

`Assets/Game/Editor/ArtPackImporter.cs`

统一设置为：

```text
Texture Type: Sprite
Sprite Mode: Single
Pixels Per Unit: 100
Max Size: 2048
Mipmap: Off
Alpha Is Transparency: On
```

已有同名替换文件保留原 `.meta` 和 GUID，因此：

- 场景背景引用不变
- 剧情立绘引用不变
- 立绘裁切框仍按原逻辑工作

## 4. 对当前游戏的影响

立即生效：

- 标题/结局背景使用新的 `bg_parking`
- 第一章停车场背景换成新版
- 第二章医院背景换成新版
- 第三章仓库背景换成新版
- 梁警官立绘换成新版
- 沈烬表情差分换成新版
- 旧左轮道具图换成新版

不会立即生效：

- 沈家老宅书房、街边小店、赌场后台、和胜联据点、敌对货仓背景已入库，但**当前还没有对应场景**
- `char_gang`、`char_gui_portrait`、`char_shen_2d`、`face_blank` 已入库，但当前剧情未引用
- 四帧动作图只作为参考，没有替换动画帧

## 5. 重要提醒

当前三章场景仍是组员 BETA 的调试布局（见 [Teammate_BETA_Changes.md](Teammate_BETA_Changes.md)），本次只替换美术资源，没有修场景物理。

因此：

- 视觉上会看到新背景/新立绘；
- 但人物位置、地面高度、`groundMask=0` 等问题仍然存在；
- **不要运行 `Embers / 1. Build Scaffold`**，否则会把组员场景覆盖回主线生成器版本，也会重新生成引用关系。

## 6. 校验

- 新素材已生成 `.meta`
- Sprite 导入设置已检查
- 同名替换文件 GUID 未变
- `Embers / 2. Validate Scaffold` 可在美术替换后继续通过

## 7. 后续建议

把新背景接到目标流程时：

1. 先恢复 `452b107` 的稳定场景；
2. 按 [Game_Flow_Gap_Analysis.md](Game_Flow_Gap_Analysis.md) 的 P1/P2 阶段建场景；
3. 场景背景直接使用：

```text
bg_study       序章
bg_parking     第一章
bg_casino      第一章赌场后台
bg_shop        第二章街边小店
bg_hostile_warehouse  第二章货仓
bg_hospital    第二章医院
bg_stronghold  第二章和胜联据点
bg_warehouse   第三章
```

4. 需要阿七/红姐/周伯的新立绘时，再从动作四帧里切上半身，或让美术补 1024×1536 立绘。
