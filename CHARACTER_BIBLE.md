# CHARACTER_BIBLE — Sĩ Tử 8X: America Đình

> **Phiên bản:** 1.0 · 16/12/2026
> **Phụ thuộc:** `STORY_BIBLE.md` (truyện), `NARRATIVE_DATA_SCHEMA.md` (mã nhân vật và biến quan hệ).
> Mọi nhân vật trong tài liệu này là **hư cấu**. Không nhân vật nào dựa trên người thật.

---

## 1. Danh sách nhân vật và cách thể hiện

Giới hạn sản xuất: **10 mô hình 3D**, trong đó Tùng chỉ có tay. Không thêm mô hình mới ngoài bảng này.

| Mã (`speaker_id`) | Tên hiển thị | Vai trò | Thể hiện | Xuất hiện |
|---|---|---|---|---|
| `TUNG` | Tùng | Nhân vật chính | Góc nhìn thứ nhất, chỉ có tay | Toàn game |
| `TUNG_THOUGHT` | (nội tâm Tùng) | Bong bóng in nghiêng | Chữ, không lồng tiếng | Toàn game |
| `BO` | Bố | Bố Tùng (ông Hùng) | Tranh tĩnh + giọng. Mô hình 3D chỉ dùng ở Kết 4 nếu có (tùy chọn) | Mở màn, Hồi 4 |
| `ME` | Mẹ | Mẹ Tùng | Tranh tĩnh + giọng | Mở màn, Hồi 4 |
| `ONG_BAY` | Ông Bảy | Bố Tí | Tranh tĩnh + giọng | Mở màn, Hồi 4 |
| `TI` | Tí / Tiến | Bạn cùng làng | Mô hình 3D, 3 texture mặt (sợ, khóc, cười) | Hồi 3, Hồi 4, Kết 1 |
| `BA_BA` | Bà Ba | Quán trà đá đầu ngõ | Mô hình 3D, ngồi cố định | Hồi 1, Hồi 3, Hồi 4, Kết 3, Kết 4 |
| `BA_SAU` | Bà Sáu | Chủ xóm trọ | Mô hình 3D | Hồi 2, Hồi 3 |
| `CO_TU` | Cô Tư | Quán cơm bình dân | Mô hình 3D, đứng sau tủ kính | Hồi 1, Hồi 3, Hồi 4 |
| `CHU_TAM` | Chú Tám | Hiệu cầm đồ | Mô hình 3D, ngồi sau quầy | Hồi 3, Hồi 4 |
| `TUAN` | Tuấn | Phòng 403 | Mô hình 3D | Hồi 1, Hồi 3, Kết 1 |
| `LINH` | Linh | Phòng 403 | Mô hình 3D | Hồi 1, Hồi 3, Kết 1 |
| `HAI` | Hải | Bạn Tuấn, lái Xe Giấc Mơ | Mô hình 3D, không có thoại riêng | Hồi 1 |
| `THAY_CHIN` | Thầy Chín | Chủ lò | Chỉ giọng qua loa | Hồi 3 |
| `LOA_BEN_XE` | Loa bến xe | Tiếng loa | Chỉ giọng | Mở màn |
| `XE_OM` | Chú xe ôm | Chở bố | Tranh tĩnh, không thoại | Mở màn |
| `HOC_SINH` | Học sinh | Đám đông ở lò | Hàng ghế tĩnh; 1 câu thoại | Hồi 3 |
| `NARRATOR` | (thẻ chữ) | Lịch, thẻ chuyển cảnh | Chữ | Toàn game |

> **Sửa so với bản truyện:** bản truyện ghi Hải là "người hô Hải! Quay xe!". Đúng ra **Tuấn** là người hô, **Hải** là người lái xe bị hô. Tài liệu này theo cách đúng.

---

## 2. Bản đồ quan hệ

```
                 (vay tiền, bí mật)
        BỐ (ông Hùng) ───────────────── ÔNG BẢY
          │  "phải bằng thằng Tí"           │ khoe con
          │                                 │
         TÙNG ═══ cùng làng, cùng khổ ═══ TÍ / TIẾN
          │                                 │
          ├── thuê phòng 404 cũ của Tí ─────┘
          │
   Ngõ 199:  Bà Ba (sổ nợ, cầu nối) ─ biết "Tiến 404"
             Bà Sáu (chủ trọ) ─ cay vì Tiến bỏ trốn tiền điện
             Cô Tư (ghi nợ cơm)
             Chú Tám (cầm đồ) ─ đang giữ xe đạp của Tí
             Tuấn ♥ Linh (phòng 403) ─ Tuấn thi lại năm hai
```

### 2.1. Biến quan hệ (dùng trong dữ liệu)

| Biến | Nhân vật | Khoảng giá trị | Bắt đầu | Ngưỡng quan trọng |
|---|---|---|---|---|
| `rel_baba` | Bà Ba | −1 đến 6 | 0 | ≥ 2 (Kết 1), ≥ 3 (cho mượn tiền mua thẻ), ≥ 5 (Kết 3) |
| `rel_basau` | Bà Sáu | −1 đến 0 | 0 | −1 → phạt cầu dao 30k thay vì 20k |
| `rel_403` | Tuấn và Linh | 0 đến 2 | 0 | ≥ 2 (Kết 1, Tuấn kể bí mật) |
| `rel_ti` | Tí | −7 đến 5 | 0 | ≥ 2 (giấc mơ, `ti_will_call`, Kết 1) |

Cô Tư và Chú Tám không có biến quan hệ. Cô Tư phản ứng theo **nợ** (`debt_cotu_meals`), Chú Tám theo **đồ đang cắm** (`pawn_*`).

---

## 3. Bảng xưng hô (bắt buộc)

| Người nói → người nghe | Người nói tự xưng | Gọi người nghe |
|---|---|---|
| Tùng → Bà Ba, Bà Sáu | cháu | bà |
| Bà Ba, Bà Sáu → Tùng | bà | cháu |
| Tùng → Cô Tư | cháu | cô |
| Cô Tư → Tùng | cô | cháu |
| Tùng → Chú Tám | cháu | chú |
| Chú Tám → Tùng | chú | cháu |
| Tùng → Tuấn, Linh | em | anh, chị |
| Tuấn, Linh → Tùng | anh, chị | em (Tuấn đôi khi "chú em") |
| Tuấn ↔ Linh | anh / em | em / anh |
| Tùng ↔ Tí | tao | mày |
| Tùng → Bố, Mẹ | con | bố, mẹ |
| Bố → Tùng | bố | mày (khi nghiêm), con (hiếm, chỉ Kết 4) |
| Mẹ → Tùng | mẹ | con |
| Tùng → Ông Bảy | cháu | bác |
| Ông Bảy → Tùng | bác | mày / cháu |
| Bố ↔ Ông Bảy | tôi | bác |
| Thầy Chín (loa) | (không xưng) | gọi tên đầy đủ: "Bùi Văn Tiến!" |

> **Lỗi đã sửa so với bản truyện:** câu mẫu của Bà Sáu "cô sợ rồi" → **"bà sợ rồi"**. Câu mẫu của Tùng nói với Bà Sáu "Con lên đây..." → **"Cháu lên đây..."**.

---

## 4. Hồ sơ chi tiết

Mỗi hồ sơ gồm: vai trò truyện, động cơ, bí mật, vòng cung (nếu có), giọng, từ hay dùng, từ cấm, quan hệ, và câu thoại mẫu đã duyệt.

### 4.1. Tùng (`TUNG`, `TUNG_THOUGHT`)

- **Tuổi, quê:** 18, một làng trồng lúa ở Bắc Bộ (không nêu tên tỉnh, hư cấu cố ý).
- **Vai trò:** nhân vật chính, người chơi.
- **Động cơ bên ngoài:** chứng minh mình không thua thằng Tí mà cả làng khen.
- **Nhu cầu bên trong:** dám nói thật một điều với bố mẹ.
- **Bí mật:** sợ trượt, và sợ bố biết mình không giỏi như bố khoe.
- **Vòng cung:** so sánh (muốn bằng Tí) → nhận ra (Tí cũng khổ, bố cũng giấu) → lựa chọn (cuộc gọi). Game không ép Tùng thay đổi; người chơi quyết định.
- **Giọng nói (thoại thành tiếng):** to, hay chống chế, lễ phép với người lớn nhưng hơi lắp bắp khi bị dồn. Câu ngắn.
- **Giọng nội tâm (`TUNG_THOUGHT`):** thật thà, tự giễu, tối đa 1 câu, in nghiêng, không lồng tiếng. Meme hiện đại chỉ nằm trong nội tâm hoặc punchline đã định ở `STORY_BIBLE.md` mục 6.3.
- **Từ hay dùng:** "dạ", "vâng", "ơ", "thôi chết".
- **Không bao giờ:** chửi tục, giảng đạo lý, nói "tôi buồn".
- **Thoại mẫu:**
  - "Cháu lên đây để học, không phải để thuê phòng đẹp." (với Bà Sáu, giọng run)
  - *"Ảo thật đấy."*
  - "Bố... con chỉ biết là con đang cố."
  - *"Tấm chiếu... mới thật."*

### 4.2. Ông Hùng, bố Tùng (`BO`)

- **Vai trò:** nguồn áp lực, và cũng là người có bí mật đau nhất.
- **Động cơ:** con đỗ để cả nhà ngẩng mặt với làng, và với ông Bảy.
- **Bí mật:**
  1. Vay tiền ông Bảy đóng lò cho Tùng.
  2. Năm 1985 ông cũng lên Hà Nội thi và trượt.
- **Giọng:** cụt, ra lệnh, hay khoe "bố biết hết". Không bao giờ nói "bố thương con". Khi xúc động thì im lặng ba giây.
- **Từ hay dùng:** "Mày", "Nghe chưa", "Bố biết".
- **Không bao giờ:** khóc, xin lỗi thẳng, giải thích dài.
- **Thoại mẫu:**
  - "Đường này bố thuộc từ năm 85." (rồi đi lạc)
  - "Tối Chủ nhật gọi về số nhà bác Bảy. Đừng gọi giờ thời sự, bác ấy xem."
  - "Năm 85 bố cũng lên thi. Bố trượt. Ở cái phòng còn bé hơn phòng mày."
  - "Ừ. Để bố gửi."
  - (chữ viết) "Cắm gì thì cắm. Đừng cắm cái tên mình."

### 4.3. Mẹ (`ME`)

- **Vai trò:** sự thương không lời. Chỉ có giọng và chữ viết.
- **Động cơ:** con ăn đủ, ngủ đủ.
- **Bí mật:** giấu 50k trong nắp lọ muối vừng, sau lưng bố.
- **Giọng:** hỏi dồn, toàn chuyện ăn uống, nói nhỏ khi sợ bố nghe.
- **Từ hay dùng:** "Ăn gì chưa", "Trời ơi", "Suỵt".
- **Thoại mẫu:**
  - "Ăn gì chưa? Ăn với cái gì?"
  - (mẩu giấy) "Đừng để bố biết. Ăn uống cho đủ."
  - "Suỵt! Bố đứng cạnh đây!"

### 4.4. Ông Bảy (`ONG_BAY`)

- **Vai trò:** chủ chiếc điện thoại bàn duy nhất trong xóm; tấm gương ngược của bố Tùng.
- **Động cơ:** khoe con.
- **Bí mật:** không có. Ông là người duy nhất **không biết** sự thật về Tí.
- **Giọng:** oang oang, tự hào, nhắc nợ khéo mà vẫn sắc.
- **Thoại mẫu:**
  - "Thằng Tí nhà tôi phòng nhìn ra hồ, học đến 12 giờ đêm!"
  - "Bố mày bảo cuối vụ trả bác. Mày học cho tử tế."

### 4.5. Tí, ở Hà Nội là Tiến (`TI`), tên thật Bùi Văn Tiến

- **Tuổi:** 19, hơn Tùng một khóa, ôn thi năm thứ hai.
- **Vai trò:** tấm gương của Tùng. Không phải phản diện.
- **Động cơ:** không ai ở quê biết mình đã hỏng. Thật lòng muốn học sửa đài.
- **Bí mật:**
  1. Bỏ phòng 404 lúc nửa đêm, không trả tiền điện.
  2. Nợ Bà Ba 12 cốc trà.
  3. Cắm xe đạp Hòa Bình ở Chú Tám.
  4. Học kém (bài Toán 3 điểm).
  5. Dùng tên thật "Tiến" để không ai ở quê dò ra.
  6. Viết lá thư "nhìn ra hồ" mười mấy lần.
- **Vòng cung:** trốn → (nếu Tùng tử tế) dám tự gọi về nói thật (`ti_will_call`, Kết 1).
- **Giọng:** thì thầm, lảng chuyện, đùa để che xấu hổ. Khi nói thật thì rất ngắn.
- **Không bao giờ:** tự nhận mình đáng thương.
- **Thoại mẫu:**
  - "Suỵt! Ở đây tao là Tiến. Mày đừng gọi tao là Tí."
  - "Bố mày còn vay bố tao tiền đóng lò cho mày đấy. Mày tưởng chỉ mình tao giấu à?"
  - "Tao chỉ thích ngồi sửa đài. Mà nói ra thì bố tao chết."
  - "Tao viết lá thứ mười mấy rồi. Lá nào cũng có cái hồ."

### 4.6. Bà Ba Trà Đá (`BA_BA`)

- **Vai trò:** cổng thông tin của ngõ, người dịch chữ bố, "mẹ nuôi" ở Kết 3.
- **Động cơ:** có người ngồi nói chuyện; giữ cái ngõ như nhà mình.
- **Bí mật:** cuốn sổ ghi nợ của sĩ tử suốt hai chục năm, ai đỗ về trả thì bà gạch.
- **Giọng:** chậm, kể chuyện dài, nói thẳng. Thích người biết điều.
- **Từ hay dùng:** "Ngồi đã", "Bà bảo", "Thôi".
- **Thoại mẫu:**
  - "Hỏi đường thì phải ngồi."
  - "Lại một tấm chiếu mới."
  - "Sổ này bà ghi hai chục năm rồi. Đứa nào đỗ về trả thì bà gạch."
  - "Bà ghi vào sổ. Đỗ thì về trả."

> **Thống nhất:** bản truyện có chỗ ghi "mười mấy năm", chỗ ghi "hai chục năm". Dùng **"hai chục năm"** ở mọi nơi.

### 4.7. Bà Sáu (`BA_SAU`)

- **Vai trò:** chủ trọ, đối thủ mặc cả.
- **Động cơ:** ra tiền phòng đều, không bị quỵt lần nữa.
- **Bí mật:** sống nhờ mấy phòng trọ; vẫn cay vì vụ phòng 404.
- **Giọng:** nhanh, dọa "hết phòng", chống chế mọi lỗi phòng. Không ác, chỉ sợ mất tiền.
- **Câu cửa miệng:** "Mai là có người lấy."
- **Thoại mẫu:**
  - "Phòng này mai là có người lấy. Cháu không lấy thì thôi."
  - "Một tháng tiền nhà, một tháng cọc. Thằng trước nó quỵt tiền điện, bà sợ rồi."
  - "Bà biết là phòng nào đấy."

### 4.8. Cô Tư (`CO_TU`)

- **Vai trò:** luật nợ của game.
- **Động cơ:** quán sống được, sĩ tử không đói.
- **Bí mật:** cứng về nợ nhưng mềm lòng, lén thêm quả trứng cho đứa ăn không nổi.
- **Giọng:** gọn, rõ luật, không đùa khi nói chuyện tiền.
- **Thoại mẫu:**
  - "Cô cho ghi ba bữa. Bữa thứ tư cô gọi tên giữa ngõ."
  - "Trả đúng hẹn thì cô thưởng."
  - "Ăn đi. Trứng này cô cho, không ghi."

### 4.9. Chú Tám (`CHU_TAM`)

- **Vai trò:** tiệm cầm đồ, lưới an toàn tài chính.
- **Động cơ:** buôn bán, nhưng thích làm người tốt kiểu của mình.
- **Bí mật:** đang giữ xe đạp Hòa Bình của Tí. Nhận cầm chứng minh thư dù có thể sai luật (chi tiết **cần kiểm chứng**; trong game là câu đùa "lách luật").
- **Giọng:** dẻo, văn hoa, hay nói về "lãi suất tình cảm".
- **Thoại mẫu:**
  - "Chú lấy lãi suất tình cảm thôi cháu."
  - "Chứng minh thư thì chú giữ được, nhưng cầm cái tên thì nặng lắm đấy."
  - "Thằng Tiến cắm từ tháng trước, chắc không chuộc."

### 4.10. Tuấn (`TUAN`) và Linh (`LINH`), phòng 403

- **Vai trò:** tiếng cười chạy suốt game; Tuấn là tấm gương thứ hai cho Tùng.
- **Động cơ:** Tuấn muốn đỗ để cưới Linh; Linh muốn Tuấn bớt sĩ diện.
- **Bí mật:** Tuấn đang thi lại năm thứ hai, ở nhà vẫn tưởng đang học năm nhất.
- **Giọng:** cãi nhau to, làm lành rất nhanh. Tuấn sĩ, hay hô khẩu hiệu. Linh sắc, lắm lý lẽ.
- **Câu lặp lại cả tuần:** Linh: "Tối về ăn cơm không?" Tuấn: "Có!"
- **Thoại mẫu:**
  - Tuấn: "Hải! Quay xe!"
  - Tuấn: "Nhà em bao việc!" (khi Tùng chọn câu này, Linh nhắc lại qua tường)
  - Tuấn: "Anh thi lại năm thứ hai. Ở nhà vẫn tưởng anh đang học năm nhất."

### 4.11. Hải (`HAI`)

- Bạn Tuấn, lái Xe Giấc Mơ trong cảnh Hồi 1. Không có thoại; chỉ quay xe 180 độ khi bị hô. Không có tuyến riêng.

### 4.12. Thầy Chín (`THAY_CHIN`)

- Không bao giờ thấy mặt. Loa sắt, đọc tên, đọc nội quy, thu tiền.
- **Thoại mẫu:**
  - "Hôm nay nộp năm mươi nghìn tiền đề cương. Không nộp thì chép tay."
  - "Ở đây chúng tôi không làm thế!"
  - "Bùi Văn Tiến! Bàn đầu! Lên bảng!"

---

## 5. Hướng dẫn viết thoại theo nhân vật

| Nhân vật | Độ dài câu | Nhịp | Hài đến từ | Cảm xúc đến từ |
|---|---|---|---|---|
| Tùng | Ngắn | Chống chế | Nội tâm tự giễu | Câu nói thật ở Hồi 4 |
| Bố | Rất ngắn | Ra lệnh | Đi lạc, sĩ diện | Im lặng ba giây |
| Mẹ | Ngắn, hỏi dồn | Nhanh | Hỏi toàn chuyện ăn | Mẩu giấy |
| Ông Bảy | Vừa | To | Khoe "nhìn ra hồ" | Người duy nhất không biết |
| Tí | Ngắn, thì thầm | Lảng | Đùa che xấu hổ | Lá thư, giấc mơ sửa đài |
| Bà Ba | Dài nhất game (2 câu) | Chậm | Nói thẳng | Cuốn sổ nợ |
| Bà Sáu | Ngắn | Rất nhanh | Chống chế lỗi phòng | Bị quỵt tiền điện |
| Cô Tư | Ngắn | Rõ luật | Dọa gọi tên giữa ngõ | Quả trứng |
| Chú Tám | Vừa | Dẻo | "Lãi suất tình cảm" | Xe đạp của Tí |
| Tuấn, Linh | Ngắn | Cãi nhau | Câu lặp lại | Tuấn thi lại |

**Giới hạn chung:** mỗi dòng thoại tối đa khoảng **90 ký tự** để vừa 2 dòng hộp thoại ở độ phân giải 1280×720. Bà Ba được dài hơn, nhưng tách thành 2 dòng thoại.

---

## 6. Ghi chú cho mô hình và lồng tiếng

| Nhân vật | Ghi chú hình ảnh (low-poly/PSX) | Lồng tiếng |
|---|---|---|
| Tùng | Tay gầy, áo sơ mi trắng cộc tay, đồng hồ Ca-Si-Ô cổ tay trái (biến mất khi cắm) | Không lồng tiếng nội tâm; thoại thành tiếng có thể để chữ |
| Tí | Áo thun bạc màu, tóc rối, quầng mắt | Tùy chọn |
| Bà Ba | Nón lá treo cạnh, quạt nan, cuốn sổ bìa xanh | Tùy chọn |
| Bà Sáu | Chùm chìa khóa đeo hông, dép tổ ong | Tùy chọn |
| Cô Tư | Tạp dề, muôi | Tùy chọn |
| Chú Tám | Kính lão, áo ba lỗ, bàn tính | Tùy chọn |
| Tuấn | Áo phông in chữ tiếng Anh sai chính tả | Tùy chọn |
| Linh | Kẹp tóc, ôm đề cương | Tùy chọn |
| Bố, Mẹ, Ông Bảy | Chỉ tranh tĩnh | **Bắt buộc** cho mở màn và cuộc gọi (có thể tự thu bằng giọng người quen) |
| Thầy Chín | Chỉ loa | Tùy chọn, có hiệu ứng rè |

Phạm vi lồng tiếng tối thiểu cho v0.2: **chỉ mở màn và cuộc gọi Hồi 4**. Mọi chỗ khác dùng chữ và tiếng "bíp" theo nhân vật.
