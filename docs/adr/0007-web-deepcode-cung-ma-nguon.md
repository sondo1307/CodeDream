# ADR-0007: DeepCode là nhánh `deepcode` kế thừa CodeDream

- **Trạng thái:** Bị thay thế bởi [ADR-0008](0008-mot-repo-thuong-hieu-bang-cau-hinh.md) (một repo, thương hiệu bằng cấu hình)
- **Ngày:** 2026-11-19
- **Hệ thống:** HocCode, DeepCode, QLĐT
- **Người quyết định:** ⚠️ Cần xác nhận

> ADR này chỉ còn giá trị lịch sử. Nội dung bên dưới mô tả bố cục **trước** khi gộp repo; các đường dẫn như `CodeDream-HocCode/`, `DeepCode-QLDT/` không còn tồn tại. Bố cục hiện tại xem [ADR-0008](0008-mot-repo-thuong-hieu-bang-cau-hinh.md) và [ADR-0009](0009-monorepo-ba-he-thong.md).

## Bối cảnh

DeepCode cần một bộ hệ thống riêng:

- **QLĐT riêng:** học viên, lớp và khoá học của DeepCode.
- **Web học code riêng:** 24 buổi của giáo trình "Python cùng DeepCode", gồm 144 bài trong sách và 134 bài lấy từ kho DCCD, đánh số lại 1–278.

Hai yêu cầu:

- Code của CodeDream (QLĐT 3000/8080, web học code 3100) phải giữ **nguyên gốc**.
- Không phải sửa code nhiều, và DeepCode vẫn nhận được các bản sửa lỗi, tính năng mới của CodeDream.

## Quyết định

DeepCode **kế thừa bằng git**: mỗi repo có nhánh `deepcode` tách từ nhánh chính, mở ra thư mục riêng bằng `git worktree`. Nhánh chính không chứa gì của DeepCode. Nhánh `deepcode` chỉ thêm phần riêng của DeepCode.

| | CodeDream (nhánh chính) | DeepCode (nhánh `deepcode`) |
| --- | --- | --- |
| Web học code | `CodeDream-HocCode`, cổng 3100 | `DeepCode-HocCode`, cổng 4100, chạy `-- --environment DeepCode` |
| QLĐT web / API | `CodeDream-QLDT`, 3000 / 8080 | `DeepCode-QLDT`, 4000 / 4080 |
| CSDL | `codedream_qldt` | `deepcode_qldt` (cùng máy chủ PostgreSQL) |
| Khoá tích hợp | `api-keys.json` ↔ `TICH_HOP_HOC_CODE_KEY` trong `.env` | `api-keys.deepcode.json` ↔ `.env` của worktree DeepCode-QLDT (khoá khác) |

**Phần riêng của nhánh `deepcode`, web học code:**

- **Cấu hình `ThuongHieu`** (nay ở `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs`), cộng file `appsettings.DeepCode.json` với các giá trị (ghi theo bản 2026-11-19):

  | Khoá | Giá trị |
  | --- | --- |
  | Tên | DeepCode |
  | `ThuMucData` | `DataDeepCode` |
  | `ThuMucDuLieu` | `du-lieu-deepcode` |
  | Cookie | `deepcode_*` |
  | `FileApiKeys` | `api-keys.deepcode.json` |
  | `CoSql` | false |
  | QLĐT | 4080 / 4000 |

  Kho bài `Data/` của DCCD vẫn giữ nguyên trong nhánh, nhờ vậy merge từ nhánh chính không bị xung đột.
- **Nguồn bài và test:** kho bài `DataDeepCode/` cùng nguồn bài `NguonBai/deepcode/`.
- **Giao diện:** `index.html` và `bai.js` nhận nhóm chương "DeepCode" và đổi tên thương hiệu.

**Phần riêng của nhánh `deepcode`, QLĐT:** chỉ đổi 3 giá trị:

- link "Hỏi đáp học code" trỏ sang cổng 4100;
- `ApiUrl` trỏ sang 4080;
- cổng web là 4000.

Cấu hình API (cổng, CSDL, khoá, JWT secret) nằm trong `.env` của worktree, không commit.

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **Nhánh git `deepcode` + worktree** | Code CodeDream nguyên gốc; DeepCode nhận cập nhật bằng `git merge`; phần riêng nhỏ | Phải merge định kỳ |
| Chung code, khác cấu hình | Không cần merge | Code CodeDream không còn nguyên gốc |
| Chép rời hai bản | Độc lập hoàn toàn | Không có đường nhận cập nhật, hai bên lệch dần |
| Kế thừa trong code (project con ghi đè) | Không cần git | Web học code là `Program.cs` một khối, phải tái cấu trúc nhiều |

## Hệ quả

- **Nhận cập nhật từ CodeDream:** trong thư mục DeepCode, chạy `git merge <nhánh chính>`. Xung đột chỉ có thể xảy ra ở vài dòng mà nhánh `deepcode` đã sửa.
- **Sửa riêng cho DeepCode:** commit trên nhánh `deepcode`, không ảnh hưởng CodeDream.
- **Tài khoản:** tài khoản QLĐT bên này không đăng nhập được web học code bên kia.
- **Cookie:** trình duyệt dùng chung cookie giữa các cổng cùng máy, nên web học code DeepCode dùng tên cookie riêng. Điều này vẫn đúng trong code hiện tại (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:7-8`).

## Nguồn

- Commit `159012a` ("Thêm hệ thống DeepCode trên nhánh deepcode (web học code cổng 4100)"), `ab3ab36` ("QLĐT DeepCode: web cổng 4000 gọi API 4080…").
- Bị thay thế: commit `11a3906`, `be38486`, `e97743f` (2026-11-19).

## Ghi chú cập nhật 2026-12-02

Không sửa quyết định (đã bị thay thế). Thêm khối cảnh báo lịch sử, đường dẫn `ThuongHieu.cs` tính từ gốc repo, nguồn commit. Bảng cấu hình ghi khoá `CoSql`, nhưng code hiện tại dùng khoá `Sql:BatTat` (`hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:16-18`); lệch này ghi ở mục "Vấn đề mở" của [README](README.md#vấn-đề-mở).

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Nhánh `origin/deepcode` còn dùng không, có xoá được không? | Chủ dự án | Tránh có người làm tiếp trên nhánh cũ |
