# Khảo sát code — QLĐT phía giao diện (Ui, Web, Mobile, Shared)

> Bản đồ để viết tài liệu. Chỉ ghi điều có trong code; mọi dòng kèm `đường/dẫn:dòng` tính từ gốc repo.
> Phạm vi: `qldt/src/CodeDream.Ui`, `qldt/src/CodeDream.Web`, `qldt/src/CodeDream.Mobile`, `qldt/src/CodeDream.Shared`.
> Ngày khảo sát: 02/12/2026, nhánh `gop-monorepo`. Không sửa code.
> Quan trọng: giao diện **không phải** lớp bảo mật. Mọi kiểm quyền ở đây chỉ để ẩn/hiện; quyền thật nằm ở API (`qldt/src/CodeDream.Api`, xem khảo sát qldt-api).

## 1. Tổng quan thành phần

| Thành phần | Công nghệ | Vai trò | Nguồn |
|---|---|---|---|
| `CodeDream.Ui` | Razor Class Library, net10.0, `Microsoft.AspNetCore.Components.Web` 10.0.2 | Toàn bộ trang, component, dịch vụ giao diện, dùng chung web + mobile | `qldt/src/CodeDream.Ui/CodeDream.Ui.csproj:1-19` |
| `CodeDream.Web` | Blazor WebAssembly net10.0, `InvariantGlobalization` | Vỏ web: nạp `AppRouter`, cấu hình API/thương hiệu, lưu token ở localStorage | `qldt/src/CodeDream.Web/CodeDream.Web.csproj:1-17`, `qldt/src/CodeDream.Web/Program.cs:6-19`, `qldt/src/CodeDream.Web/App.razor:1` |
| `CodeDream.Mobile` | .NET MAUI Blazor Hybrid, `net10.0-android;net10.0-ios` | Vỏ app di động: `BlazorWebView` chạy cùng `AppRouter`, token ở SecureStorage | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4`, `qldt/src/CodeDream.Mobile/MainPage.xaml:7-9`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:12-23` |
| `CodeDream.Shared` | Thư viện net10.0 | Model (entity EF dùng chung API), DTO, hằng số vai trò/quyền, cờ tính năng, cấu hình JSON | `qldt/src/CodeDream.Shared/CodeDream.Shared.csproj:1-9` |
| Giải pháp | `CodeDream.slnx` chứa Api, Shared, Ui, Web, Api.Tests — **không** chứa Mobile | — | `qldt/CodeDream.slnx:1-11`; README giải thích `qldt/README.md:48` |
| Kiểm thử UI | Không có project test cho Ui/Web/Mobile; chỉ có `tests/CodeDream.Api.Tests` | — | `qldt/CodeDream.slnx:8-10` |

### 1.1 Luồng khởi động

| Bước | Hành vi | Nguồn |
|---|---|---|
| Web nạp cấu hình | `ApiUrl` (mặc định `http://localhost:8080/api/v1`), `HocCodeUrl`, `TenThuongHieu`, `TenNgan` từ `wwwroot/appsettings*.json` | `qldt/src/CodeDream.Web/Program.cs:12-17` |
| Chọn thương hiệu | `index.html` đọc header `Blazor-Environment` từ `HEAD _framework/blazor.boot.json`, rồi `Blazor.start({environment})` để nạp `appsettings.DeepCode.json` | `qldt/src/CodeDream.Web/wwwroot/index.html:45-61` |
| Đăng ký dịch vụ | `CauHinhUi` (singleton), `HttpClient` (BaseAddress = ApiUrl + "/"), `ApiClient`, `AuthState`, `LichSuApp` (scoped) | `qldt/src/CodeDream.Ui/Services/AuthState.cs:100-109` |
| Router | `AppRouter` dùng `AppLayout` mặc định; không tìm thấy trang → "Không tìm thấy trang." | `qldt/src/CodeDream.Ui/AppRouter.razor:1-10` |
| Trang `/` | `BlankLayout`; đã đăng nhập → `Auth.TrangChinh()`, chưa → `/login` | `qldt/src/CodeDream.Ui/Pages/Home.razor:1-11` |
| AppLayout | `Auth.EnsureLoaded()`; không có user → `/login` (replace) | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:277-285` |
| Mobile | `AddCodeDreamUi(ApiUrl)` — chỉ truyền ApiUrl, **không** truyền HocCodeUrl/thương hiệu → dùng mặc định `http://localhost:3100`, "Code Dream", "CD" | `qldt/src/CodeDream.Mobile/MauiProgram.cs:21`, `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:7-9` |

## 2. Xác thực, token, gọi API (phía client)

| Mục | Hành vi | Nguồn |
|---|---|---|
| Đăng nhập | `POST /auth/login` với `DangNhapInput {tai_khoan, mat_khau}`; nhận `TokenOutput {access_token, token_type, expires_in, user}`; lưu `access_token` | `qldt/src/CodeDream.Ui/Services/AuthState.cs:41-50`, `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:8-14`, `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:128-135` |
| Nạp phiên | Có token → `GET /auth/me`; lỗi API → xoá token; lỗi mạng → giữ token | `qldt/src/CodeDream.Ui/Services/AuthState.cs:19-39` |
| Đính token | Mọi request: header `Authorization: Bearer <token>` | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:79-81`, `qldt/src/CodeDream.Ui/Services/ApiClient.cs:60-62` |
| Xử lý 401 | Xoá token, phát sự kiện `Unauthorized` → `AuthState.User = null` → AppLayout chuyển `/login` | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:99-103`, `qldt/src/CodeDream.Ui/Services/AuthState.cs:21-25`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:287-291` |
| Hết hạn token | Client không đọc `expires_in`, không làm mới token; chỉ biết hết hạn khi API trả 401 | `qldt/src/CodeDream.Ui/Services/AuthState.cs:41-50` (chỉ dùng `AccessToken`, `User`) |
| Đăng xuất | Chỉ xoá token phía client, **không** gọi API | `qldt/src/CodeDream.Ui/Services/AuthState.cs:52-57` |
| Lưu token — web | `localStorage["cd_token"]` | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:109-111` |
| Lưu token — mobile | `SecureStorage.Default["cd_token"]` (Keychain/Keystore) | `qldt/src/CodeDream.Mobile/MauiProgram.cs:26-40` |
| Khuôn phản hồi | `ApiResponse<T> {success, message, data, phan_trang}`; `PhanTrangInfo {tong, trang, kich_thuoc}` | `qldt/src/CodeDream.Shared/Dtos/Common.cs:4-18` |
| JSON | snake_case, không phân biệt hoa thường, `IgnoreCycles`, bỏ số 0 thừa ở decimal, `UnsafeRelaxedJsonEscaping` | `qldt/src/CodeDream.Shared/Json.cs:9-16` |
| Lỗi | Lỗi HTTP → `ApiError(status, message)`; message lấy từ `message` của JSON, không có thì "Lỗi {status}" | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:93-105` |
| JS tự gọi API | Tải file lên bằng `XMLHttpRequest` kèm `Authorization: Bearer` (token lấy qua `Api.Token()`) | `qldt/src/CodeDream.Ui/wwwroot/js/luuTru.js:10-31`, `qldt/src/CodeDream.Ui/Services/ApiClient.cs:48` |
| Tải xuống file lớn | Xin mã tạm `POST /luu-tru/{id}/ma-tai-xuong` rồi mở `GET /luu-tru/tai/{ma}` ở tab mới (không kèm token) | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:650-652`, `qldt/src/CodeDream.Ui/wwwroot/js/luuTru.js:35-43` |
| Quên mật khẩu (nhân sự) | `POST /auth/quen-mat-khau {tai_khoan}` gọi từ trang login (chưa đăng nhập); thông báo "quản trị viên sẽ cấp mật khẩu mới" | `qldt/src/CodeDream.Ui/Pages/Login.razor:103-117`; API: `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:30-36` |
| Đổi mật khẩu | `POST /auth/doi-mat-khau {mat_khau_cu, mat_khau_moi}`; DTO yêu cầu mới ≥ 6 ký tự | `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:343`, `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:35-41` |

### 2.1 Đăng nhập nhanh (test) trên trang login

| Mục | Chi tiết | Nguồn |
|---|---|---|
| Khối "Đăng nhập nhanh (test)" | Luôn hiện trên trang `/login`, không phụ thuộc môi trường/cấu hình | `qldt/src/CodeDream.Ui/Pages/Login.razor:51-63` |
| Danh sách tài khoản | 5 nút: admin, quanly, sale (ẩn khi `TinhNang.Sale=false`), letan, và một **số điện thoại giáo viên thật**; tất cả mật khẩu ghi cứng trong mã (không chép giá trị vào đây) | `qldt/src/CodeDream.Ui/Pages/Login.razor:70-78`, lọc `qldt/src/CodeDream.Ui/Pages/Login.razor:54` |
| Hiện mật khẩu | `title="{tài khoản} / {mật khẩu}"` trên nút | `qldt/src/CodeDream.Ui/Pages/Login.razor:57` |
| Rủi ro | Mã nguồn WASM tải về trình duyệt → bất kỳ ai mở trang login đều đọc được cặp tài khoản/mật khẩu; nếu mật khẩu này còn đúng trên máy chủ thật thì là lộ thông tin đăng nhập. Ghi vào sổ rủi ro (không sửa code). | như trên |

## 3. Vai trò và quyền phía client

### 3.1 Vai trò (mã) — `Roles`

| Mã | Tên hiển thị (vai trò mặc định) | Quyền mặc định (module:action) | Nguồn |
|---|---|---|---|
| `admin` | Admin / Chủ trung tâm | `*` | `qldt/src/CodeDream.Shared/Models/User.cs:8`, `qldt/src/CodeDream.Shared/Models/Permission.cs:62-67` |
| `quan_ly` | Quản lý / Vận hành | hoc_vien S, lop_lich manage, diem_danh view, lo_trinh S, hoc_phi view, crm S, bao_cao S | `qldt/src/CodeDream.Shared/Models/User.cs:9`, `qldt/src/CodeDream.Shared/Models/Permission.cs:68-74` |
| `sale` | Sale / Tư vấn | hoc_vien view, lop_lich view, crm S, bao_cao view | `qldt/src/CodeDream.Shared/Models/User.cs:10`, `qldt/src/CodeDream.Shared/Models/Permission.cs:75-80` |
| `le_tan_ke_toan` | Lễ tân / Kế toán | hoc_vien S, lop_lich view, hoc_phi manage, bao_cao view | `qldt/src/CodeDream.Shared/Models/User.cs:11`, `qldt/src/CodeDream.Shared/Models/Permission.cs:81-86` |
| `giao_vien` | Giáo viên | hoc_vien view, lop_lich view, diem_danh S, lo_trinh S | `qldt/src/CodeDream.Shared/Models/User.cs:12`, `qldt/src/CodeDream.Shared/Models/Permission.cs:87-92` |
| `tro_giang` | Trợ giảng | `[]` ("hiện chưa có quyền truy cập dữ liệu") | `qldt/src/CodeDream.Shared/Models/User.cs:13`, `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98` |
| `phu_huynh` | Phụ huynh | `[]` — lọc dữ liệu theo quan hệ, không qua ma trận | `qldt/src/CodeDream.Shared/Models/User.cs:14`, `qldt/src/CodeDream.Shared/Models/Permission.cs:99-104` |
| `hoc_sinh` | Học sinh | `[]` | `qldt/src/CodeDream.Shared/Models/User.cs:15`, `qldt/src/CodeDream.Shared/Models/Permission.cs:105-110` |

S = `view`+`create`+`update` (`qldt/src/CodeDream.Shared/Models/Permission.cs:44`). Module: `hoc_vien, lop_lich, diem_danh, lo_trinh, hoc_phi, crm, bao_cao, cau_hinh` (`qldt/src/CodeDream.Shared/Models/Permission.cs:4-14`). Action: `view, create, update, delete, manage` (`qldt/src/CodeDream.Shared/Models/Permission.cs:17-24`). Luật: `*` hoặc `module:manage` bao trùm (`qldt/src/CodeDream.Shared/Models/Permission.cs:29-37`). Ma trận chữ (T/S/X) trong chú thích: `qldt/src/CodeDream.Shared/Models/Permission.cs:46-59`.

### 3.2 Hàm kiểm quyền dùng ở giao diện

| Hàm | Ý nghĩa | Nguồn |
|---|---|---|
| `Auth.CoQuyen(module, action)` | Bất kỳ vai trò nào của user có quyền | `qldt/src/CodeDream.Ui/Services/AuthState.cs:67`, `qldt/src/CodeDream.Shared/Models/Permission.cs:39-40` |
| `Auth.CoVaiTro(...)` | Có ít nhất một vai trò trong danh sách | `qldt/src/CodeDream.Ui/Services/AuthState.cs:69` |
| `Auth.LaChiCongPh` | Mọi vai trò đều là `phu_huynh`/`hoc_sinh` | `qldt/src/CodeDream.Ui/Services/AuthState.cs:72-73` |
| `Auth.LaChiNguoiDay` | Mọi vai trò đều là `giao_vien`/`tro_giang` | `qldt/src/CodeDream.Ui/Services/AuthState.cs:76-77` |
| `Auth.TrangChinh()` | Trang chủ theo quyền: chỉ PH/HS → `/cong-ph`; bao_cao:view → `/dashboard`; lop_lich:view → `/lich`; hoc_vien:view → `/hoc-vien`; hoc_phi:view → `/hoc-phi`; Sale bật + crm:view → `/crm`; còn lại → `/noi-quy` | `qldt/src/CodeDream.Ui/Services/AuthState.cs:80-90` |

### 3.3 Menu trái (AppLayout) — ai thấy mục nào

Luật lọc `DuocThay`: mục bị ẩn khi `BatTat=false`; ẩn với người chỉ dạy nếu `AnVoiNguoiDay`; người chỉ là PH/HS chỉ thấy `/cong-ph` và `/noi-quy`; còn lại theo `Roles` nếu có, nếu không theo `Module:view`, không có cả hai → mọi người (`qldt/src/CodeDream.Ui/Layout/AppLayout.razor:186-188`). Nhóm rỗng bị bỏ (`qldt/src/CodeDream.Ui/Layout/AppLayout.razor:190-193`).

| Nhóm | Mục (href) | Điều kiện hiện | Nguồn |
|---|---|---|---|
| Báo cáo | Tổng quan `/dashboard` | `bao_cao:view` | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:121` |
| Báo cáo | Báo cáo vận hành `/bao-cao-van-hanh` | admin, quan_ly | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:122` |
| Đào tạo | Học viên `/hoc-vien` | `hoc_vien:view`, ẩn với người chỉ dạy | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:126` |
| Đào tạo | Khóa học `/khoa-hoc` | `lop_lich:view` | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:127` |
| Đào tạo | Lớp học `/lop-hoc` | `lop_lich:view` | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:128` |
| Đào tạo | Lịch dạy `/lich` | `lop_lich:view` | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:129` |
| Đào tạo | Hỏi đáp học code → `{HocCodeUrl}/thay-co/` (tab mới) | admin, giao_vien | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:109`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:130`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:49-52` |
| Hành chính, vận hành | Đơn từ `/don-tu` | mọi người (trừ PH/HS) | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:135` |
| Hành chính, vận hành | Công việc `/cong-viec` | mọi người (trừ PH/HS) | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:136` |
| Nhân sự | Nhân sự `/giao-vien` | admin, quan_ly | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:140` |
| Nhân sự | Tìm GV trống `/lich-trong` | admin, quan_ly | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:141` |
| Nhân sự | Phân bổ quản lý `/phan-bo-quan-ly` | admin, quan_ly | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:142` |
| Nhân sự | Bậc & lương `/bac-giao-vien` | admin | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:143` |
| Nhân sự | Lương của tôi `/luong-cua-toi` | giao_vien | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:144` |
| Tài chính | Chi & Thu `/tai-chinh` | admin | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:148` |
| Tài chính | Học phí & công nợ `/hoc-phi` | quan_ly, le_tan_ke_toan (không có admin) | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:149` |
| Tài chính | Cấu hình trừ lương `/cau-hinh-tru-luong` | admin | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:151` |
| Tài chính | Phản hồi lương `/phan-hoi-luong` | admin, quan_ly | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:152` |
| Tuyển sinh | CRM & Sale `/crm` | `crm:view` **và** `TinhNang.Sale` (đang `false` → ẩn) | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:154`, `qldt/src/CodeDream.Shared/TinhNang.cs:7` |
| Cổng phụ huynh | Con của tôi `/cong-ph` | phu_huynh, hoc_sinh | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:155` |
| Hệ thống | Cơ sở `/co-so` | admin | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:158` |
| Hệ thống | Zalo OA `/zalo-oa` | admin | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:159` |
| Hệ thống | Nhật ký thao tác `/nhat-ky` | admin | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:160` |
| Hệ thống | Lưu trữ file `/luu-tru` | admin, quan_ly, sale, le_tan_ke_toan, giao_vien, tro_giang | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:161` |
| Hệ thống | Nội quy & Quy trình `/noi-quy` | mọi người (kể cả PH/HS) | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:162`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:187` |
| Hệ thống | Góp ý & đề xuất `/gop-y` | mọi người trừ PH/HS | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:163` |
| Chân menu | Hồ sơ `/ho-so` (nhãn "Hồ sơ & Ngân hàng", PH/HS: "Hồ sơ"); chuông thông báo; sáng/tối; đăng xuất | mọi người đăng nhập | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:65-86` |

### 3.4 Ma trận vai trò × trang (theo menu + chặn phía client)

Ký hiệu: M = có trên menu; C = trang tự chuyển hướng người không đủ điều kiện (client); "–" = không có trên menu; "(mở URL)" = không có chặn client, vào bằng URL thì trang vẫn nạp và gọi API (API quyết định). Suy ra trực tiếp từ bảng 3.3 và bảng 4.

| Trang | admin | quan_ly | sale | le_tan_ke_toan | giao_vien | tro_giang | PH/HS |
|---|---|---|---|---|---|---|---|
| `/dashboard` | M | M | M | M | – C | – C | – C |
| `/bao-cao-van-hanh` | M | M | – C | – C | – C | – C | – C |
| `/hoc-vien` | M | M | M | M | – (người chỉ dạy) | – | – |
| `/khoa-hoc`, `/lop-hoc`, `/lich` | M | M | M | M | M | – | – |
| `/don-tu`, `/cong-viec`, `/gop-y` | M | M | M | M | M | M | – |
| `/giao-vien`, `/phan-bo-quan-ly` | M | M | – | – | – | – | – |
| `/lich-trong` | M | M | – C | – C | – C | – C | – C |
| `/bac-giao-vien`, `/cau-hinh-tru-luong`, `/co-so`, `/zalo-oa`, `/nhat-ky` | M | – C | – C | – C | – C | – C | – C |
| `/luong-cua-toi` | – | – | – | – | M | – | – |
| `/tai-chinh` | M | – | – | – | – | – | – |
| `/hoc-phi` | – | M | – | M | – | – | – |
| `/phan-hoi-luong` | M | M | – | – | – | – | – |
| `/crm` | ẩn (Sale tắt) C | ẩn C | ẩn C | – | – | – | – |
| `/cong-ph` | – | – | – | – | – | – | M |
| `/luu-tru` | M | M | M | M | M | M | – C |
| `/noi-quy`, `/ho-so` | M | M | M | M | M | M | M |

Lưu ý: người giữ nhiều vai trò thấy hợp các mục (`qldt/src/CodeDream.Ui/Layout/AppLayout.razor:186-188` dùng `CoVaiTro`/`CoQuyen` trên mọi vai trò).

## 4. Trang (route `@page`) — đầy đủ

35 route khai báo trong 34 file trang. Cột "Chặn client" = trang tự `NavigateTo(TrangChinh)` khi không đủ điều kiện.

| # | Route | File | Chặn client (điều kiện) | API chính gọi trực tiếp | Component con có gọi API |
|---|---|---|---|---|---|
| 1 | `/` | `qldt/src/CodeDream.Ui/Pages/Home.razor:1` | chuyển `/login` hoặc `TrangChinh` (`:10`) | — | — |
| 2 | `/login` | `qldt/src/CodeDream.Ui/Pages/Login.razor:1` (BlankLayout `:2`) | — | `POST /auth/login` (qua AuthState), `POST /auth/quen-mat-khau` (`:109`) | — |
| 3 | `/dashboard` | `qldt/src/CodeDream.Ui/Pages/DashboardPage.razor:1` | `bao_cao:view` (`:49-53`) | `GET /bao-cao/tong-quan` (`:56`) | — |
| 4 | `/bao-cao-van-hanh` | `qldt/src/CodeDream.Ui/Pages/BaoCaoVanHanhPage.razor:1` | admin/quan_ly (`:198-199`) | `GET /bao-cao/van-hanh?thang` (`:210`) | — |
| 5 | `/hoc-vien` | `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:1` | không | `GET /hoc-vien?tu_khoa&trang&kich_thuoc=200` (`:280`), `DELETE /hoc-vien/{id}` (`:185`), `POST /hoc-vien/tai-khoan-hoc-code/cap-bu` (`:303`) | TaoHocVienModal, NhapExcelModal(`hoc-vien`), SuaHocVienModal, HocVienDetail (`:146-159`) |
| 6 | `/hoc-vien/{Id}` | `qldt/src/CodeDream.Ui/Pages/HocVienChiTietPage.razor:1` | không | — | HocVienDetail (`:7`) |
| 7 | `/khoa-hoc` | `qldt/src/CodeDream.Ui/Pages/KhoaHocPage.razor:1` | không | `GET /khoa-hoc?kich_thuoc=200` (`:233`) | MucHocCodeTab (`:45`, tab `?tab=hoc-code`), TaoKhoaModal, KhoaHocDetailModal |
| 8 | `/khoa-hoc/{Id:guid}` | `qldt/src/CodeDream.Ui/Pages/KhoaHocChiTietPage.razor:1` | không | `GET/PUT /khoa-hoc/{id}/khung-chuong-trinh` (`:193`, `:281`), `GET /khoa-hoc/{id}` (`:194`, `:199`) | KhoaHocDetailModal (`:167`) |
| 9 | `/lop-hoc` | `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:1` | không | `GET /lop-hoc?trang&kich_thuoc=200` (`:297`), `GET /khoa-hoc?kich_thuoc=200` (`:251`), `POST /lop-hoc/gan-link-hoc-online` (`:280`, nút chỉ admin `:12`) | TaoLopModal, NhapExcelModal(`lop-hoc`) |
| 10 | `/lop-hoc/{Id}` | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:1` | không (ẩn/hiện theo quyền, xem 4.1) | `GET /lop-hoc/{id}` `:404`, `/buoi-hoc` `:405`, `/ghi-danh` `:406`, `/gv-vao-lop` `:434`, `POST dong-lop` `:507`, `mo-lai` `:525`, `chuyen-chinh-thuc` `:563`, `GET thu-muc-luu-tru` `:583`, `POST sinh-lich` `:598` | LopGhiDanhModal, ChuyenLopModal, TrangThaiGhiDanhModal, LopDiemDanhModal, DanhGiaBuoiModal, SuaLopModal, SuaBuoiModal, LopDanhGiaCuoiKhoa (`:181-251`) |
| 11 | `/lich` | `qldt/src/CodeDream.Ui/Pages/LichPage.razor:1` | không | `GET /buoi-hoc?giao_vien_id&quan_ly_id&tu&den` (`:651`), `GET /auth/nhan-vien?vai_tro=giao_vien|quan_ly` (`:641-642`) | — |
| 12 | `/lich-trong` | `qldt/src/CodeDream.Ui/Pages/LichTrongPage.razor:1` | admin/quan_ly (`:182`) | `GET /lich-trong?thu&bd&kt&tu&so_tuan` (`:216-217`) | TaoLopModal (`:159`) |
| 13 | `/giao-vien` | `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:1` | không | `GET /giao-vien` (`:265`), `GET /auth/nhan-vien` (`:251`), `GET /nhan-su/tai-khoan` (`:185`), `DELETE /giao-vien/{id}` (`:280`) | NhanSuCongTy, TaiKhoanNhanSuO, TaoGVModal, SuaGVModal, TaoNhanSuModal, NhapExcelModal(`giao-vien`/`nhan-su`) (`:25-138`) |
| 14 | `/giao-vien/{Id}` | `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:1` | admin/quan_ly (`:297-301`) | `GET /giao-vien` `:311`, `GET /giao-vien/{id}/ngan-hang` `:320`, `GET /lop-hoc?giao_vien_id|tro_giang_id` `:328-329`, `GET /buoi-hoc?...` `:345-346`, `GET /bao-cao/luong-nhan-vien` `:355`, `GET /giam-sat` `:369`, `DELETE /giam-sat/{id}` `:407` | GiamSatModal, SuaGVModal |
| 15 | `/phan-bo-quan-ly` | `qldt/src/CodeDream.Ui/Pages/PhanBoQuanLyPage.razor:1` | không | `GET /phan-bo-quan-ly` `:200`, `PUT so-lop-toi-da` `:322` (nút admin `:28`), `PUT lop/{id}` `:325`, `GET goi-y-chia-deu` `:332`, `POST chia-deu` `:348` | — |
| 16 | `/bac-giao-vien` | `qldt/src/CodeDream.Ui/Pages/BacGiaoVienPage.razor:1` | admin (`:96-97`) | `GET/POST /bac-giao-vien` `:106`, `:141`; `PUT/DELETE /bac-giao-vien/{id}` `:140`, `:161` | — |
| 17 | `/luong-cua-toi` | `qldt/src/CodeDream.Ui/Pages/LuongCuaToiPage.razor:1` | không | `GET /luong-cua-toi?thang` `:247`, `POST xac-nhan` `:269`, `POST phan-hoi` `:290` | BangKhoanCong, BangKhoanTru |
| 18 | `/tai-chinh` | `qldt/src/CodeDream.Ui/Pages/TaiChinhPage.razor:1` | không | — (tab `tong_quan`/`thu`/`luong_gv`/`cong_no`, `?tab=&sub=`) `:40-57` | TaiChinhTongQuanTab, TaiChinhThuTab, LuongGvTab, BangCongNo |
| 19 | `/hoc-phi` | `qldt/src/CodeDream.Ui/Pages/HocPhiPage.razor:1` | không | — | BangCongNo (`:4`) |
| 20 | `/cau-hinh-tru-luong` | `qldt/src/CodeDream.Ui/Pages/CauHinhTruLuongPage.razor:1` | admin (`:157-160`) | `GET /tru-luong/loi` `:173`, `PUT /tru-luong/loi/{ma}` `:271`, `POST /tru-luong/tinh-lai` `:297` | — |
| 21 | `/phan-hoi-luong` | `qldt/src/CodeDream.Ui/Pages/PhanHoiLuongPage.razor:1` | không | `GET /bao-cao/phan-hoi-luong?thang` `:182`, `PUT /bao-cao/phan-hoi-luong/{id}/da-sua|dong` `:154-155` | LichSuPhanHoiLuong (không gọi API) |
| 22 | `/gio-vao-lop` | `qldt/src/CodeDream.Ui/Pages/GioVaoLopPage.razor:1` | chuyển hướng: admin → `/tai-chinh?tab=luong_gv&sub=thu`, khác → TrangChinh (`:8`) | — | — |
| 23 | `/crm` | `qldt/src/CodeDream.Ui/Pages/CrmPage.razor:1` | `TinhNang.Sale` (`:108-109`) | `GET /crm/leads?trang_thai` `:118`, `GET /crm/pheu` `:119`, `PUT /crm/leads/{id}` `:142`, `POST /crm/leads/{id}/chot` `:158` | TaoLeadModal |
| 24 | `/cong-ph` | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:1` | không | `GET /cong-ph/con` `:88`; `GET /cong-ph/con/{id}/lich?tu` `:129`, `/diem-danh` `:133`, `/tien-do` `:137`, `/hoc-phi` `:141` (gốc `:123`) | — |
| 25 | `/don-tu` | `qldt/src/CodeDream.Ui/Pages/DonTuPage.razor:1` | không (tab nghỉ GV chỉ người dạy/người duyệt `:198-200`, `:234`) | `GET /don-tu?loai&trang_thai&cua_toi` `:262`, `PUT /don-tu/{id}/huy` `:317` | DonNghiGvDs, TaoDonNghiModal, TaoDonTuModal, DuyetDonTuModal |
| 26 | `/don-nghi-gv` | `qldt/src/CodeDream.Ui/Pages/DonNghiGvPage.razor:1` | chuyển `/don-tu?tab=nghi-gv` (`:6`) | — | — |
| 27 | `/xin-nghi` | `qldt/src/CodeDream.Ui/Pages/DonNghiGvPage.razor:2` | như trên | — | — |
| 28 | `/cong-viec` | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:1` | không | `GET /cong-viec` `:238`, `GET /cong-viec/nhan-su` `:213`, `POST /cong-viec/the` `:415`, `PUT /cong-viec/the/{id}/di-chuyen` `:359`, `PUT /cong-viec/cot/{id}/di-chuyen` `:383`, `POST /cong-viec/cot` `:451`, `PUT/DELETE /cong-viec/cot/{id}` `:452`, `:474` | TheCongViecModal |
| 29 | `/co-so` | `qldt/src/CodeDream.Ui/Pages/CoSoPage.razor:1` | admin (`:96-97`) | `GET/POST /co-so` `:106`, `:144`; `PUT/DELETE /co-so/{id}` `:143`, `:164` | — |
| 30 | `/zalo-oa` | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:1` | admin (`:248-251`) | `GET /zalo/trang-thai` `:270`, `GET /zalo/tin-nhan` `:296`, `PUT/DELETE /zalo/cau-hinh` `:330`, `:378`, `POST /zalo/ket-noi` `:350`, `POST /zalo/ngat-ket-noi` `:364` | ZaloTuDongTab, ZaloLienKetCard, ZaloGiaoVienCard |
| 31 | `/nhat-ky` | `qldt/src/CodeDream.Ui/Pages/NhatKyPage.razor:1` | admin (`:190-193`) | `GET /nhat-ky?tim&nguoi_id&bang&hanh_dong&tu&den&trang&kich_thuoc` `:206-208`, `GET /auth/nhan-vien` `:196` | — |
| 32 | `/luu-tru` | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:1` | có vai trò khác PH/HS (`:373-374`); thêm/sửa/xoá/thùng rác chỉ admin (`:371-372`) | xem bảng 5 nhóm `luu-tru` | CaiDatLuuModal (`:218`) |
| 33 | `/noi-quy` | `qldt/src/CodeDream.Ui/Pages/NoiQuyPage.razor:1` | không | — (nội dung tĩnh trong mã) | — |
| 34 | `/gop-y` | `qldt/src/CodeDream.Ui/Pages/GopYPage.razor:1` | không; hộp thư tất cả chỉ tải khi admin (`:116`, `:140`) | `GET /gop-y/cua-toi` `:146`, `GET /gop-y` `:155`, `POST /gop-y` `:176`, `PUT /gop-y/{id}` `:199` | — |
| 35 | `/ho-so` | `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:1` | không | `GET/PUT /ho-so` `:256`, `:316`, `POST /auth/doi-mat-khau` `:343` | — |

### 4.1 Ẩn/hiện chức năng trong trang (client)

| Nơi | Điều kiện | Nguồn |
|---|---|---|
| Học viên: nút thêm / cấp bù TK học code / sửa / xoá | `hoc_vien:create` / `:update` / `:update` / `:delete` | `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:8`, `:13`, `:176-177` |
| Chi tiết học viên: lộ trình, sửa, lớp | `lo_trinh:update`, `hoc_vien:update`, `lop_lich:update|create`, `lo_trinh:view` | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:19`, `:58`, `:105`, `:135`, `:260` |
| Chi tiết học viên: hiện **mật khẩu học code dạng rõ** "MK: …" | khi API trả `mat_khau_hoc_code` khác rỗng | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:54-56` |
| Panel lớp của học viên: thêm/sửa/xoá ghi danh | `lop_lich:create/update/delete` | `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:127-129` |
| Khóa học: tạo, sửa, xem học phí | `lop_lich:create`, `lop_lich:update`, admin (xem giá) | `qldt/src/CodeDream.Ui/Pages/KhoaHocPage.razor:7`, `:89`, `:148`; `qldt/src/CodeDream.Ui/Components/KhoaHocDetailModal.razor:11`, `:33`, `:70`, `:158` |
| Lớp học: tạo lớp, gán link học online | `lop_lich:create`, admin | `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:7`, `:12` |
| Chi tiết lớp: GV theo lớp, dạy thay, được dạy buổi | GV không kiêm admin/QL/lễ tân/sale; chỉ điểm danh/đánh giá buổi mình dạy; dạy thay không thấy tab "Đánh giá học sinh" | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:278-284`, `:127-132` |
| Chi tiết lớp: sửa ghi danh/lớp, nạp giờ vào lớp GV | `lop_lich:update`; `GET gv-vao-lop` chỉ admin/quan_ly | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:274-275`, `:431` |
| Chi tiết lớp: nút điểm danh | buổi không huỷ, đã đến giờ, `diem_danh:view` | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:364` |
| Chi tiết lớp: đồng hồ 30 giây tự vẽ lại | Timer 30 s | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:387-388` |
| Đánh giá cuối khoá: ghi / đóng lớp | admin, QL của lớp, GV/TG của lớp; đóng lớp cần `lop_lich:update` | `qldt/src/CodeDream.Ui/Components/LopDanhGiaCuoiKhoa.razor:121-124` |
| Công nợ: thu phí / hoàn phí | `hoc_phi:create` / `hoc_phi:update` | `qldt/src/CodeDream.Ui/Components/BangCongNo.razor:4`, `:61`, `:95` |
| Đơn từ: duyệt | admin/quan_ly; luật theo loại đơn `LoaiDonTu.DuocDuyet` | `qldt/src/CodeDream.Ui/Pages/DonTuPage.razor:199`, `:238-239` |
| Đơn nghỉ GV: thấy đơn | admin hoặc đơn của người khác (tab duyệt) / của mình | `qldt/src/CodeDream.Ui/Components/DonNghiGvDs.razor:82`, `:120-121` |
| Nhân sự: cột bậc lương, tài khoản, xoá | admin | `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:60`, `:90`, `:202`, `:232`; `qldt/src/CodeDream.Ui/Components/NhanSuCongTy.razor:113` |
| Nhân sự: hiện **mật khẩu ban đầu** của tài khoản nhân sự "MK: …" | khi API trả `mat_khau_ban_dau` | `qldt/src/CodeDream.Ui/Components/TaiKhoanNhanSuO.razor:13-15`, `:49` |
| Tạo lớp: tra lịch trống | admin/quan_ly | `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:214` |
| Thu từ trừ lương | biến `_admin` | `qldt/src/CodeDream.Ui/Components/ThuTruLuongTab.razor:110` |
| Lịch: bộ lọc GV/QL | admin, le_tan_ke_toan, sale ("xem tất cả") | `qldt/src/CodeDream.Ui/Pages/LichPage.razor:586` |
| Quyền học code (khóa học) | sửa khi `lop_lich:update` | `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:278` |
| Sửa học viên: phần quyền học code thêm | `lop_lich:view` | `qldt/src/CodeDream.Ui/Components/SuaHocVienModal.razor:94`, `:130` |

### 4.2 Component không được trang nào dùng

| Component | Gọi API | Nguồn |
|---|---|---|
| `DoiMatKhauModal` | `POST /auth/doi-mat-khau` | `qldt/src/CodeDream.Ui/Components/DoiMatKhauModal.razor:53` |
| `LopDanhGiaTab` | `GET /danh-gia?lop_hoc_id`, `DELETE /danh-gia/{id}` | `qldt/src/CodeDream.Ui/Components/LopDanhGiaTab.razor:114`, `:133` |

(Kiểm bằng tìm thẻ `<TenComponent` trong mọi `.razor`; chú thích ở `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:370` nói đánh giá từng buổi "thay cho tab Đánh giá cũ".)

## 5. Bảng API mà giao diện gọi (đầy đủ)

Đường dẫn tương đối với `ApiUrl` (mặc định `http://localhost:8080/api/v1`, `qldt/src/CodeDream.Web/Program.cs:12`), tức là thực tế `/api/v1/...`. `{id}` = tham số. Tổng: **205** cặp (phương thức, đường dẫn) khác nhau, trong đó 3 là URL dựng cho JS tự gọi. Gom từ 248 lời gọi. Quyền thật phải đối chiếu ở `qldt/src/CodeDream.Api/Endpoints` (API có 252 lời gọi `Map{Get,Post,Put,Delete}` — đếm thô bằng grep; khảo sát qldt-api phải liệt kê đủ).

### 5.1 auth, hồ sơ, thông báo, góp ý

| Phương thức + đường dẫn | Tham số query | Nơi gọi |
|---|---|---|
| `POST /auth/login` | — | `qldt/src/CodeDream.Ui/Services/AuthState.cs:43` |
| `GET /auth/me` | — | `qldt/src/CodeDream.Ui/Services/AuthState.cs:29` |
| `POST /auth/quen-mat-khau` | — | `qldt/src/CodeDream.Ui/Pages/Login.razor:109` |
| `POST /auth/doi-mat-khau` | — | `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:343`; `qldt/src/CodeDream.Ui/Components/DoiMatKhauModal.razor:53` |
| `GET /auth/nhan-vien` | `vai_tro` (giao_vien, tro_giang, quan_ly) hoặc không | `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:251`; `qldt/src/CodeDream.Ui/Pages/NhatKyPage.razor:196`; `qldt/src/CodeDream.Ui/Pages/LichPage.razor:641-642`; `qldt/src/CodeDream.Ui/Components/SuaBuoiModal.razor:138-139`; `qldt/src/CodeDream.Ui/Components/SuaLopModal.razor:201-204`; `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:261-272` |
| `POST /auth/nhan-vien` | — | `qldt/src/CodeDream.Ui/Components/TaoNhanSuModal.razor:66` |
| `GET /ho-so` | — | `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:256` |
| `PUT /ho-so` | — | `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:316` |
| `GET /thong-bao` | `trang`, `kich_thuoc` (=20) | `qldt/src/CodeDream.Ui/Components/ThongBaoChuong.razor:127` |
| `GET /thong-bao/chua-doc` | — | `qldt/src/CodeDream.Ui/Components/ThongBaoChuong.razor:103` |
| `PUT /thong-bao/{id}/da-doc` | — | `qldt/src/CodeDream.Ui/Components/ThongBaoChuong.razor:154` |
| `PUT /thong-bao/doc-tat-ca` | — | `qldt/src/CodeDream.Ui/Components/ThongBaoChuong.razor:169` |
| `GET /gop-y` | — | `qldt/src/CodeDream.Ui/Pages/GopYPage.razor:155` |
| `GET /gop-y/cua-toi` | — | `qldt/src/CodeDream.Ui/Pages/GopYPage.razor:146` |
| `POST /gop-y` | — | `qldt/src/CodeDream.Ui/Pages/GopYPage.razor:176` |
| `PUT /gop-y/{id}` | — | `qldt/src/CodeDream.Ui/Pages/GopYPage.razor:199` |

### 5.2 Học viên, ghi danh, đánh giá, cổng phụ huynh

| Phương thức + đường dẫn | Tham số query | Nơi gọi |
|---|---|---|
| `GET /hoc-vien` | `tu_khoa`, `trang`, `kich_thuoc` (200 hoặc 8) | `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:280`; `qldt/src/CodeDream.Ui/Components/LopGhiDanhModal.razor:147`, `:168`; `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:455` |
| `POST /hoc-vien` | — | `qldt/src/CodeDream.Ui/Components/TaoHocVienModal.razor:90` |
| `GET /hoc-vien/{id}` | — | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:243`; `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:147` |
| `PUT /hoc-vien/{id}` | — | `qldt/src/CodeDream.Ui/Components/SuaHocVienModal.razor:177` |
| `DELETE /hoc-vien/{id}` | — | `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:185` |
| `GET /hoc-vien/{id}/chuyen-can` | — | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:244` |
| `POST /hoc-vien/{id}/tai-khoan-hoc-code` | — (cấp lại TK học code) | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:287` |
| `POST /hoc-vien/tai-khoan-hoc-code/cap-bu` | — | `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:303` |
| `POST /ghi-danh` | — (body ẩn danh `hoc_vien_id`, `lop_hoc_id`) | `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:192` |
| `POST /ghi-danh/nhieu` | — | `qldt/src/CodeDream.Ui/Components/LopGhiDanhModal.razor:207` |
| `DELETE /ghi-danh/{id}` | — | `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:212` |
| `POST /ghi-danh/{id}/chuyen-lop` | — | `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:206`; `qldt/src/CodeDream.Ui/Components/ChuyenLopModal.razor:49` |
| `PUT /ghi-danh/{id}/trang-thai` | — | `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:200`; `qldt/src/CodeDream.Ui/Components/TrangThaiGhiDanhModal.razor:37` |
| `GET /danh-gia` | `hoc_vien_id` hoặc `lop_hoc_id` | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:264`; `qldt/src/CodeDream.Ui/Components/LopDanhGiaTab.razor:114` |
| `POST /danh-gia` | — | `qldt/src/CodeDream.Ui/Components/DanhGiaModal.razor:119` |
| `PUT /danh-gia/{id}` | — | `qldt/src/CodeDream.Ui/Components/DanhGiaModal.razor:109` |
| `DELETE /danh-gia/{id}` | — | `qldt/src/CodeDream.Ui/Components/LopDanhGiaTab.razor:133` |
| `POST /danh-gia/bao-cao-tien-do` | — | `qldt/src/CodeDream.Ui/Components/BaoCaoTienDoModal.razor:52` |
| `GET /cong-ph/con` | — | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:88` |
| `GET /cong-ph/con/{id}/lich` | `tu` (UTC, 14 ngày trước) | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:123`, `:128-129` |
| `GET /cong-ph/con/{id}/diem-danh` | — | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:133` |
| `GET /cong-ph/con/{id}/tien-do` | — | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:137` |
| `GET /cong-ph/con/{id}/hoc-phi` | — | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:141` |
| `POST /nhap/{loai}` | `xac_nhan` (0/1); `loai` ∈ `hoc-vien`, `lop-hoc`, `giao-vien`, `nhan-su`; multipart | `qldt/src/CodeDream.Ui/Components/NhapExcelModal.razor:137`; giá trị loai: `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:149`, `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:145`, `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:129` |

### 5.3 Khóa học, lớp, buổi, điểm danh, lịch

| Phương thức + đường dẫn | Tham số query | Nơi gọi |
|---|---|---|
| `GET /khoa-hoc` | `kich_thuoc` (200) hoặc không | `qldt/src/CodeDream.Ui/Pages/KhoaHocPage.razor:233`; `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:251`; `qldt/src/CodeDream.Ui/Components/SuaLopModal.razor:200`; `qldt/src/CodeDream.Ui/Components/KhoaHocTuVanFields.razor:37`; `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:85`; `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:260` |
| `POST /khoa-hoc` | — | `qldt/src/CodeDream.Ui/Components/TaoKhoaModal.razor:65` |
| `GET /khoa-hoc/{id}` | — | `qldt/src/CodeDream.Ui/Pages/KhoaHocChiTietPage.razor:194`, `:199`; `qldt/src/CodeDream.Ui/Components/KhoaHocDetailModal.razor:139` |
| `PUT /khoa-hoc/{id}` | — | `qldt/src/CodeDream.Ui/Components/KhoaHocDetailModal.razor:152` |
| `GET /khoa-hoc/{id}/khung-chuong-trinh` | — | `qldt/src/CodeDream.Ui/Pages/KhoaHocChiTietPage.razor:193` |
| `PUT /khoa-hoc/{id}/khung-chuong-trinh` | — | `qldt/src/CodeDream.Ui/Pages/KhoaHocChiTietPage.razor:281` |
| `GET /khoa-hoc/muc-hoc-code` | — | `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:287` |
| `PUT /khoa-hoc/muc-hoc-code` | — | `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:515` |
| `GET /khoa-hoc/muc-hoc-code/hoc-vien/{id}` | — | `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:482`; `qldt/src/CodeDream.Ui/Components/SuaHocVienModal.razor:133` |
| `PUT /khoa-hoc/muc-hoc-code/hoc-vien/{id}` | — | `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:525` |
| `GET /lop-hoc` | `trang`, `kich_thuoc` (200), `giao_vien_id`, `tro_giang_id` | `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:297`; `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:328-329`; `qldt/src/CodeDream.Ui/Components/ThuTruLuongTab.razor:121`; `qldt/src/CodeDream.Ui/Components/HocVienLopPanel.razor:137`; `qldt/src/CodeDream.Ui/Components/ChuyenLopModal.razor:34` |
| `POST /lop-hoc` | — | `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:281` |
| `POST /lop-hoc/gan-link-hoc-online` | — | `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:280` |
| `GET /lop-hoc/{id}` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:404` |
| `PUT /lop-hoc/{id}` | — | `qldt/src/CodeDream.Ui/Components/SuaLopModal.razor:214` |
| `GET /lop-hoc/{id}/buoi-hoc` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:405` |
| `GET /lop-hoc/{id}/ghi-danh` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:406` |
| `GET /lop-hoc/{id}/gv-vao-lop` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:434` |
| `POST /lop-hoc/{id}/dong-lop` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:507`; `qldt/src/CodeDream.Ui/Components/LopDanhGiaCuoiKhoa.razor:164` |
| `POST /lop-hoc/{id}/mo-lai` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:525` |
| `POST /lop-hoc/{id}/chuyen-chinh-thuc` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:563` |
| `POST /lop-hoc/{id}/sinh-lich` | — (`xoa_buoi_cu=true`) | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:598` |
| `GET /lop-hoc/{id}/thu-muc-luu-tru` | — | `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:583` |
| `GET /lop-hoc/{id}/danh-gia-cuoi-khoa` | — | `qldt/src/CodeDream.Ui/Components/LopDanhGiaCuoiKhoa.razor:129` |
| `PUT /lop-hoc/{id}/danh-gia-cuoi-khoa` | — | `qldt/src/CodeDream.Ui/Components/LopDanhGiaCuoiKhoa.razor:147` |
| `GET /lop-hoc/{id}/phieu-danh-gia/{hocVienId}` | `loai` | `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:88` |
| `PUT /lop-hoc/{id}/phieu-danh-gia/{hocVienId}` | `loai` | `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:217` |
| `POST /lop-hoc/{id}/phieu-danh-gia/{hocVienId}/luu-file` | `loai` | `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:243` |
| `POST /lop-hoc/{id}/luu-tru/tai-len` (URL cho JS) | `thu_muc` (= thư mục video/ảnh lớp) | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:462` |
| `GET /buoi-hoc` | `giao_vien_id`, `tro_giang_id`, `quan_ly_id`, `tu`, `den` | `qldt/src/CodeDream.Ui/Pages/LichPage.razor:651`; `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:345-346` |
| `PUT /buoi-hoc/{id}` | — | `qldt/src/CodeDream.Ui/Components/SuaBuoiModal.razor:177` |
| `GET /buoi-hoc/{id}/bai-hoc-code` | — | `qldt/src/CodeDream.Ui/Components/BtvnHocCodeChon.razor:238` |
| `GET /buoi-hoc/{id}/danh-gia` | — | `qldt/src/CodeDream.Ui/Components/DanhGiaBuoiModal.razor:197` |
| `PUT /buoi-hoc/{id}/danh-gia` | — | `qldt/src/CodeDream.Ui/Components/DanhGiaBuoiModal.razor:260` |
| `POST /buoi-hoc/{id}/danh-gia/anh` | multipart | `qldt/src/CodeDream.Ui/Components/DanhGiaBuoiModal.razor:309` |
| `GET /buoi-hoc/{id}/diem-danh` | — | `qldt/src/CodeDream.Ui/Components/LopDiemDanhModal.razor:111` |
| `POST /buoi-hoc/{id}/diem-danh` | — (body `{items}`) | `qldt/src/CodeDream.Ui/Components/LopDiemDanhModal.razor:138` |
| `GET /buoi-hoc/{id}/gv-vao-lop` | — | `qldt/src/CodeDream.Ui/Components/GvDiemDanhBuoi.razor:89` |
| `PUT /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId}` | — | `qldt/src/CodeDream.Ui/Components/GvDiemDanhBuoi.razor:169` |
| `DELETE /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId}` | — | `qldt/src/CodeDream.Ui/Components/GvDiemDanhBuoi.razor:177` |
| `GET /lich-trong` | `thu`, `bd`, `kt`, `tu`, `so_tuan` (TaoLopModal cố định 8) | `qldt/src/CodeDream.Ui/Pages/LichTrongPage.razor:216-217`; `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:239-241` |
| `GET /co-so` | — | `qldt/src/CodeDream.Ui/Pages/CoSoPage.razor:106`; `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:84`; `qldt/src/CodeDream.Ui/Components/SuaLopModal.razor:205`; `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:273` |
| `POST /co-so` | — | `qldt/src/CodeDream.Ui/Pages/CoSoPage.razor:144` |
| `PUT /co-so/{id}` | — | `qldt/src/CodeDream.Ui/Pages/CoSoPage.razor:143` |
| `DELETE /co-so/{id}` | — | `qldt/src/CodeDream.Ui/Pages/CoSoPage.razor:164` |
| `GET /phan-bo-quan-ly` | — | `qldt/src/CodeDream.Ui/Pages/PhanBoQuanLyPage.razor:200`; `qldt/src/CodeDream.Ui/Components/TaoLopModal.razor:266` |
| `PUT /phan-bo-quan-ly/so-lop-toi-da` | — | `qldt/src/CodeDream.Ui/Pages/PhanBoQuanLyPage.razor:322` |
| `PUT /phan-bo-quan-ly/lop/{id}` | — | `qldt/src/CodeDream.Ui/Pages/PhanBoQuanLyPage.razor:325` |
| `GET /phan-bo-quan-ly/goi-y-chia-deu` | — | `qldt/src/CodeDream.Ui/Pages/PhanBoQuanLyPage.razor:332` |
| `POST /phan-bo-quan-ly/chia-deu` | — | `qldt/src/CodeDream.Ui/Pages/PhanBoQuanLyPage.razor:348` |

### 5.4 Nhân sự, lương, trừ lương, giám sát, tài chính, công nợ

| Phương thức + đường dẫn | Tham số query | Nơi gọi |
|---|---|---|
| `GET /giao-vien` | — | `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:265`; `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:311`; `qldt/src/CodeDream.Ui/Components/LuongNhanVienTab.razor:314`; `qldt/src/CodeDream.Ui/Components/ThuTruLuongTab.razor:120` |
| `POST /giao-vien` | — | `qldt/src/CodeDream.Ui/Components/TaoGVModal.razor:97` |
| `PUT /giao-vien/{id}` | — | `qldt/src/CodeDream.Ui/Components/SuaGVModal.razor:125` |
| `DELETE /giao-vien/{id}` | — | `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:280` |
| `GET /giao-vien/{id}/ngan-hang` | — | `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:320` |
| `GET /nhan-su/tai-khoan` | — | `qldt/src/CodeDream.Ui/Pages/GiaoVienPage.razor:185` |
| `PUT /nhan-su/{id}` | — | `qldt/src/CodeDream.Ui/Components/SuaNhanSuModal.razor:104` |
| `DELETE /nhan-su/{id}` | — | `qldt/src/CodeDream.Ui/Components/NhanSuCongTy.razor:97` |
| `POST /nhan-su/{id}/cap-lai-mat-khau` | — | `qldt/src/CodeDream.Ui/Components/TaiKhoanNhanSuO.razor:49` |
| `GET /bac-giao-vien` | — | `qldt/src/CodeDream.Ui/Pages/BacGiaoVienPage.razor:106`; `qldt/src/CodeDream.Ui/Components/SuaGVModal.razor:99`; `qldt/src/CodeDream.Ui/Components/TaoGVModal.razor:85` |
| `POST /bac-giao-vien` | — | `qldt/src/CodeDream.Ui/Pages/BacGiaoVienPage.razor:141` |
| `PUT /bac-giao-vien/{id}` | — | `qldt/src/CodeDream.Ui/Pages/BacGiaoVienPage.razor:140` |
| `DELETE /bac-giao-vien/{id}` | — | `qldt/src/CodeDream.Ui/Pages/BacGiaoVienPage.razor:161` |
| `GET /luong-cua-toi` | `thang` | `qldt/src/CodeDream.Ui/Pages/LuongCuaToiPage.razor:247` |
| `POST /luong-cua-toi/xac-nhan` | — | `qldt/src/CodeDream.Ui/Pages/LuongCuaToiPage.razor:269` |
| `POST /luong-cua-toi/phan-hoi` | — | `qldt/src/CodeDream.Ui/Pages/LuongCuaToiPage.razor:290` |
| `GET /bao-cao/tong-quan` | — | `qldt/src/CodeDream.Ui/Pages/DashboardPage.razor:56` |
| `GET /bao-cao/van-hanh` | `thang` | `qldt/src/CodeDream.Ui/Pages/BaoCaoVanHanhPage.razor:210` |
| `GET /bao-cao/tai-chinh` | `thang` | `qldt/src/CodeDream.Ui/Components/TaiChinhTongQuanTab.razor:82`; `qldt/src/CodeDream.Ui/Components/LuongGvTab.razor:75` |
| `GET /bao-cao/thu` | `thang` | `qldt/src/CodeDream.Ui/Components/TaiChinhThuTab.razor:70` |
| `GET /bao-cao/luong-nhan-vien` | `thang`, `vai_tro` | `qldt/src/CodeDream.Ui/Components/LuongNhanVienTab.razor:350`; `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:355` |
| `POST /bao-cao/khoan-cong` | — | `qldt/src/CodeDream.Ui/Components/LuongNhanVienTab.razor:329` |
| `DELETE /bao-cao/khoan-cong/{id}` | — | `qldt/src/CodeDream.Ui/Components/BangKhoanCong.razor:76` |
| `GET /bao-cao/tra-luong/{nguoiDungId}` | `thang` | `qldt/src/CodeDream.Ui/Components/ThanhToanLuongModal.razor:135` |
| `POST /bao-cao/tra-luong/{nguoiDungId}` | — (gửi lại với `chap_nhan_lech=true` khi API trả 412) | `qldt/src/CodeDream.Ui/Components/ThanhToanLuongModal.razor:169`, `:171-176` |
| `DELETE /bao-cao/tra-luong/{nguoiDungId}` | `thang` | `qldt/src/CodeDream.Ui/Components/ThanhToanLuongModal.razor:200` |
| `GET /bao-cao/phan-hoi-luong` | `thang` | `qldt/src/CodeDream.Ui/Pages/PhanHoiLuongPage.razor:182` |
| `PUT /bao-cao/phan-hoi-luong/{id}/da-sua` | — | `qldt/src/CodeDream.Ui/Pages/PhanHoiLuongPage.razor:154-155` |
| `PUT /bao-cao/phan-hoi-luong/{id}/dong` | — | `qldt/src/CodeDream.Ui/Pages/PhanHoiLuongPage.razor:154-155` |
| `GET /tru-luong/loi` | — | `qldt/src/CodeDream.Ui/Pages/CauHinhTruLuongPage.razor:173` |
| `PUT /tru-luong/loi/{ma}` | — | `qldt/src/CodeDream.Ui/Pages/CauHinhTruLuongPage.razor:271` |
| `POST /tru-luong/tinh-lai` | — | `qldt/src/CodeDream.Ui/Pages/CauHinhTruLuongPage.razor:297` |
| `GET /tru-luong/khoan` | `thang`, `nguoi_dung_id`, `trang_thai` | `qldt/src/CodeDream.Ui/Components/ThuTruLuongTab.razor:145` |
| `POST /tru-luong/khoan` | — | `qldt/src/CodeDream.Ui/Components/ThuTruLuongTab.razor:179` |
| `DELETE /tru-luong/khoan/{id}` | — | `qldt/src/CodeDream.Ui/Components/BangKhoanTru.razor:181` |
| `PUT /tru-luong/khoan/{id}/mien` | — | `qldt/src/CodeDream.Ui/Components/BangKhoanTru.razor:162` |
| `PUT /tru-luong/khoan/{id}/bo-mien` | — | `qldt/src/CodeDream.Ui/Components/BangKhoanTru.razor:176` |
| `GET /giam-sat` | `nguoi_dung_id`, `thang` | `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:369` |
| `POST /giam-sat` | — | `qldt/src/CodeDream.Ui/Components/GiamSatModal.razor:111` |
| `PUT /giam-sat/{id}` | — | `qldt/src/CodeDream.Ui/Components/GiamSatModal.razor:103` |
| `DELETE /giam-sat/{id}` | — | `qldt/src/CodeDream.Ui/Pages/GiaoVienChiTietPage.razor:407` |
| `GET /cong-no` | `chi_con_no` (true/false) | `qldt/src/CodeDream.Ui/Components/BangCongNo.razor:106` |
| `POST /cong-no/nhac-phi` | — | `qldt/src/CodeDream.Ui/Components/BangCongNo.razor:126` |
| `POST /thanh-toan` | — | `qldt/src/CodeDream.Ui/Components/ThuPhiModal.razor:47` |
| `POST /thanh-toan/hoan` | — | `qldt/src/CodeDream.Ui/Components/HoanPhiModal.razor:65` |

### 5.5 Đơn từ, công việc, CRM

| Phương thức + đường dẫn | Tham số query | Nơi gọi |
|---|---|---|
| `GET /don-tu` | `loai`, `trang_thai`, `cua_toi` | `qldt/src/CodeDream.Ui/Pages/DonTuPage.razor:262` |
| `POST /don-tu` | — | `qldt/src/CodeDream.Ui/Components/TaoDonTuModal.razor:142` |
| `GET /don-tu/nhan-su` | — | `qldt/src/CodeDream.Ui/Components/TaoDonTuModal.razor:126` |
| `PUT /don-tu/{id}/duyet` | — | `qldt/src/CodeDream.Ui/Components/DuyetDonTuModal.razor:47` |
| `PUT /don-tu/{id}/huy` | — | `qldt/src/CodeDream.Ui/Pages/DonTuPage.razor:317` |
| `GET /don-nghi-gv` | `trang_thai` | `qldt/src/CodeDream.Ui/Components/DonNghiGvDs.razor:137` |
| `POST /don-nghi-gv` | — | `qldt/src/CodeDream.Ui/Components/TaoDonNghiModal.razor:225` |
| `GET /don-nghi-gv/lop-cua-toi` | — | `qldt/src/CodeDream.Ui/Components/TaoDonNghiModal.razor:153` |
| `GET /don-nghi-gv/lop/{id}/buoi-sap-toi` | — | `qldt/src/CodeDream.Ui/Components/TaoDonNghiModal.razor:176` |
| `GET /don-nghi-gv/{id}/giao-vien-ranh` | — | `qldt/src/CodeDream.Ui/Components/DuyetDonNghiModal.razor:112` |
| `PUT /don-nghi-gv/{id}/duyet` | — | `qldt/src/CodeDream.Ui/Components/DuyetDonNghiModal.razor:131` |
| `PUT /don-nghi-gv/{id}/huy` | — | `qldt/src/CodeDream.Ui/Components/DonNghiGvDs.razor:171` |
| `GET /cong-viec` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:238` |
| `GET /cong-viec/nhan-su` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:213` |
| `POST /cong-viec/cot` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:451` |
| `PUT /cong-viec/cot/{id}` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:452` |
| `DELETE /cong-viec/cot/{id}` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:474` |
| `PUT /cong-viec/cot/{id}/di-chuyen` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:383` |
| `POST /cong-viec/the` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:415` |
| `PUT /cong-viec/the/{id}` | — | `qldt/src/CodeDream.Ui/Components/TheCongViecModal.razor:138` |
| `DELETE /cong-viec/the/{id}` | — | `qldt/src/CodeDream.Ui/Components/TheCongViecModal.razor:148` |
| `PUT /cong-viec/the/{id}/di-chuyen` | — | `qldt/src/CodeDream.Ui/Pages/CongViecPage.razor:359`; `qldt/src/CodeDream.Ui/Components/TheCongViecModal.razor:154` |
| `GET /crm/leads` | `trang_thai` | `qldt/src/CodeDream.Ui/Pages/CrmPage.razor:118` |
| `POST /crm/leads` | — | `qldt/src/CodeDream.Ui/Components/TaoLeadModal.razor:53` |
| `PUT /crm/leads/{id}` | — | `qldt/src/CodeDream.Ui/Pages/CrmPage.razor:142` |
| `POST /crm/leads/{id}/chot` | — | `qldt/src/CodeDream.Ui/Pages/CrmPage.razor:158` |
| `GET /crm/pheu` | — | `qldt/src/CodeDream.Ui/Pages/CrmPage.razor:119` |

### 5.6 Lưu trữ file, nhật ký, Zalo

| Phương thức + đường dẫn | Tham số query | Nơi gọi |
|---|---|---|
| `GET /luu-tru` | `thu_muc_id`, `tim` | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:390` |
| `GET /luu-tru/thung-rac` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:386` |
| `GET /luu-tru/thu-muc` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:557` |
| `POST /luu-tru/thu-muc` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:534` |
| `POST /luu-tru/tai-len` (URL cho JS, multipart `files`) | `thu_muc_id` | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:463`, `qldt/src/CodeDream.Ui/wwwroot/js/luuTru.js:14-17` |
| `PUT /luu-tru/{id}/doi-ten` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:533` |
| `PUT /luu-tru/{id}/di-chuyen` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:585` |
| `DELETE /luu-tru/{id}` | — (vào thùng rác) | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:605` |
| `POST /luu-tru/{id}/khoi-phuc` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:608` |
| `DELETE /luu-tru/{id}/vinh-vien` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:613` |
| `POST /luu-tru/{id}/ma-tai-xuong` | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:650` |
| `GET /luu-tru/tai/{ma}` (URL cho trình duyệt, không token) | — | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:652` |
| `GET /luu-tru/{id}/tai-xuong` | — (xem trước, có token) | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:667` |
| `GET /luu-tru/cau-hinh` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:233` |
| `PUT /luu-tru/cau-hinh` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:304` |
| `PUT /luu-tru/cau-hinh/drive` | — (kèm file khoá JSON ≤ 64 KB) | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:285` |
| `POST /luu-tru/cau-hinh/drive/kiem-tra` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:324` |
| `GET /luu-tru/hang-doi-drive` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:344` |
| `POST /luu-tru/hang-doi-drive/gui-lai` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:361` |
| `POST /luu-tru/hang-doi-drive/{id}/gui-lai` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:363` |
| `POST /luu-tru/hang-doi-drive/{id}/luu-may-chu` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:368` |
| `DELETE /luu-tru/hang-doi-drive/{id}` | — | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:377` |
| `GET /nhat-ky` | `tim`, `nguoi_id`, `bang`, `hanh_dong`, `tu`, `den`, `trang`, `kich_thuoc` | `qldt/src/CodeDream.Ui/Pages/NhatKyPage.razor:206-208` |
| `GET /zalo/trang-thai` | — | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:270` |
| `GET /zalo/tin-nhan` | `trang`, `kich_thuoc` | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:296` |
| `PUT /zalo/cau-hinh` | — (body `app_id`, `app_secret`, `oa_secret`) | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:330` |
| `DELETE /zalo/cau-hinh` | — | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:378` |
| `POST /zalo/ket-noi` | — (body `quay_ve`; trả URL, trình duyệt chuyển sang Zalo) | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:350-351` |
| `POST /zalo/ngat-ket-noi` | — | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:364` |
| `GET /zalo/nhac-tu-dong` | — | `qldt/src/CodeDream.Ui/Components/ZaloTuDongTab.razor:418` |
| `PUT /zalo/nhac-tu-dong` | — | `qldt/src/CodeDream.Ui/Components/ZaloTuDongTab.razor:432` |
| `GET /zalo/nhac-tu-dong/xem-truoc` | — | `qldt/src/CodeDream.Ui/Components/ZaloTuDongTab.razor:453` |
| `GET /zalo/nhac-tu-dong/lich-su` | `loai`, `trang`, `kich_thuoc` (=20) | `qldt/src/CodeDream.Ui/Components/ZaloTuDongTab.razor:470` |
| `GET /zalo/lien-ket` | `tim`, `lien_ket`, `trang`, `kich_thuoc` | `qldt/src/CodeDream.Ui/Components/ZaloLienKetCard.razor:170` |
| `POST /zalo/hoc-sinh/{id}/ma-lien-ket` · `POST /zalo/phu-huynh/{id}/ma-lien-ket` | — | gốc `qldt/src/CodeDream.Ui/Components/ZaloLienKetCard.razor:156`; gọi `:208` |
| `DELETE /zalo/hoc-sinh/{id}/lien-ket` · `DELETE /zalo/phu-huynh/{id}/lien-ket` | — | `qldt/src/CodeDream.Ui/Components/ZaloLienKetCard.razor:156`, `:222` |
| `POST /zalo/hoc-sinh/{id}/gui-thu` · `POST /zalo/phu-huynh/{id}/gui-thu` | — | `qldt/src/CodeDream.Ui/Components/ZaloLienKetCard.razor:156`, `:245` |
| `GET /zalo/giao-vien` | `tim`, `lien_ket`, `trang`, `kich_thuoc` | `qldt/src/CodeDream.Ui/Components/ZaloGiaoVienCard.razor:137` |
| `POST /zalo/giao-vien/{id}/ma-lien-ket` | — | `qldt/src/CodeDream.Ui/Components/ZaloGiaoVienCard.razor:171` |
| `DELETE /zalo/giao-vien/{id}/lien-ket` | — | `qldt/src/CodeDream.Ui/Components/ZaloGiaoVienCard.razor:185` |
| `POST /zalo/giao-vien/{id}/gui-thu` | — | `qldt/src/CodeDream.Ui/Components/ZaloGiaoVienCard.razor:208` |

### 5.7 API có DTO trong Shared nhưng giao diện không gọi

| API | Ghi chú | Nguồn |
|---|---|---|
| `POST /thong-bao/thiet-bi` (đăng ký token FCM) | DTO `DangKyThietBiInput` có, API có endpoint, nhưng Ui/Mobile không gọi → app di động chưa đăng ký push | `qldt/src/CodeDream.Shared/Dtos/ThongBaoDtos.cs:3`, `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:37-43` |
| `DiemDanhOnlineInput`, `GvVaoLopOnlineInput` | DTO cho tích hợp lớp online, không dùng ở Ui | `qldt/src/CodeDream.Shared/Dtos/DiemDanhDtos.cs:38-48`, `qldt/src/CodeDream.Shared/Dtos/TruLuongDtos.cs:8-17` |

## 6. Cờ tính năng và cấu hình

### 6.1 Cờ tính năng

| Cờ | Giá trị | Ảnh hưởng ở giao diện | Nguồn |
|---|---|---|---|
| `TinhNang.Sale` | `false` (hằng `static readonly`, đổi phải build lại) | Ẩn menu CRM (`AppLayout.razor:154`), trang `/crm` chuyển hướng (`CrmPage.razor:108`), ẩn thẻ Lead/Tỷ lệ chuyển đổi ở Dashboard (`DashboardPage.razor:20`), ẩn lương sale (`LuongNhanVienTab.razor:8`, `:19`, `:38`), ẩn nút đăng nhập test "sale" (`Login.razor:54`), bỏ `/crm` khỏi `TrangChinh` (`AuthState.cs:87`) | `qldt/src/CodeDream.Shared/TinhNang.cs:4-8` |

### 6.2 Khoá cấu hình (không chép bí mật)

| Khoá | Nơi | Giá trị mặc định / ví dụ | Nguồn |
|---|---|---|---|
| `ApiUrl` | Web `wwwroot/appsettings.json` | `http://localhost:8080/api/v1` (DeepCode: `:4080`) | `qldt/src/CodeDream.Web/wwwroot/appsettings.json:2`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:2`, mặc định mã `qldt/src/CodeDream.Web/Program.cs:12` |
| `HocCodeUrl` | Web | `http://localhost:3100` (DeepCode: `:4100`) | `qldt/src/CodeDream.Web/wwwroot/appsettings.json:3`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:3`, `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:7` |
| `TenThuongHieu` | Web | "Code Dream" / "DeepCode" | `qldt/src/CodeDream.Web/wwwroot/appsettings.json:4`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:4`, `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:8` |
| `TenNgan` | Web | "CD" / "DC" | `qldt/src/CodeDream.Web/wwwroot/appsettings.json:5`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:5`, `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:9` |
| Tiêu đề tab | Tính từ thương hiệu | "{TenThuongHieu} — Quản lý Đào tạo" | `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:22` |
| Môi trường (chọn thương hiệu) | Header `Blazor-Environment` / `ASPNETCORE_ENVIRONMENT` | `Development` (launchSettings) | `qldt/src/CodeDream.Web/Properties/launchSettings.json:7`, `qldt/src/CodeDream.Web/wwwroot/index.html:46-60` |
| Cổng web dev | launchSettings | `http://localhost:3000` | `qldt/src/CodeDream.Web/Properties/launchSettings.json:6` |
| `ApiUrl` mobile | Hằng trong mã | Android emulator `http://10.0.2.2:8080/api/v1`, iOS `http://localhost:8080/api/v1` ("đổi khi phát hành") | `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |

### 6.3 Khoá lưu ở trình duyệt (localStorage)

| Khoá | Nội dung | Nguồn |
|---|---|---|
| `cd_token` | JWT đăng nhập (web) | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:111` |
| `cd_sidebar_thu_gon` | menu thu gọn | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:167` |
| `cd_menu_nhom_dong` | nhóm menu đang đóng | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:168` |
| `cd_che_do_mau` | sáng/tối (mặc định tối) | `qldt/src/CodeDream.Web/wwwroot/index.html:22-27`, `qldt/src/CodeDream.Ui/wwwroot/js/giao-dien.js:7`, `:18` |
| `cd_so_dong_trang` | số dòng/trang (50, 100, 150, 200; mặc định 50) | `qldt/src/CodeDream.Ui/Services/SoDongTrang.cs:8-10` |
| `cd_khoa_hoc_kieu` | kiểu xem khoá học | `qldt/src/CodeDream.Ui/Pages/KhoaHocPage.razor:150` |
| `cd_lich_che_do`, `cd_lich_an_khoa` | chế độ lịch, ẩn khoá | `qldt/src/CodeDream.Ui/Pages/LichPage.razor:453-454` |

## 7. App di động (CodeDream.Mobile)

| Mục | Chi tiết | Nguồn |
|---|---|---|
| Nền tảng | Android (min SDK 24.0) và iOS (min 15.0) | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4`, `:16-17` |
| Định danh | `ApplicationId = vn.edu.codedream.qldt`, tiêu đề "Code Dream", phiên bản 1.0 (1) | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:12-15`, `qldt/src/CodeDream.Mobile/App.xaml.cs:8` |
| Kiến trúc | `BlazorWebView` (HostPage `wwwroot/index.html`) chạy `CodeDream.Ui.AppRouter` → cùng mọi trang/menu/quyền như web | `qldt/src/CodeDream.Mobile/MainPage.xaml:7-11`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:15-21` |
| Chức năng | Không có trang riêng cho mobile; toàn bộ chức năng = bảng 4 (theo vai trò). Không thấy mã nào riêng cho phụ huynh/học sinh ngoài `/cong-ph` dùng chung | `qldt/src/CodeDream.Mobile/MainPage.xaml:9` |
| Gọi API | Dùng chung `ApiClient` (HttpClient, Bearer) với `ApiUrl` hằng trong mã, giao thức `http` | `qldt/src/CodeDream.Mobile/MauiProgram.cs:8-10`, `:21` |
| Lưu token | `SecureStorage` khoá `cd_token` | `qldt/src/CodeDream.Mobile/MauiProgram.cs:27-40` |
| Android | `allowBackup="false"`, `usesCleartextTraffic="true"`; quyền `INTERNET`, `ACCESS_NETWORK_STATE` | `qldt/src/CodeDream.Mobile/Platforms/Android/AndroidManifest.xml:3-5` |
| iOS | ATS: `NSAllowsLocalNetworking=true`; hướng màn hình dọc + ngang | `qldt/src/CodeDream.Mobile/Platforms/iOS/Info.plist:16-28` |
| Công cụ dev | `AddBlazorWebViewDeveloperTools()` chỉ khi `DEBUG` | `qldt/src/CodeDream.Mobile/MauiProgram.cs:17-19` |
| Thương hiệu | Không đọc cấu hình thương hiệu → luôn "Code Dream"/"CD"; link "Hỏi đáp học code" trỏ `http://localhost:3100/thay-co/` | `qldt/src/CodeDream.Mobile/MauiProgram.cs:21`, `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:7-9`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:109` |
| Tài nguyên | `index.html` mobile nạp Google Fonts, tabler, theme.css; **không** nạp `xac-nhan.js`, `giao-dien-dropx.css`, `menu-trai.css`, `trang-khoa-ho-so.css`, `hanh-chinh.css` như web | `qldt/src/CodeDream.Mobile/wwwroot/index.html:9-11`, `:21`; so với `qldt/src/CodeDream.Web/wwwroot/index.html:12-18`, `:43` |
| Push | Không gọi `POST /thong-bao/thiet-bi`; không có thư viện Firebase trong csproj | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:25-28` |
| Build | Không nằm trong `CodeDream.slnx` | `qldt/CodeDream.slnx:1-11` |

## 8. Kho dữ liệu và trường dữ liệu cá nhân (model/DTO trong Shared)

Giao diện không có kho dữ liệu riêng ngoài localStorage/SecureStorage (mục 6.3, 7). Model trong `CodeDream.Shared/Models` là entity dùng chung với API (bảng CSDL do API quản lý — xem khảo sát qldt-api).

### 8.1 Trường dữ liệu cá nhân

| Đối tượng | Trường cá nhân | Ẩn khỏi JSON? | Nguồn |
|---|---|---|---|
| `HocVien` (học sinh, thường là trẻ vị thành niên — ⚠️ cần xác nhận độ tuổi) | `ho_ten`, `ngay_sinh`, `ngay_vao`, `gioi_tinh`, `truong`, `so_dien_thoai`, `email`, `ghi_chu` | Không | `qldt/src/CodeDream.Shared/Models/Student.cs:20-31` |
| `HocVien` | `tai_khoan_hoc_code`, **`mat_khau_hoc_code` (dạng rõ)** | Trả khi khác null | `qldt/src/CodeDream.Shared/Models/Student.cs:37-43` |
| `HocVien` | `zalo_user_id`, `zalo_lien_ket_luc` | Trả khi khác null | `qldt/src/CodeDream.Shared/Models/Student.cs:63-68` |
| `HocVien` | `ZaloMaLienKet`, `ZaloMaHetHan`, `MucHocCodeThem`, `HanMucHocCodeThem`, `GhiChuMucHocCodeThem` | `[JsonIgnore]` | `qldt/src/CodeDream.Shared/Models/Student.cs:49-58`, `:70-74` |
| `PhuHuynh` | `ho_ten`, `so_dien_thoai`, `email`, `quan_he`, `zalo_user_id` | Không / khi khác null | `qldt/src/CodeDream.Shared/Models/Student.cs:86-98` |
| Input học viên | `bo_ho_ten`, `bo_sdt`, `me_ho_ten`, `me_sdt`, `mat_khau_hoc_code` | — | `qldt/src/CodeDream.Shared/Dtos/HocVienDtos.cs:29-32`, `:51-58` |
| `NguoiDung` (nhân sự, PH, HS) | `ho_ten`, `so_dien_thoai`, `email`, `ma_nhan_vien`, `phong_ban`, `chuc_vu`, `ngay_sinh`, `noi_cong_tac`, `bang_cap`, `luong_moi_buoi` | Không | `qldt/src/CodeDream.Shared/Models/User.cs:39-41`, `:56-88` |
| `NguoiDung` | `MatKhau` (bcrypt), `MatKhauBanDau` (rõ), Zalo, `GioiTinh`, `DiaChi`, `NganHang`, `SoTaiKhoan`, `ChuTaiKhoan` | `[JsonIgnore]` | `qldt/src/CodeDream.Shared/Models/User.cs:43-54`, `:67-78`, `:98-104` |
| `AnhQrNganHang` | ảnh QR chuyển khoản (data URL, ~2 MB) | bảng riêng | `qldt/src/CodeDream.Shared/Models/User.cs:112-117` |
| `HoSoCuaToi` / `CapNhatHoSoInput` | thêm `dia_chi`, `gioi_tinh`, ngân hàng, `so_tai_khoan`, `chu_tai_khoan`, `anh_qr_ngan_hang` | (DTO riêng, chỉ chính mình) | `qldt/src/CodeDream.Shared/Dtos/HoSoDtos.cs:8-52` |
| `NganHangNhanVien` | ngân hàng, số TK, chủ TK, QR (admin xem để trả lương) | — | `qldt/src/CodeDream.Shared/Dtos/HoSoDtos.cs:55-61` |
| `TaiKhoanNhanSu` | `tai_khoan`, **`mat_khau_ban_dau` (rõ)** — "chỉ admin xem" | — | `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:118-125` |
| `GiaoVienChiTiet` | sđt, email, ngày sinh ("chỉ trả cho Admin và Quản lý"), nơi công tác | — | `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:138-152` |

### 8.2 DTO/model chính theo file

| File | Lớp chính | Nguồn |
|---|---|---|
| Auth | `DangNhapInput`, `TaoNhanVienInput`, `DoiMatKhauInput`, `TaoGiaoVienInput`, `CapNhatNhanSuInput`, `CapNhatGiaoVienInput`, `TaiKhoanNhanSu`, `TokenOutput`, `GiaoVienChiTiet` | `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:8-138` |
| Học viên | `TaoHocVienInput`, `CapNhatHocVienInput`, `TaoPhuHuynhInput`, `CapNhatPhuHuynhInput`, `LienKetInput` | `qldt/src/CodeDream.Shared/Dtos/HocVienDtos.cs:8-91` |
| Lớp/khoá | `TaoKhoaHocInput` … `CapNhatTrangThaiGhiDanhInput` (16 lớp) | `qldt/src/CodeDream.Shared/Dtos/LopHocDtos.cs:10-236` |
| Lương | `LuongGiaoVien`, `BangLuongNhanVien`, `LuongCuaToi`, `ThongTinTraLuong`, `DanhDauTraLuongInput`… (19 lớp) | `qldt/src/CodeDream.Shared/Dtos/LuongDtos.cs:6-243` |
| Trừ lương | `LoiTruLuongOutput`, `ThemKhoanTruInput`, `DanhSachKhoanTru`, `GvVaoLop*`… | `qldt/src/CodeDream.Shared/Dtos/TruLuongDtos.cs:8-193` |
| Lưu trữ | `MucLuuTru`, `ThuMucLuuTru` (có `ToiDaMoiFile`), `CauHinhLuuTruDto`, `MucHangDoiDrive`… | `qldt/src/CodeDream.Shared/Dtos/LuuTruDtos.cs:6-174` |
| Zalo / nhắc tự động | `ZaloTrangThai`, `ZaloCauHinhInput`, `ZaloLienKetHocSinh`, `CauHinhNhacTuDong`… | `qldt/src/CodeDream.Shared/Dtos/ZaloDtos.cs:3-123`, `qldt/src/CodeDream.Shared/Dtos/NhacTuDongDtos.cs:7-265` |
| Đơn từ/công việc | `TaoDonTuInput`, `DonTuItem`, `BangCongViec`, `TheCongViecDto`… | `qldt/src/CodeDream.Shared/Dtos/DonTuDtos.cs:4-131` |
| Đánh giá | `DanhGiaBuoi*`, `DanhGiaCuoiKhoaHv`, `PhieuDanhGiaDto`, `BaoCaoTienDoInput` | `qldt/src/CodeDream.Shared/Dtos/DanhGiaBuoiDtos.cs:4-58`, `qldt/src/CodeDream.Shared/Dtos/CuoiKhoaDtos.cs:4-49`, `qldt/src/CodeDream.Shared/Dtos/DanhGiaDtos.cs:8-51` |
| Tài chính | `GhiNhanThanhToanInput`, `HoanPhiInput`, `CongNo`, `KetQuaNhacPhi` | `qldt/src/CodeDream.Shared/Dtos/TaiChinhDtos.cs:14-51` |
| Model nghiệp vụ | `KhoaHoc`, `LopHoc`, `BuoiHoc`, `GhiDanh` (`Course.cs`); `DiemDanh`, `ThanhToan`, `BaiTapDanhGia`, `GopY`, `NhatKyThaoTac`, `ZaloTinNhan`, `KhoanTruLuong`… (`Operations.cs`); `Lead`, `ThongBao`, `ThietBi` (`Crm.cs`); `DonTu`, `TheCongViec` (`HanhChinh.cs`); `TepLuuTru`… (`LuuTru.cs`) | `qldt/src/CodeDream.Shared/Models/Course.cs:6-370`, `qldt/src/CodeDream.Shared/Models/Operations.cs:40-820`, `qldt/src/CodeDream.Shared/Models/Crm.cs:28-122`, `qldt/src/CodeDream.Shared/Models/HanhChinh.cs:77-153`, `qldt/src/CodeDream.Shared/Models/LuuTru.cs:8-199` |
| Kiểm hợp lệ | `[Uuid]` (UUID v4 chữ thường), `[Min(n)]` (chuỗi đếm rune, số, danh sách), RFC3339 | `qldt/src/CodeDream.Shared/Dtos/DtoHelpers.cs:13-55` |

## 9. Con số giới hạn phía giao diện

| Giới hạn | Giá trị | Nguồn |
|---|---|---|
| Mật khẩu mới/khởi tạo tối thiểu (DTO) | 6 ký tự | `qldt/src/CodeDream.Shared/Dtos/AuthDtos.cs:28`, `:39`, `:53` |
| Họ tên hồ sơ / SĐT / địa chỉ / ngân hàng / số TK / chủ TK | 150 / 20 / 255 / 100 / 30 / 100 ký tự | `qldt/src/CodeDream.Shared/Dtos/HoSoDtos.cs:33-49` |
| Ảnh QR ngân hàng | ≤ 2 MB, png/jpeg/webp | `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:75`, `:230`, `:291` |
| File Excel nhập | ≤ 5 MB | `qldt/src/CodeDream.Ui/Components/NhapExcelModal.razor:96`, `:110` |
| File khoá JSON Google Drive | ≤ 64 KB | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:191-192`, `:259` |
| File tải lên kho lưu trữ | mặc định client 1 GB, ghi đè bằng `toi_da_moi_file` từ API | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:305`, `:393`, `:473` |
| Xem trước file trong trang | ≤ 50 MB | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:693-694` |
| BTVN học code mỗi buổi | tối đa 50 bài; hiện tối đa 150 bài khớp | `qldt/src/CodeDream.Ui/Components/BtvnHocCodeChon.razor:181-183` |
| Gửi đánh giá buổi | trong 12 tiếng sau buổi (chữ hướng dẫn) | `qldt/src/CodeDream.Ui/Components/DanhGiaBuoiModal.razor:114`, `:150` |
| Kích thước trang danh sách | 50/100/150/200 (mặc định 50); thông báo 20; lịch sử nhắc Zalo 20; danh sách học viên/lớp/khoá tải 200 | `qldt/src/CodeDream.Ui/Services/SoDongTrang.cs:8-9`, `qldt/src/CodeDream.Ui/Components/ThongBaoChuong.razor:75`, `qldt/src/CodeDream.Ui/Components/ZaloTuDongTab.razor:274`, `qldt/src/CodeDream.Ui/Pages/HocVienPage.razor:280` |
| Lịch tuần | 07:00–22:00; tối đa 4 buổi/ô tháng | `qldt/src/CodeDream.Ui/Pages/LichPage.razor:364-365`, `:452` |
| Lịch cổng PH | từ 14 ngày trước | `qldt/src/CodeDream.Ui/Pages/CongPhPage.razor:127-128` |
| Múi giờ hiển thị | +07:00 cố định | ví dụ `qldt/src/CodeDream.Ui/Components/GvDiemDanhBuoi.razor:73` |
| Link do người dùng nhập | chỉ http/https mới hiện/nhận | `qldt/src/CodeDream.Ui/Services/Format.cs:127-128`, `qldt/src/CodeDream.Ui/Components/DanhGiaModal.razor:102` |

## 10. Phụ thuộc ngoài

| Phụ thuộc | Dùng cho | Nguồn |
|---|---|---|
| Google Fonts (`fonts.googleapis.com`) | Phông Be Vietnam Pro, Inter — trình duyệt/app gọi máy chủ Google mỗi lần tải | `qldt/src/CodeDream.Web/wwwroot/index.html:11-12`, `qldt/src/CodeDream.Mobile/wwwroot/index.html:9` |
| Tabler CSS (đóng gói sẵn) | Giao diện | `qldt/src/CodeDream.Ui/wwwroot/vendor/tabler/tabler.min.css` (tham chiếu `qldt/src/CodeDream.Web/wwwroot/index.html:13`) |
| Web học code (HocCode) | Link "Hỏi đáp học code" `{HocCodeUrl}/thay-co/`; tab "Quyền học code" cần web học code chạy và "cùng khoá tích hợp" | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:109`, `qldt/src/CodeDream.Ui/Components/MucHocCodeTab.razor:25` |
| Lớp học online (HocOnline) | Nút "Gán link học online" gọi API; link học mở tab mới | `qldt/src/CodeDream.Ui/Pages/LopHocPage.razor:14`, `:280`; `qldt/src/CodeDream.Ui/Pages/LopHocChiTiet.razor:35-39` |
| Zalo OA | Kết nối OA: API trả URL cấp quyền, trình duyệt `forceLoad` sang Zalo; quay về `?zalo=ok` | `qldt/src/CodeDream.Ui/Pages/ZaloOaPage.razor:350-351`, `:254-255` |
| Google Drive | Cài đặt lưu trữ ngoài (file khoá JSON) | `qldt/src/CodeDream.Ui/Components/CaiDatLuuModal.razor:285`, `:324` |
| Mẫu Excel nhập | `wwwroot/mau-import/{giao-vien,hoc-vien,lop-hoc,nhan-su}.xlsx` | thư mục `qldt/src/CodeDream.Ui/wwwroot/mau-import/` |
| Web tuyển sinh | Không thấy tham chiếu trong Ui/Web/Mobile | (tìm "tuyen-sinh" trong Ui: chỉ DTO `TuyenSinhNguon` `qldt/src/CodeDream.Shared/Dtos/BaoCaoDtos.cs:32`) |

## 11. Chỗ code lệch README / tài liệu cũ

| # | Code | README / tài liệu | Nguồn hai bên |
|---|---|---|---|
| 1 | 8 vai trò, có `tro_giang` | "7 vai trò" (không có trợ giảng) | `qldt/src/CodeDream.Shared/Models/User.cs:6-16` ↔ `qldt/README.md:127-129` |
| 2 | API cho phép gọi `POST /auth/quen-mat-khau` khi chưa đăng nhập (trang login gọi) | "yêu cầu Bearer trừ `/health` và `/auth/login`" | `qldt/src/CodeDream.Ui/Pages/Login.razor:109`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:31` ↔ `qldt/README.md:118` (⚠️ cần đối chiếu cơ chế xác thực của API trong khảo sát qldt-api) |
| 3 | App di động là cùng giao diện nhân sự; không có chức năng riêng cho PH/HS, không đăng ký push | "web + app cho nhân viên và app cho phụ huynh/học sinh"; "Thông báo đẩy: Firebase … đang stub" | `qldt/src/CodeDream.Mobile/MainPage.xaml:9` ↔ `qldt/README.md:4`, `:20` |
| 4 | Mobile không đọc cấu hình thương hiệu/HocCodeUrl, ApiUrl hằng `http://` | README chỉ nói "Địa chỉ API của app đặt ở MauiProgram.cs"; ADR 0008 (một repo, thương hiệu bằng cấu hình) | `qldt/src/CodeDream.Mobile/MauiProgram.cs:8-10`, `:21` ↔ `qldt/README.md:57`, `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md` |
| 5 | Chuông thông báo không dùng `du_lieu` (deep-link) để mở trang; chỉ hiện tiêu đề/nội dung/nút "Đã đọc" | Tài liệu cũ hoc-code URD: "Nhận thông báo trên chuông QLĐT … bấm là mở đúng câu, link `/thay-co/#<id>`" | `qldt/src/CodeDream.Ui/Components/ThongBaoChuong.razor:39-57`, `qldt/src/CodeDream.Shared/Models/Crm.cs:115-116` ↔ `git show HEAD:hoc-code/docs/02-URD.md` dòng 82 |
| 6 | Trợ giảng không có quyền dữ liệu nhưng menu vẫn cho vào Lưu trữ file, Đơn từ, Công việc, Góp ý | Chú thích ma trận: trợ giảng "hiện chưa có quyền truy cập dữ liệu" | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:135-136`, `:161-163` ↔ `qldt/src/CodeDream.Shared/Models/Permission.cs:95-97` |
| 7 | Ma trận chú thích nói PH/HS có "X(mình)" với Lớp & lịch, Điểm danh, Lộ trình, Học phí | Quyền mặc định PH/HS là `[]`, xử lý bằng lọc quan hệ (cổng `/cong-ph/...`) | `qldt/src/CodeDream.Shared/Models/Permission.cs:51-54` ↔ `qldt/src/CodeDream.Shared/Models/Permission.cs:103` (cùng file, chú thích vs dữ liệu) |
| 8 | Menu "Học phí & công nợ" không cho admin (admin xem ở Chi & Thu → Công nợ) | Chú thích `HocPhiPage`: "dành cho Quản lý" — khớp; nhưng ma trận chú thích lễ tân/kế toán T với học phí | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:149`, `qldt/src/CodeDream.Ui/Pages/HocPhiPage.razor:3` (ghi để người viết ma trận biết, không phải mâu thuẫn chắc chắn) |
| 9 | Khối đăng nhập test hiện vô điều kiện | README nói "Mật khẩu mẫu … dùng 123456" cho dữ liệu seed — không nói trang login hiện sẵn tài khoản | `qldt/src/CodeDream.Ui/Pages/Login.razor:51-78` ↔ `qldt/README.md:44` |

## 12. Điểm rủi ro/bảo mật quan sát được (chỉ ghi, không sửa)

| # | Quan sát | Nguồn |
|---|---|---|
| 1 | Tài khoản + mật khẩu test (gồm SĐT một giáo viên thật) ghi cứng và hiện trên trang đăng nhập | `qldt/src/CodeDream.Ui/Pages/Login.razor:51-78` |
| 2 | JWT ở `localStorage` (web) — đọc được bởi mọi JS cùng origin (XSS) | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:109-130` |
| 3 | Đăng xuất không thu hồi token phía máy chủ | `qldt/src/CodeDream.Ui/Services/AuthState.cs:52-57` |
| 4 | Mật khẩu học code của học sinh và mật khẩu ban đầu nhân sự hiển thị dạng rõ | `qldt/src/CodeDream.Ui/Components/HocVienDetail.razor:54-56`, `qldt/src/CodeDream.Ui/Components/TaiKhoanNhanSuO.razor:13-15` |
| 5 | Mobile dùng `http` và cho phép cleartext trên Android | `qldt/src/CodeDream.Mobile/MauiProgram.cs:8-10`, `qldt/src/CodeDream.Mobile/Platforms/Android/AndroidManifest.xml:3` |
| 6 | Nhiều trang không chặn phía client (vd `/tai-chinh`, `/hoc-phi`, `/phan-bo-quan-ly`, `/phan-hoi-luong`, `/luong-cua-toi`, `/cong-ph`) — an toàn phụ thuộc hoàn toàn vào API | bảng 4 |
| 7 | Gọi Google Fonts từ trình duyệt/app: lộ IP người dùng cho bên thứ ba | `qldt/src/CodeDream.Web/wwwroot/index.html:12`, `qldt/src/CodeDream.Mobile/wwwroot/index.html:9` |
| 8 | Link tải xuống `GET /luu-tru/tai/{ma}` không có token — an toàn dựa vào mã tạm (hạn, dùng một lần?) | `qldt/src/CodeDream.Ui/Pages/LuuTruPage.razor:648-652` |
| 9 | CORS API mặc định `*` (biến `CORS_ORIGINS`) — liên quan web gọi API khác cổng | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:74`, `qldt/src/CodeDream.Api/Program.cs:21-24` |

## Điều chưa rõ

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
|---|---|---|---|
| 1 | Cặp tài khoản/mật khẩu "đăng nhập nhanh (test)" có còn đúng trên máy chủ thật không? Giáo viên trong danh sách có biết số điện thoại của mình nằm trong mã nguồn tải về trình duyệt không? | Chủ dự án | Rủi ro lộ tài khoản, dữ liệu cá nhân |
| 2 | App di động đã từng phát hành (Play Store/App Store) chưa, hay chỉ chạy thử? Địa chỉ API thật là gì, có HTTPS không? | Chủ dự án / vận hành | Phạm vi tài liệu triển khai, rủi ro cleartext |
| 3 | App di động dành cho ai (nhân viên hay phụ huynh/học sinh)? README nói cả hai, code là cùng giao diện | Chủ dự án | BRD/URD |
| 4 | DeepCode có app di động riêng không? (Mobile không đọc cấu hình thương hiệu) | Chủ dự án | Kiến trúc, ADR 0008 |
| 5 | Thông báo trong chuông có cần bấm để mở trang (deep-link `du_lieu`) không? Hiện không làm | Giáo viên / chủ dự án | URD, truy vết với HocCode |
| 6 | `mat_khau_hoc_code` và `mat_khau_ban_dau` trả về cho những vai trò nào? (Ui chỉ hiện khi API trả) | Đối chiếu khảo sát qldt-api | Ma trận phân quyền dữ liệu, rủi ro |
| 7 | Mã tải xuống `/luu-tru/tai/{ma}` hết hạn sau bao lâu, dùng mấy lần? | Đối chiếu code API | Bảo mật lưu trữ |
| 8 | Trên mobile, các hộp xác nhận gọi `cdXacNhan` (định nghĩa trong `xac-nhan.js`, `qldt/src/CodeDream.Ui/wwwroot/js/xac-nhan.js:12`) có chạy không, khi `index.html` mobile không nạp file này? (32 chỗ gọi trong Ui) | Lập trình viên (chạy thử) | Chức năng xoá/duyệt trên mobile |
| 9 | Hai component không dùng (`DoiMatKhauModal`, `LopDanhGiaTab`) có nên giữ? | Lập trình viên | Phạm vi đặc tả |
| 10 | Thời hạn lưu dữ liệu học sinh, người duyệt tài liệu, thứ tự ưu tiên rủi ro, phạm vi loại trừ — chưa có trong code | Chủ dự án | Mọi tài liệu |
| 11 | Học sinh trong `HocVien` có phải trẻ em dưới 16 tuổi (dữ liệu trẻ em theo NĐ 13/2023)? Code có `ngay_sinh`, `truong` nhưng không phân loại | Chủ dự án, cần pháp chế xác nhận | Hồ sơ dữ liệu cá nhân |
