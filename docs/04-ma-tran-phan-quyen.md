# 04 · Ma trận phân quyền — tổng quan

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL-04-PQ |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của repo CodeDream-HocCode, khi đó chỉ có web học code) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và đại diện giáo viên (xem [Câu hỏi mở](#câu-hỏi-mở), số 1) |
| Trạng thái | Bản nháp chờ duyệt |
| Chuẩn | OWASP ASVS 4.0 mức L1 (chương V4 Kiểm soát truy cập, V1.4 kiến trúc kiểm soát truy cập); ISO/IEC/IEEE 29148 (yêu cầu kiểm chứng được) |
| Phạm vi code | `hoc-code/`, `qldt/`, `hoc-online/`, `scripts/`, `compose.yaml` (nhánh `gop-monorepo`) |
| Nguyên tắc | Quyền tối thiểu; từ chối mặc định; kiểm quyền ở máy chủ, giao diện chỉ ẩn/hiện. Mỗi dòng ghi "Đã làm" (có trong code, kèm nguồn) hoặc "Đề xuất" (chưa có) |

## Phạm vi tài liệu

Đây là **tài liệu tổng quan** của bộ ma trận phân quyền. Nó trả lời bốn câu hỏi chung cho cả hệ sinh thái:

1. Mỗi hệ thống có những vai trò nào (mục 2).
2. Một tài khoản QLĐT được dùng ở web học code và lớp học online với vai trò gì, phạm vi lớp do ai quyết (mục 3).
3. Hệ thống nào mở ở tầng mạng nào: chính máy chủ, mạng nội bộ (LAN/Wi‑Fi), Tailscale, Internet công khai; cấu hình nằm ở đâu (mục 4).
4. Các máy chủ xác thực nhau bằng khoá nào (mục 5).

Tài liệu này **không** liệt kê từng route. Ma trận chức năng × vai trò, API × vai trò và dữ liệu (CRUD) × vai trò của từng hệ thống nằm ở ba tài liệu con:

| Tài liệu | Hệ thống | Gồm cả |
| --- | --- | --- |
| [04.1-PQ-hoc-code.md](04.1-PQ-hoc-code.md) | Web học code HocCode (phần chung CodeDream và DeepCode) | Route tích hợp HocCode **nhận**: `/api/tich-hop/qldt/*` (máy chủ QLĐT gọi), `/api/tich-hop/tuyen-sinh/cham` (web tuyển sinh gọi) |
| [04.2-PQ-qldt.md](04.2-PQ-qldt.md) | QLĐT: API, web Blazor, app di động | Route tích hợp QLĐT **nhận**: `/api/v1/tich-hop/hoc-code/*`, `/api/v1/tich-hop/tuyen-sinh/*`, Zalo (`/api/v1/zalo/callback`, `/api/v1/zalo/webhook`) |
| [04.3-PQ-hoc-online.md](04.3-PQ-hoc-online.md) | Lớp học online HocOnline | Quyền trong phòng LiveKit, giám sát AI |

Web tuyển sinh **không có mã trong repo** (thư mục gốc chỉ có `hoc-code/`, `qldt/`, `hoc-online/`, `scripts/`, `docs/`; tìm `tuyen-sinh`/`tuyensinh` trong mọi tệp `*.csproj` không thấy dự án nào). Quyền của nó chỉ thể hiện qua các route tích hợp phía nhận (QLĐT và HocCode), ghi ở 04.1 và 04.2.

Tài liệu liên quan: kiến trúc [05-kien-truc.md](05-kien-truc.md), đặc tả API [07-dac-ta-api.md](07-dac-ta-api.md), triển khai [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md), bảo mật và sổ rủi ro [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

Ký hiệu: ✅ được phép · ❌ bị chặn · 🔸 được phép có điều kiện (xem ghi chú) · — không áp dụng.

## 1. Nguyên tắc kiểm soát truy cập

| # | Nguyên tắc | Mức độ | Hiện trạng trong code | Nguồn |
| --- | --- | --- | --- | --- |
| 1 | Một kho tài khoản duy nhất: QLĐT. HocCode và HocOnline không lưu mật khẩu, chỉ chuyển tên/mật khẩu sang `POST /api/v1/auth/login` của QLĐT | Đã làm | HocCode và HocOnline gọi `/auth/login` không kèm khoá tích hợp | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:69-76`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| 2 | Vai trò ở HocCode/HocOnline suy ra từ vai trò QLĐT lúc đăng nhập, theo cùng một hàm quy đổi | Đã làm | Hai hàm `TuQldt` giống nhau | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:12-16` |
| 3 | Phạm vi lớp (ai thuộc lớp nào, ai dạy lớp nào) do QLĐT quyết, các hệ thống khác không tự mở rộng | Đã làm | HocCode/HocOnline hỏi QLĐT qua route tích hợp | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-79`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:84-161` |
| 4 | Ở QLĐT, quyền là `module:action` gắn với vai trò; ma trận mặc định nạp lại mỗi lần khởi động | Đã làm | `DbBootstrap.Seed` ghi đè bộ quyền theo code; được gọi mỗi lần API khởi động | `qldt/src/CodeDream.Api/Program.cs:41-45`, `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:58-76`, `qldt/src/CodeDream.Shared/Models/Permission.cs:60-111` |
| 5 | Kiểm quyền ở máy chủ; giao diện chỉ ẩn/hiện | Đã làm (phần kiểm ở máy chủ) | Bộ lọc `RequireLogin`, `Can`, `RequireRole`, `RequireNhanVien` của QLĐT; middleware bắt đăng nhập của HocCode, HocOnline | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:61-116`, `hoc-code/src/CodeDream.HocCode/Program.cs:160-187`, `hoc-online/src/CodeDream.HocOnline/Program.cs:151-177` |
| 6 | Máy chủ gọi máy chủ xác thực bằng khoá chung trong header `X-Tich-Hop-Key`, so sánh thời gian hằng | Đã làm | Xem mục 5 | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |
| 7 | Tầng mạng là lớp chặn đầu tiên, chạy trước mọi kiểm quyền khác | Đã làm ở HocCode; **không có** ở QLĐT và HocOnline (tầng ứng dụng) | Xem mục 4 | `hoc-code/src/CodeDream.HocCode/Program.cs:106-142` |
| 8 | Nhật ký truy cập (ai xem dữ liệu của ai, lúc nào) ở mọi hệ thống | Đề xuất cho HocCode và HocOnline (tìm `NhatKy`/`audit` trong `hoc-code/src`, `hoc-online/src` không thấy); QLĐT đã có nhật ký thao tác (chi tiết ở 04.2) | — | `qldt/src/CodeDream.Api/Infrastructure/TenThaoTac.cs:175-185` |

## 2. Danh mục vai trò theo hệ thống

### 2.1 QLĐT (`qldt/`) — 8 vai trò

Nguồn mã vai trò: `qldt/src/CodeDream.Shared/Models/User.cs:6-16`. Bộ quyền mặc định: `qldt/src/CodeDream.Shared/Models/Permission.cs:60-111`. Một người có thể có nhiều vai trò; quyền là hợp các vai trò (`qldt/src/CodeDream.Shared/Models/Permission.cs:39`).

| Mã | Tên hiển thị | Quyền mặc định (`module:action`) | Ghi chú | Nguồn |
| --- | --- | --- | --- | --- |
| `admin` | Admin / Chủ trung tâm | `*` (mọi quyền, kể cả `cau_hinh` và `delete`) | | `qldt/src/CodeDream.Shared/Models/Permission.cs:62-67` |
| `quan_ly` | Quản lý / Vận hành | `hoc_vien` xem/tạo/sửa · `lop_lich` toàn quyền · `diem_danh` xem · `lo_trinh` xem/tạo/sửa · `hoc_phi` xem · `crm` xem/tạo/sửa · `bao_cao` xem/tạo/sửa | Dữ liệu lớp lọc theo lớp mình quản lý (chi tiết 04.2) | `qldt/src/CodeDream.Shared/Models/Permission.cs:68-74` |
| `sale` | Sale / Tư vấn | `hoc_vien` xem · `lop_lich` xem · `crm` xem/tạo/sửa · `bao_cao` xem | | `qldt/src/CodeDream.Shared/Models/Permission.cs:75-80` |
| `le_tan_ke_toan` | Lễ tân / Kế toán | `hoc_vien` xem/tạo/sửa · `lop_lich` xem · `hoc_phi` toàn quyền · `bao_cao` xem | | `qldt/src/CodeDream.Shared/Models/Permission.cs:81-86` |
| `giao_vien` | Giáo viên | `hoc_vien` xem · `lop_lich` xem · `diem_danh` xem/tạo/sửa · `lo_trinh` xem/tạo/sửa | Dữ liệu lớp lọc theo lớp mình dạy (chi tiết 04.2) | `qldt/src/CodeDream.Shared/Models/Permission.cs:87-92` |
| `tro_giang` | Trợ giảng | rỗng — mô tả trong code: "hiện chưa có quyền truy cập dữ liệu" | Bị `RequireNhanVien` chặn như phụ huynh/học sinh | `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:109-116` |
| `phu_huynh` | Phụ huynh | rỗng — lọc dữ liệu theo quan hệ con, không qua ma trận | | `qldt/src/CodeDream.Shared/Models/Permission.cs:99-104` |
| `hoc_sinh` | Học sinh | rỗng | Tài khoản học code là tài khoản QLĐT vai trò này | `qldt/src/CodeDream.Shared/Models/Permission.cs:105-110` |

Ngoài các vai trò người dùng, QLĐT nhận yêu cầu từ ba loại "bên gọi" không có phiên đăng nhập:

| Bên gọi | Cách xác thực | Nguồn |
| --- | --- | --- |
| Máy chủ HocCode và máy chủ HocOnline (chung một khoá) | `X-Tich-Hop-Key` = `TICH_HOP_HOC_CODE_KEY` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |
| Máy chủ web tuyển sinh | `X-Tich-Hop-Key` = `TICH_HOP_TUYEN_SINH_KEY` | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64` |
| Zalo OA (webhook) | Chữ ký `X-ZEvent-Signature` | `qldt/src/CodeDream.Api/Services/ZaloService.cs:518-535` |

### 2.2 Web học code HocCode (`hoc-code/`, dùng chung cho CodeDream và DeepCode)

DeepCode chạy **cùng mã**, chỉ khác cấu hình (`appsettings.DeepCode.json`), nên dùng cùng bộ vai trò. Khác biệt về quyền giữa hai thương hiệu (nếu có) ghi ở 04.1. Cờ `ThuongHieu:BoQuaMucHocCode` có trong code nhưng hiện cả hai thương hiệu đều tắt: `appsettings.DeepCode.json` đặt `false`, CodeDream không đặt nên nhận mặc định `false` của kiểu `bool` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:39`).

| Vai trò | Mã trong code | Cách có vai trò | Nguồn |
| --- | --- | --- | --- |
| Khách | (chưa đăng nhập) | — ; vào được trang đăng nhập, quên mật khẩu, quên tên đăng nhập, các API trong danh sách trắng; ngoài ra mọi đường không phải `/api/` và không phải trang (không kết thúc bằng `/` hay `.html`), tức css/js/worker và tệp tĩnh khác, cũng được phục vụ khi chưa đăng nhập | `hoc-code/src/CodeDream.HocCode/Program.cs:160-165`, `hoc-code/src/CodeDream.HocCode/Program.cs:180-186` |
| Học sinh | `hoc-sinh` | Vai trò QLĐT `hoc_sinh`; **bắt buộc** gắn hồ sơ học viên (QLĐT trả 404 → HocCode trả 403) | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:7`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:43-48` |
| Thầy cô (người dạy) | `thay-co` | Vai trò QLĐT `giao_vien`, `tro_giang` hoặc `quan_ly` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:8`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:14` |
| Quản trị | `quan-tri` | Vai trò QLĐT `admin` | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:9`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:13` |
| Máy chủ QLĐT | (không có phiên) | `X-Tich-Hop-Key` = ô `Qldt.KhoaTichHop` trong `api-keys.json` | `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:24-38` |
| Máy chủ web tuyển sinh | (không có phiên) | `X-Tich-Hop-Key` = ô `TuyenSinh.KhoaTichHop` trong `api-keys.json` | `hoc-code/src/CodeDream.HocCode/Program.cs:490-498` |
| Vận hành máy chủ | (không có phiên) | Truy cập trực tiếp máy chủ: tệp khoá `api-keys*.json` (đọc lúc khởi động); thư mục dữ liệu theo `ThuongHieu:ThuMucDuLieu` (mặc định `du-lieu`, DeepCode `du-lieu-deepcode`); tệp cấu hình `appsettings*.json` | `hoc-code/src/CodeDream.HocCode/Program.cs:25-26`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:27`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6` |

`thay-co` và `quan-tri` cùng là "người dạy" (`LaNguoiDay`) `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:26`; chỗ hai vai trò khác nhau ghi ở 04.1.

### 2.3 Lớp học online HocOnline (`hoc-online/`)

| Vai trò | Mã trong code | Cách có vai trò | Nguồn |
| --- | --- | --- | --- |
| Khách | (chưa đăng nhập) | Vào trang đăng nhập, `/api/dang-nhap`, `/api/dang-xuat`, `/api/toi`, `/lib/*`; ngoài ra mọi đường không phải `/api/`, không phải `/`, không đuôi `.html` và không bắt đầu `/lop/` (css/js/ảnh giao diện) cũng được phục vụ khi chưa đăng nhập | `hoc-online/src/CodeDream.HocOnline/Program.cs:153-176` |
| Học sinh | `hoc-sinh` | Vai trò QLĐT `hoc_sinh`, phải gắn hồ sơ học viên | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:7`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:15`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:44-56` |
| Thầy cô (người dạy) | `thay-co` | Vai trò QLĐT `giao_vien`, `tro_giang` hoặc `quan_ly` | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:8`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:14` |
| Quản trị | `quan-tri` | Vai trò QLĐT `admin`; ngoài quyền người dạy còn: không bị khoá giờ học, không bị luật dạy thay, là vai trò duy nhất bật/tắt chế độ thử | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:9`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:83`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:94`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:43` |
| Vận hành máy chủ | (không có phiên) | Sửa `appsettings*.json`, `bi-mat*.json`, khoá LiveKit | `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-28` |

HocOnline **không nhận** route tích hợp nào; nó chỉ gọi ra QLĐT và LiveKit (chi tiết ở 04.3). Cách kiểm: tìm `tich-hop` và `X-Tich-Hop-Key` trong `hoc-online/src` chỉ thấy lời gọi đi trong `QldtClient` (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:93`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:116-142`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:200`), không có route nhận.

### 2.4 Web tuyển sinh và dịch vụ ngoài

| Bên | Vai trò với hệ sinh thái | Xác thực | Nguồn |
| --- | --- | --- | --- |
| Web tuyển sinh (không có mã trong repo) | Gọi QLĐT nhóm `/api/v1/tich-hop/tuyen-sinh/*` và HocCode `POST /api/tich-hop/tuyen-sinh/cham`. Ngoài ra web tuyển sinh **dùng tài khoản nhân viên QLĐT**: `GET /api/v1/tich-hop/tuyen-sinh/nguoi-dung/{id}` trả cờ `duoc_tu_van` (tài khoản `Active` và có một trong các vai trò `admin`, `quan_ly`, `sale`, `le_tan_ke_toan`); lead chưa ai nhận được gán cho `NguoiId` web tuyển sinh gửi lên (xem mục 3.1) | Hai khoá khác nhau (mục 5) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:13-18`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:22`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:49-50`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:82-90`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:218`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-37` |
| Zalo OA | Gọi QLĐT `/api/v1/zalo/webhook`, `/api/v1/zalo/callback` | Chữ ký webhook; callback OAuth kiểm `state` (Đã làm): `state` là chuỗi ngẫu nhiên 16 byte lưu cùng PKCE verifier khi tạo đường dẫn cấp quyền; lúc callback so khớp, sai thì trả lỗi "Phiên kết nối không hợp lệ" | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175-187`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:96-100`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:121` |
| LiveKit | HocOnline gọi ra (RoomService, Egress); trình duyệt nối vào bằng mã truy cập do HocOnline ký | JWT ký HS256 (HMAC-SHA256) bằng `LiveKit:ApiSecret` | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:44-48`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:111-118`, `hoc-online/src/CodeDream.HocOnline/Program.cs:111-123` |

## 3. Ánh xạ vai trò xuyên hệ thống

### 3.1 Bảng ánh xạ

Một tài khoản QLĐT dùng chung cho QLĐT, HocCode, HocOnline và (qua route tích hợp) web tuyển sinh. Ở HocCode/HocOnline, khi có nhiều vai trò, ưu tiên: `admin` > (`giao_vien` | `tro_giang` | `quan_ly`) > `hoc_sinh`; các vai trò khác không vào được (`hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:12-16`). Ở web tuyển sinh, QLĐT chỉ trả cờ `duoc_tu_van`; web tuyển sinh dùng cờ đó thế nào thì nằm ngoài repo (⚠️ Cần xác nhận, Câu hỏi mở số 13).

| Vai trò QLĐT | HocCode | HocOnline | Web tuyển sinh (`duoc_tu_van`) | Lớp được thấy ở HocCode/HocOnline (do QLĐT trả) | Nguồn phạm vi lớp |
| --- | --- | --- | --- | --- | --- |
| `admin` | `quan-tri` | `quan-tri` | ✅ | Mọi lớp chưa `HoanThanh` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:96-102,113-114` |
| `giao_vien` | `thay-co` | `thay-co` | ❌ | Lớp chưa `HoanThanh` mà mình là GV chính, trợ giảng hoặc quản lý; cộng lớp có buổi mình dạy thay / là người dạy buổi trong khoảng [đầu ngày hôm qua, +3 ngày) | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:96-102,114-135` |
| `tro_giang` | `thay-co` | `thay-co` | ❌ | Như `giao_vien` | như trên |
| `quan_ly` | `thay-co` | `thay-co` | ✅ | Như `giao_vien` | như trên |
| `hoc_sinh` | `hoc-sinh` | `hoc-sinh` | ❌ | Lớp có ghi danh `DangHoc` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:70-72` |
| `sale` | ❌ 403 "không dùng cho web học code" | ❌ 403 "không dùng cho lớp học online" | ✅ | — | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:40-41`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:41` |
| `le_tan_ke_toan` | ❌ 403 | ❌ 403 | ✅ | — | như trên |
| `phu_huynh` | ❌ 403 | ❌ 403 | ❌ | — | như trên |

Cột web tuyển sinh: ✅ nghĩa là `duoc_tu_van = true` khi tài khoản đang `Active` (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:22`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:89`). Khi gán lead cho `NguoiId`, QLĐT chỉ kiểm người dùng tồn tại, không kiểm vai trò hay trạng thái (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:218`).

HocOnline còn lọc thêm: lớp không có trong danh sách → 404; lớp có `hinh_thuc` khác `online` (thiếu trường thì coi là online) → 403 (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:76-82`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:31`). Người dạy thay chỉ điều khiển lớp trong buổi mình dạy thay (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:41-49`).

### 3.2 Vòng đời phiên và độ trễ cập nhật quyền

| Mục | QLĐT | HocCode | HocOnline |
| --- | --- | --- | --- |
| Loại phiên | JWT HS256, mặc định 24 giờ (`JWT_EXPIRE_HOURS`) — `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:25`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:73` | Cookie HttpOnly, SameSite=Lax, bền 7 ngày, trượt hạn — `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:51-52` | "Ghi nhớ": cookie bền 30 ngày trượt hạn; không ghi nhớ: cookie phiên tối đa 12 giờ — `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:60-66` |
| Vai trò đọc từ | CSDL, mỗi yêu cầu (không tin claim `roles`) — `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:61-80` | Claim `vai_tro` trong cookie, chốt lúc đăng nhập — `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:36-46` | Claim `vai_tro` trong cookie, chốt lúc đăng nhập — `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:22-25` |
| Tài khoản bị khoá ở QLĐT | Bị chặn ngay ở yêu cầu kế tiếp (403) — `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:75-76` | Không thấy cơ chế kiểm lại (tìm `OnValidatePrincipal` trong `hoc-code/src`, `hoc-online/src` không có kết quả); route tích hợp lấy lớp/hồ sơ cũng không kiểm trạng thái tài khoản — `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:109-113` | Như HocCode |
| Danh sách lớp giữ trong bộ nhớ | — | Lớp người dạy 2 phút; quyền chương học sinh 60 giây — `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:95-96`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:17-18` | Hồ sơ học sinh và lớp người dạy `Qldt:GiuBoNhoGiay` = 120 giây — `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:13-14` |

Ở web tuyển sinh, tài khoản bị khoá nhận `duoc_tu_van = false` ngay ở lần hỏi kế tiếp (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:89`); web tuyển sinh có hỏi lại mỗi phiên hay không thì nằm ngoài repo (Câu hỏi mở số 13).

Hệ quả (suy ra từ hai dòng "Vai trò đọc từ" và "Tài khoản bị khoá" của bảng trên, chưa có biện pháp): đổi vai trò hoặc khoá tài khoản trên QLĐT **không** lan sang HocCode/HocOnline cho tới khi cookie hết hạn hoặc người dùng đăng xuất. Thay đổi phân công lớp lan sang sau tối đa 2 phút (HocCode) hoặc 120 giây (HocOnline). ⚠️ Cần xác nhận: độ trễ này có chấp nhận được không (Câu hỏi mở số 9).

### 3.3 Chỗ quyền không nhất quán giữa các hệ thống

| # | Quan sát | Nguồn |
| --- | --- | --- |
| 1 | `tro_giang` ở QLĐT không có quyền dữ liệu nào và bị chặn khỏi endpoint nội bộ, nhưng ở HocCode/HocOnline thành `thay-co`. QLĐT trả cho máy chủ HocCode/HocOnline danh sách học viên lớp gồm ngày sinh, tên đăng nhập và **mật khẩu học code dạng rõ** (mật khẩu bị xoá khi học sinh tự đặt lại). Giao diện người dạy HocCode (kể cả trợ giảng) **hiện, in và xuất CSV** tên đăng nhập, mật khẩu; HocCode không đọc trường ngày sinh nên ngày sinh không lên giao diện. HocOnline không đọc ngày sinh, tên đăng nhập hay mật khẩu. Tức QLĐT trả thừa ngày sinh (cho cả hai) và mật khẩu (cho HocOnline) | `qldt/src/CodeDream.Shared/Models/Permission.cs:93-98`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:109-116`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:14`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:144-145`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:116`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:151`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:419`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:424`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:24` |
| 2 | `admin` ở QLĐT thấy mọi lớp; ở HocCode/HocOnline chỉ thấy lớp **chưa** `HoanThanh` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:99-101` |
| 3 | `quan_ly` ở QLĐT là cấp quản lý (xem học phí, CRM, báo cáo), ở HocCode/HocOnline chỉ là `thay-co` với lớp mình quản lý | `qldt/src/CodeDream.Shared/Models/Permission.cs:68-74`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:14` |

## 4. Tầng mạng

### 4.1 Định nghĩa tầng

| Tầng | Nghĩa | Dải địa chỉ dùng trong code |
| --- | --- | --- |
| Máy chủ (loopback) | Yêu cầu từ chính máy chạy dịch vụ | `IPAddress.IsLoopback` — `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:27` |
| LAN / Wi‑Fi | Máy cùng mạng nội bộ trung tâm | `10/8`, `172.16/12`, `192.168/16`, `fc00::/7`, `fe80::/10` — `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:16-21` |
| Tailscale | Máy trong mạng riêng Tailscale (học sinh ở xa được "share" máy chủ) | `100.64.0.0/10`, `fd7a:115c:a1e0::/48` — `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:12-14` |
| Internet công khai | Mọi địa chỉ khác; hoặc qua Tailscale Funnel / Cloudflare Tunnel (đi vào máy chủ qua 127.0.0.1) | Funnel nhận diện bằng header `Tailscale-Funnel-Request`, Cloudflare bằng `CF-Connecting-IP`, chỉ tin khi kết nối từ loopback — `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:42-49` |

### 4.2 Hệ thống × tầng mạng

Cột "Nghe ở" là địa chỉ mà tiến trình mở cổng. Cột "Lọc ở ứng dụng" là kiểm tra trong code. Tường lửa do script cài đặt đặt thêm ở mục 4.4. Cổng DeepCode trong ngoặc.

| Thành phần | Nghe ở | Lọc ở ứng dụng | Loopback | LAN | Tailscale | Internet | Nguồn |
| --- | --- | --- | --- | --- | --- | --- | --- |
| HocCode 3100 (4100) | `0.0.0.0` | Có (`LocMang`, mục 4.3) | ✅ | 🔸 khi `ChoCungWifi` | ✅ khi `ChiTailscale` | 🔸 chỉ qua Funnel/Cloudflare khi bật `ChoFunnel`/`ChoCloudflare`; ✅ mọi nguồn khi `ChiTailscale=false` | `hoc-code/src/CodeDream.HocCode/appsettings.json:10-11`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2`, `hoc-code/src/CodeDream.HocCode/Program.cs:106-142` |
| API QLĐT 8080 (4080) | `0.0.0.0` | **Không** | ✅ | ✅ nếu tường lửa cho | ✅ nếu tường lửa cho | ✅ nếu tường lửa cho | `qldt/src/CodeDream.Api/Program.cs:14`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:65`, `qldt/src/CodeDream.Api/.env.deepcode.example:10` |
| Web QLĐT Blazor 3000 (4000) | `localhost` (máy chủ dev Blazor) | — | ✅ | ❌ | ❌ | ❌ | `scripts/codedream.py:192-193`, `scripts/codedream.py:923-927`, `hoc-code/trien-khai/chay-server.ps1:77` |
| App di động QLĐT | (máy khách) — gọi API theo hằng `ApiUrl` | — | — | — | — | — | `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |
| HocOnline 3300 (4300) | `0.0.0.0` | **Không** (chỉ bắt đăng nhập, chống CSRF) | ✅ | ✅ nếu tường lửa cho | ✅ nếu tường lửa cho | 🔸 qua Cloudflare Tunnel khi script cài với `-Cloudflare` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2`, `scripts/codedream.py:938-939`, `hoc-code/trien-khai/cai-dat-windows.ps1:204-206` |
| LiveKit tại chỗ (`compose.yaml`), tín hiệu 7880 | `${LIVEKIT_BIND:-127.0.0.1}` | Mã truy cập JWT | ✅ | 🔸 khi đặt `LIVEKIT_BIND` | 🔸 như LAN | 🔸 qua Cloudflare Tunnel (`livekit.<tên miền>`) | `hoc-online/livekit/compose.yaml:28-29`, `hoc-code/trien-khai/cai-dat-windows.ps1:205-206` |
| LiveKit tại chỗ, media 7881/tcp, 7882/udp | mọi địa chỉ | Mã truy cập JWT | ✅ | ✅ | ✅ | ✅ (cần cho hình/tiếng) | `hoc-online/livekit/compose.yaml:30-31`, `hoc-online/livekit/livekit.yaml:5-7` |
| Redis của LiveKit tại chỗ | không mở cổng ra máy | — | — | ❌ | ❌ | ❌ | `hoc-online/livekit/compose.yaml:12-16` |
| Chế độ VPS, máy trung tâm: đường hầm SSH (`compose.vps.yaml`) | `127.0.0.1:7880` trên máy trung tâm, chuyển về 7880 của VPS; redis 6379 của VPS chuyển về `127.0.0.1:6379` | Mã truy cập JWT (kiểm ở LiveKit) | ✅ | ❌ | ❌ | 🔸 qua Cloudflare Tunnel (`livekit.<tên miền>`) | `hoc-online/livekit/compose.vps.yaml:1-5`, `hoc-online/livekit/compose.vps.yaml:16-17`, `hoc-online/livekit/compose.vps.yaml:38-41`, `hoc-code/trien-khai/chay-server.ps1:83` |
| Chế độ VPS, trên VPS: LiveKit tín hiệu 7880, redis 6379 | `127.0.0.1` của VPS (mạng host) | — | ✅ (của VPS) | ❌ | ❌ | ❌ (chỉ tới được qua đường hầm SSH) | `hoc-online/livekit/vps/compose.yaml:3-5`, `hoc-online/livekit/vps/compose.yaml:8-16`, `hoc-online/livekit/vps/livekit.yaml:2-5` |
| Chế độ VPS, trên VPS: LiveKit media 7881/tcp, 7882/udp | IP công khai VPS | Mã truy cập JWT | — | — | — | ✅ (mở ở tường lửa VPS theo README) | `hoc-online/livekit/vps/compose.yaml:3`, `hoc-online/livekit/vps/livekit.yaml:6-8`, `hoc-online/README.md:152-163` |
| PostgreSQL (compose) 5433 | `127.0.0.1` | Mật khẩu `PG_PASSWORD` | ✅ | ❌ | ❌ | ❌ | `compose.yaml:15-17` |

Ghi chú:

- Web QLĐT là Blazor WebAssembly: trình duyệt tự gọi API theo `ApiUrl` trong `wwwroot/appsettings*.json`, mặc định `http://localhost:8080/api/v1` (DeepCode `http://localhost:4080/api/v1`) `qldt/src/CodeDream.Web/Program.cs:10-17`, `qldt/src/CodeDream.Web/wwwroot/appsettings.json:2`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:2`. Với cấu hình này, web QLĐT chỉ dùng được trên chính máy chủ. ⚠️ Cần xác nhận: nhân viên ở máy khác vào QLĐT bằng đường nào (Câu hỏi mở số 5).
- CORS của API QLĐT mặc định `*`, chỉ cho header `Origin, Content-Type, Accept, Authorization` nên trình duyệt không gửi được `X-Tich-Hop-Key` xuyên nguồn `qldt/src/CodeDream.Api/Program.cs:21-26`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:74`.
- Gọi giữa các máy chủ mặc định là `http://localhost:...` (không TLS): HocCode → QLĐT `hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`; HocOnline → QLĐT `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-18`; QLĐT → HocCode `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79`.
- `.env.example` của QLĐT ghi máy chủ thật phải đặt `HOC_ONLINE_URL` là địa chỉ https công khai, tức HocOnline được dự kiến mở ra Internet `qldt/src/CodeDream.Api/.env.example:53-57`.

### 4.3 Bộ lọc mạng của HocCode (`TruyCap:*`)

Thứ tự trong pipeline: (1) tìm IP thật và chặn đường Internet chưa bật, (2) lọc dải địa chỉ, rồi mới tới đăng nhập và kiểm quyền `hoc-code/src/CodeDream.HocCode/Program.cs:106-142`, `hoc-code/src/CodeDream.HocCode/Program.cs:156-187`. Bị chặn → 403 dạng chữ.

| Khoá | Mặc định trong code (khi thiếu khoá) | Giá trị trong `appsettings.json` | Nguồn |
| --- | --- | --- | --- |
| `TruyCap:ChiTailscale` | `true` | `true` | `hoc-code/src/CodeDream.HocCode/Program.cs:131`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |
| `TruyCap:ChoCungWifi` | `false` | `true` | `hoc-code/src/CodeDream.HocCode/Program.cs:130`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |
| `TruyCap:ChoFunnel` | `false` | `false`; script triển khai ghi đè bằng biến `TruyCap__ChoFunnel` | `hoc-code/src/CodeDream.HocCode/Program.cs:109`, `hoc-code/trien-khai/chay-server.ps1:71-72`, `hoc-code/trien-khai/cai-dat-linux.sh:162` |
| `TruyCap:ChoCloudflare` | `false` | `false`; script ghi đè bằng `TruyCap__ChoCloudflare` | `hoc-code/src/CodeDream.HocCode/Program.cs:110`, `hoc-code/trien-khai/chay-server.ps1:73`, `hoc-code/trien-khai/cai-dat-linux.sh:163` |

`appsettings.DeepCode.json` không ghi đè `TruyCap`, nên DeepCode dùng cùng giá trị `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-20`. Script Windows không cho Funnel với DeepCode (Funnel chỉ trỏ cổng 3100) `hoc-code/trien-khai/chay-server.ps1:59`.

| Nguồn yêu cầu | `ChiTailscale=true`, `ChoCungWifi=false` | `ChiTailscale=true`, `ChoCungWifi=true` | `ChiTailscale=false` |
| --- | --- | --- | --- |
| Chính máy chủ (loopback, không qua Funnel/Cloudflare) | ✅ | ✅ | ✅ |
| Tailscale `100.64.0.0/10`, `fd7a:115c:a1e0::/48` | ✅ | ✅ | ✅ |
| LAN / Wi‑Fi | ❌ 403 | ✅ | ✅ |
| Internet trực tiếp | ❌ 403 | ❌ 403 | ✅ |
| Internet qua Funnel | ✅ nếu `ChoFunnel`, không thì ❌ 403 | như cột bên | như cột bên |
| Internet qua Cloudflare Tunnel | ✅ nếu `ChoCloudflare`, không thì ❌ 403 | như cột bên | như cột bên |

Nguồn bảng: `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:23-30`, `hoc-code/src/CodeDream.HocCode/Program.cs:117-141`. Dòng Funnel/Cloudflare: yêu cầu đã được đánh dấu "qua Internet" thì bỏ qua bước lọc dải địa chỉ (`hoc-code/src/CodeDream.HocCode/Program.cs:124`, `hoc-code/src/CodeDream.HocCode/Program.cs:134`).

Bộ lọc mạng áp dụng cho **cả** route tích hợp `/api/tich-hop/*` (hai middleware lọc chạy cho mọi yêu cầu, không loại trừ đường dẫn nào): máy chủ QLĐT và web tuyển sinh phải gọi HocCode từ loopback, Tailscale, LAN (khi bật) hoặc qua Funnel/Cloudflare đã bật `hoc-code/src/CodeDream.HocCode/Program.cs:111-142`.

### 4.4 Tường lửa do script cài đặt đặt thêm

| Script | Luật | Nguồn |
| --- | --- | --- |
| `cai-dat-windows.ps1` | 3100 và 4100: cho `100.64.0.0/10`, chặn mọi dải **IPv4** khác (kể cả LAN IPv4); **không** có luật nào cho IPv6 (kể cả `fd7a:115c:a1e0::/48` của Tailscale và LAN IPv6), ⚠️ Cần xác nhận (Câu hỏi mở số 12); 8080, 4080, 5432: chặn từ ngoài. **Không** có luật cho 3300/4300, 7880–7882 | `hoc-code/trien-khai/cai-dat-windows.ps1:149-159` (luật chặn 3100/4100 chỉ ghi hai khoảng IPv4: dòng 152, 157) |
| `cai-dat-linux.sh` (không phải WSL) | `ufw` mặc định chặn vào; chỉ mở OpenSSH và 3100 trên giao diện `tailscale0` | `hoc-code/trien-khai/cai-dat-linux.sh:286-295` |
| `scripts/codedream.py` (chạy trên máy dev) | Không đặt tường lửa (tìm `firewall`, `ufw`, `netsh`, `iptables`, `NetFirewall`, không phân biệt hoa thường, trong toàn tệp không có kết quả); QLĐT web nghe `localhost`; HocOnline nghe `0.0.0.0` | `scripts/codedream.py:923-939` |
| Cloudflare Tunnel (`cai-dat-windows.ps1 -Cloudflare`) | `<tên miền>`, `codedream.<tên miền>` → 3100; `deepcode.<tên miền>` → 4100 (chỉ khi máy có `.env.deepcode` của QLĐT và `api-keys.deepcode.json`, dòng 199, 203); `online.<tên miền>` → 3300; `livekit.<tên miền>` → 7880; còn lại 404 | `hoc-code/trien-khai/cai-dat-windows.ps1:197-207` |
| Tailscale Funnel (`-Funnel`) | Mở 3100 ra Internet | `hoc-code/trien-khai/cai-dat-windows.ps1:177-186` |

### 4.5 Chức năng phụ thuộc tầng mạng

| Chức năng | Điều kiện | Mức độ | Nguồn |
| --- | --- | --- | --- |
| HocCode chạy/nộp code ngôn ngữ không phải SQL | Có hộp cách ly Docker; nếu không, chỉ yêu cầu từ loopback | Đã làm | `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:5-11` |
| HocCode chấm bài test tuyển sinh | Có hộp cách ly Docker, trừ khi bật `TuyenSinh.ChoChamKhongCachLy` | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:486-500`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:32-37` |
| HocOnline bật camera/chia sẻ màn hình | Code đặt header `Permissions-Policy: camera=(self), microphone=(self), display-capture=(self)` cho mọi phản hồi. Điều kiện chỉ chạy trên `localhost` hoặc HTTPS do trình duyệt áp đặt (chú thích ngay chỗ đặt header và README ghi lại) | Đã làm (header) | `hoc-online/src/CodeDream.HocOnline/Program.cs:144-149`, `hoc-online/README.md:96` |

## 5. Khoá máy chủ gọi máy chủ

Mọi API tích hợp dùng header `X-Tich-Hop-Key`, so sánh bằng `CryptographicOperations.FixedTimeEquals` (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:57`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:61`). Bộ lọc của hai nhóm tích hợp QLĐT chỉ so khoá này (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`); tìm `jwt` (không phân biệt hoa thường) và `RemoteIpAddress` trong hai tệp này không có kết quả. Tức không có JWT, chữ ký yêu cầu hay danh sách IP cho phép trên các route tích hợp của QLĐT.

| Khoá | Bên nhận kiểm | Bên gửi giữ | Thiếu khoá ở bên nhận | Sai khoá | Đọc khoá khi nào | Nguồn |
| --- | --- | --- | --- | --- | --- | --- |
| `TICH_HOP_HOC_CODE_KEY` (biến môi trường QLĐT; file `.env` / `.env.deepcode`) | QLĐT, nhóm `/api/v1/tich-hop/hoc-code/*` | HocCode: ô `Qldt.KhoaTichHop` trong `api-keys.json` (DeepCode `api-keys.deepcode.json`); HocOnline: `Qldt:KhoaTichHop` trong `bi-mat.json` (DeepCode `bi-mat.DeepCode.json`) hoặc biến `Qldt__KhoaTichHop` | 503 | 401 | Mỗi yêu cầu | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `qldt/src/CodeDream.Api/.env.example:44-46`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:125-130`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:196-201` |
| Cùng giá trị trên, chiều ngược lại | HocCode, nhóm `/api/tich-hop/qldt/*` (so với `Qldt.KhoaTichHop`) | QLĐT đọc `TICH_HOP_HOC_CODE_KEY` khi gọi HocCode | 503 | 401 | HocCode: một lần lúc khởi động (sửa phải khởi động lại); QLĐT: mỗi lần gọi | `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:24-38`, `hoc-code/src/CodeDream.HocCode/Program.cs:25-26`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:27-29`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:39`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:37-39` |
| `TICH_HOP_TUYEN_SINH_KEY` (biến môi trường QLĐT) | QLĐT, nhóm `/api/v1/tich-hop/tuyen-sinh/*` | Web tuyển sinh (không có mã) | 503 | 401 | Mỗi yêu cầu | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`, `qldt/src/CodeDream.Api/.env.example:59-61` |
| `TuyenSinh.KhoaTichHop` (`api-keys.json` của HocCode) | HocCode, `POST /api/tich-hop/tuyen-sinh/cham` | Web tuyển sinh (không có mã) | 503 | 401 | Lúc khởi động | `hoc-code/src/CodeDream.HocCode/Program.cs:490-498`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:24-37` |
| `LiveKit:ApiKey` / `LiveKit:ApiSecret` | Máy chủ LiveKit (biến `LIVEKIT_KEYS`) | HocOnline ký mã truy cập cho trình duyệt và gọi RoomService/Egress | — | LiveKit từ chối | HocOnline dừng khởi động ngoài Development nếu bí mật là `secret` hoặc < 32 ký tự | `hoc-online/livekit/compose.yaml:24-25`, `hoc-online/src/CodeDream.HocOnline/Program.cs:111-123` |
| Bí mật OA Zalo (bảng `cau_hinh` của QLĐT, mã `CauHinhMa.ZaloOaSecret`) | QLĐT, `POST /api/v1/zalo/webhook` | Zalo | 401 | 401 | Mỗi yêu cầu | `qldt/src/CodeDream.Api/Services/ZaloService.cs:518-535`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:865-866`, `qldt/src/CodeDream.Api/Data/AppDb.cs:541` |

Ghi chú (Đã làm, quan sát từ code):

- HocCode và HocOnline **dùng chung một khoá** với QLĐT; QLĐT không phân biệt bên gọi. Ai có khoá này gọi được toàn bộ 10 route của nhóm `/api/v1/tich-hop/hoc-code/*`, kể cả đổi mật khẩu học sinh theo `user_id` + mật khẩu cũ, ghi điểm danh, ghi giờ vào lớp (sinh khoản trừ lương), gửi thông báo tới bất kỳ người nhận `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:167-259`.
- Khi HocOnline nhận 401 từ nhóm tích hợp, nó đổi thành 503 (sai khoá, không phải sai mật khẩu người dùng) `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:218-221`.
- Script chạy máy chủ Windows đặt `TICH_HOP_HOC_CODE_KEY` từ ô `Qldt.KhoaTichHop` của `api-keys.json` trước khi bật QLĐT, để hai bên trùng `hoc-code/trien-khai/chay-server.ps1:66`.
- File chứa khoá bị git bỏ qua: `.gitignore:4-8`, `.gitignore:39-40`, `.gitignore:61-62`, `qldt/.gitignore:2-4`.

## 6. Khoảng trống và đề xuất

Các dòng dưới đây là **Đề xuất** (chưa có trong code). Đánh giá rủi ro chính thức và mã rủi ro nằm ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md). Thứ tự ưu tiên chưa được chủ dự án đưa (⚠️ Cần xác nhận, Câu hỏi mở số 2), nên cột ưu tiên để trống.

| # | Hiện trạng (Đã làm) | Hệ quả | Đề xuất | Ưu tiên |
| --- | --- | --- | --- | --- |
| PQ-01 | Trợ giảng không có quyền dữ liệu ở QLĐT nhưng ở HocCode/HocOnline có quyền như giáo viên; ở HocCode thấy, in và xuất được tên đăng nhập, mật khẩu học code dạng rõ của học viên. QLĐT còn trả thừa ngày sinh (HocCode, HocOnline đều không dùng) và mật khẩu (HocOnline không dùng) cho máy chủ gọi (mục 3.3 dòng 1) | Truy cập ngoài ý định của ma trận QLĐT; dữ liệu cá nhân đi qua máy chủ không cần nó | Thống nhất: hoặc cấp quyền tương ứng ở QLĐT, hoặc thu hẹp vai trò trợ giảng ở HocCode/HocOnline; route tích hợp chỉ trả trường bên gọi cần | ⚠️ |
| PQ-02 | Khoá tài khoản / đổi vai trò ở QLĐT không lan sang HocCode (cookie 7 ngày) và HocOnline (tới 30 ngày); route tích hợp không kiểm trạng thái tài khoản (mục 3.2) | Người đã nghỉ việc vẫn dùng được phiên cũ | Route tích hợp trả lỗi khi tài khoản không `active`; HocCode/HocOnline kiểm lại định kỳ | ⚠️ |
| PQ-03 | Một khoá tích hợp chung cho HocCode và HocOnline, phạm vi toàn nhóm (mục 5) | Lộ khoá ở một bên = toàn quyền nhóm | Khoá riêng cho từng bên gọi, giới hạn route theo bên gọi | ⚠️ |
| PQ-04 | API QLĐT nghe `0.0.0.0`, không lọc mạng ở ứng dụng; chỉ dựa vào tường lửa của script cài đặt (mục 4.2, 4.4) | Máy dev hoặc máy không cài bằng script có thể lộ API QLĐT (kể cả `/auth/login`) ra LAN | Lọc mạng ở ứng dụng như HocCode, hoặc nghe `127.0.0.1` | ⚠️ |
| PQ-05 | HocOnline nghe `0.0.0.0`, không lọc mạng ở ứng dụng; script Windows không có luật tường lửa cho 3300/4300 | Phụ thuộc hoàn toàn vào đăng nhập | Ghi rõ tầng mạng dự kiến; thêm luật tường lửa tương ứng | ⚠️ |
| PQ-06 | Gọi giữa máy chủ mặc định HTTP không TLS (mục 4.2) | Mật khẩu người dùng đi qua `/auth/login` ở dạng rõ nếu các dịch vụ không cùng máy | Giữ các dịch vụ cùng máy (loopback) hoặc dùng TLS | ⚠️ |
| PQ-07 | Không thấy nhật ký truy cập ở HocCode/HocOnline (mục 1 dòng 8) | Không truy vết được ai xem code/tiến độ/mật khẩu của học sinh | Ghi nhật ký thao tác người dạy | ⚠️ |

Khoảng trống riêng từng hệ thống (ví dụ `/api/thong-ke` mở cho học sinh, xác minh quên mật khẩu chỉ bằng SĐT phụ huynh) chuyển sang 04.1–04.3.

## 7. Cách kiểm thử ma trận

Mỗi ô ❌/🔸 trong 04.1–04.3 cần ít nhất một ca kiểm thử âm (gọi bằng vai trò hoặc tầng mạng không được phép → đúng mã lỗi). Danh sách ca và kết quả chạy ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md). Phần ánh xạ vai trò và bộ lọc mạng có test sẵn trong repo:

| Nội dung | Tệp test | Mức độ |
| --- | --- | --- |
| Bộ lọc mạng HocCode (`LocMang`) | `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:137` (lớp `LocMangTests`: `DuocVao` cho loopback/Tailscale và cùng Wi‑Fi, `IpThat` cho Funnel/Cloudflare) | Đã làm (có tệp) |
| Quyền chương, hỏi đáp, tiến độ lớp, route tích hợp HocCode | `hoc-code/tests/CodeDream.HocCode.Tests/` (`QuyenMucTests`, `HoiDapTests`, `BaiTichHopTests`, `TienDoBaiTichHopTests`) | Đã làm (có tệp) |
| HocOnline đọc dữ liệu QLĐT | `hoc-online/tests/CodeDream.HocOnline.Tests/` (`QldtClientTests`, `QldtClientV3Tests`) | Đã làm (có tệp) |
| Nhóm route tích hợp phía QLĐT | Không tìm thấy test gọi trực tiếp `/tich-hop/hoc-code` hay `/tich-hop/tuyen-sinh` trong `qldt/tests` | Đề xuất |

## Vấn đề mở

Chỗ code và tài liệu/README (hoặc chú thích trong code) nói khác nhau. Ghi lại, không tự chọn bên đúng.

Bản trước có dòng "ADR-0006 nói không mở ra Internet, code mở Funnel/Cloudflare". Nay ADR-0006 đã ghi phần đó được ADR-0010 nới, ADR-0010 ghi đường hầm Cloudflare còn đưa ra lớp học online và LiveKit, ADR-0011 ghi HocOnline đưa ra ngoài bằng Cloudflare Tunnel, nên dòng này đã bỏ (`docs/adr/0006-truy-cap-qua-tailscale.md:3`, `docs/adr/0010-mo-internet-qua-funnel-cloudflare.md:5`, `docs/adr/0011-hoc-online-dung-livekit.md:10`).

| # | Tài liệu / chú thích nói | Code / script làm | Nguồn tài liệu | Nguồn code |
| --- | --- | --- | --- | --- |
| 1 | Chú thích `LocMang`: "Máy ngoài Internet luôn bị từ chối" | Yêu cầu qua Funnel/Cloudflare được nhận khi bật cờ; `ChiTailscale=false` nhận mọi nguồn | `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:5-9` | `hoc-code/src/CodeDream.HocCode/Program.cs:117-141` |
| 2 | `appsettings.json` bật `ChoCungWifi=true` (cho máy cùng Wi‑Fi) | Tường lửa do `cai-dat-windows.ps1` chặn 3100/4100 từ mọi dải ngoài Tailscale (kể cả LAN); `ufw` trên Linux chỉ mở 3100 trên `tailscale0` → LAN bị chặn ở tường lửa dù ứng dụng cho phép | `hoc-code/src/CodeDream.HocCode/appsettings.json:11` | `hoc-code/trien-khai/cai-dat-windows.ps1:151-152`, `hoc-code/trien-khai/cai-dat-linux.sh:290-294` |
| 3 | Chú thích `chay-server.ps1`: Cloudflare Tunnel trỏ "web học code (CodeDream 3100, DeepCode 4100)" | `cai-dat-windows.ps1` còn trỏ `online.<tên miền>` → 3300 và `livekit.<tên miền>` → 7880 | `hoc-code/trien-khai/chay-server.ps1:92` | `hoc-code/trien-khai/cai-dat-windows.ps1:204-206` |
| 4 | Bản 1.0 của tài liệu này: bảng tầng mạng chỉ có 3 cột theo `ChiTailscale`/`ChoCungWifi`, không có Funnel/Cloudflare; chỉ có một hệ thống | Code hiện có thêm hai đường Internet và ba hệ thống; bản này đã cập nhật (mục 4.3) | `git show HEAD:hoc-code/docs/04-ma-tran-phan-quyen.md` (mục 2) | `hoc-code/src/CodeDream.HocCode/Program.cs:106-127` |
| 5 | Chú thích `DbBootstrap.Seed`: "Seed dữ liệu nền: 7 vai trò + admin đầu tiên" | Code có 8 vai trò mặc định (mục 2.1) | `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:57` | `qldt/src/CodeDream.Shared/Models/User.cs:6-16`, `qldt/src/CodeDream.Shared/Models/Permission.cs:60-111` |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt tài liệu này (tên chủ dự án, tên đại diện giáo viên)? | Chủ dự án | Bảng thông tin, trạng thái tài liệu |
| 2 | Thứ tự ưu tiên rủi ro và phạm vi loại trừ (ví dụ học phí, CRM có nằm ngoài phạm vi phân quyền không)? | Chủ dự án | Cột ưu tiên mục 6; phạm vi 04.2 |
| 3 | Máy chủ thật đang mở HocCode ở tầng nào: chỉ Tailscale, có Funnel, có Cloudflare Tunnel? Thương hiệu nào? (Vấn đề mở 2) | Vận hành | Mục 4.2, 4.3 |
| 4 | HocOnline (3300/4300) dự kiến mở ở tầng nào? Có cần bộ lọc mạng như HocCode hay luật tường lửa riêng? | Chủ dự án / vận hành | Mục 4.2, PQ-05 |
| 5 | Nhân viên ở máy khác vào web QLĐT bằng cách nào, khi web nghe `localhost` và `ApiUrl` mặc định là `localhost`? | Vận hành | Mục 4.2, 04.2 |
| 6 | App di động QLĐT khi phát hành gọi API ở địa chỉ nào, qua tầng mạng nào (mã hiện ghi cứng `10.0.2.2`/`localhost`, `http`)? | Lập trình viên QLĐT | Mục 4.2 |
| 7 | Web tuyển sinh gọi QLĐT và HocCode từ đâu (cùng máy, Tailscale, Internet)? Bộ lọc mạng HocCode chặn mọi nguồn ngoài loopback/Tailscale/LAN trừ khi bật Funnel/Cloudflare. | Người giữ repo web tuyển sinh / vận hành | Mục 4.3, 5 |
| 8 | Zalo gọi `/api/v1/zalo/webhook` và `/api/v1/zalo/callback` qua đường nào, khi tường lửa do script đặt chặn 8080/4080 từ ngoài? | Vận hành | Mục 4.2, 4.4 |
| 9 | Độ trễ khi khoá tài khoản / đổi vai trò / đổi phân công lớp lan sang HocCode và HocOnline (mục 3.2) có chấp nhận được không? | Chủ dự án | PQ-02 |
| 10 | Trợ giảng ở HocCode/HocOnline được quyền như giáo viên là chủ đích hay sót? (mục 3.3) | Chủ dự án / đại diện giáo viên | PQ-01 |
| 11 | Có tách khoá tích hợp riêng cho HocCode và HocOnline không? | Chủ dự án | PQ-03 |
| 12 | Máy chủ Windows có dùng IPv6 không? Luật tường lửa của `cai-dat-windows.ps1` cho 3100/4100 chỉ nói IPv4; yêu cầu IPv6 (Tailscale `fd7a:115c:a1e0::/48`, LAN IPv6) chỉ còn bộ lọc ở ứng dụng. Có cần thêm luật IPv6? | Vận hành | Mục 4.4 |
| 13 | Web tuyển sinh xác thực nhân viên thế nào (đăng nhập qua QLĐT hay cách khác), có hỏi lại `duoc_tu_van` mỗi phiên hoặc mỗi yêu cầu không? QLĐT gán lead cho `NguoiId` mà không kiểm vai trò/trạng thái: có cần kiểm không? | Người giữ repo web tuyển sinh / chủ dự án | Mục 2.4, 3.1, 3.2 |
| 14 | Việc người dạy xem mật khẩu, ngày sinh học viên có cần căn cứ pháp lý hay ghi nhật ký theo Luật Bảo vệ dữ liệu cá nhân 2025 / NĐ 13/2023/NĐ-CP không? (chỉ tóm tắt kỹ thuật, **cần pháp chế xác nhận**) | Pháp chế | PQ-01, PQ-07; [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |
