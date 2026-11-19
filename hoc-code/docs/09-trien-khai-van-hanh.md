# Triển khai và vận hành (Runbook)

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Script | `hoc-code/trien-khai/` (máy chủ); `scripts/codedream.py`, `./run.sh` ở thư mục gốc repo (máy làm việc, cả hai thương hiệu) |
| Hướng dẫn cài từng bước | [README gốc của repo](../../README.md); [README web học code](../README.md) mục "Chạy", "Cho học sinh ở xa vào học", "Chuyển máy chủ sang Windows" |

## 1. Môi trường

| Môi trường | Mục đích | Cấu hình AI | Dữ liệu |
| --- | --- | --- | --- |
| DEV (máy lập trình) | Viết code, chạy unit test | Chế độ thử hoặc key miễn phí | Tài khoản thử, dữ liệu mẫu |
| STAGING (khuyến nghị thêm) | Thử bản mới với QLĐT thật trước khi lên chính thức | Key trả phí, hạn mức thấp | Bản sao đã ẩn danh |
| PROD (máy chủ trung tâm) | Học sinh dùng thật | Key trả phí (không dùng gói miễn phí với dữ liệu thật) | Thật |

Hiện chỉ có DEV và PROD. Khi chưa có STAGING, chạy bản mới trên PROD ngoài giờ học và giữ sẵn bản cũ để quay lui (§4).

## 2. Thành phần trên máy chủ

| Dịch vụ | Cổng | Mở cho | Khởi động |
| --- | --- | --- | --- |
| Web học code | 3100 | localhost, Tailscale, (Wi‑Fi nếu bật) | Windows: tác vụ "CodeDream server" (`chay-server.ps1`); macOS: `dotnet run` / launch config |
| QLĐT API | 8080 | Chỉ nội bộ máy | cùng tác vụ |
| QLĐT Web | 3000 | Người dùng QLĐT | cùng tác vụ |
| PostgreSQL (QLĐT) | 5432 | Chỉ nội bộ máy | dịch vụ hệ điều hành |
| MySQL chấm bài | 3398 | Chỉ 127.0.0.1 | web học code tự bật |
| Docker | — | — | Docker Desktop / dịch vụ docker |
| Tailscale | — | — | ứng dụng Tailscale |

Máy chủ không được ngủ (macOS: `caffeinate -dis`; Windows: không ngủ khi cắm sạc).

## 3. Cài đặt lần đầu

| Hệ | Lệnh |
| --- | --- |
| Windows 10/11 | PowerShell (Administrator): `trien-khai/cai-dat-windows.ps1 [-Goi <gói chuyển máy>.tar.gz]` |
| Linux / WSL2 | `trien-khai/cai-dat-linux.sh [--goi <gói chuyển máy>.tar.gz]` |
| Máy làm việc / thử (macOS, Linux, Windows) | Ở thư mục gốc repo: `./run.sh [--thuong-hieu deepcode] [--goi <gói>]` |
| Chuyển từ Mac cũ | Trên Mac: `trien-khai/dong-goi-tu-mac.sh` → chép gói bằng USB (có mật khẩu, khoá; gồm cả DeepCode nếu có) |

Sau khi cài, **bắt buộc** kiểm tra:

1. `docker build -t codedream-cham:1 trien-khai/docker` (script đã làm).
2. `CAN_DOCKER=1 dotnet test --filter HopDocker` → mọi test đạt.
3. Điền `api-keys.json`: key AI, `Qldt.KhoaTichHop` (bằng `TICH_HOP_HOC_CODE_KEY` bên QLĐT), `TuyenSinh.KhoaTichHop` nếu dùng.
4. Mở `http://localhost:3100`, đăng nhập bằng tài khoản thầy cô thử; `/api/trang-thai` không ở chế độ thử.
5. Từ một máy qua Tailscale: đăng nhập học sinh thử, nộp một bài C++ và một bài SQL.

## 4. Quy trình phát hành bản mới

1. Trên máy lập trình: theo [DEV §5](11-quy-trinh-phat-trien.md) (test đạt, tag phiên bản, ghi `CHANGELOG.md`).
2. Báo thầy cô giờ cập nhật (ngoài giờ học), dự kiến gián đoạn ≤ 5 phút.
3. Trên máy chủ: **sao lưu** `du-lieu/` và `api-keys.json` (§5).
4. `git fetch && git checkout <tag>`.
5. Nếu đổi Dockerfile: build lại image với **tag mới** (`codedream-cham:2`) và đổi `ChayCode:ImageDocker`; giữ image cũ để quay lui.
6. Khởi động lại web học code.
7. Kiểm tra nhanh (smoke test): đăng nhập, mở một bài, nộp C++ + SQL, hỏi Robo một câu, mở `/thay-co/`.
8. Lỗi → **quay lui**: `git checkout <tag cũ>`, khôi phục `du-lieu/` nếu định dạng dữ liệu bị đổi, khởi động lại.

## 5. Sao lưu và khôi phục

| Mục | Giá trị |
| --- | --- |
| Đối tượng | `src/CodeDream.HocCode/du-lieu/` (trừ `mysql/`), `src/CodeDream.HocCode/api-keys.json`; CSDL QLĐT (pg_dump) |
| Tần suất đề xuất | Hằng ngày lúc 23:00 + trước mỗi lần phát hành |
| Lưu ở | Ổ thứ hai **và** một nơi ngoài máy (ổ cứng mang về / dịch vụ lưu trữ có mã hoá) |
| Giữ | 14 bản hằng ngày + 6 bản hằng tháng |
| RPO / RTO mục tiêu | 24 giờ / 4 giờ |
| Mã hoá | Bắt buộc: bản sao lưu chứa code, tin nhắn của học sinh và khoá bí mật |

Hiện **chưa có sao lưu tự động** — việc cần làm (xem [SEC](10-bao-mat-va-rui-ro.md) RK-03). Gợi ý: Windows Task Scheduler / `launchd` chạy script nén `du-lieu` có ngày giờ, mã hoá bằng 7-Zip AES-256 hoặc `age`.

**Khôi phục:** dừng web → giải nén vào `du-lieu/` → khởi động → kiểm tra tiến độ một học sinh và một câu hỏi thầy cô.

`du-lieu/mysql/` không cần sao lưu: xoá đi thì web tự tạo lại và nạp lại CSDL mẫu từ `Data/sql/csdl/`.

## 6. Giám sát

| Chỉ số | Xem ở | Ngưỡng cần xử lý |
| --- | --- | --- |
| Web còn chạy | Mở `http://localhost:3100/dang-nhap.html` | Không mở được |
| Chế độ AI | `GET /api/trang-thai` | `cheDoThu: true` trên PROD |
| Token đã dùng | `GET /api/thong-ke` | Vượt ngân sách tháng |
| Lỗi model | log "Lỗi gọi model" | Liên tục > 10 phút |
| Máy chấm SQL | `GET /api/sql/csdl` → `sanSang` | `false` |
| Docker | `docker info` | Lỗi |
| Dung lượng đĩa | Hệ điều hành | < 10 GB trống |
| Log | Console / `trien-khai/log/` | |

## 7. Xử lý sự cố thường gặp

| Triệu chứng | Nguyên nhân thường gặp | Xử lý |
| --- | --- | --- |
| Học sinh ở xa nhận "chỉ mở cho máy trong mạng Tailscale" | Chưa nhận share máy / Tailscale tắt | Kiểm tra Tailscale ở máy em, share lại máy chủ |
| Không đăng nhập được, báo lỗi kết nối QLĐT | QLĐT API (8080) không chạy | Bật QLĐT; xem log tác vụ |
| Đăng nhập được nhưng "Hỏi thầy cô" lỗi 401 từ QLĐT | `Qldt.KhoaTichHop` ≠ `TICH_HOP_HOC_CODE_KEY` | Đặt lại cùng giá trị, khởi động lại cả hai |
| Nộp bài báo "chưa bật hộp cách ly" | Docker chưa chạy / chưa build image | Bật Docker, build image, khởi động lại web |
| Bài SQL báo 503 | `mysqld` không lên | Xem `du-lieu/mysql/mysql.log`; kiểm tra cổng 3398 |
| Robo "đang bận" liên tục | Hết hạn mức / key sai / nhà cung cấp lỗi | Xem log; kiểm tra key; đổi nhà cung cấp |
| Robo ở chế độ thử | Chưa điền key hoặc sai định dạng `api-keys.json` | Sửa file, khởi động lại |
| Thông báo không tới chuông QLĐT | Lỗi gọi `/thong-bao` (chỉ ghi log) | Xem log cảnh báo "Không gửi được thông báo QLĐT" |

## 8. Thay đổi cấu hình thường dùng

| Việc | Ở đâu | Cần khởi động lại |
| --- | --- | --- |
| Đổi nhà cung cấp/model AI | `api-keys.json`, `TroGiang:*` | Có |
| Đổi hạn mức Robo | `TroGiang:SoCauMoiNgay*`, `SoLanPhanTichMoiBai` | Có |
| Cho máy cùng Wi‑Fi vào | `TruyCap:ChoCungWifi` | Có |
| Đổi giới hạn thời gian/bộ nhớ chạy code | `ChayCode:*` | Có |
| Thêm bài | `Data/chuong/...` | Có |
