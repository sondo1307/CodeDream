# Khảo sát code: web học code HocCode (`hoc-code/src/CodeDream.HocCode`)

> Bản đồ dùng cho người viết tài liệu. Chỉ đọc code, không sửa gì. Mọi nguồn ghi dạng `đường/dẫn/từ/gốc/repo:dòng`.
> Viết tắt đường dẫn gốc trong bảng: **`HC/` = `hoc-code/src/CodeDream.HocCode/`** (ví dụ `HC/Program.cs:245` = `hoc-code/src/CodeDream.HocCode/Program.cs:245`). Khi chép sang tài liệu chính thức phải viết đầy đủ đường dẫn từ gốc repo.
> Ngày khảo sát: 02/12/2026, nhánh `gop-monorepo` (commit cuối 01/12/2026).

## 1. Tổng quan

| Mục | Giá trị | Nguồn |
|---|---|---|
| Nền tảng | ASP.NET Core minimal API, `net10.0`, gói `Anthropic` 13.4.0, `MySqlConnector` 3.0.0 | `HC/CodeDream.HocCode.csproj:4`, `:10-11` |
| Cổng nghe CodeDream | `http://0.0.0.0:3100` | `HC/appsettings.json:10` |
| Cổng nghe DeepCode | `http://0.0.0.0:4100` (chạy `--environment DeepCode`) | `HC/appsettings.DeepCode.json:2`, `HC/Services/ThuongHieu.cs:10-11` |
| Không dùng HTTPS trong ứng dụng | Không có `UseHttpsRedirection`/`UseHsts`; HTTPS do Tailscale Funnel / Cloudflare Tunnel đảm nhận (theo README) | `HC/Program.cs` (không có lệnh), `hoc-code/README.md:105` |
| Chế độ dòng lệnh `kiem-thu` | `dotnet run -- kiem-thu [--gioi-han N] [--lo] [--nghi GIÂY] [--cham ncc:model]`: chạy bộ kiểm thử Robo rồi thoát, không mở web | `HC/Program.cs:96-104`, `HC/KiemThu/KiemThuRunner.cs:26` |
| Dự án test | `hoc-code/tests/CodeDream.HocCode.Tests` (24 file, 278 thuộc tính `[Fact]`/`[Theory]` đếm thô) | `hoc-code/CodeDream.HocCode.slnx:5-7` |
| Kho bài CodeDream | 42 chương, 1108 file bài (`Data/chuong/*/bai/*.json`) | đếm thư mục `HC/Data/chuong` |
| Kho bài DeepCode | 24 chương, 278 file bài (`DataDeepCode/chuong/*/bai/*.json`) | đếm thư mục `HC/DataDeepCode/chuong` |
| Số route HTTP | **78** (`MapGet/Post/Put/Delete`) trong 5 file | mục 4 |

## 2. Bản đồ module (thư mục)

| Thư mục | Vai trò | File chính |
|---|---|---|
| `Program.cs` | Khởi tạo DI, middleware (lọc mạng, đăng nhập, thương hiệu), 23 route lõi | `HC/Program.cs:12-542` |
| `AI/` | Nhà cung cấp AI (Gemini, Claude, OpenAI-compatible, mock), xoay vòng key, file `api-keys*.json`, chọn nhà cung cấp đang dùng | `HC/AI/ProviderRegistry.cs:11-56`, `HC/AI/KeyPool.cs:7-75`, `HC/AI/ApiKeyFile.cs:43-132`, `HC/AI/NhaCungCapHienTai.cs:10-104` |
| `TroGiang/` | Trợ giảng AI "Robo": chọn bậc gợi ý, chọn nấc model, kiểm tra lộ lời giải 2 lớp, hạn mức, phiên chat lưu file | `HC/TroGiang/TroGiangService.cs:49-528`, `HC/TroGiang/PhienStore.cs:93-223`, `HC/TroGiang/KiemTraDapAn.cs` |
| `ChayCode/` | Chạy/chấm code: Docker cách ly (`HopDocker`), chạy thẳng trên máy, máy chấm MySQL, quyền chạy | `HC/ChayCode/BoChayCode.cs`, `HC/ChayCode/HopDocker.cs`, `HC/ChayCode/MaySql.cs`, `HC/ChayCode/ChamBai.cs`, `HC/ChayCode/QuyenChay.cs` |
| `HoiDap/` | Đăng nhập (qua QLĐT), quên/đổi mật khẩu, hỏi thầy cô, theo dõi lớp; định nghĩa vai trò | `HC/HoiDap/HoiDapEndpoints.cs`, `HC/HoiDap/HoiDapService.cs`, `HC/HoiDap/HoiDapStore.cs`, `HC/HoiDap/NguoiDung.cs` |
| `LienKet/` | Client gọi QLĐT, lọc mạng (Tailscale/LAN/Funnel/Cloudflare), quyền chương theo khoá học, API tích hợp cho QLĐT | `HC/LienKet/QldtClient.cs`, `HC/LienKet/LocMang.cs`, `HC/LienKet/QuyenMuc.cs`, `HC/LienKet/BaiTichHop.cs`, `HC/LienKet/TienDoBaiTichHop.cs` |
| `DeThi/` | Đề thi / bài kiểm tra: ngân hàng đề, giao lớp, làm bài có giờ, chấm điểm | `HC/DeThi/DeThiEndpoints.cs`, `HC/DeThi/DeThiDichVu.cs`, `HC/DeThi/DeThiStore.cs` |
| `SoanBai/` | Trang soạn bài của thầy cô (sửa/thêm bài, test ẩn, lời giải mẫu) | `HC/SoanBai/SoanBaiEndpoints.cs`, `HC/SoanBai/SoanBaiStore.cs` |
| `PhieuLuu/` | Game "Robo phiêu lưu" (bản thử): màn chơi JSON, luật chơi Python, thư viện robo nhiều ngôn ngữ | `HC/PhieuLuu/PhieuLuuEndpoints.cs`, `HC/PhieuLuu/PhieuLuuStore.cs`, `HC/PhieuLuu/luat_choi.py`, `HC/PhieuLuu/man/*.json` (127 màn) |
| `TienDo/` | Lưu bài nộp, đánh dấu ★, tiến độ lớp cho thầy cô | `HC/TienDo/BaiNopStore.cs`, `HC/TienDo/DanhDauStore.cs`, `HC/TienDo/TienDoLopService.cs` |
| `ThuThach/` | Thử thách mỗi ngày, chuỗi ngày | `HC/ThuThach/ThuThach.cs:18-227` |
| `Services/` | Kho bài (`BaiHocStore`), gợi ý soạn sẵn, thương hiệu + chèn tên vào HTML + phiên bản js/css | `HC/Services/BaiHocStore.cs`, `HC/Services/GoiYSoanSan.cs`, `HC/Services/ThuongHieu.cs` |
| `Models/` | `BaiHoc`, `ChuongHoc`, `TestCongKhai`, `GoiYSoanSan` | `HC/Models/BaiHoc.cs:1-53` |
| `KiemThu/` | Bộ kiểm thử chất lượng Robo (2 bài riêng, không hiện trên web) | `HC/KiemThu/KiemThuRunner.cs`, `HC/KiemThu/bo-kiem-thu.json`, `HC/KiemThu/bai-kiem-thu.json` |
| `Data/`, `DataDeepCode/` | Kho bài theo thương hiệu (chương, bài, gợi ý, test ẩn nén `.gz`, bộ chấm `.py`), CSDL mẫu SQL (`Data/sql/csdl`) | `HC/Services/BaiHocStore.cs:55-97`, `HC/ChayCode/MaySql.cs:43` |
| `wwwroot/` | Giao diện tĩnh (HTML/JS/CSS) | mục 6 |
| `du-lieu/`, `du-lieu-deepcode/` | Dữ liệu phát sinh lúc chạy (bị `.gitignore`) | mục 7, `.gitignore:42-43` |

## 3. Pipeline middleware (thứ tự)

| # | Bước | Hành vi | Nguồn |
|---|---|---|---|
| 1 | Tìm IP thật + chặn đường Internet chưa bật | Kết nối từ loopback có header `Tailscale-Funnel-Request` → nguồn Funnel, IP = địa chỉ cuối `X-Forwarded-For`; có `CF-Connecting-IP` → Cloudflare. Nguồn Funnel/Cloudflare mà `TruyCap:ChoFunnel`/`ChoCloudflare` = false → **403** text. Chỉ tin header khi kết nối từ loopback | `HC/Program.cs:109-126`, `HC/LienKet/LocMang.cs:42-49` |
| 2 | Lọc mạng (khi `TruyCap:ChiTailscale` = true, mặc định true) | Không qua Internet thì chỉ cho: loopback, Tailscale `100.64.0.0/10`, `fd7a:115c:a1e0::/48`; thêm LAN `10/8`, `172.16/12`, `192.168/16`, `fc00::/7`, `fe80::/10` khi `ChoCungWifi` = true. Ngược lại **403** | `HC/Program.cs:130-142`, `HC/LienKet/LocMang.cs:13-30` |
| 3 | Cookie ẩn danh | Chưa có thì đặt cookie `CookieAnDanh` (GUID), HttpOnly, SameSite=Lax, MaxAge 365 ngày | `HC/Program.cs:145-154` |
| 4 | Xác thực cookie | `UseAuthentication` (cookie scheme) | `HC/Program.cs:156`, `:83-92` |
| 5 | Bắt buộc đăng nhập | Danh sách trắng không cần đăng nhập (xem dưới). Chưa đăng nhập: `/api/*` → **401** JSON; trang `.html` hoặc `/` → chuyển `/dang-nhap.html?tiep=...`; file khác (css/js/worker) vẫn trả | `HC/Program.cs:160-187` |
| 6 | Chèn thương hiệu vào HTML | Thay `{{THUONG_HIEU}}`, chèn `window.THUONG_HIEU`, gắn `/v/<phiên bản>/` cho js/css, `Cache-Control: no-cache` | `HC/Program.cs:190-203`, `HC/Services/ThuongHieu.cs:62-135` |
| 7 | QLĐT lỗi chưa có quyền cũ | `ChuaTaiDuocQuyenException` → **503** | `HC/Program.cs:206-214`, `HC/LienKet/QuyenMuc.cs:77-78` |
| 8 | js/css có phiên bản | `/v/<pb>/x.js` → file thật, giữ 1 năm nếu đúng phiên bản hiện tại | `HC/Program.cs:218-240` |
| 9 | Static files + DefaultFiles | `.html/.js/.css` không phiên bản: `no-cache` | `HC/Program.cs:228-240` |

Danh sách trắng không cần đăng nhập (`HC/Program.cs:160-165`): `/dang-nhap.html`, `/quen-mat-khau.html`, `/quen-tai-khoan.html`, `/app.css`, `/app.js`, `/favicon.ico`, `/api/dang-nhap`, `/api/quen-mat-khau`, `/api/quen-tai-khoan`, `/api/dang-xuat`, `/api/toi`, `/api/qldt/kiem-tra`, `/api/tich-hop/tuyen-sinh/cham`, `/api/tich-hop/qldt/chuong`, `/api/tich-hop/qldt/bai`, `/api/tich-hop/qldt/tien-do-bai`.

Lưu ý: các API tích hợp vẫn đi qua bước 1–2 (lọc mạng) → máy chủ QLĐT / web tuyển sinh phải gọi từ loopback, Tailscale, LAN (khi bật) hoặc qua Funnel/Cloudflare đã bật (`HC/Program.cs:111-142`).

Không thấy trong `HC/Program.cs`: header bảo mật (CSP, X-Frame-Options, HSTS), antiforgery, cấu hình `CookieSecurePolicy`, cấu hình DataProtection (khoá mã hoá cookie dùng mặc định của ASP.NET Core).

## 4. Bảng API đầy đủ (78 route)

Ký hiệu quyền: **ĐN** = đã đăng nhập (middleware bước 5); **HS** = vai trò `hoc-sinh`; **ND** = người dạy (`thay-co` hoặc `quan-tri`, `LaNguoiDay`); **QT** = `quan-tri`; **Khoá-QL** = header `X-Tich-Hop-Key` = `Qldt.KhoaTichHop`; **Khoá-TS** = header `X-Tich-Hop-Key` = `TuyenSinh.KhoaTichHop`; **QM** = kiểm quyền chương theo khoá học (`QuyenMuc`, chỉ áp cho HS); **CL** = `QuyenChay.Duoc`: SQL luôn được, hoặc có Docker cách ly, hoặc kết nối từ loopback (`HC/ChayCode/QuyenChay.cs:10-11`).

### 4.1 `Program.cs` (23 route)

| # | Phương thức | Đường dẫn | Quyền / kiểm tra | Ghi chú | Nguồn |
|---|---|---|---|---|---|
| 1 | GET | `/api/bai-hoc` | ĐN; lọc theo QM | Danh sách bài tóm tắt | `HC/Program.cs:245-249` |
| 2 | GET | `/api/chuong` | ĐN; lọc theo QM | Danh sách chương | `HC/Program.cs:250-254` |
| 3 | GET | `/api/bai-hoc/{id}` | ĐN; QM → 403 | Bỏ `goiYSoanSan`, test ẩn chỉ trả số lượng `soTestAn` | `HC/Program.cs:256-266` |
| 4 | POST | `/api/tro-giang/hoi` | ĐN; QM; HS đang thi → 403 | Hỏi Robo; 429 hết hạn mức, 503 lỗi model | `HC/Program.cs:268-287` |
| 5 | POST | `/api/tro-giang/hoi-truc-tiep` | như #4 | Trả NDJSON `{loai:buoc/xong/loi}` | `HC/Program.cs:292-340` |
| 6 | GET | `/api/tro-giang/lich-su?baiId=` | ĐN; QM | Tin đã hiện trong khung chat (tối đa 60) | `HC/Program.cs:343-349`, `HC/TroGiang/TroGiangService.cs:148` |
| 7 | GET | `/api/tro-giang/luot-phan-tich?baiId=` | ĐN; QM | Số lượt "Phân tích lỗi sai" còn lại | `HC/Program.cs:352-359` |
| 8 | GET | `/api/trang-thai` | ĐN | Nhà cung cấp, model 3 nấc, `duocDoi` = ND | `HC/Program.cs:361-375` |
| 9 | POST | `/api/nha-cung-cap` | ĐN; **ND** (403 nếu không) | Đổi Gemini/Claude cho cả web, lưu `nha-cung-cap.json` | `HC/Program.cs:377-388` |
| 10 | GET | `/api/thong-ke` | **chỉ ĐN** (không kiểm vai trò) | Thống kê token theo model (bộ nhớ) | `HC/Program.cs:390`, `HC/TroGiang/ThongKeToken.cs:32-48` |
| 11 | GET | `/api/ngon-ngu` | ĐN | Ngôn ngữ và tình trạng có sẵn | `HC/Program.cs:392` |
| 12 | GET | `/api/sql/csdl/{ten}` | ĐN (không QM) | Cấu trúc + tối đa 200 dòng/bảng của CSDL công khai (tên không chứa `_an`) | `HC/Program.cs:395-400`, `HC/ChayCode/MaySql.cs:193`, `:403-437` |
| 13 | POST | `/api/chay` | ĐN; CL (403) | Chạy code với đầu vào tự nhập; tối đa 20 đầu vào (mặc định `toiDaTest`) | `HC/Program.cs:422-432`, `HC/ChayCode/BoChayCode.cs:76-77` |
| 14 | GET | `/api/tien-do` | ĐN | Trạng thái từng bài của chính mình | `HC/Program.cs:436-437` |
| 15 | GET | `/api/bai-nop/{baiId}` | ĐN | Lịch sử nộp (kèm code) của chính mình | `HC/Program.cs:439-442` |
| 16 | GET | `/api/danh-dau` | ĐN | Bài ★ của mình | `HC/Program.cs:445-446` |
| 17 | PUT | `/api/danh-dau/{baiId}` | ĐN | Đặt/bỏ ★ | `HC/Program.cs:448-454` |
| 18 | GET | `/api/thu-thach?thang=yyyy-MM` | ĐN | Thử thách hôm nay, chuỗi, lịch tháng | `HC/Program.cs:457-460` |
| 19 | POST | `/api/nop` | ĐN; QM; HS đang thi bài này → 403; CL | Chấm ví dụ + test ẩn, ghi bài nộp; bài trong đề chưa đóng thì che test ẩn với người không phải ND | `HC/Program.cs:462-485` |
| 20 | POST | `/api/tich-hop/tuyen-sinh/cham` | Không cần đăng nhập; **Khoá-TS** (so sánh thời gian cố định); 503 nếu khoá trống | Web tuyển sinh gửi code + 1–30 test; chỉ `python`/`cpp`; bắt buộc Docker trừ khi `TuyenSinh.ChoChamKhongCachLy`; cắt đầu ra 500 ký tự | `HC/Program.cs:490-518` |
| 21 | GET | `/api/tich-hop/qldt/chuong` | Không cần đăng nhập; **Khoá-QL** | Danh sách chương (id, tên, nhóm, thứ tự, số bài) | `HC/Program.cs:522-523`, `HC/LienKet/BaiTichHop.cs:28-38`, `HC/LienKet/QuyenMuc.cs:99-101` |
| 22 | GET | `/api/tich-hop/qldt/bai` | Không cần đăng nhập; **Khoá-QL** | Chương + bài (id, tiêu đề, chương, thứ tự, số hiển thị, mã gốc); không đề, test, lời giải | `HC/Program.cs:527-528`, `HC/LienKet/BaiTichHop.cs:17-22` |
| 23 | POST | `/api/tich-hop/qldt/tien-do-bai` | Không cần đăng nhập; **Khoá-QL** | `{userIds, baiIds}` → xong/tổng, trạng thái `dung|sai|chua`; tối đa 500 tài khoản, 100 bài | `HC/Program.cs:533-539`, `HC/LienKet/TienDoBaiTichHop.cs:15-34` |

### 4.2 `HoiDap/HoiDapEndpoints.cs` (18 route)

| # | Phương thức | Đường dẫn | Quyền / kiểm tra | Ghi chú | Nguồn |
|---|---|---|---|---|---|
| 24 | POST | `/api/dang-nhap` | Công khai; khoá IP sau 10 lần sai / 10 phút (429) | Gọi QLĐT `/auth/login`; vai trò không hợp lệ → 403; HS phải gắn học viên (404 → 403); cookie 7 ngày, persistent | `HC/HoiDap/HoiDapEndpoints.cs:16-54` |
| 25 | POST | `/api/quen-mat-khau` | Công khai; 10 lần / 10 phút / IP | Tên đăng nhập ≤ 50, SĐT ≤ 30, mật khẩu mới ≥ 6 (không có giới hạn trên); QLĐT kiểm SĐT bố/mẹ | `HC/HoiDap/HoiDapEndpoints.cs:57-75` |
| 26 | POST | `/api/doi-mat-khau` | ĐN; **chỉ HS** (ND → 403) | Mật khẩu mới 6–100 ký tự | `HC/HoiDap/HoiDapEndpoints.cs:79-91` |
| 27 | POST | `/api/quen-tai-khoan` | Công khai; chung bộ đếm với #25 | Họ tên ≤ 80, SĐT ≤ 30 → trả tên đăng nhập | `HC/HoiDap/HoiDapEndpoints.cs:95-108` |
| 28 | POST | `/api/dang-xuat` | Công khai | Xoá cookie đăng nhập | `HC/HoiDap/HoiDapEndpoints.cs:110-114` |
| 29 | GET | `/api/toi` | Công khai (chưa ĐN trả `dangNhap:false`) | HS: lớp từ QLĐT (giữ nguyên); ND: lớp bỏ `HocVien` | `HC/HoiDap/HoiDapEndpoints.cs:116-128` |
| 30 | GET | `/api/qldt/kiem-tra` | Công khai | Ping web QLĐT, timeout 3 giây | `HC/HoiDap/HoiDapEndpoints.cs:131-144` |
| 31 | POST | `/api/hoi-thay-co` | ĐN; HS có `HocVienId` (403) | Tối đa 10 câu/ngày (giờ VN), nội dung cắt 2000 ký tự, code ≤ 20.000; gửi thông báo QLĐT cho GV/TG/QL lớp | `HC/HoiDap/HoiDapEndpoints.cs:149-150`, `HC/HoiDap/HoiDapService.cs:25-77` |
| 32 | GET | `/api/hoi-thay-co?baiId=` | ĐN | Câu hỏi của chính mình | `HC/HoiDap/HoiDapEndpoints.cs:152-153`, `HC/HoiDap/HoiDapService.cs:79-80` |
| 33 | GET | `/api/hoi-thay-co/{id}` | ĐN; chủ câu hỏi (404) | | `HC/HoiDap/HoiDapEndpoints.cs:155-156`, `HC/HoiDap/HoiDapService.cs:82-87` |
| 34 | POST | `/api/hoi-thay-co/{id}/tin-nhan` | ĐN; chủ câu hỏi | Nhắn tiếp, có thể kèm code mới | `HC/HoiDap/HoiDapEndpoints.cs:158-159`, `HC/HoiDap/HoiDapService.cs:89-110` |
| 35 | GET | `/api/thay-co/cau-hoi?trangThai=&lopId=` | ĐN; ND; QT thấy mọi câu, ND thấy câu lớp mình hoặc có tên trong `NguoiDayIds` | | `HC/HoiDap/HoiDapEndpoints.cs:164-165`, `HC/HoiDap/HoiDapService.cs:117-132` |
| 36 | GET | `/api/thay-co/cau-hoi/{id}` | như #35 (404) | | `HC/HoiDap/HoiDapEndpoints.cs:167-168`, `HC/HoiDap/HoiDapService.cs:134-140` |
| 37 | POST | `/api/thay-co/cau-hoi/{id}/tin-nhan` | như #35 | Trả lời | `HC/HoiDap/HoiDapEndpoints.cs:170-171`, `HC/HoiDap/HoiDapService.cs:142-154` |
| 38 | POST | `/api/thay-co/cau-hoi/{id}/trang-thai` | như #35 | `moi | dang-trao-doi | da-xong` | `HC/HoiDap/HoiDapEndpoints.cs:173-174`, `HC/HoiDap/HoiDapStore.cs:5-11` |
| 39 | GET | `/api/thay-co/lop` | ĐN; ND | Lớp người dạy từ QLĐT (bỏ bộ nhớ đệm), **kèm danh sách học viên gồm `taiKhoanHocCode`, `matKhauHocCode`** | `HC/HoiDap/HoiDapEndpoints.cs:176-177`, `HC/HoiDap/HoiDapService.cs:163-167`, `HC/LienKet/QldtClient.cs:26` |
| 40 | GET | `/api/thay-co/lop/{lopId:guid}/tien-do` | ĐN; ND phụ trách lớp (QLĐT) | Tiến độ cả lớp, lọc theo chương khoá học | `HC/HoiDap/HoiDapEndpoints.cs:180-181`, `HC/TienDo/TienDoLopService.cs:26-53` |
| 41 | GET | `/api/thay-co/lop/{lopId:guid}/hoc-vien/{userId:guid}/bai-nop/{baiId}` | ĐN; ND phụ trách lớp; học viên phải trong lớp | Lịch sử nộp kèm code | `HC/HoiDap/HoiDapEndpoints.cs:183-185`, `HC/TienDo/TienDoLopService.cs:56-62` |

### 4.3 `PhieuLuu/PhieuLuuEndpoints.cs` (6 route)

Quyền chơi: ND luôn; HS chỉ khi `ThuongHieu:PhieuLuuChoHocVien` = true (mặc định false) (`HC/PhieuLuu/PhieuLuuEndpoints.cs:148`, `HC/Services/ThuongHieu.cs:49`).

| # | Phương thức | Đường dẫn | Quyền / kiểm tra | Ghi chú | Nguồn |
|---|---|---|---|---|---|
| 42 | GET | `/api/phieu-luu/man` | ĐN; không được chơi → mảng rỗng | Màn theo lộ trình + trạng thái khoá | `HC/PhieuLuu/PhieuLuuEndpoints.cs:69-72` |
| 43 | GET | `/api/phieu-luu/man/{id}` | ĐN; được chơi; màn đã mở (403) | Không kèm lời giải mẫu | `HC/PhieuLuu/PhieuLuuEndpoints.cs:74-82` |
| 44 | GET | `/api/phieu-luu/luat-choi.py` | ĐN; được chơi | Mã luật chơi cho worker Pyodide | `HC/PhieuLuu/PhieuLuuEndpoints.cs:84-85` |
| 45 | GET | `/api/phieu-luu/ngon-ngu` | ĐN; được chơi | | `HC/PhieuLuu/PhieuLuuEndpoints.cs:88-90` |
| 46 | POST | `/api/phieu-luu/chay` | ĐN; được chơi; màn mở; code 1–20.000 ký tự; không Docker thì chỉ loopback | Chạy bản đồ mẫu, không ghi sao | `HC/PhieuLuu/PhieuLuuEndpoints.cs:93-105`, `:152-163` |
| 47 | POST | `/api/phieu-luu/nop` | như #46 | Chấm mọi bản đồ, ghi sao; không huỷ khi rời trang | `HC/PhieuLuu/PhieuLuuEndpoints.cs:107-144` |

### 4.4 `SoanBai/SoanBaiEndpoints.cs` (9 route) — mọi route: ĐN + **ND** (HS → 403) (`HC/SoanBai/SoanBaiEndpoints.cs:44`)

| # | Phương thức | Đường dẫn | Ghi chú | Nguồn |
|---|---|---|---|---|
| 48 | GET | `/api/soan-bai/cay` | Nhóm → chương → bài, số test (không dữ liệu test ẩn) | `HC/SoanBai/SoanBaiEndpoints.cs:25`, `:49-74` |
| 49 | GET | `/api/soan-bai/bai/{id}` | Đủ bài, **test ẩn, lời giải mẫu**, lịch sử 10 lần sửa | `HC/SoanBai/SoanBaiEndpoints.cs:26`, `:77-113` |
| 50 | GET | `/api/soan-bai/bai-moi?chuong=` | Gợi ý mã + thứ tự | `HC/SoanBai/SoanBaiEndpoints.cs:27`, `:116-126` |
| 51 | POST | `/api/soan-bai/bai` | Thêm bài | `HC/SoanBai/SoanBaiEndpoints.cs:28-29` |
| 52 | PUT | `/api/soan-bai/bai/{id}` | Sửa bài (409 nếu người khác vừa sửa) | `HC/SoanBai/SoanBaiEndpoints.cs:30-31`, `HC/SoanBai/SoanBaiStore.cs:302` |
| 53 | DELETE | `/api/soan-bai/bai/{id}` | Bỏ bản soạn (bài gốc trở lại; bài mới mất) | `HC/SoanBai/SoanBaiEndpoints.cs:32`, `:139-144` |
| 54 | POST | `/api/soan-bai/bai/{id}/nhan-ban` | Nhân bản | `HC/SoanBai/SoanBaiEndpoints.cs:33`, `:147-156` |
| 55 | PUT | `/api/soan-bai/thu-tu` | Kéo thả thứ tự | `HC/SoanBai/SoanBaiEndpoints.cs:34`, `:159-165` |
| 56 | POST | `/api/soan-bai/chay-thu` | + CL; tối đa 300 test | `HC/SoanBai/SoanBaiEndpoints.cs:35-41`, `:168-187` |

Không có kiểm tra quyền sở hữu bài: mọi ND sửa/xoá được mọi bài (`HC/SoanBai/SoanBaiEndpoints.cs:128-144` chỉ gọi `ThayCo(u)`).

### 4.5 `DeThi/DeThiEndpoints.cs` (22 route)

Quy tắc quyền (`HC/DeThi/DeThiDichVu.cs:84-106`): `DuocSua` = ND và (QT hoặc người tạo đề); `DuocGiaoLop` = ND và (`DuocSua` hoặc đề công khai); thầy cô xem đề khi giao được hoặc đề đang giao cho lớp mình.

| # | Phương thức | Đường dẫn | Quyền / kiểm tra | Nguồn |
|---|---|---|---|---|
| 57 | GET | `/api/de-thi` | ĐN; HS: đề giao lớp em; ND: xem thử | `HC/DeThi/DeThiEndpoints.cs:23`, `HC/DeThi/DeThiDichVu.cs:434-435` |
| 58 | GET | `/api/de-thi/{id}` | ĐN; HS lớp được giao (404) | `HC/DeThi/DeThiEndpoints.cs:24`, `HC/DeThi/DeThiDichVu.cs:445-448` |
| 59 | POST | `/api/de-thi/{id}/bat-dau` | ĐN; **chỉ HS**; đề đang mở | `HC/DeThi/DeThiEndpoints.cs:25-26`, `HC/DeThi/DeThiDichVu.cs:479-488` |
| 60 | POST | `/api/de-thi/{id}/ket-thuc` | ĐN; chỉ HS | `HC/DeThi/DeThiEndpoints.cs:27-28`, `HC/DeThi/DeThiDichVu.cs:496-500` |
| 61 | GET | `/api/de-thi/{id}/bai/{baiId}` | ĐN; HS đang làm lượt | `HC/DeThi/DeThiEndpoints.cs:29-30`, `HC/DeThi/DeThiDichVu.cs:518-531` |
| 62 | GET | `/api/de-thi/{id}/bai-nop/{baiId}` | ĐN | `HC/DeThi/DeThiEndpoints.cs:31-32` |
| 63 | POST | `/api/de-thi/{id}/nop` | ĐN; CL; chỉ HS; còn giờ; code ≤ 100.000; ≤ 50 lần/bài (429) | `HC/DeThi/DeThiEndpoints.cs:33-39`, `HC/DeThi/DeThiDichVu.cs:544-563` |
| 64 | GET | `/api/quan-ly-de-thi` | ĐN; ND | `HC/DeThi/DeThiEndpoints.cs:43-48`, `HC/DeThi/DeThiDichVu.cs:112-117` |
| 65 | GET | `/api/quan-ly-de-thi/{id}` | ĐN; ND xem được | `HC/DeThi/DeThiEndpoints.cs:49-50` |
| 66 | POST | `/api/quan-ly-de-thi` | ĐN; ND | `HC/DeThi/DeThiEndpoints.cs:51-52` |
| 67 | PUT | `/api/quan-ly-de-thi/{id}` | ĐN; `DuocSua` | `HC/DeThi/DeThiEndpoints.cs:53-54`, `HC/DeThi/DeThiDichVu.cs:172` |
| 68 | PUT | `/api/quan-ly-de-thi/{id}/lop` | ĐN; ND; chỉ lớp mình phụ trách | `HC/DeThi/DeThiEndpoints.cs:56-57`, `HC/DeThi/DeThiDichVu.cs:239-251` |
| 69 | DELETE | `/api/quan-ly-de-thi/{id}` | ĐN; `DuocSua`; file chuyển sang `de-thi/da-bo/` | `HC/DeThi/DeThiEndpoints.cs:58-59`, `HC/DeThi/DeThiStore.cs:172-182` |
| 70 | GET | `/api/quan-ly-de-thi/{id}/ket-qua` | ĐN; ND (người không sửa được chỉ thấy lớp mình) | `HC/DeThi/DeThiEndpoints.cs:60-61`, `HC/DeThi/DeThiDichVu.cs:370` |
| 71 | GET | `/api/quan-ly-de-thi/{id}/ket-qua/{userId:guid}` | ĐN; ND; HS phải ở lớp mình (nếu không `DuocSua`) | `HC/DeThi/DeThiEndpoints.cs:62-63`, `HC/DeThi/DeThiDichVu.cs:393-398` |
| 72 | GET | `/api/quan-ly-de-thi/{id}/bai-rieng/cay` | ĐN; `DuocSua` | `HC/DeThi/DeThiEndpoints.cs:67` |
| 73 | GET | `/api/quan-ly-de-thi/{id}/bai-rieng/bai/{baiId}` | ĐN; `DuocSua` (test ẩn, lời giải) | `HC/DeThi/DeThiEndpoints.cs:68-69`, `HC/DeThi/DeThiDichVu.cs:266-267` |
| 74 | GET | `/api/quan-ly-de-thi/{id}/bai-rieng/bai-moi` | ĐN; `DuocSua` | `HC/DeThi/DeThiEndpoints.cs:70-71` |
| 75 | POST | `/api/quan-ly-de-thi/{id}/bai-rieng/bai` | ĐN; `DuocSua` | `HC/DeThi/DeThiEndpoints.cs:72-73` |
| 76 | PUT | `/api/quan-ly-de-thi/{id}/bai-rieng/bai/{baiId}` | ĐN; `DuocSua` (409 khi xung đột) | `HC/DeThi/DeThiEndpoints.cs:74-75`, `HC/DeThi/DeThiDichVu.cs:305` |
| 77 | DELETE | `/api/quan-ly-de-thi/{id}/bai-rieng/bai/{baiId}` | ĐN; `DuocSua` | `HC/DeThi/DeThiEndpoints.cs:76-77` |
| 78 | POST | `/api/quan-ly-de-thi/{id}/bai-rieng/chay-thu` | ĐN; CL; `DuocSua` | `HC/DeThi/DeThiEndpoints.cs:78-83`, `:217-230` |

Giới hạn đề thi: ≤ 50 bài/đề, thời gian 1–1440 phút, điểm mặc định 10/bài (`HC/DeThi/DeThiDichVu.cs:58-62`, `:142`, `:146`). Mã đề `^[a-z0-9][a-z0-9-]{0,40}$` (`HC/DeThi/DeThiStore.cs:143`).

### 4.6 API QLĐT mà HocCode gọi ra (chiều đi)

Gốc: `LienKetQldt:DiaChiApi` (mặc định `http://localhost:8080/api/v1`, DeepCode `http://localhost:4080/api/v1`); timeout 15 giây; mọi lệnh trừ đăng nhập gắn `X-Tich-Hop-Key` = `Qldt.KhoaTichHop` (QLĐT đặt cùng giá trị ở biến `TICH_HOP_HOC_CODE_KEY`).

| Phương thức | Đường dẫn QLĐT | Dùng ở | Nguồn |
|---|---|---|---|
| POST | `/api/v1/auth/login` (không khoá) | Đăng nhập | `HC/LienKet/QldtClient.cs:69-76` |
| GET | `/api/v1/tich-hop/hoc-code/hoc-sinh/{userId}` | Hồ sơ HS, lớp, `muc_hoc_code` | `HC/LienKet/QldtClient.cs:78-84` |
| GET | `/api/v1/tich-hop/hoc-code/nguoi-day/{userId}/lop` | Lớp người dạy (bộ nhớ đệm 2 phút) | `HC/LienKet/QldtClient.cs:93-101` |
| POST | `/api/v1/tich-hop/hoc-code/thong-bao` | Thông báo câu hỏi mới | `HC/LienKet/QldtClient.cs:103-104` |
| POST | `/api/v1/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau` | Quên mật khẩu | `HC/LienKet/QldtClient.cs:106-108` |
| POST | `/api/v1/tich-hop/hoc-code/hoc-sinh/doi-mat-khau` | Đổi mật khẩu | `HC/LienKet/QldtClient.cs:110-112` |
| POST | `/api/v1/tich-hop/hoc-code/hoc-sinh/tim-tai-khoan` | Quên tên đăng nhập | `HC/LienKet/QldtClient.cs:114-119` |

Nguồn cấu hình/timeout: `HC/LienKet/QldtClient.cs:9-17`, `:121-130`, `HC/Program.cs:67`, `HC/AI/ApiKeyFile.cs:18-22`, `HC/appsettings.DeepCode.json:12-16`.

## 5. Vai trò và xác thực

| Nội dung | Chi tiết | Nguồn |
|---|---|---|
| Nguồn tài khoản | Không có kho tài khoản riêng: đăng nhập chuyển tên/mật khẩu sang QLĐT `/auth/login` | `HC/HoiDap/HoiDapEndpoints.cs:31`, `HC/LienKet/QldtClient.cs:69-76` |
| Ánh xạ vai trò QLĐT → HocCode | `admin` → `quan-tri`; `giao_vien`/`tro_giang`/`quan_ly` → `thay-co`; `hoc_sinh` → `hoc-sinh`; khác (phụ huynh, sale...) → từ chối 403 | `HC/HoiDap/NguoiDung.cs:12-16`, `HC/HoiDap/HoiDapEndpoints.cs:40-41` |
| Thứ tự ưu tiên | Có `admin` thì là quản trị, kể cả kiêm vai trò khác | `HC/HoiDap/NguoiDung.cs:13` |
| HS phải gắn học viên | Gọi `/tich-hop/hoc-code/hoc-sinh/{id}`; 404 → 403 | `HC/HoiDap/HoiDapEndpoints.cs:44-48` |
| Cookie đăng nhập | Tên `hoc_code_dang_nhap` (DeepCode `deepcode_dang_nhap`), HttpOnly, SameSite=Lax, trượt hạn, hết hạn 7 ngày, persistent; 401/403 thay vì chuyển hướng | `HC/Program.cs:83-92`, `HC/HoiDap/HoiDapEndpoints.cs:51-52`, `HC/Services/ThuongHieu.cs:33`, `HC/appsettings.DeepCode.json:7` |
| Claim trong cookie | `NameIdentifier`=UserId QLĐT, `Name`=họ tên, `vai_tro`, `hoc_vien_id` | `HC/HoiDap/NguoiDung.cs:36-46` |
| Cookie ẩn danh | `hv` (DeepCode `deepcode_hv`), 365 ngày; dùng làm khoá phiên Robo khi chưa có UserId | `HC/Program.cs:145-154`, `HC/Program.cs:275` |
| Chặn dò mật khẩu | 10 lần sai/10 phút/IP (bộ nhớ, mất khi khởi động lại) | `HC/HoiDap/HoiDapEndpoints.cs:16-17`, `:27-35` |
| Quyền chương (QM) | HS: chương theo `muc_hoc_code` của QLĐT (null = mọi chương, rỗng = không chương nào), giữ 60 giây; QLĐT 404 → không mở bài nào; QLĐT lỗi chưa có bộ nhớ → 503. ND, chưa đăng nhập, hoặc `BoQuaMucHocCode` = true → không giới hạn. Bài không thuộc chương nào luôn học được | `HC/LienKet/QuyenMuc.cs:14-73` |
| Tên vai trò hiển thị | `VaiTroHocCode.ThayCo` ghi chú "giáo viên, trợ giảng, quản lý lớp" | `HC/HoiDap/NguoiDung.cs:8` |

Ma trận tóm tắt vai trò × nhóm chức năng (từ bảng mục 4):

| Nhóm | Chưa ĐN | HS | ND (thay-co) | QT | Máy chủ QLĐT | Web tuyển sinh |
|---|---|---|---|---|---|---|
| Đăng nhập/quên MK/quên TK/đăng xuất/`toi`/ping QLĐT | ✔ | ✔ | ✔ | ✔ | – | – |
| Đổi mật khẩu | – | ✔ | ✘ 403 | ✘ 403 | – | – |
| Bài, chương, chạy, nộp, tiến độ, ★, thử thách, Robo | – | ✔ (QM) | ✔ | ✔ | – | – |
| Đổi nhà cung cấp AI | – | ✘ | ✔ | ✔ | – | – |
| Thống kê token `/api/thong-ke` | – | ✔ (không kiểm vai trò) | ✔ | ✔ | – | – |
| Hỏi thầy cô (gửi) | – | ✔ | ✘ 403 | ✘ 403 | – | – |
| Trả lời câu hỏi, lớp, tiến độ lớp | – | ✘ | ✔ lớp mình | ✔ mọi câu hỏi; lớp/tiến độ theo QLĐT trả về | – | – |
| Soạn bài | – | ✘ | ✔ mọi bài | ✔ | – | – |
| Đề thi: làm bài | – | ✔ lớp được giao | xem thử | xem thử | – | – |
| Đề thi: quản lý | – | ✘ | ✔ đề mình/công khai/lớp mình | ✔ mọi đề | – | – |
| Robo phiêu lưu | – | chỉ khi `PhieuLuuChoHocVien` | ✔ | ✔ | – | – |
| `/api/tich-hop/qldt/*` | khoá | – | – | – | ✔ Khoá-QL | – |
| `/api/tich-hop/tuyen-sinh/cham` | khoá | – | – | – | – | ✔ Khoá-TS |

## 6. Trang web (`wwwroot`) và API sử dụng

Mọi trang `.html` ngoài danh sách trắng cần đăng nhập (middleware); trang `thay-co/*` **không** kiểm vai trò ở máy chủ khi trả HTML, quyền nằm ở API (`HC/Program.cs:166-187`).

| Trang | Người dùng | API gọi (lấy từ js) |
|---|---|---|
| `dang-nhap.html` | công khai | `/api/dang-nhap`, `/api/toi` |
| `quen-mat-khau.html` | công khai | `/api/quen-mat-khau`, `/api/toi` |
| `quen-tai-khoan.html` | công khai | `/api/quen-tai-khoan` |
| `doi-mat-khau.html` | HS | `/api/doi-mat-khau` |
| `index.html` (danh sách bài) | HS, ND | `/api/bai-hoc`, `/api/chuong`, `/api/danh-dau`, `/api/de-thi`, `/api/phieu-luu/man`, `/api/tien-do`, `/api/thu-thach` |
| `bai.html` + `bai.js` (làm bài) | HS, ND | `/api/bai-hoc/{id}`, `/api/chay`, `/api/nop`, `/api/tro-giang/*`, `/api/hoi-thay-co*`, `/api/sql/csdl/{ten}`, `/api/bai-nop/{baiId}`, `/api/de-thi/{id}`, `/api/ngon-ngu`, `/api/thu-thach`, `/api/danh-dau*`, `/api/phieu-luu/man` |
| `de-thi.html` + `de-thi.js` | HS | `/api/de-thi`, `/api/de-thi/{id}`, `/bat-dau`, `/ket-thuc` |
| `phieu-luu.html` + `phieu-luu.js` | ND (HS khi bật) | `/api/phieu-luu/*` |
| `thay-co/index.html` + `thay-co.js` | ND | `/api/thay-co/*`, `/api/qldt/kiem-tra`, `/api/bai-hoc`, `/api/chuong`, `/api/ngon-ngu` |
| `thay-co/soan-bai.html` + `soan-bai.js` | ND | `/api/soan-bai/*`, `/api/quan-ly-de-thi/{id}/bai-rieng/*`, `/api/ngon-ngu` |
| `thay-co/de-thi.html` + `de-thi.js` | ND | `/api/quan-ly-de-thi*`, `/api/soan-bai/cay`, `/api/thay-co/lop` |
| `app.js` (thanh trên chung) | mọi trang | `/api/toi`, `/api/trang-thai`, `/api/nha-cung-cap`, `/api/dang-xuat` |

Trang thầy cô hiển thị **tài khoản và mật khẩu học code của học sinh** (và xuất bảng "Học sinh / Tài khoản / Mật khẩu"): `HC/wwwroot/thay-co/thay-co.js:213`, `:419`, `:424`.

Tài nguyên ngoài tải từ trình duyệt: Google Fonts (`HC/wwwroot/index.html:9-10` và các trang khác), Pyodide `https://cdn.jsdelivr.net/pyodide/v0.26.4/full/pyodide.js` (`HC/wwwroot/python-worker.js:3`, `HC/wwwroot/goi-y-python-worker.js:3`, `HC/wwwroot/phieu-luu-worker.js:4`), Monaco editor từ cdnjs (`HC/wwwroot/trinh-soan.js:7`). Python của học sinh ở nút Chạy chạy trên trình duyệt (`CheDo: trinh-duyet`, `HC/appsettings.json:61`).

## 7. Kho dữ liệu (file, không có CSDL quan hệ cho dữ liệu người dùng)

Thư mục gốc dữ liệu chạy = `ThuongHieu:ThuMucDuLieu`: `du-lieu` (CodeDream) / `du-lieu-deepcode` (DeepCode) (`HC/Services/ThuongHieu.cs:27`, `HC/appsettings.DeepCode.json:6`). Cả hai bị `.gitignore` (`.gitignore:42-43`). Không có mã hoá khi lưu; không thấy code xoá/hết hạn dữ liệu người dùng theo thời gian (tìm `File.Delete`/`Directory.Delete` chỉ thấy thư mục tạm chạy code, xoá đề và bỏ bản soạn: `HC/ChayCode/BoChayCode.cs:110`, `HC/DeThi/DeThiStore.cs:182`, `HC/SoanBai/SoanBaiStore.cs:472`).

| Đường dẫn (dưới thư mục dữ liệu) | Định dạng | Trường (★ = dữ liệu cá nhân / liên quan học sinh) | Nguồn |
|---|---|---|---|
| `hoi-dap.json` | Một file JSON (ghi tạm rồi đổi tên) | `Id`, ★`HocSinhUserId`, ★`HocVienId`, ★`HocSinhTen`, `LopId`, `LopTen`, `NguoiDayIds`, `BaiId`, `BaiTen`, `NgonNgu`, ★`Code`, `KetQuaCham`, `ThongBaoLoi`, `Tests[]`, `GoiYCuaRobo[]`, `TrangThai`, thời điểm tạo/sửa/đọc, ★`TinNhan[]` (`NguoiGuiId`, `TenNguoiGui`, `NoiDung`, `Code`, `Luc`) | `HC/HoiDap/HoiDapStore.cs:13-62`, `:123-130`, `HC/Program.cs:73` |
| `bai-nop/<userId>.jsonl` | JSON Lines, chỉ ghi thêm, `fsync` | `Id`, `BaiId`, `NgonNgu`, ★`Code`, `Loai`, `SoDung`, `Tong`, `ThoiGianMs`, ★`Luc` | `HC/TienDo/BaiNopStore.cs:7-88`, `HC/Program.cs:68` |
| `phien/<userId hoặc mã cookie>.jsonl` | JSON Lines, chỉ ghi thêm | Sự kiện `tin` (★ câu hỏi học sinh tự gõ, câu trả lời Robo), `xoa-lich-su`, `trang-thai`, `han-muc` (+1/−1) | `HC/TroGiang/PhienStore.cs:77-91`, `:148-153`, `:177-178`, `HC/Program.cs:53` |
| `danh-dau/<userId>.json` | JSON (mảng mã bài) | Bài ★ | `HC/TienDo/DanhDauStore.cs:6-56`, `HC/Program.cs:69` |
| `thu-thach/<userId>.json` | JSON | Ngày (giờ VN) → mã bài | `HC/ThuThach/ThuThach.cs:13-33`, `HC/Program.cs:71` |
| `phieu-luu/<userId>.json` | JSON | Màn → `Sao[3]`, `SoLanNop`, `LanCuoi` | `HC/PhieuLuu/TienDoPhieuLuuStore.cs:7`, `:31`, `HC/Program.cs:51` |
| `de-thi/<maDe>.json` | JSON | Đề, bài riêng (test ẩn, lời giải), ★`Lop[]`, ★`NguoiTao`, ★`NguoiSua` | `HC/DeThi/DeThiStore.cs:24-56`, `:166` |
| `de-thi/lam/<maDe>/<userId>.json` | JSON | ★`UserId`, ★`HoTen`, `BatDauLuc`, `KetThucLuc`, ★`LanNop[]` (code, kết quả) | `HC/DeThi/DeThiStore.cs:58-64`, `:203-205` |
| `de-thi/da-bo/<maDe>-<thời điểm>.json` | JSON | Đề đã xoá (lấy lại được) | `HC/DeThi/DeThiStore.cs:172-182` |
| `soan-bai/<maBai>.json`, `soan-bai/_thu-tu.json`, `soan-bai/da-bo/` | JSON | Bản soạn: bài, test ẩn, lời giải mẫu, ★`NguoiSua`, lịch sử 50 lần sửa | `HC/SoanBai/SoanBaiStore.cs:19-34`, `:66-78`, `:339`, `HC/Program.cs:42` |
| `nha-cung-cap.json` | JSON | `NhaCungCap` đang chọn | `HC/Program.cs:34`, `HC/AI/NhaCungCapHienTai.cs:79-103` |
| `mysql/` (chỉ CodeDream) | Thư mục dữ liệu MySQL riêng + `mat-khau-quan-tri.txt` | CSDL mẫu cho bài SQL | `HC/appsettings.json:83`, `HC/ChayCode/MaySql.cs:83-85` |

Chỉ giữ trong bộ nhớ (mất khi khởi động lại): bộ đếm đăng nhập sai và quên mật khẩu (`HC/HoiDap/HoiDapEndpoints.cs:17-19`), thống kê token (`HC/TroGiang/ThongKeToken.cs:14-15`), câu trả lời lưu sẵn tối đa 2000 (`HC/TroGiang/TroGiangService.cs:77`, `:521-525`), bộ nhớ đệm lớp người dạy 2 phút (`HC/LienKet/QldtClient.cs:65`, `:96`), quyền chương 60 giây (`HC/LienKet/QuyenMuc.cs:18-20`), lớp HS cho đề thi 60 giây (`HC/DeThi/DeThiDichVu.cs:67`).

Dữ liệu chỉ đọc trong repo: kho bài `Data/` / `DataDeepCode/` (`chuong/<id>/chuong.json`, `bai/*.json`, `goi-y/*.json`, `test-an/*.json.gz` + `_so-luong.json`, `kiem-tra/<id>.py`, `bai-hoc.json`), `goi-y-chung.json`, `phieu-luu.json` (`HC/Services/BaiHocStore.cs:55-97`, `HC/Program.cs:46`, `:50`); CSDL mẫu `Data/sql/csdl/*.sql` (bản `_an` là CSDL ẩn) (`HC/ChayCode/MaySql.cs:43`, `:193`); `NguonBai/` (lời giải gốc, nếu có) (`HC/Program.cs:43`, `HC/SoanBai/SoanBaiStore.cs:165-171`).

Dữ liệu cá nhân lấy từ QLĐT, không ghi đĩa: họ tên, lớp, người dạy, danh sách học viên lớp (họ tên, trường, tài khoản + **mật khẩu học code dạng rõ**) (`HC/LienKet/QldtClient.cs:24-40`).

Dữ liệu gửi cho nhà cung cấp AI: đề bài, khái niệm chưa dạy, kết quả chấm, thông báo lỗi, code (cắt quanh dòng lỗi nếu > 300 dòng), bậc gợi ý, nhóm tuổi, câu hỏi tự gõ (≤ 500 ký tự), lịch sử 12 tin; không gửi mã học viên, IP (`HC/TroGiang/PromptBuilder.cs:119-137`, `HC/TroGiang/TroGiangService.cs:81-82`, `:425-434`).

## 8. Cấu hình (tên khoá, không chép bí mật)

### 8.1 `appsettings.json` (CodeDream)

| Khoá | Giá trị mặc định | Nguồn |
|---|---|---|
| `Urls` | `http://0.0.0.0:3100` | `HC/appsettings.json:10` |
| `AllowedHosts` | `*` | `HC/appsettings.json:9` |
| `TruyCap:ChiTailscale` / `ChoCungWifi` / `ChoFunnel` / `ChoCloudflare` | `true` / **`true`** / `false` / `false` | `HC/appsettings.json:11` |
| `AI:NhaCungCap:<ten>` (`gemini`, `claude`, `groq`, `openrouter`, `openai`, `mock`): `Loai`, `BaseUrl`, `ApiKeys[]`, `MaxTokensField` | Xem file | `HC/appsettings.json:13-44`, `HC/AI/NhaCungCapOptions.cs:4-13` |
| `LienKetQldt:DiaChiApi` / `DiaChiWeb` / `DiaChiWebHocCode` | `http://localhost:8080/api/v1` / `http://localhost:3000` / `http://localhost:3100` | `HC/appsettings.json:46-50` |
| `ChayCode:ChoPhepChayTrenMay` | `true` | `HC/appsettings.json:53` |
| `ChayCode:CachLy` | `tu-dong` | `HC/appsettings.json:54` |
| `ChayCode:ImageDocker` | `codedream-cham:1` | `HC/appsettings.json:55` |
| `ChayCode:MbBoNhoToiDa` | 1024 | `HC/appsettings.json:56` |
| `ChayCode:GiayChayToiDa` / `GiayBienDichToiDa` | 3 / 20 | `HC/appsettings.json:57-58` |
| `ChayCode:ThuMucTimLenh[]`, `ChayCode:NgonNgu[]` | 8 ngôn ngữ (mục 10) | `HC/appsettings.json:59-76` |
| `Sql:BatTat`, `ChuoiKetNoiQuanTri`, `Cong`, `ThuMucDuLieu`, `GiayChayToiDa`, `SoLanChayCungLuc`, `HomNay` | `true`, `""`, 3398, `du-lieu/mysql`, 3, 4, `2025-11-20 09:00:00` | `HC/appsettings.json:79-87` |
| `TroGiang:*` | Mục 9 | `HC/appsettings.json:89-112` |
| `ThuongHieu:*` | Không có trong file → mặc định code: `Ten=CodeDream`, `ThuMucData=Data`, `ThuMucDuLieu=du-lieu`, `FileApiKeys=api-keys.json`, cookie `hoc_code_dang_nhap`/`hv`, `BoQuaMucHocCode=false`, `CoPhieuLuu=true`, `PhieuLuuChoHocVien=false` | `HC/Services/ThuongHieu.cs:23-49` |

### 8.2 `appsettings.DeepCode.json`

| Khoá | Giá trị | Nguồn |
|---|---|---|
| `Urls` | `http://0.0.0.0:4100` | `HC/appsettings.DeepCode.json:2` |
| `ThuongHieu:Ten` / `ThuMucData` / `ThuMucDuLieu` | `DeepCode` / `DataDeepCode` / `du-lieu-deepcode` | `HC/appsettings.DeepCode.json:4-6` |
| `ThuongHieu:CookieDangNhap` / `CookieAnDanh` | `deepcode_dang_nhap` / `deepcode_hv` | `HC/appsettings.DeepCode.json:7-8` |
| `ThuongHieu:BoQuaMucHocCode` | `false` | `HC/appsettings.DeepCode.json:9` |
| `ThuongHieu:FileApiKeys` | `api-keys.deepcode.json` | `HC/appsettings.DeepCode.json:10` |
| `LienKetQldt` | `http://localhost:4080/api/v1`, `http://localhost:4000`, `http://localhost:4100` | `HC/appsettings.DeepCode.json:12-16` |
| `Sql:BatTat` | `false` | `HC/appsettings.DeepCode.json:17-19` |

`appsettings.Development.json`: chỉ `Logging` (`HC/appsettings.Development.json:1-8`).

### 8.3 `api-keys.json` / `api-keys.deepcode.json` (bị `.gitignore`, tự tạo khi chưa có)

| Khoá | Ý nghĩa | Nguồn |
|---|---|---|
| `Gemini.ApiKey`, `Gemini.ModelRe`, `Gemini.ModelVua`, `Gemini.ModelManh` | Key (nhiều key cách dấu phẩy) và model 3 nấc | `HC/AI/ApiKeyFile.cs:6-16`, `:47` |
| `Claude.ApiKey`, `Claude.ModelRe`, `Claude.ModelVua`, `Claude.ModelManh` | như trên | `HC/AI/ApiKeyFile.cs:48` |
| `Qldt.KhoaTichHop` | Khoá dùng chung với QLĐT (`TICH_HOP_HOC_CODE_KEY`) | `HC/AI/ApiKeyFile.cs:18-22`, `:49` |
| `TuyenSinh.KhoaTichHop` | Khoá dùng chung với web tuyển sinh (trống = tắt) | `HC/AI/ApiKeyFile.cs:24-31`, `:50` |
| `TuyenSinh.ChoChamKhongCachLy` | Cho chấm không Docker (chỉ thử cá nhân) | `HC/AI/ApiKeyFile.cs:32-36` |

Key AI còn đọc từ `AI:NhaCungCap:<ten>:ApiKeys` và biến môi trường `<TEN>_API_KEYS` (`HC/AI/ProviderRegistry.cs:11-15`, `:26-27`, `:48-50`). Trên máy khảo sát hai file `api-keys*.json` có giá trị khoá (không chép); `git check-ignore` xác nhận bị bỏ qua (`hoc-code/.gitignore:27-28`, `.gitignore:39-40`).

Biến môi trường dạng `TruyCap__ChoFunnel=true`, `TruyCap__ChoCloudflare=true` được README dùng (`hoc-code/README.md:116`, `:139`).

## 9. Trợ giảng AI (Robo): nhà cung cấp, nấc, giới hạn

| Mục | Giá trị | Nguồn |
|---|---|---|
| Nhà cung cấp hỗ trợ | `gemini` (REST, header `x-goog-api-key`), `anthropic` (SDK chính thức, có Message Batches cho kiểm thử), `openai` (API tương thích OpenAI: Groq, OpenRouter, OpenAI), `mock` (chế độ thử khi không có key) | `HC/AI/ProviderRegistry.cs:37-43`, `HC/AI/GeminiProvider.cs:73`, `HC/AI/ClaudeProvider.cs:10-21` |
| Chọn trên web | Chỉ Gemini/Claude (+ bên trong cấu hình nếu khác); ND đổi, lưu `nha-cung-cap.json` | `HC/AI/NhaCungCapHienTai.cs:12-58` |
| `tu-dong` | Bên đầu tiên có key theo thứ tự `gemini`, `claude`; không có thì Gemini chế độ thử | `HC/AI/ChonNhaCungCap.cs:13-27` |
| Model mặc định | Claude: Rẻ/Vừa `claude-haiku-5-5`, Mạnh `claude-sonnet-5-5`; Gemini: Rẻ `gemini-3.1-flash-lite`, Vừa/Mạnh `gemini-3.8-flash` | `HC/AI/ApiKeyFile.cs:56-60` |
| Chọn nấc | TLE → Mạnh; CE → Rẻ; bậc ≤1 Rẻ, ≥4 Mạnh, còn lại Vừa; `ChiaNacModel=false` → luôn Vừa | `HC/TroGiang/TroGiangService.cs:391-399` |
| Effort | CE low, TLE high, bậc ≥3 medium, còn lại low; kiểm tra lộ đáp án "minimal" | `HC/TroGiang/TroGiangService.cs:417-423`, `:450` |
| Lùi nấc | Model quá tải/hết hạn mức → Mạnh → Vừa → Rẻ | `HC/TroGiang/TroGiangService.cs:306-312`, `:402-411` |
| Chống lộ lời giải | Lớp 1: đếm dòng code trong trả lời (bậc <4: 0 dòng, bậc 4: ≤3); lớp 2: model kiểm tra trả `{"lo_loi_giai":bool}`, đọc lỗi = coi là lộ; lộ → viết lại 1 lần, vẫn lộ → chuyển giáo viên | `HC/TroGiang/KiemTraDapAn.cs:9-36`, `HC/TroGiang/TroGiangService.cs:275-378` |
| Bậc gợi ý | 1..4, tối đa theo `BacGoiYToiDa` của bài; "Phân tích lỗi sai" ở bậc ≤2 | `HC/TroGiang/TroGiangService.cs:204`, `:383` |
| Gợi ý soạn sẵn | Nút "Gợi ý" chỉ trả gợi ý soạn sẵn (0 token) | `HC/TroGiang/TroGiangService.cs:182`, `:468-499` |
| Xoay key | Key lỗi 401/403/429 nghỉ `GiayNghiKhiLoi` = 60 giây (429 chỉ nghỉ theo model); lỗi tạm thời thử lại sau 1,5 s và 4 s | `HC/AI/NhaCungCapOptions.cs:13`, `HC/AI/KeyPool.cs:11`, `:49-73` |

Giới hạn `TroGiang` (giá trị trong `HC/appsettings.json:89-112`, mặc định code `HC/TroGiang/TroGiangOptions.cs`):

| Khoá | Giá trị | Ý nghĩa | Nguồn |
|---|---|---|---|
| `GiayToiDaMotCau` | 40 | Hạn tổng một câu hỏi | `HC/appsettings.json:101`, `HC/TroGiang/TroGiangService.cs:272-273` |
| HttpClient `ai` timeout | 15 giây/lượt gọi (Gemini, OpenAI-compat) | | `HC/Program.cs:22-23` |
| `SoCauMoiNgayMoiHocVien` | 30 | Hạn mức câu/ngày/tài khoản (giờ VN), lưu trong file phiên | `HC/appsettings.json:107`, `HC/TroGiang/TroGiangService.cs:266-268`, `HC/TroGiang/PhienStore.cs:156-173` |
| `SoCauMoiNgayMoiIp` | 100 | Hạn mức câu/ngày/IP (bộ nhớ) | `HC/appsettings.json:108` |
| `SoLanPhanTichMoiBai` + `GioiHanPhanTichTheoSao` | 2, true → max(1, số sao − 1) | Lượt "Phân tích lỗi sai" mỗi bài | `HC/appsettings.json:99-100`, `HC/TroGiang/TroGiangOptions.cs:47-48` |
| `GiayChoGoiYThem` | 20 | Chờ giữa hai lần bấm Gợi ý khi chưa sửa code | `HC/appsettings.json:98` |
| `MaxTokensTraLoi` / `MaxTokensKiemTra` / `MaxTokensChamDiem` | 3000 / 200 / 800 | | `HC/appsettings.json:102-104` |
| `SoTinNhanLichSu` | 12 | | `HC/appsettings.json:105` |
| `SoDongCodeToiDa` | 300 | | `HC/appsettings.json:106` |
| `SoKyTuCauHoiToiDa` | 500 (chỉ mặc định code) | | `HC/TroGiang/TroGiangOptions.cs:65` |
| `SoChuCauNgan` + `BoQuaKiemTraCauNganKhongCode` | 60, true | Câu ≤60 từ không code bỏ lượt kiểm tra model | `HC/appsettings.json:109-110` |
| `SoCauTraLoiLuuSan` | 2000 | | `HC/appsettings.json:111` |
| Code gửi Robo | ≤ 20.000 ký tự | | `HC/TroGiang/TroGiangService.cs:176` |
| `NgonNguHuongDan` | `vi` | | `HC/appsettings.json:97` |

## 10. Chạy code và chấm bài

| Mục | Giá trị | Nguồn |
|---|---|---|
| Ngôn ngữ | `python` (trình duyệt; chấm ở máy chủ bằng `python3 -I`), `cpp` (g++ C++17 -O2), `c` (gcc C11), `java` (-Xss64m -Xmx256m), `javascript` (node), `csharp` (dotnet build, biên dịch tối đa 90 s), `go` (60 s), `sql` (MySQL) | `HC/appsettings.json:60-76` |
| Cách ly | `CachLy=tu-dong`: có `docker` + image `codedream-cham:1` thì chạy trong container; không có thì chạy thẳng trên máy và **chỉ loopback** được chạy/nộp | `HC/ChayCode/BoChayCode.cs:36-37`, `HC/ChayCode/QuyenChay.cs:10-11` |
| Container biên dịch | `--network none --cap-drop ALL --security-opt no-new-privileges --read-only --user <uid:gid> --init`, RAM 2 GB, 512 tiến trình, 2 CPU, `/tmp` 1 GB, volume cache `codedream-cache` | `HC/ChayCode/HopDocker.cs:66-74` |
| Container chạy | như trên + RAM `MbBoNhoToiDa` (1024 MB, không swap), 64 tiến trình, 1 CPU, `/tmp` 16 MB noexec, thư mục bài chỉ đọc; mỗi test `timeout -k 1s <giây>` | `HC/ChayCode/HopDocker.cs:77-87` |
| Container bộ chấm riêng | RAM 512 MB, 64 tiến trình, KILL sau 10 s | `HC/ChayCode/HopDocker.cs:92-95` |
| Kiểm tra Docker sẵn sàng | Mỗi 20 s (chưa sẵn) / 60 s (đã sẵn) | `HC/ChayCode/HopDocker.cs:31-45` |
| Thời gian chạy / biên dịch | 3 s / 20 s (mặc định), C# 90 s, Go 60 s | `HC/appsettings.json:57-58`, `:72`, `:74` |
| Đầu ra tối đa | 2.000.000 ký tự (cắt và dừng chương trình) | `HC/ChayCode/ChayCodeOptions.cs:29`, `HC/ChayCode/BoChayCode.cs:324-345` |
| Chạy đồng thời | 2 (`SoLanChayCungLuc`) | `HC/ChayCode/ChayCodeOptions.cs:30`, `HC/ChayCode/BoChayCode.cs:32` |
| Độ dài code | ≤ 50.000 ký tự (`/api/chay`, `/api/nop`); game ≤ 20.000; tổng file game ≤ 400.000 | `HC/ChayCode/BoChayCode.cs:83`, `:97`, `:132`, `HC/PhieuLuu/PhieuLuuEndpoints.cs:154` |
| Số test | `/api/chay` ≤ 20 đầu vào; chấm `/api/nop` ≤ 300; tuyển sinh 1–30 | `HC/ChayCode/BoChayCode.cs:77`, `HC/ChayCode/ChamBai.cs:39`, `HC/Program.cs:502` |
| Kết quả | AC/WA/CE/RE/TLE; mã thoát 137 trước hạn = quá RAM | `HC/ChayCode/BoChayCode.cs:202-210` |
| So đáp án | `token` (mặc định), `so-thuc` (lệch ≤1e-6), `dong`, `bang`, `bang-thu-tu`, `kiem-tra` (bộ chấm Python riêng) | `HC/ChayCode/ChamBai.cs:94-143`, `HC/SoanBai/SoanBaiStore.cs:79` |
| Hiển thị test ẩn | Sau khi nộp vẫn trả đầu vào/đáp án/đầu ra test ẩn, cắt 2000 ký tự; che khi bài nằm trong đề chưa đóng (trừ ND) | `HC/ChayCode/ChamBai.cs:7-13`, `:76-78`, `HC/Program.cs:479-480` |
| Game Robo phiêu lưu | Python chạy luật chơi 5 s; ngôn ngữ khác `giay` theo `ngon-ngu.json` + 3 s; nonce 16 byte chống in giả kết quả; chặn chỉ thị biên dịch nguy hiểm (C# `#:`/`#!`, C/C++ ngoài `#include` chuẩn, Go cgo/`//go:`) | `HC/PhieuLuu/PhieuLuuEndpoints.cs:177-203`, `:235-257` |
| Máy chấm SQL | MySQL riêng nghe `127.0.0.1:3398`, `--secure-file-priv=NULL`, `--local-infile=0`, tối đa 80 kết nối; mỗi lần chạy tạo tài khoản tạm (`SELECT, SHOW VIEW` hoặc `ALL` trên bản sao tạm), `MAX_USER_CONNECTIONS 2`, `max_execution_time` 3 s, tối đa 5000 dòng, 4 lần chạy đồng thời | `HC/ChayCode/MaySql.cs:13-31`, `:104-114`, `:270-302`, `:346` |

## 11. Con số giới hạn (tổng hợp)

| Giới hạn | Giá trị | Nguồn |
|---|---|---|
| Đăng nhập sai | 10 lần / 10 phút / IP | `HC/HoiDap/HoiDapEndpoints.cs:16`, `:27` |
| Quên MK + quên TK | 10 lần / 10 phút / IP (dọn khi > 5000 IP) | `HC/HoiDap/HoiDapEndpoints.cs:18`, `:62-65`, `:99-100` |
| Mật khẩu mới | ≥ 6 (đổi MK: ≤ 100) | `HC/HoiDap/HoiDapEndpoints.cs:71`, `:86-87` |
| Phiên đăng nhập | 7 ngày, trượt | `HC/HoiDap/HoiDapEndpoints.cs:52`, `HC/Program.cs:88` |
| Cookie ẩn danh | 365 ngày | `HC/Program.cs:150` |
| Hỏi thầy cô | 10 câu/ngày/HS; 2000 ký tự/tin; code ≤ 20.000; ≤ 30 test, 4000 ký tự/ô; 3 gợi ý Robo, 600 ký tự | `HC/HoiDap/HoiDapService.cs:25-28`, `:38`, `:60` |
| Robo | mục 9 | |
| Chạy code | mục 10 | |
| Đề thi | ≤ 50 bài, 1–1440 phút, ≤ 50 lần nộp/bài, code ≤ 100.000 | `HC/DeThi/DeThiDichVu.cs:58-61` |
| Soạn bài | ≤ 20 test công khai, ≤ 300 test, 8.000.000 ký tự/test, giữ 50 lần sửa, gửi trình duyệt ≤ 20.000 ký tự/test | `HC/SoanBai/SoanBaiStore.cs:75-78`, `HC/SoanBai/SoanBaiEndpoints.cs:20` |
| Tích hợp QLĐT tiến độ | ≤ 500 tài khoản, ≤ 100 bài/lần | `HC/LienKet/TienDoBaiTichHop.cs:15` |
| Tích hợp tuyển sinh | 1–30 test, đầu ra cắt 500 ký tự | `HC/Program.cs:502`, `:511` |
| Timeout gọi QLĐT | 15 s (ping web 3 s) | `HC/Program.cs:67`, `HC/HoiDap/HoiDapEndpoints.cs:134` |
| Bộ nhớ đệm | lớp người dạy 2 phút; quyền chương 60 s; lớp HS (đề thi) 60 s | `HC/LienKet/QldtClient.cs:96`, `HC/LienKet/QuyenMuc.cs:18`, `HC/DeThi/DeThiDichVu.cs:67` |
| Xem CSDL SQL | 200 dòng/bảng | `HC/ChayCode/MaySql.cs:437` |

## 12. Phụ thuộc ngoài

| Phụ thuộc | Dùng cho | Nguồn |
|---|---|---|
| QLĐT API (cùng máy, cổng 8080/4080) | Đăng nhập, vai trò, lớp, quyền chương, thông báo, mật khẩu | mục 4.6 |
| Google Gemini API, Anthropic API, Groq, OpenRouter, OpenAI | Robo | `HC/appsettings.json:13-44` |
| Docker + image `codedream-cham:1` (`hoc-code/trien-khai/docker`) | Hộp cách ly | `HC/ChayCode/ChayCodeOptions.cs:35-39`, `HC/ChayCode/HopDocker.cs:44` |
| MySQL (`mysqld` tự bật hoặc có sẵn) | Bài SQL | `HC/ChayCode/MaySql.cs:13-31`, `:104-114` |
| Trình biên dịch trên máy (khi không Docker) | g++, gcc, javac/java, node, dotnet, go, python3 | `HC/appsettings.json:60-76` |
| Tailscale (Funnel/serve), Cloudflare Tunnel | Mở web ra ngoài | `HC/LienKet/LocMang.cs:32-49`, `hoc-code/README.md:94-170` |
| CDN trình duyệt: jsDelivr (Pyodide 0.26.4), cdnjs (Monaco), Google Fonts | Giao diện | mục 6 |
| Web tuyển sinh (`CodeDream.TuyenSinh`, không có mã trong repo) | Gọi `/api/tich-hop/tuyen-sinh/cham` | `HC/AI/ApiKeyFile.cs:24-27`, `HC/Program.cs:487-490` |

## 13. Chỗ code lệch README / tài liệu cũ (ghi nhận, không chọn bên)

| # | Nội dung | Phía code | Phía README / docs cũ |
|---|---|---|---|
| 1 | Máy cùng Wi‑Fi | `TruyCap:ChoCungWifi` = `true` trong cấu hình đang commit → LAN được vào (`HC/appsettings.json:11`, `HC/Program.cs:130-134`) | "Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối" (`hoc-code/README.md:96`) |
| 2 | Phiên chat và hạn mức | Lưu file `phien/*.jsonl`, dựng lại sau khởi động (`HC/TroGiang/PhienStore.cs:88-91`, `:184-222`) | "Lưu phiên, hạn mức và thống kê ... hiện ở bộ nhớ, khởi động lại là mất" (`hoc-code/README.md:497`); chỉ thống kê token còn ở bộ nhớ |
| 3 | Số bài | 1108 bài / 42 chương (đếm thư mục) | "Bản thử nghiệm có 2 bài mẫu" (`hoc-code/README.md:3`) mâu thuẫn với "1108 bài, chia 42 chương" (`hoc-code/README.md:312`) |
| 4 | `BoQuaMucHocCode` của DeepCode | `false` (`HC/appsettings.DeepCode.json:9`) → HS DeepCode bị giới hạn theo QLĐT DeepCode | Chú thích code: web thương hiệu khác "cho học sinh học mọi chương" (`HC/Services/ThuongHieu.cs:35-39`, `HC/LienKet/QuyenMuc.cs:13`) |
| 5 | Danh sách API | 78 route (mục 4) | `git show HEAD:hoc-code/docs/07-dac-ta-api.md` có `GET /sql/csdl` (không tham số, không tồn tại trong code); thiếu toàn bộ `/de-thi`, `/quan-ly-de-thi`, `/soan-bai`, `/phieu-luu`, `/tich-hop/qldt/*`, `/thu-thach`, `/danh-dau`, `/doi-mat-khau`, `/nha-cung-cap` |
| 6 | Thống kê token | Ai đã đăng nhập (kể cả HS) xem được (`HC/Program.cs:390`) | README chỉ dẫn mở `http://localhost:3100/api/thong-ke` (`hoc-code/README.md:474`), không nói quyền |
| 7 | `ChoPhepChayTrenMay` | Mặc định `true` (`HC/appsettings.json:53`) | Chú thích code: "CHỈ dùng khi thử trên máy cá nhân" (`HC/ChayCode/ChayCodeOptions.cs:22-26`) |

## 14. Rủi ro / lỗ hổng quan sát được (chỉ ghi nhận)

| # | Quan sát | Nguồn |
|---|---|---|
| 1 | Mật khẩu học code của học sinh truyền dạng rõ từ QLĐT tới trình duyệt thầy cô qua `GET /api/thay-co/lop`, hiển thị và xuất bảng | `HC/LienKet/QldtClient.cs:26`, `HC/HoiDap/HoiDapService.cs:163-167`, `HC/wwwroot/thay-co/thay-co.js:213`, `:419-424` |
| 2 | `/api/quen-tai-khoan` trả tên đăng nhập khi biết họ tên + SĐT phụ huynh; `/api/quen-mat-khau` đặt mật khẩu mới chỉ với tên đăng nhập + SĐT phụ huynh (công khai khi bật Funnel/Cloudflare); chặn 10 lần/10 phút/IP ở HocCode | `HC/HoiDap/HoiDapEndpoints.cs:57-108` |
| 3 | `/api/thong-ke` không kiểm vai trò | `HC/Program.cs:390` |
| 4 | Cookie không đặt `Secure`; không có CSP/X-Frame-Options/HSTS; không antiforgery (dựa SameSite=Lax) | `HC/Program.cs:83-92` |
| 5 | Không Docker → code học sinh chạy thẳng trên máy chủ cho kết nối loopback; Funnel/Cloudflare vào qua loopback nhưng được đổi IP thật trước khi kiểm | `HC/ChayCode/QuyenChay.cs:10-11`, `HC/Program.cs:111-116` |
| 6 | Dữ liệu học sinh lưu file JSON không mã hoá, không có cơ chế hết hạn/xoá | mục 7 |
| 7 | Bộ đếm đăng nhập sai không bao giờ dọn (chỉ xoá khi đăng nhập đúng) | `HC/HoiDap/HoiDapEndpoints.cs:17`, `:38` |
| 8 | Mọi ND sửa/xoá được mọi bài trong ngân hàng bài (không theo người tạo) | `HC/SoanBai/SoanBaiEndpoints.cs:128-144` |
| 9 | Khoá tích hợp chung một giá trị cho 3 API QLĐT; trống → 503 (tắt) | `HC/LienKet/BaiTichHop.cs:28-38` |
| 10 | Đặt lại mật khẩu không giới hạn độ dài trên ở HocCode | `HC/HoiDap/HoiDapEndpoints.cs:68-71` |

## Điều chưa rõ

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
|---|---|---|---|
| 1 | QLĐT `/tich-hop/hoc-code/hoc-sinh/{id}` có trả `hoc_vien` (danh sách bạn cùng lớp, kèm mật khẩu) trong từng `lop` không? `GET /api/toi` trả nguyên `lop` cho HS (`HC/HoiDap/HoiDapEndpoints.cs:123`), chỉ người dạy bị bỏ `HocVien` (`:124`) | Lập trình viên QLĐT (đọc `qldt/`) | Có thể lộ dữ liệu bạn cùng lớp cho HS |
| 2 | `ChoCungWifi: true` trong `appsettings.json` là chủ ý cho môi trường thật hay chỉ để thử? | Chủ dự án / vận hành | Phạm vi tầng mạng trong ma trận phân quyền |
| 3 | Máy chủ thật có chạy Docker + image `codedream-cham:1` không? | Vận hành | Ai chạy/nộp code được; mức rủi ro chạy code trên máy chủ |
| 4 | Thời hạn lưu dữ liệu học sinh (bài nộp, phiên chat, hỏi đáp, lượt thi) là bao lâu? Code không có cơ chế xoá | Chủ dự án, pháp chế | Tuân thủ Luật BVDLCN 2025 / NĐ 13/2023 |
| 5 | Khoá DataProtection (mã hoá cookie) lưu ở đâu trên máy chủ thật, có sao lưu không? Code không cấu hình | Vận hành | Khởi động lại/chuyển máy có làm mọi người bị đăng xuất |
| 6 | Web tuyển sinh có thật đang gọi `/api/tich-hop/tuyen-sinh/cham` không (khoá trong file đang trống trên máy khảo sát)? Đi qua đường mạng nào (Tailscale/LAN/Cloudflare)? | Chủ dự án | Phạm vi tích hợp TH |
| 7 | `/api/thong-ke` cho HS xem là chủ ý? | Chủ dự án | Ma trận phân quyền |
| 8 | Hợp đồng/điều khoản xử lý dữ liệu với nhà cung cấp AI (Google, Anthropic...) khi gửi code và câu hỏi của học sinh? | Pháp chế | Hồ sơ dữ liệu cá nhân, chuyển dữ liệu ra nước ngoài |
| 9 | DeepCode `BoQuaMucHocCode: false` có đúng ý (chú thích code nói ngược lại)? | Chủ dự án | Quyền chương học sinh DeepCode |
| 10 | Bộ đếm hạn mức theo IP: sau Cloudflare/Funnel IP là IP thật; trong lớp dùng chung NAT, 100 câu/ngày/IP có đủ không? | Chủ dự án / giáo viên | Trải nghiệm học sinh |
