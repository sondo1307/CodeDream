# Import hàng loạt từ Excel

QLĐT nhận file Excel (.xlsx, hoặc .csv UTF-8) để thêm nhiều dữ liệu một lần ở 4 trang:

| Trang | Nút | File mẫu | Ai được dùng |
|---|---|---|---|
| Học viên | Import Excel | [`hoc-vien.xlsx`](../src/CodeDream.Ui/wwwroot/mau-import/hoc-vien.xlsx) | người có quyền thêm học viên |
| Nhân sự → tab Giáo viên | Import Excel | [`giao-vien.xlsx`](../src/CodeDream.Ui/wwwroot/mau-import/giao-vien.xlsx) | Admin |
| Nhân sự → tab Nhân sự công ty | Import Excel | [`nhan-su.xlsx`](../src/CodeDream.Ui/wwwroot/mau-import/nhan-su.xlsx) | Admin |
| Lớp học | Import Excel | [`lop-hoc.xlsx`](../src/CodeDream.Ui/wwwroot/mau-import/lop-hoc.xlsx) | người có quyền mở lớp |

## Cách dùng

1. Bấm **Import Excel** → **Tải file mẫu**. Mỗi file có sheet nhập dữ liệu (dòng 1 là tiêu đề, giữ nguyên) và sheet **Hướng dẫn** giải thích từng cột kèm ví dụ.
2. Điền mỗi dòng một bản ghi. Cột có dấu `*` là bắt buộc. Ngày ghi `dd/mm/yyyy`. SĐT, ngày đã để dạng chữ nên không mất số 0 đầu.
3. Chọn file đã điền. Hệ thống **kiểm tra trước và chưa ghi gì**: báo lỗi từng dòng (thiếu cột bắt buộc, sai ngày, SĐT trùng tài khoản đã có, không tìm thấy khoá/giáo viên/cơ sở…).
4. Còn dòng lỗi thì sửa file rồi chọn lại. Hết lỗi thì bấm **Nhập N dòng**.

- Học viên trùng họ tên + ngày sinh với hồ sơ đã có được **bỏ qua** (không tính là lỗi). Mỗi học viên được tự cấp tài khoản web học code.
- Giáo viên / nhân sự: bỏ trống mật khẩu thì hệ thống tự tạo; mật khẩu hiện ngay ở kết quả và ở cột **Tài khoản** trang Nhân sự.
- Lớp học: nhập xong tự **sinh lịch dạy** theo *Lịch học* (vd `T3 18:30-20:30; T5 18:30-20:30`), *Ngày bắt đầu* và số buổi của khoá (lớp học thử: số buổi thử). Không ghi quản lý thì tự giao quản lý đang ít lớp nhất.
- Nên lưu dạng **.xlsx**. Nếu dùng .csv thì chọn "CSV UTF-8" (file CSV thường của Excel Windows cũng đọc được).
- Cả một lần import là **một mục trong Nhật ký thao tác** ("Import lớp học (N dòng)"), mở ra thấy từng bản ghi đã tạo.

## Sửa mẫu

File mẫu sinh bằng script, chạy lại sau khi sửa cột:

```bash
python3 scripts/tao-mau-import.py
```

Tên cột phải khớp với API (`src/CodeDream.Api/Services/NhapDuLieuService.cs`): API so khớp phần chữ trước dấu `(` của tiêu đề, không phân biệt hoa thường/dấu, bỏ dấu `*`.
