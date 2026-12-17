# UNITY_UI_DESIGN.md — Sĩ Tử 8X: America Đình (`v0.1`)

> **Cổng 3 (Đã chốt hướng thẩm mỹ)** · 17/12/2026 · Phạm vi: **Demo `v0.1`** (sẵn sàng mở rộng `v0.2`).
> **Khóa công nghệ UI:** Unity 6 · **uGUI (`Canvas` / `RectTransform`) + `TextMeshPro` (SDF)**. Không trộn UI Toolkit (UXML/USS) hay mẫu Web/CSS.
> **Ảnh tham khảo đã duyệt:** `refs/ui/01_hybrid_hud_dialogue.jpg` · `refs/ui/02_psx_classic_hud_dialogue.jpg` · `refs/ui/03_notebook_and_flyer_inspect.jpg`.

---

## 1. Định hướng thẩm mỹ đã chốt: **Pha C+A & B**

**Nguyên tắc 1 câu:** *Ngoại cảnh nắng 40°C dùng khung HUD tối mờ gọn để đọc rõ tuyệt đối; mọi thứ thuộc về ký ức & giao tiếp dùng giấy vở ô ly 2004 để giữ trọn bản sắc sĩ tử.*

| Lớp giao diện | Phong cách áp dụng | Ảnh mẫu đối chiếu | Lý do chọn |
|---|---|---|---|
| **HUD góc trên & Gợi ý `[E]`/`[F]`** | Khung tối mờ nhỏ kiểu PSX/PS2, viền 2 lớp sắc | `refs/ui/02_psx_classic_hud_dialogue.jpg` | Nền Ngõ 199 nắng vàng chói — nền tối mờ giúp `15:30`, `450.000đ`, thanh Bụng/Tinh thần đọc rõ 100% ở mọi góc camera mà không cần chỉnh outline phức tạp. |
| **Hộp thoại (`LINE`), Chọn câu (`1–4`), Sổ Tay (`Tab`)** | Giấy vở ô ly học sinh 2004 ngả vàng, mực xanh đậm, nhấn đỏ | `refs/ui/01_hybrid_hud_dialogue.jpg`, `refs/ui/03_notebook_and_flyer_inspect.jpg` | Tạo nhận diện riêng ngay giây đầu tiên; hợp cả lúc cười (*Hải! Quay xe!*) lẫn lúc lắng xuống (*lá thư Tí*, *lọ muối vừng*). |
| **Soi giấy tờ (`F`)** | Nền phủ tối 65% + tờ giấy photo / viết tay thật | `refs/ui/03_notebook_and_flyer_inspect.jpg` | Dùng chung một khung overlay cho cả 11 texture chữ của `v0.1`. |
| **Ý nghĩ (`THOUGHT`) & Thẻ chuyển cảnh (`CARD`)** | Tối giản, không đóng hộp nặng | — | Tách biệt rõ lời NPC nói với suy nghĩ trong đầu Tùng và nhịp cắt cảnh. |

---

## 2. Bảng màu chuẩn (UI Color Tokens)

### 2.1. Nhóm HUD Tối Mờ (Ngoại cảnh / Pause / Prompt)
| Token | Hex / RGBA | Dùng cho |
|---|---|---|
| `HUD_Backplate` | `#14161CEB` *(92% alpha)* | Nền cụm HUD góc trên trái/phải, pill `[E]`/`[F]`, bảng `THOUGHT` |
| `HUD_Border_Outer` | `#0B0C0F` | Viền ngoài 2px của khung HUD |
| `HUD_Border_Inner` | `#C79B4B` *(hoặc `#8A7348`)* | Viền trong mảnh 1px tông vàng đất ấm |
| `HUD_Text_Primary` | `#FAF5EB` | Chữ đồng hồ `15:30`, mục tiêu HUD, chữ trên nền tối |
| `HUD_Text_Muted` | `#B8AFA2` | Nhãn phụ `Hạn 17:00`, phím tắt footer |
| `Accent_Money_Gold` | `#F2C14E` | Con số ví tiền `450.000đ` |
| `Bar_Hunger_Fill` | `#E68A2E` *(Cảnh báo <25: `#D9483B`)* | Thanh **Cái Bụng** (`hunger: 0..100`) |
| `Bar_Spirit_Fill` | `#4CA6A8` *(Cảnh báo <25: `#D9483B`)* | Thanh **Tinh Thần** (`spirit: 0..100`) |
| `Bar_Track_Bg` | `#2A2E38` | Nền rãnh thanh chỉ số |

### 2.2. Nhóm Giấy Vở 2004 (Thoại / Chọn câu / Sổ Tay)
| Token | Hex / RGBA | Dùng cho |
|---|---|---|
| `Paper_Base` | `#F4EBD9` | Nền giấy vở ô ly (Hộp thoại, trang Sổ Tay, dải lựa chọn) |
| `Paper_Grid_Line` | `#8EB2C938` *(22% alpha)* | Đường kẻ ô ly xanh nhạt trên texture giấy |
| `Paper_Tab_Inactive` | `#DFD1B8` | Tab Sổ Tay không chọn / dải lựa chọn chưa hover |
| `Paper_Hover` | `#FFF9EC` | Dải lựa chọn khi hover hoặc chọn bằng phím `1–4` |
| `Ink_Primary` | `#1E2B3A` | Mực bút bi xanh đen — nội dung thoại, danh sách Sổ Tay |
| `Ink_Secondary` | `#5C6670` | Việc đã xong, chú thích phụ, việc chưa mở |
| `Stamp_Red` | `#C8372D` | Nhãn tên người nói, gạch chân tiêu đề Sổ Tay, dấu `✓` đỏ, viền trái lựa chọn đang focus, nợ Cô Tư |
| `Tape_Cream` | `#E7D9B9CC` | Miếng băng dính giấy trang trí góc hộp thoại |
| `Backdrop_Dim` | `#120E0AA6` *(65% alpha)* | Lớp phủ làm tối cảnh 3D khi mở Sổ Tay, Soi giấy, Tạm dừng |

---

## 3. Chữ & Font (`TextMeshPro` SDF Tiếng Việt)

- **Font chính (`Body / HUD / UI`):** `Be Vietnam Pro` (`SIL OFL`) — `Regular`, `SemiBold`, `Bold`, `Italic`.
- **Font viết tay / tiêu đề vở (`Sổ Tay Header / Bìa / Ghi chú`):** `Patrick Hand` (`SIL OFL`).
- **Tạo TMP Font Asset (`M0` — `T03`):**
  - Atlas Resolution: `2048×2048` (hoặc `Dynamic` với chế độ `SDFAA`) bao phủ đủ bảng ký tự Latin + Latin Extended Additional (`U+0020–U+024F`, `U+1E00–U+1EFF`, `U+20AB` ký hiệu `₫`).
  - **Câu kiểm thử bắt buộc ở M0:** *"Cháu nghe nói thằng 404 bỏ trốn tiền điện... Bà bớt cho cháu tí cọc ạ?"* — kiểm tra không ô vuông, không lệch dấu `ă â đ ê ô ơ ư` và 5 dấu thanh.
  - **Dùng `Tabular` / monospace alignment (`<mspace>`)** cho đồng hồ `15:30` và số tiền `450.000đ` để số không giật ngang khi thay đổi.

### Thang cỡ chữ chuẩn (Reference `1920×1080`)
| Vai trò | Font & Weight | Cỡ chữ | Ghi chú |
|---|---|---|---|
| Logo / Tiêu đề màn hình / Thẻ `CARD` chính | `Be Vietnam Pro` Bold | `42–52pt` | Giữa màn hình, tracking nhẹ |
| Đồng hồ HUD (`15:30`) | `Be Vietnam Pro` Bold | `34pt` | Canh phải, có `<mspace>` |
| Ví tiền HUD (`450.000đ`) | `Be Vietnam Pro` SemiBold | `24pt` | Màu `Accent_Money_Gold` |
| Tiêu đề trang Sổ Tay (`THỨ HAI — 15:30`) | `Patrick Hand` / SemiBold | `28–30pt` | Gạch chân `Stamp_Red` |
| Nhãn tên NPC (`BÀ BA`) | `Be Vietnam Pro` Bold | `22pt` | Chữ hoa trên thẻ `Stamp_Red` |
| Nội dung thoại `LINE` & `THOUGHT` | `Be Vietnam Pro` Regular / Italic | `24–26pt` | Line spacing `+6`, tối đa 3 dòng/hộp |
| Nút chọn `CHOICE` (`[1] ...`) | `Be Vietnam Pro` SemiBold | `21–22pt` | Cao tối thiểu `48px` |
| Mục tiêu HUD & Nhãn thanh chỉ số | `Be Vietnam Pro` SemiBold | `18–20pt` | Ngắn gọn 1–2 dòng |
| Gợi ý `[E] Nói chuyện` & Thanh phím tắt | `Be Vietnam Pro` Medium | `18–20pt` | Viền chữ nhẹ / nền `HUD_Backplate` |

---

## 4. Kiến trúc Canvas & Quy tắc Kỹ thuật Unity uGUI

### 4.1. Cấu hình `CanvasScaler` (áp chung mọi Canvas)
- `UI Scale Mode`: `Scale With Screen Size`
- `Reference Resolution`: `1920 × 1080`
- `Screen Match Mode`: `Match Width Or Height`, `Match = 0.5`
- Hỗ trợ sạch các tỷ lệ PC: `16:9` (`1920×1080`, `1280×720`), `16:10` (`1920×1200`), `21:9` (`2560×1080`). Safe padding mép màn hình: `28px`.

### 4.2. Phân tách Canvas theo `Sorting Order` (chống rebuild cả HUD mỗi frame)
| Sorting Order | Tên Canvas | Loại | Nội dung |
|---|---|---|---|
| `10` | `HUD_StaticCanvas` | Ít đổi | Tâm ngắm (dot 4px), khung nền góc trên |
| `15` | `HUD_DynamicCanvas` | Đổi thường xuyên | Thanh `hunger`/`spirit`, chữ `money`, `clock`, mục tiêu 1–2 dòng, prompt `[E]`/`[F]` |
| `30` | `DialogueCanvas` | Theo cảnh thoại | `LINE`, `THOUGHT`, `CARD`, nhóm nút `CHOICE` (`1–4`) |
| `40` | `InspectCanvas` | Khi bấm `F` soi giấy | Lớp phủ tối + ảnh texture giấy/tờ rơi + nút đóng |
| `50` | `NotebookCanvas` | Khi bấm `Tab` | Sổ Tay 2 trang (Việc cần làm + Ví & Balo) |
| `60` | `OpeningCanvas` | Đầu game & Chuyển cảnh | 7 khung tranh tĩnh mở màn, thẻ kết demo, màn đen fade (`goto:LOC_X`) |
| `80` | `MenuCanvas` | Main Menu & Pause (`Esc`) | Chơi mới, Tạm dừng, Thoát |
| `99` | `DebugCanvas` | Phím `F1` (Dev) | Bảng biến/cờ/balo từ `GameState` (tắt mặc định khi build release) |

### 4.3. Kỷ luật hiệu năng & tương tác
- **Tắt `Raycast Target`** trên mọi `Image` trang trí, đường kẻ, icon, text không bấm được (chỉ bật trên nút `Button` và lớp chặn click `Backdrop_Dim`).
- **Hoạt ảnh bắt buộc chạy bằng `Time.unscaledDeltaTime`** (hoặc coroutine/tween `ignoreTimeScale = true`) để Pause (`Esc`) và Sổ Tay vẫn mượt khi `Time.timeScale = 0f`.
- **Thời lượng chuyển động gọn:**
  - Hover nút chọn `CHOICE` / Menu: `80–100ms` (dịch sang trái `6px` + đổi nền `Paper_Hover`).
  - Mở/đóng Sổ Tay, Soi giấy, Pause: `160ms` (`CanvasGroup.alpha 0→1` + `scale 0.96→1.0`).
  - Nhảy số tiền / chỉ số HUD: nháy màu nhẹ `200ms` (`#48C764` khi tăng, `#D9483B` khi giảm).
- **Con trỏ chuột:**
  - Đang đi lại 3D: khóa tâm (`CursorLockMode.Locked`, ẩn chuột).
  - Mở `CHOICE`, `NotebookCanvas`, `InspectCanvas`, `MenuCanvas`: mở chuột (`CursorLockMode.None`, hiện chuột) và hỗ trợ song song phím (`1–4`, `E`/`Space`, `Tab`, `Esc`).

---

## 5. Đặc tả chi tiết 7 màn hình của `v0.1`

### 5.1. In-Game HUD (`HUD_StaticCanvas` + `HUD_DynamicCanvas`)
*Giữ trống ít nhất 70% vùng giữa màn hình cho cảnh 3D Ngõ 199 & Phòng 404.*
- **Góc trên trái (Anchor Top-Left, margin `28px`):**
  - Khung `HUD_Backplate` gọn (`~300×84px`) chứa 2 thanh ngang:
    - **BỤNG** (`hunger`, mặc định `60/100`, cam ấm).
    - **TINH THẦN** (`spirit`, mặc định `70/100`, xanh ngọc).
  - Ngay dưới khung chỉ số (cách `8px`): dải mục tiêu `HUD_Backplate` tối đa **1–2 dòng** lấy từ `QuestLog` (VD: `▸ Hỏi đường Bà Ba Trà Đá`). Tự co chiều ngang theo chữ (`ContentSizeFitter` có `maxWidth = 420px`).
- **Góc trên phải (Anchor Top-Right, margin `28px`):**
  - Khung `HUD_Backplate` gọn (`~220×92px`) gồm 2 hàng:
    - Hàng 1: Đồng hồ `15:30` (khởi đầu `clock=930`) + nhãn nhỏ bên cạnh `HẠN 17:00` (chỉ hiện trong Hồi 1 khi `!flag:reached_xomtro`; đổi màu đỏ nhạt nếu `clock > 17:00`). *(Sẵn hook `HIDE_CLOCK`/`SHOW_CLOCK` cho v0.2.)*
    - Hàng 2: Icon ví nhỏ + số tiền `450.000đ` (mặc định từ `variables_8x.csv`, định dạng dấu chấm ngăn nghìn).
- **Chính giữa màn hình:**
  - Chấm tâm ngắm trắng `4×4px` (opacity 70%) khi không nhắm vào vật tương tác; phóng nhẹ lên `6×6px` vàng nhạt khi raycast trúng `IInteractable`.
  - Phía dưới tâm ngắm `36px`: Pill gợi ý động `HUD_Backplate` hiển thị đúng phím hợp lệ của vật đang nhìn:
    - `[E] Nói chuyện — Bà Ba`
    - `[E] Nhặt` / `[F] Soi cửa sổ`
    - Khi vật có cả E và F: hiện 2 pill cạnh nhau `[E] Đọc` · `[F] Soi kỹ`.
- **Ẩn tự động:** Khi `DialogueCanvas`, `OpeningCanvas` hoặc `MenuCanvas` đang mở, hạ `HUD_DynamicCanvas.alpha` xuống `0` (hoặc giữ nguyên góc trên phải khi nói chuyện mua bán để người chơi thấy số tiền bị trừ — **khuyến nghị giữ cụm Ví/Giờ + Bụng/Tinh thần khi hội thoại `LINE`/`CHOICE`, ẩn tâm ngắm và prompt `[E]`**).

### 5.2. Hệ thống Thoại (`DialogueCanvas` — map 1:1 với `dialogues_8x.csv`)
Một controller duy nhất (`DialogueUI`) hiển thị theo cột `line_type`:

| `line_type` | Hiển thị trên màn hình | Tương tác |
|---|---|---|
| **`LINE`** | Hộp giấy vở ô ly ngang ở đáy màn hình (`width: 1120px`, `min-height: 170px`, cách đáy `36px`), có miếng băng dính góc phải trên. Thẻ tên `Stamp_Red` đè nhẹ mép trên trái hiện `display_name_vi` từ `speakers_8x.csv` (VD: `BÀ BA`, `BÀ SÁU`, `TÙNG`). Chữ chạy typewriter (`35–45 ký tự/giây`) kèm bíp nhẹ. Góc dưới phải có mũi tên nhấp nháy `▾` khi xong câu. | `E` / Chuột trái / `Space`: hiện hết câu ngay nếu đang chạy chữ; bấm lần 2 qua `next_id`. |
| **`THOUGHT`** | Dải mờ tối (`#14161CD9`, rộng `960px`, cách đáy `56px`), **không có thẻ tên người nói**, chữ `Be Vietnam Pro Italic` màu kem sáng (`#F5ECD7`), căn giữa. Đúng quy ước `TUNG_THOUGHT` trong schema. | Như `LINE`. |
| **`CARD`** | Lớp phủ đen/nâu đậm (`#0E0C0AF0`, hoặc `55%` nếu đè lên tranh mở màn), chữ `Be Vietnam Pro` căn giữa màn hình (VD: *"Một tiếng sau. Nhổn."*, *"SĨ TỬ 8X: AMERICA ĐÌNH"*, *"Còn 6 ngày. Còn một cuộc gọi."*). | Như `LINE`. |
| **`CHOICE`** | Cột **1–4 dải giấy vở** xếp dọc phía trên bên phải hộp thoại (cách hộp thoại `14px`, rộng `540px`, khoảng cách `10px`). Mỗi nút gắn tiền tố `[1]`–`[4]` + `text_vi`. Khi hover/focus: đổi nền `Paper_Hover` + thanh dọc `6px` màu `Stamp_Red` bên trái. | Bấm chuột hoặc phím số `1`–`4`. *(Nếu `time_limit > 0` ở v0.2: thanh đếm ngược đỏ chạy dưới nút mặc định `is_default=1`.)* |
| **`JUMP`** | Không hiển thị bất kỳ UI nào; `DialogueRunner` xử lý tức thì trong cùng frame. | Không có. |

> **Lưu ý từ GDD:** Ở `v0.1`, khi gặp hiệu ứng `album+=MEME_...`, `DialogueRunner` **lờ đi và không hiện toast thông báo meme**.

### 5.3. Màn Mở Màn 7 Khung Tranh (`OpeningCanvas`)
- Nằm trực tiếp trên cùng Scene `Ngo199` (không load scene riêng).
- **Khung tranh trung tâm:** `Image` tỷ lệ 16:9 có viền mỏng tối (`#0B0C0F`) nằm trong vùng trên (`72%` chiều cao màn hình) để chữ `LINE`/`THOUGHT` phía dưới không đè vào mặt nhân vật; với `CARD`, chữ hiện giữa màn hình.
- **Ở M3 (Greybox):** hiện nền xám + tên khung (*"Khung 1: Nhà ở quê"*) để chơi thử nhịp.
- **Ở M4a:** thay 7 sprite tranh tĩnh.
- **Góc trên phải:** nút nhỏ `[Esc / Giữ Space] Bỏ qua` (để người chơi test hoặc chơi lại không phải xem lại từ đầu).

### 5.4. Sổ Tay (`NotebookCanvas` — phím `Tab`)
*Giữ dạng chữ gọn đúng phạm vi `v0.1` (chưa có tab Album Meme), trình bày trên nền vở ô ly 2 trang như `refs/ui/03_notebook_and_flyer_inspect.jpg`.*
- **Bố cục 2 trang mở (`~1180×740px`, căn giữa trên nền `Backdrop_Dim`):**
  - **Trang trái — `VIỆC CẦN LÀM`** (đọc `quests_8x.csv` + `objectives_8x.csv`):
    - Tiêu đề: `THỨ HAI — 15:30` (đọc `day` + `clock`).
    - Nhóm quest chính đang mở trước, quest phụ phía dưới.
    - Trạng thái Task Con:
      - Xong: `✓` đỏ + chữ nhạt (`Ink_Secondary`), gạch ngang nhẹ.
      - Đang làm: `●` đỏ + chữ đậm (`Ink_Primary`).
      - Tùy chọn (`optional=1`): gắn nhãn `(Tùy chọn)` mờ.
  - **Trang phải — `VÍ & BALO`** (đọc `GameState` + `items_8x.csv`):
    - Mục 1 — Tiền & Nợ: `Ví hiện có: 450.000đ` · `Nợ cơm Cô Tư: 0đ (0/3 bữa)` (nếu nợ > 0 tô màu `Stamp_Red`).
    - Mục 2 — Trong balo: danh sách chữ các `item_id` đang có (bấm vào các món có tờ giấy như `Tờ giấy địa chỉ`, `Tờ rơi phòng 300k`, `Bài Toán 3 điểm`, `Lá thư viết dở` có thể mở nhanh `InspectCanvas`).
    - Mục 3 — Ghi chú đã nhặt (`notebook+=`): liệt kê 1–2 dòng ngắn nếu có.
- **Thanh phím tắt đáy màn hình:** `[Tab] Đóng Sổ Tay` · `[Esc] Tạm dừng`.

### 5.5. Màn Soi Giấy Tờ (`InspectCanvas` — phím `F` hoặc bấm từ Sổ Tay)
- Dùng cho các vật có chữ của `v0.1`: tờ giấy địa chỉ, tờ rơi phòng 300k, tờ rơi lò 99%, biển nội quy xóm trọ, sổ nợ Bà Ba, giấy nhắc cầu dao, bài Toán 3 điểm, lá thư của Tí, mẩu giấy lọ muối vừng.
- **Bố cục:** Nền `Backdrop_Dim` + `Image` vật phẩm ở giữa (`max-height: 78%` màn hình, giữ đúng tỷ lệ gốc `preserveAspectRatio = true`).
- **Phụ đề hỗ trợ đọc:** Nếu texture là chữ viết tay khó đọc (VD: chữ bố), có 1 dải chữ in rõ bên dưới (`[T] Hiện bản dịch chữ in` hoặc tự hiện dòng `CARD`/`THOUGHT` đi kèm).
- **Đóng nhanh:** `F`, `E`, `Esc` hoặc click ra ngoài vùng giấy.

### 5.6. Menu Tối Giản & Thẻ Kết Demo (`MenuCanvas` / `OpeningCanvas`)
- **Main Menu (đè trực tiếp lên góc quay tĩnh của Ngõ 199 nắng vàng):**
  - Đặt lệch trái (`margin-left: 110px`) để bên phải lộ quán trà đá & ngõ 199:
    - Tiêu đề game: **SĨ TỬ 8X** (chữ lớn đậm) + dòng phụ **AMERICA ĐÌNH · HÈ 2004** (màu `Stamp_Red` / `Accent_Money_Gold`).
    - 2 nút chính cho `v0.1`: **`Chơi mới`** · **`Thoát`**. *(Nút Âm lượng bật/tắt gọn 1 dòng nếu kịp ở M4b; không làm Load/Save ở v0.1.)*
- **Pause Menu (`Esc`, đặt `Time.timeScale = 0f`):**
  - Hộp vở nhỏ giữa màn hình (`420×320px`) trên nền `Backdrop_Dim`: Tiêu đề `TẠM DỪNG` + 3 nút: **`Tiếp tục`**, **`Chơi lại từ đầu`** (reset sạch `GameState`), **`Thoát game`**.
- **Thẻ Kết Demo (`END_DEMO_OR_CONTINUE`):**
  - Màn nền tối ấm `#120E0A`, hiện giữa màn hình:
    - Chữ lớn: **"Còn 6 ngày. Còn một cuộc gọi."**
    - Dòng phụ nhỏ: *"Hết bản chơi thử v0.1 — Cảm ơn bạn đã ghé Ngõ 199."*
    - 2 nút phía dưới: **`Chơi lại`** · **`Về màn hình chính`**.

### 5.7. Bảng Gỡ Lỗi (`DebugCanvas` — phím `F1`, phục vụ M2–M4a)
- Bảng chữ đơn sắc nền đen 85% bám sát mép phải (`380px`), chia 3 khối cuộn nhanh:
  1. Biến số (`money`, `hunger`, `spirit`, `day`, `clock`, `clean_count`, `debt_cotu_*`, `rel_*`).
  2. Cờ đang bật (`flag == true`).
  3. Balo (`items`) & Quest đang active.

---

## 6. Danh sách Asset 2D UI tối giản cho Solo Dev (chỉ 6 file)

Để làm nhanh và không lệch style, toàn bộ UI của `v0.1` chỉ cần **6 asset 2D** (gói vào 1 `UI_SpriteAtlas`):

| # | Tên Sprite | Kiểu trong Unity | Dùng ở đâu |
|---|---|---|---|
| 1 | `ui_hud_frame_9slice.png` | `9-Slice` (`Border: 6,6,6,6`) | Khung HUD góc trên, pill `[E]`/`[F]`, khung Pause |
| 2 | `ui_paper_grid_9slice.png` | `9-Slice` (`Border: 24,24,24,24`) | Hộp thoại `LINE`, dải nút `CHOICE` |
| 3 | `ui_notebook_spread.png` | `Simple` (`1200×760`) | Nền 2 trang mở Sổ Tay (`Tab`) |
| 4 | `ui_stamp_tag_9slice.png` | `9-Slice` (`Border: 12,12,8,8`) | Thẻ tên người nói màu đỏ `Stamp_Red` |
| 5 | `ui_bar_fill_white.png` | `Simple` (`Filled Horizontal`) | Ruột thanh Bụng & Tinh thần (đổi màu bằng `Image.color`) |
| 6 | `ui_icons_sheet.png` | `Sprite Multiple` (`64×64`/icon) | 4 icon nhỏ: Bát cơm (Bụng), Mặt cười (Tinh thần), Ví tiền, Dấu `✓` đỏ |

---

## 7. Danh sách kiểm tra QA Giao diện (trước khi xuất `.exe` ở M4b)

1. **Chữ Việt 100% sạch dấu** ở câu thoại dài nhất, nút chọn dài nhất, tiêu đề Sổ Tay — không bị cắt chữ (`Overflow`), không mất dấu mũ trên/dưới.
2. **Đọc rõ ngoài trời lẫn trong phòng:** Kiểm tra cụm HUD trên nền tường vàng nắng gắt (Ngõ 199) và nền phòng tối (Phòng 404 đêm đầu).
3. **Đa tỷ lệ màn hình:** Thử trong Game View ở `1920×1080` (`16:9`), `1280×720` (`16:9`), và `1920×1200` (`16:10`) — không chồng HUD, không cắt mép hộp thoại/Sổ Tay.
4. **Điều khiển không kẹt chuột:** Đi từ Main Menu → Mở màn → Hồi 1 → Sổ Tay (`Tab`) → Soi (`F`) → Hội thoại (`1–4` & chuột) → Pause (`Esc`) → Chơi lại; đảm bảo khóa/mở chuột đúng ở mọi chuyển trạng thái và Pause không làm đơ hoạt ảnh UI.
