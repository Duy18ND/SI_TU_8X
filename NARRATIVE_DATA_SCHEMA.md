# NARRATIVE_DATA_SCHEMA: Cấu trúc dữ liệu cốt truyện cho Unity 6

**Dự án:** SĨ TỬ 8X: AMERICA ĐÌNH (KIẾP Ở TRỌ)
**Phiên bản tài liệu:** 1.1 (18/12/2026)

**Vai trò:** đây là nguồn chính thức cho **tên biến, tên cờ, cú pháp điều kiện, cú pháp hiệu ứng và định dạng file**. Khi tài liệu khác viết lệch tên, theo tài liệu này.

**Không có C# ở đây.** Tài liệu chỉ mô tả dữ liệu và luật đọc dữ liệu bằng lời, để sau này viết code theo.

---

## 1. Nguyên tắc

1. **Mọi chữ người chơi đọc đều nằm trong file dữ liệu, không nằm trong code.** Sửa một câu thoại không cần mở Unity Editor để sửa script.
2. **CSV là định dạng chính.** Mở và sửa được bằng Excel hoặc Google Sheets, dễ so sánh khi dùng Git. JSON chỉ là định dạng xuất ra nếu cần (mục 10).
3. **Một hệ thống dùng chung cho mọi thứ.** Thoại, thẻ chữ, ý nghĩ, lựa chọn, rẽ nhánh và kiểm tra kết đều là hàng trong cùng một bảng thoại. Không viết code riêng cho từng cảnh.
4. **Điều kiện và hiệu ứng là chuỗi chữ ngắn**, đọc bằng một bộ đọc nhỏ. Không cần ngôn ngữ kịch bản phức tạp, không cần plugin.
5. **Mã (ID) bằng tiếng Anh, không dấu. Chữ hiển thị bằng tiếng Việt có dấu.**

## 2. Các file

Đặt trong `Assets/StreamingAssets/Narrative/` (đọc được khi build) hoặc `Assets/Resources/Narrative/` (gói vào bản build). Chọn một chỗ và giữ nguyên.

| File | Nội dung | Số hàng hiện có | Trạng thái |
|---|---|---|---|
| `dialogues_8x.csv` | Mọi dòng thoại, thẻ chữ, lựa chọn, rẽ nhánh | 518 | Đã có, đầy đủ v0.2 (nguồn chính) |
| `quests_8x.csv` | Task Mẹ: quest chính, phụ, xé lịch | 26 | Đã có |
| `objectives_8x.csv` | Task Con của từng quest | (tự điền theo `QUEST_DESIGN.md`) | Mẫu ở mục 4.2 |
| `variables_8x.csv` | Mọi biến số và cờ, giá trị đầu | 70 | Đã có |
| `items_8x.csv` | Vật phẩm trong balo | 11 | Đã có |
| `speakers_8x.csv` | Người nói, tên hiển thị | 25 | Đã có |
| `triggers_8x.csv` | Vật nào trong cảnh gọi cảnh thoại nào | (điền khi dựng cảnh 3D) | Mẫu ở mục 9.3 |

**Mã hóa:** UTF-8, có hoặc không có BOM đều được, nhưng cả dự án dùng một kiểu. Dấu phân cách là dấu phẩy. Ô có dấu phẩy, dấu ngoặc kép hoặc xuống dòng thì bọc trong ngoặc kép (Excel và Google Sheets tự làm).

**Lưu ý Excel:** Excel trên Windows hay mở file UTF-8 không BOM thành chữ lỗi. Cách an toàn: sửa bằng Google Sheets rồi tải về dạng CSV, hoặc trong Excel dùng Data > From Text/CSV và chọn UTF-8.

---

## 3. `dialogues_8x.csv`: bảng thoại

### 3.1. Cột

| Cột | Bắt buộc | Kiểu | Ý nghĩa |
|---|---|---|---|
| `line_id` | có | chữ | Mã duy nhất, dạng `SCENE_ID_001` |
| `scene_id` | có | chữ | Mã cảnh. Cảnh bắt đầu ở dòng đầu tiên của nó |
| `speaker_id` | có, trừ JUMP | chữ | Theo `speakers_8x.csv` |
| `line_type` | có | `LINE` / `THOUGHT` / `CARD` / `CHOICE` / `JUMP` | Xem 3.2 |
| `text_vi` | có, trừ JUMP | chữ | Chữ hiển thị. Được chứa `{tên_biến}` |
| `condition` | không | điều kiện | Mục 6 |
| `effects` | không | hiệu ứng | Mục 7 |
| `next_id` | có | mã dòng / `CG:NHÓM` / `END` | Dòng kế |
| `else_id` | không | như trên | Đi đâu khi điều kiện sai |
| `choice_group` | có với CHOICE | chữ | Tên nhóm lựa chọn, duy nhất trong cảnh |
| `time_limit` | không | số giây | LINE: tự chạy sau N giây. CHOICE: thời gian chọn (đọc ở lựa chọn đầu của nhóm) |
| `is_default` | không | `1` hoặc trống | Lựa chọn tự lấy khi hết giờ |
| `meme_tag` | không | chữ | Mã meme, để thống kê; hiệu ứng `album+=` mới là thứ mở Album |
| `voice_file` | không | chữ | Tên file âm thanh, không đuôi |
| `notes` | không | chữ | Ghi chú cho người làm, không hiện trong game |

### 3.2. Loại dòng

| Loại | Hiện gì | Người chơi làm gì |
|---|---|---|
| `LINE` | Hộp thoại có tên người nói | Bấm để qua, hoặc tự qua nếu có `time_limit` |
| `THOUGHT` | Chữ nghiêng, không tên, không khung người nói | Như LINE |
| `CARD` | Thẻ chữ giữa màn hình, nền tối hoặc trên ảnh tĩnh | Như LINE |
| `CHOICE` | Một nút lựa chọn | Chọn |
| `JUMP` | Không hiện gì | Không làm gì. Chỉ để kiểm điều kiện, áp hiệu ứng và rẽ |

### 3.3. Luật chạy một dòng

Đây là toàn bộ luật bộ chạy thoại cần làm theo:

1. **Tới một dòng** (không phải CHOICE), kiểm tra `condition`.
   - Trống hoặc đúng: áp `effects`, hiện dòng (JUMP thì không hiện), rồi đi tới `next_id`.
   - Sai: đi tới `else_id`. Nếu `else_id` trống thì đi tới `next_id` mà không hiện dòng, không áp hiệu ứng.
2. **Gặp `CG:NHÓM`:** gom mọi hàng CHOICE trong cùng cảnh có `choice_group` = NHÓM. Ẩn hàng nào có điều kiện sai. Hiện phần còn lại theo thứ tự trong file.
3. **Người chơi chọn:** áp `effects` của lựa chọn đó, đi tới `next_id` của nó.
4. **Hết giờ chọn:** lấy lựa chọn có `is_default=1`. Lựa chọn mặc định không được có điều kiện.
5. **`END`:** kết thúc cảnh, trả quyền điều khiển cho người chơi.
6. **`next_id` trỏ sang cảnh khác:** chạy luôn cảnh đó, không trả quyền điều khiển.
7. **Hiệu ứng áp ngay khi dòng hiện**, trước khi người chơi bấm qua. Nếu người chơi thoát game giữa chừng, hiệu ứng của các dòng đã hiện vẫn được giữ.

Ví dụ rẽ nhánh bằng JUMP (từ `D04_CALL`):

```
D04_CALL_009, JUMP, condition=flag:promised_cover_ti, effects=rel_ti+=1, next=D04_CALL_010, else=D04_CALL_010
```

Nghĩa là: nếu đã hứa che cho Tí thì cộng 1 điểm Tí. Đường đi giống nhau, chỉ khác hiệu ứng.

### 3.4. Chữ có biến

`{tên_biến}` trong `text_vi` được thay bằng giá trị lúc hiện. Số tiền định dạng có dấu chấm ngăn nghìn: `12000` thành `12.000`. Hiện chỉ có `{debt_cotu_amount}`.

### 3.5. Hàng mẫu

```csv
line_id,scene_id,speaker_id,line_type,text_vi,condition,effects,next_id,else_id,choice_group,time_limit,is_default,meme_tag,voice_file,notes
D01_BABA_001,D01_BABA,BA_BA,LINE,Hỏi đường thì phải ngồi.,,,CG:BABA_FIRST,,,,,,,
D01_BABA_002,D01_BABA,TUNG,CHOICE,"Dạ, cháu chỉ hỏi đường thôi ạ.",!flag:got_lost_nhon,,D01_BABA_005,,BABA_FIRST,,,,,
D01_BABA_003,D01_BABA,TUNG,CHOICE,Cho cháu cốc trà ạ. (1.000đ),money>=1000,money-=1000; rel_baba+=1; time+=15,D01_BABA_011,,BABA_FIRST,,,,,
D02_NEGOTIATE_003,D02_NEGOTIATE,TUNG,LINE,Thế năm mươi nghìn giữ chỗ của cháu ạ?,flag:took_deposit_trap,,D02_NEGOTIATE_004,CG:RENT,,,,,,
D04_CALL_004,D04_CALL,TUNG,CHOICE,"Vâng, Tí học giỏi lắm bác ạ.",,,D04_CALL_009,,CALL1,8,1,,,
```

Bản đầy đủ: `data/dialogues_8x.csv`. Bản đọc được: `DIALOGUE_DESIGN.md`.

---

## 4. Quest: Task Mẹ và Task Con

Đây là câu trả lời cho câu hỏi Q6 trong brief: **làm sao chia nhiệm vụ lớn thành việc nhỏ mà code đơn giản.**

- **Task Mẹ** là một hàng trong `quests_8x.csv`. Nó chỉ có ba trạng thái: chưa mở, đang làm, xong.
- **Task Con** là một hàng trong `objectives_8x.csv`. Mỗi Task Con xong khi **đúng một điều kiện** đúng (thường là một cờ).
- **Không có code riêng cho từng quest.** Quest mở và xong bằng hiệu ứng `quest:start:` và `quest:done:` trong thoại, hoặc tự xong khi mọi Task Con bắt buộc đã xong.
- Sổ Tay chỉ cần đọc hai bảng này để hiện danh sách việc.

### 4.1. `quests_8x.csv`

| Cột | Ý nghĩa |
|---|---|
| `quest_id` | Mã. `Q` = chính, `S` = phụ, `T_CAL` = xé lịch |
| `quest_type` | `main` hoặc `side` |
| `parent_id` | Quest cha nếu là nhánh con (ví dụ `Q01_A_ASK_BABA` thuộc `Q01_MAIN_FIND_ROOM`) |
| `name_vi` | Tên hiện trong Sổ Tay |
| `start_condition` | Điều kiện mở. Ghi bằng chữ nếu là sự kiện chạm vật (bộ chạy bỏ qua, quest được mở bằng `quest:start:` trong thoại) |

Đề xuất thêm khi làm Sổ Tay: cột `journal_vi` (một dòng mô tả).

### 4.2. `objectives_8x.csv`

| Cột | Ý nghĩa |
|---|---|
| `objective_id` | Mã, dạng `OBJ_...` |
| `quest_id` | Thuộc Task Mẹ nào |
| `order` | Thứ tự hiện trong Sổ Tay |
| `text_vi` | Dòng hiện trong Sổ Tay, bắt đầu bằng động từ |
| `complete_condition` | Điều kiện xong (cú pháp mục 6) |
| `optional` | `1` nếu tùy chọn |
| `hidden` | `1` nếu chỉ hiện sau khi xong (bí mật) |

Hàng mẫu (Hồi 2, soi phòng):

```csv
objective_id,quest_id,order,text_vi,complete_condition,optional,hidden
OBJ_INSPECT_WINDOW,Q02_A_INSPECT_ROOM,1,Soi cửa sổ,flag:insp_window,0,0
OBJ_INSPECT_PAINTING,Q02_A_INSPECT_ROOM,2,Soi bức tranh,flag:insp_painting,0,0
OBJ_INSPECT_METER,Q02_A_INSPECT_ROOM,3,Soi công tơ điện,flag:insp_meter,0,0
OBJ_INSPECT_FAN,Q02_A_INSPECT_ROOM,4,Soi quạt trần,flag:insp_fan,1,1
OBJ_INSPECT_ROOF,Q02_A_INSPECT_ROOM,5,Sờ mái nhà,flag:insp_roof,1,1
OBJ_CLEAN_ROOM,Q02_C_CLEAN_404,1,Dọn 8 món rác,clean_count>=8,0,0
OBJ_THERMOS,Q02_D_FIRST_NIGHT,1,Lấy nước sôi,flag:got_hot_water,0,0
OBJ_NOODLE,Q02_D_FIRST_NIGHT,2,Úp gói mì,noodle_count>=1,0,0
OBJ_MUOI_VUNG,Q02_D_FIRST_NIGHT,3,Mở lọ muối vừng,flag:found_mom_money,0,0
OBJ_PAY_COTU,Q04_A_PREP,1,Trả nợ Cô Tư,debt_cotu_meals==0,1,0
OBJ_REDEEM_CMT,Q04_A_PREP,2,Chuộc chứng minh thư,!flag:pawn_cmt,1,1
OBJ_BUY_CARD,Q04_A_PREP,3,Mua thẻ A-Lô,flag:has_phone_card,0,0
```

Các mã `OBJ_...` khác đã có trong `QUEST_DESIGN.md` ở hàng "Tương tác bắt buộc" của từng quest. Điền nốt khi làm Sổ Tay.

**Luật:** Task Con xong thì không quay lại "chưa xong", kể cả khi điều kiện sau đó sai (ví dụ cầm lại CMT sau khi đã chuộc). `OBJ_REDEEM_CMT` là ngoại lệ duy nhất cần kiểm lại lúc gọi điện, và ở đây cờ `pawn_cmt` mới là thứ quyết định Kết 4, không phải Task Con.

---

## 5. Biến và cờ: `variables_8x.csv`

Cột: `var_id, kind, type, default, min, max, save, note_vi`.

- Biến số bị kẹp trong khoảng `min..max` sau mỗi hiệu ứng. `max` trống là không giới hạn.
- Cờ là `bool`, mặc định tắt, luôn được lưu.
- Biến không có trong file này mà xuất hiện trong thoại là **lỗi dữ liệu** (mục 11).

### 5.1. Biến số

| var_id | Loại | Mặc định | Khoảng | Lưu | Ghi chú |
|---|---|---|---|---|---|
| `money` | stat | 450000 | 0..∞ | có | Ví, đồng. Kẹp ở 0 |
| `hunger` | stat | 60 | 0..100 | có | Cái Bụng, cao là no |
| `spirit` | stat | 70 | 0..100 | có | Tinh Thần |
| `honesty` | stat | 0 | 0..3 | có | Ẩn. Chỉ tăng ở cuộc gọi |
| `noodle_count` | counter | 0 | 0..∞ | có | Số gói mì đã ăn |
| `debt_cotu_meals` | counter | 0 | 0..3 | có | Số bữa đang nợ Cô Tư |
| `debt_cotu_amount` | counter | 0 | 0..∞ | có | Tổng tiền nợ Cô Tư (3k mỗi bữa ghi nợ, 5k mỗi ngày xé lịch thiếu tiền) |
| `rel_baba` | relation | 0 | -1..6 | có | Bà Ba |
| `rel_basau` | relation | 0 | -1..∞ | có | Bà Sáu |
| `rel_403` | relation | 0 | 0..2 | có | Cặp phòng 403 |
| `rel_ti` | relation | 0 | -7..5 | có | Tí |
| `good_relations` | derived | 0 | 0..3 | không | Tính bằng sự kiện CALC_GOOD_RELATIONS, không lưu |
| `clean_count` | counter | 0 | 0..8 | có | Số món đã dọn ở phòng 404 |
| `roach_tries` | counter | 0 | 0..3 | có | Số lần bắt gián |
| `day` | time | 1 | 1..7 | có | Thứ Hai = 1 … Chủ nhật = 7 |
| `clock` | time | 930 | 0..1439 | có | Phút từ nửa đêm. 15:30 = 930 |
| `faint_day` | counter | 0 | 0..7 | có | Ngày ngất gần nhất, để mỗi ngày chơi chỉ ngất một lần |

### 5.2. Cờ (53 cờ)

`got_lost_nhon`, `heard_tien404`, `got_baba_tip`, `watched_drama`, `took_flyer_room`, `took_flyer_lo99`, `seen_vnet_booth`, `reached_xomtro`, `late_after_17h`, `took_deposit_trap`, `insp_window`, `insp_painting`, `insp_meter`, `insp_fan`, `insp_roof`, `insp_done`, `used_baba_tip`, `rented_404`, `read_breaker_note`, `found_math_test`, `read_letter`, `kept_letter`, `got_hot_water`, `found_mom_money`, `bought_outline`, `woke_ti`, `knows_father_loan`, `ti_dream_revealed`, `promised_cover_ti`, `ti_will_call`, `seen_ti_bike`, `paid_ti_tea`, `baba_tea_thu`, `baba_tea_sun`, `pawn_fan`, `pawn_watch`, `pawn_cmt`, `breaker_tripped`, `breaker_caught`, `tuan_secret_revealed`, `cotu_shouted`, `baba_loan`, `has_phone_card`, `called_lie_bo`, `father_85_revealed`, `father_loan_admitted`, `fainted`, `collapsed`, `met_cong_tu`, `worried_rice`, `ti_fixed_radio`, `saw_first_page`, `paid_hung_tea`, `asked_rice`, `ending_1`, `ending_2`, `ending_3`, `ending_4`

Nghĩa của từng cờ và chỗ bật, chỗ dùng: `QUEST_DESIGN.md` mục 3.

### 5.3. Album meme và Sổ Tay

- **Album:** mã `MEME_...`. Bản thử có 8, cả game có 13 (`ENDING_DESIGN.md` mục 3). Lưu dạng danh sách mã đã mở.
- **Trang Sổ Tay:** `NOTE_SUNDAY_CALL`, `NOTE_BREAKER`, `PAGE_HONG_CHUYEN`, `CHECKLIST_SUNDAY`. Lưu dạng danh sách.
- **Vật phẩm:** `items_8x.csv`. Lưu dạng danh sách mã đang có trong balo.

---

## 6. Cú pháp điều kiện

```
điều_kiện := vế ( "&&" vế | "||" vế )*
vế        := "!"? kiểm_tra
kiểm_tra  := "flag:" mã_cờ
           | "item:" mã_vật_phẩm
           | "quest:done:" mã_quest
           | tên_biến phép_so giá_trị
           | "true"
phép_so   := "==" | "!=" | ">=" | "<=" | ">" | "<"
giá_trị   := số nguyên | giờ dạng HH:MM | tên_biến
```

**Luật:**
- `&&` ưu tiên hơn `||`. **Không có dấu ngoặc.** Cần điều kiện phức tạp hơn thì tách thành nhiều hàng (hai lựa chọn giống chữ, khác điều kiện), như hai hàng "Cho cháu cốc trà" ở `D_BABA`.
- `!` chỉ đứng trước một vế.
- Giờ `HH:MM` đổi ra phút: `17:00` là 1020. So với biến `clock`.
- Khoảng trắng quanh `&&`, `||` được bỏ qua.

Ví dụ:

| Điều kiện | Nghĩa |
|---|---|
| `money>=1000` | Đủ 1.000đ |
| `flag:got_baba_tip && !flag:late_after_17h` | Có mẹo của Bà Ba và tới trước 17h |
| `debt_cotu_meals>0 && money>=debt_cotu_amount` | Có nợ và đủ tiền trả hết |
| `item:item_fan && !flag:pawn_fan` | Có quạt trong balo và chưa cắm |
| `clock>17:00` | Sau 17 giờ |
| `money<=10000 && rel_baba>=5` | Điều kiện Kết 3 |

---

## 7. Cú pháp hiệu ứng

Nhiều hiệu ứng cách nhau bằng dấu chấm phẩy `;`, áp theo thứ tự từ trái sang phải.

| Hiệu ứng | Ví dụ | Tác dụng |
|---|---|---|
| `biến+=N`, `biến-=N` | `money-=1000` | Cộng, trừ. N có thể là tên biến: `money-=debt_cotu_amount` |
| `set:biến=N` | `set:day=4`, `set:clock=05:30` | Gán thẳng. Giờ dạng HH:MM được đổi ra phút |
| `flag+=cờ`, `flag-=cờ` | `flag+=pawn_fan` | Bật, tắt cờ |
| `item+=mã`, `item-=mã` | `item+=item_key_404` | Thêm, bớt vật phẩm |
| `album+=MEME_X` | `album+=MEME_AO_THAT` | Mở meme trong Album, hiện thông báo nhỏ |
| `notebook+=MÃ` | `notebook+=NOTE_BREAKER` | Thêm trang hoặc ghi chú Sổ Tay |
| `quest:start:Q..` | `quest:start:Q02_B_NEGOTIATE` | Mở quest |
| `quest:done:Q..` | `quest:done:Q02_B_NEGOTIATE` | Xong quest |
| `obj:done:OBJ..` | `obj:done:OBJ_BUY_CARD` | Đánh dấu xong một Task Con không dựa vào cờ |
| `time+=N` | `time+=15` | Cộng N phút vào `clock`, chạy suy giảm đói và tinh thần tương ứng |
| `goto:LOC_X` | `goto:LOC_NGO199` | Mờ màn hình, chuyển địa điểm. `LOC_BABA`, `LOC_COTU` đặt Tùng đứng cạnh quán Bà Ba, quán Cô Tư. `LOC_LO`, `LOC_LO_BENCH` là lớp học và ghế băng, `LOC_ROOM404` là trong phòng |
| `event:TÊN` | `event:MINIGAME_LO` | Gọi sự kiện (mục 8) |

**Luật:**
- `money` không xuống dưới 0. Thiếu tiền là việc của điều kiện, không phải của hiệu ứng.
- Mọi biến số bị kẹp theo `min..max` trong `variables_8x.csv`.
- `time+=N` là **cách duy nhất** thoại làm trôi thời gian. Đói giảm 1 mỗi 10 phút, tinh thần giảm 1 mỗi 20 phút (số chính thức ở `QUEST_DESIGN.md` mục 2).

---

## 8. Sự kiện

Sự kiện là việc mà dữ liệu không tự làm được: mini-game, hiệu ứng màn hình, tính toán. Mỗi sự kiện viết code một lần.

| Sự kiện | Gọi từ | Làm gì |
|---|---|---|
| `EVT_COTU_SHOUT` | `D_COTU` | Chạy cảnh thoại `EVT_COTU_SHOUT` |
| `CAL_SHORTFALL` | Xé lịch thiếu tiền | Nếu `debt_cotu_meals<3`: `debt_cotu_meals+=1; debt_cotu_amount+=5000`. Không mở cảnh nào: đã nợ 3 bữa thì hàng `T_CAL_*_003/004` tự réo tên, để không cắt ngang chuỗi xé lịch |
| `NEW_DAY` | Đầu Thứ Năm, Chủ nhật | `set:hunger=50; spirit-=5` |
| `NIGHT` | Cuối mỗi đêm chơi | `hunger-=10`. Tinh thần +15 nếu có quạt, −20 nếu quạt đã cắm |
| `END_DEMO_OR_CONTINUE` | Cuối đêm đầu | Chạy `T_CAL_TUE`. Bật `stopAfterFirstNight` ở `GameStateHost` thì hiện màn hình "Hết bản thử" như v0.1 |
| `MINIGAME_LO` | `D03_LO` | Mini-game chép bài 90 giây. Xong chạy `D03_LO_WIN` hoặc `D03_LO_LOSE` |
| `MINIGAME_BREAKER` | `D03_BREAKER` | Chạy tới cầu dao trong 15 giây. Xong chạy `D03_BREAKER_OK` hoặc `D03_BREAKER_FAIL` |
| `HIDE_CLOCK`, `SHOW_CLOCK` | Cầm, chuộc đồng hồ | HUD và Sổ Tay ẩn giờ theo cờ `pawn_watch`, nên không cần xử lý riêng |
| `CALL_TIMER_START`, `CALL_TIMER_PAUSE` | `D04_CALL`, `D05_E4` | Đồng hồ diễn 60 giây (`DIALOGUE_DESIGN.md` mục 6) |
| `CALC_GOOD_RELATIONS` | Trước kiểm tra kết | `good_relations` = số vế đúng trong `rel_baba>=2`, `rel_403>=2`, `rel_ti>=2` |
| `END_SCREEN` | Cuối mỗi kết | Màn hình "Phiếu cuối tuần" (`ENDING_DESIGN.md` mục 3) |

**Sự kiện tự động không gọi từ thoại** (code theo dõi chỉ số):
- `hunger<10`: chạy cảnh `EVT_FAINT` (tối đa một lần mỗi ngày chơi).
- `spirit<=0`: chạy cảnh `EVT_COLLAPSE`.
- Cả hai chỉ chạy khi người chơi rảnh tay 1,5 giây, và không chạy đêm đầu sau khi có `found_mom_money`.
- Chạy cắt ngang đầu xe ga lần đầu: chạy cảnh `EVT_CONGTU`.
- Giờ tự trôi 1:5 khi người chơi điều khiển, dừng ở trần giờ (`QUEST_DESIGN.md` mục 2.2). `time+=N` cũng không vượt trần; `set:clock` thì đặt thẳng.
- `clock>17:00` ở Hồi 1: không làm gì ngay; cờ `late_after_17h` được bật ở `D01_REACH`.

---

## 9. Bảng phụ

### 9.1. `speakers_8x.csv`

Cột: `speaker_id, display_name_vi, note_vi`. `display_name_vi` trống nghĩa là không hiện khung tên (ý nghĩ, thẻ chữ). Đề xuất thêm sau: `portrait`, `blip_sound` (tiếng bíp khi chữ chạy).

### 9.2. `items_8x.csv`

Cột: `item_id, name_vi, source_vi`. Đề xuất thêm sau: `icon`, `desc_vi`.

### 9.3. `triggers_8x.csv` (điền khi dựng cảnh)

Nối vật trong cảnh 3D với cảnh thoại, để không phải gõ mã thoại vào từng Prefab.

| Cột | Ý nghĩa |
|---|---|
| `trigger_id` | Mã vật trong cảnh, ví dụ `TRG_BABA` |
| `location_id` | `LOC_NGO199`, `LOC_XOMTRO`, `LOC_LO`, `LOC_LO_BENCH`, `LOC_ROOM404` |
| `input` | `E` (tương tác), `F` (soi), `ENTER` (đi vào vùng) |
| `condition` | Điều kiện để vật này phản hồi |
| `scene_id` | Cảnh thoại được chạy |
| `priority` | Số lớn chạy trước khi nhiều hàng cùng đúng |
| `once` | `1` nếu chỉ chạy một lần |

Mẫu (Bà Ba có ba cảnh, chọn theo ưu tiên):

```csv
trigger_id,location_id,input,condition,scene_id,priority,once
TRG_BABA,LOC_NGO199,E,day>=4,D_BABA,30,0
TRG_BABA,LOC_NGO199,E,!flag:heard_tien404,D01_BABA,20,0
TRG_BABA,LOC_NGO199,E,true,D01_BABA_IDLE,10,0
TRG_POLE,LOC_NGO199,F,!flag:took_flyer_room,D01_FLYER,10,0
TRG_DRAMA,LOC_NGO199,E,day==1,D01_DRAMA,10,1
TRG_GATE,LOC_XOMTRO,ENTER,!flag:reached_xomtro,D01_REACH,10,0
TRG_BOOTH,LOC_NGO199,E,day==7 && flag:has_phone_card,D04_CALL,20,1
TRG_BOOTH,LOC_NGO199,E,day==1,D01_VNET,10,1
```

Cột "Kích hoạt" ở mỗi cảnh trong `DIALOGUE_DESIGN.md` là nguồn để điền bảng này.

---

## 10. Dạng JSON thay thế

Nếu sau này muốn đọc JSON thay CSV (ví dụ dùng `JsonUtility` của Unity), xuất một file mỗi cảnh. Cấu trúc giữ nguyên tên cột:

```json
{
  "scene_id": "D02_NEGOTIATE",
  "lines": [
    {
      "line_id": "D02_NEGOTIATE_006",
      "speaker_id": "TUNG",
      "line_type": "CHOICE",
      "text_vi": "Dạ, cháu gửi bà ba trăm. (300.000đ)",
      "condition": "",
      "effects": "money-=300000; flag+=rented_404; time+=15",
      "next_id": "D02_NEGOTIATE_010",
      "else_id": "",
      "choice_group": "RENT",
      "time_limit": 0,
      "is_default": false
    }
  ]
}
```

Khuyên dùng: **sửa bằng CSV, nếu cần thì xuất JSON bằng một công cụ nhỏ**. Không sửa tay JSON, vì dễ sai dấu phẩy.

---

## 11. Luật kiểm tra dữ liệu

Nên có một nút "Kiểm tra dữ liệu" trong Editor (hoặc chạy công cụ ngoài) để bắt lỗi trước khi chơi thử. Bản `dialogues_8x.csv` hiện tại đã qua hết các luật dưới đây.

1. `line_id` không trùng.
2. Mọi `next_id`, `else_id` trỏ tới dòng có thật, `CG:` có thật trong cùng cảnh, hoặc `END`.
3. Mọi tên biến, cờ, vật phẩm, quest, sự kiện, meme trong điều kiện và hiệu ứng có trong bảng tương ứng.
4. Mỗi nhóm lựa chọn có ít nhất một lựa chọn không có điều kiện, **hoặc** chứng minh được luôn có ít nhất một lựa chọn hiện. (Nhóm `BABA_FIRST` là trường hợp thứ hai: chưa lạc thì có lựa chọn hỏi đường; đã lạc thì luôn đủ tiền mua trà.)
5. Nhóm có `time_limit` phải có đúng một `is_default=1`, và lựa chọn đó không có điều kiện.
6. Mỗi cảnh tối đa một `meme_tag` (trừ `D00_OPENING`, tính theo khung tranh).
7. `text_vi` của LINE, THOUGHT, CHOICE không quá 90 ký tự.
8. Điều kiện không có dấu ngoặc.
9. Mọi dòng đều tới được từ dòng đầu cảnh (cảnh báo, không phải lỗi).

---

## 12. Lưu game

Chỉ cần lưu: mọi biến có `save=1`, mọi cờ, danh sách vật phẩm, Album, trang Sổ Tay, trạng thái quest và Task Con, địa điểm hiện tại.

**Không lưu giữa cảnh thoại.** Chỉ lưu ở mốc: đầu mỗi Hồi, sau mỗi lần xé lịch, và trước cuộc gọi. Như vậy không phải lưu vị trí dòng thoại.

---

## 13. Tiếng Việt trong Unity (TextMeshPro)

- **Phông:** cần phông có đủ dấu tiếng Việt. Gợi ý: **Be Vietnam Pro** cho giao diện và thoại, **Patrick Hand** cho chữ viết tay (thư, giấy nhắn, sổ nợ). Cả hai dùng giấy phép SIL Open Font License, nhưng nên kiểm lại giấy phép khi tải.
- **Tạo Font Asset:** dùng Font Asset Creator của TextMeshPro, chế độ "Dynamic" là dễ nhất (tự sinh ký tự khi cần). Nếu dùng "Static", phải đưa đủ bảng chữ tiếng Việt có dấu vào danh sách ký tự.
- **Chuẩn hóa Unicode:** lưu chữ ở dạng dựng sẵn (NFC). Chữ gõ bằng một số bộ gõ có thể ra dạng tổ hợp (NFD), làm dấu bị lệch hoặc hiện ô vuông. Công cụ kiểm tra dữ liệu nên báo dòng nào không phải NFC.
- **Chữ viết tay** (chữ bố, chữ mẹ) là ảnh vẽ tay (texture), không phải phông, để giữ cảm giác "chữ như mật mã".

---

## 14. Những gì cố tình **không** làm

- Không dùng plugin thoại bên ngoài (Yarn Spinner, Ink, Dialogue System). Bảng CSV này đủ cho khoảng 436 dòng và dễ hiểu hơn cho người làm một mình. Nếu sau này muốn chuyển, cột `next_id` và `condition` chuyển sang Yarn khá thẳng.
- Không có biến cục bộ trong cảnh. Mọi biến là toàn cục.
- Không có vòng lặp trừ khi quay về một nhóm lựa chọn (Bà Ba sau khi lạc, menu Cô Tư, menu Chú Tám). Mỗi vòng như vậy luôn có lựa chọn thoát.
