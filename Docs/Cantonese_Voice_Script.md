# 《余烬》粤语 AI 配音台本

- 版本：2026-12-26
- 用途：`edge-tts` / Azure 粤语配音试听，也可给粤语配音员参考
- 语音标准：香港粤语口语（`zh-HK`）
- 字幕仍使用游戏现有简体中文；本文件只给“念出来的台词”
- 共 `184` 条，全部带稳定行号；不包含选项按钮和纯 UI 文案

## 声音分配

| 角色 | AI 语音 | 语速 | 音高 | 说明 |
|---|---|---|---|---|
| 旁白 | `zh-HK-WanLungNeural` | -10% | -8Hz | 压低、放慢，留雨夜氛围 |
| 沈烬 | `zh-HK-WanLungNeural` | -2% | +2Hz | 短句，克制 |
| 周伯 | `zh-HK-WanLungNeural` | -12% | -20Hz | 慢、低，老江湖 |
| 梁警官 | `zh-HK-WanLungNeural` | -5% | -5Hz | 清晰、冷静 |
| 阿七 | `zh-HK-WanLungNeural` | +5% | +18Hz | 年轻，略急 |
| 鬼哥 | `zh-HK-WanLungNeural` | -5% | -10Hz | 低，谨慎 |
| 红姐 | `zh-HK-HiuMaanNeural` | -5% | 0Hz | 冷静、利落 |
| 沈父 | `zh-HK-WanLungNeural` | -8% | -10Hz | 中年，温和但坚定 |
| 老幕僚 | `zh-HK-WanLungNeural` | -15% | -22Hz | 虚弱，气声 |
| 少年沈烬 | `zh-HK-HiuGaaiNeural` | -2% | +10Hz | 少年感 |
| 杀手 | `zh-HK-WanLungNeural` | -8% | -15Hz | 短促 |

> AI 粤语男声只有 `WanLung` 一个，所以多个男角色要靠语速、音高和后期 EQ 拉开。正式版仍建议用 Azure 官方或真人替换主要角色。

## 使用说明

1. 台本里的粤语是**口语**，不是普通话直译。
2. 每行前面的 `id` 是 Unity 行号，例如 `Chapter01_Parking/npc_ghost/01`。
3. TSV 文件包含普通话对照、AI 语音、语速和音高，可直接用于批量 TTS。
4. 选项目前不配音；旁白和角色台词都配音。
5. `梁Sir` 是口语称呼，字幕仍会显示“梁警官”。

示例命令：

```powershell
python -m edge_tts --voice zh-HK-WanLungNeural --rate=-5% --pitch=-10Hz \
  --text "货喺仓库外面个储物箱入面。攞咗就走，唔好多问。" \
  --write-media Chapter01_Parking__npc_ghost__01.mp3
```

---

## 第一章 · 赌场后台


### `Chapter01_Casino/zhou`

- `1` `Chapter01_Casino/zhou/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  后台嘅灯绿到发冷，枱面摊开账本同筹码。

- `2` `Chapter01_Casino/zhou/02` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  你唔应该嚟呢度。

- `3` `Chapter01_Casino/zhou/03` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  我嚟攞返鬼哥留低嘅嘢。

- `4` `Chapter01_Casino/zhou/04` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  有啲人，攞咗嘢，就永远都走唔返出去。

- `5` `Chapter01_Casino/zhou/05` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  周伯将一枚筹码推到枱边，冇再睇沈烬。


### `Chapter01_Casino/receipt`

- `6` `Chapter01_Casino/receipt/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  枱角压住一张收条，墨都未干。

- `7` `Chapter01_Casino/receipt/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  周伯嘅印。鬼哥冇呃我。


## 第一章 · 潜伏东兴


### `Chapter01_Parking/intro`

- `8` `Chapter01_Parking/intro/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨夜停车场。霓虹灯被雨水浸到一条红线咁。


### `Chapter01_Parking/npc_ghost`

- `9` `Chapter01_Parking/npc_ghost/01` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  货喺仓库外面个储物箱入面。攞咗就走，唔好多问。

- `10` `Chapter01_Parking/npc_ghost/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  你今晚一直睇住个码头。

- `11` `Chapter01_Parking/npc_ghost/03` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  周伯啲人嚟咗。唔好行正门。

- `12` `Chapter01_Parking/npc_ghost/04` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  佢畀咗咩你？

- `13` `Chapter01_Parking/npc_ghost/05` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  ……一张收条。够我封口，都够你保命。


### `Chapter01_Parking/ghost_receipt`

- `14` `Chapter01_Parking/ghost_receipt/01` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  周伯畀嘅钱，我一分都冇使。收条上面有佢个印。

- `15` `Chapter01_Parking/ghost_receipt/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  你留住条命，好过留住啲钱。

- `16` `Chapter01_Parking/ghost_receipt/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  鬼哥将收条塞入佢手度，转身行入雨度。


### `Chapter01_Parking/ghost_leave`

- `17` `Chapter01_Parking/ghost_leave/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  鬼哥冇再多讲，压低帽檐，退返入雨度。

- `18` `Chapter01_Parking/ghost_leave/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  每个人都有自己嘅价码。


### `Chapter01_Parking/start`

- `19` `Chapter01_Parking/start/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  鬼哥讲嘅储物箱，就喺仓库外面。

- `20` `Chapter01_Parking/start/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  个箱系旧嘅，锁就换过。雨水顺住铁皮流落嚟。

- `21` `Chapter01_Parking/start/03` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  先睇下入面有咩。


### `Chapter01_Parking/observe`

- `22` `Chapter01_Parking/observe/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨入面停住一架冇熄火嘅车。车窗后面有个人影。

- `23` `Chapter01_Parking/observe/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  ……有人睇住我。

- `24` `Chapter01_Parking/observe/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  佢数咗三秒。架车冇郁，人影都冇郁。


### `Chapter01_Parking/open`

- `25` `Chapter01_Parking/open/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  储物箱入面有一封手写密信，仲有一张旧相。

- `26` `Chapter01_Parking/open/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  相入面系阿爸、周伯，仲有后生嘅鬼哥，企喺山联招牌下面。

- `27` `Chapter01_Parking/open/03` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  周伯嘅字。佢亲手将山联卖咗畀和胜联。

- `28` `Chapter01_Parking/open/04` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  十年喇。佢总算肯自己写落嚟。


### `Chapter01_Parking/end`

- `29` `Chapter01_Parking/end/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨越落越大。仓库外面，一架冇开警灯嘅车停喺路边。

- `30` `Chapter01_Parking/end/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  梁Sir。

- `31` `Chapter01_Parking/end/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  佢企喺雨入面，好似已经等咗好耐。


### `Chapter01_Parking/liang`

- `32` `Chapter01_Parking/liang/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  你攞到啲咩？

- `33` `Chapter01_Parking/liang/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  周伯亲手写嘅密信。

- `34` `Chapter01_Parking/liang/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  仇恨唔可以当证据。


### `Chapter01_Parking/liang_submit`

- `35` `Chapter01_Parking/liang_submit/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  净系凭呢封信，仲送佢唔到上法庭。

- `36` `Chapter01_Parking/liang_submit/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  但至少，可以搞到佢瞓唔着。

- `37` `Chapter01_Parking/liang_submit/03` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  我要嘅唔系佢瞓唔着。


### `Chapter01_Parking/liang_keep`

- `38` `Chapter01_Parking/liang_keep/01` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  仲未系时候。

- `39` `Chapter01_Parking/liang_keep/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  佢将封信折好，贴住心口放入内袋。信纸被雨打湿咗一角。


### `Chapter01_Parking/liang_case`

- `40` `Chapter01_Parking/liang_case/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  周伯最近转移紧山联嘅资产，仲同和胜联啲人接触。

- `41` `Chapter01_Parking/liang_case/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  我嚟，系因为佢已经越线。

- `42` `Chapter01_Parking/liang_case/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  我需要你帮我收集证据。

- `43` `Chapter01_Parking/liang_case/04` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  你要一个行黑嘅帮你？

- `44` `Chapter01_Parking/liang_case/05` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  我要一个证人。唔好用你嗰套。

- `45` `Chapter01_Parking/liang_case/06` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  远处传来警笛声。梁Sir冇回头。


### `Chapter01_Parking/ghost_after_success`

- `46` `Chapter01_Parking/ghost_after_success/01` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  收条上面个印做唔到假。你要搵嘅嘢仲喺老地方。

- `47` `Chapter01_Parking/ghost_after_success/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  今次唔好替我挡。将你知道嘅讲完就够。


### `Chapter01_Parking/ghost_after_failure`

- `48` `Chapter01_Parking/ghost_after_failure/01` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  呢啲零碎说服唔到我。不过储物箱喺边我已经话咗你知，去唔去随你。

- `49` `Chapter01_Parking/ghost_after_failure/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  鬼哥退返入雨入面。证据唔够，唔代表条路就断。


## 第二章 · 裂痕 / 医院


### `Chapter02_Hospital/start`

- `50` `Chapter02_Hospital/start/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  永昌泰医院，凌晨两点。走廊尽头净系剩返一间病房仲亮住灯。

- `51` `Chapter02_Hospital/start/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  阿七挨住床头，左手缠住渗血嘅纱布。窗外霓虹被雨浸到一片红。

- `52` `Chapter02_Hospital/start/03` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  医生话要观察二十四小时。

- `53` `Chapter02_Hospital/start/04` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  死唔去。哥，你先答我。

- `54` `Chapter02_Hospital/start/05` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  十年前沈家出事嗰晚，你点解冇嚟搵我？

- `55` `Chapter02_Hospital/start/06` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  ……


### `Chapter02_Hospital/truth`

- `56` `Chapter02_Hospital/truth/01` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  因为我唔知仲信得边个。

- `57` `Chapter02_Hospital/truth/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  周伯喺警局有人。我搵边个，边个就死。

- `58` `Chapter02_Hospital/truth/03` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  咁你而家信我？

- `59` `Chapter02_Hospital/truth/04` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  我信。所以我将条命交畀你。

- `60` `Chapter02_Hospital/truth/05` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  咁就唔好再一个人扛。

- `61` `Chapter02_Hospital/truth/06` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  红姐叫我将呢个畀你。佢话，周伯嘅账唔止一本。


### `Chapter02_Hospital/tip`

- `62` `Chapter02_Hospital/tip/01` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  一个街边古惑仔写嘅。佢唔敢签名。

- `63` `Chapter02_Hospital/tip/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  匿名信上唔到法庭，但可以话我知应该搵边个。

- `64` `Chapter02_Hospital/tip/03` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  哥，唔好再一个人去。


### `Chapter02_Hospital/hide`

- `65` `Chapter02_Hospital/hide/01` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  仲未系时候。

- `66` `Chapter02_Hospital/hide/02` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  我明白喇。

- `67` `Chapter02_Hospital/hide/03` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  你边个都唔信，包括我。

- `68` `Chapter02_Hospital/hide/04` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  佢将块面转向窗外。吊瓶入面啲液体一滴一滴咁落。


### `Chapter02_Hospital/submit`

- `69` `Chapter02_Hospital/submit/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  红姐将账本同磁带摆喺床头柜上面，冇入房。

- `70` `Chapter02_Hospital/submit/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  山联嘅账。仲有老幕僚死前录低嗰段话。

- `71` `Chapter02_Hospital/submit/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  证据先收好。走廊尽头，梁Sir仲等紧。


### `Chapter02_Hospital/red`

- `72` `Chapter02_Hospital/red/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  走廊尽头，红姐挨住自动售货机，手度夹住一支冇点嘅烟。

- `73` `Chapter02_Hospital/red/02` **红姐**（`zh-HK-HiuMaanNeural`，-5% / 0Hz）
  花名册喺我度。周伯啲人今晚都会去鸿门宴。

- `74` `Chapter02_Hospital/red/03` **红姐**（`zh-HK-HiuMaanNeural`，-5% / 0Hz）
  你要唔要？


### `Chapter02_Hospital/red_take`

- `75` `Chapter02_Hospital/red_take/01` **红姐**（`zh-HK-HiuMaanNeural`，-5% / 0Hz）
  唔好死。死咗，就冇人记得佢哋喇。

- `76` `Chapter02_Hospital/red_take/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  你都系。


### `Chapter02_Hospital/red_refuse`

- `77` `Chapter02_Hospital/red_refuse/01` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  你留住。今晚之后，临州要有活人作证。

- `78` `Chapter02_Hospital/red_refuse/02` **红姐**（`zh-HK-HiuMaanNeural`，-5% / 0Hz）
  ……好。


### `Chapter02_Hospital/end`

- `79` `Chapter02_Hospital/end/01` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  今晚之后，临州一系换规矩，一系多几个死人。

- `80` `Chapter02_Hospital/end/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  走廊尽头，梁Sir仲等紧。


### `Chapter02_Hospital/liang`

- `81` `Chapter02_Hospital/liang/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  账本同磁带呢？

- `82` `Chapter02_Hospital/liang/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  喺呢度。

- `83` `Chapter02_Hospital/liang/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  净系得呢啲唔够。周伯会话系伪造嘅。


### `Chapter02_Hospital/liang_submit`

- `84` `Chapter02_Hospital/liang_submit/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  够喇。剩低嘅交畀法庭。

- `85` `Chapter02_Hospital/liang_submit/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  如果法庭冇用呢？

- `86` `Chapter02_Hospital/liang_submit/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  咁就先畀法庭试一次。


### `Chapter02_Hospital/liang_case`

- `87` `Chapter02_Hospital/liang_case/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  周伯唔会坐喺度等。今晚佢会去鸿门宴。

- `88` `Chapter02_Hospital/liang_case/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  唔好用你嗰套。

- `89` `Chapter02_Hospital/liang_case/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨声入面，远处传来警笛声。


## 第二章 · 小店


### `Chapter02_Shop/start`

- `90` `Chapter02_Shop/start/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨打到胶帘发亮。柜台后面冇人。

- `91` `Chapter02_Shop/start/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  阿七挨喺货架边，身上仲未受伤。

- `92` `Chapter02_Shop/start/03` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  哥，货仓嗰边道门冇锁。

- `93` `Chapter02_Shop/start/04` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  呢度都唔安全喇。


## 第二章 · 货仓


### `Chapter02_Storehouse/start`

- `94` `Chapter02_Storehouse/start/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  货仓入面净系剩低翻乱咗嘅木箱，仲有一股潮湿嘅铁锈味。

- `95` `Chapter02_Storehouse/start/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  老幕僚挨喺货仓门口，揿住肋下嘅伤口。

- `96` `Chapter02_Storehouse/start/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  佢想企起身，只脚先软咗。

- `97` `Chapter02_Storehouse/start/04` **老幕僚**（`zh-HK-WanLungNeural`，-15% / -22Hz）
  ……唔好畀阿七……行我条路……

- `98` `Chapter02_Storehouse/start/05` **阿七**（`zh-HK-WanLungNeural`，+5% / +18Hz）
  叔——！

- `99` `Chapter02_Storehouse/start/06` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  血喺雨入面散开。老幕僚冇再答。

- `100` `Chapter02_Storehouse/start/07` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  记住佢。而家先搵返佢哋转走嘅嘢。


## 第二章 · 布场


### `Chapter02_Stronghold/liang_pre`

- `101` `Chapter02_Stronghold/liang_pre/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  啲嘢带咗嚟未？

- `102` `Chapter02_Stronghold/liang_pre/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  带咗嚟。

- `103` `Chapter02_Stronghold/liang_pre/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  而家交，仲赶得切。

- `104` `Chapter02_Stronghold/liang_pre/04` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  交咗出去之后，就唔可以再攞嚟做筹码喇。


### `Chapter02_Stronghold/liang_pre_give`

- `105` `Chapter02_Stronghold/liang_pre_give/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  梁Sir将证据同左轮分别装咗入证物袋。

- `106` `Chapter02_Stronghold/liang_pre_give/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  入去啦。我喺门外。


### `Chapter02_Stronghold/liang_pre_evidence`

- `107` `Chapter02_Stronghold/liang_pre_evidence/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  梁Sir收低证据，左轮仲喺沈烬身上。

- `108` `Chapter02_Stronghold/liang_pre_evidence/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  枪唔好带入去。至少今晚唔好。


### `Chapter02_Stronghold/liang_pre_keep`

- `109` `Chapter02_Stronghold/liang_pre_keep/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  你始终要自己拣。

- `110` `Chapter02_Stronghold/liang_pre_keep/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  一路都系。


### `Chapter02_Stronghold/liang_case_success`

- `111` `Chapter02_Stronghold/liang_case_success/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  证据链成立。我哋会提早布场，最后一步交畀法律。

- `112` `Chapter02_Stronghold/liang_case_success/02` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  最后一步，我留畀你。

- `113` `Chapter02_Stronghold/liang_case_success/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  警方支援已经到位。旧唐楼道门喺雨入面慢慢打开。


### `Chapter02_Stronghold/liang_case_failure`

- `114` `Chapter02_Stronghold/liang_case_failure/01` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  呢啲嘢，仲未够令我拿成队人嘅安全去赌。

- `115` `Chapter02_Stronghold/liang_case_failure/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  你照样可以入去，但警方冇办法按原计划支援你。

- `116` `Chapter02_Stronghold/liang_case_failure/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  证据链仲有缺口。之后嘅选择，只可以由沈烬自己承担。


## 第三章 · 鸿门宴


### `Chapter03_Warehouse/start`

- `117` `Chapter03_Warehouse/start/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  鸿门宴仓库。长枱，两把椅，一盏吊灯。

- `118` `Chapter03_Warehouse/start/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  枱上面系热茶，墙上面系旧山联旗。门外停住两架冇熄火嘅车。

- `119` `Chapter03_Warehouse/start/03` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  坐啦。你阿爸当年都坐呢个位。

- `120` `Chapter03_Warehouse/start/04` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  佢坐嗰阵，你企喺佢后面。

- `121` `Chapter03_Warehouse/start/05` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  江湖呢样嘢，本来就系人走茶凉。


### `Chapter03_Warehouse/final`

- `122` `Chapter03_Warehouse/final/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  周伯将茶杯推过嚟，杯底压住一张旧相。

- `123` `Chapter03_Warehouse/final/02` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  阿七喺医院，红姐喺门外。你觉得你仲有第二条路？

- `124` `Chapter03_Warehouse/final/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  将啲嘢畀我，我保佢哋。

- `125` `Chapter03_Warehouse/final/04` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  或者，坐低。张椅仲系热嘅。

- `126` `Chapter03_Warehouse/final/05` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  三个人，三种规矩。

- `127` `Chapter03_Warehouse/final/06` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  今次，我拣。


### `Chapter03_Warehouse/ending_b2`

- `128` `Chapter03_Warehouse/ending_b2/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  枪摆咗喺枱上面。梁将证据一件件装入证物袋。

- `129` `Chapter03_Warehouse/ending_b2/02` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  你以为一张法庭传票，杀得死我？

- `130` `Chapter03_Warehouse/ending_b2/03` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  杀唔死。但可以令你坐喺度，听人哋念你嘅名。

- `131` `Chapter03_Warehouse/ending_b2/04` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  门外，阿七扶住墙企喺度；红姐将把遮递畀佢。

- `132` `Chapter03_Warehouse/ending_b2/05` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨停咗。天光从铁窗缝漏入嚟。


### `Chapter03_Warehouse/ending_b1`

- `133` `Chapter03_Warehouse/ending_b1/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  枪响。周伯跌落嗰阵，茶仲系热嘅。

- `134` `Chapter03_Warehouse/ending_b1/02` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  沈烬，放低把枪。

- `135` `Chapter03_Warehouse/ending_b1/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  阿七喺门外嗌佢个名。佢冇回头。

- `136` `Chapter03_Warehouse/ending_b1/04` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  雨冇停。临州多咗个死人，少咗个答案。


### `Chapter03_Warehouse/ending_a`

- `137` `Chapter03_Warehouse/ending_a/01` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  聪明。张椅系你嘅喇。

- `138` `Chapter03_Warehouse/ending_a/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  梁被揿喺枱上面。阿七个电话再都冇人听。

- `139` `Chapter03_Warehouse/ending_a/03` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  沈烬坐低。窗外嘅雨声，好似好多年前嗰晚。


## 序章 · 残夜


### `Prologue/start`

- `140` `Prologue/start/01` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  临州，九十年代。沈家祖屋嘅书房，雨落咗成晚。

- `141` `Prologue/start/02` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  枱上面摆住一把旧左轮。阿爸话，呢个系沈家最后一件干净嘅嘢。

- `142` `Prologue/start/03` **沈父**（`zh-HK-WanLungNeural`，-8% / -10Hz）
  阿烬，记住，枪唔系攞嚟报仇嘅。

- `143` `Prologue/start/04` **少年沈烬**（`zh-HK-HiuGaaiNeural`，-2% / +10Hz）
  咁系攞嚟做咩嘅？

- `144` `Prologue/start/05` **沈父**（`zh-HK-WanLungNeural`，-8% / -10Hz）
  令仲活着嘅人，仲有得拣。

- `145` `Prologue/start/06` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  门外传来脚步声。周伯嘅影子停喺门缝度。

- `146` `Prologue/start/07` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  大哥，和胜联啲人到咗。

- `147` `Prologue/start/08` **沈父**（`zh-HK-WanLungNeural`，-8% / -10Hz）
  叫佢哋喺楼下等。

- `148` `Prologue/start/09` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  枪响嗰阵，少年沈烬啱啱匿喺书柜后面。

- `149` `Prologue/start/10` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  佢睇见阿爸跌落去，都睇见周伯只鞋喺血入面退开。

- `150` `Prologue/start/11` **杀手**（`zh-HK-WanLungNeural`，-8% / -15Hz）
  搵到啲嘢未？

- `151` `Prologue/start/12` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  冇。搜。

- `152` `Prologue/start/13` **少年沈烬**（`zh-HK-HiuGaaiNeural`，-2% / +10Hz）
  ……

- `153` `Prologue/start/14` **旁白**（`zh-HK-WanLungNeural`，-10% / -8Hz）
  嗰晚之后，沈家净系剩返一个名。

- `154` `Prologue/start/15` **沈烬**（`zh-HK-WanLungNeural`，-2% / +2Hz）
  十年喇。而家，该我问一句点解喇。


## 证据对峙


### `Confrontation/ghost`

- `155` `Confrontation/ghost/opening` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  鬼哥拦喺车灯照唔到嘅地方。 “山联嘅事，你知道几多？唔好攞听返嚟嘅话呃我。”

- `156` `Confrontation/ghost/success` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  鬼哥移开视线，终于松咗口：周伯最近清过一批旧账，都喺度搵嗰盒带。 佢愿意替你传一次话，就呢一次。

- `157` `Confrontation/ghost/failure` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  鬼哥冷笑咗一声。 “呢啲嘢只可以证明你翻过旧纸，证明唔到你明白当年到底发生咗咩事。”

- `158` `Confrontation/ghost/reaction_letter` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  “一封旧信？边个递、边个收，都讲唔清。”

- `159` `Confrontation/ghost/reaction_ledger` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  鬼哥认得出账本上面个记号，面色微微变咗变。

- `160` `Confrontation/ghost/reaction_tape` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  “呢盒带……你喺边度攞返嚟？”佢把声低咗落嚟。

- `161` `Confrontation/ghost/reaction_receipt` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  收条上面个私章令鬼哥沉默咗。嗰个系当年在场嘅人才认得出嘅印记。

- `162` `Confrontation/ghost/reaction_tip` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  告密信可以交代时间，但鬼哥仲喺度睇你到底想点。

- `163` `Confrontation/ghost/reaction_roster` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  花名册补上咗几个名。鬼哥开始重新掂量你手度嘅嘢。

- `164` `Confrontation/ghost/reaction_revolver` **鬼哥**（`zh-HK-WanLungNeural`，-5% / -10Hz）
  鬼哥盯住你嘅枪口：“你要是净系识呢样，我哋就冇咩好讲喇。”


### `Confrontation/liang`

- `165` `Confrontation/liang/opening` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  梁Sir冇伸手，净系将枱上面支录音笔转向你。 “我唔想听复仇故事。我要企得稳嘅证据，都要你活着行返出去。”

- `166` `Confrontation/liang/success` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  梁Sir合埋记录簿：“证据链够喇。我哋会提早布场，但你得应承我，最后一步交畀法律。” 警方支援已经到位。

- `167` `Confrontation/liang/failure` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  梁Sir摇咗摇头：“你嘅动机我明，但净系凭呢啲，我冇办法拿成队人嘅安全去赌。”

- `168` `Confrontation/liang/reaction_letter` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  密信交代咗背叛嘅起点。梁Sir记低时间同署名。

- `169` `Confrontation/liang/reaction_ledger` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  账目可以追资金流向。梁Sir将账本列入正式证物。

- `170` `Confrontation/liang/reaction_tape` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  磁带补上咗口供替代唔到嘅一环。梁Sir终于点咗头。

- `171` `Confrontation/liang/reaction_receipt` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  收条系旁证，可以证明单交易真系发生过。

- `172` `Confrontation/liang/reaction_tip` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  告密信可以话人知有人提早设咗局，但证明力有限。

- `173` `Confrontation/liang/reaction_roster` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  花名册将涉案嘅人关系理清咗。

- `174` `Confrontation/liang/reaction_revolver` **梁警官**（`zh-HK-WanLungNeural`，-5% / -5Hz）
  你将阿爸嘅旧左轮推过枱面。梁Sir第一次觉得，你可能真系想由仇恨入面走出嚟。


### `Confrontation/zhou`

- `175` `Confrontation/zhou/opening` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  周伯坐喺灯下面，好似仲喺度等一个嚟认错嘅晚辈。 “阿烬，攞几张纸嚟，就以为可以将旧账翻返转头？”

- `176` `Confrontation/zhou/success` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  你将证据一件件补齐。周伯第一次冇接话。 外面嘅雨声入面，已经又有另一组人到咗。而家，轮到你决定点收科。

- `177` `Confrontation/zhou/failure` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  周伯将啲纸推返过嚟：“呢啲碎片拼唔出真相。你同你阿爸一样，总系将勇气当成筹码。”

- `178` `Confrontation/zhou/reaction_letter` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  密信揭出咗背叛嘅起点。周伯嘅手指停咗喺枱面。

- `179` `Confrontation/zhou/reaction_ledger` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  账本将资金流同旧案连埋一齐。

- `180` `Confrontation/zhou/reaction_tape` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  磁带入面把声落下，仓库入面净系剩返雨声。周伯再都冇办法用沉默否认。

- `181` `Confrontation/zhou/reaction_receipt` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  收条补强咗交易件事，但仲压唔住佢。

- `182` `Confrontation/zhou/reaction_tip` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  “告密？”周伯笑咗，“你最信嘅人，未必冇写过类似嘅嘢。”

- `183` `Confrontation/zhou/reaction_roster` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  花名册将在场嘅人同受益嘅人一一对上咗。

- `184` `Confrontation/zhou/reaction_revolver` **周伯**（`zh-HK-WanLungNeural`，-12% / -20Hz）
  你举咗把左轮。证据对峙停喺呢一刻，私刑取代咗你原本想行嘅路。
