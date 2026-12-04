# ADR-0001: Dùng tài khoản và vai trò của QLĐT

- **Trạng thái:** Đã chấp nhận. Mở rộng cho lớp học online bởi [ADR-0013](0013-hoc-online-xac-thuc-qldt.md)
- **Ngày:** 2026-11 (ghi lại 2026-11-18; cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode, QLĐT
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Trung tâm đã quản lý học viên, lớp, giáo viên, trợ giảng trên QLĐT. Thêm một kho tài khoản riêng nghĩa là thầy cô phải tạo tài khoản hai lần, dữ liệu lớp lệch nhau, và thêm một nơi lưu mật khẩu.

## Quyết định

- Web học code xác thực bằng API `POST /api/v1/auth/login` của QLĐT (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:71`), rồi tự cấp cookie phiên bền 7 ngày, trượt hạn (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23-54`, `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`).
- Vai trò lấy từ `vai_tros` của QLĐT: `admin` → quản trị; `giao_vien`, `tro_giang`, `quan_ly` → thầy cô; `hoc_sinh` → học sinh; vai trò khác không vào được (`hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16`).
- Lớp, người dạy, hồ sơ học viên luôn hỏi QLĐT qua nhóm API `/api/v1/tich-hop/hoc-code/*`, khoá bằng header `X-Tich-Hop-Key` (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:58-59`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:129`). Cơ chế khoá này được ghi riêng ở [ADR-0014](0014-khoa-tich-hop-may-chu.md).
- Danh sách lớp của người dạy được giữ đệm 2 phút (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:96`).
- QLĐT tự cấp tài khoản học code (vai trò `hoc_sinh`) khi thêm học viên (`qldt/src/CodeDream.Api/Services/HocVienService.cs:46-47`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:9-35`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Kho tài khoản riêng | Độc lập | Trùng lặp, lệch dữ liệu |
| SSO chuẩn (OIDC) với QLĐT làm IdP | Chuẩn, mở rộng tốt | QLĐT chưa hỗ trợ, tốn công |
| **Gọi API đăng nhập của QLĐT** | Nhanh, một nguồn sự thật | Phụ thuộc QLĐT luôn chạy; web học code thấy mật khẩu khi chuyển tiếp |

## Hệ quả

- QLĐT ngừng thì không ai đăng nhập được web học code. Rủi ro này được ghi trong sổ rủi ro ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).
- Phân quyền theo lớp chính xác theo QLĐT, kể cả khi đổi giáo viên (chậm tối đa 2 phút do bộ đệm).
- Từ 2026-11-23, lớp học online cũng dùng đúng cách này ([ADR-0013](0013-hoc-online-xac-thuc-qldt.md)): hiện có hai hệ thống chuyển tiếp mật khẩu sang QLĐT. Phương án OIDC ở bảng trên vẫn là hướng xem lại (**Đề xuất**, chưa có trong code).
- Mật khẩu mặc định khi QLĐT cấp tài khoản học code là `123456` và được lưu rõ trong hồ sơ học viên để thầy cô đưa cho học sinh (`qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:9-13`). Rủi ro này thuộc sổ rủi ro ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).

## Nguồn

- Đăng nhập: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23-54`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:69-76`.
- Cookie: `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`.
- Cấp tài khoản: `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:20-35`.
- Commit: `77d0033` (2026-11-13, "Tự cấp tài khoản học code cho học viên").

## Ghi chú cập nhật 2026-12-02

Quyết định không đổi. Đã thêm nguồn tính từ gốc repo, đổi đường dẫn API sang dạng đầy đủ `/api/v1/...`, bỏ mã rủi ro kiểu cũ (`RK-xx`) và trỏ sang sổ rủi ro mới.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này (chủ dự án, ngày quyết định chính xác)? | Chủ dự án | Hồ sơ ADR |
