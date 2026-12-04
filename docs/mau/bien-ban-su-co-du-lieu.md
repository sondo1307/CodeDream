# Biên bản sự cố dữ liệu cá nhân

Mẫu dùng khi dữ liệu cá nhân bị lộ, bị mất, bị sửa hoặc truy cập trái phép, hoặc khi nghi ngờ như vậy (ví dụ: gói chuyển máy bị gửi nhầm, máy chủ bị truy cập lạ, khoá tích hợp bị lộ, tài khoản giáo viên bị chiếm). Danh sách mẫu và quy tắc chung: [README](README.md).

> Nghĩa vụ thông báo cho cơ quan quản lý và cho chủ thể dữ liệu, thời hạn thông báo, nội dung bắt buộc theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP **cần pháp chế xác nhận** (câu hỏi mở 1–2 cuối biên bản). Mẫu này chỉ phục vụ ghi nhận kỹ thuật.

Biên bản đã điền có thể chứa dữ liệu cá nhân và chi tiết lỗ hổng: **không lưu trong repo**.

## A. Thông tin chung

| Mục | Nội dung |
| --- | --- |
| Mã biên bản | SC-YYYY-NNN |
| Thời điểm xảy ra (ước tính) | |
| Thời điểm phát hiện | |
| Người phát hiện, cách phát hiện | |
| Người lập biên bản | |
| Hệ thống | ☐ HC · ☐ DC · ☐ QL (☐ API ☐ web ☐ ứng dụng di động) · ☐ HO · ☐ TH (ghi luồng, kể cả web tuyển sinh) · ☐ Hạ tầng / vận hành |
| Thương hiệu | ☐ CodeDream · ☐ DeepCode |
| Loại sự cố | ☐ Lộ (truy cập / tiết lộ trái phép) · ☐ Mất / không khôi phục được · ☐ Sửa trái phép · ☐ Lộ bí mật (khoá, mật khẩu) · ☐ Khác |
| Trạng thái | Đang xử lý · Đã khống chế · Đã đóng |

## B. Dữ liệu bị ảnh hưởng

| Mục | Nội dung |
| --- | --- |
| Nhóm chủ thể | ☐ Học sinh (☐ có trẻ em) · ☐ Phụ huynh · ☐ Giáo viên / trợ giảng · ☐ Nhân viên · ☐ Khách tiềm năng |
| Số chủ thể ước tính | |
| Loại dữ liệu | ☐ Họ tên, liên hệ · ☐ Ngày sinh, trường · ☐ Tài khoản / mật khẩu · ☐ Ngân hàng, số tài khoản · ☐ Code, câu hỏi, bài nộp · ☐ Ảnh, video, âm thanh lớp online · ☐ Nhật ký thao tác · ☐ Khác |
| Kho bị ảnh hưởng | Ghi theo danh sách kho ở [phiếu yêu cầu của chủ thể dữ liệu, mục C](yeu-cau-chu-the-du-lieu.md#c-danh-sách-kho-cần-rà-soát) |
| Dữ liệu có được mã hoá khi bị lộ không? | |

Gợi ý kiểm tra (Đã làm trong code, dùng khi đánh giá phạm vi):

| Điểm cần nghĩ tới | Nguồn |
| --- | --- |
| Gói chuyển máy chứa bản `pg_dump` CSDL QLĐT, tạo bằng `tar` với `umask 077`, không mã hoá nội dung; script cảnh báo chỉ chép bằng USB/AirDrop/scp | `hoc-code/trien-khai/dong-goi-tu-mac.sh:15`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-92`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:128` |
| Nhật ký thao tác QLĐT ghi người, IP, giá trị cũ/mới; dùng để tra ai đã sửa gì. Chỉ `admin` xem | `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:22-33` |
| Đăng nhập QLĐT thành công được ghi nhật ký | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:21-26` |
| Log dịch vụ khi chạy bằng script điều khiển được ghi nối tiếp vào file | `scripts/codedream.py:1079-1080` |

## C. Diễn biến

| Thời điểm | Sự việc | Người |
| --- | --- | --- |
| | | |

## D. Khống chế và khắc phục

| Việc | Đã làm? | Người, thời điểm |
| --- | --- | --- |
| Ngắt truy cập / tắt dịch vụ bị ảnh hưởng | | |
| Đổi khoá, mật khẩu bị lộ (khoá tích hợp, khoá API AI, JWT, mật khẩu CSDL, mật khẩu admin) | | |
| Khoá tài khoản bị chiếm | | |
| Thu hồi, xoá bản sao bị lộ | | |
| Khôi phục dữ liệu từ bản sao lưu (ghi bản sao lưu nào) | | |
| Lưu giữ bằng chứng (log, nhật ký, ảnh chụp) | | |

## E. Đánh giá và thông báo

| Mục | Nội dung |
| --- | --- |
| Mức độ nghiêm trọng (đánh giá kỹ thuật) | Thấp · Trung bình · Cao |
| Có phải thông báo cơ quan quản lý? Thời hạn? | ⚠️ Cần xác nhận (pháp chế, câu hỏi mở 1) |
| Có phải thông báo chủ thể dữ liệu / phụ huynh? | ⚠️ Cần xác nhận (pháp chế, câu hỏi mở 2) |
| Đã thông báo cho ai, lúc nào, hình thức | |

## F. Nguyên nhân và phòng ngừa

| Mục | Nội dung |
| --- | --- |
| Nguyên nhân gốc | |
| Rủi ro liên quan trong [sổ rủi ro](../10-bao-mat-va-rui-ro.md) (mã dạng `<HỆ>-RR-<số>`) | |
| Biện pháp phòng ngừa (lập [yêu cầu thay đổi](yeu-cau-thay-doi.md) nếu cần sửa hệ thống) | |
| Hạn hoàn thành | |

| Vai trò | Họ tên | Ký, ngày |
| --- | --- | --- |
| Người lập | | |
| Trưởng kỹ thuật | | |
| Chủ dự án | | |

## Câu hỏi mở

| Số | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Khi nào phải thông báo sự cố cho cơ quan quản lý, gửi cho cơ quan nào, trong thời hạn bao lâu và với nội dung gì theo Luật BVDLCN 2025 và NĐ 13/2023? | Pháp chế | Mục E |
| 2 | Khi nào phải thông báo cho chủ thể dữ liệu (với học sinh là trẻ em: cho phụ huynh), bằng kênh nào? | Pháp chế, chủ dự án | Mục E |
| 3 | Ai là đầu mối nhận báo sự cố ngoài giờ, và ai có quyền quyết định tắt dịch vụ? | Chủ dự án | Mục D |
| 4 | Có bản sao lưu định kỳ nào ngoài gói chuyển máy thủ công để khôi phục khi mất dữ liệu không? | Vận hành | Mục D |
