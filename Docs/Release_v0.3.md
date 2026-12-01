# Embers / 余烬 · v0.3 Playable Vertical Slice

Narrative 100X · Assignment 8 · Group X

This release packages the current Unity playable slice and the 3'59" trailer.

## Included in this release

- [`EMBERS_Trailer_3m59s_1080p.mp4`](https://github.com/Eldrige617/Embers-Narrative100X/releases/download/v0.3-scaffold/EMBERS_Trailer_3m59s_1080p.mp4) — final trailer (1920×1080, 3:59).

The Unity project, TMP UI, Chapter 01 exploration, NPC event chain, design boards, storyboard and Assignment 8 PDF/PPTX are in the repository.

## Play

1. Open the repository in Unity **2022.3.62f3c1**.
2. Open `Assets/Game/Scenes/Boot.unity`.
3. Press Play → 开始新游戏.

Controls: `A/D` move, `Space` jump / advance dialogue, `E` interact, `R` checkpoint reset / dialogue node reset, `Tab` evidence, `Esc` pause.

## Current scope

- Boot → Chapter 01 → Chapter 02 → Chapter 03 → Ending A/B1/B2.
- Chapter 01: walkable parking lot → alley → warehouse exterior; two checkpoints, death/respawn, 鬼哥 NPC and `ghost_talked` gate, storage box/letter chain.
- TMP UI for title, HUD, dialogue, evidence, pause and ending.
- Evidence/trust/flag state, JSON save, B2 gate.

## Known limitations

- Chapters 02 and 03 are still dialogue scenes.
- No combat/enemy AI, Tilemap or streaming level.
- Art/audio/fonts are course prototype assets; not cleared for commercial redistribution.
- TMP Chinese fonts are generated at runtime from the TTF sources.
