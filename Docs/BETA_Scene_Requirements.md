# BETA 场景要求调整记录

- 日期：2026-12-12
- 要求来源：用户指定的四条 BETA 场景特征
- 当前工程：`D:\Unity 2D\Narrative`
- 结果：四条要求已全部应用，并由 `ScaffoldBuilder.BuildAll` 重新生成全部场景。

## 1. 要求与实现

### 1.1 地面下移到相机下方

实现：

```csharp
ground.transform.position = new Vector3(x, -6.5f, 0f);
```

相机：

```text
orthographicSize = 5.4
相机底部 = -5.4
```

地面中心 `y = -6.5`，已经位于相机可视范围下方。

影响：

- 第一章、赌场、第二章商店/货仓/医院/据点、第三章的地面全部下移。
- 玩家会落到相机下方，正常画面里看不到站立的玩家。
- 边界墙仍保留，但地面已不可见。

### 1.2 玩家/NPC 放大到 3 倍以上

玩家 Prefab 根节点：

```text
Player.prefab / Player
localScale = 3.38
```

NPC：

```text
BuildNpc 生成的 NPC 根节点
localScale = 3.22

GhostNPC
localScale = 3.22

第三章静态人物（鬼哥/龙套/阿七/红姐）
localScale = 3.22

赌场龙套、据点龙套
localScale = 3.22
```

序章演员保持 1 倍，因为序章是不可操作剪影演出；如果也要放大，可以把 `BuildPrologueActors()` 里的 `CreatePrologueActor` 调用补上 `3.22f`。

### 1.3 第三章玩家 `groundMask = 0`

实现位置：

`BuildWarehouseExploration()`

```csharp
motor.groundMask = 0;
```

影响：

- 第三章玩家不检测 11 层地面。
- 玩家会持续下落，不能正常站立。

### 1.4 第一章删除 `Checkpoint_B`

实现：

- 删除 `CreateCheckpoint("Checkpoint_B", 17f, -3.2f, "cp02", s);`
- 第一章只保留 `Checkpoint_A`。

## 2. 生成结果

执行：

```text
Embers / 1. Build Scaffold
```

重新生成：

```text
Boot
Prologue
Chapter01_Parking
Chapter01_Casino
Chapter02_Shop
Chapter02_Storehouse
Chapter02_Hospital
Chapter02_Stronghold
Chapter03_Warehouse
Ending
```

验证：

```text
Embers / 2. Validate Scaffold
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

## 3. 当前版本的实际表现

这是按 BETA 要求刻意调整后的版本：

- 地面看不见，玩家/NPC 非常大
- 第一章没有 `Checkpoint_B`
- 第三章玩家会掉下去
- 正常游玩流程会变得不可玩

这是要求本身导致的，不是新的 bug。

## 4. 如果之后要回到可玩稳定版

上一版可玩提交：

```text
e299c10 feat: add casino, chapter 2 scene chain and conditional chapter 3 cast
```

或者更早的稳定基线：

```text
452b107 merge: keep boundary walls from teammate BETA...
```

恢复场景：

```powershell
git checkout e299c10 -- Assets/Game/Scenes/Chapter01_Parking.unity
git checkout e299c10 -- Assets/Game/Scenes/Chapter01_Casino.unity
git checkout e299c10 -- Assets/Game/Scenes/Chapter02_Shop.unity
git checkout e299c10 -- Assets/Game/Scenes/Chapter02_Storehouse.unity
git checkout e299c10 -- Assets/Game/Scenes/Chapter02_Hospital.unity
git checkout e299c10 -- Assets/Game/Scenes/Chapter02_Stronghold.unity
git checkout e299c10 -- Assets/Game/Scenes/Chapter03_Warehouse.unity
```

同时把 `ScaffoldBuilder` 中的：

```text
ground y = -6.5
Player scale = 3.38
NPC scale = 3.22
Ch3 groundMask = 0
删除 Checkpoint_B
```

回退，否则下次执行 Build Scaffold 会再次应用要求。

## 5. 相关文件

```text
Assets/Game/Editor/ScaffoldBuilder.cs
Assets/Game/Prefabs/Player.prefab
Assets/Game/Scenes/Chapter01_Parking.unity
Assets/Game/Scenes/Chapter01_Casino.unity
Assets/Game/Scenes/Chapter02_Shop.unity
Assets/Game/Scenes/Chapter02_Storehouse.unity
Assets/Game/Scenes/Chapter02_Hospital.unity
Assets/Game/Scenes/Chapter02_Stronghold.unity
Assets/Game/Scenes/Chapter03_Warehouse.unity
```

## 6. 结论

四条 BETA 要求已全部落地：

- 地面下移
- 玩家/NPC ×3 以上
- 第三章 `groundMask=0`
- 第一章 `Checkpoint_B` 删除

代价是这版不再具备正常可玩性；它适合作为 BETA/故障演示或特殊版本，不建议直接拿去做最终可玩包。
