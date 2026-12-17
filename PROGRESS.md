# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
Updated: 2026-12-17 | Branch/Commit: main (74cee1b M2 core + T12 Dialogue uGUI verified, uncommitted)
Phase: M0 DONE · M1 DONE · **M2 IN PROGRESS (5/7: `T08`–`T12` Xong)** → Next: **`T13` (`objectives_8x.csv`) & `T14` (`QuestLog` + Sổ Tay `Tab` + HUD 1–2 dòng)** to finish M2!

## Last Completed
- Local commit `74cee1b` (M2 narrative core `T08`–`T11` + 68 EditMode tests).
- **`T12` Verified & Closed (Dialogue uGUI — `UNITY_UI_DESIGN.md` §5.2):**
  - `Assets/UI/PaperGrid2004.png`: tileable 2004 checkered notebook paper sprite (`#F4EBD9` + subtle blue ô ly grid).
  - `Assets/Scripts/UI/DialogueChoiceItemView.cs`: paper choice strip `[1]`–`[4]` with 90ms unscaled `-6px` hover slide & `Stamp_Red` left accent bar.
  - `Assets/Scripts/UI/DialogueUIController.cs`: single controller for `DialogueCanvas` (Sorting Order 30) supporting `LINE`, `THOUGHT`, `CARD`, `CHOICE` (mouse + `1–4` hotkeys, `E`/`Space`/Click advance, GC-free `maxVisibleCharacters` typewriter, locks player movement/raycaster/crosshair while keeping HUD bars/clock/money visible).
  - `Assets/Scripts/Interaction/DialogueSceneInteractable.cs`: wired `NPC_BaBa_TraDa` in `Assets/Scenes/Ngo199.unity` (`D01_BABA` when `!flag:heard_tien404`, fallback `D01_BABA_IDLE`); added `EventSystem` (`InputSystemUIInputModule`).
  - Verified Play Mode on `D01_BABA`: `consoleErrors=0`, `consoleWarnings=0`; Game View screenshots verified `LINE`, `CHOICE`, `THOUGHT`, and live HUD updates (`450.000₫→448.000₫`, `15:30→15:45`, `Bụng 60→59`).
  - Updated `TASKS_v0.1.xlsx` (`T12` → `Xong`).

## Next Task (Start Here)
- Optional local commit of `T12`, then finish **M2 (`T13`–`T14`)**:
  - `T13`: Author `Assets/StreamingAssets/Narrative/objectives_8x.csv` for all `v0.1` quests from `QUEST_DESIGN.md` + `NARRATIVE_DATA_SCHEMA.md` §4.2.
  - `T14`: Build `QuestLog` (auto-opens child quests via `parent_id`, tracks irreversible `OBJ_*` completion, updates HUD 1–2 line objective strip) + `NotebookCanvas` (Sorting Order 50, `Tab` key, 2-page 2004 checkered notebook: `VIỆC CẦN LÀM` + `VÍ & BALO`).

## Key Active Files
- `Assets/Scripts/UI/DialogueUIController.cs`, `Assets/Scripts/UI/DialogueChoiceItemView.cs`, `Assets/Scripts/Interaction/DialogueSceneInteractable.cs`, `Assets/UI/PaperGrid2004.png`, `Assets/Scenes/Ngo199.unity`, `QUEST_DESIGN.md`, `UNITY_UI_DESIGN.md`, `TASKS_v0.1.xlsx`

## Blockers / Notes
- `T12` changes not committed yet (offer local commit before `T13`–`T14`, never push automatically).
- `M2` core cross-review note: `CsvReader`, `GameState`, `ConditionEvaluator`, `EffectExecutor`, `DialogueRunner` are clean & well-guarded (`68/68` EditMode tests pass).
