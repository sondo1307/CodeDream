# ADR-0006: Không mở ra Internet; học sinh ở xa vào qua Tailscale

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18)

## Bối cảnh

Máy chủ đặt ở trung tâm, không có IP tĩnh, không có đội vận hành bảo mật. Học sinh cần làm bài ở nhà.

## Quyết định

- Web nghe ở `0.0.0.0:3100` nhưng middleware `LocMang` chỉ nhận loopback và dải Tailscale; tuỳ chọn thêm mạng nội bộ (`ChoCungWifi`).
- Mỗi học sinh được "share" riêng máy chủ trong Tailscale; thôi học thì bỏ share.
- Tường lửa Windows chỉ mở 3100 cho mạng Tailscale; 8080, 5432 chặn từ ngoài.

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Mở Internet qua reverse proxy + HTTPS | Học sinh không phải cài gì | Bề mặt tấn công lớn, cần chứng chỉ, chống DDoS |
| **Tailscale** | Mã hoá sẵn, kiểm soát từng người, miễn phí nhóm nhỏ | Học sinh phải cài Tailscale; giới hạn số người dùng gói miễn phí |
| Cloudflare Tunnel + Access | Không cần cài ở máy học sinh | Phụ thuộc bên thứ ba, cấu hình xác thực thêm |

## Hệ quả

- Lọc theo IP nguồn: không được đặt reverse proxy phía trước mà không sửa `LocMang` (IP sẽ là của proxy).
- Truy cập qua Wi‑Fi trung tâm đi HTTP không mã hoá (RK-12).
- Khi số học sinh vượt giới hạn gói Tailscale, xem lại ADR này.
