# ASSET_PROMPTS_T30_T31: Prompt tạo model cho đợt `T30` và `T31`

> **Ngày:** 21/12/2026. Rút từ [MODEL_PROMPTS.md](MODEL_PROMPTS.md): chỉ giữ phần cần làm ngay. Phần còn lại và quy trình chi tiết vẫn ở file đó.
> **Cách đọc:** hướng dẫn bằng tiếng Việt, prompt bằng tiếng Anh. Mỗi khối chữ là một prompt đầy đủ, chép nguyên khối.
> **Credit:** không tiêu credit Meshy khi Dev chưa đồng ý số lượng. Làm thử **Bà Ba trước**, vừa ý rồi mới làm hàng loạt.

## 0. Cần tạo gì, không cần tạo gì

| Hạng mục | Cần Flow / Meshy? | Ghi chú |
|---|---|---|
| `T30` 6 người chính | Meshy | Đã có ảnh T-pose, bỏ qua Flow |
| `T31` xe, chó, đồ vật chính | Flow → Meshy | 21 model |
| 11 texture chữ, 7 tranh mở màn | Không | Đã xong (`T28`, `T29`) |
| Âm thanh | Không | Tự tổng hợp bằng code (`T33`) |
| Nhà, tường, cổng, dãy trọ | Không | Dựng bằng Blender để thẳng và khớp lối đi |

**Quy trình:**
1. **Google Flow (tạo ảnh):** dán prompt, gắn một ảnh trong `Quarantine_Raw/Refs/T30_Characters/` làm ảnh tham chiếu phong cách.
2. **Tự kiểm ảnh:** nền trắng, thấy trọn vật, không chữ, không logo. Sai thì tạo lại ảnh, vì sửa ở bước này rẻ hơn sửa model.
3. **Meshy, Image to 3D:** `smart-topology`, bật texture, xuất GLB và FBX. Với người thì rig theo đúng chiều cao trong bảng.
4. **Bỏ file vào `Quarantine_Raw/`**; Claude dọn trong Blender rồi thay vào node giữ chỗ trong Unity.

**Đặt tên:** ảnh `char_<ten>_tpose.png`, `prop_<ten>_ref.png`; model `CHR_<Ten>`, `PROP_<Ten>`, `VEH_<Ten>`.

**Chờ Dev chốt:** giới hạn tam giác. `MODEL_PROMPTS.md` ghi nhân vật chính 8.000 và đồ lớn tới 3.000; quy tắc Blender chung là nhân vật ≤ 6.000 và đồ ≤ 1.800. Đề xuất theo quy tắc chung để máy chỉ có GPU Intel chạy nhẹ hơn.

---

## 1. Đợt 1 · `T30`: 6 người chính (6 model)

Tải ảnh thẳng lên Meshy. Prompt bên dưới chỉ dán vào ô **texture prompt** khi màu ra sai.

| Người | Ảnh | Cao khi rig | Thay vào |
|---|---|---|---|
| Bà Ba | `char_baba_tpose.png` | 1,50 m | `NPC_BaBa_TraDa / Visual_BaBa` |
| Bà Sáu | `char_basau_tpose.png` | 1,54 m | `NPC_BaSau / Visual_BaSau` |
| Cô Tư | `char_cotu_tpose.png` | 1,56 m | `NPC_CoTu_QuanCom / Visual_CoTu` |
| Tuấn | `char_tuan_tpose.png` | 1,68 m | node của Tuấn trong cảnh cãi nhau |
| Linh | `char_linh_tpose.png` | 1,57 m | node của Linh trong cảnh cãi nhau |
| Hải | `char_hai_tpose.png` | 1,70 m | node của Hải trong cảnh cãi nhau |

**Bà Ba**
```text
Elderly Vietnamese tea seller, silver hair in a low bun, cream button-front blouse with pale blue trim and sleeves, rolled dark brown trousers, dark rubber sandals, warm wrinkled skin, hand-painted flat shading, muted colors, no text.
```

**Bà Sáu**
```text
Middle-aged Vietnamese landlady, short permed black hair, burgundy floral pajama set with ochre flowers, cream honeycomb plastic slippers, small key ring at the hip, hand-painted flat shading, muted colors, no text.
```

**Cô Tư**
```text
Vietnamese food stall owner, black hair in a low ponytail, sage green short-sleeve shirt, faded red apron, navy trousers, blue slippers, hand-painted flat shading, muted colors, no text.
```

**Tuấn**
```text
Vietnamese student, messy short black hair, navy and cream striped t-shirt, light blue loose jeans, navy sandals, hand-painted flat shading, muted colors, no text.
```

**Linh**
```text
Vietnamese female student, shoulder-length black hair with a small red hair clip, pale yellow short-sleeve shirt, blue jeans, white sandals, hand-painted flat shading, muted colors, no text.
```

**Hải**
```text
Vietnamese young man, spiky short black hair, olive light jacket over a white t-shirt, charcoal jeans, off-white canvas sneakers, hand-painted flat shading, muted colors, no text.
```

---

## 2. Đợt 2 · `T31`: xe, chó và đồ vật chính (21 model)

Tạo ảnh bằng Flow trước, ảnh đạt mới đưa sang Meshy. Nếu xe đạp hoặc xích lô ra xấu 2 lần (nan hoa, khung mảnh dính cục) thì dừng lại, dựng tay bằng Blender.

### 2.1. Xe

| Đồ | Tên ảnh | Kích thước | Dùng cho |
|---|---|---|---|
| Xe đạp Hòa Bình | `prop_xedap_ref.png` | dài 1,80 m | `MeshySlot_Bicycle2004`, `MeshySlot_ParkedBike_*` |
| Xe đạp mini | `prop_xemini_ref.png` | dài 1,55 m | Xe sinh viên đèo bạn |
| Xích lô | `prop_xichlo_ref.png` | dài 2,40 m | `MeshySlot_HanoiCyclo2004`, `MeshySlot_ParkedHanoiCyclo` |
| Xe tay ga trắng | `prop_xega_ref.png` | dài 2,00 m | `MeshySlot_RichKidScooter2004` |
| Xe khách | `prop_xekhach_ref.png` | dài 7,50 m | `Vehicle_Bus2004_East` |

**Xe đạp Hòa Bình**
```text
An old Vietnamese men's bicycle, straight top tube, dark green chipped paint, chrome handlebar, rear metal luggage rack, bell, full mudguards. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, strict side view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Xe đạp mini**
```text
A small used city bicycle with a low step-through frame, faded red paint, front wire basket, rear luggage rack. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, strict side view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Xích lô**
```text
A Hanoi cyclo rickshaw, wide passenger seat in front between two wheels, one rear wheel under the driver saddle, dark green metal frame, red cushioned seat, folding cream canvas hood. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Xe tay ga trắng**
```text
A large early-2000s luxury scooter, generic original design, pearl white body, rounded front fairing, chrome trim, long black seat, two mirrors. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Xe khách**
```text
A dusty early-2000s Vietnamese intercity minibus, white body with a blue stripe, roof luggage rack with tied bags, blank destination board. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### 2.2. Chó cỏ

Một model, đổi ba màu lông cho `Dog_VangBaBa`, `Dog_MucCoTu`, `Dog_CunXomTro`. Cao tới vai 0,42 m. Xương chó làm trong Blender, vì rig của Meshy dành cho dáng người.

```text
A medium-sized Vietnamese village dog, short golden-brown coat, upright ears, curled tail, lean body, friendly face, standing straight on four separated legs, strict side view, mouth closed, no collar. Semi-realistic stylized low-poly game animal, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, side view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### 2.3. Đồ vật

| Đồ | Tên ảnh | Kích thước | Dùng cho |
|---|---|---|---|
| Quán trà Bà Ba | `prop_quantra_ref.png` | bàn dài 0,90 m | Quán Bà Ba |
| Ghế nhựa đỏ | `prop_ghenhua_ref.png` | cao 0,28 m | Quán trà, quán cơm |
| Tủ kính quán cơm | `prop_tukinh_ref.png` | rộng 1,20 m | Quán Cô Tư |
| Bốt điện thoại | `prop_bot_ref.png` | cao 2,20 m | Bốt V-NÉT |
| Quạt con cóc | `prop_quat_ref.png` | cao 0,28 m | Phòng 404 |
| Phích nước | `prop_phich_ref.png` | cao 0,38 m | Sân xóm trọ |
| Bếp lò xo | `prop_beploxo_ref.png` | rộng 0,24 m | Phòng 404 |
| Lọ muối vừng | `prop_muoivung_ref.png` | cao 0,14 m | Đêm đầu tiên |
| Balo | `prop_balo_ref.png` | cao 0,45 m | Đồ của Tùng |
| Giường và bàn | `prop_giuongban_ref.png` | giường dài 1,90 m | Phòng 404, tách hai vật trong Blender |
| Đài cassette | `prop_cassette_ref.png` | rộng 0,42 m | Phòng 403, đồ của Tí |
| Bếp than tổ ong | `prop_beptoong_ref.png` | cao 0,35 m | Sân xóm trọ |
| Máy tính CRT | `prop_crt_ref.png` | rộng 0,60 m | `MeshySlot_CrtPcStation_*` |
| Đàn guitar | `prop_guitar_ref.png` | dài 1,00 m | `MeshySlot_AcousticGuitar` |
| Rác phòng 404 | `prop_rac404_ref.png` | mỗi món dưới 0,25 m | Phòng 404, tách từng món trong Blender |

**Quán trà Bà Ba**
```text
A small Vietnamese sidewalk iced-tea stall set: low wooden table, glass candy jars, upside-down tea glasses on a tray, an insulated tea pot in a woven basket, plate of sunflower seeds. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Ghế nhựa đỏ**
```text
A low square red plastic stool with a hole in the seat, sun-faded. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Tủ kính quán cơm**
```text
A Vietnamese street food glass display cabinet on a wheeled metal frame, trays of fried tofu, stir-fried pork and boiled greens inside. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Bốt điện thoại**
```text
A 2004 public card telephone booth, blue metal and scratched clear panels, wall phone with keypad and card slot inside, blank sign panel on top. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Quạt con cóc**
```text
A tiny old squat desk fan, rounded pale green metal base, three blades behind a wire guard, rust spots. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Phích nước**
```text
A Vietnamese vacuum flask with a red floral metal body, aluminium cap and handle, dented. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Bếp lò xo**
```text
A cheap electric hot plate with an exposed spiral heating coil on a ceramic disc, thin metal legs, frayed cord. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Lọ muối vừng**
```text
A reused glass jar filled with sesame and peanut salt, faded red screw-on metal lid. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Balo**
```text
A worn olive canvas student backpack, two front pockets with buckles, slightly overstuffed. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Giường và bàn**
```text
A narrow wooden plank bed with a thin reed mat, next to a small scratched wooden study desk. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Đài cassette**
```text
A silver portable cassette radio with two round speakers, antenna, worn buttons. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Bếp than tổ ong**
```text
A Vietnamese honeycomb briquette charcoal stove, rusty metal cylinder with a blackened aluminium kettle on top. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Máy tính CRT**
```text
A 2004 internet cafe computer station, bulky beige CRT monitor with a dark screen, beige keyboard, mouse and tower case on a narrow plywood desk. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Đàn guitar**
```text
A cheap worn acoustic guitar, honey-colored wood, scratches near the sound hole. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Rác phòng 404**
```text
A neat spread of separate messy dorm-room items with gaps between them: empty instant-noodle packets, dirty bowl with chopsticks, balled-up socks, moldy paper stack, plastic water bottle. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

---

## 3. Để sau (prompt có sẵn trong `MODEL_PROMPTS.md`)

| Mục | Nội dung | Khi nào |
|---|---|---|
| §3 | 14 nhân vật mới: Tí, Chú Tám, các idol meme, người qua đường, trẻ con | Sau đợt 1–2 |
| §7 | 7 đồ vật Hồi 3–4: lò luyện thi, quầy cầm đồ, mâm cơm… | v0.2 |
| §9 | 8 ảnh định hướng cảnh 16:9 | Tùy chọn, để chốt màu |
| §10 | Video: tranh mở màn cử động nhẹ, trailer | Làm cuối cùng |

## 4. Kiểm trước khi đưa vào game

- [ ] Đúng kích thước trong bảng, đứng sát đất, gốc ở giữa đáy.
- [ ] Số tam giác không vượt giới hạn Dev đã chốt.
- [ ] Không dính ngón tay, không thủng lưới, mặt không méo khi nhìn gần.
- [ ] Không có chữ, logo, hay gương mặt giống người nổi tiếng.
- [ ] Ghi nguồn, ngày tạo và số credit vào sheet `Assets` của `TASKS_v0.1.xlsx`.
