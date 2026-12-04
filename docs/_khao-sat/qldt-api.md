# Khảo sát code: API Quản lý đào tạo QLĐT (`qldt/src/CodeDream.Api`)

> Bản đồ cho người viết tài liệu. Chỉ đọc code, không sửa gì. Mọi nguồn ghi dạng `đường/dẫn/từ/gốc/repo:dòng`.
> Ngày khảo sát: 02/12/2026, nhánh `gop-monorepo`. Phạm vi: `qldt/src/CodeDream.Api` + `qldt/src/CodeDream.Shared` (Models, TinhNang),
> đối chiếu `qldt/README.md` và `qldt/docs/*.md`. Giao diện Blazor/MAUI (`CodeDream.Ui`, `CodeDream.Web`, `CodeDream.Mobile`) KHÔNG thuộc phạm vi file này.
> Danh sách route đầy đủ ở mục 4 được sinh bằng cách quét mọi lời gọi `MapGet/MapPost/MapPut/MapDelete` trong `qldt/src/CodeDream.Api/Endpoints/*.cs` rồi ghép tiền tố `MapGroup` (tổng 252 lời gọi, khớp với `grep -c`).
> Kiểm lại bằng máy (02/12/2026): cả 252 dòng "Nguồn" ở mục 4 trỏ đúng dòng có lời gọi `Map…` với đúng phương thức và đoạn đường dẫn; không có lời gọi nào bị sót.
> Lưu ý: cây làm việc có thay đổi chưa commit trong `qldt/src/CodeDream.Api` (ví dụ `Endpoints/CongViecEndpoints.cs`, `Endpoints/DonTuEndpoints.cs`, 6 migration từ `20261201153533_TraLuong` là file chưa theo dõi) — số dòng ghi theo cây làm việc, không theo `HEAD`.

## 1. Tổng quan

| Mục | Giá trị | Nguồn |
|---|---|---|
| Nền tảng | ASP.NET Core Minimal API, `net10.0`; EF Core + Npgsql (PostgreSQL); BCrypt.Net-Next; Microsoft.IdentityModel.JsonWebTokens; Google.Apis.Drive.v3; PDFsharp-MigraDoc; QRCoder | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:8-19`, `:23` |
| Cổng nghe | `http://0.0.0.0:{APP_PORT}` (mặc định 8080) — HTTP thường, không có `UseHttpsRedirection`/`UseHsts` trong `Program.cs` | `qldt/src/CodeDream.Api/Program.cs:14`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:9` |
| Khởi động | Nạp `.env` → tạo DB nếu chưa có → migrate → seed vai trò + admin; `dotnet run -- seed [--giu]` nạp dữ liệu mẫu rồi thoát | `qldt/src/CodeDream.Api/Program.cs:8-53` |
| Middleware | `Api.ErrorMiddleware` (đổi lỗi thành `{success:false,message}`), CORS mặc định, map route | `qldt/src/CodeDream.Api/Program.cs:55-57` |
| Dịch vụ nền | `NhacTuDongNen` (nhắc tự động Zalo, mỗi 1 phút), `HangDoiDriveNen` (hàng đợi Google Drive, mỗi 30 giây) | `qldt/src/CodeDream.Api/Program.cs:29-30` |
| Mã hoá bí mật trong CSDL | ASP.NET Data Protection, tên ứng dụng `CodeDream.Qldt`, khoá lưu ở `KHOA_BAO_VE_DIR`; Windows bọc thêm DPAPI máy | `qldt/src/CodeDream.Api/Program.cs:34-37` |
| Định dạng phản hồi | `{ success, data }`, `{ success, message, data }`, phân trang `{ success, data, phan_trang:{tong,trang,kich_thuoc} }`; lỗi `{ success:false, message }`. Ngoại lệ: `GET /api/v1/tich-hop/tuyen-sinh/lead` trả thêm `dem` (đếm theo trạng thái) | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:21-32`, `:52-56`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:192-198` |
| Lỗi không lường trước | Ghi log `Lỗi xử lý {Path}`, trả 500 "Lỗi máy chủ" (không lộ stack) | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:45-49` |
| Số route HTTP | **252** lời gọi Map: 1 `/health` + 251 dưới `/api/v1`; trong đó 8 route chỉ đăng ký khi cờ `TinhNang.Sale = true` (đang `false`) → **243 route `/api/v1` đang hoạt động** | mục 4 |
| Dự án test | `qldt/tests/CodeDream.Api.Tests` (9 file .cs, 126 thuộc tính `[Fact]`/`[Theory]` đếm thô); lần chạy gần nhất ghi ở `docs/_khao-sat/test-qldt.log`: Passed 201/201 | `qldt/CodeDream.slnx:3-9`, `docs/_khao-sat/test-qldt.log` |
| Không có trong code | Không thấy `UseHttpsRedirection`, `UseHsts`, `AddRateLimiter`, `UseForwardedHeaders`, antiforgery (grep toàn `qldt/src/CodeDream.Api`) | `qldt/src/CodeDream.Api/Program.cs:39-58` |
| Số migration | 38 migration (từ `20261031042850_KhoiTao` tới `20261202005255_CongViec`), baseline nhận CSDL do backend Go cũ tạo | `qldt/src/CodeDream.Api/Data/Migrations/`, `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:12`, `:31-55` |

## 2. Bản đồ module

| Thư mục / file | Vai trò | File chính |
|---|---|---|
| `Program.cs` | Khởi tạo DI, Data Protection, migrate/seed, middleware | `qldt/src/CodeDream.Api/Program.cs:1-58` |
| `Endpoints/Routes.cs` | Gắn mọi nhóm route vào `/api/v1` (+ `GanTenThaoTac`) và `/health`; CRM chỉ map khi `TinhNang.Sale` | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:8-44` |
| `Endpoints/*Endpoints.cs` (25 file) | Khai báo route + bộ lọc quyền | mục 4 |
| `Infrastructure/Auth.cs` | JWT (`TokenService`), bộ lọc `RequireLogin`, `Can`, `RequireRole`, `RequireNhanVien`, `ThaoTac`; `PhamViLop` | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:12-133` |
| `Infrastructure/PhamVi.cs` | Phạm vi dữ liệu theo lớp/buổi (`LopIds`, `KiemTraLop`, `KiemTraBuoi`, `DuocGhiFileLop`, `KiemTraXemLop`); ẩn đơn giá lương & học phí khỏi JSON (`AnLuongJson`) | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:14-122` |
| `Infrastructure/AppConfig.cs` | Đọc biến môi trường / `.env` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:4-146` |
| `Infrastructure/TenThaoTac.cs` | Tên nghiệp vụ cho mỗi route ghi (hiện ở Nhật ký thao tác) + nguồn cho route tích hợp | `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:9-185` |
| `Infrastructure/Api.cs` | Chuẩn phản hồi, middleware lỗi, phân trang, đọc body | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:6-102` |
| `Data/AppDb.cs` | DbContext: 44 DbSet, tên bảng snake_case, xoá mềm toàn cục, tự ghi nhật ký khi `SaveChanges` | `qldt/src/CodeDream.Api/Data/AppDb.cs:20-63`, `:73-839` |
| `Data/NhatKy.cs` | Sinh dòng `nhat_ky_thao_tac` từ change tracker, che trường bí mật | `qldt/src/CodeDream.Api/Data/NhatKy.cs:15-191` |
| `Data/DbBootstrap.cs` | Tạo DB, baseline migration, seed vai trò + admin | `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:9-98` |
| `Data/SeedDemo.cs` | Dữ liệu mẫu (mật khẩu mẫu `123456`, bcrypt cost 10); `seed` không kèm `--giu` chạy `TRUNCATE ... CASCADE` 21 bảng nghiệp vụ (kể cả `nguoi_dung`, `hoc_vien`, `phu_huynh`) | `qldt/src/CodeDream.Api/Data/SeedDemo.cs:38-56`, `:99`, `:138` |
| `Services/` (58 file) | Nghiệp vụ: học viên, lớp, buổi, điểm danh, đánh giá, tài chính, lương, trừ lương, đơn từ, công việc, Zalo, lưu trữ, Drive, import, tích hợp học code | `qldt/src/CodeDream.Api/Services/ServiceRegistration.cs` |
| `CodeDream.Shared/Models` | Thực thể EF (11 file) | mục 6 |
| `CodeDream.Shared/TinhNang.cs` | Cờ tính năng `Sale = false` | `qldt/src/CodeDream.Shared/TinhNang.cs:4-7` |

## 3. Xác thực, vai trò, phân quyền

### 3.1. Cơ chế xác thực

| Mục | Hành vi trong code | Nguồn |
|---|---|---|
| Kiểu token | JWT HS256, ký bằng `JWT_SECRET`; claim `uid`, `sub`, `roles`; `Issuer = "codedream-qldt"` | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:12-29` |
| Thời hạn | `JWT_EXPIRE_HOURS`, mặc định 24 giờ; `expires_in` trả về = giờ × 3600 | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:17`, `:73`, `qldt/src/CodeDream.Api/Services/AuthService.cs:29` |
| Kiểm token | Chỉ chấp nhận HS256, `ClockSkew = 0`, KHÔNG kiểm issuer/audience; vai trò KHÔNG lấy từ claim `roles` mà nạp lại từ CSDL mỗi request | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:31-43`, `:72-74` |
| Refresh token | Không có trong code (không có route refresh). `.env.example` có `REFRESH_EXPIRE_DAYS` nhưng code không đọc | `qldt/src/CodeDream.Api/.env.example:28`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:59-90` (không có khoá này) |
| Thu hồi token | Không có danh sách thu hồi; nhưng mỗi request `RequireLogin` nạp lại người dùng từ DB và chặn nếu `TrangThai != active` (403) hoặc đã xoá (401) | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:61-80` |
| Đăng nhập | `POST /api/v1/auth/login` theo SĐT **hoặc** email + mật khẩu; lỗi chung "số điện thoại/email hoặc mật khẩu không đúng" (401); tài khoản không active → 401 (kiểm SAU khi đúng mật khẩu nên thông báo khác lộ trạng thái tài khoản) | `qldt/src/CodeDream.Api/Services/AuthService.cs:11`, `:15-32` |
| Giới hạn đăng nhập sai | **Không có** giới hạn số lần / khoá tài khoản ở `/auth/login` (không thấy bộ đếm trong `AuthService.DangNhap`; không có `AddRateLimiter`) | `qldt/src/CodeDream.Api/Services/AuthService.cs:15-32` |
| Băm mật khẩu | bcrypt cost 10; mật khẩu > 72 byte UTF-8 bị từ chối | `qldt/src/CodeDream.Api/Services/DbLoi.cs:33-38` |
| Chính sách mật khẩu | Tối thiểu 6 ký tự khi tạo nhân viên / đổi mật khẩu (DataAnnotation `Min(6)`) | `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:28`, `:39`, `:53` |
| Mật khẩu ban đầu lưu rõ | `NguoiDung.MatKhauBanDau` (nhân sự) và `HocVien.MatKhauHocCode` (học sinh) lưu **dạng rõ** trong CSDL để admin / thầy cô đưa lại; xoá khi người dùng tự đổi | `qldt/src/CodeDream.Shared/Models/User.cs:49-54`, `qldt/src/CodeDream.Shared/Models/Student.cs:41-43`, `qldt/src/CodeDream.Api/Services/AuthService.cs:48`, `:63`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:116`, `:147-151` |
| Mật khẩu mặc định học sinh | `123456` khi cấp/cấp lại tài khoản học code | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:12`, `:140` |
| Admin đầu tiên | Seed từ `ADMIN_PHONE` (mặc định `admin`), `ADMIN_PASSWORD` (mặc định `admin123`) nếu chưa có | `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:78-90` |
| Bảo vệ `JWT_SECRET` | Chặn khởi động khi còn ô mẫu `<...>`; production bắt buộc khác giá trị mặc định | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:84-88` |
| Quên mật khẩu nhân sự | Không gửi mã; chỉ báo thông báo cho mọi admin (mỗi tài khoản tối đa 1 lần / 30 phút), trả cùng một câu dù có tài khoản hay không; giới hạn 5 yêu cầu / 15 phút / IP (429). IP lấy từ `Connection.RemoteIpAddress` (không có `UseForwardedHeaders`) — sau proxy mọi người dùng chung một IP | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:17-59`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:34` |
| Quên mật khẩu học sinh (qua web học code) | Đúng tên đăng nhập + SĐT bố/mẹ trong hồ sơ → đặt mật khẩu mới (6–100 ký tự); 5 lần / 30 phút / tài khoản | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:26`, `:90-120` |
| Quên tên đăng nhập học sinh | Đúng họ tên + SĐT bố/mẹ → trả tên đăng nhập; 5 lần / 30 phút theo SĐT và theo tên | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:28-29`, `:162-186` |
| Đổi mật khẩu học sinh (qua web học code) | Phải đúng mật khẩu cũ; 5 lần sai / 30 phút / user; mật khẩu 6–100 ký tự | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:31`, `:126-156` |
| Bộ đếm giới hạn | Trong bộ nhớ một tiến trình (`GioiHanLan`), mất khi khởi động lại | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:24-31`, `:190` |
| Xác thực tích hợp | Header `X-Tich-Hop-Key` so sánh thời gian hằng (`FixedTimeEquals`) với `TICH_HOP_HOC_CODE_KEY` / `TICH_HOP_TUYEN_SINH_KEY`; thiếu khoá → 503; sai → 401 | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64` |
| Webhook Zalo | Kiểm chữ ký `X-ZEvent-Signature` = sha256(app_id + body + timestamp + OA secret), so sánh thời gian hằng; chưa cấu hình OA secret → từ chối | `qldt/src/CodeDream.Api/Services/ZaloService.cs:518-535` |
| CORS | `CORS_ORIGINS` mặc định `*` (AllowAnyOrigin); header cho phép: Origin, Content-Type, Accept, Authorization; phương thức GET/POST/PUT/DELETE/OPTIONS | `qldt/src/CodeDream.Api/Program.cs:21-26`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:18`, `:74` |

### 3.2. Bộ lọc gắn vào route (chú giải dùng trong mục 4)

| Ký hiệu | Ý nghĩa | Nguồn |
|---|---|---|
| **L** | `RequireLogin()`: cần `Authorization: Bearer <JWT>` hợp lệ + tài khoản tồn tại + `active` | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:61-80` |
| **Can(m:a)** | Có quyền `module:action` trên ít nhất một vai trò; `*` = siêu quyền, `m:manage` bao trùm | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:83-89`, `qldt/src/CodeDream.Shared/Models/Permission.cs:28-37` |
| **Role(...)** | `RequireRole(...)`: có ít nhất một vai trò liệt kê | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:92-98` |
| **NV** | `RequireNhanVien()`: có ít nhất một vai trò KHÁC phụ huynh, học sinh, trợ giảng | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:109-116` |
| **NS** | Bộ lọc riêng: có ít nhất một vai trò khác phụ huynh/học sinh (cho phép trợ giảng) — dùng ở `/gop-y`, `/luu-tru` | `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:16-22`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:29-34` |
| **K-HC** | Khoá tích hợp web học code / lớp online (`TICH_HOP_HOC_CODE_KEY`), không cần JWT | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |
| **K-TS** | Khoá tích hợp web tuyển sinh (`TICH_HOP_TUYEN_SINH_KEY`), không cần JWT | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64` |
| **CK** | Công khai (không JWT, không khoá) | — |
| **[Sale]** | Chỉ đăng ký khi `TinhNang.Sale = true` (hiện `false` → route không tồn tại) | `qldt/src/CodeDream.Shared/TinhNang.cs:7`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`, `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:23` |
| (mọi route `/api/v1`) | `GanTenThaoTac`: gắn tên thao tác + nguồn cho nhật ký (không phải kiểm quyền) | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:12`, `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:175-185` |

### 3.3. Vai trò (8 mã) và ma trận quyền mặc định

Ma trận seed lại mỗi lần khởi động (ghi đè `Quyen` theo code) — `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:58-76`.

| Mã vai trò | Tên hiển thị | Quyền `module:action` | Nguồn |
|---|---|---|---|
| `admin` | Admin / Chủ trung tâm | `*` | `qldt/src/CodeDream.Shared/Models/User.cs:8`, `qldt/src/CodeDream.Shared/Models/Permission.cs:62-67` |
| `quan_ly` | Quản lý / Vận hành | hoc_vien: view,create,update · lop_lich: manage · diem_danh: view · lo_trinh: view,create,update · hoc_phi: view · crm: view,create,update · bao_cao: view,create,update | `qldt/src/CodeDream.Shared/Models/User.cs:9`, `qldt/src/CodeDream.Shared/Models/Permission.cs:68-74` |
| `sale` | Sale / Tư vấn | hoc_vien: view · lop_lich: view · crm: view,create,update · bao_cao: view | `qldt/src/CodeDream.Shared/Models/User.cs:10`, `qldt/src/CodeDream.Shared/Models/Permission.cs:75-80` |
| `le_tan_ke_toan` | Lễ tân / Kế toán | hoc_vien: view,create,update · lop_lich: view · hoc_phi: manage · bao_cao: view | `qldt/src/CodeDream.Shared/Models/User.cs:11`, `qldt/src/CodeDream.Shared/Models/Permission.cs:81-86` |
| `giao_vien` | Giáo viên | hoc_vien: view · lop_lich: view · diem_danh: view,create,update · lo_trinh: view,create,update | `qldt/src/CodeDream.Shared/Models/User.cs:12`, `qldt/src/CodeDream.Shared/Models/Permission.cs:87-92` |
| `tro_giang` | Trợ giảng | (rỗng) — "hiện chưa có quyền truy cập dữ liệu" | `qldt/src/CodeDream.Shared/Models/User.cs:13`, `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98` |
| `phu_huynh` | Phụ huynh | (rỗng) — lọc theo quan hệ con, không qua ma trận | `qldt/src/CodeDream.Shared/Models/User.cs:14`, `qldt/src/CodeDream.Shared/Models/Permission.cs:99-104` |
| `hoc_sinh` | Học sinh | (rỗng) | `qldt/src/CodeDream.Shared/Models/User.cs:15`, `qldt/src/CodeDream.Shared/Models/Permission.cs:105-110` |

Module: `hoc_vien, lop_lich, diem_danh, lo_trinh, hoc_phi, crm, bao_cao, cau_hinh` (`qldt/src/CodeDream.Shared/Models/Permission.cs:4-14`); hành động: `view, create, update, delete, manage` (`qldt/src/CodeDream.Shared/Models/Permission.cs:17-24`).
Lưu ý: ma trận trong chú thích (`Permission.cs:46-58`) ghi Giáo viên "Điểm danh S", Lễ tân "Lớp & lịch X"… khớp code; chỉ admin có `delete` (qua `*`) và chỉ admin có `cau_hinh`.

### 3.4. Phạm vi dữ liệu (lọc theo lớp / quan hệ)

| Cơ chế | Hành vi | Nguồn |
|---|---|---|
| `PhamViLop.Tinh` (xem danh sách) | admin, lễ tân/kế toán, sale: xem tất cả; quản lý: lớp `quan_ly_id = mình`; giáo viên: lớp `giao_vien_id = mình`; còn lại: từ chối (trả rỗng) | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:123-133` |
| `PhamVi.LopIds` / `KiemTraLop` (ghi) | admin mọi lớp; quản lý lớp mình quản lý; giáo viên lớp mình là GV chính; ngoài phạm vi → 403 | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:17-32` |
| `KiemTraBuoi` | admin; quản lý của lớp; người đang dạy buổi (GV chính / dạy thay / danh sách dạy); GV chính đã giao buổi cho người khác chỉ còn xem | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:38-52` |
| `DuocGhiFileLop` | admin; quản lý của lớp; GV hoặc trợ giảng của lớp | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:58-65` |
| `KiemTraXemLop` | Chỉ áp cho tài khoản giáo viên: GV chính/trợ giảng xem cả lớp; người chỉ dạy thay → chỉ thấy buổi của mình; khác → 403 | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:72-81` |
| `AnLuongJson` | `luong_moi_buoi`, `don_gia_bac` chỉ serialize cho admin hoặc chính chủ; `hoc_phi` của khoá học (kiểu `KhoaHoc`) chỉ cho admin — đối tượng ẩn danh chứa `HocPhi` không bị lọc | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:88-121` |
| Không áp phạm vi lớp | `POST /lop-hoc/{id}/dong-lop`, `/mo-lai`, `/chuyen-chinh-thuc` gọi service không nhận người dùng → quản lý thao tác được lớp không do mình quản lý | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:130-137`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:194`, `:218`, `:254` |
| Cổng phụ huynh/học sinh | Chỉ xem học viên là con (qua `hocvien_phuhuynh` + `phu_huynh.user_id`) hoặc chính mình (`hoc_vien.user_id`) | `qldt/src/CodeDream.Api/Services/CongPhService.cs:15-35` |
| Lưu trữ theo lớp | Giáo viên/trợ giảng chỉ thấy thư mục "Lớp học / <lớp>" của lớp mình (`BoLoc`) | `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:172-185`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:42-45` |

## 4. Bảng route đầy đủ

Tiền tố: mọi route (trừ `/health`) nằm trong `app.MapGroup("/api/v1")` — `qldt/src/CodeDream.Api/Endpoints/Routes.cs:12`.
Cột "Nguồn" là dòng khai báo route. "Kiểm tra thêm" = điều kiện trong handler/service (nếu có).

### 4.0. Ngoài `/api/v1`

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 0 | GET | `/health` | CK | trả `{status:"ok",service:"codedream-qldt-api"}` | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:10` |

### 4.1. Xác thực, nhân sự, giáo viên, hồ sơ (`AuthEndpoints.cs`, `HoSoEndpoints.cs`, `BacGiaoVienEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 1 | POST | `/api/v1/auth/login` | CK | ghi nhật ký `dang_nhap` khi thành công | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:18` |
| 2 | POST | `/api/v1/auth/quen-mat-khau` | CK | 5 lần/15 phút/IP | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:31` |
| 3 | GET | `/api/v1/auth/me` | L | — | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:38` |
| 4 | POST | `/api/v1/auth/doi-mat-khau` | L | đúng mật khẩu cũ | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:45` |
| 5 | POST | `/api/v1/auth/nhan-vien` | L + Can(cau_hinh:manage) | — | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:52` |
| 6 | GET | `/api/v1/auth/nhan-vien` | L + NV | lọc `?vai_tro=` | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:57` |
| 7 | GET | `/api/v1/giao-vien` | L + NV | admin/quản lý thấy thêm trường (ngày sinh…) | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:62` |
| 8 | GET | `/api/v1/nhan-su/tai-khoan` | L + Role(admin) | trả `MatKhauBanDau` rõ | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:68`, `qldt/src/CodeDream.Api/Services/AuthService.cs:214-217` |
| 9 | POST | `/api/v1/nhan-su/{id}/cap-lai-mat-khau` | L + Role(admin) | trả `mat_khau` mới | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:69` |
| 10 | PUT | `/api/v1/nhan-su/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:71` |
| 11 | DELETE | `/api/v1/nhan-su/{id}` | L + Role(admin) | không xoá admin cuối (`AuthService.cs:199-201`) | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:76` |
| 12 | POST | `/api/v1/giao-vien` | L + Role(admin) | loại `giao_vien`/`tro_giang` | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:85` |
| 13 | PUT | `/api/v1/giao-vien/{id}` | L + Role(admin) | id không tồn tại vẫn 200 | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:88`, `qldt/src/CodeDream.Api/Services/AuthService.cs:126-135` |
| 14 | DELETE | `/api/v1/giao-vien/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:95` |
| 15 | GET | `/api/v1/ho-so` | L | hồ sơ của chính mình | `qldt/src/CodeDream.Api/Endpoints/HoSoEndpoints.cs:17` |
| 16 | PUT | `/api/v1/ho-so` | L | ảnh QR tối đa 2 800 000 ký tự | `qldt/src/CodeDream.Api/Endpoints/HoSoEndpoints.cs:19`, `qldt/src/CodeDream.Api/Services/HoSoService.cs:16` |
| 17 | GET | `/api/v1/giao-vien/{id}/ngan-hang` | L + Role(admin) | ngân hàng, số TK, chủ TK, ảnh QR | `qldt/src/CodeDream.Api/Endpoints/HoSoEndpoints.cs:22`, `qldt/src/CodeDream.Api/Services/HoSoService.cs:100-103` |
| 18 | GET | `/api/v1/bac-giao-vien` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BacGiaoVienEndpoints.cs:17` |
| 19 | POST | `/api/v1/bac-giao-vien` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BacGiaoVienEndpoints.cs:19` |
| 20 | PUT | `/api/v1/bac-giao-vien/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BacGiaoVienEndpoints.cs:22` |
| 21 | DELETE | `/api/v1/bac-giao-vien/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BacGiaoVienEndpoints.cs:28` |

### 4.2. Học viên & phụ huynh (`HocVienEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 22 | GET | `/api/v1/hoc-vien` | L + Can(hoc_vien:view) | phân trang; `PhamViLop` (GV/QL chỉ học viên lớp mình) | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:27` |
| 23 | POST | `/api/v1/hoc-vien` | L + Can(hoc_vien:create) | tự cấp tài khoản học code | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:40` |
| 24 | GET | `/api/v1/hoc-vien/{id}` | L + Can(hoc_vien:view) | **không** lọc phạm vi lớp; kèm phụ huynh, ghi danh | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:44`, `qldt/src/CodeDream.Api/Services/HocVienService.cs:53-60` |
| 25 | PUT | `/api/v1/hoc-vien/{id}` | L + Can(hoc_vien:update) | sửa được tài khoản/mật khẩu học code | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:48`, `qldt/src/CodeDream.Api/Services/HocVienService.cs:129-130` |
| 26 | POST | `/api/v1/hoc-vien/{id}/tai-khoan-hoc-code` | L + Can(hoc_vien:update) | đặt lại `123456`, trả tài khoản + mật khẩu | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:55` |
| 27 | POST | `/api/v1/hoc-vien/tai-khoan-hoc-code/cap-bu` | L + Can(hoc_vien:update) | cấp tài khoản cho học viên cũ chưa có | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:61` |
| 28 | DELETE | `/api/v1/hoc-vien/{id}` | L + Can(hoc_vien:delete) | xoá mềm | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:65` |
| 29 | GET | `/api/v1/hoc-vien/{id}/chuyen-can` | L + Can(diem_danh:view) | `?lop_hoc_id=`; không lọc phạm vi | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:71` |
| 30 | GET | `/api/v1/phu-huynh` | L + Can(hoc_vien:view) | phân trang; **không** lọc phạm vi lớp | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:83`, `qldt/src/CodeDream.Api/Services/PhuHuynhService.cs:63` |
| 31 | POST | `/api/v1/phu-huynh` | L + Can(hoc_vien:create) | — | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:91` |
| 32 | GET | `/api/v1/phu-huynh/{id}` | L + Can(hoc_vien:view) | — | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:95` |
| 33 | PUT | `/api/v1/phu-huynh/{id}` | L + Can(hoc_vien:update) | — | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:99` |
| 34 | DELETE | `/api/v1/phu-huynh/{id}` | L + Can(hoc_vien:delete) | — | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:105` |
| 35 | POST | `/api/v1/phu-huynh/{id}/lien-ket-con` | L + Can(hoc_vien:update) | — | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:111` |
| 36 | POST | `/api/v1/phu-huynh/{id}/huy-lien-ket-con` | L + Can(hoc_vien:update) | body không validate | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:119` |

### 4.3. Khoá học, lớp, buổi, ghi danh (`KhoaHocEndpoints.cs`, `LopHocEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 37 | GET | `/api/v1/khoa-hoc` | L + Can(lop_lich:view) | phân trang | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:16` |
| 38 | POST | `/api/v1/khoa-hoc` | L + Can(lop_lich:create) | không phải admin → học phí = 0 | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:24` |
| 39 | GET | `/api/v1/khoa-hoc/muc-hoc-code` | L + Can(lop_lich:view) | gọi web học code `GET /api/tich-hop/qldt/chuong` | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:33`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:47` |
| 40 | PUT | `/api/v1/khoa-hoc/muc-hoc-code` | L + Can(lop_lich:update) | tối đa 500 chương, mã 1–100 ký tự | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:37`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:17` |
| 41 | GET | `/api/v1/khoa-hoc/muc-hoc-code/hoc-vien/{id}` | L + Can(lop_lich:view) | — | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:44` |
| 42 | PUT | `/api/v1/khoa-hoc/muc-hoc-code/hoc-vien/{id}` | L + Can(lop_lich:update) | — | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:48` |
| 43 | GET | `/api/v1/khoa-hoc/{id}` | L + Can(lop_lich:view) | — | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:52` |
| 44 | PUT | `/api/v1/khoa-hoc/{id}` | L + Can(lop_lich:update) | không phải admin → bỏ qua học phí | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:56` |
| 45 | GET | `/api/v1/khoa-hoc/{id}/khung-chuong-trinh` | L + Can(lop_lich:view) | — | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:64` |
| 46 | PUT | `/api/v1/khoa-hoc/{id}/khung-chuong-trinh` | L + Can(lop_lich:update) | tối đa 30 module, 300 buổi | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:69`, `qldt/src/CodeDream.Api/Services/KhoaHocService.cs:75` |
| 47 | DELETE | `/api/v1/khoa-hoc/{id}` | L + Can(lop_lich:delete) | — | `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:75` |
| 48 | GET | `/api/v1/lop-hoc` | L + Can(lop_lich:view) | `PhamViLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:19` |
| 49 | POST | `/api/v1/lop-hoc` | L + Can(lop_lich:create) | không chọn quản lý → tự giao quản lý ít lớp nhất | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:32` |
| 50 | POST | `/api/v1/lop-hoc/gan-link-hoc-online` | L + Role(admin) | sao lưu link cũ ra `du-lieu/sao-luu/` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:44` |
| 51 | GET | `/api/v1/lop-hoc/{id}` | L + Can(lop_lich:view) | `KiemTraXemLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:53` |
| 52 | PUT | `/api/v1/lop-hoc/{id}` | L + Can(lop_lich:update) | **không** thấy `KiemTraLop` (quản lý sửa được lớp không do mình quản lý) | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:60` |
| 53 | DELETE | `/api/v1/lop-hoc/{id}` | L + Can(lop_lich:delete) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:68` |
| 54 | GET | `/api/v1/lop-hoc/{id}/gv-vao-lop` | L + Can(lop_lich:view) | chỉ admin / quản lý của lớp | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:75`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:432-433` |
| 55 | GET | `/api/v1/lop-hoc/{id}/danh-gia-cuoi-khoa` | L + Can(lop_lich:view) | người chỉ dạy thay → 403 | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:79`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:26` |
| 56 | PUT | `/api/v1/lop-hoc/{id}/danh-gia-cuoi-khoa` | L (không Can) | admin, QL của lớp, GV/trợ giảng của lớp; tối đa 4000 ký tự | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:81`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:12-21` |
| 57 | GET | `/api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId:guid}` | L + Can(lop_lich:view) | `?loai=cuoi_khoa\|hoc_thu` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:85` |
| 58 | PUT | `/api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId:guid}` | L (không Can) | như #56 | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:87` |
| 59 | POST | `/api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId:guid}/luu-file` | L (không Can) | lưu PDF vào thư mục lớp | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:90` |
| 60 | GET | `/api/v1/lop-hoc/{id}/thu-muc-luu-tru` | L + Can(lop_lich:view) | `KiemTraXemLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:94` |
| 61 | POST | `/api/v1/lop-hoc/{id}/luu-tru/tai-len` | L | `DuocGhiFileLop`; thư mục khác `video_anh` chỉ admin; chỉ ảnh/video/PDF | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:105-128` |
| 62 | POST | `/api/v1/lop-hoc/{id}/dong-lop` | L + Can(lop_lich:update) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:130` |
| 63 | POST | `/api/v1/lop-hoc/{id}/mo-lai` | L + Can(lop_lich:update) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:133` |
| 64 | POST | `/api/v1/lop-hoc/{id}/chuyen-chinh-thuc` | L + Can(lop_lich:update) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:136` |
| 65 | POST | `/api/v1/lop-hoc/{id}/sinh-lich` | L + Can(lop_lich:update) | body lỗi → mặc định | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:139` |
| 66 | GET | `/api/v1/lop-hoc/{id}/buoi-hoc` | L + Can(lop_lich:view) | người dạy thay chỉ thấy buổi mình; id sai → 500 (theo chú thích code) | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:156`, `:155-163` |
| 67 | GET | `/api/v1/lop-hoc/{id}/ghi-danh` | L + Can(lop_lich:view) | `KiemTraXemLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:166` |
| 68 | GET | `/api/v1/lop-hoc/{id}/chuyen-can` | L + Can(diem_danh:view) | người chỉ dạy thay → 403 | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:173` |
| 69 | GET | `/api/v1/buoi-hoc` | L + Can(lop_lich:view) | `PhamViLop` ép `giao_vien_id`/`quan_ly_id` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:186` |
| 70 | GET | `/api/v1/buoi-hoc/{id}` | L + Can(lop_lich:view) | GV: `KiemTraBuoi(ghi:false)` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:210` |
| 71 | PUT | `/api/v1/buoi-hoc/{id}` | L + Can(lop_lich:update) | đổi giờ buổi đã có giờ vào lớp GV → chỉ admin | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:217`, `qldt/src/CodeDream.Api/Services/BuoiHocService.cs:106-107` |
| 72 | POST | `/api/v1/buoi-hoc/{id}/diem-danh` | L + Can(diem_danh:update) | `KiemTraBuoi(ghi:true)` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:224`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:24` |
| 73 | GET | `/api/v1/buoi-hoc/{id}/diem-danh` | L + Can(diem_danh:view) | `KiemTraBuoi(ghi:false)` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:232`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:315` |
| 74 | GET | `/api/v1/buoi-hoc/{id}/gv-vao-lop` | L + Can(diem_danh:view) | người dạy chỉ thấy dòng mình | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:238`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:150-152` |
| 75 | PUT | `/api/v1/buoi-hoc/{id}/gv-vao-lop/{nguoiId:guid}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:242` |
| 76 | DELETE | `/api/v1/buoi-hoc/{id}/gv-vao-lop/{nguoiId:guid}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:246` |
| 77 | GET | `/api/v1/buoi-hoc/{id}/danh-gia` | L + Can(diem_danh:view) | `KiemTraBuoi` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:253`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:22` |
| 78 | PUT | `/api/v1/buoi-hoc/{id}/danh-gia` | L + Can(diem_danh:update) | `KiemTraBuoi`; tối đa 4000 ký tự; hạn 12 giờ | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:257`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:13-16` |
| 79 | POST | `/api/v1/buoi-hoc/{id}/danh-gia/anh` | L + Can(diem_danh:update) | thân là PNG, tối đa min(30 MB, `LUU_TRU_TOI_DA_MB`) | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:262-270`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:135` |
| 80 | GET | `/api/v1/buoi-hoc/{id}/bai-hoc-code` | L + Can(diem_danh:update) | gọi web học code, giữ cache 5 phút | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:272`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:69` |
| 81 | POST | `/api/v1/ghi-danh` | L + Can(lop_lich:create) | không thấy `KiemTraLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:281` |
| 82 | POST | `/api/v1/ghi-danh/nhieu` | L + Can(lop_lich:create) | kết quả từng em | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:286` |
| 83 | POST | `/api/v1/ghi-danh/{id}/chuyen-lop` | L + Can(lop_lich:update) | `KiemTraLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:290`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:141` |
| 84 | PUT | `/api/v1/ghi-danh/{id}/trang-thai` | L + Can(lop_lich:update) | `KiemTraLop` | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:297`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:172` |
| 85 | DELETE | `/api/v1/ghi-danh/{id}` | L + Can(lop_lich:delete) | `KiemTraLop`; có thanh toán → đổi sang Nghỉ | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:314`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:159` |
| 86 | GET | `/api/v1/ghi-danh/{id}/thanh-toan` | L + Can(hoc_phi:view) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:321` |
| 87 | GET | `/api/v1/ghi-danh/{id}/cong-no` | L + Can(hoc_phi:view) | — | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:325` |

### 4.4. Đánh giá, tài chính, báo cáo, lương (`DanhGiaEndpoints.cs`, `TaiChinhEndpoints.cs`, `BaoCaoEndpoints.cs`, `TruLuongEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 88 | GET | `/api/v1/danh-gia` | L + Can(lo_trinh:view) | lọc `LopIds` | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:16`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:53` |
| 89 | POST | `/api/v1/danh-gia` | L + Can(lo_trinh:create) | `KiemTraLop` | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:20`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:13` |
| 90 | PUT | `/api/v1/danh-gia/{id}` | L + Can(lo_trinh:update) | `KiemTraLop` | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:24`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:80` |
| 91 | DELETE | `/api/v1/danh-gia/{id}` | L + Can(lo_trinh:update) | `KiemTraLop` | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:30`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:102` |
| 92 | POST | `/api/v1/danh-gia/bao-cao-tien-do` | L + Can(lo_trinh:update) | học viên phải thuộc lớp mình; gửi thông báo cho phụ huynh | `qldt/src/CodeDream.Api/Endpoints/DanhGiaEndpoints.cs:36`, `qldt/src/CodeDream.Api/Services/DanhGiaService.cs:108-114` |
| 93 | POST | `/api/v1/thanh-toan` | L + Can(hoc_phi:create) | ghi người thu | `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:16` |
| 94 | POST | `/api/v1/thanh-toan/hoan` | L + Can(hoc_phi:update) | — | `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:20` |
| 95 | GET | `/api/v1/cong-no` | L + Can(hoc_phi:view) | `PhamViLop`; `?chi_con_no=true` | `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:24` |
| 96 | POST | `/api/v1/cong-no/nhac-phi` | L + Can(hoc_phi:update) | gửi thông báo trong app | `qldt/src/CodeDream.Api/Endpoints/TaiChinhEndpoints.cs:30` |
| 97 | GET | `/api/v1/bao-cao/tong-quan` | L + Can(bao_cao:view) | `PhamViLop` | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:17` |
| 98 | GET | `/api/v1/bao-cao/tuyen-sinh` | **[Sale]** L + Can(bao_cao:view) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:25` |
| 99 | GET | `/api/v1/bao-cao/doanh-thu` | L + Can(hoc_phi:view) | `?tu=&den=` | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:29` |
| 100 | GET | `/api/v1/bao-cao/van-hanh` | L + Role(admin, quan_ly) | quản lý theo `LopIds` | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:36`, `qldt/src/CodeDream.Api/Services/VanHanhService.cs:16` |
| 101 | GET | `/api/v1/bao-cao/luong-gv` | L + Role(admin) | `?thang=&giao_vien_id=` | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:43` |
| 102 | GET | `/api/v1/bao-cao/luong-nhan-vien` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:50` |
| 103 | GET | `/api/v1/bao-cao/tra-luong/{id}` | L + Role(admin) | trả số TK + mã VietQR | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:60`, `qldt/src/CodeDream.Api/Services/TraLuongService.cs:22` |
| 104 | POST | `/api/v1/bao-cao/tra-luong/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:64` |
| 105 | DELETE | `/api/v1/bao-cao/tra-luong/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:68` |
| 106 | GET | `/api/v1/bao-cao/khoan-cong` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:75` |
| 107 | POST | `/api/v1/bao-cao/khoan-cong` | L + Role(admin) | service kiểm lại admin | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:79`, `qldt/src/CodeDream.Api/Services/CongLuongService.cs:20` |
| 108 | PUT | `/api/v1/bao-cao/khoan-cong/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:83` |
| 109 | DELETE | `/api/v1/bao-cao/khoan-cong/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:87` |
| 110 | PUT | `/api/v1/bao-cao/luong-gv/{id}/don-gia` | L + Role(admin) | đơn giá ≥ 0 | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:93` |
| 111 | GET | `/api/v1/bao-cao/phan-hoi-luong` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:103` |
| 112 | PUT | `/api/v1/bao-cao/phan-hoi-luong/{id}/da-xem` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:109` |
| 113 | PUT | `/api/v1/bao-cao/phan-hoi-luong/{id}/da-sua` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:116` |
| 114 | PUT | `/api/v1/bao-cao/phan-hoi-luong/{id}/dong` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:122` |
| 115 | GET | `/api/v1/bao-cao/tai-chinh` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:128` |
| 116 | GET | `/api/v1/bao-cao/thu` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:134` |
| 117 | GET | `/api/v1/luong-cua-toi` | L + Role(giao_vien, admin) (+sale khi bật Sale) | dữ liệu của chính mình | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:146`, `:144` |
| 118 | POST | `/api/v1/luong-cua-toi/xac-nhan` | như #117 | body lỗi → tháng này | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:160` |
| 119 | POST | `/api/v1/luong-cua-toi/phan-hoi` | như #117 | bắt buộc `noi_dung` | `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:170` |
| 120 | GET | `/api/v1/tru-luong/loi` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:20` |
| 121 | PUT | `/api/v1/tru-luong/loi/{ma}` | L + Role(admin) | tối đa 20 mức, 1440 phút, mỗi mức ≤ 100 000 000 đ | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:22`, `qldt/src/CodeDream.Api/Services/LuatTruLuong.cs:12-14` |
| 122 | POST | `/api/v1/tru-luong/tinh-lai` | L + Role(admin) | khoảng ≤ 62 ngày | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:25`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:348` |
| 123 | GET | `/api/v1/tru-luong/khoan` | L + Role(admin, quan_ly) | quản lý: lớp mình quản lý | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:28`, `qldt/src/CodeDream.Api/Services/TruLuongService.cs:196-200` |
| 124 | POST | `/api/v1/tru-luong/khoan` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:32` |
| 125 | PUT | `/api/v1/tru-luong/khoan/{id}/mien` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:35` |
| 126 | PUT | `/api/v1/tru-luong/khoan/{id}/bo-mien` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:38` |
| 127 | DELETE | `/api/v1/tru-luong/khoan/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:41` |
| 128 | GET | `/api/v1/gv-vao-lop` | L + Role(admin, quan_ly) | quản lý: lớp mình | `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:48`, `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:364-367` |

### 4.5. Vận hành nội bộ (`CoSoGiamSatEndpoints.cs`, `PhanBoQuanLyEndpoints.cs`, `DonNghiGvEndpoints.cs`, `DonTuEndpoints.cs`, `CongViecEndpoints.cs`, `GopYEndpoints.cs`, `TienIchEndpoints.cs` phần nhật ký & lịch trống, `NhapEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 129 | GET | `/api/v1/co-so` | L + NV | — | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:17` |
| 130 | POST | `/api/v1/co-so` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:19` |
| 131 | PUT | `/api/v1/co-so/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:23` |
| 132 | DELETE | `/api/v1/co-so/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:29` |
| 133 | GET | `/api/v1/giam-sat` | L + Role(admin, quan_ly) | quản lý: GV/TG của lớp mình | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:40`, `qldt/src/CodeDream.Api/Services/GiamSatService.cs:20-30` |
| 134 | POST | `/api/v1/giam-sat` | L + Role(admin, quan_ly) | quản lý: lớp mình | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:46`, `qldt/src/CodeDream.Api/Services/GiamSatService.cs:107` |
| 135 | PUT | `/api/v1/giam-sat/{id}` | L + Role(admin, quan_ly) | phạm vi như trên | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:49`, `qldt/src/CodeDream.Api/Services/GiamSatService.cs:141` |
| 136 | DELETE | `/api/v1/giam-sat/{id}` | L + Role(admin, quan_ly) | phạm vi như trên | `qldt/src/CodeDream.Api/Endpoints/CoSoGiamSatEndpoints.cs:55` |
| 137 | GET | `/api/v1/phan-bo-quan-ly` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/PhanBoQuanLyEndpoints.cs:17` |
| 138 | PUT | `/api/v1/phan-bo-quan-ly/so-lop-toi-da` | L + Role(admin, quan_ly) | handler chỉ cho admin | `qldt/src/CodeDream.Api/Endpoints/PhanBoQuanLyEndpoints.cs:19-21` |
| 139 | GET | `/api/v1/phan-bo-quan-ly/goi-y-chia-deu` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/PhanBoQuanLyEndpoints.cs:26` |
| 140 | POST | `/api/v1/phan-bo-quan-ly/chia-deu` | L + Role(admin, quan_ly) | không giới hạn lớp của quản lý | `qldt/src/CodeDream.Api/Endpoints/PhanBoQuanLyEndpoints.cs:28`, `qldt/src/CodeDream.Api/Services/PhanBoQuanLyService.cs:113-139` |
| 141 | PUT | `/api/v1/phan-bo-quan-ly/lop/{id}` | L + Role(admin, quan_ly) | không giới hạn lớp của quản lý | `qldt/src/CodeDream.Api/Endpoints/PhanBoQuanLyEndpoints.cs:34`, `qldt/src/CodeDream.Api/Services/PhanBoQuanLyService.cs:110-111` |
| 142 | GET | `/api/v1/don-nghi-gv` | L | admin tất cả; QL/GV theo phạm vi; khác 403 | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:17`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:46-52` |
| 143 | GET | `/api/v1/don-nghi-gv/lop-cua-toi` | L + Role(giao_vien, tro_giang) | — | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:20` |
| 144 | GET | `/api/v1/don-nghi-gv/lop/{id}/buoi-sap-toi` | L + Role(giao_vien, tro_giang) | — | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:23` |
| 145 | POST | `/api/v1/don-nghi-gv` | L + Role(giao_vien, tro_giang) | xét trùng trong 56 ngày | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:26`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:22` |
| 146 | PUT | `/api/v1/don-nghi-gv/{id}/huy` | L | kiểm trong service | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:30` |
| 147 | GET | `/api/v1/don-nghi-gv/{id}/giao-vien-ranh` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:33` |
| 148 | PUT | `/api/v1/don-nghi-gv/{id}/duyet` | L + Role(admin, quan_ly) | QL không tự duyệt đơn mình; phải phụ trách lớp | `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:36`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:274-281` |
| 149 | GET | `/api/v1/don-tu` | L | chỉ nhân sự (vai trò khác PH/HS; trợ giảng được) | `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:17`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:20`, `:26` |
| 150 | GET | `/api/v1/don-tu/nhan-su` | L | chỉ nhân sự; trả danh sách nhân sự đang hoạt động | `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:20`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:56-60` |
| 151 | POST | `/api/v1/don-tu` | L | chỉ nhân sự | `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:22` |
| 152 | PUT | `/api/v1/don-tu/{id}/huy` | L | chỉ người tạo (lọc `NguoiTaoId == user`) | `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:25`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:163-165` |
| 153 | PUT | `/api/v1/don-tu/{id}/duyet` | L + Role(admin, quan_ly) | quyền duyệt theo loại đơn (`LoaiDonTu.DuocDuyet`); từ chối phải có lý do; ghi chú ≤ 1000 ký tự | `qldt/src/CodeDream.Api/Endpoints/DonTuEndpoints.cs:28`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:30-31`, `:177-180` |
| 154 | GET | `/api/v1/cong-viec` | L | chỉ nhân sự | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:18`, `qldt/src/CodeDream.Api/Services/CongViecService.cs:26` |
| 155 | GET | `/api/v1/cong-viec/nhan-su` | L | chỉ nhân sự (dùng `DonTuService.NhanSu`) | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:20`, `qldt/src/CodeDream.Api/Services/DonTuService.cs:56-58` |
| 156 | POST | `/api/v1/cong-viec/cot` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:22` |
| 157 | PUT | `/api/v1/cong-viec/cot/{id}` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:25` |
| 158 | DELETE | `/api/v1/cong-viec/cot/{id}` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:28` |
| 159 | PUT | `/api/v1/cong-viec/cot/{id}/di-chuyen` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:34` |
| 160 | POST | `/api/v1/cong-viec/the` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:37` |
| 161 | PUT | `/api/v1/cong-viec/the/{id}` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:40` |
| 162 | DELETE | `/api/v1/cong-viec/the/{id}` | L + Role(admin, quan_ly) | — | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:43` |
| 163 | PUT | `/api/v1/cong-viec/the/{id}/di-chuyen` | L | người được giao thẻ hoặc admin/QL | `qldt/src/CodeDream.Api/Endpoints/CongViecEndpoints.cs:49`, `qldt/src/CodeDream.Api/Services/CongViecService.cs:200` |
| 164 | POST | `/api/v1/gop-y` | L + NS | — | `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:24` |
| 165 | GET | `/api/v1/gop-y/cua-toi` | L + NS | — | `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:25` |
| 166 | GET | `/api/v1/gop-y` | L + NS + Role(admin) | `?trang_thai=` | `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:28` |
| 167 | GET | `/api/v1/gop-y/dem-moi` | L + NS + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:29` |
| 168 | PUT | `/api/v1/gop-y/{id}` | L + NS + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:30` |
| 169 | GET | `/api/v1/nhat-ky` | L + Role(admin) | lọc người, bảng, hành động, đối tượng, ngày, từ khoá; phân trang | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:22` |
| 170 | GET | `/api/v1/lich-trong` | L + Role(admin, quan_ly) | `so_tuan` mặc định 8, tối đa 26 | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:39`, `qldt/src/CodeDream.Api/Services/LichTrongService.cs:16` |
| 171 | POST | `/api/v1/nhap/{loai}` | L + NV | `loai`: hoc-vien (hoc_vien:create), giao-vien/nhan-su (admin), lop-hoc (lop_lich:create); file ≤ 5 MB, ≤ 2000 dòng; `?xac_nhan=1` mới ghi; kết quả nhập học viên chứa tài khoản + mật khẩu học code | `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:16`, `:16-36`, `qldt/src/CodeDream.Api/Services/NhapDuLieuService.cs:21-48`, `:160` |

### 4.6. Thông báo, cổng phụ huynh/học sinh (`ThongBaoEndpoints.cs`, `CongPhEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 172 | GET | `/api/v1/thong-bao` | L | của chính mình; phân trang | `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:15` |
| 173 | GET | `/api/v1/thong-bao/chua-doc` | L | — | `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:22` |
| 174 | PUT | `/api/v1/thong-bao/doc-tat-ca` | L | — | `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:25` |
| 175 | PUT | `/api/v1/thong-bao/{id}/da-doc` | L | — | `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:31` |
| 176 | POST | `/api/v1/thiet-bi` | L | lưu `fcm_token`, `nen_tang` (push FCM mới là stub ghi log) | `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:37`, `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:124-129` |
| 177 | GET | `/api/v1/cong-ph/con` | L | con của tài khoản / chính học sinh | `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:16`, `qldt/src/CodeDream.Api/Services/CongPhService.cs:38` |
| 178 | GET | `/api/v1/cong-ph/con/{hvId}/lich` | L | `KiemTraQuyen` quan hệ | `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:18`, `qldt/src/CodeDream.Api/Services/CongPhService.cs:32-35` |
| 179 | GET | `/api/v1/cong-ph/con/{hvId}/diem-danh` | L | như trên | `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:26` |
| 180 | GET | `/api/v1/cong-ph/con/{hvId}/tien-do` | L | như trên | `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:29` |
| 181 | GET | `/api/v1/cong-ph/con/{hvId}/hoc-phi` | L | như trên | `qldt/src/CodeDream.Api/Endpoints/CongPhEndpoints.cs:32` |

### 4.7. Lưu trữ file & Google Drive (`LuuTruEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 182 | GET | `/api/v1/luu-tru` | L + NS | `BoLoc` theo lớp; `?thu_muc_id=&tim=` | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:37` |
| 183 | GET | `/api/v1/luu-tru/cau-hinh` | L + Role(admin) | không trả khoá bí mật | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:59` |
| 184 | PUT | `/api/v1/luu-tru/cau-hinh` | L + Role(admin) | chế độ: máy chủ / Drive / cả hai | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:60` |
| 185 | PUT | `/api/v1/luu-tru/cau-hinh/drive` | L + Role(admin) | khoá dịch vụ mã hoá Data Protection | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:64`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:145` |
| 186 | POST | `/api/v1/luu-tru/cau-hinh/drive/kiem-tra` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:69` |
| 187 | GET | `/api/v1/luu-tru/hang-doi-drive` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:73` |
| 188 | POST | `/api/v1/luu-tru/hang-doi-drive/gui-lai` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:74` |
| 189 | POST | `/api/v1/luu-tru/hang-doi-drive/{id}/gui-lai` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:79` |
| 190 | POST | `/api/v1/luu-tru/hang-doi-drive/{id}/luu-may-chu` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:84` |
| 191 | DELETE | `/api/v1/luu-tru/hang-doi-drive/{id}` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:86` |
| 192 | GET | `/api/v1/luu-tru/thu-muc` | L + NS | `BoLoc` | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:92` |
| 193 | POST | `/api/v1/luu-tru/thu-muc` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:99` |
| 194 | POST | `/api/v1/luu-tru/tai-len` | L + Role(admin) | multipart `files`; tổng ≤ `LUU_TRU_TOI_DA_MB` + 1 MB; không giới hạn đuôi file | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:103`, `:179-198` |
| 195 | GET | `/api/v1/luu-tru/{id}/tai-xuong` | L + NS | `BoLoc`; `nosniff`; hỗ trợ Range | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:112-118` |
| 196 | POST | `/api/v1/luu-tru/{id}/ma-tai-xuong` | L + NS | mã ngẫu nhiên 128 bit, hạn 10 phút, lưu trong bộ nhớ | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:120`, `:18-19`, `:120-132` |
| 197 | GET | `/api/v1/luu-tru/tai/{ma}` | **CK** (ai có mã) | mã hết hạn → 410; `no-store` | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:135-143` |
| 198 | PUT | `/api/v1/luu-tru/{id}/doi-ten` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:145` |
| 199 | PUT | `/api/v1/luu-tru/{id}/di-chuyen` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:151` |
| 200 | DELETE | `/api/v1/luu-tru/{id}` | L + Role(admin) | vào thùng rác | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:157` |
| 201 | GET | `/api/v1/luu-tru/thung-rac` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:163` |
| 202 | POST | `/api/v1/luu-tru/{id}/khoi-phuc` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:165` |
| 203 | DELETE | `/api/v1/luu-tru/{id}/vinh-vien` | L + Role(admin) | xoá file nội dung trên đĩa; bản ghi `tep_luu_tru` gọi `RemoveRange` nhưng `AppDb` đổi mọi `Remove` thành xoá mềm → **siêu dữ liệu (tên file…) vẫn còn** với `deleted_at` | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:168`, `qldt/src/CodeDream.Api/Services/LuuTruService.cs:200-207`, `:452`, `qldt/src/CodeDream.Api/Data/AppDb.cs:797-801` |

### 4.8. Zalo OA (`TienIchEndpoints.cs`, nhóm `/zalo`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 204 | GET | `/api/v1/zalo/trang-thai` | L + Role(admin) | trả URL callback/webhook | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:57` |
| 205 | PUT | `/api/v1/zalo/cau-hinh` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:59` |
| 206 | POST | `/api/v1/zalo/ket-noi` | L + Role(admin) | OAuth PKCE | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:65`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:97-104` |
| 207 | POST | `/api/v1/zalo/ngat-ket-noi` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:68` |
| 208 | DELETE | `/api/v1/zalo/cau-hinh` | L + Role(admin) | xoá mọi khoá `zalo_*` | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:74`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:153` |
| 209 | GET | `/api/v1/zalo/phu-huynh` | L + Role(admin) | phân trang | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:80` |
| 210 | POST | `/api/v1/zalo/phu-huynh/{id}/ma-lien-ket` | L + Role(admin) | mã hạn 7 ngày | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:87`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:32` |
| 211 | DELETE | `/api/v1/zalo/phu-huynh/{id}/lien-ket` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:89` |
| 212 | POST | `/api/v1/zalo/phu-huynh/{id}/gui-thu` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:95` |
| 213 | GET | `/api/v1/zalo/tin-nhan` | L + Role(admin) | lịch sử tin | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:101` |
| 214 | GET | `/api/v1/zalo/lien-ket` | L + Role(admin) | gộp theo học sinh (em, bố, mẹ) | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:109` |
| 215 | POST | `/api/v1/zalo/hoc-sinh/{id}/gui-thu` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:116` |
| 216 | GET | `/api/v1/zalo/giao-vien` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:123` |
| 217 | POST | `/api/v1/zalo/giao-vien/{id}/ma-lien-ket` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:130` |
| 218 | DELETE | `/api/v1/zalo/giao-vien/{id}/lien-ket` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:132` |
| 219 | POST | `/api/v1/zalo/giao-vien/{id}/gui-thu` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:138` |
| 220 | GET | `/api/v1/zalo/hoc-sinh` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:145` |
| 221 | POST | `/api/v1/zalo/hoc-sinh/{id}/ma-lien-ket` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:152` |
| 222 | DELETE | `/api/v1/zalo/hoc-sinh/{id}/lien-ket` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:154` |
| 223 | GET | `/api/v1/zalo/nhac-tu-dong` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:161` |
| 224 | PUT | `/api/v1/zalo/nhac-tu-dong` | L + Role(admin) | mẫu ≤ 1500 ký tự, ≤ 50 bài | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:163`, `qldt/src/CodeDream.Api/Services/LuatNhac.cs:14` |
| 225 | GET | `/api/v1/zalo/nhac-tu-dong/xem-truoc` | L + Role(admin) | — | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:166` |
| 226 | GET | `/api/v1/zalo/nhac-tu-dong/lich-su` | L + Role(admin) | phân trang | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:168` |
| 227 | GET | `/api/v1/zalo/callback` | **CK** | `?code=&state=` (OAuth) | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175` |
| 228 | POST | `/api/v1/zalo/webhook` | **CK** + chữ ký `X-ZEvent-Signature` | sai chữ ký → 401 | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181-187` |

### 4.9. Tích hợp (máy chủ ↔ máy chủ)

Nhóm `/tich-hop/hoc-code` — gọi bởi web học code HocCode và lớp học online HocOnline (`TenThaoTac` gán nguồn "Lớp học online (tích hợp)" cho `/buoi/...`, "Web học code (tích hợp)" cho phần còn lại — `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:168-173`).

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm / dữ liệu trả | Nguồn |
|---|---|---|---|---|---|
| 229 | GET | `/api/v1/tich-hop/hoc-code/hoc-sinh/{id}` | K-HC | `{id}` = user id; trả học viên (id, họ tên, trường), lớp đang học, `muc_hoc_code` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-79` |
| 230 | GET | `/api/v1/tich-hop/hoc-code/nguoi-day/{id}/lop` | K-HC | lớp chưa hoàn thành mà người đó là GV/trợ giảng/quản lý (admin: mọi lớp chưa hoàn thành) + lớp có buổi người đó dạy thay từ hôm qua tới hết ngày mai; kèm học viên đang học (id, họ tên, user id, ngày sinh, trường, **tài khoản & mật khẩu học code rõ**) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:82-136`, `:87-91`, `:97-111`, `:120` |
| 231 | POST | `/api/v1/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau` | K-HC | tên đăng nhập + SĐT bố/mẹ; giới hạn 5/30 phút | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:139` |
| 232 | POST | `/api/v1/tich-hop/hoc-code/hoc-sinh/doi-mat-khau` | K-HC | tin `user_id` do web học code gửi; phải đúng mật khẩu cũ | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:147` |
| 233 | POST | `/api/v1/tich-hop/hoc-code/hoc-sinh/tim-tai-khoan` | K-HC | họ tên + SĐT bố/mẹ → tên đăng nhập | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:155` |
| 234 | GET | `/api/v1/tich-hop/hoc-code/lop/{id}/buoi` | K-HC | `?tu=&den=` ISO 8601 có lệch múi giờ; mặc định −1 ngày → +14 ngày; tối đa 62 ngày | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:162-181` |
| 235 | GET | `/api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh` | K-HC | buổi, học viên (id, họ tên), điểm danh, đơn báo nghỉ | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:184-205` |
| 236 | POST | `/api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online` | K-HC | luật `DiemDanhOnline.QuyetDinh`, không đè dòng do người ghi | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:208-213` |
| 237 | POST | `/api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop` | K-HC | ghi giờ vào lớp GV, sinh khoản trừ nếu muộn | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:216-221` |
| 238 | POST | `/api/v1/tich-hop/hoc-code/thong-bao` | K-HC | `nguoi_nhan_id`, `tieu_de` bắt buộc | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:224-231` |

Nhóm `/tich-hop/tuyen-sinh` — gọi bởi web tuyển sinh (không có mã trong repo); không phụ thuộc cờ `TinhNang.Sale` (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-17`).

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm / dữ liệu | Nguồn |
|---|---|---|---|---|---|
| 239 | GET | `/api/v1/tich-hop/tuyen-sinh/khoa-hoc` | K-TS | khoá đang mở, **kèm học phí** (không qua bộ lọc `AnLuongJson` vì là đối tượng ẩn danh), tuổi min/max, điểm test tối thiểu, tiên quyết | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:67-80` |
| 240 | GET | `/api/v1/tich-hop/tuyen-sinh/nguoi-dung/{id}` | K-TS | họ tên, trạng thái, vai trò, `duoc_tu_van` (admin/quan_ly/sale/le_tan_ke_toan + active) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:83`, `:22`, `:83-90` |
| 241 | POST | `/api/v1/tich-hop/tuyen-sinh/lead` | K-TS | TỪ CHỐI khi: tên rỗng/>150, SĐT không phải VN 10–11 số, tuổi ngoài 3–80, điểm ngoài 0–100, mã phiên >64; các trường khác bị CẮT bớt (PH 150, địa chỉ 300, trình độ 2000, quan tâm 200, ghi chú 4000); trùng mã phiên → cập nhật lead cũ (kể cả khôi phục lead đã xoá mềm khi có kết quả test) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:93-164`, `:113-121`, `:244-255` |
| 242 | GET | `/api/v1/tich-hop/tuyen-sinh/lead` | K-TS | phân trang; lọc trạng thái, nguồn, từ khoá (tên, SĐT, tên PH); trả SĐT, tuổi, địa chỉ | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:166-199` |
| 243 | GET | `/api/v1/tich-hop/tuyen-sinh/lead/{id}` | K-TS | chi tiết kèm kết quả test | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:201`, `:224-241` |
| 244 | PUT | `/api/v1/tich-hop/tuyen-sinh/lead/{id}` | K-TS | trạng thái hợp lệ; gán `sale_id` = `nguoi_id` nếu lead chưa ai nhận (không kiểm vai trò người đó) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:203-221` |

### 4.10. CRM nội bộ — chỉ khi bật Sale (`CrmEndpoints.cs`)

| # | PT | Đường dẫn | Bảo vệ | Kiểm tra thêm | Nguồn |
|---|---|---|---|---|---|
| 245 | GET | `/api/v1/crm/leads` | [Sale] L + Can(crm:view) | phân trang | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:16` |
| 246 | POST | `/api/v1/crm/leads` | [Sale] L + Can(crm:create) | — | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:29` |
| 247 | GET | `/api/v1/crm/leads/{id}` | [Sale] L + Can(crm:view) | — | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:33` |
| 248 | PUT | `/api/v1/crm/leads/{id}` | [Sale] L + Can(crm:update) | — | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:37` |
| 249 | DELETE | `/api/v1/crm/leads/{id}` | [Sale] L + Can(crm:update) | — | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:43` |
| 250 | POST | `/api/v1/crm/leads/{id}/chot` | [Sale] L + Can(crm:update) | chốt lead thành học viên | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:49` |
| 251 | GET | `/api/v1/crm/pheu` | [Sale] L + Can(crm:view) | — | `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:59` |

Kiểm đếm: #0 + #1–#251 = 252 lời gọi Map. Route [Sale]: #98, #245–#251 (8 route).

### 4.11. Route công khai / không JWT (tóm tắt)

| Đường dẫn | Lớp bảo vệ thay thế | Nguồn |
|---|---|---|
| `GET /health` | không | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:10` |
| `POST /api/v1/auth/login`, `POST /api/v1/auth/quen-mat-khau` | không (quên MK: 5/15 phút/IP) | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:18`, `:31` |
| `GET /api/v1/luu-tru/tai/{ma}` | mã 128 bit, hạn 10 phút | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:135` |
| `GET /api/v1/zalo/callback` | `state` OAuth | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175` |
| `POST /api/v1/zalo/webhook` | chữ ký Zalo | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181` |
| `/api/v1/tich-hop/hoc-code/*` (10 route) | khoá `TICH_HOP_HOC_CODE_KEY` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51` |
| `/api/v1/tich-hop/tuyen-sinh/*` (6 route) | khoá `TICH_HOP_TUYEN_SINH_KEY` | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55` |

## 5. Tích hợp ra ngoài (QLĐT gọi đi) và phụ thuộc ngoài

| Đích | Lời gọi | Xác thực | Thời gian chờ / cache | Nguồn |
|---|---|---|---|---|
| Web học code | `POST {HOC_CODE_URL}/api/tich-hop/qldt/tien-do-bai` | `X-Tich-Hop-Key` | 10 giây | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:27-40` |
| Web học code | `GET {HOC_CODE_URL}/api/tich-hop/qldt/bai` | `X-Tich-Hop-Key` | 8 giây; giữ danh sách 5 phút | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:69`, `:85-94` |
| Web học code | `GET {HOC_CODE_URL}/api/tich-hop/qldt/chuong` | `X-Tich-Hop-Key` | 5 giây | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:37-49` |
| Link gửi qua Zalo | `{HOC_CODE_PUBLIC_URL}/bai.html?id=...` | — | — | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:144` |
| Lớp học online | Link cố định `{HOC_ONLINE_URL}/lop/{lopId}` (chỉ tạo link, không gọi API) | — | — | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:42` |
| Zalo OAuth | `https://oauth.zaloapp.com/v4/oa/permission`, `/access_token` (PKCE) | app id/secret | 10 giây | `qldt/src/CodeDream.Api/Services/ZaloService.cs:27`, `:97-104`, `:794`, `:841` |
| Zalo OpenAPI | `{ZALO_OPENAPI_URL mặc định https://openapi.zalo.me}/v3.0/oa/message/cs`, `/v2.0/oa/getoa` | access token | 10 giây | `qldt/src/CodeDream.Api/Services/ZaloService.cs:30`, `:489`, `:675`, `:818` |
| Google Drive | Google.Apis.Drive.v3, tài khoản dịch vụ | khoá JSON (mã hoá Data Protection) | thử lại 30 giây × 2ⁿ, tối đa 1 giờ, 10 lần | `qldt/src/CodeDream.Api/Services/DriveApi.cs:101-116`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:40-56` |
| Firebase Cloud Messaging | **Stub** — chỉ ghi log | — | — | `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:124-129` |
| PostgreSQL | Npgsql, pool tối đa 25, múi giờ `Asia/Ho_Chi_Minh`, SSL theo `DB_SSLMODE` | `DB_USER`/`DB_PASSWORD` | — | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:93-95` |

## 6. Kho dữ liệu

### 6.1. Các kho

| Kho | Nội dung | Nguồn |
|---|---|---|
| PostgreSQL `DB_NAME` (mặc định `codedream_qldt`) | 44 bảng thực thể + 2 bảng nối + `__EFMigrationsHistory` | `qldt/src/CodeDream.Api/Data/AppDb.cs:20-63`, `:115`, `:144` |
| Thư mục `LUU_TRU_DIR` (mặc định `du-lieu/luu-tru`) | Nội dung file kho lưu trữ, tên file = id (32 hex) chia thư mục theo 2 ký tự đầu; chặn đi ra ngoài thư mục gốc | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76`, `qldt/src/CodeDream.Api/Services/LuuTruService.cs:103`, `:438-446` |
| Thư mục `KHOA_BAO_VE_DIR` (mặc định `du-lieu/khoa-bao-ve`) | Khoá Data Protection; mất thì phải nhập lại khoá Drive | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:29-33`, `:77` |
| `du-lieu/sao-luu/link-hoc-*.json` | Sao lưu link học cũ khi gán link học online | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:44-50` |
| Google Drive (tuỳ chọn) | File đánh giá / ảnh video lớp, theo chế độ lưu | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:58-70` |
| Bộ nhớ tiến trình | Mã tải xuống (10 phút), bộ đếm giới hạn quên/đổi mật khẩu, cache danh sách bài học code 5 phút | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:18-19`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:23-31`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:69` |

### 6.2. Quy ước chung của bảng

| Quy ước | Hành vi | Nguồn |
|---|---|---|
| Khoá chính | UUID, sinh ở ứng dụng | `qldt/src/CodeDream.Shared/Models/Base.cs:8`, `qldt/src/CodeDream.Api/Data/AppDb.cs:728` |
| Mốc thời gian | `created_at`, `updated_at` tự đặt theo giờ VN | `qldt/src/CodeDream.Api/Data/AppDb.cs:782-805` |
| Xoá mềm | `Remove` bị đổi thành đặt `deleted_at`; bộ lọc toàn cục `deleted_at IS NULL` | `qldt/src/CodeDream.Api/Data/AppDb.cs:730`, `:797-802` |
| Xoá cứng (bỏ qua xoá mềm) | Chỉ thấy 3 chỗ: (1) SQL `DELETE FROM diem_danh` khi bỏ trạng thái điểm danh; (2) `ExecuteDeleteAsync` ghi danh cũ đã xoá mềm khi ghi danh lại cùng lớp; (3) `TRUNCATE` khi chạy `seed` không `--giu`. `RemoveRange` thường (kể cả "xoá vĩnh viễn" kho lưu trữ) vẫn thành xoá mềm; riêng file nội dung lưu trữ bị `File.Delete` | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:226-229`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:89-91`, `qldt/src/CodeDream.Api/Data/SeedDemo.cs:46-56`, `qldt/src/CodeDream.Api/Services/LuuTruService.cs:200-207`, `:452` |
| Tên cột | snake_case tự động | `qldt/src/CodeDream.Api/Data/AppDb.cs:715-721` |

### 6.3. Bảng chính và trường dữ liệu cá nhân

| Bảng | Thực thể | Trường dữ liệu cá nhân / nhạy cảm | Nguồn mô hình | Nguồn bảng |
|---|---|---|---|---|
| `nguoi_dung` | `NguoiDung` (nhân sự, PH, HS dùng chung) | họ tên, SĐT, email, ngày sinh, giới tính, địa chỉ, nơi công tác, bằng cấp, ngân hàng, **số tài khoản**, chủ TK, `mat_khau` (bcrypt), **`mat_khau_ban_dau` (rõ)**, Zalo user id, đơn giá lương | `qldt/src/CodeDream.Shared/Models/User.cs:37-110` | `qldt/src/CodeDream.Api/Data/AppDb.cs:85` |
| `anh_qr_ngan_hang` | `AnhQrNganHang` | ảnh QR chuyển khoản (data URL) | `qldt/src/CodeDream.Shared/Models/User.cs:113-117` | `qldt/src/CodeDream.Api/Data/AppDb.cs:331` |
| `vai_tro`, `nguoidung_vaitro` | `VaiTro` | — | `qldt/src/CodeDream.Shared/Models/User.cs:120-132` | `qldt/src/CodeDream.Api/Data/AppDb.cs:75`, `:115` |
| `hoc_vien` | `HocVien` | **trẻ em**: họ tên, ngày sinh, ngày vào, giới tính, trường, SĐT, email, ghi chú, tài khoản học code, **`mat_khau_hoc_code` (rõ)**, Zalo user id | `qldt/src/CodeDream.Shared/Models/Student.cs:18-81` | `qldt/src/CodeDream.Api/Data/AppDb.cs:121` |
| `phu_huynh`, `hocvien_phuhuynh` | `PhuHuynh` | họ tên, SĐT, email, quan hệ (bố/mẹ/giám hộ), Zalo user id | `qldt/src/CodeDream.Shared/Models/Student.cs:84-115` | `qldt/src/CodeDream.Api/Data/AppDb.cs:144`, `:150` |
| `lead` | `Lead` | tên học viên tiềm năng, tên PH, SĐT, email, tuổi, địa chỉ, trình độ, điểm & kết quả test | `qldt/src/CodeDream.Shared/Models/Crm.cs:28-73` | `qldt/src/CodeDream.Api/Data/AppDb.cs:294` |
| `khoa_hoc`, `co_so` | `KhoaHoc`, `CoSo` | học phí (thông tin kinh doanh) | `qldt/src/CodeDream.Shared/Models/Course.cs:6-101` | `qldt/src/CodeDream.Api/Data/AppDb.cs:165`, `:379` |
| `lop_hoc`, `buoi_hoc`, `buoi_hoc_giao_vien` | `LopHoc`, `BuoiHoc`, `BuoiHocGiaoVien` | lịch, link học, link Zalo lớp | `qldt/src/CodeDream.Shared/Models/Course.cs:185-355` | `qldt/src/CodeDream.Api/Data/AppDb.cs:182`, `:212`, `:236` |
| `ghi_danh` | `GhiDanh` | học viên ↔ lớp | `qldt/src/CodeDream.Shared/Models/Course.cs:370-387` | `qldt/src/CodeDream.Api/Data/AppDb.cs:245` |
| `diem_danh` | `DiemDanh` | trạng thái, ghi chú, giờ vào của học viên | `qldt/src/CodeDream.Shared/Models/Operations.cs:40-54` | `qldt/src/CodeDream.Api/Data/AppDb.cs:255` |
| `thanh_toan` | `ThanhToan` | số tiền, phương thức, mã giao dịch | `qldt/src/CodeDream.Shared/Models/Operations.cs:74-92` | `qldt/src/CodeDream.Api/Data/AppDb.cs:265` |
| `bai_tap_danh_gia` | `BaiTapDanhGia` | nhận xét, điểm của học viên | `qldt/src/CodeDream.Shared/Models/Operations.cs:105-131` | `qldt/src/CodeDream.Api/Data/AppDb.cs:278` |
| `danh_gia_buoi` | `DanhGiaBuoi` | đánh giá buổi, BTVN, ghi chú CSKH về học viên | `qldt/src/CodeDream.Shared/Models/Operations.cs:461-494` | `qldt/src/CodeDream.Api/Data/AppDb.cs:528` |
| `danh_gia_cuoi_khoa`, `phieu_danh_gia` | `DanhGiaCuoiKhoa`, `PhieuDanhGia` | kết quả, điểm, nhận xét, đề xuất về học viên | `qldt/src/CodeDream.Shared/Models/Operations.cs:510-526`, `qldt/src/CodeDream.Shared/Models/PhieuDanhGia.cs:17-28` | `qldt/src/CodeDream.Api/Data/AppDb.cs:494`, `:505` |
| `don_bao_nghi` | `DonBaoNghi` | lý do nghỉ của học viên | `qldt/src/CodeDream.Shared/Models/Operations.cs:143-162` | `qldt/src/CodeDream.Api/Data/AppDb.cs:346` |
| `thong_bao`, `thiet_bi` | `ThongBao`, `ThietBi` | nội dung thông báo; FCM token | `qldt/src/CodeDream.Shared/Models/Crm.cs:103-128` | `qldt/src/CodeDream.Api/Data/AppDb.cs:318`, `:338` |
| `zalo_tin_nhan`, `nhac_tu_dong` | `ZaloTinNhan`, `NhacTuDong` | Zalo user id, nội dung tin đã gửi PH/HS/GV | `qldt/src/CodeDream.Shared/Models/Operations.cs:339-371`, `:623-636` | `qldt/src/CodeDream.Api/Data/AppDb.cs:406`, `:419` |
| `nhat_ky_thao_tac` | `NhatKyThaoTac` | người, IP, đường dẫn, giá trị cũ/mới (jsonb) | `qldt/src/CodeDream.Shared/Models/Operations.cs:589-619` | `qldt/src/CodeDream.Api/Data/AppDb.cs:388-404` |
| `xac_nhan_luong`, `phan_hoi_luong_lich_su`, `tra_luong`, `khoan_cong_luong`, `khoan_tru_luong`, `loi_tru_luong`, `loi_giam_sat`, `gv_vao_lop`, `bac_giao_vien` | lương / phạt nhân sự | `tra_luong` chép **ngân hàng, số TK, chủ TK** người nhận | `qldt/src/CodeDream.Shared/Models/Operations.cs:197-266`, `:655-832`, `qldt/src/CodeDream.Shared/Models/BacGiaoVien.cs` | `qldt/src/CodeDream.Api/Data/AppDb.cs:357`, `:370`, `:440`, `:484`, `:598-672` |
| `don_xin_nghi_gv`, `don_xin_nghi_gv_buoi`, `don_tu`, `cot_cong_viec`, `the_cong_viec`, `gop_y` | hành chính nội bộ | lý do nghỉ của nhân sự | `qldt/src/CodeDream.Shared/Models/Operations.cs:408-458`, `:556-571`, `qldt/src/CodeDream.Shared/Models/HanhChinh.cs:77-168` | `qldt/src/CodeDream.Api/Data/AppDb.cs:458`, `:476`, `:514`, `:673-701` |
| `tep_luu_tru`, `thu_muc_lop_kho`, `tep_danh_gia_kho`, `hang_doi_kho_ngoai` | kho file | ảnh/video học viên, phiếu đánh giá PDF (nội dung ở đĩa/Drive) | `qldt/src/CodeDream.Shared/Models/LuuTru.cs:8-212` | `qldt/src/CodeDream.Api/Data/AppDb.cs:548-582` |
| `cau_hinh` | `CauHinh` (khoá–giá trị) | `zalo_app_secret`, `zalo_oa_secret`, `zalo_access_token`, `zalo_refresh_token`, `zalo_pkce` (**dạng rõ** — chỉ `DriveLuuTruService` dùng Data Protection, `ZaloService` không), `drive_khoa_secret` (mã hoá Data Protection); `so_lop_toi_da_moi_ql` (mặc định 15) | `qldt/src/CodeDream.Shared/Models/Operations.cs:283-331`, `:293`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:48`, `:145` | `qldt/src/CodeDream.Api/Data/AppDb.cs:541` |

### 6.4. Ẩn trường khi trả JSON

| Trường | Cơ chế | Nguồn |
|---|---|---|
| `NguoiDung.MatKhau`, `MatKhauBanDau`, Zalo, giới tính, địa chỉ, ngân hàng, số TK, chủ TK | `[JsonIgnore]` | `qldt/src/CodeDream.Shared/Models/User.cs:44-104` |
| `HocVien.MatKhauHocCode`, `TaiKhoanHocCode`, `UserId`, `ZaloUserId` | `[JsonIgnore(WhenWritingNull)]` — **vẫn trả ra khi có giá trị**; `GET /api/v1/hoc-vien`, `/hoc-vien/{id}` trả thực thể `HocVien` | `qldt/src/CodeDream.Shared/Models/Student.cs:34-43`, `qldt/src/CodeDream.Api/Services/HocVienService.cs:53`, `:71` |
| `HocVien.MucHocCodeThem*`, `ZaloMaLienKet` | `[JsonIgnore]` | `qldt/src/CodeDream.Shared/Models/Student.cs:49-74` |
| `luong_moi_buoi`, `don_gia_bac`, `hoc_phi` | `AnLuongJson` (admin / chính chủ) | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:89-121` |

## 7. Nhật ký thao tác

| Mục | Hành vi | Nguồn |
|---|---|---|
| Ghi khi nào | Mỗi `SaveChanges` có người đăng nhập hoặc có "nguồn" tích hợp; cùng transaction với thay đổi | `qldt/src/CodeDream.Api/Data/AppDb.cs:764-779`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:68-72`, `:155-165` |
| Không ghi | seed, việc chạy nền không người, thao tác `ExecuteUpdate`/SQL thô (trừ khi gọi `ThemNhatKy`) | `qldt/src/CodeDream.Api/Data/NhatKy.cs:11-14` |
| Bảng bỏ qua | `nhat_ky_thao_tac`, `thong_bao`, `thiet_bi`, `zalo_tin_nhan`, `hang_doi_kho_ngoai` | `qldt/src/CodeDream.Api/Data/NhatKy.cs:17` |
| Nội dung | mã thao tác (gộp theo request), tên thao tác, người, hành động (tạo/sửa/xoá/khôi phục/đăng nhập), bảng, id, tên đối tượng, thay đổi `[cũ, mới]` (chuỗi cắt 1000 ký tự), đường dẫn (≤300), IP | `qldt/src/CodeDream.Api/Data/NhatKy.cs:19-21`, `:94-131` |
| Che giá trị | `MatKhau`, `MatKhauBanDau`, `MatKhauHocCode`, `ZaloMaLienKet`, `AnhQrNganHang.DuLieu`, `CauHinh.GiaTri` có mã chứa secret/token/pkce → `••••••` | `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170` |
| KHÔNG che | Ví dụ: `SoTaiKhoan`, `NganHang`, SĐT, địa chỉ, ngày sinh — ghi nguyên giá trị cũ/mới | `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170` (danh sách che không có các trường này) |
| Đăng nhập | Ghi một dòng `dang_nhap` (ai, lúc nào, IP) | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:21-26` |
| Tên thao tác | Bảng tĩnh 143 khoá "PT /api/v1/…" (đối chiếu máy với 148 route POST/PUT/DELETE ở mục 4); 5 route ghi chưa có tên: `POST /api/v1/auth/quen-mat-khau`, `POST /api/v1/thiet-bi`, `POST /api/v1/tich-hop/hoc-code/hoc-sinh/tim-tai-khoan`, `PUT /api/v1/thong-bao/doc-tat-ca`, `PUT /api/v1/thong-bao/{id}/da-doc` | `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:11-156` |
| Nguồn tích hợp | tuyển sinh, lớp online, web học code, Zalo webhook | `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:168-173` |
| Xem | `GET /api/v1/nhat-ky` chỉ admin | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:22-33` |
| Thời hạn lưu | Không thấy cơ chế xoá/hết hạn nhật ký trong `NhatKyService` | `qldt/src/CodeDream.Api/Services/NhatKyService.cs` |

## 8. Dịch vụ nền

| Dịch vụ | Chu kỳ | Việc làm | Tắt | Nguồn |
|---|---|---|---|---|
| `NhacTuDongNen` | chờ 30 giây sau khởi động, rồi mỗi 1 phút | Nhắc lịch học, BTVN, lịch dạy, đánh giá cuối buổi qua Zalo OA (`NhacTuDongService.QuetVaGui`) | `NHAC_TU_DONG_TAT=1` hoặc tắt từng hành động ở trang Zalo | `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:9-43`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:53-54`, `:81` |
| `HangDoiDriveNen` | chờ 10 giây, rồi mỗi 30 giây (hoặc khi có tín hiệu) | Gửi file hàng đợi lên Google Drive, mỗi lượt 20 việc, tối đa 10 lần thử | — | `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:8-15`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:41-44` |
| Báo admin quên mật khẩu | `Task.Run` sau khi trả lời | gửi thông báo trong app | — | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:58-87` |

## 9. Cấu hình (chỉ tên khoá)

| Khoá | Mặc định trong code | Dùng ở | Có trong `.env.example` |
|---|---|---|---|
| `ENV_FILE` | — (chọn file .env) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:111-118` | không (biến điều khiển) |
| `APP_ENV` | `development` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:64` | có `qldt/src/CodeDream.Api/.env.example:9` |
| `APP_PORT` | `8080` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:65` | có `:10` |
| `DB_HOST`, `DB_PORT`, `DB_USER`, `DB_PASSWORD`, `DB_NAME`, `DB_SSLMODE` | localhost, 5432, postgres, postgres, codedream_qldt, disable | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:66-71` | có `:18-23` |
| `JWT_SECRET` | chuỗi mặc định công khai (chặn ở production) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:6`, `:72` | có `:26` |
| `JWT_EXPIRE_HOURS` | 24 | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:73` | có `:27` |
| `REFRESH_EXPIRE_DAYS` | — (code không đọc) | không dùng | có `:28` |
| `CORS_ORIGINS` | `*` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:74` | có `:12` |
| `PUBLIC_API_URL` | rỗng | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:75` | có `:14` |
| `LUU_TRU_DIR` | `du-lieu/luu-tru` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76` | có `:38` |
| `LUU_TRU_TOI_DA_MB` | 1024 (1 GB) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:27`, `:82` | có `:40` |
| `KHOA_BAO_VE_DIR` | `du-lieu/khoa-bao-ve` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:77` | có `:42` |
| `HOC_ONLINE_URL` | rỗng (tắt) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:78` | có `:57` |
| `HOC_CODE_URL` | `http://localhost:3100` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:40` | có `:47` |
| `HOC_CODE_PUBLIC_URL` | = `HOC_CODE_URL` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:80` | có `:49` |
| `NHAC_TU_DONG_TAT` | tắt khi `1`/`true` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:81` | có `:51` |
| `TICH_HOP_HOC_CODE_KEY` | rỗng = tắt nhóm tích hợp (503) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:53`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:27`, `:85` | có `:46` |
| `TICH_HOP_TUYEN_SINH_KEY` | rỗng = tắt nhóm tích hợp | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:57` | có `:61` |
| `ADMIN_NAME`, `ADMIN_PHONE`, `ADMIN_EMAIL`, `ADMIN_PASSWORD` | Quản trị viên, `admin`, admin@codedream.edu.vn, `admin123` | `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:78-86`, `qldt/src/CodeDream.Api/Services/HoSoService.cs:109` | có `:31-34` |
| `ZALO_OPENAPI_URL` | `https://openapi.zalo.me` | `qldt/src/CodeDream.Api/Services/ZaloService.cs:30` | **không** |
| `PHIEU_FONT_DIR` | — | `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:215` | **không** |

File cấu hình thật `qldt/src/CodeDream.Api/.env`, `.env.deepcode` có trên đĩa và bị git bỏ qua (`qldt/.gitignore:3`, `.gitignore:6`). DeepCode dùng `.env.deepcode` (cùng bộ khoá, `qldt/src/CodeDream.Api/.env.deepcode.example`).
Cấu hình lưu trong CSDL (bảng `cau_hinh`): khoá Zalo, nhắc tự động, chế độ lưu trữ, Drive (`qldt/src/CodeDream.Shared/Models/Operations.cs:296-331`).

## 10. Con số giới hạn

| Giới hạn | Giá trị | Nguồn |
|---|---|---|
| Phân trang | mặc định trang 1, 20 dòng; tối đa 200 dòng | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:60-69` |
| Upload kho lưu trữ / thư mục lớp | mỗi file ≤ `LUU_TRU_TOI_DA_MB` (mặc định 1024 MB); tổng request ≤ giới hạn + 1 MB | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:27`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:179-198` |
| Đuôi file vào thư mục lớp | ảnh png/jpg/jpeg/gif/webp/heic/heif/bmp, video mp4/mov/m4v/webm/avi/mkv/3gp, pdf | `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:19-24` |
| Ảnh đánh giá buổi | ≤ 30 MB (và ≤ `LUU_TRU_TOI_DA_MB`) | `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:135` |
| Import | file ≤ 5 MB; ≤ 2000 dòng | `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:12`, `qldt/src/CodeDream.Api/Services/NhapDuLieuService.cs:21` |
| Văn bản đánh giá | ≤ 4000 ký tự | `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:12`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:13` |
| Hạn gửi đánh giá buổi | 12 giờ | `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:16` |
| Ảnh QR ngân hàng | ≤ 2 800 000 ký tự | `qldt/src/CodeDream.Api/Services/HoSoService.cs:16` |
| Khung chương trình | ≤ 30 module, ≤ 300 buổi | `qldt/src/CodeDream.Api/Services/KhoaHocService.cs:75` |
| Quyền học code | ≤ 500 chương; mã ≤ 100 ký tự; ghi chú ≤ 500 | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:17` |
| Mức trừ lương | ≤ 20 mức; ≤ 1440 phút | `qldt/src/CodeDream.Api/Services/LuatTruLuong.cs:12-13` |
| Lịch trống | ≤ 26 tuần (mặc định 8) | `qldt/src/CodeDream.Api/Services/LichTrongService.cs:16`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:46` |
| Đơn nghỉ GV | xét trùng 56 ngày | `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:22` |
| Mẫu tin nhắc | ≤ 1500 ký tự; ≤ 50 bài | `qldt/src/CodeDream.Api/Services/LuatNhac.cs:14` |
| Mã liên kết Zalo | hạn 7 ngày; chia sẻ tối đa 3 lần/ngày | `qldt/src/CodeDream.Api/Services/ZaloService.cs:32`, `:694` |
| Nội dung VietQR | ≤ 50 ký tự | `qldt/src/CodeDream.Api/Services/VietQr.cs:19` |
| Tài khoản học code | tên ≤ 20 ký tự; mật khẩu mặc định `123456` | `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:17`, `:140` |
| Giới hạn tần suất | quên MK nhân sự 5/15 phút/IP; HS đặt lại 5/30 phút/tài khoản; tìm tài khoản 5/30 phút theo SĐT và tên; đổi MK HS 5/30 phút; **đăng nhập: không có** | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:24-31` |
| Khoảng buổi tích hợp | ≤ 62 ngày | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:174` |
| Lead tuyển sinh | từ chối: tên >150, mã phiên >64, tuổi ngoài 3–80, điểm ngoài 0–100; cắt bớt: PH 150, địa chỉ 300, trình độ 2000, quan tâm 200, ghi chú 4000 | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:98-103`, `:137-146`, `:251-255` |
| Tính lại trừ lương | khoảng ≤ 62 ngày | `qldt/src/CodeDream.Api/Services/GvVaoLopService.cs:348` |
| Mức trừ lương (tiền) | 0 – 100 000 000 đ mỗi mức | `qldt/src/CodeDream.Api/Services/LuatTruLuong.cs:14`, `:51` |
| Số tiền chung | 0 – 9 999 999 999,99 (cột numeric(12,2)) | `qldt/src/CodeDream.Api/Data/AppDb.cs:818-822` |
| Sĩ số lớp | `SiSoToiDa > 0` thì chặn ghi danh / chuyển lớp khi đủ | `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:93-96`, `:144-147` |
| Số lớp tối đa mỗi quản lý | mặc định 15 (cấu hình `so_lop_toi_da_moi_ql`) | `qldt/src/CodeDream.Shared/Models/Operations.cs:292-293` |
| Ghi chú duyệt đơn từ | ≤ 1000 ký tự; từ chối bắt buộc có lý do | `qldt/src/CodeDream.Api/Services/DonTuService.cs:179-180` |
| Số buổi học thử | 1 – 20 | `qldt/src/CodeDream.Api/Services/LopHocService.cs:306-307` |
| Pool kết nối DB | 25 | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:95` |

## 11. Chỗ code lệch README / docs (ghi lại, không chọn bên đúng)

| # | README / docs nói | Code làm | Nguồn tài liệu | Nguồn code |
|---|---|---|---|---|
| 1 | "7 vai trò: Admin · Quản lý · Sale · Lễ tân/Kế toán · Giáo viên · Phụ huynh · Học sinh" | Có 8 vai trò (thêm `tro_giang`); chú thích `DbBootstrap` cũng ghi "7 vai trò" | `qldt/README.md:127-129` | `qldt/src/CodeDream.Shared/Models/User.cs:6-16`, `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:57` |
| 2 | "yêu cầu `Authorization: Bearer` trừ `/health` và `/auth/login`" | Còn nhiều route không JWT: `/auth/quen-mat-khau`, `/luu-tru/tai/{ma}`, `/zalo/callback`, `/zalo/webhook`, 16 route `/tich-hop/*` (dùng khoá) | `qldt/README.md:118` | mục 4.11 |
| 3 | `.env.example` có `REFRESH_EXPIRE_DAYS` | Không có refresh token, code không đọc khoá này | `qldt/src/CodeDream.Api/.env.example:28` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:59-90` |
| 4 | README mô tả hệ thống "từ lead đến tái tục" và lộ trình GĐ2 "CRM & sale" | CRM đang tắt (`TinhNang.Sale = false`); README có ghi chú ở mục "Tính năng Sale đang tạm tắt" | `qldt/README.md:3`, `:72-74`, `:124` | `qldt/src/CodeDream.Shared/TinhNang.cs:7` |
| 5 | Mô tả vai trò Trợ giảng "hiện chưa có quyền truy cập dữ liệu" | Trợ giảng vẫn: xem kho lưu trữ (lớp mình), gửi góp ý, gửi đơn xin nghỉ, đánh giá cuối khoá lớp mình, ghi file vào thư mục lớp | `qldt/src/CodeDream.Shared/Models/Permission.cs:96` | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:29-34`, `qldt/src/CodeDream.Api/Endpoints/GopYEndpoints.cs:16-22`, `qldt/src/CodeDream.Api/Endpoints/DonNghiGvEndpoints.cs:26`, `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:59-66` |
| 6 | Bảng chú thích ma trận Permission: Học viên & PH "GV X" (xem) | GV xem được mọi phụ huynh/học viên theo id (`GET /phu-huynh`, `/hoc-vien/{id}` không lọc lớp) trong khi danh sách học viên có lọc — chú thích không nói rõ phạm vi | `qldt/src/CodeDream.Shared/Models/Permission.cs:48` | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:44`, `:83` |
| 7 | `ZALO_OPENAPI_URL`, `PHIEU_FONT_DIR` | Code đọc hai biến này nhưng `.env.example` không liệt kê | `qldt/src/CodeDream.Api/.env.example` | `qldt/src/CodeDream.Api/Services/ZaloService.cs:30`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:215` |
| 8 | Comment `TichHopHocCodeEndpoints` nói gọi từ "repo CodeDream-HocCode" | Monorepo: web học code nằm ở `hoc-code/` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:15` | cấu trúc thư mục gốc repo |
| 9 | README: "Gán link học online" — "Không chạy khi `HOC_ONLINE_URL` còn là `localhost`" | `GanLinkHocOnline` chỉ chặn khi `HOC_ONLINE_URL` rỗng; không thấy kiểm `localhost` | `qldt/README.md:84` | `qldt/src/CodeDream.Api/Services/LopHocService.cs:56-59` |
| 10 | README: "Mật khẩu mẫu: nhân viên & phụ huynh có tài khoản dùng `123456`" | Khớp `SeedDemo` (ghi lại vì là mật khẩu yếu trong dữ liệu mẫu); `seed` không `--giu` TRUNCATE cả bảng `nguoi_dung` | `qldt/README.md:40`, `:44` | `qldt/src/CodeDream.Api/Data/SeedDemo.cs:38-56`, `:138` |
| 11 | Comment `TichHopTuyenSinhEndpoints` nói web tuyển sinh ở repo "AI tư vấn tuyển sinh", app `CodeDream.TuyenSinh`; `.env.example` cũng ghi app `CodeDream.TuyenSinh` | Không có mã web tuyển sinh trong monorepo | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:14`, `qldt/src/CodeDream.Api/.env.example:59` | cấu trúc thư mục gốc repo |
Đã đối chiếu và **khớp**: hàng đợi Drive thử lại 30 giây gấp đôi tối đa 1 giờ, 10 lần (`qldt/docs/luu-file-danh-gia.md:115` ↔ `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:40-56`); đuôi file thư mục lớp và ảnh 30 MB (`qldt/docs/luu-file-danh-gia.md:25`, `:46-47` ↔ `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:19-24`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:135`); quyền route trừ lương / giờ vào lớp (`qldt/docs/tru-luong-gv.md:316-335`, `:474-529` ↔ `qldt/src/CodeDream.Api/Endpoints/TruLuongEndpoints.cs:18-48`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:75`, `:238-246`); quyền import (`qldt/docs/huong-dan-import.md:5-10` ↔ `qldt/src/CodeDream.Api/Services/NhapDuLieuService.cs:38-48`); job nhắc mỗi phút (`qldt/docs/nhac-tu-dong.md:42` ↔ `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:11`).

## 12. Quan sát bảo mật / dữ liệu cá nhân (dữ kiện từ code, để người viết tài liệu 10 đánh giá)

| # | Quan sát | Nguồn |
|---|---|---|
| 1 | Mật khẩu rõ lưu trong CSDL: `nguoi_dung.mat_khau_ban_dau`, `hoc_vien.mat_khau_hoc_code`; trả qua `GET /api/v1/nhan-su/tai-khoan` (admin), thực thể `HocVien` (ai có `hoc_vien:view`), và `GET /api/v1/tich-hop/hoc-code/nguoi-day/{id}/lop` | `qldt/src/CodeDream.Shared/Models/User.cs:53-54`, `qldt/src/CodeDream.Shared/Models/Student.cs:42-43`, `qldt/src/CodeDream.Api/Services/AuthService.cs:214-217`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:120` |
| 2 | Không giới hạn số lần đăng nhập sai | `qldt/src/CodeDream.Api/Services/AuthService.cs:15-32` |
| 3 | Admin mặc định `admin`/`admin123` nếu không đặt `ADMIN_PASSWORD`; mật khẩu học sinh mặc định `123456` | `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:78-86`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:140` |
| 4 | CORS mặc định `*`; API nghe HTTP, không HSTS | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:18`, `qldt/src/CodeDream.Api/Program.cs:14`, `:21-26` |
| 5 | Phạm vi lớp không áp cho: `GET /hoc-vien/{id}`, `GET /hoc-vien/{id}/chuyen-can`, `GET/PUT/DELETE /phu-huynh*`, `PUT/DELETE /lop-hoc/{id}`, `POST /ghi-danh`, `/phan-bo-quan-ly/*` (quản lý đổi được lớp người khác) | mục 4.2, 4.3, 4.5 |
| 6 | Bí mật Zalo (`zalo_app_secret`, `zalo_oa_secret`, access/refresh token, PKCE) lưu **dạng rõ** trong bảng `cau_hinh`: grep `Protect`/`IDataProtector` trong `Services/*.cs` chỉ ra `DriveLuuTruService` (khoá Drive); `ZaloService` đọc thẳng giá trị (ví dụ OA secret để kiểm webhook). Nhật ký có che giá trị các khoá này | `qldt/src/CodeDream.Shared/Models/Operations.cs:296-307`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:48`, `:145`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:523-525`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170` |
| 7 | Nhật ký ghi nguyên giá trị cũ/mới của số tài khoản, SĐT, địa chỉ, ngày sinh; không có hạn xoá nhật ký | `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170`, `qldt/src/CodeDream.Api/Services/NhatKyService.cs` |
| 8 | Xoá mềm mặc định → dữ liệu học sinh "đã xoá" vẫn nằm trong CSDL; không thấy job xoá cứng / hết hạn lưu | `qldt/src/CodeDream.Api/Data/AppDb.cs:797-802` |
| 9 | `PUT /api/v1/tich-hop/tuyen-sinh/lead/{id}` gán `sale_id` theo `nguoi_id` do web tuyển sinh gửi, chỉ kiểm người đó tồn tại | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:218` |
| 10 | `POST /api/v1/tich-hop/hoc-code/hoc-sinh/doi-mat-khau` tin `user_id` do web học code gửi (bảo vệ bằng khoá + mật khẩu cũ) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:146-152` |
| 11 | `POST /api/v1/luu-tru/tai-len` (admin) không giới hạn đuôi file; tải xuống đặt `nosniff` | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:103-118` |
| 12 | Bộ đếm giới hạn và mã tải xuống trong bộ nhớ: mất khi khởi động lại; không chia sẻ nếu chạy nhiều tiến trình | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:24-31`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:18` |
| 13 | "Xoá vĩnh viễn" kho lưu trữ chỉ xoá file nội dung; bản ghi `tep_luu_tru` (tên file, thư mục, người tải lên) vẫn nằm trong CSDL dạng xoá mềm | `qldt/src/CodeDream.Api/Services/LuuTruService.cs:199-207`, `qldt/src/CodeDream.Api/Data/AppDb.cs:797-801` |
| 14 | `dotnet run -- seed` (không `--giu`) `TRUNCATE ... CASCADE` 21 bảng gồm `nguoi_dung`, `hoc_vien`, `phu_huynh` — chạy nhầm trên CSDL thật là mất dữ liệu | `qldt/src/CodeDream.Api/Data/SeedDemo.cs:38-56`, `qldt/src/CodeDream.Api/Program.cs:47-52` |
| 15 | Không có `UseForwardedHeaders`: sau reverse proxy, IP trong nhật ký và bộ đếm "5 lần/15 phút/IP" là IP của proxy | `qldt/src/CodeDream.Api/Program.cs:55-57`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:34`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:75` |
| 16 | Khoá tích hợp so sánh thời gian hằng nhưng là một khoá tĩnh dùng chung cho mọi lời gọi; không có chữ ký từng request / chống phát lại; route tích hợp tin tham số `user_id`, `nguoi_id`, `{id}` do bên gọi gửi | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `:147-152`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`, `:218` |
| 17 | `POST /lop-hoc/{id}/dong-lop`, `/mo-lai`, `/chuyen-chinh-thuc` không kiểm phạm vi lớp (service không nhận người dùng) | `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:130-137`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:194`, `:218`, `:254` |

## Điều chưa rõ

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
|---|---|---|---|
| 1 | `GET /api/v1/hoc-vien` / `{id}` trả `mat_khau_hoc_code` cho mọi vai trò có `hoc_vien:view` (GV, Sale, Lễ tân, QL) — có chủ ý để thầy cô đưa mật khẩu cho học sinh, hay cần giới hạn? Giao diện có hiển thị không? | Chủ dự án / dev | Ma trận phân quyền dữ liệu, rủi ro DLCN |
| 2 | Giáo viên xem được mọi phụ huynh (`GET /api/v1/phu-huynh`) và mọi học viên theo id — có phải chủ ý? | Chủ dự án | Ma trận phân quyền, URD giáo viên |
| 3 | Quản lý sửa/xoá được lớp không do mình quản lý (`PUT/DELETE /api/v1/lop-hoc/{id}` không kiểm `KiemTraLop`) — có phải chủ ý? (`DELETE` cần `lop_lich:delete`, quản lý có `lop_lich:manage` nên được) | Chủ dự án | Ma trận phân quyền |
| 4 | Bí mật Zalo lưu rõ trong `cau_hinh` (mục 12 #6) — có cần mã hoá như khoá Drive không? Ai có quyền đọc bản sao lưu CSDL? | Chủ dự án / vận hành | Sổ rủi ro |
| 5 | Ứng dụng di động có dùng token đến 24 giờ không, có cần refresh token (`REFRESH_EXPIRE_DAYS`)? | Dev | SRS xác thực |
| 6 | API chạy sau proxy/HTTPS nào (Tailscale, Cloudflare)? `PUBLIC_API_URL` thực tế? Code không bật HTTPS | Vận hành | Triển khai, bảo mật |
| 7 | Thời hạn lưu dữ liệu học sinh, nhật ký thao tác, lead — code không có cơ chế xoá; cần quyết định | Chủ dự án / pháp chế | Tài liệu DLCN |
| 8 | Chưa đọc hết logic trong mọi service (ví dụ `DonNghiGvService.Huy`, `DonTuService.Huy`, `CongPhService` từng hàm, `NhacTuDongService`); quyền chi tiết ở các route "L" chỉ ghi theo các dòng kiểm tra đã thấy | Người viết 04/07 cần đọc thêm | Ma trận phân quyền |
| 9 | Web tuyển sinh dùng `GET /tich-hop/tuyen-sinh/nguoi-dung/{id}` để xác định quyền — nó lấy `{id}` từ đâu (đăng nhập bằng tài khoản QLĐT qua API nào)? Không có mã web tuyển sinh trong repo | Chủ dự án | Đặc tả API tích hợp TH |
| 10 | Số test: đếm thô 126 thuộc tính `[Fact]/[Theory]` nhưng log chạy báo 201 test (do `[Theory]` nhiều dữ liệu) — tài liệu kiểm thử cần chạy lại `dotnet test` để lấy số thật | Người viết 08 | Kế hoạch kiểm thử |
| 11 | `.env.example` và `.env.deepcode.example` cùng đặt `LUU_TRU_DIR=du-lieu/luu-tru`, `KHOA_BAO_VE_DIR=du-lieu/khoa-bao-ve` (đường dẫn tương đối theo thư mục chạy): hai thương hiệu chạy cùng thư mục có dùng chung kho file và khoá Data Protection không? | Vận hành | Tách dữ liệu hai thương hiệu, DLCN |
| 12 | Thời hạn lưu file kho lưu trữ đã "xoá vĩnh viễn" (siêu dữ liệu còn trong CSDL) và bản ghi xoá mềm nói chung — có cần job xoá cứng? | Chủ dự án / pháp chế | DLCN |
| 13 | Ai được gọi khoá tích hợp từ đâu (máy chủ HocCode, HocOnline, web tuyển sinh dùng chung hay riêng khoá)? HocCode và HocOnline dùng chung `TICH_HOP_HOC_CODE_KEY` theo README | Vận hành | Ma trận phân quyền tầng mạng |
