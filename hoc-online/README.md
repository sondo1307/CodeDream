# Lớp học online (hoc-online)

Web họp lớp riêng của trung tâm, chạy trên [LiveKit](https://livekit.io) (mã nguồn mở, tự cài máy chủ), gắn với QLĐT.
Thiết kế chi tiết (API, quyền, tên phòng): [docs/thiet-ke.md](docs/thiet-ke.md).

## Tính năng

- **Mỗi lớp online một link cố định** `{HOC_ONLINE_URL}/lop/{mã lớp QLĐT}`. QLĐT tự điền link này vào ô "Link học"
  khi tạo lớp (hoặc đổi lớp sang hình thức online) mà ô còn trống.
- **Đăng nhập bằng tài khoản QLĐT**: học sinh dùng tài khoản / mật khẩu học code, thầy cô dùng tài khoản QLĐT.
  Có ô **"Ghi nhớ đăng nhập"** (giữ 30 ngày; bỏ chọn thì đóng trình duyệt là phải đăng nhập lại).
  Trình duyệt cũng lưu được mật khẩu như mọi trang đăng nhập.
- **Tên lấy từ QLĐT, không sửa được** (học sinh: họ tên trong hồ sơ học viên; thầy cô: họ tên tài khoản).
- Ai vào lớp nào: học sinh – lớp đang học; giáo viên / trợ giảng / quản lý – lớp mình phụ trách; admin – mọi lớp online.
- **Học sinh** phải bật camera và chia sẻ **toàn màn hình** mới vào được lớp. Tắt cam hoặc dừng chia sẻ giữa giờ thì bị
  chặn màn hình học cho tới khi bật lại; giáo viên thấy ngay trong nhật ký.
- **Giáo viên kiểm tra đột xuất**: 📸 chụp màn hình + cam (lưu ở `du-lieu/anh/`), 🖥 / 📷 xem trực tiếp một học sinh ngay trong thẻ
  của học sinh đó (bấm video để phóng to); "Hiện cam / màn hình cả lớp" (menu ⋮) cho mọi thẻ phát trực tiếp ở chất lượng thấp.
  Ảnh phóng to có nút Sao chép ảnh (dán gửi phụ huynh), Tải ảnh, ⭐ Lưu vào thư mục lớp.
- **Thư mục lớp** (`thu-muc.html?lop=…`, menu ⋮ và trang "Lớp của tôi"): theo từng buổi, video ghi hình + ảnh thầy cô đã lưu.
  Tên file ghi hình theo giờ VN cố định, nên máy chủ đặt ở múi giờ nào (kể cả container UTC) cũng xếp video đúng buổi / ngày.
  Không ai xem thì máy học sinh ngừng gửi video, lớp đông vẫn nhẹ mạng.
- **Mic**: tắt mic từng em / cả lớp, khoá mic, mời phát biểu; học sinh giơ tay; mời ra khỏi lớp / cho vào lại.
- **Chat**: giáo viên chọn chế độ – *Cả lớp* (học sinh gửi cho cả lớp), *Chỉ gửi giáo viên* (tin của học sinh chỉ thầy cô
  đọc), *Tắt*. Giáo viên gửi cả lớp hoặc nhắn riêng một em. Tin nhắn lưu ở `du-lieu/chat/`.
- **Chia lớp (nhóm)**: chia ngẫu nhiên hoặc tự chọn, đặt giờ kết thúc; học sinh tự chuyển sang phòng nhóm và thấy cam
  các bạn cùng nhóm; giáo viên ghé từng nhóm; kết thúc thì mọi em về lớp chính.
- **Ghi hình** phòng chính (MP4, bố cục "speaker"): video là giáo viên, tiếng có cả lớp (cam / màn hình học sinh không
  vào bản ghi). Trong lúc ghi, mọi người thấy **🔴 Đang ghi hình**. Giáo viên tải file đã ghi ngay trên trang.
- **Camera của mình hiện như gương** (giống Zoom / Meet); người khác vẫn thấy đúng chiều, ảnh chụp kiểm tra không lật.
- Học sinh khác **không xem được** cam và màn hình của nhau ở lớp chính (chỉ nghe mic); chỉ thầy cô xem được.

## Bản 3: lịch học, điểm danh, tự ghi hình, bảng trắng, sân khấu

Chi tiết ở [docs/thiet-ke.md](docs/thiet-ke.md) mục 12–19.

- **Lịch theo QLĐT** (mục 12): link lớp **mở 15 phút trước giờ học**, trước đó khoá (423, trang hiện giờ mở + đếm ngược,
  tới giờ tự vào). Thanh trên ghi rõ buổi học `Thứ dd/MM · HH:mm–HH:mm` theo QLĐT. Hết giờ + 30 phút mà thầy cô chưa bấm
  kết thúc thì máy chủ báo trước 5 phút rồi tự kết thúc. Nhân viên đổi giờ / dời buổi trong QLĐT: máy chủ lấy giờ mới
  (phút muộn, giờ tự kết thúc tính theo giờ mới). Buổi chồng nhau: buổi trước hết giờ học thì học sinh vào là của buổi sau.
- **Điểm danh tự ghi sang QLĐT** (mục 13–14): em vào lớp lúc nào ghi lúc đó (`co_mat`, hoặc `tre` kèm "Muộn N phút");
  thầy cô tích **Có phép** trên bảng Điểm danh; kết thúc buổi (bấm hoặc tự kết thúc) thì **chốt**: em chưa vào thành
  `vang` (QLĐT báo phụ huynh), buổi thành "đã dạy". Tự chốt chỉ khi buổi có thầy cô vào lớp; không có thì để người kiểm trong
  QLĐT. Dòng do người ghi trong QLĐT không bị đè; ở QLĐT, lớp online không tự điền "có mặt" cho em chưa điểm danh.
  QLĐT lỗi thì xếp hàng gửi lại (file buổi ở `du-lieu/buoi/`, khởi động lại không mất).
- **Tự ghi hình** (mục 17) khi tới giờ học và có thầy cô trong phòng chính; thầy cô bấm dừng trong giờ thì không tự bật lại
  (dừng bản ghi thử trước giờ thì vẫn tự ghi). Máy chủ khởi động lại giữa buổi thì nhận lại bản ghi đang chạy.
- **Bảng trắng** (mục 15): thầy cô bật lên sân khấu, vẽ / tẩy / chữ / xoá; "Cho học sinh vẽ" (học sinh chỉ có bút, hoàn tác
  được nét của mình cả khi đã tắt cho vẽ). Mọi nét qua máy chủ (lưu `du-lieu/bang/`), vào sau thấy đủ, kết nối lại tự tải lại.
- **Sân khấu** (mục 16): thầy cô chia sẻ màn hình → hiện lớn ở mọi học sinh như Meet / Zoom (màn hình > bảng > cam thầy cô);
  thầy cô **trình chiếu** màn hình một học sinh cho cả lớp.
- **Dạy thay**: người dạy thay chỉ điều khiển lớp trong đúng buổi mình dạy thay (`day_thay_buoi` của QLĐT).
- **Chế độ thử** (mục 12.5): quản trị bật công tắc "Chế độ thử (bỏ qua giờ học)" ở trang "Lớp của tôi" → học sinh và thầy cô
  vào được lớp của mình bất cứ lúc nào để thử (dải vàng "Chế độ thử: bỏ qua giờ học"). Ngoài giờ học không có buổi nên **không
  ghi điểm danh sang QLĐT**, không tự ghi hình, không tự kết thúc; trong giờ học thật lớp vẫn chạy như thường. Nhớ tắt khi thử xong.

Cấu hình (`appsettings.json`): `LichHoc:Bat` (false = như bản 2, luôn mở), `MoTruocPhut` (15), `TuKetThucSauPhut` (30),
`CanhBaoTruocPhut` (5), `NguongMuonPhut` (0 = muộn từ 1 phút), `ChuKyGiay` (15), `GiuLichGiay` (60), `XemTruocNgay` (14);
`CheDoThu` (false; chỉ là giá trị lúc đầu, xem bảng Cấu hình);
`BangTrang:NetToiDa`, `DiemToiDa`, `DiemMotNetToiDa`, `DiemMotLanGuiToiDa`, `Mau`. QLĐT cần `TICH_HOP_HOC_CODE_KEY` (A1–A4).

## Chạy trên máy này

Cần Docker (LiveKit + ghi hình) và QLĐT đang chạy (API cổng 8080 cho CodeDream, 4080 cho DeepCode).

```bash
./run.sh                                         # bật mọi thứ, có cả lớp học online (cần Docker)
python3 scripts/codedream.py online              # chỉ lớp học online CodeDream: http://localhost:3300
python3 scripts/codedream.py online --thuong-hieu deepcode   # DeepCode: http://localhost:4300
```

`codedream.py` tự bật LiveKit bằng docker compose, tự sinh khoá LiveKit (`hoc-online/livekit/.env`, không đưa lên git)
và truyền khoá tích hợp QLĐT + khoá LiveKit cho web. Chạy tay (cần `hoc-online/livekit/.env` có `LIVEKIT_API_KEY=...` và
`LIVEKIT_API_SECRET=<≥ 32 ký tự ngẫu nhiên>`, cùng giá trị với `LiveKit:ApiKey/ApiSecret` trong `bi-mat.json`):

```bash
docker compose -f hoc-online/livekit/compose.yaml up -d      # redis + LiveKit + egress (ghi hình)
dotnet run --project hoc-online/src/CodeDream.HocOnline       # http://localhost:3300 (DeepCode: thêm -- --environment DeepCode)
```

Mở `http://localhost:3300`, đăng nhập bằng tài khoản QLĐT → "Lớp của tôi" → Vào lớp.
Camera và chia sẻ màn hình chỉ chạy trên `localhost` hoặc **HTTPS**; thử từ máy khác trong mạng LAN thì phải có HTTPS.

`LIVEKIT_NODE_IP` (mặc định `127.0.0.1`) là địa chỉ IP trình duyệt gửi media tới; chỉ máy này vào được với giá trị mặc định.
Cổng tín hiệu 7880 chỉ mở ở `127.0.0.1` (`LIVEKIT_BIND`); cổng media 7881/tcp, 7882/udp mở mọi địa chỉ (WebRTC từ máy khác).
Cho máy khác trong mạng vào thử: `LIVEKIT_BIND=0.0.0.0 LIVEKIT_NODE_IP=192.168.1.10 docker compose -f hoc-online/livekit/compose.yaml up -d`
(hoặc ghi hai biến này vào `hoc-online/livekit/.env`).
Web ngoài môi trường Development không chạy nếu `LiveKit:ApiSecret` còn là khoá thử (`secret` hoặc ngắn hơn 32 ký tự).

## Thử

```bash
dotnet test hoc-online/tests/CodeDream.HocOnline.Tests      # thử đơn vị
cd hoc-online/tests/e2e && npm install && node chay.mjs      # thử từ đầu đến cuối bằng Chrome thật (cần LiveKit đang chạy)
```

Bộ thử e2e tự bật QLĐT giả (`tests/qldt-gia`) và một máy chủ riêng ở cổng 3391, xem [tests/e2e/README.md](tests/e2e/README.md).

## Cấu hình

| Ở đâu | Gì |
| --- | --- |
| `src/CodeDream.HocOnline/bi-mat.json` (DeepCode: `bi-mat.DeepCode.json`) | `{"Qldt": {"KhoaTichHop": "..."}, "LiveKit": {"ApiKey": "...", "ApiSecret": "..."}}` – khoá tích hợp giống `TICH_HOP_HOC_CODE_KEY` của QLĐT, khoá LiveKit giống `livekit/.env`. Không đưa lên git. `python3 scripts/codedream.py online` tự tạo / điền; chạy bằng script thì khoá truyền qua biến môi trường `Qldt__KhoaTichHop`, `LiveKit__ApiKey`, `LiveKit__ApiSecret`. |
| `appsettings*.json` → `Qldt:DiaChiApi` | Địa chỉ API QLĐT (mặc định `http://localhost:8080/api/v1`, DeepCode `:4080`). |
| `appsettings*.json` → `LiveKit:*` | `UrlMayChu` (web gọi LiveKit), `UrlTrinhDuyet` (trình duyệt kết nối, để trống = `ws://<tên máy>:7880`), `ApiKey`, `ApiSecret`. |
| `appsettings*.json` → `LichHoc:CheDoThu` | Chế độ thử (bỏ qua giờ học, mục 12.5) lúc đầu, mặc định `false`. Chỉ dùng khi chưa có `du-lieu/che-do-thu.json`; quản trị bật / tắt trên trang "Lớp của tôi" (`PUT /api/che-do-thu {bat}`) thì ghi vào file đó và còn sau khi khởi động lại (xoá file để về cấu hình). |
| `appsettings*.json` → `GhiHinh:ThuMuc` | Thư mục chứa file ghi hình trên máy này = `livekit/ghi-hinh/<thương hiệu>` (egress ghi vào `/out/<thương hiệu>/...`). |
| `.env` của QLĐT → `HOC_ONLINE_URL` | Địa chỉ web này, vd. `https://online.codedream.vn`. Để trống = QLĐT không tự điền link. |
| `livekit/.env` | `LIVEKIT_API_KEY`, `LIVEKIT_API_SECRET` (khoá của LiveKit + egress, compose truyền vào qua biến môi trường), tuỳ chọn `LIVEKIT_BIND`, `LIVEKIT_NODE_IP`. Không đưa lên git; `codedream.py` tự sinh. |
| `livekit/livekit.yaml`, `livekit/egress.yaml` | Redis, cổng, `room.auto_create: false` (phòng chỉ do web tạo). Không chứa khoá. |

File ghi hình nằm ở `hoc-online/livekit/ghi-hinh/<thương hiệu>/<mã lớp>/<thời điểm>.mp4` (không đưa lên git).
Trên Linux, egress chạy bằng người dùng uid 1001 nên thư mục này cần quyền ghi (`codedream.py` tự `chmod 777`).

### Gán link cho các lớp đã có

Trong QLĐT, admin có thao tác **"Gán link học online cho các lớp online"**: sao lưu link cũ ra `du-lieu/sao-luu/`
rồi thay bằng link mới. **Chỉ chạy khi `HOC_ONLINE_URL` đã là địa chỉ công khai** (HTTPS, học sinh mở được):
gán link `localhost` sẽ làm hỏng link học đang dùng của mọi lớp.

## Triển khai thật

Video (WebRTC) **không đi qua Cloudflare Tunnel** được. Cần một máy chủ có IP công khai (VPS), hoặc LiveKit Cloud.

1. VPS mở cổng TCP 443, 7881 và UDP 7882 (hoặc dải UDP 50000–60000).
2. Cài LiveKit theo [hướng dẫn triển khai](https://docs.livekit.io/home/self-hosting/deployment/): khoá riêng
   (`LIVEKIT_API_KEY` / `LIVEKIT_API_SECRET` trong `livekit/.env`, bí mật ≥ 32 ký tự), tên miền + TLS (`wss://...`),
   bật **TURN/TLS** để học sinh sau mạng công ty / trường học vẫn vào được. `LIVEKIT_NODE_IP` = IP công khai của VPS.
3. **Ghi hình** cần nhiều tài nguyên: mỗi bản ghi đang chạy dùng khoảng **2–4 CPU** và 1–2 GB RAM (egress mở một Chrome).
   Ghi nhiều lớp cùng lúc thì cần máy riêng cho egress. LiveKit Cloud có sẵn egress (tính phí theo phút).
4. Đặt cho web này: `LiveKit:UrlMayChu`, `LiveKit:UrlTrinhDuyet` (`wss://<tên miền LiveKit>`), `LiveKit:ApiKey`,
   `LiveKit:ApiSecret`, `Qldt:DiaChiApi`, khoá tích hợp. Web phải chạy sau **HTTPS** (cookie đăng nhập đặt `Secure`).
5. Đặt `HOC_ONLINE_URL` trong `.env` của QLĐT rồi mới chạy "Gán link học online" (xem trên).

Băng thông ước tính: giáo viên xem trực tiếp một màn hình khoảng 0,5–1,5 Mbps; ảnh chụp 100–300 KB mỗi lần;
phòng nhóm (học sinh xem cam nhau) tốn hơn lớp chính.

### Cách đang dùng: LiveKit trên VPS, mọi thứ khác ở máy trung tâm

```
trình duyệt ──https──> Cloudflare Tunnel (máy Mac) ──> online.hoccode.uk  → web lớp học :3300
trình duyệt ──wss───> Cloudflare Tunnel (máy Mac) ──> livekit.hoccode.uk → :7880 ──SSH──> LiveKit trên VPS
trình duyệt ──UDP 7882 / TCP 7881──────────────────────────────────────────> LiveKit trên VPS (hình, tiếng)
egress (ghi hình, máy Mac) ──SSH (7880, redis 6379)──> VPS; file ghi về livekit/ghi-hinh/ như cũ
```

- VPS: Oracle Cloud Always Free (Singapore), Ubuntu 24.04, Docker. Chạy `livekit/vps/compose.yaml` (redis + LiveKit,
  mạng host). 7880 và 6379 chỉ nghe 127.0.0.1; ra Internet chỉ có 22, 7881/tcp, 7882/udp (security list của Oracle
  **và** iptables trong Ubuntu: `iptables -I INPUT 5 ...` rồi `netfilter-persistent save`).
  File `.env` trên VPS: `LIVEKIT_API_KEY`, `LIVEKIT_API_SECRET` (giống `livekit/.env` ở máy trung tâm), `LIVEKIT_NODE_IP` = IP công khai.
  Đổi cấu hình: chép `livekit/vps/*` lên `~/livekit/` của VPS rồi `docker compose up -d`.
- Máy trung tâm: `livekit/.env` có thêm `LIVEKIT_VPS=ubuntu@<IP>` và `LIVEKIT_VPS_KHOA_SSH=<khoá SSH riêng>`. Có
  `LIVEKIT_VPS` thì `scripts/codedream.py online/chay` bật `livekit/compose.vps.yaml` (đường hầm SSH + egress, project
  `hoc-online-vps`) thay cho LiveKit tại chỗ. Bật tay: `docker compose -p hoc-online-vps -f compose.vps.yaml up -d --build`.
- Web lớp học: `LiveKit:UrlTrinhDuyet = wss://livekit.hoccode.uk` (trong `bi-mat.json`), `UrlMayChu` vẫn `http://localhost:7880`.
- Cloudflare Tunnel (`~/.cloudflared/config.yml`) có thêm hai dòng `online.hoccode.uk → 127.0.0.1:3300`,
  `livekit.hoccode.uk → 127.0.0.1:7880`. Máy trung tâm phải chạy `cloudflared tunnel run` và không ngủ trong giờ học.
- Bộ e2e (`tests/e2e`) cần LiveKit tại chỗ với khoá thử: tắt chế độ VPS (`docker compose -p hoc-online-vps -f compose.vps.yaml down`)
  rồi bật `compose.yaml` với `LIVEKIT_API_KEY=devkey LIVEKIT_API_SECRET=secret` trước khi chạy.

## Pháp lý và giới hạn

- Hình ảnh, giọng nói học sinh (nhất là trẻ em) là dữ liệu cá nhân theo **Nghị định 13/2023/NĐ-CP**: cần **phụ huynh đồng ý**
  cho việc chụp kiểm tra và ghi hình, ghi rõ trong nội quy lớp; mọi người trong lớp luôn thấy biểu tượng **🔴 Đang ghi hình**
  khi đang ghi. Đặt thời hạn xoá ảnh (`du-lieu/anh/`), tin nhắn (`du-lieu/chat/`) và file ghi hình (`livekit/ghi-hinh/`).
- Trạng thái lớp (chế độ chat, khoá mic, nhóm đang chia) giữ trong bộ nhớ: khởi động lại web thì về mặc định.
- Trên trình duyệt, học sinh vẫn có thể bấm "Dừng chia sẻ"; hệ thống chỉ phát hiện và chặn, không ngăn được.
- Bản ghi chỉ có phòng chính, không ghi phòng nhóm.
