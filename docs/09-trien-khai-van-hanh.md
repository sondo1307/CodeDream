# Triển khai và vận hành (Runbook)

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL09-VH |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 · 18/11/2026 của repo CodeDream-HocCode) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án và người phụ trách vận hành máy chủ (xem [Câu hỏi mở](#câu-hỏi-mở), câu 1) |
| Trạng thái | Bản nháp chờ duyệt |
| Script máy làm việc | `run.ps1`, `run.sh`, `scripts/codedream.py` ở gốc repo (cả hai thương hiệu) |
| Script máy chủ chạy nền | `hoc-code/trien-khai/` (`cai-dat-windows.ps1`, `chay-server.ps1`, `cai-dat-linux.sh`, `dong-goi-tu-mac.sh`) |
| Hướng dẫn cài từng bước | [README gốc của repo](../README.md); [README web học code](../hoc-code/README.md) mục "Cho học sinh ở xa vào học", "[Chuyển máy chủ sang máy khác](../hoc-code/README.md#chuyển-máy-chủ-sang-máy-khác-windows-hoặc-linux)"; [README lớp học online](../hoc-online/README.md) mục "Triển khai thật"; [README QLĐT](../qldt/README.md) |
| Tài liệu liên quan | [Kiến trúc](05-kien-truc.md), [Thiết kế dữ liệu](06-thiet-ke-du-lieu.md), [Kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md), [Bảo mật và rủi ro](10-bao-mat-va-rui-ro.md), [Quy trình phát triển](11-quy-trinh-phat-trien.md) |

## Phạm vi

Tài liệu mô tả cách cài, cấu hình, chạy, giám sát, sao lưu, chuyển máy và phát hành cho toàn bộ monorepo:

| Hệ thống | Thư mục | Có trong tài liệu này |
| --- | --- | --- |
| Web học code (HocCode), hai thương hiệu CodeDream và DeepCode | `hoc-code/` | Có |
| QLĐT: API (PostgreSQL) + web Blazor | `qldt/src/CodeDream.Api`, `qldt/src/CodeDream.Web` | Có |
| QLĐT: app di động (MAUI) | `qldt/src/CodeDream.Mobile` | Chỉ ghi chú: không nằm trong solution và không có script triển khai (`qldt/README.md` mục "App di động"); địa chỉ API ghi cứng `localhost:8080` / `10.0.2.2:8080` (`qldt/src/CodeDream.Mobile/MauiProgram.cs:9-10`) |
| Lớp học online (HocOnline) + LiveKit | `hoc-online/` | Có |
| Web tuyển sinh | không có mã trong repo | Chỉ phần cấu hình khoá tích hợp phía HocCode và QLĐT |

Quy ước trong tài liệu:

- **Đã làm**: hành vi có trong code/script, kèm nguồn `đường/dẫn:dòng` tính từ gốc repo.
- **Đề xuất**: chưa có trong code; là việc nên làm, cần chủ dự án duyệt.
- Không ghi giá trị bí mật, chỉ ghi tên khoá và nơi lưu.

---

## 1. Môi trường

| Môi trường | Mục đích | Cách chạy | Cấu hình AI | Dữ liệu | Mức độ |
| --- | --- | --- | --- | --- | --- |
| DEV (máy lập trình) | Viết code, chạy test, thử | `run.ps1` / `run.sh` / `scripts/codedream.py` hoặc `.claude/launch.json` | Không có key AI cho một nhà cung cấp thì nhà cung cấp đó chạy chế độ thử (mock) (`hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:26-30`); script `cai` in cảnh báo (`scripts/codedream.py:521-523`) | Tài khoản thử, dữ liệu mẫu | Đã làm |
| PROD (máy chủ trung tâm) | Học sinh, giáo viên, nhân viên dùng thật | Windows: tác vụ "CodeDream server" + `chay-server.ps1`; Linux: systemd (mục 4.2, 4.3) | Key trả phí: `api-keys*.json`, hoặc `AI:NhaCungCap:<tên>:ApiKeys` trong appsettings, hoặc biến môi trường `<TÊN>_API_KEYS` (mục 5.1) | Thật | Đã làm (script) |
| STAGING | Thử bản mới với bản sao dữ liệu đã ẩn danh trước khi lên PROD | — | Key trả phí, hạn mức thấp | Bản sao đã ẩn danh | Đề xuất |

Hiện chỉ có DEV và PROD. Khi chưa có STAGING: phát hành ngoài giờ học và giữ sẵn bản cũ để quay lui (mục 12).

Cấu hình thử riêng có sẵn cho DEV (Đã làm): `.claude/launch.json` có 10 cấu hình, gồm `hoc-code-thu` (cổng 3200, dữ liệu riêng `bin/du-lieu-thu`, tắt SQL) và `hoc-code-cloudflare` (`TruyCap__ChoCloudflare=true`) (`.claude/launch.json:5-118`).

Máy dev dùng chung CSDL thật: đặt `NHAC_TU_DONG_TAT=1` trong `.env` QLĐT để máy đó không quét/gửi nhắc tự động (nhắc lịch học, nhắc BTVN qua Zalo OA) (`qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:6-7`, `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:15-18`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:81`, `qldt/src/CodeDream.Api/.env.example:50`).

---

## 2. Thành phần, cổng và hai thương hiệu

### 2.1 Bảng cổng (Đã làm)

| Dịch vụ | CodeDream | DeepCode | Nghe trên | Nguồn |
| --- | --- | --- | --- | --- |
| Web học code | 3100 | 4100 | `0.0.0.0` (mọi địa chỉ; web tự lọc theo Tailscale, mục 6) | `scripts/codedream.py:80-87`, `hoc-code/src/CodeDream.HocCode/appsettings.json:10`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2` |
| API QLĐT | 8080 | 4080 | `0.0.0.0:APP_PORT` | `scripts/codedream.py:80-87`, `qldt/src/CodeDream.Api/Program.cs:14` |
| Web QLĐT (Blazor) | 3000 | 4000 | `http://localhost:<cổng>` (chỉ máy này) | `scripts/codedream.py:923-927`, `hoc-code/trien-khai/chay-server.ps1:76-79`; qua Internet: `https://qldt.hoccode.uk` (mục 6.2) |
| Lớp học online | 3300 | 4300 | `0.0.0.0` | `scripts/codedream.py:938-939`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:2` |
| LiveKit (tín hiệu + API) | 7880 (dùng chung) | 7880 (dùng chung) | `127.0.0.1` (`LIVEKIT_BIND`) | `hoc-online/livekit/compose.yaml:29` |
| LiveKit media | 7881/tcp, 7882/udp | (dùng chung) | mọi địa chỉ | `hoc-online/livekit/compose.yaml:30-31`, `hoc-online/livekit/livekit.yaml:5-7` |
| PostgreSQL (máy làm việc, compose) | 5433 (`PG_PORT`) | (dùng chung, CSDL `deepcode_qldt`) | `127.0.0.1` | `compose.yaml:17`, `scripts/codedream.py:75` |
| PostgreSQL (máy chủ Windows/Linux cài bằng winget/apt) | 5432 | (dùng chung) | theo cài đặt hệ điều hành | Windows: `hoc-code/trien-khai/cai-dat-windows.ps1:79`; Linux: gói `postgresql` (`hoc-code/trien-khai/cai-dat-linux.sh:51`), cổng 5432 ghi vào `.env` (`hoc-code/trien-khai/cai-dat-linux.sh:78`, `hoc-code/trien-khai/cai-dat-linux.sh:82`) |
| MySQL chấm bài SQL (web học code tự bật) | 3398 | tắt (`Sql:BatTat=false`) | `127.0.0.1` | `hoc-code/src/CodeDream.HocCode/appsettings.json:79-86`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:108` |
| Docker (hộp cách ly chấm bài, PostgreSQL compose, LiveKit) | — | — | — | `scripts/codedream.py:253-262` |
| Cloudflare Tunnel | — | — | vào qua `127.0.0.1`, không cần mở cổng vào | `hoc-code/trien-khai/cai-dat-windows.ps1:155` |
| Tailscale | — | — | kết nối vào 3100/4100 từ dải `100.64.0.0/10` được tường lửa Windows cho phép (mục 6.3) | `hoc-code/trien-khai/cai-dat-windows.ps1:151`, `hoc-code/trien-khai/cai-dat-windows.ps1:156` |

Tên CSDL QLĐT: `codedream_qldt` / `deepcode_qldt`; file cấu hình API: `.env` / `.env.deepcode`; môi trường web QLĐT: `Development` / `DeepCode`; file bí mật lớp online: `bi-mat.json` / `bi-mat.DeepCode.json` (`scripts/codedream.py:79-88`).

Máy chủ không được ngủ. Windows: script in nhắc đặt "When plugged in: Never" (`hoc-code/trien-khai/cai-dat-windows.ps1:246`); tác vụ được phép chạy khi dùng pin (`hoc-code/trien-khai/cai-dat-windows.ps1:165`). macOS (bản cũ ghi `caffeinate -dis`): ⚠️ Cần xác nhận: máy chủ còn chạy macOS không (câu hỏi mở 2).

### 2.2 Hai thương hiệu trên cùng một máy

| Cách chạy | Hai thương hiệu cùng lúc? | Nguồn | Mức độ |
| --- | --- | --- | --- |
| Máy làm việc (`scripts/codedream.py chay`) | Được: mỗi thương hiệu một lệnh, cổng khác nhau, dùng chung PostgreSQL compose và LiveKit 7880. Lệnh dừng nếu cổng của thương hiệu đang bị giữ | `scripts/codedream.py:79-88`, `scripts/codedream.py:1063-1065` | Đã làm |
| Máy chủ Windows (`chay-server.ps1`) | **Không**: mỗi lần bật dừng mọi tiến trình nghe 3000, 8080, 3100, 3300, 4000, 4080, 4100, 4300 rồi chỉ bật một thương hiệu; thương hiệu chọn bằng `-ThuongHieu`, nhớ vào `hoc-code/trien-khai/thuong-hieu.txt`, mặc định `codedream` | `hoc-code/trien-khai/chay-server.ps1:25-29`, `hoc-code/trien-khai/chay-server.ps1:42-46` | Đã làm |
| Máy chủ Linux (systemd) | Được cho API QLĐT + web học code: thêm `codedream-qldt-deepcode`, `codedream-hoc-code-deepcode` khi có `.env.deepcode` và `api-keys.deepcode.json` | `hoc-code/trien-khai/cai-dat-linux.sh:175-222` | Đã làm |

README gốc và README web học code mô tả khác nhau về việc này: xem [Vấn đề mở](#vấn-đề-mở) 1, 2.

---

## 3. Yêu cầu máy

| Thành phần | Yêu cầu | Dùng cho | Nguồn |
| --- | --- | --- | --- |
| .NET SDK | 10.x (ghim `10.0.100`, `rollForward: latestFeature`); script kiểm `dotnet --list-sdks` có bản `10.` | build, chạy cả 3 hệ thống | `global.json:3-4`, `scripts/codedream.py:228-239` |
| Python 3 | Thư viện chuẩn; Windows tìm `py -3` rồi `python`, thiếu thì gợi ý `winget install Python.Python.3.12` | `scripts/codedream.py` | `run.ps1:9-15`, `scripts/codedream.py:26` |
| Docker + docker compose | Bắt buộc khi dùng PostgreSQL compose; cần để chấm bài ngoài Python, và để chạy LiveKit. Thiếu Docker thì `chay` bỏ lớp online | PostgreSQL compose, image chấm bài, LiveKit | `scripts/codedream.py:829-844`, `scripts/codedream.py:860-865`, `scripts/codedream.py:1054-1055` |
| Node.js ≥ 18 | Tuỳ chọn: tải thư viện + mô hình AI cho trình duyệt (≈ 60 MB). Thiếu thì chỉ cảnh báo | Giám sát AI lớp online | `scripts/codedream.py:885-912` |
| MySQL (`mysqld`) | Cần có trên máy để web học code tự bật máy chấm SQL; web tự tìm `/usr/local/mysql`, Homebrew, PATH, `C:\Program Files\MySQL`, Laragon. **Không script cài nào cài MySQL** | Bài SQL (chỉ CodeDream) | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:94`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:138-146` |
| Font TrueType có dấu tiếng Việt cho PDF phiếu đánh giá (API QLĐT) | Cần **ít nhất bản thường** của một trong ba bộ: Arial (`arial.ttf`, `arialbd.ttf`, `ariali.ttf`, `arialbi.ttf`), DejaVu Sans (`DejaVuSans.ttf`, `DejaVuSans-Bold.ttf`, `DejaVuSans-Oblique.ttf`, `DejaVuSans-BoldOblique.ttf`), Liberation Sans (`LiberationSans-Regular.ttf`, `LiberationSans-Bold.ttf`, `LiberationSans-Italic.ttf`, `LiberationSans-BoldItalic.ttf`); thiếu bản đậm/nghiêng thì PDFsharp giả lập từ bản thường. Thư mục dò: `PHIEU_FONT_DIR` (nếu đặt, mục 5.4) → thư mục do `Environment.GetFolderPath(Environment.SpecialFolder.Fonts)` trả về (trên Windows là thư mục Fonts của hệ thống; trên Linux/macOS ⚠️ Cần xác nhận là thư mục nào, câu hỏi mở 22) → `/usr/share/fonts/truetype/dejavu`, `/usr/share/fonts/dejavu`, `/usr/share/fonts/truetype/liberation`, `/usr/share/fonts/liberation`, `/usr/share/fonts/TTF`; thư mục không tồn tại thì bỏ qua. ⚠️ Cần xác nhận: máy chủ (kể cả Windows) đã có sẵn một trong ba bộ font chưa (câu hỏi mở 22). **Không script cài nào cài gói font** (mục 4.3) | Lưu phiếu đánh giá thành PDF vào thư mục lớp (xem [03.2-SRS-qldt.md](03.2-SRS-qldt.md)) | `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:186-196`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:200-205`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:214-220`, `hoc-code/trien-khai/cai-dat-linux.sh:51` |
| PostgreSQL | Máy làm việc: image `postgres:16-alpine` qua compose; máy chủ Windows: winget `PostgreSQL.PostgreSQL.16` cổng 5432; máy chủ Linux: gói `postgresql` mặc định của apt (không ghim phiên bản), cổng 5432 | CSDL QLĐT | `compose.yaml:10`, `hoc-code/trien-khai/cai-dat-windows.ps1:79`, `hoc-code/trien-khai/cai-dat-linux.sh:51`, `hoc-code/trien-khai/cai-dat-linux.sh:78` |
| Image chấm bài `codedream-cham:1` | `ubuntu:24.04` + build-essential, python3, numpy, openjdk-17, nodejs, golang, .NET 10 SDK; lần đầu build 5–10 phút | Hộp cách ly chấm bài | `hoc-code/trien-khai/docker/Dockerfile:4-20`, `scripts/codedream.py:780` |
| Image LiveKit | `redis:7.4-alpine`, `livekit/livekit-server:v1.13.11`, `livekit/egress:v1.14.1` (lần đầu tải khoảng 1 GB) | Lớp học online | `hoc-online/livekit/compose.yaml:13`, `hoc-online/livekit/compose.yaml:19`, `hoc-online/livekit/compose.yaml:34`, `scripts/codedream.py:339` |
| Máy chủ Windows | Windows 10/11, quyền Administrator khi cài, có `winget` | `cai-dat-windows.ps1` | `hoc-code/trien-khai/cai-dat-windows.ps1:1-3`, `hoc-code/trien-khai/cai-dat-windows.ps1:51` |
| Máy chủ Linux | Ubuntu 22.04/24.04 hoặc WSL2 có systemd; người dùng thường có sudo, không chạy bằng root | `cai-dat-linux.sh` | `hoc-code/trien-khai/cai-dat-linux.sh:2`, `hoc-code/trien-khai/cai-dat-linux.sh:38-47` |
| Mạng lúc cài | Tải từ `dot.net` (Linux và image chấm bài), `pkg.cloudflare.com`, `tailscale.com/install.sh` (Linux chạy `curl … \| sh`); kéo image `ubuntu:24.04`, `redis`, `livekit/*` (tên image không ghi registry riêng); mô hình AI trình duyệt từ `registry.npmjs.org`, `huggingface.co`, `storage.googleapis.com/mediapipe-models` | Cài đặt | `hoc-code/trien-khai/cai-dat-linux.sh:57-60`, `hoc-code/trien-khai/cai-dat-linux.sh:67-68`, `hoc-code/trien-khai/cai-dat-linux.sh:270`, `hoc-code/trien-khai/docker/Dockerfile:4`, `hoc-code/trien-khai/docker/Dockerfile:16`, `hoc-online/livekit/compose.yaml:13`, `hoc-online/livekit/compose.yaml:19`, `hoc-online/nhan-dien-web/tai-mo-hinh.mjs:15` |

CPU, RAM, dung lượng đĩa tối thiểu của máy chủ: ⚠️ Cần xác nhận (code không quy định; câu hỏi mở 16).

---

## 4. Cài đặt

### 4.1 Máy làm việc / máy thử: `run.ps1`, `run.sh`, `scripts/codedream.py` (Đã làm)

| Lệnh (ở gốc repo) | Việc | Nguồn |
| --- | --- | --- |
| `./run.sh [--thuong-hieu deepcode] [--goi <gói>]` | `python3 scripts/codedream.py chay …` | `run.sh:6` |
| `.\run.ps1 [--thuong-hieu deepcode] [--goi <gói>]` | `py -3 scripts\codedream.py chay …` (hoặc `python`) | `run.ps1:8-17` |
| `python3 scripts/codedream.py kiem-tra` | Chỉ báo tình trạng (phần mềm, cấu hình, dịch vụ, mô hình AI, cổng), không sửa; thoát 0/1 | `scripts/codedream.py:1134-1237` |
| `python3 scripts/codedream.py cai` | Bước 1–7 dưới đây, không bật server | `scripts/codedream.py:803-874`, `scripts/codedream.py:1270-1272` |
| `python3 scripts/codedream.py chay` | `cai` + bước 8 (LiveKit) + bước 9 (bật server, Ctrl+C tắt tất cả) | `scripts/codedream.py:1049-1129` |
| `python3 scripts/codedream.py api\|web\|hoc\|online` | Bật một server ở cửa sổ hiện tại (cho `.claude/launch.json`), không build lại toàn bộ | `scripts/codedream.py:954-998` |
| `python3 scripts/codedream.py nhan-dien` | Đã bỏ: chỉ in thông báo, thoát 0 | `scripts/codedream.py:1262-1266` |
| Tuỳ chọn | `--thuong-hieu codedream\|deepcode` (mặc định `codedream`); `--goi <file>` (chỉ với `cai`/`chay`); `--db-ngoai --db-host --db-port --db-user` (mặc định `localhost`, `5432`, `postgres`, hỏi mật khẩu); `--bo-qua-image` | `scripts/codedream.py:1252-1261` |
| Lối vào cũ của DeepCode | `hoc-code/trien-khai/deepcode-may-moi.py` chỉ chuyển sang `scripts/codedream.py cai\|chay --thuong-hieu deepcode` | `hoc-code/trien-khai/deepcode-may-moi.py:42-47` |

Các bước của `cai` / `chay`:

| Bước | Việc | Nguồn |
| --- | --- | --- |
| 1. Kiểm tra máy | Python; .NET SDK 10 (tìm cả đường dẫn cài mặc định, đặt `DOTNET_ROOT`); trạng thái Docker `thieu/tat/quyen/chay` | `scripts/codedream.py:805-815`, `scripts/codedream.py:201-215` |
| 2. File cấu hình | Tạo `.env` gốc (`PG_PORT`, `PG_PASSWORD`); giải nén gói nếu có `--goi`; tạo `.env` QLĐT từ mẫu nếu chưa có; báo chỗ lệch | `scripts/codedream.py:819-825` |
| 3. PostgreSQL | `.env` QLĐT trỏ `localhost:PG_PORT` thì bật compose (`up -d --wait`, tự mở Docker Desktop, chờ tối đa 3 phút), ngược lại dùng PostgreSQL có sẵn; nạp `.sql` của gói nếu có | `scripts/codedream.py:827-851`, `scripts/codedream.py:265-282`, `scripts/codedream.py:750-769` |
| 4. Khoá tích hợp | Đồng bộ `TICH_HOP_HOC_CODE_KEY` (QLĐT) ↔ `Qldt.KhoaTichHop` (`api-keys*.json`) ↔ `Qldt.KhoaTichHop` (`bi-mat*.json` lớp online): chỗ trống thì điền, lệch thì báo lỗi, không ghi đè | `scripts/codedream.py:856-858`, `scripts/codedream.py:481-524`, `scripts/codedream.py:588-619` |
| 5. Image chấm bài | `docker build -t <ChayCode:ImageDocker>` từ `hoc-code/trien-khai/docker` (mặc định `codedream-cham:1`), tạo volume `codedream-cache`; Docker không chạy thì bỏ qua (chỉ Python chạy được) | `scripts/codedream.py:860-865`, `scripts/codedream.py:772-786`, `scripts/codedream.py:294-298` |
| 6. Build | `dotnet tool restore` trong `qldt/` (nếu có), `dotnet build CodeDream.slnx -v q` (cấu hình Debug mặc định) | `scripts/codedream.py:789-798` |
| 7. Mô hình AI trình duyệt | `node hoc-online/nhan-dien-web/tai-mo-hinh.mjs` vào `hoc-online/src/CodeDream.HocOnline/wwwroot/lib`; lỗi chỉ cảnh báo | `scripts/codedream.py:872-873`, `scripts/codedream.py:894-912` |
| 8. LiveKit (chỉ `chay`) | Docker không chạy hoặc cổng lớp online đang bị giữ → bỏ lớp online; ngược lại `docker compose up -d` LiveKit (tại chỗ hoặc chế độ VPS), chờ cổng 7880 tối đa 30 giây | `scripts/codedream.py:1051-1061`, `scripts/codedream.py:315-350` |
| 9. Bật server (chỉ `chay`) | Thứ tự API → web QLĐT → web học code → (lớp online). Dừng nếu cổng đã bị giữ. Chờ API tối đa 300 giây, server khác 180 giây. In địa chỉ và tài khoản/mật khẩu admin QLĐT | `scripts/codedream.py:1062-1111` |
| Tắt | Ctrl+C: Windows gửi `CTRL_BREAK_EVENT`, Unix `SIGTERM` cả nhóm; quá 15 giây thì `taskkill /T /F` / `SIGKILL` | `scripts/codedream.py:1024-1046` |

Cách bật từng server khi chạy bằng script:

| Server | Lệnh | Biến môi trường truyền vào | Nguồn |
| --- | --- | --- | --- |
| `api` | `dotnet run --project qldt/src/CodeDream.Api --no-launch-profile` (thư mục chạy = thư mục API) | `ENV_FILE=<.env hoặc .env.deepcode>` | `scripts/codedream.py:920-922` |
| `web` | `dotnet run --project qldt/src/CodeDream.Web --no-launch-profile -- --urls http://localhost:<cổng>` (máy chủ dev Blazor) | `ASPNETCORE_ENVIRONMENT=Development\|DeepCode` | `scripts/codedream.py:923-927` |
| `online` | `dotnet run --project hoc-online/src/CodeDream.HocOnline --no-launch-profile -- --environment <môi trường> --urls http://0.0.0.0:<cổng>` | `Qldt__DiaChiApi`, `Qldt__KhoaTichHop`, `LiveKit__ApiKey`, `LiveKit__ApiSecret` | `scripts/codedream.py:928-939` |
| `hoc` | `dotnet run --project hoc-code/src/CodeDream.HocCode --no-launch-profile` (+ `-- --environment DeepCode`) | `ASPNETCORE_ENVIRONMENT=Development` | `scripts/codedream.py:940-943` |
| (tất cả, khi chạy bằng `chay`) | Thêm `--no-build` (đã build ở bước 6) | | `scripts/codedream.py:919`, `scripts/codedream.py:1078` |
| (tất cả) | Xoá `ENV_FILE`, `ASPNETCORE_ENVIRONMENT`, `DOTNET_ENVIRONMENT`, `ASPNETCORE_URLS` thừa hưởng từ cửa sổ | | `scripts/codedream.py:946-951` |

### 4.2 Máy chủ Windows: `hoc-code/trien-khai/cai-dat-windows.ps1` (Đã làm)

Chạy trong PowerShell "Run as administrator": `hoc-code\trien-khai\cai-dat-windows.ps1 [-Goi <gói>.tar.gz] [-Funnel] [-Cloudflare] [-Qldt <thư mục>]` (`hoc-code/trien-khai/cai-dat-windows.ps1:6-25`). Chỉ thêm `-Goi` ở lần đầu: lần sau sẽ ghi đè dữ liệu (`hoc-code/trien-khai/cai-dat-windows.ps1:15`).

| Bước | Việc | Nguồn |
| --- | --- | --- |
| 1 | Đọc `goi/qldt/.env` (hoặc `.env` hiện tại); `DB_PASSWORD` trống thì sinh 24 ký tự | `hoc-code/trien-khai/cai-dat-windows.ps1:53-71` |
| 2 | `winget`: Git, .NET SDK 10, Docker Desktop, Tailscale, (cloudflared), PostgreSQL 16 cổng 5432 | `hoc-code/trien-khai/cai-dat-windows.ps1:73-80` |
| 3 | Mở Docker Desktop (chờ tối đa 5 phút), build `codedream-cham:1`, tạo volume `codedream-cache` | `hoc-code/trien-khai/cai-dat-windows.ps1:82-92` |
| 4 | Khôi phục gói: chép `api-keys*.json`, `du-lieu*/` (xoá thư mục cũ), `.env*` (đổi `DB_HOST/PORT/PASSWORD`), **`DROP DATABASE IF EXISTS` rồi tạo lại và nạp `.sql`**, khoá Cloudflare. Không có gói: tạo `.env` từ mẫu với JWT 64 ký tự, mật khẩu admin 12 ký tự, in mật khẩu admin | `hoc-code/trien-khai/cai-dat-windows.ps1:96-142` |
| 5 | `dotnet build -c Release` web học code và API QLĐT (không build web QLĐT, lớp online) | `hoc-code/trien-khai/cai-dat-windows.ps1:144-146` |
| 6 | Tường lửa (mục 6.3) | `hoc-code/trien-khai/cai-dat-windows.ps1:148-159` |
| 7 | Tác vụ "CodeDream server" chạy `chay-server.ps1` **khi người dùng đăng nhập** (`-AtLogOn`), không giới hạn thời gian | `hoc-code/trien-khai/cai-dat-windows.ps1:161-167` |
| 8 | `tailscale up`; `-Funnel` → `tailscale funnel --bg 3100`, không thì `funnel reset` | `hoc-code/trien-khai/cai-dat-windows.ps1:169-186` |
| 8b | `-Cloudflare`: ghi `%USERPROFILE%\.cloudflared\config.yml`: `<tên miền>`, `codedream.<tên miền>` → 3100; `deepcode.<tên miền>` → 4100 (nếu có dữ liệu DeepCode); `online.<tên miền>` → 3300; `livekit.<tên miền>` → 7880; `qldt.<tên miền>` → web QLĐT 3000, riêng đường dẫn `/api/` → API 8080; còn lại 404 | `hoc-code/trien-khai/cai-dat-windows.ps1:188-213` |
| 9 | Dừng tiến trình nghe 8080, 3100, 4080, 4100; chạy tác vụ; thử `/dang-nhap.html` qua Tailscale / Cloudflare / Funnel; in lệnh kiểm tra hộp cách ly | `hoc-code/trien-khai/cai-dat-windows.ps1:215-249` |

`chay-server.ps1` (tác vụ gọi mỗi lần đăng nhập; chạy tay để đổi thương hiệu, không cần admin):

| Hành vi | Nguồn |
| --- | --- |
| Tham số `-Qldt`, `-Funnel`, `-Cloudflare`, `-ThuongHieu codedream\|deepcode`; DeepCode thiếu `.env.deepcode` hoặc `api-keys.deepcode.json` thì thoát | `hoc-code/trien-khai/chay-server.ps1:13`, `hoc-code/trien-khai/chay-server.ps1:30-33` |
| Mở Docker Desktop nếu chưa chạy, chờ tối đa 3 phút (36 × 5 giây) | `hoc-code/trien-khai/chay-server.ps1:35-40` |
| Dừng mọi tiến trình nghe 8 cổng của cả hai thương hiệu | `hoc-code/trien-khai/chay-server.ps1:42-46` |
| API QLĐT: `dotnet bin\Release\net10.0\CodeDream.Api.dll`, `ENV_FILE`; khoá tích hợp truyền qua biến `TICH_HOP_HOC_CODE_KEY` đọc từ `api-keys*.json` (biến môi trường thật được ưu tiên hơn `.env`) | `hoc-code/trien-khai/chay-server.ps1:66-69`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:141-143` |
| Web học code: dll Release, `TruyCap__ChoFunnel` (chỉ CodeDream), `TruyCap__ChoCloudflare` | `hoc-code/trien-khai/chay-server.ps1:71-74` |
| Web QLĐT: máy chủ dev Blazor, `dotnet run -c Release --no-build` khi đã có bản Release; chưa build Release thì `dotnet run` (tự build, chậm 2–3 phút) | `hoc-code/trien-khai/chay-server.ps1:75-81` |
| Lớp online: chỉ bật khi có `bi-mat*.json` và dll Release; LiveKit giả định chạy trên VPS qua đường hầm SSH (script không tự bật compose LiveKit) | `hoc-code/trien-khai/chay-server.ps1:82-90` |
| `-Cloudflare`: tắt mọi `cloudflared` rồi `tunnel run` với `config.yml` | `hoc-code/trien-khai/chay-server.ps1:92-102` |

Hệ quả vận hành: máy chủ Windows chạy **bản Release đã build sẵn** của API QLĐT, web học code và lớp online; script khởi động không build ba dự án này. Web QLĐT cũng chạy bản Release đã build (`--no-build`); chỉ khi chưa có bản Release mới tự build lúc bật (`hoc-code/trien-khai/chay-server.ps1:78-79`). Sau mỗi lần cập nhật code phải tự build Release cả bốn dự án (mục 12).

### 4.3 Máy chủ Linux / WSL2: `hoc-code/trien-khai/cai-dat-linux.sh` (Đã làm)

Chạy: `./hoc-code/trien-khai/cai-dat-linux.sh [--goi <gói>] [--qldt <thư mục>] [--funnel] [--cloudflare]` (`hoc-code/trien-khai/cai-dat-linux.sh:7`).

| Bước | Việc | Nguồn |
| --- | --- | --- |
| Điều kiện | Không chạy bằng root; cần systemd (WSL2: bật `systemd=true`); cảnh báo nếu không phải Ubuntu/Debian | `hoc-code/trien-khai/cai-dat-linux.sh:38-47` |
| 1–2 | apt: git, curl, python3, docker.io, postgresql; ufw (không WSL); cloudflared từ kho Cloudflare; .NET 10 qua `dotnet-install.sh` | `hoc-code/trien-khai/cai-dat-linux.sh:49-71` |
| 3 | `sudo docker build -t codedream-cham:1`, volume `codedream-cache` | `hoc-code/trien-khai/cai-dat-linux.sh:73-75` |
| 4 | Khôi phục gói: `ALTER USER … PASSWORD`, **`dropdb --if-exists` rồi tạo lại và nạp**; file khoá `install -m 600`. Không có gói: tạo `.env` từ mẫu (JWT, mật khẩu admin ngẫu nhiên; phải tự sửa `DB_PASSWORD`) | `hoc-code/trien-khai/cai-dat-linux.sh:77-124` |
| 5 | `dotnet build -c Release` web học code + API QLĐT | `hoc-code/trien-khai/cai-dat-linux.sh:126-128` |
| 6 | systemd `codedream-qldt`, `codedream-hoc-code` (`Restart=always`, `RestartSec=5`); khoá tích hợp ở `/etc/codedream/qldt.env` (0600, thư mục 0700); DeepCode thêm `codedream-qldt-deepcode`, `codedream-hoc-code-deepcode` | `hoc-code/trien-khai/cai-dat-linux.sh:130-222` |
| 6b | `--cloudflare`: `/etc/cloudflared/config.yml` chỉ có 3100 và 4100; dịch vụ `codedream-tunnel` | `hoc-code/trien-khai/cai-dat-linux.sh:224-267` |
| 7 | Tailscale (`curl … install.sh \| sh`), `--funnel` → Funnel 3100 | `hoc-code/trien-khai/cai-dat-linux.sh:269-284` |
| 8 | ufw: chặn mọi kết nối vào, cho OpenSSH, cổng 3100 chỉ trên `tailscale0` (WSL2: để Windows quản lý) | `hoc-code/trien-khai/cai-dat-linux.sh:286-295` |
| 9 | `systemctl is-active`, `curl /dang-nhap.html` | `hoc-code/trien-khai/cai-dat-linux.sh:297-300` |

Font cho PDF phiếu đánh giá: bước 1 cài `git curl ca-certificates python3 docker.io postgresql postgresql-client` (`hoc-code/trien-khai/cai-dat-linux.sh:51`), thêm `ufw` khi không phải WSL (`hoc-code/trien-khai/cai-dat-linux.sh:52`) và `cloudflared` khi có `--cloudflare` (`hoc-code/trien-khai/cai-dat-linux.sh:54-61`), **không** có gói font nào. Nếu không thư mục dò nào (mục 3) có bản thường của Arial / DejaVu Sans / Liberation Sans thì bộ dò font trả rỗng và lưu phiếu thành PDF bị lỗi (`qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:205-210`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:229`; mục 11). Cách xử lý (Đề xuất, chưa có trong script; tên gói font và thư mục gói đó cài vào ⚠️ Cần xác nhận theo từng bản phân phối, câu hỏi mở 22): cài tay font chứa `DejaVuSans.ttf` hoặc `LiberationSans-Regular.ttf` vào một trong các thư mục ở mục 3, hoặc đặt `PHIEU_FONT_DIR` (mục 5.4). ⚠️ Cần xác nhận: có đưa gói font vào script không và máy chủ Linux hiện đã có font chưa (câu hỏi mở 22).

Thiếu so với Windows (Đã làm = không có): script Linux **không** tạo dịch vụ cho web QLĐT, lớp học online, LiveKit; Cloudflare không có `online.`/`livekit.` (`hoc-code/trien-khai/cai-dat-linux.sh:130-267`). ⚠️ Cần xác nhận: có dùng Linux làm máy chủ không (câu hỏi mở 10).

### 4.4 LiveKit: tại chỗ hoặc trên VPS (Đã làm)

| Chế độ | Khi nào | Thành phần | Nguồn |
| --- | --- | --- | --- |
| Tại chỗ | `hoc-online/livekit/.env` không có `LIVEKIT_VPS` | compose project `hoc-online`: redis (không lưu đĩa, không mở cổng), livekit, egress (ghi hình vào `hoc-online/livekit/ghi-hinh` → `/out`, cần `SYS_ADMIN`, `shm_size 1gb`) | `scripts/codedream.py:301-312`, `hoc-online/livekit/compose.yaml:9-51` |
| VPS | Có `LIVEKIT_VPS` (vd. `ubuntu@<ip>`) và `LIVEKIT_VPS_KHOA_SSH` | Máy trung tâm chạy `duong-ham` (SSH `-L 7880`, `-L 6379`, `StrictHostKeyChecking=accept-new`) + egress; VPS chạy `hoc-online/livekit/vps/compose.yaml` (mạng host, redis và 7880 chỉ `127.0.0.1`, media 7881/7882 ra Internet, cần `LIVEKIT_NODE_IP`) | `hoc-online/livekit/compose.vps.yaml:1-59`, `hoc-online/livekit/vps/compose.yaml:1-22` |
| Bật | `scripts/codedream.py chay` / `online` tự `docker compose up -d`; máy chủ Windows phải tự bật `docker compose -p hoc-online-vps -f hoc-online\livekit\compose.vps.yaml up -d` | | `scripts/codedream.py:340`, `hoc-code/trien-khai/chay-server.ps1:83` |
| Phòng | `room.auto_create: false`: chỉ web lớp online tạo phòng | | `hoc-online/livekit/livekit.yaml:18-19` |

Khoá LiveKit: `LIVEKIT_API_KEY` (mặc định `hoc-online`), `LIVEKIT_API_SECRET` (48 ký tự hex) sinh mới nếu thiếu hoặc bí mật ngắn hơn 32 ký tự (`scripts/codedream.py:531-545`). Web lớp online **từ chối khởi động** ngoài môi trường Development nếu `LiveKit:ApiSecret` là `secret` hoặc ngắn hơn 32 ký tự (`hoc-online/src/CodeDream.HocOnline/Program.cs:111-123`).

### 4.5 Kiểm tra bắt buộc sau khi cài

| # | Kiểm tra | Kết quả mong đợi | Nguồn |
| --- | --- | --- | --- |
| 1 | `python3 scripts/codedream.py kiem-tra [--thuong-hieu deepcode]` | Thoát 0, không có mục ✗ | `scripts/codedream.py:1236-1237` |
| 2 | `docker image inspect codedream-cham:1` | Có image (script cài đã build) | `scripts/codedream.py:772-784` |
| 3 | `cd hoc-code; CAN_DOCKER=1 dotnet test --filter HopDocker` | Mọi test đạt; với `CAN_DOCKER=1` test báo lỗi nếu Docker/image chưa sẵn sàng | `hoc-code/trien-khai/cai-dat-windows.ps1:238-239`, `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:33-37` |
| 4 | Điền `api-keys*.json`: key AI, `Qldt.KhoaTichHop` (= `TICH_HOP_HOC_CODE_KEY`), `TuyenSinh.KhoaTichHop` nếu dùng web tuyển sinh | Khoá khớp (lệnh `kiem-tra` báo "khớp") | `scripts/codedream.py:1166-1180` |
| 5 | Mở `http://localhost:3100` (DeepCode 4100), đăng nhập tài khoản giáo viên thử; `GET /api/trang-thai` (cần đăng nhập) trả `cheDoThu: false` | Robo không ở chế độ thử | `hoc-code/src/CodeDream.HocCode/Program.cs:361-375`, `hoc-code/src/CodeDream.HocCode/Program.cs:174-178` |
| 6 | Từ một máy qua Tailscale: đăng nhập học sinh thử, nộp một bài C++ và một bài SQL | Chấm được | ⚠️ Cần xác nhận: chưa có kịch bản kiểm thử tự động cho bước này |
| 7 | Lớp online: mở `http://localhost:3300`; log không có cảnh báo "Chưa có khoá tích hợp QLĐT" | Có khoá | `hoc-online/src/CodeDream.HocOnline/Program.cs:125-127` |

---

## 5. Cấu hình và bí mật

### 5.1 File cấu hình không vào git (Đã làm)

| File | Khoá (chỉ tên) | Sinh bởi | Quyền file | Nguồn |
| --- | --- | --- | --- | --- |
| `.env` (gốc repo) | `PG_PORT`, `PG_PASSWORD` | `scripts/codedream.py` (`token_urlsafe(24)`); volume `codedream-pg` đã có thì giữ mật khẩu cũ | 0600 trên macOS/Linux; Windows không đặt quyền | `scripts/codedream.py:355-382`, `scripts/codedream.py:104-110` |
| `qldt/src/CodeDream.Api/.env` \| `.env.deepcode` | `APP_ENV, APP_PORT, CORS_ORIGINS, PUBLIC_API_URL, DB_HOST, DB_PORT, DB_USER, DB_PASSWORD, DB_NAME, DB_SSLMODE, JWT_SECRET, JWT_EXPIRE_HOURS, REFRESH_EXPIRE_DAYS, ADMIN_NAME, ADMIN_PHONE, ADMIN_EMAIL, ADMIN_PASSWORD, LUU_TRU_DIR, LUU_TRU_TOI_DA_MB, KHOA_BAO_VE_DIR, TICH_HOP_HOC_CODE_KEY, HOC_CODE_URL, HOC_CODE_PUBLIC_URL, NHAC_TU_DONG_TAT, HOC_ONLINE_URL, TICH_HOP_TUYEN_SINH_KEY` (mẫu `.env.example`, `.env.deepcode.example`) | Tạo từ mẫu khi chưa có: `JWT_SECRET` (`token_urlsafe(48)`), `ADMIN_PASSWORD` (`token_urlsafe(9)`), `TICH_HOP_HOC_CODE_KEY`, `DB_*`, `CORS_ORIGINS` | như trên | `scripts/codedream.py:392-417` |
| `hoc-code/src/CodeDream.HocCode/api-keys.json` \| `api-keys.deepcode.json` | `Gemini{ApiKey, ModelRe, ModelVua, ModelManh}`, `Claude{…}`, `Qldt{KhoaTichHop}`, `TuyenSinh{KhoaTichHop, ChoChamKhongCachLy}` | Script hoặc web tự tạo với ô trống. File không phải JSON hợp lệ thì web học code **không khởi động được** (đọc file lúc đăng ký dịch vụ, không bắt lỗi) | 0600 trên macOS/Linux khi do `scripts/codedream.py` tạo/ghi; web tự tạo thì không đặt quyền (theo umask) | `scripts/codedream.py:457-478`, `hoc-code/src/CodeDream.HocCode/Program.cs:25-26`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:25-36`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:83-87`, `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:127-130` |
| (không phải file) Key AI ngoài `api-keys*.json` | `AI:NhaCungCap:<tên>:ApiKeys` (appsettings; có `gemini`, `claude`, `groq`, `openrouter`, `openai`, `mock`); biến môi trường `<TÊN>_API_KEYS` (vd. `GEMINI_API_KEYS`, nhiều key cách bằng dấu phẩy). Web gộp key từ cả ba nguồn | Người vận hành đặt tay | — | `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:24-26`, `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:48-50`, `hoc-code/src/CodeDream.HocCode/appsettings.json:14-43` |
| `hoc-online/src/CodeDream.HocOnline/bi-mat.json` \| `bi-mat.DeepCode.json` | `Qldt.KhoaTichHop`, `LiveKit.ApiKey`, `LiveKit.ApiSecret` | Web chỉ tự tạo `bi-mat.json` (mẫu chỉ có ô `Qldt.KhoaTichHop`); `bi-mat.<môi trường>.json` chỉ được nạp nếu có, web không tạo. `bi-mat.DeepCode.json` do script tạo (`dong_bo_khoa_online`) hoặc tạo tay. Script điền chỗ trống, không ghi đè khoá riêng ≥ 32 ký tự | 0600 trên macOS/Linux khi do script ghi; web tự tạo thì không đặt quyền (theo umask) | `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:14-34`, `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:46`, `scripts/codedream.py:548-579`, `scripts/codedream.py:588-619`, `scripts/codedream.py:104-110` |
| `hoc-online/livekit/.env` | `LIVEKIT_API_KEY`, `LIVEKIT_API_SECRET`; tuỳ chọn `LIVEKIT_VPS`, `LIVEKIT_VPS_KHOA_SSH`, `LIVEKIT_NODE_IP`, `LIVEKIT_BIND` | `scripts/codedream.py` | như trên | `scripts/codedream.py:531-545`, `hoc-online/livekit/compose.yaml:4-8`, `hoc-online/livekit/compose.vps.yaml:7` |
| `/etc/codedream/qldt.env`, `qldt-deepcode.env` (Linux) | `TICH_HOP_HOC_CODE_KEY` | `cai-dat-linux.sh` | 0600, thư mục 0700 | `hoc-code/trien-khai/cai-dat-linux.sh:131-135`, `hoc-code/trien-khai/cai-dat-linux.sh:180-182` |
| `%USERPROFILE%\.cloudflared\` (Windows), `/etc/cloudflared/` (Linux) | `<TUNNEL_ID>.json`, `cert.pem`, `tunnel.env` (`TUNNEL_ID`, `TEN_MIEN`), `config.yml` | `<TUNNEL_ID>.json`, `cert.pem`, `tunnel.env`: từ gói chuyển máy (`hoc-code/trien-khai/dong-goi-tu-mac.sh:121-123`). `config.yml`: script cài trên máy mới sinh (`hoc-code/trien-khai/cai-dat-windows.ps1:208`, `hoc-code/trien-khai/cai-dat-linux.sh:236-245`) | Linux 0600/0700 | `hoc-code/trien-khai/cai-dat-windows.ps1:120-122`, `hoc-code/trien-khai/cai-dat-linux.sh:100-104`, `hoc-code/trien-khai/cai-dat-linux.sh:246` |
| Khoá Data Protection | QLĐT: `KHOA_BAO_VE_DIR` (mặc định `du-lieu/khoa-bao-ve`); lớp online: `du-lieu/khoa-cookie` | Ứng dụng tự tạo; trên Windows khoá QLĐT được bọc thêm bằng DPAPI theo máy (`protectToLocalMachine`) | — | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:77`, `qldt/src/CodeDream.Api/Program.cs:34-37`, `hoc-online/src/CodeDream.HocOnline/Program.cs:91-92` |
| Mật khẩu quản trị MySQL chấm bài | `du-lieu/mysql/mat-khau-quan-tri.txt` | Web học code tự sinh lần đầu | — | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:84`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:123-125` |

Các file trong repo ở bảng trên bị `.gitignore` loại khỏi git: `.env*` (`.gitignore:4-10`); `api-keys*.json` (`.gitignore:39-40`); `du-lieu/` web học code, gồm mật khẩu MySQL (`.gitignore:42-43`); `du-lieu/` QLĐT, gồm `KHOA_BAO_VE_DIR` mặc định (`.gitignore:49`); `du-lieu/` lớp online, gồm `khoa-cookie` (`.gitignore:60`); `bi-mat*.json`, `hoc-online/livekit/.env` (`.gitignore:62-66`). `/etc/codedream/`, `/etc/cloudflared/`, `%USERPROFILE%\.cloudflared\` nằm ngoài repo nên `.gitignore` không liên quan. `KHOA_BAO_VE_DIR`/`LUU_TRU_DIR` đặt ra ngoài `qldt/**/du-lieu/` thì không còn được `.gitignore` che.

### 5.2 Khoá tích hợp giữa các hệ thống

| Khoá | Bên giữ | Phải bằng | Nguồn |
| --- | --- | --- | --- |
| `TICH_HOP_HOC_CODE_KEY` (QLĐT) | `.env` / `.env.deepcode`; trên máy chủ Windows lấy từ `api-keys*.json`, Linux từ `/etc/codedream/qldt*.env` | `Qldt.KhoaTichHop` trong `api-keys*.json` (web học code) và trong `bi-mat*.json` (lớp online) | `scripts/codedream.py:481-524`, `scripts/codedream.py:588-619`, `hoc-code/trien-khai/chay-server.ps1:66` |
| `TICH_HOP_TUYEN_SINH_KEY` (QLĐT) | `.env` QLĐT; trống = tắt nhóm tích hợp tuyển sinh (trả 503) | Khoá ở web tuyển sinh (ngoài repo) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:16`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:57-59` |
| `TuyenSinh.KhoaTichHop` (web học code) | `api-keys*.json` | Khoá ở web tuyển sinh (ngoài repo); trống = tắt | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:25-30` |
| `TuyenSinh.ChoChamKhongCachLy` | `api-keys*.json` | Chỉ bật trên máy cá nhân: cho chấm bài test tuyển sinh khi chưa có hộp cách ly | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:32-36` |

Chi tiết API tích hợp: [07.4-API-tich-hop.md](07.4-API-tich-hop.md).

### 5.3 Thứ tự ưu tiên cấu hình

| Hệ thống | Thứ tự | Nguồn |
| --- | --- | --- |
| API QLĐT | Biến môi trường thật > **một** file `.env` duy nhất (không xếp chồng), chọn file đầu tiên tìm thấy theo thứ tự: `ENV_FILE` (thiếu file thì lỗi) → `.env` ở thư mục chạy → `.env` cạnh `CodeDream.Api.csproj`. Có `ENV_FILE` thì `.env` ở thư mục chạy không được đọc | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:61`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:103-130`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:141-143` |
| Lớp online | `appsettings*.json` < `bi-mat*.json` < biến môi trường / dòng lệnh | `hoc-online/src/CodeDream.HocOnline/CauHinh/BiMat.cs:5-9` |
| Web học code | `appsettings.json` + `appsettings.<môi trường>.json`; khoá trong file `ThuongHieu:FileApiKeys` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:3-10`, `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:27-29` |
| Web QLĐT | `wwwroot/appsettings.<môi trường>.json` (`ApiUrl`, `HocCodeUrl`), môi trường qua header `Blazor-Environment` của máy chủ dev | `scripts/codedream.py:924-927`, `qldt/src/CodeDream.Web/wwwroot/appsettings.json:2-3`, `qldt/src/CodeDream.Web/wwwroot/appsettings.DeepCode.json:2-3` |

### 5.4 Thay đổi cấu hình thường dùng

| Việc | Ở đâu | Cần khởi động lại | Nguồn |
| --- | --- | --- | --- |
| Đổi nhà cung cấp/model AI | `api-keys*.json` (hoặc `AI:NhaCungCap:<tên>:ApiKeys`, biến `<TÊN>_API_KEYS`: mục 5.1), `TroGiang:*`; giáo viên/quản trị đổi nhà cung cấp trên web (lưu `du-lieu/nha-cung-cap.json`) | Có (file key); không (đổi trên web) | `hoc-code/src/CodeDream.HocCode/Program.cs:25-35`, `hoc-code/src/CodeDream.HocCode/Program.cs:377-388` |
| Đổi hạn mức Robo | `TroGiang:SoCauMoiNgayMoiHocVien` (30), `SoCauMoiNgayMoiIp` (100), `SoLanPhanTichMoiBai` (2) | Có | `hoc-code/src/CodeDream.HocCode/appsettings.json:99`, `hoc-code/src/CodeDream.HocCode/appsettings.json:107-108` |
| Cho máy cùng Wi‑Fi vào | `TruyCap:ChoCungWifi` (appsettings: `true`) | Có | `hoc-code/src/CodeDream.HocCode/appsettings.json:11`, `hoc-code/src/CodeDream.HocCode/Program.cs:130` |
| Mở web học code qua Funnel / Cloudflare | `TruyCap:ChoFunnel`, `TruyCap:ChoCloudflare` (script đặt qua biến `TruyCap__…`) | Có | `hoc-code/src/CodeDream.HocCode/Program.cs:109-123`, `hoc-code/trien-khai/chay-server.ps1:72-73` |
| Giới hạn chạy code | `ChayCode:MbBoNhoToiDa` (1024), `GiayChayToiDa` (3), `GiayBienDichToiDa` (20), `ImageDocker` | Có | `hoc-code/src/CodeDream.HocCode/appsettings.json:52-58` |
| Máy chấm SQL | `Sql:BatTat`, `Cong` (3398), `ChuoiKetNoiQuanTri` (dùng MySQL có sẵn) | Có | `hoc-code/src/CodeDream.HocCode/appsettings.json:79-86`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:17-21` |
| Thêm/sửa bài | Kho gốc `Data/chuong/…` (cần khởi động lại); trang Soạn bài lưu `du-lieu/soan-bai`, có hiệu lực ngay | Tuỳ cách | `hoc-code/src/CodeDream.HocCode/Program.cs:37-44` |
| Lịch học, giám sát AI lớp online | `LichHoc:*`, `NhanDien:*` | Có | `hoc-online/src/CodeDream.HocOnline/appsettings.json:38-49`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:63-80` |
| Link lớp học online trong QLĐT | `HOC_ONLINE_URL` (máy chủ thật phải là https công khai) | Có | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:78` (đọc biến), `qldt/src/CodeDream.Api/.env.example:54-56` (yêu cầu https công khai: chỉ là chú thích, code không kiểm) |
| Thư mục font cho PDF phiếu đánh giá | Biến môi trường `PHIEU_FONT_DIR` của API QLĐT: thư mục chứa file `.ttf` đúng tên ở mục 3 (bản đậm/nghiêng phải nằm **cùng thư mục** với bản thường). Thư mục này được dò trước thư mục Fonts hệ thống, nhưng các bộ font được thử theo thứ tự Arial → DejaVu Sans → Liberation Sans, nên Arial ở thư mục Fonts hệ thống vẫn được chọn trước DejaVu trong `PHIEU_FONT_DIR`. Thư mục dò kế tiếp là thư mục do `Environment.GetFolderPath(Environment.SpecialFolder.Fonts)` trả về (Windows: thư mục Fonts hệ thống; Linux/macOS ⚠️ Cần xác nhận, câu hỏi mở 22). Biến đọc thẳng bằng `Environment.GetEnvironmentVariable`, **không có trong `qldt/src/CodeDream.Api/.env.example`**, không nằm trong `AppConfig`. Máy chủ Linux cài bằng script: dịch vụ systemd của API QLĐT nạp biến môi trường từ `EnvironmentFile=/etc/codedream/qldt.env`, nên có thể thêm dòng `PHIEU_FONT_DIR=...` vào file này rồi khởi động lại dịch vụ (Đề xuất; script không ghi biến này) | Có (kết quả dò font giữ suốt vòng đời tiến trình) | `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:187`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:198`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:214-227`, `qldt/docs/luu-file-danh-gia.md:27-28`, `hoc-code/trien-khai/cai-dat-linux.sh:145` |

---

## 6. Mạng và truy cập

### 6.1 Đường vào web học code (Đã làm)

| Đường vào | Điều kiện | Nguồn |
| --- | --- | --- |
| Chính máy chủ, máy trong mạng Tailscale, (máy cùng Wi‑Fi nếu `ChoCungWifi`) | `TruyCap:ChiTailscale=true`: máy khác nhận 403 "Web học code chỉ mở cho máy trong mạng Tailscale…" | `hoc-code/src/CodeDream.HocCode/Program.cs:128-142` |
| Tailscale Funnel | Chỉ khi `TruyCap:ChoFunnel=true`, không thì 403 "chưa mở cho Internet"; Funnel chỉ trỏ cổng 3100 | `hoc-code/src/CodeDream.HocCode/Program.cs:106-126`, `hoc-code/trien-khai/chay-server.ps1:59` |
| Cloudflare Tunnel | Chỉ khi `TruyCap:ChoCloudflare=true`; IP thật lấy từ `CF-Connecting-IP` | `hoc-code/src/CodeDream.HocCode/Program.cs:109-123` |
| Share máy Tailscale cho học sinh | Làm tay trên trang quản trị Tailscale | `hoc-code/trien-khai/cai-dat-windows.ps1:245` |

### 6.2 Cloudflare Tunnel: tên miền → cổng

| Tên miền | Windows (`cai-dat-windows.ps1`) | Linux (`cai-dat-linux.sh`) |
| --- | --- | --- |
| `<tên miền>`, `codedream.<tên miền>` | 3100 | 3100 |
| `deepcode.<tên miền>` | 4100 (nếu có dữ liệu DeepCode) | 4100 (nếu có) |
| `online.<tên miền>` | 3300 | không có |
| `qldt.<tên miền>` | 3000 (web QLĐT); đường dẫn `/api/` → 8080 (API QLĐT) | không có |
| `livekit.<tên miền>` | 7880 | không có |
| Nguồn | `hoc-code/trien-khai/cai-dat-windows.ps1:197-210` | `hoc-code/trien-khai/cai-dat-linux.sh:230-245` |

Web QLĐT CodeDream vào từ máy khác qua `https://qldt.hoccode.uk`: web nhận ra mình không mở bằng localhost nên gọi API trên cùng tên miền (`qldt/src/CodeDream.Web/Program.cs:14-22`). Web QLĐT DeepCode (4000) và lớp online DeepCode (4300) chưa có tên miền.

### 6.3 Tường lửa

| Máy | Luật | Mức độ | Nguồn |
| --- | --- | --- | --- |
| Windows | 3100, 4100: chỉ cho `100.64.0.0/10` (Tailscale), chặn phần còn lại; chặn 8080, 4080, 5432 từ ngoài | Đã làm | `hoc-code/trien-khai/cai-dat-windows.ps1:148-159` |
| Windows | Không có luật cho 3000, 4000, 3300, 4300, 7881, 7882 (lớp online nghe `0.0.0.0`) | Khoảng trống (không có trong code) | `hoc-code/trien-khai/cai-dat-windows.ps1:148-159`, `scripts/codedream.py:938-939` |
| Linux | ufw chặn mọi kết nối vào, cho OpenSSH, 3100 trên `tailscale0`; 4100 không mở | Đã làm | `hoc-code/trien-khai/cai-dat-linux.sh:286-295` |
| VPS LiveKit | Mở 7881/tcp, 7882/udp trong tường lửa VPS và security list; 7880, 6379 chỉ `127.0.0.1` | Đã làm (ghi chú cấu hình, làm tay trên VPS) | `hoc-online/livekit/vps/compose.yaml:3-5`, `hoc-online/livekit/vps/compose.yaml:11`, `hoc-online/livekit/vps/livekit.yaml:4-5` (7880 `bind_addresses: 127.0.0.1`) |
| Mọi máy | Luật tường lửa cho cổng lớp online, web QLĐT theo cùng nguyên tắc chỉ Tailscale/Cloudflare | Đề xuất | — |

---

## 7. Log

| Nguồn log | Vị trí | Ghi thế nào | Nguồn |
| --- | --- | --- | --- |
| `scripts/codedream.py chay` | `log/<thương hiệu>-<api\|web\|hoc\|online>.log` ở gốc repo | Nối thêm, mỗi lần bật có dòng mốc thời gian + lệnh; không xoay vòng | `scripts/codedream.py:1066`, `scripts/codedream.py:1079-1081` |
| `scripts/codedream.py api\|web\|hoc\|online` | Ra cửa sổ hiện tại | — | `scripts/codedream.py:987-998` |
| Máy chủ Windows (`chay-server.ps1`) | `hoc-code/trien-khai/log/` (`qldt*.log`, `hoc-code*.log`, `qldt-web*.log`, `hoc-online*.log`, `cloudflared.log`, mỗi loại một file `-loi.log`) | **Ghi đè** mỗi lần bật lại; không xoay vòng | `hoc-code/trien-khai/chay-server.ps1:49-52`, `hoc-code/trien-khai/chay-server.ps1:77-78`, `hoc-code/trien-khai/chay-server.ps1:99-100` |
| Máy chủ Linux (systemd) | journald (`journalctl -u codedream-qldt` …) | Theo cấu hình journald của máy | `hoc-code/trien-khai/cai-dat-linux.sh:136-170` |
| MySQL chấm bài | `du-lieu/mysql/mysql.log` | mysqld ghi | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:110` |
| LiveKit / egress | `docker compose -f hoc-online/livekit/compose.yaml logs livekit` | Docker | `scripts/codedream.py:349` |
| Mức log ứng dụng | `Default: Information`, `Microsoft.AspNetCore: Warning` | Ra console | `hoc-code/src/CodeDream.HocCode/appsettings.json:2-8`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:2-8` |

Tất cả log bị loại khỏi git (`.gitignore:23`, `.gitignore:33`, `.gitignore:45`).

Đề xuất (chưa có): xoay vòng log theo ngày/dung lượng, giữ có thời hạn, không ghi dữ liệu cá nhân học sinh vào log. ⚠️ Cần xác nhận: thời hạn giữ log và log có chứa dữ liệu cá nhân không (câu hỏi mở 11; cần pháp chế xác nhận theo NĐ 13/2023/NĐ-CP và Luật Bảo vệ dữ liệu cá nhân 2025).

---

## 8. Sao lưu và khôi phục

### 8.1 Dữ liệu cần sao lưu

| Dữ liệu | Vị trí | Chứa dữ liệu cá nhân học sinh | Nguồn |
| --- | --- | --- | --- |
| CSDL QLĐT | PostgreSQL `codedream_qldt`, `deepcode_qldt` (volume `codedream-pg` hoặc PostgreSQL cài máy) | Có | `scripts/codedream.py:80-87`, `compose.yaml:19` |
| Kho file QLĐT | `LUU_TRU_DIR` (mặc định `qldt/src/CodeDream.Api/du-lieu/luu-tru`) | Có (ảnh đánh giá cuối buổi, phiếu cuối khoá / học thử, ảnh / video lớp; đuôi nhận: ảnh, video, PDF) | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76`, `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:10-13`, `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:18` |
| Kho ngoài Google Drive (nếu Admin chọn chế độ Google Drive) | Thư mục Drive gốc do Admin cấu hình; hàng đợi bền trong CSDL (bảng `hang_doi_kho_ngoai`) + file tạm ở `LUU_TRU_DIR/hang-doi-drive`; dịch vụ nền gửi lên Drive, chu kỳ 30 giây | Có (cùng loại file như kho file QLĐT) | `qldt/src/CodeDream.Api/Program.cs:30`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:29-35`, `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:3-10`, `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:11-12` |
| Khoá Data Protection QLĐT | `KHOA_BAO_VE_DIR` (mặc định `du-lieu/khoa-bao-ve`); dùng để mã hoá khoá tài khoản dịch vụ Google Drive lưu trong CSDL, nên mất khoá thì không giải mã được khoá Drive và phải nhập lại. Windows: khoá bọc DPAPI theo máy | Không | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:77`, `qldt/src/CodeDream.Api/Program.cs:32-37` |
| Sao lưu link học cũ | `qldt/src/CodeDream.Api/du-lieu/sao-luu/` | ⚠️ Cần xác nhận | `qldt/src/CodeDream.Api/Services/LopHocService.cs:91` |
| Dữ liệu web học code | `hoc-code/src/CodeDream.HocCode/du-lieu/` (DeepCode `du-lieu-deepcode/`): `bai-nop`, `hoi-dap.json`, `phien`, `phieu-luu`, `danh-dau`, `thu-thach`, `de-thi`, `soan-bai`, `nha-cung-cap.json` | Có (bài nộp, câu hỏi gửi thầy cô) | `hoc-code/src/CodeDream.HocCode/Program.cs:34-77` |
| Dữ liệu lớp online | `hoc-online/src/CodeDream.HocOnline/du-lieu/` (DeepCode `du-lieu/DeepCode`): `nhan-dien`, `thiet-bi-lop`, `anh`, `chat`, `thu-muc-lop`, `che-do-thu.json`, `buoi`, `bang`, `khoa-cookie` | Có (ảnh kiểm tra, bằng chứng AI) | `hoc-online/src/CodeDream.HocOnline/Program.cs:20`, `hoc-online/src/CodeDream.HocOnline/Program.cs:36-92`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11` |
| File ghi hình lớp online | `hoc-online/livekit/ghi-hinh/<thương hiệu>/<lớp>/<thời điểm>.mp4` | Có (hình, tiếng) | `hoc-online/livekit/compose.yaml:50-51`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:30-34` |
| Bí mật | `.env` gốc, `.env*` QLĐT, `api-keys*.json`, `bi-mat*.json`, `hoc-online/livekit/.env`, khoá Cloudflare | Không (nhưng mở được toàn bộ hệ thống) | mục 5.1 |
| Không cần sao lưu | `du-lieu/mysql/` của web học code: thiếu thư mục `data` thì web tự khởi tạo lại MySQL và nạp CSDL mẫu từ `Data/sql/csdl/` | Không | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:35`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:95-101` |

Tự xoá đã có trong code (lớp online):

| Dữ liệu | Hạn | Khi nào chạy | Nguồn |
| --- | --- | --- | --- |
| Bằng chứng và file cảnh báo giám sát AI | Cũ hơn `NhanDien:GiuBangChungNgay` (mặc định 7 ngày); giữ mỗi lớp ≤ `BangChungToiDaMb` | Dịch vụ nền `DonDepNhanDien`: lúc khởi động rồi mỗi giờ | `hoc-online/src/CodeDream.HocOnline/Program.cs:44`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:735`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:744-765`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295-298`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:88` |
| Tin chat "nguoi-day" của Trợ lý AI (họ tên học sinh + lý do) | Cùng hạn `GiuBangChungNgay` | Cùng dịch vụ, mỗi giờ | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:736-739`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:747`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:247` |
| File chat của ngày trước (lớp không kết thúc đúng cách) | Ngày cũ | Cùng dịch vụ, mỗi giờ | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:748-749`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:199` |
| File buổi | Sửa lần cuối quá 30 ngày | Chỉ lúc khởi động | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:93`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:119` |

### 8.2 Đã làm

| Cơ chế | Phạm vi | Nguồn |
| --- | --- | --- |
| Gói chuyển máy `dong-goi-tu-mac.sh` (thủ công, macOS) | `api-keys*.json`, `du-lieu*/` web học code, `.env*` QLĐT, `pg_dump --no-owner --no-privileges` từng CSDL, khoá Cloudflare | `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-126` |
| Đổi tên file cấu hình cũ trước khi khôi phục gói | `*.truoc-goi-<YYYYmmdd-HHMMSS>` | `scripts/codedream.py:646-650` |
| Sao lưu link học cũ khi gán link học online | `du-lieu/sao-luu/link-hoc-*.json` | `qldt/src/CodeDream.Api/Services/LopHocService.cs:53`, `qldt/src/CodeDream.Api/Services/LopHocService.cs:91` |

**Không có sao lưu định kỳ tự động nào trong code**: `pg_dump` chỉ xuất hiện trong `dong-goi-tu-mac.sh` (`hoc-code/trien-khai/dong-goi-tu-mac.sh:76-92`). Kho ngoài Google Drive (bảng 8.1) là nơi **lưu file** ra ngoài máy khi Admin bật (`qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:10-12`), không được mô tả là cơ chế sao lưu. ⚠️ Cần xác nhận: có coi bản trên Google Drive là bản sao lưu của kho file QLĐT không, và có cách khôi phục từ Drive về `LUU_TRU_DIR` không (câu hỏi mở 20).

### 8.3 Đề xuất (chưa có, cần duyệt)

| Mục | Giá trị đề xuất (từ bản 1.0, chưa duyệt) |
| --- | --- |
| Đối tượng | Toàn bộ bảng 8.1 trừ dòng "Không cần sao lưu" |
| Tần suất | Hằng ngày lúc 23:00 + trước mỗi lần phát hành |
| Lưu ở | Ổ thứ hai **và** một nơi ngoài máy (ổ cứng mang về / dịch vụ lưu trữ có mã hoá) |
| Giữ | 14 bản hằng ngày + 6 bản hằng tháng; ⚠️ Cần xác nhận theo thời hạn lưu dữ liệu học sinh (câu hỏi mở 4) |
| RPO / RTO mục tiêu | 24 giờ / 4 giờ; ⚠️ Cần xác nhận (câu hỏi mở 3) |
| Mã hoá | Bắt buộc: bản sao lưu chứa dữ liệu học sinh, video lớp và khoá bí mật (vd. 7-Zip AES-256 hoặc `age`) |
| Công cụ | Windows Task Scheduler / systemd timer / `launchd` chạy script: `pg_dump` từng CSDL + nén thư mục dữ liệu có ngày giờ |
| Kiểm tra | Khôi phục thử vào máy/STAGING mỗi tháng |

Rủi ro liên quan được ghi ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

### 8.4 Khôi phục

| Tình huống | Cách (Đã làm = có script) | Nguồn |
| --- | --- | --- |
| Từ gói chuyển máy, máy làm việc | `run.sh --goi <gói>` (+ `--thuong-hieu deepcode`): CSDL chỉ nạp khi chưa có bảng nào | `scripts/codedream.py:700-741` |
| Từ gói chuyển máy, máy chủ | `cai-dat-windows.ps1 -Goi` / `cai-dat-linux.sh --goi`: **xoá CSDL rồi nạp lại** | `hoc-code/trien-khai/cai-dat-windows.ps1:105-110`, `hoc-code/trien-khai/cai-dat-linux.sh:87-91` |
| Từ bản sao lưu định kỳ | Đề xuất: dừng dịch vụ → `psql` nạp `.sql` vào CSDL trống → giải nén thư mục dữ liệu về đúng chỗ → khởi động → kiểm tra tiến độ một học sinh, một câu hỏi thầy cô, một buổi học online | — |

---

## 9. Chuyển máy (`--goi`)

### 9.1 Trên máy cũ (Đã làm)

`./hoc-code/trien-khai/dong-goi-tu-mac.sh ["file kết quả .tar.gz"] [--cu <thư mục repo cũ>]` (`hoc-code/trien-khai/dong-goi-tu-mac.sh:9-12`).

| Hành vi | Nguồn |
| --- | --- |
| Bắt buộc có `api-keys.json` và `.env` của CodeDream; DeepCode có thì gói thêm | `hoc-code/trien-khai/dong-goi-tu-mac.sh:42-50`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:103-111` |
| `pg_dump` qua `docker compose exec postgres` khi `.env` trỏ PostgreSQL compose, ngược lại `pg_dump` trên máy (truyền `PGPASSWORD`) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-92` |
| Gói Cloudflare Tunnel nếu có `~/.cloudflared/config.yml`; nhắc tắt tunnel ở máy cũ trước | `hoc-code/trien-khai/dong-goi-tu-mac.sh:113-126` |
| Nén với `umask 077`, mặc định `~/Desktop/codedream-chuyen-may-<ngày-giờ>.tar.gz`; **không mã hoá**; dặn chép bằng USB/AirDrop/scp, không gửi chat/email | `hoc-code/trien-khai/dong-goi-tu-mac.sh:15`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:31`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:128` |

**Không nằm trong gói**: kho file QLĐT (`LUU_TRU_DIR`), `KHOA_BAO_VE_DIR`, dữ liệu lớp online (`du-lieu/`, `bi-mat*.json`), file ghi hình, `hoc-online/livekit/.env`, khoá SSH tới VPS (so `hoc-code/trien-khai/dong-goi-tu-mac.sh:94-126` với mục 8.1). Phải chép tay.

Riêng `KHOA_BAO_VE_DIR`: trên Windows, API QLĐT bọc khoá Data Protection bằng DPAPI theo máy (`qldt/src/CodeDream.Api/Program.cs:37`), nên thư mục khoá chép từ một máy chủ Windows sang máy khác sẽ không giải mã được; khi đó khoá tài khoản dịch vụ Google Drive lưu trong CSDL cũng không đọc được và phải nhập lại (`qldt/src/CodeDream.Api/Program.cs:32-36`). ⚠️ Cần xác nhận: quy trình chuyển máy có bước nhập lại khoá Google Drive chưa (câu hỏi mở 21).

### 9.2 Trên máy mới (Đã làm)

| Công cụ | Giải nén | Cấu hình đã có | CSDL | Nguồn |
| --- | --- | --- | --- | --- |
| `scripts/codedream.py --goi` | Thư mục tạm; từ chối mục vượt thư mục, symlink, hardlink, thiết bị; bắt buộc có `goi/` | Đổi tên `*.truoc-goi-…` rồi thay; `DB_*`, `CORS_ORIGINS` đổi theo máy mới | Chỉ nạp khi CSDL chưa có bảng; `ON_ERROR_STOP=0`, bỏ qua lỗi `transaction_timeout`; tên CSDL/user phải khớp `[A-Za-z0-9_]+` | `scripts/codedream.py:624-687`, `scripts/codedream.py:700-741` |
| `cai-dat-windows.ps1 -Goi` | `tar -xzf` | Ghi đè (`Copy-Item -Force`, xoá `du-lieu` cũ) | `DROP DATABASE IF EXISTS` rồi nạp | `hoc-code/trien-khai/cai-dat-windows.ps1:56-63`, `hoc-code/trien-khai/cai-dat-windows.ps1:113-130` |
| `cai-dat-linux.sh --goi` | `tar -xzf` | Ghi đè (`install -m 600`, `rm -rf du-lieu`) | `dropdb --if-exists` rồi nạp | `hoc-code/trien-khai/cai-dat-linux.sh:93-111` |

Gói có thương hiệu khác: `codedream.py` chỉ nhắc chạy thêm lệnh với `--thuong-hieu` (`scripts/codedream.py:684-686`); hai script máy chủ khôi phục cả DeepCode trong một lần (`hoc-code/trien-khai/cai-dat-windows.ps1:123-129`, `hoc-code/trien-khai/cai-dat-linux.sh:105-111`).

Đề xuất: xoá gói chuyển máy an toàn sau khi khôi phục xong; nếu phải giữ, mã hoá. ⚠️ Cần xác nhận quy định giữ/xoá gói (câu hỏi mở 5).

---

## 10. Giám sát

### 10.1 Có sẵn trong code (Đã làm)

| Chỉ số | Xem ở | Ngưỡng cần xử lý (đề xuất) | Nguồn |
| --- | --- | --- | --- |
| Tình trạng tổng quát một thương hiệu | `python3 scripts/codedream.py kiem-tra [--thuong-hieu deepcode]` (phần mềm, khoá, PostgreSQL, image, LiveKit, mô hình AI, cổng) | Thoát 1 hoặc có mục ✗ | `scripts/codedream.py:1134-1237` |
| Server con dừng (khi chạy bằng `chay`) | Script in 25 dòng cuối log rồi tắt tất cả | Bất kỳ | `scripts/codedream.py:1112-1118`, `scripts/codedream.py:1001-1007` |
| Dịch vụ tự khởi động lại (Linux) | `systemctl is-active …`; `Restart=always`, `RestartSec=5` | Không `active` | `hoc-code/trien-khai/cai-dat-linux.sh:147-148`, `hoc-code/trien-khai/cai-dat-linux.sh:299` |
| Web học code còn chạy | `http://localhost:3100/dang-nhap.html` (không cần đăng nhập) | Không mở được | `hoc-code/src/CodeDream.HocCode/Program.cs:160` |
| API QLĐT còn chạy | `GET /health` → `{status:"ok"}` | Không trả 200 | `qldt/src/CodeDream.Api/Endpoints/Routes.cs:10` |
| Chế độ AI | `GET /api/trang-thai` (cần đăng nhập) → `cheDoThu` | `cheDoThu: true` trên PROD | `hoc-code/src/CodeDream.HocCode/Program.cs:361-375` |
| Token đã dùng | `GET /api/thong-ke` (cần đăng nhập) | Vượt ngân sách tháng — ⚠️ Cần xác nhận ngân sách (câu hỏi mở 14) | `hoc-code/src/CodeDream.HocCode/Program.cs:390` |
| Lỗi model AI | Log cảnh báo "Lỗi gọi model" (học sinh nhận 503 "Robo đang bận") | Liên tục > 10 phút | `hoc-code/src/CodeDream.HocCode/Program.cs:282-286` |
| Máy chấm SQL | Log "Máy chấm SQL sẵn sàng." / "Không bật được MySQL"; `GET /api/sql/csdl/{ten}` trả 503 khi chưa sẵn sàng; `GET /api/ngon-ngu` báo trạng thái từng ngôn ngữ | 503 | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:62-63`, `hoc-code/src/CodeDream.HocCode/Program.cs:392-400`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:55` |
| Hộp cách ly Docker | Không có vòng kiểm định kỳ: web chỉ kiểm (`docker image inspect`, rồi `docker info` nếu thiếu image) khi có yêu cầu đọc trạng thái (chạy, nộp bài, `GET /api/ngon-ngu`), kết quả giữ tối thiểu 60 giây (sẵn sàng) / 20 giây (chưa). Xem qua `GET /api/ngon-ngu` | Lỗi | `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:31-44`, `hoc-code/src/CodeDream.HocCode/Program.cs:392` |
| Thông báo sang QLĐT | Log "Không gửi được thông báo QLĐT" | Lặp lại | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:74` |
| Lớp online thiếu khoá | Log cảnh báo "Chưa có khoá tích hợp QLĐT"; log nghiêm trọng khoá LiveKit thử (tiến trình thoát) | Có dòng này | `hoc-online/src/CodeDream.HocOnline/Program.cs:111-127` |
| LiveKit + ghi hình | `docker compose … ps` (lệnh `kiem-tra` đã gồm) | Không chạy | `scripts/codedream.py:1214-1221` |

### 10.2 Đề xuất (chưa có)

| Việc | Ghi chú |
| --- | --- |
| Theo dõi dung lượng đĩa (log, `du-lieu/`, file ghi hình, PostgreSQL) | Ngưỡng bản cũ: < 10 GB trống; ⚠️ Cần xác nhận (câu hỏi mở 16) |
| Kiểm tra tự động định kỳ `GET /health`, `/dang-nhap.html`, cổng lớp online, kèm thông báo cho người vận hành | Hiện không có gì gửi cảnh báo chủ động; ⚠️ Cần xác nhận ai nhận cảnh báo (câu hỏi mở 15) |
| Endpoint sức khoẻ cho web học code và lớp online | Hiện chỉ API QLĐT có `/health` |
| Theo dõi kết quả sao lưu | Phụ thuộc mục 8.3 |

---

## 11. Xử lý sự cố thường gặp

| Triệu chứng | Nguyên nhân thường gặp | Xử lý | Nguồn |
| --- | --- | --- | --- |
| Học sinh ở xa nhận "chỉ mở cho máy trong mạng Tailscale" | Chưa nhận share máy / Tailscale tắt | Kiểm tra Tailscale ở máy em, share lại máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:134-139` |
| Học sinh nhận "chưa mở cho Internet" | Vào qua Funnel/Cloudflare nhưng `TruyCap:ChoFunnel`/`ChoCloudflare` = false | Chạy lại `chay-server.ps1` với `-Funnel`/`-Cloudflare` (Funnel chỉ cho CodeDream) | `hoc-code/src/CodeDream.HocCode/Program.cs:117-122`, `hoc-code/trien-khai/chay-server.ps1:59` |
| Không đăng nhập được, lỗi kết nối QLĐT | API QLĐT không chạy | Bật API; xem log `qldt*.log` / `log/<thương hiệu>-api.log` | `hoc-code/trien-khai/chay-server.ps1:68`, `scripts/codedream.py:1079` |
| API QLĐT dừng ngay khi khởi động | Sai `DB_PASSWORD` (khác `PG_PASSWORD` compose), PostgreSQL chưa chạy, cổng bị giữ | Sửa `.env`; `kiem-tra` | `scripts/codedream.py:1094-1095`, `scripts/codedream.py:451-453` |
| Volume `codedream-pg` có mật khẩu cũ | `PG_PASSWORD` chỉ có tác dụng lúc tạo volume lần đầu | Điền mật khẩu cũ vào `PG_PASSWORD` và `DB_PASSWORD`, hoặc xoá volume (mất dữ liệu) | `scripts/codedream.py:378-381` |
| Lời gọi tích hợp web học code → QLĐT bị từ chối (QLĐT trả 401 "Sai khoá tích hợp"); với "Hỏi thầy cô" câu hỏi vẫn được lưu, học sinh không thấy lỗi, chỉ có log cảnh báo "Không gửi được thông báo QLĐT" và giáo viên không nhận chuông | `Qldt.KhoaTichHop` ≠ `TICH_HOP_HOC_CODE_KEY` | Đặt cùng giá trị (`kiem-tra` báo lệch), khởi động lại cả hai | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:51-58`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:64-75`, `scripts/codedream.py:1170-1176` |
| Học sinh ở máy khác bấm chạy/nộp bài nhận 403 "Chỉ chạy code được / Chỉ chấm bài được khi mở web trên chính máy chủ (máy chủ chưa bật hộp cách ly)." | Docker chưa chạy / chưa build image | Bật Docker, build image (web tự kiểm lại sau ≤ 20 giây, mục 10.1) | `hoc-code/src/CodeDream.HocCode/Program.cs:424-425`, `hoc-code/src/CodeDream.HocCode/Program.cs:468-469`, `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:38` |
| Web tuyển sinh gọi chấm bài test nhận 503 "Máy chấm chưa bật hộp cách ly Docker." | Như trên, và `TuyenSinh.ChoChamKhongCachLy = false` | Bật Docker, build image | `hoc-code/src/CodeDream.HocCode/Program.cs:500-501`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:89` |
| Bài SQL báo 503 | `mysqld` không có trên máy hoặc không lên | Xem `du-lieu/mysql/mysql.log`; kiểm tra cổng 3398; cài MySQL | `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:94-120` |
| Lưu phiếu đánh giá thành PDF thất bại: `POST /api/v1/lop-hoc/{id}/phieu-danh-gia/{hvId}/luu-file?loai=` trả 500 "Lỗi máy chủ" (phiếu đã lưu, chỉ thiếu file PDF trong thư mục lớp); log API có "Lỗi xử lý …/luu-file" | Không thư mục dò nào (`PHIEU_FONT_DIR` nếu đặt, thư mục Fonts của .NET, các thư mục `/usr/share/fonts/...`) có bản thường của Arial / DejaVu Sans / Liberation Sans. `PHIEU_FONT_DIR` trỏ sai chỉ gây lỗi khi các thư mục dò còn lại cũng không có font (thư mục không tồn tại bị bỏ qua và dò tiếp). Code có thông báo "Máy chủ không có font Arial / DejaVu Sans để tạo PDF (đặt PHIEU_FONT_DIR)" (⚠️ Cần xác nhận: khi không tìm thấy font nào, log ghi thông báo này hay lỗi riêng của PDFsharp; câu hỏi mở 23) | Cài font (mục 3) hoặc đặt `PHIEU_FONT_DIR`, rồi **khởi động lại API QLĐT** (kết quả dò font giữ trong bộ nhớ) | `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:198`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:205-210`, `qldt/src/CodeDream.Api/Services/PhieuDanhGiaPdf.cs:214-229`, `qldt/src/CodeDream.Api/Infrastructure/Api.cs:45-48`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:89-91` |
| Robo "đang bận" liên tục | Hết hạn mức / key sai / nhà cung cấp lỗi | Xem log "Lỗi gọi model"; kiểm key; đổi nhà cung cấp | `hoc-code/src/CodeDream.HocCode/Program.cs:282-286` |
| Robo ở chế độ thử | Không có key cho nhà cung cấp (cả `api-keys*.json`, `AI:NhaCungCap:<tên>:ApiKeys`, biến `<TÊN>_API_KEYS`) | Điền key, khởi động lại web học code | `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:26-30`, `scripts/codedream.py:521-523` |
| Web học code dừng ngay lúc khởi động | `api-keys*.json` không phải JSON hợp lệ (web đọc file lúc đăng ký dịch vụ, không bắt lỗi) | Xem log lỗi, sửa file, khởi động lại; lệnh `cai` cũng báo "không phải JSON hợp lệ" | `hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs:87`, `hoc-code/src/CodeDream.HocCode/Program.cs:26`, `scripts/codedream.py:486-488` |
| Thông báo không tới chuông QLĐT | Lỗi gọi QLĐT (chỉ ghi log) | Xem log cảnh báo | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:74` |
| Lớp online không bật trên máy chủ Windows | Thiếu `bi-mat*.json` hoặc chưa build Release lớp online | Tạo file, `dotnet build -c Release` dự án lớp online | `hoc-code/trien-khai/chay-server.ps1:89-92` |
| Lớp online thoát ngay | Khoá LiveKit thử ngoài Development | Đặt `LiveKit:ApiKey/ApiSecret` trùng `hoc-online/livekit/.env` | `hoc-online/src/CodeDream.HocOnline/Program.cs:112-121` |
| Không vào được phòng / không ghi hình | LiveKit hoặc đường hầm VPS không chạy; cổng 7880/7881/7882 bị giữ | `docker compose … logs`; chế độ VPS: kiểm `LIVEKIT_VPS`, khoá SSH | `scripts/codedream.py:340-349`, `hoc-online/livekit/compose.vps.yaml:19-42` |
| Máy học sinh báo "Máy chủ thiếu mô hình AI" | Chưa tải `wwwroot/lib` | Cài Node ≥ 18, chạy lại `cai` | `scripts/codedream.py:984-986` |
| `chay` báo cổng đang bị giữ | Server cùng thương hiệu đang chạy sẵn | Tắt tiến trình cũ | `scripts/codedream.py:1063-1065` |
| Đổi thương hiệu trên máy chủ Windows làm thương hiệu kia tắt | Thiết kế của `chay-server.ps1` | Chạy lại với `-ThuongHieu` mong muốn | `hoc-code/trien-khai/chay-server.ps1:42-46` |

---

## 12. Quy trình phát hành và checklist

### 12.1 Quy trình (bước có script = Đã làm; còn lại = Đề xuất)

| # | Bước | Mức độ | Nguồn |
| --- | --- | --- | --- |
| 1 | Trên máy lập trình: test đạt theo [Kế hoạch kiểm thử](08-ke-hoach-kiem-thu.md), ghi `hoc-code/CHANGELOG.md`, gắn tag theo [Quy trình phát triển](11-quy-trinh-phat-trien.md) | Đề xuất (repo chưa có tag, chỉ web học code có CHANGELOG) | `hoc-code/CHANGELOG.md:3` |
| 2 | Báo thầy cô giờ cập nhật (ngoài giờ học), dự kiến gián đoạn ≤ 5 phút | Đề xuất | — |
| 3 | Trên máy chủ: sao lưu toàn bộ mục 8.1 | Đề xuất (chưa có script) | — |
| 4 | `git fetch`, `git checkout <tag hoặc commit>` | Đề xuất | — |
| 5 | Nếu đổi Dockerfile: build image với **tag mới** (vd. `codedream-cham:2`), đổi `ChayCode:ImageDocker`; giữ image cũ để quay lui | Đề xuất (tên image đọc từ cấu hình) | `hoc-code/src/CodeDream.HocCode/appsettings.json:55`, `scripts/codedream.py:294-298` |
| 6 | Build **Release**: `dotnet build -c Release` cho `hoc-code/src/CodeDream.HocCode`, `qldt/src/CodeDream.Api`, `hoc-online/src/CodeDream.HocOnline`, `qldt/src/CodeDream.Web` (máy chủ chạy bản trong `bin\Release\net10.0`) | Bắt buộc theo cách chạy hiện có | `hoc-code/trien-khai/chay-server.ps1:68`, `hoc-code/trien-khai/chay-server.ps1:74`, `hoc-code/trien-khai/chay-server.ps1:78`, `hoc-code/trien-khai/chay-server.ps1:88`, `hoc-code/trien-khai/cai-dat-linux.sh:146` |
| 7 | Nếu đổi lược đồ CSDL QLĐT: API tự tạo CSDL nếu chưa có và migrate khi khởi động (script chờ API tối đa 300 giây) | Đã làm | `qldt/src/CodeDream.Api/Program.cs:11`, `qldt/src/CodeDream.Api/Program.cs:44`, `scripts/codedream.py:1088-1089` |
| 8 | Khởi động lại: Windows `chay-server.ps1 -ThuongHieu <…> [-Cloudflare] [-Funnel]`; Linux `systemctl restart codedream-*` | Đã làm | `hoc-code/trien-khai/chay-server.ps1:13`, `hoc-code/trien-khai/cai-dat-linux.sh:173` |
| 9 | Kiểm tra nhanh (mục 12.2) | Đề xuất | — |
| 10 | Lỗi → **quay lui**: checkout bản cũ, build Release, khôi phục dữ liệu nếu định dạng bị đổi, khởi động lại | Đề xuất | — |

### 12.2 Checklist phát hành

| # | Mục | Đạt |
| --- | --- | --- |
| 1 | Bản sao lưu CSDL + thư mục dữ liệu + bí mật trước khi cập nhật, đã kiểm mở được | ☐ |
| 2 | `dotnet test` cả 3 dự án đạt (kết quả ghi trong [08-ke-hoach-kiem-thu.md](08-ke-hoach-kiem-thu.md)) | ☐ |
| 3 | Đã build Release cả 4 dự án chạy nền trên máy chủ (API QLĐT, web QLĐT, web học code, lớp online) | ☐ |
| 4 | `python3 scripts/codedream.py kiem-tra --thuong-hieu <…>` không có ✗ (khoá tích hợp khớp ba bên) | ☐ |
| 5 | `GET /health` của API QLĐT trả `ok` | ☐ |
| 6 | Đăng nhập web học code, mở một bài, nộp C++ và SQL, hỏi Robo một câu, mở `/thay-co/` | ☐ |
| 7 | `GET /api/trang-thai`: `cheDoThu: false` | ☐ |
| 8 | Web QLĐT đăng nhập được; "Hỏi thầy cô" tới được chuông QLĐT | ☐ |
| 9 | Lớp online: vào một lớp thử, LiveKit nối được, ghi hình tạo được file | ☐ |
| 10 | Truy cập ngoài: qua Tailscale / Cloudflare / Funnel (đường nào đang dùng) | ☐ |
| 11 | `CAN_DOCKER=1 dotnet test --filter HopDocker` đạt nếu đổi Dockerfile hoặc phần chạy code | ☐ |
| 12 | Ghi lại phiên bản đã phát hành và người thực hiện | ☐ |
| 13 | QLĐT: lưu thử một phiếu đánh giá thành PDF (kiểm font tiếng Việt trên máy chủ, mục 3) | ☐ |

---

## Vấn đề mở

Chỗ code và README/tài liệu cũ (hoặc giữa các script) nói khác nhau. Không tự chọn bên đúng.

| # | Tài liệu / nguồn A nói | Code / nguồn B làm | Nguồn A | Nguồn B |
| --- | --- | --- | --- | --- |
| 1 | "Hai thương hiệu chạy song song trên cùng một máy được (khác cổng)" | Máy chủ Windows: `chay-server.ps1` dừng mọi cổng của cả hai thương hiệu, chỉ bật một | `README.md:18` | `hoc-code/trien-khai/chay-server.ps1:42-46` |
| 2 | Tác vụ Windows "bật cả DeepCode (4100/4080)"; README web học code: tác vụ bật QLĐT 8080/4080, web 3100/4100 | Tác vụ gọi `chay-server.ps1` không có `-ThuongHieu` → bật một thương hiệu theo `thuong-hieu.txt`; cùng README lại nói "mỗi lúc chỉ chạy một thương hiệu" | `hoc-code/trien-khai/cai-dat-windows.ps1:16-17`, `hoc-code/README.md:252` | `hoc-code/trien-khai/cai-dat-windows.ps1:163`, `hoc-code/trien-khai/chay-server.ps1:25-29`, `hoc-code/README.md:276` |
| 3 | `run.sh` bật "API → web QLĐT → web học code", log `<api\|web\|hoc>`, "Ctrl+C để tắt cả ba" | Bật thêm lớp học online khi có Docker, log thêm `online` | `README.md:48-50` | `scripts/codedream.py:1052-1059` |
| 4 | Khôi phục gói: "CSDL chỉ được nạp khi còn trống; đã có bảng thì bỏ qua" | Đúng với `codedream.py`; hai script máy chủ xoá CSDL rồi nạp lại (ghi đè) | `README.md:101` | `scripts/codedream.py:700-716`, `hoc-code/trien-khai/cai-dat-windows.ps1:105`, `hoc-code/trien-khai/cai-dat-linux.sh:87` |
| 5 | `.claude/launch.json` có `qldt-api`, `qldt-web`, `hoc-code` và bản `*-deepcode` | Có 10 cấu hình, thêm `hoc-code-cloudflare`, `hoc-code-thu`, `hoc-online`, `hoc-online-deepcode` | `README.md:71` | `.claude/launch.json:32`, `.claude/launch.json:76`, `.claude/launch.json:96`, `.claude/launch.json:110` |
| 6 | README lớp online và cấu hình VPS: Cloudflare Tunnel, egress chạy trên "máy Mac" của trung tâm | Script máy chủ đang có cho lớp online là Windows (`chay-server.ps1`, ingress `online.`/`livekit.` trong `cai-dat-windows.ps1`); script Linux không có hai tên miền này | `hoc-online/README.md:153-158`, `hoc-online/livekit/vps/compose.yaml:4-5` | `hoc-code/trien-khai/chay-server.ps1:82-90`, `hoc-code/trien-khai/cai-dat-windows.ps1:204-206`, `hoc-code/trien-khai/cai-dat-linux.sh:236-245` |
| 7 | Bản 1.0 tài liệu này: giám sát máy chấm SQL bằng `GET /api/sql/csdl` → `sanSang` | Route thật là `GET /api/sql/csdl/{ten}`, trả 503 khi chưa sẵn sàng; trạng thái sẵn sàng nằm trong `GET /api/ngon-ngu` | `git show HEAD:hoc-code/docs/09-trien-khai-van-hanh.md` (mục 6) | `hoc-code/src/CodeDream.HocCode/Program.cs:392-400`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:55` |
| 8 | Bản 1.0: QLĐT API "chỉ nội bộ máy" | API nghe `0.0.0.0`; chỉ có luật tường lửa Windows (8080, 4080) và ufw mặc định chặn trên Linux giữ nó trong máy | `git show HEAD:hoc-code/docs/09-trien-khai-van-hanh.md` (mục 2) | `qldt/src/CodeDream.Api/Program.cs:14`, `hoc-code/trien-khai/cai-dat-windows.ps1:154`, `hoc-code/trien-khai/cai-dat-linux.sh:290` |
| 9 | Đầu `dong-goi-tu-mac.sh`: gói để "chuyển sang máy chủ mới" gồm mọi thứ không có trong git | Gói không có dữ liệu lớp online, file ghi hình, kho file QLĐT, khoá LiveKit; README gốc chỉ nhắc kho file QLĐT | `hoc-code/trien-khai/dong-goi-tu-mac.sh:2-8`, `README.md:81` | `hoc-code/trien-khai/dong-goi-tu-mac.sh:94-126` |
| 10 | `.gitignore` gốc: "hai file đó vẫn còn, quy tắc giống nhau" | Chỉ `hoc-code/.gitignore` bỏ qua `trien-khai/thuong-hieu.txt`; gốc không có dòng này | `.gitignore:1` | `hoc-code/.gitignore:36` |
| 11 | `appsettings.json`: `TruyCap:ChoCungWifi = true` | Giá trị mặc định trong code khi thiếu khoá là `false` | `hoc-code/src/CodeDream.HocCode/appsettings.json:11` | `hoc-code/src/CodeDream.HocCode/Program.cs:130` |
| 12 | `kiem-tra` / `cai`: "chưa có API key AI (Robo chạy chế độ thử)" khi ô `ApiKey` của Gemini và Claude trong `api-keys*.json` trống | Web học code gộp key từ `api-keys*.json`, `AI:NhaCungCap:<tên>:ApiKeys` và biến `<TÊN>_API_KEYS`, có thêm `groq`, `openrouter`, `openai`; script có thể báo nhầm chế độ thử | `scripts/codedream.py:527-528`, `scripts/codedream.py:1169` | `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:26`, `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:48-50`, `hoc-code/src/CodeDream.HocCode/appsettings.json:14-43` |

---

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt tài liệu này (chủ dự án, người phụ trách vận hành, đại diện giáo viên)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Máy chủ thật hiện chạy bằng cách nào: Windows (`chay-server.ps1`), macOS (`run.sh`) hay Linux (systemd)? Trên máy khảo sát có thư mục `hoc-code/trien-khai/log/` (dấu hiệu Windows), nhưng README lớp online nói "máy Mac" | Chủ dự án / vận hành | Mục 2, 4, 7, 12; sơ đồ triển khai |
| 3 | Có sao lưu định kỳ nào ngoài code không? RPO/RTO mục tiêu (bản cũ đề xuất 24 giờ / 4 giờ) có được duyệt? | Chủ dự án / vận hành | Mục 8; rủi ro mất dữ liệu |
| 4 | Thời hạn lưu dữ liệu học sinh (CSDL, bài nộp, ảnh kiểm tra, bằng chứng AI, file ghi hình, log, bản sao lưu)? Cần pháp chế xác nhận theo Luật Bảo vệ dữ liệu cá nhân 2025 và NĐ 13/2023/NĐ-CP | Chủ dự án + pháp chế | Mục 8.3, số bản sao lưu giữ lại |
| 5 | Gói chuyển máy không mã hoá (chứa CSDL, khoá, dữ liệu học sinh): quy định giữ/xoá sau khi chuyển? | Chủ dự án | Mục 9; dữ liệu cá nhân |
| 6 | Tác vụ Windows chỉ chạy khi người dùng đăng nhập (`-AtLogOn`): chấp nhận máy chủ không tự bật sau khi khởi động lại mà không ai đăng nhập? | Vận hành | Tính sẵn sàng |
| 7 | Đã trả lời một phần: giáo viên, nhân viên vào QLĐT CodeDream qua `https://qldt.hoccode.uk` (mục 6.2); web QLĐT chạy bản Release bằng máy chủ dev Blazor (`--no-build`). Còn mở: có publish thành trang tĩnh không, và DeepCode (4000) vào từ máy khác bằng cách nào? | Lập trình viên / vận hành | Mục 2.1, 6.2; hiệu năng, bảo mật |
| 8 | Cổng 3300/4300 (lớp online, nghe `0.0.0.0`), 3000/4000, 7881/7882 không có luật tường lửa trên Windows: có chủ ý? | Vận hành / bảo mật | Mục 6.3; bề mặt tấn công |
| 9 | Máy chủ đã cài MySQL (`mysqld`) cho máy chấm SQL chưa? Không script cài nào cài MySQL | Vận hành | Bài SQL của CodeDream |
| 10 | Có dùng Linux làm máy chủ không? Script Linux thiếu dịch vụ web QLĐT, lớp online, LiveKit và tên miền `online.`/`livekit.` | Chủ dự án | Mục 4.3 |
| 11 | Chính sách giữ log: log không xoay vòng, có thể chứa dữ liệu cá nhân (cần pháp chế xác nhận) | Vận hành / pháp chế | Mục 7; dung lượng đĩa |
| 12 | Thứ tự ưu tiên rủi ro vận hành và phạm vi loại trừ (vd. app di động, học phí) do chủ dự án quyết định | Chủ dự án | Toàn bộ tài liệu, [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md) |
| 13 | Web tuyển sinh (không có mã trong repo) triển khai ở đâu, ai vận hành, gọi tới địa chỉ nào của web học code và QLĐT? | Chủ dự án | Mục 5.2; cấu hình khoá tích hợp |
| 14 | Ngân sách token AI mỗi tháng (ngưỡng giám sát `GET /api/thong-ke`)? | Chủ dự án | Mục 10 |
| 15 | Ai nhận cảnh báo khi dịch vụ dừng, và qua kênh nào? | Vận hành | Mục 10.2 |
| 16 | Cấu hình tối thiểu máy chủ (CPU, RAM, đĩa) và ngưỡng đĩa trống cảnh báo (bản cũ: 10 GB)? | Vận hành | Mục 3, 10.2 |
| 17 | Lưu bản sao lưu ở dịch vụ lưu trữ ngoài, kho ngoài Google Drive của QLĐT (file học sinh: ảnh, video, phiếu đánh giá), và LiveKit chạy trên VPS ở nước ngoài (cấu hình ví dụ nói Oracle Cloud, Singapore): có phải là chuyển dữ liệu cá nhân ra nước ngoài không, cần thủ tục gì? Cần pháp chế xác nhận | Pháp chế | Mục 4.4, 8.3 |
| 18 | Bước "nộp C++ và SQL qua Tailscale" sau khi cài có cần thành kịch bản kiểm thử tự động không? | Lập trình viên | Mục 4.5 |
| 19 | Thư mục `qldt/src/CodeDream.Api/du-lieu/sao-luu/` (link học cũ; đường dẫn tương đối với thư mục chạy API) có chứa dữ liệu cá nhân không, giữ bao lâu? | Lập trình viên | Mục 8.1 |
| 20 | Kho ngoài Google Drive của QLĐT: có đang bật không, có coi là bản sao lưu kho file không, và quy trình khôi phục từ Drive? | Chủ dự án / vận hành | Mục 8.1, 8.2 |
| 21 | Chuyển máy chủ Windows: khoá Data Protection QLĐT bọc DPAPI theo máy nên không chép sang được; có chấp nhận nhập lại khoá Google Drive sau mỗi lần chuyển, hay cần cơ chế khác? | Lập trình viên / vận hành | Mục 9.1; kho ngoài Google Drive |
| 22 | Máy chủ Linux / macOS (nếu dùng) đã có font DejaVu Sans / Liberation Sans / Arial ở thư mục API QLĐT dò tới chưa? Có thêm gói font vào `cai-dat-linux.sh` và thêm `PHIEU_FONT_DIR` vào `.env.example` không? `Environment.GetFolderPath(SpecialFolder.Fonts)` trả về thư mục nào trên Linux/macOS (thư mục font của người dùng hay của hệ thống) với tài khoản chạy dịch vụ? Máy chủ Windows hiện có `arial.ttf` không? Trên từng bản phân phối Linux, gói font nào chứa `DejaVuSans.ttf` / `LiberationSans-Regular.ttf` và gói đó đặt file vào thư mục nào trong danh sách dò? | Vận hành / lập trình viên | Mục 3, 4.3, 5.4; PDF phiếu đánh giá |
| 23 | Khi máy chủ không có font nào, lỗi thực tế ghi trong log là thông báo "Máy chủ không có font … (đặt PHIEU_FONT_DIR)" hay lỗi riêng của PDFsharp (bộ dò font trả `null`)? | Lập trình viên (chạy thử trên máy không có font) | Mục 11; chẩn đoán sự cố |
