# Khảo sát code: Lớp học online HocOnline (`hoc-online/`)

> Bản đồ cho người viết tài liệu. Chỉ đọc code, không sửa gì. Mọi nguồn ghi dạng `đường/dẫn/từ/gốc/repo:dòng`.
> Ngày khảo sát: 02/12/2026, nhánh `gop-monorepo`, **cây làm việc hiện tại** (có thay đổi chưa commit). Các file sau **chưa được git theo dõi**
> (mới, chưa commit) nhưng đang được `Program.cs` dùng: `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs`,
> `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs`, `hoc-online/src/CodeDream.HocOnline/wwwroot/{bat-buoc-thiet-bi,thiet-bi,video-xa,xac-nhan}.js`
> và 3 file test (`BatBuocThietBiTests.cs`, `ThietBiNguoiDayTests.cs`, `VideoXaTests.cs`). Người viết tài liệu cần biết: số dòng có thể đổi khi các thay đổi này được commit.
> Danh sách route ở mục 4 lấy bằng cách quét mọi `MapGet/MapPost/MapPut/MapDelete/MapMethods/MapGroup` trong `hoc-online/src/CodeDream.HocOnline/**/*.cs`
> rồi ghép tiền tố nhóm: **58 route HTTP** (đếm PUT và POST của `/api/che-do-thu` là 2 route; 1 trang chuyển hướng `/lop/{id}` + 57 route `/api/...`).

## 1. Tổng quan

| Mục | Giá trị | Nguồn |
|---|---|---|
| Nền tảng | ASP.NET Core Minimal API, `net10.0`, không gói NuGet ngoài (chỉ SDK Web) | `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:1-13` |
| Cổng nghe | CodeDream `http://0.0.0.0:3300`; DeepCode `http://0.0.0.0:4300` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2` |
| Thương hiệu | Khoá `ThuongHieu` (mặc định `CodeDream`; DeepCode `DeepCode`): đặt tên cookie, tên ứng dụng Data Protection, thư mục con file ghi hình | `hoc-online/src/CodeDream.HocOnline/Program.cs:17`, `:93`, `:97`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:26` |
| Không có CSDL | Mọi dữ liệu lưu file JSON/JSONL/JPEG/MP4 dưới `ThuMucDuLieu` (mặc định `du-lieu`, DeepCode `du-lieu/DeepCode`) + trạng thái lớp trong bộ nhớ | `hoc-online/src/CodeDream.HocOnline/Program.cs:20`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:39-41` (chú thích lớp `LopDangHoc`) |
| Nguồn danh tính | Tài khoản QLĐT (`POST /auth/login` của QLĐT), không có bảng người dùng riêng | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| Video | LiveKit tự cài (SFU WebRTC) + LiveKit Egress (ghi hình), gọi qua Twirp `POST {UrlMayChu}/twirp/livekit.{dichVu}/{phuongThuc}` | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:30-43` |
| Dịch vụ nền | `DieuPhoiAi` (mỗi 1 giây), `DonDepNhanDien` (lúc khởi động rồi mỗi 1 giờ), `DongHoLop` (mỗi `LichHoc:ChuKyGiay` giây, tối thiểu 0,2 s) | `hoc-online/src/CodeDream.HocOnline/Program.cs:42-44`, `:87-88`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:722-732`, `:754-767`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:44-51` |
| Số route HTTP | 58 (mục 4) + file tĩnh `wwwroot/` | mục 4 |
| Dự án test | `hoc-online/tests/CodeDream.HocOnline.Tests` (23 file `.cs`, 251 thuộc tính `[Fact]`/`[Theory]` đếm thô); lần chạy gần nhất ghi ở `docs/_khao-sat/test-hoc-online.log`: **Passed 344/344** | `CodeDream.slnx:6-8`, `docs/_khao-sat/test-hoc-online.log` |
| Thử đầu–cuối | `hoc-online/tests/e2e` (Node + Chrome thật, QLĐT giả `hoc-online/tests/qldt-gia/qldt_gia.py`) | `hoc-online/README.md:104-111` |

## 2. Bản đồ module

| Thư mục / file | Vai trò | Ghi chú |
|---|---|---|
| `hoc-online/src/CodeDream.HocOnline/Program.cs` | DI, Data Protection, cookie, middleware (lỗi → ProblemDetails, Permissions-Policy, bắt đăng nhập, chống CSRF, gắn phiên bản css/js, file tĩnh), map route | `:13-254` |
| `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs` | Tạo/nạp `bi-mat.json` + `bi-mat.{Môi trường}.json` (khoá bí mật) sau `appsettings*.json` | `:10-49` |
| `hoc-online/src/CodeDream.HocOnline/CauHinh/CauHinhChung.cs` | `GhiHinhOptions` (`ThuMuc`, `ThuMucEgress`) | `:4-10` |
| `hoc-online/src/CodeDream.HocOnline/DangNhap/` | Đăng nhập qua QLĐT, vai trò, cookie, chặn dò mật khẩu, giới hạn tần suất dùng chung | `DangNhapEndpoints.cs`, `NguoiDung.cs`, `GioiHan.cs` |
| `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs` | Gọi API QLĐT (đăng nhập, hồ sơ học sinh, lớp của người dạy, lịch, điểm danh, giờ vào lớp GV); bộ đệm 120 s | `:96-227` |
| `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs` | Ký JWT HS256 cho LiveKit (vào phòng, quản trị phòng, ghi hình) | `:45-127` |
| `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs` | Gọi RoomService/Egress của LiveKit | `:28-219` |
| `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints*.cs` | Route lớp: vào lớp, chat, ảnh kiểm tra, mic, mời ra, nhóm, ghi hình, kết thúc, điểm danh, bảng trắng, trình chiếu, thư mục lớp, thiết bị | `LopEndpoints.cs`, `LopEndpointsV3.cs`, `LopEndpointsThuMuc.cs`, `LopEndpointsThietBi.cs` |
| `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs` | `LopTruyCap` (kiểm vai trò trong lớp), `QuyenLop` (kiểm lớp của tôi qua QLĐT), `DieuPhoiLop` (metadata phòng, gửi dữ liệu, chia nhóm, ghi hình, kết thúc lớp) | `:10-408` |
| `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs` | Tên phòng, chế độ chat, `LopDangHoc` (trạng thái lớp trong bộ nhớ), `KhoTrangThaiLop` | `:8-227` |
| `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs` | Hẹn giờ lớp: buổi hiện tại, quét phòng, tự ghi, báo sắp kết thúc, tự kết thúc, chốt điểm danh | `:24-442` |
| `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs` | Tính lịch theo buổi QLĐT (mốc S/E/M/D), bộ đệm lịch | `:8-159` |
| `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs` | File buổi (`du-lieu/buoi/`), luật điểm danh, hàng đợi gửi QLĐT | `:11-724` |
| `hoc-online/src/CodeDream.HocOnline/Lop/VaoLopGv.cs` | Giờ vào lớp của người dạy, hàng đợi A6 gửi QLĐT | `:9-287` |
| `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs` | Luật chat, `KhoChat` (chat chỉ trong buổi) | `:25-311` |
| `hoc-online/src/CodeDream.HocOnline/Lop/ChiaNhomHopLe.cs` | Kiểm yêu cầu chia nhóm | `:7-36` |
| `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs` | Luật bảng trắng, `KhoBang` | `:9-254` |
| `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs` | Ảnh kiểm tra đột xuất (`du-lieu/anh/`), kiểm tên file an toàn | `:9-70` |
| `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs` | Đặt tên/liệt kê file MP4 ghi hình | `:12-53` |
| `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs` | Thư mục lớp: ảnh thầy cô chọn + video theo buổi | `:34-264` |
| `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs` | (chưa commit) Bắt buộc camera / chia sẻ màn hình theo lớp | `:8-490` |
| `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs` | Chế độ thử (bỏ qua giờ học), route `/api/che-do-thu` | `:17-101` |
| `hoc-online/src/CodeDream.HocOnline/NhanDien/` | Giám sát AI phía máy chủ: kiểm mẫu, hợp nhất, cảnh báo, ảnh bằng chứng, dọn dẹp, phục vụ bản nén sẵn `/lib/` | `DieuPhoiAi.cs`, `HopNhatAi.cs`, `KhoAi.cs`, `BaoChatAi.cs`, `TuKhoaAi.cs`, `NhanDienOptions.cs`, `PhucVuNenSan.cs`, `NhanDienEndpoints.cs` |
| `hoc-online/src/CodeDream.HocOnline/wwwroot/` | Giao diện thuần JS: `dang-nhap`, `index` (Lớp của tôi), `hoc-vien`, `giao-vien`, `thu-muc`, `giam-sat-ai.js`, `nhan-dien/*` (Worker AI) | — |
| `hoc-online/livekit/` | Docker compose LiveKit + redis + egress (tại chỗ) hoặc đường hầm SSH tới VPS | mục 7.5 |
| `hoc-online/nhan-dien-web/` | Script tải mô hình AI cho trình duyệt, bộ đánh giá, test Node | `hoc-online/nhan-dien-web/README.md` |
| `hoc-online/nhan-dien/` | Công cụ Python đánh giá ngoại tuyến (không chạy lúc học) | `hoc-online/README.md:204` |

## 3. Xác thực, vai trò, chuỗi middleware

### 3.1 Vai trò

| Vai trò QLĐT (`vai_tros[].ma`) | Vai trò hoc-online | Nhóm | Nguồn |
|---|---|---|---|
| `admin` (xét trước) | `quan-tri` | người dạy (`LaNguoiDay`) | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:9`, `:13`, `:28` |
| `giao_vien`, `tro_giang`, `quan_ly` | `thay-co` | người dạy | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:8`, `:14`, `:28` |
| `hoc_sinh` | `hoc-sinh` | học sinh | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:7`, `:15` |
| khác (phụ huynh, sale…) | không vào được → 403 "Tài khoản này không dùng cho lớp học online." | — | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:16`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:41` |

- `quan-tri` và `thay-co` có cùng quyền trong lớp (mọi kiểm tra dùng `LaNguoiDay`), khác nhau ở: `quan-tri` không bị khoá giờ học (`hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:94`), không bị luật dạy thay (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:43`), là vai trò duy nhất bật/tắt chế độ thử (`hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:83`).
- Danh tính LiveKit cố định: học sinh `hv-{hocVienId:N}`, người dạy `gv-{userId:N}` (`hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:31-34`).
- Ai thuộc lớp nào: **do QLĐT quyết** — học sinh: `GET /tich-hop/hoc-code/hoc-sinh/{userId}` trả `lop`; người dạy: `GET /tich-hop/hoc-code/nguoi-day/{userId}/lop` (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:66-67`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:113-127`). Lớp không có trong danh sách → 404; lớp không phải `online` (trường `hinh_thuc`; thiếu = coi là online) → 403 (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:76-82`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:31`).
- Kết quả trên được giữ bộ đệm `Qldt:GiuBoNhoGiay` (mặc định 120 s) theo userId (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14`, `:115`, `:123`).
- Người dạy thay (`day_thay = true` và có `day_thay_buoi`): chỉ điều khiển lớp trong buổi mình dạy thay, buổi khác → 403 (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:41-49`). Hàm này chỉ được gọi ở `/vao`, `/ket-thuc`, `/diem-danh/co-phep`, `/diem-danh/dong-bo` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:75`, `:474`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:29`, `:38`).

### 3.2 Hàm kiểm quyền dùng trong route

| Hàm | Ý nghĩa | Mã lỗi | Nguồn |
|---|---|---|---|
| `QuyenLop.KiemTra(ctx, id)` | Đã đăng nhập + lớp có trong danh sách QLĐT của người này + lớp online | 401 / 404 / 403 | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:69-82` |
| `LopTruyCap.ChiNguoiDay()` | Chỉ `thay-co`/`quan-tri` | 403 "Chỉ người dạy làm được việc này." | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:12` |
| `LopTruyCap.HocSinhDangHoc(kho)` | Chỉ học sinh + lớp chưa kết thúc + không bị mời ra | 403 / 410 / 403 | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:13`, `:19-25`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:200-204` |
| `LopTruyCap.KhongBiMoiRa(l)` | Học sinh đang bị mời ra → 403 (người dạy luôn qua) | 403 | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:28-34` |
| `LopTruyCap.DungBuoiDayThay(...)` | Người dạy thay chỉ trong buổi của mình | 403 | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:41-56` |
| `DieuPhoiAi.BatBuoc()` | `NhanDien:Bat = false` → 404 | 404 | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:63` |

### 3.3 Đăng nhập, cookie

| Mục | Giá trị | Nguồn |
|---|---|---|
| Luồng | `POST /api/dang-nhap` → QLĐT `POST /auth/login {tai_khoan, mat_khau}`; học sinh gọi thêm `/hoc-sinh/{userId}` (bỏ bộ đệm) lấy `hocVienId`, họ tên hồ sơ học viên; 404 → 403 "chưa gắn với học viên" | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18-56`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| Mật khẩu | Chỉ chuyển tiếp sang QLĐT; không lưu. Tài khoản > 100 ký tự hoặc mật khẩu > 200 ký tự → 401 | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:24`, `:29` |
| Claim cookie | `sub`=userId, `name`=họ tên, `vai_tro`, `hoc_vien_id` (học sinh) | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:22-25`, `:46-51` |
| Cookie | Tên `hoc-online-{thuonghieu}`, HttpOnly, SameSite=Lax, `SecurePolicy = SameAsRequest` (Secure chỉ khi yêu cầu là HTTPS), trượt hạn | `hoc-online/src/CodeDream.HocOnline/Program.cs:94-105` |
| Hạn | "Ghi nhớ" → cookie bền 30 ngày trượt hạn; không ghi nhớ → cookie phiên, tối đa 12 giờ, không trượt | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14`, `:59-66` |
| Khoá ký cookie | Data Protection lưu ở `{ThuMucDuLieu}/khoa-cookie`, tên ứng dụng `hoc-online-{ThuongHieu}`; **không** cấu hình mã hoá khoá khi lưu | `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| Chặn dò mật khẩu | Tối đa 30 lần / IP và 10 lần / tài khoản (cắt trắng, chữ thường) trong cửa sổ 10 phút; giữ lượt trước khi hỏi QLĐT; đúng mật khẩu xoá đếm tài khoản, trả lượt IP; QLĐT lỗi → trả lượt; quá 5000 khoá thì dọn khoá hết hạn. Lưu trong bộ nhớ (mất khi khởi động lại) | `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-72`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:26`, `:36`, `:39` |
| IP dùng để đếm | `ctx.Connection.RemoteIpAddress` sau `UseForwardedHeaders` (X-Forwarded-For, X-Forwarded-Proto; dùng mặc định KnownProxies) | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:20`, `hoc-online/src/CodeDream.HocOnline/Program.cs:106-107`, `:129` |

### 3.4 Chuỗi middleware (thứ tự)

| # | Middleware | Hành vi | Nguồn |
|---|---|---|---|
| 1 | Kiểm khoá LiveKit lúc khởi động | `LiveKit:ApiSecret` < 32 ký tự hoặc = `secret` → ngoài Development thì dừng (ExitCode 1), Development thì cảnh báo | `hoc-online/src/CodeDream.HocOnline/Program.cs:111-123` |
| 2 | Cảnh báo thiếu `Qldt:KhoaTichHop` | Chỉ ghi log | `hoc-online/src/CodeDream.HocOnline/Program.cs:125-127` |
| 3 | `UseForwardedHeaders` | XFF + XFP | `hoc-online/src/CodeDream.HocOnline/Program.cs:129` |
| 4 | Đổi lỗi → ProblemDetails | `LoiApi` giữ mã; `QldtException` → 429 hoặc 503; Egress → 502; LiveKit/HttpRequest → 502; timeout → 502; BadHttpRequest → mã của nó | `hoc-online/src/CodeDream.HocOnline/Program.cs:132-142`, `:257-266` |
| 5 | `Permissions-Policy: camera=(self), microphone=(self), display-capture=(self)` | Mọi phản hồi | `hoc-online/src/CodeDream.HocOnline/Program.cs:145-149` |
| 6 | `UseAuthentication` + bắt đăng nhập | Bỏ qua: `/dang-nhap.html`, `/api/dang-nhap`, `/api/dang-xuat`, `/api/toi`, `/lib/*`. Chưa đăng nhập: `/api/*` → 401; `/`, `*.html`, `/lop/*` → chuyển `/dang-nhap.html?tiep=…`; **đường dẫn khác (css/js/json/ảnh ngoài `/lib`) đi tiếp không cần đăng nhập** | `hoc-online/src/CodeDream.HocOnline/Program.cs:151-177` |
| 7 | Chống CSRF | `/api` không phải GET/HEAD phải có `X-Requested-With: hoc-online` hoặc `Sec-Fetch-Site: same-origin`, không thì 403. Không mở CORS | `hoc-online/src/CodeDream.HocOnline/Program.cs:179-194` |
| 8 | Trang `.html` | Gắn `?v=` theo thời điểm sửa + kích thước vào link css/js; `Cache-Control: no-store` | `hoc-online/src/CodeDream.HocOnline/Program.cs:196-223` |
| 9 | File tĩnh | `.mjs` = text/javascript; `.task/.tflite/.onnx/.br/.gz` = octet-stream; `/lib` giữ đệm 1 năm `immutable`, còn lại `no-cache`; bản nén sẵn `.br/.gz` cho `/lib/**/*.{wasm,mjs,js}`; gọi thẳng `.br/.gz` dưới `/lib` → 404; Worker AI `/nhan-dien/worker-*` có `Content-Security-Policy: connect-src 'self' blob: data:` | `hoc-online/src/CodeDream.HocOnline/Program.cs:225-247`, `hoc-online/src/CodeDream.HocOnline/NhanDien/PhucVuNenSan.cs:56-104` |
| 10 | Map route | `MapDangNhap`, `MapLop`, `MapNhanDien`, `MapCheDoThu` | `hoc-online/src/CodeDream.HocOnline/Program.cs:249-252` |

Không thấy trong code: `UseHttpsRedirection`, `UseHsts`, CSP cho trang HTML (chỉ có CSP cho Worker AI), `UseRateLimiter` (giới hạn tần suất tự viết, mục 10).

## 4. Bảng API đầy đủ (58 route)

Viết tắt quyền: **ĐN** = đã đăng nhập; **KT** = `QuyenLop.KiemTra` (lớp của tôi + online, mục 3.2); **ND** = `ChiNguoiDay`; **HS** = `HocSinhDangHoc` (chỉ học sinh, lớp chưa kết thúc, không bị mời ra); **DT** = `DungBuoiDayThay`; **AI** = `BatBuoc` (404 khi `NhanDien:Bat=false`). Mọi route `/api` không phải GET qua kiểm CSRF (mục 3.4 #7).

### 4.1 Đăng nhập, chung

| # | Method + đường dẫn | Nguồn | Quyền | Ghi chú (đầu vào / mã lỗi / giới hạn) |
|---|---|---|---|---|
| 1 | `POST /api/dang-nhap` | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:18` | công khai | `{taiKhoan, matKhau, ghiNho}` → `{hoTen, vaiTro}`; 400 thiếu, 401 sai, 429 quá lượt, 403 vai trò không dùng / chưa gắn học viên |
| 2 | `POST /api/dang-xuat` | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:72` | công khai | Xoá cookie |
| 3 | `GET /api/toi` | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:78` | công khai (401 nếu chưa ĐN) | `{hoTen, vaiTro}` |
| 4 | `GET /api/che-do-thu` | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:75` | ĐN (mọi vai trò) | `{bat, doiLuc, nguoiDoi}` (`nguoiDoi` = họ tên quản trị) |
| 5 | `PUT /api/che-do-thu` | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80` | ĐN + `quan-tri` (`:83`) | `{bat}`; 400 thiếu `bat`; ghi `du-lieu/che-do-thu.json` |
| 6 | `POST /api/che-do-thu` | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80` | như #5 | Cùng handler với #5 (`MapMethods` PUT + POST) |
| 7 | `GET /lop/{id:guid}` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:40` | ĐN (middleware chuyển sang đăng nhập nếu chưa) | Chuyển `/giao-vien.html?lop={id}` (người dạy) hoặc `/hoc-vien.html?lop={id}` |
| 8 | `GET /api/lop` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:45` | ĐN | Lớp online của tôi `[{id, ten, maLop, khoaHoc, giaoVien, link}]` |

### 4.2 Nhóm `/api/lop/{id:guid}` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:55`) — mọi route gọi KT trước

| # | Method + đường dẫn | Nguồn | Quyền | Ghi chú |
|---|---|---|---|---|
| 9 | `POST /api/lop/{id}/vao` (người dạy thêm `?phong=chinh\|{so}`) | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:59` | KT; người dạy thêm DT (`:74`) | Trả `{token, url, phong, nhomSo, vaiTro, ban, lop, trangThai, nguoiDay, lich}`. 423 khi lớp khoá theo lịch (trừ `quan-tri` / chế độ thử) `:68-69`; học sinh: 410 lớp đã kết thúc `:90`, 403 bị mời ra `:103-104`; người dạy chọn nhóm không còn → 404 `:113`. Người dạy vào = mở lại lớp `:76-83` |
| 10 | `GET /api/lop/{id}/lich` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:144` | KT | `LichLop`; gọi được cả khi lớp khoá / đã kết thúc |
| 11 | `GET /api/lop/{id}/chat` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:151` | KT; học sinh bị mời ra → 403 (`:151`) | ≤ 300 tin gần nhất người hỏi được xem |
| 12 | `POST /api/lop/{id}/chat` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:158` | KT; học sinh qua HS (`:161`) | `{noiDung, toi?}`; 410 lớp đã kết thúc `:160`, `:167`; 429 quá 10 tin / 10 s `:166`; 1–1000 ký tự; học sinh: chế độ `tat` → 403 |
| 13 | `POST /api/lop/{id}/trang-thai` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:179` | KT + HS (`:180`) | `{tab?: an\|hien, tay?: bool}` → thuộc tính LiveKit; 429 quá 20 lần / 10 s `:181`; tab cũng vào giám sát AI `:187` |
| 14 | `POST /api/lop/{id}/anh?loai=man-hinh\|cam&yc=&tab=` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:197` | KT + HS (`:198`) | Thân `image/jpeg`; 400 loại sai `:200`; 411 thiếu độ dài `:201`; 413 > 3 MB `:202`; 415 không phải JPEG `:203`; 409 không có lệnh kiểm tra đang chờ `:204`, `:487-492` |
| 15 | `POST /api/lop/{id}/anh-loi` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:216` | KT + HS (`:217`) | `{loai, loi, yc, tab}`; `loi` cắt 300 ký tự `:222` |
| 16 | `POST /api/lop/{id}/da-vao` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:232` | KT; học sinh qua HS (`:235`); người dạy nhánh riêng (`:234`, `:495-524`) | Ghi giờ vào lớp (điểm danh / giờ vào GV); 429 `:237`, `:499`; 409 "Bạn chưa vào phòng" `:244`, `:517` |
| 17 | `GET /api/lop/{id}/hoc-vien` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:255` | KT + ND (`:255`) | `[{danhTinh, hocVienId, hoTen, truong, biMoiRa}]` |
| 18 | `POST /api/lop/{id}/lenh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:268` | KT + ND (`:269`) | `{loai: kiem-tra\|moi-mic, toi: [hv-…]}` → `{yc}`; học sinh phải thuộc lớp `:274`; `kiem-tra` hẹn nhận ảnh trong 2 phút `:22`, `:281` |
| 19 | `POST /api/lop/{id}/tat-mic` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:291` | KT + ND (`:291`) | `{danhTinh, trackSid}` |
| 20 | `POST /api/lop/{id}/tat-mic-ca-lop` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:301` | KT + ND (`:301`) | Tắt mọi mic `hv-` ở mọi phòng → `{soMic}` |
| 21 | `PUT /api/lop/{id}/khoa-mic` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:319` | KT + ND (`:319`) | `{khoa}` → trạng thái lớp |
| 22 | `PUT /api/lop/{id}/che-do-chat` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:329` | KT + ND (`:329`) | `{cheDo: ca-lop\|chi-gv\|tat}` |
| 23 | `POST /api/lop/{id}/ha-tay` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:340` | KT + ND (`:340`) | `{danhTinh}` |
| 24 | `POST /api/lop/{id}/moi-ra` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:349` | KT + ND (`:350`) | `{danhTinh}`; cấm vào lại, báo `moi-ra`, đợi 1 s, gỡ khỏi mọi phòng của lớp `:355-376` |
| 25 | `POST /api/lop/{id}/cho-vao-lai` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:383` | KT + ND (`:383`) | `{danhTinh}` |
| 26 | `POST /api/lop/{id}/nhom` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:393` | KT + ND (`:393`) | `{ds:[{ten, hocVien}], phut}` (mục 8.3) |
| 27 | `DELETE /api/lop/{id}/nhom` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:403` | KT + ND (`:403`) | Gom về phòng chính |
| 28 | `POST /api/lop/{id}/ghi-hinh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:412` | KT + ND (`:413`) | Bắt đầu Egress; 409 đang ghi (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:252`) |
| 29 | `DELETE /api/lop/{id}/ghi-hinh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:422` | KT + ND (`:423`) | Dừng; trong giờ học đánh dấu "GV đã dừng" (không tự ghi lại) `:430-435` |
| 30 | `GET /api/lop/{id}/ghi-hinh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:445` | KT + ND (`:446`) | `{dangGhi, batDauLuc, files:[{ten, coByte, luc, buoiLuc}]}` |
| 31 | `GET /api/lop/{id}/ghi-hinh/{ten}` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:457` | KT + ND (`:457`) | Tải MP4, hỗ trợ Range; tên kiểm bằng `TenFileAnToan` |
| 32 | `GET /api/lop/{id}/anh/{ten}` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:466` | KT + ND (`:466`) | Ảnh kiểm tra JPEG |
| 33 | `POST /api/lop/{id}/ket-thuc` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:473` | KT + ND (`:473`) + DT (`:474`) | → `{diemDanh:{daChot, loi}}` (mục 8.2) |
| 34 | `GET /api/lop/{id}/diem-danh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:11` | KT + ND (`:15`) | Bảng điểm danh buổi hiện tại |
| 35 | `POST /api/lop/{id}/diem-danh/co-phep` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:22` | KT + ND (`:26`) + DT (`:29`) | `{danhTinh, coPhep}`; 409 không có buổi / QLĐT đã có điểm danh do thầy cô ghi (`hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:584`, `:590`) |
| 36 | `POST /api/lop/{id}/diem-danh/dong-bo` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:33` | KT + ND (`:36`) + DT (`:38`) | Gửi lại hàng đợi QLĐT ngay (đợi ≤ 8 s, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:613`) |
| 37 | `GET /api/lop/{id}/bang` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:52` | KT; học sinh qua HS (`:55`) | `{phienBan, hien, hocSinhVe, net}` |
| 38 | `POST /api/lop/{id}/bang/net` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:62` | KT; học sinh qua HS + bảng hiện + cho vẽ + đang ở phòng chính (`:68-75`) | 429 `:76`; 413 bảng đầy (mục 8.4) |
| 39 | `POST /api/lop/{id}/bang/hoan-tac` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:89` | KT; học sinh qua HS (`:94`) | Xoá nét mới nhất của chính mình; 429 `:95` |
| 40 | `DELETE /api/lop/{id}/bang?chi=hoc-sinh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:111` | KT + ND (`:115`) | `chi` rỗng = xoá hết, `hoc-sinh` = chỉ nét học sinh; khác → 400 `:117` |
| 41 | `PUT /api/lop/{id}/bang/che-do` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:131` | KT + ND (`:134`) | `{hien?, hocSinhVe?}` |
| 42 | `POST /api/lop/{id}/trinh-chieu` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:148` | KT + ND (`:152`) | `{danhTinh}`; 400 không thuộc lớp `:154`; 409 học sinh chưa chia sẻ màn hình ở phòng chính `:158`, `:162` |
| 43 | `DELETE /api/lop/{id}/trinh-chieu` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:172` | KT + ND (`:175`) | — |
| 44 | `GET /api/lop/{id}/thu-muc` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:26` | KT + ND (`:29`) | Danh sách buổi: video + ảnh đã lưu |
| 45 | `POST /api/lop/{id}/thu-muc/anh` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:33` | KT + ND (`:36`) | `{ten}` của ảnh kiểm tra → chép vào thư mục lớp; 400/404/507 (`hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:82`, `:100`) |
| 46 | `GET /api/lop/{id}/thu-muc/anh/{ten}` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:43` | KT + ND (`:46`) | JPEG |
| 47 | `DELETE /api/lop/{id}/thu-muc/anh/{ten}` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:50` | KT + ND (`:53`) | 204 / 404 |
| 48 | `GET /api/lop/{id}/thiet-bi` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs:9` | KT; học sinh bị mời ra → 403 (`:12`) | Học sinh: chỉ cài đặt; người dạy: thêm `viPham`, `doiLuc`, `nguoiDoi` (`hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:230-243`) |
| 49 | `PUT /api/lop/{id}/thiet-bi` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs:16` | KT + ND (`:19`) | `{cam?, manHinh?, hanhDong?, choGiay?}` (mục 8.7) |
| 50 | `POST /api/lop/{id}/thiet-bi/bao` | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThietBi.cs:23` | KT + HS (`:26`) | `{thieu:[cam\|man-hinh], hetGio}`; 429 (`hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:298`) |

### 4.3 Nhóm `/api/lop/{id:guid}/ai` (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:10`)

| # | Method + đường dẫn | Nguồn | Quyền | Ghi chú |
|---|---|---|---|---|
| 51 | `GET /api/lop/{id}/ai/cau-hinh` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:15` | KT; học sinh bị mời ra → 403 (`:18`); **không** gọi AI (tắt → `{bat:false}`) | Tham số AI cho trình duyệt (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:103-110`) |
| 52 | `POST /api/lop/{id}/ai/man-hinh` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:23` | AI + KT + HS (`:25-27`) | JSON ≤ 4096 B; 409 lớp không bật giám sát, 415, 413, 429, 400 (mục 9.3) → `{xuLy, canAnh}` |
| 53 | `POST /api/lop/{id}/ai/man-hinh/{maMau}/anh` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:33` | AI + KT + HS (`:35-37`) | JPEG ≤ 1 MB, rộng ≤ 1280, cao ≤ 2048; 404 khi máy chủ không xin ảnh này (mục 9.3) |
| 54 | `POST /api/lop/{id}/ai/cam` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:42` | AI + KT + HS (`:44-46`) | Số đếm camera; 400 / 409 / 429 |
| 55 | `GET /api/lop/{id}/ai` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:53` | KT + ND (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:459`); tắt → `{bat:false}` | `{bat, lop:{giamSat, lamGame, baoChat}, hocVien, canhBao}` (cảnh báo 24 giờ gần nhất, ≤ 200, `:474`) |
| 56 | `PUT /api/lop/{id}/ai/cai-dat` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:56` | AI + KT + ND (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:484`) | `{giamSat?, lamGame?, baoChat?}`; 400 thiếu cả ba `:486-487` |
| 57 | `POST /api/lop/{id}/ai/canh-bao/{canhBaoId}/danh-gia` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:62` | AI + KT + ND (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:535`) | `{dung, nhanDung}`; 400 / 404 `:537-542` |
| 58 | `GET /api/lop/{id}/ai/anh/{ten}` | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:69` | AI + KT + ND (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:554`) | Ảnh bằng chứng; `Cache-Control: private, no-store` (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:73`) |

### 4.4 Ma trận nhanh vai trò × route (theo code)

| Nhóm route | Học sinh | `thay-co` | `quan-tri` | Chưa đăng nhập |
|---|---|---|---|---|
| #1–3 | ✓ | ✓ | ✓ | ✓ |
| #4 | ✓ | ✓ | ✓ | 401 |
| #5–6 | 403 | 403 | ✓ | 401 |
| #7–12, #37, #39, #48, #51 (chung) | ✓ (lớp của mình) | ✓ (lớp của mình) | ✓ (danh sách lớp QLĐT trả cho admin) | 401 / chuyển đăng nhập |
| #13–15, #50, #52–54 (chỉ học sinh) | ✓ | 403 | 403 | 401 |
| #16 (`da-vao`) | ✓ | ✓ (nhánh người dạy) | ✓ | 401 |
| #38 (`bang/net`) | ✓ khi thầy cô cho vẽ | ✓ | ✓ | 401 |
| #17–36, #40–47, #49, #55–58 (chỉ người dạy) | 403 | ✓ (dạy thay: #9, #33, #35, #36 chỉ đúng buổi) | ✓ | 401 |

⚠️ "Admin vào mọi lớp online đang mở" là chú thích ở `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:9` và `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:80`; hoc-online chỉ dùng danh sách QLĐT trả về, nên phạm vi thật do QLĐT quyết.

### 4.5 Trang tĩnh (không phải route Map)

| Trang | Dùng bởi | Ghi chú |
|---|---|---|
| `/dang-nhap.html` | mọi người | không cần đăng nhập (`hoc-online/src/CodeDream.HocOnline/Program.cs:155`) |
| `/` → `index.html` | ĐN | "Lớp của tôi"; quản trị bật/tắt chế độ thử ở đây (`hoc-online/README.md:67`) |
| `/hoc-vien.html?lop=`, `/giao-vien.html?lop=`, `/thu-muc.html?lop=` | ĐN | Chưa đăng nhập → chuyển đăng nhập (`hoc-online/src/CodeDream.HocOnline/Program.cs:171-175`) |
| `/lib/**` | công khai | livekit-client 2.23.0 (trong git), MediaPipe / onnxruntime-web / mô hình (gitignore, tải bằng script) — `.gitignore:78-80` |
| `/nhan-dien/**` | không bắt đăng nhập (không phải .html) | Worker AI, `cau-hinh.json` (danh sách nhãn, câu mô tả, từ khoá) |

## 5. Tích hợp QLĐT (hoc-online gọi ra)

| Mã thiết kế | Method + đường dẫn QLĐT (gốc `Qldt:DiaChiApi`, mặc định `http://localhost:8080/api/v1`) | Xác thực | Dùng ở | Nguồn |
|---|---|---|---|---|
| — | `POST /auth/login {tai_khoan, mat_khau}` | không (công khai) | Đăng nhập | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| — | `GET /tich-hop/hoc-code/hoc-sinh/{userId}` | header `X-Tich-Hop-Key` | Hồ sơ học viên + lớp đang học | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:113-119` |
| — | `GET /tich-hop/hoc-code/nguoi-day/{userId}/lop` | `X-Tich-Hop-Key` | Lớp người dạy phụ trách kèm học viên (`id, ho_ten, user_id, truong`) | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:121-127`, `:24` |
| A1 | `GET /tich-hop/hoc-code/lop/{lopId}/buoi?tu=&den=` | `X-Tich-Hop-Key` | Lịch buổi (từ hôm qua tới +`XemTruocNgay`) | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:129-133`, `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:145` |
| A2 | `GET /tich-hop/hoc-code/buoi/{buoiId}/diem-danh` | `X-Tich-Hop-Key` | Điểm danh buổi trong QLĐT (giữ 20 s) | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:135-136`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:460` |
| A3 | `POST /tich-hop/hoc-code/buoi/{buoiId}/diem-danh-online {items:[{hoc_vien_id, trang_thai, gio_vao}], ket_thuc}` | `X-Tich-Hop-Key` | Ghi điểm danh (`co_mat`, `tre`, `co_phep`, `bo_co_phep`) và chốt | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:57-58`, `:138-139`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:215`, `:686` |
| A6 | `POST /tich-hop/hoc-code/buoi/{buoiId}/gv-vao-lop {items:[{nguoi_dung_id, gio_vao}]}` | `X-Tich-Hop-Key` | Giờ vào lớp của người dạy (QLĐT tính phút muộn / khoản trừ lương), ≤ 50 dòng / yêu cầu | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:63-69`, `:141-142`, `hoc-online/src/CodeDream.HocOnline/Lop/VaoLopGv.cs:35` |

- JSON snake_case, đọc trường `data` nếu có (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:98`, `:224`). Timeout 15 s, làm mới kết nối mỗi 5 phút (`hoc-online/src/CodeDream.HocOnline/Program.cs:27-29`).
- Lỗi QLĐT: 401/404/409/400/429 giữ mã, còn lại 503; 401 của nhóm tích hợp đổi thành 503 (sai khoá) (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:215-222`). Thiếu khoá tích hợp → 503 (`:198-199`).
- `Qldt` đọc lại cấu hình mỗi lần gọi (sửa `bi-mat.json` không cần khởi động lại) (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:104-105`, `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:43`).
- Hàng đợi điểm danh: thử lại sau 5 s / 15 s / 60 s / 120 s; quá 48 giờ thì thôi, ghi "Hết hạn ghi sang QLĐT" (`hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:216-217`, `:288-293`).
- Link học online `{HOC_ONLINE_URL}/lop/{lopId}` do **QLĐT** điền (không có mã trong hoc-online) (`hoc-online/README.md:8-9`, `:119`, `:126-130`).
- Web tuyển sinh: **không thấy** bất kỳ lời gọi hay route nào liên quan trong `hoc-online/`.

## 6. Trạng thái lớp trong bộ nhớ

| Thành phần | Nội dung | Nguồn |
|---|---|---|
| `LopDangHoc` | khoá mic, chế độ chat, egress, nhóm, danh sách bị mời ra, phòng của từng học sinh, người dạy đã vào, buổi hiện tại, bảng trắng, trình chiếu, AI, thiết bị, ảnh kiểm tra đang chờ | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:42-176` |
| Mất khi khởi động lại | Toàn bộ `LopDangHoc` (trừ phần lưu đĩa: file buổi, bảng, chat, cài đặt AI/thiết bị) | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:39-41` |
| `TrangThaiLopDto` (ghi vào metadata mọi phòng của lớp) | `khoaMic, cheDoChat, ghiHinh, nhom, ghiTuDong, buoi, sapKetThuc, bang, trinhChieu, ai, thietBi` | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:34-36`, `:127-130` |
| Dấu "đã kết thúc" | Học sinh 410 tới khi người dạy mở lại; không có buổi: 6 giờ (không quá lúc mở buổi tới); có buổi: tới D của buổi (tự kết thúc: +2 phút) | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:182`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:30`, `:108-141` |
| Khôi phục sau khởi động lại | Buổi đang diễn ra có file, chưa kết thúc, phòng chính còn trên LiveKit → dựng lại trạng thái; nhận lại egress đang chạy | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:87-102`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:287-321` |

## 7. LiveKit

### 7.1 Tên phòng, metadata

| Mục | Giá trị | Nguồn |
|---|---|---|
| Phòng chính | `lop-{lopId:N}` | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:10` |
| Phòng nhóm | `lop-{lopId:N}-n{so}` | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:11` |
| Tạo phòng | Chỉ máy chủ web tạo (`CreateRoom`, `empty_timeout = 600`, `departure_timeout = 120`); LiveKit `room.auto_create: false` | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:56-60`, `hoc-online/livekit/livekit.yaml:18-19`, `hoc-online/livekit/vps/livekit.yaml:13-14` |
| Hai thương hiệu | Dùng chung một LiveKit (tên phòng là Guid lớp) | `hoc-online/docs/thiet-ke.md:319` |

### 7.2 Mã truy cập (JWT HS256 ký bằng `LiveKit:ApiSecret`)

| Mã | Quyền | Hạn | Nguồn |
|---|---|---|---|
| Học sinh vào phòng | `roomJoin`, `canPublish` chỉ nguồn `camera`, `microphone`, `screen_share`; `canSubscribe`; **không** `canPublishData`, **không** `canUpdateOwnMetadata` | tối đa 10 phút (`HanMaHocSinh`) | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:33-38`, `:50` |
| Người dạy vào phòng | `roomJoin`, phát mọi nguồn, nhận, gửi dữ liệu, sửa thông tin của mình; không `roomAdmin` | 6 giờ (`HanMa`) | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:41`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:20`, `:121-122` |
| Máy chủ quản trị phòng | `roomAdmin`, `roomCreate`, `roomList` cho đúng 1 phòng (hoặc rỗng khi liệt kê) | 5 phút | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:81-83` |
| Máy chủ ghi hình | `roomRecord` | 5 phút | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:86-88` |
| Chung | `nbf` lùi 1 giờ (bù lệch đồng hồ Docker); metadata mã vào phòng `{vaiTro}`; tên hiển thị = họ tên QLĐT | — | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:66-76`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:125` |
| URL trình duyệt | `LiveKit:UrlTrinhDuyet`; trống → `ws(s)://{host đang mở web}:7880` | — | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:26-27` |

### 7.3 Ai xem được track của học sinh

Do **trình duyệt học sinh** tự đặt `setTrackSubscriptionPermissions` (không phải máy chủ): người dạy (`gv-`) mọi track; học sinh khác chỉ mic (phòng chính) hoặc mic + cam (phòng nhóm); người khác (egress) chỉ mic; học sinh đang được trình chiếu mở thêm track màn hình cho mọi người kể cả egress (`hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-367`).

### 7.4 Lệnh RoomService / Egress máy chủ dùng

| Lệnh | Dùng cho | Nguồn |
|---|---|---|
| `CreateRoom`, `UpdateRoomMetadata` | Tạo phòng, phát trạng thái lớp | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:56-64` |
| `SendData` (RELIABLE, lọc `destination_identities`) | Gửi tin xuống trình duyệt (mục 7.6) | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:70-78` |
| `UpdateParticipant` (attributes) | `tab`, `tay` | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:81-82` |
| `GetParticipant`, `MutePublishedTrack` | Tắt mic | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:88-92` |
| `RemoveParticipant` | Mời ra / cho ra vì thiết bị | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:98-105` |
| `DeleteRoom`, `ListParticipants`, `ListRooms` | Kết thúc lớp, quét phòng | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:107-159` |
| `StartRoomCompositeEgress` (layout `speaker`, MP4) | Ghi hình phòng chính | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:168-178` |
| `StopEgress`, `ListEgress` | Dừng / đối chiếu (mỗi 15 s) / nhận lại ghi hình | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:181-214`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:360` |

### 7.5 Triển khai LiveKit (`hoc-online/livekit/`)

| File | Nội dung | Nguồn |
|---|---|---|
| `compose.yaml` (tại chỗ) | redis 7.4 (không lưu đĩa, không mở cổng), `livekit/livekit-server:v1.13.11`, `livekit/egress:v1.14.1` (cap `SYS_ADMIN`, shm 1 GB); cổng 7880 chỉ `127.0.0.1` (đổi bằng `LIVEKIT_BIND`), 7881/tcp và 7882/udp mở mọi địa chỉ; khoá lấy từ `.env` (`LIVEKIT_API_KEY`, `LIVEKIT_API_SECRET`); file ghi `./ghi-hinh:/out` | `hoc-online/livekit/compose.yaml:12-51` |
| `compose.vps.yaml` (đang dùng theo README) | Máy trung tâm chỉ chạy đường hầm SSH (alpine + openssh, `StrictHostKeyChecking=accept-new`) chuyển 7880 và 6379 của VPS về + egress; biến `LIVEKIT_VPS`, `LIVEKIT_VPS_KHOA_SSH` | `hoc-online/livekit/compose.vps.yaml:1-59` |
| `vps/compose.yaml`, `vps/livekit.yaml` | Trên VPS: redis + LiveKit mạng host; 7880/6379 chỉ nghe 127.0.0.1; media 7881/7882 ra Internet | `hoc-online/livekit/vps/compose.yaml:1-22`, `hoc-online/livekit/vps/livekit.yaml:1-16` |
| `livekit.yaml`, `egress.yaml`, `egress.vps.yaml` | Cổng, redis, `advertise_internal_ip`, `ws_url` | `hoc-online/livekit/livekit.yaml:1-21`, `hoc-online/livekit/egress.yaml:1-8`, `hoc-online/livekit/egress.vps.yaml:1-8` |
| Hạ tầng thật | VPS Oracle Cloud Always Free (Singapore); Cloudflare Tunnel `online.hoccode.uk → :3300`, `livekit.hoccode.uk → :7880`; media đi thẳng tới IP VPS | `hoc-online/README.md:152-171` (tài liệu, không phải code) |

### 7.6 Tin máy chủ gửi xuống (`SendData` topic)

| Topic | Tới | Nguồn |
|---|---|---|
| `kiem-tra`, `moi-mic` | học sinh được chọn | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:287` |
| `anh` | người dạy | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:211`, `:220` |
| `chat` | theo phạm vi tin | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:172`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:691` |
| `moi-ra` | học sinh bị mời ra | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:375` |
| `chuyen-phong` | học sinh ở sai phòng | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:144` |
| `ket-thuc` (`{tuDong:true}` khi tự kết thúc) | mọi người | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:397-398` |
| `sap-ket-thuc` | mọi người | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:327` |
| `diem-danh` | người dạy | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:720` |
| `bang` | mọi người | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:46` |
| `ai`, `ai-canh-bao`, `ai-cai-dat` | người dạy | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:718`, `:581`, `:509` |
| `thiet-bi` | người dạy | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:494` |

## 8. Chức năng lớp

### 8.1 Chat lớp

| Mục | Giá trị | Nguồn |
|---|---|---|
| Phạm vi tin | `ca-lop`, `rieng`, `nguoi-day` (chỉ người dạy; chỉ máy chủ tạo: Trợ lý AI, Nhắc thiết bị) | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:27-34` |
| Chế độ chat (người dạy đặt) | `ca-lop` (mặc định), `chi-gv` (tin học sinh thành riêng gửi người dạy), `tat` (học sinh 403) | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:16-18`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:47-55` |
| Người dạy nhắn riêng | `toi = hv-…` phải thuộc lớp | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:56-64` |
| Ai xem tin nào | `nguoi-day` → chỉ người dạy; `ca-lop` → mọi người; `rieng` → người gửi, người nhận, mọi người dạy | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:73-75` |
| Độ dài | 1–1000 ký tự | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:35`, `:41-42` |
| Tần suất | 10 tin / 10 s / người | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:560-565` |
| Lưu | Bộ nhớ (≤ 2000 tin / lớp) + ghi thêm `du-lieu/chat/{lopId}/{yyyy-MM-dd}.jsonl` (ngày giờ VN) | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:100`, `:110-111`, `:158-179` |
| Trả lịch sử | ≤ 300 tin gần nhất người hỏi được xem | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:101`, `:299-310` |
| **Xoá khi nào** | (1) Kết thúc lớp (bấm hoặc tự kết thúc) → xoá cả thư mục chat của lớp + bộ nhớ; (2) tin tới sau khi lớp đã kết thúc → bỏ (410); (3) lớp không đang mở và tin cuối cũ hơn 6 giờ → xoá khi đọc và trong lần dọn mỗi giờ; (4) tin `nguoi-day` (Trợ lý AI: họ tên học sinh + lý do) xoá sau `GiuBangChungNgay` (7 ngày) | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:430-432`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:182-193`, `:157-160`, `:103`, `:132-150`, `:199-228`, `:247-288`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:744-752` |
| Trường dữ liệu cá nhân | `tu {danhTinh, ten, vaiTro}`, `noiDung`, `toi {danhTinh, ten}`, `canhBao[{danhTinh, hoTen, loai, lyDo}]` | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:9-20` |

### 8.2 Đồng hồ lớp (`DongHoLop`) và lịch

| Mục | Giá trị | Nguồn |
|---|---|---|
| Mốc buổi | S = giờ bắt đầu, E = kết thúc (thiếu: S + thời lượng, thiếu thời lượng: 90 phút), M = S − `MoTruocPhut` (15), D = E + `TuKetThucSauPhut` (30), cảnh báo = D − `CanhBaoTruocPhut` (5); giờ VN +07:00 cố định | `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:23-33`, `:71-77`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:43` |
| Trạng thái mở cửa | `mo`, `chua-mo`, `het-buoi`, `khong-co-buoi`, `tat`; khoá = không phải `mo`/`tat` → `/vao` 423 (trừ `quan-tri`, chế độ thử) | `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:53-66`, `:91-117`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:94` |
| Bộ đệm lịch | `GiuLichGiay` (60 s); QLĐT lỗi dùng bản cũ ≤ 6 giờ | `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:131-150` |
| Mỗi chu kỳ (`ChuKyGiay` 15 s) | Khôi phục lớp; với mỗi lớp: cập nhật buổi, quét phòng (điểm danh, giờ vào GV, trình chiếu, thiết bị), tự ghi, báo sắp kết thúc; với mỗi file buổi: tự kết thúc + chốt, gửi hàng đợi QLĐT | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:61-78` |
| Tự ghi hình | Có buổi, S ≤ t < D, chưa kết thúc, có người dạy ở phòng chính, chưa ghi, GV chưa tự dừng, < 3 lần tự ghi, cách lần lỗi ≥ 60 s | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:8-18` |
| Trình chiếu tự bỏ | 2 lần quét liền không thấy học sinh chia sẻ màn hình ở phòng chính | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:201-207` |
| Tự kết thúc | t ≥ D: kết thúc lớp, chốt điểm danh; chỉ tự chốt khi buổi có người dạy có mặt từ S (không thì ghi lỗi chốt) | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:345-404` |
| Kết thúc lớp (bấm / tự) | Ghi `ketThucLuc` file buổi → dừng ghi, báo `ket-thuc`, đợi 1,5 s, xoá mọi phòng → xoá bảng trắng → xoá chat → chốt điểm danh (nếu t ≥ S) | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:410-441`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:367-407` |
| Chế độ thử | Công tắc chung (chỉ `quan-tri`), lưu `du-lieu/che-do-thu.json`; bật thì ai cũng vào lớp của mình ngoài giờ; ngoài buổi thật không điểm danh / không tự ghi / không tự kết thúc | `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:11-16`, `:47-70`, `:94-100` |

### 8.3 Chia nhóm

| Mục | Giá trị | Nguồn |
|---|---|---|
| Số nhóm | 2–20 | `hoc-online/src/CodeDream.HocOnline/Lop/ChiaNhomHopLe.cs:9`, `:14` |
| Thời gian | 0/trống = không giới hạn, 1–300 phút | `hoc-online/src/CodeDream.HocOnline/Lop/ChiaNhomHopLe.cs:15`, `:33` |
| Tên nhóm | ≤ 40 ký tự, trống = "Nhóm n" | `hoc-online/src/CodeDream.HocOnline/Lop/ChiaNhomHopLe.cs:21-23` |
| Ràng buộc | Học sinh thuộc lớp, mỗi em một nhóm; em không có trong `ds` ở lại phòng chính | `hoc-online/src/CodeDream.HocOnline/Lop/ChiaNhomHopLe.cs:27-28` |
| Hành vi | Tạo phòng nhóm trước, đổi trạng thái, bỏ trình chiếu, gửi `chuyen-phong`; hết giờ tự gom; xoá phòng nhóm cũ sau 30 s | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:90`, `:159-239` |
| Học sinh ở phòng nhóm | Thấy cam các bạn cùng nhóm (đặt ở trình duyệt); không vẽ bảng trắng được | `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:365`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:73-74` |

### 8.4 Bảng trắng

| Mục | Giá trị | Nguồn |
|---|---|---|
| Giới hạn | `NetToiDa` 3000, `DiemToiDa` 200 000, `DiemMotNetToiDa` 5000, `DiemMotLanGuiToiDa` 300, 8 màu | `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:11-19`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:52-58` |
| Nét | Loại `but`/`tay`/`chu`; cỡ 1–80 (học sinh ≤ 20, chỉ `but`); chữ 1–200 ký tự; toạ độ chuẩn hoá [0,1] | `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:30-31`, `:38`, `:43-65` |
| Tần suất | 8 lần / s / người; 40 lần / s / lớp (chỉ tính học sinh) | `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:191-192`, `:214-215` |
| Lưu | `du-lieu/bang/{lopId:N}.json`, gộp ghi 3 s; kết thúc lớp → xoá nội dung (file vẫn còn, rỗng) | `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:181`, `:187`, `:197`, `:248-253` |
| Dữ liệu cá nhân | Mỗi nét có `Tu` = danh tính người vẽ | `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:23` |

### 8.5 Điểm danh, giờ vào lớp người dạy

| Mục | Giá trị | Nguồn |
|---|---|---|
| File buổi | `du-lieu/buoi/{lopId:N}/{buoiId:N}.json`: mốc giờ, theo học viên (`vaoLuc`, `coPhepGv`, trạng thái gửi QLĐT, lỗi), chốt, ghi hình, `gvCoMatLuc`, `gvVao` theo userId | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:11-68` |
| Giữ file buổi | Nạp file có `tuDongLuc` trong 48 giờ; **xoá file sửa đổi lần cuối > 30 ngày, chỉ lúc khởi động** | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:92-93`, `:111-130` |
| Trạng thái gửi | `co_mat`, `tre`, `co_phep`, `bo_co_phep`, `vang` | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:215` |
| Ghi giờ vào | Lần đầu máy chủ thấy em ở phòng (quét LiveKit hoặc `/da-vao`), giữ sớm nhất | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:228-229`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:249` |
| Giờ vào GV | Từ M, mọi `gv-…` ở bất kỳ phòng nào của lớp; báo "vào muộn" chỉ cho người dạy của buổi | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:231-235`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:522-525` |

### 8.6 Ghi hình, ảnh kiểm tra, thư mục lớp

| Mục | Giá trị | Nguồn |
|---|---|---|
| Ghi hình | Chỉ phòng chính, RoomComposite `speaker`, MP4, file `{ThuMucEgress}/{ThuongHieu}/{lopId:N}/[buoi-{yyyyMMdd-HHmm}_]{yyyyMMdd-HHmmss-fff}.mp4` (giờ VN) | `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:18-27`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:168-178` |
| Giữ file ghi hình | **Không thấy code xoá / giới hạn dung lượng** | `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:12-53` |
| Ai xem/tải | Người dạy của lớp (#30, #31) | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:445-464` |
| Ảnh kiểm tra (người dạy bấm 📸) | Trình duyệt học sinh **tự chụp** màn hình + cam khi nhận `kiem-tra` rồi gửi `POST /anh`; lưu `du-lieu/anh/{lopId:N}/{danhTinh}-{loai}-{thời điểm}.jpg`; ≤ 3 MB/ảnh; mỗi lớp ≤ 500 MB, quá thì xoá cũ nhất; **không có hạn theo thời gian** | `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:414`, `:862`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:9-53` |
| Thư mục lớp | `du-lieu/thu-muc-lop/{lopId:N}/{buoi-…\|ngoai-gio-…}/{ten}.jpg + .json` (`danhTinh, hocVienId, hoTen, loai, chupLuc, luuLuc, luuBoi`); tối đa 2 GB/lớp (507); biên gán buổi ±30 phút; xoá tay qua #47; **không có hạn theo thời gian** | `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:10-12`, `:30-38`, `:100`, `:120-136` |

### 8.7 Bắt buộc camera / chia sẻ màn hình (chưa commit)

| Mục | Giá trị | Nguồn |
|---|---|---|
| Cài đặt lớp | `{cam, manHinh, hanhDong: canh-bao\|moi-ra, choGiay}`; mặc định bắt cả hai, chỉ cảnh báo, 60 s; `choGiay` 10–600; lưu `du-lieu/thiet-bi-lop/{lopId:N}.json` kèm `doiLuc`, `nguoiDoi` (họ tên) | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:30-54`, `:115-131`, `:155`, `hoc-online/src/CodeDream.HocOnline/Program.cs:46` |
| Máy chủ kiểm | Mỗi lần quét phòng xem track LiveKit (không tin trình duyệt); chờ 20 s sau khi vào (10 s nếu vừa bị cho ra); tự gỡ khi quá `choGiay` + 15 s | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:87-122`, `:330`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:211-215` |
| Báo người dạy | Tin `thiet-bi` + tin chat phạm vi `nguoi-day` (tối đa 1 tin "bắt đầu tắt" / 2 phút / học sinh) | `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:96`, `:447`, `:461-463` |

## 9. Giám sát AI

### 9.1 Kiến trúc

- **Mọi mô hình chạy trong trình duyệt học sinh**; máy chủ chỉ kiểm hợp lệ, hợp nhất nhãn + số, lưu cảnh báo (`hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:16-22`).
- Màn hình: Worker `/nhan-dien/worker-man-hinh.mjs` (MobileCLIP-S0 + PP-OCR qua onnxruntime-web 1.31.1); camera: Worker `/nhan-dien/worker-cam.js` (MediaPipe tasks-vision 1.2.2) (`hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:4-14`).
- Cả hai Worker chặn mọi `fetch` khác gốc (chặn thống kê MediaPipe gửi `odml.pa.googleapis.com`), máy chủ thêm CSP `connect-src 'self' blob: data:` (`hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/worker-man-hinh.mjs:19-31`, `hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/worker-cam.js:29-42`, `hoc-online/src/CodeDream.HocOnline/NhanDien/PhucVuNenSan.cs:82-94`).
- Bật/tắt: toàn cục `NhanDien:Bat`; theo lớp `du-lieu/nhan-dien/lop/{lopId:N}.json`. **Lớp chưa có file → BẬT giám sát** (v7); file trước v7 → bỏ `giamSat`, dùng mặc định bật; file đọc lỗi → tạm tắt (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:11-23`, `:63-79`).
- Nhãn màn hình: `code, hoc-code, tai-lieu, game, video, mang-xa-hoi, khac` (+ `hoc` cho người dạy sửa); nhóm chơi `game, video, mang-xa-hoi` (lớp làm game bỏ `game`) (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:61-94`).
- Loại cảnh báo: `man-hinh-choi, khong-thay-mat, nhin-ngoai, nham-mat, dien-thoai, tab-an` (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:104-112`); chặn lặp mỗi (học sinh, loại) trong `ChanLapPhut` (5) (`hoc-online/src/CodeDream.HocOnline/NhanDien/HopNhatAi.cs:347-350`).

### 9.2 Dữ liệu rời máy học sinh

| Dữ liệu | Khi nào | Nội dung | Đi đâu | Nguồn |
|---|---|---|---|---|
| Video cam, màn hình, mic | Suốt buổi (học sinh phải phát theo cài đặt thiết bị) | Luồng WebRTC | LiveKit (VPS theo README) → người dạy; mic tới cả lớp; egress ghi mic + màn hình học sinh được trình chiếu | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:37-38`, `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-367` |
| Mẫu màn hình (AI) | Mỗi `ChuKyManHinhGiay` (10 s) hoặc `ChuKyNheGiay` (30 s) | JSON ≤ 4096 B: `maMau, tab, bac, lyDo, chuKyGiay, nhan, doTinCay, luat, xacSuat, tuKhoa (≤ 5 từ, phải thuộc danh sách cau-hinh.json), coOcr, doTre, moHinh`; **không ảnh, không chữ OCR thô** | máy chủ hoc-online | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:169-294`, `hoc-online/src/CodeDream.HocOnline/NhanDien/TuKhoaAi.cs:3-9` |
| Ảnh bằng chứng | Chỉ khi máy chủ trả `canAnh: true` (đã tạo cảnh báo), gửi một lần trong `HanAnhGiay` (30 s) | JPEG đúng khung của mẫu, ≤ 1 MB, ≤ 1280 × 2048 | máy chủ | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:346-400`, `:614-641`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:48-55` |
| Tín hiệu cam | Mỗi `ChuKyCamGiay` (12 s), cách nhau ≥ 3 s | Số đếm: `tu, den, soMau, coMat, nhieuMat, nhinNgoai, nhamMat, soMauMat, soMauDienThoai, dienThoai, msTrungVi, tat, bac, thieu`; **không hình** | máy chủ | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:455-471`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:403-443` |
| Tab ẩn/hiện, giơ tay | Khi đổi | `{tab, tay}` | máy chủ → thuộc tính LiveKit | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:179-195` |
| Ảnh kiểm tra | Khi người dạy bấm | JPEG màn hình + cam, ≤ 3 MB | máy chủ | mục 8.6 |

### 9.3 Kiểm hợp lệ, giới hạn API AI

| Kiểm | Giá trị | Nguồn |
|---|---|---|
| Mẫu màn hình | 409 lớp không giám sát; 415 không phải JSON; 413 > 4096 B; 429 nếu cách mẫu trước < 0,5 × `ChuKyManHinhGiay`; 400 trường lạ / nhãn lạ / tổng `xacSuat` ngoài [0,97; 1,03] / từ khoá ngoài danh sách / `moHinh` > 64 ký tự; trả `{xuLy: da-nhan\|bo-qua, canAnh}` (không trả nhãn cho học sinh) | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:116-164`, `:178-294`, `:13-14` |
| Ảnh bằng chứng | 400 mã mẫu không phải 16 hex; 409; 411; 413 > 1 MB / rộng > 1280 / cao > 2048; 415; 404 không đang chờ / của người khác / quá hạn | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:350-376` |
| Cam | Cửa sổ 0–60 s, `soMau` 0–60, 429 nếu < min(3 s, 0,5 × `ChuKyCamGiay`) | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:403-443`, `hoc-online/src/CodeDream.HocOnline/NhanDien/HopNhatAi.cs:110` |
| Gửi người dạy | Tin `ai` gộp 1 tin / 2 s / lớp, 10 dòng / tin; dòng thời gian 30 phút; tối đa 500 đoạn | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:30-32`, `:708-718`, `hoc-online/src/CodeDream.HocOnline/NhanDien/HopNhatAi.cs:108` |
| Cảnh báo vào chat | Gom sau `ChatGomGiay` (10 s), ≤ `ChatToiDaMoiPhut` (4) tin / lớp / phút, ≤ 20 tên liệt kê, ≤ 200 cảnh báo / tin | `hoc-online/src/CodeDream.HocOnline/NhanDien/BaoChatAi.cs:17-19`, `:38-51` |

### 9.4 Lưu trữ AI, ai xem, bao lâu

| Kho | Đường dẫn | Trường dữ liệu cá nhân | Giữ bao lâu | Ai xem | Nguồn |
|---|---|---|---|---|---|
| Cài đặt lớp | `du-lieu/nhan-dien/lop/{lopId:N}.json` | `nguoiDoi` (họ tên người dạy) | không xoá | (máy chủ) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:17`, `:52`, `:84-99` |
| Cảnh báo | `du-lieu/nhan-dien/canh-bao/{lopId:N}/{yyyy-MM-dd}.jsonl` | `danhTinh`, `hoTen` học sinh, `loai`, `lyDo`, `nhan`, `tuKhoa`, `danhGia.boi` (người dạy) | Xoá file có ngày + 1 ≤ now − 7 ngày (`GiuBangChungNgay`), dọn lúc khởi động + mỗi giờ | Người dạy (#55, tin `ai-canh-bao`) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:33-35`, `:114-135`, `:296-320`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:177-179` |
| Ảnh bằng chứng | `du-lieu/nhan-dien/bang-chung/{lopId:N}/{id}.jpg` | Ảnh màn hình học sinh | 7 ngày; mỗi lớp ≤ 300 MB (`BangChungToiDaMb`), quá thì xoá cũ nhất | Người dạy (#58) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:35`, `:142-175`, `:296-345` |
| Mẫu có nhãn | `du-lieu/nhan-dien/nhan/{nhan}/{lopId:N}-{id}.jpg` + `nhan/manifest.jsonl` | Ảnh màn hình học sinh; manifest có `lopId`, `danhTinh` học sinh (`hv-{hocVienId}`), `boi` (danh tính người dạy) — không có họ tên | **Không tự xoá** (chép khi người dạy bấm Đúng/Sai) | (dữ liệu huấn luyện; không có API đọc) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:25-27`, `:36-37`, `:234-291`, `:295` |
| Trạng thái AI từng học sinh | bộ nhớ (`LopDangHoc.GiamSatAi`) | dòng thời gian, ảnh gần nhất | mất khi kết thúc lớp / tắt giám sát | Người dạy | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:106-107` |
| Tin chat Trợ lý AI | `du-lieu/chat/...` | họ tên học sinh + lý do | 7 ngày hoặc khi kết thúc lớp (sớm hơn) | Người dạy | mục 8.1 |

## 10. Kho dữ liệu tổng hợp và trường dữ liệu cá nhân

| Kho | Đường dẫn (dưới `ThuMucDuLieu`) | Dữ liệu cá nhân | Giữ / xoá | Nguồn |
|---|---|---|---|---|
| Khoá cookie | `khoa-cookie/` | — (khoá ký) | không xoá | `hoc-online/src/CodeDream.HocOnline/Program.cs:92` |
| Cookie (trình duyệt) | — | userId, họ tên, vai trò, hocVienId | 12 giờ / 30 ngày | mục 3.3 |
| Chat | `chat/{lopId}/{ngày}.jsonl` | danh tính, họ tên, nội dung | mục 8.1 | `hoc-online/src/CodeDream.HocOnline/Program.cs:67` |
| Ảnh kiểm tra | `anh/{lopId:N}/` | ảnh màn hình + mặt học sinh | ≤ 500 MB/lớp, không hạn thời gian | `hoc-online/src/CodeDream.HocOnline/Program.cs:62` |
| Thư mục lớp | `thu-muc-lop/{lopId:N}/` | ảnh + họ tên, hocVienId, người lưu | ≤ 2 GB/lớp, xoá tay | `hoc-online/src/CodeDream.HocOnline/Program.cs:72` |
| File buổi | `buoi/{lopId:N}/{buoiId:N}.json` | hocVienId, giờ vào, có phép; userId người dạy, giờ vào | > 30 ngày xoá lúc khởi động | `hoc-online/src/CodeDream.HocOnline/Program.cs:81` |
| Bảng trắng | `bang/{lopId:N}.json` | danh tính người vẽ, chữ | xoá nội dung khi kết thúc lớp | `hoc-online/src/CodeDream.HocOnline/Program.cs:83` |
| Chế độ thử | `che-do-thu.json` | họ tên quản trị | không xoá | `hoc-online/src/CodeDream.HocOnline/Program.cs:79` |
| Cài đặt thiết bị | `thiet-bi-lop/{lopId:N}.json` | họ tên người dạy đổi | không xoá | `hoc-online/src/CodeDream.HocOnline/Program.cs:46` |
| Giám sát AI | `nhan-dien/` | mục 9.4 | mục 9.4 | `hoc-online/src/CodeDream.HocOnline/Program.cs:36` |
| Ghi hình | `GhiHinh:ThuMuc` = `hoc-online/livekit/ghi-hinh/{ThuongHieu}/{lopId:N}/*.mp4` | hình người dạy, tiếng cả lớp, màn hình học sinh được trình chiếu | **không xoá** | `hoc-online/src/CodeDream.HocOnline/CauHinh/CauHinhChung.cs:7-9`, `hoc-online/src/CodeDream.HocOnline/Program.cs:70` |
| Log ứng dụng | console/ILogger | danh tính (`hv-…`, `gv-…`), lopId, loại cảnh báo, họ tên người đổi chế độ thử | theo cấu hình host | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:579`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:68` |
| Bộ nhớ đệm | `QldtClient` (hồ sơ, lớp + học viên, 120 s), lịch (60 s), trạng thái lớp | họ tên, trường, userId | đến khi hết hạn / khởi động lại | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:101-102` |
| gitignore | `hoc-online/src/CodeDream.HocOnline/du-lieu/`, `bi-mat*.json`, thư viện AI trong `wwwroot/lib` | — | — | `.gitignore:60-62`, `:78-80` |

## 11. Cấu hình (tên khoá; không chép bí mật)

| Khoá | Mặc định | Ý nghĩa | Nguồn |
|---|---|---|---|
| `Urls` | `http://0.0.0.0:3300` (DeepCode 4300) | Cổng web | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10` |
| `ThuongHieu` | `CodeDream` | Thương hiệu | `hoc-online/src/CodeDream.HocOnline/appsettings.json:13` |
| `ThuMucDuLieu` | `du-lieu` (DeepCode `du-lieu/DeepCode`) | Thư mục dữ liệu | `hoc-online/src/CodeDream.HocOnline/appsettings.json:96` |
| `Qldt:DiaChiApi` | `http://localhost:8080/api/v1` (DeepCode `:4080`) | API QLĐT | `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-18`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:10` |
| `Qldt:KhoaTichHop` (bí mật) | trống | Header `X-Tich-Hop-Key`, giống `TICH_HOP_HOC_CODE_KEY` của QLĐT; để trong `bi-mat.json` | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:12`, `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:14-22` |
| `Qldt:GiuBoNhoGiay` | 120 | Bộ đệm hồ sơ / lớp | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14` |
| `LiveKit:UrlMayChu` | `http://localhost:7880` | Máy chủ gọi LiveKit | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:10` |
| `LiveKit:UrlTrinhDuyet` | trống | URL trình duyệt kết nối | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:11` |
| `LiveKit:ApiKey`, `LiveKit:ApiSecret` (bí mật) | `devkey` / `secret` (khoá thử, chỉ chạy ở Development) | Ký JWT | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:12-13`, `hoc-online/src/CodeDream.HocOnline/Program.cs:112-123` |
| `GhiHinh:ThuMuc`, `GhiHinh:ThuMucEgress` | `../../livekit/ghi-hinh/CodeDream`, `/out` | Thư mục file ghi hình | `hoc-online/src/CodeDream.HocOnline/CauHinh/CauHinhChung.cs:7-9` |
| `LichHoc:Bat, MoTruocPhut, TuKetThucSauPhut, CanhBaoTruocPhut, NguongMuonPhut, ChuKyGiay, GiuLichGiay, XemTruocNgay, CheDoThu` | true, 15, 30, 5, 0, 15, 60, 14, false | Lịch học | `hoc-online/src/CodeDream.HocOnline/appsettings.json:38-49`, `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:8-20` |
| `BangTrang:NetToiDa, DiemToiDa, DiemMotNetToiDa, DiemMotLanGuiToiDa, Mau` | 3000, 200000, 5000, 300, 8 màu | Bảng trắng | `hoc-online/src/CodeDream.HocOnline/appsettings.json:52-58` |
| `NhanDien:Bat, ChuKyManHinhGiay, ChuKyNheGiay, RongAnh, ChatLuongAnh, MauCamGiay, ChuKyCamGiay, NguongYawDo, NguongCuiDo, NguongNgangDo, CamMocChuanGiay, HeSoMayYeu, NguongChoi, NguongChoiLienTiep, VangMatGiay, NhinNgoaiGiay, NhamMatGiay, DienThoaiSoLan, DienThoaiCuaSoGiay, TabAnGiay, MatTinHieuGiay, ChanLapPhut, HanAnhGiay, GiuBangChungNgay, BangChungToiDaMb, ChatGomGiay, ChatToiDaMoiPhut` | true, 10, 30, 960, 0.7, 2.5, 12, 35, 35, 30, 60, 1, 0.6, 2, 60, 60, 30, 3, 120, 60, 90, 5, 30, 7, 300, 10, 4 | Giám sát AI | `hoc-online/src/CodeDream.HocOnline/appsettings.json:63-93`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:7-58` |
| File bí mật | `bi-mat.json`, `bi-mat.{Môi trường}.json` cạnh project, chèn ngay sau `appsettings*.json` (biến môi trường vẫn ghi đè); tự tạo mẫu nếu chưa có | — | `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:5-49` |
| Biến môi trường LiveKit (Docker) | `LIVEKIT_API_KEY`, `LIVEKIT_API_SECRET`, `LIVEKIT_BIND`, `LIVEKIT_NODE_IP`, `LIVEKIT_VPS`, `LIVEKIT_VPS_KHOA_SSH` trong `hoc-online/livekit/.env` | — | `hoc-online/livekit/compose.yaml:4-8`, `hoc-online/livekit/compose.vps.yaml:7` |
| Danh sách AI | `wwwroot/nhan-dien/cau-hinh.json` (nhãn, câu mô tả, từ khoá — bản chuẩn duy nhất cho trình duyệt + máy chủ) | — | `hoc-online/src/CodeDream.HocOnline/Program.cs:38-40`, `hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/cau-hinh.json:2` |

## 12. Con số giới hạn (tổng hợp)

| Giới hạn | Giá trị | Nguồn |
|---|---|---|
| Đăng nhập sai | 30 / IP, 10 / tài khoản, cửa sổ 10 phút | `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13` |
| Độ dài tài khoản / mật khẩu | 100 / 200 | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:24` |
| Cookie | 12 giờ (phiên) / 30 ngày trượt | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14` |
| Mã LiveKit | học sinh 10 phút, người dạy 6 giờ, máy chủ 5 phút | mục 7.2 |
| Phòng LiveKit | trống 600 s thì đóng, rời 120 s | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:58` |
| HTTP tới LiveKit / QLĐT | timeout 10 s / 15 s | `hoc-online/src/CodeDream.HocOnline/Program.cs:25`, `:28` |
| Chat | 1000 ký tự; 10 tin / 10 s; giữ 2000 tin, trả 300; dọn sau 6 giờ không mở | mục 8.1 |
| Trạng thái / da-vao / thiet-bi/bao | 20 lần / 10 s / người | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:188` |
| Lệnh kiểm tra | nhận ảnh trong 2 phút, mỗi loại 1 lần | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:22`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:153-164` |
| Ảnh kiểm tra | 3 MB/ảnh, 500 MB/lớp | `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:11-12` |
| Thư mục lớp | 2 GB/lớp | `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:37` |
| Tên file trên đường dẫn | ≤ 200 ký tự, chữ/số ASCII `-_.`, không bắt đầu bằng `.`, không `..` | `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:62-69` |
| Chia nhóm | 2–20 nhóm, ≤ 300 phút, tên ≤ 40 | mục 8.3 |
| Bảng trắng | mục 8.4 | mục 8.4 |
| Ghi hình tự động | ≤ 3 lần / buổi, cách lỗi 60 s; đối chiếu egress 15 s | `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:10-11`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:360` |
| Điểm danh | thử lại 5/15/60/120 s, hạn 48 giờ; A6 ≤ 50 dòng | mục 5 |
| Dấu kết thúc | 6 giờ (không buổi) | `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:182` |
| AI | mẫu ≤ 4096 B, ảnh ≤ 1 MB, 1280 × 2048, từ khoá ≤ 5, `moHinh` ≤ 64, bằng chứng 7 ngày / 300 MB/lớp | mục 9 |
| Thiết bị | `choGiay` 10–600 (mặc định 60), chờ vào 20 s, vào lại 10 s, dự phòng 15 s | mục 8.7 |

## 13. Phụ thuộc ngoài

| Phụ thuộc | Phiên bản | Dùng cho | Nguồn |
|---|---|---|---|
| .NET | `net10.0` | Máy chủ | `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:4` |
| LiveKit server | `livekit/livekit-server:v1.13.11` | SFU video | `hoc-online/livekit/compose.yaml:19`, `hoc-online/livekit/vps/compose.yaml:14` |
| LiveKit Egress | `livekit/egress:v1.14.1` (chạy Chrome) | Ghi hình | `hoc-online/livekit/compose.yaml:34` |
| Redis | `redis:7.4-alpine` | LiveKit ↔ egress | `hoc-online/livekit/compose.yaml:13` |
| livekit-client (trình duyệt) | 2.23.0 (file trong repo) | Kết nối phòng | `hoc-online/src/CodeDream.HocOnline/wwwroot/lib/livekit-client-2.23.0.umd.js` |
| MediaPipe tasks-vision | 1.2.2 (tải bằng script) | AI camera | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:12` |
| onnxruntime-web | 1.31.1 (tải bằng script) | AI màn hình | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:13` |
| Mô hình | MobileCLIP-S0 + PP-OCRv4 (thư mục `mo-hinh-man-hinh-1`) | AI màn hình | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:4-5`, `:14`, `hoc-online/README.md:182` |
| QLĐT | API `/api/v1` | Danh tính, lớp, lịch, điểm danh | mục 5 |
| VPS (Oracle Cloud, Singapore), Cloudflare Tunnel, SSH | — | Hạ tầng thật (theo README) | `hoc-online/README.md:152-171` |

## 14. Chỗ code lệch README / docs (ghi lại, không tự chọn bên đúng)

| # | README / docs nói | Code làm | Nguồn |
|---|---|---|---|
| 1 | README: giám sát AI trong lớp "mặc định **tắt**" | Lớp chưa có file cài đặt → **bật** (v7); `docs/thiet-ke.md` mục 52.1 cũng nói bật | `hoc-online/README.md:186` ↔ `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20`, `:69`, `hoc-online/docs/thiet-ke.md:2023-2030` |
| 2 | README: "Web phải chạy sau HTTPS (cookie đăng nhập đặt `Secure`)" | `CookieSecurePolicy.SameAsRequest`: chỉ đặt `Secure` khi yêu cầu là HTTPS (thiet-ke.md mục 4 ghi đúng "Secure khi HTTPS") | `hoc-online/README.md:146` ↔ `hoc-online/src/CodeDream.HocOnline/Program.cs:100`, `hoc-online/docs/thiet-ke.md:70` |
| 3 | README: "bỏ chọn [Ghi nhớ] thì đóng trình duyệt là phải đăng nhập lại" | Đúng, nhưng còn giới hạn cứng 12 giờ không trượt | `hoc-online/README.md:11` ↔ `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:62-65` |
| 4 | README: "Tin nhắn lưu ở `du-lieu/chat/`" và mục Pháp lý khuyên "đặt thời hạn xoá tin nhắn" | Chat đã tự xoá khi kết thúc lớp / sau 6 giờ không mở (thiet-ke.md mục 7 mô tả đúng) | `hoc-online/README.md:39`, `:207` ↔ `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:92-97`, `hoc-online/docs/thiet-ke.md:189-193` |
| 5 | README: "QLĐT cần `TICH_HOP_HOC_CODE_KEY` (A1–A4)" | Code còn gọi A6 `gv-vao-lop` | `hoc-online/README.md:74` ↔ `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:141-142` |
| 6 | README dòng 15: "Học sinh phải bật camera và chia sẻ toàn màn hình mới vào được lớp" | Bắt buộc theo cài đặt từng lớp (có thể tắt từng loại) — README dòng 17-21 cũng mô tả cài đặt này | `hoc-online/README.md:15` ↔ `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:30-39` |
| 7 | `docs/thiet-ke.md` mục 29 liệt kê cấu hình `NhanDien:DiaChi`, `HetGioGiay`, `KiemSucKhoeGiay`, `CamToiDaMs`, `ChuKyManHinhGiay: 30` (sidecar bản 4) | `NhanDienOptions` không còn các khoá sidecar; `ChuKyManHinhGiay` = 10 (mục 53). Mục 40 của thiet-ke nói phần bản 4 bị thay | `hoc-online/docs/thiet-ke.md:1318-1330` ↔ `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:13`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:65` |
| 8 | `docs/thiet-ke.md` mục 5: phòng chờ học sinh "bật cam + chia sẻ toàn màn hình" | Theo cài đặt thiết bị của lớp (mục 56) | `hoc-online/docs/thiet-ke.md:84` ↔ `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:30-39` |
| 9 | `docs/thiet-ke.md` mục 7 liệt kê `GET /ghi-hinh` → `files:[{ten, coByte, luc}]` | Thêm `buoiLuc` (thiet-ke ghi ở dòng v3 phía dưới) — không lệch thực chất | `hoc-online/docs/thiet-ke.md:223`, `:234` ↔ `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:543` |
| 10 | README "Ghi hình… video là giáo viên… (cam / màn hình học sinh không vào bản ghi)" | Máy chủ dùng `RoomComposite` layout `speaker` và không lọc track; việc học sinh không vào bản ghi dựa vào **trình duyệt học sinh** đặt quyền subscribe cho egress chỉ mic | `hoc-online/README.md:42-43` ↔ `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:168-178`, `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-367` |

## 15. Quan sát bảo mật / rủi ro (để người viết tài liệu 10 dùng; chỉ ghi, không sửa)

| # | Quan sát | Nguồn |
|---|---|---|
| 1 | File ghi hình MP4 không có hạn xoá / giới hạn dung lượng | `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:12-53` |
| 2 | Ảnh kiểm tra (màn hình + mặt học sinh) và thư mục lớp chỉ giới hạn dung lượng (500 MB / 2 GB mỗi lớp), không hạn thời gian | `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:12`, `:37-53`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:37` |
| 3 | Mẫu có nhãn `nhan/` (ảnh màn hình học sinh + danh tính `hv-…`) không bao giờ tự xoá | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:36`, `:295` |
| 4 | Giám sát AI mặc định BẬT cho mọi lớp chưa có cài đặt (học sinh vị thành niên; cần căn cứ đồng ý) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20` |
| 5 | Ảnh kiểm tra được trình duyệt học sinh chụp tự động khi nhận lệnh, không hỏi học sinh | `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:414` |
| 6 | Quyền xem track học sinh (học sinh khác, egress) do trình duyệt học sinh tự đặt, máy chủ không ép | `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-367` |
| 7 | Cookie `Secure` phụ thuộc request HTTPS; không có HSTS / HTTPS redirect / CSP cho trang | `hoc-online/src/CodeDream.HocOnline/Program.cs:100`, `:129-247` |
| 8 | Khoá Data Protection lưu đĩa không cấu hình mã hoá khi lưu | `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| 9 | Chặn dò mật khẩu chỉ trong bộ nhớ (khởi động lại là xoá đếm); IP lấy sau ForwardedHeaders | `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:14`, `hoc-online/src/CodeDream.HocOnline/Program.cs:106-107` |
| 10 | Nhãn AI do máy học sinh tự báo, có thể bị giả / chặn (máy chủ chỉ kiểm hợp lệ) | `hoc-online/README.md:202`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:178-294` |
| 11 | Mã vào phòng người dạy sống 6 giờ (lộ mã = vào phòng được trong 6 giờ) | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:20` |
| 12 | Đường hầm SSH tới VPS dùng `StrictHostKeyChecking=accept-new` với `known_hosts` trong `/tmp` của container (mất khi tạo lại container) | `hoc-online/livekit/compose.vps.yaml:28-31` |
| 13 | File buổi chỉ dọn (> 30 ngày) lúc khởi động máy chủ | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:111-120` |
| 14 | Media học sinh đi qua VPS ở nước ngoài (Singapore, theo README) — liên quan chuyển dữ liệu ra nước ngoài | `hoc-online/README.md:161` |
| 15 | Khoá LiveKit thử bị chặn ngoài Development (biện pháp đã làm) | `hoc-online/src/CodeDream.HocOnline/Program.cs:112-123` |

## Điều chưa rõ

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
|---|---|---|---|
| 1 | Thời hạn lưu file ghi hình, ảnh kiểm tra, thư mục lớp, mẫu có nhãn `nhan/` là bao lâu? Code không có hạn. | Chủ dự án + pháp chế | Sổ rủi ro, chính sách dữ liệu cá nhân |
| 2 | Có văn bản đồng ý của phụ huynh cho ghi hình, chụp kiểm tra, giám sát AI (mặc định bật) không? README chỉ khuyến nghị. | Chủ dự án + pháp chế | Tuân thủ NĐ 13/2023, Luật BVDLCN 2025 |
| 3 | Triển khai thật có thật đang dùng VPS Oracle Singapore như README mô tả không, và đã đánh giá chuyển dữ liệu ra nước ngoài chưa? | Vận hành + pháp chế | Hồ sơ dữ liệu, kiến trúc triển khai |
| 4 | QLĐT trả lớp nào cho tài khoản `admin` qua `/nguoi-day/{id}/lop` (mọi lớp online đang mở?) — hoc-online không tự quyết. | Người làm QLĐT (đối chiếu `docs/_khao-sat/qldt-api.md`) | Ma trận phân quyền vai trò `quan-tri` |
| 5 | Web có luôn chạy sau HTTPS (Cloudflare Tunnel đặt `X-Forwarded-Proto: https`) để cookie có `Secure` không? `ForwardedHeaders` dùng KnownProxies mặc định (loopback) — `cloudflared` có chạy trên cùng máy không? | Vận hành | Bảo mật cookie, đếm IP chặn dò mật khẩu |
| 6 | Các file chưa commit (thiết bị bắt buộc, video xa…) có được commit trước khi phát hành tài liệu không? | Chủ dự án | Số dòng nguồn, phạm vi tài liệu |
| 7 | Bản ghi `speaker` có thật sự không chứa cam học sinh khi học sinh nói (phụ thuộc quyền subscribe ở trình duyệt)? Không kiểm được bằng đọc code máy chủ. | Người phát triển (thử e2e) | Mô tả dữ liệu trong bản ghi |
| 8 | Log ứng dụng ghi ở đâu, giữ bao lâu (có danh tính học sinh, loại cảnh báo AI)? Code không cấu hình sink. | Vận hành | Sổ dữ liệu cá nhân |
| 9 | Ai được đọc `du-lieu/nhan-dien/nhan/` (không có API) và dùng vào việc gì (huấn luyện mô hình)? | Chủ dự án | Mục đích xử lý dữ liệu |
| 10 | Thứ tự ưu tiên rủi ro, người duyệt tài liệu, phạm vi loại trừ chưa được chủ dự án đưa. | Chủ dự án | Mọi tài liệu |
