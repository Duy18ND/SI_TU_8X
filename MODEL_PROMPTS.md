# MODEL_PROMPTS: Prompt cho Meshy và Google Flow

> **Dùng khi nào:** sau khi Dev duyệt map tạm và người tạm, và đã có Meshy Pro. Trước đó **không gọi Meshy, không tiêu credit**.
> **Trạng thái:** bản 1.0, 18/12/2026. Prompt chưa chạy thử; làm 1 nhân vật và 1 đồ vật trước, vừa ý rồi mới làm hàng loạt.
> **Cách đọc:** phần hướng dẫn bằng tiếng Việt, prompt bằng tiếng Anh. Mỗi khối chữ là một prompt đầy đủ, chép nguyên khối.

## 1. Quy trình

1. **Google Flow, phần tạo ảnh:** dán prompt, tạo ảnh nền trắng. Gắn kèm một ảnh có sẵn trong `Quarantine_Raw/Refs/T30_Characters/` làm ảnh tham chiếu **phong cách** để cả bộ đồng nhất.
2. **Tự kiểm ảnh:** đủ đầu và chân, tay thẳng ngang, không cầm đồ, không chữ. Sai thì tạo lại ảnh; sửa ở bước này rẻ hơn sửa model.
3. **Meshy, Image to 3D:** tải ảnh lên, đặt thông số theo bảng dưới.
4. **Meshy, Rigging:** chỉ cho người, nhập đúng chiều cao trong bảng. Dùng sẵn clip đi bộ và chạy đi kèm.
5. **Blender:** kiểm tỉ lệ, đặt gốc ở giữa bàn chân, dọn lưới, xuất FBX.
6. **Unity:** thay vào đúng node giữ chỗ. Không xóa node cha, collider hay script tương tác.

| Loại | Số tam giác mục tiêu | Texture | Ghi chú |
|---|---|---|---|
| Nhân vật chính | 8.000 | 2K | Có rig |
| Idol, người qua đường | 4.000–5.000 | 1K | Có rig, dùng chung clip |
| Xe | 5.000 | 1K | Bánh, bàn đạp tách riêng trong Blender để quay được |
| Đồ vật lớn | 1.500–3.000 | 1K | Không rig |
| Đồ vật nhỏ | 300–1.000 | 512 | Không rig |

**Thông số Meshy:** kiểu `smart-topology` (nhận 100–15.000 tam giác), bật texture, xuất GLB và FBX. Tên nút trên web có thể khác đôi chút. Nếu agent chạy bằng Meshy CLI thì xem giá trước khi tạo và chờ Dev đồng ý số credit.

**Đặt tên file:** ảnh `char_<ten>_tpose.png` hoặc `prop_<ten>_ref.png`; model `CHR_<Ten>.fbx`, `PROP_<Ten>.fbx`, `VEH_<Ten>.fbx`. Bản thô để trong `Quarantine_Raw/`, chỉ bản đã dọn mới vào `Assets/`.

**Luật chung**
- Không để AI vẽ chữ Việt lên model. Biển hiệu, tờ rơi, sổ nợ dùng texture trong `Assets/Art/Textures2004/`.
- Không dùng tên người thật, idol thật hay thương hiệu thật trong prompt.
- Đồ cầm tay (quạt nan, muôi, máy ảnh, chùm chìa khóa) làm thành đồ vật riêng rồi gắn vào tay.

**Thứ tự nên làm:** Bà Ba (thử quy trình) → Bà Sáu, Cô Tư → xe đạp → xích lô → đồ phòng 404 → Tuấn, Linh, Hải → idol → người qua đường và chó → Tí, Chú Tám và đồ Hồi 3–4.

## 2. Nhân vật đã có ảnh T-pose

Bỏ qua Google Flow. Tải ảnh thẳng lên Meshy. Prompt dưới đây dán vào ô **texture prompt** nếu màu ra sai.

| Nhân vật | Ảnh | Cao (m) | Thay vào |
|---|---|---|---|
| Bà Ba | `char_baba_tpose.png` | 1,50 | `NPC_BaBa_TraDa / Visual_BaBa` |
| Bà Sáu | `char_basau_tpose.png` | 1,54 | `NPC_BaSau / Visual_BaSau` |
| Cô Tư | `char_cotu_tpose.png` | 1,56 | `NPC_CoTu_QuanCom / Visual_CoTu` |
| Tuấn | `char_tuan_tpose.png` | 1,68 | node của Tuấn trong cảnh cãi nhau |
| Linh | `char_linh_tpose.png` | 1,57 | node của Linh trong cảnh cãi nhau |
| Hải | `char_hai_tpose.png` | 1,70 | node của Hải trong cảnh cãi nhau |

**Bà Ba, texture prompt**

```text
Elderly Vietnamese tea seller, silver hair in a low bun, cream button-front blouse with pale blue trim and sleeves, rolled dark brown trousers, dark rubber sandals, warm wrinkled skin, hand-painted flat shading, muted colors, no text.
```

**Bà Sáu, texture prompt**

```text
Middle-aged Vietnamese landlady, short permed black hair, burgundy floral pajama set with ochre flowers, cream honeycomb plastic slippers, small key ring at the hip, hand-painted flat shading, muted colors, no text.
```

**Cô Tư, texture prompt**

```text
Vietnamese food stall owner, black hair in a low ponytail, sage green short-sleeve shirt, faded red apron, navy trousers, blue slippers, hand-painted flat shading, muted colors, no text.
```

**Tuấn, texture prompt**

```text
Vietnamese student, messy short black hair, navy and cream striped t-shirt, light blue loose jeans, navy sandals, hand-painted flat shading, muted colors, no text.
```

**Linh, texture prompt**

```text
Vietnamese female student, shoulder-length black hair with a small red hair clip, pale yellow short-sleeve shirt, blue jeans, white sandals, hand-painted flat shading, muted colors, no text.
```

**Hải, texture prompt**

```text
Vietnamese young man, spiky short black hair, olive light jacket over a white t-shirt, charcoal jeans, off-white canvas sneakers, hand-painted flat shading, muted colors, no text.
```

## 3. Nhân vật cần tạo ảnh mới

Dán prompt vào Google Flow (tạo ảnh). Ảnh đạt thì đưa sang Meshy như mục 2.

| Nhân vật | Tên ảnh | Cao (m) | Dùng cho |
|---|---|---|---|
| Tí (Tiến) | `char_ti_tpose.png` | 1,66 | Hồi 3–4, 8.000 tam giác |
| Chú Tám | `char_chutam_tpose.png` | 1,63 | Hồi 3–4, 8.000 tam giác |
| Anh Cả Đạo Lý | `char_anhca_tpose.png` | 1,72 | `NPC_ThayHuan`, 5.000 tam giác |
| Đàn Em | `char_danem_tpose.png` | 1,64 | `NPC_TruongCon`, 5.000 tam giác |
| Chiến Thần Review | `char_reviewer_tpose.png` | 1,69 | `NPC_IdolTopTop`, 5.000 tam giác |
| Chủ Tịch Đa Cấp | `char_chutich_tpose.png` | 1,68 | `NPC_ChuTichAo`, 5.000 tam giác |
| Anh Phòng 402 | `char_402_tpose.png` | 1,70 | `NPC_PhapSuWibu`, 5.000 tam giác |
| Công tử xe ga | `char_congtu_tpose.png` | 1,74 | `MeshySlot_RichKidRider`, 4.000 tam giác |
| Sinh viên nam | `char_svnam_tpose.png` | 1,67 | Các `MeshySlot_Student*`, `MeshySlot_Cyclist`, 4.000 tam giác |
| Sinh viên nữ | `char_svnu_tpose.png` | 1,57 | `MeshySlot_PillionStudentSideways`, `MeshySlot_StudentSinger_*`, 4.000 tam giác |
| Bác xích lô | `char_xichlo_tpose.png` | 1,62 | `MeshySlot_CycloDriver`, 4.000 tam giác |
| Cô đi chợ | `char_dicho_tpose.png` | 1,53 | `Citizen_CoDiCho_1`, 4.000 tam giác |
| Bé trai | `char_betrai_tpose.png` | 1,25 | Các `MeshySlot_Kid*`, 3.000 tam giác |
| Bé gái | `char_begai_tpose.png` | 1,22 | Các `MeshySlot_Kid*`, 3.000 tam giác |

### Tí (Tiến)

```text
A skinny 19-year-old Vietnamese male student, tired eyes with dark circles, messy overgrown black hair, faded washed-out grey-blue t-shirt slightly too big, worn khaki trousers, cheap plastic sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Chú Tám

```text
A friendly 55-year-old Vietnamese pawnshop owner, round belly, thinning grey hair combed back, reading glasses low on the nose, white ribbed tank top, loose brown trousers with a leather belt, brown plastic sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Anh Cả Đạo Lý

```text
A comical small-time Vietnamese street tough in his thirties, stocky build, round friendly face, side-parted black hair, loud hibiscus-pattern short-sleeve shirt half unbuttoned over a white undershirt, oversized plastic gold-colored necklace, white trousers, pointed brown shoes, trying hard to look important. No tattoos. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Đàn Em

```text
A skinny comical Vietnamese sidekick in his early twenties, big ears, bowl-cut black hair, oversized plain black shirt with rolled sleeves, baggy grey trousers, mismatched flip-flops, eager expression. No tattoos. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Chiến Thần Review

```text
A smug Vietnamese internet forum critic in his mid twenties, frosted spiky hair, thin rectangular glasses, beige utility vest with many pockets over an orange polo shirt, cargo trousers, sneakers, empty camera strap around the neck. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Chủ Tịch Đa Cấp

```text
A young Vietnamese student pretending to be a company chairman, navy suit jacket three sizes too big with long sleeves, crooked red tie, slicked-back shiny hair, wide salesman smile, suit trousers pooling over worn plastic sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Anh Phòng 402

```text
A sleep-deprived Vietnamese exam student in his early twenties, wild uncombed hair, round glasses, strip of plain cloth tied around the forehead, faded green tank top, striped pajama shorts, bare feet. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Công tử xe ga

```text
A showy rich young Vietnamese man in 2004, gelled spiky hair with light brown highlights, oversized tinted sunglasses, tight white shirt with a raised collar, bootcut jeans, shiny pointed shoes, silver wristwatch. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Sinh viên nam

```text
An ordinary Vietnamese male student aged 20, neat short black hair, plain white short-sleeve shirt, dark blue trousers, simple sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Sinh viên nữ

```text
An ordinary Vietnamese female student aged 20, black hair in a ponytail, light pink modest short-sleeve blouse, dark loose trousers, simple sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Bác xích lô

```text
A lean sun-tanned Vietnamese cyclo driver aged 50, short greying hair, faded olive long-sleeve work shirt, rolled-up brown trousers, rubber sandals, small checked scarf around the neck. No hat. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Cô đi chợ

```text
A Vietnamese market woman aged 45, black hair tied back, brown simple blouse, black silk-like loose trousers, plastic sandals. No hat, no basket. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Bé trai

```text
A cheerful Vietnamese boy aged 9, short bowl-cut black hair, loose yellow t-shirt, knee-length blue shorts, plastic sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Bé gái

```text
A cheerful Vietnamese girl aged 9, black hair in two short pigtails, white t-shirt with a plain collar, knee-length red shorts, plastic sandals. Semi-realistic stylized low-poly game character, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam summer 2004. Full body, front view, strict T-pose, arms straight out horizontally, palms down, fingers slightly apart, feet shoulder-width apart, neutral expression, eye-level orthographic camera. Entire figure visible and centered, square 1:1, pure white background, even lighting, no cast shadow. Empty hands, no held props, no text, no logo, no watermark. Original fictional person, not resembling any real person or celebrity.
```

### Ba nét mặt của Tí

Dùng ảnh `char_ti_tpose.png` đã duyệt làm ảnh tham chiếu. Tạo 3 ảnh, thay lần lượt phần trong ngoặc vuông: `frightened, wide eyes, lips pressed` · `crying quietly, wet eyes, trying to hold it in` · `relieved smile through tears`.

```text
Use the exact same character from the reference image. Front-facing head close-up, same hair, same skin tone, same painted style. Expression: [frightened, wide eyes, lips pressed]. Pure white background, even lighting, no text.
```

## 4. Chó cỏ

Thay `Dog_VangBaBa`, `Dog_MucCoTu`, `Dog_CunXomTro` bằng một lưới, ba màu lông. Cao đến vai 0,42m, 3.000 tam giác. Rigging của Meshy dành cho dáng người, nên xương chó làm trong Blender. Dùng **Image to 3D** từ ảnh này:

```text
A medium-sized Vietnamese village dog, short golden-brown coat, upright ears, curled tail, lean body, friendly face, standing straight on four separated legs, strict side view, mouth closed, no collar. Semi-realistic stylized low-poly game animal, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, side view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

## 5. Xe

Nan hoa và khung mảnh dễ bị Meshy làm dính cục. Nếu ra xấu sau 2 lần, dựng tay bằng Blender, không tạo lại mãi.

| Đồ | Tên ảnh | Kích thước (m) | Tam giác | Dùng cho |
|---|---|---|---|---|
| Xe đạp Hòa Bình | `prop_xedap_ref.png` | dài 1,80 | 5.000 | `MeshySlot_Bicycle2004`, `MeshySlot_ParkedBike_*` |
| Xe đạp mini | `prop_xemini_ref.png` | dài 1,55 | 5.000 | Xe sinh viên đèo bạn |
| Xích lô Hà Nội | `prop_xichlo_ref.png` | dài 2,40 | 6.000 | `MeshySlot_HanoiCyclo2004`, `MeshySlot_ParkedHanoiCyclo` |
| Xe tay ga trắng | `prop_xega_ref.png` | dài 2,00 | 5.000 | `MeshySlot_RichKidScooter2004` |
| Xe khách | `prop_xekhach_ref.png` | dài 7,50 | 5.000 | `Vehicle_Bus2004_East` |

**Xe đạp Hòa Bình**

```text
An old Vietnamese men's bicycle, straight top tube, dark green chipped paint, chrome handlebar, rear metal luggage rack, bell, full mudguards. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, strict side view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Xe đạp mini**

```text
A small used city bicycle with a low step-through frame, faded red paint, front wire basket, rear luggage rack. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, strict side view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Xích lô Hà Nội**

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

## 6. Đồ vật demo

| Đồ | Tên ảnh | Kích thước (m) | Tam giác | Dùng cho |
|---|---|---|---|---|
| Quán trà Bà Ba | `prop_quantra_ref.png` | bàn dài 0,90 | 2.500 | Quán Bà Ba |
| Ghế nhựa đỏ | `prop_ghenhua_ref.png` | cao 0,28 | 400 | Quán trà, quán cơm |
| Tủ kính quán cơm | `prop_tukinh_ref.png` | rộng 1,20 | 2.500 | Quán Cô Tư |
| Bốt điện thoại | `prop_bot_ref.png` | cao 2,20 | 2.500 | Bốt V-NÉT |
| Quạt con cóc | `prop_quat_ref.png` | cao 0,28 | 1.500 | Phòng 404 |
| Phích nước | `prop_phich_ref.png` | cao 0,38 | 800 | Sân xóm trọ |
| Bếp lò xo | `prop_beploxo_ref.png` | rộng 0,24 | 700 | Phòng 404 |
| Lọ muối vừng | `prop_muoivung_ref.png` | cao 0,14 | 500 | Đêm đầu tiên |
| Balo | `prop_balo_ref.png` | cao 0,45 | 1.200 | Đồ của Tùng |
| Giường và bàn | `prop_giuongban_ref.png` | giường dài 1,90 | 1.500 | Phòng 404, tách hai vật trong Blender |
| Đài cassette | `prop_cassette_ref.png` | rộng 0,42 | 1.200 | Phòng 403, đồ của Tí |
| Bếp than tổ ong | `prop_beptoong_ref.png` | cao 0,35 | 800 | Sân xóm trọ |
| Máy tính CRT | `prop_crt_ref.png` | rộng 0,60 | 1.500 | `MeshySlot_CrtPcStation_*` |
| Đàn guitar | `prop_guitar_ref.png` | dài 1,00 | 1.200 | `MeshySlot_AcousticGuitar` |
| Rác phòng 404 | `prop_rac404_ref.png` | mỗi món dưới 0,25 | mỗi món 300 | Phòng 404, tách từng món trong Blender |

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

## 7. Đồ vật Hồi 3–4 (v0.2)

| Đồ | Tên ảnh | Kích thước (m) | Tam giác | Dùng cho |
|---|---|---|---|---|
| Ghế băng và bàn lò | `prop_ghebang_ref.png` | dài 2,40 | 1.000 | Lò Thầy Chín |
| Loa sắt | `prop_loa_ref.png` | dài 0,45 | 700 | Lò Thầy Chín |
| Quạt trần | `prop_quattran_ref.png` | rộng 1,20 | 900 | Lò Thầy Chín |
| Quầy cầm đồ | `prop_camdo_ref.png` | rộng 1,60 | 2.500 | Tiệm Chú Tám |
| Cầu dao | `prop_caudao_ref.png` | cao 0,30 | 600 | Sân xóm trọ |
| Mâm cơm | `prop_mamcom_ref.png` | rộng 0,55 | 2.000 | Kết 1 |
| Tháp vỏ mì | `prop_thapmi_ref.png` | cao 0,60 | 800 | Kết 2, chỉ cần một gói rồi xếp bằng script |

**Ghế băng và bàn lò**

```text
A long worn wooden school bench with a matching narrow desk, carved scratches and ink stains. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Loa sắt**

```text
An old grey metal horn loudspeaker on a wall bracket, rust streaks. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Quạt trần**

```text
An old three-blade ceiling fan, cream metal, dusty, long rod. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Quầy cầm đồ**

```text
A small pawnshop counter with a glass top, wristwatches and calculators inside, wooden abacus on top, shelf behind with radios and electric fans. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Cầu dao**

```text
An old porcelain knife-switch electric breaker on a wooden board, two exposed fuses, tangled wires. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Mâm cơm**

```text
A round aluminium tray with fried tofu, a bowl of water spinach soup, rice bowls, chopsticks and a small teapot. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

**Tháp vỏ mì**

```text
A single flattened empty instant-noodle packet, plain red and yellow pattern with two simple shrimp drawings. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

## 8. Nhà cửa: không dùng Meshy

Tường, cổng, phòng, dãy trọ làm bằng khối ghép trong Blender, vì cần thẳng, khớp nhau và đúng lối đi. Bộ 6 khối khu tập thể đã có sẵn (chuồng cọp, cầu thang, mái tôn, cửa chớp, gạch thông gió, bếp than).

Cần thêm: vách phòng cấp 4, mái fibro, cửa gỗ, cửa sổ song sắt, cổng xóm trọ, nhà ống 2–3 tầng, cột điện và búi dây, mái hiên bạt.

## 9. Google Flow: ảnh định hướng cảnh

Dùng để chốt màu và ánh sáng trước khi làm chi tiết. Tỉ lệ 16:9. **Chụp ảnh map tạm cùng góc rồi gắn làm ảnh tham chiếu bố cục**, như vậy ảnh ra khớp với map thật.

**Phố ngoài ngõ**

```text
A wide sunny Hanoi street at 3:30 pm, bicycles and cyclos, narrow tube houses, the dark mouth of a small alley between two houses, harsh white sunlight and dust. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Đầu ngõ**

```text
The entrance of a Hanoi alley beside an old collective housing block, an iced-tea stall under a big almond tree, red plastic stools, tangled wires and awnings covering most of the sky, strips of sunlight on the ground. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Cuối ngõ**

```text
A narrowing alley about four meters wide, upper floors leaning over both sides, laundry lines overhead, dark side passages blocked by bicycles and water jars, a red gate at the end. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Sân xóm trọ**

```text
A cramped courtyard, a low row of single-story rented rooms with fibro-cement roofs squeezed under a three-story old apartment block with caged balconies, shared water tank, clothesline, coal stove smoke, golden light at 5:30 pm. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Phòng 404**

```text
A tiny rented room about three and a half by four and a half meters, low ceiling, narrow plank bed, small desk, messy trash, one small window facing a brick wall an arm's length away, a single weak bulb. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Đêm đầu tiên**

```text
The same tiny room at night, a small green desk fan, a bowl of instant noodles steaming, an open glass jar on the desk, faint warm light leaking through the wall from next door. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Lò luyện thi**

```text
A long corrugated-metal exam-cram hall at dawn, rows of packed wooden benches, three ceiling fans, a blackboard, a metal loudspeaker, hot hazy air. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

**Bốt điện thoại Chủ nhật**

```text
A blue public phone booth at dusk at the mouth of an alley, one lit bulb inside, fogged scratched panels, a young man seen from behind inside, another waiting outside in shadow. Stylized semi-realistic low-poly game environment, hand-painted textures, muted warm palette, Hanoi summer 2004, first-person eye level, 16:9. Keep the layout of the reference image. No readable text, no logos, no modern phones or cars.
```

## 10. Google Flow: video

### 10.1. Cho 7 tranh mở màn cử động nhẹ (tùy chọn)

Dùng ảnh trong `Assets/Art/Opening/` làm **khung đầu** (start frame). Giữ máy quay gần như đứng yên để chữ và thoại trong game vẫn đọc được.

**`opening_01_home_lamp.png`**

```text
The bulb flickers gently, moths circle it, the letter paper trembles slightly in the man's hands. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

**`opening_02_kitchen_jar.png`**

```text
The woman slowly twists the jar lid tight, pauses for a moment, the oil lamp flame wavers, faint kitchen smoke drifts. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

**`opening_03_mydinh_bus.png`**

```text
Heat haze shimmers, dust drifts across the ground, clothes move in a light breeze. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

**`opening_04_storm_speaker.png`**

```text
Dark storm clouds roll slowly closer, the wires sway, the loudspeaker vibrates slightly, the person in the conical hat stays still and looks up. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

**`opening_05_money_note.png`**

```text
The older hands press the folded money and the paper into the younger hands, hold on for a moment, then let go. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

**`opening_06_sunday_promise.png`**

```text
The father gives the student's shoulder one light pat, the student lowers his eyes, the crowd moves softly in the background. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

**`opening_07_xeom_circle.png`**

```text
The motorbike taxi rolls slowly past in a curve, the father on the back waves awkwardly, the student only turns his head to follow. Keep the original drawing style, characters and composition unchanged. Very subtle motion, locked camera, no new people or objects, no dialogue, no text, no music.
```

### 10.2. Trailer ngắn (làm sau cùng)

Dùng ảnh cảnh ở mục 9 làm khung đầu. Mỗi đoạn khoảng 8 giây. Chữ tiếng Việt chèn sau bằng phần mềm dựng.

**Đi vào ngõ**

```text
Slow first-person walk from the bright street into the alley. The walls close in and the sky narrows to a thin strip. Ambient cicadas, bicycle bells, distant radio static. Stylized semi-realistic low-poly look matching the first frame, warm muted palette, steady camera, no dialogue, no readable text.
```

**Cửa sổ nhìn ra hồ**

```text
The camera moves slowly toward the small curtained window of a tiny rented room. A hand pulls the curtain aside, revealing a brick wall. Ambient fan rattle, then silence. Stylized semi-realistic low-poly look matching the first frame, warm muted palette, steady camera, no dialogue, no readable text.
```

**Sáu mươi giây**

```text
Slow push-in on a glowing blue phone booth at dusk, a young man inside lifts the receiver and hesitates. Ambient evening insects, a dial tone. Stylized semi-realistic low-poly look matching the first frame, warm muted palette, steady camera, no dialogue, no readable text.
```

## 11. Kiểm trước khi đưa vào game

- [ ] Đúng chiều cao trong bảng, đứng sát đất, gốc ở giữa bàn chân.
- [ ] Số tam giác không vượt mục tiêu quá 20%.
- [ ] Không dính ngón tay, không thủng lưới, mặt không méo khi nhìn gần.
- [ ] Đi bộ không trượt chân, tay không xuyên người.
- [ ] Không có chữ, logo, hay gương mặt giống người nổi tiếng.
- [ ] Đặt vào map vẫn bấm E được, không chắn lối đi và cửa 404.
- [ ] Ghi nguồn, ngày tạo và số credit vào `PROGRESS.md`. Kiểm giấy phép của gói Meshy và Flow đang dùng trước khi phát hành.
