# Phần mềm Quản lý Đào tạo — Code Dream

Hệ thống quản lý toàn bộ vòng đời học viên (từ lead đến tái tục) cho trung tâm
tin học **Code Dream** — web + app cho nhân viên và app cho phụ huynh/học sinh.

Tài liệu đặc tả: **SRS — Phần mềm Quản lý Đào tạo Code Dream**.

## Kiến trúc

Một backend/API + một CSDL dùng chung, phục vụ ba giao diện:

| Thành phần        | Công nghệ                | Thư mục     | Trạng thái              |
| ----------------- | ------------------------ | ----------- | ----------------------- |
| Backend / API     | Golang (Fiber) + GORM    | `backend/`  | ✅ 7 module + cổng PH    |
| Cơ sở dữ liệu     | PostgreSQL 16            | —           | ✅ Chạy (portable)       |
| Web nhân viên     | Next.js 16 / React 19    | `web/`      | ✅ 9 trang nghiệp vụ     |
| App di động       | Flutter (iOS + Android)  | `mobile/`   | ⏳ Chưa bắt đầu          |
| Thông báo đẩy     | Firebase Cloud Messaging | —           | ⏳ FCM thật (đang stub)  |

## Bắt đầu

**1. Backend + database** (xem [backend/README.md](backend/README.md)):

```bash
cd backend
./scripts/db.sh start      # khởi động PostgreSQL
go run ./cmd/api           # API tại http://localhost:8080
```

**2. Web nhân viên** (xem [web/README.md](web/README.md)):

```bash
cd web
npm run dev                # web tại http://localhost:3000
```

Đăng nhập: `0900000000` / `admin123` (đổi mật khẩu sau khi vào).

## Lộ trình theo giai đoạn (SRS mục 10)

- **Giai đoạn 0 — Nền tảng** ✅ — CSDL, API nền, đăng nhập & phân quyền.
- **Giai đoạn 1 — MVP** — học viên, lớp & lịch, điểm danh, học phí cơ bản;
  cổng phụ huynh + push thông báo trong app.
- **Giai đoạn 2 — Vận hành đủ** — CRM & sale, dashboard/báo cáo, nhắc phí tự động.
- **Giai đoạn 3 — Nâng cao** — thanh toán online, kết nối kế toán Misa, app học sinh.

## 7 vai trò

Admin · Quản lý/Vận hành · Sale/Tư vấn · Lễ tân/Kế toán · Giáo viên · Phụ huynh · Học sinh.
Phân quyền theo ma trận SRS mục 7 (đã triển khai ở backend).
