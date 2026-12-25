# PROMPT TẠO TÀI NGUYÊN BẰNG AI — Sĩ Tử 8X

Hướng dẫn bằng tiếng Việt, prompt bằng tiếng Anh. Mỗi khung là một prompt đầy đủ, chép nguyên khung.

| Phần | Số lượng | Công cụ | Cần không |
|---|---|---|---|
| A. Ảnh 2D còn thiếu | 8 | Google Flow, Gemini | **Cần**, làm trước |
| B. Model 3D | 48 | Meshy (cần gói Pro để tải file) | **Cần** |
| C. Giọng đọc | 6 giọng, 50 câu | Công cụ đọc tiếng Việt, hoặc người thật | Nên có |
| D. Âm thanh | 27 tiếng | Công cụ tạo hiệu ứng âm thanh | Tùy chọn, game đã có đủ |

**VFX không cần file nào**, game dựng bằng code. Ảnh chữ và 7 tranh mở màn đã xong.

Prompt ở phần C và D là mới viết, chưa chạy thử. Trước khi phát hành, kiểm giấy phép của từng công cụ có cho dùng trong game không.

---

## A. Ảnh 2D còn thiếu (8 ảnh)

Mỗi ảnh vuông 1:1, nền trắng. Gắn kèm một ảnh trong `Quarantine_Raw/Refs/T30_Characters/` làm ảnh mẫu phong cách. Ảnh ra có chữ, logo hoặc bị cắt mất góc thì tạo lại.

### A1. Tí cười nhẹ nhõm

Gắn `char_ti_tpose.png` làm ảnh mẫu. Lưu `Quarantine_Raw/Refs/T30_Characters_Batch2/char_ti_expr_relieved.png`

```text
Use the exact same character from the reference image. Front-facing head close-up, same hair, same skin tone, same painted style. Expression: relieved smile through tears. Pure white background, even lighting, no text. Square 1:1.
```

Bảy ảnh dưới đây lưu vào `Quarantine_Raw/Refs/T31_Props_Act34/`.

### A2. Ghế băng và bàn lò

Lưu `prop_ghebang_ref.png`

```text
A long worn wooden school bench with a matching narrow desk, carved scratches and ink stains. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### A3. Loa sắt

Lưu `prop_loa_ref.png`

```text
An old grey metal horn loudspeaker on a wall bracket, rust streaks. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### A4. Quạt trần

Lưu `prop_quattran_ref.png`

```text
An old three-blade ceiling fan, cream metal, dusty, long rod. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### A5. Quầy cầm đồ

Lưu `prop_camdo_ref.png`

```text
A small pawnshop counter with a glass top, wristwatches and calculators inside, wooden abacus on top, shelf behind with radios and electric fans. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### A6. Cầu dao

Lưu `prop_caudao_ref.png`

```text
An old porcelain knife-switch electric breaker on a wooden board, two exposed fuses, tangled wires. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### A7. Mâm cơm

Lưu `prop_mamcom_ref.png`

```text
A round aluminium tray with fried tofu, a bowl of water spinach soup, rice bowls, chopsticks and a small teapot. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

### A8. Tháp vỏ mì

Lưu `prop_thapmi_ref.png`

```text
A single flattened empty instant-noodle packet, plain red and yellow pattern with two simple shrimp drawings. Semi-realistic stylized low-poly game prop, hand-painted flat shading, thin clean dark outline, muted warm palette, Hanoi Vietnam 2004, lightly worn. Single object, three-quarter front view, entire object visible and centered, square 1:1, pure white background, even lighting, no cast shadow, no people, no text, no logo, no brand marks.
```

---

## B. Model 3D (48 model)

**Cách làm**
1. Trong Meshy chọn **Image to 3D**, tải đúng ảnh ghi ở từng mục. Ảnh giữ dáng tốt hơn nhiều so với chỉ dùng chữ.
2. Dán prompt vào ô **texture prompt**. Nếu không có ảnh thì dùng chính prompt đó cho **Text to 3D**.
3. Bật texture. Nhân vật tối đa 6.000 tam giác, đồ vật tối đa 1.800, xe khoảng 5.000. Đây là mức đề xuất, bạn chưa chốt.
4. Người thì chạy thêm Rigging, nhập đúng chiều cao. Xuất **GLB hoặc FBX**, bỏ vào `Quarantine_Raw/`.
5. **Làm Bà Ba trước.** Đẹp rồi mới làm hàng loạt, để khỏi phí credit.

### Đợt 1: 6 người chính

**B1. Bà Ba** · ảnh `char_baba_tpose.png` · cao 1,50 m

```text
Elderly Vietnamese tea seller, silver hair in a low bun, cream button-front blouse with pale blue trim and sleeves, rolled dark brown trousers, dark rubber sandals, warm wrinkled skin, hand-painted flat shading, muted colors, no text.
```

**B2. Bà Sáu** · ảnh `char_basau_tpose.png` · cao 1,54 m

```text
Middle-aged Vietnamese landlady, short permed black hair, burgundy floral pajama set with ochre flowers, cream honeycomb plastic slippers, small key ring at the hip, hand-painted flat shading, muted colors, no text.
```

**B3. Cô Tư** · ảnh `char_cotu_tpose.png` · cao 1,56 m

```text
Vietnamese food stall owner, black hair in a low ponytail, sage green short-sleeve shirt, faded red apron, navy trousers, blue slippers, hand-painted flat shading, muted colors, no text.
```

**B4. Tuấn** · ảnh `char_tuan_tpose.png` · cao 1,68 m

```text
Vietnamese student, messy short black hair, navy and cream striped t-shirt, light blue loose jeans, navy sandals, hand-painted flat shading, muted colors, no text.
```

**B5. Linh** · ảnh `char_linh_tpose.png` · cao 1,57 m

```text
Vietnamese female student, shoulder-length black hair with a small red hair clip, pale yellow short-sleeve shirt, blue jeans, white sandals, hand-painted flat shading, muted colors, no text.
```

**B6. Hải** · ảnh `char_hai_tpose.png` · cao 1,70 m

```text
Vietnamese young man, spiky short black hair, olive light jacket over a white t-shirt, charcoal jeans, off-white canvas sneakers, hand-painted flat shading, muted colors, no text.
```

### Đợt 2: 21 xe, chó và đồ vật

**B7. Xe đạp Hòa Bình** · ảnh `prop_xedap_ref.png` · dài 1,80 m

```text
An old Vietnamese men's bicycle, straight top tube, dark green chipped paint, chrome handlebar, rear metal luggage rack, bell, full mudguards. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B8. Xe đạp mini** · ảnh `prop_xemini_ref.png` · dài 1,55 m

```text
A small used city bicycle with a low step-through frame, faded red paint, front wire basket, rear luggage rack. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B9. Xích lô** · ảnh `prop_xichlo_ref.png` · dài 2,40 m

```text
A Hanoi cyclo rickshaw, wide passenger seat in front between two wheels, one rear wheel under the driver saddle, dark green metal frame, red cushioned seat, folding cream canvas hood. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B10. Xe tay ga trắng** · ảnh `prop_xega_ref.png` · dài 2,00 m

```text
A large early-2000s luxury scooter, generic original design, pearl white body, rounded front fairing, chrome trim, long black seat, two mirrors. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B11. Xe khách** · ảnh `prop_xekhach_ref.png` · dài 7,50 m

```text
A dusty early-2000s Vietnamese intercity minibus, white body with a blue stripe, roof luggage rack with tied bags, blank destination board. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B12. Chó cỏ** · ảnh `prop_choco_ref.png` · cao tới vai 0,42 m, không rig trong Meshy

```text
A medium-sized Vietnamese village dog, short golden-brown coat, upright ears, curled tail, lean body, friendly face, standing straight on four separated legs, strict side view, mouth closed, no collar. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B13. Quán trà Bà Ba** · ảnh `prop_quantra_ref.png` · bàn dài 0,90 m

```text
A small Vietnamese sidewalk iced-tea stall set: low wooden table, glass candy jars, upside-down tea glasses on a tray, an insulated tea pot in a woven basket, plate of sunflower seeds. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B14. Ghế nhựa đỏ** · ảnh `prop_ghenhua_ref.png` · cao 0,28 m

```text
A low square red plastic stool with a hole in the seat, sun-faded. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B15. Tủ kính quán cơm** · ảnh `prop_tukinh_ref.png` · rộng 1,20 m

```text
A Vietnamese street food glass display cabinet on a wheeled metal frame, trays of fried tofu, stir-fried pork and boiled greens inside. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B16. Bốt điện thoại** · ảnh `prop_bot_ref.png` · cao 2,20 m

```text
A 2004 public card telephone booth, blue metal and scratched clear panels, wall phone with keypad and card slot inside, blank sign panel on top. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B17. Quạt con cóc** · ảnh `prop_quat_ref.png` · cao 0,28 m

```text
A tiny old squat desk fan, rounded pale green metal base, three blades behind a wire guard, rust spots. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B18. Phích nước** · ảnh `prop_phich_ref.png` · cao 0,38 m

```text
A Vietnamese vacuum flask with a red floral metal body, aluminium cap and handle, dented. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B19. Bếp lò xo** · ảnh `prop_beploxo_ref.png` · rộng 0,24 m

```text
A cheap electric hot plate with an exposed spiral heating coil on a ceramic disc, thin metal legs, frayed cord. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B20. Lọ muối vừng** · ảnh `prop_muoivung_ref.png` · cao 0,14 m

```text
A reused glass jar filled with sesame and peanut salt, faded red screw-on metal lid. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B21. Balo** · ảnh `prop_balo_ref.png` · cao 0,45 m

```text
A worn olive canvas student backpack, two front pockets with buckles, slightly overstuffed. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B22. Giường và bàn** · ảnh `prop_giuongban_ref.png` · giường dài 1,90 m

```text
A narrow wooden plank bed with a thin reed mat, next to a small scratched wooden study desk. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B23. Đài cassette** · ảnh `prop_cassette_ref.png` · rộng 0,42 m

```text
A silver portable cassette radio with two round speakers, antenna, worn buttons. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B24. Bếp than tổ ong** · ảnh `prop_beptoong_ref.png` · cao 0,35 m

```text
A Vietnamese honeycomb briquette charcoal stove, rusty metal cylinder with a blackened aluminium kettle on top. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B25. Máy tính CRT** · ảnh `prop_crt_ref.png` · rộng 0,60 m

```text
A 2004 internet cafe computer station, bulky beige CRT monitor with a dark screen, beige keyboard, mouse and tower case on a narrow plywood desk. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B26. Đàn guitar** · ảnh `prop_guitar_ref.png` · dài 1,00 m

```text
A cheap worn acoustic guitar, honey-colored wood, scratches near the sound hole. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B27. Rác phòng 404** · ảnh `prop_rac404_ref.png` · mỗi món dưới 0,25 m

```text
A neat spread of separate messy dorm-room items with gaps between them: empty instant-noodle packets, dirty bowl with chopsticks, balled-up socks, moldy paper stack, plastic water bottle. Hand-painted flat shading, muted warm colors, no text, no logo.
```

### Đợt 3: 14 nhân vật phụ

Nên làm Tí và Chú Tám trước.

**B28. Tí (Tiến)** · ảnh `char_ti_tpose.png` · cao 1,66 m

```text
A skinny 19-year-old Vietnamese male student, tired eyes with dark circles, messy overgrown black hair, faded washed-out grey-blue t-shirt slightly too big, worn khaki trousers, cheap plastic sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B29. Chú Tám** · ảnh `char_chutam_tpose.png` · cao 1,63 m

```text
A friendly 55-year-old Vietnamese pawnshop owner, round belly, thinning grey hair combed back, reading glasses low on the nose, white ribbed tank top, loose brown trousers with a leather belt, brown plastic sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B30. Anh Cả Đạo Lý** · ảnh `char_anhca_tpose.png` · cao 1,72 m

```text
A comical small-time Vietnamese street tough in his thirties, stocky build, round friendly face, side-parted black hair, loud hibiscus-pattern short-sleeve shirt half unbuttoned over a white undershirt, oversized plastic gold-colored necklace, white trousers, pointed brown shoes, trying hard to look important. No tattoos. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B31. Đàn Em** · ảnh `char_danem_tpose.png` · cao 1,64 m

```text
A skinny comical Vietnamese sidekick in his early twenties, big ears, bowl-cut black hair, oversized plain black shirt with rolled sleeves, baggy grey trousers, mismatched flip-flops, eager expression. No tattoos. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B32. Chiến Thần Review** · ảnh `char_reviewer_tpose.png` · cao 1,69 m

```text
A smug Vietnamese internet forum critic in his mid twenties, frosted spiky hair, thin rectangular glasses, beige utility vest with many pockets over an orange polo shirt, cargo trousers, sneakers, empty camera strap around the neck. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B33. Chủ Tịch Đa Cấp** · ảnh `char_chutich_tpose.png` · cao 1,68 m

```text
A young Vietnamese student pretending to be a company chairman, navy suit jacket three sizes too big with long sleeves, crooked red tie, slicked-back shiny hair, wide salesman smile, suit trousers pooling over worn plastic sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B34. Anh Phòng 402** · ảnh `char_402_tpose.png` · cao 1,70 m

```text
A sleep-deprived Vietnamese exam student in his early twenties, wild uncombed hair, round glasses, strip of plain cloth tied around the forehead, faded green tank top, striped pajama shorts, bare feet. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B35. Công tử xe ga** · ảnh `char_congtu_tpose.png` · cao 1,74 m

```text
A showy rich young Vietnamese man in 2004, gelled spiky hair with light brown highlights, oversized tinted sunglasses, tight white shirt with a raised collar, bootcut jeans, shiny pointed shoes, silver wristwatch. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B36. Sinh viên nam** · ảnh `char_svnam_tpose.png` · cao 1,67 m

```text
An ordinary Vietnamese male student aged 20, neat short black hair, plain white short-sleeve shirt, dark blue trousers, simple sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B37. Sinh viên nữ** · ảnh `char_svnu_tpose.png` · cao 1,57 m

```text
An ordinary Vietnamese female student aged 20, black hair in a ponytail, light pink modest short-sleeve blouse, dark loose trousers, simple sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B38. Bác xích lô** · ảnh `char_xichlo_tpose.png` · cao 1,62 m

```text
A lean sun-tanned Vietnamese cyclo driver aged 50, short greying hair, faded olive long-sleeve work shirt, rolled-up brown trousers, rubber sandals, small checked scarf around the neck. No hat. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B39. Cô đi chợ** · ảnh `char_dicho_tpose.png` · cao 1,53 m

```text
A Vietnamese market woman aged 45, black hair tied back, brown simple blouse, black silk-like loose trousers, plastic sandals. No hat, no basket. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B40. Bé trai** · ảnh `char_betrai_tpose.png` · cao 1,25 m

```text
A cheerful Vietnamese boy aged 9, short bowl-cut black hair, loose yellow t-shirt, knee-length blue shorts, plastic sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B41. Bé gái** · ảnh `char_begai_tpose.png` · cao 1,22 m

```text
A cheerful Vietnamese girl aged 9, black hair in two short pigtails, white t-shirt with a plain collar, knee-length red shorts, plastic sandals. Full body, T-pose, empty hands. Hand-painted flat shading, muted warm colors, no text, no logo.
```

### Đợt 4: 7 đồ vật Hồi 3–4

Cần xong ảnh ở phần A trước.

**B42. Ghế băng và bàn lò** · ảnh `prop_ghebang_ref.png` · dài 2,40 m

```text
A long worn wooden school bench with a matching narrow desk, carved scratches and ink stains. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B43. Loa sắt** · ảnh `prop_loa_ref.png` · dài 0,45 m

```text
An old grey metal horn loudspeaker on a wall bracket, rust streaks. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B44. Quạt trần** · ảnh `prop_quattran_ref.png` · rộng 1,20 m

```text
An old three-blade ceiling fan, cream metal, dusty, long rod. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B45. Quầy cầm đồ** · ảnh `prop_camdo_ref.png` · rộng 1,60 m

```text
A small pawnshop counter with a glass top, wristwatches and calculators inside, wooden abacus on top, shelf behind with radios and electric fans. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B46. Cầu dao** · ảnh `prop_caudao_ref.png` · cao 0,30 m

```text
An old porcelain knife-switch electric breaker on a wooden board, two exposed fuses, tangled wires. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B47. Mâm cơm** · ảnh `prop_mamcom_ref.png` · rộng 0,55 m

```text
A round aluminium tray with fried tofu, a bowl of water spinach soup, rice bowls, chopsticks and a small teapot. Hand-painted flat shading, muted warm colors, no text, no logo.
```

**B48. Tháp vỏ mì** · ảnh `prop_thapmi_ref.png` · cao 0,60 m

```text
A single flattened empty instant-noodle packet, plain red and yellow pattern with two simple shrimp drawings. Hand-painted flat shading, muted warm colors, no text, no logo.
```

---

## C. Giọng đọc (6 giọng, 50 câu)

Câu cần đọc và tên file nằm ở `docs/CAN_BO_SUNG.md` mục 3. **Câu đọc giữ nguyên tiếng Việt**, prompt tiếng Anh dưới đây chỉ để tạo chất giọng. Chọn công cụ đọc được tiếng Việt giọng Bắc; nghe sai dấu thì nên nhờ người thật. Không nhái giọng người thật khi chưa được họ đồng ý.

Xuất WAV, bỏ vào `Assets/Resources/Voice/` đúng tên trong bảng.

**C1. Bố (ông Hùng)**

```text
A Vietnamese farmer in his late forties, Northern Vietnamese countryside accent. Low, dry, slightly hoarse voice. Speaks in short clipped sentences with pauses, stern on the surface, awkward when he cares, never sentimental. Natural acting, close microphone, no music, no background noise.
```

**C2. Mẹ**

```text
A Vietnamese countrywoman in her mid forties, Northern Vietnamese accent. Warm, soft, a little hurried, worried about food and health, sometimes drops to a near whisper so her husband will not hear. Natural acting, close microphone, no music, no background noise.
```

**C3. Ông Bảy**

```text
A Vietnamese village man in his fifties, Northern Vietnamese countryside accent. Loud, cheerful, boastful and proud of his son, big open laugh in the voice, turns suddenly quiet and slow when he hears the truth. Natural acting, close microphone, no music, no background noise.
```

**C4. Tùng**

```text
A Vietnamese male student aged 18, Northern Vietnamese accent with a slight countryside touch. Light, shy, polite, a little breathless. Inner-thought lines are quieter, dry and self-mocking. Natural acting, close microphone, no music, no background noise.
```

**C5. Bà Ba**

```text
A Vietnamese woman in her late sixties who sells iced tea on a Hanoi sidewalk, Northern Vietnamese accent. Raspy, slow, amused, teasing but kind, as if she has heard every story before. Natural acting, close microphone, no music, no background noise.
```

**C6. Loa bến xe**

```text
A Vietnamese female public announcer in 2004, Northern Vietnamese accent. Formal, flat, evenly paced weather bulletin reading, played through an old metal horn loudspeaker, thin and slightly distorted. No music.
```

Câu trong cuộc gọi Chủ nhật nên lọc cho rè như máy bàn: cắt dưới 300 Hz và trên 3.400 Hz.

---

## D. Âm thanh (27 tiếng, tùy chọn)

Game đã có đủ, đều do máy tổng hợp. Chỉ thay tiếng nào bạn nghe thấy dở. Đè file lên đúng tên trong `Assets/Resources/Audio/`, **giữ nguyên file `.meta`**, xuất WAV mono 44,1 kHz và giữ độ dài gần bằng bản cũ.

**D1. `amb_cicada.wav`** · 16,00 giây

```text
Seamless loop of loud summer cicadas in old city trees, hot still afternoon, no birds, no voices, no music.
```

**D2. `amb_city.wav`** · 20,00 giây

```text
Seamless loop of a distant Hanoi street in 2004, soft traffic hum, faint bicycle bells far away, no clear voices, no music.
```

**D3. `amb_night.wav`** · 16,00 giây

```text
Seamless loop of a quiet night in a narrow alley, crickets, soft air, very distant hum, no voices, no music.
```

**D4. `amb_rain.wav`** · 14,00 giây

```text
Seamless loop of heavy rain on a thin fibro-cement roof heard from inside a small room, steady, no thunder, no voices, no music.
```

**D5. `fan.wav`** · 6,00 giây

```text
Seamless loop of a tiny old electric desk fan, uneven motor hum with a light metallic rattle, close.
```

**D6. `neighbours.wav`** · 14,00 giây

```text
Seamless loop of muffled neighbours arguing behind a thin wall, words impossible to understand, no music.
```

**D7. `cassette.wav`** · 24,00 giây

```text
Seamless loop of a simple original gentle guitar melody from a cheap cassette radio next door, muffled, light tape hiss, no vocals, original composition.
```

**D8. `news.wav`** · 5,00 giây

```text
Seamless loop of a muffled evening TV news broadcast heard through a wall, calm announcer murmur, words impossible to understand, no recognizable theme music.
```

**D9. `step_1.wav`** · 0,16 giây

```text
One single soft sandal footstep on dusty concrete, dry, close.
```

**D10. `step_2.wav`** · 0,16 giây

```text
One single soft sandal footstep on dusty concrete, slightly heavier, dry, close.
```

**D11. `step_3.wav`** · 0,16 giây

```text
One single soft sandal footstep on dusty concrete with a tiny scuff, dry, close.
```

**D12. `step_4.wav`** · 0,16 giây

```text
One single soft sandal footstep on dusty concrete, light and short, dry, close.
```

**D13. `blip.wav`** · 0,05 giây

```text
One very short soft neutral click-like blip for game dialogue text, mellow, not electronic sounding.
```

**D14. `page.wav`** · 0,32 giây

```text
One quick paper notebook page turn, dry, close.
```

**D15. `coin.wav`** · 0,30 giây

```text
A few small coins dropped into a palm, short, close, no arcade tone.
```

**D16. `bell.wav`** · 0,90 giây

```text
One old bicycle bell ring, two quick dings, slightly distant.
```

**D17. `horn_scooter.wav`** · 0,60 giây

```text
Two short impatient beeps from an early-2000s scooter horn, street distance.
```

**D18. `horn_bus.wav`** · 0,85 giây

```text
One long deep horn blast from an old bus, street distance.
```

**D19. `thud.wav`** · 0,45 giây

```text
One soft body fall onto hard ground with cloth rustle, not painful sounding, no voice.
```

**D20. `calendar_tear.wav`** · 0,70 giây

```text
One sharp tear of a page from a thick paper wall calendar, close.
```

**D21. `loudspeaker.wav`** · 1,30 giây

```text
Harsh tinny buzz with crackle from an old metal horn loudspeaker, narrow and distorted, no voice.
```

**D22. `breaker_off.wav`** · 1,80 giây

```text
Old porcelain knife-switch breaker tripping, loud snap, electric hum dying away.
```

**D23. `breaker_on.wav`** · 1,60 giây

```text
Old porcelain knife-switch breaker pushed closed, solid clunk, electric hum returning.
```

**D24. `phone_ring.wav`** · 1,00 giây

```text
One single one-second ringback tone heard through a phone handset, plain steady 425 Hz tone, thin telephone quality.
```

**D25. `phone_cut.wav`** · 1,00 giây

```text
Two short busy beeps after a phone line is cut, plain 425 Hz tone, thin telephone quality.
```

**D26. `thunder.wav`** · 5,00 giây

```text
One distant rolling thunder, low and long, no sharp crack, no rain.
```

**D27. `radio_fixed.wav`** · 4,20 giây

```text
Radio static sweeping across stations, then settling into a few warm notes of a simple original melody.
```

---

## Tạo xong thì làm gì

1. Bỏ ảnh và model vào `Quarantine_Raw/`, chép thêm một bản sang ổ khác.
2. Đẩy **file model** lên git, hoặc gửi trong chat, thì Claude mới dọn và gắn vào game được. `Quarantine_Raw/` không tự lên git.
3. Bản cũ và ảnh định hướng cảnh, video: `MODEL_PROMPTS.md` mục 9 và 10.
