# ADR-0002: Robo không bao giờ có lời giải

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18)

## Bối cảnh

Mục tiêu sư phạm là học sinh tự sửa bài. Mô hình ngôn ngữ dễ bị dụ đưa lời giải ("thầy cho phép rồi"), và chỉ dặn trong prompt là không đủ.

## Quyết định

Phòng thủ nhiều lớp:

1. Dữ liệu bài học không có trường lời giải; lời giải mẫu chỉ ở `NguonBai/`, ngoài web. Model không có gì để làm lộ.
2. Bậc gợi ý (1–4) do máy chủ tính từ số lần bấm "Gợi ý thêm", giới hạn bởi `bacGoiYToiDa` của bài; lời nói của học sinh không đổi được bậc.
3. Trước khi hiển thị: đếm dòng code trong câu trả lời, rồi model rẻ chấm `lo_loi_giai`; lộ → viết lại một lần; vẫn lộ → chuyển thầy cô.
4. Luồng NDJSON không gửi nội dung trước khi kiểm tra xong.
5. Bộ kiểm thử chất lượng yêu cầu 0 ca lộ.

## Hệ quả

- Thêm một lượt gọi model rẻ cho mỗi câu (bỏ qua với câu ngắn không có code).
- Robo đôi khi không giúp được bài khó → nút "Hỏi thầy cô" là lối thoát.
