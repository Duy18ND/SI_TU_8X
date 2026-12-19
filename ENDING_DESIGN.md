# ENDING_DESIGN — Sĩ Tử 8X: America Đình

> **Phiên bản:** 1.1 · 18/12/2026 (luật chia kết mới, TM9)
> **Phụ thuộc:** `QUEST_DESIGN.md` (biến, số liệu), `DIALOGUE_DESIGN.md` (thoại kết `D05_*`), `NARRATIVE_DATA_SCHEMA.md` (cú pháp).
> Giữ nguyên 4 tên kết của brief gốc. Điều kiện đã đổi để mỗi kết đến từ **lựa chọn**, không từ việc đi nhặt đồ.

---

## 1. Thứ tự kiểm tra và điều kiện

Kiểm tra **sau tiếng tút tút** của cuộc gọi (`Q04_B_CALL`). Nếu có `ti_will_call`, cảnh `D04_TI_CALL` chạy trước rồi mới kiểm tra. Riêng Kết 4 tách ra ngay giữa cuộc gọi. Khớp cái nào trước thì vào cái đó.

Trước khi kiểm tra, tính biến phụ:

```
good_relations = (rel_baba>=2 ? 1 : 0) + (rel_403>=2 ? 1 : 0) + (rel_ti>=2 ? 1 : 0)
```

| Thứ tự | Mã | Tên | Loại | Điều kiện (cú pháp dữ liệu) |
|---|---|---|---|---|
| 1 | `ending_4` | Cầu Cứu Bố Chuộc CMT | Bí mật | `flag:pawn_cmt` |
| 2 | `ending_1` | Thủ Khoa Vượt Khó | Good | `debt_cotu_meals==0 && good_relations>=2 && !flag:called_lie_bo` |
| 3 | `ending_3` | Con Nuôi Bà Trà Đá | Bí mật | `money<=10000 && rel_baba>=5` |
| 4 | `ending_2` | Chiến Thần Mì 2 Tôm | Mặc định, hài | `true` |

**Ghi chú thiết kế**
- Kết 4 cắt ngang cuộc gọi ở nhịp 3: bố hỏi chứng minh thư, nên nhịp 3 thường không chạy.
- Kết 1 đứng trước Kết 3: người chơi tử tế với nhiều người thì được kết tốt, kể cả khi cháy túi. Kết 3 dành cho người chỉ thân với Bà Ba, còn nợ Cô Tư, hoặc đã nói dối bố.
- Nói dối bố ở nhịp 3 thì mất Kết 1, dù mọi thứ khác đều tốt. Nói dối ông Bảy hay mẹ thì không mất.
- Có nợ hay cắm đồ (trừ chứng minh thư) vẫn được Kết 1, miễn trả nợ Cô Tư trước cuộc gọi. Người chơi nghèo mà tử tế vẫn đạt kết tốt.
- `baba_loan` (mượn thẻ của Bà Ba) không tính là nợ Cô Tư, nên không chặn Kết 1.

---

## 2. Cách đạt từng kết (cho người kiểm thử)

| Kết | Đường đi gọn nhất |
|---|---|
| **Kết 4** | Chiều Thứ Năm cắm chứng minh thư (nhận 80k), Chủ nhật không đủ 85k để chuộc |
| **Kết 3** | Hồi 1 mua trà + hướng dương (+2), Thứ Năm trả hộ 12 cốc của Tí (+2) và ghé trà (+1), Chủ nhật ghé trà (+1). Tiêu đến khi ví ≤ 10k sau khi mua thẻ. Phải trượt Kết 1: nói dối bố, còn nợ Cô Tư, hoặc không thân với 403 và Tí |
| **Kết 1** | Không ghi nợ Cô Tư (hoặc trả hết trước khi gọi); có 2 trong 3: Bà Ba ≥ 2, 403 ≥ 2 (chọn hòa giải), Tí ≥ 2 (giữ và trả lá thư); ở nhịp 3 không chọn "Con hơn hẳn nó bố ạ." |
| **Kết 2** | Nói dối bố, hoặc còn nợ Cô Tư, hoặc thiếu quan hệ; và không đủ điều kiện Kết 3 |

---

## 3. Màn hình chung sau mọi kết

1. Cảnh kết (mục 4).
2. Thẻ tên kết và danh hiệu.
3. **Phiếu cuối tuần** (một màn chữ, dùng chung 4 kết). **Không có điểm tổng và không xếp hạng**, vì chủ đề là thôi đo mình bằng người khác. Gồm:
   - Danh hiệu của kết.
   - Một câu nhận xét, lấy dòng đúng đầu tiên: còn cắm CMT → từng ngất → còn nợ Cô Tư → đã trả hộ trà Tí → câu chung.
   - Số liệu: ví (`money`), gói mì (`noodle_count`), câu nói thật (`honesty` / 3), nợ Cô Tư (`debt_cotu_amount` hoặc "không nợ"), đồ đang cắm, meme bắt gặp / 13.
   - Bản thử (hết Thứ Hai) đếm meme trên 8: 5 câu cố định có trong Thứ Hai (`MEME_AMERICA_DINH`, `MEME_TAM_CHIEU`, `MEME_AO_THAT`, `MEME_CAI_NIT`, `MEME_QUAY_XE`) và 3 người gặp dọc đường (Anh Cả Đạo Lý, Chuyên Gia Diễn Đàn, Chủ Tịch Đa Cấp). Cả game thêm Anh Phòng 402 (tối Thứ Năm) và 4 câu cố định từ Hồi 3. Múa Quạt để v0.3, không tính.
4. Nút "Chơi lại" và "Về menu". Ghi `ending_N` vào dữ liệu lưu để mở danh sách kết đã đạt.

---

## 4. Cảnh kết chi tiết

Quy ước: **[CAM]** máy quay, **[THẺ]** thẻ chữ, **[NT]** nội tâm Tùng. Thoại đầy đủ ở `DIALOGUE_DESIGN.md`, cảnh `D05_*`. Không dùng cutscene phức tạp: mỗi kết là 4–7 "ảnh chụp" (camera đặt cố định, nhân vật đứng tư thế có sẵn), người chơi bấm để qua.

### 4.1. Kết 4 — Cầu Cứu Bố Chuộc CMT

**Ý nghĩa:** lần duy nhất bố không mắng. Tùng đọc được chữ bố.

| Bước | Hình | Lời |
|---|---|---|
| 1 | Trong bốt, đồng hồ cuộc gọi còn khoảng 25 giây | Bố: "Giấy báo thi, chứng minh thư cất kỹ chưa? Đi thi phải có đấy." |
| 1a (nếu `knows_father_loan`) | Như trên | [NT] *"Bố đã vay một lần rồi."* |
| 2 | Tùng nhìn tay trống | Lựa chọn duy nhất (không đếm giờ): "Con... cắm rồi bố ạ." (`honesty+=1`) |
| 3 | Màn hình đen, tiếng điện thoại rè | Im lặng ba giây. Bố: "Ừ. Để bố gửi." Tút, tút. |
| 3a (nếu `ti_will_call`) | Ngoài bốt | [THẺ] (Tí đứng ngoài bốt, tay cầm cái thẻ vừa bóc. Đến lượt nó.) |
| 4 | [THẺ] | "Hai ngày sau." |
| 5 | Quán Bà Ba, ban ngày | Bà Ba đưa giấy báo chuyển tiền bưu điện và mẩu giấy gấp tư |
| 6 | Cận mẩu giấy, chữ gà bới | "Cắm gì thì cắm. Đừng cắm cái tên mình." |
| 7 | Như trên | [NT] *"Lần đầu mình đọc được chữ bố mà không cần ai dịch."* |

**Danh hiệu:** "Đã Biết Đọc Chữ Bố".
**Ghi chú lịch sử:** dịch vụ chuyển tiền qua bưu điện năm 2004 là chi tiết **cần kiểm chứng**. Nếu kiểm chứng không ra, đổi thành "bố nhờ xe khách gửi tiền lên" (phổ biến, hư cấu an toàn).
**Tài nguyên:** tranh tĩnh không cần; dùng lại bốt và quán Bà Ba. Một texture mẩu giấy chữ viết tay.

### 4.2. Kết 3 — Con Nuôi Bà Trà Đá

**Ý nghĩa:** ở Hà Nội, 1.000đ có thể là một mối quan hệ; quan hệ có thể nuôi người.

| Bước | Hình | Lời |
|---|---|---|
| 1 | Tùng bước ra khỏi bốt, lộn hai túi quần | (không thoại) |
| 1a (nếu `called_lie_bo`) | Bà Ba nhìn mặt Tùng | "Gọi xong rồi à? Mặt thế kia là chưa nói hết." |
| 2 | Bà Ba vẫy quạt nan | "Ra đây rót trà cho bà, bà bao cơm trưa. Rảnh thì học." |
| 3 (nếu `baba_loan`) | Như trên | "Cả cái thẻ lúc nãy nữa đấy. Bà ghi rồi." |
| 4 | [THẺ] | "Thứ Hai." |
| 5 | Tùng ngồi bàn trà, đề cương trên đùi | Bà Ba mở sổ, viết dòng mới: "Tùng – đỗ thì về trả." |
| 6 (nếu `paid_ti_tea`) | Cận cuốn sổ | Bà gạch dòng "Tiến 404 – 12 cốc": "Thằng Tiến coi như trả rồi." |
| 7 | Như trên | [NT] *"Sổ này bà ghi hai chục năm. Mình là dòng mới nhất."* |

**Danh hiệu:** "Con Nuôi Ngõ 199".
**Tài nguyên:** texture trang sổ (2 phiên bản: có và không có dòng gạch).

### 4.3. Kết 1 — Thủ Khoa Vượt Khó

**Ý nghĩa:** không ai đỗ ở kết này. Kết tốt là Tùng thôi đo mình bằng người khác, và ngõ trở thành nhà.

| Bước | Hình | Lời / điều kiện |
|---|---|---|
| 1 (nếu không có `ti_will_call`) | Tùng gác máy. Có `ti_will_call` thì cảnh `D04_TI_CALL` (mục 5) đã làm việc này | — |
| 4 | Tối, sân xóm trọ, mâm nhỏ | Người có quan hệ tốt xuất hiện: |
| 4a (nếu `rel_403>=2`) | Tuấn, Linh bê đĩa đậu lướt ván, bát canh rau muống vắt sấu | Linh: "Ăn đi em. Tuần này nhà chị làm lành bảy lần, tiết kiệm được ối." |
| 4b (nếu `rel_baba>=2`) | Ấm trà trên mâm (không cần mô hình người mới) | [NT] *"Bà Ba gửi ấm trà. Không ghi sổ."* Nếu `paid_ti_tea`: [THẺ] (Dưới ấm trà là một trang sổ. Dòng "Tiến 404 – 12 cốc" đã gạch.) |
| 4c (nếu `rel_ti>=2`) | Tí ngồi xổm cạnh mâm | Tí: "Phòng này vẫn nóng như cũ nhỉ." |
| 4d (nếu `rel_ti<2`) | Mâm còn chỗ trống | [THẺ] (Mâm còn thừa một đôi đũa.) |
| 5 | Tùng xé tờ lịch Chủ nhật | [THẺ] "Thứ Hai. Còn ba tuần nữa thi." |
| 6 (nếu `father_85_revealed`) | Như trên | [NT] *"Năm 85 bố ở phòng còn bé hơn. Mình còn hơn bố một cái quạt."* |
| 6a (nếu `father_loan_admitted`) | Như trên | [NT] *"Hai đời đi thi, hai lần đi vay."* |
| 7 | — | Danh hiệu |

**Danh hiệu:** "Tấm Chiếu Đã Từng Trải".
**Bảo đảm:** vì cần `good_relations>=2`, bước 4 luôn có ít nhất hai trong ba nhóm khách, nên mâm không bao giờ trống.
**Tài nguyên:** mâm, đĩa đậu, bát canh, ấm trà (props nhỏ); 3 texture mặt Tí (đã có trong danh sách mô hình).

### 4.4. Kết 2 — Chiến Thần Mì 2 Tôm

**Ý nghĩa:** kết hài, không phạt. Người chơi cười rồi thấy cay một chút.

| Bước | Hình | Lời / điều kiện |
|---|---|---|
| 1 | Phòng 404, tối | Tùng úp gói mì (`noodle_count+=1`) |
| 2 | Cận bàn: vỏ mì xếp thành tháp | Số tầng = `min(noodle_count, 10)` |
| 3 | Bằng khen dán tường (tường gạch ngoài cửa sổ phía sau) | "Đã được America Đình dạy dỗ thành công!" |
| 4a (nếu `honesty==0`) | — | [NT] *"Tuần sau gọi, mình sẽ nói thật. Chắc thế."* |
| 4b (có nói thật, nhưng `called_lie_bo`) | — | [NT] *"Nói thật với ai cũng được. Trừ bố."* |
| 4c (nói thật với bố, `debt_cotu_meals>0`) | — | [NT] *"Nói thật với bố được rồi. Với cô Tư thì chưa."* |
| 4d (nói thật với bố, thiếu quan hệ) | — | [NT] *"Nói thật được rồi. Mà chưa biết kể với ai."* |

**Danh hiệu:** "Chiến Thần Mì 2 Tôm".
**Tài nguyên:** vỏ mì (1 mesh, xếp chồng bằng script), texture bằng khen.

---

## 5. Trước khi chia kết

### 5.1. Nhịp 3 của bố

| Lựa chọn nhịp 3 | Câu bố | Ảnh hưởng kết |
|---|---|---|
| "Con hơn hẳn nó bố ạ." | "Thế à? Thế thì tốt..." — tút, tút | Không cộng `honesty`; `called_lie_bo` (mất Kết 1) |
| "Con không biết bằng ai bố ạ. Con chỉ biết con đang cố." | "..." (ba giây) "Năm 85 bố cũng lên thi. Bố trượt. Ở cái phòng còn bé hơn phòng mày." — tút, tút | `honesty+=1`; `father_85_revealed` |
| "Bố vay tiền bác Bảy à bố?" | (ba giây) "Ừ." / "Năm 85 ông mày cũng vay cho bố đi thi. Bố trượt." / "Nợ của bố. Mày cứ học." — tút, tút | `honesty+=1`; `father_loan_admitted` |

### 5.2. `D04_TI_CALL` — Tí gọi về

Chạy sau tiếng tút, trước khi chia kết, chỉ khi có `ti_will_call`. Vì nằm trước chỗ chia, người chơi đã thuyết phục được Tí luôn thấy kết quả, dù vào Kết 1, 2 hay 3. Kết 4 rẽ ra sớm hơn nên chỉ có một thẻ ngắn (bước 3a).

1. (Tùng gác máy. Tí đứng sau lưng.) Tí: "Tao có thẻ rồi. Mua từ sáng, giờ mới dám bóc."
2. (Qua lớp kính bốt: mặt Tí sợ, rồi khóc, rồi cười.) Không nghe tiếng.
3. Tí: "Bố tao bảo... về sửa đài cũng được." Nếu `seen_ti_bike`: "Mai tao đi chuộc xe."
4. [NT] nếu `called_lie_bo`: *"Nó nói được. Mình thì chưa."* Nếu không: *"Lần đầu nó gọi về mà không có cái hồ."*

---

## 6. Ma trận kiểm thử

Mỗi dòng là một lượt chơi mẫu. Test tự động: `EndingV02Tests` (chạy cuộc gọi thật trên dữ liệu thật).

| # | Tình huống | Biến cuối | Kết mong đợi |
|---|---|---|---|
| 1 | Cắm CMT, không chuộc | `pawn_cmt` | 4 |
| 2 | Không nợ, Bà Ba 2, Tí 3, nói thật với bố | `good_relations`=2 | 1 |
| 3 | Như #2 nhưng nói dối bố, nói thật với mẹ | `called_lie_bo` | 2 (biến thể 4b) |
| 4 | Bà Ba 6, 403 2, ví 7.500, nói thật với bố | `money`=7500, `good_relations`=2 | 1 (không phải 3) |
| 5 | Mượn thẻ Bà Ba, Bà Ba 5, ví 0, nói dối bố | `baba_loan`, `called_lie_bo` | 3 (có bước 1a và 3) |
| 6 | Mọi câu sĩ diện | `honesty`=0 | 2 (biến thể 4a) |
| 7 | Nói thật với bố nhưng còn 1 bữa nợ | `debt_cotu_meals`=1 | 2 (biến thể 4c) |
| 8 | Nói thật với bố, không nợ, chỉ Tí ≥ 2 | `good_relations`=1 | 2 (biến thể 4d) |

---

## 7. Phạm vi sản xuất

| Hạng mục | Kết 1 | Kết 2 | Kết 3 | Kết 4 |
|---|---|---|---|---|
| Cảnh mới | Sân xóm trọ đêm (dùng lại) | Phòng 404 (dùng lại) | Quán Bà Ba (dùng lại) | Quán Bà Ba (dùng lại) |
| Prop mới | Mâm, đậu, canh, ấm trà | Tháp vỏ mì, bằng khen | Trang sổ ×2 | Mẩu giấy, giấy báo chuyển tiền |
| Lồng tiếng | Không bắt buộc | Không | Không bắt buộc | Bố (2 câu) |
| Ưu tiên làm | 1 | 2 | 4 | 3 |

Thứ tự ưu tiên: làm Kết 1 và Kết 2 trước (đường chính), Kết 4 tiếp (ngắn, mạnh), Kết 3 cuối.
