# Code Dream QLĐT — Backend API

Backend cho Phần mềm Quản lý Đào tạo trung tâm tin học **Code Dream**.
Golang (Fiber) + GORM + PostgreSQL. Đây là **Giai đoạn 0 (Nền tảng)** theo SRS:
thiết kế CSDL đầy đủ, API nền, đăng nhập (JWT + bcrypt), phân quyền theo vai trò (RBAC).

## Yêu cầu

- **Go** ≥ 1.23 — đã cài sẵn tại `~/go-sdk/go` (thêm vào PATH trong `~/.zshrc`).
- **PostgreSQL 16** — bản portable đã cài tại `~/.codedream-pg` (không cần Docker/sudo).

## Chạy nhanh

```bash
cd backend

# 1) Khởi động PostgreSQL portable
./scripts/db.sh start

# 2) Tạo file cấu hình (lần đầu)
cp -n .env.example .env

# 3) Chạy API (tự tạo DB + migrate + seed vai trò & admin)
go run ./cmd/api
```

API chạy tại `http://localhost:8080`. Tài khoản admin khởi tạo:

| Số điện thoại | Mật khẩu   |
| ------------- | ---------- |
| `0900000000`  | `admin123` |

> ⚠️ Đổi mật khẩu admin ngay sau khi đăng nhập (`POST /api/v1/auth/doi-mat-khau`).
> Có thể đặt `ADMIN_PHONE` / `ADMIN_PASSWORD` trong `.env` trước lần chạy đầu.

Dừng DB: `./scripts/db.sh stop` · Trạng thái: `./scripts/db.sh status`

### Nạp dữ liệu mẫu (demo)

Tạo bộ dữ liệu mẫu thực tế (nhân viên, khóa, lớp, học viên, phụ huynh, điểm danh,
học phí, CRM) để xem giao diện có nội dung:

```bash
go run ./cmd/seed          # XÓA sạch dữ liệu nghiệp vụ rồi nạp mới (~42 HV, 10 lớp)
go run ./cmd/seed -giu     # chỉ thêm, giữ dữ liệu cũ
```

> ⚠️ Chạy `./cmd/seed` (không cờ) sẽ xóa toàn bộ dữ liệu hiện có rồi tạo lại
> admin + dữ liệu mẫu. Mật khẩu: admin `admin123`; nhân viên & phụ huynh có tài
> khoản dùng `123456`.

## Cấu trúc thư mục

```
backend/
├── cmd/api/main.go           # Điểm khởi chạy
├── internal/
│   ├── config/               # Nạp cấu hình từ .env / biến môi trường
│   ├── database/             # Kết nối, migrate, seed, ensure-db
│   ├── models/               # 15 model (SRS mục 6) + phân quyền (mục 7)
│   ├── dto/                  # Cấu trúc input/output API
│   ├── services/             # Logic nghiệp vụ
│   ├── handlers/             # Tầng HTTP (Fiber)
│   ├── middleware/           # Xác thực JWT + RBAC
│   ├── routes/               # Khai báo route
│   └── utils/                # JWT, bcrypt, response, validate
├── scripts/db.sh             # Quản lý PostgreSQL portable
└── .env.example
```

## API (prefix `/api/v1`)

Toàn bộ 7 module hệ nhân viên (SRS mục 4) + cổng phụ huynh (mục 5) + thông báo.
Mọi route (trừ `/health`, `/auth/login`) yêu cầu `Authorization: Bearer <token>`
và được gác theo ma trận phân quyền (mục 7).

**Xác thực**
- `POST /auth/login` · `GET /auth/me` · `POST /auth/doi-mat-khau` · `POST /auth/nhan-vien` (Admin)

**4.1 Học viên & phụ huynh** (`hoc_vien`)
- `GET|POST /hoc-vien`, `GET|PUT|DELETE /hoc-vien/:id`, `GET /hoc-vien/:id/chuyen-can`
- `GET|POST /phu-huynh`, `GET|PUT|DELETE /phu-huynh/:id`
- `POST /phu-huynh/:id/lien-ket-con`, `POST /phu-huynh/:id/huy-lien-ket-con`

**4.2 Lớp học & lịch** (`lop_lich`)
- `GET|POST /khoa-hoc`, `GET|PUT|DELETE /khoa-hoc/:id`
- `GET|POST /lop-hoc`, `GET|PUT|DELETE /lop-hoc/:id`
- `POST /lop-hoc/:id/sinh-lich` (sinh buổi theo lịch lặp, tránh trùng GV/phòng)
- `GET /lop-hoc/:id/buoi-hoc`, `GET /lop-hoc/:id/ghi-danh`, `GET /lop-hoc/:id/chuyen-can`
- `GET /buoi-hoc` (lịch tổng theo GV/phòng/lớp), `GET|PUT /buoi-hoc/:id`
- `POST /ghi-danh`, `POST /ghi-danh/:id/chuyen-lop`, `PUT /ghi-danh/:id/trang-thai`

**4.3 Điểm danh** (`diem_danh`)
- `POST /buoi-hoc/:id/diem-danh` (điểm danh cả buổi; vắng → tự báo PH), `GET /buoi-hoc/:id/diem-danh`

**4.4 Lộ trình, bài tập & đánh giá** (`lo_trinh`)
- `GET|POST /danh-gia`, `PUT|DELETE /danh-gia/:id`, `POST /danh-gia/bao-cao-tien-do`

**4.5 Học phí & công nợ** (`hoc_phi`)
- `POST /thanh-toan`, `POST /thanh-toan/hoan`
- `GET /ghi-danh/:id/thanh-toan`, `GET /ghi-danh/:id/cong-no`
- `GET /cong-no?chi_con_no=true`, `POST /cong-no/nhac-phi` (nhắc phí tự động)

**4.6 CRM & Sale** (`crm`)
- `GET|POST /crm/leads`, `GET|PUT|DELETE /crm/leads/:id`
- `POST /crm/leads/:id/chot` (chốt → tạo học viên), `GET /crm/pheu`

**4.7 Báo cáo & Dashboard** (`bao_cao`)
- `GET /bao-cao/tong-quan`, `GET /bao-cao/tuyen-sinh`, `GET /bao-cao/doanh-thu?tu=&den=`

**Thông báo** (mọi người dùng — dữ liệu của chính mình)
- `GET /thong-bao`, `GET /thong-bao/chua-doc`, `PUT /thong-bao/:id/da-doc`, `PUT /thong-bao/doc-tat-ca`
- `POST /thiet-bi` (đăng ký token FCM)

**5. Cổng phụ huynh & học sinh** (dữ liệu giới hạn theo quan hệ — chỉ con mình)
- `GET /cong-ph/con`
- `GET /cong-ph/con/:hvId/lich`, `/diem-danh`, `/tien-do`, `/hoc-phi`
- `POST /cong-ph/con/:hvId/bao-nghi`

### Ví dụ đăng nhập

```bash
curl -X POST http://localhost:8080/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"tai_khoan":"0900000000","mat_khau":"admin123"}'
```

Dùng token nhận được: `-H "Authorization: Bearer <access_token>"`.

## Mô hình dữ liệu (15 bảng)

`vai_tro`, `nguoi_dung` (n–n qua `nguoidung_vaitro`), `hoc_vien`, `phu_huynh`
(n–n qua `hocvien_phuhuynh`), `khoa_hoc`, `lop_hoc`, `buoi_hoc`, `ghi_danh`,
`diem_danh`, `thanh_toan`, `bai_tap_danh_gia`, `lead`, `thong_bao`, `thiet_bi`
(token FCM), `don_bao_nghi`. Khóa chính UUID, xóa mềm, có `created_at`/`updated_at`.

## Phân quyền (RBAC)

7 vai trò mặc định được seed đúng theo ma trận SRS mục 7. Quyền lưu dạng
`"module:action"` (ví dụ `hoc_vien:manage`); `manage` bao trùm view/create/update/delete,
`*` là siêu quyền của Admin. Middleware `CoQuyen(module, action)` gác từng route.

## Trạng thái & lộ trình

- **Giai đoạn 0 (Nền tảng)** ✅ — CSDL, API nền, đăng nhập, RBAC.
- **Giai đoạn 1 (MVP)** ✅ backend — học viên/PH, lớp & lịch (sinh buổi tự động),
  điểm danh (tự báo PH khi vắng), học phí & công nợ, cổng phụ huynh, thông báo.
- **Giai đoạn 2 (Vận hành đủ)** ✅ backend — CRM & sale, dashboard/báo cáo,
  nhắc phí tự động, báo cáo tiến độ cho PH.
- **Giai đoạn 3 (Nâng cao)** ⏳ — thanh toán online (VNPay/MoMo), kết nối kế toán
  Misa, FCM thật (thay stub), xuất Excel/PDF, đa cơ sở.

> Đẩy FCM hiện là **stub** (ghi log) tại `services/thongbao_service.go` — bản ghi
> thông báo trong CSDL vẫn tạo đầy đủ; nối FCM Admin SDK khi có service account.

## Cài lại PostgreSQL portable (nếu cần)

Bộ nhị phân nằm ở `~/.codedream-pg/pgsql`, dữ liệu ở `~/.codedream-pg/data`.
Nếu mất, tải lại gói `embedded-postgres-binaries-darwin-arm64v8` (zonky) và giải nén
vào `~/.codedream-pg/pgsql`, rồi `initdb -D ~/.codedream-pg/data -U postgres --auth=trust`.
