# ADR-0004: Chạy code học sinh trong container Docker không mạng

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18; cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode; dùng lại cho API chấm bài test của web tuyển sinh
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Học sinh gửi code tuỳ ý (C++, Java, Go…) lên máy chủ, cũng là máy chạy QLĐT và chứa khoá bí mật. Học sinh ở xa vào qua Tailscale, và từ 2026-11-22 có thể qua Internet ([ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)).

## Quyết định

- `ChayCode:CachLy = tu-dong`: có Docker và image `codedream-cham:1` thì chạy trong container (`hoc-code/src/CodeDream.HocCode/appsettings.json:52-56`).
- Mọi container: `--network none`, `--cap-drop ALL`, `--security-opt no-new-privileges`, `--read-only`, user thường, `--init` (`hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:65-68`).
- Biên dịch: container riêng, RAM 2 GB, 512 tiến trình, 2 CPU, `/tmp` 1 GB, thấy thư mục bài và volume cache; tự xoá khi xong (`hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:70-74`).
- Chạy: RAM `MbBoNhoToiDa` (1024 MB, không swap), 64 tiến trình, 1 CPU, `/tmp` 16 MB noexec, thư mục bài chỉ đọc; mỗi test có `timeout` bên trong container (`hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:76-87`); xoá container sau khi chạy (`hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:89`).
- Không có Docker: chỉ cho chạy/nộp từ chính máy chủ (loopback) (`hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:10-11`).
- SQL không dùng Docker mà dùng tài khoản MySQL tạm, chỉ thấy một CSDL (`hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:283-284`, `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:8`). DeepCode tắt SQL (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:18`).
- Python khi bấm Chạy thì chạy trong trình duyệt (Pyodide) (`hoc-code/src/CodeDream.HocCode/appsettings.json:61`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Chạy thẳng trên máy | Đơn giản | Không an toàn khi có người dùng từ xa |
| **Docker** | Có sẵn trên mọi hệ, đủ giới hạn tài nguyên | Khởi động container ~vài trăm ms; chung kernel |
| gVisor / Firecracker / isolate | Cách ly mạnh hơn | Chỉ Linux, cài khó |
| Dịch vụ chấm ngoài (Judge0) | Không lo cách ly | Chi phí, gửi code ra ngoài |

## Hệ quả

- Máy chủ phải có Docker và image `codedream-cham:1` (build từ `hoc-code/trien-khai/docker/Dockerfile:3-4`); kiểm bằng `CAN_DOCKER=1 dotnet test --filter HopDocker` (`hoc-code/tests/CodeDream.HocCode.Tests/HopDockerTests.cs:35`).
- API chấm bài test của web tuyển sinh `POST /api/tich-hop/tuyen-sinh/cham` bắt buộc có hộp cách ly, trừ khi bật `TuyenSinh.ChoChamKhongCachLy` (`hoc-code/src/CodeDream.HocCode/Program.cs:500-506`).
- Từ khi mở Internet ([ADR-0010](0010-mo-internet-qua-funnel-cloudflare.md)), người dùng đến qua Funnel/Cloudflare được đổi sang IP thật nên không bị coi là loopback, tức không được chạy code ngoài hộp (`hoc-code/src/CodeDream.HocCode/Program.cs:106-108`).
- Khi lên Linux có thể thêm runtime gVisor mà không đổi code nhiều (**Đề xuất**).

## Nguồn

- `hoc-code/src/CodeDream.HocCode/ChayCode/HopDocker.cs:60-95`
- `hoc-code/src/CodeDream.HocCode/ChayCode/QuyenChay.cs:5-11`

## Ghi chú cập nhật 2026-12-02

Quyết định không đổi. Đã thêm nguồn, ghi rõ tham số container biên dịch (khác container chạy), ghi thêm API chấm của web tuyển sinh và quan hệ với ADR-0010.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật có đang chạy Docker và image `codedream-cham:1` không (nếu không, học sinh từ xa không chạy/nộp được)? | Vận hành | Tính sẵn sàng chấm bài |
