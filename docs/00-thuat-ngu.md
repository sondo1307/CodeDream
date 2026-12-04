# Thuật ngữ và viết tắt

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL-00-TN (⚠️ Cần xác nhận: quy ước mã tài liệu chung, xem [Câu hỏi mở](#câu-hỏi-mở) số 2) |
| Phiên bản | 2.0 (bản trước chỉ phủ web học code, nằm ở `hoc-code/docs/00-thuat-ngu.md`; xem bằng `git show HEAD:hoc-code/docs/00-thuat-ngu.md`. Tài liệu này gọi bản đó là "bản 1.0") |
| Ngày | 2026-12-02 |
| Người soạn | Claude Code (viết từ code nhánh `gop-monorepo`) |
| Người duyệt | ⚠️ Cần xác nhận (chủ dự án? đại diện giáo viên?) |
| Trạng thái | Bản nháp chờ duyệt |

## Phạm vi

Tài liệu này gom thuật ngữ và chữ viết tắt dùng chung trong mọi tài liệu ở `docs/` cho cả hệ sinh thái:

| Hệ thống | Thư mục | Tiền tố mã |
| --- | --- | --- |
| Web học code HocCode (phần chung hai thương hiệu) | `hoc-code/` | HC |
| DeepCode (cùng mã HocCode, khác cấu hình/thương hiệu) | `hoc-code/` + cấu hình DeepCode | DC |
| QLĐT: quản lý đào tạo (API PostgreSQL + web Blazor + app di động) | `qldt/` | QL |
| Lớp học online HocOnline (LiveKit, giám sát AI trong trình duyệt) | `hoc-online/` | HO |
| Tích hợp giữa các hệ thống, kể cả web tuyển sinh (không có mã trong repo) | nhiều nơi | TH |

Tài liệu **không định nghĩa mã yêu cầu** nào; chỉ giải thích quy ước đặt mã (mục [8](#8-quy-ước-mã-và-mức-độ-trong-bộ-tài-liệu)). Mỗi thuật ngữ có nguồn là file code (đường dẫn từ gốc repo) để người đọc kiểm lại. Thuật ngữ chỉ là tên chuẩn hoặc khái niệm chung (ISO, OWASP...) thì không ghi nguồn code.

Cách đọc: cột "Trong code" là tên/giá trị đúng như trong mã nguồn, giúp lập trình viên tìm nhanh bằng `grep`.

## 1. Hệ sinh thái và thương hiệu

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **Hệ sinh thái CodeDream** | Toàn bộ các hệ thống trong repo `CodeDream` (monorepo): web học code, QLĐT, lớp học online, cộng phần tích hợp với web tuyển sinh. | `CodeDream.slnx` | `CodeDream.slnx:1-17` (ba thư mục `/hoc-code/`, `/hoc-online/`, `/qldt/`) |
| **Thương hiệu** | Một bộ cấu hình (tên, cổng, thư mục dữ liệu, CSDL, cookie, khoá) để chạy cùng mã nguồn dưới một tên khác. Hiện có hai: CodeDream (mặc định) và DeepCode. Không có nhánh git hay repo riêng cho từng thương hiệu. | `THUONG_HIEU`, `ThuongHieuOptions` | `scripts/codedream.py:79-88`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:10-20` |
| **CodeDream** | Thương hiệu mặc định. Tên cũng là tên repo và tiền tố tên dự án .NET (`CodeDream.*`). | `TenMacDinh = "CodeDream"` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:18` |
| **DeepCode** | Thương hiệu thứ hai: cùng mã HocCode, QLĐT, HocOnline, chạy với cấu hình DeepCode (`--environment DeepCode`, `appsettings.DeepCode.json`, `.env.deepcode`, `bi-mat.DeepCode.json`). Có kho bài, dữ liệu, CSDL QLĐT riêng. | `deepcode` | `scripts/codedream.py:83-87`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-10` |
| **Chữ giữ chỗ thương hiệu** | Chuỗi `{{THUONG_HIEU}}` trong trang HTML và hướng dẫn hệ thống của Robo; máy chủ thay bằng tên thương hiệu lúc trả trang. | `ThuongHieuOptions.Moc` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:19-20` |
| **Web học code (HocCode)** | Web để học sinh làm bài lập trình, có trợ giảng AI Robo. Dự án `CodeDream.HocCode`. Cổng 3100 (CodeDream) / 4100 (DeepCode). | `CodeDream.HocCode` | `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2` |
| **QLĐT** | Hệ thống quản lý đào tạo của trung tâm: API (`CodeDream.Api`, PostgreSQL), web quản lý Blazor WebAssembly (`CodeDream.Web`), thư viện giao diện dùng chung (`CodeDream.Ui`), app di động .NET MAUI (`CodeDream.Mobile`), mô hình dùng chung (`CodeDream.Shared`). Là **nguồn sự thật** về tài khoản, vai trò, lớp, học viên. API cổng 8080 / 4080; web 3000 / 4000. | `qldt/src/CodeDream.*` | `scripts/codedream.py:80`, `scripts/codedream.py:83`, `qldt/src/CodeDream.Web/CodeDream.Web.csproj:1`, `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4-7` |
| **Lớp học online (HocOnline)** | Web lớp học trực tuyến: video qua LiveKit, chat, điểm danh tự động, ghi hình, giám sát AI chạy trong trình duyệt học sinh. Không dùng CSDL: dự án không tham chiếu gói NuGet nào (không có trình điều khiển CSDL), dữ liệu lưu file trong thư mục `du-lieu` (cấu hình `ThuMucDuLieu`). Cổng 3300 / 4300. | `CodeDream.HocOnline` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:1-13`, `hoc-online/src/CodeDream.HocOnline/Program.cs:20` |
| **Web tuyển sinh** | Hệ thống tư vấn tuyển sinh ("AI tư vấn tuyển sinh", app `CodeDream.TuyenSinh`) **không có mã trong repo này**: file giải pháp không có dự án nào của nó, chú thích code ghi nó là repo khác. Nó gọi QLĐT (đọc khoá học, đọc người dùng, gửi lead từ bài test đầu vào; nhân viên tư vấn vai trò `admin`, `quan_ly`, `sale`, `le_tan_ke_toan` liệt kê, xem chi tiết và cập nhật lead trên tên miền riêng) và gọi web học code (chấm code bài test đầu vào). Mô tả chỉ dựa vào phía nhận. | — | `CodeDream.slnx:1-17`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-22`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:67-203`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-27` |
| **Monorepo** | Một repo chứa nhiều hệ thống (`hoc-code/`, `qldt/`, `hoc-online/`), một file giải pháp `CodeDream.slnx`. | — | `CodeDream.slnx:1-17` |

Bảng cổng mặc định theo thương hiệu (nguồn: `scripts/codedream.py:79-88`):

| Thành phần | CodeDream | DeepCode |
| --- | --- | --- |
| Web học code (HocCode) | 3100 | 4100 |
| API QLĐT | 8080 | 4080 |
| Web QLĐT | 3000 | 4000 |
| Lớp học online (HocOnline) | 3300 | 4300 |
| CSDL PostgreSQL | `codedream_qldt` | `deepcode_qldt` |

## 2. Người dùng và vai trò

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **Tài khoản (người dùng QLĐT)** | Tài khoản đăng nhập, chỉ có ở QLĐT. Web học code và lớp học online không có kho tài khoản riêng: chuyển tên/mật khẩu sang `POST /api/v1/auth/login` của QLĐT. | `NguoiDung` (QLĐT) | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:69-76`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| **Vai trò QLĐT** | Tám mã vai trò: `admin` (Admin / Chủ trung tâm), `quan_ly` (Quản lý / Vận hành), `sale` (Sale / Tư vấn), `le_tan_ke_toan` (Lễ tân / Kế toán), `giao_vien` (Giáo viên), `tro_giang` (Trợ giảng), `phu_huynh` (Phụ huynh), `hoc_sinh` (Học sinh). Một tài khoản có thể có nhiều vai trò. | `Roles` | `qldt/src/CodeDream.Shared/Models/User.cs:6-16` |
| **Quyền `module:action`** | Cách QLĐT phân quyền theo ma trận: module (`hoc_vien`, `lop_lich`, `diem_danh`, `lo_trinh`, `hoc_phi`, `crm`, `bao_cao`, `cau_hinh`) × hành động (`view`, `create`, `update`, `delete`, `manage`); `*` là toàn quyền (chỉ `admin`). | `Permission` | `qldt/src/CodeDream.Shared/Models/Permission.cs:4-24`, `qldt/src/CodeDream.Shared/Models/Permission.cs:62-67` |
| **Học sinh (HS)** | Người học có tài khoản QLĐT vai trò `hoc_sinh` **và** được gắn với một hồ sơ học viên. Ở web học code và lớp học online, vai trò là `hoc-sinh`; tài khoản chưa gắn học viên bị từ chối (403). | `hoc-sinh` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:7`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:44-48` |
| **Học viên** | Hồ sơ người học trong QLĐT (họ tên, ngày sinh, phụ huynh, tài khoản học code...). Khác với tài khoản: một học viên có thể chưa có tài khoản. Khi tài liệu nói "học viên" là nói hồ sơ; "học sinh" là người dùng đăng nhập. | `HocVien` | `qldt/src/CodeDream.Shared/Models/Student.cs:18-21` |
| **Phụ huynh (PH)** | Người giám hộ học viên, vai trò `phu_huynh`; chỉ xem dữ liệu của con qua cổng phụ huynh. Tài khoản chỉ có vai trò `phu_huynh` (không kèm `admin`, `giao_vien`, `tro_giang`, `quan_ly`, `hoc_sinh`) không đăng nhập được web học code (403) và lớp học online (403). | `PhuHuynh`, `phu_huynh` | `qldt/src/CodeDream.Shared/Models/Student.cs:84-88`, `qldt/src/CodeDream.Api/Services/CongPhService.cs:9`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:40-41`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:41` |
| **Thầy cô** | Ở web học code và lớp học online: tài khoản QLĐT có ít nhất một vai trò `giao_vien`, `tro_giang` hoặc `quan_ly` (và không có `admin`), quy về vai trò `thay-co`. Bản cũ viết tắt là "TC"; bản này **bỏ viết tắt đó** vì TC là loại mã ca kiểm thử (mục 8). | `thay-co` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:8`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16` |
| **Quản trị (QT)** | Tài khoản QLĐT có vai trò `admin`; ở web học code và lớp học online quy về `quan-tri`. Có `admin` thì là quản trị dù kiêm vai trò khác. | `quan-tri` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:9`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:13` |
| **Người dạy** | Thầy cô hoặc quản trị (`thay-co` hoặc `quan-tri`). | `LaNguoiDay` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:26`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:28` |
| **Nhân viên (NV)** | Ở QLĐT: tài khoản có ít nhất một vai trò khác phụ huynh, học sinh, trợ giảng. | `RequireNhanVien` | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:109-116` |
| **Người dạy thay** | Người dạy một buổi thay cho giáo viên chính của lớp. Ở lớp học online, mặc định chỉ điều khiển được lớp trong buổi mình dạy thay (buổi khác → 403). Ngoại lệ trong code: tài khoản `quan-tri` không bị kiểm; QLĐT không gửi danh sách buổi (`day_thay_buoi` null) thì điều khiển cả lớp; chế độ thử (lớp học online) lúc không có buổi nào đang diễn ra thì người có buổi dạy thay trong lớp vẫn vào và điều khiển được. | `GiaoVienThayId`, `day_thay`, `day_thay_buoi` | `qldt/src/CodeDream.Shared/Models/Course.cs:292-293`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:36-49` |
| **Danh tính LiveKit** | Mã cố định của người trong phòng video: học sinh `hv-{hocVienId}`, người dạy `gv-{userId}` (Guid viết liền, không gạch). | `DanhTinh` | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:30-34` |

Bảng quy đổi vai trò QLĐT sang web học code và lớp học online (hai hệ thống dùng cùng luật):

| Vai trò QLĐT | Web học code / lớp học online | Nguồn |
| --- | --- | --- |
| `admin` (xét trước) | `quan-tri` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:11-16` |
| `giao_vien`, `tro_giang`, `quan_ly` | `thay-co` | như trên |
| `hoc_sinh` | `hoc-sinh` | như trên |
| `sale`, `le_tan_ke_toan`, `phu_huynh` (không kèm vai trò trên) | không dùng được (403) | như trên |

## 3. Web học code (HocCode)

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **Robo** | Trợ giảng AI trong trang làm bài. Gợi ý để học sinh tự sửa, không đưa lời giải. | `TroGiangService` | `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:19-26` |
| **Chương / Bài** | Đơn vị nội dung. Chương ở `<kho bài>/chuong/<id>/`, bài ở `bai/<id>.json` trong thư mục chương. Kho bài là `Data/` (CodeDream) hoặc `DataDeepCode/` (DeepCode). | `ChuongHoc`, `BaiHoc`, `ThuMucData` | `hoc-code/src/CodeDream.HocCode/Services/BaiHocStore.cs:61-72`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5` |
| **Test công khai (ví dụ)** | Test hiện trong đề (trường `Tests` của bài); `GET /api/bai-hoc/{id}` gửi cả bài, kèm các test này, xuống trình duyệt. | `TestCongKhai` | `hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:13`, `hoc-code/src/CodeDream.HocCode/Program.cs:255-266` |
| **Test ẩn** | Test lưu ở máy chủ (`test-an/<id>.json.gz`), dùng khi nộp. Đề bài (`GET /api/bai-hoc/{id}`) chỉ báo số lượng (`soTestAn`). Sau khi Nộp (`POST /api/nop`), máy chủ trả về trình duyệt kết quả từng test ẩn **kèm đầu vào, đầu ra mong đợi, đầu ra thực tế** (mỗi ô cắt ở 2000 ký tự), trừ khi bài đang nằm trong một đề thi chưa đóng và người nộp không phải người dạy (khi đó che các trường này). ⚠️ Cần xác nhận: trả chi tiết test ẩn sau khi nộp có phải chủ ý (xem [Câu hỏi mở](#câu-hỏi-mở) số 7). | `test-an`, `soTestAn`, `CheTestAn` | `hoc-code/src/CodeDream.HocCode/Services/BaiHocStore.cs:83-85`, `hoc-code/src/CodeDream.HocCode/Program.cs:262`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:36-50`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:76-78`, `hoc-code/src/CodeDream.HocCode/Program.cs:478-480`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:589-593` |
| **Chạy** | Chạy code với ví dụ và test học sinh tự thêm, không lưu tiến độ. Python chạy ngay trong trình duyệt (Pyodide, Web Worker); ngôn ngữ khác gửi `POST /api/chay`. | `python-worker.js`, `/chay` | `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:213-216`, `hoc-code/src/CodeDream.HocCode/Program.cs:422` |
| **Nộp** | Chấm code với ví dụ + test ẩn ở máy chủ (`POST /api/nop`); người đã đăng nhập thì lần nộp (code, kết quả, số test đúng, thời gian) được lưu theo tài khoản vào kho bài nộp (`BaiNopStore`, thư mục `TienDo/`). | `/nop`, `BaiNopStore` | `hoc-code/src/CodeDream.HocCode/Program.cs:462-477` |
| **Kết quả chấm** | `AC` đúng · `WA` sai đáp án · `CE` lỗi biên dịch · `RE` lỗi khi chạy · `TLE` quá thời gian · `OK` chạy được nhưng không có đáp án để so (chỉ ở nút Chạy, phía trình duyệt). | `Loai`, `LoaiLoi` | `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:14`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:204`, `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:294` |
| **Bậc gợi ý** | Mức chi tiết câu trả lời của Robo, 1–4, do máy chủ tính (học sinh không đổi được), tối đa bằng `BacGoiYToiDa` của bài (1..4, giáo viên đặt cho từng bài; bài để 0 thì lấy theo chương, chương mặc định 3): 1 = chỉ đặt câu hỏi để học sinh tự kiểm tra; 2 = chỉ ra vùng có lỗi, chưa nói cách sửa; 3 = giải thích khái niệm bằng ví dụ khác bài; 4 = được đưa giả mã hoặc sửa tối đa 3 dòng. | `Bac`, `BacGoiYToiDa` | `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:19-26`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:383`, `hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:14`, `hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:49`, `hoc-code/src/CodeDream.HocCode/Services/BaiHocStore.cs:106` |
| **Gợi ý soạn sẵn** | Gợi ý soạn trước cho lỗi hay gặp (theo loại `WA`, `CE`, `RE`, `TLE`), trả ngay không gọi model (0 token). | `GoiYSoanSan` | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:468-499`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:81` |
| **Phân tích lỗi sai** | Nút gửi code cho model đọc và trả lời ở bậc min(2, `BacGoiYToiDa` của bài). Số lượt mỗi bài: `SoLanPhanTichMoiBai` ≤ 0 thì không giới hạn; ngược lại = max(1, số sao − 1) khi `GioiHanPhanTichTheoSao` bật, hoặc = `SoLanPhanTichMoiBai` khi tắt. | `PhanTich` | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:204`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:42-48` |
| **Nấc model** | Rẻ / Vừa / Mạnh: ba ô model, mặc định cùng nhà cung cấp (`NhaCungCap`), nhưng mỗi ô có thể ghi kèm nhà cung cấp riêng (dạng `claude:<tên model>`). Khi `ChiaNacModel` bật (mặc định), chọn theo kết quả chấm và bậc (TLE → Mạnh; CE → Rẻ; bậc ≤ 1 Rẻ, ≥ 4 Mạnh, còn lại Vừa); tắt thì mọi câu trả lời dùng nấc Vừa. Model quá tải thì lùi nấc (lùi cả nhà cung cấp của nấc đó). | `NacModel { Re, Vua, Manh }`, `ChiaNacModel` | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:5`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:10-24`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:77-89`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-411` |
| **Nhà cung cấp AI** | Dịch vụ model ngôn ngữ Robo gọi: loại `gemini`, `anthropic` (Claude), `openai` (API tương thích OpenAI), `mock`. Người dạy (thầy cô, quản trị) đổi được nhà cung cấp cho cả web qua `POST /api/nha-cung-cap` (người khác → 403; bên chưa có key → 400). | `ProviderRegistry`, `NhaCungCapHienTai` | `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:37-43`, `hoc-code/src/CodeDream.HocCode/AI/NhaCungCapHienTai.cs:12-58`, `hoc-code/src/CodeDream.HocCode/Program.cs:377-388` |
| **Chế độ thử (Robo)** | Robo chạy khi nhà cung cấp không có key (hoặc loại `mock`): dùng `MockProvider`, trả lời giả lập. Không nhầm với chế độ thử của lớp học online (mục 5). | `MockProvider`, `LaCheDoThu` | `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:28-31`, `hoc-code/src/CodeDream.HocCode/AI/MockProvider.cs:26` |
| **Kiểm tra lộ lời giải** | Hai lớp chặn Robo đưa đáp án: đếm dòng code trong câu trả lời (bậc < 4: 0 dòng; bậc 4: ≤ 3 dòng) và (khi câu trả lời cần kiểm, `CanKiemTraBangModel`) nhờ model kiểm tra. Lộ thì bắt viết lại; vẫn lộ, hoặc model kiểm tra lỗi/quá hạn, thì trả câu chuyển học sinh sang hỏi thầy cô. | `KiemTraDapAn`, `LoiChuyenGiaoVien` | `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-12`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:62`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:336-378` |
| **Hộp cách ly** | Container Docker không mạng (`--network none`), bỏ mọi quyền đặc biệt, ổ gốc chỉ đọc, giới hạn RAM/CPU/số tiến trình, dùng để biên dịch và chạy code học sinh. | `HopDocker` | `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:65-80` |
| **Máy chấm SQL** | Mặc định (`ChuoiKetNoiQuanTri` để trống): MySQL riêng do web học code tự bật, chỉ nghe `127.0.0.1:3398` (cổng `Cong`); điền `ChuoiKetNoiQuanTri` thì dùng MySQL có sẵn theo chuỗi kết nối đó; mỗi lần chạy dùng một tài khoản MySQL tạm. Chỉ bật ở CodeDream (`Sql:BatTat`). | `MaySql` | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:18-22`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:265-266`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19` |
| **CSDL công khai / ẩn** | CSDL mẫu cho bài SQL. Công khai (`thuvien`, `cuahang`, ...): học sinh xem được cấu trúc và dữ liệu. Ẩn (`<tên>_an1`, `<tên>_an2`, ... số bản khác nhau theo CSDL): cùng cấu trúc, dữ liệu khác, chỉ dùng khi chấm. | `CongKhai(ten)` | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:192-193` |
| **Quyền chương (mục học code)** | Danh sách chương học sinh được học, lấy từ QLĐT theo khoá học của lớp (`muc_hoc_code`) cộng phần mở thêm riêng cho học viên. `null` = mọi chương; rỗng = chưa mở chương nào. Chỉ áp cho học sinh: thầy cô, quản trị, người chưa đăng nhập không bị giới hạn; cờ thương hiệu `ThuongHieu:BoQuaMucHocCode` bật thì bỏ giới hạn cho mọi người (học sinh học mọi chương, không hỏi QLĐT). Bài không thuộc chương nào luôn học được. | `QuyenMuc`, `MucHocCode`, `MucHocCodeThem`, `BoQuaMucHocCode` | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:11-14`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:22-25`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:68-69`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:35-39`, `qldt/src/CodeDream.Shared/Models/Course.cs:41-46`, `qldt/src/CodeDream.Shared/Models/Student.cs:45-50` |
| **Hỏi thầy cô** | Học sinh gửi câu hỏi kèm code cho người dạy của lớp; tối đa 10 câu/ngày. Web học code gửi thông báo vào chuông thông báo QLĐT cho từng người dạy của lớp (gửi lỗi không làm hỏng việc gửi câu hỏi). | `HoiDapService` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:25`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:64-74` |
| **Đề thi (bài kiểm tra)** | Bộ bài có giờ làm, giao cho lớp, chấm điểm. Người tạo đề hoặc quản trị được sửa. | `DeKiemTra`, `DeThiDichVu` | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:84-88`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:22-25` |
| **Thử thách mỗi ngày / chuỗi ngày** | Mỗi ngày (giờ Việt Nam) mỗi học sinh được giao một bài; làm đúng (máy chủ chấm AC) trong chính ngày đó thì ngày đó xong. Chuỗi là số ngày liên tiếp làm xong, tính tới hôm nay (hôm nay chưa xong thì tính tới hôm qua). | `ThuThachDichVu` | `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:87`, `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:93-100`, `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:131-132`, `hoc-code/src/CodeDream.HocCode/Program.cs:457` |
| **Robo phiêu lưu** | Trò chơi lập trình điều khiển robo qua các màn (bản thử). Người dạy luôn chơi được; học sinh chỉ khi `PhieuLuuChoHocVien` bật. | `PhieuLuu` | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:148` |
| **Soạn bài** | Trang người dạy sửa/thêm bài, test ẩn, lời giải mẫu. | `SoanBaiEndpoints` | `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:44` |
| **Đánh dấu ★** | Học sinh đánh dấu bài để quay lại làm sau. | `DanhDauStore` | `hoc-code/src/CodeDream.HocCode/TienDo/DanhDauStore.cs:6-8` |
| **Cookie ẩn danh** | Cookie HttpOnly mã ngẫu nhiên (tên mặc định `hv`, DeepCode `deepcode_hv`) giữ 365 ngày. Các API Robo lấy khoá phiên chat/hạn mức theo mã tài khoản; chỉ khi không có người đăng nhập mới dùng cookie này. Vì mọi `/api/*` (trừ danh sách đường dẫn không cần đăng nhập) đã bắt đăng nhập, trường hợp dùng cookie làm khoá thực tế gần như không xảy ra. | `CookieAnDanh` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:34`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:8`, `hoc-code/src/CodeDream.HocCode/Program.cs:144-154`, `hoc-code/src/CodeDream.HocCode/Program.cs:275`, `hoc-code/src/CodeDream.HocCode/Program.cs:160-179` |
| **Kho bài / thư mục dữ liệu** | Kho bài (`ThuMucData`: `Data`, DeepCode `DataDeepCode`) là các file bài đã commit trong repo; bản soạn bài của người dạy lưu ở thư mục dữ liệu (`du-lieu/soan-bai/`). Thư mục dữ liệu (`ThuMucDuLieu`: `du-lieu`, DeepCode `du-lieu-deepcode`) chứa dữ liệu phát sinh lúc chạy (bài nộp, phiên Robo, hỏi đáp...), bị `.gitignore` loại khỏi git. | `ThuMucData`, `ThuMucDuLieu` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:25-27`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5-6`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:19-20`, `.gitignore:41-43` |

## 4. QLĐT

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **Khoá học** | Chương trình học (ví dụ một môn, một cấp độ); có khung chương trình, độ tuổi, điểm test đầu vào tối thiểu, danh sách chương web học code. | `KhoaHoc` | `qldt/src/CodeDream.Shared/Models/Course.cs:5-46` |
| **Khung chương trình** | Các module của khoá, mỗi module gồm các buổi (syllabus). | `ModuleKhung`, `BuoiKhung` | `qldt/src/CodeDream.Shared/Models/Course.cs:33-39`, `qldt/src/CodeDream.Shared/Models/Course.cs:73-92` |
| **Lớp** | Một lớp cụ thể của một khoá: giáo viên, quản lý, trợ giảng, lịch lặp theo tuần, hình thức. Trạng thái: `sap_mo`, `dang_hoc`, `hoan_thanh`, `tam_dung`. | `LopHoc`, `LopStatus` | `qldt/src/CodeDream.Shared/Models/Course.cs:168-185` |
| **Hình thức lớp** | `offline` (mặc định) hoặc `online`. Lớp học online chỉ mở cho lớp `online`: lớp không online → 403 "Lớp này học tại trung tâm". | `HinhThuc`, `LaOnline` | `qldt/src/CodeDream.Shared/Models/Course.cs:162-166`, `qldt/src/CodeDream.Shared/Models/Course.cs:228`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:75-82` |
| **Lớp học thử** | Lớp riêng, sinh tối đa một số buổi học thử (mặc định 2); chuyển sang chính thức thì giữ buổi đã học. | `LaHocThu`, `SoBuoiHocThu` | `qldt/src/CodeDream.Shared/Models/Course.cs:237-241` |
| **Buổi (buổi học)** | Một lần học cụ thể của lớp, sinh từ lịch lặp; có ngày giờ bắt đầu (`NgayGio`), thời lượng phút (`ThoiLuong`, mặc định 90; giờ kết thúc = bắt đầu + thời lượng), giáo viên dạy thay riêng buổi (`GiaoVienThayId`), tình trạng (`TinhTrang`), BTVN (`BtvnHocCode`). | `BuoiHoc` | `qldt/src/CodeDream.Shared/Models/Course.cs:266-317` |
| **Ghi danh** | Việc đăng ký một học viên vào một lớp. Trạng thái: `dang_hoc`, `hoan_thanh`, `bao_luu`, `nghi`. | `GhiDanh` | `qldt/src/CodeDream.Shared/Models/Course.cs:361-370` |
| **Điểm danh** | Trạng thái của học viên trong một buổi: `co_mat`, `vang`, `tre`, `co_phep` (vắng có phép). | `DiemDanh` | `qldt/src/CodeDream.Shared/Models/Operations.cs:6-12` |
| **BTVN** | Bài tập về nhà: danh sách mã bài web học code giao ở một buổi, làm trước buổi sau. Nhắc tự động hỏi web học code xem học sinh đã làm đúng bao nhiêu bài. | `BtvnHocCode` | `qldt/src/CodeDream.Shared/Models/Course.cs:313-317` |
| **Tài khoản học code** | Tên đăng nhập và mật khẩu QLĐT cấp cho học sinh để dùng web học code. `MatKhauHocCode` giữ mật khẩu ban đầu hoặc mật khẩu cấp lại gần nhất, để thầy cô đưa cho học sinh; cột này chỉ đặt độ dài tối đa, không có chuyển đổi/mã hoá (lưu dạng rõ). | `TaiKhoanHocCode`, `MatKhauHocCode` | `qldt/src/CodeDream.Shared/Models/Student.cs:37-43`, `qldt/src/CodeDream.Api/Data/AppDb.cs:128-129` |
| **Khoản trừ lương / lỗi trừ lương** | Tiền trừ lương người dạy theo mức phút vào lớp muộn (và lỗi khác). QLĐT tự sinh khoản trừ "vào lớp muộn" khi có giờ vào lớp của người dạy, do lớp học online báo sang (`lop_online`) hoặc quản trị nhập/sửa tay (`thu_cong`); có thêm thao tác "Tính lại" áp cấu hình hiện tại cho một khoảng ngày. | `TruLuongService`, `ApVaoLopMuon`, `NguonVaoLop` | `qldt/src/CodeDream.Api/Services/TruLuongService.cs:76-111`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:215-225`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:305-313`, `qldt/src/CodeDream.Shared/Models/Operations.cs:646-652` |
| **Nhật ký thao tác** | Bản ghi bị tạo/sửa/xoá qua change tracker sinh một dòng nhật ký kèm trường thay đổi (cũ → mới). Ngoại lệ: chỉ ghi khi yêu cầu có người đăng nhập hoặc có nguồn tích hợp; bỏ qua các bảng kỹ thuật (`NhatKyThaoTac`, `ThongBao`, `ThietBi`, `ZaloTinNhan`, `HangDoiKhoNgoai`) và các trường `CreatedAt`, `UpdatedAt`, `Id`; thao tác hàng loạt bằng `ExecuteUpdate`/SQL thô không được ghi. | `NhatKyThaoTac`, `NhatKy` | `qldt/src/CodeDream.Shared/Models/Operations.cs:586-589`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:11-18`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:68-72` |
| **Cổng phụ huynh / học sinh** | Phần QLĐT cho phụ huynh xem con mình và học sinh xem chính mình. | `CongPhService` | `qldt/src/CodeDream.Api/Services/CongPhService.cs:9` |
| **Nhắc tự động** | Dịch vụ nền QLĐT (mỗi 1 phút một lượt) gửi nhắc lịch học, nhắc BTVN qua Zalo OA; tắt trên một máy bằng `NHAC_TU_DONG_TAT=1`. | `NhacTuDongNen`, `NhacTuDong` | `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:5-11`, `qldt/src/CodeDream.Api/Program.cs:29` |
| **Zalo OA** | Tài khoản Zalo chính thức (Official Account) của trung tâm; QLĐT gửi tin qua Zalo Open API. | `ZaloService` | `qldt/src/CodeDream.Api/Services/ZaloService.cs:27-30` |
| **Lưu trữ / Google Drive** | QLĐT lưu file (theo lớp...) và đẩy lên Google Drive qua hàng đợi chạy nền. | `HangDoiDriveNen`, `DriveLuuTruService` | `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:4-5` |
| **Lead / CRM** | Khách tiềm năng và phần quản lý khách hàng. Trạng thái lead: `moi`, `dang_tu_van`, `hoc_thu`, `chot`, `mat`; nguồn `web_test` là từ web tuyển sinh. CRM nội bộ chỉ bật khi cờ `TinhNang.Sale` = true (hiện `false`); nhóm API tuyển sinh không phụ thuộc cờ này. | `Lead`, `NguonLead`, `TinhNang.Sale` | `qldt/src/CodeDream.Shared/Models/Crm.cs:6-28`, `qldt/src/CodeDream.Shared/TinhNang.cs:4-7`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:17` |
| **JWT (QLĐT)** | Token đăng nhập của QLĐT, ký HS256 bằng `JWT_SECRET`; vai trò được nạp lại từ CSDL mỗi yêu cầu. | `TokenService`, `RequireLogin` | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:12-15`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:27`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:36`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:60-79` |
| **Data Protection** | Cơ chế mã hoá của ASP.NET Core. QLĐT dùng để mã hoá bí mật trong CSDL (tên ứng dụng `CodeDream.Qldt`); trên Windows bọc thêm DPAPI. | `AddDataProtection` | `qldt/src/CodeDream.Api/Program.cs:34-37` |

## 5. Lớp học online (HocOnline)

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **LiveKit** | Máy chủ video mã nguồn mở (SFU WebRTC) tự cài; máy chủ HocOnline gọi API quản trị phòng và ghi hình qua Twirp. Cổng mặc định 7880. | `QuanTriPhong` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:20-24`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:30-43` |
| **Phòng chính / phòng nhóm** | Phòng LiveKit của lớp: `lop-{lopId}`; khi chia nhóm thêm `lop-{lopId}-n{số}`. Chỉ máy chủ web tạo phòng. | `TenPhong` | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:8-12`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:56-58` (máy chủ gọi `CreateRoom`), `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:25` (mã vào phòng mặc định không có quyền tạo phòng), `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:83` (chỉ mã quản trị của máy chủ có `TaoPhong`) |
| **Mã truy cập LiveKit** | JWT HS256 máy chủ ký bằng `LiveKit:ApiSecret` để trình duyệt vào phòng hoặc để máy chủ quản trị phòng, ghi hình. Mã vào phòng cấp với hạn 6 giờ (`HanMa`) cho mọi người; với học sinh hạn bị kẹp còn tối đa 10 phút (`HanMaHocSinh`). | `MaTruyCap`, `HanMa`, `HanMaHocSinh` | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:33-38`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:44-50`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:20`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:124-125` |
| **Ghi hình (Egress)** | Ghi phòng chính thành file MP4 bằng dịch vụ LiveKit Egress. | `BatDauGhi`, `StartRoomCompositeEgress` | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:168-178` |
| **Mốc buổi S / E / M / D** | Các mốc giờ của một buổi (giờ Việt Nam +07:00): S = giờ bắt đầu, E = giờ kết thúc theo QLĐT, M = lúc mở cửa lớp (S − `MoTruocPhut`, mặc định 15 phút), D = lúc tự kết thúc (E + `TuKetThucSauPhut`, mặc định 30 phút). | `MocBuoi` | `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:10-13`, `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:71-76` |
| **Đồng hồ lớp** | Dịch vụ nền chạy mỗi `LichHoc:ChuKyGiay` giây: đặt buổi hiện tại, quét người trong phòng (điểm danh), tự ghi hình, báo sắp kết thúc, tự kết thúc + chốt điểm danh, gửi lại hàng đợi QLĐT. | `DongHoLop`, `TuGhiHinh` | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:7-18`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:20-23`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:61-78` |
| **Chế độ thử (lớp học online)** | Công tắc chung của máy chủ, chỉ quản trị bật/tắt: bật thì học sinh và thầy cô vào lớp bất cứ lúc nào (bỏ khoá giờ học), nhưng buổi vẫn tính theo lịch thật. Khác với chế độ thử của Robo. | `CheDoThu` | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:11-14`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:83` |
| **Mời ra** | Người dạy đưa một học sinh ra khỏi lớp (`POST /api/lop/{id}/moi-ra`); học sinh bị chặn vào lại (403) cho tới khi người dạy cho vào lại (`POST /api/lop/{id}/cho-vao-lai`). ⚠️ Cần xác nhận: danh sách bị mời ra (giữ trong bộ nhớ, trạng thái lớp) có tự xoá khi buổi kết thúc hoặc máy chủ khởi động lại không (xem [Câu hỏi mở](#câu-hỏi-mở) số 9). | `/moi-ra`, `/cho-vao-lai`, `BiMoiRa` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:349-360`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:383-390`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:28-34`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:62` |
| **Chế độ chat** | `ca-lop` (mặc định), `chi-gv` (tin học sinh chỉ tới người dạy), `tat` (học sinh không chat). Phạm vi tin: `ca-lop`, `rieng`, `nguoi-day` (chỉ người dạy, do máy chủ tạo). | `CheDoChat`, `PhamVi` | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:16-18`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:26-33` |
| **Ảnh kiểm tra** | Ảnh màn hình và camera học sinh chụp khi người dạy kiểm tra đột xuất (JPEG ≤ 3 MB). | `AnhKiemTra` | `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:5-8` |
| **Thư mục lớp** | Nơi lưu ảnh thầy cô chọn giữ và gắn video ghi hình theo từng buổi. | `ThuMucLop` | `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:30-33` |
| **Thiết bị bắt buộc** | Cài đặt theo lớp buộc học sinh bật camera và/hoặc chia sẻ toàn màn hình; tắt thì chỉ cảnh báo hoặc cảnh báo rồi cho ra khỏi lớp sau `choGiay` giây (mặc định 60). ⚠️ Cần xác nhận: file nguồn chưa được commit (`git status` báo chưa theo dõi lúc viết), người đọc khác chưa kiểm được; tính năng có giữ trong bản phát hành không (xem [Câu hỏi mở](#câu-hỏi-mở) số 8). | `GiamSatThietBi`, `HanhDongThietBi` | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:8-32` |
| **Giờ vào lớp người dạy** | Lần đầu máy chủ thấy người dạy trong phòng của lớp (kẹp về M); gửi sang QLĐT để tính phút muộn và khoản trừ lương. | `VaoLopGv` | `hoc-online/src/CodeDream.HocOnline/Lop/VaoLopGv.cs:8-21` |
| **Giám sát AI** | Theo dõi học sinh trong giờ học bằng mô hình AI **chạy trong trình duyệt học sinh** (màn hình và camera); máy chủ chỉ kiểm hợp lệ, hợp nhất nhãn + số, lưu cảnh báo. Công tắc toàn cục `NhanDien:Bat` (mặc định bật) tắt thì mọi lớp coi như tắt và API `/ai/*` trả 404. Khi công tắc bật: lớp chưa có file cài đặt thì giám sát BẬT; có file nhưng đọc lỗi thì tạm TẮT. | `DieuPhoiAi`, `KhoAi`, `NhanDienOptions.Bat` | `hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:11-22`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:81-82`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:9-10` |
| **Mẫu màn hình / tín hiệu camera** | Dữ liệu trình duyệt học sinh gửi định kỳ cho giám sát AI: mẫu màn hình là nhãn và xác suất (không gửi ảnh, không gửi chữ OCR thô); tín hiệu camera là các số đếm (không hình). | `DieuPhoiAi` | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:169-294`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:403-443` |
| **Cảnh báo AI** | Bản ghi khi giám sát AI phát hiện: `man-hinh-choi`, `khong-thay-mat`, `nhin-ngoai`, `nham-mat`, `dien-thoai`, `tab-an`. | `LoaiCanhBao` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:104-112` |
| **Ảnh bằng chứng (bằng chứng AI)** | Ảnh JPEG màn hình học sinh, trình duyệt chỉ gửi khi máy chủ yêu cầu sau khi đã tạo cảnh báo; giữ `GiuBangChungNgay` (mặc định 7 ngày), mỗi lớp tối đa `BangChungToiDaMb` (300 MB). | `bang-chung/` | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:29-39`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45-46` |
| **Mẫu có nhãn** | Ảnh màn hình được chép lại khi người dạy đánh giá cảnh báo Đúng/Sai, dùng làm dữ liệu huấn luyện; không tự xoá. | `nhan/`, `manifest.jsonl` | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:25-37` |
| **Chống CSRF (HocOnline)** | API thay đổi dữ liệu chỉ nhận yêu cầu có header `X-Requested-With: hoc-online` hoặc `Sec-Fetch-Site: same-origin`. | — | `hoc-online/src/CodeDream.HocOnline/Program.cs:179-186` |

## 6. Tích hợp giữa các hệ thống

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **Khoá tích hợp** | Chuỗi bí mật dùng chung giữa hai máy chủ, gửi trong header `X-Tich-Hop-Key`, so sánh thời gian hằng. Thiếu khoá ở bên nhận → 503; sai khoá → 401. Phía QLĐT: API tích hợp không dùng JWT, không lọc IP. Phía web học code: API tích hợp (`/api/tich-hop/tuyen-sinh/cham`, `/api/tich-hop/qldt/*`) không cần đăng nhập nhưng vẫn qua bộ lọc mạng chung (khi `TruyCap:ChiTailscale` bật: chỉ máy chủ, Tailscale, LAN nếu `ChoCungWifi`, hoặc Funnel/Cloudflare đã bật). | `X-Tich-Hop-Key` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `hoc-code/src/CodeDream.HocCode/Program.cs:129-142`, `hoc-code/src/CodeDream.HocCode/Program.cs:160-165`, `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:23-30` |
| **`TICH_HOP_HOC_CODE_KEY`** | Biến môi trường QLĐT cho nhóm `/api/v1/tich-hop/hoc-code/*`. Web học code (`Qldt.KhoaTichHop` trong `api-keys.json`) và lớp học online (`Qldt:KhoaTichHop` trong `bi-mat.json`, hoặc biến môi trường `Qldt__KhoaTichHop` khi chạy bằng script) dùng **cùng** giá trị này. | — | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:53`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:18-22`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-16`, `scripts/codedream.py:588-618`, `scripts/codedream.py:928-933` |
| **`TICH_HOP_TUYEN_SINH_KEY`** | Biến môi trường QLĐT cho nhóm `/api/v1/tich-hop/tuyen-sinh/*` (web tuyển sinh gọi). | — | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64` |
| **`TuyenSinh.KhoaTichHop`** | Khoá trong `api-keys.json` của web học code cho `POST /api/tich-hop/tuyen-sinh/cham`; để trống = tắt. | `ApiKeyFile` | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-31`, `hoc-code/src/CodeDream.HocCode/Program.cs:490` |
| **A1, A2, A3, A6** | Tên gọi trong thiết kế lớp học online cho các API QLĐT nó dùng: A1 đọc buổi của lớp; A2 đọc điểm danh của buổi; A3 ghi điểm danh; A6 ghi giờ vào lớp của người dạy. | — | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:82-88` |
| **Bài test đầu vào** | Bài lập trình người quan tâm làm trên web tuyển sinh; code được web học code chấm, kết quả thành lead ở QLĐT. | `/tich-hop/tuyen-sinh/cham`, `web_test` | `hoc-code/src/CodeDream.HocCode/Program.cs:490`, `qldt/src/CodeDream.Shared/Models/Crm.cs:23-24` |

## 7. Mạng, triển khai, vận hành

| Thuật ngữ | Nghĩa | Trong code | Nguồn |
| --- | --- | --- | --- |
| **Tailscale** | Mạng riêng ảo; người dùng ở xa vào web học code qua địa chỉ Tailscale (`100.64.0.0/10`, `fd7a:115c:a1e0::/48`). | `LocMang` | `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:12-14` |
| **Lọc mạng** | Khi `TruyCap:ChiTailscale` bật (mặc định), web học code chỉ nhận kết nối từ máy chủ, Tailscale, LAN (nếu `ChoCungWifi`), hoặc Funnel/Cloudflare đã bật. | `TruyCap:*` | `hoc-code/src/CodeDream.HocCode/Program.cs:128-142`, `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:23-30` |
| **Tailscale Funnel / Cloudflare Tunnel** | Hai cách đưa web ra Internet qua đường hầm; web học code nhận biết bằng header `Tailscale-Funnel-Request` / `CF-Connecting-IP` (chỉ tin khi kết nối từ máy chủ) và chặn nếu `TruyCap:ChoFunnel` / `ChoCloudflare` chưa bật. | `NguonVao` | `hoc-code/src/CodeDream.HocCode/Program.cs:109-124`, `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:42-49` |
| **`scripts/codedream.py`** | Script cài đặt và chạy cả hệ sinh thái theo thương hiệu (`--thuong-hieu codedream\|deepcode`, mặc định `codedream`). Tự sinh khoá tích hợp QLĐT–học code (`TICH_HOP_HOC_CODE_KEY`) nếu chưa có và điền cho QLĐT (`.env`), web học code (`Qldt.KhoaTichHop`) và lớp học online (`bi-mat*.json` / `Qldt__KhoaTichHop`); khoá lệch thì chỉ báo, không ghi đè. Khoá tuyển sinh (`TuyenSinh.KhoaTichHop`) không sinh tự động: để trống. | `THUONG_HIEU` | `scripts/codedream.py:10`, `scripts/codedream.py:79-88`, `scripts/codedream.py:405`, `scripts/codedream.py:473-474`, `scripts/codedream.py:481-520`, `scripts/codedream.py:588-618`, `scripts/codedream.py:928-933` |
| **File bí mật** | `.gitignore` loại khỏi git: `api-keys.json` / `api-keys.deepcode.json` (web học code), `bi-mat.json` / `bi-mat.DeepCode.json` (lớp học online), `.env` / `.env.deepcode` (API QLĐT). | — | `.gitignore:4-10`, `.gitignore:39-40`, `.gitignore:61-62`, `scripts/codedream.py:80-87`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| **VPS (LiveKit)** | Máy chủ thuê ngoài chạy LiveKit; máy trung tâm nối về bằng đường hầm SSH (theo cấu hình `compose.vps.yaml`). | — | `hoc-online/livekit/compose.vps.yaml:1-10` |

## 8. Quy ước mã và mức độ trong bộ tài liệu

### 8.1 Định dạng mã

Mỗi mã có dạng `<HỆ>-<LOẠI>-<...>-<số 2 chữ số>`, chỉ gồm chữ in hoa, số, gạch ngang. Mã không tái sử dụng.

| Phần | Giá trị | Nghĩa |
| --- | --- | --- |
| HỆ | HC | Web học code, phần chung hai thương hiệu |
| HỆ | DC | Riêng DeepCode |
| HỆ | QL | QLĐT |
| HỆ | HO | Lớp học online |
| HỆ | TH | Tích hợp giữa các hệ thống, kể cả web tuyển sinh |
| LOẠI | BR | Yêu cầu nghiệp vụ (Business Requirement), định nghĩa ở [01-BRD.md](01-BRD.md) |
| LOẠI | UR-&lt;ACTOR&gt; | Yêu cầu người dùng (User Requirement) theo actor, định nghĩa ở [02-URD.md](02-URD.md) |
| LOẠI | FR-&lt;MODULE&gt; | Yêu cầu chức năng (Functional Requirement) theo module, định nghĩa ở SRS của hệ thống tương ứng ([03.1](03.1-SRS-hoc-code.md), [03.2](03.2-SRS-qldt.md), [03.3](03.3-SRS-hoc-online.md), [03.4](03.4-SRS-tich-hop.md)) |
| LOẠI | NFR | Yêu cầu phi chức năng (Non-Functional Requirement), định nghĩa ở [03-SRS.md](03-SRS.md) |
| LOẠI | TC-&lt;MODULE&gt; | Ca kiểm thử (Test Case), định nghĩa ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md) |
| LOẠI | RR | Rủi ro, định nghĩa ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |

Ví dụ minh hoạ định dạng (chỉ là mẫu, không phải mã đã định nghĩa):

```
<HỆ>-BR-01            ví dụ dạng: HC-BR-01
<HỆ>-UR-<ACTOR>-03    ví dụ dạng: QL-UR-GV-03
<HỆ>-FR-<MODULE>-02   ví dụ dạng: HO-FR-AI-02, TH-FR-TS-01
<HỆ>-NFR-05           ví dụ dạng: HC-NFR-05
<HỆ>-TC-<MODULE>-01   ví dụ dạng: QL-TC-LOP-01
<HỆ>-RR-03            ví dụ dạng: HC-RR-03
```

Viết tắt actor trong mã UR:

| Viết tắt | Actor |
| --- | --- |
| HS | Học sinh |
| GV | Giáo viên (thầy cô) |
| PH | Phụ huynh |
| QT | Quản trị |
| QL | Quản lý |
| NV | Nhân viên |
| VH | Vận hành |
| HT | Hệ thống ngoài |

Quy tắc:

- Một mã chỉ được **định nghĩa** một lần, trong tài liệu sở hữu loại mã đó. "Định nghĩa" là mã đứng ở ô đầu tiên của một dòng bảng, hoặc đứng đầu một tiêu đề. Mọi chỗ khác chỉ nhắc tới.
- Mã kiểu cũ không có tiền tố hệ thống (bản 1.0) không còn dùng; bảng đổi mã cũ sang mã mới chỉ nằm ở [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md).
- Liên kết giữa các mã (mục tiêu → yêu cầu → code → kiểm thử) do [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md) đảm nhận.
- Script `docs/cong-cu/kiem-tra-tai-lieu.cs` kiểm mã, liên kết, nguồn, API, câu hỏi mở (`dotnet run docs/cong-cu/kiem-tra-tai-lieu.cs` từ gốc repo).

### 8.2 Mức độ, ưu tiên, đánh dấu

| Thuật ngữ | Nghĩa |
| --- | --- |
| **Đã làm** | Yêu cầu/biện pháp/chức năng có trong code; luôn kèm nguồn `đường/dẫn:dòng`. |
| **Đề xuất** | Chưa có trong code; là việc nên làm. Tách cột hoặc nhóm riêng, không trộn với "Đã làm". |
| **Nguồn** | Trích dẫn dạng `đường/dẫn/từ/gốc/repo.cs:dòng` hoặc `:dòng-dòng`. |
| **⚠️ Cần xác nhận** | Chỗ code không trả lời được hoặc chờ quyết định của chủ dự án; gom vào mục "Câu hỏi mở" cuối mỗi tài liệu. |
| **Vấn đề mở** | Chỗ code và README/tài liệu cũ lệch nhau; ghi cả hai nguồn, không tự chọn bên đúng. |
| **MoSCoW** | Mức ưu tiên: `M` (Must, bắt buộc), `S` (Should, nên có), `C` (Could, có thì tốt), `W` (Won't, không làm ở giai đoạn này). |

## 9. Viết tắt chung

| Viết tắt | Nghĩa |
| --- | --- |
| BRD / URD / SRS | Business / User / Software Requirements (Specification) Document: tài liệu yêu cầu nghiệp vụ / người dùng / đặc tả yêu cầu phần mềm. |
| SAD | Software Architecture Document: tài liệu kiến trúc. |
| RBAC | Role-Based Access Control: phân quyền theo vai trò. |
| RTM | Requirements Traceability Matrix: ma trận truy vết yêu cầu. |
| ADR | Architecture Decision Record: hồ sơ quyết định kiến trúc (thư mục [adr/](adr/README.md)). |
| NFR | Non-Functional Requirement: yêu cầu phi chức năng. |
| DoD | Definition of Done: điều kiện để coi một việc là xong. |
| UAT | User Acceptance Testing: kiểm thử chấp nhận của người dùng. |
| E2E | End-to-end: kiểm thử đầu–cuối qua giao diện thật. |
| RPO / RTO | Lượng dữ liệu tối đa chấp nhận mất / thời gian tối đa để khôi phục dịch vụ. |
| C4 / arc42 | Hai khung mô tả kiến trúc phần mềm (sơ đồ ngữ cảnh–container–thành phần; mẫu mục lục kiến trúc). |
| ISO/IEC/IEEE 29148 | Chuẩn kỹ thuật yêu cầu (cấu trúc BRD, URD, SRS). |
| ISO/IEC 25010 | Mô hình chất lượng sản phẩm phần mềm (phân loại yêu cầu phi chức năng). |
| ISO/IEC/IEEE 29119-3 | Chuẩn tài liệu kiểm thử. |
| OWASP ASVS 4.0 L1 | Tiêu chuẩn kiểm tra bảo mật ứng dụng của OWASP, mức 1. |
| DLCN | Dữ liệu cá nhân (theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP; mọi diễn giải pháp lý cần pháp chế xác nhận). |
| DPIA | Đánh giá tác động xử lý dữ liệu cá nhân (Data Protection Impact Assessment); cần pháp chế xác nhận cách áp dụng. |
| JWT | JSON Web Token: token đăng nhập có chữ ký. |
| CSRF | Cross-Site Request Forgery: giả mạo yêu cầu từ trang khác. |
| CORS | Cross-Origin Resource Sharing: luật cho trình duyệt gọi API khác nguồn. |
| CSP / HSTS | Content Security Policy / HTTP Strict Transport Security: header bảo mật trình duyệt. |
| DPAPI | Data Protection API của Windows, dùng để bọc khoá mã hoá. |
| SFU | Selective Forwarding Unit: máy chủ video chuyển tiếp luồng (LiveKit). |
| WebRTC | Chuẩn truyền âm thanh/video thời gian thực trong trình duyệt. |
| OCR | Nhận dạng chữ trong ảnh. |
| JSONL / NDJSON | JSON Lines / Newline-Delimited JSON: mỗi dòng một đối tượng JSON. |
| MAUI | .NET Multi-platform App UI: khung làm app di động (app QLĐT). |
| EF Core | Entity Framework Core: thư viện truy cập CSDL của QLĐT. |

## Vấn đề mở

| Số | Vấn đề | Nguồn A | Nguồn B |
| --- | --- | --- | --- |
| 1 | Chú thích trong code vẫn gọi DeepCode là "nhánh deepcode" và nói "mỗi nhánh chỉ khác nhau ở file cấu hình", trong khi ADR-0008 ghi đã gộp thành một repo, hai thương hiệu chạy từ cùng một bản checkout, chỉ khác cấu hình. | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:10-13` | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:18-19` |
| 2 | Bản 1.0 của tài liệu này ghi CSDL ẩn là `<tên>_an1..4`; trong kho có CSDL chỉ có hai bản ẩn (ví dụ `thamtu_an1.sql`, `thamtu_an2.sql`). Bản này đã sửa thành "số bản khác nhau theo CSDL". | `git show HEAD:hoc-code/docs/00-thuat-ngu.md` (dòng "CSDL công khai / ẩn") | file trong `hoc-code/src/CodeDream.HocCode/Data/sql/csdl/`: `thamtu_an1.sql`, `thamtu_an2.sql` (2 bản), `trong_an1.sql` (1 bản), `cuahang_an1.sql`…`cuahang_an4.sql` (4 bản); xem bằng `git ls-files hoc-code/src/CodeDream.HocCode/Data/sql/csdl` |
| 3 | Bản 1.0 viết tắt thầy cô là "TC", trùng với loại mã ca kiểm thử TC. Bản này bỏ viết tắt "TC" cho thầy cô; tài liệu khác còn dùng thì cần sửa. | `git show HEAD:hoc-code/docs/00-thuat-ngu.md` (dòng "Thầy cô (TC)") | mục [8.1](#81-định-dạng-mã) |
| 4 | Hai khái niệm khác nhau cùng tên "chế độ thử": Robo không có key AI (web học code) và công tắc bỏ khoá giờ học (lớp học online). Tài liệu này phân biệt bằng tên kèm hệ thống trong ngoặc. | `hoc-code/src/CodeDream.HocCode/AI/MockProvider.cs:26` | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:11-14` |
| 5 | Các tài liệu trong `docs/` đang dùng mã tài liệu không thống nhất (ví dụ `CD-DOC-01-BRD`, `TL-03-SRS`, `SRS-HC-CN`, `TL09-VH`). | phần đầu [01-BRD.md](01-BRD.md) | phần đầu [03-SRS.md](03-SRS.md), [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md) |

## Câu hỏi mở

| Số | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt tài liệu thuật ngữ: chủ dự án, đại diện giáo viên, hay cả hai? | Chủ dự án | Trạng thái tài liệu, bảng phê duyệt |
| 2 | Quy ước mã tài liệu chung cho bộ `docs/` là gì (đang tạm dùng `TL-00-TN`)? | Chủ dự án | Phần đầu mọi tài liệu (Vấn đề mở số 5) |
| 3 | Tên gọi chính thức dùng với người ngoài (đối tác, cơ quan quản lý): "web học code" hay "HocCode"; "lớp học online" hay "HocOnline"; "QLĐT" viết đầy đủ thế nào? | Chủ dự án | Cách viết trong BRD và hồ sơ dữ liệu học sinh |
| 4 | Thống nhất dùng "học sinh" (người dùng đăng nhập) và "học viên" (hồ sơ QLĐT) như tài liệu này đề xuất, hay gộp một từ? | Chủ dự án, đại diện giáo viên | Câu chữ trong URD, giao diện |
| 5 | Tên chính thức và chủ sở hữu của web tuyển sinh (repo "AI tư vấn tuyển sinh", app `CodeDream.TuyenSinh` theo chú thích code) là gì? Repo đó có thuộc phạm vi bộ tài liệu không? | Chủ dự án | Phạm vi tích hợp, mục 1 và 6 |
| 6 | Có đổi tên một trong hai "chế độ thử" để tránh nhầm (Vấn đề mở số 4)? | Chủ dự án, lập trình viên | Thuật ngữ trong SRS và giao diện |
| 7 | Sau khi Nộp, web học code trả về trình duyệt đầu vào, đầu ra mong đợi của từng test ẩn (cắt 2000 ký tự), chỉ che khi bài nằm trong đề thi chưa đóng (`hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:36-50`, `hoc-code/src/CodeDream.HocCode/Program.cs:478-480`), trong khi chú thích ở `hoc-code/src/CodeDream.HocCode/Program.cs:255` nói test ẩn ở lại máy chủ. Đây là chủ ý (để học sinh tự sửa) hay cần che? | Chủ dự án, đại diện giáo viên | Định nghĩa "test ẩn"; rủi ro lộ test ẩn ([10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)) |
| 8 | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs` (thiết bị bắt buộc) chưa được commit lúc viết. Tính năng này có thuộc bản phát hành không, khi nào commit? | Lập trình viên | Thuật ngữ "Thiết bị bắt buộc"; nguồn kiểm được của mục 5 |
| 9 | Danh sách học sinh bị mời ra (`BiMoiRa`, giữ trong trạng thái lớp ở bộ nhớ, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:62`) có tự xoá khi buổi kết thúc hoặc máy chủ khởi động lại không? Code chỉ thấy chỗ thêm (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:360`) và chỗ bỏ bằng "cho vào lại" (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:389`). | Lập trình viên | Định nghĩa "Mời ra" |
