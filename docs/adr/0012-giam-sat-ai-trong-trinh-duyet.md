# ADR-0012: Giám sát AI lớp online chạy trong trình duyệt học sinh, bỏ sidecar trên máy chủ

- **Trạng thái:** Đã chấp nhận (thay thiết kế "sidecar `nhan-dien`" bản 4 trong `hoc-online/docs/thiet-ke.md`)
- **Ngày:** 2026-11-25 (bản 6); 2026-11-26 (bản 7: tự bật). Ghi lại 2026-12-02
- **Hệ thống:** HocOnline
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Lớp học online cần cảnh báo thầy cô khi học sinh chơi game, xem video, mạng xã hội hoặc rời camera. Thiết kế bản 4 đặt một tiến trình Python riêng (sidecar `nhan-dien`, CLIP + OCR) trên máy chủ trung tâm: trình duyệt gửi ảnh chụp màn hình JPEG lên máy chủ, máy chủ chuyển cho sidecar phân loại (`hoc-online/docs/thiet-ke.md:8-9`, `hoc-online/docs/thiet-ke.md:1033`). Đo thử, sidecar chiếm khoảng 0,9 GB RAM khi chạy (`hoc-online/docs/thiet-ke.md:1024`).

## Quyết định

- **Mọi mô hình chạy trong trình duyệt học sinh**; máy chủ không chạy mô hình nào, chỉ kiểm hợp lệ, hợp nhất nhãn + số và lưu cảnh báo (`hoc-online/src/CodeDream.HocOnline/Program.cs:32-33`, `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:16-22`, `hoc-online/docs/thiet-ke.md:14-16`).
  - Màn hình: Worker `/nhan-dien/worker-man-hinh.mjs` (MobileCLIP-S0 + PP-OCR trên onnxruntime-web 1.31.1).
  - Camera: Worker `/nhan-dien/worker-cam.js` (MediaPipe tasks-vision 1.2.2) (`hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:4-14`).
- Từ màn hình chỉ gửi **nhãn + số** (không ảnh, không chữ OCR). Ảnh JPEG bằng chứng chỉ gửi một lần, khi máy chủ đã tạo cảnh báo và xin ảnh; camera chỉ gửi số đếm (`hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:4-9`).
- Worker chặn mọi `fetch` khác gốc, máy chủ thêm CSP `connect-src 'self' blob: data:` cho Worker (`hoc-online/src/CodeDream.HocOnline/wwwroot/nhan-dien/worker-man-hinh.mjs:22-23`, `hoc-online/src/CodeDream.HocOnline/NhanDien/PhucVuNenSan.cs:91`).
- Thư mục `hoc-online/nhan-dien/` (Python) chỉ còn là công cụ đánh giá ngoại tuyến (`hoc-online/README.md:204`, `hoc-online/docs/thiet-ke.md:1666-1681`). Lệnh `scripts/codedream.py nhan-dien` chỉ in "đã bỏ" (`scripts/codedream.py:1262-1266`); bước cài tải mô hình cho trình duyệt bằng Node (`scripts/codedream.py:872-873`, `scripts/codedream.py:895`).
- Bản 7: lớp chưa có file cài đặt AI thì giám sát **tự bật**; thầy cô tắt thì giữ tắt; file đọc lỗi thì tạm tắt (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:11-23`, `hoc-online/docs/thiet-ke.md:2018`). Cờ toàn cục `NhanDien:Bat` (mặc định `true`) tắt được tất cả (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:10`).

## Các phương án đã cân nhắc

| Phương án | Ưu | Nhược |
| --- | --- | --- |
| Sidecar Python trên máy chủ (bản 4) | Một chỗ chạy mô hình, dễ đo | ~0,9 GB RAM trên máy chủ (`hoc-online/docs/thiet-ke.md:1024`); ảnh màn hình của mọi học sinh phải gửi lên máy chủ |
| **Mô hình trong trình duyệt học sinh** (bản 6) | Máy chủ không tốn tài nguyên mô hình; ảnh chỉ rời máy khi đã có cảnh báo | Phụ thuộc sức máy học sinh; tải mô hình lần đầu (riêng mô hình ảnh màn hình 22,9 MB, `hoc-online/docs/thiet-ke.md:1689`); kết quả do máy học sinh tự báo |

Chọn mô hình cụ thể và số đo trong Chrome thật (precision 1,00, recall 0,625 trên bộ ảnh đánh giá) ghi ở `hoc-online/docs/thiet-ke.md:1683-1696`.

## Hệ quả

- Kết quả phân loại do trình duyệt học sinh gửi lên, máy chủ không kiểm lại được bằng mô hình; học sinh sửa được script phía trình duyệt thì có thể gửi nhãn giả. Rủi ro ghi ở [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).
- Vẫn lưu dữ liệu cá nhân trên máy chủ: cảnh báo và ảnh bằng chứng giữ 7 ngày, ảnh tối đa 300 MB mỗi lớp (`hoc-online/src/CodeDream.HocOnline/NhanDien/NhanDienOptions.cs:45-46`); mẫu có nhãn (ảnh màn hình học sinh) chép khi thầy cô đánh giá Đúng/Sai và không tự xoá (`hoc-online/src/CodeDream.HocOnline/NhanDien/KhoAi.cs:25-37`).
- Giám sát tự bật với trẻ em: căn cứ pháp lý, thông báo và đồng ý của phụ huynh theo Luật Bảo vệ dữ liệu cá nhân 2025 và NĐ 13/2023/NĐ-CP **cần pháp chế xác nhận**. Theo thiết kế, học sinh luôn thấy thông báo lớp đang được giám sát (`hoc-online/docs/thiet-ke.md:2035`).
- Tài liệu thiết kế còn liệt kê khoá cấu hình của sidecar (mục 29) mà `NhanDienOptions` không còn; lệch này ghi ở mục "Vấn đề mở" của [README](README.md#vấn-đề-mở).

## Nguồn

- Commit `99d258f` (2026-11-25, "Lớp online: giám sát AI chạy trên máy học sinh, cảnh báo vào chat của thầy…"; thân commit ghi "Bỏ sidecar Python khỏi lúc chạy"), `30edfa1` (2026-11-26, "…giám sát AI tự bật, nút AI trên thanh nổi").
- `hoc-online/src/CodeDream.HocOnline/NhanDien/DieuPhoiAi.cs:16-22`, `hoc-online/src/CodeDream.HocOnline/wwwroot/giam-sat-ai.js:1-14`.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
| 2 | Giám sát AI tự bật (chụp, phân loại màn hình và camera của trẻ em) cần thông báo / đồng ý của phụ huynh dưới hình thức nào? | Pháp chế | Tuân thủ dữ liệu cá nhân trẻ em |
| 3 | Mẫu có nhãn (`du-lieu/nhan-dien/nhan/`) dùng vào việc gì, ai được đọc, giữ bao lâu? | Chủ dự án | Mục đích xử lý, thời hạn lưu |
