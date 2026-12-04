# ADR-0008: Một repo CodeDream, thương hiệu bằng cấu hình

- **Trạng thái:** Đã chấp nhận (thay thế [ADR-0007](0007-web-deepcode-cung-ma-nguon.md)); phạm vi repo được mở rộng bởi [ADR-0009](0009-monorepo-ba-he-thong.md)
- **Ngày:** 2026-11-19 (cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode, QLĐT (từ 2026-11-23 thêm HocOnline)
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Theo ADR-0007, DeepCode là nhánh `deepcode` của hai repo `CodeDream-HocCode` và `CodeDream-QLDT`, mở ra hai worktree `DeepCode-HocCode/`, `DeepCode-QLDT/`. Thực tế:

- Phần khác nhau giữa hai thương hiệu chỉ là cổng, CSDL, khoá và vài giá trị giao diện, đều đã nằm trong cấu hình (`ThuongHieu`, `appsettings.DeepCode.json`).
- Máy mới phải clone hai repo, hai nhánh, đặt đúng tên thư mục cạnh nhau; script cài đặt phải đoán đường dẫn repo bên kia.
- Phải merge định kỳ ở cả hai repo.

## Quyết định

- Gộp thành **một repo `CodeDream`**: `hoc-code/` (web học code) và `qldt/` (QLĐT) ở cùng thư mục gốc, một file giải pháp `CodeDream.slnx` (`CodeDream.slnx:1-17`).
- Hai thương hiệu chạy từ **cùng một bản checkout**, chỉ khác cấu hình. Bảng cấu hình thương hiệu nằm ở `scripts/codedream.py:79-88`:

  | | CodeDream | DeepCode |
  | --- | --- | --- |
  | Web học code | 3100, `appsettings.json` | 4100, `--environment DeepCode` → `appsettings.DeepCode.json` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:2`) |
  | Khoá / dữ liệu | `api-keys.json`, `du-lieu/` | `api-keys.deepcode.json`, `du-lieu-deepcode/` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10`) |
  | QLĐT API | 8080, `qldt/src/CodeDream.Api/.env`, CSDL `codedream_qldt` | 4080, `.env.deepcode` (biến `ENV_FILE`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:103-117`), CSDL `deepcode_qldt` |
  | QLĐT web | 3000, `wwwroot/appsettings.json` | 4000, môi trường `DeepCode` → `wwwroot/appsettings.DeepCode.json` |
  | Lớp học online (thêm từ 2026-11-23) | 3300, `bi-mat.json` | 4300, môi trường `DeepCode`, `bi-mat.DeepCode.json` |

- Một lệnh cài và chạy: `python3 scripts/codedream.py <cai|chay|api|web|hoc|online|kiem-tra> [--thuong-hieu codedream|deepcode]` (`scripts/codedream.py:1249-1252`), gọi qua `./run.sh` hoặc `run.ps1` (`run.sh:6`). Lệnh `nhan-dien` còn trong danh sách nhưng chỉ in thông báo "đã bỏ" (`scripts/codedream.py:1262-1266`). Máy mới dùng PostgreSQL của `compose.yaml`, cổng 5433, chỉ nghe `127.0.0.1` (`compose.yaml:17`).
- Script triển khai trong `hoc-code/trien-khai/` tìm QLĐT ở `../qldt` (vẫn nhận `--qldt` / `-Qldt`) (`hoc-code/trien-khai/chay-server.ps1:16-17`). `deepcode-may-moi.py` chỉ còn gọi `scripts/codedream.py cai|chay --thuong-hieu deepcode` (`hoc-code/trien-khai/deepcode-may-moi.py:7-8`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **Một repo, thương hiệu bằng cấu hình** | Một lần clone; không phải merge; script biết chắc đường dẫn | Sửa riêng cho một thương hiệu phải qua cấu hình, không sửa thẳng code |
| Giữ nhánh `deepcode` + worktree (ADR-0007) | Code CodeDream không đổi | Hai repo × hai nhánh, merge định kỳ, cài máy mới rườm rà |
| Hai repo riêng, thương hiệu bằng cấu hình | Ít thay đổi lịch sử git | Vẫn phải đặt hai repo cạnh nhau, đồng bộ phiên bản giữa hai repo |

## Hệ quả

- Bỏ thư mục `CodeDream-HocCode/`, `CodeDream-QLDT/`, `DeepCode-HocCode/`, `DeepCode-QLDT/`. Gói chuyển máy (`dong-goi-tu-mac.sh --cu <thư mục>`) vẫn đọc được bố cục cũ (`hoc-code/trien-khai/dong-goi-tu-mac.sh:10-11`).
- Khác biệt mới giữa hai thương hiệu phải thêm thành khoá cấu hình (`ThuongHieu`, file `.env*`, `appsettings.*.json`, `bi-mat*.json`), không rẽ nhánh code.
- Dịch vụ tự bật trên máy chủ. Bản 2026-11-19 ghi "chỉ dựng cho CodeDream". Code hiện tại (từ commit `5d1e05a`, 2026-11-22) khác:
  - Windows: tác vụ "CodeDream server" bật **một** thương hiệu, chọn bằng `-ThuongHieu`, nhớ vào `thuong-hieu.txt`, thương hiệu kia bị tắt (`hoc-code/trien-khai/chay-server.ps1:1-6`, `hoc-code/trien-khai/chay-server.ps1:26-34`).
  - Linux: dựng thêm dịch vụ `codedream-qldt-deepcode`, `codedream-hoc-code-deepcode` khi có dữ liệu DeepCode, chạy song song với CodeDream (`hoc-code/trien-khai/cai-dat-linux.sh:175-222`).
- Mỗi thương hiệu có CSDL, thư mục dữ liệu, khoá tích hợp và cookie riêng; dữ liệu học sinh hai thương hiệu không trộn, nhưng nằm trên cùng một máy chủ.

## Nguồn

- Commit `be38486` ("Gộp QLĐT vào chung repo"), `e97743f` ("Một repo cho cả hai thương hiệu, clone về chạy bằng ./run.sh"), `5d1e05a` ("Máy chủ tự bật cả DeepCode…").
- `scripts/codedream.py:79-88`, `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:103-117`.

## Ghi chú cập nhật 2026-12-02

Quyết định không đổi. Đã thêm nguồn; thêm dòng lớp học online vào bảng thương hiệu; thêm lệnh `online` và ghi lệnh `nhan-dien` đã bỏ; sửa mục dịch vụ tự bật theo code hiện tại (lệch với bản cũ, xem mục "Vấn đề mở" của [README](README.md#vấn-đề-mở)).

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Máy chủ thật chạy hệ điều hành nào (Windows chỉ bật một thương hiệu, Linux bật cả hai)? Hiện cả hai thương hiệu có đang phục vụ học sinh cùng lúc không? | Vận hành | Tính sẵn sàng của DeepCode |
