# DIALOGUE_DESIGN: Thoại đầy đủ và nhánh lựa chọn

**Dự án:** SĨ TỬ 8X: AMERICA ĐÌNH (KIẾP Ở TRỌ)
**Phiên bản tài liệu:** 1.1 (18/12/2026)
**Phạm vi:** toàn bộ thoại của bản v0.2 (Hồi 1 đến Hồi 4 và 4 kết).

Tài liệu này là bản đọc được của file `data/dialogues_8x.csv`. Mỗi hàng bảng ở mục 5 là đúng một hàng CSV, cùng `line_id`. Khi sửa thoại, sửa một chỗ rồi xuất lại cả hai (xem mục 9), không sửa tay hai nơi.

**Quyền ưu tiên giữa các tài liệu:**
- Cốt truyện: `STORY_BIBLE.md`.
- Con số (giá, chỉ số, giờ): `QUEST_DESIGN.md`.
- Tên biến, cú pháp điều kiện và hiệu ứng: `NARRATIVE_DATA_SCHEMA.md`.

Thoại ở đây đã khớp với cả ba. Nếu thấy lệch, sửa thoại theo ba tài liệu đó.

## 1. Cách đọc bảng

| Cột | Ý nghĩa |
|---|---|
| line_id | Ba số cuối của mã dòng. Mã đầy đủ là `scene_id` + `_` + ba số, ví dụ `D01_BABA_007`. |
| Người nói | Tên hiển thị. Mã `speaker_id` nằm trong CSV. |
| Loại | `LINE` là lời nói. `THOUGHT` là Tùng nghĩ (chữ nghiêng, không mở miệng). `CARD` là thẻ chữ hoặc mô tả hình. `CHOICE` là một lựa chọn, kèm tên nhóm. `JUMP` là dòng ẩn chỉ để rẽ nhánh. |
| Điều kiện | Kiểm tra khi vừa tới dòng. Đúng thì áp hiệu ứng rồi hiện dòng. Sai thì nhảy sang cột "Nếu sai"; cột này trống thì bỏ qua dòng và đi tiếp. |
| Hiệu ứng | Áp đúng một lần, khi dòng được hiện (với CHOICE: khi người chơi chọn). |
| Tiếp | Dòng kế. `CG:TEN` là hiện nhóm lựa chọn `TEN`. `END` là kết thúc cảnh. Mã của cảnh khác là nhảy sang cảnh đó. |
| Ghi chú | Giây tự chạy hoặc giây chọn, lựa chọn mặc định, meme, ghi chú dựng hình. |

Lựa chọn có điều kiện sai thì **ẩn hẳn**, không hiện xám. Người chơi không thấy lựa chọn mình không với tới, nên không có lựa chọn giả.

## 2. Quy tắc viết đã áp dụng

- **Ngắn:** mỗi dòng LINE, THOUGHT hoặc CHOICE tối đa khoảng 90 ký tự, vừa hai dòng hộp thoại. Bản xuất đã kiểm tra tự động.
- **Một meme mỗi cảnh:** mỗi meme một chỗ cố định. Bản thử (Thứ Hai) có 8 meme, cả game có 13; danh sách ở `ENDING_DESIGN.md` mục 3. Mở màn là 7 khung tranh nên tính theo khung: "America Đình" ở khung 3, "Tấm chiếu mới" ở khung 7. Dòng có meme mang cột `meme_tag` và hiệu ứng `album+=`.
- **Xưng hô:**
  - Tùng với người lớn: "cháu / bà / cô / chú / bác".
  - Tùng với Tí: "mày / tao".
  - Tùng với bố mẹ: "con / bố / mẹ".
  - Linh và Tuấn với Tùng: "chị / anh / em".
  - Bà Sáu nói "bà sợ rồi" (không phải "tôi").
- **Tiếng Hà Nội khoảng năm 2004:** từ ngữ đời thường, không dùng từ lóng sau năm 2010 trong lời nhân vật. Meme đời sau chỉ nằm trong ý nghĩ của Tùng hoặc ở chỗ chơi chữ đã duyệt. Đây là lựa chọn sáng tác, ghi rõ để không ai hiểu nhầm là tư liệu lịch sử.
- **Không nhắc tên thương hiệu thật:** V-NÉT, A-Lô, Ca-Si-Ô, phích Bình Minh, xe Giấc Mơ, mì 2 Tôm đều là tên nhại, khớp `STORY_BIBLE.md`.
- **Chi tiết lịch sử chưa kiểm chứng** đều ghi "cần kiểm chứng" ở cột ghi chú. Bản tin thời tiết là hư cấu.

## 3. Quy ước kỹ thuật cho thoại

- **Biến trong chữ:** `{debt_cotu_amount}` được thay bằng số tiền, định dạng `12.000`.
- **Thời gian:** cột Hiệu ứng có `time+=N` (phút trong game). Cột "Ghi chú" có giây thật: với LINE là giây tự chạy, với CHOICE là giây được chọn. Chỉ cuộc gọi Chủ nhật dùng giây; mọi cảnh khác bấm để qua.
- **Sự kiện:** `event:TEN` gọi một sự kiện của game (mini-game, đêm, màn hình kết). Danh sách và tác dụng ở `NARRATIVE_DATA_SCHEMA.md`.
- **Giọng đọc:** chỉ mở màn, cuộc gọi và Kết 4 có cột `voice_file`. Mọi dòng khác chỉ có chữ và tiếng "bíp bíp" theo nhân vật.


## 4. Mục lục cảnh

| # | scene_id | Tên cảnh | Quest | Địa điểm | Số dòng |
|---|---|---|---|---|---|
| 1 | `D00_OPENING` | Mở màn: Con nhà người ta (7 khung tranh) | `Q00_OPENING` | Tranh tĩnh | 23 |
| 2 | `D01_INTRO` | Hồi 1: vào ngõ | `Q01_MAIN_FIND_ROOM` | LOC_NGO199 | 3 |
| 3 | `D01_BABA` | Hồi 1: Hỏi đường phải ngồi | `Q01_A_ASK_BABA` | LOC_NGO199 | 22 |
| 4 | `D01_BABA_IDLE` | Hồi 1: Bà Ba (lần sau) | — | LOC_NGO199 | 1 |
| 5 | `D01_FLYER` | Hồi 1: Cột điện ba lớp | `Q01_B_FLYER` | LOC_NGO199 | 3 |
| 6 | `D01_FLYER_LO99` | Hồi 1: Tờ rơi lò (tùy chọn) | `Q01_B_FLYER` | LOC_NGO199 | 2 |
| 7 | `D01_DRAMA` | Đêm đầu: Hải! Quay xe! (S01) | `S01_DRAMA_HAI` | LOC_NGO199 | 8 |
| 8 | `D_COTU` | Quán cơm Cô Tư (dùng chung Thứ Hai, Thứ Năm, Chủ nhật) | `S02_COTU_FIRST_MEAL` | LOC_NGO199 | 20 |
| 9 | `EVT_COTU_SHOUT` | Sự kiện: Cô Tư gọi tên giữa ngõ | — | LOC_NGO199 | 2 |
| 10 | `EVT_FAINT` | Sự kiện: Ngất vì đói | — | LOC_NGO199 | 7 |
| 11 | `EVT_COLLAPSE` | Sự kiện: Gục vì kiệt sức | — | LOC_NGO199 | 4 |
| 12 | `EVT_CONGTU` | Sự kiện: Công tử xe ga quẹt | — | LOC_NGO199 | 6 |
| 13 | `D_MEME_GIANGHO` | Gặp dọc đường: Anh Cả Đạo Lý | — | LOC_NGO199 | 9 |
| 14 | `D_MEME_REVIEWER` | Gặp dọc đường: Chuyên Gia Diễn Đàn | — | LOC_NGO199 | 8 |
| 15 | `D_MEME_LIVESTREAM` | Múa Quạt (để v0.3, hiện không xuất hiện) | — | LOC_XOMTRO | 7 |
| 16 | `D_MEME_DACAP` | Gặp dọc đường: Chủ Tịch Đa Cấp | — | LOC_XOMTRO | 7 |
| 17 | `D_MEME_WIBU` | Gặp dọc đường: Anh Phòng 402 | — | LOC_XOMTRO | 8 |
| 18 | `D01_VNET` | Hồi 1: Bốt điện thoại (S03) | `S03_VNET_BOOTH` | LOC_NGO199 | 1 |
| 19 | `D01_CHUTAM_CLOSED` | Hồi 1: Tiệm cầm đồ đóng cửa | — | LOC_NGO199 | 2 |
| 20 | `D01_REACH` | Hồi 1: Biển nội quy | `Q01_MAIN_FIND_ROOM` | LOC_XOMTRO | 5 |
| 21 | `D02_BASAU_GREET` | Hồi 2: Bà Sáu và phòng 405 | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 10 |
| 22 | `D02_BASAU_IDLE` | Hồi 2: Bà Sáu (lần sau) | — | LOC_XOMTRO | 2 |
| 23 | `D02_INSPECT_WINDOW` | Hồi 2: Soi lỗi (bắt buộc) | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 3 |
| 24 | `D02_INSPECT_PAINTING` | Hồi 2: Soi lỗi (bắt buộc) | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 3 |
| 25 | `D02_INSPECT_METER` | Hồi 2: Soi lỗi (bắt buộc) | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 3 |
| 26 | `D02_INSPECT_FAN` | Hồi 2: Soi lỗi (tùy chọn) | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 3 |
| 27 | `D02_INSPECT_ROOF` | Hồi 2: Soi lỗi (tùy chọn) | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 3 |
| 28 | `D02_INSPECT_DONE` | Hồi 2: Ảo thật đấy | `Q02_A_INSPECT_ROOM` | LOC_XOMTRO | 6 |
| 29 | `D02_NEGOTIATE` | Hồi 2: Một tháng nhà, một tháng cọc | `Q02_B_NEGOTIATE` | LOC_XOMTRO | 11 |
| 30 | `D02_CLEAN_NOODLE` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 31 | `D02_CLEAN_SOCKS` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 32 | `D02_CLEAN_OUTLINE` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 33 | `D02_CLEAN_WEB` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 34 | `D02_CLEAN_BOTTLE` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 35 | `D02_CLEAN_CANDY` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 36 | `D02_CLEAN_BOWL` | Hồi 2: Dọn rác | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 37 | `D02_CLEAN_ROACH` | Hồi 2: Con gián (bấm E 3 lần) | `Q02_C_CLEAN_404` | LOC_XOMTRO | 5 |
| 38 | `D02_RELIC_NOTE` | Hồi 2: Di vật 1, giấy nhắc cầu dao | `Q02_C_CLEAN_404` | LOC_XOMTRO | 5 |
| 39 | `D02_RELIC_TEST` | Hồi 2: Di vật 2, bài Toán 3 điểm | `Q02_C_CLEAN_404` | LOC_XOMTRO | 2 |
| 40 | `D02_RELIC_LETTER` | Hồi 2: Di vật 3, lá thư viết dở | `Q02_C_CLEAN_404` | LOC_XOMTRO | 7 |
| 41 | `D02_USE_MONEY` | Hồi 2: Tờ 10.000đ | `Q02_C_CLEAN_404` | LOC_XOMTRO | 1 |
| 42 | `D02_USE_FAN` | Hồi 2: Quạt con cóc | `Q02_C_CLEAN_404` | LOC_XOMTRO | 1 |
| 43 | `D02_USE_STOVE` | Hồi 2: Bếp lò xo | `Q02_C_CLEAN_404` | LOC_XOMTRO | 1 |
| 44 | `D02_CLEAN_DONE` | Hồi 2: Dọn xong | `Q02_C_CLEAN_404` | LOC_XOMTRO | 1 |
| 45 | `D02_NIGHT_THERMOS` | Đêm đầu: phích nước | `Q02_D_FIRST_NIGHT` | LOC_XOMTRO | 1 |
| 46 | `D02_NIGHT_NOODLE` | Đêm đầu: gói mì đầu tiên | `Q02_D_FIRST_NIGHT` | LOC_XOMTRO | 1 |
| 47 | `D02_NIGHT_JAR` | Đêm đầu: lọ muối vừng | `Q02_D_FIRST_NIGHT` | LOC_XOMTRO | 3 |
| 48 | `D02_NIGHT_BED` | Đêm đầu: nằm xuống (kết demo v0.1) | `Q02_D_FIRST_NIGHT` | LOC_XOMTRO | 11 |
| 49 | `T_CAL_TUE` | Xé lịch | `T_CAL_TUE_WED` | Thẻ chữ | 2 |
| 50 | `T_CAL_WED` | Xé lịch | `T_CAL_TUE_WED` | Thẻ chữ | 2 |
| 51 | `T_CAL_FRI` | Xé lịch | `T_CAL_FRI_SAT` | Thẻ chữ | 2 |
| 52 | `T_CAL_SAT` | Xé lịch | `T_CAL_FRI_SAT` | Thẻ chữ | 2 |
| 53 | `D03_LO` | Hồi 3: Lò Thầy Chín | `Q03_A_LO_MORNING` | LOC_LO | 10 |
| 54 | `D03_LO_WIN` | Hồi 3: mini-game thắng | `Q03_A_LO_MORNING` | LOC_LO | 1 |
| 55 | `D03_LO_LOSE` | Hồi 3: mini-game thua | `Q03_A_LO_MORNING` | LOC_LO | 1 |
| 56 | `D03_MEETTI` | Hồi 3: Bùi Văn Tiến! | `Q03_B_MEET_TI` | LOC_LO | 12 |
| 57 | `D03_BENCH` | Hồi 3: Ghế băng (cảnh trọng tâm) | `Q03_C_BENCH_TALK` | LOC_LO | 41 |
| 58 | `D_CHUTAM` | Tiệm cầm đồ Chú Tám (Thứ Năm, Chủ nhật) | `Q03_D_AFTERNOON` | LOC_NGO199 | 19 |
| 59 | `D03_TI_BIKE` | Hồi 3: Xe đạp Hòa Bình (S05) | `S05_TI_BIKE` | LOC_NGO199 | 3 |
| 60 | `D_BABA` | Quán Bà Ba (Thứ Năm, Chủ nhật) | — | LOC_NGO199 | 21 |
| 61 | `D03_BREAKER` | Hồi 3 đêm: Cầu dao | `Q03_E_BREAKER` | LOC_XOMTRO | 12 |
| 62 | `D03_BREAKER_OK` | Hồi 3 đêm: kịp gạt cầu dao | `Q03_E_BREAKER` | LOC_XOMTRO | 3 |
| 63 | `D03_BREAKER_FAIL` | Hồi 3 đêm: bị bắt | `Q03_E_BREAKER` | LOC_XOMTRO | 7 |
| 64 | `D03_ROOM403` | Hồi 3 đêm: Nhà em bao việc! | `Q03_F_ROOM403` | LOC_XOMTRO | 25 |
| 65 | `D04_PREP` | Hồi 4: Trước 60 giây | `Q04_A_PREP` | LOC_NGO199 | 2 |
| 66 | `D04_TI_BOOTH` | Hồi 4: Tí ở bốt | `Q04_A_PREP` | LOC_NGO199 | 3 |
| 67 | `D04_CALL` | Hồi 4: 60 giây | `Q04_B_CALL` | LOC_NGO199 | 53 |
| 68 | `D04_TI_CALL` | Hồi 4: Tí gọi về | `Q04_B_CALL` | LOC_NGO199 | 8 |
| 69 | `D05_E4` | Kết 4: Cầu Cứu Bố Chuộc CMT | `Q04_C_ENDING` | LOC_NGO199 | 13 |
| 70 | `D05_E3` | Kết 3: Con Nuôi Bà Trà Đá | `Q04_C_ENDING` | LOC_NGO199 | 11 |
| 71 | `D05_E1` | Kết 1: Thủ Khoa Vượt Khó | `Q04_C_ENDING` | LOC_NGO199 | 12 |
| 72 | `D05_E2` | Kết 2: Chiến Thần Mì 2 Tôm | `Q04_C_ENDING` | LOC_XOMTRO | 8 |

Tổng: 72 cảnh, 518 dòng.

## 5. Thoại từng cảnh

### `D00_OPENING`: Mở màn: Con nhà người ta (7 khung tranh)

- **Kích hoạt:** Bấm Chơi mới
- **Địa điểm:** Tranh tĩnh
- **Quest:** `Q00_OPENING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | Một làng lúa ở Bắc Bộ. Tối Chủ nhật, tháng Sáu năm 2004. |  |  | 002 |  | Khung 1: nhà ở quê, đèn sợi đốt |
| `002` | Ông Bảy | LINE | Thư thằng Tí đây! Các bác nghe này. |  |  | 003 |  |  |
| `003` | Ông Bảy | LINE | "Phòng con có cửa sổ nhìn ra hồ. Ngày nào con cũng học đến 12 giờ đêm." |  |  | 004 |  |  |
| `004` | Ông Bảy | LINE | Mười hai giờ đêm đấy. Thằng Tùng nhà bác thì sao? |  |  | 005 |  |  |
| `005` | Bố | LINE | Mai thằng Tùng lên Hà Nội. |  |  | 006 |  |  |
| `006` | Tùng (nghĩ) | THOUGHT | *Mai á?* |  |  | 007 |  |  |
| `007` | Mẹ | LINE | Mì đây. Lọ muối vừng đây. Ăn với cơm, ăn với mì, ăn không cũng được. |  |  | 008 |  | Khung 2: bếp. Hình: mẹ vặn nắp lọ hơi lâu (cài 50k), không có chữ |
| `008` | Thẻ chữ | CARD | Thứ Hai. Bến xe Mỹ Đình. |  |  | 009 |  | Khung 3: nắng, bụi. Bến mở khoảng 4/2004, cần kiểm chứng |
| `009` | Tùng (nghĩ) | THOUGHT | *Mỹ Đình. America Đình. Nghe sang thật.* |  | `album+=MEME_AMERICA_DINH` | 010 |  | meme `MEME_AMERICA_DINH` |
| `010` | Bố | LINE | Đi theo bố. Đường Hà Nội bố thuộc từ năm 85. |  |  | 011 |  |  |
| `011` | Bố | LINE | ...Lối này. Bố nhớ rồi. |  |  | 012 |  | Hình: bố dừng ở ngã tư, rồi quay đầu đi hướng khác |
| `012` | Loa bến xe | LINE | Đài khí tượng thông báo: áp thấp sắp vào đất liền, chiều tối có mưa to... |  |  | 013 |  | Khung 4. Nội dung bản tin là hư cấu |
| `013` | Bố | LINE | Thôi chết. Lúa ngoài đồng chưa gặt. |  |  | 014 |  |  |
| `014` | Bố | LINE | Bố đi xe ôm ra lò đóng tiền cho mày rồi về gặt luôn. Mày tự tìm chỗ trọ. |  |  | 015 |  | Khung 5 |
| `015` | Bố | LINE | Bốn trăm rưởi đây. Tiền ăn tiền nhà cả tuần. Tiêu cho cẩn thận. |  | `set:money=450000; item+=item_noodle_pack; item+=item_muoi_vung_jar` | 016 |  |  |
| `016` | Bố | LINE | Địa chỉ đây. Cứ hỏi thằng Tí. |  | `item+=item_address_note` | 017 |  |  |
| `017` | Tùng (nghĩ) | THOUGHT | *Chữ bố. Đọc như mật mã.* |  |  | 018 |  |  |
| `018` | Bố | LINE | Tối Chủ nhật gọi về số nhà bác Bảy, bố sang đấy nghe. Số ở mặt sau. |  |  | 019 |  | Khung 6 |
| `019` | Bố | LINE | Đừng gọi giờ thời sự, bác ấy xem. |  |  | 020 |  |  |
| `020` | Bố | LINE | Đừng để người ta bảo mình là tấm chiếu mới. |  |  | 021 |  | Khung 7 |
| `021` | Thẻ chữ | CARD | Vòng thứ nhất. Vòng thứ hai. Vòng thứ ba. |  |  | 022 |  | Hình: xe ôm chở bố vòng qua mặt Tùng ba lần |
| `022` | Tùng (nghĩ) | THOUGHT | *Tấm chiếu... mới thật.* |  | `album+=MEME_TAM_CHIEU` | 023 |  | meme `MEME_TAM_CHIEU` |
| `023` | Thẻ chữ | CARD | SĨ TỬ 8X: AMERICA ĐÌNH |  | `quest:done:Q00_OPENING; quest:start:Q01_MAIN_FIND_ROOM; set:day=1; set:clock=15:30` | END |  |  |

### `D01_INTRO`: Hồi 1: vào ngõ

- **Kích hoạt:** Bắt đầu điều khiển ở Đầu Ngõ 199
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q01_MAIN_FIND_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `000` | Thẻ chữ | CARD | Từ bến xe cuốc bộ về Nghĩa Tân. Hỏi đường bốn lần, lạc năm lần. |  |  | 001 |  | Nối từ bến xe về Nghĩa Tân |
| `001` | Tùng (nghĩ) | THOUGHT | *Ngõ 199. Hay 189. Hay 799.* |  |  | 002 |  | Sau khi mở Sổ Tay đọc tờ giấy |
| `002` | Tùng (nghĩ) | THOUGHT | *Hà Nội mấy triệu người. Hỏi thằng Tí.* |  |  | END |  |  |

### `D01_BABA`: Hồi 1: Hỏi đường phải ngồi

- **Kích hoạt:** Bấm E vào Bà Ba (lần đầu)
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q01_A_ASK_BABA`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Ba | LINE | Hỏi đường thì phải ngồi. |  |  | CG:BABA_FIRST |  |  |
| `002` | Tùng | CHOICE `BABA_FIRST` | Dạ, cháu chỉ hỏi đường thôi ạ. | `!flag:got_lost_nhon` |  | 005 |  |  |
| `003` | Tùng | CHOICE `BABA_FIRST` | Cho cháu cốc trà ạ. (1.000đ) | `money>=1000` | `money-=1000; rel_baba+=1; time+=15` | 011 |  |  |
| `004` | Tùng | CHOICE `BABA_FIRST` | Cho cháu cốc trà với đĩa hướng dương ạ. (2.000đ) | `money>=2000` | `money-=2000; rel_baba+=2; flag+=got_baba_tip; time+=15` | 011 |  |  |
| `004b` | Tùng | CHOICE `BABA_FIRST` | Cháu hết sạch tiền lẻ rồi bà ơi... | `money<1000` | `rel_baba-=1; time+=15` | 011 |  |  |
| `005` | Bà Ba | LINE | Lại một tấm chiếu mới. |  |  | 006 |  |  |
| `006` | Bà Ba | LINE | Ngõ 199 à? Đi thẳng, qua cầu, rẽ trái. Hỏi tiếp. |  |  | 007 |  |  |
| `007` | Thẻ chữ | CARD | Một tiếng sau. Nhổn. |  | `flag+=got_lost_nhon; rel_baba-=1; hunger-=15; spirit-=10; time+=60` | 008 |  |  |
| `008` | Tùng (nghĩ) | THOUGHT | *Hà Nội to hơn cái làng mình ba trăm lần.* |  |  | 009 |  |  |
| `009` | Thẻ chữ | CARD | Gốc bàng đầu ngõ. Lần thứ hai. |  |  | 010 |  |  |
| `010` | Bà Ba | LINE | Về rồi đấy à? Ngồi đi. |  |  | CG:BABA_FIRST |  |  |
| `011` | Bà Ba | LINE | Đưa bà xem nào. |  |  | 012 |  |  |
| `012` | Bà Ba | LINE | Chữ này là chữ của người hay của gà đấy? |  |  | 013 |  |  |
| `013` | Bà Ba | LINE | Ngõ 199. Gần lò Thầy Chín. Hỏi thằng... Tí. |  |  | 014 |  |  |
| `014` | Bà Ba | LINE | Tí nào? Ngõ này không có Tí. |  |  | 015 |  |  |
| `015` | Bà Ba | LINE | Có thằng Tiến phòng 404 nhà bà Sáu, đi lúc nửa đêm tuần trước. |  |  | 016 |  |  |
| `016` | Bà Ba | LINE | Còn nợ bà mười hai cốc trà. Nói giọng y như cháu. |  | `flag+=heard_tien404` | 017 |  |  |
| `017` | Thẻ chữ | CARD | Sổ nợ Bà Ba: "Tiến 404 – 12 cốc" |  |  | 018 |  | Cận trang sổ |
| `018` | Tùng (nghĩ) | THOUGHT | *Giọng như mình thì cả tỉnh.* |  |  | 019 |  |  |
| `019` | Bà Ba | LINE | Bà Sáu cuối ngõ có phòng. Mà bà ấy đang tức thằng 404 bỏ trốn tiền điện đấy. | `flag:got_baba_tip` |  | 020 | 021 |  |
| `020` | Bà Ba | LINE | Cháu nhắc khéo một câu là bà ấy bớt. |  |  | 021 |  |  |
| `021` | Bà Ba | LINE | Cuối ngõ, qua cái biển sơn đỏ. Đi đi, kẻo bà Sáu cho người khác thuê. |  | `quest:done:Q01_A_ASK_BABA` | END |  |  |

### `D01_BABA_IDLE`: Hồi 1: Bà Ba (lần sau)

- **Kích hoạt:** Bấm E vào Bà Ba sau khi đã hỏi đường
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Ba | LINE | Uống thì ngồi. Không uống thì đi cho bà còn bán. |  |  | END |  |  |

### `D01_FLYER`: Hồi 1: Cột điện ba lớp

- **Kích hoạt:** Soi F cột điện
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q01_B_FLYER`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Ba lớp giấy chữ rối mù. Hỏi đường Bà Ba đầu ngõ trước đã.* | `!flag:heard_tien404` |  | END | 002 |  |
| `002` | Thẻ chữ | CARD | "PHÒNG RỘNG THOÁNG, CỬA SỔ THOÁNG MÁT, GẦN LÒ LUYỆN THI. 300K/THÁNG. LH BÀ SÁU CUỐI NGÕ." |  | `flag+=took_flyer_room; item+=item_flyer_room; time+=5` | 003 |  |  |
| `003` | Tùng (nghĩ) | THOUGHT | *Rộng thoáng. Thoáng mát. Thoáng hai lần.* |  | `quest:done:Q01_B_FLYER` | END |  |  |

### `D01_FLYER_LO99`: Hồi 1: Tờ rơi lò (tùy chọn)

- **Kích hoạt:** Soi F tờ rơi thứ hai trên cột
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q01_B_FLYER`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | "LÒ THẦY CHÍN – ĐẬU 99%" |  | `flag+=took_flyer_lo99; item+=item_flyer_lo99` | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *Còn một phần trăm chắc ngồi bàn đầu.* |  |  | END |  |  |

### `D01_DRAMA`: Đêm đầu: Hải! Quay xe! (S01)

- **Kích hoạt:** Bấm E vào đám đông ngoài cổng xóm trọ, tối Thứ Hai sau khi dọn xong phòng (một lần, tùy chọn)
- **Địa điểm:** LOC_NGO199
- **Quest:** `S01_DRAMA_HAI`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Linh | LINE | Tối rồi, em chỉ đi học nhóm Toán với anh ấy thôi! |  |  | 002 |  |  |
| `002` | Tuấn | LINE | Chín giờ tối học nhóm hai người à? Có ông cầm máy quay băng kìa! |  |  | 003 |  |  |
| `003` | Linh | LINE | Hai người thì vẫn là nhóm! Anh kệ người ta quay đi! |  |  | 004 |  |  |
| `004` | Tuấn | LINE | Hải! Quay xe! |  | `album+=MEME_QUAY_XE` | 005 |  | meme `MEME_QUAY_XE` |
| `005` | Thẻ chữ | CARD | (Đèn pha Xe Giấc Mơ quét ngang ông cầm máy quay băng rồi quay đầu 180 độ vọt mất.) |  |  | 006 |  | Hải lái, có người quay lại dưới đèn đường tối |
| `006` | Linh | LINE | Tối nay có về ăn cơm không đấy? |  |  | 007 |  |  |
| `007` | Tuấn | LINE | Có! |  | `flag+=watched_drama; spirit+=15; time+=10; notebook+=PAGE_HONG_CHUYEN` | 008 |  |  |
| `008` | Tùng (nghĩ) | THOUGHT | *Hà Nội cãi nhau dưới đèn đường cũng bị quay lại, mà vẫn đúng giờ cơm.* |  |  | END |  |  |

### `D_COTU`: Quán cơm Cô Tư (dùng chung Thứ Hai, Thứ Năm, Chủ nhật)

- **Kích hoạt:** Bấm E vào Cô Tư
- **Địa điểm:** LOC_NGO199
- **Quest:** `S02_COTU_FIRST_MEAL`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Cô Tư | LINE | Ăn gì? Đậu ba nghìn, thịt rang năm nghìn. | `day!=7` |  | CG:COTU_MENU | 019 |  |
| `002` | Tùng | CHOICE `COTU_MENU` | Cơm đậu lướt ván (3.000đ) | `money>=3000 && hunger<95` | `money-=3000; hunger+=40; time+=20` | 009 |  |  |
| `003` | Tùng | CHOICE `COTU_MENU` | Cơm thịt rang (5.000đ) | `money>=5000 && hunger<95` | `money-=5000; hunger+=70; time+=20` | 009 |  |  |
| `004` | Tùng | CHOICE `COTU_MENU` | Cho cháu một gói mì mang về (1.500đ) | `day>=4 && money>=1500` | `money-=1500; item+=item_noodle_pack` | 011 |  |  |
| `005` | Tùng | CHOICE `COTU_MENU` | Cô cho cháu ghi nợ một bữa ạ. | `debt_cotu_meals<3` | `debt_cotu_meals+=1; debt_cotu_amount+=3000; hunger+=40; time+=20` | 012 |  |  |
| `006` | Tùng | CHOICE `COTU_MENU` | Cô cho cháu ghi thêm một bữa nữa ạ... | `debt_cotu_meals>=3` |  | 015 |  |  |
| `007` | Tùng | CHOICE `COTU_MENU` | Cháu trả nợ cô ạ. ({debt_cotu_amount}đ) | `debt_cotu_meals>0 && money>=debt_cotu_amount` | `money-=debt_cotu_amount; set:debt_cotu_meals=0; set:debt_cotu_amount=0; hunger+=20` | 016 |  |  |
| `008` | Tùng | CHOICE `COTU_MENU` | Thôi cháu chưa đói ạ. |  |  | 018 |  |  |
| `009` | Cô Tư | LINE | Ăn đi. Nhớ quán cô. |  |  | 010 |  |  |
| `010` | Cô Tư | LINE | Hết tiền thì cô cho ghi ba bữa. Bữa thứ tư cô gọi tên giữa ngõ. | `day==1` |  | END | END |  |
| `011` | Cô Tư | LINE | Mì thì mì. Đừng ăn mì cả tuần, ngu người đấy. |  |  | END |  |  |
| `012` | Cô Tư | LINE | Ghi nợ à? Được. |  |  | 013 |  |  |
| `013` | Cô Tư | LINE | Cô cho ghi ba bữa. Bữa thứ tư cô gọi tên giữa ngõ. |  |  | 014 |  |  |
| `014` | Cô Tư | LINE | Trả trước tối Chủ nhật. Trả đúng hẹn thì cô thưởng. |  |  | END |  |  |
| `015` | — | JUMP |  |  | `event:EVT_COTU_SHOUT` | END |  |  |
| `016` | Cô Tư | LINE | Đủ. Trả đúng hẹn thì cô thưởng. |  |  | 017 |  |  |
| `017` | Cô Tư | LINE | Quả trứng này cô cho, không ghi. |  |  | END |  |  |
| `018` | Cô Tư | LINE | Chưa đói thì tối đói. Cô ở đây. |  |  | END |  |  |
| `019` | Cô Tư | LINE | Chủ nhật rồi đấy. Nợ nần tính chưa? | `debt_cotu_meals>0` |  | 020 | 020 |  |
| `020` | Cô Tư | LINE | Ăn gì thì ăn. |  |  | CG:COTU_MENU |  |  |

### `EVT_COTU_SHOUT`: Sự kiện: Cô Tư gọi tên giữa ngõ

- **Kích hoạt:** Xin ghi nợ bữa thứ tư, hoặc ngày xé lịch thiếu tiền khi đã nợ 3 bữa
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Cô Tư | LINE | TÙNG! PHÒNG 404 NHÀ BÀ SÁU! NỢ CÔ BA BỮA RỒI ĐẤY NHÁ! |  | `spirit-=30; flag+=cotu_shouted` | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *Giờ thì cả ngõ biết tên mình.* |  |  | END |  |  |

### `EVT_FAINT`: Sự kiện: Ngất vì đói

- **Kích hoạt:** Tự chạy khi `hunger<10`, nhân vật đang rảnh tay; tối đa một lần mỗi ngày chơi
- **Địa điểm:** LOC_NGO199 (tỉnh ở quán Cô Tư)
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Mắt hoa. Đường nghiêng đi. Rồi có mùi cơm đậu.) |  | `flag+=fainted; set:faint_day=day; goto:LOC_COTU` | 002 |  | hunger<10, tối đa một lần mỗi ngày chơi |
| `002` | Cô Tư | LINE | Tỉnh rồi à? Ăn đã, nói sau. |  | `time+=30; hunger+=40` | 003 |  |  |
| `003` | — | JUMP |  | `money>=3000` | `money-=3000` | 004 | 005 |  |
| `004` | Tùng (nghĩ) | THOUGHT | *Ba nghìn. Đáng ra phải ăn từ lúc còn đi được.* |  |  | END |  |  |
| `005` | — | JUMP |  | `debt_cotu_meals<3` | `debt_cotu_meals+=1; debt_cotu_amount+=3000` | 006 | 007 |  |
| `006` | Cô Tư | LINE | Cô ghi sổ. Ngất thì ngất, sổ vẫn là sổ. |  |  | END |  |  |
| `007` | Linh | LINE | Cơm nguội nhà chị đấy. Ăn đi, không ai ghi đâu. |  |  | END |  | Đã nợ đủ 3 bữa: Linh cho cơm, không ghi nợ |

### `EVT_COLLAPSE`: Sự kiện: Gục vì kiệt sức

- **Kích hoạt:** Tự chạy khi `spirit<=0`. Màn "Game Over" giả chỉ hiện lần đầu
- **Địa điểm:** LOC_NGO199 (tỉnh ở quán Bà Ba)
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `000` | — | JUMP |  | `!flag:collapsed` | `flag+=collapsed` | 001 | 003 | spirit<=0. Màn Game Over giả chỉ dùng một lần |
| `001` | Thẻ chữ | CARD | SĨ TỬ ĐÃ GỤC NGÃ. |  |  | 002 |  | 2s |
| `002` | Thẻ chữ | CARD | ...Ngủ quên thôi. |  |  | 003 |  |  |
| `003` | Bà Ba | LINE | Học như đánh trận thế thì ai chịu được. Uống đi, bà không ghi. |  | `goto:LOC_BABA; time+=60; hunger-=10; set:spirit=20` | END |  |  |

### `EVT_CONGTU`: Sự kiện: Công tử xe ga quẹt

- **Kích hoạt:** Chạy cắt ngang đầu xe ga (một lần cả game)
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Một chiếc dép bay sang bên kia đường.* |  | `flag+=met_cong_tu` | 002 |  | Một lần cả game, khi chạy cắt đầu xe tay ga |
| `002` | Công Tử Xe Ga | LINE | Cầm lấy mà mua đôi dép mới. |  |  | CG:DEP |  |  |
| `003` | Tùng | CHOICE `DEP` | Cầm tờ hai mươi nghìn (+20.000đ) |  | `money+=20000; spirit-=10` | 005 |  |  |
| `004` | Tùng | CHOICE `DEP` | Thôi, dép em vẫn đi được. |  | `spirit+=10` | 006 |  |  |
| `005` | Tùng (nghĩ) | THOUGHT | *Hai mươi nghìn. Sáu bữa cơm đậu, còn thừa hai nghìn.* |  |  | END |  |  |
| `006` | Tùng (nghĩ) | THOUGHT | *Sĩ diện no được mấy bữa nhỉ.* |  |  | END |  |  |

### `D_MEME_GIANGHO`: Gặp dọc đường: Anh Cả Đạo Lý

- **Kích hoạt:** Đi vào vùng hoặc bấm E, Thứ Hai, trước khi mở lọ muối vừng
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Anh Cả Đạo Lý | LINE | Ở xã hội này, có làm thì mới có ăn! Không làm mà đòi có ăn... |  |  | 002 |  |  |
| `002` | Đàn Em | LINE | Chuẩn luôn anh! Nay anh em mình ra quán cô là nói chuyện uy tín! |  |  | 003 |  |  |
| `003` | Cô Tư | LINE | Uy tín cái muôi canh đây này! Ba đĩa cơm đậu chín nghìn trả chưa? |  |  | 004 |  |  |
| `004` | Anh Cả Đạo Lý | LINE | ...Cô thư thả đến tối. Anh em cháu đi làm ăn lớn về trả đủ cô! |  |  | CG:GIANGHO |  |  |
| `005` | Tùng | CHOICE `GIANGHO` | Đứng nín cười đến nội thương |  | `spirit+=10` | 007 |  |  |
| `006` | Tùng | CHOICE `GIANGHO` | Đá đểu: "Không làm mà đòi có ăn thì chỉ ăn cơm nguội thôi ạ?" |  | `spirit+=15` | 008 |  |  |
| `007` | Đàn Em | LINE | Nhìn gì em trai? Giang hồ cũng phải ăn cơm đậu lướt ván chứ! |  |  | 009 |  |  |
| `008` | Cô Tư | LINE | Thằng bé nói chí phải! Biến ngay cho bà còn bán hàng! |  |  | 009 |  |  |
| `009` | Tùng (nghĩ) | THOUGHT | *Đạo lý thì tiền tỷ, trong ví thì âm chín nghìn.* |  | `album+=MEME_HUAN_DAO_LY` | END |  | meme `MEME_HUAN_DAO_LY` |

### `D_MEME_REVIEWER`: Gặp dọc đường: Chuyên Gia Diễn Đàn

- **Kích hoạt:** Đi vào vùng hoặc bấm E, Thứ Hai, trước khi mở lọ muối vừng
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Chuyên Gia Diễn Đàn | LINE | Chụp kiểu này đăng diễn đàn Trí Tuệ Vỉa Hè! Quán trà đá lởm nhất Ngõ 199! |  |  | 002 |  |  |
| `002` | Chuyên Gia Diễn Đàn | LINE | Bà chủ ơi! Trà một nghìn không có lót ly, cháu chấm một điểm nhé! |  |  | 003 |  |  |
| `003` | Bà Ba | LINE | Diễn đàn cái chổi đót bà đây này! Uống chịu hai cốc còn bày đặt! |  |  | CG:REVIEW |  |  |
| `004` | Tùng | CHOICE `REVIEW` | Vỗ tay cổ vũ Bà Ba quét khách láo |  | `spirit+=8; rel_baba+=1` | 006 |  |  |
| `005` | Tùng | CHOICE `REVIEW` | Né lẹ sang bên kẻo ăn chổi lây |  | `spirit+=6` | 007 |  |  |
| `006` | Bà Ba | LINE | Chạy nhanh còn kịp! Quán bà bán trà đá chứ không bán danh hài! |  |  | 008 |  |  |
| `007` | Chuyên Gia Diễn Đàn | LINE | Ối giời ơi quán này có sát khí, ôm máy ảnh chạy thôi! |  |  | 008 |  |  |
| `008` | Tùng (nghĩ) | THOUGHT | *Quyền lực diễn đàn không đỡ nổi một nhát chổi đót ngoài đời.* |  | `album+=MEME_CHIEN_THAN_REVIEW` | END |  | meme `MEME_CHIEN_THAN_REVIEW` |

### `D_MEME_LIVESTREAM`: Múa Quạt (để v0.3, hiện không xuất hiện)

- **Kích hoạt:** Tắt từ TM8 (mục F1 của `STORY_IDEAS.md`)
- **Địa điểm:** LOC_XOMTRO
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Dân Chơi Cassette | LINE | Nhạc sàn lên nào! Tập múa quạt dẻo như bún, tối còn đi nhảy đám cưới! |  |  | 002 |  |  |
| `002` | Thẻ chữ | CARD | (Thanh niên ôm đài cassette đặt lên thành bể nước, xoay cổ tay nhún như lò xo.) |  |  | 003 |  |  |
| `003` | Dân Chơi Cassette | LINE | Ê bạn mới! Đứng xem làm khán giả chấm điểm điệu múa quạt hộ mình! |  |  | CG:MUACUAT |  |  |
| `004` | Tùng | CHOICE `MUACUAT` | Khoanh tay đứng làm mặt lạnh như giám khảo |  | `spirit+=12` | 006 |  |  |
| `005` | Tùng | CHOICE `MUACUAT` | Giơ hai ngón tay chữ V cổ vũ nhiệt tình |  | `spirit+=8` | 006 |  |  |
| `006` | Bà Sáu | LINE | Thằng kia! Tưởng bị điện giật bà sắp ra dập cầu dao tổng rồi đấy! |  |  | 007 |  |  |
| `007` | Tùng (nghĩ) | THOUGHT | *Dân chơi ôm đài cassette chạy nhanh hơn cả gián phòng 404.* |  | `album+=MEME_IDOL_MUA_QUAT` | END |  | meme `MEME_IDOL_MUA_QUAT` |

### `D_MEME_DACAP`: Gặp dọc đường: Chủ Tịch Đa Cấp

- **Kích hoạt:** Dọn được ít nhất 4 món, trước khi mở lọ muối vừng
- **Địa điểm:** LOC_XOMTRO
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Chủ Tịch Đa Cấp | LINE | Chào bạn trẻ! Tiến đâu, hôm nay đi hội thảo Tự Do Tài Chính chưa? |  |  | 002 |  |  |
| `002` | Tùng | LINE | Anh Tiến chuyển đi rồi anh ạ. Phòng giờ chỉ còn tám đống rác thôi. |  |  | 003 |  |  |
| `003` | Chủ Tịch Đa Cấp | LINE | Tiếc thế! Định mời em vào hệ thống thu nhập mười triệu một tháng! |  |  | CG:DACAP |  |  |
| `004` | Tùng | CHOICE `DACAP` | "Chủ tịch cởi áo vest quét phụ em góc mạng nhện trước đã" |  | `spirit+=10` | 006 |  |  |
| `005` | Tùng | CHOICE `DACAP` | "Em nộp tiền trọ xong giờ ví mỏng hơn tờ giấy pơ-luya rồi anh" |  | `spirit+=8` | 006 |  |  |
| `006` | Chủ Tịch Đa Cấp | LINE | Tư duy chưa mở rồi! Thôi anh đi mượn xe đạp ra họp hội đồng quản trị đây! |  |  | 007 |  |  |
| `007` | Tùng (nghĩ) | THOUGHT | *Chủ tịch vest rộng thu nhập mười triệu... đi mượn xe đạp Hòa Bình.* |  | `album+=MEME_CHU_TICH_LUA_GA` | END |  | meme `MEME_CHU_TICH_LUA_GA` |

### `D_MEME_WIBU`: Gặp dọc đường: Anh Phòng 402

- **Kích hoạt:** Thứ Năm, từ 18:45, trước khi chạy cầu dao
- **Địa điểm:** LOC_XOMTRO
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Anh Phòng 402 | LINE | Phân thân chi thuật! Chia ra mười đứa chép hộ tao đề cương Lý! |  |  | 002 |  |  |
| `002` | Thẻ chữ | CARD | (Sĩ tử phòng 402 quấn vỏ chăn con công, tay kết ấn chĩa vào cột dây phơi.) |  |  | 003 |  |  |
| `003` | Anh Phòng 402 | LINE | Đề Tích phân năm nay đã bị ta phong ấn bằng ấn chú gia truyền! |  |  | CG:WIBU |  |  |
| `004` | Tùng | CHOICE `WIBU` | Chắp tay bái sư xin bí kíp thi Toán |  | `spirit+=12` | 006 |  |  |
| `005` | Tùng | CHOICE `WIBU` | Nhắc khẽ: "Bà Sáu sắp tưởng trộm vỏ chăn kìa anh" |  | `spirit+=10` | 007 |  |  |
| `006` | Anh Phòng 402 | LINE | Khá lắm đồng môn! Nhận lấy công lực rồi về phòng úp mì học bài đi! |  |  | 008 |  |  |
| `007` | Anh Phòng 402 | LINE | Độn thổ chi thuật! Anh rút về phòng luyện nốt tập Bảy Viên Bi Rồng đây! |  |  | 008 |  |  |
| `008` | Tùng (nghĩ) | THOUGHT | *Chắc ông anh này ôn thi cả tháng rồi nên mới ngộ truyện tranh thế này.* |  | `album+=MEME_PHAP_SU_WIBU` | END |  | meme `MEME_PHAP_SU_WIBU` |

### `D01_VNET`: Hồi 1: Bốt điện thoại (S03)

- **Kích hoạt:** Bấm E vào bốt V-NÉT, Thứ Hai
- **Địa điểm:** LOC_NGO199
- **Quest:** `S03_VNET_BOOTH`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Bốt V-NÉT. Chủ nhật quay lại đây.* |  | `flag+=seen_vnet_booth; notebook+=NOTE_SUNDAY_CALL` | END |  |  |

### `D01_CHUTAM_CLOSED`: Hồi 1: Tiệm cầm đồ đóng cửa

- **Kích hoạt:** Bấm E vào cửa tiệm Chú Tám, Thứ Hai
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | "CẦM ĐỒ – LÃI SUẤT TÌNH CẢM. Thứ Hai nghỉ." |  |  | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *Lãi suất tình cảm. Chắc tính bằng nước mắt.* |  |  | END |  |  |

### `D01_REACH`: Hồi 1: Biển nội quy

- **Kích hoạt:** Đi tới cổng xóm trọ
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q01_MAIN_FIND_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `000` | — | JUMP |  | `flag:heard_tien404 && flag:took_flyer_room` |  | 001 | 004 | Chưa hỏi đường hoặc chưa có tờ rơi thì chưa vào được |
| `001` | — | JUMP |  | `clock>17:00` | `flag+=late_after_17h` | 002 | 002 |  |
| `002` | Thẻ chữ | CARD | NỘI QUY: KHÔNG NẤU ĂN TRONG PHÒNG. KHÔNG CẮM ĐIỆN QUÁ TẢI. KHÔNG ĐƯA NGƯỜI LẠ VỀ. |  | `flag+=reached_xomtro; quest:done:Q01_MAIN_FIND_ROOM; quest:start:Q02_A_INSPECT_ROOM` | 003 |  |  |
| `003` | Tùng (nghĩ) | THOUGHT | *Ba điều cấm. Chắc ai cũng làm đủ cả ba.* |  |  | D02_BASAU_GREET_001 |  |  |
| `004` | Tùng (nghĩ) | THOUGHT | *Khoan. Hỏi đường với xem tờ rơi cho đủ đã.* |  |  | END |  |  |

### `D02_BASAU_GREET`: Hồi 2: Bà Sáu và phòng 405

- **Kích hoạt:** Tự chạy sau D01_REACH
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Sáu | LINE | Giờ này mới đến? Quá 5 giờ rồi, phòng không bớt một đồng nào đâu! | `flag:late_after_17h` |  | 003 | 002 |  |
| `002` | Bà Sáu | LINE | Thuê phòng hả? Vào đây, vào đây. Phòng đẹp nhất dãy. |  |  | 003 |  |  |
| `003` | Bà Sáu | LINE | Phòng 405 đây. Đúng phòng trên tờ rơi. |  |  | 004 |  |  |
| `004` | Bà Sáu | LINE | Có cậu đi xe buýt 32 hẹn tí nữa qua xem. |  |  | 005 |  | Tuyến buýt 32: cần kiểm chứng; trong game là Bà Sáu chém gió |
| `005` | Bà Sáu | LINE | Cháu đặt năm mươi nghìn giữ chỗ thì bà để cho. |  |  | CG:DEPOSIT |  |  |
| `006` | Tùng | CHOICE `DEPOSIT` | Dạ, cháu đặt luôn ạ. (50.000đ) | `money>=50000` | `money-=50000; flag+=took_deposit_trap` | 008 |  |  |
| `007` | Tùng | CHOICE `DEPOSIT` | Cho cháu xem đã ạ. |  |  | 009 |  |  |
| `008` | Bà Sáu | LINE | Thế là phải. Cứ xem thoải mái. |  |  | 010 |  |  |
| `009` | Bà Sáu | LINE | Xem thì xem. Nhanh lên, người ta sắp đến. |  |  | 010 |  |  |
| `010` | Tùng (nghĩ) | THOUGHT | *Phòng trên giấy và phòng ngoài đời là hai phòng.* |  |  | END |  |  |

### `D02_BASAU_IDLE`: Hồi 2: Bà Sáu (lần sau)

- **Kích hoạt:** Bấm E vào Bà Sáu
- **Địa điểm:** LOC_XOMTRO
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Sáu | LINE | Phòng 404 bên phải đấy. Tự quét dọn cho sạch nhé! | `flag:rented_404` |  | END | 002 |  |
| `002` | Bà Sáu | LINE | Xem phòng 405 bên trái đi cháu, nhanh kẻo người ta đến! |  |  | END |  |  |

### `D02_INSPECT_WINDOW`: Hồi 2: Soi lỗi (bắt buộc)

- **Kích hoạt:** Soi F vào window ở phòng 405
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Nhìn ra hồ thì chịu. Nhìn ra tường thì có.* |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Gió lùa qua khe, mát hơn quạt. |  | `flag+=insp_window; time+=5` | 003 |  |  |
| `003` | — | JUMP |  | `flag:insp_window && flag:insp_painting && flag:insp_meter && !flag:insp_done` |  | D02_INSPECT_DONE_001 | END |  |

### `D02_INSPECT_PAINTING`: Hồi 2: Soi lỗi (bắt buộc)

- **Kích hoạt:** Soi F vào painting ở phòng 405
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Tranh "Sống Chậm". Sau tranh là vết mốc to bằng cái mâm.* |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Tranh phong thủy đấy. Treo vào là học vào đầu. |  | `flag+=insp_painting; time+=5` | 003 |  |  |
| `003` | — | JUMP |  | `flag:insp_window && flag:insp_painting && flag:insp_meter && !flag:insp_done` |  | D02_INSPECT_DONE_001 | END |  |

### `D02_INSPECT_METER`: Hồi 2: Soi lỗi (bắt buộc)

- **Kích hoạt:** Soi F vào meter ở phòng 405
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Chưa cắm gì. Công tơ quay như chong chóng.* |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Nó quay cho vui. Bà tính tiền điện theo đầu người. |  | `flag+=insp_meter; time+=5` | 003 |  |  |
| `003` | — | JUMP |  | `flag:insp_window && flag:insp_painting && flag:insp_meter && !flag:insp_done` |  | D02_INSPECT_DONE_001 | END |  |

### `D02_INSPECT_FAN`: Hồi 2: Soi lỗi (tùy chọn)

- **Kích hoạt:** Soi F vào fan ở phòng 405
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Quạt trần. Không có dây điện.* |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Quạt để ngắm. Ngắm cũng thấy mát. |  | `flag+=insp_fan; time+=5; spirit+=3` | 003 |  |  |
| `003` | — | JUMP |  | `flag:insp_window && flag:insp_painting && flag:insp_meter && !flag:insp_done` |  | D02_INSPECT_DONE_001 | END |  |

### `D02_INSPECT_ROOF`: Hồi 2: Soi lỗi (tùy chọn)

- **Kích hoạt:** Soi F vào roof ở phòng 405
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Mái fibro. Sờ vào như sờ nồi cơm.* |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Mùa đông ấm lắm. |  | `flag+=insp_roof; time+=5; spirit+=3` | 003 |  |  |
| `003` | — | JUMP |  | `flag:insp_window && flag:insp_painting && flag:insp_meter && !flag:insp_done` |  | D02_INSPECT_DONE_001 | END |  |

### `D02_INSPECT_DONE`: Hồi 2: Ảo thật đấy

- **Kích hoạt:** Đủ 3 lỗi bắt buộc
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_A_INSPECT_ROOM`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Ảo thật đấy.* |  | `flag+=insp_done; album+=MEME_AO_THAT` | 002 |  | meme `MEME_AO_THAT` |
| `002` | Tùng | LINE | Bà ơi, phòng này khác tờ rơi quá ạ. |  |  | 003 |  |  |
| `003` | Bà Sáu | LINE | Ảnh chỉ mang tính minh họa. |  |  | 004 |  |  |
| `004` | Bà Sáu | LINE | Thôi được. Phòng bên cạnh y hệt, một trăm rưỡi. Hơi bừa tí. |  |  | 005 |  |  |
| `005` | Bà Sáu | LINE | Cháu tự quét thì bà tính một trăm rưỡi. Không thì hai trăm. |  |  | 006 |  |  |
| `006` | Tùng | LINE | Cháu lên đây để học, không phải để thuê phòng đẹp. Cháu quét ạ. |  | `quest:done:Q02_A_INSPECT_ROOM; quest:start:Q02_B_NEGOTIATE` | D02_NEGOTIATE_001 |  |  |

### `D02_NEGOTIATE`: Hồi 2: Một tháng nhà, một tháng cọc

- **Kích hoạt:** Tự chạy sau D02_INSPECT_DONE
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_B_NEGOTIATE`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Sáu | LINE | Một tháng tiền nhà, một tháng cọc. Ba trăm. |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Thằng ở trước đi nửa đêm, bà còn chưa thu được tiền điện. Bà sợ rồi. |  |  | 003 |  |  |
| `003` | Tùng | LINE | Thế năm mươi nghìn giữ chỗ của cháu ạ? | `flag:took_deposit_trap` |  | 004 | CG:RENT |  |
| `004` | Bà Sáu | LINE | Tiền giữ chỗ là giữ phòng 405. Cháu không lấy 405 thì thôi. |  |  | 005 |  |  |
| `005` | Tùng (nghĩ) | THOUGHT | *Còn đúng cái nịt!* |  | `album+=MEME_CAI_NIT` | CG:RENT |  | meme `MEME_CAI_NIT`; Hiệu ứng dây chun đỏ bật ra khỏi ví |
| `006` | Tùng | CHOICE `RENT` | Dạ, cháu gửi bà ba trăm. (300.000đ) |  | `money-=300000; flag+=rented_404; time+=15` | 010 |  |  |
| `007` | Tùng | CHOICE `RENT` | Cháu nghe nói thằng 404 bỏ trốn tiền điện... Bà bớt cho cháu tí cọc ạ? | `flag:got_baba_tip && !flag:late_after_17h` | `money-=280000; rel_basau-=1; flag+=used_baba_tip; flag+=rented_404; time+=15` | 008 |  |  |
| `008` | Bà Sáu | LINE | Ai bảo cháu thế? Bà Ba chứ gì. |  |  | 009 |  |  |
| `009` | Bà Sáu | LINE | Thôi, bớt hai chục cọc. Hai trăm tám. Lần sau đừng nghe bà ấy. |  |  | 010 |  |  |
| `010` | Bà Sáu | LINE | Chìa đây. Phòng 404. Tự quét. |  | `item+=item_key_404; quest:done:Q02_B_NEGOTIATE; quest:start:Q02_C_CLEAN_404` | 011 |  |  |
| `011` | Tùng (nghĩ) | THOUGHT | *Phòng của thằng Tiến.* |  |  | END |  |  |

### `D02_CLEAN_NOODLE`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Vỏ mì. Mười hai cái. Thằng Tiến đúng là cao thủ mì tôm.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_SOCKS`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Cái tất này tự đứng được.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_OUTLINE`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Đề cương lò Thầy Chín. Mốc từ trang một.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_WEB`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Con nhện này ở đây lâu hơn mình sẽ ở.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_BOTTLE`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Chai nước. Không dám mở.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_CANDY`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Giấy kẹo lạc. Ở quê cũng có kẹo này.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_BOWL`: Hồi 2: Dọn rác

- **Kích hoạt:** Bấm E vào món rác
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Bát bẩn. Có lẽ từng là bát mì.* |  | `clean_count+=1; time+=5` | 002 |  |  |
| `002` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_CLEAN_ROACH`: Hồi 2: Con gián (bấm E 3 lần)

- **Kích hoạt:** Bấm E vào con gián
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | — | JUMP |  |  | `roach_tries+=1` | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *Nó chạy sang góc kia! Đập tiếp!* | `roach_tries==1` |  | END | 003 |  |
| `003` | Tùng (nghĩ) | THOUGHT | *Nó lại chạy! Đập thêm phát nữa!* | `roach_tries==2` |  | END | 004 |  |
| `004` | Tùng (nghĩ) | THOUGHT | *Thôi. Coi như bạn cùng phòng.* |  | `clean_count+=1; time+=5` | 005 |  |  |
| `005` | — | JUMP |  | `clean_count>=8` |  | D02_CLEAN_DONE_001 | END |  |

### `D02_RELIC_NOTE`: Hồi 2: Di vật 1, giấy nhắc cầu dao

- **Kích hoạt:** Lộ ra khi dọn bát bẩn (dán gầm bàn)
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | "Đừng cắm bếp lò xo cùng lúc với quạt. Nhảy cầu dao cả dãy. Bà Sáu lên trong 15 giây." |  |  | CG:NOTE |  |  |
| `002` | Tùng | CHOICE `NOTE` | Đọc kỹ, chép vào Sổ Tay |  | `flag+=read_breaker_note; notebook+=NOTE_BREAKER; time+=5` | 004 |  |  |
| `003` | Tùng | CHOICE `NOTE` | Vứt vào túi rác |  |  | 005 |  |  |
| `004` | Tùng (nghĩ) | THOUGHT | *Chữ này quen quen.* |  |  | END |  |  |
| `005` | Tùng (nghĩ) | THOUGHT | *Ai rảnh mà đọc giấy dán gầm bàn.* |  |  | END |  |  |

### `D02_RELIC_TEST`: Hồi 2: Di vật 2, bài Toán 3 điểm

- **Kích hoạt:** Lộ ra khi dọn đề cương mốc
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | Bài kiểm tra Toán – Lò Thầy Chín. Điểm: 3. Tên: T... (phần còn lại bị xé) |  | `flag+=found_math_test; item+=item_math_test` | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *T... như Tùng. Điềm gở.* |  |  | END |  |  |

### `D02_RELIC_LETTER`: Hồi 2: Di vật 3, lá thư viết dở

- **Kích hoạt:** Nằm trên bàn, trên đường dọn chính (luôn thấy)
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | "Bố mẹ ơi, phòng con rộng lắm, có cửa sổ nhìn ra hồ. Ngày nào con cũng học đến 12 giờ đêm. Thầy khen con..." |  |  | 002 |  |  |
| `002` | Thẻ chữ | CARD | (Chữ ký nhòe nước.) |  |  | 003 |  | Camera tự quay sang cửa sổ: bức tường gạch |
| `003` | Tùng (nghĩ) | THOUGHT | *Y như thư thằng Tí. Chắc ở Hà Nội ai cũng viết thế.* |  | `flag+=read_letter` | CG:LETTER |  |  |
| `004` | Tùng | CHOICE `LETTER` | Gấp lại, cất vào balo |  | `flag+=kept_letter; item+=item_letter` | 006 |  |  |
| `005` | Tùng | CHOICE `LETTER` | Vứt đi |  |  | 007 |  |  |
| `006` | Tùng (nghĩ) | THOUGHT | *Thư của ai thì trả người ấy.* |  |  | END |  |  |
| `007` | Tùng (nghĩ) | THOUGHT | *Thư không gửi thì cũng là rác.* |  |  | END |  |  |

### `D02_USE_MONEY`: Hồi 2: Tờ 10.000đ

- **Kích hoạt:** Lộ ra khi dọn tất (gầm giường)
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Mười nghìn kẹt gầm giường. Cảm ơn người lạ.* |  | `money+=10000` | END |  |  |

### `D02_USE_FAN`: Hồi 2: Quạt con cóc

- **Kích hoạt:** Lộ ra khi dọn mạng nhện
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Quạt con cóc. Kêu như con cóc thật.* |  | `item+=item_fan` | END |  |  |

### `D02_USE_STOVE`: Hồi 2: Bếp lò xo

- **Kích hoạt:** Lộ ra khi dọn chai nước
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Bếp lò xo. Nội quy cấm. Thế là có ích.* |  | `item+=item_coil_stove` | END |  |  |

### `D02_CLEAN_DONE`: Hồi 2: Dọn xong

- **Kích hoạt:** clean_count đạt 8
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_C_CLEAN_404`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Sạch rồi. Đã 21 giờ — ngoài cổng đang ồn ào, ra lấy nước sôi úp mì luôn.* |  | `quest:done:Q02_C_CLEAN_404; quest:start:Q02_D_FIRST_NIGHT; set:clock=21:00` | END |  |  |

### `D02_NIGHT_THERMOS`: Đêm đầu: phích nước

- **Kích hoạt:** Bấm E vào phích Bình Minh ở bể nước
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_D_FIRST_NIGHT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Linh | LINE | Nước sôi trong phích ấy em. Lấy xong nhớ đổ đầy cho chị. |  | `flag+=got_hot_water` | END |  | Giọng vọng từ phòng 403 |

### `D02_NIGHT_NOODLE`: Đêm đầu: gói mì đầu tiên

- **Kích hoạt:** Bấm E vào balo sau khi có nước sôi
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_D_FIRST_NIGHT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Gói mì đầu tiên. Mẹ gói.* |  | `noodle_count+=1; hunger+=35; item-=item_noodle_pack` | END |  |  |

### `D02_NIGHT_JAR`: Đêm đầu: lọ muối vừng

- **Kích hoạt:** Bấm E vào lọ muối vừng
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_D_FIRST_NIGHT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Trong nắp lọ: một tờ 50.000đ gấp tư, và một mẩu giấy.) |  |  | 002 |  |  |
| `002` | Thẻ chữ | CARD | "Đừng để bố biết. Ăn uống cho đủ." |  | `money+=50000; flag+=found_mom_money` | 003 |  | Chữ mẹ, texture viết tay |
| `003` | Tùng (nghĩ) | THOUGHT | *Mẹ vặn nắp lâu thế là vì cái này.* |  |  | END |  |  |

### `D02_NIGHT_BED`: Đêm đầu: nằm xuống (kết demo v0.1)

- **Kích hoạt:** Bấm E vào giường khi đã ăn mì và mở lọ
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q02_D_FIRST_NIGHT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `000` | — | JUMP |  | `item:item_fan` |  | 004 | 005 | Chưa nhặt quạt thì chưa ngủ |
| `004` | — | JUMP |  | `flag:read_letter` |  | 007 | 006 | Chưa xem lá thư thì chưa ngủ |
| `007` | — | JUMP |  | `noodle_count>=1` |  | 008 | 009 |  |
| `008` | — | JUMP |  | `flag:found_mom_money` |  | 001 | 010 |  |
| `001` | Thẻ chữ | CARD | (Qua tường: tiếng đài cassette phòng 403, tiếng chị Linh đọc đề cương, tiếng anh Tuấn ngáy.) |  |  | 002 |  | Nhạc tự làm hoặc CC0, không dùng bài có bản quyền |
| `002` | Tùng (nghĩ) | THOUGHT | *Chắc thằng Tiến cũng từng nằm đúng chỗ này.* |  |  | 003 |  |  |
| `003` | Thẻ chữ | CARD | Còn 6 ngày. Còn một cuộc gọi. |  | `quest:done:Q02_D_FIRST_NIGHT; event:NIGHT; event:END_DEMO_OR_CONTINUE` | END |  |  |
| `005` | Tùng (nghĩ) | THOUGHT | *Nóng thế này, kiếm cái quạt đã.* |  |  | END |  |  |
| `006` | Tùng (nghĩ) | THOUGHT | *Trên bàn còn tờ giấy viết dở. Xem đã.* |  |  | END |  |  |
| `009` | Tùng (nghĩ) | THOUGHT | *Bụng còn rỗng. Kiếm nước sôi úp mì đã.* |  |  | END |  |  |
| `010` | Tùng (nghĩ) | THOUGHT | *Còn lọ muối vừng mẹ gói chưa mở. Mở ra xem đã.* |  |  | END |  |  |

### `T_CAL_TUE`: Xé lịch

- **Kích hoạt:** Bấm để xé tờ lịch
- **Địa điểm:** Thẻ chữ
- **Quest:** `T_CAL_TUE_WED`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | THỨ BA. Ngày đầu đi lò. Đến lúc 5h15. Thầy đến lúc 7h. | `money>=30000` | `set:day=2; money-=30000; noodle_count+=1` | T_CAL_WED_001 | 002 |  |
| `002` | Thẻ chữ | CARD | THỨ BA. Ngày đầu đi lò. Đến lúc 5h15. Thầy đến lúc 7h.<br>(Hết tiền. Ăn mì cả ngày. Ghi nợ cô Tư.) | `debt_cotu_meals<3` | `set:day=2; set:money=0; noodle_count+=1; spirit-=10; event:CAL_SHORTFALL` | T_CAL_WED_001 | 003 |  |
| `003` | Thẻ chữ | CARD | THỨ BA. Ngày đầu đi lò. Đến lúc 5h15. Thầy đến lúc 7h.<br>(Hết tiền. Sổ cô Tư đã đủ ba bữa.) |  | `set:day=2; set:money=0; noodle_count+=1; spirit-=10` | 004 |  | Đã nợ đủ 3 bữa: réo tên thay cho ghi nợ |
| `004` | Cô Tư | LINE | TÙNG! PHÒNG 404 NHÀ BÀ SÁU! NỢ CÔ BA BỮA RỒI ĐẤY NHÁ! |  | `spirit-=30; flag+=cotu_shouted` | T_CAL_WED_001 |  |  |

### `T_CAL_WED`: Xé lịch

- **Kích hoạt:** Bấm để xé tờ lịch
- **Địa điểm:** Thẻ chữ
- **Quest:** `T_CAL_TUE_WED`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | THỨ TƯ. Ăn mì lần thứ ba. Bắt đầu thấy mì có vị. | `money>=30000` | `set:day=3; money-=30000; noodle_count+=1` | D03_LO_001 | 002 |  |
| `002` | Thẻ chữ | CARD | THỨ TƯ. Ăn mì lần thứ ba. Bắt đầu thấy mì có vị.<br>(Hết tiền. Ăn mì cả ngày. Ghi nợ cô Tư.) | `debt_cotu_meals<3` | `set:day=3; set:money=0; noodle_count+=1; spirit-=10; event:CAL_SHORTFALL` | D03_LO_001 | 003 |  |
| `003` | Thẻ chữ | CARD | THỨ TƯ. Ăn mì lần thứ ba. Bắt đầu thấy mì có vị.<br>(Hết tiền. Sổ cô Tư đã đủ ba bữa.) |  | `set:day=3; set:money=0; noodle_count+=1; spirit-=10` | 004 |  | Đã nợ đủ 3 bữa: réo tên thay cho ghi nợ |
| `004` | Cô Tư | LINE | TÙNG! PHÒNG 404 NHÀ BÀ SÁU! NỢ CÔ BA BỮA RỒI ĐẤY NHÁ! |  | `spirit-=30; flag+=cotu_shouted` | D03_LO_001 |  |  |

### `D03_RAIN`: Đêm mưa dột

- **Kích hoạt:** Tự chạy sau khi phân xử cho phòng 403, đêm Thứ Năm
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q03_F_ROOM403`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Nửa đêm. Mái fibro kêu rào rào như đổ sỏi.) |  | `set:clock=23:30; goto:LOC_ROOM404` | 002 |  | Hiệu ứng mưa: chớp, sấm, nước dột |
| `002` | Thẻ chữ | CARD | (Dột hai chỗ: đầu giường, và đúng chồng đề cương. Cả phòng có một cái bát.) |  |  | CG:RAIN |  |  |
| `003` | Tùng | CHOICE `RAIN` | Hứng chỗ đề cương. Mình nằm né sang bên. |  | `spirit-=10` | 006 |  |  |
| `004` | Tùng | CHOICE `RAIN` | Hứng chỗ giường. Ngủ cái đã. |  | `spirit+=5` | 007 |  |  |
| `005` | Tùng | CHOICE `RAIN` | Gõ tường, mượn phòng 403 cái chậu. |  | `rel_403+=1; spirit-=5` | 008 |  | Cơ hội thứ hai với phòng 403 nếu đã nói "Nhà em bao việc!" |
| `006` | Tùng (nghĩ) | THOUGHT | *Vở khô là được. Người ướt thì phơi.* |  |  | 013 |  |  |
| `007` | Thẻ chữ | CARD | (Tờ công thức Lý nhòe dần thành một cái hồ.) |  |  | 013 |  | Nhắc lại "cửa sổ nhìn ra hồ" |
| `008` | — | JUMP |  | `rel_403>=2` |  | 009 | 011 |  |
| `009` | Linh | LINE | Cầm lấy! Bên này mới dột có ba chỗ. |  |  | 010 |  |  |
| `010` | Tuấn | LINE | Nhà có bốn cái chậu, lời hơn! |  |  | 013 |  |  |
| `011` | Linh | LINE | Nhà chị cũng bao việc! |  |  | 012 |  |  |
| `012` | Thẻ chữ | CARD | (Cửa hé ra. Một cái chậu nhôm được đẩy sang.) |  |  | 013 |  |  |
| `013` | Tùng (nghĩ) | THOUGHT | *Mưa thế này, lúa ở nhà gặt kịp chưa?* |  | `flag+=worried_rice` | D03_ROOM403_025 |  | Trả lại D00_OPENING_012-013: áp thấp, lúa chưa gặt |

### `T_CAL_FRI`: Xé lịch

- **Kích hoạt:** Bấm để xé tờ lịch
- **Địa điểm:** Thẻ chữ
- **Quest:** `T_CAL_FRI_SAT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | THỨ SÁU. Phòng 403 làm lành. Lần thứ năm. | `money>=30000` | `set:day=5; money-=30000; noodle_count+=1` | T_CAL_SAT_001 | 002 |  |
| `002` | Thẻ chữ | CARD | THỨ SÁU. Phòng 403 làm lành. Lần thứ năm.<br>(Hết tiền. Ăn mì cả ngày. Ghi nợ cô Tư.) | `debt_cotu_meals<3` | `set:day=5; set:money=0; noodle_count+=1; spirit-=10; event:CAL_SHORTFALL` | T_CAL_SAT_001 | 003 |  |
| `003` | Thẻ chữ | CARD | THỨ SÁU. Phòng 403 làm lành. Lần thứ năm.<br>(Hết tiền. Sổ cô Tư đã đủ ba bữa.) |  | `set:day=5; set:money=0; noodle_count+=1; spirit-=10` | 004 |  | Đã nợ đủ 3 bữa: réo tên thay cho ghi nợ |
| `004` | Cô Tư | LINE | TÙNG! PHÒNG 404 NHÀ BÀ SÁU! NỢ CÔ BA BỮA RỒI ĐẤY NHÁ! |  | `spirit-=30; flag+=cotu_shouted` | T_CAL_SAT_001 |  |  |

### `T_CAL_SAT`: Xé lịch

- **Kích hoạt:** Bấm để xé tờ lịch
- **Địa điểm:** Thẻ chữ
- **Quest:** `T_CAL_FRI_SAT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | THỨ BẢY. Giặt áo. Phơi. Mưa. Giặt lại. | `money>=30000` | `set:day=6; money-=30000; noodle_count+=1` | D04_SAT_001 | 002 |  |
| `002` | Thẻ chữ | CARD | THỨ BẢY. Giặt áo. Phơi. Mưa. Giặt lại.<br>(Hết tiền. Ăn mì cả ngày. Ghi nợ cô Tư.) | `debt_cotu_meals<3` | `set:day=6; set:money=0; noodle_count+=1; spirit-=10; event:CAL_SHORTFALL` | D04_SAT_001 | 003 |  |
| `003` | Thẻ chữ | CARD | THỨ BẢY. Giặt áo. Phơi. Mưa. Giặt lại.<br>(Hết tiền. Sổ cô Tư đã đủ ba bữa.) |  | `set:day=6; set:money=0; noodle_count+=1; spirit-=10` | 004 |  | Đã nợ đủ 3 bữa: réo tên thay cho ghi nợ |
| `004` | Cô Tư | LINE | TÙNG! PHÒNG 404 NHÀ BÀ SÁU! NỢ CÔ BA BỮA RỒI ĐẤY NHÁ! |  | `spirit-=30; flag+=cotu_shouted` | D04_SAT_001 |  |  |

### `D03_LO`: Hồi 3: Lò Thầy Chín

- **Kích hoạt:** Sau T_CAL_WED
- **Địa điểm:** LOC_LO
- **Quest:** `Q03_A_LO_MORNING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | THỨ NĂM. 5:30. Lò Thầy Chín. |  | `set:day=4; set:clock=05:30; event:NEW_DAY; quest:start:Q03_A_LO_MORNING; quest:done:T_CAL_TUE_WED; goto:LOC_LO` | 002 |  |  |
| `002` | Thầy Chín | LINE | Trật tự! Hôm nay nộp năm mươi nghìn tiền đề cương. Không nộp thì chép tay. |  |  | 003 |  |  |
| `003` | Học sinh | LINE | Thầy ơi, có hóa đơn không ạ? |  |  | 004 |  |  |
| `004` | Thầy Chín | LINE | Ở đây chúng tôi không làm thế! |  | `album+=MEME_KHONG_LAM_THE` | CG:OUTLINE |  | meme `MEME_KHONG_LAM_THE` |
| `005` | Tùng | CHOICE `OUTLINE` | Nộp 50.000đ | `money>=50000` | `money-=50000; flag+=bought_outline` | 007 |  |  |
| `006` | Tùng | CHOICE `OUTLINE` | Chép tay |  | `spirit-=15` | 008 |  |  |
| `007` | Tùng (nghĩ) | THOUGHT | *Năm mươi nghìn. Mười sáu bữa cơm đậu.* |  |  | 009 |  |  |
| `008` | Tùng (nghĩ) | THOUGHT | *Chép thì chép. Tay mình cũng là tay.* |  |  | 009 |  |  |
| `009` | Tùng (nghĩ) | THOUGHT | *Đậu 99%. Một phần trăm còn lại chắc đang ngủ bàn đầu.* | `flag:took_flyer_lo99` | `spirit+=5` | 010 |  |  |
| `010` | — | JUMP |  |  | `event:MINIGAME_LO` | END |  | Mini-game 90 giây. Thắng chạy D03_LO_WIN, thua chạy D03_LO_LOSE |

### `D03_LO_WIN`: Hồi 3: mini-game thắng

- **Kích hoạt:** Kết quả mini-game
- **Địa điểm:** LOC_LO
- **Quest:** `Q03_A_LO_MORNING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thầy Chín | LINE | Bàn ba chép đủ. Được. |  | `spirit+=5; quest:done:Q03_A_LO_MORNING` | D03_MEETTI_001 |  |  |

### `D03_LO_LOSE`: Hồi 3: mini-game thua

- **Kích hoạt:** Kết quả mini-game
- **Địa điểm:** LOC_LO
- **Quest:** `Q03_A_LO_MORNING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thầy Chín | LINE | Bàn ba ngủ gật! Đứng lên! |  | `spirit-=10; quest:done:Q03_A_LO_MORNING` | D03_MEETTI_001 |  |  |

### `D03_MEETTI`: Hồi 3: Bùi Văn Tiến!

- **Kích hoạt:** Sau mini-game
- **Địa điểm:** LOC_LO
- **Quest:** `Q03_B_MEET_TI`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Bàn đầu. Đứa ngủ chảy nước miếng lên đề cương.* |  | `quest:start:Q03_B_MEET_TI` | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *Tí?!* |  |  | CG:WAKE |  |  |
| `003` | Tùng | CHOICE `WAKE` | Khều vai đánh thức |  | `rel_ti+=1; flag+=woke_ti` | 005 |  |  |
| `004` | Tùng | CHOICE `WAKE` | Kệ nó |  |  | 010 |  |  |
| `005` | Tí | LINE | Hả? Gì? |  |  | 006 |  |  |
| `006` | Tí | LINE | ...Tùng? |  |  | 007 |  |  |
| `007` | Tí | LINE | Suỵt! Ở đây tao là Tiến. Mày đừng gọi tao là Tí. |  |  | 008 |  |  |
| `008` | Tí | LINE | Cầm lấy. Đề tủ. Thầy hay ra. |  | `spirit+=10; item+=item_de_tu` | 009 |  |  |
| `009` | Tùng (nghĩ) | THOUGHT | *Tiến 404. Là nó thật.* |  | `quest:done:Q03_B_MEET_TI; quest:start:Q03_C_BENCH_TALK` | D03_BENCH_001 |  |  |
| `010` | Thầy Chín | LINE | Bùi Văn Tiến! Bàn đầu! Lên bảng! |  |  | 011 |  |  |
| `011` | Thẻ chữ | CARD | (Cả lớp cười. Tí đứng dậy, mặt đỏ lựng, liếc thấy Tùng.) |  | `spirit+=20; rel_ti-=1` | 012 |  |  |
| `012` | Tùng (nghĩ) | THOUGHT | *Bùi Văn Tiến. Tiến 404. Tí.* |  | `quest:done:Q03_B_MEET_TI; quest:start:Q03_C_BENCH_TALK` | D03_BENCH_001 |  |  |

### `D03_BENCH`: Hồi 3: Ghế băng (cảnh trọng tâm)

- **Kích hoạt:** Sau D03_MEETTI, bấm E vào ghế băng
- **Địa điểm:** LOC_LO
- **Quest:** `Q03_C_BENCH_TALK`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | Trưa. Lớp về hết. Tí vẫn ngồi. |  | `set:clock=11:30; goto:LOC_LO_BENCH` | 002 |  |  |
| `002` | Tí | LINE | Mày ở đâu? |  |  | 003 |  |  |
| `003` | Tùng | LINE | Ngõ 199. Nhà bà Sáu. Phòng 404. |  |  | 004 |  |  |
| `004` | Tí | LINE | ... |  |  | 005 |  |  |
| `005` | Tí | LINE | Phòng đấy nóng lắm. |  |  | CG:BENCH1 |  |  |
| `006` | Tùng | CHOICE `BENCH1` | Đưa lại lá thư | `flag:kept_letter` | `rel_ti+=2; item-=item_letter` | 009 |  |  |
| `007` | Tùng | CHOICE `BENCH1` | Sao mày bỏ đi? |  | `rel_ti+=1` | 012 |  |  |
| `008` | Tùng | CHOICE `BENCH1` | Cửa sổ nhìn ra hồ cơ đấy. |  | `rel_ti-=1` | 014 |  |  |
| `009` | Thẻ chữ | CARD | (Tí đọc. Im lặng rất lâu.) |  |  | 010 |  |  |
| `010` | Tí | LINE | Tao viết lá thứ mười mấy rồi. Lá nào cũng có cái hồ. |  |  | 011 |  |  |
| `011` | Tí | LINE | Lá này tao không gửi. Viết đến đoạn thầy khen thì tao không viết nổi nữa. |  |  | 016 |  |  |
| `012` | Tí | LINE | Hết tiền. Nóng. Sợ. |  |  | 013 |  |  |
| `013` | Tí | LINE | Giờ tao ở ghép năm đứa gần chợ. Được cái rẻ. |  |  | 016 |  |  |
| `014` | Tí | LINE | Ờ. Hồ. Bể nước nhà bà Sáu ấy. |  |  | 015 |  |  |
| `015` | Tí | LINE | Mày cười đi. Mày tưởng mày hơn tao à? |  |  | 016 |  |  |
| `016` | Tùng | LINE | Bố tao bắt tao phải bằng mày. |  |  | 017 |  |  |
| `017` | Tí | LINE | Bằng tao? |  |  | 018 |  | Tí bật cười |
| `018` | Tí | LINE | Bố mày còn vay bố tao tiền đóng lò cho mày đấy. |  |  | 019 |  |  |
| `019` | Tí | LINE | Bố tao gửi thư ra lò, dặn tao kèm mày, kẻo mất tiền. |  | `flag+=knows_father_loan` | 020 |  |  |
| `020` | Tí | LINE | Mày tưởng chỉ mình tao giấu à? |  |  | 021 |  |  |
| `021` | Tùng (nghĩ) | THOUGHT | *Bố vay tiền... để mình được ngồi đây.* |  |  | 022 |  |  |
| `022` | Tí | LINE | Nói thật nhé. Tao chẳng muốn thi. | `rel_ti>=2` |  | 023 | 026 |  |
| `023` | Tí | LINE | Tao chỉ thích ngồi sửa đài. |  |  | 024 |  |  |
| `024` | Tí | LINE | Cái giấy dán gầm bàn là tao viết đấy. Dãy ấy đấu dây sai, tao biết từ hôm đầu. |  | `flag+=ti_dream_revealed` | 025 |  |  |
| `025` | Tí | LINE | Mà nói ra thì bố tao chết. |  |  | 026 |  |  |
| `026` | Tí | LINE | Chủ nhật mày gọi về nhà tao đúng không? |  |  | 027 |  |  |
| `027` | Tí | LINE | Đừng nói gì với bố tao. |  |  | CG:PROMISE |  |  |
| `028` | Tùng | CHOICE `PROMISE` | Ừ, tao không nói. |  | `flag+=promised_cover_ti` | 031 |  |  |
| `029` | Tùng | CHOICE `PROMISE` | Mày tự gọi về mà nói. |  |  | 033 |  |  |
| `030` | Tùng | CHOICE `PROMISE` | Tao chưa hứa được. |  |  | 039 |  |  |
| `031` | Tí | LINE | Ừ. Cảm ơn. |  |  | 032 |  |  |
| `032` | Tùng (nghĩ) | THOUGHT | *Hứa rồi. Giờ đến lượt mình giấu.* |  |  | 041 |  |  |
| `033` | — | JUMP |  | `rel_ti>=2` |  | 034 | 037 |  |
| `034` | Tí | LINE | ... |  |  | 035 |  |  |
| `035` | Tí | LINE | Chủ nhật tao ra bốt. Mày gọi xong thì cho tao mượn máy. |  | `flag+=ti_will_call` | 036 |  |  |
| `036` | Tùng (nghĩ) | THOUGHT | *Nó dám. Mình thì chưa chắc.* |  |  | 041 |  |  |
| `037` | Tí | LINE | Mày thì hiểu gì. |  |  | 038 |  |  |
| `038` | Thẻ chữ | CARD | (Tí đứng dậy bỏ đi.) |  |  | 041 |  |  |
| `039` | Tí | LINE | Tùy mày. |  |  | 040 |  |  |
| `040` | Tùng (nghĩ) | THOUGHT | *Chủ nhật tính sau.* |  |  | 041 |  |  |
| `041` | Thẻ chữ | CARD | Chiều. Đầu Ngõ 199. |  | `quest:done:Q03_C_BENCH_TALK; quest:start:Q03_D_AFTERNOON; set:clock=13:00; goto:LOC_NGO199` | END |  |  |

### `D_CHUTAM`: Tiệm cầm đồ Chú Tám (Thứ Năm, Chủ nhật)

- **Kích hoạt:** Bấm E vào Chú Tám
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q03_D_AFTERNOON`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Chú Tám | LINE | Vào đây cháu. Chú lấy lãi suất tình cảm thôi. |  |  | 002 |  |  |
| `002` | Chú Tám | LINE | Cần gì nào? |  |  | CG:PAWN |  |  |
| `003` | Tùng | CHOICE `PAWN` | Cầm quạt con cóc (+40.000đ) | `item:item_fan && !flag:pawn_fan` | `money+=40000; flag+=pawn_fan; item-=item_fan` | 010 |  |  |
| `004` | Tùng | CHOICE `PAWN` | Cầm đồng hồ Ca-Si-Ô (+30.000đ) | `!flag:pawn_watch` | `money+=30000; flag+=pawn_watch; event:HIDE_CLOCK` | 011 |  |  |
| `005` | Tùng | CHOICE `PAWN` | Cầm chứng minh thư (+80.000đ) | `!flag:pawn_cmt` |  | 013 |  |  |
| `006` | Tùng | CHOICE `PAWN` | Chuộc quạt (45.000đ) | `flag:pawn_fan && money>=45000` | `money-=45000; flag-=pawn_fan; item+=item_fan` | 018 |  |  |
| `007` | Tùng | CHOICE `PAWN` | Chuộc đồng hồ (35.000đ) | `flag:pawn_watch && money>=35000` | `money-=35000; flag-=pawn_watch; event:SHOW_CLOCK` | 018 |  |  |
| `008` | Tùng | CHOICE `PAWN` | Chuộc chứng minh thư (85.000đ) | `flag:pawn_cmt && money>=85000` | `money-=85000; flag-=pawn_cmt` | 018 |  |  |
| `009` | Tùng | CHOICE `PAWN` | Thôi cháu đi ạ. |  |  | 019 |  |  |
| `010` | Chú Tám | LINE | Quạt này kêu to thế, chú cho bốn chục. Tối nay nóng đấy nhé. |  |  | 002 |  |  |
| `011` | Chú Tám | LINE | Ca-Si-Ô thật này. Ba chục. |  |  | 012 |  |  |
| `012` | Tùng (nghĩ) | THOUGHT | *Bố mua cái này hôm mình đỗ cấp ba.* |  |  | 002 |  |  |
| `013` | Chú Tám | LINE | Chứng minh thư thì chú giữ được, nhưng cầm cái tên thì nặng lắm đấy. |  |  | 014 |  |  |
| `014` | Chú Tám | LINE | Chủ nhật nhớ chuộc. Tám mươi lăm nghìn. |  |  | CG:CMT |  | Cầm CMT có thể trái luật: chi tiết cần kiểm chứng, trong game là Chú Tám lách luật |
| `015` | Tùng | CHOICE `CMT` | Vẫn cầm |  | `money+=80000; flag+=pawn_cmt` | 017 |  |  |
| `016` | Tùng | CHOICE `CMT` | Thôi, cháu không cầm |  |  | 002 |  |  |
| `017` | Tùng (nghĩ) | THOUGHT | *Tên mình nằm trong ngăn kéo chú Tám.* |  |  | 002 |  |  |
| `018` | Chú Tám | LINE | Đồ của cháu đây. Lần sau đừng để chú giữ lâu. |  |  | 002 |  |  |
| `019` | Chú Tám | LINE | Cần thì quay lại. Chú mở đến tối. |  |  | END |  |  |

### `D03_TI_BIKE`: Hồi 3: Xe đạp Hòa Bình (S05)

- **Kích hoạt:** Soi F chiếc xe trên kệ tiệm Chú Tám
- **Địa điểm:** LOC_NGO199
- **Quest:** `S05_TI_BIKE`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Xe đạp Hòa Bình. Tem trường cấp ba ở quê.* |  |  | 002 |  |  |
| `002` | Chú Tám | LINE | Thằng Tiến cắm từ tháng trước. Chắc không chuộc. |  | `flag+=seen_ti_bike` | 003 |  |  |
| `003` | Tùng (nghĩ) | THOUGHT | *Nó cắm cả cái xe đi học.* |  |  | END |  |  |

### `D_BABA`: Quán Bà Ba (Thứ Năm, Chủ nhật)

- **Kích hoạt:** Bấm E vào Bà Ba từ Thứ Năm
- **Địa điểm:** LOC_NGO199
- **Quest:** không

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Ba | LINE | Lại đây. Mặt cháu hôm nay như đi đưa đám. | `day==4` |  | CG:BABA | 002 |  |
| `002` | Bà Ba | LINE | Chủ nhật rồi. Gọi về nhà chưa? |  |  | CG:BABA |  |  |
| `003` | Tùng | CHOICE `BABA` | Cho cháu cốc trà ạ. (1.000đ) | `day==4 && !flag:baba_tea_thu && money>=1000` | `money-=1000; rel_baba+=1; time+=15; flag+=baba_tea_thu` | 009 |  |  |
| `004` | Tùng | CHOICE `BABA` | Cho cháu cốc trà ạ. (1.000đ) | `day==7 && !flag:baba_tea_sun && money>=1000` | `money-=1000; rel_baba+=1; time+=15; flag+=baba_tea_sun` | 009 |  |  |
| `005` | Tùng | CHOICE `BABA` | Cháu trả nợ trà cho thằng Tiến ạ. (12.000đ) | `flag:knows_father_loan && !flag:paid_ti_tea && money>=12000` | `money-=12000; rel_baba+=2; flag+=paid_ti_tea` | 010 |  |  |
| `006` | Tùng | CHOICE `BABA` | Bán cho cháu thẻ A-Lô ạ. (5.000đ) | `day==7 && !flag:has_phone_card && money>=5000` | `money-=5000; flag+=has_phone_card` | 015 |  |  |
| `007` | Tùng | CHOICE `BABA` | Bà ơi... cháu không đủ tiền mua thẻ. | `day==7 && !flag:has_phone_card && money<5000` |  | 016 |  |  |
| `008` | Tùng | CHOICE `BABA` | Thôi cháu đi ạ. |  |  | 021 |  |  |
| `009` | Bà Ba | LINE | Uống đi. Trà đá không chữa được thi trượt, nhưng chữa được nóng. |  |  | 009a |  |  |
| `009a` | — | JUMP |  | `day==7 && rel_baba>=3 && !flag:saw_first_page` | `flag+=saw_first_page` | 009b | END |  |
| `009b` | Thẻ chữ | CARD | (Bà lật sổ về trang đầu. Giấy vàng, mực đã phai.) |  |  | 009c |  |  |
| `009c` | Bà Ba | LINE | Đứa đầu tiên bà ghi đây. Năm 85. |  |  | 009d |  |  |
| `009d` | Thẻ chữ | CARD | ("Hùng – 5 cốc." Chữ như gà bới.) |  |  | 009e |  | Bố Tùng tên Hùng. Game không nói thẳng, để người chơi tự nhận ra |
| `009e` | Bà Ba | LINE | Thi trượt, nó về quê ngay trong đêm. Năm cốc trà, bà có đòi đâu. |  |  | 009f |  | Giống hệt Tí bỏ phòng 404 lúc nửa đêm |
| `009f` | Tùng (nghĩ) | THOUGHT | *Chữ này... mình đang cầm một tờ trong túi.* |  |  | CG:HUNG |  |  |
| `009g` | Tùng | CHOICE `HUNG` | Cháu trả hộ người này ạ. (5.000đ) | `money>=5000` | `money-=5000; rel_baba+=1; flag+=paid_hung_tea` | 009i |  |  |
| `009h` | Tùng | CHOICE `HUNG` | Bà còn nhớ mặt người ta không ạ? |  | `spirit+=5` | 009k |  |  |
| `009i` | Bà Ba | LINE | Ơ hay. Đợi hai chục năm mới có đứa trả. |  |  | 009j |  |  |
| `009j` | Thẻ chữ | CARD | (Bà gạch. Nét bút run run.) |  |  | END |  |  |
| `009k` | Bà Ba | LINE | Nhớ chứ. Hỏi đường cũng không chịu ngồi, y như cháu. |  |  | END |  |  |
| `010` | Bà Ba | LINE | Cháu trả cho nó à? Cháu biết nó à? |  |  | 011 |  |  |
| `011` | Tùng | LINE | Dạ. Cùng làng ạ. |  |  | 012 |  |  |
| `012` | Bà Ba | LINE | Đứa nào nợ bà, bà ghi tên. Đứa nào đỗ về trả thì bà gạch. |  |  | 013 |  |  |
| `013` | Bà Ba | LINE | Sổ này bà ghi hai chục năm rồi. Gạch được nửa quyển. |  |  | 014 |  |  |
| `014` | Tùng (nghĩ) | THOUGHT | *Nửa quyển còn lại chắc vẫn đang ôn thi.* |  |  | END |  |  |
| `015` | Bà Ba | LINE | Thẻ năm nghìn đây. Nói ít thôi, thẻ hết nhanh lắm. |  | `obj:done:OBJ_BUY_CARD` | END |  |  |
| `016` | — | JUMP |  | `rel_baba>=3` |  | 017 | 018 |  |
| `017` | Bà Ba | LINE | Bà ghi vào sổ. Đỗ thì về trả. |  | `flag+=has_phone_card; flag+=baba_loan` | END |  |  |
| `018` | — | JUMP |  | `flag:pawn_watch` |  | 020 | 019 |  |
| `019` | Bà Ba | LINE | Ra chú Tám mà xoay. Cái đồng hồ kia cũng đáng mấy đồng. |  |  | END |  |  |
| `020` | Bà Ba | LINE | Lần này thôi đấy. Bà ghi sổ. |  | `flag+=has_phone_card; flag+=baba_loan` | END |  |  |
| `021` | Bà Ba | LINE | Ừ. Học đi. |  |  | END |  |  |

### `D03_HOME`: Về phòng chiều Thứ Năm

- **Kích hoạt:** Bấm giường phòng 404 chiều Thứ Năm
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q03_D_AFTERNOON`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Về phòng rồi. Nóng hầm hập.* |  |  | CG:HOME |  | Bấm giường chiều Thứ Năm |
| `002` | Tùng | CHOICE `HOME` | Nằm nghỉ tới tối | `clock<18:45` | `set:clock=18:45; hunger-=10; spirit+=5` | 005 |  |  |
| `003` | Tùng | CHOICE `HOME` | Nấu mì ăn tối luôn |  |  | D03_BREAKER_001 |  |  |
| `004` | Tùng | CHOICE `HOME` | Ra ngoài thêm lúc nữa |  |  | END |  |  |
| `005` | Tùng (nghĩ) | THOUGHT | *Tối rồi. Ngoài sân có ai đang hô gì to lắm.* |  |  | END |  |  |

### `D03_LATE`: Muộn giờ

- **Kích hoạt:** Tự chạy khi đồng hồ chạm 20:45 chiều Thứ Năm
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q03_D_AFTERNOON`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Gần chín giờ rồi. Về thôi, bà Sáu khóa cổng mất.* |  | `spirit-=5` | D03_BREAKER_001 |  | Tự chạy khi đồng hồ chạm 20:45 chiều Thứ Năm |

### `D03_BREAKER`: Hồi 3 đêm: Cầu dao

- **Kích hoạt:** Về phòng buổi tối Thứ Năm
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q03_E_BREAKER`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | — | JUMP |  |  | `quest:done:Q03_D_AFTERNOON; quest:start:Q03_E_BREAKER; set:clock=21:00; goto:LOC_ROOM404` | 001a |  |  |
| `001a` | Tùng (nghĩ) | THOUGHT | *Đói. Còn gói mì.* | `item:item_noodle_pack` |  | 002 | 001b |  |
| `001b` | Tùng (nghĩ) | THOUGHT | *Đói. Hết mì. Chạy ra cô Tư mua một gói vậy.* | `money>=1500` | `money-=1500; item+=item_noodle_pack` | 002 | 001c |  |
| `001c` | Linh | LINE | Hết mì à? Cầm gói này của chị. Khỏi trả. |  | `item+=item_noodle_pack` | 002 |  | Lưới an toàn: không mì, không đủ 1.500đ |
| `002` | — | JUMP |  | `flag:pawn_fan` |  | 003 | 004 |  |
| `003` | Tùng (nghĩ) | THOUGHT | *Không có quạt. Ít ra không sợ nhảy cầu dao.* |  |  | 012 |  |  |
| `004` | Thẻ chữ | CARD | (Bếp lò xo đã cắm sẵn. Quạt con cóc vẫn đang chạy.) |  |  | CG:BREAKER |  |  |
| `005` | Tùng | CHOICE `BREAKER` | Rút quạt trước | `flag:read_breaker_note` |  | 007 |  |  |
| `006` | Tùng | CHOICE `BREAKER` | Cắm luôn cả hai |  |  | 008 |  |  |
| `007` | Tùng (nghĩ) | THOUGHT | *Cảm ơn Tiến. À không, Tí.* |  |  | 012 |  |  |
| `008` | Thẻ chữ | CARD | (Tạch. Cả dãy tối om. Đài cassette phòng 403 tắt giữa bài.) |  | `flag+=breaker_tripped` | 009 |  |  |
| `009` | Linh | LINE | Ai cắm cái gì thế?! |  |  | 010 |  |  |
| `010` | Tùng (nghĩ) | THOUGHT | *Mười lăm giây. Cầu dao ở cuối hành lang.* |  |  | 011 |  |  |
| `011` | — | JUMP |  |  | `event:MINIGAME_BREAKER` | END |  | Mini-game 15 giây, đèn pin F. Kịp chạy D03_BREAKER_OK, không kịp chạy D03_BREAKER_FAIL |
| `012` | Thẻ chữ | CARD | (Mì chín. Đèn vẫn sáng.) |  | `item-=item_noodle_pack; hunger+=35; noodle_count+=1; quest:done:Q03_E_BREAKER` | D03_ROOM403_001 |  |  |

### `D03_BREAKER_OK`: Hồi 3 đêm: kịp gạt cầu dao

- **Kích hoạt:** Kết quả mini-game
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q03_E_BREAKER`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Tách. Đèn sáng lại.) |  |  | 002 |  |  |
| `002` | Bà Sáu | LINE | Bà biết là phòng nào đấy. |  |  | 003 |  | Giọng vọng ngoài cửa |
| `003` | Thẻ chữ | CARD | (Mì chín.) |  | `item-=item_noodle_pack; hunger+=35; noodle_count+=1; quest:done:Q03_E_BREAKER` | D03_ROOM403_001 |  |  |

### `D03_BREAKER_FAIL`: Hồi 3 đêm: bị bắt

- **Kích hoạt:** Kết quả mini-game
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q03_E_BREAKER`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bà Sáu | LINE | Bắt được rồi nhé! Phòng 404! |  | `flag+=breaker_caught` | 002 |  |  |
| `002` | Bà Sáu | LINE | Camera của bà chạy bằng cơm đấy. |  | `album+=MEME_CAMERA_COM` | 003 |  | meme `MEME_CAMERA_COM` |
| `003` | — | JUMP |  | `flag:used_baba_tip` |  | 004 | 005 |  |
| `004` | Bà Sáu | LINE | Phạt ba chục. Cộng cả tiền điện thằng trước. | `money>=30000` | `money-=30000` | 007 | 006 |  |
| `005` | Bà Sáu | LINE | Phạt hai chục. Lần sau bà cắt điện. | `money>=20000` | `money-=20000` | 007 | 006 |  |
| `006` | Bà Sáu | LINE | Không có tiền à? Bà trừ vào cọc. Hết tháng đừng có hỏi. |  |  | 007 |  |  |
| `007` | Thẻ chữ | CARD | (Mì chín, hơi nát.) |  | `item-=item_noodle_pack; hunger+=35; noodle_count+=1; quest:done:Q03_E_BREAKER` | D03_ROOM403_001 |  |  |

### `D03_ROOM403`: Hồi 3 đêm: Nhà em bao việc!

- **Kích hoạt:** Sau cầu dao
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q03_F_ROOM403`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Tiếng gõ cửa.) |  | `quest:start:Q03_F_ROOM403` | 002 |  |  |
| `002` | Linh | LINE | Em ơi, phân xử hộ chị! |  |  | 003 |  |  |
| `003` | Linh | LINE | Chị bảo mua đậu lướt ván, anh ấy mua bún đậu! |  |  | 004 |  |  |
| `004` | Tuấn | LINE | Bún đậu có cả bún lẫn đậu, lời hơn! |  |  | 005 |  |  |
| `005` | Bà Sáu | LINE | Tuần này lần thứ tư rồi đấy! |  |  | CG:R403 |  | Giọng vọng từ sân |
| `006` | Tùng | CHOICE `R403` | Nhà em bao việc! |  | `spirit+=5; album+=MEME_BAO_VIEC` | 009 |  | meme `MEME_BAO_VIEC` |
| `007` | Tùng | CHOICE `R403` | Bún đậu thì cũng có đậu mà chị. |  | `rel_403+=2; hunger+=30` | 011 |  |  |
| `008` | Tùng | CHOICE `R403` | Anh quay xe thật mà. | `flag:watched_drama` | `rel_403+=1; spirit+=10` | 015 |  |  |
| `009` | Thẻ chữ | CARD | (Tùng đóng cửa.) |  |  | 010 |  |  |
| `010` | Linh | LINE | Nghe chưa? Nhà nó bao việc. |  |  | 023 |  | Qua tường |
| `011` | Thẻ chữ | CARD | (Hai người ngớ ra.) |  |  | 012 |  |  |
| `012` | Linh | LINE | ...Ừ nhỉ. |  |  | 013 |  |  |
| `013` | Tuấn | LINE | Thấy chưa! Em này hiểu chuyện! |  |  | 014 |  |  |
| `014` | Linh | LINE | Cầm đĩa đậu rán này. Chị rán thừa. |  |  | 018 |  |  |
| `015` | Tuấn | LINE | Ơ... thằng này... |  |  | 016 |  |  |
| `016` | Thẻ chữ | CARD | (Linh cười phá.) |  |  | 017 |  |  |
| `017` | Linh | LINE | Đấy! Cả ngõ thấy anh quay xe! |  |  | 018 |  |  |
| `018` | — | JUMP |  | `rel_403>=2` |  | 019 | 023 |  |
| `019` | Thẻ chữ | CARD | (Lúc ra về, Tuấn nán lại.) |  |  | 020 |  |  |
| `020` | Tuấn | LINE | Này chú em. Anh thi lại năm thứ hai. |  |  | 021 |  |  |
| `021` | Tuấn | LINE | Ở nhà vẫn tưởng anh đang học năm nhất. Đừng nói với ai nhé. |  | `flag+=tuan_secret_revealed` | 022 |  |  |
| `022` | Tùng (nghĩ) | THOUGHT | *Ai ở cái ngõ này cũng giấu nhà một chuyện.* |  |  | 023 |  |  |
| `023` | Thẻ chữ | CARD | (Không có quạt. Nóng như nằm trong nồi.) | `flag:pawn_fan` |  | D03_RAIN_001 | 024 |  |
| `024` | Thẻ chữ | CARD | (Quạt con cóc kêu lọc cọc.) |  |  | D03_RAIN_001 |  |  |
| `025` | Tùng (nghĩ) | THOUGHT | *Bố vay tiền. Tí nói dối. Chủ nhật mình nói gì?* |  | `quest:done:Q03_F_ROOM403; event:NIGHT` | T_CAL_FRI_001 |  |  |

### `D04_SAT`: Tí sửa đài

- **Kích hoạt:** Tự chạy chiều Thứ Bảy, nếu Tí đã kể chuyện thích sửa đài
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `T_CAL_FRI_SAT`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | — | JUMP |  | `flag:ti_dream_revealed` | `set:clock=16:00; goto:LOC_ROOM404` | 002 | D04_PREP_001 | Chỉ khi Tí đã kể chuyện thích sửa đài |
| `002` | Thẻ chữ | CARD | (Chiều. Đài phòng 403 ngấm mưa, câm tịt. Tí sang phòng 404, tháo tung ra.) |  |  | 003 |  |  |
| `003` | Tuấn | LINE | Nó sửa được thật không đấy? |  |  | 004 |  | Giọng vọng từ cửa |
| `004` | Tí | LINE | Ẩm mối hàn thôi. Anh cứ đứng yên đấy. |  |  | 005 |  |  |
| `005` | Thẻ chữ | CARD | (Rè... rè... Rồi nhạc.) |  | `flag+=ti_fixed_radio` | 006 |  |  |
| `006` | Linh | LINE | Ơ! Nó hát lại rồi! |  |  | 007 |  |  |
| `007` | Bà Sáu | LINE | Thằng Tiến đấy à?! Tiền điện của bà đâu?! |  |  | 008 |  | Giọng vọng từ sân |
| `008` | Tí | LINE | Cháu sửa cái quạt phòng 405 trừ nợ, được không bà? |  |  | 009 |  | Quạt trần 405 kêu: lỗi người chơi soi ở Hồi 2 |
| `009` | Bà Sáu | LINE | ...Quạt ấy kêu ba năm rồi. Sửa được thì bà xóa. |  |  | 010 |  |  |
| `010` | Thẻ chữ | CARD | (Tuấn dúi cho Tí tờ hai chục. Tí cầm, nhìn mãi.) |  |  | 011 |  |  |
| `011` | Tí | LINE | Lần đầu có người trả tiền cho tao. |  |  | 012 |  |  |
| `012` | Tùng (nghĩ) | THOUGHT | *Chuyện này kể cho bác Bảy được đấy.* |  |  | D04_PREP_001 |  |  |

### `D04_PREP`: Hồi 4: Trước 60 giây

- **Kích hoạt:** Sau T_CAL_SAT
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_A_PREP`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | CHỦ NHẬT. 17:00. |  | `set:day=7; set:clock=17:00; event:NEW_DAY; quest:start:Q04_A_PREP; quest:done:T_CAL_FRI_SAT; goto:LOC_NGO199` | 002 |  |  |
| `002` | Tùng (nghĩ) | THOUGHT | *Trước khi gọi: trả nợ, chuộc đồ, mua thẻ.* |  | `notebook+=CHECKLIST_SUNDAY` | END |  |  |

### `D04_TI_BOOTH`: Hồi 4: Tí ở bốt

- **Kích hoạt:** Bấm E vào Tí đứng cạnh bốt (chỉ khi có ti_will_call)
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_A_PREP`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tí | LINE | Tao đến rồi. |  |  | 002 |  |  |
| `002` | Tí | LINE | Mày gọi trước đi. Tao đứng đây. |  |  | 003 |  |  |
| `003` | Tùng (nghĩ) | THOUGHT | *Nó run. Mình cũng run.* |  |  | END |  |  |

### `D04_NO_CARD`: Chưa có thẻ

- **Kích hoạt:** Bấm bốt V-NÉT Chủ nhật khi chưa có thẻ
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_A_PREP`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Tùng (nghĩ) | THOUGHT | *Chưa có thẻ A-Lô. Quán bà Ba có bán.* |  |  | END |  | Bấm bốt Chủ nhật khi chưa có thẻ |

### `D04_CALL`: Hồi 4: 60 giây

- **Kích hoạt:** Bấm E vào bốt V-NÉT khi có thẻ
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_B_CALL`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Tút... tút... cạch.) |  | `quest:done:Q04_A_PREP; quest:start:Q04_B_CALL; event:CALL_TIMER_START` | 002 |  | 2s |
| `002` | Ông Bảy | LINE | A lô! Tùng đấy à? |  |  | 002a |  | 2s |
| `002a` | — | JUMP |  | `clock>=19:00 && clock<=19:45` |  | 002b | 003 | E5: gọi đúng giờ thời sự |
| `002b` | Ông Bảy | LINE | Đang thời sự! Gọi giờ này à? |  |  | 002c |  | 2s |
| `002c` | Tùng (nghĩ) | THOUGHT | *Bố dặn rồi mà.* |  |  | 003 |  | 3s; Trả lại D00_OPENING_019. Tiếng ti vi át mất mấy giây |
| `003` | Ông Bảy | LINE | Thằng Tí nhà bác trên đấy thế nào? Nó bảo phòng nhìn ra hồ, sướng nhỉ! |  |  | CG:CALL1 |  | 3s |
| `004` | Tùng | CHOICE `CALL1` | Vâng, Tí học giỏi lắm bác ạ. |  |  | 009 |  | 8s; mặc định khi hết giờ |
| `005` | Tùng | CHOICE `CALL1` | Tí... gầy lắm bác ạ. Bác hỏi thăm nó nhiều vào. |  | `honesty+=1` | 011 |  |  |
| `006` | Tùng | CHOICE `CALL1` | Phòng Tí nhìn ra tường bác ạ. Nó được 3 điểm Toán. | `flag:found_math_test && !flag:ti_will_call` | `honesty+=1; rel_ti-=3` | 012 |  |  |
| `007` | Tùng | CHOICE `CALL1` | Phòng Tí nhìn ra tường bác ạ. | `!flag:found_math_test && !flag:ti_will_call` | `honesty+=1; rel_ti-=3` | 012 |  |  |
| `008` | Tùng | CHOICE `CALL1` | Bác ơi, lát nữa Tí gọi cho bác. Nó có chuyện muốn nói. | `flag:ti_will_call` | `honesty+=1; rel_ti+=2` | 015 |  |  |
| `008b` | Tùng | CHOICE `CALL1` | Tí sửa được đài bác ạ. Cả dãy trọ nghe nhờ nó. | `flag:ti_fixed_radio` | `honesty+=1; rel_ti+=1` | 016a |  |  |
| `009` | — | JUMP |  | `flag:promised_cover_ti` | `rel_ti+=1` | 010 | 010 |  |
| `010` | Ông Bảy | LINE | Thế chứ! Con nhà tôi mà lị! |  |  | 017 |  | 2s |
| `011` | Ông Bảy | LINE | Gầy à? Học nhiều thì gầy. Để bác bảo bà nhà gửi ít ruốc. |  |  | 017 |  | 3s |
| `012` | — | JUMP |  | `flag:promised_cover_ti` | `rel_ti-=2` | 013 | 013 |  |
| `013` | Thẻ chữ | CARD | (Im lặng ba giây.) |  |  | 014 |  | 3s |
| `014` | Ông Bảy | LINE | ...Thế à. Ừ. Bác biết rồi. |  |  | 017 |  | 2s |
| `015` | Ông Bảy | LINE | Nó gọi à? Có chuyện gì? |  |  | 016 |  | 2s |
| `016` | Ông Bảy | LINE | ...Ừ. Bác chờ. |  |  | 017 |  | 2s |
| `016a` | Ông Bảy | LINE | Sửa đài? Thằng Tí nhà bác á? |  |  | 016b |  |  |
| `016b` | Ông Bảy | LINE | ...Cái đài nhà bác câm từ Tết. Chẳng ai nói với bác nó biết sửa. |  |  | 017 |  |  |
| `017` | Ông Bảy | LINE | Bố mày bảo cuối vụ trả bác. Bác chẳng vội đâu. |  |  | 018 |  | 3s |
| `018` | Ông Bảy | LINE | Mày học cho tử tế. Đây, mẹ mày đây. |  |  | 019 |  | 2s |
| `019` | Mẹ | LINE | Tùng à? Con ăn uống thế nào? Hà Nội có mát không? |  |  | CG:CALL2 |  | 3s |
| `020` | Tùng | CHOICE `CALL2` | Con ổn lắm mẹ ơi! |  | `album+=MEME_THIS_IS_FINE` | 023 |  | 8s; mặc định khi hết giờ; meme `MEME_THIS_IS_FINE` |
| `021` | Tùng | CHOICE `CALL2` | Nóng lắm mẹ ạ. Nhưng con tìm thấy cái lọ muối vừng rồi. | `flag:found_mom_money` | `honesty+=1` | 025 |  |  |
| `022` | Tùng | CHOICE `CALL2` | Con ăn mì... nhiều lắm. | `noodle_count>=5` | `honesty+=1` | 027 |  |  |
| `022b` | Tùng | CHOICE `CALL2` | Con... ngất một lần. Giờ ổn rồi mẹ ạ. | `flag:fainted` | `honesty+=1` | 028b |  |  |
| `023` | Thẻ chữ | CARD | (Máy quay lùi ra: Tùng đứng trong bốt nóng hầm hập, áo ướt đẫm.) |  |  | 024 |  | 2s |
| `024` | Mẹ | LINE | Ừ, thế thì mẹ yên tâm. |  |  | 029 |  | 2s |
| `025` | Mẹ | LINE | Suỵt! Bố đứng cạnh đây! |  |  | 026 |  | 2s |
| `026` | Mẹ | LINE | Ăn uống cho đủ vào. Nghe chưa? |  |  | 029 |  | 2s |
| `027` | Mẹ | LINE | Trời ơi, ăn thêm rau vào con. |  |  | 028 |  | 2s |
| `028` | Mẹ | LINE | Rau muống rẻ lắm. Mua mà luộc. |  |  | 029 |  | 2s |
| `028b` | Mẹ | LINE | Trời ơi. Ai cho con ăn? |  |  | 029 |  | 2s; Ngay sau đó là câu của bố: Đưa máy đây. |
| `029` | — | JUMP |  | `flag:pawn_cmt` |  | D05_E4_001 | 030 |  |
| `030` | Bố | LINE | Đưa máy đây. |  |  | 031 |  | 2s |
| `031` | Bố | LINE | Có bằng thằng Tí chưa? |  |  | CG:CALL3 |  | 2s |
| `032` | Tùng | CHOICE `CALL3` | Con hơn hẳn nó bố ạ. |  | `flag+=called_lie_bo` | 035 |  | 8s; mặc định khi hết giờ |
| `033` | Tùng | CHOICE `CALL3` | Con không biết bằng ai bố ạ. Con chỉ biết con đang cố. |  | `honesty+=1` | 037 |  |  |
| `034` | Tùng | CHOICE `CALL3` | Bố vay tiền bác Bảy à bố? |  | `honesty+=1` | 038 |  |  |
| `034b` | Tùng | CHOICE `CALL3` | Hôm nọ mưa, con nằm lo lúa nhà mình bố ạ. | `flag:worried_rice` | `honesty+=1; flag+=asked_rice` | 039c |  |  |
| `035` | Bố | LINE | Thế à? Thế thì tốt... |  |  | 036 |  | 2s |
| `036` | Thẻ chữ | CARD | (Tút, tút. Máy cắt.) |  |  | 044 |  | 2s |
| `037` | Thẻ chữ | CARD | (Im lặng ba giây.) |  |  | 040 |  | 3s |
| `038` | Thẻ chữ | CARD | (Im lặng ba giây.) |  |  | 039 |  | 3s |
| `039` | Bố | LINE | Ừ. |  | `flag+=father_loan_admitted` | 039a |  | 2s |
| `039a` | Bố | LINE | Năm 85 ông mày cũng vay cho bố đi thi. Bố trượt. |  |  | 039b |  | 3s |
| `039b` | Bố | LINE | Nợ của bố. Mày cứ học. |  |  | 043 |  | 3s |
| `039c` | Thẻ chữ | CARD | (Im lặng ba giây.) |  |  | 039d |  |  |
| `039d` | Bố | LINE | ...Gặt kịp rồi. Ướt mất một sào thôi. |  |  | 039e |  |  |
| `039e` | Bố | LINE | Mày... nằm chỗ có dột không? |  |  | 043 |  |  |
| `040` | Bố | LINE | Năm 85 bố cũng lên thi. |  |  | 041 |  | 2s |
| `041` | Bố | LINE | Bố trượt. |  |  | 042 |  | 2s |
| `042` | Bố | LINE | Ở cái phòng còn bé hơn phòng mày. |  | `flag+=father_85_revealed` | 043 |  | 3s |
| `043` | Thẻ chữ | CARD | (Tút, tút.) |  |  | 044 |  | 2s |
| `044` | — | JUMP |  |  | `quest:done:Q04_B_CALL; event:CALC_GOOD_RELATIONS` | D04_TI_CALL_000 |  |  |
| `045` | — | JUMP |  | `debt_cotu_meals==0 && good_relations>=2 && !flag:called_lie_bo` |  | D05_E1_001 | 046 |  |
| `046` | — | JUMP |  | `money<=10000 && rel_baba>=5` |  | D05_E3_001 | D05_E2_001 |  |

### `D04_TI_CALL`: Hồi 4: Tí gọi về

- **Kích hoạt:** Tự chạy sau `D04_CALL_044`, chỉ khi có `ti_will_call`
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_B_CALL`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `000` | — | JUMP |  | `flag:ti_will_call` |  | 001 | D04_CALL_045 |  |
| `001` | Thẻ chữ | CARD | (Tùng gác máy. Tí đứng sau lưng.) |  |  | 002 |  |  |
| `002` | Tí | LINE | Tao có thẻ rồi. Mua từ sáng, giờ mới dám bóc. |  |  | 003 |  |  |
| `003` | Thẻ chữ | CARD | (Qua lớp kính bốt: mặt Tí sợ, rồi khóc, rồi cười.) |  |  | 004 |  |  |
| `004` | Tí | LINE | Bố tao bảo... về sửa đài cũng được. |  |  | 005 |  |  |
| `005` | Tí | LINE | Mai tao đi chuộc xe. | `flag:seen_ti_bike` |  | 006 |  |  |
| `006` | Tùng (nghĩ) | THOUGHT | *Nó nói được. Mình thì chưa.* | `flag:called_lie_bo` |  | D04_CALL_045 | 007 |  |
| `007` | Tùng (nghĩ) | THOUGHT | *Lần đầu nó gọi về mà không có cái hồ.* |  |  | D04_CALL_045 |  |  |

### `D05_E4`: Kết 4: Cầu Cứu Bố Chuộc CMT

- **Kích hoạt:** pawn_cmt khi tới nhịp 3
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_C_ENDING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Bố | LINE | Giấy báo thi, chứng minh thư cất kỹ chưa? Đi thi phải có đấy. |  | `event:CALL_TIMER_PAUSE` | 001a |  | Chi tiết cần CMT khi thi: cần kiểm chứng |
| `001a` | Tùng (nghĩ) | THOUGHT | *Bố đã vay một lần rồi.* | `flag:knows_father_loan` |  | 002 |  |  |
| `002` | Tùng | LINE | Con... cắm rồi bố ạ. |  | `honesty+=1` | 003 |  |  |
| `003` | Thẻ chữ | CARD | (Im lặng ba giây.) |  |  | 004 |  |  |
| `004` | Bố | LINE | Ừ. Để bố gửi. |  |  | 005 |  |  |
| `005` | Thẻ chữ | CARD | (Tút, tút.) |  |  | 005a |  |  |
| `005a` | Thẻ chữ | CARD | (Tí đứng ngoài bốt, tay cầm cái thẻ vừa bóc. Đến lượt nó.) | `flag:ti_will_call` |  | 006 |  |  |
| `006` | Thẻ chữ | CARD | Hai ngày sau. |  | `set:clock=09:00; goto:LOC_BABA` | 007 |  |  |
| `007` | Bà Ba | LINE | Giấy báo chuyển tiền của cháu đây. Bưu điện gửi. |  |  | 008 |  | Chuyển tiền bưu điện 2004: cần kiểm chứng. Phương án dự phòng: gửi theo xe khách |
| `008` | Bà Ba | LINE | Kèm cái giấy này. Chữ này bà khỏi dịch nhé. |  |  | 009 |  |  |
| `009` | Thẻ chữ | CARD | "Cắm gì thì cắm. Đừng cắm cái tên mình." |  |  | 010 |  | Chữ bố, texture viết tay |
| `010` | Tùng (nghĩ) | THOUGHT | *Lần đầu mình đọc được chữ bố mà không cần ai dịch.* |  |  | 011 |  |  |
| `011` | Thẻ chữ | CARD | KẾT 4: CẦU CỨU BỐ CHUỘC CMT<br>Danh hiệu: Đã Biết Đọc Chữ Bố |  | `flag+=ending_4; event:END_SCREEN` | END |  |  |

### `D05_E3`: Kết 3: Con Nuôi Bà Trà Đá

- **Kích hoạt:** money<=10000 && rel_baba>=5
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_C_ENDING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Tùng bước ra khỏi bốt, lộn hai túi quần. Trống trơn.) |  |  | 001a |  |  |
| `001a` | Bà Ba | LINE | Gọi xong rồi à? Mặt thế kia là chưa nói hết. | `flag:called_lie_bo` |  | 002 |  |  |
| `002` | Bà Ba | LINE | Ra đây rót trà cho bà, bà bao cơm trưa. |  | `goto:LOC_BABA` | 003 |  |  |
| `003` | Bà Ba | LINE | Rảnh thì học. |  |  | 004 |  |  |
| `004` | Bà Ba | LINE | Cả cái thẻ lúc nãy nữa đấy. Bà ghi rồi. | `flag:baba_loan` |  | 005 |  |  |
| `005` | Thẻ chữ | CARD | Thứ Hai. |  | `set:clock=09:00` | 006 |  |  |
| `006` | Thẻ chữ | CARD | (Bà Ba mở sổ, viết dòng mới: "Tùng – đỗ thì về trả.") |  |  | 007 |  |  |
| `007` | Thẻ chữ | CARD | (Bà gạch dòng "Tiến 404 – 12 cốc".) | `flag:paid_ti_tea` |  | 008 | 008a |  |
| `008` | Bà Ba | LINE | Thằng Tiến coi như trả rồi. |  |  | 008a |  |  |
| `008a` | Thẻ chữ | CARD | (Ở trang đầu, dòng "Hùng – 5 cốc" cũng đã gạch.) | `flag:paid_hung_tea` |  | 009 |  |  |
| `009` | Tùng (nghĩ) | THOUGHT | *Sổ này bà ghi hai chục năm. Mình là dòng mới nhất.* |  |  | 010 |  |  |
| `010` | Thẻ chữ | CARD | KẾT 3: CON NUÔI BÀ TRÀ ĐÁ<br>Danh hiệu: Con Nuôi Ngõ 199 |  | `flag+=ending_3; event:END_SCREEN` | END |  |  |

### `D05_E1`: Kết 1: Thủ Khoa Vượt Khó

- **Kích hoạt:** debt_cotu_meals==0 && good_relations>=2 && honesty>=1
- **Địa điểm:** LOC_NGO199
- **Quest:** `Q04_C_ENDING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Tùng gác máy.) | `!flag:ti_will_call` |  | 006 |  |  |
| `006` | Thẻ chữ | CARD | Tối. Sân xóm trọ. |  | `goto:LOC_XOMTRO; set:clock=20:00` | 007 |  |  |
| `007` | Linh | LINE | Ăn đi em. Tuần này nhà chị làm lành bảy lần, tiết kiệm được ối. | `rel_403>=2` |  | 008 |  | Đĩa đậu lướt ván, bát canh rau muống vắt sấu |
| `008` | Tùng (nghĩ) | THOUGHT | *Bà Ba gửi ấm trà. Không ghi sổ.* | `rel_baba>=2` |  | 008a |  |  |
| `008a` | Thẻ chữ | CARD | (Dưới ấm trà là một trang sổ. Dòng "Tiến 404 – 12 cốc" đã gạch.) | `flag:paid_ti_tea && rel_baba>=2` |  | 009 |  |  |
| `009` | Tí | LINE | Phòng này vẫn nóng như cũ nhỉ. | `rel_ti>=2` |  | 009a |  |  |
| `009a` | Thẻ chữ | CARD | (Mâm còn thừa một đôi đũa.) | `rel_ti<2` |  | 010 |  |  |
| `010` | Thẻ chữ | CARD | (Tùng xé tờ lịch Chủ nhật.) |  |  | 011 |  |  |
| `011` | Thẻ chữ | CARD | Thứ Hai. Còn ba tuần nữa thi. |  |  | 012 |  |  |
| `012` | Tùng (nghĩ) | THOUGHT | *Năm 85 bố ở phòng còn bé hơn. Mình còn hơn bố một cái quạt.* | `flag:father_85_revealed && !flag:pawn_fan` |  | 012b |  |  |
| `012b` | Tùng (nghĩ) | THOUGHT | *Năm 85 bố ở phòng còn bé hơn. Chắc cũng nóng thế này.* | `flag:father_85_revealed && flag:pawn_fan` |  | 012a |  | Quạt còn ở tiệm Chú Tám |
| `012a` | Tùng (nghĩ) | THOUGHT | *Hai đời đi thi, hai lần đi vay.* | `flag:father_loan_admitted` |  | 012c |  |  |
| `012c` | Tùng (nghĩ) | THOUGHT | *Bố gặt kịp rồi. Giờ đến lượt mình.* | `flag:asked_rice` |  | 012d |  |  |
| `012d` | Tùng (nghĩ) | THOUGHT | *Hùng, năm cốc. Bố đi vội quá, chưa kịp trả.* | `flag:saw_first_page && flag:father_85_revealed || flag:saw_first_page && flag:father_loan_admitted` |  | 013 |  |  |
| `013` | Thẻ chữ | CARD | KẾT 1: THỦ KHOA VƯỢT KHÓ<br>Danh hiệu: Tấm Chiếu Đã Từng Trải |  | `flag+=ending_1; event:END_SCREEN` | END |  |  |

### `D05_E2`: Kết 2: Chiến Thần Mì 2 Tôm

- **Kích hoạt:** Mặc định
- **Địa điểm:** LOC_XOMTRO
- **Quest:** `Q04_C_ENDING`

| line_id | Người nói | Loại | Thoại | Điều kiện | Hiệu ứng | Tiếp | Nếu sai | Ghi chú |
|---|---|---|---|---|---|---|---|---|
| `001` | Thẻ chữ | CARD | (Phòng 404. Tùng úp thêm một gói mì.) |  | `noodle_count+=1; set:clock=20:30; goto:LOC_ROOM404` | 002 |  |  |
| `002` | Thẻ chữ | CARD | (Vỏ mì xếp thành tháp, như một cái cúp.) |  |  | 003 |  | Số tầng = min(noodle_count, 10) |
| `003` | Thẻ chữ | CARD | BẰNG KHEN: "Đã được America Đình dạy dỗ thành công!" |  |  | 004 |  |  |
| `004` | Tùng (nghĩ) | THOUGHT | *Tuần sau gọi, mình sẽ nói thật. Chắc thế.* | `honesty==0` |  | 007 | 005 |  |
| `005` | Tùng (nghĩ) | THOUGHT | *Nói thật với ai cũng được. Trừ bố.* | `flag:called_lie_bo` |  | 007 | 006 |  |
| `006` | Tùng (nghĩ) | THOUGHT | *Nói thật với bố được rồi. Với cô Tư thì chưa.* | `debt_cotu_meals>0` |  | 007 | 006a |  |
| `006a` | Tùng (nghĩ) | THOUGHT | *Nói thật được rồi. Mà chưa biết kể với ai.* |  |  | 007 |  |  |
| `007` | Thẻ chữ | CARD | KẾT 2: CHIẾN THẦN MÌ 2 TÔM<br>Danh hiệu: Chiến Thần Mì 2 Tôm |  | `flag+=ending_2; event:END_SCREEN` | END |  |  |


## 6. Cuộc gọi 60 giây: cách chạy đồng hồ

Đồng hồ trên màn hình là **đồng hồ diễn**, không phải đồng hồ cắt nội dung.

- Khi tới `D04_CALL_001`, sự kiện `CALL_TIMER_START` bắt đầu đếm 60 về 0.
- Mỗi dòng có giây tự chạy (cột Ghi chú). Mỗi nhóm lựa chọn cho 8 giây, hoặc 6 giây nếu tinh thần (`spirit`) dưới 30. Hết giờ thì lấy lựa chọn mặc định.
- Tổng giây của nhánh dài nhất khoảng 60. Code co giãn tốc độ đếm để số chạm 0 đúng lúc tiếng "tút" cuối, nên người chơi không bao giờ bị cắt giữa câu.
- Ở Kết 4, sự kiện `CALL_TIMER_PAUSE` dừng đồng hồ khi bố hỏi chứng minh thư.
- Gọi đúng giờ thời sự (19:00–19:45) thì ông Bảy gắt, mất thêm khoảng 5 giây (`D04_CALL_002b`, `002c`). Không cắt mất nội dung nào.

Ước tính: nhịp 1 khoảng 20 giây, nhịp 2 khoảng 14 giây, nhịp 3 khoảng 20 giây, cộng các khoảng chọn.

## 7. Kiểm tra "không có lựa chọn giả"

Mỗi nhóm lựa chọn đều đổi ít nhất một biến hoặc dẫn sang thoại khác mà về sau có hậu quả.

| Nhóm | Cảnh | Các lựa chọn khác nhau ở đâu |
|---|---|---|
| BABA_FIRST | D01_BABA | Lạc Nhổn (đói, mệt, mất 1 giờ) / trà (+1 bà Ba) / trà + hướng dương (+2 bà Ba, mẹo giảm cọc) |
| COTU_MENU | D_COTU | Tiền, no, nợ, mì; nợ 4 bữa thì bị gọi tên |
| DEPOSIT | D02_BASAU_GREET | Mất 50k hay không |
| RENT | D02_NEGOTIATE | 300k hay 280k (bà Sáu −1, phạt cầu dao nặng hơn) |
| NOTE | D02_RELIC_NOTE | Mở lựa chọn "Rút quạt trước" ở đêm Thứ Năm |
| LETTER | D02_RELIC_LETTER | Mở lựa chọn "Đưa lại lá thư" (Tí +2) |
| OUTLINE | D03_LO | 50k hay tinh thần −15 |
| WAKE | D03_MEETTI | Tí +1 và đề tủ, hay Tí −1 và tinh thần +20 |
| BENCH1 | D03_BENCH | Tí +2 / +1 / −1, mở hoặc khóa giấc mơ của Tí |
| PROMISE | D03_BENCH | Cờ hứa che (đổi điểm Tí ở cuộc gọi) / Tí tự gọi (cần Tí ≥ 2) / không gì |
| PAWN, CMT | D_CHUTAM | Tiền đổi lấy quạt, đồng hồ, hoặc Kết 4 |
| BABA | D_BABA | Bà Ba +1/+2, thẻ, gạch sổ Tiến ở Kết 3 |
| BREAKER | D03_BREAKER | Tránh hoặc dính mini-game, phạt 20–30k |
| R403 | D03_ROOM403 | Tinh thần / 403 +2 và no / 403 +1 và tinh thần |
| DEP | EVT_CONGTU | 20k và tinh thần −10, hay tinh thần +10 |
| CALL1, CALL2, CALL3 | D04_CALL | Trung thực, điểm Tí, cờ lộ chuyện năm 85, chọn kết |

## 8. Danh sách giọng đọc tối thiểu (v0.2)

- **Mở màn:** 19 dòng (Ông Bảy, Bố, Mẹ, Loa, ý nghĩ Tùng).
- **Cuộc gọi:** 22 dòng (Ông Bảy, Mẹ, Bố). Mỗi lần chơi chỉ nghe khoảng một nửa.
- **Kết 4:** 5 dòng (Bố, Tùng, Bà Ba).

Có thể thu bằng giọng người quen, máy thu điện thoại, rồi lọc thêm tiếng rè cho giống điện thoại bàn. Tên file lấy theo cột `voice_file`.

## 9. Cách sửa thoại

`dialogues_8x.csv` là **nguồn chính**. Sửa trong Excel hoặc Google Sheets rồi lưu UTF-8; bảng trong tài liệu này chỉ để đọc tham khảo. Script sinh tự động nhắc ở bản trước không có trong repo.

Sau khi sửa, kiểm lại:
- mọi `next_id` và `else_id` đều trỏ đúng dòng;
- mọi nhóm lựa chọn đều tồn tại;
- mỗi cảnh tối đa một meme;
- dòng không quá 90 ký tự;
- điều kiện không có dấu ngoặc;
- nhóm lựa chọn của cuộc gọi luôn có lựa chọn mặc định.

## 10. Thay đổi so với bản truyện đã duyệt

- Câu "Còn đúng cái nịt!" chuyển thành ý nghĩ của Tùng trong cảnh mặc cả, để giữ một meme mỗi cảnh.
- Lựa chọn "Con ăn mì... nhiều lắm" cần ăn mì ít nhất 5 gói. Ngưỡng 7 ở bản trước không đạt được, vì tới Chủ nhật dữ liệu chỉ cho tối đa 6 gói.
- Tí gọi về ở cảnh riêng `D04_TI_CALL`, chạy trước khi chia kết, nên cảnh này có ở mọi kết trừ Kết 4 (thay cho `D05_E1_002` đến `005`).
- "Bố vay tiền bác Bảy à bố?" có câu trả lời riêng và cờ `father_loan_admitted`, không còn chung câu năm 85.
- Câu "Hải! Quay xe!" là của Tuấn; Hải là người lái, không có thoại.
