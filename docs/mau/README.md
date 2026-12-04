# Biểu mẫu dùng chung

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | CD-MAU-00 |
| Phiên bản | 0.2 (bản đầu cho monorepo; bản 0.1 là ba mẫu cũ trong `hoc-code/docs/mau/`) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án, đại diện giáo viên (chưa có tên) |
| Trạng thái | Bản nháp chờ duyệt |

## Phạm vi

Thư mục này chứa các biểu mẫu để ghi lại công việc quanh hệ sinh thái CodeDream: báo lỗi, yêu cầu thay đổi, nghiệm thu, quyết định kiến trúc, yêu cầu của chủ thể dữ liệu, sự cố dữ liệu cá nhân và đánh giá tác động xử lý dữ liệu. Mỗi mẫu dùng chung cho mọi hệ thống, có trường **Hệ thống** để ghi một hoặc nhiều giá trị sau:

| Ký hiệu | Hệ thống | Mã nguồn |
| --- | --- | --- |
| HC | Web học code, phần chung hai thương hiệu | `hoc-code/` |
| DC | Phần riêng của DeepCode (cùng mã HocCode, khác cấu hình và thương hiệu) | `hoc-code/` (cấu hình `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json`). Cấu hình thương hiệu DeepCode còn có ở `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json` và `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json`. ⚠️ Cần xác nhận: ký hiệu DC có bao trùm cả bản DeepCode của lớp online và web QLĐT không (xem câu hỏi 7) |
| QL | Quản lý đào tạo: API (`qldt/src/CodeDream.Api/`), web Blazor (`qldt/src/CodeDream.Web/`, giao diện dùng chung `qldt/src/CodeDream.Ui/`), ứng dụng di động (`qldt/src/CodeDream.Mobile/`) | `qldt/` |
| HO | Lớp học online | `hoc-online/` |
| TH | Tích hợp giữa các hệ thống, kể cả web tuyển sinh. Thư mục gốc repo chỉ có `hoc-code/`, `hoc-online/`, `qldt/` (cùng `docs/`, `scripts/`, `log/`), không có thư mục mã của web tuyển sinh | Phía HocCode: `hoc-code/src/CodeDream.HocCode/Program.cs:162-165`, `:490` (`POST /api/tich-hop/tuyen-sinh/cham`), `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs`. Phía QLĐT: `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55` (nhóm `/tich-hop/tuyen-sinh`), `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51` (nhóm `/tich-hop/hoc-code`). Phía lớp online (client gọi QLĐT bằng khoá tích hợp): `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:17-18`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:93`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-48` |

Biểu mẫu không đặt mã yêu cầu mới. Khi điền, chỉ dẫn mã đã có trong tài liệu sở hữu (dạng `<HỆ>-<LOẠI>-...-<số>`, ví dụ dạng `<HỆ>-FR-<MODULE>-<số>`): yêu cầu nghiệp vụ ở [01-BRD.md](../01-BRD.md), yêu cầu người dùng ở [02-URD.md](../02-URD.md), yêu cầu chức năng ở các tài liệu [03.x](../03-SRS.md), ca kiểm thử ở [08-ke-hoach-kiem-thu.md](../08-ke-hoach-kiem-thu.md), rủi ro ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md). Bảng đổi mã cũ sang mã mới nằm ở [12-ma-tran-truy-vet.md](../12-ma-tran-truy-vet.md).

## Danh sách biểu mẫu

| Biểu mẫu | Dùng khi | Ai lập | Lưu ở đâu | Tình trạng |
| --- | --- | --- | --- | --- |
| [Báo lỗi](bao-loi.md) | Phát hiện hành vi sai so với yêu cầu | Bất kỳ ai | ⚠️ Cần xác nhận (xem câu hỏi 3) | Cập nhật từ mẫu cũ |
| [Yêu cầu thay đổi](yeu-cau-thay-doi.md) | Muốn thêm, sửa, bỏ một yêu cầu, quyền, API hoặc hạ tầng | Bất kỳ ai; chủ dự án duyệt | như trên | Cập nhật từ mẫu cũ |
| [Biên bản nghiệm thu](bien-ban-nghiem-thu.md) | Kết thúc đợt thí điểm hoặc trước khi phát hành rộng | Trưởng kỹ thuật | như trên | Cập nhật từ mẫu cũ |
| [Bản ghi quyết định kiến trúc (ADR)](../adr/0000-mau.md) | Có quyết định kỹ thuật khó đảo ngược | Người đề xuất | `docs/adr/NNNN-<ten>.md`, mục lục ở [adr/README.md](../adr/README.md) | Giữ nguyên mẫu ở `docs/adr/` |
| [Phiếu yêu cầu của chủ thể dữ liệu](yeu-cau-chu-the-du-lieu.md) | Học sinh, phụ huynh, giáo viên hoặc khách tiềm năng yêu cầu xem, sửa, xoá, rút đồng ý về dữ liệu cá nhân | Người tiếp nhận | ⚠️ Cần xác nhận (câu hỏi 3); không lưu cùng mã nguồn nếu có dữ liệu cá nhân | Mới |
| [Biên bản sự cố dữ liệu cá nhân](bien-ban-su-co-du-lieu.md) | Dữ liệu cá nhân bị lộ, mất, sửa trái phép, hoặc nghi ngờ như vậy | Người phát hiện + trưởng kỹ thuật | như trên | Mới |
| [Phiếu đánh giá tác động xử lý dữ liệu (DPIA tóm tắt)](danh-gia-tac-dong-du-lieu.md) | Trước khi thêm luồng xử lý dữ liệu cá nhân mới, hoặc định kỳ cho từng hệ thống | Trưởng kỹ thuật, cần pháp chế xác nhận | như trên | Mới |

## Quy tắc chung khi điền

1. **Không ghi dữ liệu cá nhân thật** vào phiếu nếu phiếu được lưu trong repo: thay họ tên, số điện thoại, tài khoản bằng mã định danh nội bộ (id học viên, id người dùng). Không ghi mật khẩu dưới bất kỳ hình thức nào.
2. **Không dán bí mật** (khoá API AI, khoá tích hợp, chuỗi kết nối CSDL, nội dung `.env`) vào phiếu, ảnh chụp hay log đính kèm.
3. Khẳng định về hành vi hệ thống trong phiếu phải kèm nguồn `đường/dẫn/từ/gốc/repo:dòng` hoặc ghi "⚠️ Cần xác nhận".
4. Phần pháp lý (Luật Bảo vệ dữ liệu cá nhân 2025, Nghị định 13/2023/NĐ-CP) trong các mẫu chỉ là tóm tắt kỹ thuật; mọi kết luận pháp lý **cần pháp chế xác nhận**.
5. Mã phiếu tự đánh số theo dạng ghi trong từng mẫu (`CR-YYYY-NNN`, `LOI-YYYY-NNN`, `DS-YYYY-NNN`, `SC-YYYY-NNN`, `DPIA-YYYY-NNN`); các dạng này không phải mã yêu cầu và không đưa vào ma trận truy vết.

## Vấn đề mở

| Số | Vấn đề | Nguồn 1 | Nguồn 2 |
| --- | --- | --- | --- |
| 1 | Mẫu biên bản nghiệm thu cũ đối chiếu với "BRD §9" và năm mức kiểm thử L1–L5 của riêng web học code; bộ tài liệu monorepo đang viết lại BRD và kế hoạch kiểm thử nên chưa chắc còn mục và mức đó. Mẫu mới bỏ số mục cố định, chỉ trỏ tới tài liệu | `git show HEAD:hoc-code/docs/mau/bien-ban-nghiem-thu.md` | [01-BRD.md](../01-BRD.md), [08-ke-hoach-kiem-thu.md](../08-ke-hoach-kiem-thu.md) |
| 2 | Mẫu ADR có trường "Hệ thống" nhưng ghi bằng tên đầy đủ (HocCode, DeepCode, QLĐT, HocOnline, Tích hợp), khác ký hiệu HC/DC/QL/HO/TH mà các biểu mẫu trong thư mục này dùng | `docs/adr/0000-mau.md:5` | Bảng ký hiệu ở mục [Phạm vi](#phạm-vi) của README này |

## Câu hỏi mở

| Số | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Người duyệt và người ký các biểu mẫu (chủ dự án, đại diện giáo viên, trưởng kỹ thuật) là ai? | Chủ dự án | Trường "Người duyệt" và khối chữ ký của mọi mẫu |
| 2 | Thời hạn lưu dữ liệu học sinh (ví dụ hết khoá cộng một khoảng thời gian) là bao lâu? ⚠️ Cần xác nhận: các kho dữ liệu có cơ chế tự xoá theo thời hạn nào không (chưa rà hết). Đã thấy một ngoại lệ xoá theo sự kiện, không theo thời hạn: lớp online xoá bảng trắng và chat khi kết thúc lớp (`hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:428-431`) | Chủ dự án, cần pháp chế xác nhận; trưởng kỹ thuật rà kho dữ liệu | Phiếu yêu cầu chủ thể dữ liệu, DPIA |
| 3 | Phiếu đã điền lưu ở đâu (hệ thống theo dõi lỗi, thư mục nội bộ, giấy)? Phiếu về dữ liệu cá nhân có được lưu trong repo không? | Chủ dự án | Mọi mẫu |
| 4 | Ai là đầu mối tiếp nhận yêu cầu của chủ thể dữ liệu và báo cáo sự cố; kênh liên hệ công bố cho phụ huynh là gì? | Chủ dự án | Phiếu yêu cầu chủ thể dữ liệu, biên bản sự cố |
| 5 | Thời hạn phản hồi yêu cầu của chủ thể dữ liệu, thời hạn và cơ quan nhận thông báo sự cố, hồ sơ đánh giá tác động phải nộp ở đâu theo Luật BVDLCN 2025 và NĐ 13/2023? | Pháp chế | Các mẫu dữ liệu cá nhân |
| 6 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM) do chủ dự án quyết định là gì? | Chủ dự án | Mức khẩn trong yêu cầu thay đổi, mức độ sự cố |
| 7 | Ký hiệu DC chỉ áp dụng cho web học code bản DeepCode, hay bao trùm cả cấu hình DeepCode của lớp online và web QLĐT? | Chủ dự án | Trường "Hệ thống" của mọi mẫu |
