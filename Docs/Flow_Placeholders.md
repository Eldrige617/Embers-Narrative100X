# 当前流程与美术接入状态

- 日期：2026-12-12
- 工程：`D:\Unity 2D\Narrative`
- 状态：完整流程已跑通；新增美术已接入大部分演出，仅剩布场 CG 和结局 CG 用文字/背景代替。

---

## 1. 当前完整流程

```text
Boot
 └─ 开始新游戏
      └─ Prologue（序章 · 残夜）
           └─ Chapter01_Parking
                ├─ 可选：Chapter01_Casino（赌场后台）
                ├─ 鬼哥 → 储物箱 → 梁警官
                └─ Chapter02_Shop
                     └─ Chapter02_Storehouse
                          └─ Chapter02_Hospital
                               └─ Chapter02_Stronghold（梁警官布场 / 上交证物）
                                    └─ Chapter03_Warehouse（只有沈烬 + 周伯）
                                         └─ Ending A / B1 / B2
```

---

## 2. 布场与最终场景

### 2.1 Chapter02_Stronghold：梁警官布场

集中了原最终场景的所有非周伯角色：

```text
梁警官（可交互）
鬼哥
帮派龙套
阿七（信任 >= 50）
红姐（信任 >= 50）
```

梁警官交互节点：

```text
liang_pre
├─ 把证据和左轮都交出
├─ 只交证据，左轮留下
└─ 什么都不交
```

上交证物后直接进入 `Chapter03_Warehouse`。

任务提示只放在布场：

```text
目标：把证据交给梁警官。
```

### 2.2 Chapter03_Warehouse：最终场景

场景里只有：

```text
Player（沈烬）
NPC_周伯
```

任务目标为空，HUD 不显示目标提示。

---

## 3. 已接入的真实美术

### 3.1 角色立绘

```text
Assets/Game/Art/Portraits/
├─ char_zhou_portrait.png
├─ char_hong_portrait.png
├─ char_qi_normal.png
└─ char_qi_injured.png
```

接入位置：

- 阿七正常：街边小店
- 阿七重伤：医院
- 周伯：赌场后台 / 鸿门宴
- 红姐：医院

### 3.2 老幕僚死亡演出

```text
Assets/Game/Art/CG/
├─ advisor_death_01.png
├─ advisor_death_02.png
├─ advisor_death_03.png
└─ advisor_death_04.png
```

接入位置：

- 第二章货仓开场
- 每句台词切换一张全屏 CG
- 已删除原来的 `【占位 CG：老幕僚战死】` 文字

### 3.3 序章剪影

```text
prologue_01.png ~ prologue_05.png
fx_gunfire.png
fx_blood.png
```

接入位置：

- 序章开场：章节卡
- 父子剪影：`prologue_01`
- 枪响：`prologue_02`
- 父亲倒下：`prologue_04`
- 十年后：`prologue_05`

### 3.4 章节卡

```text
chapter_card_00.png 序章 · 残夜
chapter_card_01.png 第一章 · 潜伏东兴
chapter_card_02.png 第二章 · 裂痕
chapter_card_03.png 第三章 · 鸿门宴
```

接入位置：

- 序章第一句
- 第一章 `intro` 自动开场
- 第二章小店第一句
- 第三章鸿门宴第一句

### 3.5 赌场道具

```text
casino_chips / dice / cards / mahjong / glass / ashtray
```

接入位置：

- 赌场后台桌面装饰
- 无 Collider，只做场景氛围

---

## 4. 剩余文字占位符

只剩两处：

### 4.1 布场演出

`Chapter02_Stronghold.asset`

```text
【占位：布场演出】旧唐楼外，梁警官把证物袋摊在车尾。
```

原因：

- 目前没有布场专用 CG
- 当前用梁警官立绘 + 文字代替

### 4.2 结局 CG

A / B1 / B2 目前仍是背景 + 文字，没有专属 CG。

包说明里已明确：

```text
3 张结局 CG：组长已明确可以不搞
```

---

## 5. 已完成的流程逻辑

### 5.1 章节门槛

```text
Chapter02_Shop：必须持有密信
Chapter02_Hospital / Chapter03：必须持有账本 + 磁带
```

不要求提交；可选证据不卡章。

### 5.2 证据阶段

```text
0：未拿到密信
1：拿到密信
3：拿到账本 + 磁带
```

HUD 显示：

```text
证据 02 · 阶段 1/3   TAB 查看
```

### 5.3 人物整体下移

```text
CameraFollow2D.fixedY = 1.2
```

所有探索场景人物整体下移到画面下半区，不改地面 Collider。

---

## 6. 验证

```text
[CgSmoke] prologue cg=True sprite=chapter_card_00
[CgSmoke] ch1 cg=True sprite=chapter_card_01
[CgSmoke] store cg=True sprite=advisor_death_01
```

```text
[HandInSmoke] stage scene=Chapter02_Stronghold
liang=True ghost=True gang=True zhou=False
objective=目标：把证据交给梁警官。

[HandInSmoke] final scene=Chapter03_Warehouse
liang=False ghost=False gang=False zhou=True
objective=（空）
```

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 7. 结论

完整流程已可走通：

```text
序章 → 第一章 → 可选赌场 → 小店 → 货仓 → 医院 → 梁警官布场 → 最终场景 → 结局
```

新增美术中的：

- 4 张角色立绘
- 老幕僚 4 帧死亡演出
- 序章 5 张剪影
- 4 张章节卡
- 6 个赌场道具

都已接入；只剩布场 CG 和结局 CG 未做，不阻塞流程。
