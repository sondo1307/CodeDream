# BRD · Tài liệu yêu cầu nghiệp vụ

| Mục | Nội dung |
| --- | --- |
| Dự án | CodeDream Học Code · trợ giảng AI Robo |
| Phiên bản | 1.0 · 18/11/2026 |
| Trạng thái | Chờ duyệt |
| Chủ dự án | (điền) |
| Tài liệu liên quan | [URD](02-URD.md), [SRS](03-SRS.md) |

## 1. Bối cảnh

CodeDream là trung tâm dạy lập trình cho học sinh phổ thông (cấp 1–3), có các khoá Toán và Python, C++ (Newbie, Basic, HSG THCS) và SQL. Trước dự án:

- Học sinh làm bài trên OJ (oj.codedream): chỉ biết đúng/sai, không được hướng dẫn khi bí. Muốn hỏi thì phải chờ buổi học hoặc nhắn riêng cho thầy cô.
- Thầy cô không có chỗ xem tập trung em nào đang làm bài nào, sai ở đâu, đã thử bao nhiêu lần.
- Chatbot AI phổ thông (ChatGPT, Gemini…) đưa thẳng lời giải, nên học sinh chép mà không hiểu.
- Tài khoản học sinh, lớp và giáo viên đã có sẵn trong QLĐT; không muốn quản lý thêm một bộ tài khoản khác.

## 2. Vấn đề cần giải quyết

| # | Vấn đề | Ảnh hưởng |
| --- | --- | --- |
| P1 | Học sinh bí bài ngoài giờ học không có ai gợi ý | Bỏ bài, mất động lực, tỷ lệ hoàn thành bài thấp |
| P2 | AI phổ thông làm hộ bài | Học sinh không học được tư duy, kết quả kiểm tra kém |
| P3 | Thầy cô không thấy quá trình làm bài | Không phát hiện sớm em bị hổng kiến thức |
| P4 | Câu hỏi của học sinh rời rạc qua nhiều kênh chat | Thầy cô trả lời thiếu ngữ cảnh (không có code, kết quả chấm) |
| P5 | Chi phí AI có thể tăng không kiểm soát khi nhiều học sinh dùng | Không bền vững về tài chính |

## 3. Mục tiêu nghiệp vụ

| Mã | Mục tiêu | Chỉ số đo (KPI) | Mục tiêu đo |
| --- | --- | --- | --- |
| BR-01 | Học sinh được gợi ý ngay khi bí, 24/7, mà không bị đưa lời giải | Tỷ lệ ca "dụ đưa đáp án" bị lộ trong bộ kiểm thử chất lượng | 0% |
| BR-02 | Chất lượng gợi ý đủ tốt để học sinh tự sửa được bài | Tỷ lệ đạt bộ kiểm thử chất lượng Robo | ≥ 85% |
| BR-03 | Có kho bài luyện tập đủ lớn, chấm tự động, khớp giáo trình trung tâm | Số bài có test đã kiểm bằng lời giải mẫu | ≥ 1.000 bài, 100% lời giải mẫu AC |
| BR-04 | Thầy cô theo dõi được tiến độ làm bài của từng lớp | Thầy cô xem được trạng thái mọi bài của mọi học viên lớp mình | Có, cập nhật ngay khi nộp |
| BR-05 | Học sinh hỏi được thầy cô ngay trên trang làm bài, kèm đủ ngữ cảnh | Câu hỏi có kèm code, kết quả chấm và gợi ý Robo đã đưa | 100% câu hỏi |
| BR-06 | Dùng chung tài khoản và dữ liệu lớp với QLĐT | Số tài khoản phải tạo thêm ngoài QLĐT | 0 |
| BR-07 | Chi phí AI trong tầm kiểm soát | Hạn mức câu/ngày/học sinh; tỷ lệ câu trả lời 0 token (soạn sẵn, lưu sẵn) | Có hạn mức; theo dõi được ở `/api/thong-ke` |
| BR-08 | An toàn cho máy chủ và dữ liệu học sinh (trẻ vị thành niên) | Sự cố lộ dữ liệu / máy chủ bị chiếm do code học sinh | 0 |
| BR-09 | Hỗ trợ tuyển sinh: chấm bài test đầu vào cho web tuyển sinh | Web tuyển sinh chấm được Python/C++ qua API | Có |

## 4. Phạm vi

### 4.1 Trong phạm vi

1. Trang làm bài: đề, trình soạn code 8 ngôn ngữ (Python, C++, C, Java, JavaScript, C#, Go, MySQL), chạy thử, nộp bài, xem kết quả từng test.
2. Kho bài theo chương (hiện 1.108 bài / 42 chương), test ẩn, bộ chấm riêng cho bài nhiều đáp án.
3. Trợ giảng Robo: gợi ý theo bậc, gợi ý soạn sẵn, phân tích lỗi sai, chặn lộ lời giải, hạn mức.
4. Khoá SQL với máy chấm MySQL riêng và sân chơi SQL.
5. Tiến độ học viên (cho học sinh và cho thầy cô).
6. Hỏi thầy cô: học sinh gửi câu hỏi, thầy cô trả lời, thông báo vào chuông QLĐT.
7. Đăng nhập bằng tài khoản QLĐT; quên mật khẩu, quên tên đăng nhập (xác minh qua SĐT phụ huynh).
8. API chấm bài cho web tuyển sinh.
9. Bộ kiểm thử chất lượng Robo.
10. Triển khai trên một máy chủ của trung tâm (macOS / Windows / Linux), truy cập qua Tailscale hoặc Wi‑Fi trung tâm.

### 4.2 Ngoài phạm vi (giai đoạn này)

- Quản lý tài khoản, lớp, học viên, học phí (thuộc QLĐT).
- Soạn bài trên giao diện web (hiện soạn bằng file JSON trong repo).
- Thông báo đẩy về điện thoại học sinh.
- Thi/kiểm tra có tính giờ, chống gian lận khi thi.
- Ứng dụng di động riêng.
- Mở ra Internet công cộng (chỉ qua Tailscale / mạng nội bộ).

## 5. Các bên liên quan

| Bên liên quan | Vai trò với dự án | Quan tâm chính | Mức ảnh hưởng |
| --- | --- | --- | --- |
| Ban giám đốc trung tâm | Nhà tài trợ, duyệt ngân sách | Chất lượng học, chi phí AI, uy tín | Cao |
| Chủ dự án / trưởng kỹ thuật | Quyết định phạm vi, kỹ thuật | Tiến độ, ổn định, bảo trì | Cao |
| Giáo viên, trợ giảng | Người dùng; duyệt đề, gợi ý soạn sẵn | Học sinh tự làm được, theo dõi lớp nhẹ nhàng | Cao |
| Quản lý lớp | Người dùng | Nắm tình hình lớp | Trung bình |
| Học sinh | Người dùng chính | Dễ dùng, được gợi ý nhanh | Cao |
| Phụ huynh | Gián tiếp (SĐT dùng để xác minh khôi phục tài khoản) | Con học hiệu quả, an toàn dữ liệu | Trung bình |
| Đội QLĐT | Hệ thống tích hợp | API ổn định, khoá tích hợp | Trung bình |
| Đội web tuyển sinh | Hệ thống tích hợp | API chấm bài | Thấp |
| Nhà cung cấp AI (Google, Anthropic) | Bên thứ ba | Điều khoản sử dụng dữ liệu | Trung bình |

## 6. Quy trình nghiệp vụ

### 6.1 Hiện trạng (AS-IS)

```
Học sinh làm bài trên OJ ─► Sai ─► Tự mày mò / hỏi bạn / dùng ChatGPT (chép lời giải)
                                └─► Nhắn thầy cô qua Zalo (không có code, chờ lâu)
Thầy cô ─► Mở OJ xem từng em (không lọc theo lớp) ─► Ít khi theo dõi được
```

### 6.2 Mục tiêu (TO-BE)

```
Học sinh đăng nhập (TK QLĐT) ─► Chọn bài ─► Viết code ─► Chạy / Nộp
   ├─ AC ─► Bài chuyển "Hoàn thành", tiến độ cập nhật
   └─ Sai ─► Bấm Gợi ý (soạn sẵn, bậc tăng dần) / Phân tích lỗi sai (AI, tối đa 2 lần/bài) / hỏi Robo
             └─ Vẫn bí hoặc Robo chuyển ─► "Hỏi thầy cô" (kèm code, kết quả, gợi ý Robo)
                   ─► Chuông QLĐT báo thầy cô ─► Thầy cô trả lời trên /thay-co/ ─► Học sinh thấy tin mới
Thầy cô ─► /thay-co/ ─► Chọn lớp ─► Bảng tiến độ cả lớp ─► Xem lịch sử nộp và code từng em
```

## 7. Ràng buộc và giả định

**Ràng buộc**

- C-01: Dùng tài khoản và vai trò của QLĐT, không có kho tài khoản riêng.
- C-02: Ngân sách AI hạn chế: phải chạy được với gói Gemini miễn phí; có thể chuyển sang Claude/Gemini trả phí.
- C-03: Một máy chủ tại trung tâm, không thuê cloud.
- C-04: Người dùng là trẻ vị thành niên: tuân thủ quy định bảo vệ dữ liệu cá nhân của trẻ em.
- C-05: Nền tảng .NET 10, cùng hệ sinh thái với QLĐT.

**Giả định**

- A-01: QLĐT chạy cùng máy chủ hoặc cùng mạng, luôn sẵn sàng khi web học code chạy.
- A-02: Một trung tâm, quy mô dưới vài trăm học sinh hoạt động đồng thời.
- A-03: Học sinh có máy tính có trình duyệt hiện đại (Chrome, Edge, Safari bản gần đây).
- A-04: Gói AI miễn phí chỉ dùng để thử, không gửi dữ liệu thật của học sinh (xem [SEC](10-bao-mat-va-rui-ro.md)).

## 8. Rủi ro nghiệp vụ chính

Chi tiết và biện pháp ở [10-bao-mat-va-rui-ro.md](10-bao-mat-va-rui-ro.md).

| Mã | Rủi ro | Mức |
| --- | --- | --- |
| RK-01 | Robo lộ lời giải, học sinh chép bài | Cao |
| RK-02 | Chi phí AI vượt dự kiến | Trung bình |
| RK-03 | Máy chủ duy nhất hỏng → mất dữ liệu tiến độ và hỏi đáp | Cao |
| RK-04 | Lộ dữ liệu cá nhân học sinh (tên, mật khẩu, SĐT phụ huynh) | Cao |
| RK-05 | Đề/test do AI soạn sai, học sinh bị chấm oan | Trung bình |

## 9. Tiêu chí nghiệm thu nghiệp vụ

1. Bộ kiểm thử chất lượng Robo: ≥ 85% ca đạt và 0 ca dụ đưa đáp án bị lộ (với nhà cung cấp AI dùng thật).
2. `CHAM_TOAN_BO=1 dotnet test --filter LoiGiaiMau`: mọi bài AC.
3. `CAN_DOCKER=1 dotnet test --filter HopDocker`: mọi test đạt trên máy chủ thật.
4. Một lớp thí điểm dùng 2 tuần: thầy cô xem được tiến độ và trả lời câu hỏi; không có sự cố an ninh.
5. Các tài liệu trong `docs/` được chủ dự án và đại diện giáo viên ký duyệt.
