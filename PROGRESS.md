# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
Updated: 2026-12-17 | Branch/Commit: main (b3c62c7 T13–T14 + T15 verified, uncommitted)
Phase: **M0 DONE (4/4)** · **M1 DONE (3/3)** · **M2 DONE (8/8: `T08`–`T15`)** → Ready to start **M3 (`T16`–`T25`: Greybox Hồi 1 + Hồi 2, `triggers_8x.csv`, Opening 7 frames, Main/Pause Menu)**!

## Last Completed
- Local commit `b3c62c7` (`T13` + `T14`).
- **`T15` Verified & Closed (Quán Bà Ba & Cô Tư — 3-Meal Debt Limit):**
  - `Assets/Scripts/Narrative/NarrativeEventRouter.cs`: handles `EVT_COTU_SHOUT` (chains into `EVT_COTU_SHOUT` scene) & `CAL_SHORTFALL` (adds debt up to 3 meals, shouts on overflow); wired in `GameStateHost.cs`.
  - `DialogueRunner.cs`: version-guarded `SceneEnded` so chained events (`D_COTU_015` → `EVT_COTU_SHOUT`) transition smoothly with zero UI flicker.
  - `DialogueUIController.cs` & `Ngo199.unity`: expanded `ChoiceGroup` to 6 slots (hotkeys `1–6`) for `CG:COTU_MENU` (5–6 simultaneous choices); wired `NPC_CoTu_QuanCom` to `D_COTU`; widened HUD objective box to `450px`.
  - Verified: **75/75 EditMode tests pass** (incl. `ShopAndDebtTests`: 3 debt meals → 4th triggers `EVT_COTU_SHOUT` with `spirit-=30` → repayment clears debt + `+20` hunger egg → `CAL_SHORTFALL`); Play Mode screenshots verified `EVT_COTU_SHOUT`, 5-choice menu, and red debt display in Notebook (`9.000₫ (3/3 bữa)`); `consoleErrors=0`, `consoleWarnings=0`.
  - Updated `TASKS_v0.1.xlsx` (`T15` → `Xong`; **M2 = 8/8 DONE**).

## Next Task (Start Here)
- Optional local commit of `T15` (locks complete M2 in Git), then begin **M3 (`T16`–`T25`)**:
  - `T16`: Full greybox layout of Ngõ 199 (~30m), Xóm Trọ courtyard, Phòng 404 & 405 (zero stuck spots).
  - `T17`: Author `triggers_8x.csv` + `TriggerTable` / world trigger component (`E`, `F`, `ENTER` zones with priority & `once`).
  - `T18`: `OpeningCanvas` (7 greybox frames + skip button).
  - `T19`–`T25`: Full Act 1 + Act 2 greybox flow (gate check, drama, V-NÉT, deposit trap, inspect 3+2 flaws, negotiate, clean 8 trash + relics, first night `NIGHT`/`END_DEMO_OR_CONTINUE`, Main/Pause Menu).

## Key Active Files
- `Assets/Scripts/Narrative/NarrativeEventRouter.cs`, `Assets/Scripts/Narrative/DialogueRunner.cs`, `Assets/Scripts/Narrative/QuestLog.cs`, `Assets/Scripts/UI/DialogueUIController.cs`, `Assets/Scripts/UI/NotebookUIController.cs`, `Assets/Tests/EditMode/ShopAndDebtTests.cs`, `Assets/Scenes/Ngo199.unity`, `TASKS_v0.1.xlsx`

## Blockers / Decisions
- `T15` changes not committed yet (offer local commit before M3, never push automatically).
- Optional cross-review of `QuestLog.cs` + `NarrativeEventRouter.cs` by Claude Sonnet High before M3 (all backed by 75/75 EditMode tests).
