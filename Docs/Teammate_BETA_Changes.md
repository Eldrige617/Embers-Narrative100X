> 2026-12-12 后续更新：为了继续做序章、赌场后台、第二章场景链，三章场景已恢复到稳定基线 452b107，再在此基础上重建第一章、第二章场景链和第三章条件人物。组员 BETA 场景仍保留在 Git 历史 c70ca1 / 4a99fd1，需要回看可切 commit。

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

## 5. 按用户要求：全部直接合并

2026-12-12 更新：按用户要求，原先列在“未合并”里的内容不再保守过滤，已直接采用组员 BETA 的场景与工程文件。

已直接合并：

- Chapter01_Parking.unity、Chapter02_Hospital.unity、Chapter03_Warehouse.unity 全部使用组员版本
- 第一章地面下移/透明、Checkpoint_B 删除
- 玩家/NPC 的场景级 Sprite 局部 Y 与 scale 覆盖
- 第三章玩家根节点 scale = 3.38、groundMask = 0
- 复制 Ground_* 作为挡墙
- 阿七 lipX = 1
- .vscode/、Assembly-CSharp*.csproj、Embers-Unity(1)BETA.sln
- Logs/、UserSettings/
- ProjectSettings/SceneTemplateSettings.json
- Library/（共 20,679 个文件，约 1.85 GB）

Library、.vscode、Logs、UserSettings、.csproj、.sln 通常被 .gitignore 忽略，所以只存在于本地工作目录，不会进入 Git 提交；SceneTemplateSettings.json 会正常提交。

## 6. 合并后的实际状态

场景已经和组员包一致：

- 第一章 Checkpoint_B 不存在
- 第一章 Ground_A 下移到 y=-5.05，Sprite alpha=0
- 第一章存在 Ground_A (1) / Ground_A (2) 两个竖向 Collider
- 第二章 Ground_Hospital 下移到 y=-8.02
- 第二章玩家 Sprite scale≈0.476、localY≈2.858
- 第二章 Ground_Hospital (1)/(2) 可见竖墙存在
- 第三章地面 y=-9.24、长桌 y=-5.54
- 第三章玩家根节点 scale=3.38、y=-8.74、groundMask=0
- 第三章周伯/梁警官根节点 scale≈3.22/3.3、y=-8.74
- 阿七 Sprite 朝向左

这些是组员手动调参后的原始状态，可能造成：

- 玩家看不到自己或掉出画面
- 地面/桌子在相机下方
- 玩家无法落地（第三章 groundMask=0）
- 少一个检查点
- 人物比例与当前 Prefab 不一致

这是按“直接全部合并”要求得到的结果，不是主线原先的稳定版本。

## 7. 重要：不要运行 Build Scaffold

ScaffoldBuilder 仍然保留主线生成逻辑（连续地面、两个检查点、0.204 人物、头顶大字、边界墙等）。

**不要点击 Embers / 1. Build Scaffold**，否则会重新生成主线场景，把刚合并进来的组员场景覆盖掉。

如果确实要回到主线稳定版，执行：

`powershell
git checkout 452b107 -- Assets/Game/Scenes/Chapter01_Parking.unity
git checkout 452b107 -- Assets/Game/Scenes/Chapter02_Hospital.unity
git checkout 452b107 -- Assets/Game/Scenes/Chapter03_Warehouse.unity
`

## 8. 验证

直接合并组员场景后已执行：

`	ext
Embers / 2. Validate Scaffold
`

结果：

`	ext
[Embers] Validation passed: 5 scenes, 3 chapters, evidence catalog, state logic.
`

注意：校验通过只代表场景/剧情资产结构完整，不代表组员场景的物理位置和可玩性正确。

## 9. 相关文件

- 三章场景：
  - Assets/Game/Scenes/Chapter01_Parking.unity
  - Assets/Game/Scenes/Chapter02_Hospital.unity
  - Assets/Game/Scenes/Chapter03_Warehouse.unity
- 新增工程设置：
  - ProjectSettings/SceneTemplateSettings.json
- 生成器（不要执行 Build Scaffold）：
  - Assets/Game/Editor/ScaffoldBuilder.cs

## 10. 结论

本次按用户要求把组员 BETA 的“未合并”项全部落到了工作目录：

- 场景采用组员的调试布局；
- Library/VS 工程文件/日志/UserSettings 也复制了；
- 代码、剧情、UI 脚本没有被组员改坏，仍是当前主线内容；
- 但场景物理和人物位置目前是组员手调状态，建议先在 Unity 里实际 Play 检查，再决定是否逐项调回。

如果之后想恢复“边界墙 + 主线场景”的稳定版，使用上面的 git checkout 452b107 -- ... 即可。
