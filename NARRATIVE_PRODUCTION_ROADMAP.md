# NARRATIVE_PRODUCTION_ROADMAP: Kế hoạch làm phần truyện cho người làm một mình

**Dự án:** SĨ TỬ 8X: AMERICA ĐÌNH (KIẾP Ở TRỌ)
**Phiên bản tài liệu:** 1.0 (16/12/2026)
**Dựa trên:** lộ trình 7 mốc M0 → M6 trong brief, đã chỉnh cho khớp với truyện đã duyệt.

Tài liệu này trả lời ba câu:
- Làm phần truyện nào trước?
- Phần nào bắt buộc, phần nào bỏ được?
- Khi chậm tiến độ thì cắt gì mà truyện vẫn đứng?

Nó không thay lộ trình kỹ thuật, chỉ gắn việc làm truyện vào từng mốc.

---

## 1. Nguyên tắc

1. **Làm hệ thống trước, nội dung sau.** Bộ chạy thoại đọc CSV và Sổ Tay quest phải chạy được với 10 dòng thử trước khi dựng cảnh nào. Sau đó, thêm cảnh chỉ là thêm hàng CSV.
2. **Chơi được từ đầu đến cuối càng sớm càng tốt.** Bản khối trắng (greybox) có đủ thoại xấu vẫn tốt hơn một Hồi đẹp mà không nối được Hồi sau.
3. **Một cơ chế, nhiều cảnh.** Bấm E, soi F, chọn câu, xé lịch. Không có cảnh nào cần cơ chế riêng ngoài hai mini-game (lò và cầu dao), và cả hai đều nằm ở v0.2.
4. **Bản v0.1 phải tự đứng được như một demo:** mở đầu, giữa, một kết nhỏ ("Còn 6 ngày. Còn một cuộc gọi."), chơi 12 đến 18 phút.
5. **Không nhận thêm nội dung trước khi xong v0.2.** Ý mới ghi vào mục 7 (v0.3).

---

## 2. Bắt buộc và tùy chọn

**P0** là thiếu thì truyện gãy. **P1** là thiếu thì truyện vẫn đứng nhưng nghèo đi. **P2** là cắt được mà người chơi gần như không thấy.

| Nội dung | Mức | Phiên bản | Ghi chú |
|---|---|---|---|
| Bộ chạy thoại CSV (LINE, THOUGHT, CARD, CHOICE, JUMP) | P0 | v0.1 | Mọi thứ khác dựa vào nó |
| Biến, cờ, điều kiện, hiệu ứng | P0 | v0.1 | Theo `NARRATIVE_DATA_SCHEMA.md` |
| HUD 3 chỉ số + ví | P0 | v0.1 | |
| Sổ Tay: danh sách việc (quest, Task Con) | P0 | v0.1 | Chỉ cần chữ, chưa cần đẹp |
| Mở màn 7 khung tranh | P0 | v0.1 | Có thể dùng tranh phác thảo trước |
| Hồi 1: Bà Ba, cột điện, tới xóm trọ | P0 | v0.1 | |
| Hồi 1: Cô Tư và luật ghi nợ | P0 | v0.1 | Dạy luật trước khi cần |
| Hồi 1: drama "Hải! Quay xe!" | P1 | v0.1 | Cài cảnh 403 ở Hồi 3 |
| Hồi 1: bốt V-NÉT, tiệm Chú Tám đóng cửa | P1 | v0.1 | Chỉ một dòng ý nghĩ mỗi chỗ |
| Hồi 2: soi 3 lỗi bắt buộc | P0 | v0.1 | Giảm từ 5 lỗi trong brief |
| Hồi 2: 2 lỗi tùy chọn (quạt, mái) | P2 | v0.1 | |
| Hồi 2: mặc cả, bẫy giữ chỗ 50k | P0 | v0.1 | |
| Hồi 2: dọn 8 món rác | P0 | v0.1 | Giảm từ 15 món trong brief |
| Hồi 2: 3 di vật của Tí (giấy nhắc, bài 3 điểm, lá thư) | P0 | v0.1 | Manh mối chính |
| Hồi 2: đêm đầu (phích, mì, lọ muối vừng) | P0 | v0.1 | Kết của demo |
| Xé lịch (4 thẻ) | P0 | v0.2 | |
| Hồi 3: lò buổi sáng, gặp Tí, ghế băng | P0 | v0.2 | Ghế băng là cảnh trọng tâm của game |
| Hồi 3: mini-game chép bài | P1 | v0.2 | Có thể thay bằng một thẻ chữ |
| Hồi 3: tiệm Chú Tám (cầm, chuộc) | P0 | v0.2 | Cần cho Kết 4 |
| Hồi 3: xe đạp của Tí ở tiệm | P2 | v0.2 | |
| Hồi 3: trả hộ Tí 12 cốc trà | P1 | v0.2 | Đường tới Kết 3 |
| Hồi 3: cầu dao (mini-game 15 giây) | P1 | v0.2 | Có thể thay bằng lựa chọn có/không |
| Hồi 3: cặp 403 "Nhà em bao việc!" | P1 | v0.2 | Mở một phần Kết 1 |
| Hồi 4: chuẩn bị (trả nợ, chuộc, mua thẻ) | P0 | v0.2 | |
| Hồi 4: cuộc gọi 60 giây | P0 | v0.2 | Cao trào |
| 4 kết | P0 | v0.2 | Làm theo thứ tự: Kết 1, Kết 2, Kết 4, Kết 3 |
| Màn hình "Bảng điểm tuần" | P1 | v0.2 | |
| Album meme | P2 | v0.2 | Chỉ cần thông báo nhỏ khi mở meme |
| Giọng đọc mở màn và cuộc gọi | P1 | v0.2 | Thiếu thì để chữ |
| Mưa dột, thêm câu đùa xé lịch, Album đầy đủ | P2 | v0.3 | |

---

## 3. Việc làm truyện theo từng mốc

Thời gian lấy từ brief. Cột "Xong khi" là điều kiện để sang mốc sau.

### M0: Khởi tạo (1–2 ngày)

- Tạo phông TextMeshPro tiếng Việt (Be Vietnam Pro, Patrick Hand). Thử hiện câu dài nhất có đủ dấu: *"Cháu nghe nói thằng 404 bỏ trốn tiền điện... Bà bớt cho cháu tí cọc ạ?"*
- Chép thư mục `data/` vào dự án Unity.
- **Xong khi:** một chữ Việt có dấu hiện đúng trên màn hình, không ô vuông, không lệch dấu.

### M1: Điều khiển và tương tác (3–4 ngày)

- Không có việc truyện. Chỉ cần nhớ hai phím: **E** để tương tác, **F** để soi.
- **Xong khi:** đi tới một khối, bấm E, hiện một dòng chữ thử.

### M2: Hệ thống thoại và quest (4–5 ngày): mốc quan trọng nhất cho phần truyện

Làm theo đúng thứ tự:

1. **Bộ chạy thoại đọc `dialogues_8x.csv`.** Thử với cảnh `D01_BABA` vì nó có đủ mọi loại dòng: LINE, THOUGHT, CARD, CHOICE, rẽ nhánh và vòng lặp quay về nhóm lựa chọn.
2. **Bộ đọc điều kiện và hiệu ứng** (mục 6 và 7 của schema). Thử bằng 6 điều kiện mẫu trong schema.
3. **Biến và cờ** đọc từ `variables_8x.csv`. Làm một bảng gỡ lỗi bật bằng phím F1, hiện mọi biến và cờ đang bật.
4. **Sổ Tay quest** đọc `quests_8x.csv` và `objectives_8x.csv`.
5. **Hai quầy hàng:** Bà Ba (`D01_BABA`) và Cô Tư (`D_COTU`). Cô Tư thử luôn đủ luật ghi nợ: 3 bữa, bữa thứ tư bị gọi tên.

- **Xong khi:** trên một cảnh khối trắng, chơi trọn `D01_BABA` cả ba lựa chọn. Bảng F1 hiện đúng `money`, `rel_baba`, `got_lost_nhon`.

### M3: Greybox v0.1, chơi trọn Hồi 1 và Hồi 2 (5–6 ngày)

- Dựng `LOC_NGO199` và `LOC_XOMTRO` bằng khối. Gắn vật kích hoạt theo `triggers_8x.csv` (mẫu ở schema mục 9.3, nguồn là cột "Kích hoạt" trong `DIALOGUE_DESIGN.md`).
- Thứ tự cảnh: `D00_OPENING` (khung xám có chữ) → `D01_*` → `D02_*`.
- Mở màn tạm thời: 7 khung xám, mỗi khung ghi tên khung. Chưa cần tranh.
- **Xong khi:** một người chưa xem tài liệu chơi được từ mở màn đến thẻ "Còn 6 ngày. Còn một cuộc gọi." mà không bị kẹt, và kiểm tra 4 trường hợp ở mục 5.1.

### M4: Đắp hình v0.1 và xuất bản thử

Tách hai nửa: **M4a** chơi thử bản khối trắng với 2 người, làm 11 texture chữ và 7 tranh phác; **M4b** 6 mô hình, ánh sáng, âm thanh, xuất `.exe`. Con số 4–5 ngày của brief là quá ngắn cho người làm 3D lần đầu.

Việc truyện ở mốc này là **làm chữ trong hình (texture chữ)**, xem danh sách ở mục 6.

- 7 tranh mở màn. Tranh phác thảo bút chì chụp lại, chỉnh màu, vẫn đủ dùng.
- 6 mô hình cho v0.1: Bà Ba, Cô Tư, Bà Sáu, Tuấn, Linh, Hải. Tí chưa cần.
- **Xong khi:** có file `.exe` chạy trên máy khác. Hai người chơi thử xong mà không hỏi "giờ làm gì".

### M5: Mở rộng lên v0.2 (1–2 tuần)

Làm theo thứ tự này, **để luôn có một bản chơi trọn tới kết**:

1. **Nối khung:** `T_CAL_TUE` → `T_CAL_WED` → `D03_LO` (chưa có mini-game, thay bằng một thẻ chữ) → `D03_MEETTI` → `D03_BENCH` → `T_CAL_FRI` → `T_CAL_SAT` → `D04_PREP` → `D04_CALL` → 4 kết. Bản này chơi trọn được dù thiếu buổi chiều và buổi tối Thứ Năm.
2. **Cuộc gọi và 4 kết** cho đúng, vì đây là phần người chơi nhớ. Thử 8 lần chơi trong `ENDING_DESIGN.md`.
3. **Buổi chiều Thứ Năm:** tiệm Chú Tám (`D_CHUTAM`), Bà Ba (`D_BABA`), Cô Tư.
4. **Buổi tối Thứ Năm:** cầu dao (`D03_BREAKER`) và cặp 403 (`D03_ROOM403`).
5. **Hai mini-game**, nếu còn thời gian. Nếu không, giữ thẻ chữ.
6. **Mô hình Tí và Chú Tám.**

- **Xong khi:** chơi ra được cả 4 kết; tổng thời gian chơi 25 đến 35 phút.

### M6: Hoàn thiện và phát hành (3–4 ngày)

- Màn hình "Bảng điểm tuần".
- Thu giọng đọc (mục 8 của `DIALOGUE_DESIGN.md`): 19 dòng mở màn, 22 dòng cuộc gọi, 5 dòng Kết 4.
- Đọc lại toàn bộ thoại một lần trong game để soát lỗi chính tả.
- Cho 3 đến 5 người chơi thử (mục 5.2).
- **Xong khi:** đăng itch.io.

---

## 4. Danh sách cắt khi chậm tiến độ

Cắt theo thứ tự từ trên xuống. Cột cuối cho biết phải sửa gì để truyện vẫn đứng.

| # | Cắt | Tiết kiệm | Phải sửa |
|---|---|---|---|
| 1 | Album meme | 1 ngày | Không. Giữ `album+=` trong dữ liệu, bộ chạy bỏ qua |
| 2 | Lỗi phòng tùy chọn (quạt, mái) | Nửa ngày | Không |
| 3 | Xe đạp của Tí (`S05_TI_BIKE`) | Nửa ngày | Câu "Mai tao đi chuộc xe" ở Kết 1 tự ẩn vì thiếu cờ |
| 4 | Mini-game chép bài | 2 ngày | `event:MINIGAME_LO` thay bằng chạy luôn `D03_LO_WIN` |
| 5 | Mini-game cầu dao | 2 ngày | Thay bằng lựa chọn "Chạy ra gạt cầu dao" / "Nằm im": nằm im thì chạy `D03_BREAKER_FAIL` |
| 6 | Giọng đọc | 2 ngày | Mở màn và cuộc gọi chỉ có chữ. Đồng hồ cuộc gọi vẫn chạy theo giây |
| 7 | Drama "Hải! Quay xe!" | 1 ngày | Lựa chọn "Anh quay xe thật mà" ở Hồi 3 tự ẩn. Mất một meme |
| 8 | Cặp 403 ở Hồi 3 | 1 ngày | Kết 1 khó hơn (còn 2 nguồn quan hệ, cần cả hai). Ghi rõ khi cân bằng |

**Không bao giờ cắt:** ghế băng, cuộc gọi, lá thư, lọ muối vừng, tiệm Chú Tám, sổ nợ Bà Ba. Đó là xương sống của truyện.

---

## 5. Kiểm tra phần truyện

### 5.1. Sau M3 (v0.1)

| # | Cách chơi | Phải thấy |
|---|---|---|
| 1 | Hỏi Bà Ba không mua | Lạc Nhổn, quay lại vẫn phải mua; đói và tinh thần giảm |
| 2 | Trà + hướng dương, không đặt giữ chỗ, mặc cả bằng mẹo | Trả 280k thay vì 300k |
| 3 | Đặt giữ chỗ 50k | Câu "Còn đúng cái nịt!" hiện, mất 50k |
| 4 | Đi lạc Nhổn, rồi ăn cơm, tới sau 17:00 | Bà Sáu chào khác, không có lựa chọn dùng mẹo |
| 5 | Đi thẳng tới cổng khi chưa hỏi đường, chưa có tờ rơi | Không vào được, hiện một câu nhắc |
| 6 | Bấm giường khi chưa nhặt quạt hoặc chưa xem lá thư | Không ngủ được, hiện câu nhắc đúng món còn thiếu |

Số tiền chính thức ở `QUEST_DESIGN.md`.

### 5.2. Sau M5 (v0.2)

- Chơi đủ 8 lần trong bảng kiểm tra của `ENDING_DESIGN.md`. Mỗi lần ghi kết thật ra so với kết dự kiến.
- **Kiểm tra kinh tế:** so ví thật với bảng đường tiền trong `QUEST_DESIGN.md`. Người chơi cẩn thận còn khoảng 21.500đ sau khi mua thẻ. Người mắc bẫy giữ chỗ và bị phạt cầu dao phải ghi nợ Cô Tư 2 bữa. Lệch quá 10.000đ thì chỉnh giá trong `QUEST_DESIGN.md`, không chỉnh trong thoại.
- **Kiểm tra cuộc gọi:** đồng hồ chạm 0 đúng tiếng "tút" cuối ở mọi nhánh.

### 5.3. Khi cho người lạ chơi thử (M6)

Hỏi đúng 4 câu sau khi chơi, không giải thích trước:

1. Tí giấu chuyện gì? (Kiểm tra manh mối có đủ rõ không.)
2. Bố Tùng giấu chuyện gì? (Kiểm tra cảnh ghế băng.)
3. Lúc gọi điện, bạn có thấy khó chọn không? (Nếu "không" thì lựa chọn đang quá dễ.)
4. Câu nào bạn còn nhớ?

### 5.4. Chi tiết lịch sử cần kiểm trước khi phát hành

Mọi dòng ghi "cần kiểm chứng" trong `STORY_BIBLE.md` mục 3. Nếu không kiểm được, giữ trong game nhưng **không** ghi vào phần giới thiệu trên itch.io như sự thật. Các chỗ ảnh hưởng tới thoại:

| Chi tiết | Dòng thoại liên quan | Phương án nếu sai |
|---|---|---|
| Bến xe Mỹ Đình mở khoảng 4/2004 | `D00_OPENING_008` | Đổi thẻ thành "Một bến xe mới ở Hà Nội" |
| Tuyến buýt 32 | `D02_BASAU_GREET` | Bỏ số tuyến: "Có cậu đi xe buýt hẹn tí nữa qua xem" |
| Cần chứng minh thư khi đi thi | `D05_E4_001` | Đổi thành "Giấy tờ đi thi cất kỹ chưa?" |
| Cầm đồ nhận chứng minh thư | `D_CHUTAM` | Giữ như câu đùa "lách luật" |
| Chuyển tiền qua bưu điện năm 2004 | `D05_E4_007` | "Bố gửi theo xe khách" |

Giá cả trong game là giá hư cấu để cân bằng, không cần kiểm.

---

## 6. Hình có chữ cần làm (texture chữ)

Làm bằng Canva, Figma hoặc viết tay rồi chụp. Chữ Việt viết tay **không dùng phông**.

| Vật | Nội dung | Phiên bản | Kiểu chữ |
|---|---|---|---|
| Tờ giấy địa chỉ | "Ngõ 199... gần lò Thầy Chín... hỏi thằng Tí" | v0.1 | Chữ bố, khó đọc |
| Tờ rơi phòng 300k | `D01_FLYER_002` | v0.1 | Chữ in, photo mờ |
| Tờ rơi "Lò đậu 99%" | `D01_FLYER_LO99_001` | v0.1 | Chữ in to |
| Lớp tờ rơi "Khoan cắt bê tông" | Trang trí | v0.1 | Chữ in |
| Biển nội quy xóm trọ | `D01_REACH_002` | v0.1 | Sơn đỏ |
| Biển "Cầm đồ – Lãi suất tình cảm" | `D01_CHUTAM_CLOSED_001` | v0.1 | Sơn |
| Sổ nợ Bà Ba (trang "Tiến 404") | `D01_BABA` | v0.1 | Chữ bà cụ |
| Giấy nhắc cầu dao | `D02_RELIC_NOTE_001` | v0.1 | Chữ Tí |
| Bài Toán 3 điểm | `D02_RELIC_TEST_001` | v0.1 | Bút đỏ của thầy |
| Lá thư viết dở | `D02_RELIC_LETTER_001` | v0.1 | Chữ Tí, nhòe cuối |
| Mẩu giấy trong lọ muối vừng | `D02_NIGHT_JAR_002` | v0.1 | Chữ mẹ |
| 4 tờ lịch xé | `T_CAL_*` | v0.2 | Lịch bloc |
| Giấy của bố ở Kết 4 | `D05_E4_009` | v0.2 | Chữ bố, lần này đọc được |
| Bằng khen Kết 2 | `D05_E2_003` | v0.2 | Giấy khen đỏ |

---

## 7. Để dành cho v0.3

Chỉ làm sau khi v0.2 đã lên itch.io:

- Mưa dột đêm Thứ Năm (cài sẵn: mái fibro ở Hồi 2).
- Thêm câu đùa cho các tờ lịch.
- Album meme có trang riêng, mỗi meme một tranh nhỏ.
- Cảnh Tí gọi về nhà nhìn từ phía ông Bảy (tranh tĩnh).

---

## 8. Rủi ro phần truyện

| Rủi ro | Dấu hiệu | Cách xử lý |
|---|---|---|
| Bộ chạy thoại chậm xong | M2 quá 7 ngày | Bỏ `time_limit` và JUMP ở bản đầu; mọi dòng bấm để qua. Cuộc gọi tạm không có đồng hồ |
| Thoại dài, người chơi bỏ qua | Người chơi thử bấm liên tục | Cắt dòng ý nghĩ trước, giữ dòng có lựa chọn |
| Người chơi không hiểu Tí là Tiến | Câu hỏi 1 ở mục 5.3 sai | Thêm một dòng ý nghĩ ở `D03_MEETTI`: "Tiến 404. Tí. Một người." |
| Kết 3 không ai ra | 8 lần thử không có | Hạ điều kiện `rel_baba>=5` xuống 4 |
| Meme làm loãng cảnh buồn | Người chơi cười ở ghế băng | Kiểm tra không có meme ở `D03_BENCH` và trong nhịp 3 cuộc gọi (hiện đã đúng) |

---

## 9. Thứ tự đọc tài liệu khi bắt đầu code

Khi nhờ AI hỗ trợ viết code ở các mốc sau, đưa tài liệu theo thứ tự này để ít lỗi nhất:

1. `NARRATIVE_DATA_SCHEMA.md`: luật dữ liệu.
2. Vài hàng mẫu của `dialogues_8x.csv`.
3. `QUEST_DESIGN.md` mục 2 (số liệu) khi làm chỉ số.
4. `ENDING_DESIGN.md` khi làm kiểm tra kết.

`STORY_BIBLE.md` và `CHARACTER_BIBLE.md` không cần cho code, chỉ cần khi viết thêm thoại.
