# ADR-0013: Lớp học online xác thực bằng tài khoản QLĐT, QLĐT quyết ai thuộc lớp nào

- **Trạng thái:** Đã chấp nhận (mở rộng [ADR-0001](0001-dung-tai-khoan-qldt.md) cho HocOnline)
- **Ngày:** 2026-11-23 (ghi lại 2026-12-02)
- **Hệ thống:** HocOnline, QLĐT
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Lớp học online cần biết ai là học sinh, ai là thầy cô, và ai thuộc lớp nào. Theo thiết kế, bản 1 dùng mật khẩu giáo viên chung và kho lớp trong bộ nhớ; bản 2 trở đi bỏ cách đó (`hoc-online/docs/thiet-ke.md:26`). Web học code đã dùng tài khoản QLĐT ([ADR-0001](0001-dung-tai-khoan-qldt.md)).

## Quyết định

- Đăng nhập `POST /api/dang-nhap` của lớp học online chuyển tài khoản, mật khẩu sang `POST /api/v1/auth/login` của QLĐT, không lưu mật khẩu (`hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-38`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`).
- Vai trò đổi từ QLĐT giống web học code: `admin` → `quan-tri`; `giao_vien`, `tro_giang`, `quan_ly` → `thay-co`; `hoc_sinh` → `hoc-sinh`; vai trò khác bị từ chối 403 (`hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:11-16`). Học sinh phải gắn với học viên trong QLĐT (`hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:42-56`).
- Ai thuộc lớp nào do QLĐT trả qua `GET /api/v1/tich-hop/hoc-code/hoc-sinh/{id}` và `GET /api/v1/tich-hop/hoc-code/nguoi-day/{id}/lop` (header `X-Tich-Hop-Key`, [ADR-0014](0014-khoa-tich-hop-may-chu.md)); lớp không có trong danh sách → 404, lớp không học online → 403 (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:64-82`). Kết quả giữ đệm `Qldt:GiuBoNhoGiay` (mặc định 120 giây) (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14`).
- Cookie riêng của lớp học online (`hoc-online-<thương hiệu>`), HttpOnly, SameSite=Lax; "Ghi nhớ" → 30 ngày trượt hạn, không ghi nhớ → cookie phiên tối đa 12 giờ (`hoc-online/src/CodeDream.HocOnline/Program.cs:94-105`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:59-66`). Khoá ký cookie lưu ra đĩa (`hoc-online/src/CodeDream.HocOnline/Program.cs:91-93`).
- Chặn dò mật khẩu riêng: tối đa 30 lần mỗi IP và 10 lần mỗi tài khoản trong 10 phút, giữ trong bộ nhớ (`hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13`).
- QLĐT là nơi lưu kết quả: lớp học online gửi điểm danh và giờ vào lớp của người dạy về QLĐT qua `POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online` và `POST /api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop` (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:236`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:244`). QLĐT tạo link cố định `{HOC_ONLINE_URL}/lop/{lopId}` cho lớp (`qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:36-42`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Mật khẩu giáo viên chung, lớp trong bộ nhớ (bản 1, theo `hoc-online/docs/thiet-ke.md:26`) | Không phụ thuộc QLĐT | Không biết học sinh là ai; mất lớp khi khởi động lại |
| **Tài khoản QLĐT, QLĐT quyết lớp** | Một tài khoản cho học code và học online; danh sách lớp đúng theo QLĐT | Phụ thuộc QLĐT luôn chạy; thêm một hệ thống thấy mật khẩu khi chuyển tiếp |
| OIDC với QLĐT làm IdP | Không hệ thống nào ngoài QLĐT thấy mật khẩu | QLĐT chưa hỗ trợ (như [ADR-0001](0001-dung-tai-khoan-qldt.md)) |

## Hệ quả

- QLĐT ngừng thì không ai vào được lớp online, và điểm danh không đồng bộ được (lớp học online có hàng đợi gửi lại, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:455`).
- Hai hệ thống (web học code, lớp học online) cùng chuyển tiếp mật khẩu sang QLĐT, mỗi bên có bộ đếm đăng nhập sai riêng, khác ngưỡng (web học code 10 lần / IP / 10 phút, [ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)). Kẻ dò mật khẩu có thể thử song song trên cả hai.
- Cookie đặt `Secure` theo yêu cầu (`SameAsRequest`), nên qua HTTP thường thì cookie không có cờ `Secure` (`hoc-online/src/CodeDream.HocOnline/Program.cs:100`).
- Thay đổi vai trò hay lớp trong QLĐT có hiệu lực chậm tối đa 120 giây do bộ đệm.

## Nguồn

- Commit `fca9bc2` (2026-11-23, "…đăng nhập QLĐT…"), `8669dd8` (2026-11-23, "QLĐT: nối với lớp học online — tự tạo và gán link học online, API lịch buổi và điểm danh từ lớp online"), `fcbedfa` (2026-11-25, giờ vào lớp của GV).
- `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-70`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:62-82`.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Có cần một giới hạn đăng nhập sai chung ở QLĐT (thay vì mỗi hệ thống tự đếm) không? | Trưởng nhóm phát triển | Chống dò mật khẩu học sinh |
