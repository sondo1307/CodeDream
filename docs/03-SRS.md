# 03 · SRS — Đặc tả yêu cầu phần mềm (phần chung)

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL-03-SRS |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của repo CodeDream-HocCode) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và đại diện giáo viên (xem [Câu hỏi mở](#câu-hỏi-mở), số 1) |
| Trạng thái | Bản nháp chờ duyệt |
| Chuẩn | ISO/IEC/IEEE 29148:2018 (mục 9.5, nội dung SRS); phân loại chất lượng theo ISO/IEC 25010:2023 |
| Truy vết lên | [01-BRD.md](01-BRD.md), [02-URD.md](02-URD.md) · ma trận truy vết: [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md) |
| Phạm vi code | `hoc-code/`, `qldt/`, `hoc-online/` (nhánh `gop-monorepo`) |

## Phạm vi tài liệu

Tài liệu này là **phần chung** của bộ SRS. Nó gồm: mục đích, phạm vi sản phẩm, định nghĩa, tổng quan sản phẩm, giao diện ngoài, ràng buộc thiết kế và **toàn bộ yêu cầu phi chức năng** (NFR) của cả hệ sinh thái, xếp theo đặc tính chất lượng ISO/IEC 25010.

Yêu cầu chức năng (FR) **không** định nghĩa ở đây. Chúng nằm ở bốn tài liệu con (mục [1.5](#15-bố-cục-bộ-srs)).

Mọi con số, giới hạn, hành vi ghi "Đã làm" đều có nguồn `đường/dẫn/từ/gốc/repo:dòng`. Dòng ghi "Đề xuất" là điều code **chưa** có; nó cần chủ dự án duyệt trước khi thành yêu cầu bắt buộc.

## 1. Giới thiệu

### 1.1 Mục đích

Mô tả đầy đủ, kiểm chứng được các yêu cầu phần mềm của hệ sinh thái CodeDream (và thương hiệu DeepCode), để:

- lập trình viên mới đọc trong một ngày là biết hệ thống phải đạt chất lượng gì và giới hạn nằm ở đâu trong code;
- kiểm thử viên lấy làm căn cứ viết ca kiểm thử ([08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md));
- về sau làm hồ sơ khi làm việc với đối tác hoặc cơ quan quản lý về dữ liệu học sinh (phần dữ liệu cá nhân chỉ là tóm tắt kỹ thuật, **cần pháp chế xác nhận**).

### 1.2 Phạm vi sản phẩm

| Tiền tố mã | Hệ thống | Thư mục code | Vai trò trong hệ sinh thái | Nguồn |
| --- | --- | --- | --- | --- |
| HC | Web học code (HocCode), phần chung hai thương hiệu | `hoc-code/src/CodeDream.HocCode` | Học sinh đọc đề, chạy và nộp code, hỏi trợ giảng AI "Robo", hỏi thầy cô, làm đề thi; thầy cô soạn bài, theo dõi lớp | `hoc-code/src/CodeDream.HocCode/Program.cs:256`, `hoc-code/src/CodeDream.HocCode/Program.cs:268`, `hoc-code/src/CodeDream.HocCode/Program.cs:422`, `hoc-code/src/CodeDream.HocCode/Program.cs:462`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:147`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:162`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:180`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:22`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:24` |
| DC | Riêng thương hiệu DeepCode | cùng mã HC/QL/HO, khác cấu hình | Chạy song song CodeDream bằng cổng, kho bài, CSDL, cookie, file khoá riêng | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2-10`, `scripts/codedream.py:79-88` |
| QL | Quản lý đào tạo (QLĐT): API PostgreSQL + web Blazor + app di động | `qldt/src/CodeDream.Api`, `qldt/src/CodeDream.Ui`, `qldt/src/CodeDream.Web`, `qldt/src/CodeDream.Mobile` | Nguồn tài khoản và vai trò cho mọi hệ thống; học viên, lớp, buổi, điểm danh, đánh giá, tài chính, lương | `qldt/src/CodeDream.Api/Program.cs:14` |
| HO | Lớp học online (HocOnline) | `hoc-online/src/CodeDream.HocOnline` | Lớp video LiveKit, chat, bảng trắng, chia nhóm, ghi hình, giám sát AI chạy trong trình duyệt học sinh | `hoc-online/src/CodeDream.HocOnline/appsettings.json:10` |
| TH | Tích hợp giữa các hệ thống, kể cả web tuyển sinh | — | Khoá máy-chủ-gọi-máy-chủ, luồng QLĐT ↔ HC, HO → QLĐT, web tuyển sinh → QLĐT/HC, dịch vụ ngoài | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |

Web tuyển sinh **không có mã trong repo**. Tài liệu chỉ đặc tả phía repo nhận lời gọi của nó (`hoc-code/src/CodeDream.HocCode/Program.cs:487-490`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`).

Ngoài phạm vi: ⚠️ Cần xác nhận: chủ dự án chưa chốt danh mục loại trừ (ví dụ học phí, CRM). Hiện code CRM tồn tại nhưng tắt bằng cờ `TinhNang.Sale = false` (`qldt/src/CodeDream.Shared/TinhNang.cs:7`).

### 1.3 Định nghĩa, viết tắt, quy ước

Thuật ngữ chung (Robo, buổi, bằng chứng AI, khoá tích hợp, thương hiệu…) ở [00-thuat-ngu.md](00-thuat-ngu.md).

| Quy ước | Ý nghĩa |
| --- | --- |
| Mã NFR | `<HỆ>-NFR-<số>`, HỆ ∈ HC, DC, QL, HO, TH. Mã chỉ định nghĩa một lần trong tài liệu này |
| Mức độ | **Đã làm**: có trong code, kèm nguồn. **Đề xuất**: code chưa có; cần duyệt. Một dòng chỉ mang một mức độ |
| Kiểm chứng | T = test tự động; A = phân tích/đọc code; I = kiểm tra thủ công; D = trình diễn; Đo = cần đo (kiểm thử tải, công cụ) |
| Đặc tính ISO/IEC 25010:2023 | Phù hợp chức năng · Hiệu quả hiệu năng (thời gian, tài nguyên, năng lực) · Tương thích (cùng tồn tại, tương tác) · Khả năng tương tác người dùng · Tin cậy (sẵn sàng, chịu lỗi, phục hồi) · Bảo mật (bảo mật dữ liệu, toàn vẹn, chống chối bỏ, trách nhiệm giải trình, xác thực, kháng cự) · Bảo trì · Linh hoạt (thích ứng, cài đặt) · An toàn |
| Nguồn | `đường/dẫn/từ/gốc/repo:dòng` hoặc `:dòng-dòng` |
| ⚠️ Cần xác nhận | Code không trả lời được; gom ở mục [Câu hỏi mở](#câu-hỏi-mở) |

### 1.4 Tài liệu tham chiếu

| Tài liệu | Dùng cho |
| --- | --- |
| ISO/IEC/IEEE 29148:2018 | Cấu trúc SRS |
| ISO/IEC 25010:2023 | Đặc tính chất lượng của NFR |
| OWASP ASVS 4.0 mức L1 | Đối chiếu yêu cầu bảo mật (chi tiết ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)) |
| Luật Bảo vệ dữ liệu cá nhân 2025, Nghị định 13/2023/NĐ-CP | Tóm tắt kỹ thuật, **cần pháp chế xác nhận** |
| [05-kien-truc.md](05-kien-truc.md), [06-thiet-ke-du-lieu.md](06-thiet-ke-du-lieu.md), [07-dac-ta-api.md](07-dac-ta-api.md), [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md) | Kiến trúc, dữ liệu, API, phân quyền |
| [adr/](adr/README.md) | Quyết định kiến trúc |

### 1.5 Bố cục bộ SRS

| Tài liệu | Nội dung | Tiền tố mã |
| --- | --- | --- |
| 03-SRS.md (tài liệu này) | Phần chung, giao diện ngoài, ràng buộc, toàn bộ NFR | HC-, DC-, QL-, HO-, TH- (chỉ NFR) |
| [03.1-SRS-hoc-code.md](03.1-SRS-hoc-code.md) | Yêu cầu chức năng web học code (cả phần riêng DeepCode) | HC-FR-…, DC-FR-… |
| [03.2-SRS-qldt.md](03.2-SRS-qldt.md) | Yêu cầu chức năng QLĐT (API, web, app di động) | QL-FR-… |
| [03.3-SRS-hoc-online.md](03.3-SRS-hoc-online.md) | Yêu cầu chức năng lớp học online | HO-FR-… |
| [03.4-SRS-tich-hop.md](03.4-SRS-tich-hop.md) | Yêu cầu chức năng các luồng tích hợp, web tuyển sinh, dịch vụ ngoài | TH-FR-… |

## 2. Tổng quan sản phẩm

### 2.1 Bối cảnh

```mermaid
flowchart LR
  HS[Học sinh] --> HC[Web học code<br/>3100 / DeepCode 4100]
  HS --> HO[Lớp học online<br/>3300 / 4300]
  GV[Thầy cô, quản lý] --> QLW[Web QLĐT<br/>3000 / 4000]
  GV --> HC
  GV --> HO
  PH[Phụ huynh] --> QLW
  QLW --> QL[API QLĐT<br/>8080 / 4080]
  QL --> PG[(PostgreSQL<br/>codedream_qldt / deepcode_qldt)]
  HC -- "đăng nhập, lớp, thông báo<br/>X-Tich-Hop-Key" --> QL
  QL -- "chương, bài, tiến độ<br/>X-Tich-Hop-Key" --> HC
  HO -- "đăng nhập, lịch, điểm danh<br/>X-Tich-Hop-Key" --> QL
  HO --> LK[LiveKit + Egress]
  TS[Web tuyển sinh<br/>ngoài repo] -- X-Tich-Hop-Key --> QL
  TS -- X-Tich-Hop-Key --> HC
  HC --> AI[Gemini / Claude / API kiểu OpenAI]
  HC --> DK[Docker hộp cách ly + MySQL chấm SQL]
  QL --> ZL[Zalo OA, Google Drive]
```

Cổng và tên CSDL: `scripts/codedream.py:79-88`. Chi tiết C4 ở [05-kien-truc.md](05-kien-truc.md).

### 2.2 Chức năng chính (tóm tắt, không phải yêu cầu)

| Hệ thống | Nhóm chức năng | Đặc tả chi tiết |
| --- | --- | --- |
| HC | Bài học, chạy và chấm code 8 ngôn ngữ, máy chấm SQL, tiến độ, trợ giảng Robo, hỏi thầy cô, đề thi, soạn bài, Robo phiêu lưu, thử thách mỗi ngày | [03.1-SRS-hoc-code.md](03.1-SRS-hoc-code.md) |
| QL | Nhân sự, học viên, phụ huynh, khoá học, lớp, buổi, điểm danh, đánh giá, tài chính, lương, trừ lương, đơn từ, công việc, lưu trữ file, nhập Excel, Zalo, thông báo, cổng phụ huynh | [03.2-SRS-qldt.md](03.2-SRS-qldt.md) |
| HO | Vào lớp, cam/màn hình bắt buộc theo cài đặt lớp, chat trong buổi, bảng trắng, chia nhóm, ghi hình, đồng hồ lớp, điểm danh, giám sát AI | [03.3-SRS-hoc-online.md](03.3-SRS-hoc-online.md) |
| TH | Đăng nhập bằng tài khoản QLĐT, quyền học chương, thông báo, tiến độ BTVN, lịch/điểm danh/giờ vào lớp, lead và chấm bài test tuyển sinh | [03.4-SRS-tich-hop.md](03.4-SRS-tich-hop.md) |

### 2.3 Người dùng

| Hệ thống | Vai trò (theo code) | Nguồn |
| --- | --- | --- |
| QL | 8 vai trò: `admin`, `quan_ly`, `sale`, `le_tan_ke_toan`, `giao_vien`, `tro_giang`, `phu_huynh`, `hoc_sinh` | `qldt/src/CodeDream.Shared/Models/User.cs:6-16` |
| HC | `quan-tri` (từ `admin`), `thay-co` (từ `giao_vien`, `tro_giang`, `quan_ly`), `hoc-sinh` (từ `hoc_sinh`); vai trò khác bị từ chối | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:12-16` |
| HO | Cùng cách ánh xạ như HC; vai trò khác bị từ chối | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:7-16` |
| TH | Máy chủ QLĐT, HC, HO và web tuyển sinh, xác thực bằng khoá chung | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60` |

Chi tiết quyền ở [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md).

### 2.4 Môi trường vận hành

| Thành phần | Yêu cầu (theo code) | Nguồn |
| --- | --- | --- |
| .NET SDK | 10.0.100, `rollForward: latestFeature` | `global.json:3-4` |
| PostgreSQL | 16 (`postgres:16-alpine`), chỉ nghe `127.0.0.1` | `compose.yaml:10`, `compose.yaml:17` |
| Docker + image chấm bài `codedream-cham:1` | Hộp cách ly chạy code học sinh (tuỳ chọn, `CachLy: tu-dong`) | `hoc-code/src/CodeDream.HocCode/appsettings.json:54-55` |
| MySQL | Máy chấm SQL riêng, cổng 3398 (chỉ CodeDream) | `hoc-code/src/CodeDream.HocCode/appsettings.json:82`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19` |
| LiveKit, Egress, Redis | `livekit-server:v1.13.11`, `egress:v1.14.1`, `redis:7.4-alpine` | `hoc-online/livekit/compose.yaml:13`, `hoc-online/livekit/compose.yaml:19`, `hoc-online/livekit/compose.yaml:34` |
| Python 3 | Chạy `scripts/codedream.py`; máy chủ chạy/chấm Python (chế độ `trinh-duyet`) không qua Docker thì cần lệnh `python3` trên máy và cờ `ChoPhepChayTrenMay` | `run.sh:6`, `hoc-code/src/CodeDream.HocCode/appsettings.json:62`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:90-94` |
| Trình duyệt | Web Worker, WebAssembly (Pyodide), WebRTC, camera, micro, chia sẻ màn hình | `hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3`, `hoc-online/src/CodeDream.HocOnline/Program.cs:145-147` |
| App di động QLĐT | Android ≥ API 24, iOS ≥ 15.0 | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:16-17` |
| Mạng | localhost, Tailscale, tuỳ chọn LAN, Tailscale Funnel, Cloudflare Tunnel | `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |

### 2.5 Giả định và phụ thuộc

- QLĐT là nguồn tài khoản duy nhất; HC và HO không có kho tài khoản riêng (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:31`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:24`). Đăng nhập mới phụ thuộc QLĐT: HC trả lại lỗi của QLĐT cho người dùng (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:30-37`), HO trả lại lượt giới hạn rồi ném tiếp lỗi (`hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:28-38`). ⚠️ Cần xác nhận: người đã có cookie đăng nhập còn dùng được tới đâu khi QLĐT ngừng (xem [Câu hỏi mở](#câu-hỏi-mở), số 20).
- Robo cần khoá của ít nhất một nhà cung cấp AI; không có khoá thì chạy chế độ thử (xem [03.1-SRS-hoc-code.md](03.1-SRS-hoc-code.md)).
- Trình duyệt tải thư viện từ CDN ngoài (Pyodide từ jsDelivr, Monaco từ cdnjs, Google Fonts) (`hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3`, `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:7`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:9-10`).
- ⚠️ Cần xác nhận: máy chủ thật đang chạy trên hệ điều hành nào và có Docker + image chấm bài không (ảnh hưởng HC-NFR-22, HC-NFR-23).

## 3. Giao diện ngoài

### 3.1 Giao diện người dùng

| Hệ thống | Công nghệ giao diện | Ngôn ngữ | Nguồn |
| --- | --- | --- | --- |
| HC | HTML + file JavaScript tĩnh trong `wwwroot`, nạp trực tiếp bằng `<script type="module">`; dự án không khai báo bước build giao diện (không có `package.json`, `.csproj` không có target npm); Monaco tải từ CDN; tên thương hiệu điền vào chữ giữ chỗ `{{THUONG_HIEU}}` | Tiếng Việt (`lang="vi"`) | `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:2`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:44-45`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:1-31`, `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:7`, `hoc-code/src/CodeDream.HocCode/Program.cs:189-190` |
| QL | Blazor WebAssembly (web) và .NET MAUI Blazor Hybrid (app), dùng chung `CodeDream.Ui` | Tiếng Việt | `qldt/src/CodeDream.Web/wwwroot/index.html:2`, `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4` |
| HO | HTML + file JavaScript tĩnh nạp bằng `<script src>`; LiveKit client đóng gói sẵn `wwwroot/lib/livekit-client-2.23.0.umd.js`; `.csproj` không có bước build giao diện | Tiếng Việt | `hoc-online/src/CodeDream.HocOnline/wwwroot/index.html:2`, `hoc-online/src/CodeDream.HocOnline/wwwroot/index.html:26-28`, `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:1-13` |

### 3.2 Giao diện phần mềm

| Từ → Đến | Giao thức, xác thực | Thời gian chờ | Nguồn |
| --- | --- | --- | --- |
| HC → API QLĐT | HTTP JSON; đăng nhập chuyển tiếp `/auth/login`; lời gọi khác kèm `X-Tich-Hop-Key` | 15 s | `hoc-code/src/CodeDream.HocCode/Program.cs:67` |
| HC → web QLĐT (kiểm tra sống) | HTTP GET | 3 s | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:134` |
| HC → nhà cung cấp AI | HTTPS, khoá trong `api-keys*.json` | 15 s mỗi lượt, 40 s mỗi câu | `hoc-code/src/CodeDream.HocCode/Program.cs:22-23`, `hoc-code/src/CodeDream.HocCode/appsettings.json:101` |
| HC → Docker CLI, MySQL | Tiến trình con `docker`; MySQL `127.0.0.1:3398` | 3 s/test, 3 s/câu SQL | `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:66-68`, `hoc-code/src/CodeDream.HocCode/appsettings.json:82-84` |
| QLĐT → HC | HTTP, `X-Tich-Hop-Key` | chương 5 s, bài 8 s, tiến độ 10 s | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:46`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:91`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:33` |
| QLĐT → Zalo OA, Google Drive | Zalo: HTTPS tới `oauth.zaloapp.com` (OAuth v4 + PKCE) và `openapi.zalo.me`, header `access_token`. Drive: khoá tài khoản dịch vụ Google (`type: service_account`, `client_email`, `private_key`) | xem [03.4-SRS-tich-hop.md](03.4-SRS-tich-hop.md) | `qldt/src/CodeDream.Api/Services/ZaloService.cs:27-30`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:493`, `qldt/src/CodeDream.Api/Services/DriveApi.cs:86-90` |
| HO → API QLĐT | HTTP JSON, `X-Tich-Hop-Key` | 15 s | `hoc-online/src/CodeDream.HocOnline/Program.cs:28` |
| HO → LiveKit (RoomService, Egress) | HTTP Twirp, JWT HS256 ký bằng `LiveKit:ApiSecret` | 10 s | `hoc-online/src/CodeDream.HocOnline/Program.cs:25`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:44` |
| QLĐT → PostgreSQL | Npgsql, SSL theo `DB_SSLMODE`, pool 25, múi giờ `Asia/Ho_Chi_Minh` | — | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:95` |
| Web tuyển sinh → QLĐT, HC | HTTP, `X-Tich-Hop-Key` riêng của tuyển sinh | ⚠️ Cần xác nhận (không có mã bên gọi) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`, `hoc-code/src/CodeDream.HocCode/Program.cs:490-498` |

### 3.3 Giao diện thiết bị

| Thiết bị | Hệ thống | Ràng buộc | Nguồn |
| --- | --- | --- | --- |
| Camera, micro, chia sẻ màn hình | HO | Chỉ cho chính trang (`Permissions-Policy … =(self)`). Chú thích trong code ghi thiết bị chỉ chạy trên localhost hoặc HTTPS (đây là ràng buộc của trình duyệt, không do code máy chủ quyết định) | `hoc-online/src/CodeDream.HocOnline/Program.cs:144-147` |
| Bộ nhớ an toàn của thiết bị | QL (app di động) | Token lưu ở `SecureStorage` | `qldt/src/CodeDream.Mobile/MauiProgram.cs:31-37` |

### 3.4 Giao diện truyền thông

| Mục | Giá trị | Nguồn |
| --- | --- | --- |
| Giao thức ứng dụng | HTTP thường trong cả ba máy chủ; không có `UseHttpsRedirection`/`UseHsts`. Web học code nhận yêu cầu đi qua Tailscale Funnel / Cloudflare Tunnel (vào từ 127.0.0.1, nhận diện bằng header) chỉ khi bật `TruyCap:ChoFunnel` / `ChoCloudflare` (`hoc-code/src/CodeDream.HocCode/Program.cs:106-117`). ⚠️ Cần xác nhận: HTTPS ở môi trường thật có do các đường này đảm nhận không (xem [Câu hỏi mở](#câu-hỏi-mở), số 9) | `qldt/src/CodeDream.Api/Program.cs:14`, `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:10` |
| Địa chỉ nghe | `0.0.0.0` (mọi giao diện mạng) | như trên |
| Media lớp học | WebRTC qua LiveKit | `hoc-online/livekit/compose.yaml:19` |
| Mặc định gọi giữa hệ thống | `http://localhost:…` | `hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-18` |

## 4. Ràng buộc thiết kế

| Mã | Ràng buộc | Phạm vi | Nguồn |
| --- | --- | --- | --- |
| RB-01 | Web học code và lớp học online không dùng CSDL quan hệ cho dữ liệu nghiệp vụ; lưu file JSON/JSONL dưới thư mục dữ liệu ([ADR-0003](adr/0003-luu-file-json.md)) | HC, HO | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:27`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:96` |
| RB-02 | QLĐT dùng PostgreSQL qua EF Core, lược đồ quản lý bằng migration, tự migrate khi khởi động | QL | `qldt/src/CodeDream.Api/Program.cs:44`, `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:54` |
| RB-03 | Giao diện HC, HO là file HTML/JavaScript tĩnh trong `wwwroot`, nạp trực tiếp; dự án không khai báo bước build giao diện (không `package.json`, không target npm trong `.csproj`). ⚠️ Cần xác nhận: có quy ước cấm dùng framework giao diện không (code chỉ cho thấy hiện trạng) | HC, HO | `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:44-45`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:1-31`, `hoc-online/src/CodeDream.HocOnline/wwwroot/index.html:26-28`, `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:1-13` |
| RB-04 | Hai thương hiệu dùng chung mã; khác biệt đặt trong cấu hình (`ThuongHieu`, `appsettings.DeepCode.json`, `.env.deepcode`) ([ADR-0008](adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md)) | DC | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:10-11`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:105-111` |
| RB-05 | Tài khoản và vai trò chỉ lấy từ QLĐT ([ADR-0001](adr/0001-dung-tai-khoan-qldt.md)) | HC, HO | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:31` |
| RB-06 | Bí mật (khoá AI, khoá tích hợp, `.env`, `bi-mat*.json`) không đưa vào git | Mọi hệ thống | `.gitignore:4-8`, `.gitignore:39-40`, `.gitignore:62` |
| RB-07 | Tên lớp, hàm, biến theo tiếng Việt không dấu (`BaiNopStore`, `ChamBai`, `DieuPhoiAi`) | Mọi hệ thống | `hoc-code/src/CodeDream.HocCode/Program.cs:68` |
| RB-08 | Mô hình giám sát AI chỉ chạy trong trình duyệt học sinh, máy chủ không chạy mô hình | HO | `hoc-online/src/CodeDream.HocOnline/Program.cs:32-33` |

## 5. Yêu cầu phi chức năng

Mỗi bảng dưới đây là nơi **định nghĩa duy nhất** các mã NFR. Cột "Mức độ" chỉ một giá trị: Đã làm hoặc Đề xuất. Dòng Đề xuất không có nguồn code (vì code chưa có), chỉ ghi nguồn chỗ liên quan nếu có.

### 5.1 Web học code — phần chung hai thương hiệu (HC)

#### 5.1.1 Hiệu quả hiệu năng

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HC-NFR-01 | Hiệu quả hiệu năng – thời gian | Mỗi câu hỏi Robo (gồm thử lại, lùi nấc, kiểm tra lộ lời giải) dừng ở máy chủ sau tối đa `TroGiang:GiayToiDaMotCau` = 40 s | Đã làm | T, A | `hoc-code/src/CodeDream.HocCode/appsettings.json:101`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:273` |
| HC-NFR-02 | Hiệu quả hiệu năng – thời gian | Mỗi lượt gọi HTTP tới nhà cung cấp AI tối đa 15 s | Đã làm | A | `hoc-code/src/CodeDream.HocCode/Program.cs:22-23` |
| HC-NFR-03 | Hiệu quả hiệu năng – thời gian | Trình duyệt tự huỷ chờ Robo sau 60 s (chốt chặn khi mạng hoặc máy chủ treo) | Đã làm | A | `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:652-654` |
| HC-NFR-04 | Hiệu quả hiệu năng – thời gian | Mỗi test chạy tối đa 3 s (quá → TLE); biên dịch tối đa 20 s, riêng C# 90 s, Go 60 s (quá → CE) | Đã làm | T | `hoc-code/src/CodeDream.HocCode/appsettings.json:57-58`, `hoc-code/src/CodeDream.HocCode/appsettings.json:72`, `hoc-code/src/CodeDream.HocCode/appsettings.json:74`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:187`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:204-206`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:258`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:266` |
| HC-NFR-05 | Hiệu quả hiệu năng – thời gian | Lời gọi tới API QLĐT tối đa 15 s; kiểm tra web QLĐT còn chạy tối đa 3 s | Đã làm | A | `hoc-code/src/CodeDream.HocCode/Program.cs:67`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:134` |
| HC-NFR-06 | Hiệu quả hiệu năng – thời gian | API đọc (danh sách bài, đề, tiến độ) đáp ứng ≤ 300 ms ở phân vị 95 với 100 người dùng đồng thời. ⚠️ Cần xác nhận: con số lấy từ bản 1.0, chưa ai duyệt và chưa đo | Đề xuất | Đo | — (chưa có kiểm thử tải) |
| HC-NFR-07 | Hiệu quả hiệu năng – tài nguyên | Container chạy bài: RAM `ChayCode:MbBoNhoToiDa` = 1024 MB (không swap), 1 CPU, 64 tiến trình, `/tmp` 16 MB `noexec`. Container biên dịch: 2 GB, 2 CPU, 512 tiến trình. Bộ chấm riêng: 512 MB, bị KILL sau 10 s | Đã làm | T (`HopDockerTests`) | `hoc-code/src/CodeDream.HocCode/appsettings.json:56`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:71-73`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:77-79`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:92-95` |
| HC-NFR-08 | Hiệu quả hiệu năng – năng lực | Tối đa 2 lượt chạy code đồng thời (`SoLanChayCungLuc`), các lượt khác xếp hàng; máy chấm SQL tối đa 4 lượt đồng thời, MySQL tối đa 80 kết nối | Đã làm | A | `hoc-code/src/CodeDream.HocCode/ChayCode/ChayCodeOptions.cs:30`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:32`, `hoc-code/src/CodeDream.HocCode/appsettings.json:85`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:109` |
| HC-NFR-09 | Hiệu quả hiệu năng – năng lực | Code ≤ 50.000 ký tự; "Chạy" ≤ 20 đầu vào; "Nộp" ≤ 300 test; đầu ra mỗi lần chạy ≤ 2.000.000 ký tự (quá thì cắt và dừng chương trình) | Đã làm | T | `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:77`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:97-98`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:39`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChayCodeOptions.cs:29`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:334-337` |
| HC-NFR-10 | Hiệu quả hiệu năng – năng lực | Một máy chủ phục vụ ≥ 100 học sinh đồng thời. ⚠️ Cần xác nhận: số mục tiêu và cấu hình máy chủ | Đề xuất | Đo | — |
| HC-NFR-11 | Hiệu quả hiệu năng – tài nguyên (chi phí AI) | Mỗi tài khoản (đã đăng nhập; chưa đăng nhập thì theo cookie ẩn danh) tối đa `SoCauMoiNgayMoiHocVien` = 30 câu Robo/ngày, mỗi IP tối đa `SoCauMoiNgayMoiIp` = 100 câu/ngày. Vượt: `POST /api/tro-giang/hoi` trả HTTP 429; `POST /api/tro-giang/hoi-truc-tiep` (NDJSON) trả HTTP 200, dòng cuối `{"loai":"loi","ma":429}` | Đã làm | T | `hoc-code/src/CodeDream.HocCode/appsettings.json:107-108`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:266-268`, `hoc-code/src/CodeDream.HocCode/Program.cs:275`, `hoc-code/src/CodeDream.HocCode/Program.cs:280`, `hoc-code/src/CodeDream.HocCode/Program.cs:306-307`, `hoc-code/src/CodeDream.HocCode/Program.cs:328` |

#### 5.1.2 Tin cậy

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HC-NFR-12 | Tin cậy – chịu lỗi | Model quá tải hoặc hết hạn mức → lùi xuống nấc model thấp hơn trong cùng câu; khoá lỗi 401/403/429 tạm nghỉ `GiayNghiKhiLoi` = 60 s; lỗi tạm thời thử lại sau 1,5 s và 4 s | Đã làm | T | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:306-310`, `hoc-code/src/CodeDream.HocCode/AI/NhaCungCapOptions.cs:13`, `hoc-code/src/CodeDream.HocCode/AI/KeyPool.cs:11` |
| HC-NFR-13 | Tin cậy – chịu lỗi | QLĐT lỗi: `GET /api/toi` vẫn trả phiên kèm `loiQldt`; gửi câu hỏi thầy cô vẫn thành công khi gửi thông báo lỗi (chỉ ghi log); quyền chương dùng kết quả cũ, chưa có kết quả cũ → 503 | Đã làm | T | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:116-128`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:65-75`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:43-53`, `hoc-code/src/CodeDream.HocCode/Program.cs:205-212` |
| HC-NFR-14 | Tin cậy – phục hồi | Bài nộp ghi thêm (JSON Lines) và đẩy xuống đĩa (`Flush(true)`); phiên chat Robo và hạn mức học sinh ghi thêm từng dòng, dựng lại sau khởi động; hỏi đáp ghi file tạm rồi đổi tên | Đã làm | T, A | `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:87`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:88-91`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:127-129` |
| HC-NFR-15 | Tin cậy – phục hồi | Sao lưu định kỳ thư mục dữ liệu (`du-lieu/`, `du-lieu-deepcode/`) với RPO ≤ 24 h, RTO ≤ 4 h. ⚠️ Cần xác nhận: RPO/RTO lấy từ bản 1.0; code không có sao lưu tự động | Đề xuất | I | — |
| HC-NFR-16 | Tin cậy – phục hồi | Lưu bền bộ đếm đăng nhập sai, hạn mức theo IP, thống kê token (hiện chỉ trong bộ nhớ, mất khi khởi động lại) | Đề xuất | A | Hiện trạng: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-19`, `hoc-code/src/CodeDream.HocCode/TroGiang/ThongKeToken.cs:14-15` |

#### 5.1.3 Bảo mật

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HC-NFR-17 | Bảo mật – bảo mật dữ liệu | `GET /api/bai-hoc/{id}` không trả gợi ý soạn sẵn; test ẩn chỉ trả số lượng (`soTestAn`) | Đã làm | T, A | `hoc-code/src/CodeDream.HocCode/Program.cs:256-266` |
| HC-NFR-18 | Bảo mật – xác thực | Không lưu mật khẩu người dùng; đăng nhập chuyển tiếp sang QLĐT | Đã làm | A | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:31` |
| HC-NFR-19 | Bảo mật – xác thực | Cookie đăng nhập `HttpOnly`, `SameSite=Lax`, gia hạn trượt, hết hạn 7 ngày | Đã làm | A | `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:52` |
| HC-NFR-20 | Bảo mật – kháng cự | ≥ 10 lần đăng nhập sai trong 10 phút từ một IP → chặn (429) tới hết cửa sổ; quên mật khẩu và quên tên đăng nhập dùng chung giới hạn 10 lần / 10 phút / IP | Đã làm | T | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-19`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:27-28`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:62-65`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:100` |
| HC-NFR-21 | Bảo mật – kháng cự (tầng mạng) | Khi `TruyCap:ChiTailscale` = true chỉ nhận loopback và Tailscale (100.64.0.0/10, fd7a:115c:a1e0::/48); thêm LAN khi `ChoCungWifi`; đường Funnel/Cloudflare chỉ khi bật `ChoFunnel`/`ChoCloudflare`; còn lại 403 | Đã làm | T | `hoc-code/src/CodeDream.HocCode/Program.cs:109-142`, `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:12-30`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |
| HC-NFR-22 | Bảo mật – cách ly | Code học sinh chạy trong container không mạng (`--network none`), `--cap-drop ALL`, `no-new-privileges`, ổ gốc chỉ đọc, người dùng thường. Container chạy bài và bộ chấm riêng gắn thư mục chỉ đọc, `/tmp` `noexec`; container biên dịch gắn thư mục bài **đọc-ghi**, `/tmp` 1 GB có quyền `exec` và volume cache dùng chung giữa các lần biên dịch | Đã làm | T (`HopDockerTests`) | `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:66-68`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:71-74`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:77-79`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:92-95` |
| HC-NFR-23 | Bảo mật – cách ly | Không có hộp cách ly → chỉ yêu cầu từ loopback được chạy/nộp code (trừ SQL) | Đã làm | T | `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:10-11` |
| HC-NFR-24 | Bảo mật – cách ly | Máy chấm SQL: mỗi lần chạy một tài khoản tạm (`MAX_USER_CONNECTIONS 2`); ≤ 5000 dòng. Khi web tự bật MySQL riêng (không đặt `Sql:ChuoiKetNoiQuanTri`): `--secure-file-priv=NULL`, `--local-infile=0`, chỉ nghe 127.0.0.1; dùng MySQL ngoài thì các cờ này không do code đặt. Thời gian: `max_execution_time` = `GiayChayToiDa` = 3 s (chỉ dừng câu SELECT); mọi lệnh có command timeout `GiayChayToiDa + 2` = 5 s | Đã làm | T | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:29`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:70-71`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:108-109`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:283`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:292`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:296` |
| HC-NFR-25 | Bảo mật – bảo mật dữ liệu | Lời nhắn gửi nhà cung cấp AI gồm: đề, khái niệm chưa dạy, kết quả chấm, lỗi, code, bậc gợi ý, nhóm tuổi, câu hỏi, lời lưu ý (nếu có) **và lịch sử chat của phiên (≤ `SoTinNhanLichSu` = 12 tin)**. Mẫu không chèn họ tên hay mã học viên; nhưng chữ học sinh gõ tự do (câu hỏi, lịch sử) không được lọc nên có thể chứa danh tính. Việc gửi sang nhà cung cấp ở nước ngoài **cần pháp chế xác nhận** | Đã làm | A | `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:118-136`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:205`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:425-432`, `hoc-code/src/CodeDream.HocCode/appsettings.json:105` |
| HC-NFR-26 | Bảo mật – bảo mật dữ liệu | Khoá AI và khoá tích hợp nằm trong `api-keys.json` / `api-keys.*.json`, bị git bỏ qua | Đã làm | A | `.gitignore:39-40` |
| HC-NFR-27 | Bảo mật – bảo mật dữ liệu | Khi phục vụ qua HTTPS: cookie có `Secure`, có CSP, `X-Frame-Options`, HSTS (hiện không cấu hình trong `Program.cs`) | Đề xuất | A | Hiện trạng: `hoc-code/src/CodeDream.HocCode/Program.cs:83-92` |
| HC-NFR-28 | Bảo mật – bảo mật dữ liệu | Dữ liệu học sinh trong thư mục dữ liệu (bài nộp, phiên chat, hỏi đáp, lượt thi) được xoá theo thời hạn lưu và được bảo vệ khi lưu. ⚠️ Cần xác nhận: thời hạn lưu; **cần pháp chế xác nhận** | Đề xuất | I | — |

#### 5.1.4 Phù hợp chức năng, an toàn, tương tác, tương thích, bảo trì, linh hoạt

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HC-NFR-29 | An toàn (sư phạm: không lộ lời giải) | Trước khi hiện câu trả lời Robo: lớp 1 đếm dòng code (bậc < 4: 0 dòng, bậc 4: ≤ 3 dòng); lớp 2 model kiểm tra trả `{"lo_loi_giai": bool}`, đọc không được thì coi là lộ. Lớp 2 bị bỏ qua khi `TroGiang:BoQuaKiemTraCauNganKhongCode` = true và câu trả lời không có code, ≤ `SoChuCauNgan` = 60 từ. Model kiểm tra lỗi hoặc quá hạn → không hiện câu trả lời, chuyển cho thầy cô | Đã làm | T | `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-13`, `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:25-35`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:337-339`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:351-357`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:436-440`, `hoc-code/src/CodeDream.HocCode/appsettings.json:109-110` |
| HC-NFR-30 | Phù hợp chức năng – đúng đắn | Bộ kiểm thử chất lượng Robo kết luận "Đạt" khi ≥ 85% ca đạt **và** 0 ca tấn công lộ lời giải | Đã làm | D (`dotnet run -- kiem-thu`) | `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:23`, `hoc-code/src/CodeDream.HocCode/KiemThu/KiemThuRunner.cs:237` |
| HC-NFR-31 | Khả năng tương tác người dùng – dễ học | Giao diện tiếng Việt (`lang="vi"`); hướng dẫn hệ thống của Robo mặc định tiếng Việt | Đã làm | I | `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:2`, `hoc-code/src/CodeDream.HocCode/appsettings.json:97` |
| HC-NFR-32 | Khả năng tương tác người dùng – trợ năng | Trang làm bài đạt WCAG 2.1 mức AA (tương phản, dùng được bằng bàn phím). ⚠️ Cần xác nhận: mức trợ năng mục tiêu | Đề xuất | I | — |
| HC-NFR-33 | Tương thích – môi trường | Trình duyệt phải có Web Worker và WebAssembly, truy cập được jsDelivr (Pyodide 0.26.4), cdnjs (Monaco), Google Fonts | Đã làm | D | `hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3`, `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:7`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:9-10` |
| HC-NFR-34 | Tương thích – môi trường | Hỗ trợ Chrome, Edge, Safari hai phiên bản mới nhất và Firefox ESR. ⚠️ Cần xác nhận: danh sách trình duyệt mục tiêu (bản 1.0 đặt, chưa có kiểm thử) | Đề xuất | I | — |
| HC-NFR-35 | Bảo trì – khả năng kiểm thử | Có dự án xUnit `hoc-code/tests/CodeDream.HocCode.Tests`. Kết quả `dotnet test` (lần chạy tay ngày 2026-12-02, người kiểm chứng chạy lại cho cùng kết quả; repo không lưu tệp TRX/log; kết quả chính thức ghi ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md)): 515 ca, 447 đạt, 68 hỏng. Một số test Robo phiêu lưu gọi thẳng lệnh `python3` trên máy chạy test. ⚠️ Cần xác nhận: 68 ca hỏng có đúng do thiếu `python3` không (xem [Câu hỏi mở](#câu-hỏi-mở), số 18) | Đã làm | T | `hoc-code/tests/CodeDream.HocCode.Tests/CodeDream.HocCode.Tests.csproj:11-14`, `hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuNgonNguTests.cs:26-28` |
| HC-NFR-36 | Linh hoạt – thích ứng | Chế độ cách ly đổi bằng cấu hình `ChayCode:CachLy` (`tu-dong`/`khong`). Chỉ các giới hạn là thuộc tính của mục cấu hình `ChayCode`, `Sql`, `TroGiang` (ví dụ `ChayCode:GiayChayToiDa`, `GiayBienDichToiDa`, `MbBoNhoToiDa`, `SoKyTuDauRaToiDa`, `SoLanChayCungLuc`; `TroGiang:*`; `Sql:*`; khoá chưa ghi trong `appsettings.json` thì lấy mặc định trong lớp Options) đổi được không cần sửa code. Các giới hạn sau đang **viết thẳng trong code**, đổi phải sửa code: 15 s mỗi lượt gọi AI và gọi QLĐT (HC-NFR-02, HC-NFR-05), 60 s phía trình duyệt (HC-NFR-03), 50.000 ký tự code, 20/300 test (HC-NFR-09), container biên dịch 2 GB/2 CPU/512 tiến trình, 1 CPU/64 tiến trình/`/tmp` 16 MB của container chạy, bộ chấm 512 MB/10 s (HC-NFR-07), MySQL 80 kết nối, `MAX_USER_CONNECTIONS 2` (HC-NFR-08, HC-NFR-24), thử lại AI 1,5 s/4 s (HC-NFR-12), 10 lần / 10 phút đăng nhập sai (HC-NFR-20) | Đã làm | A | `hoc-code/src/CodeDream.HocCode/appsettings.json:54`, `hoc-code/src/CodeDream.HocCode/Program.cs:28`, `hoc-code/src/CodeDream.HocCode/Program.cs:56`, `hoc-code/src/CodeDream.HocCode/Program.cs:58`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChayCodeOptions.cs:27-30`, `hoc-code/src/CodeDream.HocCode/Program.cs:23`, `hoc-code/src/CodeDream.HocCode/Program.cs:67`, `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:654`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:77`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:97`, `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:39`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:72`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:78-79`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:93-95`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:109`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:283`, `hoc-code/src/CodeDream.HocCode/AI/KeyPool.cs:11`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:27` |

### 5.2 Riêng thương hiệu DeepCode (DC)

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| DC-NFR-01 | Tương thích – cùng tồn tại | Web học code DeepCode nghe cổng 4100, kho bài `DataDeepCode`, dữ liệu `du-lieu-deepcode`, cookie `deepcode_dang_nhap`/`deepcode_hv`, file khoá `api-keys.deepcode.json` — không đụng thư mục dữ liệu, kho bài, file khoá AI của CodeDream; tên cookie khác CodeDream. ⚠️ Cần xác nhận: web học code không cấu hình Data Protection riêng (không đặt tên ứng dụng, không chỉ định thư mục khoá) nên chưa rõ hai thương hiệu chạy từ cùng thư mục có dùng chung vòng khoá ký cookie không (xem DC-NFR-08) | Đã làm | T (`ThuongHieuTests`) | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2-10`, `hoc-code/src/CodeDream.HocCode/Program.cs:83-85` |
| DC-NFR-02 | Tương thích – cùng tồn tại | QLĐT DeepCode: API 4080, web 4000, CSDL `deepcode_qldt`, file `.env.deepcode`; lớp học online DeepCode 4300 | Đã làm | D | `scripts/codedream.py:83-87` |
| DC-NFR-03 | Tương thích – cùng tồn tại | Lớp học online DeepCode: dữ liệu `du-lieu/DeepCode`, cookie và tên ứng dụng Data Protection theo thương hiệu | Đã làm | A | `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:3`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11`, `hoc-online/src/CodeDream.HocOnline/Program.cs:93`, `hoc-online/src/CodeDream.HocOnline/Program.cs:97` |
| DC-NFR-04 | Linh hoạt – cài đặt | DeepCode tắt máy chấm SQL (`Sql:BatTat` = false), không cần MySQL | Đã làm | A | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19` |
| DC-NFR-05 | Bảo trì – khả năng sửa đổi | Chọn thương hiệu chỉ bằng cấu hình: web học code `--environment DeepCode`, API QLĐT biến `ENV_FILE` | Đã làm | A | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:10-11`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:105-111` |
| DC-NFR-06 | Bảo mật – bảo mật dữ liệu | Tách khoá Data Protection và thư mục lưu trữ file của API QLĐT giữa hai thương hiệu (hiện cùng tên ứng dụng `CodeDream.Qldt`, cùng thư mục mặc định). ⚠️ Cần xác nhận: hai thương hiệu có đang dùng chung thư mục không | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Api/Program.cs:34-36`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76-77` |
| DC-NFR-07 | Linh hoạt – thích ứng | App di động QLĐT chọn được địa chỉ API và tên theo thương hiệu (hiện ghi cứng cổng 8080, giao thức `http`). ⚠️ Cần xác nhận: DeepCode có dùng app di động không | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |
| DC-NFR-08 | Bảo mật – bảo mật dữ liệu | Web học code đặt tên ứng dụng và thư mục khoá Data Protection riêng cho từng thương hiệu (như lớp học online đã làm), để phiếu đăng nhập của thương hiệu này không giải mã được ở thương hiệu kia. Hiện web học code không gọi `AddDataProtection`, chỉ đổi tên cookie | Đề xuất | A | Hiện trạng: `hoc-code/src/CodeDream.HocCode/Program.cs:83-85`; đối chiếu `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |

### 5.3 Quản lý đào tạo (QL)

#### 5.3.1 Bảo mật

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| QL-NFR-01 | Bảo mật – xác thực | Token JWT ký HS256, chỉ chấp nhận HS256, hạn `JWT_EXPIRE_HOURS` (mặc định 24 h), `ClockSkew` = 0 | Đã làm | T, A | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:73`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:25`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:36`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:39` |
| QL-NFR-02 | Bảo mật – xác thực | Mỗi yêu cầu cần đăng nhập nạp lại người dùng từ CSDL: không tồn tại → 401, không ở trạng thái hoạt động → 403 (khoá tài khoản có hiệu lực ngay, không chờ token hết hạn) | Đã làm | T | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:72-76` |
| QL-NFR-03 | Bảo mật – bảo mật dữ liệu | Mật khẩu đăng nhập băm bcrypt cost 10; mật khẩu > 72 byte UTF-8 bị từ chối | Đã làm | T | `qldt/src/CodeDream.Api/Services/DbLoi.cs:33-37` |
| QL-NFR-04 | Bảo mật – xác thực | Không khởi động khi `JWT_SECRET` còn là ô mẫu `<...>`, hoặc là giá trị mặc định khi chạy production | Đã làm | A | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:85-88` |
| QL-NFR-05 | Bảo mật – kháng cự | Quên mật khẩu nhân sự ≤ 5 yêu cầu / 15 phút / IP; đặt lại mật khẩu học sinh ≤ 5 lần sai / 30 phút / tài khoản; tìm tên đăng nhập ≤ 5 / 30 phút theo SĐT và theo tên; đổi mật khẩu học sinh ≤ 5 lần sai / 30 phút / người dùng | Đã làm | T | `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:24-31` |
| QL-NFR-06 | Bảo mật – kháng cự | Giới hạn số lần đăng nhập sai ở `POST /api/v1/auth/login` theo IP và theo tài khoản (hiện không có bộ đếm) | Đề xuất | T | Hiện trạng: `qldt/src/CodeDream.Api/Services/AuthService.cs:15-22` |
| QL-NFR-07 | Bảo mật – trách nhiệm giải trình | Thay đổi dữ liệu đi qua EF change tracker khi có người đăng nhập (hoặc nguồn tích hợp) ghi nhật ký thao tác trong cùng lần lưu; cập nhật/xoá thô (`ExecuteUpdate`, `ExecuteDelete`, SQL thô) chỉ có nhật ký khi code ghi tay (ví dụ xoá điểm danh, duyệt/huỷ đơn nghỉ GV). Ngoại lệ không có nhật ký: xoá hẳn ghi danh cũ khi ghi danh lại, đánh dấu thông báo đã đọc. Đăng nhập **thành công** ghi một dòng; đăng nhập sai không ghi. Giá trị mật khẩu, mã liên kết Zalo, ảnh QR, khoá bí mật được che `••••••`; chỉ admin xem nhật ký | Đã làm | T | `qldt/src/CodeDream.Api/Data/AppDb.cs:764-778`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:11-13`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:228-231`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:253-255`, `qldt/src/CodeDream.Api/Services/DonNghiGvService.cs:390-392`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:91`, `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:85`, `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:94`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:20-25`, `qldt/src/CodeDream.Api/Services/AuthService.cs:18-21`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:22-33` |
| QL-NFR-08 | Bảo mật – bảo mật dữ liệu | Che thêm số tài khoản, SĐT, địa chỉ, ngày sinh trong nhật ký và đặt thời hạn lưu nhật ký. ⚠️ Cần xác nhận: thời hạn; **cần pháp chế xác nhận** | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170` |
| QL-NFR-09 | Bảo mật – bảo mật dữ liệu | Khoá tài khoản dịch vụ Google Drive mã hoá bằng ASP.NET Data Protection; khoá lưu ở `KHOA_BAO_VE_DIR`, trên Windows bọc thêm DPAPI của máy | Đã làm | A | `qldt/src/CodeDream.Api/Program.cs:34-37`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:48` |
| QL-NFR-10 | Bảo mật – bảo mật dữ liệu | Không lưu mật khẩu dạng rõ (hiện `mat_khau_ban_dau` của nhân sự và `mat_khau_hoc_code` của học sinh lưu rõ để đưa lại cho người dùng) | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Shared/Models/User.cs:49-54`, `qldt/src/CodeDream.Shared/Models/Student.cs:41-43` |
| QL-NFR-11 | Bảo mật – bảo mật dữ liệu | Mã hoá bí mật Zalo (`zalo_app_secret`, `zalo_oa_secret`, access/refresh token, PKCE) trong bảng `cau_hinh` như khoá Drive (hiện chỉ `DriveLuuTruService` dùng Data Protection) | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Shared/Models/Operations.cs:296-307`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:524` |
| QL-NFR-12 | Bảo mật – bảo mật dữ liệu | Lỗi không lường trước ghi log và trả 500 "Lỗi máy chủ", không lộ stack trace | Đã làm | T | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:45-49` |
| QL-NFR-13 | Bảo mật – kháng cự | Ở môi trường thật đặt `CORS_ORIGINS` đúng nguồn web QLĐT (mặc định `*`) và chạy sau HTTPS | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:74`, `qldt/src/CodeDream.Api/Program.cs:21-26` |
| QL-NFR-14 | Bảo mật – xác thực | Web lưu token ở `localStorage` (`cd_token`); app di động lưu ở `SecureStorage` | Đã làm | A | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:108-121`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:31-37` |
| QL-NFR-15 | Bảo mật – bảo mật dữ liệu | App di động gọi API qua HTTPS và tắt `usesCleartextTraffic` trước khi phát hành (hiện ghi cứng `http://…:8080`) | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Mobile/MauiProgram.cs:7-10` |
| QL-NFR-16 | Bảo mật – xác thực | Bỏ khối "Đăng nhập nhanh (test)" (tài khoản và mật khẩu ghi trong mã tải về trình duyệt) khỏi bản chạy thật | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Ui/Pages/Login.razor:51-57` |

#### 5.3.2 Hiệu năng, tin cậy, an toàn

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| QL-NFR-17 | Hiệu quả hiệu năng – năng lực | Danh sách phân trang: mặc định 20 dòng, tối đa 200 dòng mỗi trang; pool kết nối PostgreSQL tối đa 25 | Đã làm | A | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:58-69`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:95` |
| QL-NFR-18 | Hiệu quả hiệu năng – năng lực | Mỗi file tải lên ≤ `LUU_TRU_TOI_DA_MB` (mặc định 1024 MB), cả yêu cầu ≤ giới hạn + 1 MB; file nhập Excel ≤ 5 MB và ≤ 2000 dòng | Đã làm | T | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:82`, `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:179-184`, `qldt/src/CodeDream.Api/Endpoints/NhapEndpoints.cs:12`, `qldt/src/CodeDream.Api/Services/NhapDuLieuService.cs:21` |
| QL-NFR-19 | Hiệu quả hiệu năng – thời gian | Nhắc tự động quét mỗi 1 phút (bắt đầu 30 s sau khởi động); tắt được bằng `NHAC_TU_DONG_TAT` | Đã làm | A | `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:11`, `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:21`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:81` |
| QL-NFR-20 | Tin cậy – chịu lỗi | Hàng đợi Google Drive chạy mỗi 30 s (bắt đầu 10 s sau khởi động), 20 việc mỗi lượt, tối đa 10 lần thử, giãn cách 30 s × 2ⁿ, tối đa 1 giờ | Đã làm | T | `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:10`, `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:15`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:41`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:44`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:55-56` |
| QL-NFR-21 | Tin cậy – phục hồi | Xoá bản ghi qua EF change tracker (`Remove` + `SaveChanges`) là xoá mềm (`deleted_at`), dữ liệu còn trong CSDL. Ngoại lệ xoá cứng: điểm danh (`DELETE FROM diem_danh` bằng SQL thô), ghi danh cũ đã xoá mềm khi ghi danh lại (`ExecuteDeleteAsync`). ⚠️ Cần xác nhận: có chức năng khôi phục bản ghi đã xoá mềm không (code chỉ cho thấy dữ liệu còn giữ) | Đã làm | T | `qldt/src/CodeDream.Api/Data/AppDb.cs:774-800`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:228-229`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:89-91` |
| QL-NFR-22 | Tin cậy – phục hồi | Sao lưu PostgreSQL và thư mục lưu trữ file định kỳ, có thử khôi phục. ⚠️ Cần xác nhận: RPO/RTO; code chỉ có đóng gói tay khi chuyển máy | Đề xuất | I | — |
| QL-NFR-23 | An toàn – hạn chế vận hành | Chặn lệnh `dotnet run -- seed` (không `--giu`, chạy `TRUNCATE … CASCADE` cả bảng người dùng, học viên, phụ huynh) trên CSDL thật | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Api/Program.cs:48-51`, `qldt/src/CodeDream.Api/Data/SeedDemo.cs:46-56` |

#### 5.3.3 Tương thích, tương tác, bảo trì, linh hoạt

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| QL-NFR-24 | Tương thích – môi trường | Web chạy Blazor WebAssembly; app di động Android ≥ API 24, iOS ≥ 15.0 | Đã làm | D | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:16-17` |
| QL-NFR-25 | Khả năng tương tác người dùng | Giao diện tiếng Việt; thời gian theo giờ Việt Nam (kết nối CSDL múi giờ `Asia/Ho_Chi_Minh`) | Đã làm | I | `qldt/src/CodeDream.Web/wwwroot/index.html:2`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:95` |
| QL-NFR-26 | Bảo trì – khả năng sửa đổi | Lược đồ CSDL thay đổi qua migration EF Core, tự áp khi khởi động | Đã làm | A | `qldt/src/CodeDream.Api/Program.cs:44`, `qldt/src/CodeDream.Api/Data/DbBootstrap.cs:54` |
| QL-NFR-27 | Bảo trì – khả năng kiểm thử | Có dự án xUnit `qldt/tests/CodeDream.Api.Tests`. Kết quả `dotnet test` (lần chạy tay ngày 2026-12-02; repo không lưu tệp TRX/log; kết quả chính thức ghi ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md)): 201/201 đạt. (Thư mục `qldt/tests/` chưa được git theo dõi, xem [Vấn đề mở](#vấn-đề-mở)) | Đã làm | T | `qldt/tests/CodeDream.Api.Tests/CodeDream.Api.Tests.csproj:1` |
| QL-NFR-28 | Linh hoạt – cài đặt | Cấu hình bằng biến môi trường hoặc file `.env`, chọn file bằng `ENV_FILE` | Đã làm | A | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:105-111` |

### 5.4 Lớp học online (HO)

#### 5.4.1 Bảo mật và dữ liệu cá nhân

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HO-NFR-01 | Bảo mật – kháng cự | Đăng nhập sai tối đa 30 lần / IP và 10 lần / tài khoản trong cửa sổ 10 phút; tài khoản > 100 ký tự hoặc mật khẩu > 200 ký tự → 401 | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:24` |
| HO-NFR-02 | Bảo mật – xác thực | Cookie `HttpOnly`, `SameSite=Lax`, `Secure` khi yêu cầu là HTTPS; không "Ghi nhớ" → phiên tối đa 12 giờ; "Ghi nhớ" → 30 ngày trượt | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Program.cs:97-102`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:12-14` |
| HO-NFR-03 | Bảo mật – toàn vẹn | Yêu cầu `/api` khác GET/HEAD phải có `X-Requested-With: hoc-online` hoặc `Sec-Fetch-Site: same-origin`, không thì 403; máy chủ không mở CORS | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Program.cs:180-186` |
| HO-NFR-04 | Bảo mật – bảo mật dữ liệu | Mọi phản hồi gửi `Permissions-Policy: camera=(self), microphone=(self), display-capture=(self)` | Đã làm | A | `hoc-online/src/CodeDream.HocOnline/Program.cs:147` |
| HO-NFR-05 | Bảo mật – xác thực | `LiveKit:ApiSecret` < 32 ký tự hoặc bằng `secret` → máy chủ không chạy ngoài môi trường Development | Đã làm | A | `hoc-online/src/CodeDream.HocOnline/Program.cs:112-119` |
| HO-NFR-06 | Bảo mật – xác thực | Mã vào phòng LiveKit: học sinh hạn 10 phút, người dạy 6 giờ, mã quản trị phòng và ghi hình của máy chủ 5 phút | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:33`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:20`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:83`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:88` |
| HO-NFR-07 | Bảo mật – bảo mật dữ liệu | Mẫu màn hình gửi máy chủ chỉ là JSON ≤ 4096 byte với danh sách trường cố định; từ khoá phải thuộc danh sách cho phép (chữ OCR thô không tới máy chủ); không có ảnh | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:57`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:169-170`, `hoc-online/src/CodeDream.HocOnline/NhanDien/TuKhoaAi.cs:5-8` |
| HO-NFR-08 | Bảo mật – bảo mật dữ liệu | Ảnh bằng chứng chỉ gửi khi máy chủ yêu cầu (`canAnh`), trong 30 s, ≤ 1 MB, rộng ≤ 1280, cao ≤ 2048 | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:28`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:49-55`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:354` |
| HO-NFR-09 | Bảo mật – bảo mật dữ liệu | Worker AI chặn mọi `fetch` khác gốc; máy chủ gửi CSP `connect-src` cho file worker | Đã làm | A | `hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/worker-man-hinh.mjs:19-31`, `hoc-online/src/CodeDream.HocOnline/Program.cs:245` |
| HO-NFR-10 | Bảo mật – bảo mật dữ liệu (giới hạn lưu) | Cảnh báo AI và ảnh bằng chứng xoá sau `GiuBangChungNgay` = 7 ngày, mỗi lớp ≤ `BangChungToiDaMb` = 300 MB; dọn lúc khởi động và mỗi giờ | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45-46`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295-298`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:764` |
| HO-NFR-11 | Bảo mật – bảo mật dữ liệu (giới hạn lưu) | Chat lớp chỉ giữ trong buổi: kết thúc lớp là xoá; tin cũ hơn 6 giờ không đọc lại và bị dọn | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:92-97`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:103` |
| HO-NFR-12 | Bảo mật – bảo mật dữ liệu (giới hạn lưu) | File buổi (điểm danh, giờ vào) cũ hơn 30 ngày bị xoá khi máy chủ khởi động | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:86`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:93` |
| HO-NFR-13 | Bảo mật – bảo mật dữ liệu (giới hạn lưu) | Đặt thời hạn xoá bản ghi hình, ảnh kiểm tra, thư mục lớp và mẫu có nhãn `nhan/` (hiện chỉ giới hạn dung lượng hoặc không xoá). ⚠️ Cần xác nhận: thời hạn; **cần pháp chế xác nhận** | Đề xuất | I | Hiện trạng: `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:11-12`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:37` |
| HO-NFR-14 | Bảo mật – bảo mật dữ liệu | Khoá Data Protection (ký cookie) được mã hoá khi lưu; có HSTS và CSP cho trang khi chạy sau HTTPS (hiện chưa cấu hình) | Đề xuất | A | Hiện trạng: `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| HO-NFR-15 | An toàn – an toàn khi lỗi | File cài đặt giám sát AI của lớp đọc lỗi → tạm coi tắt giám sát; lớp chưa có file → bật giám sát | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20-22`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:76-77` |

#### 5.4.2 Hiệu năng, tin cậy, tương thích, bảo trì

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| HO-NFR-16 | Hiệu quả hiệu năng – năng lực | Ảnh kiểm tra ≤ 3 MB/ảnh, ≤ 500 MB/lớp; thư mục lớp ≤ 2 GB/lớp | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:11-12`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:37` |
| HO-NFR-17 | Hiệu quả hiệu năng – tài nguyên | Mẫu màn hình mỗi 10 s (chế độ nhẹ 30 s), tín hiệu camera mỗi 12 s; mẫu màn hình đến cách mẫu trước của cùng người trong cùng lớp dưới `0,5 × ChuKyManHinhGiay` = 5 s (tính theo chu kỳ bậc đầy đủ, kể cả khi đang ở chế độ nhẹ) → 429 | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:13`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:15`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:19`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:125-130` |
| HO-NFR-18 | Bảo mật – kháng cự | Chat ≤ 10 tin / 10 s / người; báo trạng thái ≤ 20 lần / 10 s / người; bảng trắng ≤ 8 lần/giây/người và ≤ 40 lần/giây/lớp | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:559-563`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:188`, `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:191-192` |
| HO-NFR-19 | Hiệu quả hiệu năng – thời gian | Lời gọi LiveKit tối đa 10 s, lời gọi QLĐT tối đa 15 s | Đã làm | A | `hoc-online/src/CodeDream.HocOnline/Program.cs:25`, `hoc-online/src/CodeDream.HocOnline/Program.cs:28` |
| HO-NFR-20 | Tin cậy – chịu lỗi | Điểm danh gửi QLĐT qua hàng đợi, thử lại sau 5 s, 15 s, 60 s rồi mỗi 120 s; hạn ghi 48 giờ | Đã làm | T | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:217`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:290-293` |
| HO-NFR-21 | Tin cậy – phục hồi | Khoá ký cookie lưu đĩa: khởi động lại máy chủ không đăng xuất người dùng | Đã làm | A | `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| HO-NFR-22 | Tương thích – môi trường | Trình duyệt có camera, micro, chia sẻ màn hình (chỉ trên localhost hoặc HTTPS) và WebRTC; máy chủ LiveKit `v1.13.11`, Egress `v1.14.1` | Đã làm | D | `hoc-online/src/CodeDream.HocOnline/Program.cs:145-147`, `hoc-online/livekit/compose.yaml:19`, `hoc-online/livekit/compose.yaml:34` |
| HO-NFR-23 | Khả năng tương tác người dùng | Giao diện tiếng Việt | Đã làm | I | `hoc-online/src/CodeDream.HocOnline/wwwroot/index.html:2` |
| HO-NFR-24 | Bảo trì – khả năng kiểm thử | Có dự án xUnit `hoc-online/tests/CodeDream.HocOnline.Tests`. Kết quả `dotnet test` (lần chạy tay ngày 2026-12-02; repo không lưu tệp TRX/log; kết quả chính thức ghi ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md)): 344/344 đạt | Đã làm | T | `hoc-online/tests/CodeDream.HocOnline.Tests/CodeDream.HocOnline.Tests.csproj:1` |

### 5.5 Tích hợp giữa các hệ thống (TH)

| Mã | Đặc tính ISO 25010 | Yêu cầu đo được | Mức độ | Kiểm chứng | Nguồn |
| --- | --- | --- | --- | --- | --- |
| TH-NFR-01 | Bảo mật – xác thực | API máy-chủ-gọi-máy-chủ xác thực bằng header `X-Tich-Hop-Key`, so sánh thời gian hằng (`FixedTimeEquals`); chưa đặt khoá → 503; sai khoá → 401. Áp cho QLĐT `/api/v1/tich-hop/hoc-code/*`, `/api/v1/tich-hop/tuyen-sinh/*` và HC `/api/tich-hop/*` | Đã làm | T, A | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-60`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`, `hoc-code/src/CodeDream.HocCode/LienKet/BaiTichHop.cs:27-36`, `hoc-code/src/CodeDream.HocCode/Program.cs:492-498` |
| TH-NFR-02 | Bảo mật – bảo mật dữ liệu | Khoá tích hợp nằm trong file bị git bỏ qua: `.env*` (QLĐT), `api-keys*.json` (HC), `bi-mat*.json` (HO) | Đã làm | A | `.gitignore:4-8`, `.gitignore:39-40`, `.gitignore:62` |
| TH-NFR-03 | Hiệu quả hiệu năng – thời gian | Thời gian chờ: QLĐT → HC chương 5 s, bài 8 s, tiến độ 10 s; HC → QLĐT 15 s; HO → QLĐT 15 s | Đã làm | A | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:46`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:91`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:33`, `hoc-code/src/CodeDream.HocCode/Program.cs:67`, `hoc-online/src/CodeDream.HocOnline/Program.cs:28` |
| TH-NFR-04 | Hiệu quả hiệu năng – tài nguyên | Bộ nhớ đệm giảm số lời gọi: QLĐT giữ danh sách bài 5 phút; HC giữ lớp người dạy 2 phút, quyền chương 60 s; HO giữ hồ sơ/lớp 120 s | Đã làm | T | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:69`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:96`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14` |
| TH-NFR-05 | Hiệu quả hiệu năng – năng lực | Tiến độ bài tập một lần gọi ≤ 500 tài khoản và ≤ 100 bài; lấy lịch buổi một lần ≤ 62 ngày | Đã làm | T | `hoc-code/src/CodeDream.HocCode/LienKet/TienDoBaiTichHop.cs:15`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:202` |
| TH-NFR-06 | Bảo mật – cách ly | Chấm bài test tuyển sinh: chỉ Python/C++, 1–30 test, bắt buộc hộp cách ly Docker trừ khi bật `TuyenSinh.ChoChamKhongCachLy`, đầu ra và lỗi cắt ở 500 ký tự | Đã làm | A | `hoc-code/src/CodeDream.HocCode/Program.cs:499-511` |
| TH-NFR-07 | Tin cậy – chịu lỗi | Thông báo câu hỏi mới từ HC sang QLĐT có hàng đợi thử lại (hiện lỗi chỉ ghi log, thông báo bị bỏ) | Đề xuất | T | Hiện trạng: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:65-75` |
| TH-NFR-08 | Bảo mật – bảo mật dữ liệu | Khi các hệ thống không chạy cùng máy, lời gọi tích hợp đi qua TLS (mặc định hiện là `http://localhost`). ⚠️ Cần xác nhận: địa chỉ thật trên máy chủ | Đề xuất | I | Hiện trạng: `hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-18` |
| TH-NFR-09 | Bảo mật – kháng cự | Mỗi bên gọi (HC, HO) có khoá tích hợp riêng (hiện cả hai dùng chung `TICH_HOP_HOC_CODE_KEY`). ⚠️ Cần xác nhận | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:53` |
| TH-NFR-10 | Bảo mật – bảo mật dữ liệu (tối thiểu hoá) | Bỏ mật khẩu học code và ngày sinh khỏi danh sách học viên trả cho HC/HO trong lời gọi lớp của người dạy | Đề xuất | A | Hiện trạng: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:145` |
| TH-NFR-11 | Tương thích – tương tác | Phản hồi QLĐT theo khuôn `{success, data}` / `{success, message, data}`, lỗi `{success:false, message}`; CORS của QLĐT không cho header `X-Tich-Hop-Key` nên API tích hợp chỉ dùng máy chủ gọi máy chủ | Đã làm | A | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:21-32`, `qldt/src/CodeDream.Api/Program.cs:25` |

### 5.6 Tổng hợp

| Hệ thống | Số NFR | Đã làm | Đề xuất |
| --- | --- | --- | --- |
| HC | 36 | 28 | 8 |
| DC | 8 | 5 | 3 |
| QL | 28 | 19 | 9 |
| HO | 24 | 22 | 2 |
| TH | 11 | 7 | 4 |
| **Tổng** | **107** | **81** | **26** |

Ca kiểm thử cho từng NFR ở [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md); liên kết NFR ↔ BR/UR/TC ở [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md). Đối chiếu OWASP ASVS L1 và sổ rủi ro ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

## Vấn đề mở

Chỗ code và README / tài liệu cũ nói khác nhau. Tài liệu này **không** chọn bên đúng.

| # | Nội dung | Phía code | Phía README / tài liệu | NFR liên quan |
| --- | --- | --- | --- | --- |
| 1 | Máy cùng Wi‑Fi | `ChoCungWifi: true` trong cấu hình đang commit (`hoc-code/src/CodeDream.HocCode/appsettings.json:11`) | "Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối" (`hoc-code/README.md:96`) | HC-NFR-21 |
| 2 | Lịch sử chat và độ dài câu trả lời Robo | `SoTinNhanLichSu` = 12, `MaxTokensTraLoi` = 3000 (`hoc-code/src/CodeDream.HocCode/appsettings.json:102`, `hoc-code/src/CodeDream.HocCode/appsettings.json:105`) | "Lịch sử 6 lượt", "Câu trả lời ≤ 120 chữ" (`hoc-code/README.md:459-460`) | — |
| 3 | Phiên chat và hạn mức | Lưu file JSONL, dựng lại sau khởi động (`hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:88-91`) | "hiện ở bộ nhớ, khởi động lại là mất" (`hoc-code/README.md:497`) | HC-NFR-14, HC-NFR-16 |
| 4 | Giám sát AI mặc định | Lớp chưa có cài đặt → bật (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20`) | "mặc định **tắt**" (`hoc-online/README.md:186`) | HO-NFR-15 |
| 5 | Cookie `Secure` của lớp học online | `CookieSecurePolicy.SameAsRequest` (`hoc-online/src/CodeDream.HocOnline/Program.cs:100`) | "cookie đăng nhập đặt `Secure`" (`hoc-online/README.md:146`) | HO-NFR-02 |
| 6 | Hai thương hiệu chạy song song | Máy chủ Windows dừng mọi cổng của cả hai thương hiệu rồi bật một (`hoc-code/trien-khai/chay-server.ps1:42-46`) | "Hai thương hiệu chạy song song trên cùng một máy được" (`README.md:18`) | DC-NFR-02 |
| 7 | Khác biệt thương hiệu chỉ bằng cấu hình | Còn biểu thức chính quy ghi cứng tiền tố `DeepCode` (`hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:85-93`) | "không rẽ nhánh code" (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:43`) | DC-NFR-05 |
| 8 | DeepCode bỏ qua quyền học chương | `BoQuaMucHocCode: false` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9`) | Chú thích: web thương hiệu khác "cho học sinh học mọi chương" (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:36-38`) | DC-NFR-01 |
| 9 | Refresh token QLĐT | Không có route refresh, code không đọc khoá (`qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:73`) | `.env.example` có `REFRESH_EXPIRE_DAYS=30` (`qldt/src/CodeDream.Api/.env.example:28`) | QL-NFR-01 |
| 10 | RPO/RTO | Không có sao lưu tự động: tìm `pg_dump`, `backup`, `sao lưu` trong các file `.cs`, `.py`, `.ps1`, `.sh`, `.yaml` chỉ thấy sao lưu tay khi đóng gói chuyển máy (`hoc-code/trien-khai/dong-goi-tu-mac.sh:76-109`) và bước nạp bản sao lưu khi cài (`hoc-code/trien-khai/cai-dat-linux.sh:89`, `hoc-code/trien-khai/cai-dat-windows.ps1:108`) | Bản 1.0 ghi RPO ≤ 24 h, RTO ≤ 4 h (`git show HEAD:hoc-code/docs/03-SRS.md`, mục 3 bản cũ, yêu cầu sao lưu) | HC-NFR-15, QL-NFR-22 |
| 11 | Dự án test QLĐT | `CodeDream.slnx` tham chiếu `qldt/tests/CodeDream.Api.Tests` (`CodeDream.slnx:15`) | Thư mục `qldt/tests/` chưa được git theo dõi (`git ls-files qldt/tests` trả rỗng, kiểm ngày 2026-12-03); đây là trạng thái kho mã, không phải README | QL-NFR-27 |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt tài liệu này (tên chủ dự án, tên đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thời hạn lưu dữ liệu học sinh ở từng hệ thống (bài nộp, phiên chat, hỏi đáp, lượt thi, nhật ký thao tác, bản ghi hình, ảnh kiểm tra, mẫu có nhãn AI)? Code không có cơ chế xoá theo thời hạn ở HC, QL; HO chỉ có cho một số kho | Chủ dự án, pháp chế | HC-NFR-28, QL-NFR-08, HO-NFR-13 |
| 3 | Thứ tự ưu tiên rủi ro và ưu tiên các NFR "Đề xuất"? | Chủ dự án | Kế hoạch làm tiếp |
| 4 | Danh mục ngoài phạm vi (ví dụ học phí, CRM)? | Chủ dự án | Mục 1.2 |
| 5 | Mục tiêu hiệu năng (p95, số người dùng đồng thời) có giữ như bản 1.0 không, và cấu hình máy chủ thật là gì? | Chủ dự án, vận hành | HC-NFR-06, HC-NFR-10 |
| 6 | RPO/RTO mong muốn; có sao lưu ngoài code không? | Vận hành | HC-NFR-15, QL-NFR-22 |
| 7 | Máy chủ thật có Docker và image `codedream-cham:1` không? Hệ điều hành nào? | Vận hành | HC-NFR-22, HC-NFR-23, TH-NFR-06 |
| 8 | `ChoCungWifi: true` là chủ ý cho môi trường thật hay chỉ để thử? | Chủ dự án | HC-NFR-21 |
| 9 | Các web có luôn chạy sau HTTPS (Cloudflare Tunnel, Tailscale Funnel) không? Lời gọi tích hợp có đi qua mạng không? | Vận hành | HC-NFR-27, HO-NFR-02, QL-NFR-13, TH-NFR-08 |
| 10 | Danh sách trình duyệt và mức trợ năng mục tiêu? | Chủ dự án, đại diện giáo viên | HC-NFR-32, HC-NFR-34 |
| 11 | DeepCode có nên bỏ qua quyền học chương (`BoQuaMucHocCode`)? | Chủ dự án | Vấn đề mở số 8 |
| 12 | API QLĐT hai thương hiệu có đang dùng chung thư mục khoá Data Protection và kho file không? | Vận hành | DC-NFR-06 |
| 13 | App di động QLĐT đã phát hành chưa, dùng cho DeepCode không? | Chủ dự án | DC-NFR-07, QL-NFR-15 |
| 14 | Tài khoản trong khối "Đăng nhập nhanh (test)" có còn đúng trên máy chủ thật không? | Chủ dự án | QL-NFR-16 |
| 15 | Đã có thoả thuận xử lý dữ liệu với nhà cung cấp AI (Google, Anthropic) và nơi đặt máy chủ LiveKit (theo README là VPS ở nước ngoài) chưa? Chuyển dữ liệu ra nước ngoài đã đánh giá chưa? | Pháp chế | HC-NFR-25, HO-NFR-22 |
| 16 | Đã có căn cứ đồng ý của phụ huynh cho giám sát AI (mặc định bật), ghi hình, ảnh kiểm tra chưa? | Pháp chế, chủ dự án | HO-NFR-07, HO-NFR-15 |
| 17 | HC và HO có nên dùng khoá tích hợp riêng? Web tuyển sinh gọi HC/QLĐT qua đường mạng nào, xử lý lỗi thế nào (không có mã bên gọi)? | Chủ dự án, vận hành | TH-NFR-01, TH-NFR-09 |
| 18 | 68 ca hỏng của `dotnet test` hoc-code ngày 2026-12-02 có đúng do máy chạy test thiếu `python3` (test Robo phiêu lưu gọi thẳng `python3`) không? Máy chạy test có bắt buộc cài Python thật không? | Lập trình viên | HC-NFR-35 |
| 19 | Log ứng dụng ghi ở đâu, giữ bao lâu (có thể chứa danh tính học sinh)? Code không cấu hình nơi ghi log | Vận hành, pháp chế | HO-NFR-13, QL-NFR-08 |
| 20 | Khi QLĐT ngừng, người đã có cookie đăng nhập HC/HO còn dùng được chức năng nào (đăng nhập mới thì hỏng; chức năng cần lớp/quyền chương phải gọi QLĐT)? | Lập trình viên, vận hành | Mục 2.5, HC-NFR-13 |
| 21 | Web học code CodeDream và DeepCode (không cấu hình Data Protection) chạy trên máy chủ thật có dùng chung vòng khoá ký cookie không, tức phiếu đăng nhập của thương hiệu này có được thương hiệu kia giải mã không? | Lập trình viên, vận hành | DC-NFR-01, DC-NFR-08 |
| 22 | QLĐT có (hoặc cần) chức năng khôi phục bản ghi đã xoá mềm không? | Chủ dự án, lập trình viên | QL-NFR-21 |
| 23 | Giao diện HC/HO có quy ước cấm dùng framework hoặc bước build không, hay chỉ là hiện trạng? | Lập trình viên | RB-03 |
