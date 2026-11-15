# Soạn gợi ý soạn sẵn cho bài SQL (cho agent)

SQL=/private/tmp/claude-502/-Users-codedream-Documents-CodeDream-HocCode/fa371ae2-5256-4f29-8cc3-36dd4b6ccfc5/scratchpad/sql

Robo là trợ giảng AI tiếng Việt. Khi bài nộp của học sinh chưa đúng, học sinh bấm nút **Gợi ý**: lần 1 hiện gợi ý bậc 1, lần sau
bậc 2, rồi bậc 3. Các gợi ý này được soạn sẵn cho từng bài (không gọi model). Em soạn chúng.

QUAN TRỌNG: gợi ý KHÔNG nhìn thấy câu lệnh của học sinh. Mỗi gợi ý phải có ích cho MỌI bài làm sai của bài này: nhắm vào lỗi học sinh
hay mắc nhất ở bài đó (xem "ghiChu" của bài: người soạn đã liệt kê các lời giải sai phổ biến), diễn đạt thành việc cần tự kiểm tra:
"Em kiểm tra xem câu lệnh của em đã ... chưa?".

Với mỗi bài <id> trong danh sách, đọc:
- `$SQL/bai/<id>.json` (deBai, csdl, soSanh, kiemTra, ghiChu) và lời giải mẫu `$SQL/bai/<id>.sql` (để hiểu ý đồ và bẫy; TUYỆT ĐỐI không lộ ra).
- README của CSDL trong `$SQL/csdl/README-*.md` (bẫy dữ liệu của các bản ẩn: NULL, hoà, dòng không nối được...).
- Danh sách chương và khái niệm đã học: `$SQL/HUONG_DAN_SOAN_BAI.md` (cuối file). Không dùng khái niệm của chương SAU chương của bài.
Có thể chạy thử trên CSDL công khai: `$SQL/venv/bin/python $SQL/tools/chay_sql.py --csdl <ten> --sql "..."`.

Viết `$SQL/goi-y/<id>.json` = mảng JSON đúng 3 phần tử:
`[{"loai":"WA","bac":1,"noiDung":"..."},{"loai":"WA","bac":2,"noiDung":"..."},{"loai":"WA","bac":3,"noiDung":"..."}]`
(Lỗi cú pháp/lỗi chạy của MySQL đã có gợi ý chung theo mã lỗi; em chỉ soạn cho trường hợp **sai kết quả (WA)**.)

Các bậc:
- bậc 1: 1–2 câu hỏi để học sinh tự kiểm tra, tốt nhất chỉ ra một trường hợp dữ liệu cụ thể nên thử nghĩ tới (dòng có NULL, sách chưa ai mượn,
  hai sản phẩm cùng giá, khách không có đơn...). Không viết câu lệnh.
- bậc 2: nêu PHẦN dễ sai nhất (mệnh đề nào: điều kiện WHERE, kiểu JOIN, cột trong GROUP BY, HAVING hay WHERE, tiêu chí sắp xếp phụ,
  số cột/thứ tự cột kết quả, làm tròn...) và vì sao đáng nghi. Chưa nói cách sửa. Không viết câu lệnh.
- bậc 3: giải thích khái niệm then chốt bằng một ví dụ nhỏ KHÁC bài này (bảng khác, ngữ cảnh khác, vd. bảng `NhanVien(MaNV, Luong)`),
  được viết một đoạn SQL ngắn tối đa 3 dòng cho ví dụ KHÁC đó. Không đưa các bước giải của chính bài này.

Quy tắc chung:
- Tiếng Việt có dấu, giọng thân thiện, xưng "em", tối đa ~80 chữ, kết thúc bằng một câu hỏi hoặc một việc cụ thể để thử.
- Markdown: **đậm**, `TenCot`, `COUNT(*)`. Không tiêu đề. Bậc 1–2 không có khối code; bậc 3 được một khối code ngắn ≤ 3 dòng cho ví dụ khác.
- Lưu ý luật chấm: máy chấm không so tên cột, chỉ so số cột, thứ tự cột và giá trị; "bang" không xét thứ tự dòng; "bang-thu-tu" có xét.
  Nhắc học sinh kiểm tra thứ tự cột / sắp xếp khi đó là chỗ hay sai.
- Không nhắc nội dung cụ thể của CSDL ẩn (chỉ được nói chung: "dữ liệu chấm có thể có ...").

Kiểm tra mỗi file là JSON hợp lệ có 3 phần tử. Chỉ ghi vào `$SQL/goi-y/`.
Báo cáo: "<xong>/<tổng> xong" và bài nào em còn băn khoăn (mỗi bài một dòng).
