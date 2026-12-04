# Phiếu yêu cầu của chủ thể dữ liệu

Mẫu dùng khi học sinh, phụ huynh, giáo viên, nhân viên hoặc khách tiềm năng (lead từ web tuyển sinh) yêu cầu được biết, xem, nhận bản sao, sửa, xoá, hạn chế xử lý hoặc rút lại đồng ý đối với dữ liệu cá nhân của mình (hoặc của con mình). Danh sách mẫu và quy tắc chung: [README](README.md).

> Phần pháp lý dưới đây chỉ là tóm tắt kỹ thuật. Quyền của chủ thể dữ liệu, thời hạn phản hồi, cách xác minh người đại diện cho trẻ em theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP **cần pháp chế xác nhận** (câu hỏi mở 1–3 cuối phiếu).

Phiếu đã điền chứa dữ liệu cá nhân: **không lưu trong repo**.

## A. Tiếp nhận

| Mục | Nội dung |
| --- | --- |
| Mã phiếu | DS-YYYY-NNN |
| Ngày nhận, kênh nhận | |
| Người tiếp nhận | |
| Người yêu cầu | Họ tên, quan hệ với chủ thể (chính chủ · cha / mẹ / người giám hộ · khác) |
| Chủ thể dữ liệu | ☐ Học sinh · ☐ Phụ huynh · ☐ Giáo viên / trợ giảng · ☐ Nhân viên · ☐ Khách tiềm năng (lead) |
| Chủ thể là trẻ em? | ☐ Có · ☐ Không · ☐ Chưa rõ (QLĐT lưu ngày sinh học viên `qldt/src/CodeDream.Shared/Models/Student.cs:21`, nhưng code không phân loại trẻ em) |
| Định danh nội bộ | id người dùng QLĐT, id học viên, tài khoản học code (không ghi mật khẩu) |
| Cách xác minh danh tính người yêu cầu | |
| Hệ thống liên quan | ☐ HC · ☐ DC · ☐ QL · ☐ HO · ☐ TH (web tuyển sinh) |

## B. Nội dung yêu cầu

| Loại | Chọn | Mô tả cụ thể |
| --- | --- | --- |
| Được biết / xem dữ liệu đang lưu | ☐ | |
| Nhận bản sao dữ liệu | ☐ | |
| Sửa dữ liệu sai | ☐ | |
| Xoá dữ liệu | ☐ | |
| Hạn chế xử lý / phản đối xử lý (ví dụ không gửi tin nhắn Zalo, không ghi hình) | ☐ | |
| Rút lại đồng ý | ☐ | |
| Khác | ☐ | |

## C. Danh sách kho cần rà soát

Đánh dấu từng kho đã kiểm. Đường dẫn và hành vi dưới đây là "Đã làm" (có trong code tại thời điểm viết mẫu); hệ thống thay đổi thì cập nhật theo [thiết kế dữ liệu](../06-thiet-ke-du-lieu.md).

### C.1. Web học code (HC, DC)

Thư mục dữ liệu mặc định `du-lieu` (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:27`), DeepCode dùng `du-lieu-deepcode` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6`).

| Đã kiểm | Kho | Nguồn |
| --- | --- | --- |
| ☐ | `hoi-dap.json` (câu hỏi gửi thầy cô, code, tin nhắn) | `hoc-code/src/CodeDream.HocCode/Program.cs:73` |
| ☐ | `bai-nop/<userId>.jsonl` (code đã nộp) | `hoc-code/src/CodeDream.HocCode/Program.cs:68` |
| ☐ | `phien/` (hội thoại với trợ giảng AI) | `hoc-code/src/CodeDream.HocCode/Program.cs:53` |
| ☐ | `danh-dau/`, `thu-thach/`, `phieu-luu/` (đánh dấu bài, thử thách, tiến độ phiêu lưu) | `hoc-code/src/CodeDream.HocCode/Program.cs:69`, `hoc-code/src/CodeDream.HocCode/Program.cs:71`, `hoc-code/src/CodeDream.HocCode/Program.cs:51` |
| ☐ | `de-thi/lam/<maDe>/<userId>.json` (bài làm đề thi) | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:203-205` |

Lưu ý khi xoá (Đã làm):

- File `phien/` và `bai-nop/` chỉ ghi thêm dòng (`hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:78-83`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:148-153`). Chức năng "xoá lịch sử" trợ giảng chỉ ghi thêm sự kiện `xoa-lich-su` và xoá lịch sử trong bộ nhớ; các dòng cũ vẫn nằm trong file (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:133`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:210-211`).
- Route `DELETE` của web học code chỉ có xoá đề thi, bài trong đề và bản soạn bài; không có route xoá dữ liệu theo học sinh (`hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:58`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:76`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:32`). Xoá theo yêu cầu phải làm tay trên máy chủ — ⚠️ Cần xác nhận: ai được làm và quy trình (câu hỏi mở 4).

### C.2. Lớp học online (HO)

| Đã kiểm | Kho (dưới thư mục dữ liệu lớp online) | Nguồn |
| --- | --- | --- |
| ☐ | `chat/` (tin nhắn lớp) | `hoc-online/src/CodeDream.HocOnline/Program.cs:67` |
| ☐ | `anh/` (ảnh kiểm tra) | `hoc-online/src/CodeDream.HocOnline/Program.cs:62` |
| ☐ | `thu-muc-lop/` (ảnh lưu vào thư mục lớp) | `hoc-online/src/CodeDream.HocOnline/Program.cs:72` |
| ☐ | `buoi/` (giờ vào lớp, có phép) | `hoc-online/src/CodeDream.HocOnline/Program.cs:81` |
| ☐ | `bang/` (bảng trắng) | `hoc-online/src/CodeDream.HocOnline/Program.cs:83` |
| ☐ | `nhan-dien/` (giám sát AI) | `hoc-online/src/CodeDream.HocOnline/Program.cs:36` |
| ☐ | File ghi hình, mặc định `../../livekit/ghi-hinh/CodeDream` tính từ thư mục chạy | `hoc-online/src/CodeDream.HocOnline/CauHinh/CauHinhChung.cs:7`, `hoc-online/src/CodeDream.HocOnline/Program.cs:70` |

### C.3. QLĐT (QL) và tích hợp (TH)

| Đã kiểm | Kho | Nguồn |
| --- | --- | --- |
| ☐ | Bảng `nguoi_dung` (tài khoản, hồ sơ) | `qldt/src/CodeDream.Api/Data/AppDb.cs:85` |
| ☐ | Bảng `hoc_vien` và liên kết `hocvien_phuhuynh` | `qldt/src/CodeDream.Api/Data/AppDb.cs:121`, `qldt/src/CodeDream.Api/Data/AppDb.cs:144` |
| ☐ | Bảng `lead` (khách tiềm năng, kể cả dữ liệu từ web tuyển sinh) | `qldt/src/CodeDream.Api/Data/AppDb.cs:294` |
| ☐ | Bảng `nhat_ky_thao_tac` (nhật ký thao tác) | `qldt/src/CodeDream.Api/Data/AppDb.cs:388` |
| ☐ | Thư mục kho lưu trữ file, mặc định `du-lieu/luu-tru` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76` |
| ☐ | Các bảng khác có dữ liệu học viên (điểm danh, đánh giá, đơn báo nghỉ, tin Zalo...) | [thiết kế dữ liệu QLĐT](../06.2-DL-qldt.md) |

Lưu ý khi xoá (Đã làm):

- Xoá qua EF Core trong QLĐT là **xoá mềm**: bản ghi chỉ được đặt `deleted_at`, vẫn nằm trong CSDL (`qldt/src/CodeDream.Api/Data/AppDb.cs:797-800`, bộ lọc `qldt/src/CodeDream.Api/Data/AppDb.cs:730`).
- `DELETE /api/v1/hoc-vien/{id}` xoá mềm hồ sơ học viên và khoá tài khoản đi kèm (`qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:65-69`, `qldt/src/CodeDream.Api/Services/HocVienService.cs:162-168`). `DELETE /api/v1/phu-huynh/{id}` và `DELETE /api/v1/crm/leads/{id}` cũng gọi `Remove`, tức xoá mềm (`qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:105-109`, `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:43-47`).
- Nhật ký thao tác lưu giá trị cũ và mới của trường bị sửa; chỉ che mật khẩu, mật khẩu học code, mã liên kết Zalo, ảnh QR ngân hàng và cấu hình bí mật (`qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170`). Dữ liệu đã xoá hoặc đã sửa có thể còn trong nhật ký. Chỉ `admin` xem được nhật ký (`qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:22-33`).

### C.4. Ngoài ứng dụng

| Đã kiểm | Nơi | Nguồn |
| --- | --- | --- |
| ☐ | Gói chuyển máy (bản `pg_dump` CSDL QLĐT và dữ liệu) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-92`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:128` |
| ☐ | File log dịch vụ khi chạy bằng script điều khiển | `scripts/codedream.py:1079-1080` |
| ☐ | Bản sao lưu khác, nhà cung cấp AI, Zalo, Google Drive | ⚠️ Cần xác nhận (câu hỏi mở 5) |

## D. Xử lý và trả lời

| Mục | Nội dung |
| --- | --- |
| Kết quả xác minh danh tính | |
| Việc đã làm (theo từng kho ở mục C) | |
| Dữ liệu không xoá được / giữ lại, lý do | |
| Người thực hiện, ngày | |
| Ngày trả lời người yêu cầu, hình thức | |
| Thời hạn phải trả lời | ⚠️ Cần xác nhận (câu hỏi mở 2) |
| Người duyệt | |

## Câu hỏi mở

| Số | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Những quyền nào của chủ thể dữ liệu phải hỗ trợ theo Luật BVDLCN 2025 và NĐ 13/2023, và với học sinh là trẻ em thì ai được thay mặt yêu cầu, xác minh thế nào? | Pháp chế | Mục A, B |
| 2 | Thời hạn phải trả lời từng loại yêu cầu là bao lâu? | Pháp chế | Mục D |
| 3 | Thời hạn lưu dữ liệu học sinh là bao lâu; yêu cầu xoá có được từ chối khi còn trong thời hạn lưu hoặc nghĩa vụ khác (ví dụ chứng từ tài chính)? | Chủ dự án, cần pháp chế xác nhận | Mục D |
| 4 | Ai được xoá tay dữ liệu trên máy chủ (file web học code, lớp online; xoá cứng bản ghi đã xoá mềm và nhật ký trong QLĐT); có quy trình hoặc công cụ chính thức không? | Chủ dự án, vận hành | Mục C, D |
| 5 | Ngoài các kho trong code, dữ liệu cá nhân còn nằm ở đâu (bản sao lưu ngoài code, nhà cung cấp AI, Zalo, Google Drive, web tuyển sinh) và làm sao yêu cầu xoá ở đó? | Chủ dự án, vận hành, pháp chế | Mục C.4 |
