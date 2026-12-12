# BETA 观感但可玩 · 最终场景参数

- 日期：2026-12-12
- 工程：`D:\Unity 2D\Narrative`
- 反馈：
  - 停车场背景本身有地面，自己加的平台不用显示，只保留 Collider 防掉出范围。
  - 人物太高，要放到画面下半区，并在头顶显示名字。
  - 之前已经改好的内容尽量保留，只改新做内容。

---

## 1. 地面：背景负责画面，Collider 负责防掉

`CreateGround()`：

```csharp
ground.transform.position = new Vector3(x, -3.7f, 0f);

sr.sprite = s["platform"];
sr.color = new Color(1f, 1f, 1f, 0f); // 完全透明
sr.sortingOrder = 2;
```

保留：

```text
BoxCollider2D
layer = 11
ground y = -3.7，顶部约 -3.22
```

结果：

- 玩家看到的是**停车场背景自带的地面**
- 自己绘制的平台画面不再出现
- 透明 Collider 防止玩家掉出游玩范围

---

## 2. 人物：2 倍 Sprite，放到画面下半区

不再使用 3 倍以上的根节点缩放。

### 玩家

```text
Player 根节点 scale = 1
Player Sprite scale = 0.408
Player Sprite localY = 2.448
```

视觉高度：

```text
1200 / 100 × 0.408 ≈ 4.90
```

### NPC

```text
NPC 根节点 scale = 1
NPC Sprite scale = 0.408
NPC Sprite localY = 2.448
```

静态 NPC（鬼哥/龙套/阿七/红姐/据点龙套）也使用 2 倍 Sprite。

### 场景坐标

```text
玩家根节点 y = -3.2
NPC 根节点 y = -3.2
Checkpoint_A/B y = -3.2
储物箱 y = -2.42
赌场收条 y = -2.6
```

人物脚底落在背景地面的位置，整体位于画面下半区。

### Collider

玩家的 Collider 保持：

```text
size = 0.9 × 2.0
```

NPC 交互 Collider 也不随 Sprite 放大，移动/跳跃/交互保持正常。

---

## 3. 相机

```text
orthographicSize = 5.4
CameraFollow.fixedY = 1.2
```

背景高度 10.88，基本填满画面。

人物：

```text
脚底 y = -3.2
头顶约 y = 1.7
```

在画面里整体下移到下半区，头顶以上还有空白可以放名字。

---

## 4. 头顶名字

原来的世界空间 TMP 标签会被 Sprite 遮住，现改成 **UIRoot Canvas 上的 TextMeshProUGUI**：

- 每帧把角色世界坐标投影到屏幕
- 标签显示在角色头顶
- `SetAsLastSibling()` 保证显示在最上层
- 角色销毁时 `OnDestroy` 清掉标签

参数：

```text
NpcNameLabel.height = 5.4
fontSize = 6
labelScale = 0.14   // 保留兼容，不再用于世界空间缩放
```

实际 UI 字号：

```text
max(20, fontSize × 4) = 24
```

### 验证

```text
[NameVisible] C1 totalTmp=12 characterLabels=3
found=梁警官(True) 鬼哥(True) 沈烬(True)

[NameVisible] C3 totalTmp=11 characterLabels=3
found=周伯(True) 梁警官(True) 沈烬(True)
```

---

## 5. 第三章与检查点

### 第三章

恢复正常地面检测：

```csharp
motor.groundMask = 1 << 11;
```

### 检查点

`Checkpoint_B` 恢复：

```text
Checkpoint_A x=4, y=-3.2
Checkpoint_B x=17, y=-3.2
```

---

## 6. 与原始 BETA 参数区别

| 项目 | 原始 BETA | 当前 |
|---|---|---|
| 平台 Sprite | 可见/在相机下方 | **完全透明，只留 Collider** |
| 地面碰撞 | y=-6.5 | **y=-3.7，与背景地面一致** |
| 玩家/NPC 根节点 | 3.38 / 3.22 | **1.0** |
| 玩家/NPC Sprite | 原大小 | **2 倍** |
| 相机 | 5.4 | **5.4** |
| 名字 | 世界空间 TMP，易被遮 | **Canvas UI 标签** |
| 第三章 groundMask | 0 | **1 << 11** |
| Checkpoint_B | 删除 | **恢复** |

保留：

- 大人物观感
- 背景地面
- 头顶名字
- 下半区构图

恢复：

- 正常移动/跳跃
- 正常地面检测
- 两个检查点
- 名字可见

---

## 7. 运行时验证

```text
[GroundSmoke] scene=Chapter01_Parking
player=True grounded=True pos=(-6.50, -3.20, 0.00)
cam=5.4
groundAlpha=0.00
groundPos=(11.20, -3.70, 0.00)
```

```text
[NameVisible] C1 characterLabels=3 found=梁警官 鬼哥 沈烬
[NameVisible] C3 characterLabels=3 found=周伯 梁警官 沈烬
```

`Embers / 2. Validate Scaffold`：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 8. 修改文件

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

## 9. 结论

现在画面逻辑是：

- **背景自带地面**负责视觉
- **透明 Collider** 负责防掉
- **2 倍人物**位于画面下半区
- **Canvas 名字标签**显示在头顶
- 第三章正常检测地面
- 两个检查点都在

这版保留了 BETA 的大人物观感，同时恢复了正常可玩性和头顶名字。
