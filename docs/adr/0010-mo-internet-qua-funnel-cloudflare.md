# ADR-0010: Mở web học code ra Internet qua Tailscale Funnel / Cloudflare Tunnel, mặc định tắt

- **Trạng thái:** Đã chấp nhận (nới phần "không mở ra Internet" của [ADR-0006](0006-truy-cap-qua-tailscale.md))
- **Ngày:** 2026-11-22 (ghi lại 2026-12-02)
- **Hệ thống:** HocCode, DeepCode; đường hầm Cloudflare trên Windows còn đưa ra lớp học online và LiveKit
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Theo [ADR-0006](0006-truy-cap-qua-tailscale.md), học sinh ở xa phải cài Tailscale và có tài khoản (email) để được "share" máy chủ. README ghi cách này đòi học sinh cài Tailscale và có tài khoản Google/Microsoft (`hoc-code/README.md:98-103`). Máy chủ vẫn không có IP tĩnh và không mở cổng router.

## Quyết định

- Thêm hai đường vào từ Internet, đều đi vào web qua `127.0.0.1`, và **mỗi đường chỉ mở khi bật cấu hình**, mặc định tắt: `TruyCap:ChoFunnel`, `TruyCap:ChoCloudflare` (`hoc-code/src/CodeDream.HocCode/appsettings.json:11`, `hoc-code/src/CodeDream.HocCode/Program.cs:106-110`).
- Web xác định nguồn và IP thật, chỉ tin header khi kết nối đến từ loopback (`hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:32-49`):
  - Funnel: có header `Tailscale-Funnel-Request`, IP thật là địa chỉ cuối của `X-Forwarded-For`.
  - Cloudflare: có header `CF-Connecting-IP`.
  - Đường chưa bật thì trả 403 "chưa mở cho Internet" (`hoc-code/src/CodeDream.HocCode/Program.cs:111-126`).
- Yêu cầu qua Internet được miễn bộ lọc Tailscale/LAN của ADR-0006 (`hoc-code/src/CodeDream.HocCode/Program.cs:134`), nhưng vẫn phải đăng nhập bằng tài khoản QLĐT như mọi người dùng khác ([ADR-0001](0001-dung-tai-khoan-qldt.md)).
- Script triển khai bật theo tham số: Windows `-Funnel`, `-Cloudflare` (`hoc-code/trien-khai/chay-server.ps1:71-73`, `hoc-code/trien-khai/cai-dat-windows.ps1:169-210`); Linux `--funnel`, `--cloudflare` (`hoc-code/trien-khai/cai-dat-linux.sh:162-163`). Funnel chỉ dùng cho CodeDream (cổng 3100) (`hoc-code/trien-khai/chay-server.ps1:59`, `hoc-code/trien-khai/cai-dat-linux.sh:176`).
- Cloudflare Tunnel trên Windows dẫn `<tên miền>` và `codedream.<tên miền>` → 3100, `deepcode.<tên miền>` → 4100, `online.<tên miền>` → 3300, `livekit.<tên miền>` → 7880, còn lại 404 (`hoc-code/trien-khai/cai-dat-windows.ps1:200-207`). Script Linux chỉ dẫn 3100 và 4100 (`hoc-code/trien-khai/cai-dat-linux.sh:224-267`).

## Các phương án đã cân nhắc

Theo bảng so sánh trong `hoc-code/README.md:98-105` (đo ngày 21/11/2026):

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Share máy qua Tailscale (ADR-0006) | Chỉ máy được share tới được trang đăng nhập | Học sinh phải cài Tailscale, có tài khoản email |
| **Tailscale Funnel** | Học sinh chỉ cần trình duyệt; trung tâm chỉ cần tài khoản Tailscale | Cả Internet tới được trang đăng nhập; tải trang đăng nhập trung bình 2,9 giây |
| **Cloudflare Tunnel** | Học sinh chỉ cần trình duyệt; tải trang đăng nhập 0,35 giây | Cả Internet tới được trang đăng nhập; cần tài khoản Cloudflare và tên miền |

## Hệ quả

- Trang đăng nhập web học code lộ ra Internet khi bật một trong hai cờ. Lớp phòng thủ còn lại là đăng nhập QLĐT (khoá IP sau 10 lần sai trong 10 phút, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-17`) và hộp cách ly ([ADR-0004](0004-hop-cach-ly-docker.md)); người đến qua Internet được gán IP thật nên không được chạy code ngoài hộp.
- Phụ thuộc thêm bên thứ ba (Tailscale, Cloudflare); HTTPS do Funnel/Cloudflare đảm nhận, ứng dụng không tự bật HTTPS (`hoc-code/README.md:105`).
- Các API máy-chủ-gọi-máy-chủ `/api/tich-hop/*` của web học code cũng đi qua bộ lọc này: khi bật Cloudflare, chúng tới được từ Internet và chỉ còn khoá tích hợp bảo vệ ([ADR-0014](0014-khoa-tich-hop-may-chu.md)).
- Đường hầm Cloudflare trên Windows còn đưa lớp học online và LiveKit ra Internet; hai thành phần này không có bộ lọc mạng như web học code (xem [ADR-0011](0011-hoc-online-dung-livekit.md)).
- Rủi ro liên quan được ghi ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).

## Nguồn

- Commit `1db2624` (2026-11-22, "Học sinh vào web học code qua Internet: Funnel, Cloudflare Tunnel (hoccode.uk), cache js/css"), `5d1e05a` (2026-11-22, tên con `codedream.` và `deepcode.`).
- `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:32-58`, `hoc-code/src/CodeDream.HocCode/Program.cs:106-142`.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật đang bật `ChoCloudflare`, `ChoFunnel` hay cả hai? README ghi Cloudflare Tunnel `hoccode.uk` "đang dùng" (`hoc-code/README.md:184-193`). | Vận hành | Bề mặt tấn công thực tế |
| 3 | Có cần thêm lớp xác thực trước web (ví dụ Cloudflare Access) khi mở Internet không? | Chủ dự án | Bảo vệ trang đăng nhập của trẻ em |
