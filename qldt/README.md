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
