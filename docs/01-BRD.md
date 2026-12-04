# BRD · Tài liệu yêu cầu nghiệp vụ — Hệ sinh thái CodeDream

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | CD-DOC-01-BRD |
| Dự án | Hệ sinh thái CodeDream (monorepo `CodeDream`, nhánh `gop-monorepo`) |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026, vốn chỉ viết cho web học code) |
| Ngày | 2026-12-02 |
| Trạng thái | Bản nháp chờ duyệt |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và đại diện Ban giám đốc (xem [Câu hỏi mở](#câu-hỏi-mở)) |
| Người đọc chính | Ban giám đốc trung tâm (duyệt mục tiêu, phạm vi, chỉ số thành công) |
| Chuẩn tham chiếu | ISO/IEC/IEEE 29148 (phần yêu cầu nghiệp vụ / stakeholder), ISO/IEC 25010 (chất lượng) |
| Tài liệu liên quan | [URD](02-URD.md), [SRS](03-SRS.md), [Kiến trúc](05-kien-truc.md), [Bảo mật – dữ liệu cá nhân – rủi ro](10-bao-mat-va-rui-ro.md), [Ma trận truy vết](12-ma-tran-truy-vet.md), [ADR-0008](adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md) |

## Phạm vi tài liệu

Tài liệu nêu **mục tiêu nghiệp vụ** (vì sao làm, đo thành công bằng gì) cho năm thành phần trong monorepo:

| Tiền tố mã | Hệ thống | Mã nguồn |
| --- | --- | --- |
| HC | Web học code (HocCode), phần chung của hai thương hiệu | `hoc-code/` |
| DC | Phần riêng của thương hiệu DeepCode (cùng mã HocCode, QLĐT, HocOnline; khác cấu hình) | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json`, `scripts/codedream.py` |
| QL | Quản lý đào tạo QLĐT (API PostgreSQL, web Blazor, app di động) | `qldt/` |
| HO | Lớp học online HocOnline (LiveKit, giám sát AI trong trình duyệt) | `hoc-online/` |
| TH | Tích hợp giữa các hệ thống, kể cả web tuyển sinh (web tuyển sinh **không có mã trong repo**, chỉ có API phía HC và QLĐT) | `hoc-code/src/CodeDream.HocCode/Program.cs`, `qldt/src/CodeDream.Api/Endpoints/TichHop*.cs` |

Quy ước trong tài liệu:

- **Đã làm** = có trong code, kèm nguồn `đường/dẫn:dòng` (tính từ gốc repo). **Đề xuất** = chưa có trong code.
- Con số "mục tiêu đo" mà code không chứa (ví dụ "0 sự cố") là **chỉ tiêu do Ban giám đốc quyết**, được đánh dấu ⚠️ Cần xác nhận cho tới khi duyệt.
- Yêu cầu người dùng (UR), chức năng (FR), phi chức năng (NFR), ca kiểm thử (TC), rủi ro (RR) nằm ở tài liệu riêng; liên kết giữa mã BR và các mã đó nằm ở [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md).

## 1. Bối cảnh

CodeDream là trung tâm dạy lập trình cho học sinh phổ thông. Tại thời điểm viết (02/12/2026), toàn bộ phần mềm của trung tâm nằm trong một repo, gồm ba ứng dụng .NET trong một file giải pháp (`CodeDream.slnx:1-16`) và chạy cho **hai thương hiệu** CodeDream và DeepCode từ cùng một bản checkout, chỉ khác cấu hình (`README.md:11-16`, `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:15-26`, `scripts/codedream.py:79-88`).

Tình hình trước các hệ thống (giữ từ bản 1.0, đã đối chiếu lại):

- Học sinh làm bài trên OJ cũ chỉ biết đúng/sai, không được hướng dẫn khi bí; muốn hỏi phải chờ buổi học hoặc nhắn riêng thầy cô. ⚠️ Cần xác nhận: mô tả hiện trạng này lấy từ bản 1.0, không kiểm được bằng code.
- Chatbot AI phổ thông đưa thẳng lời giải nên học sinh chép mà không hiểu (lý do để có cơ chế chặn lộ lời giải ở `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-36`).
- Tài khoản học sinh, lớp, giáo viên đã có trong QLĐT; các web khác dùng lại tài khoản này thay vì có kho tài khoản riêng (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:28-54`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`).

Từ bản 1.0 tới nay hệ sinh thái mở rộng (thông tin từ code):

- QLĐT được viết lại bằng ASP.NET Core + PostgreSQL, có 8 vai trò và ma trận quyền theo module (`qldt/src/CodeDream.Shared/Models/Permission.cs:60-110`), quản lý học viên, lớp, buổi, điểm danh, đánh giá, tài chính, lương, đơn từ, công việc, thông báo, lưu trữ, Zalo OA (`qldt/src/CodeDream.Api/Endpoints/Routes.cs:12-43`).
- Thêm lớp học online HocOnline: video qua máy chủ LiveKit tự cài (`hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:30-43`), điểm danh và giờ vào lớp giáo viên gửi về QLĐT (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:138-142`), giám sát tập trung bằng AI chạy trong trình duyệt học sinh (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:16-22`).
- Web học code có thêm đề thi có giờ, soạn bài trên web, thử thách mỗi ngày, game "Robo phiêu lưu" (bản thử) (`hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:55-62`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:25-44`, `hoc-code/src/CodeDream.HocCode/Program.cs:456-460`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:147-148`).
- Web tuyển sinh (ngoài repo) gửi bài test đầu vào sang web học code để chấm và gửi khách hàng tiềm năng (lead) sang QLĐT (`hoc-code/src/CodeDream.HocCode/Program.cs:487-518`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:91-95`).

## 2. Vấn đề cần giải quyết

| # | Vấn đề | Ảnh hưởng | Hệ thống giải quyết |
| --- | --- | --- | --- |
| P1 | Học sinh bí bài ngoài giờ học không có ai gợi ý | Bỏ bài, mất động lực, tỷ lệ hoàn thành bài thấp | HC |
| P2 | AI phổ thông làm hộ bài | Học sinh không học được tư duy | HC |
| P3 | Thầy cô không thấy quá trình làm bài của học sinh | Không phát hiện sớm em bị hổng kiến thức | HC, TH |
| P4 | Câu hỏi của học sinh rời rạc qua nhiều kênh chat | Thầy cô trả lời thiếu ngữ cảnh (code, kết quả chấm) | HC, TH |
| P5 | Chi phí AI có thể tăng không kiểm soát | Không bền vững về tài chính | HC |
| P6 | Dữ liệu học viên, lớp, buổi, điểm danh, học phí, lương nằm rải rác | Khó vận hành, sai sót khi tính lương / báo phụ huynh | QL |
| P7 | Học online cần lớp video, điểm danh, theo dõi học sinh có tập trung không | Giáo viên không quản được lớp online đông | HO |
| P8 | Tuyển sinh: chấm bài test đầu vào và chuyển khách tiềm năng cho bộ phận tư vấn bằng tay | Chậm, mất lead | TH |
| P9 | Vận hành hai thương hiệu bằng hai bộ mã phải merge qua lại | Tốn công, dễ lệch | DC |

⚠️ Cần xác nhận: P6–P9 được rút ra từ chức năng đã có trong code và từ ADR-0008 (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:7-12`); Ban giám đốc cần xác nhận đây đúng là các vấn đề nghiệp vụ đã đặt ra.

## 3. Các bên liên quan

| Bên liên quan | Vai trò với dự án | Quan tâm chính | Hệ thống | Mức ảnh hưởng |
| --- | --- | --- | --- | --- |
| Ban giám đốc trung tâm | Nhà tài trợ, duyệt BRD và ngân sách | Chất lượng học, chi phí AI, uy tín, tuân thủ dữ liệu trẻ em | Tất cả | Cao |
| Chủ dự án / trưởng kỹ thuật | Quyết định phạm vi, kỹ thuật | Tiến độ, ổn định, bảo trì | Tất cả | Cao |
| Giáo viên, trợ giảng, quản lý lớp | Người dùng; duyệt URD; soạn bài, gợi ý, đề thi; dạy lớp online | Học sinh tự làm được; theo dõi lớp nhẹ nhàng | HC, HO, QL | Cao |
| Học sinh | Người dùng chính | Dễ dùng, được gợi ý nhanh | HC, HO, QL (cổng học sinh) | Cao |
| Phụ huynh | Người dùng QLĐT (cổng phụ huynh); SĐT dùng để khôi phục tài khoản học sinh; nhận báo vắng | Con học hiệu quả, an toàn dữ liệu | QL, HC | Trung bình |
| Lễ tân / kế toán, sale / tư vấn | Người dùng QLĐT | Học phí, công nợ, khách tiềm năng | QL | Trung bình |
| Đội / đơn vị làm web tuyển sinh | Hệ thống ngoài tích hợp | API chấm bài, API lead ổn định | TH | Thấp |
| Nhà cung cấp AI (Google Gemini, Anthropic Claude, API tương thích OpenAI) | Bên thứ ba xử lý câu hỏi và code của học sinh | Điều khoản sử dụng dữ liệu | HC | Trung bình |
| Zalo OA, Google Drive, nhà cung cấp VPS cho LiveKit | Bên thứ ba | Điều khoản, chi phí | QL, HO | Trung bình |
| Cơ quan quản lý / đối tác về dữ liệu học sinh | Người đọc hồ sơ về sau | Tuân thủ Luật BVDLCN 2025, NĐ 13/2023/NĐ-CP | Tất cả | ⚠️ Cần xác nhận |

Nguồn vai trò người dùng: vai trò QLĐT `qldt/src/CodeDream.Shared/Models/Permission.cs:60-110`; ánh xạ vai trò sang HC `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:10-16`, sang HO `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:5-16`. Học sinh xem thông tin của chính mình qua cổng phụ huynh / học sinh: `qldt/src/CodeDream.Api/Services/CongPhService.cs:25-28`. Nhà cung cấp AI: `hoc-code/src/CodeDream.HocCode/appsettings.json:13-44`. VPS cho LiveKit: README mô tả (`hoc-online/README.md:152-171`), và script triển khai có hỗ trợ chế độ LiveKit trên VPS — đặt `LIVEKIT_VPS` trong `hoc-online/livekit/.env` thì dùng `hoc-online/livekit/compose.vps.yaml` (`scripts/codedream.py:60-61`, `scripts/codedream.py:301-308`). ⚠️ Cần xác nhận: VPS có đang được dùng thật hay không.

## 4. Mục tiêu nghiệp vụ

Cột "Mức độ" nói về **cơ chế** phục vụ mục tiêu: Đã làm (có code) hoặc Đề xuất (chưa có). "Mục tiêu đo" chưa có trong code là chỉ tiêu chờ Ban giám đốc duyệt.

### 4.1 Web học code (HC — chung hai thương hiệu)

| Mã | Mục tiêu | Chỉ số đo | Mục tiêu đo | Mức độ | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HC-BR-01 | Học sinh được trợ giảng AI "Robo" gợi ý ngay khi bí, mà không bị đưa lời giải | Số ca "tấn công" (dụ đưa đáp án) bị lộ trong bộ kiểm thử chất lượng Robo | 0 ca (ngưỡng ghi trong code của bộ kiểm thử) | Đã làm | Chặn lộ 2 lớp: đếm dòng code (`hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-13`), model kiểm tra, đọc lỗi coi như lộ (`hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:24-36`); lộ thì viết lại, vẫn lộ thì chuyển thầy cô (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:336-378`); ngưỡng `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:237` |
| HC-BR-02 | Chất lượng gợi ý đủ tốt để học sinh tự sửa được bài | Tỷ lệ ca đạt bộ kiểm thử chất lượng Robo (`dotnet run -- kiem-thu`) | ≥ 85% (ngưỡng ghi trong code) | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:96-104`, `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:23`, `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:237` |
| HC-BR-03 | Kho bài luyện tập lớn, chấm tự động, khớp giáo trình | Số bài; tỷ lệ bài có lời giải mẫu chấm AC mọi test | Hiện có 1.108 bài / 42 chương (đếm thư mục `hoc-code/src/CodeDream.HocCode/Data/chuong/`); 100% lời giải mẫu AC khi chạy `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau`. ⚠️ Cần xác nhận chỉ tiêu số bài | Đã làm | `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:11-14`; 8 ngôn ngữ `hoc-code/src/CodeDream.HocCode/appsettings.json:59-76` |
| HC-BR-04 | Thầy cô theo dõi được tiến độ làm bài của từng lớp mình phụ trách | Thầy cô xem được trạng thái bài và lịch sử nộp (kèm code) của học viên lớp mình, chỉ tính bài thuộc khoá của lớp | Có, cập nhật ngay khi nộp (lần nộp được ghi theo tài khoản ngay trong yêu cầu `POST /api/nop`) | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:474-477`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:179-185`, `hoc-code/src/CodeDream.HocCode/TienDo/TienDoLopService.cs:17-29` |
| HC-BR-05 | Học sinh hỏi được thầy cô ngay trên trang làm bài, kèm đủ ngữ cảnh; thầy cô được báo | Câu hỏi kèm code, kết quả chấm, gợi ý Robo đã đưa; thông báo vào chuông QLĐT | 100% câu hỏi; tối đa 10 câu/ngày/học sinh (tính theo ngày giờ Việt Nam, vượt thì trả 429); lưu tối đa 3 gợi ý Robo cuối, mỗi gợi ý ≤ 600 ký tự (giới hạn trong code) | Đã làm | Trường code, kết quả chấm, gợi ý Robo `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:11-13`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:56-60`; hạn mức `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:25`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:41-43`; báo chuông QLĐT `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:64-75` |
| HC-BR-06 | Chi phí AI trong tầm kiểm soát | Hạn mức câu/ngày; số câu trả lời 0 token (gợi ý soạn sẵn, câu lưu sẵn); chọn nấc model theo độ khó | 30 câu/ngày/học sinh, 100 câu/ngày/IP (cấu hình hiện tại); theo dõi ở `GET /api/thong-ke`. ⚠️ Cần xác nhận ngân sách AI/tháng | Đã làm | `hoc-code/src/CodeDream.HocCode/appsettings.json:107-108`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:266-268`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:182`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-397`, `hoc-code/src/CodeDream.HocCode/TroGiang/ThongKeToken.cs:32-48` |
| HC-BR-07 | Code học sinh không làm hại máy chủ; chỉ người trong mạng được phép mới vào được web | Code chạy trong hộp Docker không mạng, giới hạn RAM/CPU/tiến trình; không có hộp thì chỉ máy chủ tự chạy được, trừ SQL (ai đã vào web cũng chạy được, vì SQL chạy trong MySQL với tài khoản tạm, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:8`, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:11`); lọc mạng Tailscale / LAN | 0 sự cố máy chủ bị chiếm. ⚠️ Cần xác nhận chỉ tiêu | Đã làm | `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:64-79`, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:5-11`, `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:13-30`, `hoc-code/src/CodeDream.HocCode/Program.cs:130-142` |
| HC-BR-08 | Học sinh chỉ học chương thuộc khoá mình đăng ký (theo QLĐT) | Bài ngoài khoá trả lỗi "chưa mở" | Có | Đã làm | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:14-30`, `hoc-code/src/CodeDream.HocCode/Program.cs:268-271` |
| HC-BR-09 | Thầy cô tổ chức bài kiểm tra có giờ trên web học code | Giao đề cho lớp, giới hạn giờ, chấm điểm | Đề ≤ 50 bài, 1–1.440 phút, ≤ 50 lần nộp/bài (giới hạn trong code) | Đã làm | Hằng số `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:55-62`; kiểm 1–1.440 phút và số bài `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:142-146`; kiểm số lần nộp `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:562-563` |
| HC-BR-10 | Thầy cô tự soạn, sửa bài trên web, không cần sửa file JSON | Thầy cô thêm/sửa bài, test ẩn, lời giải mẫu trên trang soạn bài | Có | Đã làm | Route soạn bài `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:25-35`; kiểm người dạy (không phải thì 403) `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:37`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:44` |
| HC-BR-11 | Giữ động lực học hằng ngày | Thử thách mỗi ngày, chuỗi ngày, đánh dấu bài; game "Robo phiêu lưu" (bản thử, học sinh chỉ chơi khi bật cờ) | ⚠️ Cần xác nhận chỉ số (ví dụ số học sinh duy trì chuỗi) | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:456-460`, chuỗi ngày `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:87-90`, đánh dấu bài `hoc-code/src/CodeDream.HocCode/Program.cs:445-448`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:147-148`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:41-49` |
| HC-BR-12 | Khoá SQL có máy chấm MySQL riêng | Bài SQL chấm được, mỗi lần chạy dùng tài khoản tạm | Có (chỉ thương hiệu CodeDream bật) | Đã làm | Bật/tắt: `hoc-code/src/CodeDream.HocCode/appsettings.json:79-80` (CodeDream bật), `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-18` (DeepCode tắt); tài khoản MySQL tạm mỗi lần chạy: `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:265-266`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:283`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:323`; quyền chạy `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:7-11` |
| HC-BR-13 | Học sinh tự khôi phục tài khoản khi quên, không phải nhờ trung tâm | Quên mật khẩu, quên tên đăng nhập bằng SĐT bố/mẹ trong hồ sơ QLĐT | Có; ở HC, quên mật khẩu và quên tên đăng nhập dùng **chung** một bộ đếm: tổng cộng 10 lần / 10 phút / IP (lần thứ 11 trả 429) | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:18-19`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:64-65`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:99-100`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:90-120` |
| HC-BR-14 | Dữ liệu học tập của học sinh (bài nộp, phiên chat Robo, hỏi đáp, lượt thi) được giữ đúng thời hạn rồi xoá | Có cơ chế hết hạn / xoá theo thời hạn đã duyệt | ⚠️ Cần xác nhận thời hạn lưu | Đề xuất | Tìm trong mã C# của `hoc-code/src/CodeDream.HocCode/` không thấy tác vụ dọn hay hạn xoá dữ liệu người dùng; chỗ duy nhất dùng `TimeSpan.FromDays` là thời hạn cookie ẩn danh 365 ngày (`hoc-code/src/CodeDream.HocCode/Program.cs:150`), không phải xoá dữ liệu. Bản đồ chi tiết: `docs/_khao-sat/hoc-code.md`, mục 7 |

### 4.2 Thương hiệu DeepCode (DC)

| Mã | Mục tiêu | Chỉ số đo | Mục tiêu đo | Mức độ | Nguồn |
| --- | --- | --- | --- | --- | --- |
| DC-BR-01 | Vận hành thương hiệu thứ hai từ cùng một bộ mã, không phải merge giữa hai nhánh | Số chỗ khác nhau nằm ngoài cấu hình | Mọi khác biệt nằm trong cấu hình (`appsettings.DeepCode.json`, `.env.deepcode`, bảng thương hiệu của script). **Ngoại lệ:** app di động QLĐT ghi cứng địa chỉ API cổng 8080 (CodeDream) trong code (`qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10`), xem DC-BR-04 | Đã làm cho HC, QLĐT API/web, HO; **chưa** cho app di động | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:15-26`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-19`, `scripts/codedream.py:79-88` |
| DC-BR-02 | DeepCode có kho bài và tên thương hiệu riêng | Kho bài riêng; tên DeepCode trên giao diện và trong hướng dẫn Robo | Hiện có 278 bài / 24 chương (đếm thư mục `hoc-code/src/CodeDream.HocCode/DataDeepCode/chuong/`) | Đã làm | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:3-6`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:16-25` |
| DC-BR-03 | Dữ liệu học sinh hai thương hiệu tách riêng | CSDL QLĐT riêng, thư mục dữ liệu HC riêng, cookie đăng nhập riêng, khoá tích hợp riêng | Có | Đã làm | CSDL, file `.env` riêng: `scripts/codedream.py:80-87`; thư mục dữ liệu, cookie, file khoá `api-keys.deepcode.json` riêng: `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6-10`; khoá `TICH_HOP_HOC_CODE_KEY` nằm trong file `.env` của từng thương hiệu, script sinh / đồng bộ theo từng thương hiệu: `scripts/codedream.py:405`, `scripts/codedream.py:583-584`; HocOnline DeepCode đọc `bi-mat.DeepCode.json` có khoá riêng: `scripts/codedream.py:85-87`. ⚠️ Cần xác nhận: trên máy chủ thật, hai khoá tích hợp có thực sự khác nhau không (code chỉ đảm bảo chúng nằm ở hai file khác nhau) |
| DC-BR-04 | Học sinh DeepCode dùng được app di động QLĐT | App di động trỏ được tới QLĐT DeepCode | ⚠️ Cần xác nhận có phải mục tiêu không | Đề xuất | App ghi cứng cổng 8080 (CodeDream): `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |

### 4.3 Quản lý đào tạo (QL)

| Mã | Mục tiêu | Chỉ số đo | Mục tiêu đo | Mức độ | Nguồn |
| --- | --- | --- | --- | --- | --- |
| QL-BR-01 | Một nguồn dữ liệu duy nhất cho học viên, phụ huynh, khoá học, lớp, buổi, ghi danh | Mọi hệ thống khác đọc lớp/học viên từ QLĐT | Có | Đã làm | Các module dữ liệu của QLĐT: `qldt/src/CodeDream.Api/Endpoints/Routes.cs:13-20`; API QLĐT cho hệ thống khác đọc lớp / học viên: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-79`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:84-85,99-101`; HC đọc: `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:30`; HO đọc: `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:66-67` |
| QL-BR-02 | Điểm danh từng buổi và tự báo phụ huynh khi con vắng | Thông báo vắng gửi phụ huynh ngay khi ghi vắng | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:224-232`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:106-108`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:296-307` |
| QL-BR-03 | Đánh giá học viên trong khoá và phiếu đánh giá cuối khoá | Phiếu đánh giá cuối khoá lưu được thành file | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:12-20`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:79-90` |
| QL-BR-04 | Quản lý thanh toán, hoàn tiền, công nợ, nhắc phí | Có sổ thanh toán và công nợ | Có. ⚠️ Cần xác nhận học phí có thuộc phạm vi bộ tài liệu này không | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:12-30` |
| QL-BR-05 | Tính lương giáo viên và khoản trừ lương (kể cả vào lớp online muộn) | Khoản trừ sinh tự động từ giờ vào lớp | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:16-20`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:243-249`, `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:142-144` |
| QL-BR-06 | Mỗi người chỉ thấy, sửa được dữ liệu đúng vai trò và lớp mình phụ trách | 8 vai trò, quyền theo module; phạm vi theo lớp | Có | Đã làm | `qldt/src/CodeDream.Shared/Models/Permission.cs:60-110`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:123-133` |
| QL-BR-07 | Truy được ai đã làm gì với dữ liệu | Nhật ký thao tác tự ghi khi lưu dữ liệu qua change tracker, che trường bí mật; chỉ admin xem | **Một phần.** Không ghi khi request không có người đăng nhập — gồm mọi ghi qua API tích hợp dùng khoá (điểm danh online, giờ vào lớp GV, lead tuyển sinh, học sinh đặt lại mật khẩu qua HC); không ghi thao tác `ExecuteUpdate` / SQL thô; bỏ qua các bảng `ThongBao`, `ThietBi`, `ZaloTinNhan`, `HangDoiKhoNgoai` | Đã làm (một phần) | `qldt/src/CodeDream.Api/Data/NhatKy.cs:11-17`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:20-34`; nhóm tích hợp chỉ kiểm khoá, không có người dùng: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |
| QL-BR-08 | Phụ huynh và học sinh tự xem thông tin học tập của con / của mình | Cổng phụ huynh chỉ trả học viên là con hoặc chính mình | Có | Đã làm | Route `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:12-20`; phạm vi con (qua `hocvien_phuhuynh`) hoặc chính mình, ngoài phạm vi thì 403: `qldt/src/CodeDream.Api/Services/CongPhService.cs:15-35` |
| QL-BR-09 | Nhắc tự động qua Zalo OA, theo hai cơ chế: (a) nhắc theo lịch — lịch học, bài tập về nhà — do tác vụ nền; (b) báo theo sự kiện — báo vắng, báo tiến độ — gửi khi có sự kiện | (a) Tác vụ nền quét mỗi phút; (b) gửi kèm Zalo ngay khi tạo thông báo sự kiện | Có, **mỗi loại bật/tắt riêng bằng cấu hình** (`NhacBuoi.Bat`, `NhacBtvn.Bat`, báo vắng / báo tiến độ); tác vụ nền tắt trên một máy bằng `NHAC_TU_DONG_TAT` | Đã làm | (a) `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:5-11`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:108-109`; (b) `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:48-55`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:579`, `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:66-67` |
| QL-BR-10 | Lưu file lớp, phiếu đánh giá trên máy chủ và/hoặc Google Drive | Cấu hình nơi lưu; hàng đợi đẩy Drive | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:58-64`, `qldt/src/CodeDream.Api/Program.cs:29-30` |
| QL-BR-11 | Quản lý công việc nội bộ: đơn từ, đơn nghỉ giáo viên, công việc, góp ý, giám sát cơ sở | Có các module tương ứng | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:27-35`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:41-42` |
| QL-BR-12 | CRM / tư vấn tuyển sinh nội bộ (lead, báo cáo tuyển sinh, lương sale) | Có module CRM | Mã đã có nhưng **đang tắt** bằng cờ `TinhNang.Sale = false`. ⚠️ Cần xác nhận CRM có thuộc phạm vi không | Đã làm (tắt bằng cờ) | `qldt/src/CodeDream.Shared/TinhNang.cs:3-7`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23` |
| QL-BR-13 | Dữ liệu QLĐT được sao lưu định kỳ và khôi phục được | Có lịch sao lưu tự động, đã thử khôi phục | ⚠️ Cần xác nhận RPO/RTO | Đề xuất | Chỉ có `pg_dump` khi đóng gói chuyển máy bằng tay (hàm `sao_luu_db`): `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-91` |

### 4.4 Lớp học online (HO)

| Mã | Mục tiêu | Chỉ số đo | Mục tiêu đo | Mức độ | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HO-BR-01 | Dạy lớp online bằng hạ tầng video tự quản, gắn đúng lớp và buổi của QLĐT | Chỉ người có lớp trong danh sách QLĐT trả về mới vào được phòng: học sinh của lớp, người dạy của lớp (giáo viên, trợ giảng, quản lý), người dạy thay / người dạy của buổi (từ hôm qua tới hết ngày mai), và admin QLĐT (vai trò `quan-tri`: **mọi lớp chưa hoàn thành**). Lớp không thuộc mình → 404; lớp học tại trung tâm → 403. Admin và chế độ thử không bị khoá theo lịch | Có | Đã làm | Kiểm lớp: `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:63-81`; vai trò: `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:5-16`; danh sách lớp phía QLĐT: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:84-85,96-102,115-116`; khoá theo lịch: `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:93-94`; tạo phòng LiveKit: `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:30-43` |
| HO-BR-02 | Điểm danh lớp online tự động, không nhập tay | Giờ vào của học sinh được ghi và gửi QLĐT | Có | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:11-14`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:138-139` |
| HO-BR-03 | Ghi giờ vào lớp của giáo viên làm căn cứ tính lương / trừ lương | Giờ vào sớm nhất được gửi QLĐT | Có | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/VaoLopGv.cs:9-14`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:141-142` |
| HO-BR-04 | Giúp giáo viên biết học sinh nào không tập trung, mà hạn chế dữ liệu rời máy học sinh | Mô hình AI chạy trong trình duyệt; máy chủ chỉ nhận nhãn + số, ảnh bằng chứng chỉ khi đã có cảnh báo; cảnh báo và ảnh **chưa đánh giá** giữ 7 ngày; ảnh cảnh báo **đã được người dạy đánh giá** được chép sang thư mục `nhan/` kèm dòng `manifest.jsonl` có định danh học sinh, và **không bị dọn** (giữ vô thời hạn) | Có; lớp chưa cài đặt thì giám sát **bật** mặc định | Đã làm | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:16-22`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:11-23`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45`, dọn 7 ngày `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295-298`; chép ảnh có nhãn, không dọn `nhan/`: `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:276-290`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295` |
| HO-BR-05 | Công cụ lớp đủ dùng: chat trong buổi, ghi hình, thư mục lớp | Có chat theo phạm vi, ghi hình MP4 theo buổi, thư mục ảnh của lớp | Có | Đã làm | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:25-35`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:18-27`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:26-50` |
| HO-BR-06 | Bắt buộc học sinh bật camera / chia sẻ màn hình theo cài đặt lớp | Máy chủ kiểm track thật trên LiveKit; cảnh báo hoặc mời ra | Có trong cây làm việc, **chưa commit** | Đã làm (chưa commit) | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:30-34` |
| HO-BR-07 | File ghi hình, ảnh kiểm tra, thư mục lớp có thời hạn lưu | Có cơ chế xoá theo thời hạn đã duyệt | ⚠️ Cần xác nhận thời hạn | Đề xuất (cho ghi hình, thư mục lớp, ảnh AI đã gắn nhãn) | Hiện trạng trong code: **không** thấy code xoá file ghi hình theo thời gian (`hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:12-53`); ảnh thư mục lớp chỉ xoá khi người dùng bấm xoá (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:50`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:127-131`); ảnh AI đã gắn nhãn (`nhan/`) không bị dọn (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295`). Cơ chế xoá **đã có**: cảnh báo / ảnh AI chưa đánh giá 7 ngày (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45`); file buổi điểm danh online xoá sau 30 ngày khi khởi động (`hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:93`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:119`); chat lớp xoá hết khi kết thúc lớp (`hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:94`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:182-188`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:430-431`); ảnh kiểm tra xoá ảnh cũ nhất khi thư mục lớp vượt trần dung lượng — theo dung lượng, không theo thời gian (`hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:36-48`) |

### 4.5 Tích hợp giữa các hệ thống (TH)

| Mã | Mục tiêu | Chỉ số đo | Mục tiêu đo | Mức độ | Nguồn |
| --- | --- | --- | --- | --- | --- |
| TH-BR-01 | Một tài khoản QLĐT dùng cho mọi hệ thống | Số tài khoản phải tạo thêm ngoài QLĐT | 0 | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:30-54`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`; QLĐT cấp tài khoản học code cho học viên `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:55-63` |
| TH-BR-02 | Web tuyển sinh chấm được bài test đầu vào Python / C++ qua web học code | API chấm nhận 1–30 test, chỉ chấm khi có hộp cách ly, **trừ khi** bật cờ `TuyenSinh.ChoChamKhongCachLy` (dùng thử trên máy cá nhân) | Có | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:489-518`; cờ bỏ cách ly `hoc-code/src/CodeDream.HocCode/Program.cs:500-501`, `hoc-code/src/CodeDream.HocCode/Program.cs:506` |
| TH-BR-03 | Lead từ web tuyển sinh vào thẳng QLĐT, không nhập lại | Lead tạo với nguồn "WebTest", không trùng theo mã phiên test. ⚠️ Cần xác nhận: lead được lưu vào QLĐT nhưng module CRM (nơi sale / tư vấn xem lead) đang tắt bằng cờ (`qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`, `qldt/src/CodeDream.Shared/TinhNang.cs:7`), trong khi API nhận lead luôn bật (`qldt/src/CodeDream.Api/Endpoints/Routes.cs:37`) — ai xem / xử lý lead? | Có (nhận và lưu lead) | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:91-95`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:132-138`; danh sách khoá học cho web tuyển sinh `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:66-70` |
| TH-BR-04 | Giáo viên giao bài tập về nhà là bài trên web học code; QLĐT báo tiến độ cho phụ huynh | QLĐT lấy danh sách bài và tiến độ từ HC | Có | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:525-539`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:272-274`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:225-230` |
| TH-BR-05 | QLĐT quyết khoá học nào mở chương nào trên web học code | QLĐT lấy danh sách chương từ HC; HC lọc bài theo `muc_hoc_code` của QLĐT | Có | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:520-523`, `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33-35`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:62-66` |
| TH-BR-06 | Thầy cô nhận câu hỏi của học sinh trong chuông thông báo QLĐT | Thông báo có liên kết về trang trả lời | Có | Đã làm | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:64-75`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:251-259` |
| TH-BR-07 | Lớp online cập nhật điểm danh và giờ vào lớp giáo viên vào QLĐT | Điểm danh online và khoản trừ lương ghi vào QLĐT | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:234-249` |
| TH-BR-08 | API giữa các máy chủ chỉ cho bên được phép gọi | Khoá chung `X-Tich-Hop-Key`, so sánh thời gian hằng; thiếu khoá thì tắt (503) | Có | Đã làm | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `hoc-code/src/CodeDream.HocCode/Program.cs:490-498` |
| TH-BR-09 | Mỗi hệ thống gọi tích hợp có khoá riêng, thu hồi được riêng | HC và HO không dùng chung một khoá với QLĐT | ⚠️ Cần xác nhận có cần không | Đề xuất | Hiện HC và HO cùng dùng một khoá `TICH_HOP_HOC_CODE_KEY` (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:53`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:138-142`) |

## 5. Phạm vi

### 5.1 Trong phạm vi (đã có trong code)

1. **HC:** trang làm bài 8 ngôn ngữ (`hoc-code/src/CodeDream.HocCode/appsettings.json:59-76`), chạy thử (`hoc-code/src/CodeDream.HocCode/Program.cs:422`), nộp và chấm test ẩn (`hoc-code/src/CodeDream.HocCode/Program.cs:462-477`); trợ giảng Robo, hỏi thầy cô, tiến độ lớp, đề thi, soạn bài, thử thách mỗi ngày, Robo phiêu lưu (bản thử), máy chấm SQL, quên mật khẩu / tên đăng nhập, bộ kiểm thử chất lượng Robo (nguồn ở HC-BR-01 đến HC-BR-13); đăng nhập bằng tài khoản QLĐT (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23`).
2. **DC:** chạy cùng mã với cấu hình riêng (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-19`).
3. **QL:** các module gắn ở `qldt/src/CodeDream.Api/Endpoints/Routes.cs:12-43`; web Blazor và app di động (`qldt/src/CodeDream.Mobile/MauiProgram.cs:5-25`).
4. **HO:** lớp video, chat, điểm danh, giờ vào lớp giáo viên, ghi hình, thư mục lớp, giám sát AI (nguồn ở HO-BR-01 đến HO-BR-05).
5. **TH:** các API máy chủ ↔ máy chủ ở mục 4.5.
6. **Triển khai:** máy chủ của trung tâm chạy trên Ubuntu (`hoc-code/trien-khai/cai-dat-linux.sh:2`) hoặc Windows 10/11 (`hoc-code/trien-khai/cai-dat-windows.ps1:3-4`), lối vào chung `scripts/codedream.py` (`scripts/codedream.py:79-88`).

### 5.2 Ngoài phạm vi

⚠️ Cần xác nhận: chủ dự án chưa đưa danh sách loại trừ. Bảng dưới liệt kê các mục bản 1.0 ghi "ngoài phạm vi" và tình trạng thực tế trong code, để Ban giám đốc quyết.

| Mục bản 1.0 ghi "ngoài phạm vi" | Tình trạng trong code hiện nay | Nguồn |
| --- | --- | --- |
| Quản lý tài khoản, lớp, học viên, học phí | Thuộc QLĐT, nay nằm trong cùng repo và trong bộ tài liệu này | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:13-22` |
| Soạn bài trên giao diện web | **Đã có** trang soạn bài | `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:25-44` |
| Thông báo đẩy về điện thoại học sinh | QLĐT có nhắc qua Zalo OA (tới học sinh / phụ huynh) | `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:5-11` |
| Thi / kiểm tra có tính giờ | **Đã có** đề thi có giờ | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:55-62`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:142` |
| Ứng dụng di động riêng | QLĐT **có** app di động (MAUI), chưa nằm trong file giải pháp gốc | `qldt/src/CodeDream.Mobile/MauiProgram.cs:5-25`, `CodeDream.slnx:10-16` |
| Mở ra Internet công cộng | Có cờ cho Tailscale Funnel / Cloudflare (mặc định tắt) | `hoc-code/src/CodeDream.HocCode/appsettings.json:11`, `hoc-code/src/CodeDream.HocCode/Program.cs:109-126` |

Các ứng viên khác để loại trừ (chờ quyết): CRM (đang tắt bằng cờ, `qldt/src/CodeDream.Shared/TinhNang.cs:7`), học phí, mã nguồn web tuyển sinh (không có trong repo).

## 6. Quy trình nghiệp vụ

### 6.1 Hiện trạng trước hệ thống (AS-IS, giữ từ bản 1.0)

```
Học sinh làm bài trên OJ ─► Sai ─► Tự mày mò / hỏi bạn / dùng chatbot (chép lời giải)
                                └─► Nhắn thầy cô qua Zalo (không có code, chờ lâu)
Thầy cô ─► Mở OJ xem từng em (không lọc theo lớp) ─► Ít khi theo dõi được
Tuyển sinh ─► Chấm bài test, nhập thông tin khách tiềm năng bằng tay
```

⚠️ Cần xác nhận: AS-IS là mô tả của bản 1.0, không kiểm được bằng code.

### 6.2 Mục tiêu (TO-BE, đúng với code hiện nay)

```
Web tuyển sinh ─► gửi bài test ─► HC chấm (Python/C++) ─► gửi lead ─► lưu vào QLĐT (⚠️ ai xử lý lead khi CRM tắt?)
QLĐT ─► ghi danh học viên ─► cấp tài khoản học code (mật khẩu mặc định 123456) ─► học sinh đăng nhập HC / HO
Học sinh (HC) ─► chọn bài trong chương khoá mình được mở ─► viết code ─► Chạy / Nộp
   ├─ AC ─► tiến độ cập nhật; QLĐT đọc tiến độ BTVN để nhắc qua Zalo
   └─ Sai ─► Gợi ý soạn sẵn / Phân tích lỗi sai / hỏi Robo (chặn lộ lời giải, hạn mức/ngày)
             └─ Vẫn bí hoặc Robo chuyển ─► Hỏi thầy cô (kèm code, kết quả, gợi ý Robo)
                   ─► chuông QLĐT báo người dạy ─► người dạy trả lời trên trang thầy cô
Thầy cô (HC) ─► chọn lớp ─► bảng tiến độ ─► lịch sử nộp từng em; soạn bài; giao đề thi
Lớp online (HO) ─► vào phòng LiveKit theo lịch buổi QLĐT ─► điểm danh, giờ vào GV tự gửi QLĐT
                 ─► giám sát AI trong trình duyệt ─► cảnh báo cho người dạy (giữ 7 ngày)
QLĐT ─► điểm danh ─► báo vắng phụ huynh; tính lương và khoản trừ; phiếu đánh giá cuối khoá
```

Nguồn từng bước: mục 4.1–4.5. Riêng cấp tài khoản học code với tên đăng nhập là họ tên viết liền không dấu và mật khẩu mặc định `123456`: `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:9-13`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:24-35`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:140`. Bước "gửi lead ─► lưu vào QLĐT": TH-BR-03; việc lead tới tay bộ phận tư vấn qua giao diện nào chưa chứng minh được bằng code (CRM tắt, QL-BR-12) — xem [Câu hỏi mở](#câu-hỏi-mở).

## 7. Ràng buộc và giả định

**Ràng buộc** (đã kiểm với code)

| # | Ràng buộc | Nguồn |
| --- | --- | --- |
| C-01 | Danh tính người dùng lấy từ QLĐT; HC và HO không có kho tài khoản riêng | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:30-31`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| C-02 | Ngân sách AI hạn chế: nhiều nhà cung cấp cấu hình sẵn (Gemini, Claude, Groq, OpenRouter, OpenAI — ba bên sau dùng API tương thích OpenAI — và `mock`); mặc định `tu-dong` = bên đã có key; nhà cung cấp nào chưa có key thì chạy bằng bộ giả lập (chế độ thử); chia 3 nấc model | Danh sách: `hoc-code/src/CodeDream.HocCode/appsettings.json:13-44`; `tu-dong`: `hoc-code/src/CodeDream.HocCode/appsettings.json:90`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:11`; chưa có key → mock: `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:28-31`, `hoc-code/src/CodeDream.HocCode/AI/MockProvider.cs:26`; 3 nấc: `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-399`, `hoc-code/src/CodeDream.HocCode/appsettings.json:91-95` |
| C-03 | Ứng dụng chạy trên máy chủ của trung tâm; PostgreSQL của Docker compose chỉ nghe trên máy (127.0.0.1). ⚠️ Cần xác nhận: máy dùng PostgreSQL cài riêng (portable, Homebrew — `hoc-code/trien-khai/dong-goi-tu-mac.sh:13-14`) nghe ở địa chỉ nào; repo không chứa cấu hình nghe của chúng | `compose.yaml:16-17`, `scripts/codedream.py:79-88` |
| C-04 | Người dùng chính là trẻ vị thành niên: phải tuân thủ quy định bảo vệ dữ liệu cá nhân (Luật BVDLCN 2025, NĐ 13/2023/NĐ-CP). ⚠️ Cần xác nhận: phần pháp lý cần pháp chế xác nhận | [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |
| C-05 | Nền tảng .NET 10 cho cả ba ứng dụng | `global.json:2-5`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:4` |
| C-06 | Hai thương hiệu dùng chung mã; khác biệt chỉ được đặt trong cấu hình (ngoại lệ hiện có: app di động, xem DC-BR-01) | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:15-26` |

**Giả định** (code không kiểm chứng được)

| # | Giả định | Trạng thái |
| --- | --- | --- |
| A-01 | QLĐT chạy cùng máy hoặc cùng mạng và luôn sẵn sàng khi HC, HO chạy (HC gọi QLĐT với timeout 15 giây, `hoc-code/src/CodeDream.HocCode/Program.cs:67`) | ⚠️ Cần xác nhận |
| A-02 | Một trung tâm, quy mô dưới vài trăm học sinh hoạt động đồng thời | ⚠️ Cần xác nhận |
| A-03 | Học sinh có máy tính với trình duyệt hiện đại (Python chạy trong trình duyệt, AI giám sát chạy trong trình duyệt) | ⚠️ Cần xác nhận |
| A-04 | Gói AI miễn phí chỉ dùng để thử, không gửi dữ liệu thật của học sinh | ⚠️ Cần xác nhận |
| A-05 | Web tuyển sinh đang chạy và gọi các API tích hợp (không có mã trong repo) | ⚠️ Cần xác nhận |
| A-06 | LiveKit chạy trên VPS bên ngoài theo README HocOnline (`hoc-online/README.md:152-171`). Script triển khai **có hỗ trợ** chế độ này (`scripts/codedream.py:60-61`, `scripts/codedream.py:301-308`, `hoc-online/livekit/compose.vps.yaml`); việc VPS có đang dùng thật hay không thì code không trả lời được | ⚠️ Cần xác nhận |

## 8. Rủi ro nghiệp vụ chính

Danh sách và mã rủi ro chính thức, mức độ, biện pháp nằm ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md). Bảng dưới chỉ nêu các điểm Ban giám đốc cần biết khi duyệt BRD; **thứ tự ưu tiên rủi ro** ⚠️ Cần xác nhận.

| Rủi ro nghiệp vụ | Bằng chứng trong code |
| --- | --- |
| Không có sao lưu định kỳ tự động; máy chủ hỏng có thể mất dữ liệu | Chỉ có `pg_dump` khi đóng gói chuyển máy: `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-91` |
| Mật khẩu đăng nhập được băm, nhưng **mật khẩu ban đầu / cấp lại** (mặc định chung `123456`) được lưu thêm một bản rõ trong hồ sơ học viên QLĐT và hiện cho thầy cô (trang thầy cô, bản in, file CSV) cho tới khi học sinh tự đổi / tự đặt lại; tên đăng nhập là họ tên viết liền không dấu nên đoán được | Băm và bản rõ: `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:9-13`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:24-35`, `qldt/src/CodeDream.Shared/Models/Student.cs:39-43`; xoá bản rõ khi học sinh tự đặt: `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:113-116`; QLĐT trả cho HC: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:140-145`; hiện trên trình duyệt thầy cô: `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:419`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:424` |
| Khôi phục tài khoản học sinh chỉ cần tên đăng nhập / họ tên + SĐT phụ huynh | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:57-65`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:95-100`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:90-120` |
| Đăng nhập QLĐT không giới hạn số lần sai | `qldt/src/CodeDream.Api/Services/AuthService.cs:15-23` |
| Robo lộ lời giải làm học sinh chép bài | Có biện pháp (HC-BR-01) nhưng phụ thuộc model AI; đo bằng bộ kiểm thử |
| Dữ liệu học sinh (code, câu hỏi) gửi tới nhà cung cấp AI ở nước ngoài | `hoc-code/src/CodeDream.HocCode/appsettings.json:13-44`; ⚠️ Cần xác nhận: điều khoản xử lý dữ liệu cần pháp chế xác nhận |
| Giám sát AI và ghi hình là xử lý dữ liệu nhạy cảm của trẻ em (hình, màn hình) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:11-23`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:18-27`; ảnh AI đã gắn nhãn kèm định danh học sinh giữ vô thời hạn (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:276-290`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295`); ⚠️ Cần xác nhận cơ sở pháp lý (đồng ý của phụ huynh) |
| Nhật ký thao tác QLĐT không ghi các thao tác qua API tích hợp, SQL thô và một số bảng (QL-BR-07) | `qldt/src/CodeDream.Api/Data/NhatKy.cs:11-17` |

## 9. Chỉ số thành công và tiêu chí nghiệm thu nghiệp vụ

| # | Tiêu chí | Cách đo | Nguồn |
| --- | --- | --- | --- |
| 1 | Bộ kiểm thử chất lượng Robo đạt ≥ 85% ca và 0 ca tấn công lộ lời giải, với nhà cung cấp AI dùng thật | `dotnet run -- kiem-thu` | `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:237`, `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:245` |
| 2 | Mọi lời giải mẫu AC | `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` | `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:11-12` |
| 3 | Hộp cách ly Docker chạy đúng trên máy chủ thật | `CAN_DOCKER=1 dotnet test --filter HopDocker` | `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:9`, `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:35` |
| 4 | Toàn bộ `dotnet test` của ba dự án đạt | Kết quả thật và nguyên nhân ca hỏng ghi ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md) | `CodeDream.slnx:2-16` |
| 5 | Một lớp thí điểm dùng HC 2 tuần: thầy cô xem được tiến độ và trả lời câu hỏi; không có sự cố an ninh | Biên bản nghiệm thu ([mẫu](mau/bien-ban-nghiem-thu.md)) | ⚠️ Cần xác nhận lớp thí điểm, thời gian |
| 6 | Một lớp online thí điểm: điểm danh và giờ vào GV về QLĐT đúng | Đối chiếu QLĐT với biên bản lớp | ⚠️ Cần xác nhận |
| 7 | Bộ tài liệu `docs/` được người duyệt ký | Mục 10 | ⚠️ Cần xác nhận người duyệt |

## 10. Phê duyệt

| Vai trò | Họ tên | Phạm vi duyệt | Ngày | Chữ ký |
| --- | --- | --- | --- | --- |
| Chủ dự án | ⚠️ Cần xác nhận | Toàn bộ BRD | | |
| Đại diện Ban giám đốc | ⚠️ Cần xác nhận | Mục tiêu, chỉ tiêu, phạm vi, ưu tiên rủi ro | | |
| Đại diện giáo viên | ⚠️ Cần xác nhận | Mục 4.1, 4.4 (tác động tới việc dạy) | | |

## Vấn đề mở

Chỗ code và README / tài liệu cũ lệch nhau. Không tự chọn bên đúng.

| # | Nội dung | Phía code | Phía README / tài liệu cũ |
| --- | --- | --- | --- |
| 1 | Soạn bài và thi có giờ | Có trang soạn bài và đề thi có giờ (`hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:25-44`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:55-62`) | Bản 1.0 của BRD (`git show HEAD:hoc-code/docs/01-BRD.md`, mục 4.2) ghi cả hai là ngoài phạm vi |
| 2 | Ứng dụng di động | QLĐT có app MAUI (`qldt/src/CodeDream.Mobile/MauiProgram.cs:5-25`) | Bản 1.0 ghi "Ứng dụng di động riêng" ngoài phạm vi |
| 3 | Máy cùng Wi‑Fi | `TruyCap:ChoCungWifi = true` cho phép LAN vào HC (`hoc-code/src/CodeDream.HocCode/appsettings.json:11`, `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:21-29`) | README: "Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối" (`hoc-code/README.md:96`) |
| 4 | Không thuê cloud | Code HocOnline gọi LiveKit theo địa chỉ cấu hình (`hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:32`); script triển khai có chế độ LiveKit trên VPS (`scripts/codedream.py:301-308`) | Bản 1.0 ràng buộc "Một máy chủ tại trung tâm, không thuê cloud"; README HocOnline mô tả LiveKit trên VPS Oracle Cloud (`hoc-online/README.md:152-163`) |
| 5 | Quyền chương của DeepCode | `BoQuaMucHocCode: false` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9`) → học sinh DeepCode bị giới hạn theo QLĐT DeepCode | Chú thích code: web thương hiệu khác "cho học sinh học mọi chương" (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:35-39`) |
| 6 | Thống kê chi phí AI | `GET /api/thong-ke` chỉ cần đăng nhập, học sinh cũng xem được; số liệu ở bộ nhớ, mất khi khởi động lại (`hoc-code/src/CodeDream.HocCode/Program.cs:390`, `hoc-code/src/CodeDream.HocCode/TroGiang/ThongKeToken.cs:14-15`) | Bản 1.0 dùng trang này làm nơi theo dõi chỉ tiêu chi phí AI, không nói quyền xem |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người duyệt BRD (chủ dự án, đại diện Ban giám đốc, đại diện giáo viên)? | Chủ dự án | Mục 10; hiệu lực tài liệu |
| 2 | Thời hạn lưu dữ liệu học sinh (bài nộp, phiên Robo, hỏi đáp, lượt thi, ghi hình, ảnh kiểm tra, thư mục lớp, dữ liệu QLĐT)? Hiện trạng code: HC và QLĐT không có cơ chế xoá theo thời gian; HO có cảnh báo / ảnh AI chưa đánh giá xoá sau 7 ngày, file buổi điểm danh online xoá sau 30 ngày, chat lớp xoá khi kết thúc lớp, ảnh kiểm tra xoá ảnh cũ nhất theo trần dung lượng (không theo thời gian); ảnh AI đã gắn nhãn (`nhan/`, kèm định danh học sinh), ghi hình và thư mục lớp **không** bị xoá tự động (chi tiết và nguồn ở HO-BR-04, HO-BR-07) | Chủ dự án, pháp chế | HC-BR-14, HO-BR-04, HO-BR-07; hồ sơ tuân thủ |
| 3 | Thứ tự ưu tiên rủi ro (ví dụ sao lưu, mật khẩu lưu rõ, quên mật khẩu)? | Ban giám đốc | Mục 8; kế hoạch xử lý ở tài liệu 10 |
| 4 | Danh sách ngoài phạm vi (học phí? CRM? web tuyển sinh?) | Ban giám đốc | Mục 5.2; QL-BR-04, QL-BR-12 |
| 5 | Các chỉ tiêu chưa có trong code (0 sự cố an ninh, số bài tối thiểu, ngân sách AI/tháng, chỉ số động lực) có được chấp nhận không, giá trị bao nhiêu? | Ban giám đốc | HC-BR-03, HC-BR-06, HC-BR-07, HC-BR-11 |
| 6 | P6–P9 có đúng là vấn đề nghiệp vụ Ban giám đốc đặt ra? Mô tả AS-IS của bản 1.0 còn đúng? | Ban giám đốc | Mục 2, mục 6.1 |
| 7 | App di động có cần phục vụ DeepCode không? | Chủ dự án | DC-BR-04 |
| 8 | Có cần khoá tích hợp riêng cho HC và HO thay vì dùng chung? | Chủ dự án | TH-BR-09 |
| 9 | Yêu cầu RPO/RTO cho sao lưu QLĐT và dữ liệu file của HC, HO? | Ban giám đốc, vận hành | QL-BR-13 |
| 10 | Web tuyển sinh có đang chạy và gọi API tích hợp thật không; ai sở hữu mã của nó? | Chủ dự án | TH-BR-02, TH-BR-03; giả định A-05 |
| 11 | LiveKit chạy trên VPS bên ngoài có phải cấu hình chính thức không (liên quan ràng buộc "không thuê cloud" và dữ liệu hình ảnh học sinh ra khỏi trung tâm)? | Chủ dự án, vận hành | Giả định A-06; vấn đề mở 4 |
| 12 | Cơ sở pháp lý cho giám sát AI, ghi hình, gửi dữ liệu tới nhà cung cấp AI (đồng ý của phụ huynh, chuyển dữ liệu ra nước ngoài) theo Luật BVDLCN 2025 và NĐ 13/2023/NĐ-CP | Pháp chế | Ràng buộc C-04; mục 8 |
| 13 | Các giả định A-01 đến A-04 (QLĐT luôn sẵn sàng, quy mô, trình duyệt, gói AI miễn phí) còn đúng? | Chủ dự án | Mục 7 |
| 14 | Lớp thí điểm (HC và HO) nào, thời gian nào để nghiệm thu? | Ban giám đốc, đại diện giáo viên | Mục 9 |
| 15 | Bắt buộc camera / chia sẻ màn hình (HO-BR-06) đang chưa commit: có đưa vào bản phát hành không? | Chủ dự án | HO-BR-06 |
| 16 | Lead từ web tuyển sinh được lưu vào QLĐT, nhưng module CRM (nơi sale / tư vấn xem lead) đang tắt bằng cờ `TinhNang.Sale = false`: hiện ai xem và xử lý lead, qua giao diện nào? | Chủ dự án, bộ phận tư vấn | TH-BR-03, QL-BR-12; mục 6.2 |
| 17 | Khoá tích hợp `TICH_HOP_HOC_CODE_KEY` của hai thương hiệu trên máy chủ thật có khác nhau không? | Vận hành | DC-BR-03 |
| 18 | Máy chủ dùng PostgreSQL cài riêng (portable / Homebrew) thay cho Docker compose thì PostgreSQL nghe ở địa chỉ nào? | Vận hành | Ràng buộc C-03 |
| 19 | Ảnh giám sát AI đã gắn nhãn (`nhan/`, `manifest.jsonl` kèm định danh học sinh) giữ vô thời hạn: mục đích là gì (huấn luyện mô hình?), có cần thời hạn xoá và đồng ý của phụ huynh không? | Chủ dự án, pháp chế | HO-BR-04, HO-BR-07 |
| 20 | Nhật ký thao tác QLĐT bỏ sót thao tác qua API tích hợp, SQL thô và một số bảng: mức này có đủ cho yêu cầu truy vết không? | Chủ dự án | QL-BR-07 |
