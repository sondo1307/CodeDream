# Hồ sơ quyết định kiến trúc (ADR)

Mỗi quyết định kiến trúc quan trọng là một file `NNNN-ten.md` theo [mẫu](0000-mau.md). Không sửa nội dung ADR đã chấp nhận; quyết định mới thay thế thì tạo ADR mới và đổi trạng thái ADR cũ.

Các ADR dưới đây ghi lại **những quyết định đã có trong code** (viết lại ngày 18/11/2026).

| Mã | Quyết định | Trạng thái |
| --- | --- | --- |
| [0001](0001-dung-tai-khoan-qldt.md) | Dùng tài khoản và vai trò của QLĐT, không có kho tài khoản riêng | Đã chấp nhận |
| [0002](0002-robo-khong-giu-loi-giai.md) | Robo không bao giờ có lời giải; bậc gợi ý do máy chủ tính; kiểm tra lộ trước khi hiển thị | Đã chấp nhận |
| [0003](0003-luu-file-json.md) | Lưu dữ liệu nghiệp vụ bằng file JSON/JSONL thay vì CSDL | Đã chấp nhận (xem lại khi > 500 học sinh) |
| [0004](0004-hop-cach-ly-docker.md) | Chạy code học sinh trong container Docker không mạng | Đã chấp nhận |
| [0005](0005-nhieu-nha-cung-cap-ai-3-nac.md) | Trừu tượng nhiều nhà cung cấp AI, chia 3 nấc model theo loại câu | Đã chấp nhận |
| [0006](0006-truy-cap-qua-tailscale.md) | Không mở ra Internet; học sinh ở xa vào qua Tailscale | Đã chấp nhận |
| [0007](0007-web-deepcode-cung-ma-nguon.md) | DeepCode là nhánh `deepcode` (worktree riêng) kế thừa CodeDream: QLĐT 4000/4080 + CSDL `deepcode_qldt`, web học code 4100 | Bị thay thế bởi ADR-0008 |
| [0008](0008-mot-repo-thuong-hieu-bang-cau-hinh.md) | Một repo `CodeDream` (`hoc-code/` + `qldt/`); CodeDream và DeepCode chạy từ cùng bản checkout, khác nhau bằng cấu hình | Đã chấp nhận |
