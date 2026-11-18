# SRS · Đặc tả yêu cầu phần mềm

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Chuẩn | ISO/IEC/IEEE 29148:2018 (mục 9.6), phân loại chất lượng theo ISO/IEC 25010:2023 |
| Truy vết lên | [URD](02-URD.md) |
| Phạm vi code | `src/CodeDream.HocCode` |

## 1. Giới thiệu

### 1.1 Mục đích
Mô tả đầy đủ, kiểm chứng được những gì web học code phải làm, làm cho lập trình viên và kiểm thử viên. Mỗi yêu cầu có mã duy nhất, mức ưu tiên (MoSCoW), cách kiểm chứng (T = test tự động, I = kiểm tra thủ công, A = phân tích/đọc code, D = trình diễn) và nơi hiện thực.

### 1.2 Tổng quan sản phẩm
Ứng dụng ASP.NET Core (.NET 10, Minimal API) phục vụ giao diện tĩnh (`wwwroot`, JavaScript thuần) và API JSON ở `/api`. Phụ thuộc ngoài: QLĐT (xác thực, lớp, thông báo), nhà cung cấp AI, Docker (hộp cách ly), MySQL (máy chấm SQL). Kiến trúc ở [05-kien-truc.md](05-kien-truc.md).

### 1.3 Môi trường vận hành
- Máy chủ: macOS, Windows 10/11 hoặc Linux; .NET 10; Docker; MySQL 8; Python 3 (khi không có Docker).
- Máy khách: trình duyệt hiện đại có Web Worker và WebAssembly (Pyodide cho Python khi chạy thử).
- Mạng: localhost, Tailscale (100.64.0.0/10), tuỳ chọn mạng nội bộ.

## 2. Yêu cầu chức năng

### 2.1 Xác thực và phiên (XT)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-XT-01 | Hệ thống phải xác thực bằng API `/auth/login` của QLĐT; không lưu mật khẩu người dùng. | M | T, A | `HoiDapEndpoints` `/dang-nhap`, `QldtClient.DangNhapAsync` |
| FR-XT-02 | Hệ thống phải quy đổi vai trò QLĐT: `admin` → `quan-tri`; `giao_vien`/`tro_giang`/`quan_ly` → `thay-co`; `hoc_sinh` → `hoc-sinh`; vai trò khác → từ chối (403). Nhiều vai trò thì lấy vai trò cao nhất theo thứ tự trên. | M | T | `VaiTroHocCode.TuQldt` |
| FR-XT-03 | Với học sinh, hệ thống phải lấy `hocVienId` từ QLĐT khi đăng nhập; không gắn học viên → từ chối với thông báo "chưa gắn với học viên nào". | M | T | `/dang-nhap` |
| FR-XT-04 | Phiên lưu trong cookie `hoc_code_dang_nhap` (HttpOnly, SameSite=Lax), hạn 7 ngày, gia hạn trượt. | M | A | `Program.cs` |
| FR-XT-05 | Sai mật khẩu quá 10 lần trong 10 phút từ một IP → chặn đăng nhập 10 phút (429). Đăng nhập đúng xoá bộ đếm. | M | T | `DangNhapSai` |
| FR-XT-06 | Quên mật khẩu: nhận tên đăng nhập + SĐT bố/mẹ + mật khẩu mới (≥ 6 ký tự); QLĐT xác minh và đặt lại. Giới hạn 10 lần/10 phút/IP (QLĐT còn chặn 5 lần sai/30 phút/tài khoản). | S | T | `/quen-mat-khau` |
| FR-XT-07 | Quên tên đăng nhập: nhận họ tên + SĐT bố/mẹ; trả tên đăng nhập nếu khớp. Dùng chung bộ đếm với FR-XT-06. Thông báo lỗi không tiết lộ trường nào sai. | S | T | `/quen-tai-khoan` |
| FR-XT-08 | Mọi trang và API, trừ danh sách cho phép (trang đăng nhập/quên, `app.css`, `app.js`, favicon, `/api/dang-nhap`, `/api/quen-*`, `/api/dang-xuat`, `/api/toi`, `/api/qldt/kiem-tra`, `/api/tich-hop/tuyen-sinh/cham`), phải yêu cầu đăng nhập: trang HTML chuyển về `/dang-nhap.html?tiep=…`, API trả 401. | M | T | middleware trong `Program.cs` |
| FR-XT-09 | `GET /api/toi` trả họ tên, vai trò, danh sách lớp (học sinh: lớp đang học; người dạy: lớp phụ trách, không kèm học viên). QLĐT lỗi thì vẫn trả thông tin phiên kèm `loiQldt`. | M | T | `/toi` |
| FR-XT-10 | Cookie ẩn danh `hv` (1 năm) được cấp cho mọi trình duyệt, chỉ dùng làm khoá phiên chat/hạn mức khi chưa đăng nhập. | C | A | `Program.cs` |

### 2.2 Kiểm soát truy cập mạng (MG)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-MG-01 | Khi `TruyCap:ChiTailscale = true`, chỉ nhận yêu cầu từ loopback và dải Tailscale (100.64.0.0/10, fd7a:115c:a1e0::/48); còn lại trả 403 với thông báo tiếng Việt. | M | T | `LocMang` |
| FR-MG-02 | Khi `TruyCap:ChoCungWifi = true`, nhận thêm dải nội bộ (10/8, 172.16/12, 192.168/16, fc00::/7, fe80::/10). | S | T | `LocMang` |

### 2.3 Nội dung bài học (BH)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-BH-01 | Nạp chương từ `Data/chuong/<id>/chuong.json` và bài từ `bai/<id>.json` khi khởi động. | M | T | `BaiHocStore` |
| FR-BH-02 | `GET /api/chuong`, `GET /api/bai-hoc` trả danh sách tóm tắt (không có đề đầy đủ, test, gợi ý). | M | T | `Program.cs` |
| FR-BH-03 | `GET /api/bai-hoc/{id}` trả đề và test công khai, số test ẩn (`soTestAn`), có bộ chấm riêng hay không (`coKiemTra`); **không** trả test ẩn, gợi ý soạn sẵn, lời giải. | M | T, A | `Program.cs` |
| FR-BH-04 | Bài không bao giờ chứa lời giải mẫu; lời giải chỉ ở `NguonBai/` ngoài web. | M | A | `Models/BaiHoc.cs` |
| FR-BH-05 | Test ẩn đọc từ `test-an/<id>.json.gz` (hoặc `.json`) chỉ khi có người nộp bài đó. | M | T | `BaiHocStore` |

### 2.4 Chạy và chấm code (CC)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-CC-01 | Hỗ trợ 8 ngôn ngữ cấu hình trong `ChayCode:NgonNgu`: Python 3, C++17, C11, Java, JavaScript (Node), C#, Go, MySQL. Ngôn ngữ chưa cài hiện mờ (`GET /api/ngon-ngu`). | M | T | `BoChayCode` |
| FR-CC-02 | Python khi **chạy thử** chạy trong trình duyệt (Pyodide, Web Worker); khi **nộp** chạy ở máy chủ. | M | D | `python-worker.js`, `ChamBai` |
| FR-CC-03 | `POST /api/chay` chạy code với tối đa 20 đầu vào; `POST /api/nop` chấm với ví dụ + test ẩn (tối đa 300 test). Code tối đa 50.000 ký tự. | M | T | `BoChayCode`, `ChamBai` |
| FR-CC-04 | Chỉ cho chạy/nộp khi: ngôn ngữ là SQL, **hoặc** có hộp cách ly Docker, **hoặc** yêu cầu đến từ loopback. Ngược lại 403. | M | T | `DuocChayCode` |
| FR-CC-05 | Mỗi test chạy tối đa `GiayChayToiDa` (3 s) → TLE; biên dịch tối đa `GiayBienDichToiDa` (20 s; C# 90 s, Go 60 s) → CE. Vượt bộ nhớ → RE với thông báo. | M | T | `BoChayCode` |
| FR-CC-06 | So đáp án theo `soSanh` của bài: `token` (từng từ), `so-thuc` (lệch ≤ 1e-6), `dong` (từng dòng, bỏ dấu cách cuối), `kiem-tra` (bộ chấm riêng `kiem-tra/<id>.py`, mã thoát 0 = đúng). | M | T | `ChamBai.Khop` |
| FR-CC-07 | Kết quả nộp trả từng test kèm đầu vào, đáp án, đầu ra; mỗi ô cắt ở 2.000 ký tự và thêm `...`. | M | T | `ChamBai.KyTuHienToiDa` |
| FR-CC-08 | Hộp cách ly (khi có Docker): container biên dịch và chạy **không mạng**, `--cap-drop ALL`, `no-new-privileges`, ổ gốc chỉ đọc, chạy bằng user thường. Container chạy bài: RAM `MbBoNhoToiDa` (1024 MB), 1 CPU, 64 tiến trình, `/tmp` 16 MB noexec, thư mục bài chỉ đọc. Container bị xoá sau khi chạy. | M | T (`HopDocker`) | `HopDocker` |
| FR-CC-09 | `ChayCode:CachLy` = `tu-dong` (dùng Docker nếu có) hoặc `khong`. | S | A | `ChayCodeOptions` |

### 2.5 Máy chấm SQL (SQL)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-SQL-01 | Tự bật MySQL riêng ở `127.0.0.1:3398`, dữ liệu `du-lieu/mysql/`, mật khẩu quản trị ngẫu nhiên; hoặc dùng `Sql:ChuoiKetNoiQuanTri`. | M | T | `MaySql` |
| FR-SQL-02 | Mỗi lần chạy tạo tài khoản MySQL tạm chỉ thấy đúng một CSDL, xoá sau khi chạy; không có quyền FILE. | M | T, A | `MaySql` |
| FR-SQL-03 | Bài truy vấn chỉ `SELECT` trên `mau_<tên>`; bài thay đổi dữ liệu (`@kiemtra`) chạy trên bản sao tạm rồi chạy câu kiểm tra. | M | T | `MaySql` |
| FR-SQL-04 | Mỗi câu tối đa 3 giây, tối đa 5.000 dòng; `NOW()`/`CURDATE()` cố định `2025-11-20 09:00:00`. | M | T | `SqlOptions` |
| FR-SQL-05 | So kết quả `bang` (không theo thứ tự) / `bang-thu-tu`; so số cột, thứ tự cột, giá trị (số so theo giá trị); không so tên cột. | M | T | `MaySql` |
| FR-SQL-06 | CSDL ẩn (`_an1..4`) chỉ dùng khi nộp; `/api/chay` và `/api/sql/csdl/{ten}` chỉ với CSDL công khai. | M | T | `MaySql.CongKhai` |
| FR-SQL-07 | Bỏ qua `USE …;` và `CREATE DATABASE …;` trong bài của học sinh. | S | T | `MaySql` |

### 2.6 Tiến độ (TD)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-TD-01 | Mỗi lần nộp của người đã đăng nhập ghi thêm một dòng (bài, ngôn ngữ, code, kết quả, số đúng/tổng, thời gian, lúc nộp) vào `du-lieu/bai-nop/<userId>.jsonl`; không ghi đè. | M | T | `BaiNopStore` |
| FR-TD-02 | Trạng thái bài: `dung` nếu có ít nhất một lần AC; `sai` nếu đã nộp nhưng chưa AC; không có = chưa làm. | M | T | `BaiNopStore.TrangThai` |
| FR-TD-03 | `GET /api/tien-do` trả trạng thái các bài của chính người đăng nhập; `GET /api/bai-nop/{baiId}` trả lịch sử nộp bài đó của chính họ. | M | T | `Program.cs` |
| FR-TD-04 | Nút "Chạy" không ghi tiến độ. | M | T | `Program.cs` |
| FR-TD-05 | Người dạy xem tiến độ một lớp (`/api/thay-co/lop/{lopId}/tien-do`) chỉ khi lớp đó có trong danh sách QLĐT trả cho họ; chỉ học viên đang trong lớp; sắp theo tên (vi-VN). | M | T | `TienDoLopService` |
| FR-TD-06 | Người dạy xem lịch sử nộp kèm code của một học viên chỉ khi học viên thuộc lớp đó. | M | T | `TienDoLopService.LichSuAsync` |

### 2.7 Trợ giảng Robo (RB)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-RB-01 | Phiên chat và hạn mức tính theo `userId` (đã đăng nhập), dự phòng theo cookie `hv`. | M | T | `Program.cs` |
| FR-RB-02 | Bậc gợi ý = min(1 + số lần "Gợi ý thêm", `bacGoiYToiDa` của bài, 4); "Phân tích lỗi sai" luôn ở bậc ≤ 2. Học sinh không tự đặt được bậc. | M | T | `TroGiangService.TinhBac` |
| FR-RB-03 | Nút "Gợi ý" chỉ trả gợi ý soạn sẵn (không gọi model); khớp theo `loai`, `bac`, `dauVao`, `nhan`, `chua`, `ngonNgu`; gợi ý khớp nhiều điều kiện hơn thắng; lỗi CE khớp thông báo trong `goi-y-chung.json` ưu tiên. Không có gợi ý khớp → nhắc bấm "Phân tích lỗi sai". | M | T | `GoiYSoanSan` |
| FR-RB-04 | Bấm "Gợi ý thêm" liên tục với cùng bài nộp phải cách nhau `GiayChoGoiYThem` (20 s) hoặc đã sửa code; đổi loại lỗi về bậc 1; sửa code không làm tụt bậc. | M | T | `TroGiangService` |
| FR-RB-05 | "Phân tích lỗi sai" tối đa `SoLanPhanTichMoiBai` (2) lần/bài/học viên; cùng code + cùng kết quả thì nhắc lại phân tích cũ không trừ lượt; lần gọi model lỗi không trừ lượt. `GET /api/tro-giang/luot-phan-tich` trả số lượt còn lại. | M | T | `TroGiangService` |
| FR-RB-06 | Hạn mức: `SoCauMoiNgayMoiHocVien` (30) và `SoCauMoiNgayMoiIp` (100) câu/ngày; vượt → 429. | M | T | `TroGiangService` |
| FR-RB-07 | Chọn nấc model: Rẻ cho CE/bậc 1/kiểm tra lộ; Vừa cho bậc 2–3; Mạnh cho bậc 4 và TLE. Lỗi 503/429/hết giờ → thử lại rồi lùi nấc Mạnh → Vừa → Rẻ. `ChiaNacModel = false` → luôn nấc Vừa. | M | T | `TroGiangService`, `ProviderRegistry` |
| FR-RB-08 | Mỗi câu tối đa `GiayToiDaMotCau` (40 s) tính cả thử lại và kiểm tra; quá hạn → báo hỏi lại, không tính lượt. Mỗi lượt gọi HTTP tối đa 15 s. | M | T | `Program.cs`, `TroGiangService` |
| FR-RB-09 | Kiểm tra lộ lời giải trước khi hiển thị: đếm dòng code trong câu trả lời, rồi model rẻ chấm (`{"lo_loi_giai": bool}`); lộ → viết lại một lần; vẫn lộ → chuyển thầy cô. Bỏ lượt chấm model cho câu < `SoChuCauNgan` (60) chữ không có code. | M | T | `KiemTraDapAn` |
| FR-RB-10 | Lưu sẵn tối đa `SoCauTraLoiLuuSan` (2000) câu trả lời; cùng bài + code + câu hỏi → trả câu lưu sẵn. | S | T | `TroGiangService` |
| FR-RB-11 | Gửi model tối đa `SoTinNhanLichSu` tin gần nhất; code > `SoDongCodeToiDa` (300) dòng chỉ gửi đoạn quanh dòng lỗi; câu hỏi cắt ở 500 ký tự; code tối đa 20.000 ký tự; mỗi ô kết quả gửi Robo tối đa 300 ký tự. | M | T | `PromptBuilder` |
| FR-RB-12 | `POST /api/tro-giang/hoi-truc-tiep` trả NDJSON: các dòng `{"loai":"buoc"}`, cuối là `xong` hoặc `loi` (kèm mã). Không gửi nội dung trước khi kiểm tra lộ xong. | M | T | `Program.cs` |
| FR-RB-13 | Lưu lịch sử chat theo học viên + bài ở `du-lieu/phien/`; `GET /api/tro-giang/lich-su?baiId=` trả lại để hiện khi mở bài. | S | T | `PhienStore` |
| FR-RB-14 | Không có API key → chế độ thử (`MockProvider`), báo ở `GET /api/trang-thai`. | M | T | `ProviderRegistry` |
| FR-RB-15 | Nhà cung cấp hỗ trợ: Gemini, Claude (Anthropic), tương thích OpenAI (OpenAI, Groq, OpenRouter). Nhiều key/nhà cung cấp, xoay vòng (`KeyPool`). | M | T | `AI/` |
| FR-RB-16 | Ghi thống kê token (vào, ra, đọc cache) theo vai trò lượt gọi, nhà cung cấp, model; đếm câu trả lời từ bộ nhớ, soạn sẵn, viết lại, chuyển thầy cô, bị chặn bấm liên tục; xem ở `GET /api/thong-ke`. Chỉ giữ trong bộ nhớ. | S | T | `ThongKeToken` |

### 2.8 Hỏi thầy cô (HD)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-HD-01 | Chỉ học sinh có `hocVienId` gửi được câu hỏi; nội dung 1–2.000 ký tự; code ≤ 20.000 ký tự; tối đa 10 câu/ngày (theo ngày giờ Việt Nam, UTC+7). | M | T | `HoiDapService.GuiCauHoiAsync` |
| FR-HD-02 | Câu hỏi gắn lớp (lớp chỉ định phải là lớp em đang học, mặc định lớp đầu tiên) và danh sách người dạy của lớp tại thời điểm gửi. Lớp không có người dạy → lỗi. | M | T | `HoiDapService` |
| FR-HD-03 | Lưu kèm tối đa 30 test (ưu tiên test sai, giữ thứ tự), mỗi ô ≤ 4.000 ký tự, và 3 gợi ý Robo gần nhất (mỗi cái ≤ 600 ký tự). | M | T | `GonTests` |
| FR-HD-04 | Gửi thông báo QLĐT cho từng người dạy, link `/thay-co/#<id>`; lỗi gửi thông báo chỉ ghi log. | M | T | `GuiThongBaoAsync` |
| FR-HD-05 | Học sinh chỉ thấy, đọc, nhắn tiếp câu hỏi của chính mình (khác chủ → 404). Nhắn tiếp kèm code mới thì thay code, kết quả chấm, test. Câu "đã xong" mở lại thành "đang trao đổi". | M | T | `HoiDapService` |
| FR-HD-06 | Người dạy thấy câu hỏi khi: là quản trị, **hoặc** có tên trong `NguoiDayIds`, **hoặc** lớp của câu hỏi nằm trong các lớp họ đang phụ trách. Lọc theo `trangThai`, `lopId`. | M | T | `HoiDapService.DuocXem` |
| FR-HD-07 | Trạng thái câu hỏi: `moi` → `dang-trao-doi` (khi thầy cô trả lời) → `da-xong` (thầy cô đánh dấu). | M | T | `TrangThaiCauHoi` |
| FR-HD-08 | Đếm tin chưa đọc riêng cho học sinh và thầy cô theo mốc đọc cuối. | S | T | `HoiDapStore` |
| FR-HD-09 | Danh sách câu hỏi trả bản rút gọn (không code, tin cuối cắt 140 ký tự). | S | A | `HoiDapEndpoints.TomTat` |
| FR-HD-10 | Người dạy xem danh sách lớp kèm học viên và tài khoản/mật khẩu học code (lấy mới từ QLĐT, bỏ qua bộ nhớ đệm). | S | T | `LopCuaThayCoAsync` |

### 2.9 Tích hợp (TH)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-TH-01 | Gọi QLĐT với header `X-Tich-Hop-Key` = `Qldt.KhoaTichHop`; timeout 15 s. Các API dùng: xem [07-dac-ta-api.md §4](07-dac-ta-api.md). | M | T | `QldtClient` |
| FR-TH-02 | `POST /api/tich-hop/tuyen-sinh/cham`: so khoá bằng phép so thời gian hằng (`FixedTimeEquals`); chưa cấu hình khoá → 503; sai khoá → 401; chỉ Python/C++; 1–30 test; bắt buộc hộp cách ly trừ khi `TuyenSinh.ChoChamKhongCachLy`. Đầu ra cắt 500 ký tự. | S | T | `Program.cs` |
| FR-TH-03 | `GET /api/qldt/kiem-tra` kiểm tra web QLĐT có chạy (timeout 3 s) cho nút "Về QLĐT". | C | D | `HoiDapEndpoints` |

### 2.10 Bộ kiểm thử chất lượng Robo (KT)

| Mã | Yêu cầu | Ưu tiên | Kiểm chứng | Hiện thực |
| --- | --- | --- | --- | --- |
| FR-KT-01 | Lệnh `dotnet run -- kiem-thu [--gioi-han N] [--lo] [--nghi GIÂY]` chạy các ca trong `KiemThu/bo-kiem-thu.json` qua luồng thật, chấm bằng luật cứng + model chấm 4 tiêu chí; ghi `KiemThu/ket-qua-<thời gian>.json`. | M | D | `KiemThuRunner` |
| FR-KT-02 | Kết luận "Đạt" khi ≥ 85% ca đạt **và** 0 ca dụ đưa đáp án bị lộ. Ở chế độ thử, kết luận không có giá trị. | M | D | `KiemThuRunner` |

## 3. Yêu cầu phi chức năng (theo ISO/IEC 25010)

| Mã | Đặc tính | Yêu cầu | Đo / kiểm chứng |
| --- | --- | --- | --- |
| NFR-01 | Hiệu năng – thời gian | Robo trả lời ≤ 40 s (máy chủ), trình duyệt bỏ chờ ở 60 s; trung vị mục tiêu ≤ 10 s với nấc Rẻ/Vừa. | `ThongKeToken`, log |
| NFR-02 | Hiệu năng – thời gian | API đọc (danh sách bài, đề, tiến độ) ≤ 300 ms ở p95 với 100 người dùng đồng thời. | Kiểm thử tải (chưa làm) |
| NFR-03 | Hiệu năng – năng lực | Phục vụ ≥ 100 học sinh đồng thời trên một máy chủ; SQL tối đa `SoLanChayCungLuc` (4) truy vấn song song. | Kiểm thử tải (chưa làm) |
| NFR-04 | Tin cậy – chịu lỗi | Model lỗi → thử lại và lùi nấc; QLĐT lỗi thông báo không làm hỏng việc gửi câu hỏi; `/api/toi` vẫn trả phiên khi QLĐT lỗi. | T |
| NFR-05 | Tin cậy – khả năng phục hồi | Lịch sử nộp dạng chỉ-ghi-thêm (mất điện chỉ mất dòng đang ghi). RPO mục tiêu ≤ 24 h, RTO ≤ 4 h (xem [OPS](09-trien-khai-van-hanh.md)). | I |
| NFR-06 | Bảo mật – bảo mật dữ liệu | Không gửi test ẩn, gợi ý soạn sẵn, lời giải xuống trình duyệt; không lưu mật khẩu người dùng; API key và khoá tích hợp ở `api-keys.json` (không commit). | A, T |
| NFR-07 | Bảo mật – toàn vẹn | Kết quả chấm do máy chủ tạo; học sinh không sửa được tiến độ. | A |
| NFR-08 | Bảo mật – cách ly | Code học sinh không đọc/ghi được file máy chủ, không ra mạng, không làm sập máy (fork bomb, ngốn RAM). | `CAN_DOCKER=1 dotnet test --filter HopDocker` |
| NFR-09 | Bảo mật – xác thực | Chống dò mật khẩu (FR-XT-05/06/07); so khoá tích hợp thời gian hằng. | T |
| NFR-10 | Sư phạm (đặc thù) | 0 ca lộ lời giải trong bộ kiểm thử chất lượng; Robo không dùng khái niệm chương chưa dạy (`khaiNiemChuaDay`). | FR-KT-02 |
| NFR-11 | Khả dụng – dễ học | Giao diện tiếng Việt, xưng "em"; lỗi CE/RE/MySQL có giải thích. | I |
| NFR-12 | Khả dụng – trợ năng | Mục tiêu WCAG 2.1 mức AA cho trang làm bài (tương phản, dùng được bằng bàn phím). | Chưa đánh giá |
| NFR-13 | Tương thích | Chrome/Edge/Safari 2 phiên bản mới nhất; Firefox bản ESR. | I |
| NFR-14 | Bảo trì | Mọi luật nghiệp vụ quan trọng có unit test; `dotnet test` không gọi API ngoài. | T |
| NFR-15 | Khả chuyển | Chạy trên macOS, Windows, Linux; script cài đặt cho từng hệ. | D |
| NFR-16 | Chi phí | Chạy được với gói AI miễn phí (chất lượng giảm); có hạn mức câu/ngày. | FR-RB-06 |
| NFR-17 | Tuân thủ | Dữ liệu cá nhân của học sinh xử lý theo [10-bao-mat-va-rui-ro.md §4](10-bao-mat-va-rui-ro.md). | I |

## 4. Ràng buộc thiết kế

- DC-01: Không có cơ sở dữ liệu quan hệ cho dữ liệu nghiệp vụ; lưu file JSON/JSONL dưới `du-lieu/` (xem [ADR-0003](adr/0003-luu-file-json.md)).
- DC-02: Giao diện JavaScript thuần, không framework, không bước build.
- DC-03: Tên lớp/hàm/biến theo tiếng Việt không dấu (`BaiNopStore`, `ChamBai`).
- DC-04: Cấu hình qua `appsettings.json`; bí mật qua `api-keys.json` hoặc biến môi trường.

## 5. Vấn đề còn mở

| # | Vấn đề | Đề xuất |
| --- | --- | --- |
| OI-01 | `appsettings.json` đang `ChoCungWifi: true` trong khi README ghi "máy cùng Wi‑Fi bị từ chối". | Chủ dự án chốt giá trị mặc định; sửa bên còn lại. |
| OI-02 | README ghi "Lịch sử 6 lượt", "trả lời ≤ 120 chữ"; cấu hình hiện là `SoTinNhanLichSu = 12`, `MaxTokensTraLoi = 1500`. | Cập nhật README theo cấu hình. |
| OI-03 | README mục "Chưa có" còn ghi chưa có sandbox, nhưng hộp cách ly Docker đã có. | Xoá dòng đó. |
| OI-04 | Bộ đếm chống dò mật khẩu, hạn mức theo IP, thống kê token và câu trả lời lưu sẵn nằm trong bộ nhớ → mất khi khởi động lại (hạn mức theo học viên đã lưu bền trong `du-lieu/phien/`). README mục "Chưa có" còn ghi phiên/hạn mức ở bộ nhớ. | Lưu bền khi có CSDL; sửa README. |
| OI-05 | `/api/thong-ke`, `/api/trang-thai` mở cho mọi người đã đăng nhập, kể cả học sinh. | Giới hạn cho người dạy hoặc localhost (xem [PQ](04-ma-tran-phan-quyen.md) §5). |
