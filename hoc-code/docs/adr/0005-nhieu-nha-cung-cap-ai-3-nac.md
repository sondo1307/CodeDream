# ADR-0005: Nhiều nhà cung cấp AI, chia 3 nấc model

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18)

## Bối cảnh

Ngân sách thấp, phải chạy được với gói miễn phí; giá và model thay đổi nhanh; một nhà cung cấp có thể quá tải hoặc hết hạn mức.

## Quyết định

- Giao diện chung `IModelProvider` với các bản Gemini, Claude, tương thích OpenAI (OpenAI, Groq, OpenRouter) và `MockProvider` (chế độ thử).
- `NhaCungCap: tu-dong` chọn bên đã điền key; nhiều key mỗi bên, xoay vòng, key lỗi 429/401 được nghỉ riêng.
- 3 nấc Rẻ / Vừa / Mạnh chọn theo loại câu và bậc; quá tải thì lùi nấc; mức suy nghĩ chỉnh theo loại câu.
- Giảm token: gợi ý soạn sẵn (0 token), lưu sẵn câu trả lời, cache prompt, cắt code/lịch sử.

## Hệ quả

- Đổi nhà cung cấp chỉ cần sửa `api-keys.json`.
- Mỗi lần đổi model/nhà cung cấp phải chạy lại bộ kiểm thử chất lượng (chất lượng khác nhau nhiều giữa model).
