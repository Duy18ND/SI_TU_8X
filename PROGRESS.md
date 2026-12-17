# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
- **Updated:** `2026-12-17 15:02` · **Branch/Commit:** `main@30d46e8` (+ uncommitted M3.1 `T16`–`T18` scene, scripts & `triggers_8x.csv`)
- **Last Agent:** `Gemini Antigravity (Gemini 4 Carbon High)`
- **Handoff Mode:** `sequential` · **Next Agent:** `Gemini Antigravity (Gemini 4 Carbon High / Neon High)`
- **Phase:** **M0 DONE (4/4)** · **M1 DONE (3/3)** · **M2 DONE (8/8)** · **M3 IN PROGRESS (3/10 — M3.1 `T16`–`T18` DONE; next M3.2 Act 1 `T19`–`T20`)**

## Active Workers & File Locks
| Agent / Model | Branch / Worktree | Owned Scope (Files/Dirs) | Task | Status |
| :--- | :--- | :--- | :--- | :--- |
| *(none — free to claim)* | | | | |

## Last Completed & Verification
- **M3.1 (`T16`–`T18`) DONE & Verified in Unity 6 (`6000.6.3f1`)**:
  - `T16`: Built 4-zone greybox in `Assets/Scenes/Ngo199.unity` (Zone 1 Ngõ 199, Zone 2 Sân Xóm Trọ, Zone 3 Phòng 405, Zone 4 Phòng 404) with zero floor-seam gaps, doorway lintels, and forward-facing Vietnamese 3D world signs; verified `CharacterController.Move` traversal across all 4 zones (`WalkAlleyToCourt=True`, `WalkTo405=True`, `WalkBackCourt=True`, `WalkTo404=True`).
  - `T17`: Authored `Assets/StreamingAssets/Narrative/triggers_8x.csv` (39 trigger rows, mirrored at root `triggers_8x.csv`), `TriggerTable.cs`, `WorldTriggerInteractable.cs`, `WorldZoneTrigger.cs`, `ConditionalBlocker.cs`; audited 31 scene interactables + 2 enter zones (`MissingTriggerIds=0`, `GateBlocked=True`, `Door404Blocked=True`); **79/79 EditMode tests PASSED (`0` failed)**.
  - `T18`: Built `OpeningCanvas` (Order 25, 7-frame 16:9 greybox storyboard in upper 72%) + `OpeningSkipCanvas` (Order 60, `[Esc / Giữ Space] Bỏ qua`); verified Frame 1 + `D00_OPENING_002` paper box rendering and Skip state (`Money=450000`, `Clock=930`, `Items=3`, `Q00=Done`, `Q01=Active`, `0` Console errors) with Game View screenshots (`Screenshots/m31_01_opening_frame1.png`, `m31_02_ngo199_spawn.png`, `m31_03_xomtro_courtyard.png`).
  - Marked `T16`, `T17`, `T18` = `Xong` in `TASKS_v0.1.xlsx`.

## Next Task (Start Here)
- **M3.2 — Hồi 1 End-to-End Playthrough & Inspect Overlay (`T19`–`T20`)**:
  1. `T19` (P0): Verify/implement `InspectCanvas` (`F` / click from `NotebookCanvas` for `item_address_note`, `TRG_POLE` flyer 300k, `TRG_POLE_LO99`), full `D01_INTRO` -> `D01_BABA` (all 3 choices incl. Nhổn detour) -> `D01_POLE` -> `TRG_GATE` (`Blocker_XomTroGate` blocks until `heard_tien404 && took_flyer_room`, then unlocks into `D02_BASAU_GREET`).
  2. `T20` (P1): Verify optional Act 1 encounters (`TRG_DRAMA` "Hải! Quay xe!" `once=1`, `TRG_BOOTH` V-NÉT, `TRG_CHUTAM` closed pawnshop) + EditMode/PlayMode tests & Game View QA.
  3. Optional local git commit for M3.1 (`T16`–`T18`) before starting M3.2.

## Key Active Files
- `Assets/Scenes/Ngo199.unity`, `Assets/StreamingAssets/Narrative/triggers_8x.csv`, `Assets/Scripts/Core/GameStateHost.cs`, `Assets/Scripts/Narrative/TriggerTable.cs`, `Assets/Scripts/Interaction/WorldTriggerInteractable.cs`, `Assets/Scripts/Interaction/WorldZoneTrigger.cs`, `Assets/Scripts/Interaction/ConditionalBlocker.cs`, `Assets/Scripts/UI/OpeningCanvasController.cs`, `TASKS_v0.1.xlsx`

## Blockers / Decisions
- None. Unity Editor (`PID 25524`, port `7800`, `autoTick=true`) is running cleanly in Edit Mode (`playMode=stopped`, `consoleErrors=0`).
