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
                               └─ Chapter02_Stronghold
                                    └─ Chapter03_Warehouse
                                         └─ Ending A / B1 / B2
```

---

## 2. 文字占位符位置

### 2.1 第二章 · 街边小店

`Chapter02_Shop.asset`

```text
【占位：阿七正常立绘】阿七靠在货架边，身上还没有伤。
```

用途：

- 阿七“正常状态”还没有独立立绘
- 当前复用 `qi` 待机帧
- 后续替换为 1024×1536 正常立绘，或删除这行

### 2.2 第二章 · 敌对货仓

`Chapter02_Storehouse.asset`

```text
【占位 CG：老幕僚战死】老幕僚倒在货仓门口，手里还攥着半张账页。
【占位：老幕僚永久退场】从这一夜起，他不会再出现在任何场景。
```

用途：

- 老幕僚战死演出还没有 CG/分镜
- 当前用文字 + `char_advisor` 立绘代替
- 设置 flag：`advisor_dead`

### 2.3 第二章 · 医院病房

`Chapter02_Hospital.asset`

```text
【占位：阿七重伤立绘】这里使用重伤状态；正常状态已在街边小店出现。
```

用途：

- 阿七正常/重伤状态还没有两套独立立绘
- 当前都用待机帧 + 文字说明

### 2.4 第二章 · 和胜联据点

`Chapter02_Stronghold.asset`

```text
【占位：和胜联据点演出】梁警官的人在街口布控，红姐把最后一页账本压在香炉下。
【占位：阿七/红姐条件到场】信任足够时，他们会在这里等你；不足时，只有空椅子。
```

用途：

- 据点场景还没有专用演出/CG
- 阿七/红姐的条件到场目前只做 GameObject 显隐，没有独立台词分支

### 2.5 第三章 · 鸿门宴

`Chapter03_Warehouse.asset`

```text
【占位：按信任值显示阿七/红姐到场台词】
```

用途：

- 阿七/红姐到场时的台词还没有按信任值分叉
- 当前由 `Chapter03Cast` 控制人物显隐

---

## 3. 已完成的流程逻辑

### 3.1 章节门槛

`GameManager.CanEnterChapter()`：

```text
Chapter02_Shop：必须持有密信
Chapter02_Hospital / Chapter03：必须持有账本 + 磁带
```

不要求提交；可选证据不卡章。

### 3.2 证据阶段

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

### 3.3 第二章场景链

- 小店：进入后自动短旁白，播完回探索
- 货仓：老幕僚战死文字占位 + `advisor_dead`
- 医院：原阿七/梁警官主剧情
- 据点：短演出，播完自动进第三章

### 3.4 第三章条件人物

`Chapter03Cast`：

```text
trust >= 50：阿七、红姐到场
trust < 50：缺席
```

鬼哥、帮派龙套始终在场。

---

## 4. 后续美术替换对照

| 占位文字 | 需要资源 | 规格 | 优先级 |
|---|---|---|---|
| 阿七正常立绘 | 阿七 normal portrait | 1024×1536 透明 | P0 |
| 阿七重伤立绘 | 阿七 injured portrait | 1024×1536 透明 | P0 |
| 老幕僚战死 CG | 1 张 CG 或 4 帧动作 | 1920×1088 / 2346×1005 | P0 |
| 据点演出 | 据点 CG | 1920×1088 | P1 |
| 阿七/红姐条件到场台词 | 文本分支，不需要新图 | — | P0（代码） |
| 结局 CG | A/B1/B2 各 1 张 | 1920×1088 | P1 |

替换时：

- 保留同名文件/`.meta`，或直接改剧情资产引用
- 删掉对应 `【占位：...】` 行
- 不需要重新做整个场景

---

## 5. 验证

```text
[PlaceholderSmoke] gateShopNoLetter=False
[PlaceholderSmoke] gateShopWithLetter=True
[PlaceholderSmoke] shop playing=True
[PlaceholderSmoke] store playing=True
[PlaceholderSmoke] advisorDead=True
[PlaceholderSmoke] evidenceHud=证据 02 · 阶段 1/3
```

`Embers / 2. Validate Scaffold`：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 6. 结论

流程已经可以完整走通：

```text
序章 → 第一章 → 可选赌场 → 小店 → 货仓 → 医院 → 据点 → 第三章 → 结局
```

缺美术的地方全部用 `【占位：...】` 文字标出，后续可以逐项替换，不影响代码和流程。
