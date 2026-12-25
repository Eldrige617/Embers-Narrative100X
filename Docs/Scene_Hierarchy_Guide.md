# 场景层级与位置/动画调整说明

- 日期：2026-12-12（2026-12-25 合并组员最终版后更新）
- 适用：`D:\Unity 2D\Narrative`

---

## 1. `Room_B`、`Room_C`、`Room_梁` 是什么

它们是 **HUD 区域触发器**，不是美术，也不是房间模型。

场景里的对象：

```text
区域_后巷
区域_仓库外
区域_梁警官_停车场
区域_梁警官_医院
区域_过渡
区域_布场
```

每个对象只有：

```text
BoxCollider2D (Is Trigger)
RoomZone 组件
```

没有 SpriteRenderer，所以游戏里完全看不见。

作用：

```text
玩家走进触发器
  → HUD 更新“地点/目标”
```

例如：

```text
走到仓库外 → 地点变成“仓库外 · 00:06”
             目标变成“找到鬼哥的储物箱”
```

### 可以删吗

可以。

- 删掉后游戏不会崩
- 只是走过该区域时，HUD 不再自动更新地点/目标
- 不建议删 `区域_布场`，因为布场任务提示依赖它

### 为什么以前叫 Room_B / Room_C

这是生成器早期用的临时名字，没有实际含义。现在已经改成中文区域名，Scene 面板里可以直接看懂。

---

## 2. 人物层级

### 玩家

```text
Player
├─ PlayerMotor2D
├─ Rigidbody2D
├─ BoxCollider2D
├─ NpcNameLabel
└─ Sprite
   ├─ SpriteRenderer
   ├─ Animator
   └─ PlayerAnimationController
```

- 移动/跳跃/碰撞/重生：在 **Player 根节点**
- 动画：在 **Sprite 子物体**
- 动画只改 `SpriteRenderer.sprite`，不改根节点位置

### NPC

```text
NPC_xxx
├─ BoxCollider2D (Is Trigger)
├─ Interactable
├─ NpcNameLabel
└─ Sprite
   ├─ SpriteRenderer
   └─ Animator
```

- 交互/碰撞：根节点
- 动画：Sprite 子物体
- 名字：根节点上的 NpcNameLabel

### 静态人物

```text
NPC_鬼哥 / NPC_红姐 / NPC_阿七 / 序章_xxx
└─ SceneActorMarker
   └─ Sprite
```

---

## 3. 位置怎么调才不会让动画出问题

### 正确做法

在 Scene 里点角色，选中：

```text
Player
NPC_周伯
NPC_梁警官
```

然后移动 **根节点**。

### 不要直接移动

```text
Player/Sprite
NPC_周伯/Sprite
```

`Sprite` 子物体上挂着 Animator。移动它只会移动画面，根节点的 Collider、交互范围、名字标签不会跟着走。

### 本次修改

已给以下组件加 `[SelectionBase]`：

```text
PlayerMotor2D
NpcNameLabel
SceneActorMarker
```

效果：

- 在 Scene 里点击角色画面，Unity 会优先选中 **根节点**
- 不会误选带 Animator 的 Sprite 子物体
- 移动根节点时，动画、碰撞、交互、名字保持一致

同时：

```text
Animator.applyRootMotion = false
```

避免动画把根节点位置带跑。

---

## 3.5 只想调构图：移背景

如果不想碰人物，可以只移动：

`	ext
Background
`

背景是独立 Sprite，不挂 Animator，移动它不会影响角色动画。

赌场后台已经改成只使用背景自带的桌面道具，不再叠加独立筹码/骰子/酒杯。

## 4. 如果位置还是被动画拉回

按顺序检查：

1. 选中的是不是 `Sprite` 子物体，而不是根节点
2. Animator 的 `Apply Root Motion` 是否为关闭
3. 当前动画片段是否含 Position/Scale 曲线

当前 7 个动画片段只包含 Sprite PPtr 曲线，不含 Transform 曲线，所以正常情况不会拉回根节点。

---

## 5. 当前区域触发器清单

| 场景 | 对象 | 触发后 |
|---|---|---|
| Chapter01_Parking | 区域_后巷 | 地点：后巷，目标：找储物箱 |
| Chapter01_Parking | 区域_仓库外 | 地点：仓库外，目标：找储物箱 |
| Chapter01_Parking | 区域_梁警官_停车场 | 地点：仓库外，目标：和梁警官说话 |
| Chapter02_Hospital | 区域_梁警官_医院 | 地点：走廊，目标：和梁警官说话 |
| Chapter02_Shop / Storehouse | 区域_过渡 | 地点/目标由场景参数决定 |
| Chapter02_Stronghold | 区域_布场 | 地点：旧唐楼外，目标：把证据交给梁警官 |


---

## 6. 所有场景统一分组（2026-12-12）

现在每个场景的根层级统一为：

`	ext
场景
├─ 环境      Background / 背景_后巷 / 背景_仓库外 / Ground_* / Boundary_*
├─ 人物      Player / NPC_* / GhostNPC / 序章_* / 赌场_龙套 / 帮派龙套
├─ 交互      Checkpoint_* / StorageBox / 门 / 收条
├─ 区域      区域_后巷 / 区域_仓库外 / 区域_梁警官_* / 区域_过渡 / 区域_布场
└─ 系统      Main Camera / StoryPlayer / BootController / EndingController / Chapter03_Cast / ConfrontationStoryReturn / HospitalCinematicDirector / WorldInteractionPrompt
`

GameManager、UIRoot 保持独立根节点，不放进“场景”组。

第一章背景改名：

`	ext
Background_RoomB → 背景_后巷
Background_RoomC → 背景_仓库外
`

所有原 10 个场景（以及对峙 3 场景）已验证可加载：

`	ext
Prologue / Chapter01_Parking / Chapter01_Casino / Chapter02_Shop /
Chapter02_Storehouse / Chapter02_Hospital / Chapter02_Stronghold /
Chapter03_Warehouse / Ending / Boot
Confrontation_01_Ghost / Confrontation_02_Liang / Confrontation_03_Zhou
`

3 个对峙场景保持组员原始层级，不套用“场景/环境/人物”分组；原 10 个场景保留分组。
