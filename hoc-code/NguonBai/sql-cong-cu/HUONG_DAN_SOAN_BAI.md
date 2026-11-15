# Hướng dẫn soạn bài SQL (cho agent soạn bài)

Ta làm khoá **SQL** cho web học code của trung tâm CodeDream, kiểu HackerRank: mỗi bài là một câu hỏi, học sinh viết câu lệnh
**MySQL**, máy chấm chạy trên một CSDL rồi so bảng kết quả với đáp án. Học sinh lớp 10–12 (và người tự học), học theo
giáo trình CSDL của trung tâm (MySQL). Đề viết **tiếng Việt có dấu**, giọng thân thiện, xưng "em" với học sinh khi cần.

Thư mục làm việc: `SQL=/private/tmp/claude-502/-Users-codedream-Documents-CodeDream-HocCode/fa371ae2-5256-4f29-8cc3-36dd4b6ccfc5/scratchpad/sql`

## Tài liệu nguồn
- Giáo án từng buổi: `$SQL/txt-a/GiaoAn_BuoiN_*.txt` (đọc buổi của chương em soạn: mục tiêu, ví dụ, phần luyện tập, BTVN).
  Bài phải bám nội dung buổi đó (đúng khái niệm, cùng kiểu câu hỏi), nhưng viết lại thành bài chấm tự động và thêm bài mới cho đủ số lượng.
- CSDL dùng chung: `$SQL/csdl/*.sql` và mô tả `$SQL/csdl/README-*.md`. Công khai: `thuvien`, `cuahang`, `truonghoc`, `trong` (rỗng),
  `phang`, `thamtu`. Mỗi CSDL công khai `X` có các bản ẩn `X_an1`, `X_an2`, ... cùng cấu trúc, dữ liệu khác (để bắt bài làm sai/"chép cứng").
  KHÔNG sửa file trong `$SQL/csdl/`. Cần dữ liệu đặc biệt thì báo lại trong phần ghi chú, đừng tự tạo CSDL mới.

## Công cụ
```
$SQL/venv/bin/python $SQL/tools/chay_sql.py --csdl thuvien --sql "SELECT ..."
$SQL/venv/bin/python $SQL/tools/chay_sql.py --csdl thuvien --file $SQL/bai/<id>.sql [--kiemtra "SELECT ..."]
$SQL/venv/bin/python $SQL/tools/chay_sql.py --csdl thuvien --schema
```
Chạy trên MySQL thật (giống máy chấm): nạp CSDL vào CSDL tạm, đặt "hôm nay" = **2025-11-20 09:00:00** (CURDATE(), NOW() luôn trả mốc này),
chạy câu lệnh, in bảng kết quả CUỐI CÙNG (dòng tiêu đề + các dòng, ngăn bằng TAB). Có `--kiemtra` thì sau khi chạy câu lệnh, in kết quả câu kiểm tra.
Mã lỗi in ra stderr: `LOI 1064` = sai cú pháp.

## Mỗi bài = 2 file trong `$SQL/bai/`
1. `<id>.json`:
```json
{
  "id": "sql03-07",
  "chuong": "sql-c03",
  "thuTu": 7,
  "tieuDe": "Sách đắt nhất",
  "doKho": 2,
  "csdl": "thuvien",
  "csdlViDu": ["thuvien"],
  "soSanh": "bang-thu-tu",
  "kiemTra": null,
  "deBai": "markdown ...",
  "ghiChu": "ghi chú cho giáo viên/người duyệt (không hiện cho học sinh)"
}
```
2. `<id>.sql`: **lời giải mẫu** (câu lệnh MySQL đúng, chạy được bằng công cụ trên mọi bản CSDL).

- `id`: `sqlNN-MM` (NN = số chương 2 chữ số, MM = số thứ tự 2 chữ số), chữ thường. `chuong`: `sql-cNN`.
- `doKho`: 1–5 sao (1 = một mệnh đề; 3 = vài mệnh đề kết hợp; 5 = khó kiểu HackerRank Hard).
- `csdl`: họ CSDL. Máy chấm chạy ví dụ trên `csdlViDu` (mặc định `[csdl]`, công khai, học sinh xem được dữ liệu)
  và chấm ẩn trên mọi bản `csdl_anN`. Bài cần 2 ví dụ công khai thì để ví dụ thứ hai là một CSDL công khai khác cùng cấu trúc (hiếm, thường không cần).
- `soSanh`:
  - `"bang"`: chỉ so tập các dòng (thứ tự dòng tuỳ ý). Dùng khi đề KHÔNG yêu cầu sắp xếp.
  - `"bang-thu-tu"`: phải đúng thứ tự dòng. Chỉ dùng khi đề nói rõ sắp xếp theo gì; khi đó tiêu chí sắp xếp phải làm thứ tự
    **duy nhất trên mọi bản CSDL** (nếu có thể hoà thì đề phải nêu tiêu chí phụ, vd. "giá giảm dần, cùng giá thì theo mã sách tăng dần").
  - Máy chấm KHÔNG so tên cột, chỉ so **số cột và giá trị từng ô theo đúng thứ tự cột**; số so theo giá trị (45000 = 45000.00).
    Vì vậy đề phải nói rõ **các cột cần in và thứ tự cột** (vd. "In ra: MaSach, TenSach, Gia").
- `kiemTra`: chỉ cho bài **thay đổi dữ liệu/cấu trúc** (INSERT/UPDATE/DELETE/CREATE/ALTER...): một câu SELECT chạy SAU lệnh của học sinh, kết quả của
  nó được so với đáp án. Phải có ORDER BY đầy đủ hoặc dùng `"soSanh": "bang"`. Với bài tạo bảng, kiểm tra qua `information_schema`
  (vd. `SELECT LOWER(COLUMN_NAME), DATA_TYPE, IS_NULLABLE, COLUMN_KEY FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND LOWER(TABLE_NAME) = 'docgia' ORDER BY ORDINAL_POSITION`),
  luôn dùng `TABLE_SCHEMA = DATABASE()` và `LOWER(...)` cho tên bảng/cột. Có thể kiểm tra cả ràng buộc bằng cách để câu kiểm tra
  thử dữ liệu? KHÔNG — câu kiểm tra chỉ đọc. Muốn kiểm tra khoá ngoại thì đọc `information_schema.KEY_COLUMN_USAGE` / `TABLE_CONSTRAINTS`.
  Bài thay đổi dữ liệu học sinh có thể viết nhiều câu lệnh; câu kiểm tra phải chịu được các cách viết đúng khác nhau
  (vd. không phụ thuộc tên ràng buộc tự sinh, không phụ thuộc độ dài VARCHAR nếu đề không bắt buộc).
- Không dùng tính năng ngoài MySQL 8 thông dụng; tránh hàm phụ thuộc múi giờ/ngôn ngữ máy (DAYNAME, MONTHNAME được — tiếng Anh cố định).
- Lời giải mẫu chỉ là MỘT cách đúng: học sinh có cách khác đúng thì phải được chấm đúng ⇒ đề phải xác định kết quả duy nhất.

## Viết đề (`deBai`, markdown tối giản)
Web chỉ hiển thị: đoạn văn, `**đậm**`, `` `code` ``, khối ``` ```sql ... ``` ```, danh sách `- `, bảng markdown `| a | b |`, tiêu đề `### `.
Không dùng HTML, không dùng *nghiêng*, không dùng danh sách số "1." (viết thành đoạn).
Cấu trúc đề nên theo:
- 1–3 câu bối cảnh đời thực (thủ thư, cửa hàng, nhà trường...) và yêu cầu.
- `### Yêu cầu` nêu chính xác: lọc gì, tính gì, **các cột kết quả theo thứ tự** (có thể gợi ý bí danh AS nhưng tên cột không được chấm),
  sắp xếp thế nào (hoặc "thứ tự dòng không quan trọng"), làm tròn bao nhiêu chữ số (dùng ROUND(x, k) khi cần), NULL xử lý ra sao.
- Có thể có `### Gợi ý` ngắn chỉ ra khái niệm cần dùng ở bài dễ (doKho 1–2), không đưa lời giải.
- KHÔNG chép bảng dữ liệu vào đề (web tự hiện cấu trúc + dữ liệu CSDL công khai và bảng kết quả mong đợi của ví dụ).
- Bài thay đổi dữ liệu: nói rõ máy chấm kiểm tra bằng cách nào (vd. "máy chấm sẽ xem toàn bộ bảng TheLoai sau khi chạy lệnh của em").
- Máy chấm đã chọn sẵn CSDL: học sinh không cần `USE`/`CREATE DATABASE` (nếu có sẽ được bỏ qua).

## Yêu cầu chất lượng (người duyệt sẽ kiểm tra từng điểm)
1. Lời giải chạy được và đúng ý đề trên `csdl` và MỌI bản `csdl_anN` (chạy thử từng bản!). Kết quả ví dụ công khai không rỗng (trừ khi đề cố ý), và
   ở bản ẩn có ít nhất một bản có kết quả khác bản công khai.
2. Kết quả **xác định duy nhất** theo lời đề (không phụ thuộc thứ tự vật lý, không hoà ở ORDER BY ... LIMIT, không phụ thuộc cột nào được chọn khi GROUP BY không đầy đủ).
3. Bản ẩn phải **bắt được lời giải sai phổ biến**: với mỗi bài, nghĩ 2–3 cách làm sai mà học sinh hay mắc (quên DISTINCT, `= NULL` thay vì `IS NULL`,
   INNER thay vì LEFT JOIN, WHERE thay vì HAVING, đếm COUNT(*) thay vì COUNT(cot), sai biên `>` / `>=`, quên tiêu chí phụ khi sắp xếp, chép cứng kết quả ví dụ...)
   và chạy thử: ít nhất một bản CSDL (công khai hoặc ẩn) phải cho kết quả khác đáp án. Nếu không bắt được, sửa đề/chọn họ CSDL khác hoặc ghi vào `ghiChu`.
4. Đề đủ thông tin để làm mà không cần đoán; thuật ngữ đúng giáo trình; không dùng khái niệm của chương sau (xem danh sách chương).
5. Độ khó tăng dần trong chương; chương có cả bài 1–2 sao để khởi động và vài bài 4–5 sao để thử thách.

## Danh sách chương (để biết khái niệm nào đã học)
- sql-c01 Tạo bảng (DDL): CREATE TABLE, kiểu dữ liệu, PRIMARY KEY, FOREIGN KEY, NOT NULL, UNIQUE, DEFAULT, CHECK, ALTER TABLE, DROP TABLE — buổi 3.
- sql-c02 Thêm, sửa, xoá dữ liệu (DML): INSERT, UPDATE, DELETE, thứ tự cha–con, lỗi khoá ngoại — buổi 4.
- sql-c03 Truy vấn một bảng (SELECT): chọn/chiếu, AS, cột tính toán, WHERE, AND/OR/NOT, IS NULL, DISTINCT, ORDER BY, LIMIT — buổi 5.
- sql-c04 Nối bảng (JOIN): tích Đề-các, INNER JOIN nhiều bảng, bí danh bảng — buổi 6.
- sql-c05 LEFT JOIN và SELF JOIN — buổi 7.
- sql-c06 Truy vấn con và phép chia — buổi 8 (IN/NOT IN với truy vấn con, EXISTS/NOT EXISTS, so sánh với truy vấn con vô hướng, phép chia "mượn tất cả").
- sql-c07 GROUP BY và hàm gộp — buổi 9 (COUNT/SUM/AVG/MIN/MAX, GROUP BY, HAVING).
- sql-c08 Xử lý chuỗi và CASE/IF — buổi 10.
- sql-c09 Ngày giờ — buổi 11 (CURDATE, NOW, YEAR/MONTH/DAY, DATEDIFF, TIMESTAMPDIFF, DATE_ADD/DATE_SUB, DATE_FORMAT, DAYOFWEEK...).
- sql-c10 UNION, IN, LIKE, BETWEEN và bảng dẫn xuất — buổi 12.
- sql-c11 Thiết kế CSDL: bản số, tính tham gia, thực thể yếu, phân cấp/chuyên biệt hoá — buổi 13–14 (bài DDL tạo bảng đúng thiết kế, kiểm tra qua information_schema; và vài bài truy vấn trên thiết kế đó).
- sql-c12 Chuẩn hoá và phụ thuộc hàm — buổi 16–18 (phát hiện dị thường/vi phạm phụ thuộc hàm bằng GROUP BY ... HAVING COUNT(DISTINCT ...) > 1, tách bảng bằng CREATE TABLE ... AS SELECT / INSERT ... SELECT DISTINCT, kiểm tra khoá).
- sql-c13 Ôn tập tổng hợp — buổi 15 (bài trộn nhiều kỹ thuật, kiểu HackerRank Medium/Hard).
- sql-c14 Nâng cao (ngoài giáo trình, cho bạn tự học): WITH (CTE), CTE đệ quy, hàm cửa sổ ROW_NUMBER/RANK/DENSE_RANK/LAG/LEAD/SUM() OVER.
- sql-c15 Thám tử SQL: vụ mất sách quý (chuỗi bài theo `$SQL/csdl/thamtu-cot-truyen.md`, mỗi bước một bài, kết quả bước trước là manh mối bước sau).
