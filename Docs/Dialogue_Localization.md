# 游戏内文本口语化调整

- 日期：2026-12-25
- 工程：`D:\Unity 2D\Narrative`
- 目标：把剧情、选项、对峙、结局提示中的书面表达改得更像人物现场说话，不改节点、证据、flag、数值和分支。

---

## 1. 调整原则

保留：

- 人物姓名、身份、称呼
- 节点 id、证据 id、flag
- 分支跳转、信任值、提交条件
- 结局 A / B1 / B2 的逻辑

只改：

- 对白正文
- 选项文字
- 旁白
- 对峙开场/成功/失败/证据反应
- 结局卡与部分 UI 提示
- 场景目标与交互提示

语气：

- 沈烬：短句、克制、少解释
- 周伯：老江湖口吻，慢，但带压迫感
- 阿七：年轻、直接，叫沈烬“哥”
- 鬼哥：谨慎、油滑、句子短
- 红姐：利落、不绕
- 梁警官：冷静、按程序说话，但用词更口语
- 旁白：保留雨夜黑色电影氛围，减少书面连接词

---

## 2. 改动范围

### 剧情

已处理：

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

### 对峙

已处理：

```text
Confrontation_Ghost
Confrontation_Liang
Confrontation_Zhou
```

包括：

- openingText
- successText
- failureText
- 每条证据的 response

### UI

已处理：

```text
DialogueUI
EvidenceUI
EndingUI
ConfrontationUI
ConfrontationController
EvidenceCardView
Interactable
```

### 场景标签

已处理：

- Interactable 的交互提示
- requiredFlagHint
- confrontationPrompt
- RoomZone 的地点/目标
- SceneDoor 的提示

---

## 3. 示例

### 序章

旧：

```text
十年。现在，轮到我问一句为什么。
```

新：

```text
十年了。现在，该我问一句为什么了。
```

### 第一章

旧：

```text
周伯最近在转移山联的资产，还和和胜联的人接触。
```

新：

```text
周伯最近在转移山联的资产，还跟和胜联的人接触。
```

旧：

```text
你要一个黑帮的人帮你？
```

新：

```text
你要一个混黑道的帮你？
```

### 医院

旧：

```text
把计划全部告诉他。
```

新：

```text
把计划全告诉他。
```

旧：

```text
匿名信不能上法庭，但能让我知道该找谁。
```

新：

```text
匿名信上不了法庭，但能让我知道该找谁。
```

### 对峙

旧：

```text
我不需要一个复仇故事。我需要能站得住的证据，也需要你活着走出这里。
```

新：

```text
我不要听复仇故事。我要站得住的证据，也要你活着从这里走出去。
```

### 场景提示

旧：

```text
按 E 用证据追问鬼哥
```

新：

```text
按 E 拿证据问鬼哥
```

旧：

```text
先用证据追问鬼哥，再回来查看储物箱。
```

新：

```text
先拿证据问问鬼哥，再回来开箱子。
```

---

## 4. 工具

保留了两个编辑器脚本，方便以后重建剧情/场景后重新套用：

```text
Assets/Game/Editor/DialogueLocalization.cs
Assets/Game/Editor/SceneTextPolish.cs
```

注意：

- 它们是按“旧文本 → 新文本”的映射写的
- 现在资产已经是新文本，再次运行不会重复改
- 如果重新跑 `Build Scaffold` 把剧情还原成旧文本，可以再次执行这两个工具

---

## 5. 验证

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

未改动：

- 节点 id
- 证据 id
- 信任值
- flag
- 选项跳转
- 结局条件
