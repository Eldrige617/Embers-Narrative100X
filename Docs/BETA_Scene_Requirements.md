# BETA 观感但可玩 · 场景调整记录

- 日期：2026-12-12
- 工程：`D:\Unity 2D\Narrative`
- 反馈：停车场背景本身已经画了地面；自己加的平台不应显示，只需保留 Collider 防止掉出游玩范围。
- 目标：使用背景自带的停车场地面，让角色与背景融合；保留大人物/低机位观感，同时恢复移动、跳跃、地面检测和检查点。

---

## 1. 最终做法

### 1.1 地面只保留碰撞，不显示 Sprite

生成器 `CreateGround()`：

```csharp
ground.transform.position = new Vector3(x, -3.7f, 0f);

var sr = ground.GetComponent<SpriteRenderer>();
sr.sprite = s["platform"];
sr.color = new Color(1f, 1f, 1f, 0f); // 完全透明
sr.sortingOrder = 2;
```

保留：

- `BoxCollider2D`
- `layer = 11`
- 地面高度 `y=-3.7`，顶部约 `-3.22`

去掉：

- 自己绘制的 `platform` 平台画面

效果：

- 画面里看到的是 **停车场背景自带的地面**
- 玩家不会掉出关卡
- 角色脚底与背景地面重合

### 1.2 玩家/NPC 回到背景地面高度

```text
玩家根节点 y = -3.2
NPC 根节点 y = -3.2
检查点 y = -3.2
储物箱 y = -2.42
赌场收条 y = -2.6
```

不再使用 `-6.0` 的低地面坐标。

### 1.3 相机

```text
orthographicSize = 6.2
CameraFollow.fixedY = 0.2
可视范围约 y = -6.0 ~ +6.4
```

背景高度 `10.88`，基本填满画面；底部的少量黑边由 HUD/对话框覆盖。

### 1.4 玩家/NPC 视觉大小

仍然保留 BETA 的大人物观感，但只放大 Sprite：

```text
Player 根节点 scale = 1
Player Sprite scale = 0.68952
Player Sprite localY = 4.13712

NPC 根节点 scale = 1
NPC Sprite scale = 0.65688
NPC Sprite localY = 3.94128
```

视觉高度：

```text
玩家 ≈ 8.27
NPC ≈ 7.88
```

Collider 不放大，移动/跳跃/交互保持正常。

### 1.5 头顶名字

```text
NpcNameLabel.height = 5.65
fontSize = 8
labelScale = 0.14
```

名字约 1.1 世界单位高，位于大人物头顶，并保持在相机视野内。

### 1.6 第三章

恢复：

```csharp
motor.groundMask = 1 << 11;
```

### 1.7 检查点

`Checkpoint_B` 已恢复：

```text
Checkpoint_A x=4, y=-3.2
Checkpoint_B x=17, y=-3.2
```

---

## 2. 与原始 BETA 参数的区别

| 项目 | 原始 BETA | 当前可玩版 |
|---|---|---|
| 平台 Sprite | 可见/在相机下方 | **完全透明，只留 Collider** |
| 地面碰撞高度 | `y=-6.5` | `y=-3.7`，与背景地面一致 |
| 玩家/NPC 根节点 | 3.38 / 3.22 | **1.0** |
| 玩家/NPC Sprite | 原大小 | **约 3 倍** |
| 相机 | 5.4 | **6.2** |
| 第三章 groundMask | 0 | **1 << 11** |
| Checkpoint_B | 删除 | **恢复** |

这样保留了：

- 大人物
- 低机位
- 背景地面
- 巨大名字

同时恢复了：

- 正常落地
- 正常跳跃
- 正常交互
- 两个检查点

---

## 3. 运行时验证

```text
[GroundSmoke] scene=Chapter01_Parking
player=True grounded=True pos=(-6.50, -3.20, 0.00)
cam=6.2
groundAlpha=0.00
groundPos=(11.20, -3.70, 0.00)
```

说明：

- 玩家站在 `y=-3.2`
- 地面 Collider 在 `y=-3.7`
- 地面 Sprite 完全透明
- 相机 6.2
- `grounded=True`

`Embers / 2. Validate Scaffold`：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 4. 修改文件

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

## 5. 结论

这版按反馈改成：

> 背景自带地面负责“看起来的地面”，  
> 透明 Collider 负责“防止玩家掉出去”。

角色直接站在停车场背景的地面上，人物和背景融合；同时保留 BETA 的大人物、低机位和巨大名字，并恢复完整可玩性。
