# Code Dream QLĐT — Web nhân viên

Giao diện web cho nhân viên trung tâm (Admin, Quản lý, Sale, Lễ tân/Kế toán, Giáo viên).
Next.js 16 (App Router) + React 19 + TypeScript + Tailwind CSS v4. Gọi API backend Go.

## Chạy

Cần backend API chạy trước (xem `../backend/README.md`), mặc định `http://localhost:8080`.

```bash
cd web
cp -n .env.example .env.local   # cấu hình NEXT_PUBLIC_API_URL nếu khác
npm install                     # (đã cài sẵn khi scaffold)
npm run dev                     # http://localhost:3000
```

Đăng nhập bằng tài khoản seed: `0900000000` / `admin123`.

## Trang đã có

| Đường dẫn | Mô tả | Module |
| --- | --- | --- |
| `/login` | Đăng nhập | — |
| `/dashboard` | Tổng quan (HV, doanh thu, công nợ, phễu) | bao_cao |
| `/hoc-vien` · `/hoc-vien/[id]` | Danh sách + hồ sơ chi tiết (PH, lịch sử, chuyên cần) | hoc_vien |
| `/phu-huynh` | Phụ huynh + liên kết con + tạo tài khoản app | hoc_vien |
| `/khoa-hoc` | Khóa học & bảng giá | lop_lich |
| `/lop-hoc` · `/lop-hoc/[id]` | Lớp + sinh lịch tự động + ghi danh + điểm danh | lop_lich |
| `/lich` | Lịch dạy theo GV / khoảng thời gian | lop_lich |
| `/hoc-phi` | Công nợ + thu phí + nhắc phí | hoc_phi |
| `/crm` | Lead + phễu + chốt thành học viên | crm |

Menu sidebar **tự ẩn theo quyền** của tài khoản đăng nhập (ma trận SRS mục 7).

## Cấu trúc

```
web/src/
├── app/
│   ├── login/            # trang đăng nhập (công khai)
│   ├── (app)/            # nhóm route có sidebar, yêu cầu đăng nhập
│   │   ├── layout.tsx    # shell + sidebar + gác auth
│   │   └── .../page.tsx  # các trang nghiệp vụ
│   └── layout.tsx        # AuthProvider
├── lib/
│   ├── api.ts            # fetch client + JWT + xử lý 401
│   ├── auth.tsx          # context đăng nhập + kiểm tra quyền
│   ├── types.ts          # kiểu khớp model backend
│   └── format.ts         # định dạng tiền/ngày + nhãn tiếng Việt
└── components/           # UI primitives, Table, Modal
```

## Build

```bash
npm run build   # production build (đã kiểm tra: 13 route biên dịch sạch)
```

> Next 16 bật "Cache Components" (PPR) mặc định; dự án tắt nó trong `next.config.ts`
> vì đây là web quản trị toàn client, bảo vệ bằng auth.
