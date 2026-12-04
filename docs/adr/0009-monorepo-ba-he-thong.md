# ADR-0009: Monorepo ba hệ thống và một bộ tài liệu chung ở `docs/`

- **Trạng thái:** Đã chấp nhận cho phần đã commit (thêm `hoc-online/` vào repo và solution). Phần chuyển tài liệu sang `docs/` và đưa `qldt/tests/` vào solution đang ở cây làm việc, **chưa commit** (2026-12-02)
- **Ngày:** 2026-11-23 (thêm `hoc-online/`); 2026-12-02 (chuyển `hoc-code/docs/` → `docs/`, ghi lại cùng ngày)
- **Hệ thống:** HocCode, DeepCode, QLĐT, HocOnline, Tích hợp
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

[ADR-0008](0008-mot-repo-thuong-hieu-bang-cau-hinh.md) gộp `hoc-code/` và `qldt/` vào một repo. Từ 2026-11-23 có thêm hệ thống thứ ba là lớp học online (`hoc-online/`), cũng đăng nhập bằng QLĐT và gọi API tích hợp của QLĐT. Bộ tài liệu chuẩn hoá cũ (BRD, SRS, ADR…) lại nằm trong `hoc-code/docs/`, nên chỉ mô tả web học code, trong khi các quyết định và rủi ro (tài khoản, khoá tích hợp, dữ liệu học sinh) trải trên cả ba hệ thống.

## Quyết định

- Một repo chứa ba hệ thống ở ba thư mục ngang hàng: `hoc-code/`, `qldt/`, `hoc-online/`. Solution gốc `CodeDream.slnx` gom các dự án của cả ba (`CodeDream.slnx:2-16`). Dự án `hoc-online` được thêm vào solution trong commit `fca9bc2` (2026-11-23).
- Thành phần dùng chung đặt ở gốc repo: `global.json` (SDK .NET 10.0.100, `global.json:2-5`), `compose.yaml` (PostgreSQL), `run.sh` / `run.ps1` và `scripts/codedream.py` (cài, chạy cả ba hệ thống cho hai thương hiệu, `scripts/codedream.py:1247-1252`).
- Bộ tài liệu chuẩn hoá chuyển từ `hoc-code/docs/` lên `docs/` ở gốc repo và mở rộng cho cả ba hệ thống cộng phần tích hợp (thay đổi đang ở cây làm việc: `git status` ngày 2026-12-02 cho thấy các file `hoc-code/docs/*` được đổi tên thành `docs/*`, chưa commit). Tài liệu thiết kế riêng của từng hệ thống vẫn ở thư mục của hệ thống đó (`hoc-online/docs/thiet-ke.md`, `qldt/docs/`).
- Dự án kiểm thử `qldt/tests/CodeDream.Api.Tests` được thêm vào `CodeDream.slnx` (`CodeDream.slnx:15`); thư mục `qldt/tests/` chưa được git theo dõi (2026-12-02).
- Việc phát triển đang làm trên nhánh `gop-monorepo`; nhánh `main` mới có commit `9a77011` ("Gộp QLĐT vào chung repo (nhánh main)") và chưa nhận các commit từ 2026-11-19 trở đi của `gop-monorepo` (`git log main..gop-monorepo`, 2026-12-02).

## Các phương án đã cân nhắc

Không có ghi chép trong code, commit hay README về các phương án đã so sánh cho việc thêm `hoc-online/` vào cùng repo. ⚠️ Cần xác nhận (xem Câu hỏi mở).

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| **Một repo ba hệ thống, tài liệu chung ở `docs/`** (đang làm) | Một lần clone; `scripts/codedream.py` đồng bộ khoá tích hợp cho cả ba bên (`scripts/codedream.py:481-524`, `scripts/codedream.py:588-619`); tài liệu truy vết được qua các hệ thống | Repo lớn, thay đổi của ba hệ thống lẫn trong một lịch sử commit |

## Hệ quả

- Còn nhiều file solution: ngoài `CodeDream.slnx` ở gốc còn `hoc-code/CodeDream.HocCode.slnx` và `qldt/CodeDream.slnx`. ⚠️ Cần xác nhận file nào là chuẩn cho CI và cho người mới.
- Liên kết trong các README và tài liệu cũ trỏ tới `hoc-code/docs/...` có thể gãy sau khi commit việc chuyển thư mục; việc kiểm liên kết do `docs/cong-cu/kiem-tra-tai-lieu.cs` đảm nhận.
- Mã yêu cầu trong tài liệu phải mang tiền tố hệ thống (HC, DC, QL, HO, TH) để không trùng giữa các hệ thống; bảng đổi mã cũ sang mã mới nằm ở [12-ma-tran-truy-vet.md](../12-ma-tran-truy-vet.md).
- Gộp `gop-monorepo` vào `main` chưa xảy ra; người clone nhánh mặc định có thể nhận bản cũ.

## Nguồn

- `CodeDream.slnx:1-17`, `global.json:1-6`, `run.sh:6`.
- Commit `fca9bc2` (2026-11-23): thêm `hoc-online/`, `scripts/codedream.py` lệnh `online`, `CodeDream.slnx`.
- Cây làm việc 2026-12-02: đổi tên `hoc-code/docs/*` → `docs/*` (đã stage, chưa commit); `CodeDream.slnx` sửa thêm dòng 15.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này, và đã cân nhắc phương án nào khác (ví dụ repo riêng cho lớp học online)? | Chủ dự án | Hồ sơ ADR |
| 2 | Khi nào gộp `gop-monorepo` vào `main`? | Chủ dự án | Người clone nhánh mặc định nhận đúng bản |
| 3 | File solution nào là chuẩn (gốc `CodeDream.slnx` hay các file `.slnx` con)? Có bỏ các file con không? | Trưởng nhóm phát triển | Lệnh build, test, CI |
| 4 | Có commit `qldt/tests/` không (solution gốc đã tham chiếu)? | Trưởng nhóm phát triển | `dotnet test` ở gốc repo |
