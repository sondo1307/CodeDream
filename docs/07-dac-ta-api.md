# 07 · Đặc tả API — phần chung

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL-07-API |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của repo CodeDream-HocCode, khi đó chỉ có web học code) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và đại diện giáo viên (xem [Câu hỏi mở](#câu-hỏi-mở), số 1) |
| Trạng thái | Bản nháp chờ duyệt |
| Chuẩn | ISO/IEC/IEEE 29148:2018 (giao diện ngoài, yêu cầu kiểm chứng được); arc42 mục 3 (ngữ cảnh) và mục 8 (khái niệm xuyên suốt); OWASP ASVS 4.0 L1 chương V2 (xác thực), V3 (phiên), V13 (API) |
| Phạm vi code | `hoc-code/`, `qldt/`, `hoc-online/` — cây làm việc nhánh `gop-monorepo` ngày 02/12/2026, **gồm cả thay đổi chưa commit** |
| Quyền theo vai trò | [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md) và ba tài liệu con của nó |

## Phạm vi tài liệu

Tài liệu này là **phần chung** của bộ đặc tả API. Nó trả lời các câu hỏi mà lập trình viên mới cần biết trước khi gọi bất kỳ route nào:

1. Mỗi hệ thống có bao nhiêu route, nằm ở tài liệu con nào (mục [Mục lục](#mục-lục-bộ-đặc-tả-api)).
2. Gốc địa chỉ theo thương hiệu CodeDream / DeepCode (mục 1).
3. Định dạng JSON, tên trường (mục 2).
4. Định dạng lỗi và ý nghĩa mã HTTP của từng hệ thống (mục 3).
5. Cách xác thực của từng hệ thống, kể cả máy chủ gọi máy chủ (mục 4).
6. Phiên bản API, phân trang, kiểu nội dung đặc biệt (mục 5–7).

Tài liệu **không** liệt kê từng route. Đầu vào, đầu ra, mã lỗi của từng route nằm ở bốn tài liệu con. Mọi điều ghi "Đã làm" có nguồn `đường/dẫn/từ/gốc/repo:dòng`; điều code chưa có ghi riêng ở mục 9 "Đề xuất".

Web tuyển sinh **không có mã trong repo**. API của nó chỉ thể hiện qua các route tích hợp phía nhận (HocCode và QLĐT), đặc tả ở 07.4.

## Mục lục bộ đặc tả API

| Tài liệu | Hệ thống | Gồm |
| --- | --- | --- |
| **07-dac-ta-api.md** (tài liệu này) | Cả hệ sinh thái | Quy ước chung, xác thực, lỗi, phiên bản, phân trang, bảng đếm route |
| [07.1-API-hoc-code.md](07.1-API-hoc-code.md) | Web học code HocCode (phần chung CodeDream và DeepCode) | 78 route dưới `/api` |
| [07.2-API-qldt.md](07.2-API-qldt.md) | QLĐT: API PostgreSQL (web Blazor và app di động chỉ là bên gọi) | 252 route (`/health` + `/api/v1/...`) |
| [07.3-API-hoc-online.md](07.3-API-hoc-online.md) | Lớp học online HocOnline | 58 route (57 dưới `/api` + `GET /lop/{id}`) |
| [07.4-API-tich-hop.md](07.4-API-tich-hop.md) | Tích hợp giữa các hệ thống, web tuyển sinh, dịch vụ ngoài (Zalo, LiveKit) | Route máy chủ gọi máy chủ ở cả hai chiều |

### Bảng tóm tắt số route

Đếm bằng cách tìm mọi lời gọi `MapGet`, `MapPost`, `MapPut`, `MapDelete`, `MapMethods` trong mã nguồn (không tính file tĩnh `wwwroot/`). Không hệ thống nào dùng `MapHub` hay `MapPatch`.

| Hệ thống | Tổng route | Công khai (không cần đăng nhập, không khoá) | Khoá tích hợp `X-Tich-Hop-Key` | Cần đăng nhập | Không hoạt động | Nguồn đếm |
| --- | --- | --- | --- | --- | --- | --- |
| HocCode (cả hai thương hiệu) | 78 | 6 (`/api/dang-nhap`, `/api/quen-mat-khau`, `/api/quen-tai-khoan`, `/api/dang-xuat`, `/api/toi`, `/api/qldt/kiem-tra`) | 4 (`/api/tich-hop/tuyen-sinh/cham`, `/api/tich-hop/qldt/chuong`, `/api/tich-hop/qldt/bai`, `/api/tich-hop/qldt/tien-do-bai`) | 68 (cookie) | 0 | 23 ở `hoc-code/src/CodeDream.HocCode/Program.cs:245-533`, 18 ở `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs`, 22 ở `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs`, 9 ở `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs`, 6 ở `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs`; danh sách công khai `hoc-code/src/CodeDream.HocCode/Program.cs:160-165` |
| QLĐT API | 252 | 6 (`GET /health`, `POST /api/v1/auth/login`, `POST /api/v1/auth/quen-mat-khau`, `GET /api/v1/luu-tru/tai/{ma}`, `GET /api/v1/zalo/callback`, `POST /api/v1/zalo/webhook`) | 16 (10 nhóm `/api/v1/tich-hop/hoc-code`, 6 nhóm `/api/v1/tich-hop/tuyen-sinh`) | 222 (JWT, đang hoạt động) | 8 (chỉ đăng ký khi `TinhNang.Sale = true`, hiện `false`) | 25 file `qldt/src/CodeDream.Api/Endpoints/*.cs`; `qldt/src/CodeDream.Api/Endpoints/Routes.cs:10-43`; công khai `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:18`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:31`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:135`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175-181`; cờ Sale `qldt/src/CodeDream.Shared/TinhNang.cs:7`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:23`, `qldt/src/CodeDream.Api/Endpoints/BaoCaoEndpoints.cs:23` |
| HocOnline | 58 | 3 (`/api/dang-nhap`, `/api/dang-xuat`, `/api/toi`) | 0 | 55 (cookie) | 0 | `hoc-online/src/CodeDream.HocOnline/Program.cs:155`, `hoc-online/src/CodeDream.HocOnline/Program.cs:249-252`; `MapMethods` PUT + POST tính 2 route ở `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80` |
| Web tuyển sinh | — (không có mã trong repo) | — | — | — | — | — |

Ghi chú đếm:

- 222 route JWT của QLĐT = 252 − 6 công khai − 16 khoá − 8 route Sale. Ngoài `GET /health` (nằm ngoài `/api/v1`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:10`), `POST /api/v1/auth/login`, `POST /api/v1/auth/quen-mat-khau`, `GET /api/v1/luu-tru/tai/{ma}` (`qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:134-135`), `GET /api/v1/zalo/callback`, `POST /api/v1/zalo/webhook` và hai nhóm `/api/v1/tich-hop/hoc-code`, `/api/v1/tich-hop/tuyen-sinh` (chỉ có bộ lọc khoá, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55`), mọi route QLĐT gắn `RequireLogin()` ở `MapGroup` hoặc ở từng route (ví dụ `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:25`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:38-43`, `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:36`).
- DeepCode **không có route riêng**: cùng mã HocCode, HocOnline, QLĐT, chỉ khác cổng và cấu hình (mục 1).
- `GET /lop/{id}` của HocOnline không nằm dưới `/api`: nó chuyển hướng sang trang lớp (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:40-43`).

## 1. Gốc địa chỉ theo thương hiệu

Mọi máy chủ nghe **HTTP thường** trên `0.0.0.0`; không có `UseHttpsRedirection`/`UseHsts` trong ba `Program.cs`. HTTPS (nếu có) do Tailscale Funnel hoặc Cloudflare Tunnel đảm nhận, xem [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md).

| Hệ thống | Gốc API — CodeDream | Gốc API — DeepCode | Nguồn |
| --- | --- | --- | --- |
| HocCode | `http://<máy chủ>:3100/api` | `http://<máy chủ>:4100/api` | `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2`, `hoc-code/src/CodeDream.HocCode/Program.cs:242` |
| QLĐT API | `http://<máy chủ>:8080/api/v1` | `http://<máy chủ>:4080/api/v1` | `qldt/src/CodeDream.Api/Program.cs:14`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:65`, `qldt/src/CodeDream.Api/.env.deepcode.example:10`, `qldt/src/CodeDream.Api/Endpoints/Routes.cs:12` |
| HocOnline | `http://<máy chủ>:3300/api` | `http://<máy chủ>:4300/api` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2` |

Bảng cổng đầy đủ của hai thương hiệu (kể cả web QLĐT 3000/4000) nằm ở `scripts/codedream.py:78-86`.

Địa chỉ mà máy chủ này dùng để gọi máy chủ kia (đều là cấu hình, có giá trị mặc định):

| Bên gọi → bên nhận | Khoá cấu hình | Mặc định | Nguồn |
| --- | --- | --- | --- |
| HocCode → QLĐT | `LienKetQldt:DiaChiApi` | `http://localhost:8080/api/v1` (DeepCode `http://localhost:4080/api/v1`) | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:12`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:13` |
| HocOnline → QLĐT | `Qldt:DiaChiApi` | `http://localhost:8080/api/v1` (DeepCode `http://localhost:4080/api/v1`) | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:5` |
| QLĐT → HocCode | biến `HOC_CODE_URL` | `http://localhost:3100` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79` |
| Web QLĐT (Blazor WebAssembly) → QLĐT API | `ApiUrl` trong `wwwroot/appsettings*.json` | `http://localhost:8080/api/v1` (DeepCode `http://localhost:4080/api/v1`) | `qldt/src/CodeDream.Web/Program.cs:12`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:2` |
| App di động QLĐT → QLĐT API | ghi cứng trong mã | `http://10.0.2.2:8080/api/v1` (Android giả lập) hoặc `http://localhost:8080/api/v1` | `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |

## 2. Quy ước chung về dữ liệu

### 2.1 Quy ước giống nhau ở cả ba hệ thống (Đã làm)

| Quy ước | Hiện trạng | Nguồn |
| --- | --- | --- |
| Đường dẫn tiếng Việt không dấu, chữ thường, nối bằng gạch ngang | Ví dụ `/api/tro-giang/hoi`, `/api/v1/hoc-vien`, `/api/lop/{id}/ai/man-hinh` | `hoc-code/src/CodeDream.HocCode/Program.cs:268`, `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:25`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:10` |
| Thân yêu cầu và phản hồi là JSON UTF‑8 (trừ ngoại lệ ở mục 7) | Minimal API của ASP.NET Core (`Results.Ok`/`Results.Json`, `WriteAsJsonAsync`); QLĐT cấu hình tuỳ chọn JSON chung | `hoc-code/src/CodeDream.HocCode/Program.cs:177`, `hoc-code/src/CodeDream.HocCode/Program.cs:265`, `qldt/src/CodeDream.Api/Program.cs:20`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:69` |
| Thông báo lỗi là câu tiếng Việt cho người dùng cuối | Ví dụ "Em cần đăng nhập trước.", "Thiếu token xác thực", "Bạn cần đăng nhập trước." | `hoc-code/src/CodeDream.HocCode/Program.cs:177`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:67`, `hoc-online/src/CodeDream.HocOnline/Program.cs:168` |
| Không có header bảo mật chung (CSP cho trang, HSTS, X-Frame-Options) | Không thấy trong ba `Program.cs`. Chỉ có header cục bộ: HocOnline đặt `Permissions-Policy`, và CSP `connect-src 'self' blob: data:` chỉ cho file script Worker giám sát AI; QLĐT đặt `X-Content-Type-Options: nosniff` chỉ ở hai route tải file | `hoc-online/src/CodeDream.HocOnline/Program.cs:145-149`, `hoc-online/src/CodeDream.HocOnline/NhanDien/PhucVuNenSan.cs:85`, `hoc-online/src/CodeDream.HocOnline/NhanDien/PhucVuNenSan.cs:91`, `hoc-online/src/CodeDream.HocOnline/Program.cs:245`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:115`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:140` |

### 2.2 Tên trường JSON — khác nhau giữa các hệ thống (Đã làm)

| Hệ thống | Tên trường | Nguồn |
| --- | --- | --- |
| HocCode | **camelCase** (mặc định `JsonSerializerDefaults.Web` của minimal API, không cấu hình lại) — ví dụ `{ "hoTen", "vaiTro" }` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:53`, `hoc-code/src/CodeDream.HocCode/Program.cs:261` |
| QLĐT API | **snake_case** (`JsonNamingPolicy.SnakeCaseLower`), đọc không phân biệt hoa thường, bỏ qua vòng tham chiếu, số thập phân bỏ số 0 thừa, không thoát ký tự tiếng Việt | `qldt/src/CodeDream.Api/Program.cs:20`, `qldt/src/CodeDream.Shared/Json.cs:9-25` |
| HocOnline | **camelCase** (mặc định, không cấu hình lại) — ví dụ `{ "hoTen", "vaiTro" }` | `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:69` |
| HocCode / HocOnline gọi QLĐT | Gửi và đọc **snake_case**; đọc trường `data` nếu có | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:64`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:151`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:98`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:224` |
| QLĐT gọi HocCode (`/api/tich-hop/qldt/*`) | Gửi **camelCase** (`JsonSerializerDefaults.Web`), ví dụ `{ "userIds", "baiIds" }` | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:14`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:37` |

Hệ quả cho người viết client: cùng một khái niệm có hai cách viết tuỳ hệ thống (ví dụ `ho_ten` ở QLĐT, `hoTen` ở HocCode/HocOnline). Bảng ánh xạ từng trường nằm ở 07.4.

## 3. Định dạng lỗi và mã HTTP

### 3.1 Định dạng thân lỗi (Đã làm)

| Hệ thống | Thân lỗi | Nguồn |
| --- | --- | --- |
| HocCode | `{ "loi": "<câu tiếng Việt>" }`. Riêng lỗi model AI quá tải (503) thêm `chiTiet` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:205`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:86`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:46`, `hoc-code/src/CodeDream.HocCode/Program.cs:285` |
| QLĐT API | `{ "success": false, "message": "<câu tiếng Việt>" }`. Lỗi nghiệp vụ ném `ApiException(status, message)`; lỗi không lường trước ghi log rồi trả 500 "Lỗi máy chủ" (không lộ stack) | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:6-16`, `qldt/src/CodeDream.Api/Infrastructure/Api.cs:35-56` |
| HocOnline | ProblemDetails (RFC 9457) `{ "type", "title", "status" }`, câu tiếng Việt ở `title`; có thể thêm trường mở rộng (ví dụ `lich` khi 423) | `hoc-online/src/CodeDream.HocOnline/LoiApi.cs:3-13`, `hoc-online/src/CodeDream.HocOnline/Program.cs:131-142` |

Phản hồi thành công:

| Hệ thống | Thân thành công | Nguồn |
| --- | --- | --- |
| HocCode | Đối tượng hoặc mảng trực tiếp, không bọc | ví dụ `hoc-code/src/CodeDream.HocCode/Program.cs:523` |
| QLĐT API | `{ "success": true, "data": ... }`, `{ "success": true, "message", "data" }`, tạo mới trả 201; danh sách có phân trang thêm `phan_trang` (mục 6) | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:21-32` |
| HocOnline | Đối tượng trực tiếp, không bọc | ví dụ `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:69` |

Ngoại lệ không theo định dạng trên (Đã làm, ghi để client không giả định sai):

| Ngoại lệ | Hệ thống | Nguồn |
| --- | --- | --- |
| Bị lọc mạng (403) trả **text/plain**, không phải JSON | HocCode | `hoc-code/src/CodeDream.HocCode/Program.cs:118-123`, `hoc-code/src/CodeDream.HocCode/Program.cs:135-140` |
| Một số route trả 404 **không có thân** (`Results.NotFound()`). Các nhánh `Results.Unauthorized()` không thân ở route phiêu lưu chỉ là nhánh dự phòng: yêu cầu chưa đăng nhập đã bị middleware chặn trước bằng 401 có thân JSON `{ "loi": "Em cần đăng nhập trước." }` | HocCode | `hoc-code/src/CodeDream.HocCode/Program.cs:258`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:70`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:76`, `hoc-code/src/CodeDream.HocCode/Program.cs:166-178` |
| Lỗi tích hợp phía QLĐT trả trực tiếp `{ success:false, message }` từ bộ lọc khoá | QLĐT | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:55-58`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:59-62` |
| Link tải file hết hạn trả 410 **text/plain** | QLĐT | `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:138` |
| Zalo webhook trả 200 **không thân** khi chữ ký đúng, 401 **không thân** khi sai (`Results.Ok()` / `Results.Unauthorized()`, không theo khuôn `{ success, ... }`); Zalo callback trả 200 **text/plain** hoặc chuyển hướng 302 (mục 7) | QLĐT | `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:178`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:186` |
| Danh sách lead tuyển sinh trả thêm `dem` (đếm theo trạng thái) bên cạnh `data`, `phan_trang` | QLĐT | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:190-198` |

### 3.2 Ý nghĩa mã HTTP (Đã làm)

Bảng dưới gom các mã **có trong code** và tình huống chính. Mã cụ thể của từng route ở 07.1–07.4.

| Mã | HocCode | QLĐT API | HocOnline |
| --- | --- | --- | --- |
| 400 | Đầu vào sai (thiếu trường, code quá dài, ngôn ngữ lạ, quá nhiều test) — `hoc-code/src/CodeDream.HocCode/Program.cs:281`, `hoc-code/src/CodeDream.HocCode/Program.cs:502` | Body rỗng/sai JSON → "Dữ liệu không hợp lệ"; sai DataAnnotations; id không phải UUID → "ID không hợp lệ" — `qldt/src/CodeDream.Api/Infrastructure/Api.cs:74-99` | Dữ liệu sai; lỗi đọc yêu cầu — `hoc-online/src/CodeDream.HocOnline/LoiApi.cs:12`, `hoc-online/src/CodeDream.HocOnline/Program.cs:264` |
| 401 | Chưa đăng nhập (mọi `/api/*` ngoài danh sách công khai); sai tài khoản/mật khẩu; sai khoá tích hợp — `hoc-code/src/CodeDream.HocCode/Program.cs:174-178`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:35`, `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:36` | Thiếu/sai/hết hạn JWT; tài khoản không tồn tại; sai tài khoản/mật khẩu; sai khoá tích hợp — `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:66-74`, `qldt/src/CodeDream.Api/Services/AuthService.cs:17-22` | Chưa đăng nhập — `hoc-online/src/CodeDream.HocOnline/Program.cs:165-169` |
| 403 | Bị lọc mạng; vai trò không được phép; chương chưa mở; đang thi; không được chạy code (chưa có hộp cách ly) — `hoc-code/src/CodeDream.HocCode/Program.cs:260`, `hoc-code/src/CodeDream.HocCode/Program.cs:410`, `hoc-code/src/CodeDream.HocCode/Program.cs:425` | Không có quyền `module:action`; sai vai trò; không phải nhân viên; tài khoản bị khoá — `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:75-114` | Không có quyền; lớp không phải online; thiếu header chống CSRF — `hoc-online/src/CodeDream.HocOnline/LoiApi.cs:10`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:80`, `hoc-online/src/CodeDream.HocOnline/Program.cs:182-194` |
| 404 | Không có bài (ví dụ `GET /api/bai-hoc/{id}`, không thân); không có CSDL mẫu — `hoc-code/src/CodeDream.HocCode/Program.cs:258`, `hoc-code/src/CodeDream.HocCode/Program.cs:398`. ⚠️ Cần xác nhận: các tình huống 404 khác (câu hỏi, quyền xem) xem từng route ở 07.1 (Câu hỏi mở số 2) | Không có bản ghi (`ApiException.NotFound`) — `qldt/src/CodeDream.Api/Infrastructure/Api.cs:13`, ví dụ `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:97` | Lớp không có trong danh sách lớp QLĐT của người dùng; không có ảnh/file; giám sát AI tắt — `hoc-online/src/CodeDream.HocOnline/LoiApi.cs:11`, `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:79`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:470`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:63` |
| 409 | Xung đột khi sửa đề/bài đồng thời; trạng thái đề không cho phép — `hoc-code/src/CodeDream.HocCode/DeThi/DeThiDichVu.cs:254` | Trùng dữ liệu (`ApiException.Conflict`) — `qldt/src/CodeDream.Api/Infrastructure/Api.cs:14` | Trạng thái lớp không cho phép: đang ghi hình, không có buổi học trong QLĐT, chưa vào phòng, lớp không bật giám sát AI — `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:252`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:584`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:247`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:119` |
| 410 | — | Link tải file hết hạn (text/plain) — `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:138` | Lớp đã kết thúc — `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:274` |
| 411, 413, 415 | — | — | 411 thiếu độ dài ảnh — `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:204`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:353`; 413 ảnh/mẫu AI quá lớn, bảng trắng đầy — `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:25`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:121`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:354`, `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:107`; 415 sai `Content-Type` (`image/jpeg`, mẫu AI `application/json`) hoặc nội dung không phải JPEG (kiểm byte đầu `FF D8 FF`) — `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:206`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:120`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:355`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:26` |
| 412 | — | Điều kiện trả lương chưa thoả — `qldt/src/CodeDream.Api/Services/TraLuongService.cs:145` | — |
| 423 | — | — | Lớp chưa mở theo lịch, kèm `lich` — `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:70` |
| 429 | Vượt hạn mức (Robo, hỏi thầy cô, đăng nhập sai, quên mật khẩu, nộp bài thi) — `hoc-code/src/CodeDream.HocCode/Program.cs:280`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:28` | Quên mật khẩu, đổi mật khẩu, tìm tài khoản quá lượt — `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:40`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:102` | Đăng nhập sai quá lượt; gửi/thao tác quá nhanh; QLĐT trả 429 thì giữ 429 — `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:26`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:169`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:76`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:130`, `hoc-online/src/CodeDream.HocOnline/Program.cs:260` |
| 500 | (mặc định ASP.NET Core) | "Lỗi máy chủ" — `qldt/src/CodeDream.Api/Infrastructure/Api.cs:45-49` | (mặc định ASP.NET Core) |
| 502, 504 | QLĐT trả dữ liệu lạ (502) hoặc quá lâu (504) — `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:135-148` | — | Chỉ dùng **502** (không có 504): LiveKit / Egress không kết nối được, và cả khi LiveKit phản hồi quá lâu (`TaskCanceledException`) — `hoc-online/src/CodeDream.HocOnline/Program.cs:261-263` |
| 503 | Phụ thuộc chưa sẵn sàng: model AI lỗi/quá tải (`ModelException`, kèm `chiTiet`); máy SQL hoặc bộ chạy code báo `InvalidOperationException`; chưa cấu hình khoá tích hợp; không kết nối QLĐT; chưa tải được quyền chương — `hoc-code/src/CodeDream.HocCode/Program.cs:285`, `hoc-code/src/CodeDream.HocCode/Program.cs:399`, `hoc-code/src/CodeDream.HocCode/Program.cs:431`, `hoc-code/src/CodeDream.HocCode/Program.cs:517`, `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:25-39`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:134`, `hoc-code/src/CodeDream.HocCode/Program.cs:206-214` | Chưa cấu hình khoá tích hợp — `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:55` | QLĐT lỗi hoặc thiếu khoá tích hợp — `hoc-online/src/CodeDream.HocOnline/Program.cs:260`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:197-199` |
| 507 | — | — | Thư mục lớp đã đầy — `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:100` |

Khi HocCode hoặc HocOnline gọi QLĐT bị lỗi, mã được chuyển như sau (Đã làm):

| Bên gọi | Quy tắc chuyển mã | Nguồn |
| --- | --- | --- |
| HocCode | QLĐT trả 400, 401, 404, 409, 429 → giữ mã; mã khác → 502; không kết nối → 503; quá 15 giây → 504. **Không** phân biệt 401 sai khoá tích hợp với 401 sai mật khẩu | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:134-149`, `hoc-code/src/CodeDream.HocCode/Program.cs:67` |
| HocOnline | QLĐT trả 400, 401, 404, 409, 429 → giữ mã, mã khác → 503; riêng 401 ở route tích hợp → 503 (coi là sai khoá); lỗi lọt ra middleware: 429 giữ, còn lại 503 | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:215-222`, `hoc-online/src/CodeDream.HocOnline/Program.cs:260` |

## 4. Xác thực theo hệ thống

### 4.1 Tóm tắt (Đã làm)

| Hệ thống | Cơ chế | Hạn | Nguồn |
| --- | --- | --- | --- |
| HocCode | Cookie phiên ASP.NET Core, tên `hoc_code_dang_nhap` (DeepCode `deepcode_dang_nhap`), HttpOnly, SameSite=Lax, trượt hạn; đặt bởi `POST /api/dang-nhap` sau khi QLĐT xác nhận tài khoản. Không cấu hình `SecurePolicy`, không có antiforgery | 7 ngày, cookie bền | `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:51-52`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:33`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:7` |
| HocCode — cookie ẩn danh | Cookie `hv` (DeepCode `deepcode_hv`), HttpOnly, SameSite=Lax; dùng làm khoá phiên Robo khi chưa có mã người dùng; không phải xác thực | 365 ngày | `hoc-code/src/CodeDream.HocCode/Program.cs:145-154`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:34`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:8` |
| QLĐT API | Header `Authorization: Bearer <JWT>`; JWT HS256 ký bằng `JWT_SECRET`, claim `uid`, `sub`, `roles`, `Issuer = codedream-qldt`; khi kiểm chỉ nhận HS256, `ClockSkew = 0`, không kiểm issuer/audience; vai trò nạp lại từ CSDL mỗi yêu cầu, tài khoản không `active` → 403. Không có refresh token | `JWT_EXPIRE_HOURS`, mặc định 24 giờ; `POST /api/v1/auth/login` trả `access_token`, `token_type = Bearer`, `expires_in` (giây) | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:12-43`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:61-80`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:73`, `qldt/src/CodeDream.Api/Services/AuthService.cs:25-31` |
| QLĐT — nơi client giữ token | Web Blazor: `localStorage` khoá `cd_token`; app di động: `SecureStorage` | — | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:109-115`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:31-37` |
| HocOnline | Cookie phiên `hoc-online-<thương hiệu>`, HttpOnly, SameSite=Lax, `Secure` chỉ khi yêu cầu là HTTPS; mọi `/api` không phải GET/HEAD phải có `X-Requested-With: hoc-online` hoặc `Sec-Fetch-Site: same-origin` (chống CSRF); không mở CORS | "Ghi nhớ": 30 ngày trượt hạn; không ghi nhớ: cookie phiên, tối đa 12 giờ không trượt | `hoc-online/src/CodeDream.HocOnline/Program.cs:94-105`, `hoc-online/src/CodeDream.HocOnline/Program.cs:179-194`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:59-66` |

Một kho tài khoản duy nhất: HocCode và HocOnline **không lưu mật khẩu**; chúng chuyển tên đăng nhập và mật khẩu sang `POST /api/v1/auth/login` của QLĐT (không kèm khoá tích hợp), rồi tự cấp cookie của mình (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:69-76`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`). Quy đổi vai trò QLĐT sang vai trò của từng hệ thống: xem [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md).

### 4.2 Máy chủ gọi máy chủ (Đã làm)

| Kênh | Cơ chế | Lỗi khi sai | Nguồn |
| --- | --- | --- | --- |
| HocCode / HocOnline → QLĐT `/api/v1/tich-hop/hoc-code/*` | Header `X-Tich-Hop-Key` = biến `TICH_HOP_HOC_CODE_KEY` của QLĐT, so sánh thời gian hằng (`FixedTimeEquals`). Bên gọi đọc khoá ở `Qldt.KhoaTichHop`: HocCode đọc `api-keys.json` (DeepCode `api-keys.deepcode.json`), HocOnline đọc `bi-mat.json` (DeepCode ghi đè bằng `bi-mat.DeepCode.json`) | QLĐT chưa đặt khoá → 503; sai khoá → 401 | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10`, `scripts/codedream.py:80-86`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:125-130`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:196-200` |
| Web tuyển sinh → QLĐT `/api/v1/tich-hop/tuyen-sinh/*` | `X-Tich-Hop-Key` = `TICH_HOP_TUYEN_SINH_KEY` | như trên | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64` |
| QLĐT → HocCode `/api/tich-hop/qldt/*` | `X-Tich-Hop-Key` = `Qldt.KhoaTichHop` trong `api-keys.json` (DeepCode `api-keys.deepcode.json`), cùng giá trị `TICH_HOP_HOC_CODE_KEY` | HocCode chưa đặt khoá → 503; sai khoá → 401 | `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:25-39`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:27-39` |
| Web tuyển sinh → HocCode `/api/tich-hop/tuyen-sinh/cham` | `X-Tich-Hop-Key` = `TuyenSinh.KhoaTichHop` trong `api-keys.json` (DeepCode `api-keys.deepcode.json`) | như trên | `hoc-code/src/CodeDream.HocCode/Program.cs:490-498`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| Zalo OA → QLĐT `POST /api/v1/zalo/webhook` | Chữ ký `X-ZEvent-Signature` = sha256(app_id + thân + timestamp + OA secret), so sánh thời gian hằng; chưa cấu hình OA secret → từ chối | 401 không thân (`Results.Unauthorized()`); đúng → 200 không thân | `qldt/src/CodeDream.Api/Services/ZaloService.cs:517-535`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181-186` |
| HocOnline → LiveKit (Twirp `POST {UrlMayChu}/twirp/livekit.<dịch vụ>/<phương thức>`) | `Authorization: Bearer <JWT>` do HocOnline ký HS256 bằng `LiveKit:ApiSecret` | LiveKit lỗi → 502 cho trình duyệt | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:30-43`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:44`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:118`, `hoc-online/src/CodeDream.HocOnline/Program.cs:261-263` |

Các route tích hợp của HocCode nằm trong danh sách "không cần đăng nhập" nhưng vẫn đi qua bộ lọc mạng (loopback, Tailscale, LAN khi bật `TruyCap:ChoCungWifi`) trước khi kiểm khoá, **với hai điều kiện**: bộ lọc chỉ được gắn khi `TruyCap:ChiTailscale = true` (mặc định `true`), và yêu cầu đi qua Funnel/Cloudflare đã bật (`QuaInternet`) thì bỏ qua kiểm IP (`hoc-code/src/CodeDream.HocCode/Program.cs:109-142`, `hoc-code/src/CodeDream.HocCode/Program.cs:131`, `hoc-code/src/CodeDream.HocCode/Program.cs:134`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11`, `hoc-code/src/CodeDream.HocCode/Program.cs:160-165`). CORS của QLĐT chỉ cho các header `Origin, Content-Type, Accept, Authorization` nên trình duyệt không gửi được `X-Tich-Hop-Key` xuyên nguồn (`qldt/src/CodeDream.Api/Program.cs:21-26`).

## 5. Phiên bản API

| Hệ thống | Hiện trạng | Nguồn |
| --- | --- | --- |
| QLĐT API | Một phiên bản trong đường dẫn: `/api/v1`. Không có `/api/v2` hay cơ chế song song hai phiên bản | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:12` |
| HocCode | Không có phiên bản trong đường dẫn (`/api`). Đường `/v/<phiên bản>/` chỉ dùng cho file js/css, không phải API | `hoc-code/src/CodeDream.HocCode/Program.cs:242`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:84`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:105-108` |
| HocOnline | Không có phiên bản trong đường dẫn (`/api`). Tên file `LopEndpointsV3.cs` và chú thích "(v3)", "(v6)" là số bản thiết kế trong `hoc-online/docs/thiet-ke.md`, không phải phiên bản API | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:55`, `hoc-online/src/CodeDream.HocOnline/LoiApi.cs:7` |

Giao diện web của HocCode và HocOnline phát hành cùng máy chủ của nó nên không cần phiên bản. Với API mà hệ thống khác phụ thuộc (các route tích hợp, web tuyển sinh, app di động), quy trình thay đổi phá vỡ xem [11-quy-trinh-phat-trien.md](11-quy-trinh-phat-trien.md). ⚠️ Cần xác nhận: có cam kết giữ tương thích ngược cho web tuyển sinh và app di động hay không (Câu hỏi mở số 3).

## 6. Phân trang

| Hệ thống | Hiện trạng | Nguồn |
| --- | --- | --- |
| QLĐT API | Tham số truy vấn `trang` (mặc định 1, nhỏ hơn 1 → 1) và `kich_thuoc` (mặc định 20, nhận 1–200, ngoài khoảng → 20). Ngoại lệ: ở `GET /api/v1/hoc-vien` và `GET /api/v1/phu-huynh`, `trang` hoặc `kich_thuoc` không phải số → 400 "Tham số không hợp lệ" (`qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:14-21`, `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:29`, `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:84`). Phản hồi `{ success, data, phan_trang: { tong, trang, kich_thuoc } }` | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:27-32`, `qldt/src/CodeDream.Api/Infrastructure/Api.cs:59-70`, `qldt/src/CodeDream.Shared/Dtos/Common.cs:4-9` |
| QLĐT — route có phân trang | Danh sách học viên, phụ huynh, khoá học, lớp học, thông báo, lead tuyển sinh, các danh sách Zalo (phụ huynh, tin nhắn, liên kết, giáo viên, học sinh, lịch sử nhắc tự động), CRM (khi bật Sale); nhật ký thao tác nhận `trang`/`kich_thuoc` nhưng trả qua `Api.Ok` với cấu trúc do dịch vụ dựng | `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:33`, `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:86`, `qldt/src/CodeDream.Api/Endpoints/KhoaHocEndpoints.cs:18`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:25`, `qldt/src/CodeDream.Api/Endpoints/ThongBaoEndpoints.cs:17`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:168`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:32`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:82-172`, `qldt/src/CodeDream.Api/Endpoints/CrmEndpoints.cs:24` |
| HocCode | Không phân trang: danh sách trả nguyên mảng. Một số chỗ tự cắt (ví dụ xem CSDL mẫu 200 dòng/bảng, lịch sử sửa đề 10 bản) | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:437`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:204` |
| HocOnline | Không phân trang. Một số chỗ tự cắt (ví dụ cảnh báo AI 24 giờ gần nhất, tối đa 200) | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:474` |

Lưu ý (Đã làm, ghi lại như hiện trạng): `GET /api/v1/hoc-vien` truy vấn với `kich_thuoc` đã chặn 1–200 nhưng **trả về** `phan_trang.kich_thuoc` theo giá trị gửi lên chỉ chặn dưới (giữ hành vi của bản Go cũ) — gửi `kich_thuoc=500` nhận 20 dòng nhưng báo `kich_thuoc: 500` (`qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:33-37`).

## 7. Kiểu nội dung đặc biệt (Đã làm)

| Kiểu | Route / chỗ dùng | Nguồn |
| --- | --- | --- |
| `application/x-ndjson` (mỗi dòng một đối tượng JSON, đẩy dần) | HocCode `POST /api/tro-giang/hoi-truc-tiep`: các dòng `{"loai":"buoc",...}`, dòng cuối `{"loai":"xong",...}` hoặc `{"loai":"loi",...}` | `hoc-code/src/CodeDream.HocCode/Program.cs:292`, `hoc-code/src/CodeDream.HocCode/Program.cs:307-330` |
| `text/x-python` | HocCode: luật chơi Robo phiêu lưu | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:85` |
| Ảnh `image/jpeg` gửi lên dạng thân thô (không multipart) | HocOnline `POST /api/lop/{id}/ai/man-hinh/{maMau}/anh` — phải đúng `Content-Type: image/jpeg`, sai → 415 | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:33-39`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:355` |
| Tải file `video/mp4` (hỗ trợ Range) | HocOnline: file ghi hình | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:462` |
| Tải file `image/jpeg` (không bật Range) | HocOnline: ảnh kiểm tra, ảnh thư mục lớp, ảnh bằng chứng AI | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:470`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:47`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienEndpoints.cs:74` |
| `multipart/form-data` | QLĐT: nhập Excel `POST /api/v1/nhap/{loai}`, lưu trữ file | `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:16-24`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:190` |
| Chuyển hướng 302 | HocOnline `GET /lop/{id}`; QLĐT `GET /api/v1/zalo/callback` chỉ chuyển hướng khi dịch vụ trả địa chỉ quay về, nếu rỗng trả 200 `text/plain` "Đã xử lý kết nối Zalo OA..." | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:40-43`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175-179` |

Tham số đường dẫn kiểu mã định danh: HocOnline ràng buộc `{id:guid}` ở tầng định tuyến (sai dạng → không khớp route, 404) (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:55`); QLĐT nhận `{id}` rồi tự kiểm, sai dạng → 400 "ID không hợp lệ" (`qldt/src/CodeDream.Api/Infrastructure/Api.cs:97-99`). Mốc giờ ở route tích hợp QLĐT là ISO 8601 có độ lệch múi giờ, sai → 400 (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:192-201`).

## 8. Giao diện dòng lệnh (không phải HTTP)

Giữ từ bản 1.0 vì cùng tiến trình máy chủ:

| Lệnh | Tác dụng | Nguồn |
| --- | --- | --- |
| `dotnet run --project hoc-code/src/CodeDream.HocCode` | Chạy web học code (README ghi `dotnet run --project src/CodeDream.HocCode` khi đứng ở `hoc-code/`) | `hoc-code/README.md:19` |
| `dotnet run --project hoc-code/src/CodeDream.HocCode -- kiem-thu [--gioi-han N] [--lo] [--nghi GIÂY] [--cham nha-cung-cap:model]` | Chạy bộ kiểm thử chất lượng Robo rồi thoát, không mở web | `hoc-code/src/CodeDream.HocCode/Program.cs:96-104` |
| `dotnet run --project qldt/src/CodeDream.Api -- seed [--giu]` | Nạp dữ liệu mẫu rồi thoát; **không** kèm `--giu` sẽ xoá dữ liệu nghiệp vụ trước | `qldt/src/CodeDream.Api/Program.cs:47-52` |

## 9. Đề xuất (chưa có trong code)

Các mục dưới **chưa có** trong code; cần chủ dự án duyệt trước khi thành yêu cầu. Thứ tự ưu tiên ⚠️ Cần xác nhận (Câu hỏi mở số 4).

| # | Đề xuất | Lý do (hiện trạng có nguồn) |
| --- | --- | --- |
| 1 | Thống nhất một định dạng lỗi cho cả ba hệ thống (ví dụ ProblemDetails như HocOnline) hoặc ít nhất ghi rõ ba định dạng trong client dùng chung | Hiện có ba định dạng (mục 3.1) và vài phản hồi không phải JSON (`hoc-code/src/CodeDream.HocCode/Program.cs:118-123`) |
| 2 | Đưa phiên bản vào đường dẫn các route tích hợp của HocCode (ví dụ `/api/v1/tich-hop/...`) vì web tuyển sinh và QLĐT phụ thuộc vào chúng | HocCode không có phiên bản (`hoc-code/src/CodeDream.HocCode/Program.cs:242`) |
| 3 | Mỗi kênh tích hợp một khoá riêng thay vì một khoá `TICH_HOP_HOC_CODE_KEY` dùng chung cho HocCode → QLĐT, HocOnline → QLĐT và QLĐT → HocCode | Cùng một giá trị ở ba chiều (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:53`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:27`, `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:30`) |
| 4 | Thêm header bảo mật (HSTS khi chạy sau HTTPS, CSP, X-Frame-Options) và đặt cookie `Secure` khi sau HTTPS cho HocCode | Không thấy trong `hoc-code/src/CodeDream.HocCode/Program.cs:83-92` |
| 5 | Giới hạn số lần đăng nhập sai ở chính `POST /api/v1/auth/login` của QLĐT | Chặn dò mật khẩu hiện chỉ có ở HocCode và HocOnline; `AuthService.DangNhap` không đếm (`qldt/src/CodeDream.Api/Services/AuthService.cs:15-32`) |
| 6 | Tài liệu máy đọc được (OpenAPI) sinh từ code, để script kiểm tra so sánh với 07.x | Không có gói OpenAPI/Swagger: tìm `Swagger`/`AddOpenApi`/`MapOpenApi` trong mọi file `.cs`, `.csproj` của `hoc-code/src`, `qldt/src`, `hoc-online/src` không có kết quả (chữ `OpenApi` duy nhất là hằng địa chỉ Zalo ở `qldt/src/CodeDream.Api/Services/ZaloService.cs:29`) |

## Vấn đề mở

Chỗ code lệch README hoặc bản tài liệu cũ. Ghi cả hai nguồn, không tự chọn bên đúng.

| # | Tài liệu / README nói | Code làm | Nguồn tài liệu | Nguồn code |
| --- | --- | --- | --- | --- |
| 1 | Bản 1.0: "Lỗi luôn có dạng `{ "loi": ... }`" | Có phản hồi lỗi text/plain (lọc mạng) và không thân (`Results.NotFound()`, `Results.Unauthorized()`); lỗi 503 Robo có thêm `chiTiet` | `git show HEAD:hoc-code/docs/07-dac-ta-api.md` (mục 1) | `hoc-code/src/CodeDream.HocCode/Program.cs:118-123`, `hoc-code/src/CodeDream.HocCode/Program.cs:258`, `hoc-code/src/CodeDream.HocCode/Program.cs:285`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:70` |
| 2 | Bản 1.0 liệt kê `GET /sql/csdl` (danh sách CSDL công khai) | Chỉ có `GET /api/sql/csdl/{ten}`; không có route không tham số | `git show HEAD:hoc-code/docs/07-dac-ta-api.md` (mục 3.1) | `hoc-code/src/CodeDream.HocCode/Program.cs:395` |
| 3 | Bản 1.0 chỉ có API web học code; thiếu nhóm `/de-thi`, `/quan-ly-de-thi`, `/soan-bai`, `/phieu-luu`, `/tich-hop/qldt/*`, `/thu-thach`, `/danh-dau`, `/doi-mat-khau`, `/nha-cung-cap` và toàn bộ QLĐT, HocOnline | 78 route HocCode, 252 QLĐT, 58 HocOnline (bảng đếm ở trên) | `git show HEAD:hoc-code/docs/07-dac-ta-api.md` | xem [Bảng tóm tắt số route](#bảng-tóm-tắt-số-route) |
| 4 | README QLĐT: "yêu cầu `Authorization: Bearer <token>` trừ `/health` và `/auth/login`" | Còn `POST /api/v1/auth/quen-mat-khau`, `GET /api/v1/luu-tru/tai/{ma}`, `GET /api/v1/zalo/callback`, `POST /api/v1/zalo/webhook` không cần JWT, và 16 route tích hợp dùng khoá thay JWT | `qldt/README.md:118` | `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:31`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:135`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:175-181` |
| 5 | `.env.example` của QLĐT có `REFRESH_EXPIRE_DAYS` | Không có refresh token; code không đọc biến này | `qldt/src/CodeDream.Api/.env.example:28` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:59-90` |
| 6 | Chú thích HocCode mô tả thân `POST /api/tich-hop/qldt/tien-do-bai` là `{user_ids, bai_ids}` | Bản ghi nhận `TienDoBaiYeuCau(UserIds, BaiIds)` theo camelCase và QLĐT gửi `{ userIds, baiIds }` | `hoc-code/src/CodeDream.HocCode/Program.cs:531` | `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:7`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:37` |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt bộ đặc tả API (chủ dự án, đại diện giáo viên, trưởng nhóm lập trình)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Ngoài "không có bài" và "không có CSDL mẫu", HocCode còn trả 404 trong tình huống nào (câu hỏi không có, không thuộc quyền xem)? Bảng 3.2 chỉ ghi các tình huống đã kiểm nguồn | Người viết 07.1 / lập trình viên HocCode | Bảng 3.2 |
| 3 | Có cam kết tương thích ngược cho các route mà web tuyển sinh và app di động QLĐT gọi không? Bao lâu thì được bỏ một route cũ? | Chủ dự án | Mục 5, quy trình thay đổi ở 11 |
| 4 | Thứ tự ưu tiên các đề xuất ở mục 9 (chủ dự án chưa đưa thứ tự ưu tiên rủi ro)? | Chủ dự án | Kế hoạch phát triển |
| 5 | Máy chủ thật có luôn chạy sau HTTPS (Funnel/Cloudflare) không? Nếu có, cookie HocCode có cần `Secure` bắt buộc? | Vận hành | Mục 4.1, đề xuất 4 |
| 6 | Web tuyển sinh (không có mã trong repo) gọi đúng những route nào, qua đường mạng nào? | Chủ dự án | 07.4, bảng đếm route |
