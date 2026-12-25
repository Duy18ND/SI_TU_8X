# PROGRESS — Sĩ Tử 8X: America Đình

> **Agent mới: chỉ cần đọc file này là làm tiếp được.** Đừng quét cả repo. File khác chỉ mở khi việc đang làm cần tới (bảng cuối trang). Lịch sử cũ: `docs/PROGRESS_ARCHIVE.md`, không cần đọc.

- **Cập nhật:** 25/12/2026 · **Last agent:** Claude Code
- **Dự án:** Unity 6 (6000.6.3f1), URP, C#, uGUI + TextMeshPro, Input System. Truyện chạy từ CSV. Dev làm một mình, trả lời bằng tiếng Việt, ngắn gọn.
- **Nhánh mới nhất:** `claude/hoi3-4-data-fixes` (tách từ `feat/tm1-tm9-nghia-tan`, **chưa gộp**). `main` cũ hơn nhiều, đừng làm trên đó.

## Đang ở đâu
- Hồi 1–4 và 4 kết đã nối xong bằng code và CSV: `583` dòng thoại, `75` biến.
- WBS `30/34` xong. `T33` (âm thanh) chờ Dev nghe, `T34` (bản `.exe`) chờ build lại và thử máy khác, `T30`/`T31` (model 3D) dừng tới khi có Meshy Pro.
- Đã kiểm ngoài Unity: `253/253` test đạt, code biên dịch sạch với thư viện thay thế.
- **CHƯA KIỂM:** chưa ai mở nhánh này trong Unity 6. Mọi thứ về hình, tiếng, phím bấm của Hồi 3–4, hiệu ứng và phím nhảy đều chưa được nhìn hay nghe.

## Việc tiếp theo
1. **Dev:** mở nhánh trong Unity, làm `docs/CAN_KIEM_TRA_TRONG_GAME.md` từ mục A. Có lỗi thì gửi số mục, ảnh và dòng đỏ trong Console.
2. **Agent:** sửa lỗi Dev báo. Chưa có báo lỗi thì không còn việc code nào đang dở.
3. **Dev:** build lại `.exe` (menu `SiTu8X/Build Windows Demo (.exe)`), thử máy khác, rồi gộp vào `feat/tm1-tm9-nghia-tan`.
4. **Gemini:** 8 ảnh 2D cuối (1 biểu cảm Tí, 7 đồ Hồi 3–4). Prompt ở `docs/PROMPT_TAO_TAI_NGUYEN.md` phần A.
5. **Dev:** sao lưu `Quarantine_Raw/`, 43 ảnh không có trên GitHub.

Tài nguyên còn thiếu (model 3D, ảnh, giọng đọc): `docs/CAN_BO_SUNG.md`.

## Quyết định
**Đã chốt:**
- Không chết, không Game Over, không thanh thể lực. 3 ngày chơi, 4 ngày xé lịch. Phiếu cuối tuần không chấm điểm.
- Truyện mới không thêm địa điểm hay nhân vật 3D, tối đa 1 meme mỗi cảnh. Bố không bao giờ nói thương con.
- Bố (tên Hùng) từng nợ Bà Ba 5 cốc trà năm 85 (duyệt 25/12). Game không nói thẳng Hùng là bố Tùng.
- Phím nhảy F1 (duyệt 25/12). Số điện thoại trong game là số không gọi được.

**Chờ Dev:** có mua Meshy Pro không · mini-game lò 60 hay 90 giây · tra lại 2 chi tiết năm 2004 (chuyển tiền bưu điện, chứng minh thư khi thi).

## Phím nhảy để thử (chỉ trong Editor và bản Development)
Bấm **F1** mở bảng rồi bấm số. Trạng thái dựng bằng cách chạy truyện thật (`StoryJump.cs`), rồi `GameStateHost.JumpTo` nạp vào.

| Phím | Tới | Phím | Trước cuộc gọi, nói với bố |
|---|---|---|---|
| 1 | Sáng Thứ Năm, lớp Thầy Chín | 6 | Kết 1: "Con chỉ biết con đang cố bố ạ" |
| 2 | Chiều Thứ Năm | 7 | Kết 2: "Con hơn hẳn nó bố ạ" |
| 3 | Đêm mưa dột | 8 | Kết 3: "Con hơn hẳn nó bố ạ" |
| 4 | Thứ Bảy, Tí sửa đài | 9 | Kết 4: nói gì cũng được |
| 5 | Chủ nhật 17:00, tự do | | |

Đang có lựa chọn trên màn hình thì phím số thuộc về lựa chọn, không nhảy.

## Quy tắc khi sửa
- CSV ở thư mục gốc phải **giống hệt** bản trong `Assets/StreamingAssets/Narrative/`. Sửa thoại thì sửa cả `DIALOGUE_DESIGN.md`. Mỗi câu tối đa 90 ký tự.
- Không sửa tay và không in cả file `.unity`. Mỗi MonoBehaviour một file cùng tên. Đồ của Hồi 3–4 được gắn lúc chạy từ `GameStateHost.Awake`.
- Không bỏ hay tắt test. Test không cần Unity: `cd Tools/OfflineTests && dotnet test --nologo`. Lệnh này không kiểm được code giao diện, chỉ có Unity mới kiểm được.
- Không push vào `main` hay `feat/tm1-tm9-nghia-tan`, không force-push, không tự mở PR.
- Không chạy lại `Tools/gen_papers.py` với `--patch` hay `--patch-phones`.
- Ảnh, âm thanh, font nằm trong Git LFS: tải về bằng `git lfs pull`.

## Cần gì thì mở file nào
| Việc | File |
|---|---|
| Cốt truyện, chi tiết cài và trả | `STORY_BIBLE.md` (truyện mới: mục 8.1) |
| Thoại từng cảnh | `DIALOGUE_DESIGN.md` hoặc lọc `dialogues_8x.csv` theo `scene_id` |
| Cú pháp CSV, cờ, biến | `NARRATIVE_DATA_SCHEMA.md` |
| Nhiệm vụ, tiền, thời gian / 4 kết | `QUEST_DESIGN.md` / `ENDING_DESIGN.md` |
| Luật truyện (code thuần, có test) | `Assets/Scripts/Narrative/` |
| Mini-game, đồng hồ gọi, màn kết | `Assets/Scripts/UI/`: `MiniGameDirector`, `CallTimerView`, `EndingPropsDirector`, `DemoEndingUIController` |
| Địa điểm, vị trí nhân vật cả tuần | `Assets/Scripts/Core/WeekWorldDirector.cs`, `Assets/Scripts/Narrative/WeekCast.cs` |
| Hiệu ứng | `VfxDirector.cs` (Core), `ScreenVfxView.cs` (UI), `StoryVfx.cs` (luật) |
| Âm thanh | `GameAudio.cs`, `StorySounds.cs`, `Tools/gen_audio.py` |
| Prompt tạo ảnh, model 3D, giọng, âm thanh | `docs/PROMPT_TAO_TAI_NGUYEN.md` (bản gọn, dùng bản này) |

**Cuối phiên:** cập nhật file này, giữ dưới 100 dòng. Xoá việc đã xong thay vì chép thêm.
