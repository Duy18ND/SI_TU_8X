# Thiết Kế Ngắn: Hệ Thống Tiểu Phẩm Meme Tình Huống Bất Ngờ (Cách 3 Hybrid)

- **Ngày duyệt:** 17/12/2026 · **Trạng thái:** Đã duyệt (`duyệt`)
- **Mục tiêu & Lý do:** Đưa chất hài giang hồ mạng (Huấn Hoa Hồng, Trường Con), idol livestream múa quạt, chiến thần review Tóp Tóp, chủ tịch đa cấp lùa gà và pháp sư Wibu vào *Sĩ Tử 8x (hè 2004)* dưới dạng **các tiểu phẩm tình huống đời thực ập tới bất ngờ theo nhịp chơi**, không bày sẵn trên bản đồ từ đầu và không làm hỏng các cảnh lắng cảm xúc của bố mẹ / lá thư Tí.

## Mục tiêu & Giới hạn (Goals, Non-Goals & Constraints)
- **Goals:**
  1. Toàn bộ 5 nhóm NPC tiểu phẩm ẩn hoàn toàn (`SetActive(false)`) khi mới vào cảnh.
  2. Mở khóa qua `DynamicEncounterDirector` theo **Cách 3 (Hybrid)**: chia 4 cửa sổ nhịp truyện + bốc ngẫu nhiên thứ tự trong bể Ngõ 199 + khóa khoảng cách camera (`>= 6.5m` hoặc khuất góc nhìn mới spawn) + giãn cách cooldown tối thiểu `45s` chơi thật giữa hai tiểu phẩm + tự kích hoạt khi người chơi đi ngang vùng gần (`WorldZoneTrigger`) rồi tự giải tán (`SetActive(false)`) sau khi kết thúc thoại.
  3. Hiển thị thông báo gọn khi bắt gặp meme (`★ BẮT GẶP MEME`) và lưu danh sách meme đã gặp vào trang phải của `NotebookCanvas` (`Tab`).
- **Non-Goals / Anti-Goals:**
  - Tuyệt đối không xuất hiện trong hoặc sau khoảnh khắc mở lọ muối vừng của mẹ (`flag:found_mom_money`) tới lúc nằm ngủ kết demo.
  - Không làm lệch đường cong tiền `money` chuẩn của `QUEST_DESIGN.md` (các lựa chọn chỉ thưởng `spirit` và `rel_baba`).
- **Ràng buộc kỹ thuật (`NarrativeValidator`):**
  - Mỗi dòng `LINE` / `THOUGHT` / `CHOICE` `<= 90` ký tự, chuẩn Unicode NFC.
  - Tối đa `1` `meme_tag` trên mỗi `scene_id`, mã bắt đầu bằng `MEME_`.
  - Mọi `speaker_id` mới khai báo đầy đủ trong `speakers_8x.csv`; mọi `trigger_id` khai báo trong `triggers_8x.csv`.

## Danh sách 5 Tiểu Phẩm & Cửa Sổ Xuất Hiện
1. **Cửa sổ A (Ngõ 199 — bốc ngẫu nhiên 1 trước, cái còn lại mở sau cooldown khi xong cả Bà Ba & Cột điện):**
   - `D_MEME_GIANGHO` (*Quán Cô Tư*): `THAY_HUAN` & `TRUONG_CON` giảng đạo lý *"Có làm thì mới có ăn"* rồi xin khất nợ 9.000đ cơm đậu, bị Cô Tư gõ muôi (`MEME_HUAN_DAO_LY`).
   - `D_MEME_REVIEWER` (*Quán Bà Ba*): `IDOL_TOPTOP` đòi chấm quán trà đá 1 sao vì không có siro đá bào, bị Bà Ba cầm chổi đót quét (`MEME_CHIEN_THAN_REVIEW`).
2. **Cửa sổ B (Sân Xóm Trọ — mở ngay khi vừa soi xong 3 lỗi Phòng 405 `flag:insp_done` bước ra sân):**
   - `D_MEME_LIVESTREAM`: `IDOL_MUACUAT` đặt webcam thành bể nước livestream múa quạt, lôi Tùng vào làm mặt ngầu trước khi Bà Sáu tưởng bị điện giật (`MEME_IDOL_MUA_QUAT`).
3. **Cửa sổ C1 (Cửa Phòng 404 — mở bất ngờ khi dọn được nửa phòng `clean_count >= 4`):**
   - `D_MEME_DACAP`: `CHU_TICH_AO` mặc vest rộng thùng thình gõ nhầm cửa tìm Tiến rủ góp vốn tập đoàn xuyên lục địa rồi đi mượn xe đạp (`MEME_CHU_TICH_LUA_GA`).
4. **Cửa sổ C2 (Sân Xóm Trọ đêm 21:00 — mở khi đi ra bể nước lấy nước sôi `quest:done:Q02_C_CLEAN_404 && !flag:found_mom_money`):**
   - `D_MEME_WIBU`: `PHAP_SU_WIBU` phòng 402 quấn vỏ chăn con công kết ấn *"Omae wa mou shindeiru"* trấn yểm đề Tích phân (`MEME_PHAP_SU_WIBU`).
