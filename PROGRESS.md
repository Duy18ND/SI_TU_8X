# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
Updated: 2026-12-17 | Branch/Commit: main (452bb4a M1 + M2 core T08–T11 verified, uncommitted)
Phase: M0 DONE · M1 DONE · **M2 core DONE (4/7: `T08`–`T11`)** → Next: **`T12`–`T14`** (Dialogue uGUI, `objectives_8x.csv`, QuestLog + Notebook `Tab`)

## Last Completed
- Local commit `452bb4a` (M1).
- **M2 narrative core** — `Assets/Scripts/Narrative/` (own asmdef `SiTu8X.Narrative`, pure C#, no engine refs):
  - `T08` `CsvReader.cs` (RFC 4180: multiline cells, `""`, BOM, CR/LF/CRLF) + `NarrativeDatabase.cs` (dialogues, variables, items, speakers, quests). 436 rows load, 0 errors.
  - `T09` `GameState.cs` (ints clamped min..max, flags, items, album, notebook, quest/objective status, `time+=` with hunger −1/10 min, spirit −1/20 min). `UI/NarrativeDebugPanel.cs` = F1 panel (DebugCanvas order 99, dev builds only) in `Ngo199.unity`.
  - `T10` `ConditionEvaluator.cs` (§6, `&&` over `||`, no parentheses, HH:MM) + `EffectExecutor.cs` (§7) + `NarrativeValidator.cs` (§11). Real data: 0 errors, 1 warning (`BABA_FIRST` all-conditional, which the schema allows).
  - `T11` `DialogueRunner.cs` (§3.3: LINE/THOUGHT/CARD/CHOICE/JUMP, else_id, `CG:`, cross-scene next, default on timeout, queued events) + built-in events `NIGHT`, `NEW_DAY`, `CALC_GOOD_RELATIONS`.
  - M1 HUD now reads the same `GameState` (`GameHudState` adapter); `GameStateHost` owns Database/State/Runner.
- Verified: **68/68 EditMode tests pass** (`Assets/Tests/EditMode/`), incl. D01_BABA on all 3 choices; Play Mode 0 errors; F1 panel screenshot matches state.

## Next Task (Start Here)
- Optional local commit of M2 core, then `T12`: `DialogueCanvas` (order 30) per `UNITY_UI_DESIGN.md` §5.2 — paper box for LINE, THOUGHT strip, CARD overlay, CHOICE strips with `1–4`; driven by `GameStateHost.Runner` events; lock player movement/raycaster while a scene runs; wire Bà Ba `[E]` to `D01_BABA`.
- Then `T13` `objectives_8x.csv`, `T14` QuestLog + Notebook.

## Key Active Files
- `Assets/Scripts/Narrative/*.cs`, `Assets/Scripts/Core/GameStateHost.cs`, `Assets/Scripts/Core/GameHudState.cs`, `Assets/Scripts/UI/NarrativeDebugPanel.cs`, `Assets/Tests/EditMode/*.cs`, `Assets/Scenes/Ngo199.unity`, `NARRATIVE_DATA_SCHEMA.md`, `UNITY_UI_DESIGN.md`

## Blockers / Notes
- Unity Editor unfocused sometimes skips importing new files: if a new script isn't compiled, focus the Editor window or reimport the file.
- Events not yet handled by game code: `END_DEMO_OR_CONTINUE`, `CAL_SHORTFALL`, `EVT_COTU_SHOUT`, minigames, clock show/hide, call timer, `END_SCREEN` (forwarded via `DialogueRunner.OnNarrativeEvent`).
