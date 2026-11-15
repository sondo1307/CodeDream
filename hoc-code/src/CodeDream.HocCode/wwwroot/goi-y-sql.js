// Gợi ý cho bài SQL trong Monaco: tên bảng, tên cột của CSDL trong đề (lấy từ /api/sql/csdl), từ khoá và hàm MySQL
// giải thích bằng tiếng Việt. Gõ "TenBang." thì gợi ý các cột của bảng đó.

// [tên, cú pháp, giải thích, nội dung chèn (snippet Monaco)]
const HAM = [
  ["COUNT", "COUNT(*) / COUNT(cot) / COUNT(DISTINCT cot)", "Đếm số dòng. COUNT(cot) bỏ qua NULL; COUNT(DISTINCT cot) đếm giá trị khác nhau.", "COUNT($0)"],
  ["SUM", "SUM(cot)", "Tổng các giá trị (bỏ qua NULL).", "SUM($0)"],
  ["AVG", "AVG(cot)", "Trung bình cộng (bỏ qua NULL).", "AVG($0)"],
  ["MIN", "MIN(cot)", "Giá trị nhỏ nhất.", "MIN($0)"],
  ["MAX", "MAX(cot)", "Giá trị lớn nhất.", "MAX($0)"],
  ["ROUND", "ROUND(x, so_chu_so)", "Làm tròn x đến số chữ số thập phân cho trước. ROUND(2.567, 2) = 2.57.", "ROUND($0)"],
  ["FLOOR", "FLOOR(x)", "Làm tròn xuống.", "FLOOR($0)"],
  ["CEIL", "CEIL(x)", "Làm tròn lên.", "CEIL($0)"],
  ["ABS", "ABS(x)", "Giá trị tuyệt đối.", "ABS($0)"],
  ["MOD", "MOD(a, b)", "Phần dư của a chia b (giống a % b).", "MOD($0)"],
  ["CONCAT", "CONCAT(s1, s2, ...)", "Nối chuỗi. Có một giá trị NULL thì kết quả là NULL.", "CONCAT($0)"],
  ["CONCAT_WS", "CONCAT_WS(ngan_cach, s1, s2, ...)", "Nối chuỗi, chèn ngan_cach ở giữa; bỏ qua NULL.", "CONCAT_WS($0)"],
  ["UPPER", "UPPER(s)", "Đổi sang chữ HOA.", "UPPER($0)"],
  ["LOWER", "LOWER(s)", "Đổi sang chữ thường.", "LOWER($0)"],
  ["LENGTH", "LENGTH(s)", "Độ dài chuỗi tính theo byte (chữ có dấu chiếm nhiều byte). Đếm ký tự dùng CHAR_LENGTH.", "LENGTH($0)"],
  ["CHAR_LENGTH", "CHAR_LENGTH(s)", "Số ký tự của chuỗi.", "CHAR_LENGTH($0)"],
  ["SUBSTRING", "SUBSTRING(s, vi_tri, do_dai)", "Cắt chuỗi con từ vi_tri (bắt đầu từ 1), dài do_dai ký tự.", "SUBSTRING($0)"],
  ["LEFT", "LEFT(s, n)", "n ký tự đầu của chuỗi.", "LEFT($0)"],
  ["RIGHT", "RIGHT(s, n)", "n ký tự cuối của chuỗi.", "RIGHT($0)"],
  ["TRIM", "TRIM(s)", "Bỏ khoảng trắng ở hai đầu.", "TRIM($0)"],
  ["REPLACE", "REPLACE(s, tim, thay)", "Thay mọi chỗ tim trong s bằng thay.", "REPLACE($0)"],
  ["LOCATE", "LOCATE(tim, s)", "Vị trí đầu tiên của tim trong s (0 nếu không có).", "LOCATE($0)"],
  ["SUBSTRING_INDEX", "SUBSTRING_INDEX(s, ngan, n)", "Phần của s trước lần xuất hiện thứ n của ngan (n âm: đếm từ cuối).", "SUBSTRING_INDEX($0)"],
  ["LPAD", "LPAD(s, do_dai, ky_tu)", "Thêm ky_tu vào bên trái cho đủ do_dai.", "LPAD($0)"],
  ["REVERSE", "REVERSE(s)", "Đảo ngược chuỗi.", "REVERSE($0)"],
  ["IF", "IF(dieu_kien, gia_tri_dung, gia_tri_sai)", "Chọn một trong hai giá trị theo điều kiện.", "IF($0)"],
  ["IFNULL", "IFNULL(x, thay_the)", "Nếu x là NULL thì dùng thay_the.", "IFNULL($0)"],
  ["COALESCE", "COALESCE(a, b, ...)", "Giá trị đầu tiên khác NULL.", "COALESCE($0)"],
  ["NULLIF", "NULLIF(a, b)", "NULL nếu a = b, ngược lại là a (hay dùng để tránh chia cho 0).", "NULLIF($0)"],
  ["CASE", "CASE WHEN ... THEN ... ELSE ... END", "Rẽ nhánh nhiều trường hợp.", "CASE\n\tWHEN ${1:dieu_kien} THEN ${2:gia_tri}\n\tELSE ${3:gia_tri_khac}\nEND"],
  ["CURDATE", "CURDATE()", "Ngày hôm nay. Máy chấm cố định hôm nay là 2025-11-20.", "CURDATE()"],
  ["NOW", "NOW()", "Ngày giờ hiện tại. Máy chấm cố định là 2025-11-20 09:00:00.", "NOW()"],
  ["YEAR", "YEAR(ngay)", "Lấy năm.", "YEAR($0)"],
  ["MONTH", "MONTH(ngay)", "Lấy tháng (1–12).", "MONTH($0)"],
  ["DAY", "DAY(ngay)", "Lấy ngày trong tháng.", "DAY($0)"],
  ["DAYOFWEEK", "DAYOFWEEK(ngay)", "Thứ trong tuần: 1 = Chủ nhật, 2 = Thứ hai, ..., 7 = Thứ bảy.", "DAYOFWEEK($0)"],
  ["DAYNAME", "DAYNAME(ngay)", "Tên thứ bằng tiếng Anh (Monday...).", "DAYNAME($0)"],
  ["DATEDIFF", "DATEDIFF(ngay1, ngay2)", "Số ngày từ ngay2 đến ngay1 (ngay1 − ngay2).", "DATEDIFF($0)"],
  ["TIMESTAMPDIFF", "TIMESTAMPDIFF(DON_VI, tu, den)", "Khoảng cách theo đơn vị YEAR, MONTH, DAY, HOUR, MINUTE... Tính tuổi: TIMESTAMPDIFF(YEAR, NgaySinh, CURDATE()).", "TIMESTAMPDIFF(${1:YEAR}, $2)"],
  ["DATE_ADD", "DATE_ADD(ngay, INTERVAL n DON_VI)", "Cộng thêm thời gian. DATE_ADD('2025-09-01', INTERVAL 14 DAY).", "DATE_ADD($1, INTERVAL ${2:1} ${3:DAY})"],
  ["DATE_SUB", "DATE_SUB(ngay, INTERVAL n DON_VI)", "Trừ bớt thời gian.", "DATE_SUB($1, INTERVAL ${2:1} ${3:DAY})"],
  ["DATE_FORMAT", "DATE_FORMAT(ngay, '%d/%m/%Y')", "Định dạng ngày: %d ngày, %m tháng, %Y năm 4 chữ số, %H giờ, %i phút.", "DATE_FORMAT($1, '${2:%d/%m/%Y}')"],
  ["DATE", "DATE(x)", "Lấy phần ngày của một giá trị ngày giờ.", "DATE($0)"],
  ["CAST", "CAST(x AS kieu)", "Đổi kiểu: CAST(x AS SIGNED), CAST(x AS DECIMAL(10,2)), CAST(x AS CHAR).", "CAST($1 AS ${2:SIGNED})"],
  ["GROUP_CONCAT", "GROUP_CONCAT(cot ORDER BY ... SEPARATOR ', ')", "Nối các giá trị trong một nhóm thành một chuỗi.", "GROUP_CONCAT($0)"],
  ["ROW_NUMBER", "ROW_NUMBER() OVER (ORDER BY ...)", "Đánh số thứ tự 1, 2, 3... (hàm cửa sổ).", "ROW_NUMBER() OVER (${1:ORDER BY })"],
  ["RANK", "RANK() OVER (ORDER BY ...)", "Xếp hạng, bằng nhau cùng hạng và nhảy hạng (1, 1, 3).", "RANK() OVER (${1:ORDER BY })"],
  ["DENSE_RANK", "DENSE_RANK() OVER (ORDER BY ...)", "Xếp hạng không nhảy (1, 1, 2).", "DENSE_RANK() OVER (${1:ORDER BY })"],
];

const MAU = [
  ["SELECT ... FROM", "SELECT cot FROM bang", "Khung câu truy vấn cơ bản.", "SELECT ${1:*}\nFROM ${2:bang}\nWHERE ${3:dieu_kien};"],
  ["GROUP BY ... HAVING", "GROUP BY cot HAVING dieu_kien", "Gom nhóm, lọc nhóm bằng HAVING.", "GROUP BY ${1:cot}\nHAVING ${2:COUNT(*) > 1}"],
  ["INSERT INTO", "INSERT INTO bang (cot, ...) VALUES (...)", "Thêm dòng mới.", "INSERT INTO ${1:bang} (${2:cot}) VALUES (${3:gia_tri});"],
  ["UPDATE ... SET", "UPDATE bang SET cot = gia_tri WHERE ...", "Sửa dữ liệu. Nhớ WHERE, không thì sửa cả bảng!", "UPDATE ${1:bang}\nSET ${2:cot} = ${3:gia_tri}\nWHERE ${4:dieu_kien};"],
  ["DELETE FROM", "DELETE FROM bang WHERE ...", "Xoá dòng. Nhớ WHERE, không thì xoá cả bảng!", "DELETE FROM ${1:bang}\nWHERE ${2:dieu_kien};"],
  ["CREATE TABLE", "CREATE TABLE bang (...)", "Tạo bảng mới.", "CREATE TABLE ${1:bang} (\n\t${2:cot} ${3:INT} PRIMARY KEY\n);"],
];

const TU_KHOA = `SELECT FROM WHERE AND OR NOT IN IS NULL LIKE BETWEEN AS DISTINCT ORDER BY ASC DESC LIMIT OFFSET GROUP HAVING
  JOIN INNER LEFT RIGHT CROSS ON USING UNION ALL EXISTS ANY INSERT INTO VALUES UPDATE SET DELETE CREATE TABLE ALTER ADD
  DROP COLUMN MODIFY RENAME PRIMARY KEY FOREIGN REFERENCES CONSTRAINT UNIQUE DEFAULT CHECK AUTO_INCREMENT CASCADE
  INT VARCHAR CHAR TEXT DATE DATETIME DECIMAL FLOAT DOUBLE BOOLEAN WITH RECURSIVE OVER PARTITION WHEN THEN ELSE END TRUE FALSE`;

let cauTruc = [];   // [{ ten, cot: [{ ten, kieu, khoaChinh, thamChieu }] }]
let daDangKy = false;

/** Cập nhật bảng/cột của CSDL đang làm (gọi sau khi tải /api/sql/csdl). */
export function datCauTrucSql(bang) { cauTruc = bang ?? []; }

export function dangKyGoiYSql(monaco) {
  if (daDangKy) return;
  daDangKy = true;
  const K = monaco.languages.CompletionItemKind;
  const SNIP = monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet;
  monaco.languages.registerCompletionItemProvider("sql", {
    triggerCharacters: ["."],
    provideCompletionItems(model, vt) {
      const tu = model.getWordUntilPosition(vt);
      const vung = { startLineNumber: vt.lineNumber, endLineNumber: vt.lineNumber, startColumn: tu.startColumn, endColumn: tu.endColumn };
      const truoc = model.getLineContent(vt.lineNumber).slice(0, tu.startColumn - 1);
      const moTaCot = (b, c) => `${c.kieu}${c.khoaChinh ? " · khoá chính" : ""}${c.thamChieu ? " · khoá ngoại → " + c.thamChieu : ""} (bảng ${b.ten})`;
      // Sau "TenBang." hoặc "bidanh.": gợi ý cột. Bí danh (FROM Sach s) thì tìm bảng đứng ngay trước bí danh.
      const cham = /(\w+)\s*\.\s*$/.exec(truoc);
      if (cham) {
        const ten = cham[1].toLowerCase();
        let b = cauTruc.find(x => x.ten.toLowerCase() === ten);
        if (!b) {
          const m = new RegExp(`(\\w+)\\s+(?:AS\\s+)?${cham[1]}\\b`, "i").exec(model.getValue());
          b = m && cauTruc.find(x => x.ten.toLowerCase() === m[1].toLowerCase());
        }
        return { suggestions: (b ? b.cot : cauTruc.flatMap(x => x.cot)).map(c => ({
          label: { label: c.ten, description: c.kieu }, kind: K.Field, detail: b ? moTaCot(b, c) : c.kieu, insertText: c.ten, range: vung,
        })) };
      }
      const ds = [];
      for (const b of cauTruc) {
        ds.push({ label: { label: b.ten, description: "bảng" }, kind: K.Class, detail: `Bảng ${b.ten} (${b.cot.map(c => c.ten).join(", ")})`,
          insertText: b.ten, range: vung, sortText: "0" + b.ten });
        for (const c of b.cot)
          ds.push({ label: { label: c.ten, description: b.ten }, kind: K.Field, detail: moTaCot(b, c), insertText: c.ten, range: vung, sortText: "1" + c.ten });
      }
      for (const [ten, cuPhap, giaiThich, chen] of HAM)
        ds.push({ label: { label: ten, description: cuPhap }, kind: K.Function, detail: cuPhap,
          documentation: { value: giaiThich + "\n\n```sql\n" + cuPhap + "\n```" }, insertText: chen, insertTextRules: SNIP, range: vung, sortText: "2" + ten });
      for (const [ten, cuPhap, giaiThich, chen] of MAU)
        ds.push({ label: { label: ten, description: cuPhap }, kind: K.Snippet, detail: cuPhap, documentation: giaiThich,
          insertText: chen, insertTextRules: SNIP, range: vung, sortText: "4" + ten });
      for (const t of new Set(TU_KHOA.split(/\s+/).filter(Boolean)))
        ds.push({ label: t, kind: K.Keyword, insertText: t, range: vung, sortText: "3" + t });
      return { suggestions: ds };
    },
  });
}
