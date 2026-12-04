# Khảo sát: thương hiệu DeepCode

> Bản đồ khảo sát (chỉ đọc code, không sửa gì), dùng làm đầu vào cho người viết tài liệu. Ngày khảo sát: 02/12/2026, nhánh `gop-monorepo`.
> Mọi nguồn ghi dạng `đường/dẫn/từ/gốc/repo:dòng`. Số dòng đã mở file kiểm tra.
> Phạm vi: DeepCode **không phải hệ thống riêng**. Nó là cùng mã HocCode + QLĐT + HocOnline chạy với bộ cấu hình khác. Bản đồ này chỉ ghi **chỗ khác nhau** giữa hai thương hiệu. Chức năng chung xem khảo sát `hoc-code.md`, `qldt-api.md`, `qldt-ui.md`, `hoc-online.md`.

## 1. Tóm tắt kiến trúc thương hiệu

| # | Khẳng định | Nguồn |
|---|---|---|
| 1 | Hai thương hiệu dùng chung mã nguồn. Khác nhau chỉ ở cấu hình: cổng, tên, thư mục dữ liệu, CSDL. | `README.md:11-16`, `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:15-26` |
| 2 | Web học code đọc mục `ThuongHieu` trong cấu hình. Không có mục này thì dùng mặc định CodeDream. | `hoc-code/src/CodeDream.HocCode/Program.cs:14-16` |
| 3 | DeepCode được bật bằng tham số `--environment DeepCode`, lúc đó nạp thêm `appsettings.DeepCode.json` (cơ chế cấu hình theo môi trường của ASP.NET). | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:10-11`, `scripts/codedream.py:85` |
| 4 | Mã dùng chung không ghi cứng tên thương hiệu. Trang HTML và hướng dẫn hệ thống của Robo dùng chữ giữ chỗ `{{THUONG_HIEU}}`, máy chủ điền tên lúc trả trang. | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:12-13`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:20` |
| 5 | Mỗi thương hiệu có QLĐT riêng (API, web, CSDL riêng) và web học online riêng, chạy từ cùng một bản checkout. | `scripts/codedream.py:79-88` |
| 6 | Mô hình cũ (nhánh git `deepcode` và worktree riêng, ADR-0007) đã bị ADR-0008 thay thế. | `docs/adr/0007-web-deepcode-cung-ma-nguon.md:3`, `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:3` |

## 2. Bảng cổng, CSDL, tệp cấu hình theo thương hiệu (nguồn chính: `scripts/codedream.py`)

| Mục | CodeDream | DeepCode | Nguồn |
|---|---|---|---|
| Mã thương hiệu (`--thuong-hieu`) | `codedream` (mặc định) | `deepcode` | `scripts/codedream.py:1252` |
| Tên | CodeDream | DeepCode | `scripts/codedream.py:80`, `scripts/codedream.py:83` |
| Web học code (HocCode) | 3100 | 4100 | `scripts/codedream.py:80`, `scripts/codedream.py:83`; `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2` |
| API QLĐT | 8080 | 4080 | `scripts/codedream.py:80`, `scripts/codedream.py:83`; `qldt/src/CodeDream.Api/.env.deepcode.example:10` |
| Web QLĐT (Blazor) | 3000 | 4000 | `scripts/codedream.py:80`, `scripts/codedream.py:83` |
| Lớp học online (HocOnline) | 3300 | 4300 | `scripts/codedream.py:80`, `scripts/codedream.py:83`; `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2` |
| CSDL PostgreSQL | `codedream_qldt` | `deepcode_qldt` | `scripts/codedream.py:80`, `scripts/codedream.py:83`; `qldt/src/CodeDream.Api/.env.deepcode.example:22` |
| Máy chủ PostgreSQL | dùng chung (compose `codedream`, volume `codedream-pg`, cổng 127.0.0.1:5433) | như cột bên | `compose.yaml:1-2`, `compose.yaml:14-19`, `scripts/codedream.py:74-75` |
| Môi trường ASP.NET của web QLĐT | `Development` | `DeepCode` | `scripts/codedream.py:80`, `scripts/codedream.py:83` |
| Tệp .env của API QLĐT | `.env` (mẫu `.env.example`) | `.env.deepcode` (mẫu `.env.deepcode.example`) | `scripts/codedream.py:81`, `scripts/codedream.py:84` |
| Tệp sao lưu SQL trong gói chuyển máy | `codedream_qldt.sql` | `deepcode_qldt.sql` | `scripts/codedream.py:81`, `scripts/codedream.py:84` |
| Tệp cấu hình web học code | `appsettings.json` | `appsettings.DeepCode.json` + tham số `--environment DeepCode` | `scripts/codedream.py:81-82`, `scripts/codedream.py:85` |
| Tệp khoá web học code | `api-keys.json` | `api-keys.deepcode.json` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:29`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| Môi trường / tệp khoá HocOnline | `Development` / `bi-mat.json` | `DeepCode` / `bi-mat.DeepCode.json` | `scripts/codedream.py:82`, `scripts/codedream.py:86-87` |
| Tệp log khi chạy bằng script | `log/codedream-<dịch vụ>.log` | `log/deepcode-<dịch vụ>.log` | `scripts/codedream.py:1079` |
| Tên miền Cloudflare (khi cài bằng script) | `<tên miền>`, `codedream.<tên miền>` → 3100 | `deepcode.<tên miền>` → 4100 | `hoc-code/trien-khai/cai-dat-windows.ps1:198-203`, `hoc-code/trien-khai/cai-dat-linux.sh:230-244` |

## 3. Web học code (HocCode): các khoá cấu hình `ThuongHieu`

Lớp `ThuongHieuOptions`: `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:16-52`.

| Khoá | Ý nghĩa | Mặc định (CodeDream) | DeepCode | Nguồn mặc định | Nguồn DeepCode |
|---|---|---|---|---|---|
| `Ten` | Tên hiện trên giao diện, thông báo chặn mạng, hướng dẫn Robo | `CodeDream` | `DeepCode` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:18`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:23` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:4` |
| `ThuMucData` | Kho bài (tương đối với thư mục gốc web) | `Data` | `DataDeepCode` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:25` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5` |
| `ThuMucDuLieu` | Dữ liệu phát sinh (bài nộp, phiên Robo, hỏi đáp...) | `du-lieu` | `du-lieu-deepcode` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:27` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6` |
| `FileApiKeys` | Tệp khoá AI và khoá tích hợp, không commit | `api-keys.json` | `api-keys.deepcode.json` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:29` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| `ThuMucGiaoDien` | Thư mục giao diện; trống thì dùng `wwwroot` | (trống) | (không đặt) | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:31`, `hoc-code/src/CodeDream.HocCode/Program.cs:19-20` | — |
| `CookieDangNhap` | Tên cookie đăng nhập (trình duyệt dùng chung cookie giữa các cổng nên mỗi web cần tên riêng) | `hoc_code_dang_nhap` | `deepcode_dang_nhap` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:32-33` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:7` |
| `CookieAnDanh` | Cookie mã học viên ẩn danh (phiên chat, hạn mức) | `hv` | `deepcode_hv` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:34` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:8` |
| `BoQuaMucHocCode` | `true` thì bỏ qua "Quyền học code" của QLĐT, học sinh học mọi chương | `false` | `false` (đặt rõ) | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:39` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9` |
| `CoPhieuLuu` | Hiện lối vào "Robo phiêu lưu" trên trang chủ | `true` | (không đặt, nên `true`) | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:44` | — |
| `PhieuLuuChoHocVien` | Học viên có thấy và chơi được Robo phiêu lưu không | `false` | (không đặt, nên `false`) | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:49` | — |
| `LaMacDinh` (thuộc tính tính ra) | `Ten == "CodeDream"` | — | — | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:51` | Chỉ dùng trong kiểm thử: `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:24` |

### 3.1. Các khoá khác trong `appsettings.DeepCode.json` (ghi đè `appsettings.json`)

| Khoá | CodeDream (`appsettings.json`) | DeepCode | Nguồn |
|---|---|---|---|
| `Urls` | `http://0.0.0.0:3100` | `http://0.0.0.0:4100` | `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2` |
| `LienKetQldt:DiaChiApi` | `http://localhost:8080/api/v1` | `http://localhost:4080/api/v1` | `hoc-code/src/CodeDream.HocCode/appsettings.json:47`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:13` |
| `LienKetQldt:DiaChiWeb` | `http://localhost:3000` | `http://localhost:4000` | `hoc-code/src/CodeDream.HocCode/appsettings.json:48`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:14` |
| `LienKetQldt:DiaChiWebHocCode` | `http://localhost:3100` | `http://localhost:4100` | `hoc-code/src/CodeDream.HocCode/appsettings.json:49`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:15` |
| `Sql:BatTat` (máy chấm MySQL) | `true` | `false` | `hoc-code/src/CodeDream.HocCode/appsettings.json:80`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:18` |
| `TruyCap:*`, `AI:*`, `ChayCode:*`, `TroGiang:*` | như `appsettings.json` | không ghi đè, nên giống CodeDream | `hoc-code/src/CodeDream.HocCode/appsettings.json:11-111`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:1-20` |

- Khi `Sql:BatTat=false`, máy chấm SQL không khởi động và ghi lý do "Máy chủ chưa bật SQL.": `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:58`. Route `GET /api/sql/csdl/{ten}` trả 503 khi gặp `InvalidOperationException`: `hoc-code/src/CodeDream.HocCode/Program.cs:395-400`.
- Với DeepCode, môi trường là `DeepCode`, nên `appsettings.Development.json` (chỉ có mức log) không được nạp: `hoc-code/src/CodeDream.HocCode/appsettings.Development.json:1-8`. Tham số `--environment DeepCode` ghi đè biến `ASPNETCORE_ENVIRONMENT=Development` mà script đặt: `scripts/codedream.py:940-943`.

### 3.2. Tệp khoá `api-keys.deepcode.json` (chỉ ghi tên khoá)

Cấu trúc giống hệt `api-keys.json`, do lớp `ApiKeyFile` định nghĩa: `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:43-50`.

| Khoá | Ý nghĩa | Nguồn |
|---|---|---|
| `Gemini.ApiKey`, `Gemini.ModelRe`, `Gemini.ModelVua`, `Gemini.ModelManh` | Khoá và model của Gemini | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:6-15`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:47` |
| `Claude.ApiKey`, `Claude.ModelRe`, `Claude.ModelVua`, `Claude.ModelManh` | Khoá và model của Claude | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:48` |
| `Qldt.KhoaTichHop` | Khoá tích hợp với QLĐT DeepCode. Phải trùng `TICH_HOP_HOC_CODE_KEY` trong `.env.deepcode`. | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:19-21`, `qldt/src/CodeDream.Api/.env.deepcode.example:44-45` |
| `TuyenSinh.KhoaTichHop` | Khoá tích hợp với web tuyển sinh (header `X-Tich-Hop-Key`) | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:25-30` |
| `TuyenSinh.ChoChamKhongCachLy` | Cho chấm bài tuyển sinh khi chưa có hộp cách ly Docker | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:36` |

- Tệp được tạo với ô trống ở lần chạy đầu nếu chưa có: `hoc-code/src/CodeDream.HocCode/Program.cs:25-26`.
- Tệp bị loại khỏi git (mẫu `api-keys.*.json`): `.gitignore:40`, `hoc-code/.gitignore:28`.
- Script cài đặt đồng bộ khoá tích hợp giữa `api-keys.deepcode.json` và `.env.deepcode`. Hai bên lệch thì báo lỗi, một bên trống thì điền theo bên kia: `scripts/codedream.py:494-519`.

## 4. Mọi chỗ code rẽ nhánh hoặc thay đổi hành vi theo thương hiệu

### 4.1. HocCode: đường dẫn, cookie, tên

| # | Chỗ | Hành vi | Nguồn |
|---|---|---|---|
| 1 | Nạp cấu hình | Đọc mục `ThuongHieu` vào biến dùng chung toàn web | `hoc-code/src/CodeDream.HocCode/Program.cs:15-16` |
| 2 | Tên trong hướng dẫn hệ thống của Robo | `PromptBuilder.TenTrungTam = thuongHieu.Ten`. Hướng dẫn tiếng Việt và tiếng Anh thay `{{THUONG_HIEU}}` bằng tên này. | `hoc-code/src/CodeDream.HocCode/Program.cs:17`, `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:11`, `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:53`, `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:98-112` |
| 3 | Thư mục giao diện | Chỉ đổi khi có `ThuMucGiaoDien`; DeepCode không đặt | `hoc-code/src/CodeDream.HocCode/Program.cs:19-20` |
| 4 | Tệp khoá | `ApiKeyFile.DocHoacTao(Goc(FileApiKeys))` | `hoc-code/src/CodeDream.HocCode/Program.cs:26` |
| 5 | Lựa chọn nhà cung cấp AI | `<ThuMucDuLieu>/nha-cung-cap.json` | `hoc-code/src/CodeDream.HocCode/Program.cs:34` |
| 6 | Kho bài | `BaiHocStore.TuThuMuc(Goc(ThuMucData))` | `hoc-code/src/CodeDream.HocCode/Program.cs:40` |
| 7 | Bài thầy cô soạn | `<ThuMucDuLieu>/soan-bai` | `hoc-code/src/CodeDream.HocCode/Program.cs:42` |
| 8 | Thư mục nguồn bài (lời giải mẫu) | `Goc("..", "..", "NguonBai")`, **không theo thương hiệu** | `hoc-code/src/CodeDream.HocCode/Program.cs:43` |
| 9 | Gợi ý soạn sẵn chung | `<ThuMucData>/goi-y-chung.json` | `hoc-code/src/CodeDream.HocCode/Program.cs:46` |
| 10 | Màn chơi Robo phiêu lưu | `PhieuLuu/`, dùng chung mọi thương hiệu | `hoc-code/src/CodeDream.HocCode/Program.cs:47-48` |
| 11 | Lộ trình chèn game vào chương | `<ThuMucData>/phieu-luu.json`. Tệp không có thì lộ trình rỗng. | `hoc-code/src/CodeDream.HocCode/Program.cs:50`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/LoTrinhPhieuLuu.cs:28-30` |
| 12 | Tiến độ game | `<ThuMucDuLieu>/phieu-luu` | `hoc-code/src/CodeDream.HocCode/Program.cs:51` |
| 13 | Phiên chat Robo | `<ThuMucDuLieu>/phien` | `hoc-code/src/CodeDream.HocCode/Program.cs:53` |
| 14 | Bài nộp | `<ThuMucDuLieu>/bai-nop` | `hoc-code/src/CodeDream.HocCode/Program.cs:68` |
| 15 | Đánh dấu bài | `<ThuMucDuLieu>/danh-dau` | `hoc-code/src/CodeDream.HocCode/Program.cs:69` |
| 16 | Thử thách mỗi ngày | `<ThuMucDuLieu>/thu-thach` | `hoc-code/src/CodeDream.HocCode/Program.cs:71` |
| 17 | Hỏi đáp thầy cô | `<ThuMucDuLieu>/hoi-dap.json` | `hoc-code/src/CodeDream.HocCode/Program.cs:73` |
| 18 | Đề thi | `<ThuMucDuLieu>/de-thi` | `hoc-code/src/CodeDream.HocCode/Program.cs:77` |
| 19 | Quyền học theo chương | `QuyenMuc(..., thuongHieu.BoQuaMucHocCode)`. Cờ `true` thì trả `null` (học mọi chương), không hỏi QLĐT. | `hoc-code/src/CodeDream.HocCode/Program.cs:81-82`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:25` |
| 20 | Cookie đăng nhập | `o.Cookie.Name = CookieDangNhap` | `hoc-code/src/CodeDream.HocCode/Program.cs:85` |
| 21 | Thông báo chặn truy cập qua Internet | Câu chữ chèn `thuongHieu.Ten` | `hoc-code/src/CodeDream.HocCode/Program.cs:121` |
| 22 | Thông báo chặn ngoài Tailscale | Câu chữ chèn `thuongHieu.Ten` | `hoc-code/src/CodeDream.HocCode/Program.cs:138` |
| 23 | Cookie ẩn danh | Đặt `CookieAnDanh` (HttpOnly, SameSite Lax, 365 ngày) nếu chưa có | `hoc-code/src/CodeDream.HocCode/Program.cs:147-150` |
| 24 | Trang HTML | `TrangTheoThuongHieu` thay `{{THUONG_HIEU}}` bằng tên đã mã hoá HTML và chèn `window.THUONG_HIEU = {ten, coPhieuLuu, phieuLuuChoHocVien}` trước `</head>` | `hoc-code/src/CodeDream.HocCode/Program.cs:189-203`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:128-135` |
| 25 | Mã học viên cho phiên chat và hạn mức | Lấy UserId; chưa đăng nhập thì lấy cookie `CookieAnDanh` | `hoc-code/src/CodeDream.HocCode/Program.cs:275`, `hoc-code/src/CodeDream.HocCode/Program.cs:306`, `hoc-code/src/CodeDream.HocCode/Program.cs:347`, `hoc-code/src/CodeDream.HocCode/Program.cs:356` |
| 26 | Robo phiêu lưu: ai được chơi | `DuocChoi = nd.LaNguoiDay \|\| th.PhieuLuuChoHocVien` | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:147-148` |
| 27 | Liên kết trong thông báo hỏi đáp gửi thầy cô | `{DiaChiWebHocCode}/thay-co/#{id}` (DeepCode: `http://localhost:4100`) | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:72` |
| 28 | Địa chỉ web QLĐT trả cho giao diện | `GET /api/toi` trả `diaChiQldt = DiaChiWeb` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:118`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:127` |

### 4.2. HocCode: chỗ ghi cứng theo **nội dung** DeepCode (không qua cấu hình)

| # | Chỗ | Hành vi | Nguồn |
|---|---|---|---|
| 1 | Nhóm chương gửi QLĐT | Tên chương bắt đầu bằng `DeepCode` thuộc nhóm "Python cùng DeepCode" | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:88-94` |
| 2 | Bỏ tiền tố tên chương | Regex có `DeepCode · ` | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:85`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:97` |
| 3 | Trang chủ: nhóm chương, tên chương ngắn | Regex và hàm `nhomCua` có nhánh `DeepCode` | `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:77`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:176`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:188`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:199` |
| 4 | Tiêu đề tab dự phòng | `window.THUONG_HIEU?.ten ?? "CodeDream"` | `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:47`, `hoc-code/src/CodeDream.HocCode/wwwroot/de-thi.js:26`, `hoc-code/src/CodeDream.HocCode/wwwroot/de-thi.js:45`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/soan-bai.js:53` |
| 5 | Lối vào Robo phiêu lưu trên trang chủ | Chỉ khi `coPhieuLuu`; học viên còn cần `phieuLuuChoHocVien` | `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:64`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:201-203`, `hoc-code/src/CodeDream.HocCode/wwwroot/bai.js:486` |
| 6 | Trang game | Học viên mà cờ tắt thì chuyển về `/` | `hoc-code/src/CodeDream.HocCode/wwwroot/phieu-luu.js:1553-1554` |

Trang HTML có chữ giữ chỗ `{{THUONG_HIEU}}` (mỗi trang 2 chỗ): `bai.html`, `dang-nhap.html`, `de-thi.html`, `doi-mat-khau.html`, `index.html`, `phieu-luu.html`, `quen-mat-khau.html`, `quen-tai-khoan.html`, `thay-co/de-thi.html`, `thay-co/index.html`, `thay-co/soan-bai.html` (tất cả trong `hoc-code/src/CodeDream.HocCode/wwwroot/`). Ví dụ: `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:6`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:17`.

### 4.3. QLĐT (API, web, app di động)

| # | Thành phần | Hành vi theo thương hiệu | Nguồn |
|---|---|---|---|
| 1 | API QLĐT | Không rẽ nhánh trong code. Chỉ chọn tệp cấu hình qua biến `ENV_FILE` (DeepCode: `.env.deepcode`). | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:105-116`, `scripts/codedream.py:920-922` |
| 2 | Web QLĐT (Blazor WASM) | Đọc `ApiUrl`, `HocCodeUrl`, `TenThuongHieu`, `TenNgan` từ `wwwroot/appsettings.json`; DeepCode ghi đè bằng `wwwroot/appsettings.DeepCode.json` | `qldt/src/CodeDream.Web/Program.cs:10-17` |
| 3 | Chọn môi trường trên trình duyệt | `index.html` gửi HEAD tới `_framework/blazor.boot.json`, đọc header `Blazor-Environment` rồi `Blazor.start({environment})`. Không có header (bản publish, máy chủ khác) thì giữ môi trường lúc build. | `qldt/src/CodeDream.Web/wwwroot/index.html:46-60` |
| 4 | Giá trị DeepCode của web QLĐT | `ApiUrl` = `http://localhost:4080/api/v1`, `HocCodeUrl` = `http://localhost:4100`, `TenThuongHieu` = `DeepCode`, `TenNgan` = `DC` | `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:1-6` |
| 5 | Giá trị mặc định | `Code Dream` / `CD` / `http://localhost:3100` (có dấu cách trong tên, khác `CodeDream` của HocCode) | `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:7-9`, `qldt/src/CodeDream.Web/wwwroot/appsettings.json:1-6` |
| 6 | Tên trên menu, menu thu gọn, trang đăng nhập, hồ sơ, tiêu đề tab | Dùng `CauHinh.TenThuongHieu` / `TenNgan` | `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:25-27`, `qldt/src/CodeDream.Ui/Layout/AppLayout.razor:93`, `qldt/src/CodeDream.Ui/Pages/Login.razor:9`, `qldt/src/CodeDream.Ui/Pages/HoSoPage.razor:18`, `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:22` |
| 7 | Phiếu đánh giá cuối khoá (PDF) | Giao diện gửi `TenThuongHieu` trong thân yêu cầu. API cắt còn tối đa 100 ký tự, trống thì dùng `"Code Dream"`, rồi in lên PDF. | `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:244`, `qldt/src/CodeDream.Ui/Components/PhieuDanhGiaModal.razor:270`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:91`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:184-185`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:56`, `qldt/src/CodeDream.Shared/Dtos/LuuTruDtos.cs:150` |
| 8 | App di động (MAUI) | `ApiUrl` ghi cứng cổng 8080 (CodeDream), không có cấu hình DeepCode | `qldt/src/CodeDream.Mobile/MauiProgram.cs:8-10`, `qldt/src/CodeDream.Mobile/MauiProgram.cs:21` |
| 9 | Khoá bảo vệ dữ liệu ASP.NET | `SetApplicationName("CodeDream.Qldt")` và thư mục `KHOA_BAO_VE_DIR` giống nhau cho cả hai thương hiệu | `qldt/src/CodeDream.Api/Program.cs:35-36`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:77` |

### 4.4. HocOnline (lớp học online)

| # | Khoá / chỗ | CodeDream | DeepCode | Nguồn |
|---|---|---|---|---|
| 1 | `ThuongHieu` | `CodeDream` (mặc định khi trống) | `DeepCode` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:13`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:3`, `hoc-online/src/CodeDream.HocOnline/Program.cs:17` |
| 2 | `Qldt:DiaChiApi` | (theo `appsettings.json`) | `http://localhost:4080/api/v1` | `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:4-6` |
| 3 | `GhiHinh:ThuMuc` | `../../livekit/ghi-hinh/CodeDream` | `../../livekit/ghi-hinh/DeepCode` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:32`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:8` |
| 4 | Đường dẫn ghi trong container egress | `/out/<ThuongHieu>/<lopId>/<tên>` | như cột bên | `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:26` |
| 5 | `ThuMucDuLieu` | `du-lieu` | `du-lieu/DeepCode` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:96`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11` |
| 6 | Tên ứng dụng bảo vệ dữ liệu, cookie | `hoc-online-CodeDream`, cookie `hoc-online-codedream` | `hoc-online-DeepCode`, cookie `hoc-online-deepcode` | `hoc-online/src/CodeDream.HocOnline/Program.cs:92-97` |
| 7 | Tệp khoá | `bi-mat.json` | thêm `bi-mat.DeepCode.json` (ghi đè) | `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:8`, `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:45-46` |
| 8 | Từ khoá giám sát AI nhóm `hoc-code` | `codedream`, `deepcode`, `hoirobo` (dùng chung) | như cột bên | `hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/cau-hinh.json:154-158` |

Thư mục dữ liệu con của HocOnline dưới `ThuMucDuLieu` (DeepCode: `du-lieu/DeepCode/...`): `nhan-dien`, `thiet-bi-lop`, `anh`, `chat`, `thu-muc-lop`, `che-do-thu.json`, `buoi`, `bang`, `khoa-cookie`. Nguồn: `hoc-online/src/CodeDream.HocOnline/Program.cs:36`, `hoc-online/src/CodeDream.HocOnline/Program.cs:46`, `hoc-online/src/CodeDream.HocOnline/Program.cs:62`, `hoc-online/src/CodeDream.HocOnline/Program.cs:67`, `hoc-online/src/CodeDream.HocOnline/Program.cs:72`, `hoc-online/src/CodeDream.HocOnline/Program.cs:79`, `hoc-online/src/CodeDream.HocOnline/Program.cs:81`, `hoc-online/src/CodeDream.HocOnline/Program.cs:83`, `hoc-online/src/CodeDream.HocOnline/Program.cs:92`.

## 5. API có hành vi khác theo thương hiệu (HocCode)

Danh sách đầy đủ route của HocCode thuộc khảo sát `hoc-code.md`; DeepCode có **đúng cùng bộ route**, vì không có route nào chỉ đăng ký cho một thương hiệu (xem `hoc-code/src/CodeDream.HocCode/Program.cs:242-539`). Bảng dưới chỉ liệt kê route mà kết quả phụ thuộc trực tiếp vào cấu hình thương hiệu.

| # | Route | Phụ thuộc thương hiệu | Nguồn |
|---|---|---|---|
| 1 | `GET /api/bai-hoc` | Kho bài `ThuMucData`; lọc chương theo `QuyenMuc` (`BoQuaMucHocCode`, QLĐT của thương hiệu) | `hoc-code/src/CodeDream.HocCode/Program.cs:245` |
| 2 | `GET /api/chuong` | Như trên | `hoc-code/src/CodeDream.HocCode/Program.cs:250` |
| 3 | `GET /api/bai-hoc/{id}` | Như trên | `hoc-code/src/CodeDream.HocCode/Program.cs:256` |
| 4 | `POST /api/tro-giang/hoi` | Tên trung tâm trong hướng dẫn Robo; cookie `CookieAnDanh`; `<ThuMucDuLieu>/phien` | `hoc-code/src/CodeDream.HocCode/Program.cs:268-275` |
| 5 | `POST /api/tro-giang/hoi-truc-tiep` | Như trên | `hoc-code/src/CodeDream.HocCode/Program.cs:292`, `hoc-code/src/CodeDream.HocCode/Program.cs:306` |
| 6 | `GET /api/tro-giang/lich-su` | Cookie `CookieAnDanh` | `hoc-code/src/CodeDream.HocCode/Program.cs:343-348` |
| 7 | `GET /api/tro-giang/luot-phan-tich` | Cookie `CookieAnDanh` | `hoc-code/src/CodeDream.HocCode/Program.cs:352-358` |
| 8 | `GET /api/sql/csdl/{ten}` | DeepCode tắt SQL (`Sql:BatTat=false`), nên trả 503 | `hoc-code/src/CodeDream.HocCode/Program.cs:395-400`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:58` |
| 9 | `POST /api/dang-nhap` | Gọi QLĐT theo `LienKetQldt:DiaChiApi` (DeepCode: 4080); đặt cookie `CookieDangNhap` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:23`, `hoc-code/src/CodeDream.HocCode/Program.cs:85` |
| 10 | `GET /api/toi` | Trả `diaChiQldt = LienKetQldt:DiaChiWeb` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:116-127` |
| 11 | `GET /api/qldt/kiem-tra` | Kiểm tra web QLĐT ở `DiaChiWeb` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:131-142` |
| 12 | `GET /api/phieu-luu/man` | Học viên nhận danh sách rỗng nếu `PhieuLuuChoHocVien=false` | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:69-72` |
| 13 | `GET /api/phieu-luu/man/{id}` | Học viên bị 403 nếu cờ tắt | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:74-82` |
| 14 | `GET /api/phieu-luu/luat-choi.py` | Như trên | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:84-85` |
| 15 | `GET /api/phieu-luu/ngon-ngu` | Như trên | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:88-90` |
| 16 | `POST /api/phieu-luu/chay` | Như trên | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:93-105` |
| 17 | `POST /api/phieu-luu/nop` | Như trên; ghi `<ThuMucDuLieu>/phieu-luu` | `hoc-code/src/CodeDream.HocCode/PhieuLuu/PhieuLuuEndpoints.cs:107-144` |
| 18 | `POST /api/tich-hop/tuyen-sinh/cham` | Khoá `TuyenSinh.KhoaTichHop` đọc từ tệp khoá của thương hiệu (DeepCode: `api-keys.deepcode.json`); không cần đăng nhập | `hoc-code/src/CodeDream.HocCode/Program.cs:162`, `hoc-code/src/CodeDream.HocCode/Program.cs:490-518` |
| 19 | `GET /api/tich-hop/qldt/chuong` | Khoá `Qldt.KhoaTichHop` của thương hiệu; trả chương trong `ThuMucData` (DeepCode: 24 chương `dc-b01`…`dc-b24`) | `hoc-code/src/CodeDream.HocCode/Program.cs:163`, `hoc-code/src/CodeDream.HocCode/Program.cs:522-523` |
| 20 | `GET /api/tich-hop/qldt/bai` | Như trên, trả bài trong kho của thương hiệu | `hoc-code/src/CodeDream.HocCode/Program.cs:164`, `hoc-code/src/CodeDream.HocCode/Program.cs:527-528` |
| 21 | `POST /api/tich-hop/qldt/tien-do-bai` | Như trên; đọc `<ThuMucDuLieu>/bai-nop` | `hoc-code/src/CodeDream.HocCode/Program.cs:165`, `hoc-code/src/CodeDream.HocCode/Program.cs:533-539` |
| 22 | `GET` mọi trang `*.html` và `/` | Thay `{{THUONG_HIEU}}`, chèn `window.THUONG_HIEU` | `hoc-code/src/CodeDream.HocCode/Program.cs:190-203` |

Tổng: 22 dòng route (21 route API cụ thể + 1 nhóm trang HTML).

## 6. Kho dữ liệu và trường dữ liệu cá nhân (DeepCode)

| Kho | Vị trí DeepCode | Khoá tệp | Trường dữ liệu cá nhân / nhạy cảm | Nguồn |
|---|---|---|---|---|
| Kho bài (nội dung, không có dữ liệu cá nhân) | `hoc-code/src/CodeDream.HocCode/DataDeepCode/` (có trong git) | `chuong/<id>/chuong.json`, `chuong/<id>/bai/<id>.json`, `test-an/`, `goi-y/` | Không | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5` |
| Bài nộp | `hoc-code/src/CodeDream.HocCode/du-lieu-deepcode/bai-nop/` | `<userId>.jsonl` | `Code`, kết quả, thời điểm `Luc`, gắn với UserId QLĐT | `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:7-16`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:47` |
| Phiên chat Robo | `.../du-lieu-deepcode/phien/` | theo mã học viên (UserId hoặc mã ẩn danh) | Nội dung chat, code | `hoc-code/src/CodeDream.HocCode/Program.cs:53`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:177` |
| Đánh dấu bài | `.../du-lieu-deepcode/danh-dau/` | `<userId>.json` | UserId | `hoc-code/src/CodeDream.HocCode/TienDo/DanhDauStore.cs:25` |
| Thử thách mỗi ngày | `.../du-lieu-deepcode/thu-thach/` | `<userId>.json` | UserId, chuỗi ngày | `hoc-code/src/CodeDream.HocCode/ThuThach/ThuThach.cs:33` |
| Tiến độ Robo phiêu lưu | `.../du-lieu-deepcode/phieu-luu/` | `<userId>.json` | UserId, sao | `hoc-code/src/CodeDream.HocCode/PhieuLuu/TienDoPhieuLuuStore.cs:31` |
| Hỏi đáp thầy cô | `.../du-lieu-deepcode/hoi-dap.json` | một tệp | `HocSinhUserId`, `HocVienId`, `HocSinhTen`, `LopId`, `LopTen`, `Code` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:37-54` |
| Đề thi và lượt làm | `.../du-lieu-deepcode/de-thi/` | `<mã đề>.json`, `lam/<mã đề>/<userId>.json` | UserId, code bài làm | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:105`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:203-205` |
| Bài thầy cô soạn | `.../du-lieu-deepcode/soan-bai/` | `<mã bài>.json` | Không có dữ liệu học sinh | `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:68`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:478` |
| Lựa chọn nhà cung cấp AI | `.../du-lieu-deepcode/nha-cung-cap.json` | một tệp | Không | `hoc-code/src/CodeDream.HocCode/Program.cs:34` |
| CSDL QLĐT DeepCode | PostgreSQL, CSDL `deepcode_qldt` | — | Hồ sơ học viên, phụ huynh... (xem khảo sát QLĐT) | `qldt/src/CodeDream.Api/.env.deepcode.example:22` |
| Kho tệp QLĐT | `LUU_TRU_DIR=du-lieu/luu-tru` (**cùng giá trị với CodeDream**) | — | Tệp tải lên | `qldt/src/CodeDream.Api/.env.deepcode.example:38`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76` |
| Dữ liệu HocOnline DeepCode | `hoc-online/src/CodeDream.HocOnline/du-lieu/DeepCode/` | — | Ảnh kiểm tra, chat, cài đặt thiết bị... | `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11` |
| Bản ghi hình DeepCode | `hoc-online/livekit/ghi-hinh/DeepCode/` | `<lopId>/<tên>` | Video lớp học | `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:8`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:26` |

- Thư mục dữ liệu, khoá và bản ghi hình nằm ngoài git: `.gitignore:39-43`, `.gitignore:49`, `.gitignore:60-62`, `.gitignore:68`.
- Thư mục `du-lieu-deepcode/` trên máy khảo sát hiện có `bai-nop/` và `phien/` (quan sát thư mục, không phải từ code).

## 7. Kho bài và nguồn bài DeepCode

| Mục | Giá trị | Nguồn |
|---|---|---|
| Số chương | 24, id `dc-b01` … `dc-b24`, tên `DeepCode · Buổi NN. …` | `hoc-code/NguonBai/deepcode/cong-cu/tao_data.py:5`, `hoc-code/NguonBai/deepcode/cong-cu/tao_data.py:144`, kiểm thử `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:111-116` |
| Số bài | 278, số hiển thị liên tục 1..278 | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:117-122` |
| Cấu trúc mỗi buổi | 6 bài Coding của sách "Python cùng DeepCode" đứng đầu (id `dcNN…`, mỗi bài ≥ 10 test ẩn), sau đó là bài luyện thêm lấy từ kho DCCD (≥ 1 test ẩn) | `hoc-code/NguonBai/deepcode/cong-cu/tao_data.py:5-8`, `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:125-137` |
| Mã gốc | `MaGoc` dạng `DCnn`, không dùng mã bài cũ của DCCD | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:139-143`, `hoc-code/NguonBai/deepcode/cong-cu/tao_data.py:9-10` |
| Gợi ý chung | `DataDeepCode/goi-y-chung.json` (nội dung trùng `Data/goi-y-chung.json`) | so sánh tệp; `hoc-code/src/CodeDream.HocCode/Program.cs:46` |
| Lộ trình Robo phiêu lưu | Không có `DataDeepCode/phieu-luu.json`, nên lộ trình rỗng | `hoc-code/src/CodeDream.HocCode/PhieuLuu/LoTrinhPhieuLuu.cs:30`, `hoc-code/src/CodeDream.HocCode/PhieuLuu/README.md:12` |
| Bài SQL | Không có thư mục `DataDeepCode/sql`; SQL tắt | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:18` |
| Nguồn bài | `hoc-code/NguonBai/deepcode/`: `de-sach.json` (đề), `loigiai/` (lời giải theo sách), `sinh/` (bộ sinh test, 144 tệp), `doc-lap/` (lời giải độc lập), `goi-y/`, `danh-sach.json`, `so-sanh.json`, `cong-cu/` | `hoc-code/README.md:362-367`, `hoc-code/NguonBai/deepcode/cong-cu/kiem_bai.py:7-9` |
| Dựng lại kho | `python3 NguonBai/deepcode/cong-cu/tao_data.py` (chạy trong `hoc-code/`). Viết lại **toàn bộ** `DataDeepCode`. | `hoc-code/NguonBai/deepcode/cong-cu/tao_data.py:1-19` |
| Kiểm bài | `kiem_bai.py`: báo lỗi khi lời giải sách quá 2 giây, sai ví dụ, hai lời giải khác kết quả | `hoc-code/NguonBai/deepcode/cong-cu/kiem_bai.py:1-12` |
| Đóng gói khi build | `DataDeepCode/**/*.json`, `*.gz`, `*.py` được chép ra thư mục build | `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:19`, `hoc-code/src/CodeDream.HocCode/CodeDream.HocCode.csproj:21` |
| Kết thúc dòng | `DataDeepCode/**/*.py` luôn `eol=lf` | `.gitattributes:9` |

## 8. QLĐT `.env.deepcode`: tên biến (không chép bí mật)

Tên biến trong `qldt/src/CodeDream.Api/.env.deepcode.example` **trùng hoàn toàn** với `.env.example`. Chỉ khác giá trị: `APP_PORT`, `CORS_ORIGINS`, `DB_NAME`, `ADMIN_EMAIL`, `HOC_CODE_URL` và chú thích.

| Biến | Giá trị mẫu DeepCode (không bí mật) | Nguồn |
|---|---|---|
| `APP_ENV` | `development` | `qldt/src/CodeDream.Api/.env.deepcode.example:9` |
| `APP_PORT` | `4080` | `qldt/src/CodeDream.Api/.env.deepcode.example:10` |
| `CORS_ORIGINS` | `http://localhost:4000` | `qldt/src/CodeDream.Api/.env.deepcode.example:12` |
| `PUBLIC_API_URL` | (trống) | `qldt/src/CodeDream.Api/.env.deepcode.example:14` |
| `DB_HOST`, `DB_PORT`, `DB_USER`, `DB_NAME`, `DB_SSLMODE` | `localhost`, `5433`, `postgres`, `deepcode_qldt`, `disable` | `qldt/src/CodeDream.Api/.env.deepcode.example:18-23` |
| `DB_PASSWORD` | bí mật | `qldt/src/CodeDream.Api/.env.deepcode.example:21` |
| `JWT_SECRET` | bí mật | `qldt/src/CodeDream.Api/.env.deepcode.example:26` |
| `JWT_EXPIRE_HOURS`, `REFRESH_EXPIRE_DAYS` | `24`, `30` | `qldt/src/CodeDream.Api/.env.deepcode.example:27-28` |
| `ADMIN_NAME`, `ADMIN_PHONE`, `ADMIN_EMAIL` | `Quản trị viên`, `admin`, `admin@deepcode.local` | `qldt/src/CodeDream.Api/.env.deepcode.example:31-33` |
| `ADMIN_PASSWORD` | bí mật | `qldt/src/CodeDream.Api/.env.deepcode.example:34` |
| `LUU_TRU_DIR`, `LUU_TRU_TOI_DA_MB`, `KHOA_BAO_VE_DIR` | `du-lieu/luu-tru`, `1024`, `du-lieu/khoa-bao-ve` | `qldt/src/CodeDream.Api/.env.deepcode.example:38-42` |
| `TICH_HOP_HOC_CODE_KEY` | bí mật; phải trùng `Qldt.KhoaTichHop` trong `api-keys.deepcode.json` | `qldt/src/CodeDream.Api/.env.deepcode.example:44-46` |
| `HOC_CODE_URL`, `HOC_CODE_PUBLIC_URL` | `http://localhost:4100`, (trống) | `qldt/src/CodeDream.Api/.env.deepcode.example:47-49` |
| `NHAC_TU_DONG_TAT` | (trống) | `qldt/src/CodeDream.Api/.env.deepcode.example:51` |
| `HOC_ONLINE_URL` | (trống = tắt) | `qldt/src/CodeDream.Api/.env.deepcode.example:57` |
| `TICH_HOP_TUYEN_SINH_KEY` | bí mật; trống = tắt nhóm `/tich-hop/tuyen-sinh` | `qldt/src/CodeDream.Api/.env.deepcode.example:59-61` |

## 9. Cách chọn thương hiệu khi chạy

| Công cụ | Cách chọn | Nguồn |
|---|---|---|
| `scripts/codedream.py` | `--thuong-hieu codedream\|deepcode`, mặc định `codedream`. Lệnh: `kiem-tra`, `cai`, `chay`, `api`, `web`, `hoc`, `online`. | `scripts/codedream.py:4-14`, `scripts/codedream.py:1248-1267` |
| Lớp `ThuongHieu` trong script | Lấy cổng, CSDL, tệp .env từ bảng `THUONG_HIEU`. Tên tệp khoá và thư mục dữ liệu đọc từ mục `ThuongHieu` của `appsettings.json` + tệp cấu hình của thương hiệu. | `scripts/codedream.py:174-196` |
| Lệnh chạy từng dịch vụ | API: biến `ENV_FILE=<.env của thương hiệu>`. Web QLĐT: `ASPNETCORE_ENVIRONMENT=<môi trường>`, `--urls`. HocOnline: `--environment`, `Qldt__DiaChiApi`, `Qldt__KhoaTichHop`, `LiveKit__*`. HocCode: thêm `-- --environment DeepCode`. | `scripts/codedream.py:917-943` |
| Xoá biến môi trường thừa | Bỏ `ENV_FILE`, `ASPNETCORE_ENVIRONMENT`, `DOTNET_ENVIRONMENT`, `ASPNETCORE_URLS` của cửa sổ cha | `scripts/codedream.py:946-950` |
| `run.ps1` | `.\run.ps1 --thuong-hieu deepcode` gọi `codedream.py chay`, truyền nguyên tham số | `run.ps1:3-4`, `run.ps1:8-12` |
| `run.sh` | `./run.sh --thuong-hieu deepcode` gọi `codedream.py chay "$@"` | `run.sh:3-6` |
| `.claude/launch.json` | Cấu hình DeepCode: `qldt-api-deepcode` (4080), `qldt-web-deepcode` (4000), `hoc-code-deepcode` (4100), `hoc-online-deepcode` (4300), đều gọi `codedream.py … --thuong-hieu deepcode` | `.claude/launch.json:42-74`, `.claude/launch.json:109-119` |
| `hoc-code/trien-khai/chay-server.ps1` (Windows, chạy nền) | `-ThuongHieu codedream\|deepcode`, lưu vào `trien-khai\thuong-hieu.txt`. Tắt mọi cổng của **cả hai** thương hiệu rồi bật **một** thương hiệu (bản Release). Web QLĐT chạy bằng `dotnet run` để có header môi trường. Funnel chỉ cho CodeDream. | `hoc-code/trien-khai/chay-server.ps1:1-13`, `hoc-code/trien-khai/chay-server.ps1:25-32`, `hoc-code/trien-khai/chay-server.ps1:42-46`, `hoc-code/trien-khai/chay-server.ps1:54-79` |
| `hoc-code/trien-khai/cai-dat-windows.ps1` | Khôi phục khoá, dữ liệu, `.env.deepcode`, CSDL DeepCode nếu gói có; tường lửa cổng 4100 chỉ mở cho Tailscale, chặn 4080 từ ngoài; tác vụ "CodeDream server" gọi `chay-server.ps1` **không kèm `-ThuongHieu`** | `hoc-code/trien-khai/cai-dat-windows.ps1:123-129`, `hoc-code/trien-khai/cai-dat-windows.ps1:155-158`, `hoc-code/trien-khai/cai-dat-windows.ps1:162-166` |
| `hoc-code/trien-khai/cai-dat-linux.sh` | Có `.env.deepcode` và `api-keys.deepcode.json` thì tạo thêm dịch vụ systemd `codedream-qldt-deepcode`, `codedream-hoc-code-deepcode` chạy **song song** với CodeDream | `hoc-code/trien-khai/cai-dat-linux.sh:175-221` |
| `hoc-code/trien-khai/deepcode-may-moi.py` | Lối vào cũ, nay chỉ gọi `codedream.py cai\|chay --thuong-hieu deepcode` | `hoc-code/trien-khai/deepcode-may-moi.py:2-13`, `hoc-code/trien-khai/deepcode-may-moi.py:42` |
| `hoc-code/trien-khai/dong-goi-tu-mac.sh` | Đóng gói `api-keys.deepcode.json`, `du-lieu-deepcode/`, `.env.deepcode`, `deepcode_qldt.sql` | `hoc-code/trien-khai/dong-goi-tu-mac.sh:3-5`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:45-47`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:104-109` |
| Chạy tay HocCode DeepCode | `dotnet run --project src/CodeDream.HocCode --no-launch-profile -- --environment DeepCode` | `hoc-code/README.md:353-356` |

## 10. Tích hợp riêng theo thương hiệu (khoá)

| Cặp hệ thống | Khoá phía A | Khoá phía B | Nguồn |
|---|---|---|---|
| HocCode DeepCode ↔ QLĐT DeepCode | `Qldt.KhoaTichHop` trong `api-keys.deepcode.json` | `TICH_HOP_HOC_CODE_KEY` trong `.env.deepcode` | `qldt/src/CodeDream.Api/.env.deepcode.example:44-46`, `scripts/codedream.py:494-519` |
| HocOnline DeepCode ↔ QLĐT DeepCode | `Qldt.KhoaTichHop` trong `bi-mat.DeepCode.json` hoặc biến `Qldt__KhoaTichHop` | `TICH_HOP_HOC_CODE_KEY` trong `.env.deepcode` | `scripts/codedream.py:584-617`, `scripts/codedream.py:929-933` |
| Web tuyển sinh → HocCode DeepCode | `HocCode:KhoaTichHop` của web tuyển sinh (không có mã trong repo) | `TuyenSinh.KhoaTichHop` trong `api-keys.deepcode.json` | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:25-30` |
| Web tuyển sinh → QLĐT DeepCode | `Qldt:KhoaTichHop` của web tuyển sinh | `TICH_HOP_TUYEN_SINH_KEY` trong `.env.deepcode` | `qldt/src/CodeDream.Api/.env.deepcode.example:59-61` |

## 11. Kiểm thử liên quan thương hiệu (có trong code)

| Lớp / phương thức kiểm thử | Kiểm điều gì | Nguồn |
|---|---|---|
| `ThuongHieuTests.MacDinh_LaWebCodeDream` | Mặc định là CodeDream | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:20-21` |
| `ThuongHieuTests.CauHinhDeepCode_TachRieng` | DeepCode khác Data, dữ liệu, cookie, tệp khoá, cổng; `BoQuaMucHocCode=false`; QLĐT 4080/4000; Urls 4100 | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:37-56` |
| `DoiTen_TrangHtml`, `Robo_HuongDanTheoThuongHieu_MacDinhKhongDoi` | Thay tên trong trang và hướng dẫn Robo | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:58-71` |
| `BoQuaMucHocCode_HocSinhHocMoiChuong_KhongHoiQldt` | Cờ bật thì không hỏi QLĐT | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:84-95` |
| `KhoBaiDeepCodeTests` (3 phép thử) | 24 buổi, 278 bài, 6 bài sách đầu mỗi buổi, mã `DC..` | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:98-143` |
| `TrangTheoThuongHieuTests` | Trang không ghi cứng tên; phiên bản js/css | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:146-220` |
| `HocVienChiChoiKhiBat` | Quy tắc `DuocChoi` | `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:243-248` |
| `LoiGiaiMauTests.MoiBai_LoiGiaiMauDuocAC("DataDeepCode", 278)` | Chạy khi đặt `CHAM_TOAN_BO=1` | `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:17-22` |
| `SoanBaiTests.KhoThat_SoanDuocMoiChuong("DataDeepCode")` | Soạn được mọi chương của kho DeepCode | `hoc-code/tests/CodeDream.HocCode.Tests/SoanBaiTests.cs:315-321` |

## 12. Code lệch README / tài liệu (Vấn đề mở)

| # | Nguồn A | Nguồn B | Mô tả lệch |
|---|---|---|---|
| 1 | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:36-38`: "ma trận khoá học × chương bên QLĐT chỉ biết chương của web CodeDream, nên web thương hiệu khác cho học sinh học mọi chương" | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:9` (`BoQuaMucHocCode=false`), `hoc-code/tests/CodeDream.HocCode.Tests/ThuongHieuTests.cs:49` ("QLĐT DeepCode riêng biết chương DeepCode") | Chú thích nói DeepCode nên bỏ qua quyền học, còn cấu hình và kiểm thử lại bật quyền học theo QLĐT. |
| 2 | `README.md:18`: "Hai thương hiệu chạy song song trên cùng một máy được" | `hoc-code/README.md:276`, `hoc-code/trien-khai/chay-server.ps1:2`, `hoc-code/trien-khai/chay-server.ps1:42-46`: trên Windows mỗi lúc một thương hiệu | `cai-dat-linux.sh:175-221` lại chạy song song. Hành vi khác nhau theo nền tảng. |
| 3 | `hoc-code/README.md:252`: tác vụ Windows "bật QLĐT (8080, DeepCode 4080), web học code (3100, DeepCode 4100)"; `hoc-code/trien-khai/cai-dat-windows.ps1:16-17`: "tác vụ bật cả DeepCode" | `hoc-code/trien-khai/cai-dat-windows.ps1:163` (tác vụ không truyền `-ThuongHieu`), `hoc-code/trien-khai/chay-server.ps1:25-29` (chỉ bật một thương hiệu theo `thuong-hieu.txt`) | Tác vụ chỉ bật một thương hiệu, không bật cả hai. |
| 4 | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:42`: "Dịch vụ tự bật trên máy chủ (systemd, tác vụ Windows) vẫn chỉ dựng cho CodeDream" | `hoc-code/trien-khai/cai-dat-linux.sh:175-221`, `hoc-code/trien-khai/chay-server.ps1:54-58` | Script triển khai đã hỗ trợ DeepCode. |
| 5 | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:41`: "Khác biệt mới giữa hai thương hiệu phải thêm thành khoá cấu hình …, không rẽ nhánh code" | `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:85-93`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:77`, `hoc-code/src/CodeDream.HocCode/wwwroot/index.html:176` | Vẫn có regex ghi cứng tiền tố `DeepCode` (rẽ theo tên chương, không theo cấu hình). |
| 6 | `hoc-code/README.md:338`: dẫn tới ADR-0007 để chứng minh "chung mã nguồn trong cùng repo" | `docs/adr/0007-web-deepcode-cung-ma-nguon.md:1-3` | ADR-0007 mô tả mô hình nhánh git `deepcode` và đã bị thay thế; mô hình hiện tại nằm ở ADR-0008. |
| 7 | `docs/adr/0007-web-deepcode-cung-ma-nguon.md` (bảng khoá ghi `CoSql`) | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:16-52` (không có `CoSql`), `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19` (`Sql:BatTat`) | Tên khoá trong ADR cũ không còn tồn tại. |
| 8 | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:10` ("nhánh deepcode"), `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:16` ("nhánh deepcode") | ADR-0008 | Chú thích còn dùng khái niệm nhánh git cũ. |
| 9 | `hoc-code/NguonBai/deepcode/cong-cu/HUONG_DAN_GOI_Y.md:3`, `hoc-code/NguonBai/deepcode/cong-cu/HUONG_DAN_GOI_Y.md:24`: đường dẫn tuyệt đối `/Users/codedream/Documents/DeepCode-HocCode/...` | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:40` (đã bỏ thư mục `DeepCode-HocCode/`) | Hướng dẫn soạn gợi ý trỏ tới bố cục thư mục cũ. |
| 10 | `qldt/src/CodeDream.Ui/Services/CauHinhUi.cs:8`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:184` (`Code Dream`) | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:18` (`CodeDream`) | Tên mặc định của thương hiệu viết khác nhau giữa QLĐT và HocCode. |
| 11 | `docs/adr/0008-mot-repo-thuong-hieu-bang-cau-hinh.md:20-25` (bảng hai thương hiệu) | `scripts/codedream.py:80-87`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:1-12` | ADR-0008 không nhắc HocOnline (3300/4300, `bi-mat.DeepCode.json`). |

## 13. Phụ thuộc ngoài theo thương hiệu

| Phụ thuộc | Ghi chú | Nguồn |
|---|---|---|
| PostgreSQL 16 (Docker `postgres:16-alpine`) | Một máy chủ, mỗi thương hiệu một CSDL | `compose.yaml:1-19` |
| Cloudflare Tunnel | `deepcode.<tên miền>` → `127.0.0.1:4100` | `hoc-code/trien-khai/cai-dat-windows.ps1:198-203`, `hoc-code/trien-khai/cai-dat-linux.sh:230-234` |
| Tailscale | Tường lửa Windows: 4100 chỉ cho 100.64.0.0/10; Funnel không dùng cho DeepCode | `hoc-code/trien-khai/cai-dat-windows.ps1:155-158`, `hoc-code/trien-khai/chay-server.ps1:59` |
| LiveKit + egress | Thư mục ghi hình theo thương hiệu | `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:7-9` |
| Nhà cung cấp AI (Gemini, Claude…) | Khoá riêng trong `api-keys.deepcode.json`; danh sách nhà cung cấp dùng chung `appsettings.json` | `hoc-code/src/CodeDream.HocCode/appsettings.json:13-44`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:47-48` |
| Python 3 | Chạy `scripts/codedream.py` và công cụ `NguonBai/deepcode/cong-cu/` | `run.sh:6`, `hoc-code/NguonBai/deepcode/cong-cu/tao_data.py:3` |

## 14. Điều chưa rõ

| # | Câu hỏi | Dữ kiện trong code | Ai trả lời |
|---|---|---|---|
| 1 | Lời giải mẫu lấy từ nguồn bài (`nguon-bai`) có hoạt động với DeepCode không? | `SoanBaiStore.LoiGiai` tìm ở `NguonBai/<id chương>/loigiai` (`hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:169-172`, thư mục gốc `hoc-code/src/CodeDream.HocCode/Program.cs:43`). Chương DeepCode có id `dc-bNN`, nhưng lời giải nằm ở `NguonBai/deepcode/loigiai/`, không có thư mục `NguonBai/dc-bNN/`. | Lập trình viên |
| 2 | QLĐT DeepCode và CodeDream chạy cùng lúc có dùng chung thư mục `du-lieu/luu-tru` (gồm hàng đợi Drive `hang-doi-drive`) và `du-lieu/khoa-bao-ve` không? Có xung đột không? | Cả hai tệp mẫu đặt `LUU_TRU_DIR=du-lieu/luu-tru`, `KHOA_BAO_VE_DIR=du-lieu/khoa-bao-ve` (`qldt/src/CodeDream.Api/.env.deepcode.example:38-42`). Script chạy API trong cùng thư mục `qldt/src/CodeDream.Api` (`scripts/codedream.py:921-922`). Tên ứng dụng bảo vệ dữ liệu giống nhau `CodeDream.Qldt` (`qldt/src/CodeDream.Api/Program.cs:35-36`). Hàng đợi Drive: `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:52`. | Lập trình viên / vận hành |
| 3 | Cookie đăng nhập HocCode của thương hiệu này có bị thương hiệu kia giải mã được không (nếu ai đó đổi tên cookie)? | HocCode không cấu hình `DataProtection` (không có `AddDataProtection` trong `hoc-code/src/CodeDream.HocCode`). Hai thương hiệu chạy từ cùng thư mục gốc, cùng người dùng hệ điều hành. Chỉ có tên cookie khác (`hoc-code/src/CodeDream.HocCode/Program.cs:85`). | Lập trình viên (bảo mật) |
| 4 | Thầy cô DeepCode có thấy lối vào Robo phiêu lưu không, và màn chơi mở hay khoá khi lộ trình rỗng? | `CoPhieuLuu` mặc định `true` và DeepCode không tắt (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:44`); không có `DataDeepCode/phieu-luu.json` (`hoc-code/src/CodeDream.HocCode/PhieuLuu/LoTrinhPhieuLuu.cs:30`). `PhieuLuu/README.md:12` nói "học sinh DeepCode chưa thấy game". | Chủ dự án |
| 5 | Có web tuyển sinh riêng cho DeepCode không? | `api-keys.deepcode.json` có khoá `TuyenSinh.*` và `.env.deepcode.example` có `TICH_HOP_TUYEN_SINH_KEY`, nhưng trong repo không có mã web tuyển sinh. | Chủ dự án |
| 6 | App di động QLĐT có dùng cho DeepCode không? | `ApiUrl` ghi cứng 8080 (`qldt/src/CodeDream.Mobile/MauiProgram.cs:8-10`). | Chủ dự án |
| 7 | Web QLĐT DeepCode khi publish (không qua `dotnet run`) có nạp đúng `appsettings.DeepCode.json` không? | Không có header `Blazor-Environment` thì giữ môi trường lúc build (`qldt/src/CodeDream.Web/wwwroot/index.html:46-50`). `chay-server.ps1` hiện dùng `dotnet run` (`hoc-code/trien-khai/chay-server.ps1:77`); `cai-dat-linux.sh` không tạo dịch vụ web QLĐT DeepCode (chỉ `codedream-qldt-deepcode` là API và `codedream-hoc-code-deepcode`: `hoc-code/trien-khai/cai-dat-linux.sh:183-212`). | Vận hành |
| 8 | Liên kết trong thông báo hỏi đáp gửi thầy cô (`http://localhost:4100/thay-co/#…`) có mở được từ máy thầy cô không? | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:72`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:15`. | Vận hành |
| 9 | Ai duyệt và quyết định khác biệt nội dung giữa hai thương hiệu (giáo trình 24 buổi, nhóm tuổi `cap2`)? Thời hạn lưu dữ liệu học sinh DeepCode có giống CodeDream không? | Chương DeepCode ghi `nhomTuoi: cap2` (`hoc-code/src/CodeDream.HocCode/DataDeepCode/chuong/dc-b01/chuong.json:6`). Code không có quy định lưu trữ theo thương hiệu. | Chủ dự án, pháp chế |
| 10 | Gói `--goi` có khôi phục dữ liệu HocOnline DeepCode (`du-lieu/DeepCode`, bản ghi hình) không? | `scripts/codedream.py:655-686` chỉ khôi phục `api-keys`, `du-lieu-deepcode`, `.env.deepcode`, SQL. | Vận hành |
