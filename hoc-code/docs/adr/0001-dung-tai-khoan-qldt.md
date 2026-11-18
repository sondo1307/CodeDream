# ADR-0001: Dùng tài khoản và vai trò của QLĐT

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18)

## Bối cảnh

Trung tâm đã quản lý học viên, lớp, giáo viên, trợ giảng trên QLĐT. Thêm một kho tài khoản riêng nghĩa là thầy cô phải tạo tài khoản hai lần, dữ liệu lớp lệch nhau, và thêm một nơi lưu mật khẩu.

## Quyết định

- Web học code xác thực bằng API `/auth/login` của QLĐT, rồi tự cấp cookie phiên 7 ngày.
- Vai trò, lớp, người dạy, học viên luôn hỏi QLĐT qua nhóm API `/tich-hop/hoc-code/*` (khoá `X-Tich-Hop-Key`), đệm danh sách lớp 2 phút.
- QLĐT tự cấp tài khoản học code khi thêm học viên.

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Kho tài khoản riêng | Độc lập | Trùng lặp, lệch dữ liệu |
| SSO chuẩn (OIDC) với QLĐT làm IdP | Chuẩn, mở rộng tốt | QLĐT chưa hỗ trợ, tốn công |
| **Gọi API đăng nhập của QLĐT** | Nhanh, một nguồn sự thật | Phụ thuộc QLĐT luôn chạy; web học code thấy mật khẩu khi chuyển tiếp |

## Hệ quả

- QLĐT ngừng → không ai đăng nhập được (RK-09).
- Phân quyền theo lớp chính xác theo QLĐT, kể cả khi đổi giáo viên.
- Khi có thêm hệ thống dùng chung tài khoản, cân nhắc chuyển sang OIDC.
