# Phiếu đánh giá tác động xử lý dữ liệu cá nhân (DPIA tóm tắt)

Mẫu dùng trước khi thêm một luồng xử lý dữ liệu cá nhân mới (ví dụ gửi dữ liệu cho nhà cung cấp mới, ghi hình, nhận diện, tích hợp hệ thống mới), hoặc định kỳ cho từng hệ thống. Danh sách mẫu và quy tắc chung: [README](README.md).

> Đây là bản tóm tắt kỹ thuật, **không phải** hồ sơ đánh giá tác động chính thức. Hình thức, nội dung bắt buộc, nơi nộp và thời hạn của hồ sơ đánh giá tác động theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP **cần pháp chế xác nhận** (câu hỏi mở 1). Pháp chế dùng phiếu này làm đầu vào.

## A. Thông tin chung

| Mục | Nội dung |
| --- | --- |
| Mã phiếu | DPIA-YYYY-NNN |
| Ngày lập, phiên bản phiếu | |
| Người lập | |
| Hệ thống | ☐ HC · ☐ DC · ☐ QL · ☐ HO · ☐ TH (ghi luồng, kể cả web tuyển sinh) |
| Tên hoạt động xử lý | |
| Yêu cầu thay đổi liên quan | Mã `CR-YYYY-NNN` (nếu có, xem [mẫu](yeu-cau-thay-doi.md)) |
| Trạng thái hoạt động | ☐ Đã làm (có trong code, ghi nguồn) · ☐ Đề xuất (chưa có) |

## B. Mô tả xử lý

| Mục | Nội dung | Nguồn (`đường/dẫn:dòng` nếu Đã làm) |
| --- | --- | --- |
| Mục đích | | |
| Nhóm chủ thể (học sinh, có trẻ em?; phụ huynh; giáo viên; nhân viên; khách tiềm năng) | | |
| Loại dữ liệu (thông thường / nhạy cảm, ví dụ hình ảnh khuôn mặt, dữ liệu trẻ em, tài chính) | | |
| Nguồn thu thập | | |
| Nơi lưu (kho, máy chủ, thư mục) | | |
| Bên nhận (nội bộ, nhà cung cấp AI, Zalo, Google Drive, web tuyển sinh...) | | |
| Chuyển ra nước ngoài? | | |
| Thời hạn lưu, cách xoá | | |
| Cơ sở xử lý (đồng ý, hợp đồng...) | cần pháp chế xác nhận | |
| Ai được truy cập (đối chiếu [ma trận phân quyền](../04-ma-tran-phan-quyen.md)) | | |

## C. Đánh giá rủi ro

| Rủi ro đối với chủ thể | Khả năng (Thấp / TB / Cao) | Ảnh hưởng (Thấp / TB / Cao) | Biện pháp Đã làm (nguồn) | Biện pháp Đề xuất | Mã rủi ro trong [sổ rủi ro](../10-bao-mat-va-rui-ro.md) (`<HỆ>-RR-<số>`) |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

Gợi ý câu hỏi: dữ liệu có tối thiểu chưa; có thể ẩn danh / bỏ định danh trước khi gửi đi không; truyền và lưu có mã hoá không; có nhật ký truy cập không; có xoá được theo yêu cầu của chủ thể dữ liệu không ([phiếu yêu cầu](yeu-cau-chu-the-du-lieu.md)); có sao lưu không; khi lộ thì xử lý theo [biên bản sự cố](bien-ban-su-co-du-lieu.md).

## D. Kết luận

| Mục | Nội dung |
| --- | --- |
| Rủi ro còn lại | Chấp nhận được · Chấp nhận có điều kiện · Không chấp nhận |
| Điều kiện / việc phải làm trước khi triển khai | |
| Ý kiến pháp chế | |
| Ngày xem lại | |

| Vai trò | Họ tên | Ký, ngày |
| --- | --- | --- |
| Người lập | | |
| Pháp chế | | |
| Chủ dự án | | |

## Phụ lục: các hoạt động xử lý đã có trong code (gợi ý lập phiếu)

Danh sách dưới đây là "Đã làm" tại thời điểm viết mẫu, chỉ để nhắc các hoạt động nên có phiếu riêng; chưa phải đánh giá. Chi tiết dữ liệu ở [thiết kế dữ liệu](../06-thiet-ke-du-lieu.md), chi tiết rủi ro ở [sổ rủi ro](../10-bao-mat-va-rui-ro.md).

| Hệ thống | Hoạt động | Dữ liệu (theo code) | Nguồn |
| --- | --- | --- | --- |
| HC, DC | Trợ giảng AI gửi nội dung cho nhà cung cấp AI bên ngoài (cấu hình sẵn địa chỉ Google Gemini, Groq, OpenRouter, OpenAI; có thêm bộ kết nối Claude) | Kết quả chấm, thông báo lỗi, code, bậc gợi ý, nhóm tuổi, câu hỏi tự gõ | `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:126-137`, `hoc-code/src/CodeDream.HocCode/appsettings.json:17`, `hoc-code/src/CodeDream.HocCode/appsettings.json:26`, `hoc-code/src/CodeDream.HocCode/appsettings.json:31`, `hoc-code/src/CodeDream.HocCode/appsettings.json:36`, `hoc-code/src/CodeDream.HocCode/AI/ClaudeProvider.cs:1` |
| HO | Ghi hình lớp online | File ghi hình lưu ở thư mục cấu hình, mặc định `../../livekit/ghi-hinh/CodeDream` | `hoc-online/src/CodeDream.HocOnline/CauHinh/CauHinhChung.cs:7`, `hoc-online/src/CodeDream.HocOnline/Program.cs:70` |
| HO | Giám sát AI: phân loại màn hình và camera trong trình duyệt học sinh; gửi lên máy chủ nhãn và số, gửi một ảnh màn hình khi máy chủ đã tạo cảnh báo; camera chỉ gửi tóm tắt số đếm | Nhãn phân loại, chỉ số; ảnh màn hình khi có cảnh báo | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:4-9`, `POST /api/lop/{id}/ai/man-hinh` (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:23`), `POST /api/lop/{id}/ai/man-hinh/{maMau}/anh` (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:33`) |
| HO | Ảnh kiểm tra đột xuất (màn hình hoặc camera) | Ảnh JPEG | `POST /api/lop/{id}/anh` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:197`), kho `hoc-online/src/CodeDream.HocOnline/Program.cs:62` |
| QL | Hồ sơ học viên | Họ tên, ngày sinh..., mật khẩu web học code lưu dạng chuỗi | `qldt/src/CodeDream.Shared/Models/Student.cs:20-21`, `qldt/src/CodeDream.Shared/Models/Student.cs:43` |
| QL | Nhắn tin tự động qua Zalo tới phụ huynh, học sinh, giáo viên | Nội dung tin, Zalo user id | `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:473-495` |
| TH | Web tuyển sinh gửi khách tiềm năng vào QLĐT | Tên, tên phụ huynh, số điện thoại, tuổi, địa chỉ, trình độ, điểm và kết quả bài test | `POST /api/v1/tich-hop/tuyen-sinh/lead` (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:93`), trường dữ liệu `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:26-40` |

## Câu hỏi mở

| Số | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Hệ sinh thái có thuộc diện phải lập hồ sơ đánh giá tác động xử lý dữ liệu cá nhân (và hồ sơ chuyển dữ liệu ra nước ngoài khi gửi cho nhà cung cấp AI) không; mẫu, nơi nộp, thời hạn? | Pháp chế | Toàn bộ phiếu |
| 2 | Hình ảnh khuôn mặt học sinh trong ghi hình, ảnh kiểm tra camera, và dữ liệu trẻ em có được xếp là dữ liệu nhạy cảm không; cần đồng ý của ai? | Pháp chế | Mục B, C |
| 3 | Thời hạn lưu cho từng loại dữ liệu (file ghi hình, ảnh kiểm tra, bài nộp, hội thoại trợ giảng, nhật ký, lead) là bao lâu? | Chủ dự án, cần pháp chế xác nhận | Mục B |
| 4 | Đã có hợp đồng hoặc điều khoản xử lý dữ liệu với các nhà cung cấp AI, Zalo, Google chưa; dữ liệu được lưu ở vùng nào? | Chủ dự án, pháp chế | Mục B, phụ lục |
| 5 | Nhà cung cấp AI nào đang thực sự được bật trên máy chủ thật (code cấu hình sẵn nhiều nhà cung cấp)? | Vận hành | Phụ lục |
