# GDD v0.1 — Sĩ Tử 8X: America Đình

> Phiên bản 1.1 · 18/12/2026 · Phạm vi: **demo v0.1**. Chờ duyệt trước khi sang Gate 3.
> Tài liệu này chỉ chốt *làm gì*. Nội dung và số liệu nằm ở các tài liệu nguồn, không chép lại.

| Cần gì | Đọc ở |
|---|---|
| Truyện | `STORY_BIBLE.md`, `CHARACTER_BIBLE.md` |
| Số liệu, quest | `QUEST_DESIGN.md` |
| Thoại | `dialogues_8x.csv` (nguồn chính) |
| Tên biến, cú pháp, luật chạy thoại | `NARRATIVE_DATA_SCHEMA.md` |
| Việc cần làm | `TASKS_v0.1.xlsx` |

`GAME_CONCEPT_BRIEF_FOR_CLAUDE.md` là bản ý tưởng cũ, chỉ để tham khảo.

## 1. Tổng quan
- **Thể loại:** phiêu lưu kể chuyện góc nhìn thứ nhất, hài đời thường, sinh tồn nhẹ.
- **Bối cảnh:** Hà Nội, tháng 6/2004, Ngõ 199.
- **Nền tảng:** Windows (`.exe`), Unity 6, URP 3D, New Input System, uGUI + TextMeshPro.
- **Thời lượng mục tiêu:** demo 15–20 phút; bản đầy đủ 30–40 phút một lượt (ước tính, chưa đo).
- **Kết demo:** thẻ "Còn 6 ngày. Còn một cuộc gọi."

## 2. Trụ cột
1. **Cười trước, thương sau.**
2. **Đồng nghìn có trọng lượng:** mỗi lựa chọn đổi tiền, chỉ số, quan hệ hoặc thoại sau.
3. **Một cơ chế, nhiều cảnh:** đi, bấm E, soi F, chọn câu.
4. **Không có Game Over.**

## 3. Phạm vi v0.1

**Có:** mở màn 7 khung tranh tĩnh · Hồi 1 (Bà Ba, cột điện, Cô Tư, drama, bốt V-NÉT, tiệm đóng cửa) · Hồi 2 (bẫy giữ chỗ, soi 3 lỗi bắt buộc + 2 tùy chọn, mặc cả, dọn 8 món, 3 di vật, đêm đầu) · HUD ví / bụng / tinh thần / đồng hồ · đồng hồ chạy 1:5 có trần giờ, nắng và đèn đường theo giờ · đói thì đi chậm, ngất, gục (không Game Over) · xe đạp quẹt khi chạy cắt đầu xe · Sổ Tay dạng chữ · menu tối giản (Chơi mới, Thoát, Tạm dừng).

**Không có:** lưu game · lồng tiếng · trang Album meme (thông báo meme cũng bỏ, bộ chạy đọc `album+=` rồi lờ đi) · mini-game · cầm đồ · mọi thứ từ Thứ Ba trở đi.

## 4. Vòng chơi
Nhận mục tiêu trong Sổ Tay → đi tới → bấm E hoặc soi F → đọc thoại, chọn câu → tiền, chỉ số, cờ thay đổi → mở mục tiêu tiếp.

Trình tự: Mở màn → nhặt balo, đọc giấy → Bà Ba → xé tờ rơi → vào xóm trọ → soi phòng → mặc cả → dọn phòng → nước sôi, mì, lọ muối vừng → ngủ.

**Cổng chặn:**
- Vào xóm trọ: `heard_tien404 && took_flyer_room`.
- Đi ngủ: đã nhặt quạt (`item_fan`), đã xem lá thư (`read_letter`), đã ăn mì và mở lọ.

**Hạn 17:00:** bắt đầu 15:30. Giờ trôi theo sự kiện và theo bước chân (1 phút thật = 5 phút game, dừng khi thoại hoặc mở menu). Đi lạc Nhổn rồi còn ăn cơm, hoặc la cà lâu, thì quá giờ. Trần giờ từng đoạn ở `QUEST_DESIGN.md` mục 2.2.

## 5. Điều khiển
| Phím | Việc |
|---|---|
| `WASD` + chuột | Đi, nhìn |
| `E` / chuột trái | Tương tác, qua thoại |
| `F` | Soi |
| `Tab` | Sổ Tay |
| `1`–`4` / chuột | Chọn câu |
| `Esc` | Tạm dừng |

## 6. Kiến trúc kỹ thuật

**Một Scene `Ngo199`** chứa cả đầu ngõ và xóm trọ, đi bộ qua lại. Không cần chuyển trạng thái giữa các Scene. Màn mở đầu là một Canvas phủ trên cùng Scene.

| Module | Việc |
|---|---|
| `GameState` | Đọc `variables_8x.csv`; giữ số, cờ, balo; phát sự kiện khi đổi |
| `IInteractable` + `InteractionRaycaster` | Một đường E/F cho mọi vật |
| `DialogueRunner` | Đọc CSV, chạy đúng luật ở schema mục 3.3, điều kiện mục 6, hiệu ứng mục 7 |
| `TriggerTable` | Đọc `triggers_8x.csv` (tạo ở M3): vật nào gọi cảnh nào |
| `QuestLog` | Đọc `quests_8x.csv`, `objectives_8x.csv` (tạo ở M2); hiện Sổ Tay và 1–2 dòng HUD |

- `GameState` là lớp C# thường, không ghi thẳng vào `ScriptableObject` lúc chạy.
- Dữ liệu đặt ở `Assets/StreamingAssets/Narrative/`.
- Bộ chạy thoại phải gặp được ô nhiều dòng và ô có ngoặc kép trong CSV.
- Quest con (`parent_id`) tự mở khi quest cha mở.
- Sự kiện cần viết cho v0.1: `NIGHT`, `END_DEMO_OR_CONTINUE`.

## 7. Nội dung cần làm

| Loại | Số lượng |
|---|---|
| Thoại | 181 dòng CSV (đã viết) |
| Không gian | Ngõ khoảng 30m, xóm trọ, phòng 404 và 405 |
| Nhân vật 3D | 6: Bà Ba, Cô Tư, Bà Sáu, Tuấn, Linh, Hải |
| Tranh mở màn | 7 |
| Texture chữ | 11 (`NARRATIVE_PRODUCTION_ROADMAP.md` mục 6) |
| Món rác | 8 |

**Hình:** low-poly kiểu PSX, nắng vàng, sương bụi. Chi tiết chốt ở Gate 3 (`UNITY_UI_DESIGN.md`).
**Âm thanh:** ve, còi xe, quạt cóc, cassette, tiếng bíp chữ. Chỉ CC0 hoặc tự thu, không dùng nhạc có bản quyền.
**Giấy phép:** mọi asset ghi Nguồn, Giấy phép, Credit vào sheet `Assets`.

## 8. Tiêu chí xong v0.1
1. Chơi từ mở màn đến thẻ cuối không kẹt.
2. Qua đủ 6 ca kiểm ở `NARRATIVE_PRODUCTION_ROADMAP.md` mục 5.1.
3. Chữ Việt hiện đúng dấu.
4. `.exe` chạy trên máy khác; 2 người chơi thử không phải hỏi "giờ làm gì".

## 9. Rủi ro
| Rủi ro | Cách xử lý |
|---|---|
| Lần đầu làm 3D, phần hình trễ | Khối trắng chơi trọn trước (M3), rồi mới làm hình; cắt theo roadmap mục 4 |
| Bộ chạy thoại chậm xong | Thử bằng riêng cảnh `D01_BABA` trước |
| Demo ít áp lực tiền (còn khoảng 150–220k) | Chấp nhận; không quảng bá nợ và cầm đồ cho demo |

## 10. Để lại cho v0.2
Tối Thứ Năm, `D03_BREAKER` phải dùng gói mì trong balo trước khi trừ 1.500đ. Hiện quán Cô Tư bán gói mì mang về nhưng gói đó không được dùng, nên lựa chọn này đang bị khóa bằng `day>=4`.
