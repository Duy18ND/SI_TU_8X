# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004)
- **Mode / Stack:** `UNITY` · `Unity 6 (6000.6.3f1), URP 3D, C#, uGUI + TextMeshPro, New Input System`
- **Updated:** `2026-12-17 19:42` · **Branch/Commit:** `main` (`24/34` WBS tasks done; `24/25` M0–M3 done)
- **Last Agent:** `Gemini Antigravity (Gemini 4 Carbon High)`
- **Handoff Mode:** `parallel` (tối đa 3 luồng, xem *Kế hoạch chạy song song*)

## Active Workers & File Locks
| Agent / Model | Branch / Worktree | Owned Scope (Files/Dirs) | Task | Status |
| :--- | :--- | :--- | :--- | :--- |
| Gemini 4 Neon High + Unity | `feat/t25-menu` | `Ngo199.unity`, `Scripts/UI/`, `Scripts/Player/`, `GameStateHost.cs`, `PROGRESS.md`, `TASKS_v0.1.xlsx` | A: `T25` | Chưa bắt đầu |
| Claude Sonnet | `test/t26-cases` | `Assets/Tests/EditMode/RoadmapCasesTests.cs` (mới) | B: `T26` | Chưa bắt đầu |
| Gemini Image + Dev | `art/t28-t29` | `Assets/Art/` (mới) | C: `T28`, `T29` | Chưa bắt đầu |

## Kế hoạch chạy song song
Prompt đợt 1: `docs/plans/2026-12-25-parallel-wave1-prompts.md`

| Đợt | Luồng A (giữ scene) | Chạy song song |
| :--- | :--- | :--- |
| 1 | `T25` menu | `T26` test 6 ca · `T28`–`T29` hình |
| 2 | Viết phần đổi ảnh cho Opening/Inspect, gắn hình, sửa lỗi từ `T26` | Sonnet review `T25` · Gemini Medium tìm âm thanh CC0 (`T33`) · làm thử 1 mô hình Bà Ba (`T30`) |
| 3 | Sửa chỗ người chơi bị kẹt | Dev cho 2 người chơi thử (`T27`) |
| 4 | Gắn mô hình, âm thanh, ánh sáng (`T32`) | 5 mô hình còn lại (`T30`) · đồ vật (`T31`) |
| 5 | Xuất `.exe` (`T34`) | — |

**Luật:** (1) Mỗi luồng một nhánh + worktree riêng. (2) Chỉ luồng A sửa scene, `PROGRESS.md`, `TASKS_v0.1.xlsx`; luồng khác báo kết quả trong commit. (3) Gộp B và C trước, A sau cùng, rồi chạy lại toàn bộ test. (4) Không đọc `Ngo199.unity` dạng text hay cả `DIALOGUE_DESIGN.md`; mỗi task một phiên mới.

## Tasks & Progress
- [x] **M0 (`T01`–`T04`), M1 (`T05`–`T07`), M2 (`T08`–`T15`)** — Core CSV, GameState, DialogueRunner, QuestLog, Sổ Tay, Quán Cô Tư (`15/15 xong`)
- [x] **M3.1 (`T16`–`T18`)** — Greybox 4 khu `Ngo199.unity`, `triggers_8x.csv`, `OpeningCanvas` 7 khung (`79/79` EditMode, commit `cfd03ce`)
- [x] **M3.2 (`T19`–`T20`)** — `InspectCanvas` (`Order 40`), Balo đầu ngõ, link `[Soi]` Sổ Tay, cổng chặn & sự kiện phụ Hồi 1 (`82/82` EditMode, commit `aad5e34`)
- [x] **Tiểu phẩm Meme Tình Huống Bất Ngờ (5 skits)** — `DynamicEncounterDirector` (4 khung cửa sổ + khóa khoảng cách `>= 6.2m` + ngắt khi mở lọ muối vừng), *Huấn Hoa Tử & Trường Con, Chiến thần Review, Idol Múa Quạt Live, Chủ tịch tuổi 18, Pháp sư Wibu 402*, HUD toast & mục `KÝ SỰ MEME ĐÃ GẶP` Sổ Tay
- [x] **M3.3 (`T21`–`T24`)** — Hồi 2 trọn vẹn: Bẫy cọc 50k, soi 5 lỗi Phòng 405, mặc cả 280k/300k, dọn 8 rác + gián `RoachFleeBehaviour` 3 lượt + 3 di vật + 3 đồ dùng Phòng 404, Đêm đầu & `DemoEndingCanvas` (`Order 65`, `Chơi lại` reset sạch; **`85/85` EditMode + 6 ảnh Play Mode QA, `0` lỗi/`0` cảnh báo**)
- [ ] **M3.4 (`T25`)** — `MenuCanvas` (`Order 80`: Main Menu `Chơi mới` / `Thoát` + Pause Menu `Esc` `Tiếp tục` / `Chơi lại` / `Thoát`, khóa thời gian & chuột chuẩn `UNITY_UI_DESIGN.md` §5.6), khép trọn **M3 (`25/25`)** *(model fit: `Gemini 4 Neon High`)*
- [ ] **M4a (`T26`–`T27`) & M4b (`T28`–`T34`)** — 6 ca kiểm roadmap 5.1, playtest khối trắng, 11 texture chữ + 7 tranh mở màn, ánh sáng/âm thanh CC0 & xuất bản build `.exe` *(model fit: `Gemini 4 Neon High` + `Claude Sonnet` cross-review)*

## Last Completed & Verification
- Completed **Dynamic Meme Encounters (5 skits)** + **M3.3 (`T21`–`T24`)**: `DynamicEncounterDirector.cs`, `RoachFleeBehaviour.cs`, `DemoEndingUIController.cs`, `NarrativeEventRouter.cs` (`NIGHT`, `END_DEMO_OR_CONTINUE`), `GameStateHost.OnWorldReset`, `TriggerTable.cs` pair-once sync, `Act2AndMemeFlowTests.cs`; **`85/85` EditMode tests PASSED (`0` failed)**, **6-step Play Mode E2E PASSED (`0` Console errors, `0` warnings)**, 6 Game View QA screenshots (`Screenshots/m33_01..06_*.png`), marked `T21`–`T24` = `Xong` in `TASKS_v0.1.xlsx` (`24/34` tổng, `9/10` M3).

## Next Task (Start Here)
- **Đợt 1:** chạy cùng lúc 3 luồng A, B, C ở bảng trên.
- **M3.4 (`T25`)**: Dựng `MenuCanvas` (`Sorting Order 80`) và `MainAndPauseMenuController.cs` trong `Assets/Scripts/UI/` + gắn vào `Assets/Scenes/Ngo199.unity` theo `UNITY_UI_DESIGN.md` §5.6 (Main Menu mở đầu + Pause `Esc` không xung đột với `Esc` đóng Sổ Tay / Inspect / Bỏ qua Opening).

## Blockers / Decisions
- Không có blocker kỹ thuật. Chỉ còn **1 task duy nhất (`T25`)** là hoàn tất 100% Milestone **M3** (`T16`–`T25`).
