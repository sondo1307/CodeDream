# Đặc tả API

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Gốc | `http://<máy chủ>:3100/api` |
| Định dạng | JSON, tên trường camelCase (`JsonSerializerDefaults.Web`); trừ `/tro-giang/hoi-truc-tiep` trả NDJSON |
| Xác thực | Cookie `hoc_code_dang_nhap` (đặt bởi `/dang-nhap`); API tích hợp dùng header `X-Tich-Hop-Key` |
| Quyền | Xem [04-ma-tran-phan-quyen.md §4](04-ma-tran-phan-quyen.md) |

## 1. Quy ước chung

**Lỗi** luôn có dạng:

```json
{ "loi": "Câu thông báo tiếng Việt cho người dùng." }
```

| Mã | Khi nào |
| --- | --- |
| 400 | Đầu vào sai (thiếu trường, code quá dài, ngôn ngữ lạ, quá nhiều test) |
| 401 | Chưa đăng nhập; sai tài khoản/mật khẩu; sai khoá tích hợp |
| 403 | Bị lọc mạng; vai trò không được phép; không phụ trách lớp; không được chạy code (chưa có hộp cách ly) |
| 404 | Không có bài/câu hỏi, hoặc câu hỏi không thuộc quyền xem (không tiết lộ là tồn tại) |
| 429 | Vượt hạn mức (Robo, câu hỏi thầy cô, đăng nhập sai, quên mật khẩu) |
| 503 | Phụ thuộc chưa sẵn sàng: máy chưa cài ngôn ngữ, MySQL chưa lên, model quá tải, chưa cấu hình tích hợp |

Không có phiên bản API trong đường dẫn: giao diện và máy chủ phát hành cùng nhau. Khi một hệ thống ngoài (web tuyển sinh) phụ thuộc vào API, thay đổi phá vỡ phải theo [DEV §6](11-quy-trinh-phat-trien.md).

## 2. API công khai (không cần đăng nhập)

### `POST /dang-nhap`

```json
// Yêu cầu
{ "taiKhoan": "nguyenvanan", "matKhau": "123456" }
// 200
{ "hoTen": "Nguyễn Văn An", "vaiTro": "hoc-sinh" }
```
Lỗi: 401 sai TK/MK · 403 vai trò không dùng được / chưa gắn học viên · 429 sai quá 10 lần/10 phút.

### `POST /quen-mat-khau`

```json
{ "taiKhoan": "nguyenvanan", "sdtPhuHuynh": "0912345678", "matKhauMoi": "abc123" }
// 200
{ "taiKhoan": "nguyenvanan" }
```
Lỗi: 400 thiếu trường / mật khẩu < 6 ký tự · mã lỗi QLĐT trả về · 429.

### `POST /quen-tai-khoan`

```json
{ "hoTen": "Nguyễn Văn An", "sdtPhuHuynh": "0912345678" }
// 200
{ "taiKhoan": "nguyenvanan" }
```

### `POST /dang-xuat` → `{}`

### `GET /toi`

```json
// chưa đăng nhập
{ "dangNhap": false, "diaChiQldt": "http://localhost:3000" }
// đã đăng nhập
{ "dangNhap": true, "hoTen": "...", "vaiTro": "thay-co",
  "lop": [ { "id": "guid", "ten": "...", "maLop": "...", "trangThai": "...", "khoaHoc": "...", "nguoiDay": [...] } ],
  "loiQldt": null, "diaChiQldt": "http://localhost:3000" }
```

### `GET /qldt/kiem-tra` → `{ "chay": true, "diaChi": "http://localhost:3000" }`

## 3. API cần đăng nhập

### 3.1 Nội dung

| Endpoint | Trả về |
| --- | --- |
| `GET /chuong` | `ChuongTomTat[]`: `id, ten, thuTu, soBai, gioiThieu` |
| `GET /bai-hoc` | `BaiHocTomTat[]`: `id, tieuDe, moTaNgan, nhomTuoi, chuong, thuTu, doKho, maGoc` |
| `GET /bai-hoc/{id}` | `BaiHoc` (không có `goiYSoanSan`) + `soTestAn`, `coKiemTra`. 404 nếu không có |
| `GET /ngon-ngu` | Danh sách ngôn ngữ, có/không sẵn sàng, lý do |
| `GET /sql/csdl` | `{ sanSang, lyDo, csdl: [tên công khai] }` |
| `GET /sql/csdl/{ten}` | Cấu trúc bảng + dữ liệu mẫu. 404 CSDL không công khai · 503 MySQL chưa sẵn sàng |

### 3.2 Chạy và nộp

#### `POST /chay`

```json
{ "ngonNgu": "cpp", "code": "...", "dauVao": ["1 2", "3 4"] }
// 200: một phần tử cho mỗi đầu vào
[ { "dauRa": "3\n", "loaiLoi": null, "thongBaoLoi": null, "thoiGianMs": 12 } ]
```
`loaiLoi`: `null` (chạy xong) \| `CE` \| `RE` \| `TLE`. Tối đa 20 đầu vào, code ≤ 50.000 ký tự. Bài SQL: mỗi đầu vào là `@csdl <tên>`, kết quả dạng bảng.

#### `POST /nop`

```json
{ "baiId": "PNIO1", "ngonNgu": "python", "code": "..." }
// 200
{
  "tests": [ { "ten": "Test 1", "an": false, "loai": "AC", "thoiGianMs": 15,
               "dauVao": "...", "dauRa": "...", "mongDoi": "...", "thongBaoLoi": null } ],
  "tomTat": { "loai": "WA", "text": "...", "loi": null, "soDung": 7, "tong": 10 }
}
```
Mỗi ô cắt ở 2.000 ký tự. Lưu vào tiến độ nếu đã đăng nhập.

### 3.3 Tiến độ

| Endpoint | Trả về |
| --- | --- |
| `GET /tien-do` | `{ "<baiId>": { trangThai: "dung"|"sai", soLanNop, totNhat, tong, lanCuoi } }` |
| `GET /bai-nop/{baiId}` | `BaiNop[]` mới nhất trước (có `code`) |

### 3.4 Robo

#### `POST /tro-giang/hoi` và `POST /tro-giang/hoi-truc-tiep`

```json
{
  "baiId": "PNIO1", "ngonNgu": "cpp", "code": "...",
  "ketQuaCham": "WA", "thongBaoLoi": null,
  "cauHoi": "Sao em sai test 2?",
  "goiYThem": false, "tuNutNhanh": false, "phanTich": false
}
```

| Nút trên giao diện | `goiYThem` | `tuNutNhanh` | `phanTich` |
| --- | --- | --- | --- |
| Gợi ý (soạn sẵn) | true | true | false |
| Phân tích lỗi sai | false | false | true |
| Học sinh tự gõ | false | false | false |

Kết quả `/hoi` (200):

```json
{ "noiDung": "...", "bac": 2, "chuyenGiaoVien": false, "tuBoNho": false,
  "nhaCungCap": "gemini", "model": "...", "cheDoThu": false, "soanSan": false,
  "thoiGian": { "tongMs": 5200, "nghiMs": 1800, "vietMs": 2600, "kiemTraMs": 800 },
  "conLaiPhanTich": null, "tongPhanTich": null }
```

`/hoi-truc-tiep` trả `application/x-ndjson`, mỗi dòng một đối tượng:

```
{"loai":"buoc","buoc":"nghi","soChu":0}
{"loai":"buoc","buoc":"viet","soChu":35}
{"loai":"buoc","buoc":"kiem-tra","soChu":0}
{"loai":"xong","traLoi":{ ...như /hoi... }}
```
hoặc dòng cuối `{"loai":"loi","loi":"...","ma":429}`. `buoc` ∈ `nghi | viet | kiem-tra | viet-lai`.

| Endpoint | Trả về |
| --- | --- |
| `GET /tro-giang/lich-su?baiId=` | Các tin đã hiện trong khung chat bài này |
| `GET /tro-giang/luot-phan-tich?baiId=` | `{ conLai, tong }` (`tong = 0`: không giới hạn) |
| `GET /trang-thai` | `{ nhaCungCap, cheDoThu, chiaNac, model: { re, vua, manh } }` |
| `GET /thong-ke` | Thống kê token và bộ đếm từ lúc khởi động |

### 3.5 Hỏi thầy cô · học sinh

| Endpoint | Đầu vào | Trả về |
| --- | --- | --- |
| `POST /hoi-thay-co` | `{ baiId, ngonNgu, code, ketQuaCham, thongBaoLoi?, noiDung, lopId?, goiYCuaRobo?: string[], tests?: TestDaChay[] }` | Bản rút gọn câu hỏi |
| `GET /hoi-thay-co?baiId=` | | Danh sách rút gọn của chính mình |
| `GET /hoi-thay-co/{id}` | | Câu hỏi đầy đủ (đánh dấu đã đọc) |
| `POST /hoi-thay-co/{id}/tin-nhan` | `{ noiDung, code?, ketQuaCham?, thongBaoLoi?, tests? }` | Câu hỏi đầy đủ |

Bản rút gọn: `id, hocSinhTen, lopId, lopTen, baiId, baiTen, ngonNgu, ketQuaCham, trangThai, taoLuc, capNhatLuc, tinCuoi {tu, tenNguoiGui, noiDung ≤140, luc}, chuaDoc`.

### 3.6 Thầy cô

| Endpoint | Đầu vào | Trả về |
| --- | --- | --- |
| `GET /thay-co/cau-hoi?trangThai=&lopId=` | | Danh sách rút gọn |
| `GET /thay-co/cau-hoi/{id}` | | Câu hỏi đầy đủ |
| `POST /thay-co/cau-hoi/{id}/tin-nhan` | `{ noiDung }` | Câu hỏi đầy đủ |
| `POST /thay-co/cau-hoi/{id}/trang-thai` | `{ trangThai: "moi"|"dang-trao-doi"|"da-xong" }` | Câu hỏi đầy đủ |
| `GET /thay-co/lop` | | `LopQldt[]` kèm `hocVien[]` (`id, hoTen, userId, truong, taiKhoanHocCode, matKhauHocCode`) |
| `GET /thay-co/lop/{lopId}/tien-do` | | `{ lopId, ten, hocVien: [{ hocVienId, hoTen, userId, soDung, soSai, soLanNop, lanCuoi, bai: {baiId: TrangThaiBai} }] }` |
| `GET /thay-co/lop/{lopId}/hoc-vien/{userId}/bai-nop/{baiId}` | | `BaiNop[]` |

## 4. API tích hợp

### 4.1 Web học code cung cấp: `POST /tich-hop/tuyen-sinh/cham`

Header: `X-Tich-Hop-Key: <TuyenSinh.KhoaTichHop>`

```json
{ "ngonNgu": "python", "code": "...",
  "tests": [ { "dauVao": "3", "mongDoi": "6" } ], "soSanh": "token" }
// 200
{ "tests": [ { "loai": "AC", "thoiGianMs": 20, "dauRa": "6", "loi": null } ], "soDung": 1, "tong": 1 }
```
`ngonNgu` ∈ `python | cpp`; 1–30 test; `dauRa`, `loi` cắt 500 ký tự. Lỗi: 401 sai khoá · 400 · 503 chưa bật khoá / chưa có hộp cách ly.

### 4.2 Web học code gọi QLĐT (`LienKetQldt:DiaChiApi`, mặc định `http://localhost:8080/api/v1`)

| Phương thức · Đường dẫn | Khoá | Dùng cho |
| --- | --- | --- |
| `POST /auth/login` | Không | Kiểm tra tài khoản/mật khẩu, lấy `id`, `ho_ten`, `vai_tros` |
| `GET /tich-hop/hoc-code/hoc-sinh/{userId}` | ✅ | Học viên gắn tài khoản + các lớp đang học (kèm người dạy) |
| `GET /tich-hop/hoc-code/nguoi-day/{userId}/lop` | ✅ | Lớp người đó dạy/trợ giảng/quản lý, kèm học viên (đệm 2 phút) |
| `POST /tich-hop/hoc-code/thong-bao` | ✅ | `{ nguoi_nhan_id, tieu_de, noi_dung, link }` vào chuông QLĐT |
| `POST /tich-hop/hoc-code/hoc-sinh/dat-lai-mat-khau` | ✅ | Đặt lại mật khẩu sau khi xác minh SĐT phụ huynh |
| `POST /tich-hop/hoc-code/hoc-sinh/tim-tai-khoan` | ✅ | `{ ho_ten, sdt_phu_huynh }` → tên đăng nhập |

Khoá ở `api-keys.json` → `Qldt.KhoaTichHop`, phải bằng biến `TICH_HOP_HOC_CODE_KEY` bên QLĐT.

## 5. Dòng lệnh

| Lệnh | Tác dụng |
| --- | --- |
| `dotnet run --project src/CodeDream.HocCode` | Chạy web |
| `dotnet run --project src/CodeDream.HocCode -- kiem-thu [--gioi-han N] [--lo] [--nghi GIÂY]` | Bộ kiểm thử chất lượng Robo |
