# Ma trận phân quyền (RBAC)

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Nguồn | Code tại commit `b981a3c`: `Program.cs`, `HoiDap/*`, `TienDo/*`, `LienKet/LocMang.cs` |
| Nguyên tắc | Quyền tối thiểu (least privilege); từ chối mặc định (deny by default); kiểm quyền ở máy chủ, giao diện chỉ ẩn/hiện |

Ký hiệu: ✅ được phép · ❌ bị chặn · 🔸 được phép có điều kiện (xem ghi chú) · — không áp dụng

## 1. Vai trò

| Vai trò hệ thống | Mã trong code | Lấy từ vai trò QLĐT | Ghi chú |
| --- | --- | --- | --- |
| Khách | (chưa đăng nhập) | — | |
| Học sinh | `hoc-sinh` | `hoc_sinh` | Bắt buộc gắn hồ sơ học viên (`hocVienId`) |
| Thầy cô | `thay-co` | `giao_vien`, `tro_giang`, `quan_ly` | Quyền theo **lớp đang phụ trách** do QLĐT trả về |
| Quản trị | `quan-tri` | `admin` | Ưu tiên cao nhất khi có nhiều vai trò |
| Web tuyển sinh | (không có phiên) | — | Xác thực bằng `X-Tich-Hop-Key` |
| Vận hành máy chủ | (không có phiên) | — | Truy cập vật lý/SSH vào máy chủ, sửa file cấu hình |
| Tài khoản QLĐT khác (phụ huynh, sale, kế toán…) | — | khác | **Không đăng nhập được** (403) |

Quy tắc ưu tiên khi một tài khoản có nhiều vai trò QLĐT: `admin` > (`giao_vien` \| `tro_giang` \| `quan_ly`) > `hoc_sinh`.

## 2. Tầng mạng (áp dụng trước mọi quyền khác)

| Nguồn yêu cầu | `ChiTailscale=true`, `ChoCungWifi=false` | `ChiTailscale=true`, `ChoCungWifi=true` | `ChiTailscale=false` |
| --- | --- | --- | --- |
| Chính máy chủ (loopback) | ✅ | ✅ | ✅ |
| Tailscale 100.64.0.0/10 | ✅ | ✅ | ✅ |
| Mạng nội bộ / Wi‑Fi (10/8, 172.16/12, 192.168/16) | ❌ 403 | ✅ | ✅ |
| Internet công cộng | ❌ 403 | ❌ 403 | ✅ (không khuyến nghị) |

## 3. Ma trận chức năng × vai trò

| Nhóm | Chức năng | Khách | Học sinh | Thầy cô | Quản trị |
| --- | --- | --- | --- | --- | --- |
| Tài khoản | Đăng nhập, đăng xuất | ✅ | ✅ | ✅ | ✅ |
| | Quên mật khẩu (tự đặt lại) | ✅ (chỉ cho TK học sinh) | — | ❌ (đặt lại trên QLĐT) | ❌ |
| | Quên tên đăng nhập | ✅ (chỉ cho TK học sinh) | — | ❌ | ❌ |
| Nội dung | Xem danh sách chương, bài, đề, ví dụ | ❌ | ✅ | ✅ | ✅ |
| | Xem test ẩn, gợi ý soạn sẵn, lời giải mẫu | ❌ | ❌ | ❌ (chỉ trong repo) | ❌ (chỉ trong repo) |
| | Xem cấu trúc + dữ liệu CSDL công khai | ❌ | ✅ | ✅ | ✅ |
| | Xem CSDL ẩn (`_an1..4`) | ❌ | ❌ | ❌ | ❌ |
| Làm bài | Chạy thử (Python trong trình duyệt) | ❌ | ✅ | ✅ | ✅ |
| | Chạy thử / nộp bài ở máy chủ (ngôn ngữ biên dịch, Python khi nộp) | ❌ | 🔸 (1) | 🔸 (1) | 🔸 (1) |
| | Chạy / nộp SQL | ❌ | ✅ | ✅ | ✅ |
| | Sân chơi SQL | ❌ | ✅ | ✅ | ✅ |
| Tiến độ | Xem tiến độ, lịch sử nộp **của chính mình** | ❌ | ✅ | ✅ | ✅ |
| | Xem tiến độ cả lớp | ❌ | ❌ | 🔸 (2) | 🔸 (3) |
| | Xem lịch sử nộp + code của một học viên | ❌ | ❌ | 🔸 (2)(4) | 🔸 (3)(4) |
| | Sửa / xoá kết quả nộp | ❌ | ❌ | ❌ | ❌ (chỉ vận hành sửa file) |
| Robo | Hỏi Robo, Gợi ý, Phân tích lỗi sai | ❌ | ✅ hạn mức | ✅ hạn mức | ✅ hạn mức |
| | Tự chọn bậc gợi ý / vượt hạn mức | ❌ | ❌ | ❌ | ❌ |
| | Xem lịch sử chat Robo **của chính mình** | ❌ | ✅ | ✅ | ✅ |
| | Xem lịch sử chat Robo của người khác | ❌ | ❌ | ❌ | ❌ |
| Hỏi thầy cô | Gửi câu hỏi mới | ❌ | ✅ (5) | ❌ | ❌ |
| | Xem, nhắn tiếp câu hỏi **của chính mình** | ❌ | ✅ | — | — |
| | Xem danh sách, chi tiết câu hỏi của học sinh | ❌ | ❌ | 🔸 (6) | ✅ mọi câu |
| | Trả lời, đổi trạng thái câu hỏi | ❌ | ❌ | 🔸 (6) | ✅ mọi câu |
| Lớp | Xem danh sách lớp + học viên | ❌ | 🔸 chỉ tên lớp đang học (`/api/toi`) | 🔸 (2) | 🔸 (3) |
| | Xem tài khoản / mật khẩu học code của học viên | ❌ | ❌ | 🔸 (2) | 🔸 (3) |
| Hệ thống | Xem trạng thái AI (`/api/trang-thai`) | ❌ | ✅ ⚠️ | ✅ | ✅ |
| | Xem thống kê token (`/api/thong-ke`) | ❌ | ✅ ⚠️ | ✅ | ✅ |
| | Đổi nhà cung cấp / model / hạn mức | ❌ | ❌ | ❌ | ❌ (vận hành sửa file) |
| | Chạy bộ kiểm thử chất lượng | ❌ | ❌ | ❌ | ❌ (vận hành, dòng lệnh) |

**Ghi chú**

1. Được khi máy chủ có hộp cách ly Docker; nếu không, chỉ khi mở web trên chính máy chủ (loopback). SQL không cần điều kiện này.
2. Chỉ lớp có trong danh sách QLĐT trả về cho tài khoản này (`/tich-hop/hoc-code/nguoi-day/{userId}/lop`), tức là lớp đang dạy / trợ giảng / quản lý. Lớp đã kết thúc không còn trong danh sách → 403.
3. Mọi lớp mà QLĐT trả về cho tài khoản admin. Phạm vi "mọi lớp" do QLĐT quyết định, web học code không tự mở rộng.
4. Học viên phải đang ở trong lớp đó; nếu không → 403.
5. Phải có `hocVienId`, có lớp đang học, lớp có người dạy; tối đa 10 câu/ngày.
6. Thấy câu hỏi khi có tên trong danh sách người dạy của câu hỏi (chốt lúc học sinh gửi) **hoặc** đang phụ trách lớp của câu hỏi. Vì vậy giáo viên đã rời lớp **vẫn** thấy câu hỏi cũ mà mình từng được gửi.
- ⚠️ Đang mở cho học sinh; đề xuất thu hẹp (xem §5).

## 4. Ma trận API × vai trò

| Phương thức · Đường dẫn | Khách | HS | TC | QT | Kiểm tra ở |
| --- | --- | --- | --- | --- | --- |
| `POST /api/dang-nhap` | ✅ | ✅ | ✅ | ✅ | giới hạn 10 sai/10 phút/IP |
| `POST /api/quen-mat-khau` · `/api/quen-tai-khoan` | ✅ | ✅ | ✅ | ✅ | 10 lần/10 phút/IP; QLĐT chỉ áp cho TK học sinh |
| `POST /api/dang-xuat` · `GET /api/toi` · `GET /api/qldt/kiem-tra` | ✅ | ✅ | ✅ | ✅ | |
| `GET /api/chuong` · `/api/bai-hoc` · `/api/bai-hoc/{id}` | 401 | ✅ | ✅ | ✅ | middleware đăng nhập |
| `GET /api/ngon-ngu` · `/api/sql/csdl` · `/api/sql/csdl/{ten}` | 401 | ✅ | ✅ | ✅ | chỉ CSDL công khai |
| `POST /api/chay` · `POST /api/nop` | 401 | 🔸 | 🔸 | 🔸 | `DuocChayCode` |
| `GET /api/tien-do` · `GET /api/bai-nop/{baiId}` | 401 | ✅ của mình | ✅ của mình | ✅ của mình | lọc theo `userId` trong cookie |
| `POST /api/tro-giang/hoi` · `/hoi-truc-tiep` | 401 | ✅ | ✅ | ✅ | hạn mức theo `userId` và IP |
| `GET /api/tro-giang/lich-su` · `/luot-phan-tich` | 401 | ✅ của mình | ✅ của mình | ✅ của mình | |
| `GET /api/trang-thai` · `GET /api/thong-ke` | 401 | ✅ ⚠️ | ✅ | ✅ | chỉ middleware đăng nhập |
| `POST /api/hoi-thay-co` | 401 | ✅ | 403 | 403 | `GuiCauHoiAsync` |
| `GET /api/hoi-thay-co` · `/{id}` · `POST /{id}/tin-nhan` | 401 | ✅ của mình | rỗng / 404 | rỗng / 404 | so `HocSinhUserId` |
| `GET /api/thay-co/cau-hoi` · `/{id}` | 401 | 403 | 🔸 | ✅ | `BatBuocNguoiDay`, `DuocXem` |
| `POST /api/thay-co/cau-hoi/{id}/tin-nhan` · `/trang-thai` | 401 | 403 | 🔸 | ✅ | như trên |
| `GET /api/thay-co/lop` | 401 | 403 | 🔸 | 🔸 | QLĐT trả lớp |
| `GET /api/thay-co/lop/{lopId}/tien-do` | 401 | 403 | 🔸 | 🔸 | `TienDoLopService` |
| `GET /api/thay-co/lop/{lopId}/hoc-vien/{userId}/bai-nop/{baiId}` | 401 | 403 | 🔸 | 🔸 | + học viên thuộc lớp |
| `POST /api/tich-hop/tuyen-sinh/cham` | 🔸 chỉ với khoá đúng | 🔸 | 🔸 | 🔸 | `X-Tich-Hop-Key`, so thời gian hằng |

## 5. Ma trận dữ liệu (CRUD)

C = tạo · R = đọc · U = sửa · D = xoá. Vận hành có toàn quyền trên file nên không liệt kê.

| Dữ liệu | Học sinh | Thầy cô | Quản trị | Hệ thống (tự động) |
| --- | --- | --- | --- | --- |
| Đề bài, ví dụ | R | R | R | R (nạp lúc khởi động) |
| Test ẩn, bộ chấm riêng | — | — | — | R khi nộp |
| Gợi ý soạn sẵn | — (chỉ thấy gợi ý được trả) | — | — | R |
| Bài nộp (`bai-nop/*.jsonl`) | C (qua nộp bài), R của mình | R lớp mình | R lớp QLĐT trả | C |
| Phiên chat Robo (`phien/`) | C, R của mình | — | — | C, U |
| Câu hỏi thầy cô (`hoi-dap.json`) | C, R, U (nhắn tiếp) của mình | R, U (trả lời, trạng thái) lớp mình | R, U mọi câu | U (mốc đọc) |
| Tài khoản / mật khẩu học code (ở QLĐT) | U mật khẩu của mình (qua quên MK) | R học viên lớp mình | R | — |
| SĐT phụ huynh (ở QLĐT) | — (chỉ dùng để xác minh, không trả về) | — | — | gửi QLĐT để so |
| Thống kê token (bộ nhớ) | R ⚠️ | R | R | C, U |
| `api-keys.json`, `appsettings.json` | — | — | — | R |

Không vai trò nào có quyền **D** (xoá) qua giao diện. Yêu cầu xoá dữ liệu cá nhân xử lý theo quy trình ở [SEC §4](10-bao-mat-va-rui-ro.md).

## 6. Khoảng trống và đề xuất

| # | Hiện trạng | Rủi ro | Đề xuất | Ưu tiên |
| --- | --- | --- | --- | --- |
| PQ-01 | `/api/thong-ke`, `/api/trang-thai` mở cho học sinh | Lộ tên model, số liệu sử dụng (thấp) | Chỉ cho người dạy hoặc loopback | S |
| PQ-02 | Thầy cô thấy mật khẩu học code dạng rõ của học viên | Lộ mật khẩu nếu màn hình/CSV bị chia sẻ | Chỉ hiện khi bấm "Hiện", ghi log ai đã xem; lâu dài: bỏ lưu mật khẩu rõ ở QLĐT, chỉ cấp mật khẩu tạm | S |
| PQ-03 | Giáo viên rời lớp vẫn thấy câu hỏi cũ có tên mình | Truy cập ngoài phạm vi hiện tại | Chấp nhận (có lý do sư phạm) hoặc chỉ cho đọc, không trả lời | C |
| PQ-04 | Không có nhật ký truy cập (audit log) cho thao tác của người dạy | Không truy vết được khi có khiếu nại | Ghi log: ai xem code/tiến độ của ai, lúc nào | S |
| PQ-05 | Quản trị trên web học code không quản lý được cấu hình | Phải sửa file trên máy chủ | Chấp nhận ở giai đoạn này | W |
| PQ-06 | Xác minh quên mật khẩu chỉ bằng tên đăng nhập + SĐT phụ huynh | Bạn cùng lớp biết SĐT phụ huynh có thể đổi mật khẩu | Gửi mã OTP tới SĐT/Zalo phụ huynh, hoặc báo thầy cô khi mật khẩu bị đặt lại | S |

## 7. Cách kiểm thử ma trận

Mỗi ô ❌/🔸 trong §4 phải có ít nhất một ca kiểm thử âm (gọi bằng vai trò không được phép → mã lỗi đúng). Danh sách ca ở [08-ke-hoach-kiem-thu.md §5](08-ke-hoach-kiem-thu.md); hiện `HoiDapTests` và `TienDoLopTests` phủ phần hỏi đáp và tiến độ lớp.
