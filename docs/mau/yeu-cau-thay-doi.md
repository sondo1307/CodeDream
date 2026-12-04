# Yêu cầu thay đổi (Change Request)

Mẫu dùng khi muốn thêm, sửa, bỏ một yêu cầu, quyền, API, dữ liệu hoặc hạ tầng. Danh sách mẫu và quy tắc chung: [README](README.md).

| Mục | Nội dung |
| --- | --- |
| Mã | CR-YYYY-NNN |
| Ngày đề xuất | |
| Người đề xuất | |
| Hệ thống bị ảnh hưởng | ☐ HC · ☐ DC · ☐ QL · ☐ HO · ☐ TH (ghi rõ luồng tích hợp, có ảnh hưởng web tuyển sinh không) |
| Thương hiệu | ☐ Cả hai · ☐ Chỉ CodeDream · ☐ Chỉ DeepCode |
| Loại | Tính năng mới · Đổi hành vi · Đổi quyền · Đổi API · Đổi dữ liệu · Nội dung bài · Hạ tầng · Xử lý dữ liệu cá nhân |
| Mức khẩn | Thấp · Trung bình · Cao · Khẩn |

## 1. Nội dung thay đổi

Mô tả điều muốn thay đổi, bằng lời của người dùng.

## 2. Lý do / lợi ích

Gắn với mục tiêu nghiệp vụ nào trong [BRD](../01-BRD.md) (ghi mã dạng `<HỆ>-BR-<số>`).

## 3. Phân tích ảnh hưởng

| Hạng mục | Ảnh hưởng (có / không, mô tả) |
| --- | --- |
| Yêu cầu: mã bị thêm / sửa / bỏ trong [URD](../02-URD.md), [SRS](../03-SRS.md) | |
| Ma trận phân quyền của từng hệ thống ([04](../04-ma-tran-phan-quyen.md)): tầng mạng, chức năng, API, dữ liệu | |
| Dữ liệu ([06](../06-thiet-ke-du-lieu.md)): thư mục dữ liệu web học code / lớp online, bảng PostgreSQL QLĐT; cần chuyển đổi, migration? | |
| API ([07](../07-dac-ta-api.md)): có phá vỡ bên gọi khác không (web tuyển sinh, QLĐT, web học code, lớp online, ứng dụng di động)? | |
| Cấu hình, biến môi trường, khoá tích hợp | |
| Chi phí AI (trợ giảng web học code, giám sát lớp online) | |
| Bảo mật, dữ liệu cá nhân ([10](../10-bao-mat-va-rui-ro.md)); có cần [DPIA](danh-gia-tac-dong-du-lieu.md)? | |
| Triển khai, vận hành ([09](../09-trien-khai-van-hanh.md)) | |
| Kiểm thử cần thêm ([08](../08-ke-hoach-kiem-thu.md)) | |
| Ma trận truy vết cần cập nhật ([12](../12-ma-tran-truy-vet.md)) | |
| Ước lượng công | |

## 4. Quyết định

| Mục | Nội dung |
| --- | --- |
| Kết quả | Duyệt · Hoãn · Từ chối |
| Người duyệt | |
| Ngày | |
| Cần ADR? | ☐ Không · ☐ Có → [mẫu ADR](../adr/0000-mau.md) |
| Ghi chú | |
