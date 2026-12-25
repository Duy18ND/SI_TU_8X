# Đợt 1 chạy song song: 3 prompt dán cho 3 AI

Bảng chia việc và luật chung nằm ở `PROGRESS.md`. Mỗi prompt dùng cho một phiên mới, trong worktree riêng.

## Chuẩn bị (chạy một lần ở thư mục repo)

Trước hết gộp nhánh chứa file này vào `main`, để cả 3 worktree đều có bản kế hoạch mới.

```bash
git worktree add ../SI_TU_8X-tests -b test/t26-cases main
git worktree add ../SI_TU_8X-art -b art/t28-t29 main
git switch -c feat/t25-menu main
```

Luồng A dùng thư mục repo chính, vì Unity Editor đang mở ở đó.

---

## Prompt A: T25 menu (Gemini 4 Neon High + Unity MCP)

```text
Làm T25: MenuCanvas cho game Unity 6 "Sĩ Tử 8X". Nhánh: feat/t25-menu.

ĐỌC: UNITY_UI_DESIGN.md §2, §3, §4, §5.6; Assets/Scripts/Core/GameStateHost.cs;
Assets/Scripts/Player/FirstPersonController.cs; trong Assets/Scripts/UI/:
NotebookUIController.cs, InspectCanvasController.cs, OpeningCanvasController.cs,
DemoEndingUIController.cs.
KHÔNG mở Assets/Scenes/Ngo199.unity dạng text (811 KB). Sửa scene qua Unity MCP hoặc script Editor.

CHỈ SỬA: Ngo199.unity, Assets/Scripts/UI/, Assets/Scripts/Player/, Assets/Scripts/Core/GameStateHost.cs
(chỉ khi cần cho reset/khởi động), PROGRESS.md, TASKS_v0.1.xlsx. Không sửa CSV và Assets/Tests/.

LÀM:
1. MainAndPauseMenuController.cs + MenuCanvas, Sorting Order 80 (scene đã có canvas ở 60 và 65).
2. Main Menu: "Chơi mới", "Thoát". Mở màn D00_OPENING chỉ chạy sau khi bấm "Chơi mới".
3. Pause: "Tiếp tục", "Chơi lại từ đầu", "Thoát game"; Time.timeScale = 0 khi mở, trả về 1 khi đóng.
   "Chơi lại từ đầu" dùng GameStateHost.ResetForNewGame.
4. Thẻ kết demo: nút thứ hai theo §5.6 là "Về màn hình chính", nay mở Main Menu.
5. Esc: hiện Sổ Tay, InspectCanvas, Opening và FirstPersonController cùng nghe phím này.
   Một lần bấm chỉ được làm MỘT việc: đóng màn đang mở hoặc bỏ qua mở màn trước;
   chỉ mở Pause khi không có màn nào đang mở. Đang Pause thì Esc = Tiếp tục.
   FirstPersonController không tự bật/tắt chuột bằng Esc nữa.
6. Khi menu mở: khóa di chuyển, tương tác, Tab, phím chọn thoại 1-6; hiện con trỏ.
   Đóng menu phải trả lại đúng trạng thái trước đó, kể cả khi đang giữa hội thoại.

XONG KHI: toàn bộ EditMode test đạt; Play Mode không lỗi Console; đã thử Esc trong từng trường hợp:
đi lại, đang thoại, Sổ Tay, soi đồ, mở màn, thẻ kết, Main Menu; "Chơi lại" trả ví, cờ, vật thể về ban đầu.
Báo rõ mục nào chưa thử được. Không tự gộp vào main.
```

---

## Prompt B: T26 kiểm 6 ca (Claude Sonnet)

```text
Viết test EditMode cho 6 ca kiểm của game Unity 6 "Sĩ Tử 8X". Nhánh: test/t26-cases.

ĐỌC: NARRATIVE_PRODUCTION_ROADMAP.md §5.1; QUEST_DESIGN.md §2;
Assets/Tests/EditMode/Act1FlowTests.cs và Act2AndMemeFlowTests.cs (mẫu cách viết).
dialogues_8x.csv và triggers_8x.csv: chỉ grep theo scene_id cần dùng.
KHÔNG đọc Ngo199.unity và DIALOGUE_DESIGN.md.

CHỈ TẠO: Assets/Tests/EditMode/RoadmapCasesTests.cs (và file .meta do Unity sinh ra).
KHÔNG sửa code game, CSV, scene, PROGRESS.md, TASKS_v0.1.xlsx.

LÀM: mỗi ca trong §5.1 một test, chạy trên dữ liệu CSV thật, đi trọn đường chơi của ca đó.
Kiểm giá trị cụ thể (tiền, giờ, cờ, line_id), không chỉ kiểm "không lỗi".
Hai file test cũ đã phủ một phần: đừng chép lại nguyên test, hãy phủ phần đường chơi còn thiếu.
Nếu test lộ ra lỗi game: giữ nguyên test đang đỏ, KHÔNG sửa code hay nới điều kiện cho qua.

XONG KHI: báo bảng 6 ca gồm đạt / không đạt / chưa chạy, kèm nguyên nhân từng ca không đạt.
Nếu không có Unity để chạy, ghi rõ "chưa chạy". Phần chỉ thấy được trong Play Mode
(vật chặn cổng, câu nhắc trên HUD) ghi thành danh sách kiểm tay. Không tự gộp vào main.
```

---

## Prompt C: T29 tranh mở màn + T28 texture chữ (Gemini Image + Dev)

```text
Làm hình cho game "Sĩ Tử 8X" (Hà Nội, tháng 6/2004). Nhánh: art/t28-t29.

ĐỌC: UNITY_UI_DESIGN.md §2 và §5.3; các dòng D00_OPENING trong dialogues_8x.csv;
NARRATIVE_PRODUCTION_ROADMAP.md §6; CHARACTER_BIBLE.md (chỉ phần Tùng, Bố, Mẹ, Ông Bảy).
CHỈ TẠO file trong Assets/Art/. Không sửa scene, code, CSV, PROGRESS.md, TASKS_v0.1.xlsx.

T29 - 7 tranh 16:9, 1920x1080, PNG, Assets/Art/Opening/opening_01.png ... opening_07.png.
Phác bút chì, tô màu ấm, nắng vàng, bụi. Không có chữ trong tranh. Nhân vật giống nhau ở mọi khung.
Làm khung 1 trước, chờ Dev duyệt nét vẽ và nhân vật rồi mới làm 6 khung sau.
 1. Nhà ở quê buổi tối, đèn sợi đốt, Ông Bảy đọc khoe lá thư của Tí.
 2. Gian bếp, mẹ vặn chặt nắp lọ muối vừng.
 3. Bến xe Mỹ Đình, nắng gắt, bụi, hai bố con vừa tới.
 4. Loa bến xe báo áp thấp, bố lo lắng.
 5. Bố đưa Tùng tiền và tờ giấy địa chỉ.
 6. Bố dặn Tùng tối Chủ nhật gọi điện về.
 7. Tùng ôm chiếu mới, xe ôm chở bố vòng qua trước mặt.

T28 - 11 texture chữ, là các dòng "v0.1" ở bảng roadmap §6, lưu Assets/Art/TextProps/.
Lấy nguyên văn chữ từ dialogues_8x.csv theo line_id trong bảng, không tự viết lại.
Chữ viết tay (bố, mẹ, Tí, Bà Ba): Dev viết thật rồi chụp, không dùng font, không dùng AI sinh chữ.
Biển và tờ rơi chữ in: làm bằng Canva hoặc Figma, không để AI sinh ảnh vẽ chữ tiếng Việt.

XONG KHI: đủ file đúng tên, chữ Việt đúng dấu và đọc được. Ghi nguồn từng hình vào Assets/Art/SOURCES.md.
Mở Unity một lần để sinh .meta rồi commit cùng ảnh (ảnh qua Git LFS). Không tự gộp vào main.
```

---

## Gộp đợt 1

1. Gộp `test/t26-cases` và `art/t28-t29` trước, `feat/t25-menu` sau cùng.
2. Chạy lại toàn bộ EditMode test và một lượt Play Mode từ Main Menu tới thẻ kết.
3. Luồng A cập nhật `PROGRESS.md` và `TASKS_v0.1.xlsx`, rồi mới bắt đầu đợt 2.
