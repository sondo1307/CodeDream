# ADR-0006: Không mở ra Internet; học sinh ở xa vào qua Tailscale

- **Trạng thái:** Đã chấp nhận; phần "không mở ra Internet" được nới bởi [ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md) (mở có điều kiện qua Funnel / Cloudflare Tunnel, mặc định tắt)
- **Ngày:** 2026-11 (ghi lại 2026-11-18; cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Máy chủ đặt ở trung tâm, không có IP tĩnh, không có đội vận hành bảo mật. Học sinh cần làm bài ở nhà.

## Quyết định

- Web nghe ở `0.0.0.0:3100` (DeepCode `0.0.0.0:4100`) nhưng middleware lọc mạng chỉ nhận loopback và dải Tailscale `100.64.0.0/10`, `fd7a:115c:a1e0::/48`; tuỳ chọn thêm mạng nội bộ khi `TruyCap:ChoCungWifi` bật (`hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:12-30`, `hoc-code/src/CodeDream.HocCode/Program.cs:128-142`, `hoc-code/src/CodeDream.HocCode/appsettings.json:10-11`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2`).
- Học sinh có tài khoản Tailscale được "share" riêng máy chủ; thôi học thì bỏ share (cách làm ghi trong `hoc-code/README.md:170-177`, không có trong code).
- Tường lửa Windows chỉ mở 3100 và 4100 cho `100.64.0.0/10`; chặn 8080, 4080, 5432 từ ngoài (`hoc-code/trien-khai/cai-dat-windows.ps1:148-159`). Linux: `ufw` chỉ mở 3100 trên giao diện `tailscale0` (`hoc-code/trien-khai/cai-dat-linux.sh:292-293`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Mở Internet qua reverse proxy + HTTPS | Học sinh không phải cài gì | Bề mặt tấn công lớn, cần chứng chỉ, chống DDoS |
| **Tailscale** | Mã hoá sẵn, kiểm soát từng người, miễn phí nhóm nhỏ | Học sinh phải cài Tailscale; giới hạn số người dùng gói miễn phí |
| Cloudflare Tunnel + Access | Không cần cài ở máy học sinh | Phụ thuộc bên thứ ba, cấu hình xác thực thêm |

## Hệ quả

- Lọc theo IP nguồn. Bản 2026-11-18 ghi "không được đặt reverse proxy phía trước mà không sửa bộ lọc". Từ commit `1db2624` (2026-11-22), code đã đọc IP thật khi yêu cầu đến từ loopback qua Funnel hoặc Cloudflare Tunnel ([ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)). Một reverse proxy khác đặt trên chính máy chủ mà không gửi `X-Forwarded-For` thì mọi người dùng sẽ bị coi là loopback (`hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:42-48`).
- Truy cập qua Wi‑Fi trung tâm đi HTTP không mã hoá. Rủi ro được ghi ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).
- Bộ lọc này chỉ có ở web học code. Lớp học online (cổng 3300/4300) và web QLĐT (3000/4000) không có bộ lọc mạng tương đương trong code, và script cài Windows không có luật tường lửa cho các cổng này (`hoc-code/trien-khai/cai-dat-windows.ps1:148-159`).
- Khi số học sinh vượt giới hạn gói Tailscale, xem lại ADR này.

## Nguồn

- `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:5-30`
- `hoc-code/src/CodeDream.HocCode/Program.cs:128-142`
- Commit `16ea116` (2026-11-17, "hoc cung wifi").

## Ghi chú cập nhật 2026-12-02

Quyết định gốc (Tailscale là đường chính) không đổi. Đã thêm nguồn, cổng DeepCode, luật tường lửa Linux; sửa hệ quả về reverse proxy theo code hiện tại; ghi rằng ADR-0010 nới phần "không mở ra Internet". Giá trị mặc định của `ChoCungWifi` lệch giữa code, `appsettings.json` và README, xem mục "Vấn đề mở" của [README](README.md#vấn-đề-mở).

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật đang để `TruyCap:ChoCungWifi` bật hay tắt (file `appsettings.json` để `true`, mặc định trong code là `false`)? | Vận hành | Ai trong mạng nội bộ vào được web |
| 3 | Lớp học online và web QLĐT có cần bộ lọc mạng như web học code không? | Chủ dự án | Bề mặt tấn công |
