# ADR-0003: Lưu dữ liệu nghiệp vụ bằng file JSON/JSONL

- **Trạng thái:** Đã chấp nhận — xem lại khi > 500 học sinh hoạt động hoặc cần báo cáo tổng hợp
- **Ngày:** 2026-11 (ghi lại 2026-11-18)

## Bối cảnh

Bản thử nghiệm, một máy chủ, một tiến trình, vài trăm học sinh. Muốn cài đặt đơn giản và dữ liệu đọc được bằng mắt.

## Quyết định

- Bài nộp và phiên Robo: mỗi người một file JSON Lines, chỉ ghi thêm, `flush` xuống đĩa; dòng ghi dở khi mất điện được bỏ qua lúc đọc.
- Câu hỏi thầy cô: một file `hoi-dap.json`, ghi file tạm rồi đổi tên (atomic).
- Nội dung bài: file JSON trong git.

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **File JSON/JSONL** | Không cần cài thêm; dễ sao lưu, dễ xem | Không truy vấn được; một tiến trình; `hoi-dap.json` ghi lại toàn bộ |
| PostgreSQL (dùng chung máy với QLĐT) | Truy vấn, giao dịch, nhiều tiến trình | Thêm migration, phụ thuộc |
| SQLite | Nhẹ, có truy vấn | Vẫn phải viết lớp truy cập |

## Hệ quả

- Không chạy được nhiều bản web cùng lúc.
- Tiến độ lớp phải đọc file từng học viên (đủ nhanh ở quy mô hiện tại nhờ bộ nhớ đệm).
- Hướng chuyển đổi đã phác ở [DD §6](../06-thiet-ke-du-lieu.md).
