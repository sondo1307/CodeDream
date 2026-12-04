# Báo lỗi

Mẫu dùng khi phát hiện hành vi sai so với yêu cầu ở bất kỳ hệ thống nào. Danh sách mẫu và quy tắc chung: [README](README.md).

| Mục | Nội dung |
| --- | --- |
| Mã phiếu | LOI-YYYY-NNN |
| Tiêu đề | Ngắn, nói rõ hiện tượng |
| Hệ thống | ☐ HC (web học code, chung) · ☐ DC (riêng DeepCode) · ☐ QL (QLĐT: ☐ API ☐ web ☐ ứng dụng di động) · ☐ HO (lớp học online) · ☐ TH (tích hợp: ghi rõ bên gọi → bên nhận, kể cả web tuyển sinh) |
| Thương hiệu đang chạy | ☐ CodeDream · ☐ DeepCode |
| Mức độ | Nghiêm trọng · Cao · Trung bình · Thấp (định nghĩa ở [kế hoạch kiểm thử](../08-ke-hoach-kiem-thu.md)) |
| Lỗi có liên quan dữ liệu cá nhân? | ☐ Không · ☐ Có → lập thêm [biên bản sự cố dữ liệu cá nhân](bien-ban-su-co-du-lieu.md) |
| Phiên bản / commit | Nhánh, mã commit của từng hệ thống liên quan |
| Môi trường | ☐ Máy phát triển · ☐ Máy chủ thật; trình duyệt / thiết bị; vào qua localhost / Tailscale / mạng nội bộ |
| Vai trò tài khoản | Xem bảng dưới (không ghi mật khẩu, không ghi tài khoản thật của học sinh) |
| Bài / chương / lớp / buổi liên quan | Ghi mã, không ghi họ tên |
| Người báo, ngày | |

**Vai trò theo hệ thống** (chọn một):

| Hệ thống | Vai trò có trong code | Nguồn |
| --- | --- | --- |
| HC, DC | Học sinh (`hoc-sinh`), Thầy cô (`thay-co`: giáo viên, trợ giảng, quản lý), Quản trị (`quan-tri`: admin QLĐT); tài khoản QLĐT khác không đăng nhập được | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:5-16` |
| HO | Học sinh, Thầy cô, Quản trị (quy đổi từ vai trò QLĐT như HC) | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:5-16` |
| QL | `admin`, `quan_ly`, `sale`, `le_tan_ke_toan`, `giao_vien`, `tro_giang`, `phu_huynh`, `hoc_sinh` | `qldt/src/CodeDream.Shared/Models/User.cs:6-16` |
| TH | Bên gọi là hệ thống (khoá tích hợp) — ghi tên hệ thống gọi, không ghi khoá | — |

## Các bước tái hiện

1.
2.
3.

## Kết quả mong đợi

## Kết quả thực tế

Kèm ảnh chụp, thông báo lỗi, đoạn log. **Không dán dữ liệu cá nhân** (họ tên, số điện thoại, ngày sinh, ảnh khuôn mặt học sinh trong lớp online) và **không dán bí mật** (khoá API, khoá tích hợp, nội dung `.env`); thay bằng mã hoặc che đi.

## Yêu cầu liên quan

Mã yêu cầu / ca kiểm thử đã có trong tài liệu, dạng `<HỆ>-FR-<MODULE>-<số>`, `<HỆ>-TC-<MODULE>-<số>`:

## Xử lý (người sửa điền)

| Mục | Nội dung |
| --- | --- |
| Nguyên nhân | |
| Commit sửa | |
| Ca kiểm thử thêm / sửa | |
| Người kiểm lại, ngày | |
| Trạng thái | Mở · Đang sửa · Chờ kiểm · Đóng · Không sửa (ghi lý do) |
