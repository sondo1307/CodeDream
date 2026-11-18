# ADR-0004: Chạy code học sinh trong container Docker không mạng

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18)

## Bối cảnh

Học sinh gửi code tuỳ ý (C++, Java, Go…) lên máy chủ, cũng là máy chạy QLĐT và chứa khoá bí mật. Học sinh ở xa vào qua Tailscale.

## Quyết định

- Có Docker: biên dịch trong container không mạng, chỉ thấy thư mục bài và volume cache; chạy trong container không mạng, ổ chỉ đọc, `--cap-drop ALL`, `no-new-privileges`, user thường, RAM 1024 MB, 1 CPU, 64 tiến trình, `/tmp` 16 MB noexec; xoá container sau khi chạy.
- Không có Docker: chỉ cho chạy từ chính máy chủ (loopback).
- SQL không dùng Docker mà dùng tài khoản MySQL tạm, chỉ thấy một CSDL.
- Python khi chạy thử chạy trong trình duyệt (Pyodide).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Chạy thẳng trên máy | Đơn giản | Không an toàn khi có người dùng từ xa |
| **Docker** | Có sẵn trên mọi hệ, đủ giới hạn tài nguyên | Khởi động container ~vài trăm ms; chung kernel |
| gVisor / Firecracker / isolate | Cách ly mạnh hơn | Chỉ Linux, cài khó |
| Dịch vụ chấm ngoài (Judge0) | Không lo cách ly | Chi phí, gửi code ra ngoài |

## Hệ quả

- Máy chủ phải có Docker và image `codedream-cham:1`; kiểm bằng `CAN_DOCKER=1 dotnet test --filter HopDocker`.
- Khi lên Linux có thể thêm runtime gVisor mà không đổi code nhiều.
