# 音效接入与 CC0 来源

- 日期：2026-12-25
- 工程：`D:\Unity 2D\Narrative`
- 结论：已从 CC0 公共领域音效库下载并接入 footsteps、门、纸张、磁带、公文包、警笛、心跳、UI、成功/失败、城市环境、室内环境与音乐床。

---

## 1. 音频来源

主要来源：

```text
https://github.com/Robj1925/free-sfx-library
```

该仓库 README 明确说明：

- 全部音频为 CC0 1.0 / Public Domain / Unlicense
- 不需要署名
- 可修改、可商用、可再分发

源仓库内各上游来源：

```text
plinkfx
sfx-kit
soundkit
barty-motion-graphics
redeclipse-ambience
sound-cc0
```

保留的许可证文本：

```text
Assets/Game/Audio/CC0-LICENSE.txt
```

已有对峙卡片音效来源：

```text
Kenney Interface Sounds（CC0）
Assets/Game/Audio/Confrontation/Kenney-License.txt
```

---

## 2. 本次下载并使用的文件

| 游戏文件 | CC0 来源路径 | 用途 |
|---|---|---|
| `Footsteps/footstep_water_01..04.ogg` | `sounds/plinkfx/footstep/step-water-1..4.ogg` | 湿地脚步 |
| `Story/door_heavy.ogg` | `sounds/plinkfx/mechanic/door-heavy-1.ogg` | 铁门/场景门 |
| `Story/paper_slide.wav` | `sounds/sfx-kit/foley/foley-paper-slide.wav` | 纸张/收条/证据拾取 |
| `Story/tape_insert.wav` | `sounds/sfx-kit/everyday-props/props-tape.wav` | 磁带/证物操作 |
| `Story/briefcase_latch.wav` | `sounds/sfx-kit/mechanical/mechanical-latch-heavy.wav` | 公文包/证物箱 |
| `Story/siren_far.ogg` | `sounds/plinkfx/alert/siren-1.ogg` | 远处警笛 |
| `Story/heartbeat.ogg` | `sounds/plinkfx/alert/heartbeat-1.ogg` | 紧张/心跳 |
| `UI/ui_hover.wav` | `sounds/sfx-kit/interface/click-hover-soft.wav` | UI 悬停 |
| `UI/success_soft.wav` | `sounds/sfx-kit/notifications/notification-success-soft.wav` | 对峙/成功提示 |
| `UI/failure_low.wav` | `sounds/sfx-kit/notifications/notification-failure-low.wav` | 对峙/失败提示 |
| `Confrontation/card_touch.wav` | `sounds/sfx-kit/foley/foley-card-touch.wav` | 卡片悬停/触碰 |
| `Ambience/city_night.ogg` | `sounds/redeclipse-ambience/city_16.ogg` | 室外城市环境 |
| `Ambience/room_tone.ogg` | `sounds/barty-motion-graphics/ambience/fs-329533-room-tone-in-an-apartment-livi.ogg` | 室内底噪 |
| `Ambience/music_bed.mp3` | `sounds/soundkit/music-beds/ambient-arp-pad.mp3` | 低音量氛围音乐 |

---

## 3. 代码接入

### AudioDirector

新增字段：

```text
uiHover
cityAmbience
roomTone
musicBed
footstepClips[4]
doorOpen
paperPickup
tapeInsert
briefcaseLatch
siren
heartbeat
success
failure
```

新增方法：

```text
PlayFootstep
PlayDoor
PlayPaperPickup
PlayTape
PlayBriefcase
PlaySiren
PlayHeartbeat
PlaySuccess
PlayFailure
PlayHover
PlaySceneBed / StopSceneBed
```

### 实际触发点

| 触发 | 音效 |
|---|---|
| 玩家接地移动 | `PlayFootstep`，随机 4 个湿脚步 |
| 玩家穿过场景门 | `PlayDoor` |
| 获得密信/账本/收条等 | `PlayPaperPickup` |
| 获得磁带 | `PlayTape` |
| 对峙场景开始 | `briefcaseOpenSfx` |
| 对峙中悬停/放卡 | `cardHoverSfx` / `cardSfx` |
| 对峙成功/失败 | `successSfx` / `failureSfx` |
| 出场/结局 | 低音量 `musicBed` 常驻，环境底噪按场景切换 |
| 医院/仓库/据点 | `roomTone` |
| 停车场/小店/赌场/序章 | `cityAmbience` |

### 场景环境切换

`StoryPlayer.Start` 调用：

```csharp
gm.Audio.PlaySceneBed(SceneManager.GetActiveScene().name);
```

`UIRoot.ShowTitle` / `ShowEnding` 调用：

```csharp
GameManager.Instance.Audio.StopSceneBed();
```

---

## 4. 验证

运行时音频冒烟：

```text
[AudioSmoke] audio=True footsteps=4 music=True
[AudioSmoke] calls ok bed=room_tone
[AudioSmoke] ch1 bed=city_night music=True
```

`Embers / 2. Validate Scaffold`：

```text
Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.
```

---

## 5. 后续建议

- `uiHover` 字段已接入 AudioDirector，但尚未给所有按钮绑定 PointerEnter
- `siren` / `heartbeat` 已准备好，可在特定剧情节点继续加 `enterSfx`
- 音效均为 CC0，不需要署名；CC0 文本仍保留在 Audio 目录供核对
- 若后续运行 `Embers / 1. Build Scaffold`，GameManager 预制体会重建，新增 AudioDirector 字段可能被清空，需要重新绑定音效
