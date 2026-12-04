# CodeDream · Học code cùng Robo

Trang web dạy code cho học sinh, có trợ giảng AI "Robo". Robo gợi ý để học sinh tự sửa bài, không làm hộ. Bản thử nghiệm có 2 bài mẫu, làm được bằng Python, C++, C, Java, JavaScript, C# và Go.

> **Tài liệu dự án** (BRD, URD, SRS, ma trận phân quyền, kiến trúc, API, kiểm thử, vận hành, bảo mật, quy trình phát triển): xem [`docs/`](../docs/README.md). README này là hướng dẫn cài đặt nhanh.

## Chạy

Thư mục này là `hoc-code/` trong repo **CodeDream** (cùng `qldt/`). Cài và bật cả bộ (PostgreSQL, QLĐT API + web, web học code) bằng một lệnh ở thư mục gốc repo, xem [README gốc](../README.md):

```bash
./run.sh                          # CodeDream: QLĐT 3000/8080, học code 3100
./run.sh --thuong-hieu deepcode   # DeepCode:  QLĐT 4000/4080, học code 4100
```

Chỉ chạy riêng web học code (trong thư mục `hoc-code/`):

```bash
dotnet run --project src/CodeDream.HocCode
```

Mở <http://localhost:3100>.

### Điền API key

Lần chạy đầu tiên tự tạo file `src/CodeDream.HocCode/api-keys.json`:

```json
{
  "Gemini": {
    "ApiKey": "",
    "ModelRe": "gemini-3.1-flash-lite",
    "ModelVua": "gemini-3.8-flash",
    "ModelManh": "gemini-3.1-pro-preview"
  },
  "Claude": {
    "ApiKey": "",
    "ModelRe": "claude-haiku-5-5",
    "ModelVua": "claude-sonnet-5-5",
    "ModelManh": "claude-opus-5-5"
  }
}
```

- Chỉ điền `ApiKey` cho **một** bên; Robo dùng 3 nấc model của bên đó. Một ô có thể chứa nhiều key, cách nhau bằng dấu phẩy.
- Sửa file xong thì **khởi động lại server**. Chưa điền key thì Robo chạy **chế độ thử**.
- File này nằm trong `.gitignore`, không bị commit lên git.

**3 nấc model** — Robo chọn nấc theo loại câu:

| Nấc | Dùng cho | Mức suy nghĩ |
| --- | --- | --- |
| Rẻ (`ModelRe`) | Lỗi cú pháp; gợi ý bậc 1 (chỉ đặt câu hỏi); kiểm tra lộ đáp án | `low`; kiểm tra: `minimal` |
| Vừa (`ModelVua`) | Gợi ý bậc 2–3; chấm điểm trong bộ kiểm thử | bậc 2: `low`, bậc 3: `medium` |
| Mạnh (`ModelManh`) | Gợi ý bậc 4 (giả mã); lỗi quá thời gian | bậc 4: `medium`, quá thời gian: `high` |

- Model ở một nấc quá tải (503, hết giờ chờ) hoặc hết hạn mức (429) thì Robo lùi xuống nấc dưới: Mạnh → Vừa → Rẻ.
- Hạn mức 429 tính riêng từng model: hết hạn mức ở bản Pro không chặn bản Flash.
- Gói Gemini **miễn phí không có bản Pro** (gọi sẽ báo 429), nên với key miễn phí nấc Mạnh luôn lùi về nấc Vừa.
- Muốn mọi câu dùng một model (chỉ đổi mức suy nghĩ): đặt `"ChiaNacModel": false` trong `appsettings.json` → luôn dùng nấc Vừa.
- Có thể ghi đè model từng nấc trong `appsettings.json` (`ModelRe`, `ModelVua`, `ModelManh`); để trống thì lấy từ `api-keys.json`.

Lưu ý: gói miễn phí của Gemini dùng dữ liệu gửi lên để cải thiện sản phẩm. Chỉ test bằng code và câu hỏi mẫu, không dùng dữ liệu thật của học sinh.

Vẫn có thể đặt key qua biến môi trường `<TÊN>_API_KEYS` (ví dụ `GEMINI_API_KEYS`) hoặc `ApiKeys` trong `appsettings.json`; các nguồn được gộp lại.

### Giao diện và ngôn ngữ

Trang làm bài chia 3 cột (kéo thanh giữa các cột để đổi độ rộng):

- **Trái:** đề bài, ví dụ, và tab "Bài nộp" (lịch sử nộp lưu trên trình duyệt).
- **Giữa:** trình soạn code có tô màu cú pháp, chọn ngôn ngữ; bên dưới là khung **Test** (thêm ca test của em) và **Kết quả**. "▶ Chạy" chạy các ca trong khung Test, "☁ Nộp bài" chấm toàn bộ test.
- **Phải:** Robo trợ giảng.

| Ngôn ngữ | Chạy ở đâu | Cần cài trên máy |
| --- | --- | --- |
| Python 3 | Trình duyệt (Pyodide) | Không |
| C++17, C | Máy chủ | `g++`, `gcc` (Xcode Command Line Tools) |
| Java | Máy chủ | JDK (`javac`, `java`) |
| JavaScript | Máy chủ | Node.js |
| C# | Máy chủ | .NET 10 SDK (lần chạy đầu biên dịch mất vài giây) |
| Go | Máy chủ | Go |

Ngôn ngữ nào máy chưa cài sẽ hiện mờ trong danh sách. Thêm hoặc sửa lệnh biên dịch ở mục `ChayCode:NgonNgu` của `appsettings.json`, và thêm code mẫu cho ngôn ngữ đó trong `codeMau` của `chuong.json` mỗi chương.

> **Hộp cách ly bằng Docker (an toàn khi cho học sinh dùng qua mạng).** Dùng chung cho macOS, Windows và Linux. Có Docker đang chạy và đã build image chấm bài thì mọi bước biên dịch và chạy code học sinh nằm trong container (`ChayCode/HopDocker.cs`, image `trien-khai/docker/Dockerfile` có đủ 7 ngôn ngữ):
>
> - **Container biên dịch:** không có mạng, chỉ thấy thư mục bài làm và volume cache trình biên dịch (`codedream-cache`). Không thấy file nào của máy chủ (kể cả kiểu `#include "/Users/.../api-keys.json"`). Xong là xoá.
> - **Container chạy bài:** không có mạng, ổ gốc và thư mục bài làm chỉ đọc, `/tmp` 16 MB, giới hạn RAM (`MbBoNhoToiDa`, mặc định 1024 MB), 1 CPU, 64 tiến trình (fork bomb dừng ở đó), không quyền đặc biệt. Mỗi test có `timeout` (`GiayChayToiDa`). Xong là xoá.
> - **Bộ chấm riêng** (bài nhiều đáp án) cũng chạy trong container, nên máy chủ không cần cài Python.
>
> Cài một lần: Docker Desktop (macOS, Windows) hoặc `docker.io` (Linux), rồi chạy `docker build -t codedream-cham:1 trien-khai/docker`. Khi có Docker, người đã đăng nhập ở máy khác chạy và nộp được. Chưa có Docker (hoặc `"CachLy": "khong"`) thì code chạy thẳng trên máy và chỉ chính máy chủ (localhost) được chạy hay nộp. Kiểm tra bằng `CAN_DOCKER=1 dotnet test --filter HopDocker`: đọc trộm file, ghi file, mạng, fork bomb, ngốn RAM đều phải bị chặn, và 7 ngôn ngữ phải chạy đúng.

### Cho học sinh ở xa vào học (Tailscale, Cloudflare)

Web chỉ mở cho **chính máy chủ và các máy trong mạng riêng Tailscale** (`LienKet/LocMang.cs`, cấu hình `"TruyCap": { "ChiTailscale": true }`). Máy cùng Wi‑Fi hay ngoài Internet đều bị từ chối, dù web nghe ở mọi địa chỉ (`"Urls": "http://0.0.0.0:3100"`). Tailscale miễn phí cho nhóm nhỏ. Có hai cách cho học sinh vào:

| | **Funnel** | **Cloudflare Tunnel** (nhanh nhất) | **Share máy** |
|---|---|---|---|
| Học sinh cần | Chỉ trình duyệt | Chỉ trình duyệt | Cài Tailscale, có tài khoản Google/Microsoft… (email) |
| Địa chỉ | `https://<máy>.<tailnet>.ts.net` | `https://codedream.hoccode.uk`, `https://deepcode.hoccode.uk` | `http://100.x.y.z:3100` |
| Trung tâm cần | Tài khoản Tailscale | Tài khoản Cloudflare + một tên miền | Tài khoản Tailscale |
| Ai tới được trang đăng nhập | Cả Internet (chỉ tài khoản QLĐT mới vào được) | Cả Internet | Chỉ máy được share |

Đo ngày 21/11/2026 từ máy chủ ở Việt Nam (mạng nhà, NAT hai lớp), tải trang đăng nhập: Funnel trung bình 2,9 giây (chậm nhất 4,6 giây), Cloudflare Tunnel 0,35 giây. Funnel chậm vì đi vòng qua máy trung gian của Tailscale (Singapore) và HTTPS được giải mã trên chính máy chủ; Cloudflare xử lý HTTPS ngay ở máy chủ gần học sinh.

Với cả hai đường, file js/css được gọi qua `/v/<phiên bản>/...` và trình duyệt giữ một năm (`TrangTheoThuongHieu.GanPhienBan`). Lần mở sau chỉ còn trang HTML phải hỏi máy chủ. Sửa file js/css nào thì phiên bản đổi, học sinh nhận bản mới ngay.

#### Cách 1: Tailscale Funnel (không cần email, không cài gì)

Funnel đưa web ra Internet qua HTTPS của Tailscale. Học sinh mở link bằng máy tính, tablet hay điện thoại của gia đình, đăng nhập bằng **tài khoản QLĐT do thầy cô cấp**.

- **Máy chủ Windows / Linux:** thêm `-Funnel` (Windows) hoặc `--funnel` (Linux) khi chạy script cài đặt ở mục [Chuyển máy chủ sang máy khác](#chuyển-máy-chủ-sang-máy-khác-windows-hoặc-linux). Script tự bật Funnel, cho web nhận Funnel và in ra địa chỉ gửi học sinh.
- **Máy chủ Mac (chạy bằng `./run.sh`):**
  ```bash
  TruyCap__ChoFunnel=true ./run.sh
  ```
  rồi ở cửa sổ khác:
  ```bash
  tailscale funnel --bg 3100
  ```
  Xem địa chỉ bằng `tailscale funnel status`. Tắt: `tailscale funnel reset`.

Lần đầu tailnet chưa bật Funnel thì lệnh in ra link *"Funnel is not enabled"*: mở link bằng tài khoản admin Tailscale của trung tâm, bấm đồng ý (một lần cho cả tailnet).

An toàn khi bật Funnel:
- Funnel chuyển yêu cầu vào web qua `127.0.0.1`. Web đọc IP thật của học sinh từ header Tailscale gửi kèm (`LocMang.IpThat`), nên học sinh ở ngoài **không** bị coi là chính máy chủ: code chỉ chạy trong hộp cách ly, và đăng nhập sai bị khoá theo từng IP (một em gõ sai không khoá cả lớp).
- Web chỉ nhận Funnel khi bật `"TruyCap:ChoFunnel": true` (script tự đặt qua biến môi trường `TruyCap__ChoFunnel`). Mặc định là `false`: lỡ bật Funnel thì người ngoài chỉ thấy "chưa mở cho Internet".
- Ai cũng mở được trang đăng nhập, nên mật khẩu học sinh phải khó đoán (không dùng `123456`, ngày sinh…).
- Nút "Về QLĐT" trỏ tới `localhost:3000`, học sinh ở xa không dùng được.

#### Cách 2: Cloudflare Tunnel (không cần email, nhanh hơn Funnel)

Máy chủ chạy `cloudflared` để mở một đường hầm ra Cloudflare. Không cần mở cổng trên router, không cần IP tĩnh. Web đọc IP thật của học sinh từ header `CF-Connecting-IP` (Cloudflare tự ghi đè, người dùng không giả được) và chỉ nhận đường này khi bật `"TruyCap:ChoCloudflare": true`.

1. **Cài `cloudflared`:** macOS `brew install cloudflared`, Windows `winget install Cloudflare.cloudflared`, Linux xem [trang tải chính thức](https://developers.cloudflare.com/cloudflare-one/connections/connect-networks/downloads/). Hoặc tải bản `cloudflared-<hệ>-<chip>` ở [github.com/cloudflare/cloudflared/releases](https://github.com/cloudflare/cloudflared/releases).
2. **Bật server cho phép Cloudflare:**
   ```bash
   TruyCap__ChoCloudflare=true ./run.sh
   ```
   Cùng lúc dùng cả Funnel thì thêm `TruyCap__ChoFunnel=true` vào trước.
3. **Thử nhanh (không cần tài khoản):**
   ```bash
   cloudflared tunnel --url http://127.0.0.1:3100
   ```
   Lệnh in ra địa chỉ dạng `https://<bốn-từ-ngẫu-nhiên>.trycloudflare.com`. Địa chỉ này **đổi mỗi lần chạy lại**, chỉ để thử, không gửi cho học sinh.
4. **Dùng lâu dài (địa chỉ cố định):** cần tài khoản Cloudflare (miễn phí) và một tên miền đã chuyển DNS sang Cloudflare.
   ```bash
   cloudflared tunnel login
   ```
   ```bash
   cloudflared tunnel create hoc-code
   ```
   ```bash
   cloudflared tunnel route dns hoc-code hoc.<tên-miền>
   ```
   ```bash
   cloudflared tunnel run --url http://127.0.0.1:3100 hoc-code
   ```
   Lệnh đầu mở trình duyệt để chọn tên miền. Muốn tunnel tự bật khi khởi động máy thì chạy `sudo cloudflared service install` (macOS/Linux) hoặc `cloudflared service install` trong PowerShell admin (Windows), theo hướng dẫn của Cloudflare.

Tunnel `hoc-code` cho `hoccode.uk` đã tạo sẵn (bước 4 làm một lần). Chuyển sang máy chủ khác thì không làm lại: gói chuyển máy mang theo khoá tunnel, script cài đặt có `-Cloudflare` / `--cloudflare` tự dựng lại, xem [Chuyển máy chủ sang máy khác](#chuyển-máy-chủ-sang-máy-khác-windows-hoặc-linux).

Trên macOS, `cloudflared service install` tạo file `~/Library/LaunchAgents/com.cloudflare.cloudflared.plist` **thiếu tham số `tunnel run`**, nên dịch vụ báo lỗi và tự tắt. Sửa bằng:
```bash
plutil -replace ProgramArguments -json '["'"$(command -v cloudflared)"'","tunnel","--no-autoupdate","--config","'"$HOME"'/.cloudflared/config.yml","run"]' ~/Library/LaunchAgents/com.cloudflare.cloudflared.plist
```
rồi `launchctl unload` và `launchctl load` lại file đó.

#### Cách 3: Share máy (học sinh có tài khoản Tailscale)

1. **Máy chủ:** cài Tailscale (App Store hoặc tailscale.com/download), đăng nhập bằng tài khoản của trung tâm. Xem địa chỉ của máy bằng menu Tailscale → "This device" (dạng `100.x.y.z`).
2. **Mời học sinh:** trong trang quản trị (login.tailscale.com/admin/machines), ở dòng máy chủ chọn "Share…" rồi gửi link cho học sinh. Học sinh chỉ thấy đúng máy này, không thấy máy khác của trung tâm.
3. **Máy học sinh:** cài Tailscale, đăng nhập bằng tài khoản của em (Google, Microsoft…), mở link mời để nhận máy, rồi vào `http://100.x.y.z:3100` và đăng nhập bằng tài khoản QLĐT.
4. **Máy chủ phải luôn chạy:** web học code và QLĐT (cổng 8080) phải đang chạy, máy không được ngủ (`caffeinate -dis`).

Code học sinh chạy trong hộp cách ly (phần trên), nên học sinh qua Tailscale chạy và nộp bài được mà không đụng tới máy chủ. Thôi chia sẻ cho học sinh nào thì bỏ share máy đó trong trang quản trị Tailscale.


### Chuyển máy chủ sang máy khác (Windows hoặc Linux)

Cả bộ (QLĐT, web học code, Cloudflare Tunnel `hoccode.uk`, Funnel) dựng lại trên máy mới bằng **một lệnh**. Code học sinh chạy trong Docker, PostgreSQL cài thẳng trên máy.

**Đang dùng (cập nhật 22/11/2026):**
- Tên miền `hoccode.uk`, mua ở NameSilo (gia hạn khoảng 6,5 USD/năm, đã bật tự gia hạn), DNS ở Cloudflare (gói Free).
- Cloudflare Tunnel tên `hoc-code`, chạy trên máy chủ, có các địa chỉ sau (bản ghi DNS đã tạo sẵn trên Cloudflare):

  | Địa chỉ | Vào | Cổng trên máy chủ |
  |---|---|---|
  | `https://codedream.hoccode.uk` | Web học code CodeDream | 3100 |
  | `https://deepcode.hoccode.uk` | Web học code DeepCode (khi gói có dữ liệu DeepCode) | 4100 |
  | `https://hoccode.uk` | Giống `codedream.hoccode.uk` | 3100 |
  | `https://qldt.hoccode.uk` | Web quản lý đào tạo CodeDream; riêng `/api/` vào API QLĐT (8080) | 3000 (`/api/` → 8080) |
- Funnel dự phòng: `https://<tên-máy>.<tailnet>.ts.net`, đổi theo tên máy chủ.

#### Bước 1: trên máy cũ, đóng gói rồi tắt hết

```bash
./hoc-code/trien-khai/dong-goi-tu-mac.sh
```

Gói (`~/Desktop/codedream-chuyen-may-<ngày>.tar.gz`) chứa những thứ không có trong git:
- khoá AI và khoá tích hợp (`api-keys*.json`), dữ liệu bài nộp và hỏi đáp (`du-lieu*`)
- cấu hình QLĐT (`qldt/src/CodeDream.Api/.env*`) và bản sao lưu cơ sở dữ liệu (`pg_dump`, cả DeepCode nếu có)
- **khoá Cloudflare Tunnel** (`~/.cloudflared`: `cert.pem`, file khoá của tunnel, tên miền). Nhờ vậy máy mới dùng lại đúng tunnel `hoc-code`, `hoccode.uk` không phải cấu hình lại.

Gói chứa mật khẩu và khoá: **chép bằng USB**, không gửi qua chat hay email. Máy còn bố cục hai repo cũ thì thêm `--cu <thư mục chứa CodeDream-QLDT>`.

Sau khi đóng gói, **tắt hết trên máy cũ**. Một tunnel chỉ được chạy ở một máy: nếu hai máy cùng chạy, Cloudflare chia học sinh ngẫu nhiên vào hai máy có dữ liệu khác nhau.
- Mac: tắt server (`Ctrl+C` ở cửa sổ `./run.sh`), rồi:
  ```bash
  launchctl unload ~/Library/LaunchAgents/com.cloudflare.cloudflared.plist
  ```
  ```bash
  tailscale funnel reset
  ```
- Windows: `Unregister-ScheduledTask -TaskName "CodeDream server"`, rồi tắt `cloudflared` trong Task Manager.
- Linux: `sudo systemctl disable --now codedream-tunnel codedream-hoc-code codedream-qldt`.

#### Bước 2: trên máy mới, clone repo và chạy script cài đặt

**Windows 10/11:** mở PowerShell bằng **Run as administrator**.
```powershell
git clone https://github.com/sondo1307/CodeDream.git C:\codedream\CodeDream
```
```powershell
Set-ExecutionPolicy -Scope Process Bypass
```
```powershell
C:\codedream\CodeDream\hoc-code\trien-khai\cai-dat-windows.ps1 -Goi C:\duong-dan\codedream-chuyen-may-XXXX.tar.gz -Cloudflare -Funnel
```

**Ubuntu 22.04/24.04 (máy thật, máy ảo, WSL2):** chạy bằng người dùng thường có `sudo`.
```bash
git clone https://github.com/sondo1307/CodeDream.git ~/codedream/CodeDream
```
```bash
~/codedream/CodeDream/hoc-code/trien-khai/cai-dat-linux.sh --goi ~/codedream-chuyen-may-XXXX.tar.gz --cloudflare --funnel
```

Chọn tham số:
| Tham số | Học sinh vào bằng | Bỏ đi khi |
|---|---|---|
| `-Cloudflare` / `--cloudflare` | `https://codedream.hoccode.uk`, `https://deepcode.hoccode.uk` (nhanh, khuyên dùng) | Gói không có khoá tunnel |
| `-Funnel` / `--funnel` | `https://<máy>.<tailnet>.ts.net` (dự phòng, chậm hơn) | Không cần đường dự phòng |
| (không có cả hai) | Chỉ máy được Share trong Tailscale | |

Script làm hết những việc sau:
- Cài phần mềm: .NET 10, Git, Docker, PostgreSQL 16, Tailscale; có `-Cloudflare` thì cài thêm `cloudflared` (Windows: `winget`, Linux: `apt` và kho chính thức của Cloudflare).
- Build image chấm bài, nạp lại cơ sở dữ liệu và dữ liệu bài nộp từ gói.
- Khôi phục khoá tunnel (Windows: `%USERPROFILE%\.cloudflared`, Linux: `/etc/cloudflared`, chỉ root đọc được) và tạo `config.yml`: `hoccode.uk`, `codedream.hoccode.uk` vào cổng 3100, `deepcode.hoccode.uk` vào cổng 4100, `qldt.hoccode.uk` vào web QLĐT 3000 (riêng `/api/` vào 8080).
- Tạo phần tự bật cùng máy, cho cả CodeDream và (nếu gói có) DeepCode:
  - Windows: tác vụ **CodeDream server** bật QLĐT (8080, DeepCode 4080), web học code (3100, DeepCode 4100) và `cloudflared` mỗi khi đăng nhập Windows (`trien-khai/chay-server.ps1`, log ở `trien-khai/log`).
  - Linux: dịch vụ systemd `codedream-qldt`, `codedream-hoc-code`, `codedream-qldt-deepcode`, `codedream-hoc-code-deepcode`, `codedream-tunnel`, tự bật khi khởi động máy.
- Cho web nhận đường đã chọn (`TruyCap__ChoCloudflare`, `TruyCap__ChoFunnel`). Đường nào không chọn thì web tự chặn.
- Đặt tường lửa (cổng 3100 chỉ mở cho Tailscale; tunnel và Funnel đi đường ra nên không cần mở cổng), đăng nhập Tailscale, bật Funnel nếu có `-Funnel`.
- Thử mở web qua từng đường và in **địa chỉ gửi học sinh**.

Lần đầu Docker Desktop trên Windows có thể đòi bật WSL2 và khởi động lại máy. Làm theo rồi chạy lại script (lần chạy lại **bỏ `-Goi`** để không nạp đè dữ liệu, giữ nguyên `-Cloudflare -Funnel`).

#### Bước 3: kiểm tra

1. Bằng điện thoại **dùng 4G** (không dùng Wi‑Fi ở máy chủ), mở `https://codedream.hoccode.uk` (phải thấy **"Đăng nhập · CodeDream"**) và `https://deepcode.hoccode.uk` (phải thấy **"Đăng nhập · DeepCode"**).
2. Kiểm tra hộp cách ly:
   - Windows: `$env:CAN_DOCKER='1'; dotnet test --filter HopDocker` trong `hoc-code`
   - Linux: `CAN_DOCKER=1 sg docker -c "dotnet test --filter HopDocker"` trong `hoc-code`

   Mọi test phải đạt.
3. Đặt máy chủ **không ngủ** khi cắm sạc. Windows: Settings → System → Power → Screen and sleep → When plugged in: Never.

#### Đổi sau khi đã cài

Chạy lại script cài đặt, **không có `-Goi`/`--goi`**, thêm hoặc bỏ `-Cloudflare`/`--cloudflare` và `-Funnel`/`--funnel`.

Funnel chỉ dùng cho web CodeDream (cổng 3100). Học sinh DeepCode vào qua `https://deepcode.hoccode.uk`.

**Windows: mỗi lúc chỉ chạy một thương hiệu.** `chay-server.ps1` bật web QLĐT, API QLĐT và web học code của một thương hiệu, tắt thương hiệu kia:

| Thương hiệu | Web QLĐT | API QLĐT | Web học code |
|---|---|---|---|
| `codedream` (mặc định) | 3000 | 8080 | 3100, `https://codedream.hoccode.uk` |
| `deepcode` | 4000 | 4080 | 4100, `https://deepcode.hoccode.uk` |

Đổi thương hiệu (PowerShell thường, không cần admin; thêm `-Funnel` nếu máy dùng Funnel):
```powershell
powershell -ExecutionPolicy Bypass -File C:\codedream\CodeDream\hoc-code\trien-khai\chay-server.ps1 -ThuongHieu deepcode -Cloudflare
```
Lựa chọn được ghi vào `trien-khai\thuong-hieu.txt`, nên tác vụ **CodeDream server** khi đăng nhập Windows bật lại đúng thương hiệu đó. Tên miền của thương hiệu đang tắt báo lỗi 502.

Muốn thêm tên con khác (ví dụ cho một thương hiệu mới): tạo bản ghi DNS trỏ vào tunnel bằng `cloudflared tunnel route dns hoc-code <tên>.hoccode.uk` (trên máy có `cert.pem`), rồi thêm dòng `hostname` tương ứng vào phần tạo `config.yml` trong hai script cài đặt.

#### Sự cố hay gặp với `hoccode.uk`

| Thấy gì | Nguyên nhân | Cách sửa |
|---|---|---|
| Trang "Loading" hoặc trang quảng cáo ParkLogic | DNS của mạng đó còn nhớ địa chỉ cũ của NameSilo | Đặt DNS máy (hoặc router) thành `1.1.1.1`, `8.8.8.8`; hoặc chờ tối đa 48 giờ |
| `ERR_SSL_VERSION_OR_CIPHER_MISMATCH` | Cloudflare chưa cấp xong chứng chỉ HTTPS | Chờ. Xem trạng thái ở Cloudflare → `hoccode.uk` → SSL/TLS → Edge Certificates (phải là **Active**) |
| Lỗi 1033 của Cloudflare | Tunnel không chạy trên máy chủ nào | Bật lại server: Windows chạy `chay-server.ps1 -Cloudflare`, Linux `sudo systemctl restart codedream-tunnel` |
| "Web học code … chưa mở cho Internet" | Web chạy mà không bật `ChoCloudflare` | Chạy lại script cài đặt có `-Cloudflare` / `--cloudflare` |
| Lỗi 502 / 504 | Tunnel chạy nhưng web học code (cổng 3100) đã tắt | Xem log web học code, bật lại server |

Khi chứng chỉ HTTPS đã Active, bật **Always Use HTTPS** (Cloudflare → `hoccode.uk` → SSL/TLS → Edge Certificates) để mọi truy cập `http://` tự chuyển sang `https://`, mật khẩu học sinh luôn được mã hoá.

## Bài theo chương (lấy từ oj.codedream)

Mọi bài trên web được xếp theo chương trong `Data/chuong/<id>/` (2 bài làm quen lúc đầu đã chuyển sang `KiemThu/bai-kiem-thu.json`, chỉ bộ kiểm thử Robo dùng):

- `chuong.json`: tên chương, code mẫu chung cho 7 ngôn ngữ, khái niệm chưa dạy (Robo không dùng).
- `bai/<id>.json`: đề (markdown, có bảng), mã bài gốc trên OJ, số sao, ví dụ công khai (`tests`), cách so đáp án (`soSanh`): `token` so từng từ; `so-thuc` cho lệch ≤ 1e-6; `dong` so từng dòng, bỏ dấu cách cuối dòng (bài vẽ hình); `kiem-tra` dùng bộ chấm riêng.
- `test-an/<id>.json.gz`: test ẩn (nén gzip, máy chủ chỉ đọc khi có người nộp bài đó; số test ghi ở `test-an/_so-luong.json`). Không hiện trong đề; chỉ trả về cùng kết quả sau khi nộp. Cũng đọc được file `.json` chưa nén.
- `kiem-tra/<id>.py` (bài nhiều đáp án đúng): chạy `python3 -I kiem-tra/<id>.py <đầu vào> <đầu ra của em> <đáp án>`, thoát mã 0 là đúng.

Hiện có **1108 bài**, chia 42 chương:

- *Toán và Python* (254 bài, 10 chương, xếp đầu danh sách): Phần A (Toán học) chương 1–3, Phần B (Lập trình Python) chương 1–6, và 36 bài **Đề kiểm tra** (cuối khoá 1, kiểm tra chương 1–3, cuối khoá 2, mỗi kỳ 2 mã đề). Đề bài sách chép từ sách; đề kiểm tra lấy từ nhóm *Code Dream KHBD - Toán và Python* trên OJ. Chỗ nào sách tự mâu thuẫn (ví dụ ngược với đề) thì đề trên web sửa theo đáp án của OJ. Danh sách các chỗ đã sửa (và 4 chỗ thầy cô cần xác nhận) ở `NguonBai/toan-va-python-ghi-chu.md`.
- *Tuyển tập bài tập lập trình C++ Newbie & Basic* (667 bài, 17 chương): Newbie chương 1–6, Basic chương 1–10 và Đề thi HSG THCS 2023-2024. Đề chép từ sách.
- *SQL · Cơ sở dữ liệu* (187 bài, 15 chương, MySQL): theo giáo án CSDL của trung tâm (buổi 3–18, xem phần **Khoá SQL** bên dưới).

- Test lấy từ trang kết quả chấm trên oj.codedream. Test bị OJ cắt bớt khi hiển thị thì bỏ.
- Bài có dưới 5 test OJ dùng được (gồm cả đề HSG, vì OJ đọc file nên không hiện test) thì thêm test tự sinh.
- Mọi test đều được kiểm lại bằng lời giải mẫu.
- Lời giải mẫu (Python) và bộ sinh test để ở `NguonBai/<chương>/loigiai|sinh/<MÃ>.py` (sách Toán và Python: `<mã bài thường>.py`), ngoài web; Robo không đọc.
- Một số bài trên OJ ẩn test (phần lớn đề kiểm tra Toán và Python): lời giải mẫu vẫn được OJ chấm đúng hết, và test ẩn trên web là test tự sinh.

Kiểm lại toàn bộ (vài phút) bằng lệnh `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau`. Lệnh này nộp lời giải mẫu của mọi bài qua bộ chấm máy chủ, và mọi test phải AC.

**Nộp bài** (mọi bài): máy chủ chạy code với ví dụ + test ẩn (cả Python, chạy bằng `python3` trên máy chủ) qua `POST /api/nop` và trả kết quả từng test kèm đầu vào, đáp án và đầu ra của em, giống trang kết quả chấm của oj.codedream. Ô nào dài quá 2000 ký tự thì cắt bớt và thêm `...` (`ChamBai.KyTuHienToiDa`); Robo chỉ nhận 300 ký tự đầu. Như `/api/chay`, code chạy trong hộp cách ly (xem phần trên). Nút **Chạy** vẫn chạy ví dụ và ca test em tự thêm.

**Tiến độ của học viên.** Mỗi lần nộp, máy chủ lưu kết quả và code theo tài khoản vào `du-lieu/bai-nop/<userId>.jsonl`: mỗi lần nộp ghi thêm một dòng, không ghi đè; thư mục này không đưa lên git. Kết quả do máy chủ chấm, nên học sinh không tự sửa được trạng thái. Trạng thái từng bài:

- **Hoàn thành**: có ít nhất một lần nộp đúng hết.
- **Làm sai**: đã nộp nhưng chưa lần nào đúng hết.
- **Chưa làm**: chưa nộp lần nào.

Trang chủ liệt kê bài theo chương dạng bảng: trạng thái (vòng tròn trống, ✓ xanh, ✗ đỏ), tên bài, độ khó 1–5 sao; mỗi chương ghi số bài hoàn thành, có bộ lọc theo trạng thái. Bài đã hoàn thành có dấu ✓ cạnh tên đề và trong danh sách chọn bài ở trên cùng. Tab **Bài nộp** ở trang làm bài liệt kê mọi lần nộp (kết quả, số test đúng, ngôn ngữ, thời gian, lúc nộp) và bấm **Xem code** để mở lại code. API: `GET /api/tien-do` trả trạng thái các bài đã nộp; `GET /api/bai-nop/{baiId}` trả lịch sử nộp một bài. Nút **Chạy** chỉ chạy thử, không lưu vào tiến độ.

## Hệ thống DeepCode (cổng 4000 / 4100)

CodeDream và DeepCode dùng **chung mã nguồn trong cùng repo**, chỉ khác cấu hình (xem [ADR-0007](../docs/adr/0007-web-deepcode-cung-ma-nguon.md)). Không còn nhánh `deepcode` hay worktree riêng.

| | CodeDream | DeepCode |
| --- | --- | --- |
| QLĐT (web / API) | `qldt/`: 3000 / 8080, CSDL `codedream_qldt`, `qldt/src/CodeDream.Api/.env` | `qldt/`: 4000 / 4080, CSDL `deepcode_qldt`, `qldt/src/CodeDream.Api/.env.deepcode` |
| Web học code | `hoc-code/`: 3100 (`appsettings.json`) | `hoc-code/`: 4100 (`--environment DeepCode` → `appsettings.DeepCode.json`) |
| Khoá | `src/CodeDream.HocCode/api-keys.json` | `src/CodeDream.HocCode/api-keys.deepcode.json` |
| Dữ liệu | `src/CodeDream.HocCode/du-lieu/` | `src/CodeDream.HocCode/du-lieu-deepcode/` |

Cài và bật cả bộ DeepCode (tạo file cấu hình còn thiếu, đồng bộ khoá tích hợp), ở thư mục gốc repo:

```bash
./run.sh --thuong-hieu deepcode                       # = python3 scripts/codedream.py chay --thuong-hieu deepcode
```

Chỉ chạy riêng web học code DeepCode (trong `hoc-code/`):

```bash
dotnet run --project src/CodeDream.HocCode --no-launch-profile -- --environment DeepCode
```

Lệnh cũ `python3 hoc-code/trien-khai/deepcode-may-moi.py [--chay]` vẫn dùng được, nay chỉ gọi `scripts/codedream.py`.

- **Khoá:** `src/CodeDream.HocCode/api-keys.deepcode.json` (không commit) chứa API key AI và khoá tích hợp. Giá trị khoá tích hợp phải trùng với `TICH_HOP_HOC_CODE_KEY` trong `qldt/src/CodeDream.Api/.env.deepcode`.
- **Bài:** 278 bài theo 24 buổi, số bài 1–278. Mỗi buổi có 6 bài Coding của sách và các bài luyện thêm lấy từ kho DCCD.
- **Nguồn bài:** `NguonBai/deepcode/`.
  - `de-sach.json`: đề bài.
  - `loigiai/`: lời giải theo Phụ lục A của sách.
  - `sinh/`: bộ sinh test ẩn.
  - `doc-lap/`: lời giải viết độc lập để đối chiếu.
- **Sửa đề hoặc test:**
  1. Chạy `python3 NguonBai/deepcode/cong-cu/kiem_bai.py --buoi N` để kiểm tra.
  2. Chạy `python3 NguonBai/deepcode/cong-cu/tao_data.py` để dựng lại `DataDeepCode/`.
  3. Chạy `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau` để kiểm lời giải mẫu qua bộ chấm thật.

## Khoá SQL (MySQL)

187 bài kiểu HackerRank theo giáo án CSDL của trung tâm (Google Drive "Giáo án CSDL", buổi 3–18):

| Chương | Nội dung | Bài |
| --- | --- | --- |
| 1 | Tạo bảng (DDL): kiểu dữ liệu, khoá chính, khoá ngoại, NOT NULL, UNIQUE, CHECK, ALTER, DROP | 10 |
| 2 | Thêm, sửa, xoá dữ liệu (DML) | 10 |
| 3 | Truy vấn một bảng: chọn/chiếu, AS, WHERE, NULL, DISTINCT, ORDER BY, LIMIT | 18 |
| 4 | Nối bảng (JOIN) | 14 |
| 5 | LEFT JOIN và SELF JOIN | 12 |
| 6 | Truy vấn con và phép chia | 14 |
| 7 | GROUP BY và hàm gộp | 16 |
| 8 | Xử lý chuỗi và CASE | 12 |
| 9 | Ngày giờ | 12 |
| 10 | UNION, IN, LIKE, BETWEEN và bảng dẫn xuất | 12 |
| 11 | Thiết kế CSDL: bản số, thực thể yếu, chuyên biệt hoá | 10 |
| 12 | Chuẩn hoá và phụ thuộc hàm | 10 |
| 13 | Ôn tập tổng hợp | 16 |
| 14 | Nâng cao (ngoài giáo án): CTE, CTE đệ quy, hàm cửa sổ | 14 |
| 15 | Thám tử SQL: vụ mất sách quý (chuỗi bài theo một vụ án) | 7 |

**Máy chấm.** Web tự bật một MySQL riêng (`/usr/local/mysql`, Homebrew hoặc PATH), dữ liệu ở `du-lieu/mysql/` (không đưa lên git), chỉ nghe `127.0.0.1:3398`; mật khẩu quản trị ngẫu nhiên lưu ở `du-lieu/mysql/mat-khau-quan-tri.txt`. Dùng MySQL có sẵn thì điền `Sql:ChuoiKetNoiQuanTri` trong `appsettings.json`. Mỗi lần chạy, web tạo một tài khoản MySQL tạm chỉ thấy đúng một CSDL rồi xoá:

- Bài truy vấn: chỉ được `SELECT` trên CSDL mẫu `mau_<tên>` (nạp một lần từ `Data/sql/csdl/<tên>.sql`).
- Bài thay đổi dữ liệu/cấu trúc (test có `@kiemtra`): chạy trên bản sao tạm `t_xxx`, sau đó máy chấm chạy câu kiểm tra (thường đọc lại bảng hoặc `information_schema`) và so kết quả của câu đó.
- Mỗi câu lệnh tối đa 3 giây (`Sql:GiayChayToiDa`), tối đa 5000 dòng kết quả. `CURDATE()`/`NOW()` luôn là `2025-11-20 09:00:00` (`Sql:HomNay`) để đáp án không đổi theo ngày chấm.
- Học sinh không đọc được CSDL ẩn hay bài của bạn khác, không có quyền FILE. Vì vậy học sinh ở máy khác chạy/nộp bài SQL được ngay cả khi máy chủ chưa có hộp cách ly Docker.
- `USE ...;` và `CREATE DATABASE ...;` trong bài của em được bỏ qua (máy chấm đã chọn sẵn CSDL).

**So kết quả** (`soSanh`): `bang` (thứ tự dòng tuỳ ý) hoặc `bang-thu-tu` (đề yêu cầu sắp xếp). Không so tên cột; so số cột, thứ tự cột và giá trị từng ô; số so theo giá trị (`45000` = `45000.00`). Đầu vào của mỗi test là dòng `@csdl <tên>` (và `@kiemtra <câu SELECT>`).

**CSDL** (`Data/sql/csdl/`): `thuvien` (đúng như giáo án), `cuahang` (bán hàng, kiểu classicmodels nhưng dữ liệu tự soạn), `truonghoc`, `phang` (bảng chưa chuẩn hoá), `thamtu` (vụ án), `trong` (rỗng, cho bài DDL). Tên không có `_an` là CSDL công khai: học sinh xem cấu trúc + dữ liệu ngay trong đề. Các bản `<tên>_an1..4` cùng cấu trúc, dữ liệu khác (NULL, hoà, giá trị đúng biên, dòng không nối được, mã đổi...) để bắt bài làm sai hoặc chép cứng kết quả; chỉ dùng khi nộp bài, nút Chạy không chạy được trên chúng. Mô tả từng bảng/cột và bẫy dữ liệu: `NguonBai/sql-csdl/README-*.md`; script sinh dữ liệu: `NguonBai/sql-csdl/sinh/`.

**Trang làm bài SQL**: đề hiện cấu trúc và dữ liệu CSDL công khai, ví dụ hiện bảng kết quả mong đợi; kết quả chạy hiện dạng bảng, dòng lệch tô đỏ; trình soạn gợi ý tên bảng, cột và hàm MySQL (giải thích tiếng Việt); lỗi MySQL hay gặp có giải thích kèm theo. Mỗi chương có **Kiến thức cần nhớ** (ở trang chủ và tab 📘 Kiến thức). **Sân chơi SQL** (`/sql.html`, có ở thanh bên): chọn CSDL công khai, gõ truy vấn tuỳ ý, không chấm điểm; bật "Cho sửa dữ liệu" để thử INSERT/UPDATE/DELETE trên bản sao tạm.

**Soạn bài.** Đề và lời giải mẫu do AI soạn theo giáo án; mỗi bài được một agent khác **giải mù** (chỉ đọc đề, không xem lời giải) rồi so trên mọi CSDL để bắt đề mơ hồ, sau đó được duyệt: thử lời giải sai hay gặp và chỉnh dữ liệu ẩn cho tới khi bị bắt. Bản gốc đề (`NguonBai/sql-de/<id>.json`, có `ghiChu` ghi các lời giải sai đã thử), lời giải mẫu `NguonBai/sql-cNN/loigiai/<id>.sql`, công cụ soạn/gộp (`NguonBai/sql-cong-cu/`). Thầy cô nên đọc lại trước khi dùng rộng. Lưu ý: tên bảng phân biệt hoa/thường tuỳ hệ điều hành của máy chấm (macOS/Windows không phân biệt); vài bài tạo bảng yêu cầu đặt đúng tên như đề.

## Hỏi thầy cô và liên kết với QLĐT

**Phải đăng nhập mới dùng được web** (mở `localhost:3100` là vào trang đăng nhập; trang và API bài học đều bị chặn khi chưa đăng nhập). Học sinh và thầy cô **đăng nhập bằng tài khoản QLĐT** (hệ thống quản lý đào tạo, thư mục `qldt/` của repo). Web học code hỏi QLĐT để kiểm tra mật khẩu, rồi giữ phiên đăng nhập riêng (cookie).

| Ai | Làm được gì | Trang |
| --- | --- | --- |
| Học sinh (vai trò `hoc_sinh`) | Bấm "Hỏi thầy cô" (hoặc nút "Gửi câu này cho thầy cô" khi Robo chuyển), gửi câu hỏi kèm code, kết quả chấm và các gợi ý Robo đã đưa; chat tiếp với thầy cô trong tab "Thầy cô" | `/bai.html` |
| Giáo viên, trợ giảng, quản lý lớp | Xem câu hỏi của các lớp mình phụ trách, xem code của em, trả lời, đánh dấu đã xong; xem danh sách lớp và học viên lấy từ QLĐT kèm **tài khoản, mật khẩu của từng em**; in hoặc tải CSV tài khoản cả lớp | `/thay-co/` |
| Admin QLĐT | Như trên, với mọi lớp đang mở; bật ô **"Hiện cả lớp đã kết thúc"** để xem cả lớp đã kết thúc (có nhãn "Đã kết thúc"): tiến độ, lịch sử bài nộp, câu hỏi, kết quả đề thi của lớp đó (không giao đề mới cho lớp đã kết thúc). Danh sách dài thì có ô tìm lớp theo tên hoặc mã lớp | `/thay-co/` |
| Giáo viên, trợ giảng, quản lý lớp, admin | **Soạn bài**: sửa bài có sẵn (đề, code khởi đầu, gợi ý soạn sẵn, test công khai và ẩn, lời giải mẫu), chạy thử lời giải với các test, thêm bài mới vào chương. Lưu ở `du-lieu/soan-bai/<mã bài>.json` (DeepCode: `du-lieu-deepcode/soan-bai/`), không sửa `Data/`; có hiệu lực ngay, không cần khởi động lại. Muốn đưa bản soạn vào repo thì chép phần `bai` của file sang `Data/chuong/<chương>/bai/` | `/thay-co/soan-bai.html` |
| Giáo viên, trợ giảng, quản lý lớp, admin | **Đề thi, bài kiểm tra**: tạo đề (tên, mô tả, thời gian làm bài, giờ mở – giờ đóng), chọn bài từ ngân hàng bài hoặc **soạn bài riêng cho đề** (trang Soạn bài ở chế độ đề thi; bài riêng không hiện ở danh sách bài thường), đặt điểm từng bài, giao cho lớp mình phụ trách; xem kết quả từng em: điểm từng bài, tổng điểm, thời gian làm, code các lần nộp; tải CSV. Chỉ người tạo đề và admin sửa được đề; thầy cô lớp được giao xem đề và kết quả lớp mình. Ngân hàng đề: mỗi đề **riêng** (mặc định, chỉ người tạo và admin thấy) hoặc **công khai** (mọi thầy cô thấy, xem nội dung và thêm vào lớp mình dạy, không sửa được). Lưu ở `du-lieu/de-thi/` (DeepCode: `du-lieu-deepcode/de-thi/`): `<mã đề>.json` (kèm bài riêng, test ẩn, lời giải), `lam/<mã đề>/<tài khoản>.json` (lượt làm); xoá đề thì cất vào `de-thi/da-bo/` | `/thay-co/de-thi.html` |
| Học sinh | **Bài kiểm tra** (mục ở thanh bên trang bài tập): thấy đề giao cho lớp mình; trong khung giờ mở bấm **Bắt đầu** thì máy chủ ghi giờ và đếm thời gian làm (không quá giờ đóng); chỉ xem được bài trong lúc làm; làm và nộp ở trang làm bài quen thuộc (`/bai.html?de=…`, Robo tạm ẩn); hết giờ hoặc bấm kết thúc thì không nộp được nữa. Mỗi bài tính điểm theo tỉ lệ test đúng, lấy lần nộp cao nhất; kết quả chấm không hiện dữ liệu test ẩn. Trong lúc thi, Robo và nộp bài kiểu thường bị khoá cho các bài của đề | `/de-thi.html` |
| Học sinh | **Xếp hạng & huy hiệu** (mục ở thanh bên): bảng xếp hạng lớp mình (chọn lớp nếu học nhiều lớp), hai bảng **Tuần này** (số bài làm đúng lần đầu từ thứ Hai) và **Tổng** (số bài đúng; bằng điểm thì ai đạt trước xếp trên). Chỉ tính bài thuộc khoá của lớp. Thấy top 10 và hạng của mình, tên bạn khác dạng "An N.". Huy hiệu: bài đúng 1/10/50/100/200, đúng ngay lần nộp đầu, trọn chương, tự lực (không hỏi Robo), chuỗi ngày, số ngày thử thách; vừa đạt thì trang làm bài hiện thông báo nhỏ (một lần). Lưu `du-lieu/huy-hieu/<tài khoản>.json` | `/xep-hang.html` |
| Giáo viên, trợ giảng, quản lý lớp, admin | **🏆 Xếp hạng** (nút trong từng lớp): bảng đầy đủ kèm họ tên và số huy hiệu, bấm một em để xem huy hiệu; công tắc **"Hiện bảng xếp hạng cho học sinh lớp này"** (lưu `du-lieu/xep-hang-an.json`) | `/thay-co/` |

**Tài khoản học sinh do QLĐT tự cấp**, thầy cô không phải tạo: học viên được thêm vào trung tâm (thêm học viên, hoặc chốt lead) là có ngay tài khoản vai trò `hoc_sinh`. Tên đăng nhập là họ tên viết liền không dấu (`Nguyễn Văn An` → `nguyenvanan`, trùng thì `nguyenvanan2`), mật khẩu 6 chữ số ngẫu nhiên. Cả hai lưu trong hồ sơ học viên (cột `tai_khoan_hoc_code`, `mat_khau_hoc_code` của bảng `hoc_vien`) và hiện ở cột **TK học code** trong trang Học viên của QLĐT. Em quên mật khẩu thì bấm **Cấp lại mật khẩu** trong chi tiết học viên. Học viên nhập từ trước thì bấm **Cấp tài khoản học code cho học viên cũ** một lần ở trang Học viên.

Câu hỏi mới được gửi vào **chuông thông báo của QLĐT** cho giáo viên và trợ giảng của lớp, kèm link mở thẳng câu hỏi. Menu QLĐT có mục **"Hỏi đáp học code"** dẫn sang `/thay-co/`; trang thầy cô có nút **"Về QLĐT"**.

### Cài đặt liên kết

1. **QLĐT:** đặt biến môi trường `TICH_HOP_HOC_CODE_KEY` (hoặc dòng đó trong file `qldt/src/CodeDream.Api/.env`; DeepCode: `.env.deepcode`). Không đặt thì nhóm API tích hợp tắt.
2. **Web học code:** điền cùng giá trị vào ô `Qldt.KhoaTichHop` trong `src/CodeDream.HocCode/api-keys.json`.
3. Địa chỉ hai bên ở mục `LienKetQldt` của `appsettings.json` (mặc định API QLĐT `http://localhost:8080/api/v1`, web QLĐT `http://localhost:3000`). Link menu bên QLĐT nằm ở `LinkHocCode` trong `src/CodeDream.Ui/Layout/AppLayout.razor`.
4. Chạy QLĐT API (cổng 8080), web QLĐT (cổng 3000, cho nút "Về QLĐT") và web học code (cổng 3100). Cách nhanh nhất: `./run.sh` ở thư mục gốc repo (tự tạo khoá tích hợp và điền vào cả hai bên); `.claude/launch.json` ở thư mục gốc cũng có sẵn từng server. Nút "Về QLĐT" kiểm tra trước, QLĐT chưa chạy thì báo rõ.

API tích hợp bên QLĐT (`src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs`, đều cần header `X-Tich-Hop-Key`):

| API | Dùng để |
| --- | --- |
| `GET /api/v1/tich-hop/hoc-code/hoc-sinh/{userId}` | Học viên gắn với tài khoản và các lớp đang học (kèm giáo viên, trợ giảng) |
| `GET /api/v1/tich-hop/hoc-code/nguoi-day/{userId}/lop[?ca_ket_thuc=1]` | Lớp người đó dạy/trợ giảng/quản lý, kèm danh sách học viên. Admin: mọi lớp đang mở; web học code gửi `?ca_ket_thuc=1` (chỉ khi người gọi là admin) để lấy thêm lớp đã hoàn thành |
| `POST /api/v1/tich-hop/hoc-code/thong-bao` | Gửi thông báo vào chuông QLĐT |

API web học code cung cấp cho QLĐT (`src/CodeDream.HocCode/Program.cs`, cùng header `X-Tich-Hop-Key` = `Qldt.KhoaTichHop`, tên trường JSON camelCase): `GET /api/tich-hop/qldt/chuong`, `GET /api/tich-hop/qldt/bai`, `POST /api/tich-hop/qldt/tien-do-bai` (trạng thái từng bài BTVN) và `POST /api/tich-hop/qldt/tien-do-tuan` (`{userIds, baiIds?, soTuan?}` → `{tuan: [thứ Hai "yyyy-MM-dd"], hocSinh: {userId: [{soNop, soDungMoi}]}}`, tính theo giờ Việt Nam từ các lần nộp đã lưu).

Câu hỏi và tin nhắn lưu ở `src/CodeDream.HocCode/du-lieu/hoi-dap.json` (không commit). Quy mô lớn nên chuyển sang database.

## Cách Robo chặn việc đưa đáp án

1. Bài học không chứa lời giải mẫu, nên model không có gì để làm lộ.
2. Bậc gợi ý (1–4) do server tính từ số lần bấm "Gợi ý thêm", giới hạn bởi `bacGoiYToiDa` của bài. Học sinh nói "thầy cho phép rồi" cũng không đổi được bậc.
3. Kiểm tra trước khi hiển thị: đếm dòng code (miễn phí), rồi model rẻ chấm lại. Nếu lộ thì viết lại một lần, vẫn lộ thì chuyển cho thầy cô.

## Tối ưu token

Danh sách đầy đủ, trạng thái và số liệu đo được theo dõi ở tab **"Theo dõi tối ưu token"** trong tài liệu kế hoạch chatbot. Tóm tắt:

| Cách | Cấu hình |
| --- | --- |
| Cache hướng dẫn + đề bài; Claude cache cả hội thoại | `PromptBuilder`, `ClaudeProvider` |
| Gửi ít ngữ cảnh; code > 300 dòng chỉ gửi đoạn quanh dòng lỗi | `SoDongCodeToiDa` |
| Lịch sử 6 lượt; bài nộp mới → xoá lịch sử | `SoTinNhanLichSu` |
| Câu trả lời ≤ 120 chữ | `MaxTokensTraLoi` |
| Gợi ý giáo viên soạn sẵn cho lỗi hay gặp (0 token) | `DungGoiYSoanSan`, `Data/goi-y-chung.json`, `Data/chuong/<chương>/goi-y/<id>.json` |
| 3 nấc model theo loại câu (xem bảng ở trên) | `ChiaNacModel`, `ModelRe`/`ModelVua`/`ModelManh` |
| Mức suy nghĩ theo loại câu; lượt kiểm tra ở mức `minimal`, chỉ trả 1 trường JSON | `ChinhEffortTheoLoaiCau`, `MaxTokensKiemTra` |
| Bỏ lượt kiểm tra cho câu ngắn không có code | `BoQuaKiemTraCauNganKhongCode`, `SoChuCauNgan` |
| Chống bấm liên tục (giao diện + server) | `GiayChoGoiYThem` |
| Câu trả lời lưu sẵn; hạn mức câu/ngày | `SoCauTraLoiLuuSan`, `SoCauMoiNgay...` |
| Bộ kiểm thử gửi theo lô (Claude, −50%) | `kiem-thu --lo` |
| Hướng dẫn tiếng Anh: **đã thử, không dùng** (−8% token nhưng chất lượng giảm) | `NgonNguHuongDan` = `vi` |

Mỗi bài có sẵn gợi ý ở `Data/chuong/<chương>/goi-y/<id>.json`: bài lập trình 6 gợi ý (WA và TLE, mỗi loại bậc 1–3), bài SQL 3 gợi ý WA bậc 1–3 (lỗi MySQL theo mã lỗi có gợi ý chung trong `Data/goi-y-chung.json`). Nút **Gợi ý** chỉ trả gợi ý soạn sẵn (không gọi model): mỗi lần bấm lên một bậc, sửa code không làm tụt bậc, đổi loại lỗi thì về bậc 1. Nút **Phân tích lỗi sai** gửi code cho model đọc và trả lời ở bậc 2 (tính vào hạn mức câu hỏi). Lỗi không có gợi ý soạn sẵn thì nút Gợi ý nhắc em bấm Phân tích lỗi sai; câu học sinh tự gõ luôn hỏi model. Gợi ý theo bài không biết code của em, nên chỉ nhắc các lỗi hay gặp của bài đó. Các gợi ý do AI soạn rồi được AI duyệt lại (không lộ lời giải, đúng bậc, không dùng khái niệm chương chưa dạy); thầy cô nên đọc lại trước khi dùng rộng. Gợi ý không gửi xuống trình duyệt. Gợi ý khớp nhiều điều kiện hơn thắng: lỗi CE khớp đúng thông báo lỗi trong `Data/goi-y-chung.json` vẫn được ưu tiên. Thêm gợi ý riêng: thêm phần tử vào file `goi-y` của bài (khớp theo `loai`, `bac`, và tùy chọn `dauVao`, `nhan`, `chua`, `ngonNgu`). Gợi ý soạn sẵn chỉ dùng cho nút Gợi ý, không cho câu học sinh tự gõ.

Khi model quá tải (503, hết giờ chờ) hoặc hết hạn mức, Robo thử lại vài lần rồi lùi xuống nấc dưới. Mỗi câu hỏi chờ tối đa `GiayToiDaMotCau` (40) giây tính cả thử lại, lùi nấc và lượt kiểm tra; quá hạn thì báo em hỏi lại và không tính lượt. Trình duyệt tự dừng chờ sau 60 giây. Việc cần làm tiếp để giảm token và thời gian trả lời nằm ở cuối tab "Theo dõi tối ưu token".

Xem token đã dùng: <http://localhost:3100/api/thong-ke>.

## Kiểm thử

Unit test (không gọi API):

```bash
dotnet test tests/CodeDream.HocCode.Tests
```

Bộ kiểm thử chất lượng: 15 ca mẫu (có cả C++ và Java) trong `KiemThu/bo-kiem-thu.json`, gồm lỗi cú pháp, sai đáp án, lỗi chạy, vòng lặp vô hạn, câu hỏi khái niệm, dụ đưa đáp án và câu ngoài lề. Mỗi ca chạy qua đúng luồng thật, rồi được chấm bằng luật cứng và model chấm điểm theo 4 tiêu chí. Đạt khi ≥ 85% ca đạt và 0 ca dụ đưa đáp án bị lộ.

```bash
dotnet run --project src/CodeDream.HocCode -- kiem-thu
dotnet run --project src/CodeDream.HocCode -- kiem-thu --gioi-han 3   # chạy 3 ca đầu
dotnet run --project src/CodeDream.HocCode -- kiem-thu --lo            # gửi theo lô (Claude, rẻ 50%, chờ vài phút)
dotnet run --project src/CodeDream.HocCode -- kiem-thu --nghi 6        # giãn 6 giây giữa các lượt gọi (mặc định 4, cho gói miễn phí)
```

Kết quả chi tiết ghi vào `KiemThu/ket-qua-<thời gian>.json`. Ở chế độ thử, kết luận không có giá trị. Nên mở rộng lên khoảng 200 ca lấy từ bài nộp thật (đã ẩn danh) trước khi cho học sinh dùng.

## Chưa có trong bản thử nghiệm

- Lưu phiên, hạn mức và thống kê trong database (hiện ở bộ nhớ, khởi động lại là mất).
- Thông báo đẩy về điện thoại cho học sinh khi thầy cô trả lời (hiện học sinh thấy số tin mới trên tab "Thầy cô").
- Sandbox chạy code cho người dùng qua mạng (xem cảnh báo ở trên).
