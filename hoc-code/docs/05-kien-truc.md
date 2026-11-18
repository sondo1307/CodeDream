# SAD · Tài liệu kiến trúc phần mềm

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Khung | arc42 (rút gọn) + sơ đồ C4 mức 1–3 |
| Quyết định | [adr/](adr/) |

## 1. Mục tiêu chất lượng ưu tiên

| Thứ tự | Mục tiêu | Vì sao |
| --- | --- | --- |
| 1 | Không lộ lời giải | Lý do tồn tại của Robo (BR-01) |
| 2 | Cách ly code học sinh | Code lạ chạy trên máy chủ của trung tâm (BR-08) |
| 3 | Chi phí AI thấp | Ngân sách hạn chế (BR-07) |
| 4 | Đơn giản để vận hành | Một máy chủ, một người vận hành |

## 2. Ngữ cảnh hệ thống (C4 mức 1)

```
   ┌──────────┐   ┌──────────┐                 ┌───────────────────┐
   │ Học sinh │   │ Thầy cô  │                 │  Web tuyển sinh   │
   └────┬─────┘   └────┬─────┘                 └─────────┬─────────┘
        │ HTTP (Tailscale / LAN)                         │ HTTP + X-Tich-Hop-Key
        ▼              ▼                                 ▼
   ┌─────────────────────────────────────────────────────────────┐
   │              Web học code (CodeDream.HocCode) :3100          │
   └───┬──────────────────┬───────────────────────┬──────────────┘
       │ HTTP + khoá       │ HTTPS                 │ CLI
       ▼                   ▼                       ▼
   ┌────────┐   ┌─────────────────────────┐  ┌──────────────────┐
   │ QLĐT   │   │ Nhà cung cấp AI         │  │ Docker · MySQL   │
   │ :8080  │   │ Gemini/Claude/OpenAI... │  │ (cùng máy chủ)   │
   └────────┘   └─────────────────────────┘  └──────────────────┘
```

| Hệ thống ngoài | Giao tiếp | Dữ liệu trao đổi | Khi hỏng |
| --- | --- | --- | --- |
| QLĐT | REST, `X-Tich-Hop-Key`, timeout 15 s | Đăng nhập, học viên, lớp, người dạy, thông báo, đặt lại mật khẩu | Không đăng nhập được; hỏi đáp/tiến độ lớp lỗi; nộp bài, Robo vẫn chạy với phiên sẵn có |
| Nhà cung cấp AI | HTTPS, API key | Đề bài, code, kết quả chấm (rút gọn), câu hỏi | Thử lại, lùi nấc; hết cách → báo "Robo đang bận" |
| Docker | Gọi `docker` CLI | Thư mục bài làm | Không có → chạy thẳng trên máy, chỉ cho loopback |
| MySQL | MySqlConnector, cổng 3398 | Câu lệnh SQL của học sinh | Bài SQL báo 503 |
| Web tuyển sinh | REST vào web học code | Code + test | — |

## 3. Container (C4 mức 2)

| Container | Công nghệ | Trách nhiệm |
| --- | --- | --- |
| Giao diện | HTML + JavaScript thuần (`wwwroot`), CodeMirror, Pyodide (Web Worker) | Trang chủ, trang làm bài, sân chơi SQL, trang thầy cô, đăng nhập |
| Máy chủ web/API | ASP.NET Core Minimal API, .NET 10, một tiến trình | Xác thực, phân quyền, chấm bài, Robo, hỏi đáp, tiến độ |
| Kho file | Thư mục `Data/` (trong git) và `du-lieu/` (ngoài git) | Nội dung bài; dữ liệu phát sinh |
| Hộp cách ly | Docker image `codedream-cham:1` (`trien-khai/docker/Dockerfile`) | Biên dịch và chạy code 7 ngôn ngữ, bộ chấm riêng |
| Máy chấm SQL | MySQL 8 do web tự bật (hosted service) | CSDL mẫu, tài khoản tạm |

## 4. Thành phần (C4 mức 3) · `src/CodeDream.HocCode`

| Thư mục | Thành phần chính | Vai trò |
| --- | --- | --- |
| `Program.cs` | Cấu hình DI, middleware lọc mạng, cookie `hv`, chặn chưa đăng nhập, khai báo API bài học/chạy/nộp/Robo/tuyển sinh | Điểm vào; chế độ `kiem-thu` |
| `HoiDap/` | `HoiDapEndpoints`, `HoiDapService`, `HoiDapStore`, `NguoiDung` | Đăng nhập, quên MK/TK, hỏi thầy cô, quy đổi vai trò |
| `TienDo/` | `BaiNopStore`, `TienDoLopService` | Lưu lần nộp, tổng hợp tiến độ |
| `ChayCode/` | `BoChayCode`, `HopDocker`, `ChamBai`, `MaySql` | Chạy, cách ly, chấm, SQL |
| `TroGiang/` | `TroGiangService`, `PromptBuilder`, `KiemTraDapAn`, `PhienStore`, `ThongKeToken` | Luồng Robo |
| `AI/` | `IModelProvider`, `GeminiProvider`, `ClaudeProvider`, `OpenAiCompatProvider`, `MockProvider`, `ProviderRegistry`, `KeyPool`, `ApiKeyFile`, `ChonNhaCungCap` | Trừu tượng hoá nhà cung cấp AI |
| `Services/` | `BaiHocStore`, `GoiYSoanSan` | Nạp bài, gợi ý soạn sẵn |
| `LienKet/` | `QldtClient`, `LocMang` | Tích hợp QLĐT, lọc mạng |
| `KiemThu/` | `KiemThuRunner`, `bo-kiem-thu.json` | Bộ kiểm thử chất lượng Robo |
| `Models/` | `BaiHoc`, `ChuongHoc`… | Kiểu dữ liệu bài học |

Phụ thuộc giữa thành phần (mũi tên = "dùng"):

```
Endpoints (Program.cs, HoiDapEndpoints)
   ├─► HoiDapService ─► HoiDapStore, QldtClient, BaiHocStore
   ├─► TienDoLopService ─► QldtClient, BaiNopStore
   ├─► ChamBai ─► BoChayCode ─► HopDocker | tiến trình cục bộ | MaySql
   └─► TroGiangService ─► PromptBuilder, KiemTraDapAn, PhienStore, GoiYSoanSan,
                          ThongKeToken, ProviderRegistry ─► các *Provider ─► KeyPool
```

## 5. Luồng chính

### 5.1 Nộp bài

```
Trình duyệt ─POST /api/nop─► [LocMang] ─► [Cookie auth] ─► DuocChayCode?
   ─► ChamBai.NopAsync: lấy ví dụ + test ẩn (giải nén .gz)
      ─► BoChayCode: biên dịch (container không mạng) ─► chạy từng test (container giới hạn)
         hoặc MaySql: tài khoản tạm ─► chạy ─► (câu @kiemtra) ─► xoá tài khoản
      ─► so đáp án (token | so-thuc | dong | kiem-tra | bang | bang-thu-tu)
   ─► BaiNopStore.Ghi (append JSONL) ─► trả kết quả
```

### 5.2 Hỏi Robo

```
POST /api/tro-giang/hoi-truc-tiep
 ─► hạn mức (học viên, IP) ─► nút Gợi ý? → gợi ý soạn sẵn (0 token)
 ─► câu lưu sẵn? → trả ngay
 ─► tính bậc (máy chủ) ─► chọn nấc + mức suy nghĩ ─► PromptBuilder (cache hướng dẫn + đề)
 ─► Provider.Goi (thử lại, lùi nấc, tối đa 40 s) ─► KiemTraDapAn (đếm dòng code, model rẻ)
 ─► lộ? viết lại 1 lần : chuyển thầy cô ─► lưu phiên ─► NDJSON "xong"
```

### 5.3 Hỏi thầy cô

```
HS ─POST /api/hoi-thay-co─► QLĐT: lớp + người dạy ─► HoiDapStore.Them ─► QLĐT: thông báo từng người dạy
TC ─GET /api/thay-co/cau-hoi─► QLĐT: lớp phụ trách ─► lọc DuocXem ─► trả danh sách
```

## 6. Triển khai (deployment view)

```
Máy chủ trung tâm (macOS | Windows 10/11 | Linux)
 ├─ Web học code   :3100  (dotnet, tác vụ "CodeDream server" tự bật khi đăng nhập Windows)
 ├─ QLĐT API       :8080  (chặn từ ngoài) ── PostgreSQL :5432 (chặn từ ngoài)
 ├─ QLĐT Web       :3000
 ├─ MySQL chấm bài :3398  (chỉ 127.0.0.1)
 ├─ Docker Engine  (image codedream-cham:1, volume codedream-cache)
 └─ Tailscale      (địa chỉ 100.x.y.z, share máy cho từng học sinh)
```

Chi tiết cài đặt và vận hành: [09-trien-khai-van-hanh.md](09-trien-khai-van-hanh.md).

## 7. Khái niệm xuyên suốt

| Khái niệm | Cách làm |
| --- | --- |
| Xác thực | Cookie do web học code cấp sau khi QLĐT xác nhận mật khẩu; claim: `userId`, họ tên, `vai_tro`, `hoc_vien_id` |
| Phân quyền | Kiểm trong service (`BatBuocNguoiDay`, `DuocXem`, `LopDuocXemAsync`), dữ liệu lớp lấy trực tiếp từ QLĐT mỗi lần (có bộ nhớ đệm ngắn) |
| Lưu trữ | File JSON/JSONL; ghi file tạm rồi đổi tên (atomic) cho `hoi-dap.json`; append cho bài nộp |
| Đồng thời | Khoá theo tài khoản (`BaiNopStore`), `ConcurrentDictionary`, giới hạn số truy vấn SQL song song |
| Cấu hình | `appsettings.json` (+ `.Development.json`), `api-keys.json`, biến môi trường `<TÊN>_API_KEYS` |
| Ghi log | `ILogger` mặc định ra console; khi chạy bằng `chay-server.ps1` ghi `trien-khai/log/` |
| Lỗi | Lỗi nghiệp vụ → JSON `{ "loi": "..." }` với mã HTTP phù hợp, câu chữ tiếng Việt cho học sinh |
| Thời gian | `TimeProvider` tiêm vào để test; "hôm nay" tính theo UTC+7 |

## 8. Nợ kỹ thuật và hướng phát triển

| # | Nợ | Hệ quả | Hướng xử lý |
| --- | --- | --- | --- |
| TD-01 | Dữ liệu nghiệp vụ ở file, một tiến trình | Không mở rộng ngang được; `hoi-dap.json` ghi lại toàn bộ mỗi lần sửa | Chuyển sang PostgreSQL (dùng chung máy chủ với QLĐT) khi > 500 học sinh hoặc khi cần báo cáo |
| TD-02 | Hạn mức, chống dò mật khẩu, thống kê trong bộ nhớ | Khởi động lại là mất | Lưu bền cùng TD-01 |
| TD-03 | Endpoints khai báo trong `Program.cs` (336 dòng) | Khó đọc khi thêm API | Tách theo module như `HoiDapEndpoints` |
| TD-04 | Một máy chủ duy nhất | Điểm lỗi đơn | Sao lưu tự động hằng ngày ra ổ khác/đám mây (xem OPS) |
| TD-05 | Không có CI | Lỗi chỉ phát hiện khi chạy tay | GitHub Actions chạy `dotnet test` cho mỗi PR (xem DEV) |
