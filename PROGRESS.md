# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
Updated: 2026-12-17 | Branch/Commit: main (120292c T12 + T13–T14 verified, uncommitted)
Phase: **M0 DONE (4/4)** · **M1 DONE (3/3)** · **M2 IN PROGRESS (7/8: `T08`–`T14` Xong)** → Next: **`T15` (Bà Ba & Cô Tư trên khối trắng — ghi nợ đúng giới hạn 3 bữa + `EVT_COTU_SHOUT`)** để đóng trọn M2 (8/8), rồi sang **M3 (`T16`–`T25`)**!

## Last Completed
- Local commit `120292c` (`T12` Dialogue uGUI).
- **`T13` Verified & Closed (`objectives_8x.csv`):**
  - Created `Assets/StreamingAssets/Narrative/objectives_8x.csv` (mirrored at repo root `objectives_8x.csv`) with 24 Task Con (`OBJ_*`) covering all v0.1 Act 1 + Act 2 quests (plus schema §4.2 Act 4 prep samples).
  - Extended `NarrativeData.cs`, `NarrativeDatabase.cs`, and `NarrativeValidator.cs` to load and validate `objectives_8x.csv` (`0 errors`).
- **`T14` Verified & Closed (`QuestLog` + `NotebookCanvas` + Live HUD Objective):**
  - `Assets/Scripts/Narrative/QuestLog.cs`: auto-starts child quests via `parent_id`, irreversibly marks completed objectives (`schema §4.2`), handles hidden/optional flags, drives live HUD 1–2 line objective summary.
  - Wired `QuestLog` into `GameStateHost` (with Act 1 bootstrap items + quest for direct `Ngo199` testing) & `GameHudState`.
  - `Assets/Scripts/UI/NotebookUIController.cs` + `NotebookCanvas` (Sorting Order 50, `Tab` key) in `Ngo199.unity`: 2-page 2004 checkered notebook (`THỨ HAI — 15:30` `VIỆC CẦN LÀM` + `VÍ & BALO`, 160ms unscaled animation).
  - Verified: **72/72 EditMode tests pass** (incl. 4 new `QuestLogTests`); Play Mode verified `D01_BABA` switching HUD `"Hỏi đường Bà Ba Trà Đá"` → `"Soi cột điện và xé tờ rơi phòng 300k"` + updating Notebook live (`450.000₫→448.000₫`, `[x] Hỏi đường phải ngồi`, `Cột điện ba lớp` active); `consoleErrors=0`, `consoleWarnings=0`.
  - Updated `TASKS_v0.1.xlsx` (`T13`, `T14` → `Xong`; **M2 = 7/8**).

## Next Task (Start Here)
- Optional local commit of `T13`–`T14`, then finish **`T15` (M2 8/8)**: wire Quán Cô Tư (`NPC_CoTu_QuanCom`) to real `D_COTU` dialogue + implement `EVT_COTU_SHOUT` event handler so the 3-meal debt limit works end-to-end (plus EditMode & Play Mode verification).
- After `T15` closes M2 (8/8), begin **M3 (`T16`–`T25`)**: Greybox Ngõ 199 + Xóm Trọ + Phòng 404/405, `triggers_8x.csv`, Opening 7 frames, Act 1 + Act 2 full flow, Main/Pause Menu.

## Key Active Files
- `Assets/StreamingAssets/Narrative/objectives_8x.csv`, `Assets/Scripts/Narrative/QuestLog.cs`, `Assets/Scripts/UI/NotebookUIController.cs`, `Assets/Scripts/Core/GameStateHost.cs`, `Assets/Scripts/Core/GameHudState.cs`, `Assets/Tests/EditMode/QuestLogTests.cs`, `Assets/Scenes/Ngo199.unity`, `TASKS_v0.1.xlsx`

## Blockers / Decisions
- `T13`–`T14` changes not committed yet (offer local commit before starting M3, never push automatically).
- Optional cross-review of `QuestLog.cs` (`T14`) by Claude Sonnet High before M3 if desired (already backed by 72/72 EditMode tests).
