# BETA 观感但可玩 · 场景调整记录

- 日期：2026-12-12
- 工程：`D:\Unity 2D\Narrative`
- 目标：保留“大人物 + 低机位”的 BETA 观感，但恢复移动、跳跃、地面检测和检查点，让游戏可正常通关。

---

## 1. 为什么不直接保留原 BETA 参数

之前按截图四条直接应用后：

- 地面中心 `y=-6.5`，相机底部 `y=-5.4`，地面完全在画面外
- 玩家/NPC **根节点**放大 3.38/3.22 倍
- 第三章 `groundMask=0`
- 第一章删除 `Checkpoint_B`

结果：

- 人物 Collider、脚底、相机比例同时失衡
- 第三章不检测地面
- 地面看不见，人物像悬空/掉出画面
- 第一章少一个检查点

所以本次改成 **“只放大 Sprite，不缩放根节点”**，并重新调整相机和脚底。

---

## 2. 最终可玩参数

### 2.1 地面

```text
Ground y = -6.5
Ground 顶部 ≈ -6.02
```

### 2.2 相机

探索场景：

```text
orthographicSize = 8.5
CameraFollow.fixedY = -2.0
可视范围约 y = -10.5 ~ +6.5
```

所以低处的地面和约 8 单位高的人物都在画面内。

序章仍保持：

```text
orthographicSize = 5.4
```

### 2.3 玩家

```text
Player 根节点 scale = 1
Player Sprite scale = 0.68952
Player Sprite localY = 4.13712
```

视觉高度约：

```text
1200 / 100 × 0.68952 ≈ 8.27 单位
```

脚底仍然落在 Player 根节点。

Player Collider 保持正常：

```text
size = 0.9 × 2.0
```

不再被根节点放大。

### 2.4 NPC

```text
NPC 根节点 scale = 1
NPC Sprite scale = 0.65688
NPC Sprite localY = 3.94128
```

视觉高度约：

```text
1200 / 100 × 0.65688 ≈ 7.88 单位
```

脚底仍然落在 NPC 根节点。

NPC Collider 保持正常，交互范围没有被 3 倍放大。

### 2.5 头顶名字

```text
NpcNameLabel.height = 9.0
fontSize = 12
labelScale = 0.18
```

名字位于约 7.9 高的人物头顶。

### 2.6 第三章地面检测

```csharp
motor.groundMask = 1 << 11;
```

恢复第三章正常地面检测和跳跃。

### 2.7 检查点

`Checkpoint_B` 已恢复：

```text
Checkpoint_A x=4
Checkpoint_B x=17
```

两个检查点都在新的地面高度 `y=-6.0`。

---

## 3. 保留的 BETA 观感

虽然不是原始的 3 倍根节点，但视觉上仍然是 BETA 风格：

- 人物 Sprite 约 8 单位高
- 相机拉远到 8.5
- 机位降低到 -2
- 地面位于画面底部
- 名字巨大
- 人物和场景比例明显比正常版夸张

同时：

- 玩家能正常落地
- 能移动/跳跃
- NPC 交互正常
- 第三章能正常检测地面
- 两个检查点都在

---

## 4. 运行时验证

```text
[PlayableBeta] C1 scene=Chapter01_Parking
player=True grounded=True pos=(-6.50, -6.00, 0.00)
rootScale=1.00 spriteScale=0.69 camSize=8.5

[PlayableBeta] C3 scene=Chapter03_Warehouse
player=True grounded=True pos=(-6.50, -6.00, 0.00)
rootScale=1.00 spriteScale=0.69 camSize=8.5
```

`Embers / 2. Validate Scaffold`：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 5. 修改文件

```text
Assets/Game/Editor/ScaffoldBuilder.cs
Assets/Game/Prefabs/Player.prefab
Assets/Game/Scripts/World/NpcNameLabel.cs
Assets/Game/Scenes/Chapter01_Parking.unity
Assets/Game/Scenes/Chapter01_Casino.unity
Assets/Game/Scenes/Chapter02_Shop.unity
Assets/Game/Scenes/Chapter02_Storehouse.unity
Assets/Game/Scenes/Chapter02_Hospital.unity
Assets/Game/Scenes/Chapter02_Stronghold.unity
Assets/Game/Scenes/Chapter03_Warehouse.unity
```

---

## 6. 结论

这版是 **BETA 观感 + 可玩物理**：

- 视觉：大人物、低机位、低地面、巨大名字
- 物理：正常 Collider、正常地面检测、正常跳跃、两个检查点
- 可以继续走完序章 → 第一章 → 第二章 → 第三章 → 结局

原始的“根节点 3 倍 + 地面出画 + groundMask=0 + 删除 Checkpoint_B”仍可在 Git 历史 `3f542d9` 查看，但不再作为默认可玩版本。
