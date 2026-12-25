# CẦN BỔ SUNG — Sĩ Tử 8X

Cập nhật 25/12/2026, nhánh `claude/hoi3-4-data-fixes`. Đây là những thứ code không tự làm được. Việc cần chơi thử nằm ở `CAN_KIEM_TRA_TRONG_GAME.md`.

| # | Phần thiếu | Số lượng | Thiếu thì sao | Ai làm |
|---|---|---|---|---|
| 1 | Ảnh tham chiếu 2D | 8 | Chưa dựng được 3D cho các món đó | Gemini |
| 2 | Model 3D | 20 người, 28 đồ vật | Game chạy được, dùng khối tạm | Meshy Pro |
| 3 | Giọng đọc | 50 câu | Game chạy được, có tiếng gõ chữ thay giọng | Người thu |
| 4 | Kiểm chứng chi tiết 2004 | 5 | Có thể sai sự thật | Dev |
| 5 | Quyết định của Dev | 4 | Chặn việc dựng 3D và phát hành | Dev |
| 6 | Sao lưu ảnh | 43 ảnh | Hỏng máy là mất hết | Dev, **làm ngay** |

## 1. Ảnh tham chiếu 2D (còn 8)

Prompt có sẵn trong `MODEL_PROMPTS.md`. Nền trắng, thấy trọn vật, không chữ, không logo.

- [ ] `char_ti_expr_relieved.png`: Tí cười nhẹ nhõm qua nước mắt (§3, "Ba nét mặt của Tí"). Lưu vào `Quarantine_Raw/Refs/T30_Characters_Batch2/`.

Bảy đồ vật Hồi 3–4 (§7), lưu vào `Quarantine_Raw/Refs/T31_Props_Act34/`:

- [ ] `prop_ghebang_ref.png`: ghế băng và bàn lò
- [ ] `prop_loa_ref.png`: loa sắt
- [ ] `prop_quattran_ref.png`: quạt trần
- [ ] `prop_camdo_ref.png`: quầy cầm đồ Chú Tám
- [ ] `prop_caudao_ref.png`: cầu dao
- [ ] `prop_mamcom_ref.png`: mâm cơm (Kết 1)
- [ ] `prop_thapmi_ref.png`: một vỏ gói mì (Kết 2, code tự xếp thành tháp)

## 2. Model 3D

Cần **Meshy Pro**, vì bản Free không cho tải file model. Bỏ file GLB hoặc FBX vào `Quarantine_Raw/`.

**Đợt 1, 6 người chính** (`ASSET_PROMPTS_T30_T31.md` §1). Bà Ba đã dựng thử trên Meshy nhưng chưa tải được.
- [ ] Bà Ba
- [ ] Cô Tư
- [ ] Bà Sáu
- [ ] Tuấn
- [ ] Linh
- [ ] Hải

**Đợt 2, 21 đồ vật và xe** (§2). Đã đủ ảnh tham chiếu.
- [ ] Xe: xe đạp, xe mini, xích lô, xe tay ga, xe khách
- [ ] Chó cỏ
- [ ] Đồ vật: quán trà, ghế nhựa, phích nước, bốt điện thoại, tủ kính quán cơm, bếp than tổ ong, quạt con cóc, bếp lò xo, lọ muối vừng, ba lô, giường và bàn, đài cassette, máy tính CRT, guitar, rác phòng 404

**Đợt 3, 14 nhân vật phụ** (`MODEL_PROMPTS.md` §3). Đã đủ ảnh. Nên làm **Tí** và **Chú Tám** trước.
- [ ] Tí
- [ ] Chú Tám
- [ ] Anh Cả Đạo Lý, Đàn Em, Chiến Thần Review, Chủ Tịch Đa Cấp, Anh Phòng 402, Công tử xe ga
- [ ] Sinh viên nam, sinh viên nữ, bác xích lô, cô đi chợ, bé trai, bé gái

**Đợt 4, 7 đồ vật Hồi 3–4** (§7): cần xong ảnh ở mục 1 trước.
- [ ] Ghế băng và bàn, loa, quạt trần, quầy cầm đồ, cầu dao, mâm cơm, vỏ mì

## 3. Giọng đọc (50 câu)

- Bỏ file vào `Assets/Resources/Voice/`, đặt đúng tên trong bảng. Game tự phát, không cần sửa code.
- Thiếu câu nào thì câu đó vẫn dùng tiếng gõ chữ, nên thu dần được.
- Thu bằng điện thoại cũng được. Câu trong cuộc gọi nên lọc cho rè như máy bàn.
- Cần 6 giọng: Bố, Ông Bảy, Mẹ, Tùng, Bà Ba, loa bến xe.

### Mở màn

| Tên file (`.wav`) | Ai nói | Câu |
|---|---|---|
| `vo_d00_opening_002` | Ông Bảy | Thư thằng Tí đây! Các bác nghe này. |
| `vo_d00_opening_003` | Ông Bảy | "Phòng con có cửa sổ nhìn ra hồ. Ngày nào con cũng học đến 12 giờ đêm." |
| `vo_d00_opening_004` | Ông Bảy | Mười hai giờ đêm đấy. Thằng Tùng nhà bác thì sao? |
| `vo_d00_opening_005` | Bố | Mai thằng Tùng lên Hà Nội. |
| `vo_d00_opening_006` | Tùng (nghĩ) | Mai á? |
| `vo_d00_opening_007` | Mẹ | Mì đây. Lọ muối vừng đây. Ăn với cơm, ăn với mì, ăn không cũng được. |
| `vo_d00_opening_009` | Tùng (nghĩ) | Mỹ Đình. America Đình. Nghe sang thật. |
| `vo_d00_opening_010` | Bố | Đi theo bố. Đường Hà Nội bố thuộc từ năm 85. |
| `vo_d00_opening_011` | Bố | ...Lối này. Bố nhớ rồi. |
| `vo_d00_opening_012` | Loa bến xe | Đài khí tượng thông báo: áp thấp sắp vào đất liền, chiều tối có mưa to... |
| `vo_d00_opening_013` | Bố | Thôi chết. Lúa ngoài đồng chưa gặt. |
| `vo_d00_opening_014` | Bố | Bố đi xe ôm ra lò đóng tiền cho mày rồi về gặt luôn. Mày tự tìm chỗ trọ. |
| `vo_d00_opening_015` | Bố | Bốn trăm rưởi đây. Tiền ăn tiền nhà cả tuần. Tiêu cho cẩn thận. |
| `vo_d00_opening_016` | Bố | Địa chỉ đây. Cứ hỏi thằng Tí. |
| `vo_d00_opening_017` | Tùng (nghĩ) | Chữ bố. Đọc như mật mã. |
| `vo_d00_opening_018` | Bố | Tối Chủ nhật gọi về số nhà bác Bảy, bố sang đấy nghe. Số ở mặt sau. |
| `vo_d00_opening_019` | Bố | Đừng gọi giờ thời sự, bác ấy xem. |
| `vo_d00_opening_020` | Bố | Đừng để người ta bảo mình là tấm chiếu mới. |
| `vo_d00_opening_022` | Tùng (nghĩ) | Tấm chiếu... mới thật. |

### Cuộc gọi Chủ nhật

| Tên file (`.wav`) | Ai nói | Câu |
|---|---|---|
| `vo_d04_call_002` | Ông Bảy | A lô! Tùng đấy à? |
| `vo_d04_call_003` | Ông Bảy | Thằng Tí nhà bác trên đấy thế nào? Nó bảo phòng nhìn ra hồ, sướng nhỉ! |
| `vo_d04_call_010` | Ông Bảy | Thế chứ! Con nhà tôi mà lị! |
| `vo_d04_call_011` | Ông Bảy | Gầy à? Học nhiều thì gầy. Để bác bảo bà nhà gửi ít ruốc. |
| `vo_d04_call_014` | Ông Bảy | ...Thế à. Ừ. Bác biết rồi. |
| `vo_d04_call_015` | Ông Bảy | Nó gọi à? Có chuyện gì? |
| `vo_d04_call_016` | Ông Bảy | ...Ừ. Bác chờ. |
| `vo_d04_call_016a` | Ông Bảy | Sửa đài? Thằng Tí nhà bác á? |
| `vo_d04_call_016b` | Ông Bảy | ...Cái đài nhà bác câm từ Tết. Chẳng ai nói với bác nó biết sửa. |
| `vo_d04_call_017` | Ông Bảy | Bố mày bảo cuối vụ trả bác. Bác chẳng vội đâu. |
| `vo_d04_call_018` | Ông Bảy | Mày học cho tử tế. Đây, mẹ mày đây. |
| `vo_d04_call_019` | Mẹ | Tùng à? Con ăn uống thế nào? Hà Nội có mát không? |
| `vo_d04_call_024` | Mẹ | Ừ, thế thì mẹ yên tâm. |
| `vo_d04_call_025` | Mẹ | Suỵt! Bố đứng cạnh đây! |
| `vo_d04_call_026` | Mẹ | Ăn uống cho đủ vào. Nghe chưa? |
| `vo_d04_call_027` | Mẹ | Trời ơi, ăn thêm rau vào con. |
| `vo_d04_call_028` | Mẹ | Rau muống rẻ lắm. Mua mà luộc. |
| `vo_d04_call_030` | Bố | Đưa máy đây. |
| `vo_d04_call_031` | Bố | Có bằng thằng Tí chưa? |
| `vo_d04_call_035` | Bố | Thế à? Thế thì tốt... |
| `vo_d04_call_039` | Bố | Ừ. |
| `vo_d04_call_039d` | Bố | ...Gặt kịp rồi. Ướt mất một sào thôi. |
| `vo_d04_call_039e` | Bố | Mày... nằm chỗ có dột không? |
| `vo_d04_call_040` | Bố | Năm 85 bố cũng lên thi. |
| `vo_d04_call_041` | Bố | Bố trượt. |
| `vo_d04_call_042` | Bố | Ở cái phòng còn bé hơn phòng mày. |

### Kết 4

| Tên file (`.wav`) | Ai nói | Câu |
|---|---|---|
| `vo_d05_e4_001` | Bố | Giấy báo thi, chứng minh thư cất kỹ chưa? Đi thi phải có đấy. |
| `vo_d05_e4_002` | Tùng | Con... cắm rồi bố ạ. |
| `vo_d05_e4_004` | Bố | Ừ. Để bố gửi. |
| `vo_d05_e4_007` | Bà Ba | Giấy báo chuyển tiền của cháu đây. Bưu điện gửi. |
| `vo_d05_e4_008` | Bà Ba | Kèm cái giấy này. Chữ này bà khỏi dịch nhé. |

## 4. Chi tiết năm 2004 cần kiểm chứng

- [ ] Bưu điện có dịch vụ chuyển tiền về tận nơi (Kết 4). Không chắc thì đổi thành bố gửi tiền theo xe khách.
- [ ] Đi thi đại học phải mang chứng minh thư (Kết 4).
- [ ] Bến xe Mỹ Đình đã hoạt động vào tháng 6/2004 (mở màn).
- [ ] Tuyến xe buýt 32 (Bà Sáu nhắc tới, trong game là bà chém gió).
- [ ] Tiệm cầm đồ nhận chứng minh thư (có thể trái luật, trong game là Chú Tám lách luật).

## 5. Dev cần quyết định

- [ ] Duyệt 4 mạch truyện mới ở `STORY_BIBLE.md` mục 8.1, nhất là chi tiết **bố từng nợ Bà Ba 5 cốc trà năm 85**.
- [ ] Có mua **Meshy Pro** không. Nên chờ chơi thử ổn rồi mới mua.
- [ ] Giới hạn tam giác cho model. Đề xuất: nhân vật tối đa 6.000, đồ vật tối đa 1.800.
- [ ] Mini-game lò: giữ **60 giây** như hiện tại hay về 90 giây như thiết kế cũ.

## 6. Sao lưu

- [ ] Chép thư mục `Quarantine_Raw/` sang ổ khác hoặc Drive. Thư mục này bị loại khỏi git nên ảnh chỉ có trên máy bạn.
