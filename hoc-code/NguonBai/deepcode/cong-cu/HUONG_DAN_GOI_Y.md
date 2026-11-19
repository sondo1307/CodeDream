# Soạn gợi ý soạn sẵn cho bài trong sách "Python cùng DeepCode"

NB=/Users/codedream/Documents/DeepCode-HocCode/NguonBai/deepcode

Robo là trợ giảng AI tiếng Việt của web học code. Khi bài nộp của học sinh chưa đúng, học sinh bấm **Gợi ý**: lần 1 hiện bậc 1,
lần sau bậc 2, rồi bậc 3. Gợi ý soạn sẵn được trả ngay, không gọi model. Bài luyện thêm lấy từ kho DCCD đã có gợi ý;
144 bài trong sách (`dc01…` → `dc24…`) cần soạn.

QUAN TRỌNG: gợi ý KHÔNG nhìn thấy code của học sinh. Mỗi gợi ý phải có ích cho MỌI bài làm sai của bài này: nhắm vào lỗi học sinh
hay mắc nhất ở chính bài đó, diễn đạt thành việc học sinh tự kiểm tra ("Em kiểm tra xem chương trình của em đã ... chưa?").

## Đọc gì cho mỗi bài `<id>`
- Đề và ví dụ: phần tử có `"id": "<id>"` trong `$NB/de-sach.json` (deBai, tests, buoi, doKho).
- Lời giải mẫu `$NB/loigiai/<id>.py` và lời giải độc lập `$NB/doc-lap/<id>.py`: để hiểu ý đồ và bẫy. TUYỆT ĐỐI không lộ lời giải.
- Bộ sinh test ẩn `$NB/sinh/<id>.py`: xem dữ liệu chấm có những trường hợp biên nào (n = 1, số âm, chuỗi rỗng, hoà, không có kết quả...).
  Chỉ được nói chung ("dữ liệu chấm có thể có ..."), không chép test ẩn.
- Cách so kết quả: `$NB/so-sanh.json` (mặc định `token` = bỏ qua khác biệt dấu cách/xuống dòng thừa, nhưng chữ, dấu câu,
  hoa/thường, số chữ số thập phân phải đúng; `so-thuc` = so số thực có sai số).
- Khái niệm CHƯA học ở buổi đó (không được dùng, không gợi ý dùng): xem hàm `chua_day` trong `$NB/cong-cu/tao_data.py`.
  Thứ tự: buổi 1 chỉ có input/print/chuỗi; buổi 2 thêm phép toán; buổi 3 thêm if/elif/else; buổi 4–6 thêm for/while;
  buổi 7 thêm list; buổi 8 thêm dictionary; buổi 9–17 thêm hàm tự viết (def); từ buổi 18 dùng được tất cả.
  Tên buổi ở `TEN_BUOI` cùng file.
- Mẫu giọng văn: các file `goi-y/*.json` sẵn có trong
  `/Users/codedream/Documents/DeepCode-HocCode/src/CodeDream.HocCode/DataDeepCode/chuong/dc-bNN/goi-y/` (gợi ý của bài luyện thêm).
Được chạy thử: `python3 -I $NB/loigiai/<id>.py` với dữ liệu tự nghĩ, để chắc mọi ví dụ trong gợi ý cho đúng kết quả.

## Viết `$NB/goi-y/<id>.json`
Mảng JSON đúng 6 phần tử, theo thứ tự:
`[{"loai":"WA","bac":1,"noiDung":"..."},{"loai":"WA","bac":2,...},{"loai":"WA","bac":3,...},
  {"loai":"TLE","bac":1,...},{"loai":"TLE","bac":2,...},{"loai":"TLE","bac":3,...}]`
(Lỗi cú pháp/lỗi chạy đã có gợi ý chung theo thông báo lỗi; chỉ soạn cho **sai kết quả (WA)** và **quá thời gian (TLE)**.)

WA:
- bậc 1: 1–2 câu hỏi để học sinh tự kiểm tra, tốt nhất nêu một trường hợp dữ liệu cụ thể nên thử (kèm kết quả đúng nếu cần,
  đã kiểm bằng lời giải mẫu). Không viết code.
- bậc 2: nêu PHẦN dễ sai nhất của bài này (định dạng in: chữ/dấu cách/dấu câu đúng từng ký tự; đổi kiểu `int`/`float`;
  làm tròn; điều kiện biên `<` hay `<=`; thứ tự xét các nhánh; lệch một; trường hợp đặc biệt...) và vì sao đáng nghi. Chưa nói cách sửa. Không viết code.
- bậc 3: giải thích khái niệm then chốt bằng một ví dụ KHÁC bài này (ngữ cảnh đời thường hoặc bài toán khác), có thể kèm tối đa
  2 dòng code cho ví dụ KHÁC đó. Không đưa các bước giải của chính bài này.

TLE (bài trong sách đều nhỏ, nên TLE gần như luôn do chương trình **đứng chờ** hoặc **lặp không dừng**):
- bậc 1: hỏi học sinh đếm số lần gọi `input()` so với số dòng đầu vào của đề / vòng lặp có chắc dừng không.
- bậc 2: chỉ chỗ đáng nghi nhất của bài này (đọc thừa dòng; `while` quên cập nhật biến; điều kiện dừng không bao giờ đúng;
  đọc từng số bằng nhiều `input()` trong khi các số nằm trên một dòng...). Chỉ nhắc tới vòng lặp nếu buổi đó đã học vòng lặp.
- bậc 3: một ví dụ đời thường khác minh hoạ ý đó, kết thúc bằng một việc cụ thể để thử.

## Quy tắc chung
- Tiếng Việt có dấu, thân thiện, xưng "em", mỗi gợi ý tối đa ~80 chữ, kết thúc bằng một câu hỏi hoặc một việc cụ thể để thử.
- Markdown: **đậm**, `input()`, `print`. Không tiêu đề, không danh sách đầu dòng. Bậc 1–2 không có khối code.
- Không dùng khái niệm học sinh chưa học ở buổi đó.
- Mọi ví dụ số/chuỗi nêu ra phải đúng (đã chạy thử). Không bịa yêu cầu không có trong đề.
- JSON hợp lệ, UTF-8, `ensure_ascii=False`, thụt lề 1 dấu cách như file mẫu.
