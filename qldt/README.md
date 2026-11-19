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

> **DeepCode (nhánh `deepcode`, API 4080 / web 4000, CSDL `deepcode_qldt`):** cài trên máy mới bằng script
> `python3 ../DeepCode-HocCode/trien-khai/deepcode-may-moi.py --chay`. Script tạo `.env` từ `src/CodeDream.Api/.env.deepcode.example`
> và bật cả web học code 4100. Xem mục "Cài DeepCode trên máy mới" trong README của repo CodeDream-HocCode (nhánh `deepcode`).

```bash
./scripts/db.sh start                 # khởi động PostgreSQL portable
cp -n src/CodeDream.Api/.env.example src/CodeDream.Api/.env   # lần đầu
```

Chạy API từ thư mục của nó để đọc đúng `.env` (tự tạo DB, migrate, seed vai trò & admin), tại http://localhost:8080:

```bash
cd src/CodeDream.Api && dotnet run
```

Chạy web ở terminal khác, tại http://localhost:3000:

```bash
dotnet run --project src/CodeDream.Web
```

Đăng nhập: `admin` / `admin123` (đổi mật khẩu sau khi vào).

### Dữ liệu mẫu

```bash
cd src/CodeDream.Api && dotnet run -- seed         # XÓA sạch dữ liệu nghiệp vụ rồi nạp mới
cd src/CodeDream.Api && dotnet run -- seed --giu   # chỉ thêm, giữ dữ liệu cũ
```

Mật khẩu mẫu: admin `admin123`; nhân viên & phụ huynh có tài khoản dùng `123456`.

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

## Cài lại PostgreSQL portable (nếu cần)

Bộ nhị phân nằm ở `~/.codedream-pg/pgsql`, dữ liệu ở `~/.codedream-pg/data`. Nếu mất, tải lại gói
`embedded-postgres-binaries-darwin-arm64v8` (zonky), giải nén vào `~/.codedream-pg/pgsql`, rồi
`initdb -D ~/.codedream-pg/data -U postgres --auth=trust`.
