# PROGRESS — Sĩ Tử 8x: America Đình (hè 2004)
- **Mode / Stack:** `UNITY` · `Unity 6 (6000.6.3f1), URP 3D, C#, uGUI + TextMeshPro, New Input System`
- **Updated:** `2026-12-19 11:50` · **Branch/Commit:** `feat/tm1-tm9-nghia-tan` *(đã commit hết, chưa push; backup scene tại `Quarantine_Raw/Backups/Ngo199_PreTM2.unity`)* · **WBS `29/34` xong · Đợt bản tạm `9/9` xong (chờ Dev chơi thử)**
- **Last Agent:** `Claude Code (Claude Opus High)`
- **Handoff Mode:** `sequential` · **Next Agent:** `Claude Code (Claude Opus High)` *(Gemini hết token 19/12; review TM8/TM9 ở chat mới)*

## Active Workers & File Locks
| Agent / Model | Branch / Worktree | Owned Scope (Files/Dirs) | Task | Status |
| :--- | :--- | :--- | :--- | :--- |
| *(none — free to claim)* | | | | |

## Tasks & Progress
- [x] **M0 (`T01`–`T04`), M1 (`T05`–`T07`), M2 (`T08`–`T15`), M3 (`T16`–`T25`)** — Core CSV, Thoại, Sổ Tay, Hồi 1–2, 6 Meme 2004, Ngõ 199 `60m`, `MenuCanvas` (`25/25 xong`)
- [x] **M4a — `T26`** — Đạt cả **6/6 ca kiểm roadmap §5.1** (`Roadmap51VerificationTests.cs`), sửa ánh sáng đêm `AmbientMode.Trilight` (`DynamicEncounterDirector.cs`), xác minh dây cổng Ca 5 & 18 bindings `MenuCanvas` (`T26SceneAndMenuVerifier.cs`) — **`94/94` EditMode PASSED, `0` lỗi/`0` cảnh báo**
- [x] **M4a — `T27`** — Chơi thử khối trắng (`customer-persona-simulator` song song 2 luồng Visual/UX + Narrative/Sequence) & vá trọn bộ P0/P1: chặn soft-lock 0 lựa chọn ở Bà Ba (`D01_BABA_004b`) & ăn quá no ở Cô Tư (`hunger<95`), nhận cả `E`/`F` Phòng 405, tách `[Esc]` Pause khỏi Skip Mở Màn (`[Giữ Space]`), ẩn HUD khi mở Sổ Tay/Soi giấy (hết đè cắt `17:00`), thêm rào cổng nhìn thấy ở `Blocker_XomTroGate`, thêm thanh phím tắt đáy HUD + backplate chữ Inspect, dọn biển 3D spoil/lệch 2004 + chống lật chữ mặt sau (`SignBackPlaque`), dạt NPC khỏi lối đi & cửa 404 (`>=3.4m`), 2004-hóa thoại còn sót — **`96/96` EditMode PASSED, `T26/T27` verifier PASS, `0` lỗi/`0` cảnh báo**
- [x] **M4a — `T28` & `T29`** — Tạo & gắn đủ **11 texture chữ Việt 2004** (`Assets/Art/Textures2004/`) và **7 tranh mở màn 16:9** (`Assets/Art/Opening/` — `Nano Banana`) — **`T28T29Verify` PASS, `96/96` EditMode PASSED**
- [x] **Living Hanoi 2004 Map v2 (`130m × 120m`) + Khu Tập Thể 1980s–2004 + Giao Thông Xe Đạp & Xích Lô + 8 Góc Trò Chơi Trẻ Con / Sinh Viên 2004** — Bỏ toàn bộ xe máy/ô tô đại trà, chuẩn hóa đúng đời sống Hà Nội xưa: giao thông hàng ngày gồm **Xe đạp đạp chân** (Thống Nhất, Hòa Bình, Mini Nhật đèo bạn ngồi vắt chân gác-ba-ga, chuông *"Kính coong!"*), **Xích lô Hà Nội 3 bánh mui bạt** chở khách, dàn 4 xe đạp xếp ngay ngắn trong nhà xe Khu Tập Thể + 1 xe xích lô đỗ chờ khách đầu ngõ, **1 xe buýt Mỹ Đình** và **duy nhất 1 công tử đại gia phóng xe tay ga `@` trắng bóng** vòng rộng hiếm hoi ngoài mặt phố; kết hợp Khu Tập Thể 3 tầng `Chuồng Cọp` + **8 góc sinh hoạt khối vuông (`MeshySlot_*`)** (Sạp truyện `500đ`, Nét cỏ CRT & PS1 `2.000đ/h`, Đá cầu chinh, Lò cò + Ô ăn quan/Bắn bi ve, Trốn tìm gốc bàng, Cầu lông sân tập thể, Đàn Guitar bậc tam cấp, Xích lô đỗ đầu ngõ) — **Play Mode `0` lỗi/`0` cảnh báo, `T26Verify` PASS, `96/96` EditMode PASSED**
- [x] **ĐỢT BẢN TẠM (Dev chốt 18/12/2026, chi tiết ý: `STORY_IDEAS.md` — `9/9` xong)**
  - [x] `TM1` Chốt ý, viết `MODEL_PROMPTS.md`, sửa lỗi lộ truyện cuối demo và đổi tên gợi người/thương hiệu thật trong CSV + code (Claude)
  - [x] `TM2` Dọn sạch chữ cũ còn serialize trong scene (`Anh Cả Đạo Lý`, `Đàn Em`, `Chiến Thần Review`, truyện/nhạc nhại, `"ngoài phố"`), vẽ lại `tex_sign_truyentranh.png` & `tex_sign_netco_ps1.png`, đổi tên `PhoNghiaTan_*` / `BusStop_NghiaTan2004`, thêm câu nối Nghĩa Tân `D01_INTRO_000` vào cả 2 bản CSV (`483` dòng)
  - [x] `TM3` Thu nhỏ Phòng 404 còn **`3,5 × 4,5m`, trần `2,6m`** + bóng `40W` treo thấp, cửa sổ song sắt cách tường gạch ẩm **`0,66m` (`< 1m`)**, lối đi thoáng `1,5m` (`≥ 0,9m`), xếp lại đủ 8 món rác + 3 di vật + quạt/bếp/10k/giường/bàn/mì/lọ muối vừng + `RoachFleeBehaviour` (`17/17` 3D `Physics.Raycast` PASS)
  - [x] `TM4` Ngõ ngột ngạt: tầng 2–3 đua nhô + mái bạt/tôn + dây điện đan chéo + sào phơi che trời (`D1`), cuối ngõ (`z = 60–85`) thu hẹp còn **`4,6m`** (`D3`), thêm **3 ngách giả tối sâu `4,2–4,6m`** bị chặn bởi chum sành/rào sắt/thanh tre (`D4`), dời đồng bộ V-NÉT (dựng vỏ bốt kính mờ + máy thẻ), Chú Tám, đèn đường Sodium vàng cam ban đêm & tuyến xe đạp/NPC không kẹt
  - [x] `TM5` Thu sân Khu Tập Thể còn ngang **`15m`** (`x = -7,5..+7,5`), dựng **dãy phòng trọ cấp 4 mái fibro-xi-măng thấp `2,65m`** (P.401/405 Tây, P.403/404 Đông) nép dưới chân khối tập thể 3 tầng `Chuồng Cọp`; giữ mọi NPC/sinh hoạt sân cách cửa 404 `≥ 5,8m` (`≥ 3,4m`)
  - [x] `TM6` Tạo dáng riêng cho đủ **14 nhân vật** theo `MODEL_PROMPTS.md` §2–3 (khác chiều cao `1,50m..1,74m`, tạng gầy/đậm/bụng phệ, màu áo & đạo cụ nhận diện: quạt nan, chùm chìa khóa, muôi canh, kẹp tóc đỏ, vest rộng 3 cỡ + cà vạt lệch, dép lệch màu, kính/máy ảnh, băng trán…), tạo thêm **Tí (`1,66m`)** & **Chú Tám (`1,63m`)**, giữ nguyên node `Visual_*`/`MeshySlot_*`, và **ẩn Múa Quạt khỏi demo**
  - [x] `TM7` Dựng scene riêng `Assets/Scenes/LoThayChin_Temp.unity` (lò mái tôn, 12 bàn ghế băng dài, 3 quạt trần, bảng đen, loa phóng thanh sắt, Tí gục bàn đầu, ghế băng trưa — không đưa vào Build Settings) + **ruột tiệm cầm đồ Chú Tám** (song sắt, quầy kính, bàn tính gỗ, kệ đài/quạt, xe đạp Hòa Bình của Tí đeo thẻ đỏ) + chụp đủ bộ 10 ảnh **`Screenshots/temp_01..10_*.png`** → **⏸ DỪNG chờ Dev xem & duyệt**
  - [x] `TM8` Đồng hồ 1:5 + trần giờ theo hồi (`StoryClock.cs`), nắng/sương/đèn đường theo giờ (`DaylightCurve.cs`, `DaylightPainter.cs`), đói `<25` đi chậm 30%, xe quẹt khi chạy cắt đầu xe (`StreetTrafficDirector.cs`), Anh 402 chỉ xuất hiện Thứ Năm từ 18:45 (Claude)
  - [x] `TM9` Luật kết mới 4 → 1 → 3 → 2, `D04_TI_CALL`, nhánh `father_loan_admitted`, `EVT_FAINT` / `EVT_COLLAPSE` / `EVT_CONGTU`, phiếu cuối tuần không điểm tổng (`WeekReport.cs`), ngõ theo giờ, giờ thời sự; cập nhật 5 tài liệu thiết kế, đồng bộ bảng thoại `DIALOGUE_DESIGN.md` với CSV (Claude)
- [ ] **M4b — `T30` & `T31` (model chi tiết)** — ⏸ **TẠM DỪNG** tới khi Dev duyệt bản tạm và có Meshy Pro. Prompt đã sẵn ở `MODEL_PROMPTS.md`; 6 ảnh T-pose ở `Quarantine_Raw/Refs/T30_Characters/`.
- [ ] **M4b — `T32`–`T34`** — Ánh sáng/Fog 60fps (`T32`), Âm thanh CC0 (`T33`), Xuất `.exe` (`T34`)

## Last Completed & Verification
- **`TM8` + `TM9` (Claude Opus High, 18/12):** không sửa scene nào; `DayCycleDirector` tự gắn vào `GameStateHost` lúc chạy. CSV `518` dòng, `70` biến. Bản cũ của 26 file đã sửa: `Quarantine_Raw/Backups/PreTM8/`.
- **Kiểm chứng:** `134/134` EditMode PASSED trong Editor thật, console `0` lỗi/`0` cảnh báo. Trên bản sao dự án: `T26SceneAndMenuVerifier` PASS; chạy Play Mode tự động (đồng hồ, dừng khi thoại/tạm dừng/menu, đói, ngất, gục, 10 xe × đi bộ/chạy/đứng/chạy dọc, phiếu tuần). Ảnh: `Screenshots/tm8_nang_theo_gio.png`, `tm8_xe_quet.png`.
- **Tự soát lại `TM8`/`TM9` (Claude, 19/12):** sửa 2 lỗi: sang ngày mới ánh sáng không còn tua ngược (`DaylightCurve.Follow`); sau khi mở lọ muối vừng đêm đầu thì xe không quẹt nữa (`SurvivalRules.IsClosingBeat`). `136/136` EditMode PASSED trên bản sao dự án (Editor thật đang ở Play Mode nên chưa chạy lại ở đó).
- **Chưa kiểm:** chưa có người chơi thử. Bản sao điều khiển nhân vật bằng script, không qua bàn phím. Hồi 3, Hồi 4 và 4 kết **chưa chơi tới được trong game** (hết Thứ Hai là màn kết demo, `LoThayChin_Temp` chưa nối), nên phần đó chỉ kiểm bằng test chạy thoại trên CSV thật.
- **`TM2`–`TM7` (Gemini Carbon, 18/12):** builder `TempMapNghiaTanBuilder.cs`, `TempCharacterAndPropStyler.cs`; ảnh `Screenshots/temp_01..10_*.png`.

## Next Task (Start Here)
1. **Dev chơi thử** `Assets/Scenes/Ngo199.unity` từ đầu tới hết đêm đầu. Để ý: mốc 17:00 có quá gắt khi đồng hồ chạy 1:5 không; duyệt luôn bản tạm `TM2`–`TM7`.
2. **Review độc lập (`Claude Code · Claude Opus High`, mở chat mới vì Gemini hết token), chỉ đọc:** `Assets/Scripts/Core/DayCycleDirector.cs`, `Assets/Scripts/Narrative/{StoryClock,SurvivalRules,DaylightCurve,WeekReport}.cs`, `Assets/Scripts/Interaction/DynamicEncounterDirector.cs`, `Assets/Scripts/LivingWorld/StreetTrafficDirector.cs`. Ca cần soi: trần giờ khi đổi quest giữa chừng; ngất ngay sát cảnh thoại khác; chơi lại từ đầu sau khi trời tối. Kiểm: `unity command test run --mode editor` phải ra `136` PASSED.
3. Sau khi Dev duyệt: `T32`–`T34`. `T30`, `T31` vẫn chờ Meshy Pro.

## Blockers / Decisions
- **Dev đã chốt hết 18/12/2026:** A, B, D, E, F trong `STORY_IDEAS.md` (`[x]` = đã duyệt, chưa chắc đã làm). Không chết, không Game Over; không thêm thanh thể lực; 3 ngày chơi + 4 ngày xé lịch; phiếu cuối tuần không chấm điểm tổng.
- **B4:** câu mắng khi bị xe quẹt hiện ở thanh thông báo thay vì thẻ toàn màn hình, để còn thấy cú ngã.
- **Meshy:** chờ Dev có gói Pro. Không tiêu credit khi chưa được đồng ý số lượng.
- **Cần Dev:** mở Unity và bật MCP để Carbon dựng và chụp ảnh.
