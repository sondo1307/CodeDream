# ADR-0003: Lưu dữ liệu nghiệp vụ bằng file JSON/JSONL

- **Trạng thái:** Đã chấp nhận — xem lại khi > 500 học sinh hoạt động hoặc cần báo cáo tổng hợp
- **Ngày:** 2026-11 (ghi lại 2026-11-18; cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode; cùng cách làm được dùng lại ở HocOnline
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Bản thử nghiệm, một máy chủ, một tiến trình, vài trăm học sinh. Muốn cài đặt đơn giản và dữ liệu đọc được bằng mắt. QLĐT thì dùng PostgreSQL; quyết định này chỉ áp cho web học code.

## Quyết định

- Bài nộp và phiên Robo: mỗi người một file JSON Lines dưới thư mục dữ liệu của thương hiệu (`du-lieu/` hoặc `du-lieu-deepcode/`), chỉ ghi thêm, `Flush(flushToDisk: true)`; dòng ghi dở khi mất điện được bỏ qua lúc đọc (`hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:79-88`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:58`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:148-153`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:199`).
- Câu hỏi thầy cô: một file `hoi-dap.json`, ghi file tạm rồi đổi tên (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:127-129`, `hoc-code/src/CodeDream.HocCode/Program.cs:73`).
- Nội dung bài: file JSON trong git (`hoc-code/src/CodeDream.HocCode/Data/`, `hoc-code/src/CodeDream.HocCode/DataDeepCode/`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **File JSON/JSONL** | Không cần cài thêm; dễ sao lưu, dễ xem | Không truy vấn được; một tiến trình; `hoi-dap.json` ghi lại toàn bộ |
| PostgreSQL (dùng chung máy với QLĐT) | Truy vấn, giao dịch, nhiều tiến trình | Thêm migration, phụ thuộc |
| SQLite | Nhẹ, có truy vấn | Vẫn phải viết lớp truy cập |

## Hệ quả

- Không chạy được nhiều bản web cùng lúc trên cùng thư mục dữ liệu.
- Tiến độ lớp phải đọc file từng học viên.
- Lớp học online (HocOnline, từ 2026-11-23) cũng không có CSDL: dữ liệu lưu file JSON/JSONL/JPEG/MP4 dưới `ThuMucDuLieu` (`hoc-online/src/CodeDream.HocOnline/Program.cs:20`). Quy tắc xem lại ở trên áp cho cả hai hệ thống.
- Không có sao lưu tự động cho các file này; chi tiết ở [09-trien-khai-van-hanh.md](../09-trien-khai-van-hanh.md).
- Hướng chuyển sang CSDL quan hệ (**Đề xuất**) được phác trong [06-thiet-ke-du-lieu.md](../06-thiet-ke-du-lieu.md).

## Nguồn

- `hoc-code/src/CodeDream.HocCode/Program.cs:53`, `hoc-code/src/CodeDream.HocCode/Program.cs:68`, `hoc-code/src/CodeDream.HocCode/Program.cs:73` (đường dẫn ba kho).
- `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:78-88` (ghi một dòng, ép xuống đĩa).

## Ghi chú cập nhật 2026-12-02

Quyết định không đổi. Đã thêm nguồn tính từ gốc repo; liên kết "DD §6" cũ trỏ sang tài liệu thiết kế dữ liệu mới theo tên file (số mục đã đổi); ghi thêm HocOnline dùng cùng cách lưu.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Ngưỡng "500 học sinh hoạt động" lấy từ đâu, hiện đã có bao nhiêu học sinh hoạt động trên mỗi thương hiệu? | Chủ dự án | Thời điểm xem lại ADR |
