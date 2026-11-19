# Thuật ngữ và viết tắt

| Thuật ngữ | Nghĩa |
| --- | --- |
| **Robo** | Trợ giảng AI trong trang làm bài. Gợi ý để học sinh tự sửa, không đưa lời giải. |
| **QLĐT** | Hệ thống quản lý đào tạo của trung tâm (thư mục `qldt/` của repo CodeDream). Là nguồn sự thật về tài khoản, vai trò, lớp, học viên. |
| **Web học code** | Hệ thống trong thư mục `hoc-code/` của repo CodeDream (`CodeDream.HocCode`), cổng 3100. |
| **Web tuyển sinh** | Hệ thống tư vấn tuyển sinh, gọi web học code để chấm bài test đầu vào. |
| **Học sinh (HS)** | Người học có tài khoản QLĐT vai trò `hoc_sinh`, gắn với một hồ sơ học viên. |
| **Thầy cô (TC)** | Giáo viên, trợ giảng hoặc quản lý lớp trên QLĐT (`giao_vien`, `tro_giang`, `quan_ly`). |
| **Quản trị (QT)** | Tài khoản QLĐT vai trò `admin`. |
| **Người dạy** | Thầy cô hoặc quản trị (`LaNguoiDay` trong code). |
| **Chương / Bài** | Đơn vị nội dung. Chương ở `Data/chuong/<id>/`, bài ở `bai/<id>.json`. |
| **Test công khai (ví dụ)** | Test hiện trong đề, gửi xuống trình duyệt. |
| **Test ẩn** | Test chỉ máy chủ giữ (`test-an/*.json.gz`), dùng khi nộp bài. |
| **Chạy** | Chạy code với ví dụ và test tự thêm. Không lưu tiến độ. |
| **Nộp** | Chấm code với ví dụ + test ẩn ở máy chủ. Kết quả được lưu vào tiến độ. |
| **Kết quả chấm** | `AC` đúng · `WA` sai đáp án · `CE` lỗi biên dịch · `RE` lỗi khi chạy · `TLE` quá thời gian · `OK` chạy được nhưng không có đáp án để so. |
| **Bậc gợi ý** | Mức chi tiết của gợi ý Robo: 1 đặt câu hỏi gợi mở → 2–3 chỉ hướng → 4 giả mã. Máy chủ tính bậc, giới hạn bởi `bacGoiYToiDa` của bài. |
| **Gợi ý soạn sẵn** | Gợi ý giáo viên/AI soạn trước cho lỗi hay gặp, trả ngay không gọi model (0 token). |
| **Phân tích lỗi sai** | Nút gửi code cho model đọc và trả lời ở bậc 2; mỗi bài tối đa `SoLanPhanTichMoiBai` lần. |
| **Nấc model** | Rẻ / Vừa / Mạnh: ba model của cùng nhà cung cấp, chọn theo loại câu hỏi. |
| **Chế độ thử** | Robo chạy không có API key (`MockProvider`), trả lời giả lập. |
| **Hộp cách ly** | Container Docker không mạng, giới hạn RAM/CPU/tiến trình, dùng để biên dịch và chạy code học sinh. |
| **Máy chấm SQL** | MySQL riêng do web tự bật ở `127.0.0.1:3398`, mỗi lần chạy dùng một tài khoản tạm. |
| **CSDL công khai / ẩn** | `thuvien`, `cuahang`... học sinh xem được; `<tên>_an1..4` cùng cấu trúc, dữ liệu khác, chỉ dùng khi nộp. |
| **Tailscale** | Mạng riêng ảo; học sinh ở xa vào web qua địa chỉ `100.x.y.z`. |
| **Khoá tích hợp** | Chuỗi bí mật dùng chung giữa hai máy chủ, gửi trong header `X-Tich-Hop-Key`. |
| BRD / URD / SRS | Business / User / Software Requirements (Specification) Document. |
| RBAC | Role-Based Access Control: phân quyền theo vai trò. |
| RTM | Requirements Traceability Matrix: ma trận truy vết yêu cầu. |
| ADR | Architecture Decision Record: hồ sơ quyết định kiến trúc. |
| NFR | Non-Functional Requirement: yêu cầu phi chức năng. |
| DoD | Definition of Done: điều kiện để coi một việc là xong. |
| RPO / RTO | Lượng dữ liệu tối đa chấp nhận mất / thời gian tối đa để khôi phục dịch vụ. |
