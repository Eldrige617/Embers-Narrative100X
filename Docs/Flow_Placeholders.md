# 当前流程与文字占位符清单

- 日期：2026-12-12
- 目的：先把完整流程跑通；缺少的美术先用文字占位，后续替换或删除。
- 工程：`D:\Unity 2D\Narrative`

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

这里集中了原最终场景的所有非周伯角色：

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

上交证物后直接进入 `Chapter03_Warehouse`，不再在最终场景里做交付。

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

不再生成：

```text
梁警官
鬼哥
帮派龙套
阿七
红姐
Chapter03_Cast
```

任务目标为空，HUD 不显示目标提示。

---

## 3. 文字占位符位置

### 3.1 第二章 · 街边小店

`Chapter02_Shop.asset`

```text
【占位：阿七正常立绘】阿七靠在货架边，身上还没有伤。
```

用途：

- 阿七“正常状态”还没有独立立绘
- 当前复用 `qi` 待机帧
- 后续替换为 1024×1536 正常立绘，或删除这行

### 3.2 第二章 · 敌对货仓

`Chapter02_Storehouse.asset`

```text
【占位 CG：老幕僚战死】老幕僚倒在货仓门口，手里还攥着半张账页。
【占位：老幕僚永久退场】从这一夜起，他不会再出现在任何场景。
```

用途：

- 老幕僚战死演出还没有 CG/分镜
- 当前用文字 + `char_advisor` 立绘代替
- 设置 flag：`advisor_dead`

### 3.3 第二章 · 医院病房

`Chapter02_Hospital.asset`

```text
【占位：阿七重伤立绘】这里使用重伤状态；正常状态已在街边小店出现。
```

用途：

- 阿七正常/重伤状态还没有两套独立立绘
- 当前都用待机帧 + 文字说明

### 3.4 第二章 · 梁警官布场

`Chapter02_Stronghold.asset`

```text
【占位：布场演出】旧唐楼外，梁警官把证物袋摊在车尾。
```

用途：

- 布场还没有专用 CG
- 当前用梁警官立绘 + 文字代替

### 3.5 第三章 · 鸿门宴

`Chapter03_Warehouse.asset`

不再有阿七/红姐条件到场台词占位；最终场景只有沈烬和周伯。

---

## 4. 已完成的流程逻辑

### 4.1 章节门槛

`GameManager.CanEnterChapter()`：

```text
Chapter02_Shop：必须持有密信
Chapter02_Hospital / Chapter03：必须持有账本 + 磁带
```

不要求提交；可选证据不卡章。

### 4.2 证据阶段

`GameState.EvidenceStage`：

```text
0：未拿到密信
1：拿到密信
3：拿到账本 + 磁带
```

HUD 显示：

```text
证据 02 · 阶段 1/3   TAB 查看
```

### 4.3 第二章场景链

- 小店：进入后自动短旁白，播完回探索
- 货仓：老幕僚战死文字占位 + `advisor_dead`
- 医院：原阿七/梁警官主剧情
- 布场：所有非周伯角色集中；梁警官交互上交证物
- 最终场景：玩家 + 周伯

### 4.4 人物整体下移

`CameraFollow2D.fixedY = 1.2`：

- 所有探索场景人物整体下移到画面下半区
- 不改变地面 Collider 和玩家物理

---

## 5. 后续美术替换对照

| 占位文字 | 需要资源 | 规格 | 优先级 |
|---|---|---|---|
| 阿七正常立绘 | 阿七 normal portrait | 1024×1536 透明 | P0 |
| 阿七重伤立绘 | 阿七 injured portrait | 1024×1536 透明 | P0 |
| 老幕僚战死 CG | 1 张 CG 或 4 帧动作 | 1920×1088 | P0 |
| 布场演出 | 布场 CG | 1920×1088 | P1 |
| 结局 CG | A/B1/B2 各 1 张 | 1920×1088 | P1 |

替换时：

- 保留同名文件/`.meta`，或直接改剧情资产引用
- 删掉对应 `【占位：...】` 行
- 不需要重新做整个场景

---

## 6. 验证

```text
[HandInSmoke] stage scene=Chapter02_Stronghold
player=True liang=True ghost=True gang=True zhou=False
objective=目标：把证据交给梁警官。

[HandInSmoke] final scene=Chapter03_Warehouse
player=True liang=False ghost=False gang=False zhou=True
objective=（空）
```

`Embers / 2. Validate Scaffold`：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 7. 结论

流程已经可以完整走通：

```text
序章 → 第一章 → 可选赌场 → 小店 → 货仓 → 医院 → 梁警官布场 → 最终场景 → 结局
```

上交证物、任务提示都放在布场；最终场景只剩沈烬和周伯。缺少美术的位置用 `【占位：...】` 标出，后续可逐项替换。
