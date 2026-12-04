# ADR-0005: Nhiều nhà cung cấp AI, chia 3 nấc model

- **Trạng thái:** Đã chấp nhận
- **Ngày:** 2026-11 (ghi lại 2026-11-18; cập nhật nguồn cho monorepo 2026-12-02)
- **Hệ thống:** HocCode, DeepCode
- **Người quyết định:** ⚠️ Cần xác nhận

## Bối cảnh

Ngân sách thấp, phải chạy được với gói miễn phí; giá và model thay đổi nhanh; một nhà cung cấp có thể quá tải hoặc hết hạn mức.

## Quyết định

- Giao diện chung `IModelProvider` (`hoc-code/src/CodeDream.HocCode/AI/IModelProvider.cs:39`) với các bản Gemini, Claude (`anthropic`), tương thích OpenAI (OpenAI, Groq, OpenRouter) và `MockProvider` khi chưa có key (`hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:28-43`).
- `NhaCungCap: tu-dong` (`hoc-code/src/CodeDream.HocCode/appsettings.json:90`) chọn bên đầu tiên đã điền key theo thứ tự Gemini, Claude; không có key thì Gemini ở chế độ thử (`hoc-code/src/CodeDream.HocCode/AI/ChonNhaCungCap.cs:13-17`).
- Nhiều key mỗi bên, xoay vòng; key lỗi 429/401/403 được cho nghỉ, lỗi hạn mức chỉ nghỉ với model đó (`hoc-code/src/CodeDream.HocCode/AI/KeyPool.cs:4-5`, `hoc-code/src/CodeDream.HocCode/AI/KeyPool.cs:19-20`).
- 3 nấc Rẻ / Vừa / Mạnh chọn theo loại câu và bậc: TLE → Mạnh, CE → Rẻ, bậc ≤ 1 Rẻ, bậc ≥ 4 Mạnh, còn lại Vừa (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:391-396`); quá tải thì lùi nấc Mạnh → Vừa → Rẻ (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangService.cs:402-412`).
- Giảm token: gợi ý soạn sẵn (không gọi model), lưu sẵn câu trả lời (tối đa 2000 câu), chỉnh mức suy nghĩ theo loại câu (`hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:24-28`, `hoc-code/src/CodeDream.HocCode/TroGiang/TroGiangOptions.cs:74`).

## Hệ quả

- Đổi nhà cung cấp: sửa `api-keys.json` (DeepCode: `api-keys.deepcode.json`, `hoc-code/src/CodeDream.HocCode/appsettings.DeepCode.json:10`), **hoặc** chọn Gemini/Claude trên thanh trên cùng của web; lựa chọn lưu ở `du-lieu/nha-cung-cap.json`, có hiệu lực không cần khởi động lại (`hoc-code/src/CodeDream.HocCode/AI/NhaCungCapHienTai.cs:6-9`, `hoc-code/src/CodeDream.HocCode/Program.cs:30-35`, `hoc-code/src/CodeDream.HocCode/Program.cs:377`).
- Mỗi lần đổi model/nhà cung cấp phải chạy lại bộ kiểm thử chất lượng (chất lượng khác nhau nhiều giữa model). Đây là quy trình, code không ép (**Đề xuất** gắn vào quy trình phát hành).
- Câu hỏi và code của học sinh được gửi tới nhà cung cấp AI bên ngoài; phần dữ liệu cá nhân được ghi trong [10-bao-mat-va-rui-ro.md](../10-bao-mat-va-rui-ro.md).

## Nguồn

- `hoc-code/src/CodeDream.HocCode/AI/ProviderRegistry.cs:11-56`
- `hoc-code/src/CodeDream.HocCode/AI/KeyPool.cs:1-75`
- Commit `87aecaa` (2026-11-18, "Add configurable AI provider switching").

## Ghi chú cập nhật 2026-12-02

Quyết định không đổi. Đã thêm nguồn; ghi thêm cách đổi nhà cung cấp ngay trên web (`NhaCungCapHienTai`), có trong code nhưng bản cũ chưa nhắc.

## Câu hỏi mở

| # | Câu hỏi | Ai trả lời | Ảnh hưởng |
| --- | --- | --- | --- |
| 1 | Ai là người quyết định ADR này? | Chủ dự án | Hồ sơ ADR |
