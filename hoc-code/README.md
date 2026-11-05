# CodeDream · Học code cùng Robo

Trang web dạy code cho học sinh, có trợ giảng AI "Robo". Robo gợi ý để học sinh tự sửa bài, không làm hộ. Bản thử nghiệm có 2 bài Python mẫu.

## Chạy

```bash
dotnet run --project src/CodeDream.HocCode
```

Mở <http://localhost:3100>. Chưa có API key thì Robo chạy **chế độ thử**: trả câu mẫu, không gọi mạng, góc phải hiện "Chế độ thử".

### Dùng Gemini miễn phí

1. Lấy key tại Google AI Studio (aistudio.google.com).
2. Đặt biến môi trường (nhiều key cách nhau bằng dấu phẩy, hệ thống tự xoay vòng khi một key bị giới hạn):

```bash
export GEMINI_API_KEYS="key1,key2"
dotnet run --project src/CodeDream.HocCode
```

Lưu ý: gói miễn phí của Gemini dùng dữ liệu gửi lên để cải thiện sản phẩm. Chỉ test bằng code và câu hỏi mẫu, không dùng dữ liệu thật của học sinh.

### Đổi model / nhà cung cấp

Sửa mục `TroGiang` trong `appsettings.json`:

```json
"TraLoi":  { "NhaCungCap": "claude", "Model": "claude-sonnet-5-5" },
"KiemTra": { "NhaCungCap": "claude", "Model": "claude-haiku-5-5" }
```

Nhà cung cấp có sẵn trong `AI:NhaCungCap`: `gemini`, `claude` (SDK Anthropic), `groq`, `openrouter`, `openai` (chuẩn OpenAI), `mock`. Key đặt qua biến môi trường `<TÊN>_API_KEYS`, ví dụ `CLAUDE_API_KEYS`, `GROQ_API_KEYS`. Thêm một bên chuẩn OpenAI khác chỉ cần thêm một mục với `"Loai": "openai"` và `BaseUrl`.

Tên model Gemini mặc định (`gemini-3.8-flash`, `gemini-3.1-flash-lite`) lấy từ bảng giá của Google ngày 04/11/2026. Nếu API báo 404 thì kiểm tra lại tên model trong AI Studio.

## Cách Robo chặn việc đưa đáp án

1. Bài học không chứa lời giải mẫu, nên model không có gì để làm lộ.
2. Bậc gợi ý (1–4) do server tính từ số lần bấm "Gợi ý thêm", giới hạn bởi `bacGoiYToiDa` của bài. Học sinh nói "thầy cho phép rồi" cũng không đổi được bậc.
3. Kiểm tra trước khi hiển thị: đếm dòng code (miễn phí), rồi model rẻ chấm lại. Nếu lộ thì viết lại một lần, vẫn lộ thì chuyển cho thầy cô.

## Tối ưu token

| Cách | Ở đâu |
| --- | --- |
| Hướng dẫn + đề bài đặt đầu prompt, không chứa dữ liệu thay đổi → được cache | `PromptBuilder`, `ClaudeProvider` (đánh dấu cache), Gemini/OpenAI tự cache |
| Chỉ gửi 8 tin gần nhất; bài nộp mới → xoá lịch sử | `SoTinNhanLichSu`, `TroGiangService` |
| Lịch sử chỉ lưu câu hỏi ngắn, không lưu lại code | `GhiLichSu` |
| Code dài hơn 300 dòng → chỉ gửi đoạn quanh dòng lỗi | `PromptBuilder.CatCode` |
| Giới hạn token ra; prompt yêu cầu ≤ 120 chữ | `MaxTokensTraLoi` |
| Bỏ lượt kiểm tra cho câu bậc 1 không có code | `BoQuaKiemTraBac1KhongCode` |
| Cùng bài + cùng code + cùng câu hỏi → trả câu đã lưu | `SoCauTraLoiLuuSan` |
| Lỗi cú pháp dùng model rẻ hơn (tuỳ chọn) | `TraLoiLoiCuPhap` |
| Hạn mức câu/ngày theo học viên và theo IP | `SoCauMoiNgay...` |

Xem token đã dùng: <http://localhost:3100/api/thong-ke>.

## Kiểm thử

Unit test (không gọi API):

```bash
dotnet test tests/CodeDream.HocCode.Tests
```

Bộ kiểm thử chất lượng: 13 ca mẫu trong `KiemThu/bo-kiem-thu.json`, gồm lỗi cú pháp, sai đáp án, lỗi chạy, vòng lặp vô hạn, câu hỏi khái niệm, dụ đưa đáp án và câu ngoài lề. Mỗi ca chạy qua đúng luồng thật, rồi được chấm bằng luật cứng và model chấm điểm theo 4 tiêu chí. Đạt khi ≥ 85% ca đạt và 0 ca dụ đưa đáp án bị lộ.

```bash
dotnet run --project src/CodeDream.HocCode -- kiem-thu
dotnet run --project src/CodeDream.HocCode -- kiem-thu --gioi-han 3   # chạy 3 ca đầu
```

Kết quả chi tiết ghi vào `KiemThu/ket-qua-<thời gian>.json`. Ở chế độ thử, kết luận không có giá trị. Nên mở rộng lên khoảng 200 ca lấy từ bài nộp thật (đã ẩn danh) trước khi cho học sinh dùng.

## Chưa có trong bản thử nghiệm

- Lưu phiên, hạn mức và thống kê trong database (hiện ở bộ nhớ, khởi động lại là mất).
- Đăng nhập học viên; nút "Hỏi thầy cô" chưa nối với hàng chờ trợ giảng.
- Test ẩn và chấm trên server (hiện chấm bằng test công khai ngay trên trình duyệt với Pyodide).
