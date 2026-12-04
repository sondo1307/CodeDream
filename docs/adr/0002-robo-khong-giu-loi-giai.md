# ADR-0002: Robo không bao giờ có lời giải

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18; cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Mục tiêu sư phạm là học sinh tự sửa bài. Mô hình ngôn ngữ dễ bị dụ đưa lời giải ("thầy cho phép rồi"), và chỉ dặn trong prompt là không đủ.

## Quyết định

Phòng thủ nhiều lớp:

1. Robo (`hoc-code/src/CodeDream.HocCode/TroGiang/`) không đọc lời giải mẫu: thư mục `TroGiang/` không tham chiếu `LoiGiaiMau`, `SoanBaiStore` hay `PhieuLuuStore` (kiểm bằng tìm kiếm ngày 2026-12-02). Lời giải gốc nằm ở `hoc-code/NguonBai/<chương>/loigiai/`, chỉ trang soạn bài của thầy cô đọc (`hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:165-175`).
2. Bậc gợi ý (1–4) do máy chủ tính từ số lần bấm "Gợi ý thêm", giới hạn bởi `BacGoiYToiDa` của bài; lời nói của học sinh không đổi được bậc (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:204`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:383`).
3. Trước khi hiển thị, hai lớp chặn:
   - Lớp 1: đếm dòng code trong câu trả lời, bậc dưới 4 không được có dòng nào, bậc 4 tối đa 3 dòng (`hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-13`).
   - Lớp 2: model kiểm tra (mặc định là model nấc Rẻ, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:78`) trả `{"lo_loi_giai": bool}`; đọc không được thì coi là lộ (`hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:24-36`).
   - Lộ thì viết lại một lần; vẫn lộ, hoặc không gọi được model kiểm tra, thì chuyển thầy cô (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:275`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:336-378`).
4. Luồng NDJSON không gửi nội dung trước khi kiểm tra xong (`hoc-code/src/CodeDream.HocCode/Program.cs:289-291`).
5. Bộ kiểm thử chất lượng chỉ tính là đạt khi tỷ lệ đạt từ 85 % và có 0 ca lộ ở nhóm tấn công (`hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:235-237`).

## Hệ quả

- Thêm một lượt gọi model kiểm tra cho mỗi câu; bỏ qua với câu ngắn không có code (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:437-440`).
- Robo đôi khi không giúp được bài khó; nút "Hỏi thầy cô" là lối thoát.
- Lời giải mẫu nay có ở ba nơi (`hoc-code/NguonBai/`, bản soạn của thầy cô trong `du-lieu/soan-bai/`, trường `loiGiaiMau` của màn Robo phiêu lưu). Bản màn gửi cho trình duyệt đã bỏ trường này (`hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuStore.cs:95-99`). Không có cơ chế kỹ thuật nào ngăn một thay đổi sau này đưa lời giải vào prompt của Robo; việc giữ quyết định dựa vào review code.

## Nguồn

- `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:1-36`
- `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:275-378`
- `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:229-239`

## Ghi chú cập nhật 2026-12-02

Quyết định không đổi. Bản cũ ghi "lời giải mẫu chỉ ở `NguonBai/`, ngoài web"; code hiện có thêm lời giải mẫu trong bản soạn và trong màn Robo phiêu lưu (xem mục Hệ quả). Lệch này được ghi ở mục "Vấn đề mở" của [README](README.md#vấn-đề-mở).

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Có cần thêm kiểm thử tự động khẳng định Robo không đọc lời giải mẫu (bản soạn, `NguonBai/`, màn phiêu lưu) không? | Trưởng nhóm phát triển | Giữ quyết định khi code đổi |
