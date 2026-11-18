# URD · Tài liệu yêu cầu người dùng

| Mục | Nội dung |
| --- | --- |
| Phiên bản | 1.0 · 18/11/2026 |
| Truy vết lên | [BRD](01-BRD.md) |
| Truy vết xuống | [SRS](03-SRS.md), [Ma trận phân quyền](04-ma-tran-phan-quyen.md) |

## 1. Nhóm người dùng (actor)

| Actor | Mô tả | Cách vào hệ thống | Số lượng dự kiến |
| --- | --- | --- | --- |
| Khách | Chưa đăng nhập | Chỉ thấy trang đăng nhập, quên mật khẩu, quên tên đăng nhập | — |
| Học sinh (HS) | Tài khoản QLĐT `hoc_sinh`, gắn hồ sơ học viên | Đăng nhập bằng TK học code do QLĐT cấp | Vài trăm |
| Thầy cô (TC) | QLĐT `giao_vien`, `tro_giang`, `quan_ly` | Đăng nhập bằng TK QLĐT | Vài chục |
| Quản trị (QT) | QLĐT `admin` | Đăng nhập bằng TK QLĐT | 1–3 |
| Web tuyển sinh (HT-TS) | Máy chủ gọi máy chủ | Header `X-Tich-Hop-Key` | 1 |
| Vận hành (VH) | Người quản lý máy chủ | Truy cập trực tiếp máy chủ (localhost, file cấu hình) | 1–2 |

Tài khoản QLĐT có vai trò khác (phụ huynh, sale, kế toán…) **không** dùng được web học code.

## 2. Sơ đồ use case tổng quát

```
                 ┌──────────────────── Web học code ─────────────────────┐
 Khách ──────────┤ UC-01 Đăng nhập · UC-02 Quên mật khẩu · UC-03 Quên TK │
                 │                                                       │
 Học sinh ───────┤ UC-10 Xem danh sách bài/chương · UC-11 Làm bài        │
                 │ UC-12 Chạy thử · UC-13 Nộp bài · UC-14 Xem bài nộp    │
                 │ UC-15 Hỏi Robo · UC-16 Gợi ý · UC-17 Phân tích lỗi    │
                 │ UC-18 Hỏi thầy cô · UC-19 Sân chơi SQL                │
                 │                                                       │
 Thầy cô ────────┤ UC-30 Xem/ trả lời câu hỏi · UC-31 Đổi trạng thái     │
 (Quản trị: mọi  │ UC-32 Xem lớp + TK học sinh · UC-33 Tiến độ lớp       │
  lớp)           │ UC-34 Xem code bài nộp của học viên                   │
                 │                                                       │
 Web tuyển sinh ─┤ UC-50 Chấm bài test đầu vào                           │
 Vận hành ───────┤ UC-60 Cấu hình AI · UC-61 Chạy bộ kiểm thử · UC-62 Xem thống kê token │
                 └───────────────────────────────────────────────────────┘
                         │ đăng nhập, lớp, thông báo              │ gọi model
                         ▼                                        ▼
                       QLĐT                            Gemini / Claude / ...
```

## 3. User story theo nhóm

Định dạng: *Là <actor>, tôi muốn <việc>, để <lợi ích>.* Tiêu chí chấp nhận viết theo Given/When/Then rút gọn.

### 3.1 Khách

| Mã | User story | Ưu tiên | Tiêu chí chấp nhận | BR |
| --- | --- | --- | --- | --- |
| UR-K-01 | Là học sinh/thầy cô, tôi muốn đăng nhập bằng tài khoản QLĐT, để không phải nhớ thêm tài khoản | M | Đúng TK/MK → vào trang trước đó (`?tiep=`); sai → báo "Sai tài khoản hoặc mật khẩu"; sai 10 lần/10 phút/IP → khoá 10 phút; TK phụ huynh/sale → từ chối | BR-06 |
| UR-K-02 | Là học sinh quên mật khẩu, tôi muốn tự đặt mật khẩu mới bằng tên đăng nhập + SĐT bố/mẹ, để không phải chờ thầy cô | S | Đúng cặp TK + SĐT → đặt được MK mới (≥ 6 ký tự); quá 10 lần/10 phút/IP → chặn | BR-06 |
| UR-K-03 | Là học sinh quên tên đăng nhập, tôi muốn tìm lại bằng họ tên + SĐT bố/mẹ | S | Khớp → hiện tên đăng nhập; không khớp → thông báo chung, không tiết lộ là sai trường nào | BR-06 |
| UR-K-04 | Là khách, tôi không được xem đề, bài, Robo khi chưa đăng nhập | M | Trang HTML → chuyển sang đăng nhập; API → 401 | BR-08 |

### 3.2 Học sinh

| Mã | User story | Ưu tiên | Tiêu chí chấp nhận | BR |
| --- | --- | --- | --- | --- |
| UR-HS-01 | Xem danh sách bài theo chương, có trạng thái (chưa làm / ✓ hoàn thành / ✗ làm sai), độ khó, lọc theo trạng thái | M | Mỗi chương ghi số bài hoàn thành; bộ lọc hoạt động | BR-03, BR-04 |
| UR-HS-02 | Đọc "Kiến thức cần nhớ" của chương | S | Hiện ở trang chủ và tab 📘 Kiến thức | BR-03 |
| UR-HS-03 | Làm bài trên trang 3 cột (đề / code + test / Robo), kéo đổi độ rộng cột | M | Có tô màu cú pháp, chọn ngôn ngữ; ngôn ngữ máy chủ chưa cài thì hiện mờ | BR-03 |
| UR-HS-04 | Chạy thử code với ví dụ và các ca test tự thêm | M | Hiện kết quả từng ca; không lưu vào tiến độ | BR-03 |
| UR-HS-05 | Nộp bài để chấm với test ẩn | M | Trả kết quả từng test (đầu vào, đáp án, đầu ra, cắt 2000 ký tự); lưu vào tiến độ | BR-03, BR-04 |
| UR-HS-06 | Xem lại các lần nộp của một bài và mở lại code | M | Tab "Bài nộp": kết quả, số test đúng, ngôn ngữ, thời gian, lúc nộp, "Xem code" | BR-04 |
| UR-HS-07 | Bấm "Gợi ý" để nhận gợi ý tăng dần theo bậc | M | Mỗi lần bấm lên một bậc (không quá bậc tối đa của bài); đổi loại lỗi thì về bậc 1; bấm liên tục phải chờ 20 giây hoặc sửa code | BR-01, BR-07 |
| UR-HS-08 | Bấm "Phân tích lỗi sai" để Robo đọc code và chỉ chỗ sai | M | Tối đa 2 lần/bài; nút hiện số lần còn lại; cùng code + cùng kết quả thì nhắc lại phân tích cũ, không trừ lượt | BR-01, BR-07 |
| UR-HS-09 | Gõ câu hỏi tự do cho Robo | M | Robo không đưa lời giải dù em nói "thầy cho phép"; tối đa 30 câu/ngày | BR-01, BR-02 |
| UR-HS-10 | Thấy lại lịch sử chat Robo khi mở lại bài | S | Lịch sử lưu theo tài khoản và bài | BR-02 |
| UR-HS-11 | Gửi câu hỏi cho thầy cô của lớp, kèm code, kết quả chấm và gợi ý Robo đã đưa | M | Tối đa 10 câu/ngày; thầy cô của lớp nhận thông báo QLĐT | BR-05 |
| UR-HS-12 | Chat tiếp với thầy cô trong tab "Thầy cô", gửi kèm code mới | M | Thấy số tin chưa đọc; câu "đã xong" được mở lại khi em hỏi tiếp | BR-05 |
| UR-HS-13 | Xem cấu trúc và dữ liệu CSDL công khai ngay trong đề SQL, kết quả hiện dạng bảng, dòng lệch tô đỏ | M | — | BR-03 |
| UR-HS-14 | Dùng Sân chơi SQL để thử truy vấn tuỳ ý, có thể bật "Cho sửa dữ liệu" | C | Không chấm điểm; sửa trên bản sao tạm | BR-03 |
| UR-HS-15 | Được gợi ý tên bảng, cột, hàm (giải thích tiếng Việt) khi gõ SQL; lỗi MySQL có giải thích | S | — | BR-03 |

### 3.3 Thầy cô (giáo viên, trợ giảng, quản lý lớp)

| Mã | User story | Ưu tiên | Tiêu chí chấp nhận | BR |
| --- | --- | --- | --- | --- |
| UR-TC-01 | Nhận thông báo trên chuông QLĐT khi học sinh lớp mình hỏi, bấm là mở đúng câu | M | Link dạng `/thay-co/#<id>` | BR-05 |
| UR-TC-02 | Xem danh sách câu hỏi của các lớp mình phụ trách, lọc theo trạng thái và lớp | M | Không thấy câu hỏi của lớp khác | BR-05 |
| UR-TC-03 | Xem chi tiết câu hỏi: code, kết quả từng test, gợi ý Robo đã đưa, đề bài | M | — | BR-05 |
| UR-TC-04 | Trả lời câu hỏi; đánh dấu "đã xong" | M | Trả lời câu "mới" → chuyển "đang trao đổi" | BR-05 |
| UR-TC-05 | Xem danh sách lớp và học viên lấy từ QLĐT, kèm tài khoản/mật khẩu học code; in hoặc tải CSV | S | Chỉ lớp mình phụ trách | BR-06 |
| UR-TC-06 | Xem bảng tiến độ cả lớp: số bài đúng, sai, số lần nộp, lần nộp cuối, trạng thái từng bài | M | Chỉ học viên đang ở trong lớp | BR-04 |
| UR-TC-07 | Mở lịch sử nộp và code của một học viên ở một bài | M | Học viên phải thuộc lớp đó | BR-04 |
| UR-TC-08 | Bấm "Về QLĐT" để quay lại QLĐT | C | QLĐT không chạy thì báo rõ | BR-06 |
| UR-TC-09 | Duyệt đề và gợi ý soạn sẵn do AI soạn | S | Quy trình ngoài hệ thống (sửa file trong repo, xem [DEV](11-quy-trinh-phat-trien.md)) | BR-03 |

### 3.4 Quản trị

| Mã | User story | Ưu tiên | Tiêu chí chấp nhận | BR |
| --- | --- | --- | --- | --- |
| UR-QT-01 | Có mọi quyền của thầy cô, với mọi lớp và mọi câu hỏi | M | — | BR-04, BR-05 |

### 3.5 Hệ thống ngoài và vận hành

| Mã | User story | Ưu tiên | Tiêu chí chấp nhận | BR |
| --- | --- | --- | --- | --- |
| UR-TS-01 | Là web tuyển sinh, tôi muốn gửi code (Python/C++) + 1–30 test để chấm | S | Sai khoá → 401; chưa có hộp cách ly → 503 | BR-09 |
| UR-VH-01 | Là vận hành, tôi muốn đổi nhà cung cấp/model AI bằng file cấu hình | M | Sửa `api-keys.json` rồi khởi động lại; không có key → chế độ thử | BR-07 |
| UR-VH-02 | Xem token đã dùng | S | `/api/thong-ke` | BR-07 |
| UR-VH-03 | Chạy bộ kiểm thử chất lượng Robo trước khi đổi model/prompt | M | Báo cáo `KiemThu/ket-qua-*.json` | BR-01, BR-02 |
| UR-VH-04 | Cài máy chủ mới (Windows/Linux) bằng script, chuyển dữ liệu từ máy cũ | S | `trien-khai/*.ps1|sh` | BR-08 |
| UR-VH-05 | Giới hạn ai vào được web theo mạng (chỉ localhost, Tailscale, tuỳ chọn Wi‑Fi) | M | Máy ngoài nhận 403 | BR-08 |

## 4. Kịch bản use case chính

### UC-13 · Nộp bài

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh |
| Tiền điều kiện | Đã đăng nhập; máy chủ có hộp cách ly **hoặc** học sinh dùng chính máy chủ **hoặc** bài SQL |
| Luồng chính | 1. HS bấm "☁ Nộp bài". 2. Trình duyệt gửi `POST /api/nop` (bài, ngôn ngữ, code). 3. Máy chủ biên dịch, chạy với ví dụ + test ẩn (Docker hoặc MySQL). 4. So đầu ra theo `soSanh` của bài. 5. Ghi một dòng vào lịch sử nộp của tài khoản. 6. Trả kết quả từng test. 7. Giao diện cập nhật trạng thái bài và tab "Bài nộp". |
| Luồng thay thế | 3a. Không đủ điều kiện chạy → 403 kèm lý do. 3b. Ngôn ngữ chưa cài / máy chấm SQL chưa sẵn sàng → 503. 3c. Code rỗng/ngôn ngữ lạ → 400. |
| Hậu điều kiện | Bài ở trạng thái "Hoàn thành" nếu từng có lần AC; nếu chưa thì "Làm sai". |

### UC-15/16/17 · Nhờ Robo

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh |
| Luồng chính | 1. HS bấm Gợi ý / Phân tích lỗi sai / gõ câu hỏi. 2. Máy chủ kiểm hạn mức. 3. Nếu là nút Gợi ý và có gợi ý soạn sẵn khớp → trả ngay. 4. Nếu câu giống hệt đã trả lời (cùng bài, code, câu hỏi) → trả câu lưu sẵn. 5. Ngược lại tính bậc, chọn nấc model, gọi model. 6. Kiểm tra lộ lời giải (đếm dòng code + model rẻ chấm). 7. Lộ → viết lại một lần; vẫn lộ → chuyển thầy cô. 8. Trả câu trả lời (luồng NDJSON báo từng bước). |
| Luồng thay thế | 2a. Hết hạn mức → 429. 5a. Model quá tải/hết hạn mức → thử lại, lùi nấc Mạnh → Vừa → Rẻ. 5b. Quá 40 giây → báo em hỏi lại, không tính lượt. |
| Quy tắc | Bậc do máy chủ tính, học sinh không tự đổi được. Bài học không chứa lời giải mẫu. |

### UC-18 · Hỏi thầy cô

| Mục | Nội dung |
| --- | --- |
| Actor | Học sinh; nhận: Thầy cô |
| Luồng chính | 1. HS bấm "Hỏi thầy cô" (hoặc "Gửi câu này cho thầy cô" khi Robo chuyển). 2. Máy chủ hỏi QLĐT lớp đang học và người dạy của lớp. 3. Lưu câu hỏi kèm code, kết quả, tối đa 30 test (ưu tiên test sai), 3 gợi ý Robo gần nhất. 4. Gửi thông báo QLĐT cho từng người dạy (lỗi thông báo không làm hỏng việc gửi). |
| Luồng thay thế | 2a. HS chưa có lớp / lớp chưa có thầy cô → báo lỗi. 1a. Đã gửi 10 câu hôm nay (giờ Việt Nam) → 429. |

### UC-33 · Theo dõi tiến độ lớp

| Mục | Nội dung |
| --- | --- |
| Actor | Thầy cô, Quản trị |
| Luồng chính | 1. Vào `/thay-co/`, chọn lớp. 2. Máy chủ hỏi QLĐT các lớp người này phụ trách; lớp không có trong danh sách → 403. 3. Tổng hợp trạng thái từ lịch sử nộp của từng học viên có tài khoản. 4. Hiện bảng, sắp theo tên tiếng Việt. 5. Bấm một ô → xem lịch sử nộp kèm code. |

## 5. Yêu cầu về trải nghiệm

- Giao diện tiếng Việt, xưng "em" với học sinh, thông báo lỗi dễ hiểu.
- Robo trả lời ngắn, hiện tiến trình ("Robo đang nghĩ…", số chữ đã viết, đang kiểm tra) trong lúc chờ.
- Trình duyệt tự dừng chờ Robo sau 60 giây.
- Chạy được trên màn hình laptop phổ biến (≥ 1280 px); điện thoại không phải mục tiêu chính.
