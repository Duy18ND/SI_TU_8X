# GAME CONCEPT BRIEF — *SĨ TỬ 8X: AMERICA ĐÌNH 2003* *(Kiếp Ở Trọ)*

> **Mục đích tài liệu:** Bản tổng hợp đầy đủ ý tưởng, bối cảnh, cốt truyện, cơ chế chơi, kho meme, chiến lược bản quyền asset thương mại và lộ trình sản xuất để gửi **Claude** phân tích, phản biện rủi ro và góp ý tối ưu trước khi chốt kế hoạch chi tiết (Gate 2) và khởi tạo dự án Unity.

---

## 1. Hồ sơ Solo Dev & Hệ sinh thái Công cụ

- **Nhân sự:** 1 Solo Dev — **lần đầu tiên làm & build game 3D**, theo hướng **vừa vibe code vừa học Unity thật** (AI viết code + giải thích ngắn, dev tự kéo thả Scene/Inspector, test Play Mode và commit Git theo từng mốc nhỏ).
- **Mục tiêu phát hành:**
  - Chặng 1 (`v0.1`): Hoàn thiện bản Demo chơi được từ đầu đến cuối (**12–18 phút**), xuất file `.exe` Windows thử nghiệm.
  - Chặng 2 (`v0.2`): Hoàn thiện trọn bộ 4 Hồi (**25–35 phút** chơi thường; **45–60 phút** nếu săn đủ Meme & 4 Ending), đăng **itch.io** và đảm bảo **sạch bản quyền 100% để có thể thương mại hóa (itch.io / Steam)**.
- **Bộ công cụ sẵn có trên máy:**
  - **Engine & Render:** Unity 6 · **URP 3D** · **New Input System** · **uGUI + TextMeshPro** (font tiếng Việt `SIL OFL`).
  - **AI Code & Design:** Claude + Gemini / Antigravity IDE (đã đồng bộ hệ thống Unity & Blender Agents/Skills).
  - **3D & Media Pipeline:** **Unity ProBuilder** (dựng khung phòng/ngõ) + **Meshy AI** (props đặc sản Việt Nam) + **Blender 5.2** (giảm đa giác, sửa trục/scale, xuất FBX/GLB) + **Mixamo** (nhân vật & animation cơ bản) + **Google Flow** (clip ngắn / trailer marketing).
  - **Version Control:** Git + Git LFS + GitHub CLI (`gh`).

---

## 2. Ý tưởng Cốt lõi & Bối cảnh Thế giới (Worldbuilding 2003)

### 2.1. Pitch 1 câu
Nhập vai **Tùng (18 tuổi)** — cậu tân sĩ tử tỉnh lẻ mùa hè năm **2003** bị ông bố sĩ diện *"vì con nhà người ta"* thả xuống **Bến xe Mỹ Đình (a.k.a America Đình)** tự tìm trọ ôn thi đại học, không smartphone, không Google Maps, phải sinh tồn qua 1 tuần đầy những pha hài châm biếm đời thực: *hỏi đường Bà Trà Đá, hóng "Hải Quay Xe", vạch trần phòng trọ 7m² khác xa tờ rơi, dọn bãi rác chủ cũ, ghi nợ cơm bụi, cắm đồ chú Tám, sống sót lò luyện thi và 60 giây gọi bốt điện thoại công cộng về cho bố mẹ*.

### 2.2. Bối cảnh Thời đại & Xã hội (Tháng 6/2003)
- **Kỳ thi Đại học "3 chung":** Áp lực "vũ môn hóa rồng", tỷ lệ chọi gắt, văn hóa ***"Con nhà người ta"*** ở quê làm thước đo danh dự.
- **Hà Nội thời tiền-smartphone:** Không 4G, không Grab, không app tìm trọ. Toàn bộ "hệ sinh thái sinh tồn" dựa vào 4 thứ: **Giấy báo dự thi · Miệng Bà Trà Đá · Tờ rơi cột điện · Thẻ A-Lô công cộng 5.000đ**.
- **America Đình:** Bến xe Mỹ Đình mới hoạt động giữa cái nắng 40°C và bụi mù (dùng URP Fog vàng cát vừa tạo vibe nắng bụi vừa giấu tầm nhìn xa tối ưu FPS).

### 2.3. Không gian Game (Khóa gọn trong đúng 3 cụm nhỏ — KHÔNG làm Open-World)
1. **Đầu Ngõ 199 (Con phố mini ~30m — dùng cho Hồi 1 & Hồi 4):**
   - **Quán Bà Ba Trà Đá** dưới gốc cây bàng (5 ghế nhựa đỏ, phích nước, đĩa hướng dương).
   - **Cột điện tờ rơi** dán 3 lớp giấy (*Khoan cắt bê tông · Phòng trọ rộng thoáng · Lò luyện thi đậu 99%*).
   - **Quán Cơm Bụi Cô Tư** (bán cơm suất 3k/5k & cho **ghi sổ nợ**).
   - **Tiệm Cầm Đồ Chú Tám** *(mở ở `v0.2` — cho **cắm đồ sinh tồn**)*.
   - **Bốt Điện Thoại Công Cộng V-NÉT** (xanh–vàng, xuất hiện từ Hồi 1 để người chơi nhớ mặt, quay lại gọi ở Hồi 4).
2. **Cuối Ngõ 199 — Xóm Trọ Cấp 4 Bà Sáu (dùng cho Hồi 2 & Đêm Hồi 3):**
   - Dãy 5 phòng lợp mái fibro xi-măng thấp tè, sân chung có bể nước giếng khoan, dây phơi, bảng công tơ điện và nội quy sơn đỏ.
   - **Phòng 404 (7m²):** Nóng hầm hập, cửa sổ mở ra sát tường gạch nhà bên, giường gỗ cót két, quạt con cóc.
   - **Phòng 403 (Hàng xóm):** Tường ngăn mỏng dính nghe rõ tiếng cãi nhau & đài cassette.
3. **Lò Luyện Thi "Thầy Chín" (dùng cho Ban ngày Hồi 3 — bản `v0.2`):**
   - Gian nhà mái tôn dài, ghế băng gỗ san sát cho 150 sĩ tử, 3 quạt trần sắt quay lờ đờ, bảng đen phấn trắng và loa phóng thanh rè.

### 2.4. Dàn Nhân vật (7 NPC gọn nhẹ)
- **Ông Hùng (Bố Tùng):** Sĩ diện nhất xóm vì *"thằng Tí con ông Bảy"*, tự tin thuộc đường Hà Nội từ năm 1985 rồi đi lạc ngay ngã tư đầu, nhưng thương con theo kiểu cục cằn.
- **Bà Ba Trà Đá:** *"Google Maps chạy bằng cơm"* của Ngõ 199 — không mua trà đá 1.000đ là chỉ lạc sang tận Nhổn.
- **Bà Sáu Chủ Trọ:** *"Camera chạy bằng cơm"* — miệng ngọt khi quảng cáo phòng 7m², nhưng ai cắm bếp lò xo nhảy cầu dao là 15 giây sau đứng gõ cửa.
- **Thằng Tí ("Con nhà người ta"):** Huyền thoại trong lời bố Tùng — ngoài đời chính là **chủ cũ ở bẩn để lại bãi rác phòng 404** và ngồi bàn đầu lò luyện thi ngủ chảy nước miếng!
- **Cặp đôi Phòng 403 (Tuấn & Linh) + Hải (bạn lái xe Giấc Mơ):** Nguồn drama xuyên suốt từ đầu ngõ (*"Hải! Quay xe!"*) đến đêm cãi nhau đòi Tùng phân xử (*"Nhà em bao việc!"*).
- **Cô Tư Cơm Bụi:** Bán cơm đậu phụ lướt ván 3k / thịt rang 5k, ghi sổ nợ nhưng quá 3 bữa là réo tên giữa đầu ngõ.
- **Chú Tám Cầm Đồ:** *"Lãi suất tình cảm"* — cho cắm Xe đạp, Quạt con cóc, Đồng hồ, Chứng Minh Thư.

### 2.5. Phong cách Đồ họa & Âm thanh
- **Đồ họa:** **3D Low-Poly / PSX cách điệu đầu thập niên 2000** (bảng màu vàng nắng cháy, tường vôi ố, ghế nhựa đỏ, tán bàng xanh thẫm). Biểu cảm nhân vật đổi bằng 2–3 texture khuôn mặt 2D (ngơ/sốc/cọc) + bong bóng thoại để không cần làm lip-sync 3D nặng.
- **Âm thanh 2003:** Ve kêu trưa hè, tiếng còi xe máy, quạt con cóc kêu *lọc cọc*, mưa rơi lộp bộp mái tôn, tiếng *tút… tút…* bốt điện thoại công cộng.

---

## 3. Cốt truyện Đầy đủ (Mở màn + 4 Hồi + 4 Cái Kết)

### Mở màn (60 giây): "Cuộc chiến Con Nhà Người Ta & Bị thả rông ở America Đình"
- Hàng xóm sang khoe **thằng Tí con ông Bảy** đã lên Hà Nội học Lò Luyện Thi Bách Khoa. **Ông Hùng** vỗ bàn bắt Tùng sáng hôm sau theo bố lên **America Đình** đóng tiền lò và tìm trọ. Mẹ lén nhét vào balo bịch **mì 2 tôm Mì-Lí-Kẹt**, lọ muối vừng và dúi riêng **500.000đ** (*"đừng để bố biết kẻo bố thu lại"*).
- Xuống bến xe America Đình nắng 40°C, bố tự tin thuộc đường từ năm 1985 nên đi lạc ngay ngã tư đầu. Đúng lúc ở quê gọi báo sắp mưa bão phải về chạy lúa, mà lò luyện thi sắp hết suất sáng nay → Bố chia đôi nhiệm vụ: **bố chạy vào đóng tiền giữ suất lò rồi nhảy xe về quê**, còn **Tùng cầm tờ giấy địa chỉ chữ gà bới tự đi tìm phòng trọ gần lò trước 17h** *(trước khi đi bố còn trêu Tùng là "tấm chiếu mới", rồi chính bố bị chú xe ôm chở vòng 3 ngã tư!)*.

### Hồi 1 (`v0.1`): "Bà Trà Đá Quyền Lực & Vụ Án 'Hải Quay Xe'" *(Đầu Ngõ 199)*
- Tùng không dịch nổi chữ bố nên hỏi **Bà Ba Trà Đá**. Hỏi không mua nước → bà phán *"tấm chiếu mới"* rồi chỉ lạc sang Nhổn; mua cốc trà 1.000đ (+ hướng dương 1.000đ) → bà dịch địa chỉ, chỉ ngõ trọ và mách nước mặc cả Bà Sáu.
- Rẽ vào đầu ngõ thì kẹt cứng: đám đông bu kín xem cặp đôi sinh viên cãi nhau (*"Em chỉ đi học nhóm Toán với anh ấy thôi!"*), chàng trai vỗ vai bạn lái xe Giấc Mơ hô ***"Hải! Quay xe!"*** rồi quay 180 độ bốc khói phóng mất. Người chơi có thể đứng hóng 5 giây (+15 Tinh Thần + mở khóa trang đầu *Sổ Tay Hóng Chuyện*).
- Tùng tới cột điện dán kín giấy *"Khoan cắt bê tông"*, xé tờ rơi *"Phòng rộng thoáng, gần lò luyện thi — 300k/tháng"* và có thể ghé ăn suất cơm đầu tiên ở Quán Cô Tư.

### Hồi 2 (`v0.1`): "Ảo Thật Đấy: Phòng 7m² & Bãi Rác Của Thằng Tí" *(Xóm Trọ Bà Sáu)*
- Tờ rơi ghi *"rộng rãi, thoáng mát"* → mở cửa là căn phòng **7m² mái fibro xi-măng** nóng như lò bánh mì.
- **Bẫy FOMO:** Bà Sáu giục cọc ngay `300.000đ` kẻo khách đi xe buýt 32 thuê mất. Cọc bừa → mất sạch cọc (hiệu ứng ***"Còn đúng cái nịt!"*** với dây chun đỏ bay ra màn hình).
- **Gameplay Soi 5 Cú Lừa (Phím `F` đối chiếu tờ rơi):** (1) Kéo rèm thấy cửa sổ đập thẳng tường gạch 20cm; (2) Lật tranh *"Sống Chậm"* thấy vết ẩm mốc hình bản đồ; (3) Kiểm tra quạt rởm; (4) Soi công tơ điện quay tít; (5) Ngước nhìn trần mái tôn/fibro nóng hừng hực.
- Soi đủ 5 lỗi → ép Bà Sáu mở phòng rẻ hơn (150k/tháng), với điều kiện *"cháu tự quét sơ tí, bác bớt 50k tiền chổi"*. Mở cửa ra là **bãi rác ngập nhà**!
- **Gameplay Dọn Phòng (15 món rác) & Cú Twist:** Nhặt vỏ mì 2 tôm, đề cương mốc, tất bốc mùi, quét mạng nhện, đuổi 1 con gián → nhặt được **3 di vật của chủ cũ**:
  1. Tờ giấy nhớ dán gầm bàn: *"Cảnh báo: Đừng cắm bếp điện lò xo chung với quạt con cóc kẻo nhảy cầu dao cả dãy!"*
  2. Tờ `10.000đ` kẹt gầm giường + chiếc **Quạt con cóc** dùng được.
  3. **Bài kiểm tra 3 điểm Toán + Sổ ghi nợ Bà Trà Đá ký tên: *"TÍ — CON ÔNG BẢY"***! *(Hóa ra "Con nhà người ta" ở bẩn kinh hoàng, chịu không nổi nóng nên mới lén chuyển đi giấu bố mẹ!)*

### Hồi 3 (`v0.2`): "Chảo Lửa Lò Luyện Thi & Đêm Xóm Trọ Bất Ổn"
- **5h30 sáng — Lò Luyện Thi Thầy Chín (150 người):** Mini-game 90 giây vừa **bấm nhịp chống gục ngủ**, vừa **chép đủ 3 dòng công thức trên bảng** dưới tiếng loa rè của thầy (*"Ở đây chúng tôi không làm thế!"*). Gặp ngay **thằng Tí** ngồi bàn đầu ngủ chảy nước miếng (chọn *đánh thức* để được tặng đề tủ hay *kệ cho thầy gọi lên bảng* để hồi +20 Tinh Thần).
- **Ban đêm — Combo đặc sản xóm trọ:**
  1. Đói bụng cắm bếp điện lò xo nấu mì 2 tôm (quên rút quạt con cóc → **nhảy cầu dao tối om cả dãy**, phải cầm đèn pin ra hành lang gạt cầu dao và né Bà Sáu "Camera chạy bằng cơm").
  2. Mưa dông ập xuống → **trần dột nước**, chạy đặt xô chậu hứng bảo vệ đề cương & mì.
  3. **Cặp đôi phòng 403** gõ cửa đòi phân xử chuyện cãi nhau (*"Em bảo mua đậu lướt ván anh ấy mua bún đậu!"*) → chọn ***"Nhà em bao việc!"*** hay hòa giải để được tặng đĩa đậu rán.
  4. Xoay tiền ăn & tiền trọ qua **Sổ Nợ Cô Tư** hoặc **Tiệm Cầm Đồ Chú Tám**.

### Hồi 4 (`v0.2`): "60 Giây Bốt Điện Thoại V-NÉT & 4 Cái Kết"
- Nếu đã cắm **Chứng Minh Thư (CMT)** ở Chú Tám, phải xoay tiền chuộc lại trước khi gọi về nhà.
- Mua **Thẻ A-Lô 5.000đ**, ra **Bốt Điện Thoại V-NÉT** đầu ngõ gọi máy bàn về quê.
- Đồng hồ nhảy ngược **60 giây**: Mẹ hỏi thăm ân cần (*"Hà Nội mát không? Ăn đủ không?"*), Bố giật máy hỏi *"Có bằng thằng Tí chưa?"* → Người chơi chọn trả lời (giấu khổ cực cười tươi *"Con ổn lắm mẹ ơi!"*, và chọn **bóc phốt** hay **bao che thằng Tí**).
- **4 Cái Kết:**
  1. **Thủ Khoa Vượt Khó (Good Ending):** Né cò, phòng sạch, vượt lò luyện thi, không nợ xấu → cặp đôi 403 mang sang chia đĩa đậu lướt ván & canh rau muống vắt sấu; danh hiệu *"Tấm Chiếu Đã Từng Trải"*.
  2. **Chiến Thần Mì 2 Tôm (Comedy Ending):** Bị vặt tiền, nhảy cầu dao, nợ cơm nhưng vẫn sống sót bằng 7 gói mì 2 tôm → bằng *"Đã được America Đình dạy dỗ thành công!"*.
  3. **Con Nuôi Bà Trà Đá (Secret Ending 1):** Cháy túi *"còn đúng cái nịt"* nhưng chịu khó uống trà & sưu tầm đủ Meme đầu ngõ → Bà Ba quý quá nhận về phụ rót trà bao cơm trưa vừa bán vừa ôn thi!
  4. **Cầu Cứu Bố Chuộc CMT (Secret Ending 2):** Quên chuộc Chứng Minh Thư ở Chú Tám → phải thú thật ở giây thứ 5 để Bố gửi bưu điện tiền chuộc lên!

---

## 4. Cách chơi, Kinh tế Sinh tồn & 7 Tình huống Éo le

### 4.1. Điều khiển & 3 Thanh Chỉ số
- **Điều khiển:** `WASD` + Chuột (di chuyển 1st-person) · `E` / Chuột trái (tương tác đa năng) · `F` (soi tờ rơi / bật đèn pin) · `Tab` (mở *Sổ Tay Sinh Tồn 2003*: Nhiệm vụ, Ví/Nợ/Đồ cắm, Album Meme).
- **3 Chỉ số (Lưu trong 1 `ScriptableObject` `PlayerStats`):**
  1. **Ví tiền (`500.000đ` khởi đầu)** + theo dõi **Tiền nợ Cô Tư** & **Danh sách đồ đang cắm Chú Tám**.
  2. **Cái Bụng (`0–100`):** Đói (< 25) làm giảm tốc độ đi, bụng kêu, mờ nhẹ màn hình.
  3. **Tinh Thần / Sĩ Diện (`0–100`):** Tụt khi bị lừa, bị réo nợ, ồn ào, nóng bức; hồi khi uống trà đá, hóng drama đầu ngõ, nghe đài cassette.

### 4.2. Hệ thống Ghi Nợ Quán Cơm & Cắm Đồ (Trade-off thực tế)
- **Quán Cơm Bụi Cô Tư:** Cơm đậu phụ lướt ván (`3.000đ`, +40 Bụng) · Cơm thịt rang mặn (`5.000đ`, +70 Bụng) · Tự úp Mì 2 Tôm ở phòng (`1.500đ`, +35 Bụng).
  - *Ghi sổ nợ:* Cho ghi tối đa 3 bữa; **nợ > 3 bữa** → Cô Tư đứng giữa đầu ngõ réo tên Tùng trước mặt Bà Trà Đá (tụt mạnh Tinh Thần/Sĩ Diện).
- **Tiệm Cầm Đồ Chú Tám (mỗi món cắm đều có hình phạt gameplay thật):**
  - **Xe đạp Hòa Bình (`+150.000đ`):** Sáng Hồi 3 phải cuốc bộ tới lò → vào trễ bị thầy mắng.
  - **Quạt con cóc (`+40.000đ`):** Đêm Hồi 3 phòng 404 nóng 42°C, tụt Tinh Thần nhanh gấp đôi.
  - **Đồng hồ Ca-Si-Ô (`+30.000đ`):** Ẩn luôn đồng hồ HUD trên màn hình (phải tự đoán giờ).
  - **Chứng Minh Thư (`+80.000đ`):** Phải chuộc trước Hồi 4 nếu không sẽ rơi vào Ending #4.

### 4.3. 7 Tình huống Éo le cốt lõi
1. **Tiếc 1.000đ trà đá hay đi lạc sang Nhổn?** (Hồi 1)
2. **Bẫy FOMO đặt cọc 300k ngay trước khi soi 5 lỗi → *"Còn đúng cái nịt!"*** (Hồi 2)
3. **Cắm Xe đạp hay cắm Quạt con cóc khi cháy túi?** (Hồi 2–3)
4. **Canh bạc cắm Chứng Minh Thư cứu đói trước Hồi 4.** (Hồi 3–4)
5. **Cắm bếp điện lò xo lúc 11h đêm quên rút quạt → nhảy cầu dao & né Bà Sáu.** (Hồi 3)
6. **Mặt dày xin ghi nợ cơm Cô Tư quá 3 bữa → bị réo tên đầu ngõ.** (Hồi 2–3)
7. **Đứng hóng drama *"Hải! Quay xe!"* / cặp đôi 403 lấy Tinh Thần & Meme hay chạy kịp giờ (*"Nhà em bao việc!"*)?** (Hồi 1 & 3)

### 4.4. Kho Meme & Quy tắc Chế tên Thương hiệu (Parody sạch bản quyền)
- **8x–9x Hà Nội:** Bà Trà Đá 1.000đ, Lò luyện thi 150 người, Phòng mái fibro xi-măng, Quạt con cóc, Bếp điện lò xo, Mì 2 Tôm, Đậu phụ lướt ván, Bốt điện thoại công cộng, Xe buýt 32, Tờ rơi cột điện *"Khoan cắt bê tông"*.
- **Meme hiện đại biến tấu vào 2003:** *"America Đình"*, *"Hải! Quay xe!"* (bản xe Giấc Mơ), *"Tấm chiếu mới"*, *"Còn đúng cái nịt!"*, *"Nhà bao việc!"*, *"Camera chạy bằng cơm"*, *"Ảo thật đấy!"*, *"Ở đây chúng tôi không làm thế!"*, *"Con ổn lắm mẹ ơi! (This is Fine)"*.
- **Chế tên thương hiệu (tránh vi phạm Trademark khi thương mại):** Miliket → *Mì-Lí-Kẹt* · VNPT/Thẻ Alo → *V-NÉT / Thẻ A-Lô* · Phích Rạng Đông → *Phích Bình Minh* · Xe Dream/Thống Nhất → *Xe Giấc Mơ / Xe Đạp Hòa Bình* · Casio → *Ca-Si-Ô*.

---

## 5. Kiến trúc Kỹ thuật, Bản quyền Thương mại & Lộ trình Build

### 5.1. 4 Module Code C# lõi (Gọn cho Solo Dev)
1. `PlayerStats` (`ScriptableObject` + Event Channel): Quản lý Tiền, Nợ, Bụng, Tinh Thần, Đồ đang cắm.
2. `IInteractable` + `InteractionRaycaster`: Một cơ chế bấm `E` duy nhất cho mọi tương tác (nhặt rác, mở rèm, nói chuyện, gạt cầu dao).
3. `DialogueSystem`: Đọc toàn bộ thoại, meme và lựa chọn éo le từ file **`data/dialogues_8x.csv`** (không hardcode thoại trong code).
4. `QuestManager`: Hiển thị checklist 1–2 dòng góc trái màn hình theo từng Hồi.

### 5.2. Chiến lược Asset Thương mại "30 – 40 – 30"
- **30% Tự dựng (Unity ProBuilder / Blender):** Khung ngõ 199, dãy trọ, phòng 404, lò luyện thi + Texture 2D chữ tiếng Việt tự gõ (Canva/Figma) → **100% sở hữu thương mại**.
- **40% Nguồn miễn phí thương mại (`CC0` / Standard EULA):** Poly Haven, Kenney.nl, Quaternius (`CC0`), Unity Asset Store (Standard EULA), Mixamo (miễn phí thương mại), Freesound (chỉ lọc `CC0`), Sonniss GDC Free Audio Packs, Google Fonts (`SIL OFL`: *Be Vietnam Pro*, *Patrick Hand*). **Cấm tuyệt đối:** `CC BY-NC` và nhạc Việt/Bolero có bản quyền.
- **30% Meshy AI + lọc Blender 5.2:** Chỉ tạo props Việt Nam đặc thù (< 3k tris cho đồ nhỏ, < 10k tris cho đồ lớn). Lưu ý: Meshy Free dùng `CC BY 4.0` (bắt buộc ghi credit trong game); Meshy Pro sở hữu riêng không cần credit. Khi lên Steam khai báo trung thực mục AI-Generated Content Disclosure.
- Mọi asset đều sẽ được quản lý kèm cột `Nguồn · Giấy phép · Ghi chú Credit` trong Excel.

### 5.3. Lộ trình 7 Mốc (`M0 → M6`) chia 2 chặng (`v0.1` → `v0.2`)
- **M0 (1–2 ngày):** Khởi tạo Unity 6 URP 3D + Font tiếng Việt TMP + Git & Git LFS.
- **M1 (3–4 ngày):** Điều khiển 1st-person (`WASD`), `InteractionRaycaster`, HUD 3 chỉ số.
- **M2 (4–5 ngày):** Hệ thống Hội thoại đọc CSV, `QuestManager`, Quán Bà Trà Đá & Quán Cơm Bụi (mua + ghi sổ nợ).
- **M3 (5–6 ngày):** **Greybox `v0.1` chơi trọn Hồi 1 + Hồi 2** bằng khối trắng (Hải Quay Xe, tờ rơi, soi 5 lỗi phòng 7m², dọn 15 món rác & phát hiện đồ thằng Tí).
- **M4 (4–5 ngày):** Đắp Art 2003 (Meshy + Blender + Texture chữ Việt + Ánh sáng + Âm thanh) → **Xuất `.exe` bản Demo `v0.1`**.
- **M5 (1–2 tuần):** Mở rộng lên **`v0.2`**: Tiệm Cầm Đồ Chú Tám + Hồi 3 (Lò luyện thi + Đêm xóm trọ) + Hồi 4 (60s Bốt V-NÉT + 4 Ending).
- **M6 (3–4 ngày):** Main Menu, Settings, Playtest 3–5 người, Trailer Google Flow, phát hành **itch.io**.

---

## 6. Câu hỏi gợi ý để Claude phản biện & phân tích sâu

Khi đọc tài liệu này, nhờ Claude đóng vai **Senior Indie Game Director & Unity Architect** phản biện thẳng thắn (không khen xã giao) theo 6 điểm sau:

1. **Điểm yếu của cốt truyện & nhịp game:** Chuỗi 4 Hồi (*America Đình → Bà Trà Đá/Hải Quay Xe → Phòng 7m² & Dọn rác thằng Tí → Lò luyện thi & Đêm xóm trọ → 60s Bốt điện thoại*) có khúc nào bị lê thê, thiếu động lực chơi, hoặc nhồi quá nhiều meme khiến mất nhịp không?
2. **Kiểm tra phạm vi cho Solo Dev lần đầu (Scope Risk):** Với người chưa từng build game 3D Unity, lộ trình `v0.1` (Hồi 1 + Hồi 2 trong 3–4 tuần) có đang quá tham không? Nên cắt giảm hoặc đơn giản hóa cơ chế nào (ví dụ: mini-game dọn rác, soi 5 lỗi, ghi nợ cơm) để chắc chắn làm xong?
3. **Cân bằng Kinh tế (Tiền – Bụng – Tinh Thần – Nợ – Cắm đồ):** Với 500k khởi đầu và thời lượng 25–35 phút, người chơi có thực sự rơi vào tình huống phải **ghi nợ cơm bụi / cắm đồ** một cách tự nhiên không, hay thừa tiền nên bỏ qua luôn hệ thống này? Đề xuất công thức/số liệu cân bằng cụ thể.
4. **Rủi ro kỹ thuật trong Unity 6 URP cho người mới vibe code:** Giữa 3 không gian (Đầu Ngõ 199, Phòng 404, Lò Luyện Thi), nên tổ chức **1 Scene hay tách 3 Scene**? Cách lưu trạng thái `PlayerStats` & tiến độ dọn phòng giữa các Hồi sao cho đơn giản và ít bug nhất?
5. **Đánh giá hệ thống Asset & Bản quyền thương mại:** Tỷ lệ 30% ProBuilder – 40% CC0 – 30% Meshy có điểm mù nào về thẩm mỹ (lệch style) hoặc pháp lý Steam/itch.io không?
6. **Góp ý cấu trúc tài liệu Gate 2:** Nên chia `Task Mẹ → Task Con` (trong Excel) và file `data/dialogues_8x.csv` theo schema cột nào để cả Claude và Gemini đọc và sinh code C# Unity ít lỗi nhất?
