# Bảo mật, dữ liệu cá nhân và quản lý rủi ro

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Tham chiếu | OWASP Top 10 (2021), OWASP ASVS 4.0 mức 1, STRIDE, Luật Bảo vệ dữ liệu cá nhân 2025, Nghị định 13/2023/NĐ-CP |
| Lưu ý | Phần pháp lý là tóm tắt kỹ thuật, **cần người phụ trách pháp chế xác nhận** trước khi dùng làm chính sách |

## 1. Tài sản cần bảo vệ

| Tài sản | Mức nhạy cảm | Ở đâu |
| --- | --- | --- |
| Mật khẩu học code của học sinh (dạng rõ) | Cao | QLĐT; hiện trên `/thay-co/` |
| SĐT phụ huynh | Cao | QLĐT (web học code chỉ chuyển tiếp để so) |
| Code, câu hỏi, tin nhắn của học sinh | Trung bình (dữ liệu của trẻ em) | `du-lieu/` |
| Test ẩn, lời giải mẫu | Trung bình (giá trị sư phạm) | `Data/…/test-an`, `NguonBai/` |
| API key AI, khoá tích hợp | Cao (tài chính, truy cập QLĐT) | `api-keys.json` |
| Máy chủ trung tâm | Cao | Chạy cả QLĐT và PostgreSQL |

## 2. Mô hình đe doạ (STRIDE)

| Loại | Mối đe doạ | Biện pháp hiện có | Còn thiếu |
| --- | --- | --- | --- |
| **S**poofing | Đoán mật khẩu học sinh (6 chữ số) | 10 lần sai/10 phút/IP; QLĐT 5 lần/30 phút/TK (quên MK) | Khoá theo tài khoản ở đăng nhập; mật khẩu 6 số dễ đoán |
| S | Bạn cùng lớp đặt lại mật khẩu bằng SĐT phụ huynh | Giới hạn số lần thử | Không có yếu tố thứ hai (OTP); không báo phụ huynh/thầy cô |
| S | Giả web tuyển sinh gọi API chấm | Khoá + so thời gian hằng | — |
| **T**ampering | Học sinh sửa kết quả/tiến độ | Kết quả do máy chủ chấm; không có API sửa | — |
| T | Giả mạo cookie vai trò | Cookie ký/mã hoá bằng Data Protection của ASP.NET | Khoá Data Protection lưu mặc định theo máy; chuyển máy → mọi người đăng nhập lại (chấp nhận) |
| **R**epudiation | Không truy vết ai xem code/mật khẩu học sinh | — | Nhật ký truy cập (PQ-04) |
| **I**nformation disclosure | Robo lộ lời giải | Bài không chứa lời giải; bậc do máy chủ; kiểm tra lộ 2 lớp | Theo dõi tỷ lệ "chuyển thầy cô" |
| I | Lộ test ẩn | Không gửi xuống trình duyệt; CSDL ẩn không chạy được bằng nút Chạy | Kết quả nộp hiện đầu vào test ẩn bị sai → có thể dò dần bộ test (chấp nhận, như OJ) |
| I | Code học sinh đọc file máy chủ / `api-keys.json` | Hộp cách ly Docker; không Docker thì chỉ loopback | — |
| I | Dữ liệu học sinh gửi nhà cung cấp AI | Chỉ gửi đoạn cần thiết; không gửi họ tên | Gói miễn phí dùng dữ liệu để huấn luyện → **cấm dùng gói miễn phí trên PROD** |
| I | Mật khẩu học sinh hiện rõ trên trang thầy cô, CSV | Chỉ người dạy của lớp | Che mặc định (PQ-02) |
| I | `api-keys.json`, `du-lieu/` bị commit | `.gitignore` | Thêm kiểm tra bí mật trong CI (gitleaks) |
| **D**enial of service | Fork bomb, vòng lặp, ngốn RAM | Giới hạn tiến trình, RAM, CPU, thời gian | — |
| D | Spam Robo làm cạn ngân sách | Hạn mức học viên + IP, chống bấm liên tục, lưu sẵn | Cảnh báo khi vượt ngân sách |
| D | Truy vấn SQL nặng | 3 giây, 5.000 dòng, 4 truy vấn song song | — |
| **E**levation of privilege | Học sinh gọi API thầy cô | Kiểm `LaNguoiDay` ở service | Test tự động cho middleware (G-01) |
| E | Thoát container | `--cap-drop ALL`, `no-new-privileges`, user thường, không mạng, ổ chỉ đọc | Cập nhật Docker định kỳ; cân nhắc gVisor/rootless |

## 3. Đối chiếu OWASP Top 10 (2021)

| Mục | Trạng thái | Ghi chú |
| --- | --- | --- |
| A01 Broken Access Control | 🟡 | Kiểm tra quyền đầy đủ ở hỏi đáp/tiến độ (có test); `/api/thong-ke`, `/api/trang-thai` mở cho học sinh |
| A02 Cryptographic Failures | 🟡 | Đi HTTP thường; trên Tailscale đã mã hoá đường truyền, qua Wi‑Fi trung tâm thì **không**. Cookie không đặt `Secure` |
| A03 Injection | 🟢 | SQL học sinh chạy bằng tài khoản tạm giới hạn; giao diện thầy cô có `escapeHtml` — cần rà soát markdown |
| A04 Insecure Design | 🟡 | Quên mật khẩu chỉ bằng SĐT phụ huynh |
| A05 Security Misconfiguration | 🟡 | `AllowedHosts: *`; lọc mạng dựa trên IP nguồn (đúng khi không có reverse proxy) |
| A06 Vulnerable Components | ⚪ | Chưa quét định kỳ (`dotnet list package --vulnerable`, image Docker) |
| A07 Identification & Auth Failures | 🟡 | Mật khẩu 6 chữ số; chống dò theo IP |
| A08 Software & Data Integrity | 🟢 | Không tải code ngoài lúc chạy; script cài dùng `winget` |
| A09 Logging & Monitoring | 🔴 | Chưa có nhật ký bảo mật (đăng nhập, xem dữ liệu học sinh), chưa có cảnh báo |
| A10 SSRF | 🟢 | Địa chỉ gọi ra lấy từ cấu hình, không từ người dùng |

🟢 đạt · 🟡 một phần · 🔴 chưa · ⚪ chưa đánh giá

## 4. Dữ liệu cá nhân (đặc biệt của trẻ em)

### 4.1 Dữ liệu xử lý

| Loại | Ví dụ | Mục đích | Cơ sở |
| --- | --- | --- | --- |
| Định danh | Họ tên, `userId`, `hocVienId`, lớp | Đăng nhập, phân quyền, hỏi thầy cô | Hợp đồng đào tạo với phụ huynh |
| Liên hệ phụ huynh | SĐT bố/mẹ | Xác minh khôi phục tài khoản | Hợp đồng; chỉ so, không lưu ở web học code |
| Quá trình học | Code, kết quả, câu hỏi, chat Robo | Chấm bài, gợi ý, theo dõi tiến độ | Hợp đồng đào tạo |
| Kỹ thuật | IP, cookie | Bảo mật, hạn mức | Lợi ích chính đáng |

### 4.2 Việc cần làm để tuân thủ

| # | Việc | Người làm | Trạng thái |
| --- | --- | --- | --- |
| DP-01 | Bổ sung điều khoản xử lý dữ liệu (kể cả gửi sang nhà cung cấp AI nước ngoài) vào hợp đồng/đơn đăng ký học, có **đồng ý của phụ huynh** | Trung tâm + pháp chế | Chưa |
| DP-02 | Lập hồ sơ đánh giá tác động xử lý dữ liệu cá nhân và hồ sơ chuyển dữ liệu ra nước ngoài (theo quy định hiện hành) | Pháp chế | Chưa |
| DP-03 | Chỉ dùng gói AI trả phí có cam kết không dùng dữ liệu để huấn luyện trên PROD | Vận hành | Cần xác nhận |
| DP-04 | Không gửi họ tên, SĐT, lớp sang nhà cung cấp AI | Lập trình | Đạt (prompt chỉ có đề, code, kết quả) — giữ nguyên khi sửa `PromptBuilder` |
| DP-05 | Quy định thời hạn lưu (xem [DD §4](06-thiet-ke-du-lieu.md)) và công cụ xoá/ẩn danh | Chủ dự án + lập trình | Chưa |
| DP-06 | Quy trình tiếp nhận yêu cầu xem/xoá dữ liệu từ phụ huynh (≤ 72 giờ phản hồi) | Trung tâm | Chưa |
| DP-07 | Quy trình thông báo khi lộ dữ liệu (§5) | Chủ dự án | Có bản nháp |
| DP-08 | Mã hoá bản sao lưu | Vận hành | Chưa |

## 5. Ứng phó sự cố bảo mật

1. **Phát hiện** (log, báo cáo của thầy cô/học sinh) → báo ngay chủ dự án.
2. **Khoanh vùng** trong 1 giờ: tắt `ChoCungWifi`, bỏ share Tailscale máy chủ, hoặc dừng web; đổi khoá tích hợp và API key nếu nghi lộ.
3. **Đánh giá**: dữ liệu nào, của bao nhiêu học sinh, từ lúc nào.
4. **Thông báo**: theo thời hạn luật định (Nghị định 13/2023 quy định 72 giờ cho cơ quan chuyên trách) và thông báo phụ huynh bị ảnh hưởng.
5. **Khắc phục**, viết báo cáo sau sự cố, thêm test hồi quy.

## 6. Sổ đăng ký rủi ro

Khả năng (K) và Ảnh hưởng (A) thang 1–5; Mức = K × A (≥ 15 Cao · 8–14 Trung bình · ≤ 7 Thấp).

| Mã | Rủi ro | K | A | Mức | Biện pháp | Người chịu trách nhiệm | Trạng thái |
| --- | --- | --- | --- | --- | --- | --- | --- |
| RK-01 | Robo lộ lời giải | 2 | 4 | 8 TB | Kiểm tra lộ 2 lớp; bộ kiểm thử 0 ca lộ; mở rộng lên ~200 ca từ bài nộp thật (ẩn danh) | Chủ dự án | Đang kiểm soát |
| RK-02 | Chi phí AI vượt ngân sách | 3 | 3 | 9 TB | Hạn mức, gợi ý soạn sẵn, lưu sẵn, 3 nấc; thêm cảnh báo ngân sách | Vận hành | Đang kiểm soát |
| RK-03 | Máy chủ hỏng → mất `du-lieu/` | 2 | 5 | 10 TB | Sao lưu tự động hằng ngày, có bản ngoài máy | Vận hành | **Chưa xử lý** |
| RK-04 | Lộ mật khẩu học sinh qua trang/CSV thầy cô | 3 | 4 | 12 TB | Che mặc định, nhật ký xem; lâu dài bỏ lưu mật khẩu rõ | Lập trình + QLĐT | Mở |
| RK-05 | Đề/test do AI soạn sai | 3 | 3 | 9 TB | Giải mù + lời giải mẫu AC; thầy cô đọc lại; nút báo lỗi đề (đề xuất) | Người soạn bài | Đang kiểm soát |
| RK-06 | Đặt lại mật khẩu trái phép bằng SĐT phụ huynh | 3 | 3 | 9 TB | OTP hoặc báo cho thầy cô/phụ huynh | Lập trình + QLĐT | Mở |
| RK-07 | Thoát hộp cách ly Docker | 1 | 5 | 5 Thấp | Giới hạn quyền; cập nhật Docker; test `HopDocker` | Vận hành | Đang kiểm soát |
| RK-08 | Vi phạm quy định dữ liệu cá nhân trẻ em | 3 | 4 | 12 TB | DP-01..08 | Ban giám đốc | Mở |
| RK-09 | QLĐT ngừng → không ai đăng nhập được | 2 | 4 | 8 TB | Cùng máy chủ, cùng tác vụ khởi động; giám sát | Vận hành | Đang kiểm soát |
| RK-10 | Nhà cung cấp AI đổi giá/model, ngừng model | 3 | 2 | 6 Thấp | Trừu tượng nhiều nhà cung cấp; model cấu hình được; bộ kiểm thử khi đổi | Lập trình | Đang kiểm soát |
| RK-11 | Người duy nhất hiểu hệ thống nghỉ | 3 | 4 | 12 TB | Bộ tài liệu này; ADR; README | Chủ dự án | Đang xử lý |
| RK-12 | Wi‑Fi trung tâm (HTTP không mã hoá) bị nghe lén cookie | 2 | 3 | 6 Thấp | Wi‑Fi WPA2/3 riêng cho học sinh; hoặc HTTPS nội bộ | Vận hành | Mở |

Rà soát sổ rủi ro **mỗi tháng** và khi có sự cố.
