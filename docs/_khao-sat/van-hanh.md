# Khảo sát: triển khai, vận hành, kiểm thử, quy trình

> Bản đồ dùng cho người viết `09-trien-khai-van-hanh.md`, `08-ke-hoach-kiem-thu.md`, `10-bao-mat-va-rui-ro.md`, `11-quy-trinh-phat-trien.md`, `05-kien-truc.md`.
> Khảo sát ngày 2026-12-02 trên nhánh `gop-monorepo` (máy Windows 10, có thay đổi chưa commit). Chỉ đọc code, không sửa gì.
> Mọi nguồn ghi `đường/dẫn/từ/gốc/repo:dòng`. Không chép giá trị bí mật, chỉ tên khoá.

## 0. Tóm tắt nhanh

| # | Điều chính | Nguồn |
| --- | --- | --- |
| 1 | Lối vào chung cho máy làm việc: `run.ps1` / `run.sh` → `python scripts/codedream.py chay` | `run.ps1:8-17`, `run.sh:6` |
| 2 | `scripts/codedream.py` có 8 lệnh: `cai`, `chay`, `api`, `web`, `hoc`, `online`, `nhan-dien` (đã bỏ), `kiem-tra` | `scripts/codedream.py:1249-1251` |
| 3 | Hai thương hiệu chỉ khác bảng cấu hình (cổng, CSDL, file env, môi trường) | `scripts/codedream.py:79-88` |
| 4 | Máy chủ chạy nền: Windows (tác vụ theo lịch + `chay-server.ps1`) hoặc Linux (systemd) qua `hoc-code/trien-khai/` | `hoc-code/trien-khai/cai-dat-windows.ps1:161-167`, `hoc-code/trien-khai/cai-dat-linux.sh:130-222` |
| 5 | Chuyển máy = gói `.tar.gz` do `dong-goi-tu-mac.sh` tạo (chứa khoá + `pg_dump`) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:1-15,94-129` |
| 6 | Không có sao lưu định kỳ tự động nào trong code (chỉ đóng gói tay khi chuyển máy) | tìm `pg_dump`/`sao lưu`: chỉ có ở `dong-goi-tu-mac.sh:76-92` và bước nạp của hai script cài |
| 7 | Kiểm thử .NET: 3 dự án xUnit; hôm nay hoc-code 447/515 đạt (68 hỏng), QLĐT 201/201, hoc-online 344/344 | `docs/_khao-sat/test-hoc-code.log:844`, `docs/_khao-sat/test-qldt.log:20`, `docs/_khao-sat/test-hoc-online.log:8` |
| 8 | 68 ca hỏng của hoc-code đều thuộc `PhieuLuuTests` và `PhieuLuuNgonNguTests`, nguyên nhân: máy không có Python thật (chỉ có bí danh Microsoft Store) | mục 7.4 |
| 9 | Thư mục `qldt/tests/` chưa được git theo dõi (untracked) nhưng solution gốc đã tham chiếu | `git status` (`?? qldt/tests/`), `CodeDream.slnx:15` |
| 10 | Không có CI (`.github/` không tồn tại), không có tag, không commit nào theo Conventional Commits dù `docs/11` quy định | mục 9 |

---

## 1. File gốc repo

| File | Nội dung chính | Nguồn |
| --- | --- | --- |
| `global.json` | Ghim .NET SDK `10.0.100`, `rollForward: latestFeature` | `global.json:2-5` |
| `CodeDream.slnx` | 3 thư mục giải pháp: `/hoc-code/` (HocCode + Tests), `/hoc-online/` (HocOnline + Tests), `/qldt/` (Api, Shared, Ui, Web, Api.Tests). Không có app di động | `CodeDream.slnx:2-16` |
| `compose.yaml` | Một dịch vụ `postgres` (`postgres:16-alpine`), project `codedream`, volume `codedream-pg`, cổng chỉ nghe `127.0.0.1:${PG_PORT:-5433}`, healthcheck `pg_isready` 5 s × 20 | `compose.yaml:6,10,14,17,19-25,27-29` |
| `.gitattributes` | Giữ LF cho `*.sh`, `scripts/*.py`, `compose.yaml`, Dockerfile, các `.py` của bài | `.gitattributes:3-9` |
| `.gitignore` | Xem mục 5 | `.gitignore:1-82` |
| `.claude/launch.json` | 10 cấu hình chạy cho Claude Code: `qldt-api`(8080), `qldt-web`(3000), `hoc-code`(3100), `hoc-code-cloudflare`(3100, `TruyCap__ChoCloudflare=true`), `qldt-api-deepcode`(4080), `qldt-web-deepcode`(4000), `hoc-code-deepcode`(4100), `hoc-code-thu`(3200, dữ liệu `bin/du-lieu-thu`, `--Sql:BatTat=false`), `hoc-online`(3300, `dotnet run` trực tiếp), `hoc-online-deepcode`(4300) | `.claude/launch.json:5,14,23,32,43,54,65,76-94,96-108,110` |
| `run.ps1` | Tìm `py -3`, rồi `python`; không có thì in hướng dẫn `winget install Python.Python.3.12`, thoát 1 | `run.ps1:9-17` |
| `run.sh` | `exec python3 scripts/codedream.py chay "$@"` | `run.sh:6` |
| `README.md` | Hướng dẫn chạy một lệnh, bảng cổng hai thương hiệu, "Những gì KHÔNG có trong git", chuyển máy | `README.md:11-112` |

---

## 2. `scripts/codedream.py` (1284 dòng, chỉ thư viện chuẩn Python)

### 2.1 Lệnh và tham số

| Lệnh / tham số | Việc | Nguồn |
| --- | --- | --- |
| `kiem-tra` | Chỉ báo tình trạng (phần mềm, cấu hình, dịch vụ, mô hình AI, cổng), không sửa; thoát 0/1 | `scripts/codedream.py:1134-1237` |
| `cai` | 7 bước (mục 2.2); không bật server | `scripts/codedream.py:803-874` |
| `chay` | `cai` + bước 8 (LiveKit) + bước 9 (bật server, Ctrl+C tắt) | `scripts/codedream.py:1049-1129` |
| `api` / `web` / `hoc` / `online` | Bật một server ở cửa sổ hiện tại (cho `.claude/launch.json`), chuẩn bị tối thiểu, không build lại toàn bộ | `scripts/codedream.py:954-998` |
| `nhan-dien` | Đã bỏ: in thông báo, thoát 0 | `scripts/codedream.py:1262-1266` |
| `--thuong-hieu codedream\|deepcode` | Mặc định `codedream` | `scripts/codedream.py:1252` |
| `--goi <file>` | Khôi phục gói chuyển máy; chỉ dùng với `cai`/`chay` | `scripts/codedream.py:1253,1260-1261` |
| `--db-ngoai --db-host --db-port --db-user` | Dùng PostgreSQL có sẵn (hỏi mật khẩu bằng `getpass`); mặc định `localhost`, `5432`, `postgres` | `scripts/codedream.py:1254-1257,427-433` |
| `--bo-qua-image` | Không build image chấm bài | `scripts/codedream.py:1258,776-778` |

### 2.2 Các bước của `cai`

| Bước | Việc | Nguồn |
| --- | --- | --- |
| 1. Kiểm tra máy | Python; .NET SDK 10.x (`dotnet --list-sdks`, tìm cả đường dẫn cài mặc định, đặt `DOTNET_ROOT`); trạng thái Docker `thieu/tat/quyen/chay` | `scripts/codedream.py:805-815,201-239,253-262` |
| 2. File cấu hình | `.env` gốc; giải nén gói nếu `--goi`; tạo `.env` QLĐT từ mẫu; kiểm tra lệch | `scripts/codedream.py:819-825` |
| 3. PostgreSQL | Nếu `.env` QLĐT trỏ `localhost:PG_PORT` thì bật compose (tự mở Docker Desktop, chờ tối đa 3 phút), không thì dùng PostgreSQL có sẵn; nạp `.sql` của gói nếu có | `scripts/codedream.py:827-851,265-282,746-769` |
| 4. Khoá tích hợp | Đồng bộ `TICH_HOP_HOC_CODE_KEY` (QLĐT) ↔ `Qldt.KhoaTichHop` (`api-keys*.json`) ↔ `Qldt.KhoaTichHop` (`bi-mat*.json` hoc-online). Chỗ trống thì điền, lệch thì báo lỗi, không ghi đè | `scripts/codedream.py:856-858,481-524,588-619` |
| 5. Image chấm bài | `docker build -t <ChayCode:ImageDocker>` từ `hoc-code/trien-khai/docker` (mặc định `codedream-cham:1`), tạo volume `codedream-cache` | `scripts/codedream.py:860-865,772-786,294-298` |
| 6. Build | `dotnet tool restore` trong `qldt/` (nếu có `.config/dotnet-tools.json`), `dotnet build CodeDream.slnx -v q` (cấu hình Debug mặc định) | `scripts/codedream.py:867-870,789-798` |
| 7. Mô hình AI trình duyệt | Node ≥ 18 chạy `hoc-online/nhan-dien-web/tai-mo-hinh.mjs`; lỗi chỉ cảnh báo | `scripts/codedream.py:872-873,885-912` |

### 2.3 Các bước thêm của `chay`

| Bước | Việc | Nguồn |
| --- | --- | --- |
| 8. LiveKit | Docker không chạy hoặc cổng online bận → bỏ lớp online; ngược lại `docker compose up -d` LiveKit (tại chỗ hoặc chế độ VPS), chờ cổng 7880 tối đa 30 s | `scripts/codedream.py:1051-1061,315-350` |
| 9. Bật server | Thứ tự `api` → `web` → `hoc` → (`online`). Dừng nếu cổng đã bị giữ. Mỗi server một nhóm tiến trình, log nối thêm vào `log/<thương hiệu>-<tên>.log`. Chờ API sẵn sàng tối đa 300 s (thử `/api/v1/health`, `/health`, `/`), server khác chờ cổng tối đa 180 s | `scripts/codedream.py:1062-1101,1010-1021` |
| In kết quả | In địa chỉ và **in mật khẩu admin QLĐT ra màn hình** (`ADMIN_PHONE` / `ADMIN_PASSWORD`) | `scripts/codedream.py:1102-1111,415-416` |
| Tắt | Windows `CTRL_BREAK_EVENT`, Unix `SIGTERM` cả nhóm; quá 15 s thì `taskkill /T /F` hoặc `SIGKILL` | `scripts/codedream.py:1024-1046` |
| Giám sát | Một server con dừng → in 25 dòng cuối log rồi tắt tất cả | `scripts/codedream.py:1112-1118,1001-1007` |

### 2.4 Cách bật từng server

| Server | Lệnh | Biến môi trường truyền | Nguồn |
| --- | --- | --- | --- |
| `api` | `dotnet run --project qldt/src/CodeDream.Api --no-launch-profile`, cwd = thư mục API | `ENV_FILE=<.env hoặc .env.deepcode>` | `scripts/codedream.py:920-922` |
| `web` | `dotnet run --project qldt/src/CodeDream.Web -- --urls http://localhost:<web>` | `ASPNETCORE_ENVIRONMENT=Development\|DeepCode` | `scripts/codedream.py:923-927` |
| `online` | `dotnet run --project hoc-online/src/CodeDream.HocOnline -- --environment <môi trường> --urls http://0.0.0.0:<online>` (nghe mọi địa chỉ) | `Qldt__DiaChiApi`, `Qldt__KhoaTichHop`, `LiveKit__ApiKey`, `LiveKit__ApiSecret` | `scripts/codedream.py:928-939` |
| `hoc` | `dotnet run --project hoc-code/src/CodeDream.HocCode` (+ `--environment DeepCode`) | `ASPNETCORE_ENVIRONMENT=Development` | `scripts/codedream.py:940-943` |
| (tất cả) | Xoá `ENV_FILE`, `ASPNETCORE_ENVIRONMENT`, `DOTNET_ENVIRONMENT`, `ASPNETCORE_URLS` thừa hưởng từ shell | | `scripts/codedream.py:946-951` |

### 2.5 Bảng thương hiệu (cổng, CSDL)

| Thương hiệu | hoc | api | web | online | CSDL | Môi trường QLĐT web | File env QLĐT | appsettings hoc-code | bí mật hoc-online | Nguồn |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| CodeDream | 3100 | 8080 | 3000 | 3300 | `codedream_qldt` | `Development` | `.env` (mẫu `.env.example`) | `appsettings.json` | `bi-mat.json` | `scripts/codedream.py:80-82` |
| DeepCode | 4100 | 4080 | 4000 | 4300 | `deepcode_qldt` | `DeepCode` | `.env.deepcode` (mẫu `.env.deepcode.example`) | `appsettings.DeepCode.json` | `bi-mat.DeepCode.json` | `scripts/codedream.py:83-87` |
| Hằng số khác | LiveKit 7880; PostgreSQL compose 5433; volume `codedream-pg` | | | | | | | | | `scripts/codedream.py:74-75,344` |

### 2.6 File cấu hình script sinh ra (không vào git)

| File | Khoá (tên, không giá trị) | Cách sinh | Quyền | Nguồn |
| --- | --- | --- | --- | --- |
| `.env` (gốc) | `PG_PORT`, `PG_PASSWORD` | `secrets.token_urlsafe(24)`; volume cũ đã có thì cảnh báo mật khẩu cũ vẫn giữ | 0600 trên macOS/Linux; Windows không đặt quyền | `scripts/codedream.py:355-382,104-110` |
| `qldt/src/CodeDream.Api/.env` \| `.env.deepcode` | Ghi đè từ mẫu: `APP_PORT`, `DB_NAME`, `HOC_CODE_URL`, `JWT_SECRET` (`token_urlsafe(48)`), `ADMIN_PASSWORD` (`token_urlsafe(9)`), `TICH_HOP_HOC_CODE_KEY`, `DB_HOST/PORT/USER/PASSWORD`, `CORS_ORIGINS` | Chỉ tạo khi chưa có | như trên | `scripts/codedream.py:392-417` |
| Kiểm tra `.env` QLĐT | Cảnh báo `APP_PORT/DB_NAME/HOC_CODE_URL` lệch thương hiệu, `CORS_ORIGINS` thiếu web, ô `<...>` chưa điền (lỗi), `JWT_SECRET` < 32 ký tự, `DB_PASSWORD` khác `PG_PASSWORD` | | | `scripts/codedream.py:436-454` |
| `hoc-code/src/CodeDream.HocCode/api-keys.json` \| `api-keys.deepcode.json` | `Gemini{ApiKey,ModelRe,ModelVua,ModelManh}`, `Claude{...}`, `Qldt{KhoaTichHop}`, `TuyenSinh{KhoaTichHop, ChoChamKhongCachLy}` | Mặc định đọc model từ `AI/ApiKeyFile.cs` | như trên | `scripts/codedream.py:457-478` |
| `hoc-online/src/CodeDream.HocOnline/bi-mat.json` \| `bi-mat.DeepCode.json` | `Qldt.KhoaTichHop`, `LiveKit.ApiKey`, `LiveKit.ApiSecret` | Điền chỗ trống, không ghi đè khoá riêng ≥ 32 ký tự | như trên | `scripts/codedream.py:548-579,588-619` |
| `hoc-online/livekit/.env` | `LIVEKIT_API_KEY` (mặc định `hoc-online`), `LIVEKIT_API_SECRET` (`token_hex(24)` = 48 ký tự); tuỳ chọn `LIVEKIT_VPS`, `LIVEKIT_VPS_KHOA_SSH`, `LIVEKIT_NODE_IP`, `LIVEKIT_BIND` | Sinh mới nếu thiếu hoặc bí mật < 32 ký tự | như trên | `scripts/codedream.py:531-545,301-303`, `hoc-online/livekit/compose.yaml:4-8` |
| `log/<thương hiệu>-<api\|web\|hoc\|online>.log` | Log server (nối thêm, có dòng mốc thời gian + lệnh), không xoay vòng | | | `scripts/codedream.py:1066,1079-1081` |
| `hoc-online/src/CodeDream.HocOnline/wwwroot/lib/...` | `onnxruntime-web-1.31.1`, `mo-hinh-man-hinh-1`, `mediapipe-tasks-vision-1.2.2` (các file kiểm tra có mặt) | Node tải (≈ 60 MB) | | `scripts/codedream.py:68-73,22-25` |

### 2.7 `--goi`: khôi phục gói chuyển máy

| Hành vi | Nguồn |
| --- | --- |
| Giải nén vào thư mục tạm; từ chối mục vượt thư mục, symlink, hardlink, thiết bị; Python ≥ 3.12 dùng `filter='data'`; bắt buộc có `goi/` | `scripts/codedream.py:624-643` |
| File cấu hình đã có được đổi tên `*.truoc-goi-<YYYYmmdd-HHMMSS>` trước khi thay | `scripts/codedream.py:646-650` |
| Chép `api-keys*.json`, thư mục dữ liệu hoc-code, `.env*` QLĐT; `DB_*` và `CORS_ORIGINS` đổi theo máy mới | `scripts/codedream.py:653-678` |
| Nạp `.sql` chỉ khi CSDL chưa có bảng nào (không ghi đè); `ON_ERROR_STOP=0`, bỏ qua lỗi `transaction_timeout`; tên CSDL/user phải khớp `[A-Za-z0-9_]+` | `scripts/codedream.py:700-741` |
| Gói có thương hiệu khác thì chỉ in nhắc chạy thêm lệnh với `--thuong-hieu` | `scripts/codedream.py:684-686` |
| **Không** khôi phục: kho file đính kèm QLĐT (`LUU_TRU_DIR`), `KHOA_BAO_VE_DIR`, dữ liệu hoc-online (`du-lieu/`, `bi-mat*.json`), file ghi hình, `hoc-online/livekit/.env` | so `scripts/codedream.py:653-687` với `hoc-code/trien-khai/dong-goi-tu-mac.sh:94-126`; `README.md:81` |

---

## 3. `hoc-code/trien-khai/` (máy chủ chạy nền)

### 3.1 Danh sách file

| File | Vai trò | Nguồn |
| --- | --- | --- |
| `dong-goi-tu-mac.sh` | Đóng gói chuyển máy (macOS) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:1-15` |
| `cai-dat-windows.ps1` | Cài máy chủ Windows 10/11 (chạy quyền admin) | `hoc-code/trien-khai/cai-dat-windows.ps1:1-19` |
| `cai-dat-linux.sh` | Cài máy chủ Ubuntu 22.04/24.04 hoặc WSL2 (người dùng thường có sudo) | `hoc-code/trien-khai/cai-dat-linux.sh:1-15` |
| `chay-server.ps1` | Bật một thương hiệu chạy nền trên Windows (tác vụ "CodeDream server" gọi) | `hoc-code/trien-khai/chay-server.ps1:1-12` |
| `deepcode-may-moi.py` | Lối vào cũ, chỉ chuyển sang `scripts/codedream.py cai\|chay --thuong-hieu deepcode` | `hoc-code/trien-khai/deepcode-may-moi.py:1-17,42-47` |
| `docker/Dockerfile` | Image chấm bài: `ubuntu:24.04` + build-essential, python3, numpy, openjdk-17, nodejs, golang, .NET 10 SDK; `/cache` (1777), `/bai` | `hoc-code/trien-khai/docker/Dockerfile:4,10-13,16-20,24` |
| `thuong-hieu.txt` | Lựa chọn thương hiệu lần trước (gitignore ở `hoc-code/.gitignore:36`) | `hoc-code/trien-khai/chay-server.ps1:26-29` |
| `log/` | Log của `chay-server.ps1` (`qldt*.log`, `hoc-code*.log`, `qldt-web*.log`, `hoc-online*.log`, `cloudflared*.log`, mỗi loại một file `-loi.log`) | `hoc-code/trien-khai/chay-server.ps1:22,49-52`; thư mục có thật trên máy (vd. `qldt.log` ≈ 596 KB) |

### 3.2 `dong-goi-tu-mac.sh` (gói chuyển máy)

| Nội dung gói `goi/` | Nguồn |
| --- | --- |
| `hoc-code/api-keys.json` (bắt buộc), `hoc-code/du-lieu/` | `hoc-code/trien-khai/dong-goi-tu-mac.sh:42-43,49,98-99` |
| `qldt/.env` (bắt buộc) + `qldt/codedream_qldt.sql` (`pg_dump --no-owner --no-privileges`) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:44,50,100-101,76-92` |
| DeepCode nếu có: `api-keys.deepcode.json`, `du-lieu-deepcode/`, `.env.deepcode`, `deepcode_qldt.sql` | `hoc-code/trien-khai/dong-goi-tu-mac.sh:45-47,103-111` |
| Cloudflare Tunnel nếu có `~/.cloudflared/config.yml`: `<TUNNEL_ID>.json`, `cert.pem`, `tunnel.env` (`TUNNEL_ID`, `TEN_MIEN`) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:114-126` |
| Dùng `docker compose exec postgres pg_dump` khi `.env` trỏ PostgreSQL compose, ngược lại `pg_dump` máy (truyền `PGPASSWORD`) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:80-91` |
| Nén với `umask 077`; mặc định ra `~/Desktop/codedream-chuyen-may-<ngày-giờ>.tar.gz`; **không mã hoá** | `hoc-code/trien-khai/dong-goi-tu-mac.sh:31,128` |
| Hỗ trợ bố cục repo cũ (`--cu`) | `hoc-code/trien-khai/dong-goi-tu-mac.sh:11-12,22-30` |
| Không gói: kho file QLĐT, dữ liệu hoc-online, khoá LiveKit, file ghi hình | `hoc-code/trien-khai/dong-goi-tu-mac.sh:94-126` (không có các mục này) |

### 3.3 `cai-dat-windows.ps1` (9 bước)

| Bước | Việc | Nguồn |
| --- | --- | --- |
| 1 | Đọc `goi/qldt/.env` (hoặc `.env` hiện tại); `DB_PASSWORD` trống thì sinh 24 ký tự | `hoc-code/trien-khai/cai-dat-windows.ps1:53-71` |
| 2 | `winget`: Git, .NET SDK 10, Docker Desktop, Tailscale, (cloudflared), PostgreSQL 16 cổng **5432** (không dùng compose) | `hoc-code/trien-khai/cai-dat-windows.ps1:73-80` |
| 3 | Mở Docker (chờ tối đa 5 phút), build `codedream-cham:1`, volume `codedream-cache` | `hoc-code/trien-khai/cai-dat-windows.ps1:82-92` |
| 4 | Khôi phục gói: **`DROP DATABASE IF EXISTS` rồi tạo lại và nạp** (ghi đè, khác `codedream.py`); không có gói thì tạo `.env` từ mẫu, in mật khẩu admin | `hoc-code/trien-khai/cai-dat-windows.ps1:96-111,113-142` |
| 5 | `dotnet build -c Release` web học code và API (không build Web QLĐT, hoc-online) | `hoc-code/trien-khai/cai-dat-windows.ps1:144-146` |
| 6 | Tường lửa: 3100/4100 chỉ cho `100.64.0.0/10` (Tailscale), chặn 8080, 4080, 5432 từ ngoài. Không có luật cho 3000, 4000, 3300, 4300, 7880-7882 | `hoc-code/trien-khai/cai-dat-windows.ps1:148-159` |
| 7 | Tác vụ "CodeDream server" chạy `chay-server.ps1` **khi người dùng đăng nhập** (`-AtLogOn`), không giới hạn thời gian | `hoc-code/trien-khai/cai-dat-windows.ps1:161-167` |
| 8 | Tailscale up; `-Funnel` → `tailscale funnel --bg 3100`, không thì `funnel reset` | `hoc-code/trien-khai/cai-dat-windows.ps1:169-186` |
| 8b | Cloudflare: ghi `config.yml` ingress `<tên miền>`, `codedream.<tên miền>` → 3100; `deepcode.<tên miền>` → 4100; `online.<tên miền>` → 3300; `livekit.<tên miền>` → 7880; còn lại 404 | `hoc-code/trien-khai/cai-dat-windows.ps1:188-210` |
| 9 | Bật tác vụ, kiểm tra `/dang-nhap.html` qua Tailscale / Cloudflare / Funnel; in lệnh kiểm tra hộp cách ly `CAN_DOCKER=1 dotnet test --filter HopDocker` | `hoc-code/trien-khai/cai-dat-windows.ps1:212-246` |

### 3.4 `chay-server.ps1` (Windows, mỗi lần một thương hiệu)

| Hành vi | Nguồn |
| --- | --- |
| Tham số `-Qldt`, `-Funnel`, `-Cloudflare`, `-ThuongHieu codedream\|deepcode` (nhớ vào `thuong-hieu.txt`, mặc định codedream) | `hoc-code/trien-khai/chay-server.ps1:13,26-29` |
| DeepCode cần `.env.deepcode` và `api-keys.deepcode.json`, thiếu thì thoát | `hoc-code/trien-khai/chay-server.ps1:30-33` |
| Mở Docker Desktop, chờ tối đa 3 phút | `hoc-code/trien-khai/chay-server.ps1:36-40` |
| **Dừng mọi tiến trình** nghe 3000, 8080, 3100, 3300, 4000, 4080, 4100, 4300 (cả thương hiệu kia) | `hoc-code/trien-khai/chay-server.ps1:43-46` |
| API QLĐT: `dotnet bin\Release\net10.0\CodeDream.Api.dll`, `ENV_FILE`, khoá tích hợp truyền qua biến `TICH_HOP_HOC_CODE_KEY` đọc từ `api-keys*.json` | `hoc-code/trien-khai/chay-server.ps1:66-69` |
| Web học code: dll Release, `TruyCap__ChoFunnel`, `TruyCap__ChoCloudflare` | `hoc-code/trien-khai/chay-server.ps1:72-74` |
| Web QLĐT: **`dotnet run`** (máy chủ dev Blazor) chứ không phải bản build Release | `hoc-code/trien-khai/chay-server.ps1:75-79` |
| hoc-online: chỉ bật nếu có `bi-mat*.json` và dll Release; LiveKit giả định chạy trên VPS qua đường hầm SSH (script không tự bật compose LiveKit) | `hoc-code/trien-khai/chay-server.ps1:82-90` |
| Cloudflare: tắt mọi `cloudflared` rồi chạy `tunnel run` với `%USERPROFILE%\.cloudflared\config.yml` | `hoc-code/trien-khai/chay-server.ps1:93-102` |
| Log ghi đè mỗi lần bật (`-RedirectStandardOutput`), không xoay vòng | `hoc-code/trien-khai/chay-server.ps1:49-52` |

### 3.5 `cai-dat-linux.sh` (9 bước)

| Bước | Việc | Nguồn |
| --- | --- | --- |
| Điều kiện | Không chạy bằng root; cần systemd; cảnh báo nếu không phải Ubuntu/Debian | `hoc-code/trien-khai/cai-dat-linux.sh:38-47` |
| 1 | apt: git, curl, python3, docker.io, postgresql (5432); ufw (không WSL); cloudflared từ kho Cloudflare; thêm user vào nhóm `docker` | `hoc-code/trien-khai/cai-dat-linux.sh:49-63` |
| 2 | .NET 10 SDK qua `dotnet-install.sh` vào `/usr/share/dotnet` | `hoc-code/trien-khai/cai-dat-linux.sh:65-71` |
| 3 | `sudo docker build -t codedream-cham:1` | `hoc-code/trien-khai/cai-dat-linux.sh:73-75` |
| 4 | Khôi phục gói: `ALTER USER ... PASSWORD`, **`dropdb --if-exists` rồi tạo lại và nạp**; file khoá `install -m 600` | `hoc-code/trien-khai/cai-dat-linux.sh:77-124` |
| 5 | `dotnet build -c Release` web học code + API | `hoc-code/trien-khai/cai-dat-linux.sh:126-128` |
| 6 | systemd `codedream-qldt`, `codedream-hoc-code` (`Restart=always`, `RestartSec=5`), khoá tích hợp ở `/etc/codedream/qldt.env` (0600, thư mục 0700); DeepCode thêm `codedream-qldt-deepcode`, `codedream-hoc-code-deepcode` | `hoc-code/trien-khai/cai-dat-linux.sh:130-222` |
| 6b | Cloudflare `/etc/cloudflared/config.yml`: chỉ 3100 và 4100 (không có `online.`, `livekit.`); dịch vụ `codedream-tunnel` | `hoc-code/trien-khai/cai-dat-linux.sh:224-267` |
| 7 | Tailscale (`curl ... install.sh \| sh`), Funnel 3100 | `hoc-code/trien-khai/cai-dat-linux.sh:269-284` |
| 8 | ufw: deny incoming, cho OpenSSH, 3100 chỉ trên `tailscale0` (4100 không mở) | `hoc-code/trien-khai/cai-dat-linux.sh:286-295` |
| 9 | Kiểm tra `systemctl is-active`, `curl /dang-nhap.html` | `hoc-code/trien-khai/cai-dat-linux.sh:297-327` |
| Thiếu | Không tạo dịch vụ cho **web QLĐT (Blazor)** và **hoc-online**, không bật LiveKit | `hoc-code/trien-khai/cai-dat-linux.sh:130-222` |

---

## 4. `hoc-online/livekit/`

| File | Nội dung | Nguồn |
| --- | --- | --- |
| `compose.yaml` (project `hoc-online`) | `redis:7.4-alpine` (không lưu đĩa, không mở cổng), `livekit/livekit-server:v1.13.11` (7880 chỉ `${LIVEKIT_BIND:-127.0.0.1}`, 7881/tcp và 7882/udp mở mọi địa chỉ), `livekit/egress:v1.14.1` (`SYS_ADMIN`, `shm_size 1gb`, ghi vào `./ghi-hinh` → `/out`) | `hoc-online/livekit/compose.yaml:9,12-15,18-31,33-51` |
| `livekit.yaml` | port 7880, rtc tcp 7881 / udp 7882, `advertise_internal_ip`, redis, **`room.auto_create: false`** | `hoc-online/livekit/livekit.yaml:2-21` |
| `egress.yaml` | `ws_url ws://127.0.0.1:7880`, redis `redis:6379` | `hoc-online/livekit/egress.yaml:4-7` |
| `compose.vps.yaml` | Chế độ VPS: `duong-ham` (alpine + openssh, `-L 7880`, `-L 6379`, `StrictHostKeyChecking=accept-new`, khoá SSH gắn chỉ đọc rồi chép `/tmp/khoa` 0600) + `egress` | `hoc-online/livekit/compose.vps.yaml:9-59` |
| `egress.vps.yaml` | redis `127.0.0.1:6379` qua đường hầm | `hoc-online/livekit/egress.vps.yaml:4-7` |
| `vps/compose.yaml`, `vps/livekit.yaml` | Chạy trên VPS: mạng host, redis/7880 chỉ `127.0.0.1`, media 7881/7882 ra Internet; cần `LIVEKIT_NODE_IP` | `hoc-online/livekit/vps/compose.yaml:1-22`, `hoc-online/livekit/vps/livekit.yaml:2-16` |
| `ghi-hinh/` | File ghi hình `/out/<thương hiệu>/<lớp>/<thời điểm>.mp4`; nội dung bị gitignore, chỉ giữ `.gitkeep` | `hoc-online/livekit/compose.yaml:50-51`, `.gitignore:68-69` |
| Trên máy khảo sát có `hoc-online/livekit/.env` và `env.txt` (bản chép khoá, đã gitignore) | | `.gitignore:64,66` |

Cấu hình liên quan phía web hoc-online (tên khoá): `Qldt:DiaChiApi`, `LiveKit:UrlMayChu`, `LiveKit:UrlTrinhDuyet`, `LiveKit:ApiKey/ApiSecret`, `GhiHinh:ThuMuc`, `GhiHinh:ThuMucEgress`, nhóm `LichHoc`, `BangTrang`, `NhanDien` — `hoc-online/src/CodeDream.HocOnline/appsettings.json:15-38,52,63`.

---

## 5. Những gì không vào git (`.gitignore` gốc)

| Nhóm | Mẫu | Nguồn |
| --- | --- | --- |
| Bí mật | `.env`, `*.env`, `.env.*` (trừ `*.env.example`, `.env.*.example`), `/.env` | `.gitignore:4-10` |
| Build | `bin/`, `obj/`, `*.user`, `.vs/` | `.gitignore:13-16` |
| Log | `*.log`, `/log/`, `hoc-code/trien-khai/log/` | `.gitignore:23,33,45` |
| Sao lưu | `*.sql.gz`, `backups/`, `codedream-chuyen-may-*.tar.gz`, `*.truoc-goi-*` | `.gitignore:26-30` |
| hoc-code | `KiemThu/ket-qua-*.json`, `api-keys.json`, `api-keys.*.json`, `du-lieu/`, `du-lieu-deepcode/` | `.gitignore:37-43` |
| QLĐT | `qldt/**/du-lieu/` (kho file `LUU_TRU_DIR`, `du-lieu/sao-luu/` của link học online) | `.gitignore:49`, `qldt/src/CodeDream.Api/Services/LopHocService.cs:91` |
| hoc-online | `du-lieu/` (ảnh kiểm tra, mật khẩu GV tự sinh), `bi-mat*.json`, `livekit/.env`, `livekit/env.txt`, `ghi-hinh/*`, `.venv`, mô hình, `wwwroot/lib/` các thư viện AI | `.gitignore:60-82` |
| Khác | `.claude/settings.local.json`, `__pycache__/`, `*.pyc` | `.gitignore:52-56` |
| Ghi chú | `hoc-code/.gitignore` và `qldt/.gitignore` vẫn còn; `hoc-code/.gitignore:36` bỏ qua `trien-khai/thuong-hieu.txt` (gốc không có dòng này) | `.gitignore:1`, `hoc-code/.gitignore:36` |

Mẫu cấu hình QLĐT có trong git: `qldt/src/CodeDream.Api/.env.example`, `.env.deepcode.example`. Khoá: `APP_ENV, APP_PORT, CORS_ORIGINS, PUBLIC_API_URL, DB_HOST, DB_PORT, DB_USER, DB_PASSWORD, DB_NAME, DB_SSLMODE, JWT_SECRET, JWT_EXPIRE_HOURS, REFRESH_EXPIRE_DAYS, ADMIN_NAME, ADMIN_PHONE, ADMIN_EMAIL, ADMIN_PASSWORD, LUU_TRU_DIR, LUU_TRU_TOI_DA_MB, KHOA_BAO_VE_DIR, TICH_HOP_HOC_CODE_KEY, HOC_CODE_URL, HOC_CODE_PUBLIC_URL, NHAC_TU_DONG_TAT, HOC_ONLINE_URL, TICH_HOP_TUYEN_SINH_KEY` — `qldt/src/CodeDream.Api/.env.example:9-61`. Giá trị mẫu DeepCode: `DB_PORT=5433`, `DB_SSLMODE=disable`, `JWT_EXPIRE_HOURS=24`, `REFRESH_EXPIRE_DAYS=30`, `LUU_TRU_TOI_DA_MB=1024` — `qldt/src/CodeDream.Api/.env.deepcode.example:19,23,27-28,40`. Thứ tự chọn file: biến `ENV_FILE` — `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:105-116`.

Cấu hình web học code liên quan vận hành: `TruyCap{ChiTailscale, ChoCungWifi, ChoFunnel, ChoCloudflare}` (mặc định true, true, false, false), `LienKetQldt{DiaChiApi, DiaChiWeb, DiaChiWebHocCode}`, `ChayCode{ChoPhepChayTrenMay=true, CachLy="tu-dong", ImageDocker="codedream-cham:1", MbBoNhoToiDa=1024, GiayChayToiDa=3, GiayBienDichToiDa=20}`, `Sql{BatTat, Cong=3398, GiayChayToiDa=3, SoLanChayCungLuc=4}` — `hoc-code/src/CodeDream.HocCode/appsettings.json:11,46-58,79-86`. DeepCode đổi `ThuongHieu:ThuMucDuLieu=du-lieu-deepcode`, `FileApiKeys=api-keys.deepcode.json` — `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6,10`.

---

## 6. Phụ thuộc ngoài cho vận hành

| Phụ thuộc | Phiên bản / nguồn | Dùng cho | Nguồn |
| --- | --- | --- | --- |
| .NET SDK | 10.0.100 (rollForward latestFeature); máy khảo sát 10.0.404 | build, chạy | `global.json:3-4`, `docs/_khao-sat/test-qldt.log:5` |
| Python 3 | thư viện chuẩn; Windows tìm `py -3` rồi `python` | `scripts/codedream.py` | `run.ps1:9-15` |
| Docker + compose | `postgres:16-alpine`, `redis:7.4-alpine`, `livekit-server:v1.13.11`, `egress:v1.14.1`, `ubuntu:24.04` (image chấm), `alpine:3.20` (đường hầm) | CSDL, LiveKit, chấm bài | `compose.yaml:10`, `hoc-online/livekit/compose.yaml:13,19,34`, `hoc-code/trien-khai/docker/Dockerfile:4`, `hoc-online/livekit/compose.vps.yaml:13` |
| Node.js ≥ 18 | tải mô hình AI; test `node --test`; e2e Playwright `playwright-core 1.56.1` | | `scripts/codedream.py:885-891`, `hoc-online/tests/e2e/package.json:10` |
| PostgreSQL 16 cài máy | máy chủ Windows (winget) / Linux (apt) | | `hoc-code/trien-khai/cai-dat-windows.ps1:79`, `hoc-code/trien-khai/cai-dat-linux.sh:51` |
| Tailscale, Funnel | truy cập học sinh | | `hoc-code/trien-khai/cai-dat-windows.ps1:169-186` |
| Cloudflare Tunnel (`cloudflared`) | tên miền công khai | | `hoc-code/trien-khai/chay-server.ps1:93-102` |
| VPS (LiveKit) | `LIVEKIT_VPS` qua SSH | | `hoc-online/livekit/compose.vps.yaml:1-7` |
| Mạng tải lúc cài | `dot.net/v1/dotnet-install.sh`, `pkg.cloudflare.com`, `tailscale.com/install.sh` (chạy `curl \| sh`) | | `hoc-code/trien-khai/cai-dat-linux.sh:57-60,67,270`, `hoc-code/trien-khai/docker/Dockerfile:16` |

---

## 7. Kiểm thử

### 7.1 Dự án test .NET

| Dự án | Công cụ | Số file / lớp test | [Fact] / [Theory] | Ca chạy hôm nay | Nguồn |
| --- | --- | --- | --- | --- | --- |
| `hoc-code/tests/CodeDream.HocCode.Tests` | xUnit 2.9.3, Microsoft.NET.Test.Sdk 17.14.1, coverlet.collector 6.0.4 | 23 file, 34 lớp test | 240 / 38 | 515 (447 đạt, 68 hỏng) | `hoc-code/tests/CodeDream.HocCode.Tests/CodeDream.HocCode.Tests.csproj:11-14`, `docs/_khao-sat/test-hoc-code.log:844` |
| `qldt/tests/CodeDream.Api.Tests` | xUnit 2.9.3, EF Core InMemory 10.0.14, coverlet | 9 file, 10 lớp | 114 / 12 | 201 (201 đạt) | `qldt/tests/CodeDream.Api.Tests/CodeDream.Api.Tests.csproj`, `docs/_khao-sat/test-qldt.log:20` |
| `hoc-online/tests/CodeDream.HocOnline.Tests` | xUnit 2.9.3 (không coverlet) | 23 file (1 file hỗ trợ `ChungChoTest.cs`), 21 lớp (`V3Tests` partial trải 3 file) | 238 / 13 | 344 (344 đạt) | `hoc-online/tests/CodeDream.HocOnline.Tests/CodeDream.HocOnline.Tests.csproj`, `docs/_khao-sat/test-hoc-online.log:8` |

Cảnh báo build QLĐT test: xung đột `Microsoft.EntityFrameworkCore.Relational` 10.0.4 (API) và 10.0.14 (InMemory) — `docs/_khao-sat/test-qldt.log:5-15`.

### 7.2 Nhóm chức năng được test (theo file)

**hoc-code** (`hoc-code/tests/CodeDream.HocCode.Tests/`)

| File | Lớp | Nhóm chức năng | F/T |
| --- | --- | --- | --- |
| `BaiTichHopTests.cs` | BaiTichHopTests | API bài tích hợp cho QLĐT | 4/0 |
| `BoChayCodeTests.cs` | BoChayCodeTests | Bộ chạy code nhiều ngôn ngữ (bỏ qua ngôn ngữ máy không có, `:40,56,66,74,91`) | 5/1 |
| `ChamBaiTests.cs` | ChamBaiTests | Chấm bài, so kết quả | 1/1 |
| `DanhDauStoreTests.cs` | DanhDauStoreTests | Đánh dấu ★ bài | 2/0 |
| `DeThiTests.cs` | DeThiTests | Đề thi, bài kiểm tra (mới, untracked) | 28/0 |
| `HoiDapTests.cs` | HoiDapServiceTests, QldtClientTests | Hỏi thầy cô, client QLĐT | 22/3 |
| `HopDockerTests.cs` | HopDockerTests, LocMangTests | Hộp cách ly Docker; lọc mạng. Không có Docker thì `return` sớm, `CAN_DOCKER=1` bắt buộc (`:33-37`) | 16/5 |
| `LoiGiaiMauTests.cs` | LoiGiaiMauTests | Nộp lời giải mẫu mọi bài; chỉ chạy khi `CHAM_TOAN_BO=1` (`:22`), `SQL_QUAN_TRI` (`:30`) | 0/1 |
| `NhaCungCapTests.cs` | NhaCungCapTests | Nhà cung cấp AI | 6/0 |
| `PhieuLuuLoTrinhTests.cs` | PhieuLuuLoTrinhTests | Lộ trình Robo phiêu lưu, tiến độ sao | 9/1 |
| `PhieuLuuNgonNguTests.cs` | PhieuLuuNgonNguTests | Robo phiêu lưu đa ngôn ngữ (gọi `python3`, trình biên dịch) | 3/4 |
| `PhieuLuuTests.cs` | PhieuLuuTests | Luật chơi `luat_choi.py` (gọi `python`/`python3`) | 5/3 |
| `QuyenMucTests.cs` | QuyenMucTests, ChuongTichHopTests | Quyền theo mục, chương tích hợp | 12/1 |
| `SapXepNhanBanBaiTests.cs` | SapXepNhanBanBaiTests | Sắp xếp, nhân bản bài (untracked) | 11/1 |
| `SoThuTuSachTests.cs` | SoThuTuSachTests | Số thứ tự sách | 2/2 |
| `SoanBaiTests.cs` | SoanBaiTests | Soạn bài (untracked) | 14/1 |
| `SqlTests.cs` | SqlTests | Chấm SQL | 4/2 |
| `ThuThachTests.cs` | ThuThachTests | Thử thách mỗi ngày | 13/0 |
| `ThuongHieuTests.cs` | ThuongHieuTests, KhoBaiDeepCodeTests, TrangTheoThuongHieuTests, PhieuLuuChoAiTests | Hai thương hiệu, kho bài DeepCode | 12/3 |
| `TienDoBaiTichHopTests.cs`, `TienDoLopTests.cs`, `TienDoTests.cs` | 3 lớp | Tiến độ bài, lớp, học sinh | 2/0, 6/0, 3/0 |
| `TroGiangTests.cs` | TroGiangServiceTests, KiemTraDapAnTests, PromptBuilderTests, KeyPoolTests, GeminiProviderTests, ChonNhaCungCapTests | Trợ giảng AI Robo (model giả) | 60/9 |

**QLĐT** (`qldt/tests/CodeDream.Api.Tests/`, toàn bộ thư mục untracked)

| File | Lớp | Nhóm | F/T |
| --- | --- | --- | --- |
| `CongLuongTests.cs` | CongLuongTests | Khoản cộng lương | 8/0 |
| `CongViecTests.cs` | CongViecTests | Công việc | 8/0 |
| `DonTuTests.cs` | DonTuTests | Đơn từ | 9/0 |
| `DriveLuuTruTests.cs` | DriveLuuTruTests | Lưu trữ Google Drive, hàng đợi | 29/3 |
| `GhiDanhNhieuTests.cs` | GhiDanhNhieuTests | Ghi danh nhiều lớp | 5/0 |
| `HocCodeClientTests.cs` | HocCodeClientTests | Client gọi web học code (đặt `TICH_HOP_HOC_CODE_KEY` trong test, `:16,39,45`) | 6/1 |
| `LichAmTests.cs` | LichAmTests | Lịch âm | 6/1 |
| `LuuFileLopTests.cs` | LuuFileLopTests | Lưu file lớp | 26/3 |
| `TraLuongTests.cs` | VietQrTests, TraLuongTests | Trả lương, mã VietQR | 17/4 |

Không có test cho phần lớn endpoint QLĐT cũ (học viên, lớp, điểm danh, học phí...) — danh sách file chỉ gồm 9 file trên.

**hoc-online** (`hoc-online/tests/CodeDream.HocOnline.Tests/`)

| File | Nhóm | F/T |
| --- | --- | --- |
| `BangTrangTests.cs` | Bảng trắng | 8/0 |
| `BatBuocThietBiTests.cs` | Bắt buộc cam/màn hình (untracked) | 17/0 |
| `ChatTests.cs` | Chat lớp | 13/1 |
| `CheDoThuTests.cs` | Chế độ thử | 13/0 |
| `DiemDanhTests.cs` | Điểm danh online | 11/1 |
| `GioiHanDangNhapTests.cs` | Giới hạn đăng nhập sai | 6/0 |
| `LichHocTests.cs` | Lịch học theo QLĐT | 11/1 |
| `LopTests.cs` | Lớp | 13/1 |
| `MaTruyCapTests.cs` | Mã truy cập LiveKit | 7/0 |
| `NhanDienApiTests.cs`, `NhanDienHopNhatTests.cs`, `NhanDienKhoTests.cs` | Giám sát AI: API, hợp nhất, kho bằng chứng | 33/2, 25/1, 13/0 |
| `PhucVuNenSanTests.cs` | Phục vụ file nén sẵn | 5/1 |
| `QldtClientTests.cs`, `QldtClientV3Tests.cs` | Client QLĐT | 8/0, 4/1 |
| `QuyenTests.cs` | Quyền | 4/1 |
| `ThietBiNguoiDayTests.cs`, `VideoXaTests.cs` | Thiết bị người dạy, video xa (untracked) | 3/0, 3/0 |
| `ThuMucLopTests.cs` | Thư mục lớp | 8/1 |
| `V3Tests.cs`, `V3SuaTests.cs` (+ phần trong `CheDoThuTests.cs`) | Bản 3: lịch, điểm danh, LiveKit giả | 10/0, 7/0 |
| `VaoLopGvTests.cs` | Giờ vào lớp của người dạy | 16/2 |

### 7.3 Kiểm thử ngoài .NET (chưa chạy trong lần đo hôm nay)

| Bộ | Công cụ | Quy mô | Điều kiện | Nguồn |
| --- | --- | --- | --- | --- |
| `hoc-online/tests/e2e/` | Node + `playwright-core 1.56.1`, Chrome thật với thiết bị giả | 56 kịch bản (1–49, 2b, 5b, 10b, 17b, 23b, 26b, 37b) trong `kich-ban.mjs` (2813 dòng); ~13–14 phút | Node 18+, Chrome, .NET, Python 3 (QLĐT giả), LiveKit đang chạy; mặc định Chrome macOS và thư mục build `/private/tmp/claude-502/v3-e2e` | `hoc-online/tests/e2e/README.md:3-29`, `hoc-online/tests/e2e/chay.mjs:20-27`, `hoc-online/tests/e2e/kich-ban.mjs:195,217-910` |
| `hoc-online/tests/qldt-gia/qldt_gia.py` | Python ≥ 3.11 `ThreadingHTTPServer` | Giả lập API QLĐT (17 đường dẫn, mục 7.5); tài khoản `gv1, gv2, admin1, hs1-3, ph1` | Khoá tích hợp `khoa-gia`, cổng mặc định 18080 | `hoc-online/tests/qldt-gia/README.md:1-47`, `hoc-online/tests/qldt-gia/qldt_gia.py:599-602` |
| `hoc-online/nhan-dien-web/test/*.test.mjs` | `node --test` | 9 file, 52 ca `test(...)` | Node | `hoc-online/nhan-dien-web/README.md:158,164` |
| `hoc-online/nhan-dien/test_phan_loai.py` | `unittest` | 2 lớp, 21 hàm `test_` | venv riêng (`requirements.txt` ghim onnxruntime 1.32.0...) | `hoc-online/nhan-dien/test_phan_loai.py:8,30,60`, `hoc-online/nhan-dien/requirements.txt:3-8` |
| `hoc-code` kiểm thử chất lượng Robo | kết quả `KiemThu/ket-qua-*.json` (gitignore) | | | `.gitignore:37` |

### 7.4 Kết quả `dotnet test` hôm nay và nguyên nhân ca hỏng hoc-code

| Dự án | Kết quả | Thời gian | Nguồn |
| --- | --- | --- | --- |
| hoc-code | Failed 68, Passed 447, Skipped 0, Total 515 | 56 s | `docs/_khao-sat/test-hoc-code.log:844` |
| QLĐT | Failed 0, Passed 201, Total 201 | 5 s | `docs/_khao-sat/test-qldt.log:20` |
| hoc-online | Failed 0, Passed 344, Total 344 | 4 s | `docs/_khao-sat/test-hoc-online.log:8` |
| Môi trường | dotnet 10.0.404, Docker 29.9.3, image `codedream-cham:1` có sẵn | | `docs/_khao-sat/test-hoc-code.log:1-2` |

Phân loại 68 ca hỏng (đếm từ log):

| Lớp test | Số ca hỏng | Lỗi trong log | Cơ chế (code test) |
| --- | --- | --- | --- |
| `PhieuLuuNgonNguTests.PhanTich_DemCauLenh_BatKhoaCuPhap` (Theory) | 35 | `JsonReaderException: The input does not contain any JSON tokens` tại `PhieuLuuNgonNguTests.cs:line 105` | Helper `Python(...)` chạy `python3` (`hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuNgonNguTests.cs:28`); `PhanTich` parse stdout thành JSON mà không kiểm mã thoát (`hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuNgonNguTests.cs:104-106`) → stdout rỗng gây lỗi parse |
| `PhieuLuuTests` (TinhHuong, BangVaCua, Print_..., TachTienTrinh_..., MoiMan_...) | 33 = 31 + 2 | 31 ca: thông điệp "Python was not found; run without arguments to install from the Microsoft Store..." ở `PhieuLuuTests.cs:line 40`; 2 ca: `IOException: The pipe is being closed` ở `PhieuLuuTests.cs:line 35` | Trên Windows test gọi `python` (`hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuTests.cs:27`), assert mã thoát 0 với stderr làm thông điệp (`:40`); khi tiến trình thoát trước lúc ghi stdin thì `Write` ném lỗi ống (`:35`) |

Kết luận có chứng cứ: thông điệp "Python was not found ... Microsoft Store" (`docs/_khao-sat/test-hoc-code.log`, 31 lần) là của bí danh ứng dụng Windows. Lệnh kiểm tra trên máy khảo sát cho thấy `python` và `python3` trỏ vào `C:\Users\SON_PC\AppData\Local\Microsoft\WindowsApps\` (bí danh Store), `py` không có. Không ca hỏng nào ở lớp khác; Docker và image chấm bài có mặt nên `HopDockerTests` không nằm trong danh sách hỏng.

Ca "đạt" nhưng thực ra không kiểm gì trên máy này (return sớm, xUnit tính là Passed, không phải Skipped):

| Điều kiện | Ảnh hưởng | Nguồn |
| --- | --- | --- |
| `CoLenh` tìm file đúng tên (`g++`, `gcc`, `javac`, `node`, `go`) trong PATH, không thêm `.exe` | Trên Windows luôn false → các ca theo trình biên dịch của Robo phiêu lưu bị bỏ qua | `hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuNgonNguTests.cs:45-52,93,188` |
| `LoiGiaiMauTests` chỉ chạy khi `CHAM_TOAN_BO=1` | Mặc định không kiểm lời giải mẫu | `hoc-code/tests/CodeDream.HocCode.Tests/LoiGiaiMauTests.cs:22` |
| `BoChayCodeTests` bỏ ngôn ngữ `CoSan = false` | Phụ thuộc máy | `hoc-code/tests/CodeDream.HocCode.Tests/BoChayCodeTests.cs:34,40,56,66,74,91` |
| `HopDockerTests` return khi không có hộp cách ly (trừ `CAN_DOCKER=1`) | Hôm nay có Docker nên có chạy | `hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:33-37` |

Máy khảo sát cũng không có `node`, `g++` (kiểm bằng `Get-Command`), nên bộ `node --test`, e2e và lệnh tải mô hình AI không chạy được tại đây.

### 7.5 API giả lập trong `qldt_gia.py` (chỉ dùng cho test, không phải route sản phẩm)

| Phương thức + đường dẫn | Nguồn |
| --- | --- |
| `POST /api/v1/auth/login` | `hoc-online/tests/qldt-gia/qldt_gia.py:441` |
| `POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online` | `hoc-online/tests/qldt-gia/qldt_gia.py:455` |
| `POST /api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop` | `hoc-online/tests/qldt-gia/qldt_gia.py:465` |
| `POST /api/v1/_thu/dat-lai`, `/_thu/buoi`, `/_thu/diem-danh`, `/_thu/don-bao-nghi`, `/_thu/loi` | `hoc-online/tests/qldt-gia/qldt_gia.py:475,480,483,502,512,516` |
| Kiểm header `X-Tich-Hop-Key` (POST ngoài đăng nhập, mọi GET) | `hoc-online/tests/qldt-gia/qldt_gia.py:449,529` |
| `GET /api/v1/_thu/diem-danh?buoi_id=`, `/_thu/gv-vao-lop?buoi_id=`, `/_thu/tong-ghi` | `hoc-online/tests/qldt-gia/qldt_gia.py:532,538,545` |
| `GET /api/v1/tich-hop/hoc-code/hoc-sinh/{id}` | `hoc-online/tests/qldt-gia/qldt_gia.py:549` |
| `GET /api/v1/tich-hop/hoc-code/nguoi-day/{id}/lop` | `hoc-online/tests/qldt-gia/qldt_gia.py:555` |
| `GET /api/v1/tich-hop/hoc-code/lop/{id}/buoi` (khoảng ≤ 62 ngày) | `hoc-online/tests/qldt-gia/qldt_gia.py:566,580` |
| `GET /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh` | `hoc-online/tests/qldt-gia/qldt_gia.py:585` |

Số route sản phẩm trong phạm vi khảo sát này: 0 (các script vận hành không khai báo route). Route giả lập test: 17.

---

## 8. Dữ liệu cá nhân và bí mật nằm trong luồng vận hành

| Vị trí | Chứa | Bảo vệ hiện có | Nguồn |
| --- | --- | --- | --- |
| Gói `codedream-chuyen-may-*.tar.gz` | Toàn bộ CSDL QLĐT (`pg_dump`), bài nộp/hỏi đáp học sinh, `.env` (JWT, mật khẩu DB, admin), API key AI, khoá tunnel | `umask 077`, cảnh báo chỉ chép USB/AirDrop/scp; **không mã hoá** | `hoc-code/trien-khai/dong-goi-tu-mac.sh:15,128` |
| Màn hình console khi chạy | Mật khẩu admin QLĐT in ra | — | `scripts/codedream.py:415-416,1109-1110`, `hoc-code/trien-khai/cai-dat-windows.ps1:140`, `hoc-code/trien-khai/cai-dat-linux.sh:122` |
| File bí mật trên Windows | Không đặt quyền (chỉ `chmod 0600` khi không phải Windows) | — | `scripts/codedream.py:109-110` |
| Khoá tích hợp ở máy chủ Linux | `/etc/codedream/qldt*.env` 0600, thư mục 0700 | root | `hoc-code/trien-khai/cai-dat-linux.sh:132-135,181-182` |
| Khoá tích hợp ở máy chủ Windows | Biến môi trường tiến trình con | — | `hoc-code/trien-khai/chay-server.ps1:66` |
| File ghi hình lớp online | Video/âm thanh học sinh | gitignore; không nằm trong gói | `hoc-online/livekit/compose.yaml:50-51`, `.gitignore:68` |
| Log | `log/*.log`, `hoc-code/trien-khai/log/*.log` không xoay vòng, không giới hạn | gitignore | `scripts/codedream.py:1080`, `hoc-code/trien-khai/chay-server.ps1:49-52` |

---

## 9. CHANGELOG, quy ước commit/nhánh

| Điều | Thực tế trong repo | Nguồn |
| --- | --- | --- |
| CHANGELOG | Chỉ có `hoc-code/CHANGELOG.md` (Keep a Changelog, SemVer); mục `[Chưa phát hành]` (Soạn bài, Đề thi, ngân hàng đề, API `GET /api/tich-hop/qldt/bai`, bộ tài liệu) và `[0.1.0] · 2026-11`. Không có CHANGELOG cho QLĐT, hoc-online | `hoc-code/CHANGELOG.md:3,5-13,15-25` |
| Tag | 0 tag | `git tag` |
| Nhánh | `main`, `gop-monorepo` (đang dùng), remote `origin/deepcode`, `origin/gop-monorepo`, `origin/main` | `git branch -a` |
| Commit | 93 commit; 0 commit theo dạng `feat:`/`fix:`...; có commit tên "1", merge nhánh cùng tên | `git log` (vd. `bdc2330 1`, `3fb55dc Merge branch 'gop-monorepo' of ...`) |
| CI | Không có `.github/`; `docs/11` ghi CI là "đề xuất, chưa thêm vào repo" | `docs/11-quy-trinh-phat-trien.md:120-124` |
| Quy trình viết | GitHub Flow, PR, Conventional Commits tiếng Việt, `dotnet format` | `docs/11-quy-trinh-phat-trien.md:13-19,35,57,108` |
| Công cụ kiểm tài liệu | `docs/cong-cu/kiem-tra-tai-lieu.cs` (untracked): MA, RTM, LIENKET, NGUON, API, CHM | `docs/cong-cu/kiem-tra-tai-lieu.cs:1-11` |

---

## 10. Code lệch README / tài liệu cũ (cho mục "Vấn đề mở")

| # | Tài liệu nói | Code làm | Nguồn tài liệu | Nguồn code |
| --- | --- | --- | --- | --- |
| 1 | `run.sh` bật "API → web QLĐT → web học code", log `<api\|web\|hoc>`, "Ctrl+C để tắt cả ba" | Bật thêm lớp học online (`online`) khi có Docker | `README.md:48-50` | `scripts/codedream.py:1052-1059,1079` |
| 2 | Solution chung gồm "web học code + test, API, Shared, Ui, Web" | Còn có hoc-online + test và QLĐT test | `README.md:108` | `CodeDream.slnx:6-9,15` |
| 3 | `.claude/launch.json` có `qldt-api`, `qldt-web`, `hoc-code` và bản `*-deepcode` | Có 10 cấu hình, thêm `hoc-code-cloudflare`, `hoc-code-thu`, `hoc-online`, `hoc-online-deepcode` | `README.md:71` | `.claude/launch.json:32,76,96,110` |
| 4 | "Hai thương hiệu chạy song song trên cùng một máy được" | Máy chủ Windows: `chay-server.ps1` tắt mọi cổng của cả hai thương hiệu, chỉ bật một | `README.md:18` | `hoc-code/trien-khai/chay-server.ps1:43-46` |
| 5 | Tác vụ Windows "bật QLĐT (8080, DeepCode 4080), web học code (3100, DeepCode 4100)"; đầu `cai-dat-windows.ps1` nói "tác vụ bật cả DeepCode" | Tác vụ gọi `chay-server.ps1` không có `-ThuongHieu` → bật một thương hiệu theo `thuong-hieu.txt`. Cùng README dòng 276 lại nói "mỗi lúc chỉ chạy một thương hiệu" | `hoc-code/README.md:252,276`, `hoc-code/trien-khai/cai-dat-windows.ps1:16-17` | `hoc-code/trien-khai/cai-dat-windows.ps1:163`, `hoc-code/trien-khai/chay-server.ps1:26-29` |
| 6 | Kế hoạch kiểm thử cũ: `dotnet test tests/CodeDream.HocCode.Tests`, CI chạy mỗi commit | Đường dẫn nay là `hoc-code/tests/...`; không có CI | `docs/08-ke-hoach-kiem-thu.md:19`, `hoc-code/README.md:481` | `CodeDream.slnx:4` |
| 7 | Quy trình: Conventional Commits, PR, tag `vX.Y.Z` | 0 commit dạng đó, 0 tag | `docs/11-quy-trinh-phat-trien.md:35,94` | `git log`, `git tag` |
| 8 | Ops cũ: "chưa có sao lưu tự động", RPO 24 giờ / RTO 4 giờ | Vẫn không có sao lưu định kỳ; RPO/RTO không có trong code | `docs/09-trien-khai-van-hanh.md:69,72` | chỉ `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-92` (thủ công) |
| 9 | Ops cũ: web học code + QLĐT API là các dịch vụ máy chủ | Nay có thêm web QLĐT (chạy `dotnet run`), hoc-online, LiveKit, Cloudflare `online.`/`livekit.` (chỉ trên Windows) | `docs/09-trien-khai-van-hanh.md:23-29` | `hoc-code/trien-khai/chay-server.ps1:75-90`, `hoc-code/trien-khai/cai-dat-windows.ps1:204-206` |
| 10 | hoc-online README: "Cloudflare Tunnel (máy Mac)", `vps/compose.yaml` nói "máy Mac của trung tâm" | Máy chủ đang chạy là Windows (`chay-server.ps1`, log trên máy này); Linux installer không có `online.`/`livekit.` | `hoc-online/README.md:155-158`, `hoc-online/livekit/vps/compose.yaml:4-5` | `hoc-code/trien-khai/cai-dat-linux.sh:236-245` |
| 11 | `codedream.py` khôi phục gói: "CSDL chỉ được nạp khi còn trống" | Hai script máy chủ `DROP DATABASE`/`dropdb` rồi nạp (ghi đè) | `README.md:101` | `hoc-code/trien-khai/cai-dat-windows.ps1:105`, `hoc-code/trien-khai/cai-dat-linux.sh:87` |
| 12 | e2e README yêu cầu Chrome ở `/Applications/...`, build ở `/private/tmp/claude-502/...` | Chỉ chạy được mặc định trên macOS; trên Windows phải đặt `CHROME`, `BUILD` | `hoc-online/tests/e2e/README.md:10,22` | `hoc-online/tests/e2e/chay.mjs:27` |
| 13 | `.gitignore` gốc: "hai file đó vẫn còn, quy tắc giống nhau" | Gốc thiếu `trien-khai/thuong-hieu.txt` (chỉ có ở `hoc-code/.gitignore`) | `.gitignore:1` | `hoc-code/.gitignore:36` |
| 14 | `CodeDream.slnx` tham chiếu `qldt/tests/CodeDream.Api.Tests` | Thư mục test QLĐT chưa được thêm vào git → clone mới sẽ build lỗi solution | `CodeDream.slnx:15` | `git status` (`?? qldt/tests/`) |

---

## 11. Con số giới hạn / thời gian chờ trong vận hành

| Con số | Ý nghĩa | Nguồn |
| --- | --- | --- |
| 3 phút | Chờ Docker Desktop mở (`codedream.py`, `chay-server.ps1`) | `scripts/codedream.py:277-281`, `hoc-code/trien-khai/chay-server.ps1:39` |
| 5 phút | Chờ Docker lúc cài Windows | `hoc-code/trien-khai/cai-dat-windows.ps1:87` |
| 2 phút | Chờ PostgreSQL compose khi không có `--wait` | `scripts/codedream.py:761-767` |
| 300 s / 180 s | Chờ API / server khác mở cổng | `scripts/codedream.py:1089` |
| 30 s | Chờ LiveKit mở 7880 | `scripts/codedream.py:343-349` |
| 15 s | Chờ server tắt êm trước khi giết | `scripts/codedream.py:1036-1046` |
| ≥ 32 ký tự | `JWT_SECRET` (cảnh báo), `LIVEKIT_API_SECRET` | `scripts/codedream.py:449-450,536` |
| 24 / 48 / 9 / 32 byte token | `PG_PASSWORD` / `JWT_SECRET` / `ADMIN_PASSWORD` / khoá tích hợp | `scripts/codedream.py:362,403-405` |
| 60 MB | Thư viện + mô hình AI trình duyệt | `scripts/codedream.py:904` |
| 5 s × 20 lần | Healthcheck PostgreSQL | `compose.yaml:20-25` |
| 1 GB | `shm_size` egress | `hoc-online/livekit/compose.yaml:43` |
| `RestartSec=5` | Dịch vụ systemd tự khởi động lại | `hoc-code/trien-khai/cai-dat-linux.sh:147-148` |
| 30 s | Mỗi lần chạy `luat_choi.py` trong test | `hoc-code/tests/CodeDream.HocCode.Tests/PhieuLuuTests.cs:39` |

---

## 12. Điều chưa rõ

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Máy chủ thật hiện chạy bằng cách nào (Windows `chay-server.ps1`, Mac `run.sh`, hay Linux systemd)? Log trên máy khảo sát thuộc `hoc-code/trien-khai/log/` (Windows) nhưng README hoc-online nói "máy Mac" | Chủ dự án / vận hành | 09-trien-khai-van-hanh, sơ đồ triển khai C4 |
| 2 | Có sao lưu CSDL QLĐT, `du-lieu/`, kho file QLĐT, file ghi hình định kỳ ngoài code không? Thời hạn giữ? | Vận hành | Rủi ro mất dữ liệu (RPO/RTO) |
| 3 | Gói chuyển máy không mã hoá: có quy định lưu/xoá gói sau khi chuyển? | Chủ dự án | Dữ liệu cá nhân học sinh |
| 4 | Thư mục `qldt/tests/` sẽ được commit không? | Lập trình viên | Build solution trên máy mới, kế hoạch kiểm thử |
| 5 | Có chủ ý để test Robo phiêu lưu cần Python thật trên máy dev Windows (gọi `python`, nhận bí danh Store)? Có muốn đánh dấu Skip thay vì return sớm? | Lập trình viên | Số liệu test "đạt" bị thổi phồng |
| 6 | Máy chủ Windows khởi động lại mà không ai đăng nhập thì server không bật (tác vụ `-AtLogOn`) — có chấp nhận? | Vận hành | Tính sẵn sàng |
| 7 | Cổng 3300 (hoc-online nghe `0.0.0.0`) và 3000/4000 không có luật tường lửa trên Windows: chủ ý? | Vận hành / bảo mật | Bề mặt tấn công mạng |
| 8 | Web QLĐT trên máy chủ chạy bằng `dotnet run` (máy chủ dev) — có kế hoạch publish bản Release? | Lập trình viên | Hiệu năng, bảo mật |
| 9 | Có quy ước commit/nhánh thật sự áp dụng không (thực tế không theo `docs/11`)? | Chủ dự án | 11-quy-trinh-phat-trien |
| 10 | Log không xoay vòng (`qldt.log` đã ~596 KB) và có thể chứa dữ liệu cá nhân: có chính sách giữ log? | Vận hành / pháp chế | NĐ 13/2023, dung lượng đĩa |
| 11 | e2e, `node --test`, `unittest` của giám sát AI được chạy ở đâu, bao lâu một lần? Không có kết quả nào trong repo hôm nay | Lập trình viên | 08-ke-hoach-kiem-thu |
| 12 | Người duyệt tài liệu, thời hạn lưu dữ liệu học sinh, thứ tự ưu tiên rủi ro, phạm vi loại trừ: chưa có trong code | Chủ dự án | Toàn bộ bộ tài liệu |
