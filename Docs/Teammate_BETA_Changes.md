# 组员 BETA 包改动与合并记录

- 日期：2026-12-12
- 组员包：`Embers-Unity(2)BETA.zip`
- 组员包内根目录：`Embers-Unity(1)BETA/`
- 当前主线：`1c5b48c feat: scale scene characters 1.2x and enlarge overhead names`
- 当前工程：`D:\Unity 2D\Narrative`
- 解压对比目录：`D:\Unity 2D\Teammate_BETA_Extract`

## 1. 包结构

组员包 915 MB，共 22,659 个 ZIP 条目，其中：

- `Library/`：21,903 条（Unity 缓存，不合并）
- `Assets/`：689 条目录/文件记录，实际 617 个文件
- `ProjectSettings/`、`Packages/`、`Docs/`、`deliverable/`
- 另外带 `.vscode/`、`Assembly-CSharp*.csproj`、`.sln`、`Logs/`、`UserSettings/`

因此只抽取了 `Assets`、`ProjectSettings`、`Packages`、`Docs`、`README` 做对比；`Library` 不参与合并。

## 2. 总体结论

**组员没有改代码、剧情数据、UI 脚本或动画片段。**

- 双方 `Assets` 都是 **617 个文件**，没有新增文件、没有删除文件。
- 407 个文件字节不同，其中 **337 个是 `.meta`**，多数只是 BOM/换行/导入格式差异。
- 31 个 `.cs` 文件逐行归一化后 **完全一致**。
- 8 个 AnimatorController、7 个 AnimationClip 归一化后 **完全一致**。
- 3 个章节剧情 `.asset` **没有修改**，只改了对应的 `.meta`。
- 文档归一化后 **完全一致**。
- 13 个 shader、4 个 `.cginc`、2 个 `.mat` 变化来自 TextMesh Pro 资源重新导入，不是玩法改动。
- 真正的语义改动集中在 **3 个章节场景**，都是手动拖拽/缩放/增删场景对象。

## 3. 场景级改动

### 第一章 `Chapter01_Parking.unity`

| 对象 | 主线当前 | 组员 BETA |
|---|---|---|
| `NPC_梁警官` 根节点 | x = 30.2 | x = 27.43 |
| `Ground_A` | y = -3.7，Sprite 可见 | y = -5.05，Sprite alpha = 0（地面下移且不可见） |
| `Checkpoint_A` | (4, -2.32)，scale 0.9 | (4.168, -3.362)，scale 1.250 |
| `Checkpoint_B` | 存在 | **被删除** |
| 玩家 Sprite | localY 1.224，scale 0.204 | localY ≈ 0.249，scale 0.2666 |
| 鬼哥/梁警官 Sprite | localY 1.224，scale 0.204 | localY ≈ 0.286，scale 0.2727 |
| `Ground_A (1)` | 无 | 新增：x 31.569，y 2.596，scale (0.1686, 16.929)，alpha 0，带 Collider |
| `Ground_A (2)` | 无 | 新增：x -9.45，y 2.596，scale (0.1686, 16.929)，alpha 0，带 Collider |

判断：

- 组员显然想给左右边界加挡墙，并尝试放大人物、下移地面。
- 但地面下移且透明、`Checkpoint_B` 被删、人物 Sprite 的 localY 和 scale 与当前 Prefab 不一致，直接采用会让玩家掉落/人物悬空/少一个检查点。

### 第二章 `Chapter02_Hospital.unity`

| 对象 | 主线当前 | 组员 BETA |
|---|---|---|
| `Ground_Hospital` | y = -3.7 | y = -8.02 |
| 玩家 Sprite | (0, 1.224)，scale 0.204 | (1.83, 2.858)，scale 0.4763 |
| 阿七 Sprite | `flipX = 0` | `flipX = 1` |
| `Ground_Hospital (1)` | 无 | 新增：x -9.3695，y -1.591，scale (0.09, 14.3938)，可见 |
| `Ground_Hospital (2)` | 无 | 新增：x 9.24，y -1.591，scale (0.09, 14.3938)，可见 |

判断：

- 两侧新增的是**可见的竖墙**，不是透明挡墙。
- 玩家立绘/精灵被单独放大到 0.476，和场景里其他 NPC 的 0.204 不一致；localY 2.858 会让精灵整体上浮。
- 地面下移到 -8.02，超出正常相机可视区域，属于调试性改动。

### 第三章 `Chapter03_Warehouse.unity`

| 对象 | 主线当前 | 组员 BETA |
|---|---|---|
| `Ground_Warehouse` | y = -3.7 | y = -9.24 |
| `Room_Table` | y = 0 | y = -5.54 |
| `NPC_周伯` 根节点 | y = -3.2，scale 1 | y = -8.74，scale 3.22 |
| `NPC_梁警官` 根节点 | y = -3.2，scale 1 | y = -8.74，scale 3.3 |
| 玩家 Prefab 实例 | y = -3.2，scale 1 | y = -8.74，scale 3.38，`groundMask = 0` |
| 周伯/梁 sprite | localX 0 | 周伯 sprite localX 0.727 |
| `UIRoot` | 默认 | 额外 `m_AdditionalShaderChannelsFlag = 25` |

判断：

- 这是最明显的调试残留：地面、桌子、玩家、两个 NPC 全部下移 5 个单位以上，玩家还被放大 3.38 倍。
- `groundMask = 0` 会让玩家无法检测地面，直接掉落。
- 这一章不能直接采用。

## 4. 组员意图推测

组员主要在做三件事：

1. **把场景人物放大**：给玩家/NPC 的 Sprite 或根节点加了大小覆盖。
2. **给关卡加左右挡墙**：用 `Ground_*` 的副本拼了竖直 Collider。
3. **调整地面/检查点/人物位置**：把地面下移、挪检查点、删掉 `Checkpoint_B`。

这是手动场景调参，不是代码或剧情功能开发。

## 5. 合并策略

### 已合并

只采用其中**安全且明确有益**的意图：

- **左右边界挡墙**：在生成器里统一新增 `CreateBoundaryWall`，不再复制 `Ground_*` 对象。
  - 第一章：x = -9.55 / 31.7
  - 第二、三章：x = -9.55 / 9.55
  - 高度 10，宽度 0.4，无 SpriteRenderer，不影响画面
- 保留组员没有改到的所有现有内容：开场自白、梁警官剧情、章节探索、证物、三个结局、UI 大小、人物 1.2 倍、头顶大字。

### 未合并

以下改动**不采用**，因为它们会破坏当前版本：

- 地面下移/透明：`Ground_A`、`Ground_Hospital`、`Ground_Warehouse`
- 删除 `Checkpoint_B`
- 玩家/NPC 的 Sprite 局部 Y 与 scale 覆盖
- 第三章玩家根节点 scale 3.38、`groundMask = 0`
- 复制 `Ground_*` 当挡墙
- 阿七的 `flipX` 单独覆盖（没有足够上下文，暂不改变朝向）
- 组员包的 `Library/`、`.vscode/`、`.csproj`、`.sln`、`Logs/`、`UserSettings/`、`SceneTemplateSettings.json`

## 6. 合并结果

生成器新增：

```csharp
CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
CreateBoundaryWall("Boundary_Right", 31.7f, -4f, 10f);
```

第二、三章使用 ±9.55。

当前版本仍保持：

- 连续地面 `y = -3.7`
- 两个检查点
- 玩家/NPC `scale = 0.204`、脚底 `y = 1.224`
- 头顶名字 `fontSize = 12`、`labelScale = 0.18`、`height = 3.62`
- 玩家 `groundMask = 1 << 11`

## 7. 验证

- `Embers / 2. Validate Scaffold`：通过
- 5 个场景、3 章剧情、证据目录、状态逻辑均通过校验
- 场景生成成功，Boundary_Left / Boundary_Right 已进入 Chapter01/02/03
- 未直接覆盖任何组员场景，避免把调试数据带进主线

## 8. 相关文件

- 生成器：[ScaffoldBuilder.cs](../Assets/Game/Editor/ScaffoldBuilder.cs)
- 边界墙生成：`CreateBoundaryWall()`
- 场景：
  - `Assets/Game/Scenes/Chapter01_Parking.unity`
  - `Assets/Game/Scenes/Chapter02_Hospital.unity`
  - `Assets/Game/Scenes/Chapter03_Warehouse.unity`

## 9. 结论

组员 BETA 包可以看作一次**场景手调实验**：

- 代码、剧情、UI、动画都没有实质变化；
- 地面、人物、检查点的改动不适合直接进主线；
- 唯一值得保留的是“关卡左右边界挡墙”，已用生成器方式干净合并。

这样既吸收了组员的合理意图，也不会覆盖当前已经完成的字号、人物比例、开场自白和梁警官剧情。
