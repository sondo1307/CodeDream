# ADR-0008: Một repo CodeDream, thương hiệu bằng cấu hình

- **Trạng thái:** Đã chấp nhận (thay thế [ADR-0007](0007-web-deepcode-cung-ma-nguon.md))
- **Ngày:** 2026-11-19
- **Người quyết định:**

## Bối cảnh

Theo ADR-0007, DeepCode là nhánh `deepcode` của hai repo `CodeDream-HocCode` và `CodeDream-QLDT`, mở ra hai worktree `DeepCode-HocCode/`, `DeepCode-QLDT/`. Thực tế:

- Phần khác nhau giữa hai thương hiệu chỉ là cổng, CSDL, khoá và vài giá trị giao diện, đều đã nằm trong cấu hình (`ThuongHieu`, `appsettings.DeepCode.json`).
- Máy mới phải clone hai repo, hai nhánh, đặt đúng tên thư mục cạnh nhau; script cài đặt phải đoán đường dẫn repo bên kia.
- Phải merge định kỳ ở cả hai repo.

## Quyết định

- Gộp thành **một repo `CodeDream`**: `hoc-code/` (web học code) và `qldt/` (QLĐT) ở cùng thư mục gốc, một file giải pháp `CodeDream.slnx`.
- Hai thương hiệu chạy từ **cùng một bản checkout**, chỉ khác cấu hình:

  | | CodeDream | DeepCode |
  | --- | --- | --- |
  | Web học code | 3100, `appsettings.json` | 4100, `--environment DeepCode` → `appsettings.DeepCode.json` |
  | Khoá / dữ liệu | `api-keys.json`, `du-lieu/` | `api-keys.deepcode.json`, `du-lieu-deepcode/` |
  | QLĐT API | 8080, `qldt/src/CodeDream.Api/.env`, CSDL `codedream_qldt` | 4080, `.env.deepcode` (biến `ENV_FILE`), CSDL `deepcode_qldt` |
  | QLĐT web | 3000, `wwwroot/appsettings.json` | 4000, môi trường `DeepCode` → `wwwroot/appsettings.DeepCode.json` |

- Một lệnh cài và chạy: `python3 scripts/codedream.py <cai|chay|api|web|hoc|kiem-tra> [--thuong-hieu codedream|deepcode]` (`./run.sh`, `run.ps1`). Máy mới dùng PostgreSQL của `compose.yaml` (cổng 5433).
- Script triển khai trong `hoc-code/trien-khai/` tìm QLĐT ở `../qldt` (vẫn nhận `--qldt` / `-Qldt`). `deepcode-may-moi.py` chỉ còn gọi `scripts/codedream.py cai|chay --thuong-hieu deepcode`.

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **Một repo, thương hiệu bằng cấu hình** | Một lần clone; không phải merge; script biết chắc đường dẫn | Sửa riêng cho một thương hiệu phải qua cấu hình, không sửa thẳng code |
| Giữ nhánh `deepcode` + worktree (ADR-0007) | Code CodeDream không đổi | Hai repo × hai nhánh, merge định kỳ, cài máy mới rườm rà |
| Hai repo riêng, thương hiệu bằng cấu hình | Ít thay đổi lịch sử git | Vẫn phải đặt hai repo cạnh nhau, đồng bộ phiên bản giữa hai repo |

## Hệ quả

- Bỏ thư mục `CodeDream-HocCode/`, `CodeDream-QLDT/`, `DeepCode-HocCode/`, `DeepCode-QLDT/`. Gói chuyển máy (`dong-goi-tu-mac.sh --cu <thư mục>`) vẫn đọc được bố cục cũ.
- Khác biệt mới giữa hai thương hiệu phải thêm thành khoá cấu hình (`ThuongHieu`, file `.env*`, `appsettings.*.json`), không rẽ nhánh code.
- Dịch vụ tự bật trên máy chủ (systemd, tác vụ Windows) vẫn chỉ dựng cho CodeDream; DeepCode bật bằng `scripts/codedream.py`.
