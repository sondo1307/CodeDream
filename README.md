# CodeDream

Một repo chứa các phần mềm chạy cùng nhau:

| Thư mục | Phần mềm | Hướng dẫn riêng |
| --- | --- | --- |
| [`hoc-code/`](hoc-code/README.md) | Web học code cho học sinh, có trợ giảng AI "Robo" (ASP.NET Core) | [hoc-code/README.md](hoc-code/README.md) |
| [`hoc-online/`](hoc-online/README.md) | Lớp học online (LiveKit) gắn với QLĐT: mỗi lớp một link, đăng nhập bằng tài khoản QLĐT, bắt bật cam + chia sẻ màn hình, chat, chia nhóm, ghi hình | [hoc-online/README.md](hoc-online/README.md) |
| [`qldt/`](qldt/README.md) | Phần mềm Quản lý Đào tạo: API (PostgreSQL) + web Blazor WebAssembly + app di động | [qldt/README.md](qldt/README.md) |

Hai thương hiệu **CodeDream** và **DeepCode** dùng chung một bộ code; khác nhau chỉ ở cấu hình (cổng, tên, thư mục dữ liệu, CSDL):

| Thương hiệu | `--thuong-hieu` | Web học code | API QLĐT | Web QLĐT | CSDL | Cấu hình |
| --- | --- | --- | --- | --- | --- | --- |
| CodeDream | `codedream` (mặc định) | 3100 | 8080 | 3000 | `codedream_qldt` | `qldt/src/CodeDream.Api/.env`, `hoc-code/src/CodeDream.HocCode/api-keys.json` |
| DeepCode | `deepcode` | 4100 | 4080 | 4000 | `deepcode_qldt` | `qldt/src/CodeDream.Api/.env.deepcode`, `hoc-code/src/CodeDream.HocCode/api-keys.deepcode.json` |

Hai thương hiệu chạy song song trên cùng một máy được (khác cổng), dùng chung một PostgreSQL.

## Chạy trên máy mới (một lệnh)

Cần cài trước:

| Phần mềm | macOS | Windows | Ubuntu |
| --- | --- | --- | --- |
| git | `xcode-select --install` | `winget install Git.Git` | `sudo apt-get install -y git` |
| .NET 10 SDK | `brew install --cask dotnet-sdk` | `winget install Microsoft.DotNet.SDK.10` | [dotnet-install](https://learn.microsoft.com/dotnet/core/install/linux-scripted-manual) |
| Docker Desktop | `brew install --cask docker` | `winget install Docker.DockerDesktop` | `sudo apt-get install -y docker.io docker-compose-v2` |
| Python 3 | có sẵn | `winget install Python.Python.3.12` | có sẵn |

Rồi:

```bash
git clone <địa chỉ repo> CodeDream && cd CodeDream
./run.sh                              # CodeDream
./run.sh --thuong-hieu deepcode       # DeepCode
```

Windows (PowerShell): `.\run.ps1` (hoặc `.\run.ps1 --thuong-hieu deepcode`).

Lệnh này tự làm hết, chạy lại bao nhiêu lần cũng được:

1. Kiểm tra .NET 10 SDK và Docker (Docker Desktop chưa mở thì tự mở).
2. Tạo các file cấu hình còn thiếu, với mật khẩu và khoá ngẫu nhiên. File đã có thì giữ nguyên, chỉ báo chỗ sai.
   Lần đầu in ra **mật khẩu admin QLĐT** (tài khoản `admin`): lưu lại.
3. Bật PostgreSQL bằng Docker (`compose.yaml`, cổng 5433 để không đụng PostgreSQL cài sẵn ở 5432).
4. Build image chấm bài `codedream-cham:1` (lần đầu 5–10 phút).
5. Build cả solution `CodeDream.slnx`, rồi bật API QLĐT → web QLĐT → web học code.

Log của từng server nằm ở `log/<thương hiệu>-<api|web|hoc>.log`. **Ctrl+C** để tắt cả ba.

### Các lệnh khác

```bash
python3 scripts/codedream.py kiem-tra [--thuong-hieu deepcode]   # chỉ xem máy còn thiếu gì, không sửa gì
python3 scripts/codedream.py cai      [--thuong-hieu deepcode]   # chuẩn bị máy + build, không bật server
python3 scripts/codedream.py api|web|hoc [--thuong-hieu deepcode] # bật một server ở cửa sổ hiện tại
python3 scripts/codedream.py online [--thuong-hieu deepcode]     # lớp học online
```

`cai` còn chuẩn bị **giám sát AI** của lớp học online (bước 7): chạy `node hoc-online/nhan-dien-web/tai-mo-hinh.mjs` để tải thư viện
và mô hình vào `hoc-online/src/CodeDream.HocOnline/wwwroot/lib/` (≈ 60 MB, ghim phiên bản, kiểm sha256; chỉ tải từ npm / Hugging Face /
Google MediaPipe; cần Node.js ≥ 18). **Mọi mô hình chạy trong trình duyệt của học sinh** (kể cả máy yếu: bậc nhẹ / tự tắt); máy chủ trung tâm
không chạy mô hình nào nên không tốn thêm CPU / GPU. Hình camera và màn hình không rời máy học sinh, trừ một ảnh bằng chứng khi đã có
cảnh báo. Cảnh báo AI hiện trong bảng "Cảnh báo AI" và (mặc định) trong khung chat của lớp, chỉ người dạy thấy. Lỗi bước này chỉ cảnh báo;
lớp online vẫn chạy. Không còn sidecar Python (lệnh `nhan-dien` đã bỏ). Xem [hoc-online/README.md](hoc-online/README.md) và
[hoc-online/docs/thiet-ke.md](hoc-online/docs/thiet-ke.md) mục 40–51.

- `--db-ngoai [--db-host H --db-port P --db-user U]`: dùng PostgreSQL có sẵn thay cho Docker (chỉ khi tạo file cấu hình mới; script hỏi mật khẩu).
- `--bo-qua-image`: không build image chấm bài (web vẫn chạy, nhưng chỉ chấm được Python hoặc ngôn ngữ đã cài trên máy).
- Trong Claude Code: `.claude/launch.json` có sẵn `qldt-api`, `qldt-web`, `hoc-code` và bản `*-deepcode`.

## Những gì KHÔNG có trong git

| Thứ | Ở đâu | Làm gì |
| --- | --- | --- |
| API key AI (trả phí) | ô `ApiKey` của `Gemini` hoặc `Claude` trong `hoc-code/src/CodeDream.HocCode/api-keys.json` (DeepCode: `api-keys.deepcode.json`) | Dán key vào rồi khởi động lại web học code. Chưa có key thì Robo chạy **chế độ thử** (mock), web vẫn dùng được. |
| Mật khẩu, khoá JWT, khoá tích hợp | `.env` ở gốc (PostgreSQL), `qldt/src/CodeDream.Api/.env` / `.env.deepcode`, `api-keys*.json` | Script tự tạo ở lần chạy đầu. Khoá tích hợp `TICH_HOP_HOC_CODE_KEY` (QLĐT) phải trùng `Qldt.KhoaTichHop` (web học code): script tự điền chỗ còn trống, lệch thì báo. |
| Mô hình AI cho trình duyệt | `hoc-online/src/CodeDream.HocOnline/wwwroot/lib/` (`onnxruntime-web-*`, `mo-hinh-man-hinh-*`, `mediapipe-tasks-vision-*`) | `cai` tự tải bằng Node (idempotent, kiểm sha256). Công cụ đánh giá Python `hoc-online/nhan-dien/` (tuỳ chọn) có venv / mô hình riêng, không chạy lúc học. |
| Dữ liệu thật | CSDL QLĐT, `hoc-code/src/CodeDream.HocCode/du-lieu/` (DeepCode: `du-lieu-deepcode/`) | Chuyển từ máy cũ bằng `--goi` (bên dưới). |
| File đính kèm QLĐT | `qldt/src/CodeDream.Api/du-lieu/luu-tru/` | Chưa nằm trong gói chuyển máy: chép tay nếu có. |

## Chuyển dữ liệu từ máy cũ

Trên máy cũ (macOS, trong repo này; máy còn dùng các repo cũ cạnh nhau thì thêm `--cu <thư mục chứa các repo cũ>`):

```bash
./hoc-code/trien-khai/dong-goi-tu-mac.sh            # tạo ~/Desktop/codedream-chuyen-may-<ngày>.tar.gz
```

Gói chứa `api-keys*.json`, `du-lieu*/`, `.env*` của QLĐT và bản sao lưu CSDL của từng thương hiệu. **Gói chứa mật khẩu và khoá**: chép bằng USB/AirDrop/scp, không gửi qua chat hay email.

Trên máy mới, chỉ ở lần đầu:

```bash
./run.sh --goi ~/Downloads/codedream-chuyen-may-....tar.gz
./run.sh --thuong-hieu deepcode --goi ~/Downloads/codedream-chuyen-may-....tar.gz   # nếu gói có cả DeepCode
```

- File cấu hình đã có trên máy mới được đổi tên thành `*.truoc-goi-<thời gian>` rồi thay bằng bản trong gói. Địa chỉ và mật khẩu CSDL trong `.env` cũ được đổi theo PostgreSQL của máy mới.
- CSDL chỉ được nạp khi còn trống; đã có bảng thì script bỏ qua, không ghi đè.
- Máy chủ Linux/Windows chạy nền (tự bật cùng máy, `hoccode.uk` qua Cloudflare Tunnel, Funnel): một lệnh, xem mục **Chuyển máy chủ sang máy khác** trong [hoc-code/README.md](hoc-code/README.md#chuyển-máy-chủ-sang-máy-khác-windows-hoặc-linux).

## Cấu trúc thư mục gốc

| File | Dùng để |
| --- | --- |
| `CodeDream.slnx` | Solution chung (web học code + test, API, Shared, Ui, Web; không có app di động) |
| `global.json` | Ghim .NET SDK 10 |
| `compose.yaml` | PostgreSQL 16 cho QLĐT (volume `codedream-pg`) |
| `scripts/codedream.py` | Cài và chạy (chỉ dùng thư viện chuẩn của Python) |
| `run.sh`, `run.ps1` | `scripts/codedream.py chay` cho macOS/Linux và Windows |
