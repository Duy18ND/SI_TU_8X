# STORY_IDEAS: Các ý đã chốt

> **Trạng thái:** Dev đã CHỐT HẾT các mục A, B, D, E, F ngày 18/12/2026.
> **`[x]` nghĩa là đã duyệt, không phải đã làm xong.** Tiến độ làm xem `PROGRESS.md`. Khi một ý đã vào tài liệu chính thì tài liệu chính thắng.
> **Đã làm:** N1, F3, F2 (dữ liệu và code; scene chờ chạy lại builder). TM8: E1, E2, E3, B1, B4, F1. TM9: A1–A10, B2, B3, B5, B6, E4, E5, F4, F5, F6. Tài liệu chính cho các mục này: `QUEST_DESIGN.md`, `ENDING_DESIGN.md`.

## A. Cốt truyện và kết

- [x] **A1. Luật chia kết mới** (nên lấy). Xét theo thứ tự 4 → 1 → 3 → 2.
  - Kết 1: `debt_cotu_meals==0 && good_relations>=2 && !flag:called_lie_bo`
  - Kết 3 và Kết 4 giữ điều kiện cũ.
  - Lý do: hiện nói dối cả bố lẫn mẹ vẫn vào được kết tốt, và Kết 3 nuốt đường chơi tử tế.
- [x] **A2. Cảnh mới `D04_TI_CALL`** (nên lấy). Chạy sau `D04_CALL_044`, trước khi chia kết, khi có `ti_will_call`. Bỏ `D05_E1_002` đến `005`. Kết 4 chỉ thêm một thẻ ngắn.
  - *(Tùng gác máy. Tí đứng sau lưng.)*
  - Tí: "Tao có thẻ rồi. Mua từ sáng, giờ mới dám bóc."
  - *(Qua lớp kính bốt: mặt Tí sợ, rồi khóc, rồi cười.)*
  - Tí: "Bố tao bảo... về sửa đài cũng được."
  - Tí, nếu `seen_ti_bike`: "Mai tao đi chuộc xe."
  - Nội tâm nếu `called_lie_bo`: *"Nó nói được. Mình thì chưa."*
  - Nội tâm nếu không: *"Lần đầu nó gọi về mà không có cái hồ."*
- [x] **A3. Nhánh riêng cho "Bố vay tiền bác Bảy à bố?"** Cờ mới `father_loan_admitted`.
  - Bố: "Ừ." / "Năm 85 ông mày cũng vay cho bố đi thi. Bố trượt." / "Nợ của bố. Mày cứ học."
  - Nội tâm ở Kết 1: *"Hai đời đi thi, hai lần đi vay."*
  - Phương án gọn, không có ông nội: "Ừ." / "Nợ của bố. Mày cứ học."
- [x] **A4. Kết 1:** nếu `paid_ti_tea`: *(Dưới ấm trà là một trang sổ. Dòng "Tiến 404 – 12 cốc" đã gạch.)* Nếu `rel_ti<2`: *(Mâm còn thừa một đôi đũa.)*
- [x] **A5. Kết 3:** nếu `called_lie_bo`, Bà Ba: "Gọi xong rồi à? Mặt thế kia là chưa nói hết."
- [x] **A6. Kết 2, bốn nội tâm mới:**
  - Nói dối tất cả: *"Tuần sau gọi, mình sẽ nói thật. Chắc thế."*
  - Có nói thật nhưng dối bố: *"Nói thật với ai cũng được. Trừ bố."*
  - Nói thật với bố, còn nợ: *"Nói thật với bố được rồi. Với cô Tư thì chưa."*
  - Nói thật với bố, thiếu quan hệ: *"Nói thật được rồi. Mà chưa biết kể với ai."*
- [x] **A7. Kết 4:** thêm nội tâm trước câu thú nhận: *"Bố đã vay một lần rồi."*
- [x] **A8. Đọc lá thư (Hồi 2, có trong demo):** *"Y như thư thằng Tí. Chắc ở Hà Nội ai cũng viết thế."*
- [x] **A9. Ghế băng (Hồi 3):** "Bố tao gửi thư ra lò, dặn tao kèm mày, kẻo mất tiền."
- [x] **A10. "Con ăn mì... nhiều lắm":** giữ ngưỡng `>=5` như CSV, sửa tài liệu theo (dữ liệu chỉ cho tối đa 6 gói).

## B. Gục, đói, xe quẹt

**Nguyên tắc đề xuất:** không có cái chết và không có Game Over. Mỗi lần "gục" làm mất thời gian, tiền hoặc sĩ diện, có người trong ngõ đỡ dậy, và trở thành điều phải nói hay giấu trong cuộc gọi Chủ nhật.

- [x] **B1. Đói dần:** `hunger<25` thì không chạy được, đi chậm 30% (số đã có ở `QUEST_DESIGN.md` §2.1, code chưa làm).
- [x] **B2. Ngất vì đói:** `hunger<10`, tối đa một lần mỗi ngày chơi. Màn hình tối, tỉnh ở quán Cô Tư. Cờ mới `fainted`.
  - Cô Tư: "Tỉnh rồi à? Ăn đã, nói sau."
  - Trả 3.000đ hoặc ghi nợ, `hunger+=40`, `time+=30`.
  - Đã nợ đủ 3 bữa: Linh cho bát cơm nguội, không ghi nợ. Không dùng "gói mì cuối trong balo" vì người chơi có thể đã hết mì.
- [x] **B3. Gục vì kiệt sức:** `spirit<=0`. Màn hình "Game Over" giả, dùng đúng một lần.
  - Thẻ: "SĨ TỬ ĐÃ GỤC NGÃ." Hai giây sau: "...Ngủ quên thôi."
  - Tỉnh ở ghế quán Bà Ba: "Học như đánh trận thế thì ai chịu được. Uống đi, bà không ghi."
  - `time+=60`, `hunger-=10`, `spirit=20`.
- [x] **B4. Xe đạp, xích lô quẹt:** chỉ khi người chơi chạy cắt ngang đầu xe. Camera nghiêng, ngã ngồi 1 giây, `spirit-=5`. Không máu, không thương tích. Xe buýt luôn phanh.
  - Thẻ: "Đi đứng thế à? Mắt để ở quê à?"
- [x] **B5. Công tử xe ga quẹt (một lần cả game):** anh ta rút tờ 20.000đ: "Cầm lấy mà mua đôi dép mới."
  - Cầm tiền: `money+=20000; spirit-=10`
  - Không cầm: `spirit+=10`. Nội tâm: *"Sĩ diện no được mấy bữa nhỉ."*
- [x] **B6. Nối vào nhịp mẹ** (nên lấy cùng B2): lựa chọn mới khi có `fainted`.
  - Tùng: "Con... ngất một lần. Giờ ổn rồi mẹ ạ." (`honesty+=1`)
  - Mẹ: "Trời ơi. Ai cho con ăn?"
  - Ngay sau đó là câu có sẵn của bố: "Đưa máy đây."

**Không nên làm:** chết vì tai nạn, thanh thể lực thứ ba, bắt chơi lại từ đầu.

## D. Không gian: ngột ngạt có nhịp

**Đo trong scene hiện tại:** ngõ rộng khoảng 13m, sân 24 × 26m, phòng 404 khoảng 7 × 10m. Cả ba đang rộng hơn cảm giác "xóm trọ chật" mà truyện cần.

**Nguyên tắc đề xuất:** hẹp dần từ phố vào phòng 404. Không làm mê cung, không thêm địa điểm.

- [x] **D1. Bịt bớt trời trên ngõ** (rẻ nhất, không đụng va chạm): tầng trên nhô ra, dây điện chằng chịt, mái hiên, dây phơi bắc ngang.
- [x] **D2. Thu phòng 404** còn khoảng 3,5 × 4,5m, trần khoảng 2,6m. Phải xếp lại 8 món rác, 3 di vật, giường, cửa sổ. Lý do: câu của bố "Ở cái phòng còn bé hơn phòng mày" chỉ đau khi phòng 404 thật sự bé.
- [x] **D3. Ngõ hẹp dần:** đầu ngõ giữ rộng cho quán xá và xe; đoạn cuối trước cổng còn khoảng 4–5m lối đi.
- [x] **D4. Ngách giả:** 2–3 khe ngách tối sâu 3–5m, có rào, xe đạp hoặc chum nước chặn. Nhìn thấy nhiều ngõ nhưng không đi lạc.
- [x] **D5. Sân khu tập thể** vẫn là chỗ thở, nhưng thu còn khoảng 14–16m chiều ngang và thêm đồ cơi nới.
- [x] **D6. Âm thanh và ánh sáng:** tiếng hàng xóm qua tường, quạt kêu, nắng chỉ lọt thành vệt (làm cùng `T32`, `T33`).

### Chuyển Ngõ 199 về Nghĩa Tân (sửa từng bước)

- [x] **N1.** Ghi vị trí mới vào `STORY_BIBLE.md` §3.2, §3.4.
- [x] **N2. Chữ trong game:** `Ngo199LivingCityBuilder.cs:680` "ngoài phố Mỹ Đình" → "ngoài phố"; thêm câu nối trong `D01_INTRO`: "Từ bến xe cuốc bộ về Nghĩa Tân. Hỏi đường bốn lần, lạc năm lần."
- [x] **N3. Scene:** thêm dãy phòng trọ cấp 4 mái fibro dưới chân khu tập thể, làm cùng D2 và D5. Đổi tên `PhoMyDinh_*`, `BusStop_MyDinh2004` khi chạy lại builder.
- Giữ nguyên: tên game, khung tranh bến xe, "Một tiếng sau. Nhổn.", xe khách Mỹ Đình chạy ngang phố.

## E. Ngày giờ chạy liên tục

**Trạng thái:** đã chốt tốc độ 1 : 5; E1–E3 vào demo, E4–E5 làm sau. Trái với `GDD.md` §3 (v0.1 không có đồng hồ chạy nền), nên phải sửa cả GDD và `QUEST_DESIGN.md` §2.2.

- [x] **E1. Đồng hồ chạy:** 1 phút thật = 5 phút game (12 giây thật đổi 1 phút trên HUD). Dừng khi thoại, Sổ Tay, soi giấy, tạm dừng, mở màn. Vẫn giữ `time+=N` và `set:clock`.
- [x] **E2. Trần giờ theo hồi** để giờ không bao giờ bị kéo lùi khi truyện đặt 21:00: Hồi 1 dừng ở 18:30, Hồi 2 trước khi dọn xong dừng ở 20:45, đêm đầu dừng ở 23:00.
- [x] **E3. Nắng theo giờ:** 15:30 nắng gắt → 17:30 vàng → 18:45 chạng vạng → 19:15 đêm, đèn đường bật dần.
- [x] **E4. Ngõ sống theo giờ:** 17:30 trẻ con bị gọi về, 18:00 mùi cơm và bếp than, 19:00 nhạc thời sự vọng từ các nhà (nhạc tự làm).
- [x] **E5. (v0.2) Giờ thời sự trong cuộc gọi:** gọi lúc 19:00–19:45 Chủ nhật thì ông Bảy gắt: "Đang thời sự!" và mất mấy giây. Trả lại lời dặn của bố ở mở màn.
- Giữ nguyên: chơi trọn 3 ngày, 4 ngày xé lịch.

## F. Idol, meme, chấm điểm, thời lượng

- [x] **F1. Chia lại 5 idol** (hiện cả 5 dồn vào Ngày 1). Demo giữ Giang Hồ Đạo Lý, Chiến Thần Review, Chủ Tịch Đa Cấp. Chuyển Anh Phòng 402 sang tối Thứ Năm. Bỏ hoặc để v0.3: Múa Quạt.
- [x] **F2. Đổi tên gợi người hoặc thương hiệu thật:** "Huấn Hoa Tử" → "Anh Cả Đạo Lý"; "Trường Con" → "Đàn Em"; "TTVNOL" → "diễn đàn Trí Tuệ Vỉa Hè"; "Viên Ngọc Rồng", "làng Lá", tên bài hát của Bức Tường → tên nhại.
- [x] **F3. Lỗi lộ truyện:** `DemoEndingUIController.cs` hiện "Đã cất giữ cho Tí" ở cuối demo, trong khi Hồi 3 mới tiết lộ Tiến là Tí. Đổi thành "Đã cất vào balo".
- [x] **F4. Phiếu điểm tuần:** không có điểm tổng hay xếp hạng, vì chủ đề là thôi đo mình bằng người khác. Chỉ hiện số liệu, một câu nhận xét và danh hiệu.
- [x] **F5. Thời lượng (ước tính, chưa đo):** demo 15–20 phút; bản đầy đủ 30–40 phút một lượt.
- [x] **F6. Cập nhật tài liệu theo dữ liệu:** "Hải! Quay xe!" nay diễn ra tối Thứ Hai, không còn ở Hồi 1; album hiện tính 10 meme trong demo.

## C. Ý của bạn

- [ ]
