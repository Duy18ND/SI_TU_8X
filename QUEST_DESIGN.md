# QUEST_DESIGN — Sĩ Tử 8X: America Đình

> **Phiên bản:** 1.1 · 18/12/2026
> **Phụ thuộc:** `STORY_BIBLE.md` (truyện), `CHARACTER_BIBLE.md` (nhân vật, biến quan hệ), `NARRATIVE_DATA_SCHEMA.md` (cú pháp điều kiện và hiệu ứng), `DIALOGUE_DESIGN.md` (mã thoại).
> **Vai trò:** đây là nguồn số liệu chính thức. Mọi con số trong các tài liệu khác là tham khảo; khi lệch, theo tài liệu này.
> **Mọi giá cả là giá trong game (hư cấu, để cân bằng)**, không phải giá thật năm 2004.

---

## 1. Cách đọc tài liệu

### 1.1. Task Mẹ → Task Con

Trả lời câu Q6 của brief: mỗi **Task Mẹ** là một quest chính (`Q..`) hoặc phụ (`S..`). Mỗi Task Mẹ có nhiều **Task Con** (`objective`), mỗi Task Con là **một hành động người chơi làm được bằng một phím** (đi tới, bấm E, soi F, chọn câu). Một Task Con hoàn thành khi một **cờ** (`flag`) được bật. Không Task Con nào kiểm tra hai thứ cùng lúc.

```
Q02_A_INSPECT_ROOM            ← Task Mẹ (quests.csv)
 ├─ OBJ_INSPECT_WINDOW        ← Task Con, xong khi flag:insp_window
 ├─ OBJ_INSPECT_PAINTING      ← Task Con, xong khi flag:insp_painting
 ├─ OBJ_INSPECT_METER         ← Task Con, xong khi flag:insp_meter
 ├─ OBJ_INSPECT_FAN    (tùy)  ← Task Con tùy chọn
 └─ OBJ_INSPECT_ROOF   (tùy)
```

Cấu trúc file và cột ở `NARRATIVE_DATA_SCHEMA.md` mục 4.

### 1.2. Mẫu quest

Mỗi quest có đủ các trường bạn yêu cầu: ID, tên, mục đích truyện, điều kiện bắt đầu, NPC, mục tiêu người chơi, tương tác bắt buộc, thoại, mục tiêu tùy chọn, điều kiện thành công, điều kiện thất bại, phần thưởng, hệ quả truyện.

**Quy ước:**
- **Thất bại** trong game này không bao giờ là Game Over. "Thất bại" nghĩa là người chơi đi nhánh tệ hơn.
- Cú pháp điều kiện, ví dụ: `money>=1000 && flag:kept_letter`.
- Cú pháp hiệu ứng, ví dụ: `money-=1000; rel_baba+=1; flag+=watched_drama`.

---

## 2. Chỉ số và kinh tế (số chính thức)

### 2.1. Chỉ số người chơi

| Biến | Tên hiển thị | Khoảng | Bắt đầu | Hiệu ứng |
|---|---|---|---|---|
| `money` | Ví | 0 trở lên (đồng) | 450000 | Hiện trên HUD và Sổ Tay |
| `hunger` | Cái Bụng | 0–100 (cao là no) | 60 | < 25: đi chậm 30% và không chạy được. < 10: ngất (mục 2.6) |
| `spirit` | Tinh Thần | 0–100 | 70 | < 30: thời gian chọn câu ở cuộc gọi còn 6 giây thay vì 8. = 0: gục (mục 2.6) |
| `honesty` | (ẩn) | 0–3 | 0 | Chỉ tăng trong cuộc gọi Hồi 4 |
| `noodle_count` | (ẩn, hiện ở Kết 2) | 0+ | 0 | Đếm gói mì đã ăn |

### 2.2. Đồng hồ trong game

Đồng hồ chạy thật khi người chơi đang điều khiển nhân vật, nhưng không bao giờ làm hỏng truyện.

- **Tốc độ:** 1 phút thật = 5 phút trong game (12 giây thật đổi 1 phút trên HUD). Dừng khi đang thoại, mở Sổ Tay, soi giấy, tạm dừng, ở menu và lúc mở màn.
- **Trần giờ:** tới trần thì đồng hồ đứng lại, bụng và tinh thần cũng ngừng giảm. Nhờ vậy giờ không bao giờ bị kéo lùi khi truyện đặt mốc mới.

| Đoạn | Trần | Truyện nhảy tới |
|---|---|---|
| Thứ Hai, chưa vào xóm trọ | 18:30 | |
| Thứ Hai, chưa dọn xong phòng 404 | 20:45 | 21:00 |
| Đêm đầu | 23:00 | |
| Thứ Năm, trước khi gặp Tí xong | 11:15 | 11:30 |
| Thứ Năm, ghế băng | 12:45 | 13:00 |
| Thứ Năm, chiều và tối | 20:45 | 21:00 |
| Thứ Năm, từ cầu dao | 23:00 | |
| Chủ nhật | 22:00 | |

- **Nắng theo giờ:** 15:30 gắt → 17:30 vàng → 18:45 chạng vạng → 19:15 đêm. Đèn đường bật lần lượt từ 18:15 tới 19:15.
- **Ngõ theo giờ:** 17:30 trẻ con bị gọi về, 18:00 mùi cơm và bếp than, 19:00 nhạc hiệu thời sự.
- **Chi phí sự kiện:** mỗi sự kiện cộng thêm phút cố định (cột `time_cost` trong dữ liệu).
- **Giờ bắt đầu:** Hồi 1 lúc 15:30 (Thứ Hai). Hồi 3 lúc 5:30 (Thứ Năm). Hồi 4 lúc 17:00 (Chủ nhật).
- **Đồng hồ Ca-Si-Ô:** nếu đã cắm, đồng hồ HUD ẩn. Người chơi vẫn xem giờ được ở bốt V-NÉT và loa lò.

| Sự kiện | `time_cost` (phút) |
|---|---|
| Ngồi quán Bà Ba (mỗi lần) | 15 |
| Đi lạc sang Nhổn | 60 |
| Hóng drama "Hải! Quay xe!" | 10 |
| Ăn cơm Cô Tư | 20 |
| Soi cột điện tờ rơi | 5 |
| Soi một lỗi phòng | 5 |
| Mặc cả với Bà Sáu | 15 |
| Dọn một món rác | 5 |

**Mốc 17:00 (Hồi 1):** tính riêng giờ sự kiện, người chơi cẩn thận tới xóm trọ khoảng 15:50–16:20; đi lạc Nhổn cộng ăn cơm thì quá 17:00 (xem `Q01_MAIN_FIND_ROOM`). Nay cộng thêm giờ đi bộ: mỗi 10 phút thật lang thang là 50 phút trong game. Cần chơi thử để xem mốc 17:00 có quá gắt không.

### 2.3. Bụng và Tinh Thần theo thời gian

| Quy tắc | Giá trị |
|---|---|
| Bụng giảm nền | −1 mỗi 10 phút trong game |
| Tinh Thần giảm nền | −1 mỗi 20 phút trong game |
| Đêm (tua thời gian tới sáng) | Bụng −10; Tinh Thần +15 nếu có quạt, −20 nếu đã cắm quạt |
| Sang ngày chơi mới (sau xé lịch) | Bụng đặt lại = 50; Tinh Thần giữ nguyên rồi −5 |

### 2.4. Bảng giá (giá trong game)

| Món | Giá | Hiệu ứng | Ở đâu |
|---|---|---|---|
| Cốc trà đá | 1.000 | `rel_baba+=1` (tối đa 1 lần mỗi ngày chơi) | Bà Ba |
| Trà + đĩa hướng dương | 2.000 | `rel_baba+=2`, mở mẹo tiền điện (chỉ Hồi 1) | Bà Ba |
| Cơm đậu lướt ván | 3.000 | `hunger+=40` | Cô Tư |
| Cơm thịt rang | 5.000 | `hunger+=70` | Cô Tư |
| Gói mì Mì-Lí-Kẹt | 1.500 | `hunger+=35; noodle_count+=1` | Cô Tư (bán lẻ), nấu ở phòng |
| Thẻ A-Lô | 5.000 | Mở cuộc gọi | Bà Ba (chỉ Chủ nhật) |
| Phòng 404 | 150.000/tháng + 150.000 cọc | Bắt buộc | Bà Sáu |
| Tiền giữ chỗ phòng 405 | 50.000 | Bẫy, mất trắng | Bà Sáu |
| Đề cương lò | 50.000 | Mini-game dễ hơn | Thầy Chín |

### 2.5. Nợ và cầm đồ

**Ghi nợ Cô Tư**
- Mỗi lần ghi nợ ở quán là một bữa cơm đậu: `debt_cotu_meals+=1; debt_cotu_amount+=3000; hunger+=40`. Ngày xé lịch thiếu tiền ghi nợ 5.000 (tiền ăn cả ngày, mục 2.7).
- Trả nợ là trả hết một lần (`money-=debt_cotu_amount`), không trả từng phần.
- Tối đa **3 bữa**. Khi người chơi cần bữa thứ 4: sự kiện `EVT_COTU_SHOUT` (Cô Tư gọi tên giữa ngõ), `spirit-=30`, không được ăn thêm.
- **Đúng hạn** = `debt_cotu_meals==0` lúc bắt đầu cuộc gọi Hồi 4.
- Trả nợ đúng hạn: Cô Tư cho quả trứng, `hunger+=20`.

**Cầm đồ Chú Tám** (giá chuộc = giá cầm + 5.000 "lãi suất tình cảm")

| Đồ | Biến | Nhận | Chuộc | Hậu quả khi đang cắm |
|---|---|---|---|---|
| Quạt con cóc | `pawn_fan` | 40.000 | 45.000 | Đêm Thứ Năm Tinh Thần −20 thay vì +15 |
| Đồng hồ Ca-Si-Ô | `pawn_watch` | 30.000 | 35.000 | Ẩn đồng hồ HUD; nội tâm tội lỗi (quà bố) |
| Chứng minh thư | `pawn_cmt` | 80.000 | 85.000 | Nếu còn cắm lúc gọi → **Kết 4** |

Cầm đồ chỉ mở từ chiều Thứ Năm (Hồi 1 tiệm đóng cửa).

### 2.6. Lưới an toàn (không bao giờ kẹt, không Game Over)

| Tình huống | Xử lý |
|---|---|
| `hunger<10` (`EVT_FAINT`, tối đa một lần mỗi ngày chơi) | Ngất, tỉnh ở quán Cô Tư: `hunger+=40; time+=30; flag+=fainted`. Trả 3.000đ, không đủ thì ghi nợ một bữa. Đã nợ đủ 3 bữa thì Linh cho bát cơm nguội, không ghi nợ. `fainted` mở một câu nói thật với mẹ ở cuộc gọi |
| `spirit<=0` (`EVT_COLLAPSE`) | Gục, tỉnh ở quán Bà Ba: `time+=60; hunger-=10; spirit=20`. Lần đầu có màn "Game Over" giả: "SĨ TỬ ĐÃ GỤC NGÃ." rồi "...Ngủ quên thôi." |
| Chạy cắt ngang đầu xe đạp, xích lô | Ngã ngồi 1 giây, `spirit-=5`, không thương tích. Đi bộ, đứng yên hoặc chạy dọc đường thì xe tự phanh. Xe buýt luôn phanh |
| Chạy cắt ngang xe ga của công tử, lần đầu (`EVT_CONGTU`) | Cầm 20.000đ: `money+=20000; spirit-=10`. Không cầm: `spirit+=10` |
| Đêm đầu, từ lúc mở lọ muối vừng | Không ngất, không gục, để không cắt ngang cảnh cảm xúc |
| Ngày xé lịch mà `money<30000` | Xem mục 2.7 |
| Chủ nhật không đủ 5.000 mua thẻ | Theo thứ tự: (1) nếu `rel_baba>=3`, Bà Ba cho mượn thẻ, ghi sổ (`flag+=baba_loan`); (2) nếu đồng hồ chưa cắm, Bà Ba bảo sang Chú Tám cầm đồng hồ (Chú Tám luôn nhận); (3) nếu đồng hồ đã cắm, Bà Ba vẫn bán chịu: "Lần này thôi đấy." (`flag+=baba_loan`) |
| Bị phạt cầu dao mà không đủ tiền | Bà Sáu trừ vào tiền cọc; không đổi `money`, chỉ đổi thoại |

### 2.7. Ngày xé lịch (Thứ Ba, Thứ Tư, Thứ Sáu, Thứ Bảy)

Mỗi tờ lịch là một thẻ chữ, người chơi bấm để xé.

| Trường hợp | Hiệu ứng |
|---|---|
| `money>=30000` | `money-=30000; noodle_count+=1` |
| `money<30000` | `money=0` (tiêu hết phần còn lại), `noodle_count+=1`, `debt_cotu_meals+=1; debt_cotu_amount+=5000`, `spirit-=10`. Nếu nợ đã 3 bữa → Cô Tư réo tên (`spirit-=30`) thay cho ghi nợ, rồi xé lịch tiếp |

**Câu ghi chú trên tờ lịch** (cố định): xem `DIALOGUE_DESIGN.md`, các cảnh `T_CAL_TUE`, `T_CAL_WED`, `T_CAL_FRI`, `T_CAL_SAT`.

### 2.8. Đường cong tiền (đã kiểm tra)

| Mốc | Cẩn thận (mua trà + hướng dương, 1 bữa thịt rang, mua đề cương) | Chép tay đề cương | Dính bẫy giữ chỗ + cầu dao |
|---|---|---|---|
| Bắt đầu Thứ Hai | 450.000 | 450.000 | 450.000 |
| Sau Hồi 1 | 443.000 | 443.000 | 443.000 |
| Sau thuê phòng, nhặt 10k | 153.000 | 153.000 | 103.000 |
| Đêm đầu (+50k của mẹ) | 203.000 | 203.000 | 153.000 |
| Sau Thứ Ba, Thứ Tư | 143.000 | 143.000 | 93.000 |
| Sau Thứ Năm (đề cương, cơm 5k, mì 1,5k, ±phạt) | 86.500 | 136.500 | 16.500 |
| Sau Thứ Sáu, Thứ Bảy | 26.500 | 76.500 | 0 (+2 bữa nợ) |
| Chủ nhật sau thẻ 5k | 21.500 | 71.500 | Phải cắm đồ hoặc mượn |

Có dùng mẹo Bà Ba: cộng 20.000 vào mọi mốc từ "Sau thuê phòng". Trả hộ nợ trà của Tí: trừ 12.000 từ Thứ Năm.

---

## 3. Cờ (flags)

Danh sách đầy đủ, dùng đúng tên này trong dữ liệu.

| Cờ | Bật khi | Dùng ở |
|---|---|---|
| `got_lost_nhon` | Hỏi Bà Ba mà không mua | Thoại Bà Ba |
| `heard_tien404` | Bà Ba kể "Tiến 404" | Sổ Tay manh mối |
| `got_baba_tip` | Mua trà + hướng dương | Hồi 2 mặc cả |
| `watched_drama` | Hóng "Hải! Quay xe!" | Hồi 3 cặp 403 |
| `took_flyer_room` | Xé tờ rơi phòng 300k | Hồi 2 |
| `took_flyer_lo99` | Nhặt tờ "Lò Thầy Chín đậu 99%" | Hồi 3 câu đùa |
| `seen_vnet_booth` | Bấm E ở bốt V-NÉT Hồi 1 | Hồi 4 thoại |
| `reached_xomtro` | Tới cổng xóm trọ | Mở Hồi 2 |
| `late_after_17h` | Tới xóm trọ sau 17:00 | Hồi 2 |
| `took_deposit_trap` | Đặt 50k giữ chỗ 405 | Hồi 2, Album Meme |
| `insp_window`, `insp_painting`, `insp_meter`, `insp_fan`, `insp_roof` | Soi từng lỗi | Hồi 2 |
| `used_baba_tip` | Dùng mẹo tiền điện | Hồi 3 phạt cầu dao |
| `rented_404` | Thuê xong phòng 404 | Mở dọn phòng |
| `read_breaker_note` | Đọc kỹ giấy nhắc cầu dao | Hồi 3 đêm |
| `found_math_test` | Nhặt bài 3 điểm | Hồi 4 thoại bóc phốt |
| `read_letter` | Đã đọc lá thư (giữ hay vứt) | Điều kiện đi ngủ |
| `kept_letter` | Giữ lá thư | Hồi 3 ghế băng |
| `found_mom_money` | Mở lọ muối vừng | Hồi 4 nhịp mẹ |
| `bought_outline` | Nộp 50k đề cương | Hồi 3 |
| `woke_ti` | Đánh thức Tí | Hồi 3 |
| `knows_father_loan` | Tí nói bố vay tiền (luôn bật ở ghế băng) | Mở trả hộ nợ trà, thoại Hồi 4 |
| `ti_dream_revealed` | Tí kể giấc mơ sửa đài | Hồi 3 cầu dao (thoại) |
| `promised_cover_ti` | Hứa giữ bí mật | Hồi 4 |
| `ti_will_call` | Tí đồng ý tự gọi | Hồi 4: nhịp 1 và cảnh `D04_TI_CALL` |
| `seen_ti_bike` | Thấy xe đạp Tí ở tiệm | Thoại |
| `paid_ti_tea` | Trả hộ 12 cốc trà | Kết 3 |
| `breaker_tripped` | Nhảy cầu dao | Hồi 3 |
| `breaker_caught` | Bị Bà Sáu bắt | Hồi 3 |
| `tuan_secret_revealed` | Tuấn kể thi lại | Thoại |
| `cotu_shouted` | Bị gọi tên giữa ngõ | Thoại Hồi 4 |
| `baba_loan` | Bà Ba cho mượn thẻ | Kết 3 thoại |
| `has_phone_card` | Có thẻ A-Lô | Mở cuộc gọi |
| `called_lie_bo` | Nhịp 3 chọn sĩ diện | Chặn Kết 1; thoại `D04_TI_CALL`, Kết 2, Kết 3 |
| `father_85_revealed` | Bố kể chuyện năm 85 ("Con đang cố") | Kết 1 |
| `father_loan_admitted` | Bố nhận đã vay tiền | Kết 1 |
| `fainted` | Từng ngất vì đói | Nhịp 2 cuộc gọi; phiếu cuối tuần |
| `collapsed` | Từng gục vì kiệt sức | Không lặp màn "Game Over" giả |
| `met_cong_tu` | Đã bị công tử xe ga quẹt | Mỗi ván một lần |
| `ending_1` … `ending_4` | Đã vào kết | Màn hình kết, thành tựu |
| `got_hot_water` | Lấy nước sôi ở phích | Đêm đầu: mở gói mì |
| `baba_tea_thu`, `baba_tea_sun` | Đã uống trà Bà Ba Thứ Năm / Chủ nhật | Giới hạn 1 cốc mỗi ngày chơi |
| `insp_window`, `insp_painting`, `insp_meter`, `insp_fan`, `insp_roof`, `insp_done` | Soi từng lỗi phòng 405 | Hồi 2 soi phòng |

Biến số đếm: `noodle_count`, `honesty`, `debt_cotu_meals`, `debt_cotu_amount`, `rel_baba`, `rel_basau`, `rel_403`, `rel_ti`, `clean_count` (0–8), `roach_tries` (0–3), `good_relations` (tính lúc kiểm tra kết), `faint_day` (ngày ngất gần nhất). Biến thời gian: `day` (1–7, Thứ Hai là 1) và `clock` (phút từ nửa đêm). Danh sách đầy đủ kèm kiểu dữ liệu ở `NARRATIVE_DATA_SCHEMA.md`. Đồ cắm là cờ: `pawn_fan`, `pawn_watch`, `pawn_cmt`.

---

## 4. Sơ đồ phụ thuộc

```
Q00_OPENING
   └─► Q01_MAIN_FIND_ROOM
         ├─ Q01_A_ASK_BABA (bắt buộc)
         ├─ Q01_B_FLYER (bắt buộc)
         ├─ S01_DRAMA_HAI (tùy chọn)
         ├─ S02_COTU_FIRST_MEAL (tùy chọn)
         └─ S03_VNET_BOOTH (tùy chọn, chỉ cài)
   └─► Q02_A_INSPECT_ROOM ─► Q02_B_NEGOTIATE ─► Q02_C_CLEAN_404 ─► Q02_D_FIRST_NIGHT
                                                                    │ [HẾT DEMO v0.1]
   └─► T_CAL_TUE_WED
   └─► Q03_A_LO_MORNING ─► Q03_B_MEET_TI ─► Q03_C_BENCH_TALK
   └─► Q03_D_AFTERNOON (S04_PAY_TI_TEA, S05_TI_BIKE, S06_BABA_TEA_THU tùy chọn)
   └─► Q03_E_BREAKER ─► Q03_F_ROOM403
   └─► T_CAL_FRI_SAT
   └─► Q04_A_PREP (S07_BABA_TEA_SUN tùy chọn) ─► Q04_B_CALL ─► Q04_C_ENDING
```

---

## 5. Quest chi tiết

### Q00_OPENING — "Con nhà người ta"

| Trường | Nội dung |
|---|---|
| Loại | Chính, không tương tác (tranh tĩnh) |
| Mục đích truyện | Đặt Tí, "cửa sổ nhìn ra hồ", tờ giấy địa chỉ, lời hẹn Chủ nhật |
| Bắt đầu | Bấm "Chơi mới" |
| NPC | `BO`, `ME`, `ONG_BAY`, `LOA_BEN_XE`, `XE_OM` |
| Mục tiêu | Bấm để qua 7 khung tranh (có nút bỏ qua sau lần chơi đầu) |
| Tương tác bắt buộc | Không |
| Thoại | `D00_OPENING_*` |
| Tùy chọn | Không |
| Thành công | Xem hết khung 7 |
| Thất bại | Không có |
| Phần thưởng | `money=450000`; vật phẩm `item_address_note`, `item_muoi_vung_jar`, `item_noodle_pack` |
| Hệ quả | Mở `Q01_MAIN_FIND_ROOM`; Album Meme: `MEME_AMERICA_DINH`, `MEME_TAM_CHIEU` |

---

### Q01_MAIN_FIND_ROOM — "Tìm chỗ trọ trước 17h"

| Trường | Nội dung |
|---|---|
| Loại | Chính (Task Mẹ của Hồi 1) |
| Mục đích truyện | Ở Hà Nội thông tin có giá; ngõ vận hành bằng quan hệ |
| Bắt đầu | Xong `Q00_OPENING`; đặt người chơi ở `LOC_NGO199`, 15:30 |
| NPC | `BA_BA`, `CO_TU`, `TUAN`, `LINH`, `HAI` |
| Mục tiêu | Nhặt balo (E) → mở Sổ Tay (Tab) đọc tờ giấy → hỏi đường Bà Ba → xé tờ rơi → đi tới xóm trọ |
| Tương tác bắt buộc | `OBJ_PICK_BAG`, `OBJ_OPEN_NOTEBOOK`, `Q01_A_ASK_BABA`, `Q01_B_FLYER`, `OBJ_REACH_XOMTRO` |
| Thoại | `D01_*` |
| Tùy chọn | `S01_DRAMA_HAI`, `S02_COTU_FIRST_MEAL`, `S03_VNET_BOOTH`, nhặt tờ "Lò đậu 99%" |
| Thành công | Tới cổng xóm trọ (`OBJ_REACH_XOMTRO`). Chỉ vào được khi `heard_tien404 && took_flyer_room` |
| Thất bại | Tới sau 17:00 → `flag+=late_after_17h`. Vẫn tiếp tục |
| Phần thưởng | Không |
| Hệ quả | `late_after_17h`: Bà Sáu chào khác, ẩn lựa chọn dùng mẹo tiền điện ở Hồi 2 |

#### Q01_A_ASK_BABA — "Hỏi đường phải ngồi"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Lựa chọn đầu tiên có trọng lượng; nghe "Tiến 404" lần đầu (manh mối tầng 1) |
| Bắt đầu | Bấm E vào Bà Ba |
| NPC | `BA_BA` |
| Mục tiêu | Nhờ Bà Ba đọc tờ giấy địa chỉ |
| Thoại | `D01_BABA_*` |
| Lựa chọn | (1) Hỏi không mua → nhánh "lạc Nhổn" trong `D01_BABA`: `flag+=got_lost_nhon; rel_baba-=1; hunger-=15; spirit-=10; time+=60`, quay lại vẫn phải mua. (2) Trà 1k: `money-=1000; rel_baba+=1`. (3) Trà + hướng dương 2k: `money-=2000; rel_baba+=2; flag+=got_baba_tip` |
| Thành công | `flag:heard_tien404` (Bà Ba dịch giấy và kể chuyện Tiến) |
| Thất bại | Không |
| Phần thưởng | Đường tới xóm trọ hiện trên Sổ Tay; ghi chú "Tiến 404 – nợ 12 cốc" |
| Hệ quả | `got_baba_tip` mở câu mặc cả Hồi 2. `rel_baba` là nền cho Kết 1 và Kết 3 |

#### Q01_B_FLYER — "Cột điện ba lớp"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Lời nói dối đầu tiên về phòng trọ (tờ rơi) |
| Bắt đầu | Sau `Q01_A_ASK_BABA` (trước đó cột điện chỉ có nội tâm "Chữ còn khó đọc hơn chữ bố") |
| Mục tiêu | Soi (F) cột điện, xé tờ "Phòng rộng thoáng... 300k/tháng" |
| Tùy chọn | Nhặt tờ "Lò Thầy Chín đậu 99%" → `flag+=took_flyer_lo99` |
| Thành công | `flag:took_flyer_room` |
| Phần thưởng | Vật phẩm `item_flyer_room` (Sổ Tay so sánh với phòng thật ở Hồi 2) |
| Hệ quả | `took_flyer_lo99` mở 1 câu đùa ở lò, `spirit+=5` |

#### S01_DRAMA_HAI — "Hải! Quay xe!"

| Trường | Nội dung |
|---|---|
| Loại | Phụ, sự kiện |
| Mục đích truyện | Giới thiệu cặp 403, cài câu trả về ở Hồi 3 |
| Bắt đầu | Tối Thứ Hai (21:00), sau khi dọn xong phòng 404 và trước khi mở lọ muối vừng, ở ngoài cổng xóm trọ |
| NPC | `TUAN`, `LINH`, `HAI` |
| Mục tiêu | Bấm E vào đám đông để xem, hoặc đi tiếp |
| Lựa chọn | Xem → `spirit+=15; time+=10; flag+=watched_drama`; mở trang Sổ Tay Hóng Chuyện; Album `MEME_QUAY_XE`. Đi tiếp → không có gì |
| Thành công | `watched_drama` |
| Hệ quả | Hồi 3: mở câu "Anh quay xe thật mà" |

#### S02_COTU_FIRST_MEAL — "Luật sổ nợ"

| Trường | Nội dung |
|---|---|
| Loại | Phụ, tùy chọn |
| Mục đích truyện | Dạy luật nợ trước khi người chơi cần nó |
| NPC | `CO_TU` |
| Lựa chọn | Cơm đậu 3k (`hunger+=40`), cơm thịt rang 5k (`hunger+=70`), ghi nợ (một bữa cơm đậu, 3k, tính vào giới hạn 3 bữa), mua 1 gói mì 1,5k mang về (chỉ từ Thứ Năm), chưa ăn |
| Thành công | Ăn hoặc nghe luật |
| Hệ quả | Ghi nợ từ Thứ Hai vẫn phải trả trước cuộc gọi |

#### S03_VNET_BOOTH — "Bốt điện thoại"

| Trường | Nội dung |
|---|---|
| Loại | Phụ, chỉ cài |
| Mục tiêu | Bấm E vào bốt V-NÉT |
| Hệ quả | `flag+=seen_vnet_booth`; nội tâm *"Chủ nhật quay lại đây."*; Sổ Tay ghi "Chủ nhật: gọi về số bác Bảy" |

---

### Q02_A_INSPECT_ROOM — "Ảnh chỉ mang tính minh họa"

| Trường | Nội dung |
|---|---|
| Loại | Chính |
| Mục đích truyện | Người chơi tự soi để không bị lừa; lời nói dối về phòng |
| Bắt đầu | `flag:reached_xomtro` (bật khi xong `Q01_MAIN_FIND_ROOM`) |
| NPC | `BA_SAU` |
| Mục tiêu | Nghe Bà Sáu chào → (lựa chọn giữ chỗ) → soi đủ 3 lỗi bắt buộc |
| Tương tác bắt buộc | `OBJ_INSPECT_WINDOW`, `OBJ_INSPECT_PAINTING`, `OBJ_INSPECT_METER` |
| Thoại | `D02_BASAU_*`, `D02_INSPECT_*` |
| Tùy chọn | `OBJ_INSPECT_FAN`, `OBJ_INSPECT_ROOF` (mỗi cái `spirit+=3`, thêm 1 câu chống chế) |
| Lựa chọn | Đặt 50k giữ chỗ trước khi soi → `money-=50000; flag+=took_deposit_trap`. "Cho cháu xem đã" → không mất gì |
| Thành công | Đủ 3 cờ `insp_*` bắt buộc → nội tâm *"Ảo thật đấy."*, Album `MEME_AO_THAT` |
| Thất bại | Không có (không soi thì không đi tiếp) |
| Hệ quả | `took_deposit_trap`: Bà Sáu không trả 50k ở Q02_B, Album `MEME_CAI_NIT` |

### Q02_B_NEGOTIATE — "Một tháng nhà, một tháng cọc"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Bà Sáu có lý do để khó tính (bị Tiến quỵt tiền điện) — manh mối tầng 1 |
| Bắt đầu | Xong `Q02_A_INSPECT_ROOM` |
| NPC | `BA_SAU` |
| Mục tiêu | Thuê phòng 404 |
| Lựa chọn | Trả đủ 300k: `money-=300000`. Dùng mẹo (cần `got_baba_tip && !late_after_17h`): `money-=280000; rel_basau-=1; flag+=used_baba_tip` |
| Thành công | `flag+=rented_404` |
| Thất bại | Không đủ tiền: không xảy ra được (tiền tối thiểu lúc này ≥ 343.000) |
| Phần thưởng | Chìa khóa phòng 404 |
| Hệ quả | `used_baba_tip` → phạt cầu dao 30k thay vì 20k |

### Q02_C_CLEAN_404 — "Bãi rác của thằng Tiến"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Manh mối tầng 2; Tùng bước vào căn phòng của lời nói dối |
| Bắt đầu | `flag:rented_404` |
| Mục tiêu | Dọn 8 món rác (E). Con gián phải đuổi 3 lần |
| Tương tác bắt buộc | 8 `OBJ_CLEAN_*`; nhặt quạt con cóc và xem lá thư (chưa làm thì giường chưa cho ngủ) |
| Thoại | `D02_RELIC_*` |
| Di vật | Giấy nhắc cầu dao (đọc kỹ → `read_breaker_note`), bài Toán 3 điểm (`found_math_test`), lá thư viết dở (giữ → `kept_letter`, vứt → không có cờ) |
| Đồ dùng được | Tờ 10.000đ (`money+=10000`), quạt con cóc (`item_fan`), bếp lò xo (`item_coil_stove`) |
| Thành công | Đủ 8 món |
| Hệ quả | `kept_letter` mở "Đưa lại lá thư" (Tí +2). `read_breaker_note` mở "Rút quạt trước" |

### Q02_D_FIRST_NIGHT — "Đêm đầu tiên"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Sự thương của mẹ; kết demo v0.1 |
| Bắt đầu | Xong `Q02_C_CLEAN_404` |
| Mục tiêu | Xin nước sôi (phích Bình Minh) → úp mì → mở lọ muối vừng → nằm xuống |
| Tương tác bắt buộc | `OBJ_THERMOS`, `OBJ_NOODLE`, `OBJ_MUOI_VUNG`, `OBJ_BED` |
| Thành công | Nằm xuống giường (cần `item_fan` và `read_letter`) |
| Phần thưởng | `money+=50000; flag+=found_mom_money; noodle_count+=1; hunger+=35` |
| Hệ quả | Thẻ "Còn 6 ngày. Còn một cuộc gọi." **Hết demo v0.1.** v0.2 chuyển sang `T_CAL_TUE_WED` |

---

### T_CAL_TUE_WED và T_CAL_FRI_SAT — Xé lịch

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Đi qua 4 ngày không chơi; giữ áp lực tiền |
| Mục tiêu | Bấm để xé từng tờ |
| Hiệu ứng | Theo mục 2.7 |
| Thoại | `T_CAL_TUE`, `T_CAL_WED`, `T_CAL_FRI`, `T_CAL_SAT` |

---

### Q03_A_LO_MORNING — "Chảo lửa"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Áp lực lò; cái giá của tờ đề cương |
| Bắt đầu | Xong `T_CAL_TUE_WED`; `LOC_LO`, 5:30 |
| NPC | `THAY_CHIN` (loa), `HOC_SINH` |
| Mục tiêu | Nghe loa thu tiền → chọn đề cương → mini-game 90 giây |
| Lựa chọn | Nộp 50k: `money-=50000; flag+=bought_outline` (mini-game ít nút hơn). Chép tay: `spirit-=15` (mini-game nhiều nút hơn). Nếu `money<50000` chỉ còn chép tay |
| Mini-game | Bấm đúng nhịp chống gục, chép đủ 3 dòng. Thắng: `spirit+=5`. Thua: `spirit-=10`. Không có thất bại cứng |
| Tùy chọn | `took_flyer_lo99` → câu đùa, `spirit+=5` |
| Thành công | Hết 90 giây |
| Hệ quả | Album `MEME_KHONG_LAM_THE` |

### Q03_B_MEET_TI — "Bùi Văn Tiến!"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Manh mối tầng 3: Tiến 404 chính là Tí |
| Bắt đầu | Sau mini-game |
| NPC | `TI`, `THAY_CHIN` |
| Lựa chọn | Đánh thức Tí: `rel_ti+=1; spirit+=10; flag+=woke_ti` (được "đề tủ"). Kệ cho thầy gọi: `rel_ti-=1; spirit+=20` |
| Thành công | Xác nhận danh tính (cả hai nhánh) |
| Hệ quả | `rel_ti` bắt đầu tích lũy |

### Q03_C_BENCH_TALK — "Ghế băng" (cảnh trọng tâm)

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Hiểu Tí; twist bố vay tiền; lời nhờ của Tí |
| Bắt đầu | Xong `Q03_B_MEET_TI` |
| NPC | `TI` |
| Mục tiêu | Ngồi xuống ghế băng (E) và nói chuyện |
| Lựa chọn 1 | Đưa lại lá thư (cần `kept_letter`): `rel_ti+=2`. Hỏi thật: `rel_ti+=1`. Trêu: `rel_ti-=1` |
| Sự kiện bắt buộc | Twist: `flag+=knows_father_loan` (luôn xảy ra) |
| Sự kiện điều kiện | `rel_ti>=2` → giấc mơ sửa đài: `flag+=ti_dream_revealed` |
| Lựa chọn 2 (lời nhờ) | "Ừ, tao không nói": `flag+=promised_cover_ti`. "Mày tự gọi về mà nói": nếu `rel_ti>=2` → `flag+=ti_will_call`, ngược lại Tí bỏ đi, không cờ. "Tao chưa hứa được": không cờ |
| Thành công | Hết cảnh |
| Hệ quả | Quyết định nhịp 1 của cuộc gọi và cảnh Kết 1 |

### Q03_D_AFTERNOON — "Xoay tiền"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Hệ quả kinh tế; mở cầm đồ; thấy Tí túng đến mức nào |
| Bắt đầu | Xong `Q03_C_BENCH_TALK`; `LOC_NGO199`, 13:00 |
| NPC | `CO_TU`, `CHU_TAM`, `BA_BA` |
| Mục tiêu | Ăn trưa (bắt buộc một trong: cơm 3k/5k, mì 1,5k, ghi nợ) → về xóm trọ trước 21:00 |
| Tùy chọn | Cầm đồ (mục 2.5); `S04_PAY_TI_TEA`; `S05_TI_BIKE`; `S06_BABA_TEA_THU` |
| Thành công | Đã ăn và về phòng |
| Thất bại | Không về trước 21:00 → tự động về, `spirit-=5` |
| Hệ quả | Nợ và đồ cắm theo người chơi tới Chủ nhật |

#### S04_PAY_TI_TEA — "Mười hai cốc"

| Trường | Nội dung |
|---|---|
| Bắt đầu | `flag:knows_father_loan` (đã gặp Tí) và `money>=12000` |
| NPC | `BA_BA` |
| Hiệu ứng | `money-=12000; rel_baba+=2; flag+=paid_ti_tea` |
| Hệ quả | Bà Ba kể về cuốn sổ hai chục năm; Kết 3 gạch tên Tiến |

#### S05_TI_BIKE — "Xe đạp Hòa Bình"

| Trường | Nội dung |
|---|---|
| Bắt đầu | Vào tiệm Chú Tám |
| Mục tiêu | Soi (F) chiếc xe trên kệ |
| Hiệu ứng | `flag+=seen_ti_bike`; nội tâm; không đổi số |
| Hệ quả | Thoại Kết 1 (nếu `ti_will_call`): Tí nhắc chuyện chuộc xe |

#### S06_BABA_TEA_THU — "Ghé trà chiều"

| Trường | Nội dung |
|---|---|
| Hiệu ứng | `money-=1000; rel_baba+=1; time+=15` (1 lần) |
| Hệ quả | Một câu chuyện ngắn của Bà Ba; đường tới Kết 3 |

### Q03_E_BREAKER — "Camera chạy bằng cơm"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Trả di vật cầu dao; Bà Sáu "theo dõi" cả dãy |
| Bắt đầu | Về phòng buổi tối |
| NPC | `BA_SAU` |
| Mục tiêu | Nấu mì: `hunger+=35; noodle_count+=1`. Chưa có gói mì thì mua ngay 1.500đ; không đủ tiền thì Linh cho |
| Lựa chọn | Có `read_breaker_note`: "Rút quạt trước" → không sự cố. Hoặc cắm cả hai → `flag+=breaker_tripped`, mini-game 15 giây: đèn pin (F) ra hành lang gạt cầu dao. Kịp: không mất tiền. Không kịp: `flag+=breaker_caught; money-=20000` (`30000` nếu `used_baba_tip`), Album `MEME_CAMERA_COM` |
| Hệ quả | Không đổi quan hệ; chỉ tiền |

### Q03_F_ROOM403 — "Nhà em bao việc!"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Tiếng cười; tấm gương Tuấn |
| Bắt đầu | Sau `Q03_E_BREAKER` |
| NPC | `TUAN`, `LINH`, `BA_SAU` (giọng vọng) |
| Lựa chọn | "Nhà em bao việc!": `spirit+=5`, Album `MEME_BAO_VIEC`. Hòa giải: `rel_403+=2; hunger+=30`. "Anh quay xe thật mà" (cần `watched_drama`): `rel_403+=1; spirit+=10` |
| Sự kiện điều kiện | `rel_403>=2` → `flag+=tuan_secret_revealed` |
| Thành công | Đóng cửa, đi ngủ (đêm: mục 2.3) |
| Hệ quả | `rel_403` là một trong ba quan hệ của Kết 1 |

---

### Q04_A_PREP — "Trước 60 giây"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Gom mọi món nợ về một chỗ trước cuộc gọi |
| Bắt đầu | Xong `T_CAL_FRI_SAT`; `LOC_NGO199`, 17:00 Chủ nhật |
| NPC | `CO_TU`, `CHU_TAM`, `BA_BA`, `TI` (nếu `ti_will_call`) |
| Mục tiêu (checklist Sổ Tay, tự xếp thứ tự) | `OBJ_PAY_COTU` (chỉ hiện nếu có nợ), `OBJ_REDEEM_CMT` (nếu `pawn_cmt`), `OBJ_BUY_CARD` (bắt buộc) |
| Tùy chọn | Trả nợ trà Tí (nếu chưa), chuộc quạt/đồng hồ, `S07_BABA_TEA_SUN`, nói chuyện với Tí ở bốt |
| Thành công | `flag:has_phone_card` |
| Thất bại | Không có (lưới an toàn mục 2.6) |
| Phần thưởng | Trả nợ Cô Tư đủ: trứng, `hunger+=20` |
| Hệ quả | Trạng thái nợ và CMT lúc bước vào bốt quyết định kết |

#### S07_BABA_TEA_SUN — "Cốc trà cuối tuần"

| Trường | Nội dung |
|---|---|
| Hiệu ứng | `money-=1000; rel_baba+=1` (1 lần) |
| Lưu ý | Mua thẻ ở quán Bà Ba **không** cộng quan hệ |

### Q04_B_CALL — "60 giây"

| Trường | Nội dung |
|---|---|
| Mục đích truyện | Trả lời câu hỏi của cả game |
| Bắt đầu | `flag:has_phone_card`; bấm E vào bốt V-NÉT |
| NPC | `ONG_BAY`, `ME`, `BO` (giọng) |
| Cơ chế | Đồng hồ 60 giây trên máy. Mỗi lựa chọn 8 giây (6 nếu `spirit<30`). Không chọn = câu "giấu" đầu tiên của nhịp đó |
| Nhịp 1 (ông Bảy) | Bao che: nếu `promised_cover_ti` thì `rel_ti+=1`. "Tí gầy lắm": `honesty+=1`. Bóc phốt (cần `found_math_test` để nói "3 điểm Toán", không có thì chỉ nói "nhìn ra tường"): `honesty+=1; rel_ti-=3` (−5 nếu `promised_cover_ti`). Trả quyền cho Tí (cần `ti_will_call`): `honesty+=1; rel_ti+=2` |
| Nhịp 2 (mẹ) | "Con ổn lắm mẹ ơi!": không đổi, Album `MEME_THIS_IS_FINE`. Lọ muối vừng (cần `found_mom_money`): `honesty+=1`. "Ăn mì nhiều lắm" (cần `noodle_count>=5`): `honesty+=1`. "Con... ngất một lần" (cần `fainted`): `honesty+=1` |
| Nhịp 3 (bố) | Nếu `pawn_cmt` → nhánh CMT, chuyển thẳng `ending_4`. Ngược lại: sĩ diện `flag+=called_lie_bo`; "Con đang cố": `honesty+=1; flag+=father_85_revealed`; "Bố vay tiền bác Bảy à?": `honesty+=1; flag+=father_loan_admitted` |
| Giờ thời sự | Gọi lúc 19:00–19:45 thì ông Bảy gắt "Đang thời sự!" trước nhịp 1, mất thêm vài giây |
| Thành công | Tiếng tút tút |
| Hệ quả | Kiểm tra kết (`ENDING_DESIGN.md`) |

> **Ngưỡng mì:** giữ `noodle_count>=5`. Ngưỡng 7 ở bản trước không ai đạt được, vì tới Chủ nhật dữ liệu chỉ cho tối đa 6 gói.

### Q04_C_ENDING — "Kết"

Toàn bộ ở `ENDING_DESIGN.md`.

---

## 6. Kiểm tra "không lựa chọn giả"

| Lựa chọn | Tiền | Bụng | Tinh Thần | Quan hệ | Thoại sau | Kết |
|---|---|---|---|---|---|---|
| Hỏi Bà Ba không mua / trà / trà + hướng dương | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Hóng drama | | | ✓ | | ✓ | |
| Ăn / ghi nợ Cô Tư | ✓ | ✓ | | | ✓ | ✓ |
| Đặt giữ chỗ | ✓ | | | | ✓ | |
| Dùng mẹo tiền điện | ✓ | | | ✓ | ✓ | |
| Giữ / vứt lá thư | | | | ✓ | ✓ | ✓ |
| Đọc giấy cầu dao | ✓ | | | | ✓ | |
| Đề cương / chép tay | ✓ | | ✓ | | | |
| Đánh thức Tí / kệ | | | ✓ | ✓ | | ✓ |
| Trả thư / hỏi / trêu | | | | ✓ | ✓ | ✓ |
| Hứa / bảo Tí tự gọi / không hứa | | | | ✓ | ✓ | ✓ |
| Cầm từng món | ✓ | | ✓ | | ✓ | ✓ |
| Trả hộ nợ trà | ✓ | | | ✓ | ✓ | ✓ |
| Cầu dao | ✓ | | | | ✓ | |
| Cầm / không cầm tiền công tử | ✓ | | ✓ | | ✓ | |
| 3 câu với cặp 403 | | ✓ | ✓ | ✓ | ✓ | ✓ |
| 3 nhịp cuộc gọi | | | | ✓ | ✓ | ✓ |

Mọi lựa chọn đều đổi ít nhất một cột.

---

## 7. Điểm cần bạn cân bằng khi chơi thử

1. **Kết 1 và cặp 403:** chỉ câu "Hòa giải" cho `rel_403` đủ 2. Nếu người chơi thử thấy câu "quay xe" bị thiệt, có thể cho hóng drama ở Hồi 1 cộng `rel_403+=1`.
2. **Kết 3:** cần `rel_baba>=5`, tức gần như phải trả hộ nợ trà của Tí và ghé trà hai ngày, và không đủ điều kiện Kết 1. Đây là chủ ý (kết bí mật), nhưng nay hiếm hơn trước.
3. **Đồng hồ Hồi 1:** đồng hồ nay chạy 1:5. Nếu người chơi thử hầu như luôn trễ 17:00, lùi giờ bắt đầu về 15:00 hoặc giảm tốc độ.
