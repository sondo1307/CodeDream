# 06 · Thiết kế dữ liệu — tổng quan

| Mục | Nội dung |
| --- | --- |
| Mã tài liệu | TL-06-DD |
| Phiên bản | 2.0 (cập nhật từ bản 1.0 ngày 18/11/2026 của repo CodeDream-HocCode, khi đó chỉ có web học code) |
| Ngày | 2026-12-02 |
| Người duyệt | ⚠️ Cần xác nhận: chủ dự án, đại diện giáo viên và người phụ trách pháp chế (xem [Câu hỏi mở](#câu-hỏi-mở), số 1) |
| Trạng thái | Bản nháp chờ duyệt |
| Chuẩn | ISO/IEC/IEEE 29148 (yêu cầu kiểm chứng được), arc42 mục 8 (khái niệm xuyên suốt: dữ liệu), OWASP ASVS 4.0 L1 chương V6 (lưu trữ) và V8 (bảo vệ dữ liệu); Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP (chỉ tóm tắt kỹ thuật, **cần pháp chế xác nhận**) |
| Phạm vi code | `hoc-code/`, `qldt/`, `hoc-online/`, `scripts/`, `compose.yaml`, `.gitignore` — cây làm việc nhánh `gop-monorepo` ngày 02/12/2026, **gồm cả thay đổi chưa commit** (ví dụ `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs`, `hoc-online/src/CodeDream.HocOnline/Program.cs` đang ở trạng thái sửa) |
| Quyết định liên quan | [ADR-0003 Lưu file JSON](adr/0003-luu-file-json.md), [ADR-0001 Dùng tài khoản QLĐT](adr/0001-dung-tai-khoan-qldt.md), [ADR-0007 DeepCode cùng mã nguồn](adr/0007-web-deepcode-cung-ma-nguon.md) |

## Phạm vi tài liệu

Tài liệu này trả lời cho cả hệ sinh thái: **lưu gì, ở đâu, ai ghi, có dữ liệu cá nhân nào (nhất là của trẻ em), giữ bao lâu, sao lưu thế nào, dữ liệu nào đi qua tích hợp**. Người đọc: lập trình viên, vận hành, pháp chế; về sau dùng làm hồ sơ với đối tác hoặc cơ quan quản lý về dữ liệu học sinh.

Tài liệu **không** chứa từ điển dữ liệu chi tiết từng trường, từng bảng; phần đó nằm ở ba tài liệu con (mục lục bên dưới). Ở đây chỉ có danh mục kho, phân loại và vòng đời.

Mức độ: mỗi dòng ghi **Đã làm** (có trong code, kèm nguồn `đường-dẫn:dòng`) hoặc **Đề xuất** (chưa có trong code). Không có dòng nào trộn hai loại. Mọi thời hạn lưu theo chính sách đều là "⚠️ Cần xác nhận": chủ dự án chưa đưa quyết định.

Ký hiệu: ★ dữ liệu cá nhân · ★★ dữ liệu cá nhân của học sinh (có thể là trẻ em, xem mục 5.1) · 🔑 bí mật xác thực.

## Mục lục bộ thiết kế dữ liệu

| Tài liệu | Hệ thống | Nội dung |
| --- | --- | --- |
| **06-thiet-ke-du-lieu.md** (tài liệu này) | Cả hệ sinh thái | Danh mục kho, mô hình khái niệm, dữ liệu qua tích hợp, phân loại dữ liệu cá nhân, thời hạn lưu, sao lưu |
| [06.1-DL-hoc-code.md](06.1-DL-hoc-code.md) | Web học code HocCode (phần chung CodeDream và DeepCode) | Từ điển dữ liệu các file JSON/JSONL trong `du-lieu/` và kho bài `Data/`, `DataDeepCode/` |
| [06.2-DL-qldt.md](06.2-DL-qldt.md) | QLĐT (API PostgreSQL, web Blazor, app di động) | Từ điển 44 bảng PostgreSQL, xoá mềm, nhật ký thao tác, kho file, Google Drive |
| [06.3-DL-hoc-online.md](06.3-DL-hoc-online.md) | Lớp học online HocOnline | Chat, buổi, bảng trắng, ảnh kiểm tra, thư mục lớp, ghi hình, giám sát AI |

Web tuyển sinh **không có mã trong repo**: dữ liệu của nó chỉ được mô tả qua phần nhận ở QLĐT và HocCode (mục 4).

Tài liệu liên quan: kiến trúc [05-kien-truc.md](05-kien-truc.md), ma trận phân quyền (phần dữ liệu × vai trò) [04-ma-tran-phan-quyen.md](04-ma-tran-phan-quyen.md), đặc tả API [07-dac-ta-api.md](07-dac-ta-api.md), triển khai – vận hành [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md), bảo mật – dữ liệu cá nhân – sổ rủi ro [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

## 1. Nguyên tắc thiết kế dữ liệu

| # | Nguyên tắc | Mức độ | Nguồn |
| --- | --- | --- | --- |
| 1 | **Một nguồn gốc cho tài khoản và hồ sơ**: tài khoản, mật khẩu, vai trò, học viên, phụ huynh, lớp, ghi danh nằm ở CSDL QLĐT. HocCode và HocOnline không lưu mật khẩu; chỉ chuyển tên/mật khẩu sang `POST /api/v1/auth/login` của QLĐT | Đã làm | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:69-76`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| 2 | HocCode và HocOnline lưu dữ liệu phát sinh (bài nộp, chat, ảnh…) ở **file trên đĩa**, không dùng CSDL quan hệ | Đã làm | `hoc-code/src/CodeDream.HocCode/Program.cs:68-77`, `hoc-online/src/CodeDream.HocOnline/Program.cs:20` |
| 3 | Mỗi thương hiệu một thư mục dữ liệu / một CSDL riêng (CodeDream và DeepCode không trộn bài nộp, chat) | Đã làm ở HocCode, HocOnline, CSDL QLĐT; **chưa rõ** ở kho file QLĐT (xem [Vấn đề mở](#vấn-đề-mở), số 5) | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:4-10`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:7-11`, `qldt/src/CodeDream.Api/.env.deepcode.example:22` |
| 4 | Dữ liệu phát sinh không vào git | Đã làm | `.gitignore:37-43`, `.gitignore:49`, `.gitignore:60-68` |
| 5 | Bài nộp, phiên Robo **chỉ ghi thêm** (append-only) và `fsync` để mất điện không làm hỏng dữ liệu cũ | Đã làm | `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:22-26`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:87`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:88-91`; phiên Robo được `fsync` vì ghi qua `BaiNopStore.GhiDong`: `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:152` |
| 6 | QLĐT **xoá mềm** mặc định cho thực thể kế thừa `Base`: lệnh `Remove` đổi thành đặt `deleted_at`, và có bộ lọc mặc định `deleted_at IS NULL`. **Nhưng** nhiều truy vấn chủ động bỏ bộ lọc (`IgnoreQueryFilters`) để đọc lại bản ghi đã xoá mềm (họ tên người dùng, học viên, phiếu đánh giá, điểm danh…), và lead đã xoá mềm tự khôi phục khi cùng mã phiên nộp lại bài test. Bảng nối nhiều-nhiều không kế thừa `Base` nên không xoá mềm (mục 6.1) | Đã làm | bộ lọc mặc định: `qldt/src/CodeDream.Api/Data/AppDb.cs:729-730`; `Remove` → xoá mềm: `qldt/src/CodeDream.Api/Data/AppDb.cs:785`, `qldt/src/CodeDream.Api/Data/AppDb.cs:797-802`; bỏ bộ lọc: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:281`, `qldt/src/CodeDream.Api/Services/DanhGiaBuoiService.cs:35`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:54`, `qldt/src/CodeDream.Api/Services/CuoiKhoaService.cs:171`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:35-38`; khôi phục lead (chỉ khi lần nộp có kết quả test): `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:113-120` |
| 7 | Thu thập tối thiểu khi gọi AI: prompt Robo gửi đề, code, kết quả chấm, câu hỏi; **không** gửi họ tên, mã học viên | Đã làm | `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:119-137` |
| 8 | Giám sát AI ở lớp online chạy mô hình **trong trình duyệt học sinh**; máy chủ nhận nhãn, số đếm, **từ khoá** (trình duyệt OCR màn hình học sinh, đối chiếu danh sách từ khoá trong `wwwroot/nhan-dien/cau-hinh.json`; lưu vào cảnh báo và manifest) và ảnh bằng chứng khi đã có cảnh báo | Đã làm | `hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`, `hoc-online/src/CodeDream.HocOnline/Program.cs:37-39`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:169-170`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:26-27`, chi tiết ở [06.3-DL-hoc-online.md](06.3-DL-hoc-online.md) |
| 9 | Thời hạn lưu được quy định bằng chính sách và có công cụ xoá/ẩn danh tự động cho mọi kho có dữ liệu học sinh | **Đề xuất** (hiện chỉ một số kho của HocOnline có hạn xoá, mục 6) | — |
| 10 | Mã hoá dữ liệu cá nhân khi lưu (at rest) | **Đề xuất** (không thấy trong code; chỉ khoá Google Drive của QLĐT được mã hoá bằng Data Protection) | `qldt/src/CodeDream.Api/Program.cs:34-37`, `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:145` |

## 2. Danh mục kho dữ liệu theo hệ thống

Đường dẫn trong bảng tính từ thư mục nội dung của từng ứng dụng, trừ khi ghi rõ. Cột "Phân loại" theo mục 5.

### 2.1 Web học code HocCode (thương hiệu CodeDream)

Thư mục dữ liệu `ThuongHieu:ThuMucDuLieu`, mặc định `du-lieu` (`hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:27`), nằm trong `hoc-code/src/CodeDream.HocCode/`. Tất cả: Đã làm.

| Kho | Đường dẫn | Định dạng | Nội dung chính | Phân loại | Ghi bởi | Nguồn |
| --- | --- | --- | --- | --- | --- | --- |
| Bài nộp | `du-lieu/bai-nop/<userId>.jsonl` | JSON Lines, chỉ ghi thêm | Mã bài, ngôn ngữ, **code**, kết quả, thời điểm; gắn `userId` QLĐT | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:68`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:7-16`, `hoc-code/src/CodeDream.HocCode/TienDo/BaiNopStore.cs:47` |
| Phiên Robo + hạn mức | `du-lieu/phien/<mã học viên>.jsonl` | JSON Lines, chỉ ghi thêm | Câu hỏi học sinh tự gõ, câu trả lời Robo, bộ đếm gợi ý, hạn mức (+1/−1). Tên file = `userId`, hoặc mã cookie ẩn danh; chuỗi lạ thì băm SHA-256 | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:53`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:77-86`, `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:177-178` |
| Hỏi thầy cô | `du-lieu/hoi-dap.json` | Một file JSON, ghi file tạm rồi đổi tên | `HocSinhUserId`, `HocVienId`, **`HocSinhTen`**, lớp, người dạy, code, test, tin nhắn | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:73`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:37-62`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:127-129` |
| Đánh dấu bài | `du-lieu/danh-dau/<userId>.json` | JSON | Danh sách mã bài học sinh đánh dấu | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:69` |
| Thử thách mỗi ngày | `du-lieu/thu-thach/<userId>.json` | JSON | Ngày → mã bài, chuỗi ngày | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:71` |
| Robo phiêu lưu | `du-lieu/phieu-luu/<userId>.json` | JSON | Sao, số lần nộp từng màn | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/Program.cs:51` |
| Đề thi | `du-lieu/de-thi/<mã đề>.json`, `de-thi/da-bo/` | JSON | Đề, bài riêng (test ẩn, lời giải), lớp được giao, **họ tên người tạo/sửa** | ★ (người dạy) | Thầy cô | `hoc-code/src/CodeDream.HocCode/Program.cs:77`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:38-50`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:171-184` |
| Lượt làm đề | `du-lieu/de-thi/lam/<mã đề>/<userId>.json` | JSON | `UserId`, **`HoTen`**, giờ bắt đầu/kết thúc, mọi lần nộp kèm code | ★★ | Máy chủ | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:56-64`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:200-205` |
| Bài thầy cô soạn | `du-lieu/soan-bai/` | JSON | Bài, test ẩn, lời giải mẫu, **họ tên người sửa**, lịch sử tối đa 50 lần sửa | ★ (người dạy) | Thầy cô | `hoc-code/src/CodeDream.HocCode/Program.cs:42`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:17`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:78` |
| Nhà cung cấp AI đang chọn | `du-lieu/nha-cung-cap.json` | JSON | Tên nhà cung cấp | Không | Thầy cô, quản trị | `hoc-code/src/CodeDream.HocCode/Program.cs:30-35` |
| MySQL chấm bài SQL | `du-lieu/mysql/` (+ `mat-khau-quan-tri.txt`) | Thư mục dữ liệu MySQL | CSDL mẫu cho bài SQL (mỗi file `Data/sql/csdl/<tên>.sql` được nạp thành `mau_<tên>`) | 🔑 (mật khẩu quản trị MySQL) | MySQL | `hoc-code/src/CodeDream.HocCode/appsettings.json:83`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:35`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:43`, `hoc-code/src/CodeDream.HocCode/ChayCode/MaySql.cs:82-84` |
| Bí mật | `api-keys.json` | JSON | Khoá AI, khoá tích hợp QLĐT, khoá tích hợp tuyển sinh | 🔑 | Vận hành / `scripts/codedream.py` | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:29`, `.gitignore:39-40` |
| Kho bài (chỉ đọc, trong git) | `Data/` (`chuong/<id>/chuong.json`, `bai/`, `goi-y/`, `test-an/*.json.gz`, `kiem-tra/*.py`), `goi-y-chung.json`, `phieu-luu.json`, `sql/csdl/` | JSON, gzip, Python, SQL | Nội dung học, không có dữ liệu cá nhân. **Không có trường lời giải** trong bài | Không | Người soạn bài | `hoc-code/src/CodeDream.HocCode/Services/ThuongHieu.cs:25`, `hoc-code/src/CodeDream.HocCode/Program.cs:39-50`, `hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:5-22` |
| Kết quả kiểm thử Robo | `KiemThu/ket-qua-*.json` | JSON | Kết quả bộ kiểm thử chất lượng | Không | Bộ kiểm thử | `.gitignore:37` |

Chỉ trong bộ nhớ (mất khi khởi động lại), Đã làm:

- Lớp của người dạy (kèm danh sách học viên): mỗi lần gọi QLĐT, `QldtClient` ghi kết quả vào bộ nhớ (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:99`); lời gọi không yêu cầu bỏ bộ nhớ thì dùng lại bản đã giữ nếu chưa quá 2 phút (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:96`). Endpoint dùng bản giữ 2 phút này để trả cho trình duyệt (`/toi`) thì bỏ danh sách học viên (`HocVien = null`: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:124`).
- Danh sách chương được học của học sinh giữ 60 giây (`hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:28`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:31-33`); không giữ họ tên.

Riêng `GET /api/thay-co/lop` **luôn gọi lại QLĐT** (`boQuaBoNho: true`, không lấy từ bộ nhớ 2 phút: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:166`) và trả nguyên danh sách học viên, gồm **tài khoản và mật khẩu học code dạng rõ**, xuống trình duyệt thầy cô; trang thầy cô hiển thị/xuất ra file. Dữ liệu này không ghi đĩa ở HocCode (trường `MatKhauHocCode`: `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`; route: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:176-177`, trả nguyên danh sách lớp kèm học viên: `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:163-166`; hiển thị/xuất: `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:419`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:424`). Vì `QldtClient` ghi mọi kết quả vào bộ nhớ (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:99`), danh sách kèm mật khẩu dạng rõ vẫn nằm trong bộ nhớ tiến trình HocCode tới lần gọi sau hoặc khi khởi động lại.

Cookie đăng nhập chứa `userId`, họ tên, vai trò, `hocVienId` (claim: `hoc-code/src/CodeDream.HocCode/HoiDap/NguoiDung.cs:36-44`); cookie do `AddCookie` của ASP.NET tạo (`hoc-code/src/CodeDream.HocCode/Program.cs:83-92`), code không tự cấu hình mã hoá — việc cookie được bảo vệ bằng ASP.NET Data Protection là hành vi mặc định của framework, không thấy trong code của dự án (⚠️ Cần xác nhận, [Câu hỏi mở](#câu-hỏi-mở), số 19); cookie ẩn danh `hv` sống 365 ngày, dùng làm tên file phiên khi chưa đăng nhập (`hoc-code/src/CodeDream.HocCode/Program.cs:150`). HocCode **không** cấu hình nơi lưu khoá Data Protection (tìm `AddDataProtection` trong `hoc-code/src` không thấy) → ⚠️ Cần xác nhận khoá nằm ở đâu trên máy chủ thật ([Câu hỏi mở](#câu-hỏi-mở), số 8).

### 2.2 DeepCode (cùng mã HocCode, khác cấu hình)

Đã làm. Cùng cấu trúc kho như mục 2.1, khác đường dẫn:

| Khác biệt | CodeDream | DeepCode | Nguồn |
| --- | --- | --- | --- |
| Thư mục dữ liệu phát sinh | `du-lieu/` | `du-lieu-deepcode/` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:6` |
| Kho bài | `Data/` | `DataDeepCode/` (không có `phieu-luu.json`, không có `sql/`: thư mục `hoc-code/src/CodeDream.HocCode/DataDeepCode/` trên nhánh `gop-monorepo` chỉ gồm `chuong/` và `goi-y-chung.json`, kiểm bằng liệt kê thư mục ngày 03/12/2026) | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:5` |
| File bí mật | `api-keys.json` | `api-keys.deepcode.json` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10` |
| MySQL chấm SQL | Bật | Tắt (`Sql:BatTat=false`) → không có `du-lieu-deepcode/mysql/` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:17-19` |
| Cookie | `hoc_code_dang_nhap`, `hv` | `deepcode_dang_nhap`, `deepcode_hv` | `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:7-8` |
| CSDL QLĐT | `codedream_qldt` | `deepcode_qldt` | `qldt/src/CodeDream.Api/.env.example:22`, `qldt/src/CodeDream.Api/.env.deepcode.example:22` |
| Dữ liệu HocOnline | `du-lieu/` | `du-lieu/DeepCode/` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:96`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:11` |
| File ghi hình | `hoc-online/livekit/ghi-hinh/CodeDream/` | `hoc-online/livekit/ghi-hinh/DeepCode/` | `hoc-online/src/CodeDream.HocOnline/appsettings.json:32`, `hoc-online/src/CodeDream.HocOnline/appsettings.DeepCode.json:8` |

### 2.3 QLĐT

Tất cả: Đã làm.

| Kho | Vị trí | Nội dung chính | Phân loại | Nguồn |
| --- | --- | --- | --- | --- |
| CSDL PostgreSQL | CSDL `DB_NAME` (mặc định `codedream_qldt`), chạy trong Docker `postgres:16-alpine`, volume `codedream-pg` | 44 bảng thực thể (`DbSet`): người dùng, học viên, phụ huynh, lớp, buổi, ghi danh, điểm danh, đánh giá, thanh toán, lương, lead, thông báo, Zalo, nhật ký thao tác, cấu hình… Khoá chính UUID sinh ở ứng dụng | ★★, ★, 🔑 | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:14`, `qldt/src/CodeDream.Api/Data/AppDb.cs:20-63`, `compose.yaml:9-19`; UUID: `qldt/src/CodeDream.Api/Data/AppDb.cs:728`, `qldt/src/CodeDream.Api/Data/AppDb.cs:790` |
| Nhật ký thao tác | Bảng `nhat_ky_thao_tac` | Người làm, IP, đường dẫn, giá trị cũ/mới; che mật khẩu, mã liên kết Zalo, ảnh QR, bí mật trong `cau_hinh`; **không che** SĐT, địa chỉ, ngày sinh, số tài khoản | ★, ★★ | `qldt/src/CodeDream.Api/Data/AppDb.cs:388`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170` |
| Kho file (lưu trữ) | `LUU_TRU_DIR`, mặc định `du-lieu/luu-tru` dưới thư mục chạy API | Nội dung file trong "Lưu trữ": ảnh đánh giá cuối buổi, phiếu cuối khoá / học thử, ảnh / video lớp (ảnh, video, PDF) trong cây "Lớp học / &lt;tên lớp&gt;", và tài liệu chung của trung tâm ngoài cây lớp | ★★ | thư mục: `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76`, `.gitignore:49`; nội dung: `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:10-13`, `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:19-24`, `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:193-196`; nơi gọi lưu: `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:90`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:105`, `qldt/src/CodeDream.Api/Endpoints/LopHocEndpoints.cs:262` |
| Khoá Data Protection | `KHOA_BAO_VE_DIR`, mặc định `du-lieu/khoa-bao-ve` | Khoá giải mã bí mật Google Drive; trên Windows khoá được bọc thêm bằng DPAPI của máy, macOS/Linux không bọc | 🔑 | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:77`, `qldt/src/CodeDream.Api/Program.cs:34-37` |
| Sao lưu link học | `du-lieu/sao-luu/link-hoc-<thời điểm>.json` | Link học cũ trước khi gán link lớp online | Không | `qldt/src/CodeDream.Api/Services/LopHocService.cs:91` |
| Google Drive (tuỳ chọn) | Thư mục Drive do admin cấu hình | File thư mục lớp (đánh giá, phiếu, ảnh/video lớp), theo chế độ lưu (chỉ máy chủ / chỉ Drive / cả hai). Chế độ khác "máy chủ" thì file được xếp hàng và tiến trình nền `HangDoiDriveNen` gửi lên Drive | ★★ | cấu hình chế độ: `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:58-67`; xếp hàng: `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:102-128`; gửi nền: `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:8`, `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:24-25` |
| Bí mật | `qldt/src/CodeDream.Api/.env` / `.env.deepcode` | `JWT_SECRET`, mật khẩu CSDL, `ADMIN_PASSWORD`, khoá tích hợp | 🔑 | `scripts/codedream.py:392-417` |
| Bí mật Zalo | Bảng `cau_hinh` | `zalo_app_secret`, `zalo_access_token`… **dạng rõ** (chỉ khoá Drive được mã hoá) | 🔑 | tên khoá: `qldt/src/CodeDream.Shared/Models/Operations.cs:297-299`; ghi rõ: `qldt/src/CodeDream.Api/Services/ZaloService.cs:81`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:809-810`; chỉ khoá Drive qua `BaoVe.Protect`: `qldt/src/CodeDream.Api/Services/DriveLuuTruService.cs:145` |
| Trình duyệt (web Blazor) | `localStorage` khoá `cd_token` | JWT đăng nhập | 🔑 | `qldt/src/CodeDream.Ui/Services/ApiClient.cs:111` |
| App di động | `SecureStorage` khoá `cd_token`; Android `allowBackup="false"` | JWT đăng nhập | 🔑 | `qldt/src/CodeDream.Mobile/MauiProgram.cs:29-37`, `qldt/src/CodeDream.Mobile/Platforms/Android/AndroidManifest.xml:3` |

Trường dữ liệu cá nhân chính (chi tiết ở [06.2-DL-qldt.md](06.2-DL-qldt.md)): học viên có ngày sinh, trường, SĐT, email, **tài khoản và mật khẩu học code dạng rõ** (`qldt/src/CodeDream.Shared/Models/Student.cs:21-43`); người dùng có `mat_khau_ban_dau` dạng rõ, địa chỉ, số tài khoản ngân hàng (`qldt/src/CodeDream.Shared/Models/User.cs:54-101`). Mật khẩu học sinh mặc định `123456` (`qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:140`). Giảm nhẹ đã có, **một phần**: khi học sinh tự đặt lại mật khẩu (quên mật khẩu), QLĐT ghi mật khẩu băm vào `nguoi_dung` và chỉ xoá `hoc_vien.mat_khau_hoc_code`, **không** đụng `nguoi_dung.mat_khau_ban_dau` (`qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:113-117`); khi tự đổi mật khẩu (đang đăng nhập), xoá cả `mat_khau_ban_dau` và `mat_khau_hoc_code` (`qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:146-152`). Mật khẩu dạng rõ **có thể quay lại**: thao tác "Cấp lại" mật khẩu học sinh đưa về `123456` và ghi lại `mat_khau_hoc_code` dạng rõ (`qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:40-55`, chú thích `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:115`); admin đặt hoặc cấp lại mật khẩu cho nhân sự cũng ghi lại `mat_khau_ban_dau` dạng rõ (`qldt/src/CodeDream.Api/Services/AuthService.cs:155`, `qldt/src/CodeDream.Api/Services/AuthService.cs:239`).

### 2.4 Lớp học online HocOnline

Thư mục dữ liệu `ThuMucDuLieu`, mặc định `du-lieu` dưới `hoc-online/src/CodeDream.HocOnline/` (`hoc-online/src/CodeDream.HocOnline/Program.cs:20`). Tất cả: Đã làm.

| Kho | Đường dẫn | Nội dung chính | Phân loại | Nguồn |
| --- | --- | --- | --- | --- |
| Chat lớp | `du-lieu/chat/{lopId}/{yyyy-MM-dd}.jsonl` | Danh tính, họ tên, vai trò người gửi/nhận, nội dung tin, phạm vi; tin của Trợ lý AI có thể kèm cảnh báo (danh tính, họ tên học sinh, loại, lý do) | ★★ | `hoc-online/src/CodeDream.HocOnline/Program.cs:67`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:9-19`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:91-98` |
| File buổi | `du-lieu/buoi/{lopId:N}/{buoiId:N}.json` | Học viên, giờ vào, có phép; người dạy, giờ vào | ★★ | `hoc-online/src/CodeDream.HocOnline/Program.cs:81`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:109` |
| Bảng trắng | `du-lieu/bang/{lopId:N}.json` | Nét vẽ, chữ, danh tính người vẽ | ★★ | `hoc-online/src/CodeDream.HocOnline/Program.cs:83` |
| Ảnh kiểm tra | `du-lieu/anh/{lopId:N}/` | **Ảnh màn hình và ảnh camera (mặt) học sinh**, ≤ 3 MB/ảnh | ★★ (hình ảnh) | `hoc-online/src/CodeDream.HocOnline/Program.cs:62`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:11-12` |
| Thư mục lớp | `du-lieu/thu-muc-lop/{lopId:N}/` | Ảnh lưu từ lớp + file kèm (danh tính, `hocVienId`, họ tên, người lưu) | ★★ (hình ảnh) | `hoc-online/src/CodeDream.HocOnline/Program.cs:72`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:11-12` |
| Cài đặt thiết bị lớp | `du-lieu/thiet-bi-lop/{lopId:N}.json` | Bắt buộc cam/màn hình, họ tên người đổi | ★ (người dạy) | `hoc-online/src/CodeDream.HocOnline/Program.cs:46`, `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:49` |
| Chế độ thử | `du-lieu/che-do-thu.json` | Bật/tắt, họ tên người đổi | ★ (quản trị) | `hoc-online/src/CodeDream.HocOnline/Program.cs:79`, `hoc-online/src/CodeDream.HocOnline/Lop/CheDoThu.cs:9` |
| Giám sát AI — cài đặt lớp | `du-lieu/nhan-dien/lop/{lopId:N}.json` | Bật/tắt giám sát, họ tên người đổi | ★ | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:17`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:33` |
| Giám sát AI — cảnh báo | `du-lieu/nhan-dien/canh-bao/{lopId:N}/{yyyy-MM-dd}.jsonl` | Danh tính, họ tên học sinh, loại cảnh báo, nhãn, từ khoá, đánh giá của người dạy | ★★ (dữ liệu hành vi) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:34` |
| Giám sát AI — ảnh bằng chứng | `du-lieu/nhan-dien/bang-chung/{lopId:N}/{id}.jpg` | **Ảnh màn hình học sinh** lúc có cảnh báo | ★★ (hình ảnh) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:35` |
| Giám sát AI — mẫu có nhãn | `du-lieu/nhan-dien/nhan/{nhan}/…jpg` + `nhan/manifest.jsonl` | Ảnh màn hình học sinh; manifest có `lopId`, danh tính học sinh (không có họ tên) | ★★ (hình ảnh) | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:25-27`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:36-37` |
| Khoá cookie | `du-lieu/khoa-cookie/` | Khoá Data Protection ký cookie | 🔑 | `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| Bí mật | `bi-mat.json` / `bi-mat.DeepCode.json`, `hoc-online/livekit/.env` | Khoá tích hợp QLĐT, khoá LiveKit | 🔑 | `.gitignore:62-64`, `scripts/codedream.py:531-545` |
| **File ghi hình** | `hoc-online/livekit/ghi-hinh/{ThuongHieu}/{lopId:N}/*.mp4` (egress ghi vào `/out`) | Video phòng chính bố cục `speaker`, tiếng cả lớp | ★★ (hình ảnh, âm thanh) | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:167-173`, `hoc-online/src/CodeDream.HocOnline/Program.cs:70`, `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:18-26`, `hoc-online/livekit/compose.yaml:48-51` |

Chỉ trong bộ nhớ, Đã làm: hồ sơ và lớp lấy từ QLĐT giữ 120 giây (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:14`); trạng thái giám sát AI từng học sinh (lớp `HocVienAi`, `TrangThaiAiLop` gắn vào trạng thái lớp: `hoc-online/src/CodeDream.HocOnline/NhanDien/HopNhatAi.cs:20-21`, `hoc-online/src/CodeDream.HocOnline/NhanDien/HopNhatAi.cs:79-83`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:106-107`), mất khi kết thúc lớp (trạng thái lớp bị bỏ khỏi bộ nhớ: `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:371-372`, `hoc-online/src/CodeDream.HocOnline/Lop/TrangThaiLop.cs:225-229`) hoặc khi tắt giám sát (`hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:501`). Chi tiết ở [06.3-DL-hoc-online.md](06.3-DL-hoc-online.md).

### 2.5 Web tuyển sinh

Không có mã trong repo. Dữ liệu web tuyển sinh **gửi vào** hệ sinh thái được lưu ở QLĐT (bảng `lead`: `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:93-100`) và chấm ở HocCode (không lưu: `hoc-code/src/CodeDream.HocCode/Program.cs:490`); xem mục 4. Web tuyển sinh tự lưu gì, ở đâu: ⚠️ Cần xác nhận ([Câu hỏi mở](#câu-hỏi-mở), số 6).

### 2.6 Log ứng dụng

| Log | Vị trí | Nội dung | Mức độ | Nguồn |
| --- | --- | --- | --- | --- |
| Log server khi chạy bằng `scripts/codedream.py` | `log/<thương hiệu>-<dịch vụ>.log`, ghi nối thêm, không xoay vòng | Đầu ra console của từng server | Đã làm | `scripts/codedream.py:1066`, `scripts/codedream.py:1079-1081`, `.gitignore:33` |
| Log server Windows chạy nền | `hoc-code/trien-khai/log/<tên>.log`, `<tên>-loi.log` | như trên | Đã làm | `hoc-code/trien-khai/chay-server.ps1:49-51`, `.gitignore:45` |
| Nội dung có dữ liệu cá nhân | HocOnline ghi danh tính học sinh (`hv-…`), mã lớp, loại cảnh báo AI vào log | ★★ | Đã làm | `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:579` |
| Nội dung thông báo QLĐT (`[FCM stub]`) | Log QLĐT (như hai dòng đầu: ghi nối thêm, không xoay vòng) | Mỗi thông báo trong app gửi tới người có thiết bị đã đăng ký: QLĐT ghi `user` người nhận, **tiêu đề và nội dung** thông báo ở mức Information (mức mặc định của QLĐT là Information). Trong đó có thông báo đến qua tích hợp HocCode → QLĐT (luồng 5 mục 4: họ tên học sinh, tên lớp, 120 ký tự đầu câu hỏi) và báo vắng phát sinh khi HocOnline chốt điểm danh (luồng 8 mục 4: tên lớp, giờ buổi) — dữ liệu cá nhân đi qua tích hợp rơi vào log QLĐT. Mức ★★ | Đã làm | `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:36`, `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:125-129`, `qldt/src/CodeDream.Api/appsettings.json:4`, route `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:251-257`, nội dung gửi từ HocCode `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:70-72`, báo vắng `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:292`, `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:303-305` |
| Liên kết Zalo theo SĐT | Log QLĐT | Zalo user id và mã hồ sơ phụ huynh / giáo viên vừa được gắn (`PH {id}`, `GV {id}`) | Đã làm | `qldt/src/CodeDream.Api/Services/ZaloService.cs:744` |

Không ứng dụng nào cấu hình nơi ghi log riêng (sink) hay thời hạn giữ log: ⚠️ Cần xác nhận ([Câu hỏi mở](#câu-hỏi-mở), số 3).

## 3. Mô hình khái niệm

Thực thể gốc nằm ở QLĐT; HocCode và HocOnline giữ **khoá tham chiếu** (`userId`, `hocVienId`, `lopId`, `buoiId`) và một bản chép họ tên lúc ghi (nguồn ở đoạn "Nguồn quan hệ" bên dưới và các bảng mục 2.1, 2.4). ⚠️ Cần xác nhận: tài liệu này chưa kiểm hết mọi file của HocCode/HocOnline để khẳng định **chỉ** có các khoá và họ tên đó (ví dụ cảnh báo AI còn có danh tính `hv-…`); danh sách trường đầy đủ ở 06.1, 06.3 ([Câu hỏi mở](#câu-hỏi-mở), số 18).

```
QLĐT (PostgreSQL)
  NguoiDung 1 ── 0..1 HocVien n ── m PhuHuynh
      │               │
      │               └── n GhiDanh m ── 1 LopHoc 1 ── n BuoiHoc 1 ── n DiemDanh
      └── n VaiTro                         │
                                           └── n NguoiDay (NguoiDung: GV, trợ giảng, quản lý)
  Lead (từ web tuyển sinh, chưa phải HocVien)

HocCode (file, theo userId QLĐT)
  userId 1 ── n BaiNop ── 1 BaiHoc n ── 1 Chuong        (kho bài Data/ hoặc DataDeepCode/)
  userId 1 ── n SuKienPhien (theo BaiHoc)               (hoặc mã cookie ẩn danh)
  userId 1 ── n CauHoiThayCo 1 ── n TinNhanHoiDap        (bản chép HocSinhTen, LopId, NguoiDayIds)
  DeThi 1 ── n LuotThi (userId, bản chép HoTen) 1 ── n LanNopThi
  userId 1 ── 1 DanhDau / ThuThach / TienDoPhieuLuu

HocOnline (file, theo lopId / buoiId QLĐT)
  LopHoc 1 ── n FileBuoi (hocVienId, giờ vào) ──► đẩy về QLĐT DiemDanh
  LopHoc 1 ── n TinChat (trong buổi) · 1 BangTrang · n AnhKiemTra · n AnhThuMuc · n FileGhiHinh
  LopHoc 1 ── n CanhBaoAi (danh tính, họ tên) 1 ── 0..1 AnhBangChung
```

Nguồn quan hệ: ghi danh học viên ↔ lớp `qldt/src/CodeDream.Shared/Models/Course.cs:370-387`; học viên → người dùng (`UserId` có thể null, chỉ mục **không** unique, EF khai báo `HasOne(User).WithMany()`, nên CSDL không ép "0..1": ⚠️ Cần xác nhận một người dùng có thể gắn nhiều học viên không, [Câu hỏi mở](#câu-hỏi-mở) số 17) `qldt/src/CodeDream.Shared/Models/Student.cs:35`, `qldt/src/CodeDream.Api/Data/AppDb.cs:142-143`; học viên n–m phụ huynh qua bảng nối `hocvien_phuhuynh` `qldt/src/CodeDream.Shared/Models/Student.cs:77`, `qldt/src/CodeDream.Api/Data/AppDb.cs:144`; người dùng n–m vai trò qua `nguoidung_vaitro` `qldt/src/CodeDream.Shared/Models/User.cs:107`, `qldt/src/CodeDream.Api/Data/AppDb.cs:115`; lớp → giáo viên `qldt/src/CodeDream.Shared/Models/Course.cs:193`; buổi → lớp `qldt/src/CodeDream.Shared/Models/Course.cs:269`; người dạy theo buổi `qldt/src/CodeDream.Shared/Models/Course.cs:348-350`; điểm danh → buổi, học viên `qldt/src/CodeDream.Shared/Models/Operations.cs:40-47`. Sơ đồ là mô hình khái niệm rút gọn; bội số chính xác của các quan hệ phía HocCode/HocOnline lấy theo cách đặt tên file ở mục 2.1, 2.4; bản chép tên ở HocCode `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapStore.cs:40-46`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:64`; tham chiếu lớp/buổi ở HocOnline `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:109`. Từ điển từng thực thể: 06.1–06.3.

Hệ quả thiết kế (Đã làm): đổi họ tên ở QLĐT **không** cập nhật các bản chép trong `hoi-dap.json`, lượt làm đề, cảnh báo AI (không thấy code đồng bộ ngược). Cách đã tìm: trong `hoc-code/src`, `HocSinhTen` chỉ được gán lúc tạo câu hỏi (`hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:56`); các route tích hợp HocCode nhận từ máy chủ khác chỉ gồm chấm bài tuyển sinh và đọc chương/bài/tiến độ (`hoc-code/src/CodeDream.HocCode/Program.cs:162-165`, `hoc-code/src/CodeDream.HocCode/Program.cs:490`, `hoc-code/src/CodeDream.HocCode/Program.cs:522-533`), không có route nhận đổi họ tên; trong `hoc-online/src` không có route `tich-hop` nào nhận lời gọi vào, `QldtClient` chỉ gọi đi (`hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-142`); họ tên trong trạng thái AI chỉ cập nhật trong bộ nhớ khi có mẫu mới (`hoc-online/src/CodeDream.HocOnline/NhanDien/HopNhatAi.cs:124`). Xoá học viên ở QLĐT (xoá mềm) **không** xoá dữ liệu của học viên đó ở HocCode và HocOnline (không có API hay việc nền nào làm việc này; tìm `File.Delete`/`Directory.Delete` trong `hoc-code/src` chỉ thấy thư mục tạm chạy code `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:110`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:158`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:171`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:245`, xoá đề `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:182`, bỏ bản soạn `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:472`).

## 4. Dữ liệu đi qua tích hợp

Mọi lời gọi máy chủ ↔ máy chủ giữa các hệ thống của trung tâm, **trừ đăng nhập** (HocCode, HocOnline gọi API công khai `POST /api/v1/auth/login`, không kèm khoá) **và webhook Zalo** (luồng 12: Zalo gọi QLĐT, QLĐT kiểm chữ ký `X-ZEvent-Signature` thay cho khoá tích hợp: `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181-186`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:521-536`), dùng header `X-Tich-Hop-Key` (`hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:57-60`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:71`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:129`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:93`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:109`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:200`, kiểm ở QLĐT: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:56`). Địa chỉ mặc định là `http://localhost:...` (không TLS) (`hoc-code/src/CodeDream.HocCode/appsettings.json:46-50`). Chi tiết route ở [07-dac-ta-api.md](07-dac-ta-api.md). Tất cả: Đã làm.

| # | Luồng | Route | Dữ liệu cá nhân đi qua | Bên nhận lưu lại? | Nguồn |
| --- | --- | --- | --- | --- | --- |
| 1 | HocCode, HocOnline → QLĐT: đăng nhập | `POST /api/v1/auth/login` | Tên đăng nhập + mật khẩu (rõ, qua HTTP nội bộ) | QLĐT ghi nhật ký đăng nhập (ai, lúc nào, IP). Với đăng nhập qua HocCode/HocOnline, IP ghi là IP kết nối (`RemoteIpAddress`) = IP máy chủ HocCode/HocOnline, **không** phải IP học sinh: QLĐT không đọc `X-Forwarded-For` (không thấy `ForwardedHeaders` trong `qldt/src/CodeDream.Api`), client chỉ gửi tài khoản và mật khẩu | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:69-76`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111`, `qldt/src/CodeDream.Api/Endpoints/AuthEndpoints.cs:21-26`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:64`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:75` |
| 2 | QLĐT → HocCode, HocOnline: hồ sơ học sinh | `GET /api/v1/tich-hop/hoc-code/hoc-sinh/{id}` | QLĐT trả: mã học viên, họ tên, trường, danh sách lớp đang học, chương được học. HocCode chỉ đọc mã, họ tên, lớp, chương (không đọc trường); HocOnline đọc cả trường | HocCode: `QldtClient.HocSinhAsync` không đệm, nhưng `QuyenMuc` giữ danh sách chương được học 60 giây (không giữ họ tên); HocOnline giữ cả hồ sơ trong bộ nhớ 120 giây; không thấy lệnh ghi file hồ sơ trong hai `QldtClient` (họ tên vẫn được chép vào một số file, mục 3) | QLĐT trả: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:65-78` (trường ở dòng 75); HocCode đọc: `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:78-84`; đệm chương: `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:18`, `hoc-code/src/CodeDream.HocCode/LienKet/QuyenMuc.cs:28-33`; HocOnline: `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:115-117`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:179-184` |
| 3 | QLĐT → HocCode, HocOnline: lớp của người dạy | `GET /api/v1/tich-hop/hoc-code/nguoi-day/{id}/lop` | Danh sách học viên: họ tên, `user_id`, **ngày sinh**, trường, **tài khoản + mật khẩu học code dạng rõ** | HocCode (hai việc tách nhau, xem mục 2.1): (1) bộ nhớ: mọi kết quả được ghi vào bộ nhớ, lời gọi thường dùng lại trong 2 phút, endpoint `/toi` dùng bản này thì bỏ danh sách học viên; (2) `GET /api/thay-co/lop` luôn gọi lại QLĐT (bỏ qua bộ nhớ) rồi chuyển nguyên danh sách học viên, kể cả mật khẩu dạng rõ, xuống trình duyệt thầy cô. HocCode không đọc trường ngày sinh (bản ghi `HocVienTrongLop` không có trường này). HocOnline giữ bộ nhớ 120 giây | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:84`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:143-145`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`, `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:96-99`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:124`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:166`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:121-127`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:176-177`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:163-166`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213` |
| 4 | HocCode → QLĐT: quên/đổi mật khẩu, tìm tài khoản | `POST /api/v1/tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau`, `…/doi-mat-khau`, `…/tim-tai-khoan` | Tên đăng nhập, họ tên, **SĐT bố/mẹ**, mật khẩu mới | QLĐT ghi mật khẩu **băm** vào `nguoi_dung.mat_khau`, xoá `hoc_vien.mat_khau_hoc_code`; khi tự đổi xoá thêm `nguoi_dung.mat_khau_ban_dau` | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:167-188`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:113-117`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:146-152` |
| 5 | HocCode → QLĐT: thông báo câu hỏi mới | `POST /api/v1/tich-hop/hoc-code/thong-bao` | Họ tên học sinh, tên lớp, 120 ký tự đầu câu hỏi | QLĐT lưu bảng `thong_bao` | `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:70-72`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:252` |
| 6 | QLĐT → HocCode: chương, bài, tiến độ bài tập | `GET /api/tich-hop/qldt/chuong`, `GET /api/tich-hop/qldt/bai`, `POST /api/tich-hop/qldt/tien-do-bai` | `userId` QLĐT, trạng thái bài | HocCode đọc từ `bai-nop/`, không ghi thêm. QLĐT (bên nhận kết quả tiến độ) **lưu** số bài đã xong / số bài giao (`btvn_xong`, `btvn_tong`) trong bảng `nhac_tu_dong` và dùng để nhắc học sinh / báo phụ huynh qua Zalo OA | `hoc-code/src/CodeDream.HocCode/Program.cs:522-533`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:230`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:257`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:267`, `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:430`, `qldt/src/CodeDream.Shared/Models/Operations.cs:363-365` |
| 7 | QLĐT → HocOnline: lịch buổi, điểm danh | `GET /api/v1/tich-hop/hoc-code/lop/{id}/buoi`, `GET /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh` | Danh sách học viên (họ tên), điểm danh, đơn báo nghỉ | Chỉ bộ nhớ: lịch buổi theo lớp giữ `LichHoc:GiuLichGiay` = 60 giây (QLĐT lỗi thì dùng bản cũ ≤ 6 giờ); điểm danh của buổi giữ 20 giây, họ tên học viên được nhớ theo lớp. Không thấy lệnh ghi file trong hai chỗ này; điểm danh online do HocOnline tự tạo thì nằm ở file buổi (luồng 8) | QLĐT: `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:190`, `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:212`; HocOnline gọi: `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:129-136`, `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:161-162`; đệm lịch: `hoc-online/src/CodeDream.HocOnline/Lop/LichHoc.cs:131-150`, `hoc-online/src/CodeDream.HocOnline/appsettings.json:45`; đệm điểm danh: `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:460`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:515-535` |
| 8 | HocOnline → QLĐT: điểm danh, giờ vào lớp người dạy | `POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online`, `POST /api/v1/tich-hop/hoc-code/buoi/{id}/gv-vao-lop` | `hocVienId`, giờ vào; giờ vào người dạy (sinh khoản trừ lương) | QLĐT lưu `diem_danh`, `gv_vao_lop`, `khoan_tru_luong`; HocOnline giữ file buổi đến 30 ngày. **Dây chuyền sang bên thứ ba:** khi `ket_thuc` (chốt), em đang học chưa có dòng điểm danh được ghi **vắng**, hoặc **có phép** nếu có đơn báo nghỉ đã duyệt; dòng đã có (của ai ghi cũng vậy) giữ nguyên. **Chỉ em vừa bị ghi vắng** mới được QLĐT báo cho phụ huynh: lưu `thong_bao` trong app (và cho tài khoản riêng của học sinh nếu có), đồng thời gửi tin Zalo OA theo cấu hình "Tự động gửi" **kể cả phụ huynh chưa có tài khoản app** — chuỗi HocOnline → QLĐT → Zalo. Mẫu tin Zalo báo vắng mặc định có họ tên học sinh, lớp, giờ; admin sửa được mẫu | `qldt/src/CodeDream.Api/Endpoints/TichHopHocCodeEndpoints.cs:236-244`; chốt: `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:260-271`; chỉ em vắng vào danh sách báo: `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:275`; báo vắng `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:291-307`; gửi app + Zalo `qldt/src/CodeDream.Api/Services/ThongBaoService.cs:42-67`; Zalo `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:585-624`; mẫu mặc định `qldt/src/CodeDream.Shared/Dtos/NhacTuDongDtos.cs:181`; admin sửa mẫu qua `PUT` cấu hình nhắc tự động `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:163-164` |
| 9 | Web tuyển sinh → QLĐT: lead | `POST /api/v1/tich-hop/tuyen-sinh/lead`, `PUT /api/v1/tich-hop/tuyen-sinh/lead/{id}` | Tên học viên tiềm năng (tuổi 3–80), tên phụ huynh, SĐT, địa chỉ, trình độ, điểm và kết quả bài test | QLĐT lưu bảng `lead`. Không thấy việc nền nào xoá lead (hai việc nền của QLĐT là hàng đợi Drive và nhắc tự động); chỉ có xoá tay = xoá mềm, và lead đã xoá mềm có thể tự khôi phục khi cùng mã phiên nộp lại kèm kết quả bài test | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:26-40`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:42`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:93-100`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:113-120`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:203`, `qldt/src/CodeDream.Api/Services/CrmService.cs:95`, `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:8`, `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:9` |
| 10 | QLĐT → web tuyển sinh: lead, khoá học, người dùng | `GET /api/v1/tich-hop/tuyen-sinh/lead`, `GET /api/v1/tich-hop/tuyen-sinh/lead/{id}`, `GET /api/v1/tich-hop/tuyen-sinh/khoa-hoc`, `GET /api/v1/tich-hop/tuyen-sinh/nguoi-dung/{id}` | Như luồng 9 + người phụ trách | ⚠️ Cần xác nhận (không có mã web tuyển sinh) | `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:67-83`, `qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:166-201` |
| 11 | Web tuyển sinh → HocCode: chấm bài test | `POST /api/tich-hop/tuyen-sinh/cham` | Code bài test, **không** kèm định danh | Không lưu | `hoc-code/src/CodeDream.HocCode/Program.cs:490`, `hoc-code/src/CodeDream.HocCode/Program.cs:549-550` |
| 12 | Zalo OA → QLĐT: sự kiện webhook (dữ liệu **chảy vào**) | `POST /api/v1/zalo/webhook` (Zalo gọi, kiểm chữ ký `X-ZEvent-Signature`) | Zalo user id người nhắn / quan tâm OA; **SĐT** người dùng Zalo gửi về khi bấm "Chia sẻ" (sự kiện `user_submit_info`); nội dung tin nhắn (chỉ đọc để tìm mã liên kết `CD-XXXXXX`) | (a) SĐT: QLĐT so với SĐT của mọi phụ huynh có SĐT và mọi giáo viên / trợ giảng đang hoạt động; khớp thì tự gắn Zalo user id vào hồ sơ (`zalo_user_id`, `zalo_lien_ket_luc`), không ghi đè hồ sơ đã gắn Zalo khác, không gắn học sinh theo số; giới hạn: QLĐT bỏ qua lần chia sẻ số khi trong 24 giờ đã gửi tới Zalo đó từ 3 tin loại `lien_ket` trở lên (bộ đếm tính số **tin `lien_ket` QLĐT đã gửi**, gồm cả tin xác nhận liên kết bằng mã và tin "mã không đúng", không phải số lần chia sẻ số); số không lưu thành cột riêng. (b) Zalo **chưa liên kết với hồ sơ nào** (điều kiện duy nhất là Zalo user id chưa gắn với phụ huynh, học viên hay người dùng nào; có thể là người lạ, cũng có thể là phụ huynh / giáo viên đã có hồ sơ nhưng chưa liên kết Zalo) khi vừa quan tâm OA, nhắn tin không có mã, chia sẻ số không khớp: QLĐT gửi lời mời chia sẻ / tin trả lời và **lưu Zalo user id + nội dung tin QLĐT gửi đi vào bảng `zalo_tin_nhan`** (không gắn hồ sơ nào). Người nhắn mã sai hoặc hết hạn cũng nhận tin "Mã … không đúng hoặc đã hết hạn" và tin này cũng được lưu vào `zalo_tin_nhan`. (c) Bỏ quan tâm: xoá Zalo user id khỏi hồ sơ, **không** xoá các dòng `zalo_tin_nhan` | webhook `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:181-186`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:521-536`; nhắn tin `qldt/src/CodeDream.Api/Services/ZaloService.cs:541-551`; quan tâm `qldt/src/CodeDream.Api/Services/ZaloService.cs:598-602`; chia sẻ SĐT `qldt/src/CodeDream.Api/Services/ZaloService.cs:604-609`; bỏ quan tâm `qldt/src/CodeDream.Api/Services/ZaloService.cs:611-619`; lời mời + lưu `zalo_tin_nhan` `qldt/src/CodeDream.Api/Services/ZaloService.cs:638-690`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:685-688`; tin trả lời lưu `zalo_tin_nhan` `qldt/src/CodeDream.Api/Services/ZaloService.cs:501-505`; khớp SĐT và gắn hồ sơ `qldt/src/CodeDream.Api/Services/ZaloService.cs:706-754` (giới hạn `qldt/src/CodeDream.Api/Services/ZaloService.cs:694`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:709-714`; tin loại `lien_ket` khác: `qldt/src/CodeDream.Api/Services/ZaloService.cs:564-565`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:577-578`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:584`; điều kiện "chưa liên kết": `qldt/src/CodeDream.Api/Services/ZaloService.cs:629-631`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:640`; lọc `qldt/src/CodeDream.Api/Services/ZaloService.cs:725-748`); cột bảng `qldt/src/CodeDream.Shared/Models/Operations.cs:623-637`, `qldt/src/CodeDream.Api/Data/AppDb.cs:406` |

Dịch vụ ngoài nhận dữ liệu (Đã làm):

| Dịch vụ | Bên gửi | Dữ liệu | Nguồn |
| --- | --- | --- | --- |
| Google Gemini, Anthropic Claude (và cấu hình Groq/OpenRouter/OpenAI) | HocCode (Robo) | Đề bài, code học sinh, kết quả chấm, câu hỏi tự gõ, lịch sử 12 tin; không có họ tên | `hoc-code/src/CodeDream.HocCode/AI/GeminiProvider.cs:73`, `hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:126-137`, `hoc-code/src/CodeDream.HocCode/appsettings.json:105` |
| LiveKit (máy chủ phương tiện, README mô tả VPS Oracle Singapore) | Trình duyệt HocOnline | Luồng video camera, màn hình, micro của học sinh và người dạy | `hoc-online/README.md:161`, publish track ở trình duyệt học sinh: `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:324-326`; quyền xem: `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-355` |
| LiveKit (như trên) | Máy chủ HocOnline (Twirp `RoomService/SendData`, gửi tới mọi phòng của lớp) | Gói dữ liệu theo chủ đề: `chat` (tin chat lớp kèm danh tính và **họ tên người gửi**, cả tin hệ thống do AI tạo), `ai-canh-bao` (cảnh báo AI kèm danh tính, **họ tên**, loại, lý do), `ai` (trạng thái AI theo học sinh), `diem-danh` (dòng điểm danh kèm **họ tên** học sinh, gửi người dạy), `anh` (thông báo ảnh kiểm tra: danh tính học sinh, loại ảnh, tên file hoặc lỗi), `bang` (bảng trắng), `thiet-bi`… Mã vào phòng (JWT) mang `sub` = danh tính và `name` = **họ tên** người dùng; trình duyệt trình mã này cho LiveKit. Nếu LiveKit đặt ở VPS nước ngoài thì các dữ liệu này cũng ra nước ngoài | `hoc-online/src/CodeDream.HocOnline/Lop/DieuPhoiLop.cs:124-132`, `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:69-75`; chat `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:172`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:9`, `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:44`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:691`; cảnh báo AI `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:398`, `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:177`; `ai` `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:718`; điểm danh `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:719-720`; ảnh `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:211-212`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:223-227`; bảng `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:46`; thiết bị `hoc-online/src/CodeDream.HocOnline/Lop/GiamSatThietBi.cs:494`; mã vào phòng `hoc-online/src/CodeDream.HocOnline/LiveKit/MaTruyCap.cs:69-70`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpoints.cs:125` |
| Zalo OA | QLĐT | Tin nhắc tới Zalo user id phụ huynh/học sinh/người dạy; nội dung ghép từ mẫu: mẫu mặc định có họ tên học sinh, lớp, giờ, ngày, với nhắc bài tập về nhà có link bài; mẫu cho người dạy có tên người dạy, lớp, sĩ số. Admin sửa được mẫu, nên nội dung thực tế theo cấu hình. Báo vắng phát sinh từ HocOnline (luồng 8). Chiều ngược lại Zalo **gửi vào** QLĐT SĐT và Zalo user id: luồng 12 | người nhận: phụ huynh `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:477`, học sinh `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:484`, người dạy `qldt/src/CodeDream.Api/Services/NhacTuDongService.cs:495`; mẫu mặc định `qldt/src/CodeDream.Shared/Dtos/NhacTuDongDtos.cs:165-199`; sửa mẫu `qldt/src/CodeDream.Api/Endpoints/TienIchEndpoints.cs:163-164` |
| Google Drive | QLĐT | File thư mục lớp: đánh giá, phiếu, ảnh/video lớp (khi chế độ lưu khác "máy chủ") | cấu hình `qldt/src/CodeDream.Api/Endpoints/LuuTruEndpoints.cs:58-67`; xếp hàng `qldt/src/CodeDream.Api/Services/LuuFileLopService.cs:102-128`; gửi nền `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:8`, `qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:24-25` |

Gửi dữ liệu học sinh ra nước ngoài (máy chủ AI, VPS LiveKit, Drive) có thể thuộc diện "chuyển dữ liệu cá nhân ra nước ngoài" — **cần pháp chế xác nhận** ([Câu hỏi mở](#câu-hỏi-mở), số 10).

## 5. Phân loại dữ liệu cá nhân

### 5.1 Học sinh có phải trẻ em không

Code không lưu ràng buộc tuổi cho học viên (trường `NgaySinh` có thể trống: `qldt/src/CodeDream.Shared/Models/Student.cs:21`). Dấu hiệu đối tượng là trẻ em, Đã làm trong code: nhóm tuổi bài học `cap1`, `cap2`, `cap3`, `daihoc` (`hoc-code/src/CodeDream.HocCode/Models/BaiHoc.cs:10`), Robo được dặn nói với "em nhỏ 6–10 tuổi" ở `cap1` (`hoc-code/src/CodeDream.HocCode/TroGiang/PromptBuilder.cs:38`), lead nhận tuổi từ 3 (`qldt/src/CodeDream.Api/Endpoints/TichHopTuyenSinhEndpoints.cs:100`). Vì vậy tài liệu coi **mọi dữ liệu học sinh là dữ liệu có thể của trẻ em** (★★). Độ tuổi thực tế: ⚠️ Cần xác nhận ([Câu hỏi mở](#câu-hỏi-mở), số 4).

### 5.2 Thang phân loại (Đề xuất)

Thang này là **Đề xuất** của tài liệu (code không có trường phân loại). Đối chiếu với khái niệm "dữ liệu cá nhân cơ bản / nhạy cảm" và quy định riêng về trẻ em của Nghị định 13/2023/NĐ-CP và Luật Bảo vệ dữ liệu cá nhân 2025: **cần pháp chế xác nhận**.

| Mức | Tên | Ví dụ trong hệ sinh thái | Yêu cầu tối thiểu đề xuất |
| --- | --- | --- | --- |
| M0 | Công khai / nội dung | Kho bài `Data/`, khoá học | Không |
| M1 | Nội bộ | Cấu hình lớp, lịch, link học | Chỉ người trong trung tâm |
| M2 | Dữ liệu cá nhân cơ bản của người lớn ★ | Họ tên, SĐT, email người dạy, phụ huynh; người sửa bài/đề | Phân quyền, nhật ký truy cập |
| M3 | Dữ liệu cá nhân của học sinh ★★ | Họ tên, ngày sinh, trường, code, câu hỏi, bài nộp, điểm, nhận xét, điểm danh, chat | Như M2 + căn cứ đồng ý của cha mẹ/người giám hộ + thời hạn lưu |
| M4 | Hình ảnh, âm thanh, hành vi của học sinh ★★ | Ảnh kiểm tra, ảnh bằng chứng AI, mẫu có nhãn, thư mục lớp, file ghi hình, cảnh báo AI | Như M3 + thời hạn ngắn + hạn chế người xem + ⚠️ pháp chế xác định có phải dữ liệu nhạy cảm không |
| M5 | Tài chính ★ | Số tài khoản, ảnh QR ngân hàng, lương, thanh toán | Như M2 + chỉ admin/chính chủ |
| S | Bí mật xác thực 🔑 | Mật khẩu (kể cả dạng rõ), JWT, khoá API, khoá tích hợp, khoá Data Protection | Không lưu dạng rõ, không ghi log, không vào gói không mã hoá |

### 5.3 Phân loại theo kho (Đã làm: hiện trạng)

Cột "Mức cao nhất" và "Trẻ em" là **đánh giá của tài liệu** khi áp thang Đề xuất ở mục 5.2 (code không có trường phân loại) và căn cứ mục 5.1; nội dung từng kho lấy theo nguồn code ở mục 2.x được dẫn trong cột Nguồn. Cột "Mã hoá khi lưu" là hiện trạng code.

| Kho | Hệ thống | Mức cao nhất | Trẻ em | Mã hoá khi lưu | Nguồn |
| --- | --- | --- | --- | --- | --- |
| CSDL `codedream_qldt` / `deepcode_qldt` | QLĐT | M3, M5, S (`mat_khau_hoc_code`, `mat_khau_ban_dau` dạng rõ; bí mật Zalo dạng rõ) | Có | Không thấy trong code (ngoài khoá Drive). Học sinh tự đặt lại mật khẩu: xoá `mat_khau_hoc_code`; tự đổi: xoá cả `mat_khau_hoc_code` và `mat_khau_ban_dau`; "Cấp lại" ghi lại `mat_khau_hoc_code` = `123456` dạng rõ (mục 2.3) | `qldt/src/CodeDream.Shared/Models/Student.cs:39-43`, `qldt/src/CodeDream.Shared/Models/User.cs:54`, `qldt/src/CodeDream.Shared/Models/Operations.cs:297-299`, `qldt/src/CodeDream.Api/Services/ZaloService.cs:81`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:113-117`, `qldt/src/CodeDream.Api/Services/QuenMatKhauService.cs:146-152`, `qldt/src/CodeDream.Api/Services/TaiKhoanHocSinh.cs:40-55` |
| Nhật ký thao tác | QLĐT | M3, M5 (giá trị cũ/mới không che SĐT, địa chỉ, ngày sinh, số TK) | Có | Không | `qldt/src/CodeDream.Api/Data/NhatKy.cs:168-170` |
| Kho file `LUU_TRU_DIR`, Google Drive | QLĐT | M4 | Có | Không thấy | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76` |
| `du-lieu/bai-nop`, `phien`, `hoi-dap.json`, `de-thi/lam` | HocCode | M3 | Có | Không | mục 2.1 |
| `du-lieu/de-thi`, `soan-bai` | HocCode | M2 | Không | Không | mục 2.1 |
| `du-lieu/chat`, `buoi`, `bang` | HocOnline | M3 | Có | Không | mục 2.4 |
| `du-lieu/anh`, `thu-muc-lop`, `nhan-dien/bang-chung`, `nhan-dien/nhan`, `nhan-dien/canh-bao`, `livekit/ghi-hinh` | HocOnline | M4 | Có | Không | mục 2.4 |
| `api-keys*.json`, `.env*`, `bi-mat*.json`, `livekit/.env` (file do `scripts/codedream.py` ghi) | Cả ba | S | — | Không (file rõ; trên macOS/Linux `chmod 0600`, Windows không đặt quyền) | `scripts/codedream.py:104-110`, nơi gọi `scripts/codedream.py:141`, `scripts/codedream.py:374`, `scripts/codedream.py:478`, `scripts/codedream.py:578`, `scripts/codedream.py:617` |
| `khoa-bao-ve/` (khoá Data Protection QLĐT) | QLĐT | S | — | Windows: khoá được bọc bằng DPAPI của máy; macOS/Linux: không bọc. Quyền file do ASP.NET tự ghi, script không đặt quyền: ⚠️ Cần xác nhận quyền thực tế trên máy chủ ([Câu hỏi mở](#câu-hỏi-mở), số 16) | `qldt/src/CodeDream.Api/Program.cs:34-37` |
| `khoa-cookie/` (khoá Data Protection HocOnline) | HocOnline | S | — | Không cấu hình bọc khoá trong code; quyền file do ASP.NET tự ghi, script không đặt quyền: ⚠️ Cần xác nhận quyền thực tế trên máy chủ ([Câu hỏi mở](#câu-hỏi-mở), số 16) | `hoc-online/src/CodeDream.HocOnline/Program.cs:91-93` |
| `log/*.log` | Cả ba | M3 (danh tính học sinh, cảnh báo AI) | Có | Không | mục 2.6 |

## 6. Vòng đời và thời hạn lưu

### 6.1 Cơ chế xoá đã có trong code

| Dữ liệu | Hệ thống | Xoá tự động (Đã làm) | Xoá tay (Đã làm) | Nguồn |
| --- | --- | --- | --- | --- |
| Bài nộp, phiên Robo, hỏi đáp, đánh dấu, thử thách, phiêu lưu, lượt làm đề | HocCode | **Không có** | Không có API xoá (route `DELETE` duy nhất trong `hoc-code/src`: xoá đề, xoá bài khỏi đề, bỏ bản soạn — `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:58`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:76`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:32`) | Các lệnh `File.Delete`/`Directory.Delete` duy nhất trong `hoc-code/src`: thư mục tạm chạy code `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:110`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:158`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:171`, `hoc-code/src/CodeDream.HocCode/ChayCode/BoChayCode.cs:245`; xoá đề `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:182`; bỏ bản soạn `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:472` |
| Đề thi | HocCode | Không | Xoá đề → chuyển sang `de-thi/da-bo/`, **lượt làm bài vẫn giữ** | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:171-184` |
| Mọi bảng PostgreSQL | QLĐT | **Không có** (không thấy việc nền xoá cứng) | Xoá = xoá mềm, bản ghi còn trong CSDL | `qldt/src/CodeDream.Api/Data/AppDb.cs:797-802` |
| Xoá cứng ngoại lệ | QLĐT | — | `DELETE FROM diem_danh` khi bỏ trạng thái điểm danh; xoá ghi danh cũ đã xoá mềm khi ghi danh lại; `TRUNCATE` khi chạy `seed` | `qldt/src/CodeDream.Api/Services/DiemDanhService.cs:228-229`, `qldt/src/CodeDream.Api/Services/GhiDanhService.cs:91`, `qldt/src/CodeDream.Api/Data/SeedDemo.cs:51` |
| Bảng nối nhiều-nhiều | QLĐT | — | Gỡ liên kết học viên – phụ huynh (`hocvien_phuhuynh`) và người dùng – vai trò (`nguoidung_vaitro`) là **xoá cứng**: bảng nối không kế thừa `Base`, không có `deleted_at`, xoá mềm chỉ áp cho `Entries<Base>()`; nhật ký thao tác ghi riêng việc gỡ liên kết | `qldt/src/CodeDream.Api/Data/AppDb.cs:115`, `qldt/src/CodeDream.Api/Data/AppDb.cs:144`, `qldt/src/CodeDream.Api/Data/AppDb.cs:785`, `qldt/src/CodeDream.Api/Data/NhatKy.cs:132-133` |
| File kho lưu trữ | QLĐT | Không | "Xoá vĩnh viễn" trong thùng rác: xoá file trên đĩa, **bản ghi `tep_luu_tru` vẫn xoá mềm** | `qldt/src/CodeDream.Api/Services/LuuTruService.cs:199-207`, `qldt/src/CodeDream.Api/Services/LuuTruService.cs:452` |
| Nhật ký thao tác | QLĐT | **Không có** | Không | `qldt/src/CodeDream.Api/Services/NhatKyService.cs:1-118` (không có lệnh xoá) |
| Chat lớp | HocOnline | Xoá hết khi lớp kết thúc; buổi không kết thúc đúng cách: dọn tin cũ hơn 6 giờ (chạy mỗi giờ cùng việc dọn AI) | — | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:91-103`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:431`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:749` |
| Bảng trắng | HocOnline | Xoá nội dung khi lớp kết thúc | Người dạy xoá hết, hoặc chỉ nét của học sinh (`DELETE /api/lop/{id}/bang`, tham số `chi=hoc-sinh`), ghi ngay xuống file | `hoc-online/src/CodeDream.HocOnline/Lop/BangTrang.cs:247-253`, `hoc-online/src/CodeDream.HocOnline/Lop/DongHoLop.cs:428`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsV3.cs:111-124` |
| File buổi | HocOnline | File sửa lần cuối quá 30 ngày bị xoá **lúc khởi động** máy chủ | — | `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:93`, `hoc-online/src/CodeDream.HocOnline/Lop/DiemDanhLop.cs:119` |
| Ảnh bằng chứng AI, cảnh báo AI | HocOnline | Quá `GiuBangChungNgay` = 7 ngày thì xoá; ảnh bằng chứng mỗi lớp ≤ `BangChungToiDaMb` = 300 MB, quá thì xoá cũ nhất; dọn lúc khởi động và mỗi giờ | — | `hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45-46`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:296-320`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:746`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:764` |
| Mẫu có nhãn `nhan-dien/nhan/` | HocOnline | **Không tự xoá** | Không có API | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:36`, `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:295` |
| Ảnh kiểm tra | HocOnline | Chỉ giới hạn dung lượng: mỗi lớp ≤ 500 MB, quá thì xoá cũ nhất; **không có hạn thời gian** | — | `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:12`, `hoc-online/src/CodeDream.HocOnline/Lop/AnhKiemTra.cs:48` |
| Thư mục lớp | HocOnline | Chỉ giới hạn 2 GB/lớp (từ chối lưu thêm, mã 507); **không có hạn thời gian** | Người dạy xoá từng ảnh (`DELETE /api/lop/{id}/thu-muc/anh/{ten}`, chỉ người dạy) | `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:37`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:100`, `hoc-online/src/CodeDream.HocOnline/Lop/ThuMucLop.cs:120-131`, `hoc-online/src/CodeDream.HocOnline/Lop/LopEndpointsThuMuc.cs:50-54` |
| File ghi hình | HocOnline | **Không có** (không xoá, không giới hạn dung lượng) | Không | `hoc-online/src/CodeDream.HocOnline/Lop/KhoGhiHinh.cs:12-27` |
| Log | Cả ba | **Không xoay vòng, không xoá** | — | `scripts/codedream.py:1079-1081` |

### 6.2 Thời hạn lưu theo chính sách

Chủ dự án chưa đưa thời hạn lưu dữ liệu học sinh. Cột "Đề xuất bản 1.0" chép từ bản 18/11/2026 của tài liệu này (khi đó chỉ có HocCode), **chưa được duyệt**, giữ lại để người duyệt có điểm khởi đầu.

| Dữ liệu | Hiện trạng (Đã làm, mục 6.1) | Chính sách | Đề xuất bản 1.0 (chưa duyệt) | Hành động khi hết hạn (Đề xuất) |
| --- | --- | --- | --- | --- |
| Hồ sơ học viên, phụ huynh (QLĐT) | Giữ vô thời hạn, xoá mềm | ⚠️ Cần xác nhận | — | Xoá cứng hoặc ẩn danh hoá |
| Bài nộp, lượt làm đề (HocCode) | Giữ vô thời hạn | ⚠️ Cần xác nhận | Suốt thời gian học + 2 năm | Ẩn danh hoá (`userId` → mã băm) hoặc xoá file |
| Phiên Robo (HocCode) | Giữ vô thời hạn | ⚠️ Cần xác nhận | 12 tháng | Xoá file |
| Câu hỏi thầy cô (HocCode) | Giữ vô thời hạn | ⚠️ Cần xác nhận | Suốt khoá học + 1 năm | Xoá phần tử |
| Điểm danh, đánh giá, nhận xét (QLĐT) | Giữ vô thời hạn | ⚠️ Cần xác nhận | — | — |
| Lead từ web tuyển sinh (QLĐT) | Giữ vô thời hạn | ⚠️ Cần xác nhận | — | Xoá khi không chuyển thành học viên |
| Nhật ký thao tác (QLĐT) | Giữ vô thời hạn | ⚠️ Cần xác nhận | — | Xoá |
| Ảnh kiểm tra, thư mục lớp (HocOnline) | Chỉ giới hạn dung lượng | ⚠️ Cần xác nhận | — | Xoá |
| File ghi hình (HocOnline) | Giữ vô thời hạn | ⚠️ Cần xác nhận | — | Xoá |
| Ảnh bằng chứng, cảnh báo AI (HocOnline) | 7 ngày (cấu hình) | ⚠️ Cần xác nhận con số 7 ngày | — | (đã có) |
| Mẫu có nhãn AI (HocOnline) | Giữ vô thời hạn | ⚠️ Cần xác nhận (và mục đích sử dụng) | — | Xoá hoặc bỏ danh tính |
| Log máy chủ | Giữ vô thời hạn | ⚠️ Cần xác nhận | 90 ngày | Xoay vòng, xoá |
| Kết quả kiểm thử Robo | Giữ | — | Không giới hạn | — |

Công cụ xoá/ẩn danh tự động theo thời hạn cho HocCode và QLĐT: **Đề xuất** (chưa có). Quy trình xoá theo yêu cầu của chủ thể dữ liệu (phụ huynh yêu cầu xoá dữ liệu con): **Đề xuất** (chưa có API nào xoá dữ liệu một học sinh xuyên hệ thống: route `DELETE` của HocCode chỉ xoá đề/bài soạn — `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:58`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiEndpoints.cs:76`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiEndpoints.cs:32`; xoá học viên ở QLĐT là xoá mềm trong CSDL QLĐT — `qldt/src/CodeDream.Api/Endpoints/HocVienEndpoints.cs:65`, `qldt/src/CodeDream.Api/Data/AppDb.cs:797-802`; không thấy lời gọi tích hợp nào báo xoá sang HocCode/HocOnline, mục 3).

## 7. Sao lưu và khôi phục

### 7.1 Đã làm

| Cơ chế | Phạm vi | Đặc điểm | Nguồn |
| --- | --- | --- | --- |
| Gói chuyển máy `hoc-code/trien-khai/dong-goi-tu-mac.sh` (chạy tay) | `api-keys*.json`, `du-lieu/` và `du-lieu-deepcode/` của HocCode, `.env*` QLĐT, `pg_dump --no-owner --no-privileges` từng CSDL QLĐT, khoá Cloudflare Tunnel nếu có | Một file `tar.gz` tạo với `umask 077`, **không mã hoá**; chứa cả dữ liệu học sinh lẫn bí mật | `hoc-code/trien-khai/dong-goi-tu-mac.sh:76-92`, `hoc-code/trien-khai/dong-goi-tu-mac.sh:96-128` |
| Khôi phục `scripts/codedream.py cai --goi` | Như gói | Đổi tên cấu hình cũ thành `*.truoc-goi-<thời điểm>`; nạp `.sql` chỉ khi CSDL chưa có bảng | `scripts/codedream.py:646-650`, `scripts/codedream.py:700-741` |
| Khôi phục bằng script máy chủ Windows/Linux | Như gói | **Xoá CSDL rồi nạp lại** (`DROP DATABASE` / `dropdb`) | `hoc-code/trien-khai/cai-dat-windows.ps1:105`, `hoc-code/trien-khai/cai-dat-linux.sh:87` |
| Sao lưu link học trước khi gán link lớp online | Chỉ link học | File JSON trong `du-lieu/sao-luu/` | `qldt/src/CodeDream.Api/Services/LopHocService.cs:91` |
| `.gitignore` chặn file sao lưu vào git | `*.sql.gz`, `backups/`, `codedream-chuyen-may-*.tar.gz`, `*.truoc-goi-*` | — | `.gitignore:26-30` |

**Không có** trong gói (so danh sách chép ở `hoc-code/trien-khai/dong-goi-tu-mac.sh:96-128`): kho file QLĐT `LUU_TRU_DIR`, khoá Data Protection QLĐT `KHOA_BAO_VE_DIR` (mất khoá thì phải nhập lại khoá Drive: `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:29-33`), toàn bộ `du-lieu/` của HocOnline, file ghi hình, `bi-mat*.json`, `hoc-online/livekit/.env`. README gốc cũng ghi kho file QLĐT "chưa nằm trong gói chuyển máy" (`README.md:81`).

**Không thấy** sao lưu định kỳ tự động, không có RPO/RTO trong code. Cách đã tìm: `pg_dump` chỉ xuất hiện trong gói chạy tay (`hoc-code/trien-khai/dong-goi-tu-mac.sh`) và các chú thích nạp lại (`scripts/codedream.py:736`, `hoc-code/trien-khai/cai-dat-linux.sh:89`, `hoc-code/trien-khai/cai-dat-windows.ps1:108`); tác vụ định lịch duy nhất là chạy server khi đăng nhập Windows (`hoc-code/trien-khai/cai-dat-windows.ps1:163-166`); hai việc nền của QLĐT là hàng đợi Drive và nhắc tự động (`qldt/src/CodeDream.Api/Services/HangDoiDriveNen.cs:8`, `qldt/src/CodeDream.Api/Services/NhacTuDongNen.cs:9`). Sao lưu ngoài code (cron trên máy chủ, ổ đĩa…): ⚠️ Cần xác nhận ([Câu hỏi mở](#câu-hỏi-mở), số 5).

### 7.2 Đề xuất

| # | Đề xuất | Lý do |
| --- | --- | --- |
| 1 | Sao lưu định kỳ (hằng ngày) CSDL QLĐT của cả hai thương hiệu, `du-lieu*/` của HocCode, `du-lieu/` của HocOnline, kho file QLĐT, khoá Data Protection | Hiện chỉ có gói chạy tay |
| 2 | Mã hoá bản sao lưu và gói chuyển máy; tách bí mật khỏi gói dữ liệu | Gói chứa dữ liệu trẻ em và khoá dạng rõ |
| 3 | Quyết định có sao lưu file ghi hình, ảnh kiểm tra hay không (dung lượng lớn, dữ liệu M4) | Gắn với thời hạn lưu mục 6.2 |
| 4 | Thử khôi phục định kỳ và ghi biên bản | Chưa có bằng chứng khôi phục thành công |
| 5 | Bản sao lưu phải tuân theo cùng thời hạn lưu (xoá bản sao lưu cũ) | Tránh giữ dữ liệu đã hết hạn trong bản sao lưu |

Lịch, nơi lưu, RPO/RTO: ⚠️ Cần xác nhận ([Câu hỏi mở](#câu-hỏi-mở), số 5); cách làm cụ thể ở [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md).

## 8. Hướng chuyển HocCode sang CSDL quan hệ (Đề xuất)

Giữ từ bản 1.0, chưa có trong code. Lý do vẫn còn: ghi file JSON khó truy vấn chéo học sinh, khó xoá theo thời hạn, không có nhật ký truy cập ([ADR-0003](adr/0003-luu-file-json.md)).

| Bảng đề xuất | Từ | Khoá / chỉ mục đề xuất |
| --- | --- | --- |
| `bai_nop` | `bai-nop/*.jsonl` | PK `id`; chỉ mục (`user_id`, `bai_id`, `luc`) |
| `phien_su_kien` | `phien/*.jsonl` | chỉ mục (`hoc_vien`, `bai_id`, `luc`) |
| `cau_hoi`, `tin_nhan`, `cau_hoi_test` | `hoi-dap.json` | chỉ mục (`lop_id`, `trang_thai`), (`hoc_sinh_user_id`) |
| `de_thi`, `luot_thi`, `lan_nop_thi` | `de-thi/` | chỉ mục (`de_id`, `user_id`) |
| `han_muc` | bộ nhớ + `phien` | (`khoa`, `ngay`) |
| `nhat_ky_truy_cap` | mới | (`nguoi_xem`, `luc`) |

Cách chuyển đề xuất: viết công cụ chuyển một lần (đọc file → ghi bảng), chạy song song một thời gian trước khi tắt lưu file.

## Vấn đề mở

Code và tài liệu khác lệch nhau; ghi cả hai nguồn, không tự chọn bên đúng.

| # | Tài liệu / README nói | Code làm | Nguồn tài liệu | Nguồn code |
| --- | --- | --- | --- | --- |
| 1 | README HocCode: phiên, hạn mức "hiện ở bộ nhớ, khởi động lại là mất" | Phiên và hạn mức ghi file `phien/*.jsonl`, dựng lại sau khởi động | `hoc-code/README.md:497` | `hoc-code/src/CodeDream.HocCode/TroGiang/PhienStore.cs:88-92` |
| 2 | README HocOnline: "Tin nhắn lưu ở `du-lieu/chat/`" và khuyên "đặt thời hạn xoá … tin nhắn" | Chat đã tự xoá khi kết thúc lớp / tin cũ hơn 6 giờ | `hoc-online/README.md:39`, `hoc-online/README.md:210` | `hoc-online/src/CodeDream.HocOnline/Lop/ChatLop.cs:91-103` |
| 3 | README HocOnline: giám sát AI "mặc định **tắt**" | Lớp chưa có file cài đặt → giám sát **bật** (thu thập dữ liệu AI mặc định) | `hoc-online/README.md:186` | `hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:20` |
| 4 | README HocOnline: cam/màn hình học sinh "không vào bản ghi" | Máy chủ ghi `RoomComposite` không lọc track; việc học sinh không vào bản ghi dựa vào quyền xem do **trình duyệt học sinh** tự đặt | `hoc-online/README.md:42-43` | `hoc-online/src/CodeDream.HocOnline/LiveKit/QuanTriPhong.cs:167-173`, `hoc-online/src/CodeDream.HocOnline/wwwroot/hoc-vien.js:353-355` |
| 5 | `.env.example` và `.env.deepcode.example` cùng đặt `LUU_TRU_DIR=du-lieu/luu-tru`, `KHOA_BAO_VE_DIR=du-lieu/khoa-bao-ve` (đường dẫn tương đối theo thư mục chạy) — trái với nguyên tắc tách dữ liệu hai thương hiệu ở HocCode/HocOnline | Code lấy đúng giá trị biến môi trường | `qldt/src/CodeDream.Api/.env.example:38-42`, `qldt/src/CodeDream.Api/.env.deepcode.example:38-42` | `qldt/src/CodeDream.Api/Infrastructure/AppConfig.cs:76-77` |
| 6 | README gốc: "CSDL chỉ được nạp khi còn trống … không ghi đè" | Đúng với `scripts/codedream.py`, nhưng script máy chủ Windows/Linux `DROP DATABASE` rồi nạp | `README.md:101` | `hoc-code/trien-khai/cai-dat-windows.ps1:105`, `hoc-code/trien-khai/cai-dat-linux.sh:87` |
| 7 | Bản 1.0 của tài liệu này: web học code "chỉ giữ `userId`, họ tên (trong cookie và câu hỏi), `hocVienId`, `lopId`" | HocCode còn lưu họ tên học sinh trong lượt làm đề, họ tên người dạy trong đề thi và bài soạn | `git show HEAD:hoc-code/docs/06-thiet-ke-du-lieu.md` mục 1 | `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:64`, `hoc-code/src/CodeDream.HocCode/DeThi/DeThiStore.cs:43-46`, `hoc-code/src/CodeDream.HocCode/SoanBai/SoanBaiStore.cs:17` |
| 8 | `.gitignore` ghi thư mục `du-lieu/` HocOnline chứa "mật khẩu giáo viên tự sinh" | Không tìm thấy code HocOnline ghi mật khẩu ra đĩa (chỉ `QldtClient` chuyển mật khẩu khi đăng nhập) | `.gitignore:59` | `hoc-online/src/CodeDream.HocOnline/Qldt/QldtClient.cs:107-111` |
| 9 | Tài liệu thiết kế HocOnline: không gửi `mat_khau_hoc_code` ra trình duyệt | Đúng ở HocOnline; HocCode lại gửi mật khẩu học code xuống trình duyệt thầy cô | `hoc-online/docs/thiet-ke.md:62` | `hoc-code/src/CodeDream.HocCode/LienKet/QldtClient.cs:26`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapEndpoints.cs:176-177`, `hoc-code/src/CodeDream.HocCode/HoiDap/HoiDapService.cs:163-166`, `hoc-code/src/CodeDream.HocCode/wwwroot/thay-co/thay-co.js:213` |

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai duyệt tài liệu này (chủ dự án, đại diện giáo viên, pháp chế)? | Chủ dự án | Trạng thái tài liệu |
| 2 | Thời hạn lưu từng loại dữ liệu học sinh ở mục 6.2 (hồ sơ, bài nộp, phiên Robo, hỏi đáp, điểm danh, đánh giá, ảnh, ghi hình, mẫu AI)? Có dùng con số "Đề xuất bản 1.0" không? | Chủ dự án, pháp chế | Chính sách dữ liệu cá nhân; công cụ xoá cần viết |
| 3 | Log ứng dụng của ba hệ thống ghi ở đâu trên máy chủ thật, giữ bao lâu? Nhật ký thao tác QLĐT giữ bao lâu? | Vận hành, pháp chế | Dung lượng đĩa; log có danh tính học sinh |
| 4 | Độ tuổi thực tế của học viên (có học sinh dưới 16 tuổi, dưới 7 tuổi không)? Trung tâm đã có văn bản đồng ý của cha mẹ/người giám hộ cho từng mục đích (học, Robo gửi code sang AI, ghi hình, ảnh kiểm tra, giám sát AI mặc định bật) chưa? | Chủ dự án, pháp chế | Căn cứ xử lý dữ liệu trẻ em |
| 5 | Có sao lưu định kỳ ngoài code không? Lịch, nơi lưu, ai giữ gói chuyển máy (không mã hoá), RPO/RTO bao nhiêu? | Vận hành | Rủi ro mất dữ liệu và lộ dữ liệu |
| 6 | Web tuyển sinh tự lưu dữ liệu lead/bài test ở đâu, bao lâu? Lead không chuyển thành học viên thì xoá khi nào? | Chủ dự án / người giữ repo tuyển sinh | Dữ liệu trẻ em đi qua tích hợp |
| 7 | Hai thương hiệu QLĐT chạy cùng thư mục có dùng chung kho file và khoá Data Protection không ([Vấn đề mở](#vấn-đề-mở), số 5)? | Vận hành | Tách dữ liệu hai thương hiệu |
| 8 | Khoá Data Protection của HocCode (mã hoá cookie) nằm ở đâu trên máy chủ thật, có sao lưu không? | Vận hành | Đăng xuất hàng loạt khi chuyển máy |
| 9 | Ai được đọc `du-lieu/nhan-dien/nhan/` (ảnh màn hình học sinh, không tự xoá), dùng vào việc gì? | Chủ dự án | Mục đích xử lý, thời hạn |
| 10 | Đã đánh giá chuyển dữ liệu ra nước ngoài chưa: code/câu hỏi học sinh tới Google/Anthropic, video học sinh qua VPS LiveKit (README ghi Singapore), file lên Google Drive? Có hợp đồng xử lý dữ liệu không? — **cần pháp chế xác nhận** | Pháp chế | Hồ sơ dữ liệu cá nhân |
| 11 | Có tiếp tục lưu mật khẩu học code và `mat_khau_ban_dau` dạng rõ trong CSDL QLĐT không? | Chủ dự án | Phân loại mức S; sổ rủi ro |
| 12 | Groq, OpenRouter, OpenAI khai báo trong `hoc-code/src/CodeDream.HocCode/appsettings.json:13-43` có thực sự được dùng (có nhận dữ liệu học sinh) không? | Lập trình viên HocCode | Danh sách bên nhận dữ liệu |
| 13 | Thứ tự ưu tiên rủi ro dữ liệu và phạm vi loại trừ (ví dụ học phí, CRM/lead có thuộc phạm vi tài liệu dữ liệu không)? | Chủ dự án | Mức chi tiết mục 2.3, 6.2 |
| 14 | Thư mục Google Drive của QLĐT giữ file bao lâu, ai có quyền, xoá file trên QLĐT có xoá trên Drive không? | Vận hành | Thời hạn lưu M4 |
| 15 | Khi phụ huynh yêu cầu xoá dữ liệu của con, quy trình xoá xuyên QLĐT, HocCode, HocOnline, bản sao lưu là gì? | Chủ dự án, pháp chế | Quyền của chủ thể dữ liệu |
| 16 | Thư mục khoá Data Protection `khoa-bao-ve/` (QLĐT) và `khoa-cookie/` (HocOnline) có quyền file thế nào trên máy chủ thật (script không đặt quyền; trên macOS/Linux khoá QLĐT không được bọc DPAPI)? | Vận hành | Phân loại mức S, mục 5.3 |
| 17 | Một người dùng QLĐT có thể gắn với nhiều hồ sơ học viên không (CSDL không ép `user_id` duy nhất trên `hoc_vien`)? | Lập trình viên QLĐT | Mô hình khái niệm mục 3; file HocCode theo `userId` có thể gộp dữ liệu nhiều học viên |
| 18 | Ngoài `userId`, `hocVienId`, `lopId`, `buoiId`, danh tính `hv-…` và họ tên, HocCode/HocOnline còn giữ định danh học sinh nào khác không? | Lập trình viên HocCode, HocOnline | Phạm vi dữ liệu cá nhân, mục 3 |
| 19 | Cookie đăng nhập HocCode dựa vào bảo vệ mặc định của ASP.NET (không cấu hình trong code): có chấp nhận như vậy không, khoá nằm ở đâu (xem số 8)? | Lập trình viên HocCode, vận hành | Bảo vệ cookie chứa họ tên, vai trò |
