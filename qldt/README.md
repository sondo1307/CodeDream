# Phần mềm Quản lý Đào tạo — Code Dream

Hệ thống quản lý toàn bộ vòng đời học viên (từ lead đến tái tục) cho trung tâm
tin học **Code Dream** — web + app cho nhân viên và app cho phụ huynh/học sinh.

Tài liệu đặc tả: **SRS — Phần mềm Quản lý Đào tạo Code Dream**.

## Kiến trúc

Toàn bộ viết bằng **C# / .NET 10**. Một API + một CSDL dùng chung; web và mobile dùng chung một bộ giao diện Blazor.

| Thành phần    | Công nghệ                       | Thư mục                 |
| ------------- | ------------------------------- | ----------------------- |
| Backend / API | ASP.NET Core Minimal API + EF Core | `src/CodeDream.Api`  |
| Cơ sở dữ liệu | PostgreSQL 16                   | —                       |
| Model & DTO   | Thư viện C# dùng chung          | `src/CodeDream.Shared`  |
| Giao diện     | Blazor + Tabler                 | `src/CodeDream.Ui`      |
| Web           | Blazor WebAssembly              | `src/CodeDream.Web`     |
| App di động   | .NET MAUI Blazor Hybrid (iOS + Android) | `src/CodeDream.Mobile` |
| Thông báo đẩy | Firebase Cloud Messaging        | ⏳ đang stub (ghi log)   |

## Bắt đầu

Chạy từ **thư mục gốc monorepo** (một lệnh cài đủ PostgreSQL, cấu hình, build rồi bật API + web + web học code):

```bash
./run.sh                          # CodeDream: API :8080, web :3000, học code :3100
./run.sh --thuong-hieu deepcode   # DeepCode:  API :4080, web :4000, học code :4100
```

Lần chạy đầu script tạo `src/CodeDream.Api/.env` (DeepCode: `.env.deepcode`) từ file mẫu `.env.example` / `.env.deepcode.example`
và in mật khẩu admin (tài khoản `admin`). API đọc file theo biến `ENV_FILE`, không có thì đọc `.env`
(ở thư mục đang chạy, rồi cạnh `CodeDream.Api.csproj`); tự tạo DB, migrate, seed khi khởi động.
Địa chỉ API và web học code của giao diện web nằm ở `src/CodeDream.Web/wwwroot/appsettings.json`
(DeepCode: `appsettings.DeepCode.json`, bật bằng `ASPNETCORE_ENVIRONMENT=DeepCode`).

### Dữ liệu mẫu

```bash
cd src/CodeDream.Api && dotnet run -- seed         # XÓA sạch dữ liệu nghiệp vụ rồi nạp mới
cd src/CodeDream.Api && dotnet run -- seed --giu   # chỉ thêm, giữ dữ liệu cũ
```

Mật khẩu mẫu: nhân viên & phụ huynh có tài khoản dùng `123456`.

### App di động

Project `src/CodeDream.Mobile` không nằm trong `CodeDream.slnx` để `dotnet build` chạy được trên máy chưa cài công cụ mobile. Cần:

- MAUI workload: `sudo dotnet workload install maui`
- iOS: Xcode bản đầy đủ. Android: Android SDK + JDK 17 (`dotnet build -t:InstallAndroidDependencies -f net10.0-android src/CodeDream.Mobile -p:AndroidSdkDirectory=$HOME/Library/Android/sdk -p:AcceptAndroidSDKLicenses=True`).

```bash
dotnet build -t:Run -f net10.0-android src/CodeDream.Mobile
```

Địa chỉ API của app đặt ở `src/CodeDream.Mobile/MauiProgram.cs`.

### Giao diện

Dùng [Tabler](https://tabler.io) (CSS thuần, MIT) tại `src/CodeDream.Ui/wwwroot/vendor/tabler`, tùy chỉnh thương hiệu ở `wwwroot/theme.css`; không cần Node. Icon nằm trong `Components/Icon.razor`.

### Thay đổi lược đồ CSDL

```bash
dotnet tool restore
cd src/CodeDream.Api && dotnet ef migrations add <TenMigration> -o Data/Migrations
```

API tự áp dụng migration khi khởi động. CSDL do backend Go cũ tạo được nhận diện tự động và giữ nguyên dữ liệu.

## Tính năng Sale đang tạm tắt

CRM, lead, báo cáo tuyển sinh và lương sale đang tắt bằng cờ `TinhNang.Sale` (`src/CodeDream.Shared/TinhNang.cs`). Dữ liệu vẫn giữ nguyên; đổi cờ thành `true` để bật lại.

## Link lớp học online (hoc-online)

Đặt `HOC_ONLINE_URL` trong `.env` của API (địa chỉ https công khai của web `hoc-online`; trống = tắt). Khi đã đặt:

- Mở lớp **Online** hoặc sửa lớp sang Online mà để trống Link học → tự điền `{HOC_ONLINE_URL}/lop/{id lớp}`.
- Admin bấm **"Gán link học online"** ở trang Lớp học (`POST /api/v1/lop-hoc/gan-link-hoc-online`): mọi lớp Online có link khác
  link chuẩn được thay link mới, kèm các buổi chưa dạy ghi riêng đúng link cũ của lớp. Trước khi đổi, link cũ được sao lưu ra
  `du-lieu/sao-luu/link-hoc-{yyyyMMdd-HHmmss}.json` (dưới thư mục chạy API). Chạy lại không đổi gì và không sinh file mới.
  Không chạy khi `HOC_ONLINE_URL` còn là `localhost`.
- Khôi phục từ file sao lưu (mỗi phần tử `lop[]` có `id`, `link_cu`, `buoi[]` có `id`, `link_cu`), ví dụ sinh lệnh SQL:

  ```bash
  jq -r 'def q: "\u0027" + gsub("\u0027"; "\u0027\u0027") + "\u0027";
    .lop[] | "UPDATE lop_hoc SET link_hoc = \(.link_cu|q) WHERE id = \(.id|q);",
    (.buoi[] | "UPDATE buoi_hoc SET link_hoc = \(.link_cu|q) WHERE id = \(.id|q);")' \
    du-lieu/sao-luu/link-hoc-....json > khoi-phuc.sql
  # xem lại khoi-phuc.sql rồi chạy trong psql của đúng CSDL (codedream_qldt / deepcode_qldt)
  ```

### Lịch và điểm danh từ lớp học online

Hợp đồng đầy đủ: `hoc-online/docs/thiet-ke.md` mục 13. Cùng khoá `TICH_HOP_HOC_CODE_KEY` (header `X-Tich-Hop-Key`), không đổi lược đồ:

- `GET /api/v1/tich-hop/hoc-code/lop/{id}/buoi?tu=&den=`: buổi của lớp (kể cả buổi hủy, `dien_ra = false`), giờ `+07:00`.
- `GET /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh`: buổi, học viên đang học, điểm danh, đơn báo nghỉ.
- `POST /api/v1/tich-hop/hoc-code/buoi/{id}/diem-danh-online {items, ket_thuc}`: lớp online ghi có mặt / muộn / có phép khi học sinh
  vào lớp; `ket_thuc = true` thì em chưa có dòng thành vắng (có phép nếu đơn báo nghỉ đã duyệt), buổi thành đã dạy, báo phụ huynh một lần.
  Dòng lớp online ghi có ghi chú chuẩn (`Có mặt (lớp online)`, `Muộn N phút (lớp online)`, `Không vào lớp (lớp online)`,
  `Có phép (lớp online)`); người sửa trạng thái hoặc ghi chú trong QLĐT thì lớp online không bao giờ ghi đè dòng đó nữa.
  Luật từng dòng: `Services/DiemDanhOnline.cs` (hàm thuần). Nhật ký ghi nguồn "Lớp học online (tích hợp)".
- `/nguoi-day/{id}/lop` thêm lớp có buổi người đó dạy thay / là người dạy (hôm qua → ngày mai), cờ `day_thay`.
- Hộp điểm danh hiện dấu `🖥 …` cho dòng do lớp online ghi; bấm "Lưu" mà không đổi trạng thái thì giữ nguyên ghi chú và giờ vào.

## Tự động gửi Zalo OA

Admin cấu hình ở trang **Zalo OA → tab "Tự động gửi"**: nhắc lịch học, nhắc BTVN trên web học code (chưa làm / đã làm x/y, kèm link
bài), báo vắng học, báo cáo tiến độ (phụ huynh / học sinh) và nhắc lịch dạy, nhắc đánh giá cuối buổi (giáo viên). Mỗi hành động bật/tắt,
giờ gửi, người nhận, mẫu tin riêng. Tab "Liên kết": tạo mã Zalo cho học sinh, bố mẹ, giáo viên. Job nền quét mỗi phút, không gửi trùng.
Chi tiết, biến môi trường (`HOC_CODE_PUBLIC_URL`, `NHAC_TU_DONG_TAT`) và giới hạn: `docs/nhac-tu-dong.md`.

## Học code theo tuần

Chi tiết lớp có tab **Học code theo tuần** (ai xem được lớp với quyền `lop_lich:view`; người chỉ dạy thay không thấy): mỗi học viên, mỗi tuần
có số bài đúng mới / số lượt nộp trên web học code, dòng cộng cả lớp, biểu đồ, chọn 4 / 8 / 12 / 26 tuần, xuất CSV. Cổng phụ huynh,
tab **Tiến độ** của con có biểu đồ tương tự. Tin Zalo báo cáo tiến độ kèm câu tuần (biến `{tien_do_tuan}`). Số liệu lấy từ hoc-code
`POST /api/tich-hop/qldt/tien-do-tuan`; web học code lỗi thì trang vẫn mở, báo lỗi tại tab. Chi tiết: `docs/nhac-tu-dong.md`.

## Bảo lưu & tái tục

Trang **Đào tạo → Bảo lưu & tái tục** (Admin, Quản lý — lớp mình, Lễ tân/Kế toán) và nút **Bảo lưu…** ở panel lớp của học viên.
Bảo lưu ghi lại số buổi đã học/còn lại và tiền học phí còn dư; học lại lớp khác thì tiền bảo lưu thành khoản đã đóng của ghi danh mới
(không tính phí hai lần, không tính là doanh thu mới). Danh sách "Cần tái tục" (lớp còn ≤ 4 buổi hoặc vừa xong trong 60 ngày), ghi chăm sóc,
tái tục theo khoá tiếp theo (khoá tiên quyết); thẻ số liệu trên Tổng quan; nhắc quản lý trong app khi bảo lưu sắp hết hạn.
Chi tiết: `docs/bao-luu-tai-tuc.md`.

## API

Prefix `/api/v1`, yêu cầu `Authorization: Bearer <token>` trừ `/health` và `/auth/login`; khai báo route & quyền ở `src/CodeDream.Api/Endpoints`. Response chuẩn: `{ success, message, data, phan_trang }`.

## Lộ trình theo giai đoạn (SRS mục 10)

- **Giai đoạn 0 — Nền tảng** ✅ — CSDL, API nền, đăng nhập & phân quyền.
- **Giai đoạn 1 — MVP** — học viên, lớp & lịch, điểm danh, học phí cơ bản; cổng phụ huynh + push thông báo trong app.
- **Giai đoạn 2 — Vận hành đủ** — CRM & sale, dashboard/báo cáo, nhắc phí tự động.
- **Giai đoạn 3 — Nâng cao** — thanh toán online, kết nối kế toán Misa, app học sinh.

## 7 vai trò

Admin · Quản lý/Vận hành · Sale/Tư vấn · Lễ tân/Kế toán · Giáo viên · Phụ huynh · Học sinh.
Phân quyền theo ma trận SRS mục 7 (`src/CodeDream.Shared/Models/Permission.cs`).

## PostgreSQL

`./run.sh` tự bật PostgreSQL 16 bằng `compose.yaml` ở gốc monorepo (cổng `PG_PORT`, mặc định 5433) khi `DB_HOST`
là máy này và `DB_PORT` trùng `PG_PORT`; đặt `DB_HOST`/`DB_PORT` khác trong file `.env` của API để dùng máy chủ PostgreSQL có sẵn.
