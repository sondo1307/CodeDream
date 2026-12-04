# SAD · Tài liệu kiến trúc phần mềm hệ sinh thái CodeDream

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | SAD (05-kien-truc) |
| Phiên bản | 2.0 · 2026-12-02 (cập nhật từ bản 1.0 · 18/11/2026 của repo `CodeDream-HocCode`, nay là monorepo nhánh `gop-monorepo`) |
| Khung | arc42 (rút gọn) + sơ đồ C4 mức 1–3, sơ đồ mermaid |
| Quyết định kiến trúc | [adr/](adr/README.md) |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và người phụ trách kỹ thuật duyệt tài liệu này là ai? |
| Trạng thái | Bản nháp chờ duyệt |
| Tài liệu liên quan | [SRS](03-SRS.md), [ma trận phân quyền](04-ma-tran-phan-quyen.md), [thiết kế dữ liệu](06-thiet-ke-du-lieu.md), [đặc tả API](07-dac-ta-api.md), [triển khai – vận hành](09-trien-khai-van-hanh.md), [bảo mật – rủi ro](10-bao-mat-va-rui-ro.md) |

**Quy ước trong tài liệu**

- Mọi khẳng định có nguồn dạng `đường/dẫn/từ/gốc/repo:dòng`. Chỗ code không trả lời được ghi "⚠️ Cần xác nhận" và gom vào [Câu hỏi mở](#câu-hỏi-mở).
- Cột/nhóm **Đã làm** = có trong code (kèm nguồn). **Đề xuất** = chưa có trong code. Hai loại không trộn trong cùng một ô.
- Chỗ code lệch README, ADR hoặc bản cũ của tài liệu này: ghi ở [Vấn đề mở](#vấn-đề-mở), không tự chọn bên đúng.
- Tài liệu này không định nghĩa mã yêu cầu nào. Liên kết giữa thành phần và yêu cầu nằm ở [12-ma-tran-truy-vet.md](12-ma-tran-truy-vet.md).

## 0. Phạm vi

Tài liệu mô tả kiến trúc của mọi phần mềm trong monorepo và các điểm nối với bên ngoài:

| Hệ thống | Thư mục | Dự án .NET | Nguồn |
| --- | --- | --- | --- |
| Web học code (HocCode) có trợ giảng AI "Robo" | `hoc-code/` | `CodeDream.HocCode` | `CodeDream.slnx:2-5` |
| DeepCode: **cùng mã** HocCode + QLĐT + HocOnline, chạy với bộ cấu hình thứ hai | (không có thư mục riêng) | — | `scripts/codedream.py:79-88`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-20` |
| Quản lý đào tạo (QLĐT): API PostgreSQL, web Blazor WebAssembly, app di động MAUI, thư viện dùng chung | `qldt/` | `CodeDream.Api`, `CodeDream.Web`, `CodeDream.Ui`, `CodeDream.Shared`, `CodeDream.Mobile` | `CodeDream.slnx:10-16`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:12-23` |
| Lớp học online (HocOnline): LiveKit, giám sát AI chạy trong trình duyệt | `hoc-online/` | `CodeDream.HocOnline` | `CodeDream.slnx:6-9` |
| Web tuyển sinh | **không có mã trong repo** | — | chỉ có API phía nhận: `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:12-18`, `hoc-code/src/CodeDream.HocCode/Program.cs:490` |

Ngoài phạm vi tài liệu này: nội dung bài học (`hoc-code/src/CodeDream.HocCode/Data/`), quy trình nghiệp vụ chi tiết (xem SRS). ⚠️ Cần xác nhận: chủ dự án có loại trừ phân hệ nào khỏi phạm vi bộ tài liệu (ví dụ học phí, CRM đang tắt bằng cờ `qldt/src/CodeDream.Shared/TinhNang.cs:7`) không?

App di động QLĐT **không nằm trong solution** gốc lẫn solution QLĐT (`CodeDream.slnx:10-16`, `qldt/CodeDream.slnx:1-11`), nên không được build bằng `dotnet build CodeDream.slnx`.

## 1. Mục tiêu chất lượng và ràng buộc

### 1.1 Mục tiêu chất lượng ưu tiên (ISO/IEC 25010)

Thứ tự giữ theo bản 1.0; mục 5 là mục mới cho lớp học online. ⚠️ Cần xác nhận: thứ tự ưu tiên này còn đúng với chủ dự án không?

| Thứ tự | Mục tiêu | Đặc tính 25010 | Cách kiến trúc đáp ứng (Đã làm) | Nguồn |
| --- | --- | --- | --- | --- |
| 1 | Robo không lộ lời giải | Bảo mật (tính bảo mật thông tin bài) | Hai lớp kiểm: đếm dòng code trong câu trả lời (bậc < 4: 0 dòng, bậc 4: ≤ 3), rồi model kiểm tra trả `{"lo_loi_giai":bool}`; đọc kết quả hỏng coi như lộ. Ngoại lệ: câu trả lời không có code và ≤ `SoChuCauNgan` (60) từ thì bỏ qua model kiểm tra, coi như không lộ (`BoQuaKiemTraCauNganKhongCode: true`); gọi model kiểm tra lỗi hoặc quá hạn → không hiện câu trả lời, chuyển thầy cô | `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-36`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:337-338`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:351-357`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:436-439`, `hoc-code/src/CodeDream.HocCode/appsettings.json:109-110`, [ADR-0002](adr/0002-robo-khong-giu-loi-giai.md) |
| 2 | Cách ly code học sinh | Bảo mật, độ tin cậy | Container Docker `--network none --cap-drop ALL --read-only`, giới hạn RAM/tiến trình/CPU; không có Docker thì chỉ chính máy chủ (loopback) được chạy code | `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:67-93`, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:10-11`, [ADR-0004](adr/0004-hop-cach-ly-docker.md) |
| 3 | Chi phí AI thấp | Hiệu quả sử dụng tài nguyên | Ba nấc model Rẻ/Vừa/Mạnh chọn theo loại lỗi và bậc gợi ý; lùi nấc khi quá tải | `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-411`, [ADR-0005](adr/0005-nhieu-nha-cung-cap-ai-3-nac.md) |
| 4 | Đơn giản để vận hành | Khả năng bảo trì, tính di chuyển | Một lệnh cài và chạy cả hệ (`run.ps1` / `run.sh` → `scripts/codedream.py chay`); hai thương hiệu chỉ khác bảng cấu hình | `scripts/codedream.py:79-88`, `scripts/codedream.py:1049-1062`, [ADR-0008](adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md) |
| 5 | Ít dữ liệu hình ảnh học sinh rời máy khi giám sát lớp online | Bảo mật, tuân thủ | **Riêng giám sát AI**: mọi mô hình chạy trong trình duyệt học sinh; máy chủ chỉ nhận nhãn + số, ảnh màn hình chỉ khi đã có cảnh báo. Các luồng hình ảnh **khác** của lớp online vẫn đưa hình lên máy chủ: ảnh kiểm tra đột xuất (JPEG màn hình hoặc camera ≤ 3 MB, lưu `du-lieu/anh/{lop}`), ghi hình MP4 qua Egress, mẫu có nhãn `nhan-dien/nhan/` không tự xoá | `hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`, `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:3-9`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:197-213`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:5-12`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:9-10`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:29-36` |

### 1.2 Ràng buộc

| Ràng buộc | Nội dung | Nguồn |
| --- | --- | --- |
| Nền tảng | .NET SDK `10.0.100`, `rollForward: latestFeature` cho mọi dự án | `global.json:2-5` |
| Một máy chủ cho mỗi thương hiệu | Mọi tiến trình (QLĐT, web học code, lớp online, PostgreSQL, MySQL chấm bài, Docker) chạy cùng một máy; giao tiếp giữa hệ thống mặc định qua `http://localhost:<cổng>` | `hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-28`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79-80` |
| Danh tính duy nhất ở QLĐT | Web học code và lớp online không có kho tài khoản; đăng nhập chuyển sang `POST /api/v1/auth/login` của QLĐT | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:68-75`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`, [ADR-0001](adr/0001-dung-tai-khoan-qldt.md) |
| Ngôn ngữ | Giao diện, thông báo lỗi tiếng Việt (ví dụ `{ "loi": "Em cần đăng nhập trước." }`) | `hoc-code/src/CodeDream.HocCode/Program.cs:177` |
| Thời gian | "Hôm nay" tính theo UTC+7 (cố định, không giờ mùa hè); PostgreSQL đặt múi giờ `Asia/Ho_Chi_Minh` | `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:102`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:95` |

## 2. Ngữ cảnh hệ thống (C4 mức 1)

```mermaid
flowchart LR
  HS["Học sinh"]
  GV["Giáo viên / trợ giảng / quản lý lớp"]
  QT["Quản trị (admin QLĐT)"]
  NV["Nhân viên văn phòng (lễ tân, kế toán...)"]
  PH["Phụ huynh"]
  TV["Nhân viên tư vấn tuyển sinh"]

  subgraph HST["Hệ sinh thái (mỗi thương hiệu CodeDream / DeepCode một bộ)"]
    HC["Web học code (HocCode)"]
    QL["QLĐT: API + web + app"]
    HO["Lớp học online (HocOnline)"]
  end

  TS["Web tuyển sinh (ngoài repo)"]
  AI["Nhà cung cấp AI: Gemini, Anthropic (+ Groq, OpenRouter, OpenAI khai báo sẵn)"]
  LK["LiveKit SFU + Egress (tự cài)"]
  ZA["Zalo OA"]
  GD["Google Drive"]
  NET["Tailscale / Funnel / Cloudflare Tunnel"]
  CDN["CDN: jsDelivr (Pyodide), cdnjs (Monaco), Google Fonts"]

  HS --> NET --> HC
  HS --> HO
  GV --> HC
  GV --> HO
  GV --> QL
  QT --> QL
  NV --> QL
  PH --> QL
  TV --> TS
  TS -- "X-Tich-Hop-Key" --> QL
  TS -- "X-Tich-Hop-Key" --> HC
  HC -- "đăng nhập + X-Tich-Hop-Key" --> QL
  QL -- "X-Tich-Hop-Key" --> HC
  HO -- "đăng nhập + X-Tich-Hop-Key" --> QL
  HC -- "HTTPS + API key" --> AI
  HO -- "Twirp + JWT" --> LK
  QL -- "OAuth + Open API" --> ZA
  ZA -- "webhook có chữ ký" --> QL
  QL -- "tài khoản dịch vụ" --> GD
  HS -. "tải thư viện" .-> CDN
```

| Hệ thống ngoài / người dùng | Giao tiếp | Dữ liệu trao đổi | Khi hỏng | Nguồn |
| --- | --- | --- | --- | --- |
| QLĐT (nhìn từ web học code và lớp online) | REST JSON snake_case; đăng nhập qua `POST /api/v1/auth/login` không khoá; mọi việc khác qua nhóm `/api/v1/tich-hop/hoc-code/*` kèm header `X-Tich-Hop-Key`; timeout 15 s | Đăng nhập, hồ sơ học sinh + lớp + quyền chương, lớp của người dạy, thông báo, đặt lại/đổi mật khẩu, lịch buổi, điểm danh, giờ vào lớp người dạy | Web học code đổi lỗi thành 401/404/409/400/429 (giữ mã), 502, 503 (không kết nối), 504 (quá giờ). Lớp online: `QldtClient` giữ 400/401/404/409/429 (401 của nhóm tích hợp đổi thành 503), mã khác, mất kết nối, quá giờ → 503; một số handler tự bắt (đăng nhập: 400/401 → 401, 404 hồ sơ → 403); lỗi không được bắt ra ngoài thành 429 (giữ nguyên) hoặc 503 | `hoc-code/src/CodeDream.HocCode/Program.cs:67`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:120-150`, `hoc-online/src/CodeDream.HocOnline/Program.cs:26-29`, `hoc-online/src/CodeDream.HocOnline/Program.cs:260`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:116-142`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:204-222`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:30-33`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:52-55` |
| Web học code (nhìn từ QLĐT) | `GET /api/tich-hop/qldt/chuong` (5 s), `GET /api/tich-hop/qldt/bai` (8 s, giữ 5 phút), `POST /api/tich-hop/qldt/tien-do-bai` (10 s) | Danh sách chương, bài (không đề/test/lời giải), tiến độ bài tập về nhà | QLĐT trả câu báo; danh sách bài dùng bản cũ nếu có | `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:46-47`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:33-34`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:69`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:91-92` |
| Web tuyển sinh | Gọi QLĐT nhóm `/api/v1/tich-hop/tuyen-sinh/*` (khoá `TICH_HOP_TUYEN_SINH_KEY`) và web học code `POST /api/tich-hop/tuyen-sinh/cham` (khoá `TuyenSinh.KhoaTichHop`) | Khoá học, người tư vấn, lead từ bài test; code (chỉ Python hoặc C++) + 1–30 test để chấm | Thiếu khoá → 503; sai khoá → 401; không có hộp cách ly → 503, trừ khi bật `TuyenSinh.ChoChamKhongCachLy` | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:55-64`, `hoc-code/src/CodeDream.HocCode/Program.cs:490-518`, `hoc-code/src/CodeDream.HocCode/Program.cs:499-506` |
| Nhà cung cấp AI | HTTPS; Gemini REST (header `x-goog-api-key`), Anthropic qua SDK `Anthropic` 13.4.0, nhà cung cấp kiểu OpenAI qua `BaseUrl` | Đề bài, code, kết quả chấm, câu hỏi học sinh | Mỗi lượt gọi 15 s, cả câu 40 s (`GiayToiDaMotCau`), lùi nấc; key lỗi 429/401/403 nghỉ 60 s (`GiayNghiKhiLoi`) | `hoc-code/src/CodeDream.HocCode/appsettings.json:13-43`, `hoc-code/src/CodeDream.HocCode/appsettings.json:101`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:53`, `hoc-code/src/CodeDream.HocCode/AI/NhaCungCapOptions.cs:12-13`, `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:37-43`, `hoc-code/src/CodeDream.HocCode/Program.cs:22-23`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:273`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:10` |
| LiveKit (SFU WebRTC + Egress ghi hình) | Máy chủ lớp online gọi Twirp `POST {UrlMayChu}/twirp/livekit.{RoomService|Egress}/{phương thức}` kèm JWT HS256; trình duyệt nối WebSocket 7880, media 7881/tcp, 7882/udp | Tên phòng, danh tính, metadata trạng thái lớp, luồng cam/mic/màn hình | Timeout 10 s; lỗi → `LoiLiveKit` | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:28-43`, `hoc-online/src/CodeDream.HocOnline/Program.cs:25`, `hoc-online/livekit/compose.yaml:28-31` |
| Zalo OA | QLĐT gọi OAuth `https://oauth.zaloapp.com/v4/oa` và Open API `https://openapi.zalo.me`; Zalo gọi webhook `POST /api/v1/zalo/webhook` | Tin nhắc lịch, bài tập về nhà, vắng học tới phụ huynh/học sinh/giáo viên | Tin và lỗi được lưu ở bảng `ZaloTinNhan` (xem SRS QLĐT) | `qldt/src/CodeDream.Api/Services/ZaloService.cs:27-30`, `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181`, `qldt/src/CodeDream.Api/Data/AppDb.cs:50`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:23` |
| Google Drive | QLĐT dùng `Google.Apis.Drive.v3` 1.78.0.4327, hàng đợi bền (bảng `hang_doi_kho_ngoai` + file tạm `LUU_TRU_DIR/hang-doi-drive`), lượt gửi nền mỗi 30 s | File thư mục lớp gửi qua `ThuMucLopService.LuuFile` (có loại file đánh giá). ⚠️ Cần xác nhận: có gửi ảnh/video lớp lên Drive không? | Lỗi tạm thời thử lại, giãn cách 30 s gấp đôi tới tối đa 1 giờ, tối đa 10 lần; lỗi vĩnh viễn dừng việc đó | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:9`, `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:10`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:29-34`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:40-56`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:229`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:318-320` |
| Thông báo đẩy (Firebase) | **Chưa làm**: chỉ ghi log ("FCM stub") | — | — | `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:124-129` |
| Tailscale, Funnel, Cloudflare Tunnel | Web học code lọc IP: loopback, Tailscale `100.64.0.0/10`, `fd7a:115c:a1e0::/48`; Funnel/Cloudflare nhận diện qua header, mặc định chặn | Không có dữ liệu nghiệp vụ | Ngoài mạng cho phép → 403 | `hoc-code/src/CodeDream.HocCode/LienKet/LocMang.cs:12-19`, `hoc-code/src/CodeDream.HocCode/Program.cs:109-142`, [ADR-0006](adr/0006-truy-cap-qua-tailscale.md) |
| CDN trình duyệt | Pyodide 0.26.4 (jsDelivr) chạy Python trong Web Worker; Monaco 0.52.2 (cdnjs) làm trình soạn code; Google Fonts | Trình duyệt tải thư viện trực tiếp từ máy chủ bên thứ ba (Monaco từ `cdnjs.cloudflare.com`). ⚠️ Cần xác nhận: có dữ liệu bài nào gửi tới CDN không, và có cần ghi CDN vào danh sách bên nhận dữ liệu (địa chỉ IP) không? | Không tải được Monaco thì dùng ô nhập thường | `hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3`, `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:1-7`, `hoc-code/src/CodeDream.HocCode/wwwroot/bai.html:9-10` |

## 3. Container (C4 mức 2)

### 3.1 Sơ đồ container (một thương hiệu)

```mermaid
flowchart TB
  subgraph TD["Trình duyệt / thiết bị người dùng"]
    UHC["Giao diện web học code: HTML + JS thuần, Monaco, Pyodide trong Web Worker"]
    UQL["Web QLĐT: Blazor WebAssembly (CodeDream.Web + CodeDream.Ui)"]
    UMB["App QLĐT: .NET MAUI Blazor Hybrid (Android, iOS)"]
    UHO["Giao diện lớp online: JS thuần, livekit-client, Worker AI (onnxruntime-web, MediaPipe)"]
  end

  subgraph MC["Máy chủ trung tâm"]
    HC["HocCode: ASP.NET Core Minimal API :3100 / :4100"]
    API["QLĐT API: ASP.NET Core Minimal API :8080 / :4080"]
    WEB["Máy chủ phát file web QLĐT :3000 / :4000"]
    HO["HocOnline: ASP.NET Core Minimal API :3300 / :4300"]
    PG[("PostgreSQL 16: codedream_qldt / deepcode_qldt")]
    MY[("MySQL chấm SQL 127.0.0.1:3398 (chỉ CodeDream)")]
    DK["Docker: image codedream-cham:1"]
    FHC[("File: du-lieu/ hoặc du-lieu-deepcode/")]
    FHO[("File: du-lieu/ hoặc du-lieu/DeepCode")]
    FQL[("File: LUU_TRU_DIR, KHOA_BAO_VE_DIR, du-lieu/sao-luu")]
  end

  LK["LiveKit + Redis + Egress (Docker; tại chỗ hoặc VPS)"]

  UHC --> HC
  UQL --> API
  UMB --> API
  UQL -. "tải file" .-> WEB
  UHO --> HO
  UHO -- "WebRTC" --> LK
  HC --> API
  API --> HC
  HO --> API
  HO --> LK
  API --> PG
  API --> FQL
  HC --> MY
  HC --> DK
  HC --> FHC
  HO --> FHO
```

### 3.2 Bảng container

| Container | Công nghệ | Trách nhiệm | Cổng CodeDream / DeepCode | Nguồn |
| --- | --- | --- | --- | --- |
| HocCode (web + API) | ASP.NET Core Minimal API `net10.0`, một tiến trình; gói `Anthropic` 13.4.0, `MySqlConnector` 3.0.0 | Đăng nhập qua QLĐT, lọc mạng, bài học, chạy/nộp/chấm code, Robo, hỏi thầy cô, tiến độ, đề thi, soạn bài, Robo phiêu lưu, API tích hợp | `0.0.0.0:3100` / `0.0.0.0:4100` | `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:4-11`, `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2` |
| Giao diện HocCode | HTML + JavaScript thuần trong `wwwroot`; Monaco 0.52.2; Pyodide 0.26.4 trong Web Worker (Python chạy ở trình duyệt khi "Chạy") | Trang chủ, làm bài, đề thi, Robo phiêu lưu, trang thầy cô, đăng nhập | (do HocCode phát) | `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:6-7`, `hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3`, `hoc-code/src/CodeDream.HocCode/appsettings.json:61-62` |
| QLĐT API | ASP.NET Core Minimal API `net10.0`; EF Core + Npgsql 10.0.3; BCrypt.Net-Next 4.2.0; JWT (`Microsoft.IdentityModel.JsonWebTokens` 8.23.0); PDFsharp-MigraDoc; QRCoder | Nghiệp vụ đào tạo, nhân sự, tài chính, lương; nguồn danh tính cho cả hệ; API tích hợp; dịch vụ nền nhắc tự động (1 phút) và hàng đợi Google Drive (30 s) | `0.0.0.0:{APP_PORT}`, mặc định 8080; DeepCode 4080 | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:8-19`, `qldt/src/CodeDream.Api/Program.cs:14`, `qldt/src/CodeDream.Api/Program.cs:29-30`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:65`, `scripts/codedream.py:83` |
| Web QLĐT | Blazor WebAssembly `net10.0` (`CodeDream.Web`) dùng thư viện Razor `CodeDream.Ui`; trình duyệt gọi thẳng API theo `ApiUrl` | Giao diện nhân sự, quản trị, cổng phụ huynh; token lưu `localStorage["cd_token"]` | 3000 / 4000 (máy chủ dev Blazor qua `dotnet run`); khi chạy bằng `chay-server.ps1` chỉ nghe `http://localhost:<cổng>` | `qldt/src/CodeDream.Web/CodeDream.Web.csproj:1-17`, `qldt/src/CodeDream.Web/Program.cs:10-17`, `qldt/src/CodeDream.Ui/Services/ApiClient.cs:108-111`, `scripts/codedream.py:923-927`, `hoc-code/trien-khai/chay-server.ps1:77` |
| App QLĐT | .NET MAUI Blazor Hybrid `net10.0-android;net10.0-ios`, chạy cùng `CodeDream.Ui`; token ở `SecureStorage` | Cùng giao diện với web QLĐT | Gọi `http://10.0.2.2:8080/api/v1` (Android) hoặc `http://localhost:8080/api/v1`; không có cấu hình DeepCode | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:8-29` |
| HocOnline | ASP.NET Core Minimal API `net10.0`, không gói NuGet ngoài | Đăng nhập qua QLĐT, vào lớp, cấp mã LiveKit, chat, nhóm, bảng trắng, điểm danh, ghi hình, giám sát AI (hợp nhất nhãn), thư mục lớp | `0.0.0.0:3300` / `0.0.0.0:4300` | `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:1-13`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2` |
| Giao diện HocOnline | JS thuần; `livekit-client` 2.23.0; Worker AI màn hình (onnxruntime-web 1.31.1, MobileCLIP-S0 + PP-OCRv4) và camera (MediaPipe tasks-vision 1.2.2) | Phòng học, giám sát AI tại máy học sinh | (do HocOnline phát) | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:4-15`, `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.html:127`, `hoc-online/src/CodeDream.HocOnline/wwwroot/giao-vien.html:191` |
| PostgreSQL | `postgres:16-alpine` qua `compose.yaml` (chỉ nghe `127.0.0.1:${PG_PORT:-5433}`), hoặc PostgreSQL cài trên máy chủ (cổng 5432) | Kho dữ liệu QLĐT; mỗi thương hiệu một database trên cùng máy chủ PostgreSQL | 5433 (compose) / 5432 (máy chủ cài bằng script) | `compose.yaml:1-2`, `compose.yaml:10`, `compose.yaml:17`, `scripts/codedream.py:80-87`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:67-70` |
| MySQL chấm SQL | `mysqld` do HocCode tự bật (hosted service), chỉ nghe `127.0.0.1`, `--secure-file-priv=NULL --local-infile=0 --max-connections=80` | CSDL mẫu, tài khoản tạm cho mỗi lần chạy SQL | 3398; DeepCode tắt (`Sql:BatTat=false`) | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:40`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:108-109`, `hoc-code/src/CodeDream.HocCode/appsettings.json:79-82`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-18` |
| Hộp cách ly | Docker image `codedream-cham:1` từ `ubuntu:24.04` + build-essential, python3, OpenJDK 17, Node.js, Go, .NET 10 SDK | Biên dịch và chạy code 7 ngôn ngữ, bộ chấm riêng | — | `hoc-code/src/CodeDream.HocCode/appsettings.json:55`, `hoc-code/trien-khai/docker/Dockerfile:4`, `hoc-code/trien-khai/docker/Dockerfile:10-20` |
| LiveKit | `livekit/livekit-server:v1.13.11`, `livekit/egress:v1.14.1`, `redis:7.4-alpine`; `room.auto_create: false` | SFU WebRTC, ghi hình MP4 vào `hoc-online/livekit/ghi-hinh/<thương hiệu>/<lớp>/` | 7880 (chỉ `127.0.0.1` mặc định), 7881/tcp, 7882/udp; dùng chung cho hai thương hiệu (phòng đặt tên theo Guid lớp) | `hoc-online/livekit/compose.yaml:12-51`, `hoc-online/livekit/livekit.yaml:16-19`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:20-33` |
| Kho file HocCode | Thư mục `ThuongHieu:ThuMucDuLieu` (`du-lieu` / `du-lieu-deepcode`) + kho bài chỉ đọc `Data/` / `DataDeepCode/` | Bài nộp, phiên Robo, hỏi đáp, đề thi, bản soạn bài | — | `hoc-code/src/CodeDream.HocCode/Program.cs:53-77`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5-6`, [ADR-0003](adr/0003-luu-file-json.md) |
| Kho file HocOnline | `ThuMucDuLieu` (`du-lieu` / `du-lieu/DeepCode`) | `nhan-dien/` (cài đặt AI lớp, cảnh báo, ảnh bằng chứng, mẫu có nhãn `nhan/` không tự xoá), `anh/` (ảnh kiểm tra đột xuất), `thiet-bi-lop/`, `che-do-thu.json`, `buoi/` (file buổi), `bang/` (bảng trắng), `chat/` (chỉ giữ trong buổi), `khoa-cookie/`. Ghi hình MP4 nằm ngoài thư mục này (`hoc-online/livekit/ghi-hinh/`, xem dòng LiveKit) | — | `hoc-online/src/CodeDream.HocOnline/Program.cs:20`, `hoc-online/src/CodeDream.HocOnline/Program.cs:36`, `hoc-online/src/CodeDream.HocOnline/Program.cs:46`, `hoc-online/src/CodeDream.HocOnline/Program.cs:62-68`, `hoc-online/src/CodeDream.HocOnline/Program.cs:79-83`, `hoc-online/src/CodeDream.HocOnline/Program.cs:92`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:29-36`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:96`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11` |
| Kho file QLĐT | `LUU_TRU_DIR` (mặc định `du-lieu/luu-tru`), `KHOA_BAO_VE_DIR` (khoá Data Protection), `du-lieu/sao-luu/link-hoc-*.json` (đường dẫn cố định theo thư mục chạy, không theo `LUU_TRU_DIR`) | File lưu trữ, khoá mã hoá bí mật trong CSDL, bản sao lưu link học của lớp | — | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76-77`, `qldt/src/CodeDream.Api/Program.cs:34-37`, `qldt/src/CodeDream.Api/Services/LopHocService.cs:90-96` |

Chi tiết bảng, trường dữ liệu và thời hạn lưu: [06-thiet-ke-du-lieu.md](06-thiet-ke-du-lieu.md).

### 3.3 Hai thương hiệu trên cùng mã nguồn

DeepCode không phải hệ thống riêng: cùng mã, khác cấu hình ([ADR-0008](adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md)).

| Mục | CodeDream | DeepCode | Cơ chế chọn | Nguồn |
| --- | --- | --- | --- | --- |
| Web học code | 3100, `appsettings.json` | 4100, `appsettings.DeepCode.json` | `--environment DeepCode` | `scripts/codedream.py:80-85`, `hoc-code/src/CodeDream.HocCode/Program.cs:14-15` |
| API QLĐT | 8080, `.env`, CSDL `codedream_qldt` | 4080, `.env.deepcode`, CSDL `deepcode_qldt` | biến `ENV_FILE` | `scripts/codedream.py:80-84`, `scripts/codedream.py:920-922`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:105-116` |
| Web QLĐT | 3000, `wwwroot/appsettings.json` | 4000, `wwwroot/appsettings.DeepCode.json` | `ASPNETCORE_ENVIRONMENT` → header `Blazor-Environment` → `Blazor.start({environment})` | `scripts/codedream.py:923-927`, `qldt/src/CodeDream.Web/wwwroot/index.html:47-59`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:1-6` |
| Lớp học online | 3300, `bi-mat.json` | 4300, `bi-mat.DeepCode.json` | `--environment DeepCode` | `scripts/codedream.py:80-87`, `scripts/codedream.py:928-939`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:1-12` |
| Kho bài | `Data/` | `DataDeepCode/` | `ThuongHieu:ThuMucData` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5` |
| Dữ liệu phát sinh HocCode | `du-lieu/` | `du-lieu-deepcode/` | `ThuongHieu:ThuMucDuLieu` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6` |
| Cookie HocCode | `hoc_code_dang_nhap`, `hv` | `deepcode_dang_nhap`, `deepcode_hv` | `ThuongHieu:Cookie*` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:32-34`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:7-8` |
| Cookie HocOnline | `hoc-online-codedream` | `hoc-online-deepcode` | khoá `ThuongHieu`, viết thường | `hoc-online/src/CodeDream.HocOnline/Program.cs:97` |
| Tên ứng dụng Data Protection HocOnline | `hoc-online-CodeDream` | `hoc-online-DeepCode` | khoá `ThuongHieu`, giữ nguyên hoa/thường | `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| Máy chấm SQL | bật | tắt | `Sql:BatTat` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-18` |
| Khoá tích hợp | `api-keys.json` ↔ `.env` ↔ `bi-mat.json` | `api-keys.deepcode.json` ↔ `.env.deepcode` ↔ `bi-mat.DeepCode.json` | script tạo khoá nếu chưa có, điền chỗ còn trống; lệch thì chỉ báo lỗi, không tự ghi đè | `scripts/codedream.py:80-87`, `scripts/codedream.py:482-519`, `scripts/codedream.py:589-616`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| Dùng chung | PostgreSQL (khác database); LiveKit (một bộ `compose.yaml`, ghi hình tách thư mục theo thương hiệu; `appsettings.DeepCode.json` của HocOnline không đổi khối `LiveKit`); image `codedream-cham:1` (`appsettings.DeepCode.json` của HocCode không đổi `ImageDocker`); tên ứng dụng Data Protection của QLĐT `CodeDream.Qldt` | | | `compose.yaml:1-2`, `qldt/src/CodeDream.Api/Program.cs:34-36`, `hoc-online/livekit/compose.yaml:50-51`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:9`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:20-22`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:1-12`, `hoc-code/src/CodeDream.HocCode/appsettings.json:55`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-20` |

Chữ tên thương hiệu không ghi cứng trong trang HocCode: máy chủ thay `{{THUONG_HIEU}}` khi phát HTML (`hoc-code/src/CodeDream.HocCode/Program.cs:189-203`). Một số chỗ vẫn rẽ nhánh theo tên chương "DeepCode" trong code (xem [Vấn đề mở](#vấn-đề-mở)).

## 4. Thành phần (C4 mức 3)

### 4.1 Web học code (`hoc-code/src/CodeDream.HocCode`)

| Thư mục | Thành phần chính | Vai trò | Nguồn |
| --- | --- | --- | --- |
| `Program.cs` | DI, chuỗi middleware, 23 route lõi (bài, chạy, nộp, Robo, tiến độ, tích hợp), chế độ dòng lệnh `kiem-thu` | Điểm vào | `hoc-code/src/CodeDream.HocCode/Program.cs:12-95`, `hoc-code/src/CodeDream.HocCode/Program.cs:96-104`, `hoc-code/src/CodeDream.HocCode/Program.cs:242-539` |
| `HoiDap/` | `HoiDapEndpoints`, `HoiDapService`, `HoiDapStore`, `NguoiDung` | Đăng nhập, quên/đổi mật khẩu, quên tên đăng nhập, hỏi thầy cô, quy đổi vai trò QLĐT | `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:11-17`, `hoc-code/src/CodeDream.HocCode/Program.cs:402` |
| `TienDo/` | `BaiNopStore`, `DanhDauStore`, `TienDoLopService` | Lưu lần nộp (khoá theo tài khoản, `fsync`), đánh dấu bài, tiến độ lớp | `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:69-87`, `hoc-code/src/CodeDream.HocCode/Program.cs:68-75` |
| `ChayCode/` | `BoChayCode`, `HopDocker`, `ChamBai`, `MaySql`, `QuyenChay` | Chạy, cách ly, chấm, SQL; tối đa `SoLanChayCungLuc` lượt đồng thời | `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:19-37`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:67-93` |
| `TroGiang/` | `TroGiangService`, `PromptBuilder`, `KiemTraDapAn`, `PhienStore`, `ThongKeToken` | Luồng Robo: bậc gợi ý, nấc model, chống lộ lời giải, hạn mức, phiên chat | `hoc-code/src/CodeDream.HocCode/Program.cs:53-55`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:273`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-411` |
| `AI/` | `ProviderRegistry`, `GeminiProvider`, `ClaudeProvider`, `OpenAiCompatProvider`, `KeyPool`, `ApiKeyFile`, `ChonNhaCungCap`, `NhaCungCapHienTai` | Trừu tượng nhà cung cấp AI (`gemini`, `anthropic`, `openai`, `mock`), xoay vòng key, đọc/ghi file khoá `api-keys.json` | `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:37-43`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:40-45`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:87`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:129`, `hoc-code/src/CodeDream.HocCode/Program.cs:26-34` |
| `LienKet/` | `QldtClient`, `LocMang`, `QuyenMuc`, `BaiTichHop`, `TienDoBaiTichHop` | Gọi QLĐT; lọc mạng; quyền chương theo khoá học (giữ 60 s); API tích hợp cho QLĐT | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:61-116`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18`, `hoc-code/src/CodeDream.HocCode/Program.cs:522-539` |
| `DeThi/` | `DeThiEndpoints`, `DeThiDichVu`, `DeThiStore` | Đề thi / bài kiểm tra có giờ | `hoc-code/src/CodeDream.HocCode/Program.cs:77-79`, `hoc-code/src/CodeDream.HocCode/Program.cs:405` |
| `SoanBai/` | `SoanBaiEndpoints`, `SoanBaiStore` | Thầy cô sửa/thêm bài, test ẩn, lời giải mẫu | `hoc-code/src/CodeDream.HocCode/Program.cs:39-45`, `hoc-code/src/CodeDream.HocCode/Program.cs:404` |
| `PhieuLuu/` | `PhieuLuuEndpoints`, `PhieuLuuStore`, `luat_choi.py` | Trò chơi "Robo phiêu lưu" | `hoc-code/src/CodeDream.HocCode/Program.cs:48-52`, `hoc-code/src/CodeDream.HocCode/Program.cs:403` |
| `ThuThach/` | `ThuThachStore`, `ThuThachDichVu` | Thử thách mỗi ngày | `hoc-code/src/CodeDream.HocCode/Program.cs:71-72` |
| `Services/` | `BaiHocStore`, `GoiYSoanSan`, `ThuongHieu` (`TrangTheoThuongHieu`) | Nạp kho bài, gợi ý soạn sẵn, chèn tên thương hiệu và phiên bản js/css | `hoc-code/src/CodeDream.HocCode/Program.cs:46`, `hoc-code/src/CodeDream.HocCode/Program.cs:189-203` |
| `KiemThu/` | `KiemThuRunner`, `bo-kiem-thu.json`, `bai-kiem-thu.json` | Bộ kiểm thử chất lượng Robo (chạy `dotnet run -- kiem-thu`) | `hoc-code/src/CodeDream.HocCode/Program.cs:96-104` |
| `Models/` | `BaiHoc`, `ChuongHoc`… | Kiểu dữ liệu bài học | `hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:6`, `hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:42` |

**Chuỗi middleware (Đã làm, theo thứ tự)**

| # | Bước | Hành vi | Nguồn |
| --- | --- | --- | --- |
| 1 | Tìm IP thật | Đổi IP theo `X-Forwarded-For` (Funnel) hoặc `CF-Connecting-IP` (Cloudflare); nguồn Internet chưa bật → 403 | `hoc-code/src/CodeDream.HocCode/Program.cs:109-127` |
| 2 | Lọc mạng | `TruyCap:ChiTailscale` (mặc định bật): chỉ loopback, Tailscale, và LAN nếu `ChoCungWifi` | `hoc-code/src/CodeDream.HocCode/Program.cs:129-142`, `hoc-code/src/CodeDream.HocCode/appsettings.json:11` |
| 3 | Cookie ẩn danh | Cookie `CookieAnDanh` (GUID) 365 ngày, khoá phiên Robo khi chưa có tài khoản | `hoc-code/src/CodeDream.HocCode/Program.cs:145-154` |
| 4 | Xác thực cookie | `UseAuthentication` (cookie HttpOnly, SameSite=Lax, trượt hạn; API trả 401/403 thay vì chuyển hướng) | `hoc-code/src/CodeDream.HocCode/Program.cs:83-92`, `hoc-code/src/CodeDream.HocCode/Program.cs:156` |
| 5 | Bắt đăng nhập | Danh sách đường dẫn không cần đăng nhập (gồm 4 API tích hợp tự kiểm khoá); `/api/*` → 401, trang → `/dang-nhap.html?tiep=` | `hoc-code/src/CodeDream.HocCode/Program.cs:160-187` |
| 6 | Trang theo thương hiệu | Thay `{{THUONG_HIEU}}`, `Cache-Control: no-cache` | `hoc-code/src/CodeDream.HocCode/Program.cs:189-203` |
| 7 | Chưa tải được quyền chương | `ChuaTaiDuocQuyenException` → 503 | `hoc-code/src/CodeDream.HocCode/Program.cs:206-214` |
| 8 | js/css có phiên bản | `/v/<phiên bản>/x.js` giữ 1 năm | `hoc-code/src/CodeDream.HocCode/Program.cs:218-240` |
| 9 | Route `/api` | `MapGroup("/api")` + `MapHoiDap`, `MapPhieuLuu`, `MapSoanBai`, `MapDeThi` | `hoc-code/src/CodeDream.HocCode/Program.cs:242`, `hoc-code/src/CodeDream.HocCode/Program.cs:402-405` |

Phụ thuộc giữa thành phần (mũi tên = "dùng"):

```mermaid
flowchart LR
  EP["Endpoints: Program.cs, HoiDapEndpoints, DeThiEndpoints, SoanBaiEndpoints, PhieuLuuEndpoints"]
  EP --> HDS["HoiDapService"] --> HDST["HoiDapStore"]
  HDS --> QC["QldtClient"]
  EP --> QM["QuyenMuc"] --> QC
  EP --> TDL["TienDoLopService"] --> QC
  TDL --> BNS["BaiNopStore"]
  EP --> CB["ChamBai"] --> BCC["BoChayCode"]
  BCC --> HD["HopDocker"]
  BCC --> MS["MaySql"]
  EP --> TGS["TroGiangService"] --> PB["PromptBuilder"]
  TGS --> KT["KiemTraDapAn"]
  TGS --> PS["PhienStore"]
  TGS --> PR["ProviderRegistry"] --> PV["GeminiProvider / ClaudeProvider / OpenAiCompatProvider"] --> KP["KeyPool"]
  EP --> DT["DeThiDichVu"] --> QC
```

Số route: 78 lời gọi `Map*` trong 5 file (đếm bằng `grep` trên `hoc-code/src`). Danh sách đầy đủ ở [07-dac-ta-api.md](07-dac-ta-api.md).

### 4.2 QLĐT (`qldt/src`)

| Dự án / thư mục | Thành phần chính | Vai trò | Nguồn |
| --- | --- | --- | --- |
| `CodeDream.Api/Program.cs` | Nạp `.env`, tạo DB nếu chưa có, migrate, seed vai trò + admin; Data Protection; CORS; hai dịch vụ nền | Điểm vào; `dotnet run -- seed [--giu]` nạp dữ liệu mẫu | `qldt/src/CodeDream.Api/Program.cs:8-58` |
| `Endpoints/` (25 file) | `Routes.MapAppEndpoints` gắn mọi nhóm dưới `/api/v1` + `/health`; CRM chỉ khi `TinhNang.Sale` (đang `false`) | Khai báo route + bộ lọc quyền | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:8-44`, `qldt/src/CodeDream.Shared/TinhNang.cs:7` |
| `Infrastructure/Auth.cs` | `TokenService` (JWT HS256, `Issuer = codedream-qldt`), `RequireLogin`, `Can(module, action)`, `RequireRole(...)` (thuộc ít nhất một vai trò liệt kê; 57 lần dùng trong `Endpoints/`, ví dụ nhóm chỉ Admin) | Xác thực: nạp lại người dùng + vai trò từ CSDL mỗi yêu cầu, chặn tài khoản không active | `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:12-43`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:62-89`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:91-98`, `qldt/src/CodeDream.Api/Endpoints/BacGiaoVienEndpoints.cs:15` |
| `Infrastructure/PhamVi.cs` | Phạm vi dữ liệu theo lớp/buổi; `AddAnLuongJson` ẩn đơn giá lương, học phí khỏi JSON | Phân quyền theo dữ liệu | `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:14`, `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:90`, `qldt/src/CodeDream.Api/Program.cs:27` |
| `Infrastructure/AppConfig.cs` | Đọc biến môi trường / `.env` (thứ tự: `ENV_FILE`, `.env` thư mục chạy, `.env` cạnh csproj) | Cấu hình; chặn khởi động khi `JWT_SECRET` còn ô mẫu | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:60-116` |
| `Infrastructure/Api.cs` | `ErrorMiddleware`, khuôn `{success, data}` / `{success:false, message}` | Chuẩn phản hồi và lỗi | `qldt/src/CodeDream.Api/Infrastructure/Api.cs:35` |
| `Data/AppDb.cs`, `Data/NhatKy.cs` | DbContext 44 `DbSet`, xoá mềm, tự ghi nhật ký thao tác khi `SaveChanges`; 38 migration | Truy cập dữ liệu | `qldt/src/CodeDream.Api/Data/AppDb.cs:20-63` (DbSet), `qldt/src/CodeDream.Api/Data/AppDb.cs:729-730` (lọc `DeletedAt == null`), `qldt/src/CodeDream.Api/Data/AppDb.cs:764-778` (ghi nhật ký trong `SaveChanges`), `qldt/src/CodeDream.Api/Data/AppDb.cs:799` (xoá → gán `DeletedAt`), `qldt/src/CodeDream.Api/Data/NhatKy.cs:17` |
| `Services/` (58 file) | Nghiệp vụ; `HocCodeClient`, `MucHocCodeService` (gọi web học code), `ZaloService`, `DriveLuuTruService`, `NhacTuDongNen`, `HangDoiDriveNen` | Nghiệp vụ và tích hợp ra ngoài | `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:33-34`, `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:9-11` |
| `Endpoints/TichHopHocCodeEndpoints.cs` | Nhóm `/tich-hop/hoc-code` (bộ lọc khoá `TICH_HOP_HOC_CODE_KEY`, so thời gian hằng) | API cho web học code và lớp online | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:48-60` |
| `Endpoints/TichHopTuyenSinhEndpoints.cs` | Nhóm `/tich-hop/tuyen-sinh` (khoá `TICH_HOP_TUYEN_SINH_KEY`), không phụ thuộc cờ Sale | API cho web tuyển sinh | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:12-18`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:53-64` |
| `CodeDream.Shared` | Thực thể EF, DTO, hằng số vai trò/quyền, cờ tính năng, cấu hình JSON | Dùng chung API ↔ giao diện | `qldt/src/CodeDream.Shared/TinhNang.cs:1-8` |
| `CodeDream.Ui` | Razor Class Library (`Microsoft.AspNetCore.Components.Web` 10.0.2): trang, component, `ApiClient`, `AuthState` | Toàn bộ giao diện, dùng chung web + app | `qldt/src/CodeDream.Ui/CodeDream.Ui.csproj:14` |
| `CodeDream.Web` | Vỏ Blazor WebAssembly, `ITokenStore = LocalStorageTokenStore` | Web QLĐT | `qldt/src/CodeDream.Web/Program.cs:6-19` |
| `CodeDream.Mobile` | Vỏ MAUI, `ITokenStore = SecureTokenStore` | App di động | `qldt/src/CodeDream.Mobile/MauiProgram.cs:12-29` |

```mermaid
flowchart LR
  subgraph CL["Client (cùng CodeDream.Ui)"]
    W["CodeDream.Web (WASM, localStorage)"]
    M["CodeDream.Mobile (MAUI, SecureStorage)"]
  end
  W -- "Bearer JWT" --> EP
  M -- "Bearer JWT" --> EP
  subgraph API["CodeDream.Api"]
    MW["ErrorMiddleware + CORS"] --> EP["Endpoints/*: RequireLogin, Can, RequireRole, PhamVi"]
    TH["Nhóm tich-hop: bộ lọc X-Tich-Hop-Key"]
    EP --> SV["Services/*"]
    TH --> SV
    SV --> DB["AppDb (EF Core) + NhatKy"]
    BG["NhacTuDongNen 1 phút, HangDoiDriveNen 30 s"] --> SV
  end
  DB --> PG[("PostgreSQL")]
  SV --> HCX["Web học code"]
  SV --> ZL["Zalo"]
  SV --> GDR["Google Drive"]
```

Số route: 252 lời gọi `Map*` trong `qldt/src/CodeDream.Api` (gồm `/health`; nhóm CRM chỉ đăng ký khi bật cờ Sale). Danh sách: [07-dac-ta-api.md](07-dac-ta-api.md); quyền theo vai trò: [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md).

### 4.3 Lớp học online (`hoc-online/src/CodeDream.HocOnline`)

| Thư mục | Thành phần chính | Vai trò | Nguồn |
| --- | --- | --- | --- |
| `Program.cs` | DI, Data Protection (`{ThuMucDuLieu}/khoa-cookie`), cookie, ForwardedHeaders, ProblemDetails, `Permissions-Policy`, bắt đăng nhập, chống CSRF, file tĩnh | Điểm vào; dừng khởi động ngoài Development nếu khoá LiveKit là khoá thử | `hoc-online/src/CodeDream.HocOnline/Program.cs:13-130`, `hoc-online/src/CodeDream.HocOnline/Program.cs:147`, `hoc-online/src/CodeDream.HocOnline/Program.cs:155`, `hoc-online/src/CodeDream.HocOnline/Program.cs:179-194`, `hoc-online/src/CodeDream.HocOnline/Program.cs:249-252` |
| `CauHinh/` | `BiMat` (nạp `bi-mat.json` + `bi-mat.{môi trường}.json`) | Khoá bí mật ngoài git | `hoc-online/src/CodeDream.HocOnline/Program.cs:16` |
| `DangNhap/` | `DangNhapEndpoints`, `NguoiDung`, `GioiHan` | Đăng nhập qua QLĐT; vai trò `quan-tri`/`thay-co`/`hoc-sinh`; chặn dò mật khẩu 30/IP, 10/tài khoản, 10 phút | `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:9-17`, `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13` |
| `Qldt/` | `QldtClient` (bộ đệm `GiuBoNhoGiay`), gọi `/tich-hop/hoc-code/*` | Danh tính, lớp, lịch, điểm danh, giờ vào lớp | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:96-142` |
| `LiveKit/` | `MaTruyCap` (JWT HS256), `QuanTriPhong` (RoomService, Egress) | Cấp mã vào phòng, quản trị phòng, ghi hình | `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:31-50`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:28-46` |
| `Lop/` | `LopEndpoints*`, `DieuPhoiLop` (`QuyenLop`, `LopTruyCap`), `TrangThaiLop`, `DongHoLop`, `LichHoc`, `DiemDanhLop`, `VaoLopGv`, `ChatLop`, `BangTrang`, `KhoGhiHinh`, `ThuMucLop`, `GiamSatThietBi`, `CheDoThu` | Toàn bộ nghiệp vụ lớp; trạng thái lớp đang học (`KhoTrangThaiLop`, singleton, `ConcurrentDictionary` trong bộ nhớ) | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:64-82`, `hoc-online/src/CodeDream.HocOnline/Program.cs:48-57`, `hoc-online/src/CodeDream.HocOnline/Program.cs:84-88`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:179-184` |
| `NhanDien/` | `DieuPhoiAi`, `HopNhatAi`, `KhoAi`, `BaoChatAi`, `TuKhoaAi`, `PhucVuNenSan`, `NhanDienEndpoints` | Giám sát AI phía máy chủ: kiểm hợp lệ, hợp nhất nhãn, cảnh báo, ảnh bằng chứng, dọn dẹp | `hoc-online/src/CodeDream.HocOnline/Program.cs:32-44` |
| `wwwroot/` | `giam-sat-ai.js`, `nhan-dien/worker-*`, trang học sinh / người dạy | Chạy mô hình AI trong trình duyệt học sinh | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:1-15` |

Dịch vụ nền (Đã làm): `DieuPhoiAi`, `DonDepNhanDien`, `DongHoLop` (`hoc-online/src/CodeDream.HocOnline/Program.cs:42-44`, `hoc-online/src/CodeDream.HocOnline/Program.cs:87-88`).

```mermaid
flowchart LR
  subgraph TRD["Trình duyệt học sinh"]
    GS["giam-sat-ai.js"] --> WM["worker-man-hinh.mjs: MobileCLIP-S0 + PP-OCR (onnxruntime-web)"]
    GS --> WC["worker-cam.js: MediaPipe"]
    LC["livekit-client"]
  end
  GS -- "nhãn + số (JSON); ảnh chỉ khi canAnh" --> NE["NhanDienEndpoints"]
  NE --> DA["DieuPhoiAi"] --> HN["HopNhatAi"]
  DA --> KA["KhoAi: cảnh báo, bằng chứng"]
  DA -- "SendData 'ai', 'ai-canh-bao' (qua DieuPhoiLop.Gui)" --> QTP["QuanTriPhong"]
  LE["LopEndpoints"] --> QL2["QuyenLop"] --> QCL["QldtClient"]
  LE --> MT["MaTruyCap"]
  LE --> DPL["DieuPhoiLop"] --> QTP
  DHL["DongHoLop"] --> DDL["DiemDanhLop"] --> QCL
  DHL --> VLG["VaoLopGv"] --> QCL
  QTP --> LKS["LiveKit"]
  LC --> LKS
```

Nguồn sơ đồ gửi dữ liệu AI: `DieuPhoiAi` gửi topic `ai-canh-bao`, `ai` (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:398`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:718`) qua `DieuPhoiLop.Gui` (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:672-680`), rồi `QuanTriPhong.GuiDuLieu` gọi Twirp `SendData` (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:132`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:70-71`).

Số route: 56 lời gọi `Map{Get,Post,Put,Delete}` và 1 `MapMethods` (PUT/POST `/api/che-do-thu`) (`hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:80`).

### 4.4 Tích hợp giữa các hệ thống

| Chiều | Đường dẫn | Khoá phía nhận | Nguồn bên nhận |
| --- | --- | --- | --- |
| Web học code, lớp online → QLĐT | `/api/v1/tich-hop/hoc-code/*` (hồ sơ học sinh, lớp người dạy, mật khẩu, tìm tài khoản, lịch buổi, điểm danh, giờ vào lớp, thông báo) | `TICH_HOP_HOC_CODE_KEY` (biến môi trường, đọc mỗi yêu cầu) — **một khoá chung cho cả hai bên gọi** | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:48-60` |
| QLĐT → web học code | `/api/tich-hop/qldt/chuong`, `/api/tich-hop/qldt/bai`, `/api/tich-hop/qldt/tien-do-bai` | `Qldt.KhoaTichHop` trong `api-keys*.json` | `hoc-code/src/CodeDream.HocCode/Program.cs:522-539` |
| Web tuyển sinh → QLĐT | `/api/v1/tich-hop/tuyen-sinh/*` | `TICH_HOP_TUYEN_SINH_KEY` | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:53-64` |
| Web tuyển sinh → web học code | `POST /api/tich-hop/tuyen-sinh/cham` | `TuyenSinh.KhoaTichHop` | `hoc-code/src/CodeDream.HocCode/Program.cs:490-518` |
| QLĐT → lớp online | Không gọi API; chỉ ghi link `{HOC_ONLINE_URL}/lop/{id}` vào lớp | — | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:42`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:78` |

Các route tích hợp của web học code nằm trong danh sách "không cần đăng nhập" nhưng **vẫn đi qua bộ lọc mạng** (bước 1–2 mục 4.1), nên bên gọi phải ở loopback, Tailscale, LAN (khi bật) hoặc qua Funnel/Cloudflare đã bật (`hoc-code/src/CodeDream.HocCode/Program.cs:109-165`). CORS của QLĐT chỉ cho header `Origin, Content-Type, Accept, Authorization`, nên trình duyệt không gọi được nhóm tích hợp xuyên nguồn (`qldt/src/CodeDream.Api/Program.cs:21-26`). Đặc tả từng route: [07-dac-ta-api.md](07-dac-ta-api.md).

## 5. Luồng chính (runtime view)

### 5.1 Đăng nhập web học code / lớp online bằng tài khoản QLĐT

```mermaid
sequenceDiagram
  participant B as Trình duyệt
  participant W as HocCode hoặc HocOnline
  participant Q as QLĐT API
  B->>W: POST /api/dang-nhap {taiKhoan, matKhau}
  W->>W: kiểm bộ đếm sai (bộ nhớ)
  W->>Q: POST /api/v1/auth/login {tai_khoan, mat_khau}
  Q-->>W: JWT + user{id, ho_ten, vai_tros}
  Note over W: Bỏ JWT, chỉ đọc user#59; quy đổi vai trò<br/>admin→quan-tri#59; giao_vien/tro_giang/quan_ly→thay-co#59; hoc_sinh→hoc-sinh#59; khác→403
  W->>Q: GET /api/v1/tich-hop/hoc-code/hoc-sinh/{id} + X-Tich-Hop-Key (nếu học sinh)
  Q-->>W: hoc_vien, lop, muc_hoc_code (404 → 403 "chưa gắn học viên")
  W-->>B: Set-Cookie (HttpOnly, SameSite=Lax)
```

Nguồn: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-52`, `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:11-17`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:68-75`, `hoc-online/src/CodeDream.HocOnline/DangNhap/NguoiDung.cs:9-17`, `hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:11-14`, `qldt/src/CodeDream.Api/Services/AuthService.cs:15-32`. Hạn phiên: web học code 7 ngày trượt (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:52`); lớp online 30 ngày khi "Ghi nhớ", không thì tối đa 12 giờ (`hoc-online/src/CodeDream.HocOnline/DangNhap/DangNhapEndpoints.cs:11-14`).

### 5.2 Nộp bài

```
Trình duyệt ─POST /api/nop─► [lọc mạng] ─► [cookie] ─► QuyenChay.Duoc (có hộp cách ly hoặc loopback, SQL luôn được)
   ─► ChamBai: lấy ví dụ + test ẩn (giải nén .gz)
      ─► BoChayCode: biên dịch (container không mạng, 2 GB RAM, 512 tiến trình) ─► chạy từng test (container RAM MbBoNhoToiDa, 64 tiến trình, 1 CPU)
         hoặc MaySql: tài khoản tạm ─► chạy ─► xoá tài khoản
      ─► so đáp án (token | so-thuc | dong | bang | bang-thu-tu | kiem-tra)
   ─► BaiNopStore: ghi thêm JSONL, fsync ─► trả kết quả
```

Nguồn: `hoc-code/src/CodeDream.HocCode/Program.cs:462`, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:10-11`, `hoc-code/src/CodeDream.HocCode/Services/BaiHocStore.cs:84-85`, `hoc-code/src/CodeDream.HocCode/Services/BaiHocStore.cs:254` (test ẩn `.gz`), `hoc-code/src/CodeDream.HocCode/ChayCode/ChamBai.cs:124-135` (kiểu so đáp án), `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:67-80`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:69-87`. Chi tiết quy tắc chấm: [SRS](03-SRS.md).

### 5.3 Hỏi Robo

```
POST /api/tro-giang/hoi-truc-tiep
 ─► hạn mức (tài khoản, IP) ─► nút Gợi ý? → gợi ý soạn sẵn (0 token)
 ─► tính bậc (máy chủ) ─► chọn nấc Rẻ/Vừa/Mạnh + mức suy nghĩ ─► PromptBuilder
 ─► Provider (mỗi lượt 15 s, cả câu 40 s, lùi Mạnh → Vừa → Rẻ) ─► KiemTraDapAn (đếm dòng code)
 ─► quá nhiều code → coi như lộ
     | không code và ≤ 60 từ → coi như không lộ, bỏ qua model kiểm tra
     | còn lại → model kiểm tra (gọi lỗi / quá hạn → chuyển thầy cô)
 ─► lộ? viết lại 1 lần : chuyển thầy cô ─► lưu phiên (JSONL) ─► trả kết quả
```

Nguồn: `hoc-code/src/CodeDream.HocCode/Program.cs:292`, `hoc-code/src/CodeDream.HocCode/Program.cs:22-23`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:273`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:337-357`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:436-439`, `hoc-code/src/CodeDream.HocCode/appsettings.json:101`, `hoc-code/src/CodeDream.HocCode/appsettings.json:109-110`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-411`, `hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-36`.

### 5.4 Hỏi thầy cô

```
HS ─POST /api/hoi-thay-co─► QLĐT hoc-sinh/{id}: lớp + người dạy ─► HoiDapStore (ghi file tạm rồi đổi tên)
   ─► QLĐT POST /tich-hop/hoc-code/thong-bao cho từng người dạy (lỗi chỉ ghi log)
TC ─GET /api/thay-co/cau-hoi─► QLĐT nguoi-day/{id}/lop (giữ 2 phút) ─► lọc câu hỏi theo lớp
```

Nguồn: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:127-129`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:66-75` (thông báo cho từng người dạy, lỗi chỉ ghi log), `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:80-104`.

### 5.5 Lớp online: vào lớp, giám sát AI, điểm danh

```mermaid
sequenceDiagram
  participant HS as Trình duyệt học sinh
  participant HO as HocOnline
  participant Q as QLĐT API
  participant L as LiveKit
  HS->>HO: vào lớp {lopId}
  HO->>Q: hoc-sinh/{id} (giữ 120 s): lớp có trong danh sách và là lớp online?
  HO->>L: CreateRoom / UpdateRoomMetadata (JWT quản trị 5 phút)
  HO-->>HS: mã vào phòng (≤ 10 phút#59; chỉ phát camera, mic, màn hình)
  HS->>L: WebRTC
  loop mỗi chu kỳ màn hình / camera
    HS->>HS: Worker AI phân loại tại máy
    HS->>HO: POST nhãn + số (không ảnh)
    HO-->>HS: canAnh? (chỉ khi đã tạo cảnh báo)
  end
  HO->>Q: POST /tich-hop/hoc-code/buoi/{id}/diem-danh-online (hàng đợi#59; thử lại 5 s, 15 s, 60 s, rồi 120 s)
  HO->>Q: POST /tich-hop/hoc-code/buoi/{id}/gv-vao-lop (giờ vào lớp người dạy)
```

Nguồn: `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:64-82`, `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:31-41`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:28-46`, `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:3-9`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:287-294` (lịch thử lại), `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:462-468` (hàng đợi theo buổi), `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14` (giữ 120 s), `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:132-142`.

Ngoài giám sát AI, khi người dạy kiểm tra đột xuất, trình duyệt học sinh gửi ảnh JPEG màn hình hoặc camera (≤ 3 MB) lên `POST /api/lop/{id}/anh`, máy chủ lưu `du-lieu/anh/{lop}` (`hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:55`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:197-213`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:5-12`). Ghi hình buổi học là file MP4 do Egress ghi (`hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:9-10`).

### 5.6 QLĐT nhắc bài tập về nhà qua Zalo

```
NhacTuDongNen (chờ 30 s sau khởi động, rồi mỗi 1 phút; tắt bằng NHAC_TU_DONG_TAT)
 ─► NhacTuDongService ─► HocCodeClient: POST {HOC_CODE_URL}/api/tich-hop/qldt/tien-do-bai (10 s)
 ─► ZaloService: Open API gửi tin tới phụ huynh / học sinh, link {HOC_CODE_PUBLIC_URL}/bai.html?id=...
```

Nguồn: `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:5-26`, `qldt/src/CodeDream.Api/Services/HocCodeClient.cs:33-34`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:27-30`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79-80`.

### 5.7 Web tuyển sinh

```
Web tuyển sinh ─POST /api/tich-hop/tuyen-sinh/cham (X-Tich-Hop-Key)─► HocCode: chỉ Python/C++, 1–30 test; chỉ chấm khi có hộp cách ly, trừ khi bật TuyenSinh.ChoChamKhongCachLy
Web tuyển sinh ─POST /api/v1/tich-hop/tuyen-sinh/lead (X-Tich-Hop-Key)─► QLĐT: tạo / cập nhật lead (nguồn WebTest)
Web tuyển sinh ─GET/PUT /api/v1/tich-hop/tuyen-sinh/lead...─► QLĐT: nhân viên tư vấn xem / cập nhật lead
```

Nguồn: `hoc-code/src/CodeDream.HocCode/Program.cs:490-518`, `hoc-code/src/CodeDream.HocCode/Program.cs:499-506`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:12-18`. Phía gọi không có mã trong repo: ⚠️ Cần xác nhận: web tuyển sinh gọi những route nào, đăng nhập nhân viên tư vấn bằng gì, chạy ở đâu và đi vào web học code qua đường mạng nào (bộ lọc Tailscale chặn IP ngoài)?

## 6. Góc nhìn triển khai

### 6.1 Các cách chạy

| Cách | Dùng khi | Tiến trình được bật | Nguồn |
| --- | --- | --- | --- |
| `run.ps1` / `run.sh` → `scripts/codedream.py chay [--thuong-hieu codedream|deepcode]` | Máy làm việc, máy mới | `cai` (kiểm máy, file cấu hình, PostgreSQL compose, khoá tích hợp, image chấm bài, `dotnet build`, tải mô hình AI) rồi LiveKit (nếu Docker chạy) và `api` → `web` → `hoc` → `online` bằng `dotnet run`; Ctrl+C tắt tất cả | `scripts/codedream.py:1049-1062`, `scripts/codedream.py:915-943`, `scripts/codedream.py:1248-1258` |
| `hoc-code/trien-khai/cai-dat-windows.ps1` + `chay-server.ps1` | Máy chủ Windows 10/11 | Tác vụ "CodeDream server" chạy khi người dùng đăng nhập; **một thương hiệu mỗi lúc** (dừng mọi cổng của cả hai thương hiệu trước); API và web học code chạy bản Release, web QLĐT chạy `dotnet run`, lớp online chỉ khi có `bi-mat*.json` + bản Release | `hoc-code/trien-khai/cai-dat-windows.ps1:162-166`, `hoc-code/trien-khai/chay-server.ps1:25-33`, `hoc-code/trien-khai/chay-server.ps1:42-90` |
| `hoc-code/trien-khai/cai-dat-linux.sh` | Ubuntu 22.04/24.04 hoặc WSL2 | systemd `codedream-qldt`, `codedream-hoc-code` (`Restart=always`); DeepCode thêm hai dịch vụ chạy song song; `codedream-tunnel` nếu dùng Cloudflare. **Không** có dịch vụ cho web QLĐT, lớp online, LiveKit | `hoc-code/trien-khai/cai-dat-linux.sh:2`, `hoc-code/trien-khai/cai-dat-linux.sh:130-222`, `hoc-code/trien-khai/cai-dat-linux.sh:247-266` |

### 6.2 Máy chủ Windows (theo `cai-dat-windows.ps1` + `chay-server.ps1`)

```mermaid
flowchart TB
  subgraph WIN["Máy chủ trung tâm Windows"]
    T["Tác vụ 'CodeDream server' khi đăng nhập"] --> CS["chay-server.ps1 -ThuongHieu"]
    CS --> A["QLĐT API Release :8080 / :4080 (tường lửa chặn từ ngoài)"]
    CS --> H["Web học code Release :3100 / :4100 (tường lửa: chỉ 100.64.0.0/10)"]
    CS --> W["Web QLĐT dotnet run localhost:3000 / :4000"]
    CS --> O["Lớp online Release :3300 / :4300"]
    CS --> CF["cloudflared (khi -Cloudflare)"]
    PG[("PostgreSQL 16 :5432 (tường lửa chặn từ ngoài)")]
    DK["Docker Desktop: codedream-cham:1, volume codedream-cache"]
    TS["Tailscale (Funnel 3100 khi -Funnel)"]
    SSH["Đường hầm SSH + egress (compose.vps.yaml)"]
  end
  VPS["VPS: LiveKit + redis (theo README hoc-online)"]
  A --> PG
  H --> A
  O --> A
  H --> DK
  SSH --> VPS
  CF -- "tên miền → 127.0.0.1:3100, 4100, 3300, 7880" --> H
```

| Hạng mục | Nội dung | Nguồn |
| --- | --- | --- |
| Tường lửa | 3100 và 4100 chỉ cho `100.64.0.0/10`; chặn 8080, 4080, 5432 từ ngoài. Không có luật cho 3000, 4000, 3300, 4300, 7880–7882 | `hoc-code/trien-khai/cai-dat-windows.ps1:148-159` |
| Cloudflare Tunnel | `<tên miền>`, `codedream.<tên miền>` → 3100; `deepcode.<tên miền>` → 4100; `online.<tên miền>` → 3300; `livekit.<tên miền>` → 7880; còn lại 404 | `hoc-code/trien-khai/cai-dat-windows.ps1:196-207` |
| Funnel | `tailscale funnel --bg 3100`; DeepCode không dùng Funnel | `hoc-code/trien-khai/cai-dat-windows.ps1:177-186`, `hoc-code/trien-khai/chay-server.ps1:59` |
| Khoá tích hợp | `chay-server.ps1` đọc `Qldt.KhoaTichHop` từ `api-keys*.json` rồi đặt `TICH_HOP_HOC_CODE_KEY` cho API | `hoc-code/trien-khai/chay-server.ps1:66-68` |
| Log | `hoc-code/trien-khai/log/<tên>.log` và `<tên>-loi.log`, ghi đè mỗi lần bật | `hoc-code/trien-khai/chay-server.ps1:49-52` |
| LiveKit | Script không tự bật LiveKit; chú thích nói LiveKit chạy trên VPS, máy chủ giữ đường hầm SSH | `hoc-code/trien-khai/chay-server.ps1:82-83`, `hoc-online/livekit/compose.vps.yaml:1-7` |

⚠️ Cần xác nhận: máy chủ thật hiện chạy theo cách nào (Windows tác vụ, Linux systemd hay `scripts/codedream.py chay` trên máy Mac như `hoc-online/README.md:154-157` mô tả), LiveKit có đang chạy trên VPS Oracle Cloud Singapore như `hoc-online/README.md:161` ghi không?

⚠️ Cần xác nhận: web QLĐT gọi API theo `ApiUrl = http://localhost:8080/api/v1` (`qldt/src/CodeDream.Web/wwwroot/appsettings.json:2`) và tường lửa chặn 8080 từ ngoài (`hoc-code/trien-khai/cai-dat-windows.ps1:154`); `chay-server.ps1` còn cho web QLĐT chỉ nghe `http://localhost:<cổng>` (`hoc-code/trien-khai/chay-server.ps1:77`). Nhân viên ở máy khác dùng web QLĐT bằng đường nào (đổi `ApiUrl` khi triển khai, reverse proxy...)?

Cài đặt, sao lưu và xử lý sự cố: [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md).

## 7. Khái niệm xuyên suốt

| Khái niệm | HocCode | QLĐT | HocOnline |
| --- | --- | --- | --- |
| Xác thực | Cookie do web cấp sau khi QLĐT xác nhận mật khẩu; claim `NameIdentifier`, họ tên, `vai_tro`, `hoc_vien_id` (`hoc-code/src/CodeDream.HocCode/Program.cs:83-92`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:50-52`) | JWT HS256 Bearer, mặc định 24 giờ, không kiểm issuer/audience, `ClockSkew = 0`; vai trò nạp lại từ CSDL mỗi yêu cầu (`qldt/src/CodeDream.Api/Infrastructure/Auth.cs:16-43`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:62-80`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:73`) | Cookie `hoc-online-<thương hiệu>`, `SecurePolicy = SameAsRequest`, khoá ký lưu đĩa (`hoc-online/src/CodeDream.HocOnline/Program.cs:91-105`) |
| Phân quyền | Kiểm trong service theo vai trò + dữ liệu lớp lấy từ QLĐT (bộ đệm 60 s / 2 phút) (`hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:96`) | Bộ lọc `RequireLogin`, `Can(module, action)`, `RequireRole(...)`, phạm vi dữ liệu `PhamVi` (`qldt/src/CodeDream.Api/Infrastructure/Auth.cs:62-89`, `qldt/src/CodeDream.Api/Infrastructure/Auth.cs:91-98`, `qldt/src/CodeDream.Api/Infrastructure/PhamVi.cs:14`) | `QuyenLop.KiemTra`: lớp có trong danh sách QLĐT và là lớp online (`hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:69-82`) |
| Xác thực máy ↔ máy | Header `X-Tich-Hop-Key`, khoá đọc một lần lúc khởi động (`hoc-code/src/CodeDream.HocCode/Program.cs:26`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:125-130`) | `X-Tich-Hop-Key` so bằng `CryptographicOperations.FixedTimeEquals`, đọc biến môi trường mỗi yêu cầu (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:50-58`) | Khoá đọc lại cấu hình mỗi lần gọi (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:104-105`) |
| Lưu trữ | File JSON/JSONL; `hoi-dap.json` ghi file tạm rồi đổi tên; bài nộp ghi thêm + `fsync` (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:127-129`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:81-87`) | PostgreSQL qua EF Core, xoá mềm, nhật ký thao tác tự ghi (`qldt/src/CodeDream.Api/Data/AppDb.cs:729-730`, `qldt/src/CodeDream.Api/Data/AppDb.cs:764-778`, `qldt/src/CodeDream.Api/Data/AppDb.cs:799`) | File JSON/JSONL/JPEG + trạng thái lớp trong bộ nhớ (`hoc-online/src/CodeDream.HocOnline/Program.cs:20`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:179-184`) |
| Bí mật | `api-keys.json` / `api-keys.deepcode.json` (ngoài git) (`hoc-code/src/CodeDream.HocCode/Program.cs:26`) | `.env` / `.env.deepcode`; bí mật Google Drive mã hoá Data Protection, Windows bọc thêm DPAPI (`qldt/src/CodeDream.Api/Program.cs:32-37`) | `bi-mat.json` / `bi-mat.DeepCode.json` hoặc biến `Qldt__*`, `LiveKit__*` (`hoc-online/src/CodeDream.HocOnline/Program.cs:16`, `scripts/codedream.py:928-937`) |
| Lỗi | JSON `{ "loi": "..." }` tiếng Việt (`hoc-code/src/CodeDream.HocCode/Program.cs:177`, `hoc-code/src/CodeDream.HocCode/Program.cs:212`) | `{ success:false, message }` qua `ErrorMiddleware` (`qldt/src/CodeDream.Api/Infrastructure/Api.cs:35`) | ProblemDetails `{title}` tiếng Việt (`hoc-online/src/CodeDream.HocOnline/Program.cs:131`) |
| Đồng thời | Khoá theo tài khoản (`BaiNopStore`), semaphore lượt chạy code (`hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:69`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:19-32`) | Pool kết nối tối đa 25 (`qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:95`) | Hàng đợi điểm danh theo buổi (một `SemaphoreSlim` mỗi buổi) (`hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:462-468`); thử lại 5 s/15 s/60 s/120 s (`hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:287-294`) |
| Ghi log | `ILogger` mặc định ra console; khi chạy bằng script thì ghi file (`scripts/codedream.py:1062-1070`, `hoc-code/trien-khai/chay-server.ps1:49-52`) | như cột trái | như cột trái |
| HTTPS | Không có `UseHttpsRedirection`/`UseHsts` trong cả ba ứng dụng; HTTPS chỉ có khi đi qua Funnel / Cloudflare Tunnel (`hoc-code/src/CodeDream.HocCode/Program.cs:104-243`, `qldt/src/CodeDream.Api/Program.cs:55-58`, `hoc-online/src/CodeDream.HocOnline/Program.cs:129`) | | |

## 8. Quyết định kiến trúc

### 8.1 ADR đã có

| ADR | Quyết định | Trạng thái | Còn khớp code? |
| --- | --- | --- | --- |
| [ADR-0001](adr/0001-dung-tai-khoan-qldt.md) | Dùng tài khoản và vai trò của QLĐT | Đã chấp nhận | Khớp; ADR ghi "mở rộng cho lớp học online bởi ADR-0013" (`docs/adr/0001-dung-tai-khoan-qldt.md:3`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`) |
| [ADR-0002](adr/0002-robo-khong-giu-loi-giai.md) | Robo không có lời giải; kiểm tra lộ trước khi hiển thị | Đã chấp nhận | Khớp (`hoc-code/src/CodeDream.HocCode/TroGiang/KiemTraDapAn.cs:9-36`) |
| [ADR-0003](adr/0003-luu-file-json.md) | Lưu dữ liệu nghiệp vụ web học code bằng file JSON/JSONL | Đã chấp nhận | Khớp cho HocCode; HocOnline cũng lưu file nhưng không có ADR riêng |
| [ADR-0004](adr/0004-hop-cach-ly-docker.md) | Chạy code học sinh trong container không mạng | Đã chấp nhận | Khớp (`hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:67-68`) |
| [ADR-0005](adr/0005-nhieu-nha-cung-cap-ai-3-nac.md) | Nhiều nhà cung cấp AI, 3 nấc model | Đã chấp nhận | Khớp (`hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:37-43`) |
| [ADR-0006](adr/0006-truy-cap-qua-tailscale.md) | Không mở ra Internet; học sinh ở xa vào qua Tailscale | Đã chấp nhận; phần "không mở ra Internet" được nới bởi ADR-0010 (`docs/adr/0006-truy-cap-qua-tailscale.md:3`) | Khớp sau khi đọc cùng ADR-0010 |
| [ADR-0007](adr/0007-web-deepcode-cung-ma-nguon.md) | DeepCode là nhánh `deepcode` | Bị thay thế bởi ADR-0008 | — |
| [ADR-0008](adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md) | Một repo, thương hiệu bằng cấu hình | Đã chấp nhận (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:3`) | ADR đã ghi lớp online (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:27`) và dịch vụ tự bật theo code hiện tại (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:44-46`). Lệch một phần: xem Vấn đề mở số 3, 6 |
| [ADR-0009](adr/0009-monorepo-ba-he-thong.md) | Monorepo ba hệ thống và một bộ tài liệu chung ở `docs/` | Đã chấp nhận cho phần đã commit; phần chuyển tài liệu chưa commit (`docs/adr/0009-monorepo-ba-he-thong.md:3`) | Khớp cấu trúc thư mục (`CodeDream.slnx:2-16`) |
| [ADR-0010](adr/0010-mo-internet-qua-funnel-cloudflare.md) | Mở web học code ra Internet qua Funnel / Cloudflare Tunnel, mặc định tắt | Đã chấp nhận (`docs/adr/0010-mo-internet-qua-funnel-cloudflare.md:3`) | Khớp (`hoc-code/src/CodeDream.HocCode/Program.cs:109-127`) |
| [ADR-0011](adr/0011-hoc-online-dung-livekit.md) | Lớp học online dùng LiveKit tự cài | Đã chấp nhận (`docs/adr/0011-hoc-online-dung-livekit.md:3`) | Khớp (`hoc-online/livekit/livekit.yaml:16-19`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:28-46`) |
| [ADR-0012](adr/0012-giam-sat-ai-trong-trinh-duyet.md) | Giám sát AI chạy trong trình duyệt học sinh | Đã chấp nhận (`docs/adr/0012-giam-sat-ai-trong-trinh-duyet.md:3`) | Khớp (`hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`) |
| [ADR-0013](adr/0013-hoc-online-xac-thuc-qldt.md) | Lớp học online xác thực bằng tài khoản QLĐT | Đã chấp nhận (`docs/adr/0013-hoc-online-xac-thuc-qldt.md:3`) | Khớp (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`) |
| [ADR-0014](adr/0014-khoa-tich-hop-may-chu.md) | Tích hợp máy chủ ↔ máy chủ bằng khoá chung `X-Tich-Hop-Key`; lớp online dùng chung khoá web học code | Đã chấp nhận (`docs/adr/0014-khoa-tich-hop-may-chu.md:3-4`) | Khớp (`qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:50-58`) |

### 8.2 Quyết định có trong code nhưng chưa có ADR (Đề xuất viết ADR)

| # | Quyết định (Đã làm trong code) | Nguồn | Đề xuất |
| --- | --- | --- | --- |
| 1 | QLĐT dùng PostgreSQL + EF Core, migration tự chạy lúc khởi động | `qldt/src/CodeDream.Api/Program.cs:11`, `qldt/src/CodeDream.Api/Program.cs:41-45` | Viết ADR |
| 2 | Web QLĐT là Blazor WebAssembly, app là MAUI Blazor Hybrid, chung thư viện `CodeDream.Ui` | `qldt/src/CodeDream.Web/Program.cs:17`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:21` | Viết ADR |
| 3 | Lớp online lưu file, không CSDL | `hoc-online/src/CodeDream.HocOnline/Program.cs:20` | Viết ADR |

## 9. Công nghệ

| Công nghệ | Phiên bản (theo file trong repo) | Dùng ở | Nguồn |
| --- | --- | --- | --- |
| .NET SDK / ASP.NET Core | SDK 10.0.100, `net10.0` | Mọi dự án | `global.json:3`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:4`, `hoc-online/src/CodeDream.HocOnline/CodeDream.HocOnline.csproj:4` |
| Blazor WebAssembly | `Microsoft.AspNetCore.Components.WebAssembly` 10.0.2 | Web QLĐT | `qldt/src/CodeDream.Web/CodeDream.Web.csproj:12` |
| .NET MAUI Blazor Hybrid | `net10.0-android;net10.0-ios` (Android ≥ 24, iOS ≥ 15) | App QLĐT | `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:4`, `qldt/src/CodeDream.Mobile/CodeDream.Mobile.csproj:16-17` |
| PostgreSQL + EF Core | `postgres:16-alpine`; Npgsql EF Core 10.0.3 | QLĐT | `compose.yaml:10`, `qldt/src/CodeDream.Api/CodeDream.Api.csproj:15` |
| MySQL | `MySqlConnector` 3.0.0, `mysqld` trên máy chủ | Chấm bài SQL | `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:11`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:108-109` |
| Docker | image `ubuntu:24.04` → `codedream-cham:1` | Hộp cách ly | `hoc-code/trien-khai/docker/Dockerfile:4` |
| LiveKit | server v1.13.11, egress v1.14.1, redis 7.4; `livekit-client` 2.23.0 trong trình duyệt | Lớp online | `hoc-online/livekit/compose.yaml:13`, `hoc-online/livekit/compose.yaml:19`, `hoc-online/livekit/compose.yaml:34`, `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.html:127`, `hoc-online/src/CodeDream.HocOnline/wwwroot/giao-vien.html:191` |
| ONNX trong trình duyệt | onnxruntime-web 1.31.1; mô hình `mobileclip-s0-fp16+ppocrv4-det544` | Giám sát AI màn hình | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:13-15` |
| MediaPipe tasks-vision | 1.2.2 | Giám sát AI camera | `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:12` |
| Pyodide | 0.26.4 (CDN jsDelivr) | Chạy Python trong trình duyệt | `hoc-code/src/CodeDream.HocCode/wwwroot/python-worker.js:3` |
| Monaco Editor | 0.52.2 (CDN cdnjs) | Trình soạn code | `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:6-7` |
| SDK Anthropic | 13.4.0 | Robo | `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:10` |
| BCrypt, JWT | BCrypt.Net-Next 4.2.0; `Microsoft.IdentityModel.JsonWebTokens` 8.23.0 | QLĐT | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:8`, `qldt/src/CodeDream.Api/CodeDream.Api.csproj:14` |
| Google Drive API | `Google.Apis.Drive.v3` 1.78.0.4327 | QLĐT | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:9` |
| PDF, QR | PDFsharp-MigraDoc 6.2.4 (giữ nhánh 6.2.x, xem mục 9.1), QRCoder 1.6.0 | QLĐT | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:16-18` |
| Mật mã PKCS (phụ thuộc bắc cầu, ghim tay) | `System.Security.Cryptography.Pkcs` 10.0.14 | QLĐT | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:16`, `qldt/src/CodeDream.Api/CodeDream.Api.csproj:19` |
| Python 3 | thư viện chuẩn | `scripts/codedream.py` | `scripts/codedream.py:1248-1258` |

### 9.1 Ràng buộc phiên bản phải giữ khi nâng cấp

Hai gói của QLĐT API bị ghim phiên bản có chủ đích; lý do chỉ ghi trong chú thích của file dự án (`qldt/src/CodeDream.Api/CodeDream.Api.csproj:16`). Đề xuất (repo chưa có quy định này): người nâng cấp phụ thuộc đọc bảng này trước khi đổi phiên bản hoặc dọn gói trông như "không dùng trực tiếp".

| Gói | Phiên bản ghim | Lý do (Đã làm, theo chú thích trong code) | Hệ quả nếu bỏ ràng buộc | Nguồn |
| --- | --- | --- | --- | --- |
| `PDFsharp-MigraDoc` | 6.2.4 — giữ nhánh 6.2.x | Tạo PDF phiếu đánh giá lưu vào thư mục lớp: `POST /api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId}/luu-file` gọi `CuoiKhoaService.LuuFilePhieu`, hàm này dựng PDF bằng `PhieuDanhGiaPdf.Tao` (dùng MigraDoc/PdfSharp) rồi lưu qua `LuuFileLopService.Luu`. Chú thích ghi giấy phép MIT và "từ 6.5 PDFsharp kiểm tra giấy phép" | Theo chú thích, từ bản 6.5 PDFsharp có cơ chế kiểm tra giấy phép; repo không có tài liệu nào khác nói hệ quả cụ thể. ⚠️ Cần xác nhận: nâng lên ≥ 6.5 thì hệ quả cụ thể là gì (điều kiện giấy phép, hành vi khi không có giấy phép) và dự án có chấp nhận được không | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:16-17`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:90-91`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:163-191`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:3-6` |
| `System.Security.Cryptography.Pkcs` | 10.0.14 | Code trong `qldt/src` không gọi trực tiếp gói này (tìm `Pkcs`, `SignedCms`, `EnvelopedCms` trong `qldt/src/**/*.cs` không có kết quả; kiểm tra vắng mặt nên không có file:dòng). PDFsharp 6.2.4 và PDFsharp-MigraDoc 6.2.4 kéo theo bản 8.0.1 (phụ thuộc bắc cầu); theo chú thích, bản 8.0.1 có lỗ hổng nên ghim bản vá | Gỡ dòng này (tưởng là gói thừa) thì phụ thuộc bắc cầu quay về bản 8.0.1. Việc bản 8.0.1 có lỗ hổng chỉ dựa vào chú thích; repo không có mã CVE/GHSA hay kết quả quét. ⚠️ Cần xác nhận: mã lỗ hổng (CVE/GHSA) cụ thể của bản 8.0.1 | `qldt/src/CodeDream.Api/CodeDream.Api.csproj:16`, `qldt/src/CodeDream.Api/CodeDream.Api.csproj:19`, `qldt/src/CodeDream.Api/obj/project.assets.json:665-668`, `qldt/src/CodeDream.Api/obj/project.assets.json:729-733` (file sinh khi `dotnet restore`, không nằm trong git theo `qldt/.gitignore:8`; số dòng có thể đổi sau mỗi lần restore) |

Đề xuất: khi có CI (TD-05), chạy `dotnet list package --vulnerable --include-transitive` để phát hiện lỗ hổng bắc cầu thay vì chỉ dựa vào chú thích; rủi ro chuỗi cung ứng liên quan được mô tả trong [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

## 10. Nợ kỹ thuật và hướng phát triển

Cột "Hiện trạng" là Đã làm (có nguồn); cột "Hướng xử lý" là Đề xuất (chưa có trong code).

| # | Hiện trạng (Đã làm) | Hệ quả | Hướng xử lý (Đề xuất) |
| --- | --- | --- | --- |
| TD-01 | Dữ liệu web học code và lớp online ở file, mỗi ứng dụng một tiến trình (`hoc-code/src/CodeDream.HocCode/Program.cs:68-77`, `hoc-online/src/CodeDream.HocOnline/Program.cs:20`) | Không mở rộng ngang được; `hoi-dap.json` ghi lại toàn bộ mỗi lần sửa (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:127-129`) | Chuyển sang PostgreSQL dùng chung máy chủ với QLĐT khi tải tăng (ngưỡng ghi trong [ADR-0003](adr/0003-luu-file-json.md)) |
| TD-02 | Bộ đếm đăng nhập sai, quên mật khẩu, thống kê token, trạng thái lớp đang học nằm trong bộ nhớ (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:16-19`, `hoc-code/src/CodeDream.HocCode/TroGiang/ThongKeToken.cs:14-15`, `hoc-online/src/CodeDream.HocOnline/DangNhap/GioiHan.cs:11-13`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:184`) | Khởi động lại là mất | Lưu bền cùng TD-01 |
| TD-03 | Endpoints lõi của web học code khai báo trong `Program.cs` (551 dòng, route từ dòng 245) (`hoc-code/src/CodeDream.HocCode/Program.cs:245-539`) | Khó đọc khi thêm API | Tách theo module như `HoiDapEndpoints` |
| TD-04 | Một máy chủ cho mỗi thương hiệu; không có sao lưu định kỳ tự động trong code (chỉ đóng gói tay khi chuyển máy) | Điểm lỗi đơn | Sao lưu tự động hằng ngày (xem [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md)) |
| TD-05 | Không có CI: thư mục `.github/` không tồn tại ở gốc repo (kiểm bằng `ls -a` ngày 2026-12-03; không có nguồn file:dòng vì là kiểm tra vắng mặt) | Lỗi chỉ phát hiện khi chạy tay | Chạy `dotnet test` cho mỗi PR (xem [11-quy-trinh-phat-trien.md](11-quy-trinh-phat-trien.md)) |
| TD-06 | Giao tiếp giữa hệ thống qua HTTP không mã hoá (`hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:17`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79`) | Mật khẩu người dùng đi qua `/auth/login` dạng rõ nếu các tiến trình không cùng máy | Giữ mọi tiến trình trên loopback hoặc bật TLS nội bộ |
| TD-07 | App di động ghi cứng `ApiUrl` `http://...:8080`, không theo thương hiệu, không nằm trong solution (`qldt/src/CodeDream.Mobile/MauiProgram.cs:8-10`, `CodeDream.slnx:10-16`) | Không phát hành được cho DeepCode; dễ quên build | Đọc cấu hình thương hiệu như web QLĐT |
| TD-08 | `HOC_CODE_URL` đọc theo hai cách: `AppConfig` (cắt `/` cuối) và `MucHocCodeService` đọc thẳng biến môi trường (`qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:79`, `qldt/src/CodeDream.Api/Services/MucHocCodeService.cs:40-47`) | Hai chỗ có thể xử lý khác nhau cùng một cấu hình | Dùng chung `AppConfig` |

Rủi ro bảo mật và dữ liệu cá nhân của kiến trúc (khoá tích hợp dùng chung, mật khẩu học sinh lưu rõ, cookie không `Secure`...) được đánh giá ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

## Vấn đề mở

| # | Nguồn A | Nguồn B | Mô tả lệch |
| --- | --- | --- | --- |
| 1 | [ADR-0006](adr/0006-truy-cap-qua-tailscale.md): "Không mở ra Internet; học sinh ở xa vào qua Tailscale" (`docs/adr/0006-truy-cap-qua-tailscale.md:1`) | Code có đường vào Internet qua Funnel / Cloudflare (mặc định tắt) `hoc-code/src/CodeDream.HocCode/Program.cs:109-127`; script cài đặt dựng Cloudflare Tunnel cho 3100, 4100, 3300, 7880 `hoc-code/trien-khai/cai-dat-windows.ps1:196-207`; README lớp online mô tả Cloudflare Tunnel là "cách đang dùng" `hoc-online/README.md:152-157` | **Đã xử lý**: ADR-0006 nay ghi phần "không mở ra Internet" được nới bởi ADR-0010 (`docs/adr/0006-truy-cap-qua-tailscale.md:3`, `docs/adr/0010-mo-internet-qua-funnel-cloudflare.md:3`). Giữ dòng để không đổi số thứ tự |
| 2 | Bản 2026-11-19 của ADR-0008: dịch vụ tự bật trên máy chủ chỉ dựng cho CodeDream | `hoc-code/trien-khai/cai-dat-linux.sh:183-213` tạo dịch vụ DeepCode; `hoc-code/trien-khai/chay-server.ps1:54-58` bật được DeepCode | **Đã xử lý**: ADR-0008 nay ghi rõ code hiện tại khác bản cũ (Windows một thương hiệu, Linux có dịch vụ DeepCode) (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:44-46`). Giữ dòng để không đổi số thứ tự |
| 3 | `README.md:18`: hai thương hiệu chạy song song trên cùng một máy | `hoc-code/trien-khai/chay-server.ps1:42-46` dừng mọi cổng của cả hai thương hiệu rồi chỉ bật một; `hoc-code/trien-khai/cai-dat-linux.sh:183-213` chạy song song | Hành vi khác theo hệ điều hành |
| 4 | `hoc-code/README.md:96`: "Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối" | `hoc-code/src/CodeDream.HocCode/appsettings.json:11` đặt `ChoCungWifi: true` → máy LAN được vào (`hoc-code/src/CodeDream.HocCode/Program.cs:130-134`); mặc định trong code là `false` | Cấu hình commit khác README |
| 5 | Bản 1.0 của tài liệu này: giao diện dùng CodeMirror | `hoc-code/src/CodeDream.HocCode/wwwroot/trinh-soan.js:1-7` dùng Monaco 0.52.2; khoá cấu hình vẫn tên `CodeMirror` (`hoc-code/src/CodeDream.HocCode/appsettings.json:61`) | Đã sửa trong bản này; tên khoá cấu hình chưa đổi |
| 6 | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:43`: khác biệt thương hiệu phải là khoá cấu hình, không rẽ nhánh code | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:85-93` ghi cứng tiền tố chương `DeepCode` | Còn rẽ nhánh theo tên nội dung |
| 7 | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:35-38`: web thương hiệu khác cho học sinh học mọi chương | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9`: `BoQuaMucHocCode: false` | Chú thích và cấu hình DeepCode ngược nhau |
| 8 | `hoc-online/README.md:186` và chú thích `hoc-online/src/CodeDream.HocOnline/appsettings.json:61`: giám sát AI mỗi lớp mặc định **tắt** | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:13-20`: lớp chưa có file cài đặt → **bật** | Mặc định khác nhau |
| 9 | Bản trước của tài liệu này: ADR-0008 (bảng hai thương hiệu) không nhắc lớp online | `scripts/codedream.py:80-87` có cổng 3300/4300 và `bi-mat.DeepCode.json` | **Đã xử lý**: ADR-0008 đã có dòng lớp học online (`docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:5`, `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:27`). Giữ dòng để không đổi số thứ tự |
| 10 | Tên mặc định "Code Dream" ở QLĐT (`qldt/src/CodeDream.Web/wwwroot/appsettings.json:4`) | "CodeDream" ở web học code (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:18`) | Viết tên thương hiệu khác nhau |
| 11 | Bản 1.0 của tài liệu này: TD-03 ghi `Program.cs` 336 dòng | `hoc-code/src/CodeDream.HocCode/Program.cs` nay 551 dòng | Đã cập nhật trong bản này |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Người duyệt tài liệu kiến trúc là ai (chủ dự án, người phụ trách kỹ thuật)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thứ tự ưu tiên mục tiêu chất lượng (mục 1.1) còn đúng không? Chủ dự án chưa đưa thứ tự ưu tiên rủi ro. | Chủ dự án | Đánh đổi kiến trúc, sổ rủi ro |
| 3 | Phạm vi loại trừ của bộ tài liệu (học phí, CRM đang tắt bằng cờ Sale...)? | Chủ dự án | Mục 0, SRS |
| 4 | Web tuyển sinh: gọi những route nào, đăng nhập nhân viên tư vấn bằng gì, chạy ở đâu, vào web học code qua đường mạng nào khi bộ lọc Tailscale chặn IP ngoài? | Chủ dự án / người giữ repo tuyển sinh | Ngữ cảnh C4, luồng 5.7, triển khai |
| 5 | Máy chủ thật đang chạy theo cách nào (Windows tác vụ, Linux systemd, `scripts/codedream.py` trên Mac)? LiveKit có đang ở VPS Oracle Cloud Singapore như README ghi? | Vận hành | Mục 6, chuyển dữ liệu ra nước ngoài (cần pháp chế xác nhận) |
| 6 | Nhân viên ở máy khác dùng web QLĐT bằng đường nào khi `ApiUrl` là `http://localhost:8080`, tường lửa chặn 8080 và `chay-server.ps1` cho web QLĐT chỉ nghe `localhost` (`hoc-code/trien-khai/chay-server.ps1:77`)? | Vận hành | Mục 6.2 |
| 7 | Nhà cung cấp AI kiểu OpenAI (Groq, OpenRouter, OpenAI) khai báo trong `appsettings.json` có đang dùng thật không? | Lập trình viên web học code | Danh sách bên xử lý dữ liệu, ngữ cảnh C4 |
| 8 | Có cần ADR cho các quyết định còn lại ở mục 8.2 (PostgreSQL + EF Core, Blazor/MAUI, lớp online lưu file) không? | Chủ dự án / người phụ trách kỹ thuật | Hồ sơ quyết định |
| 9 | App di động QLĐT có đang được phát hành không (đang ghi cứng `ApiUrl` máy phát triển, không có trong solution)? | Chủ dự án | Container, TD-07 |
| 10 | QLĐT có gửi ảnh/video lớp lên Google Drive không, hay chỉ file thư mục lớp (gồm file đánh giá)? | Lập trình viên QLĐT | Ngữ cảnh C4, danh sách dữ liệu gửi bên thứ ba (cần pháp chế xác nhận) |
| 11 | Có dữ liệu bài nào gửi tới CDN (jsDelivr, cdnjs, Google Fonts) không; có cần ghi các CDN vào danh sách bên nhận dữ liệu (địa chỉ IP người dùng) không? | Lập trình viên web học code / pháp chế | Ngữ cảnh C4, hồ sơ dữ liệu cá nhân |
| 12 | Theo chú thích csproj, từ bản 6.5 PDFsharp có cơ chế kiểm tra giấy phép: hệ quả cụ thể là gì (điều kiện giấy phép, hành vi khi thiếu giấy phép); dự án có chấp nhận được để nâng cấp không? | Chủ dự án / pháp chế | Mục 9.1, khả năng nhận bản vá của PDFsharp |
| 13 | Lỗ hổng cụ thể (mã CVE/GHSA) của `System.Security.Cryptography.Pkcs` 8.0.1 mà bản ghim 10.0.14 vá là gì? | Lập trình viên QLĐT | Mục 9.1, hồ sơ chuỗi cung ứng (xem [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md)) |
