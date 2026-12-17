# Dynamic Meme Encounters & Milestone M3.3 (`T21`–`T24`) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task in this session. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Deliver the 5 surprise Hybrid situational meme encounters alongside full Act 2 gameplay (`T21`–`T24`) and the `END_DEMO_OR_CONTINUE` Demo Ending screen in `Ngo199.unity`.

**Architecture:** Data-driven CSV scenes (`dialogues_8x.csv`, `speakers_8x.csv`, `triggers_8x.csv`) validated by `NarrativeValidator`, orchestrated at runtime by `DynamicEncounterDirector` (windowed pool + distance/cooldown guard + auto-disperse on scene end), `RoachFleeBehaviour` (3-step Room 404 cockroach chase), `NarrativeEventRouter` (`NIGHT` stat update + `END_DEMO_OR_CONTINUE` signal), and `DemoEndingUIController` (`Sorting Order 65`).

**Tech Stack:** Unity 6 (`6000.6.3f1`), C#, uGUI + TextMeshPro SDF, New Input System, NUnit EditMode tests, `com.unity.pipeline` CLI.

**Spec:** `docs/specs/2026-12-17-dynamic-meme-encounters-design.md`, `QUEST_DESIGN.md`, `UNITY_UI_DESIGN.md` §5.6.

## Global Constraints
- Every `LINE`, `THOUGHT`, and `CHOICE` in `dialogues_8x.csv` must be `<= 90` Unicode NFC characters (`NarrativeValidator.MaxTextLength = 90`).
- At most `1` `meme_tag` per `scene_id` (excluding `D00_OPENING`), prefixed with `MEME_`.
- Zero money mutations in meme skits so `QUEST_DESIGN.md` §2.8 money curve stays 100% intact.
- Zero meme encounters allowed once `flag:found_mom_money` is set until demo end.
- All UI animations use `Time.unscaledDeltaTime`; non-interactive `UnityEngine.UI.Image` / `TMP_Text` keep `raycastTarget = false`.

## Review Focus
1. **Encounter pops directly in player's face at `< 2m`:** `DynamicEncounterDirector` waits until player distance `>= minSpawnDistance` (or triggers immediately only when entering from another room/zone doorway) so props never pop inside the camera near-clip plane.
2. **Two encounters back-to-back during active dialogue:** `DynamicEncounterDirector` never spawns while `Runner.IsRunning` and enforces a cooldown timer after `OnSceneEnded` (with a deterministic `BypassCooldownForTesting` property for automated tests).
3. **Sleeping in Room 404 without fan or without reading Tí's letter (`T24`):** `D02_NIGHT_BED` must reject sleep with `D02_NIGHT_BED_005` (`!item:item_fan`) and `D02_NIGHT_BED_006` (`!flag:read_letter`) without firing `END_DEMO_OR_CONTINUE`.
4. **Demo Ending `Chơi lại` button leaves stale opened doors, hidden trash, or fired encounters:** `GameStateHost.ResetForNewGame` must notify world reset listeners (`OnWorldReset`) so `WorldTriggerInteractable`, `BackpackInspectInteractable`, `RoachFleeBehaviour`, `ConditionalBlocker`, and `DynamicEncounterDirector` restore initial active/position states cleanly.
5. **Mirror CSV sync:** Root `dialogues_8x.csv`, `speakers_8x.csv`, and `triggers_8x.csv` stay mirrored with `Assets/StreamingAssets/Narrative/`.

---

### Task 1: CSV Data for 5 Meme Skits + `NIGHT` / `END_DEMO_OR_CONTINUE` Router
**Files:**
- Modify: `Assets/StreamingAssets/Narrative/speakers_8x.csv` (and mirror `speakers_8x.csv`)
- Modify: `Assets/StreamingAssets/Narrative/dialogues_8x.csv` (and mirror `dialogues_8x.csv`)
- Modify: `Assets/StreamingAssets/Narrative/triggers_8x.csv` (and mirror `triggers_8x.csv`)
- Modify: `Assets/Scripts/Narrative/NarrativeEventRouter.cs`
- Test: `Assets/Tests/EditMode/Act2AndMemeFlowTests.cs`

- [ ] **Step 1:** Add 5 skit speakers (`THAY_HUAN`, `TRUONG_CON`, `IDOL_TOPTOP`, `IDOL_MUACUAT`, `CHU_TICH_AO`, `PHAP_SU_WIBU` — 6 speaker rows) to `speakers_8x.csv`, 5 skit scenes (`D_MEME_GIANGHO`, `D_MEME_REVIEWER`, `D_MEME_LIVESTREAM`, `D_MEME_DACAP`, `D_MEME_WIBU`) + `D02_BASAU_IDLE` to `dialogues_8x.csv`, and `TRG_MEME_*` + `TRG_BASAU` rows to `triggers_8x.csv`.
- [ ] **Step 2:** Update `NarrativeEventRouter` to apply `NIGHT` (`hunger -= 10`, `spirit += 15` if `item_fan && !pawn_fan` else `spirit -= 20`) and expose `public event Action OnDemoEnded` raised on `END_DEMO_OR_CONTINUE` (forwarded via `GameStateHost`).
- [ ] **Step 3:** Write `Act2AndMemeFlowTests.cs` covering CSV validation (`0` errors, `0` new length/meme warnings), `T21`–`T24` full Act 2 branches (50k trap, 3+2 flaws, 280k vs 300k rent, 8 trash + 3-try roach, 3 relics, 3 usables, bed block without fan/letter, night + `OnDemoEnded`), and all 5 meme skits.

### Task 2: Runtime Components (`DynamicEncounterDirector`, `RoachFleeBehaviour`, `DemoEndingUIController`, Meme Toast/Notebook & World Reset)
**Files:**
- Create: `Assets/Scripts/Interaction/DynamicEncounterDirector.cs`
- Create: `Assets/Scripts/Interaction/RoachFleeBehaviour.cs`
- Create: `Assets/Scripts/UI/DemoEndingUIController.cs`
- Modify: `Assets/Scripts/Core/GameStateHost.cs`
- Modify: `Assets/Scripts/Interaction/WorldTriggerInteractable.cs`
- Modify: `Assets/Scripts/Interaction/BackpackInspectInteractable.cs`
- Modify: `Assets/Scripts/UI/InGameHudController.cs`
- Modify: `Assets/Scripts/UI/NotebookUIController.cs`

- [ ] **Step 1:** Add `public event Action OnDemoEnded` and `public event Action OnWorldReset` to `GameStateHost`, plus restore hidden/moved props on `ResetForNewGame`.
- [ ] **Step 2:** Implement `DynamicEncounterDirector` (manages 5 hidden encounter roots, shuffled Window A pool + Windows B/C1/C2, distance & cooldown checks, auto-hide after trigger completes, full reset on `OnWorldReset`).
- [ ] **Step 3:** Implement `RoachFleeBehaviour` on `Trash_8_Roach` (scoots across 3 waypoints on `roach_tries` 1 & 2, settles on 3, resets on `OnWorldReset`).
- [ ] **Step 4:** Add meme toast feedback on `GameState.Album` additions (`InGameHudController` + `NotebookUIController` `KÝ SỰ MEME ĐÃ GẶP` section) and implement `DemoEndingUIController` (`Sorting Order 65`, `"Còn 6 ngày. Còn một cuộc gọi."`, `Chơi lại` & `Về đầu Ngõ 199` buttons).

### Task 3: Scene Wiring in `Ngo199.unity`, EditMode + Play Mode Verification & Visual QA
**Files:**
- Modify: `Assets/Scenes/Ngo199.unity` (via `SetupM33Scene.cs`)
- Modify: `TASKS_v0.1.xlsx`
- Modify: `PROGRESS.md`

- [ ] **Step 1:** Recompile and run all EditMode tests (`SiTu8X.Narrative.Tests` — expect 100% pass, `0` failures).
- [ ] **Step 2:** Run `SetupM33Scene.Run` to wire `DynamicEncounterDirector` + 5 hidden encounter groups, `RoachFleeBehaviour`, `NPC_BaSau` idle trigger, and `DemoEndingCanvas` (`Order 65`) in `Ngo199.unity`.
- [ ] **Step 3:** Run automated Play Mode verification across surprise meme ambush, Room 405 inspect + negotiate, Room 404 cleanup + Wibu night encounter + Mom's 50k jar + Bed sleep -> Demo Ending Card + `Chơi lại` clean reset, capturing Game View QA screenshots.
- [ ] **Step 4:** Mark `T21`–`T24` = `Xong` in `TASKS_v0.1.xlsx` (`24/25` tasks done) and update `PROGRESS.md`.
