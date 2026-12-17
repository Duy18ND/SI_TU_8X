# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004) (MODE: UNITY)
Updated: 2026-12-17 | Branch/Commit: main (6ea87b0 + docs & M0 Unity 6 verified, uncommitted)
Phase: **M0 DONE (4/4: `T01`–`T04`)** → Ready to start **M1 (`T05`–`T07`: First-Person Controller, `IInteractable`/Raycaster E+F, HUD)**

## Last Completed
- **M0 Verified & Closed (`T01`, `T02`, `T03`, `T04` = Xong):**
  - Connected live Unity Editor `6000.6.3f1` via `unity` CLI (`com.unity.pipeline` 1.1.0, `consoleErrors=0`, `compilationFailed=false`).
  - Generated 6 Vietnamese TMP Dynamic SDF Font Assets (`Assets/Fonts/TMP/`: `BeVietnamPro-Regular/Medium/SemiBold/Bold/Italic SDF` + `PatrickHand-Regular SDF`; Sampling `90`, Padding `9` [10%], `SDFAA`, `1024×1024`, `ClearDynamicDataOnBuild=true`, `Scale=1`), wired Font Weight Table on `BeVietnamPro-Regular SDF`, updated `TMP Settings` (`DefaultFont=BeVietnamPro-Regular SDF`, `EnableRaycastTarget=false`).
  - Built `Assets/Scenes/M0_SmokeTest.unity`, ran Play Mode with `M0NarrativeSmokeCheck`: **5/5 CSV files** (`dialogues_8x`, `variables_8x`, `quests_8x`, `items_8x`, `speakers_8x`) read cleanly; captured Game View verifying Vietnamese diacritics, `₫`, Bold/Italic, and `Patrick Hand`.
  - Updated `TASKS_v0.1.xlsx` (`T01`/`T03`/`T04` → `Xong`).

## Next Task (Start Here)
- Optional local commit of Docs + M0 (`git commit`, no push), then start **M1**:
  - `T05`: First-person movement & look (`WASD` + mouse via New Input System, `CharacterController`, no wall clipping).
  - `T06`: `IInteractable` interface + `InteractionRaycaster` (`E` / `F` keys + `[E]`/`[F]` HUD prompt).
  - `T07`: In-game HUD (`HUD_StaticCanvas` + `HUD_DynamicCanvas`: Ví tiền, Cái Bụng, Tinh Thần, Đồng hồ theo `UNITY_UI_DESIGN.md`).

## Key Active Files
- `UNITY_UI_DESIGN.md`, `GDD.md`, `TASKS_v0.1.xlsx`, `NARRATIVE_DATA_SCHEMA.md`, `Assets/Scenes/M0_SmokeTest.unity`, `Assets/Fonts/TMP/`, `Assets/Scripts/M0NarrativeSmokeCheck.cs`, `Assets/StreamingAssets/Narrative/`

## Blockers / Decisions
- Docs & M0 verified changes not committed yet (ask user before local `git commit`, never push automatically).
- `objectives_8x.csv` (M2 `T13`) and `triggers_8x` (M3) will be created in their respective milestones.
- `.claude/agents/unity-code-reviewer.md` and `unity-qa-engineer.md` still set to `model: haiku` (awaiting user approval to upgrade to `sonnet`).
