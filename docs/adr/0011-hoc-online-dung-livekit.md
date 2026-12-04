# ADR-0011: Lớp học online dùng LiveKit tự cài (máy chủ phương tiện trên VPS)

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11-23 (LiveKit tại chỗ); 2026-11-25 (LiveKit trên VPS). Ghi lại 2026-12-02
- **Hệ thống:** HocOnline
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Trung tâm cần lớp học trực tuyến gắn với lớp trong QLĐT: mỗi lớp một link cố định, kiểm tra đột xuất camera/màn hình, chia nhóm, ghi hình, bảng trắng, điểm danh (commit `fca9bc2`). Máy chủ trung tâm không có IP công khai và đưa web ra ngoài bằng Cloudflare Tunnel ([ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)); README ghi video WebRTC không đi qua Cloudflare Tunnel được (`hoc-online/README.md:137`).

## Quyết định

- Dùng LiveKit, máy chủ WebRTC mã nguồn mở tự cài (`hoc-online/README.md:3`), cùng LiveKit Egress để ghi hình. Phiên bản ghim trong compose: `livekit/livekit-server:v1.13.11`, `livekit/egress:v1.14.1`, `redis:7.4-alpine` (`hoc-online/livekit/compose.yaml:13`, `hoc-online/livekit/compose.yaml:19`, `hoc-online/livekit/compose.yaml:34`). Thư viện trình duyệt `livekit-client` 2.23.0 nằm trong repo (`hoc-online/src/CodeDream.HocOnline/wwwroot/lib/livekit-client-2.23.0.umd.js`).
- Web lớp học (ASP.NET Core) là nơi duy nhất cấp quyền:
  - Ký mã truy cập JWT HS256 bằng `LiveKit:ApiSecret` với quyền `roomJoin` / `roomAdmin` / `roomRecord` (`hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:44-63`).
  - Gọi API quản trị phòng và Egress qua Twirp `POST {UrlMayChu}/twirp/livekit.{dichVu}/{phuongThuc}` (`hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:28-43`).
  - LiveKit không tự tạo phòng (`hoc-online/livekit/livekit.yaml:19`); phòng chính `lop-{lopId:N}`, phòng nhóm `lop-{lopId:N}-n{so}` (`hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:10-11`).
- Khoá thử bị từ chối: ngoài môi trường Development, `ApiSecret` ngắn hơn 32 ký tự hoặc bằng `secret` thì web dừng (`hoc-online/src/CodeDream.HocOnline/Program.cs:111-123`). `scripts/codedream.py` tự sinh khoá LiveKit (`hoc-online/README.md:86-88`).
- Hai cách chạy LiveKit:
  - Tại chỗ: tín hiệu 7880 chỉ nghe `127.0.0.1`, media 7881/tcp, 7882/udp mở mọi địa chỉ (`hoc-online/livekit/compose.yaml:29-31`).
  - Trên VPS (cách đang dùng theo README): LiveKit chạy trên VPS; máy trung tâm giữ đường hầm SSH (7880, redis 6379) và egress ghi hình (`hoc-online/livekit/compose.vps.yaml:1-7`, `hoc-online/README.md:152-163`). `scripts/codedream.py` chọn chế độ VPS khi có `LIVEKIT_VPS` trong `hoc-online/livekit/.env` (`scripts/codedream.py:301-308`).
- Ghi hình: Egress `RoomComposite` bố cục `speaker`, file MP4 ghi về `hoc-online/livekit/ghi-hinh/<thương hiệu>/<lớp>/…` trên máy trung tâm (`hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:167-172`, `hoc-online/livekit/compose.yaml:50-51`).
- Hai thương hiệu dùng chung một LiveKit (tên phòng là Guid lớp nên không trùng) (`hoc-online/docs/thiet-ke.md:318`).

## Các phương án đã cân nhắc

README nhắc LiveKit Cloud như lựa chọn thay cho VPS tự cài (`hoc-online/README.md:137`, `hoc-online/README.md:144`). Không có ghi chép so sánh với các nền tảng họp khác. ⚠️ Cần xác nhận.

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **LiveKit tự cài, máy chủ phương tiện trên VPS** (đang dùng) | Tự kiểm soát phòng, quyền, ghi hình; gắn chặt với QLĐT | Phải tự vận hành VPS, đường hầm SSH, khoá LiveKit |
| LiveKit Cloud | Có sẵn egress, không cần VPS | Tính phí theo phút (theo `hoc-online/README.md:144`) |

## Hệ quả

- Thêm thành phần vận hành: Docker trên máy trung tâm, VPS, đường hầm SSH, khoá LiveKit. Script cài Windows không tự bật LiveKit; `chay-server.ps1` giả định đường hầm VPS đã chạy (`hoc-code/trien-khai/chay-server.ps1:82-90`).
- Hình, tiếng của học sinh (trẻ em) đi qua VPS bên ngoài trung tâm; README ghi VPS là Oracle Cloud Always Free ở Singapore (`hoc-online/README.md:161`). Việc chuyển dữ liệu cá nhân ra nước ngoài theo Luật Bảo vệ dữ liệu cá nhân 2025 và NĐ 13/2023/NĐ-CP **cần pháp chế xác nhận**.
- Bản ghi không chứa camera/màn hình học sinh **chỉ vì** trình duyệt học sinh tự đặt quyền xem cho egress là chỉ mic (`hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-354`); máy chủ không lọc track khi ghi. Rủi ro được ghi ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).
- Web lớp học nghe ở mọi địa chỉ (`scripts/codedream.py:938-939`) và không có bộ lọc mạng như web học code ([ADR-0006](0006-truy-cap-qua-tailscale.md)).

## Nguồn

- Commit `fca9bc2` (2026-11-23, "Lớp học online (LiveKit)…"), `683fb47` (2026-11-25, "…lớp online: thư mục lớp, LiveKit trên VPS").
- `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:44-127`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:26-46`.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này, và đã so sánh LiveKit với giải pháp nào khác (Zoom, Google Meet, Jitsi…)? | Chủ dự án | Hồ sơ ADR |
| 2 | Đưa hình, tiếng của học sinh qua VPS ở Singapore có cần thủ tục chuyển dữ liệu ra nước ngoài không? | Pháp chế | Tuân thủ dữ liệu cá nhân trẻ em |
| 3 | Đã thử thật (e2e) rằng bản ghi `speaker` không chứa camera học sinh khi học sinh nói chưa? | Người phát triển | Nội dung dữ liệu trong bản ghi |
