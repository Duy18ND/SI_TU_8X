# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
Updated: 2026-12-17 | Branch/Commit: main (9c818d2 + M1 verified, uncommitted)
Phase: **M0 DONE (4/4)** · **M1 DONE (3/3: `T05`–`T07`)** → Next: **M2 (`T08`–`T14`: CSV Parser, `GameState`, Condition/Effect Evaluator, `DialogueRunner`, Dialogue uGUI, `objectives_8x.csv`, `QuestLog` + Notebook Tab)**

## Last Completed
- **Local Git Checkpoint (`9c818d2`):** Committed Docs + Gate 3 UI + M0 verified scaffold (no push).
- **M1 Verified & Closed (`T05`, `T06`, `T07` = Xong):**
  - `T05`: `Assets/Scripts/Player/FirstPersonController.cs` (New Input System `WASD`/Arrows + `Shift` + Mouse Look + `Esc` cursor toggle, `CharacterController`, `IsMovementLocked` hook for M2).
  - `T06`: `Assets/Scripts/Interaction/IInteractable.cs`, `InteractionRaycaster.cs` (E/F raycast), `GreyboxTestInteractable.cs` (3 test props: Bà Ba Trà Đá, Cột điện E+F, Quán Cô Tư E+F).
  - `T07`: `Assets/Scripts/Core/GameHudState.cs`, `GameStateHost.cs`, `Assets/Scripts/UI/InGameHudController.cs` — `HUD_StaticCanvas` (order 10) + `HUD_DynamicCanvas` (order 15) strictly following `UNITY_UI_DESIGN.md` (Bụng, Tinh thần, Đồng hồ `15:30`, Hạn `17:00`, Ví `450.000₫`, Objective, Crosshair + `[E]`/`[F]` prompt pill, feedback toast).
  - Built & added `Assets/Scenes/Ngo199.unity` to Build Settings; verified Play Mode: `consoleErrors=0`, `consoleWarnings=0`, `[E]` on Bà Ba updated `450.000₫→445.000₫`, `Spirit 70→85`, `15:30→15:45`, objective updated; visually verified Game View lighting + HUD.
  - Updated `TASKS_v0.1.xlsx` (`T05`–`T07` → `Xong`).

## Next Task (Start Here)
- Optional local commit of M1 (`git commit`, no push), then start **M2 (`T08`–`T14`)**:
  - **Core Narrative Engine (`T08`–`T11`):** RFC-4180 multiline CSV parser, `GameState` from `variables_8x.csv` + `F1` debug panel, Condition/Effect evaluator + EditMode unit tests, `DialogueRunner` (`LINE`/`THOUGHT`/`CARD`/`CHOICE`/`JUMP`) passing `D01_BABA`.
  - **Dialogue UI & Notebook (`T12`–`T14`):** `DialogueCanvas` (2004 checkered paper + `1–4` choices), create `objectives_8x.csv`, `QuestLog` + `NotebookCanvas` (`Tab`).

## Key Active Files
- `Assets/Scenes/Ngo199.unity`, `Assets/Scripts/Player/FirstPersonController.cs`, `Assets/Scripts/Interaction/IInteractable.cs`, `Assets/Scripts/Interaction/InteractionRaycaster.cs`, `Assets/Scripts/Core/GameHudState.cs`, `Assets/Scripts/UI/InGameHudController.cs`, `NARRATIVE_DATA_SCHEMA.md`, `UNITY_UI_DESIGN.md`, `TASKS_v0.1.xlsx`

## Blockers / Decisions
- M1 changes not committed yet (offer local commit before M2, never push automatically).
- Per `TASKS_v0.1.xlsx`, M2 core logic (`T08`–`T11`) recommends **Claude Opus High** (cross-reviewed by **Gemini 4 Carbon High**) for zero edge-case bugs in CSV/condition/effect parsing.
