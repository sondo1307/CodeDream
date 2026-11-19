using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace CodeDream.Api.Infrastructure;

/// <summary>
/// Đọc file bảng tính import (.xlsx hoặc .csv) thành các dòng: khoá là tiêu đề cột đã chuẩn hoá (<see cref="KhoaCot"/>).
/// Không dùng thư viện ngoài: .xlsx là zip XML, chỉ đọc sheet đầu tiên.
/// </summary>
public static class DocBang
{
    public sealed record DongDoc(int SoDong, Dictionary<string, string> O);

    /// <summary>"Ngày sinh (dd/mm/yyyy)" → "ngay sinh"; "Họ tên *" → "ho ten".</summary>
    public static string KhoaCot(string tieuDe)
    {
        var s = tieuDe.Split('(')[0].Replace("*", " ");
        return string.Join(' ', BoDau(s).Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public static string BoDau(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant().Trim();
    }

    public static List<DongDoc> Doc(Stream noiDung, string tenFile)
    {
        var duoi = Path.GetExtension(tenFile).ToLowerInvariant();
        // Ô số (vd SĐT gõ thành số) hiện lại như chữ; Ngay() vẫn nhận ra ô số qua tiền tố.
        var bang = duoi switch
        {
            ".xlsx" => DocXlsx(noiDung),
            ".csv" => DocCsv(noiDung),
            _ => throw ApiException.BadRequest("Chỉ nhận file .xlsx (Excel) hoặc .csv"),
        };
        if (bang.Count == 0) throw ApiException.BadRequest("File trống");
        var tieuDe = bang[0].Select(t => KhoaCot(Chu(t))).ToList();
        var ds = new List<DongDoc>();
        for (var i = 1; i < bang.Count; i++)
        {
            var o = new Dictionary<string, string>();
            for (var j = 0; j < tieuDe.Count; j++)
            {
                if (tieuDe[j] == "") continue;
                o[tieuDe[j]] = j < bang[i].Count ? bang[i][j].Trim() : "";
            }
            if (o.Values.All(v => v == "")) continue; // dòng trống
            ds.Add(new DongDoc(i + 1, o));
        }
        return ds;
    }

    // ───────── .xlsx ─────────
    // So khớp theo tên phần tử (LocalName) để đọc cả file "Strict Open XML" lẫn Transitional.

    private static IEnumerable<XElement> Con(XElement e, string ten) => e.Elements().Where(x => x.Name.LocalName == ten);
    private static IEnumerable<XElement> Chau(XElement e, string ten) => e.Descendants().Where(x => x.Name.LocalName == ten);
    private static string? ThuocTinh(XElement e, string ten) => e.Attributes().FirstOrDefault(a => a.Name.LocalName == ten)?.Value;

    /// <summary>Chữ của một ô chuỗi: các &lt;t&gt; trực tiếp và trong &lt;r&gt;, bỏ phiên âm &lt;rPh&gt;.</summary>
    private static string ChuO(XElement si) =>
        string.Concat(Con(si, "t").Concat(Con(si, "r").SelectMany(r => Con(r, "t"))).Select(t => t.Value));

    /// <summary>Đánh dấu ô số (ngày dạng số Excel chỉ nhận ở ô số), kèm độ lệch hệ ngày 1904.</summary>
    private const string TienToSo = "\u0001so:";

    private static List<List<string>> DocXlsx(Stream noiDung)
    {
        ZipArchive zip;
        try { zip = new ZipArchive(noiDung, ZipArchiveMode.Read); }
        catch (InvalidDataException) { throw ApiException.BadRequest("File .xlsx bị lỗi hoặc không phải file Excel"); }
        using (zip)
        {
            XElement Mo(string duong) =>
                zip.GetEntry(duong) is { } e ? XDocument.Load(e.Open()).Root! : throw ApiException.BadRequest("File Excel thiếu " + duong);

            var chuoi = new List<string>();
            if (zip.GetEntry("xl/sharedStrings.xml") is { } ss)
                foreach (var si in Con(XDocument.Load(ss.Open()).Root!, "si")) chuoi.Add(ChuO(si));

            var wb = Mo("xl/workbook.xml");
            // Hệ ngày 1904 (file từ Excel Mac cũ): số ngày lệch 1462 so với hệ 1900.
            var he1904 = Chau(wb, "workbookPr").Select(x => ThuocTinh(x, "date1904")).FirstOrDefault() is "1" or "true";
            var sheet = Chau(wb, "sheet").FirstOrDefault() ?? throw ApiException.BadRequest("File Excel không có sheet nào");
            var rid = ThuocTinh(sheet, "id");
            var target = Chau(Mo("xl/_rels/workbook.xml.rels"), "Relationship")
                .FirstOrDefault(r => ThuocTinh(r, "Id") == rid) is { } rel ? ThuocTinh(rel, "Target") ?? "worksheets/sheet1.xml" : "worksheets/sheet1.xml";
            var duongSheet = target.StartsWith('/') ? target.TrimStart('/') : "xl/" + target;

            // Đặt dòng theo số dòng thật (thuộc tính r), vì dòng trống có thể bị bỏ khỏi file.
            var rows = new List<List<string>>();
            foreach (var row in Chau(Mo(duongSheet), "row"))
            {
                if (int.TryParse(ThuocTinh(row, "r"), out var so) && so >= 1)
                    while (rows.Count < so - 1) rows.Add([]);
                var dong = new List<string>();
                foreach (var c in Con(row, "c"))
                {
                    var cot = ChiSoCot(ThuocTinh(c, "r")) ?? dong.Count;
                    while (dong.Count < cot) dong.Add("");
                    var kieu = ThuocTinh(c, "t");
                    var v = Con(c, "v").FirstOrDefault()?.Value ?? "";
                    var gt = kieu switch
                    {
                        "s" when int.TryParse(v, out var i) && i < chuoi.Count => chuoi[i],
                        "inlineStr" => Con(c, "is").FirstOrDefault() is { } isEl ? ChuO(isEl) : "",
                        "b" => v == "1" ? "Có" : "Không",
                        "str" or "e" => v,
                        _ when v != "" => TienToSo + (he1904 ? "1904:" : "") + v,
                        _ => v,
                    };
                    if (dong.Count == cot) dong.Add(gt); else dong[cot] = gt;
                }
                rows.Add(dong);
            }
            return rows;
        }
    }

    /// <summary>"C12" → 2.</summary>
    private static int? ChiSoCot(string? r)
    {
        if (string.IsNullOrEmpty(r)) return null;
        var n = 0;
        foreach (var ch in r)
        {
            if (ch is < 'A' or > 'Z') break;
            n = n * 26 + (ch - 'A' + 1);
        }
        return n == 0 ? null : n - 1;
    }

    /// <summary>Giá trị ô để hiện/so khớp: bỏ dấu ô số.</summary>
    public static string Chu(string o)
    {
        if (!o.StartsWith(TienToSo)) return o;
        var x = o[TienToSo.Length..];
        return x.StartsWith("1904:") ? x[5..] : x;
    }

    // ───────── .csv ─────────

    private static List<List<string>> DocCsv(Stream noiDung)
    {
        using var ms = new MemoryStream();
        noiDung.CopyTo(ms);
        var bytes = ms.ToArray();
        string text;
        try
        {
            text = new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
            if (text.Length > 0 && text[0] == '\uFEFF') text = text[1..];
        }
        catch (DecoderFallbackException)
        {
            // Không phải UTF-8: CSV lưu kiểu "CSV (Comma delimited)" của Excel Windows tiếng Việt.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            text = Encoding.GetEncoding(1258).GetString(bytes);
        }
        var dauDong = text.Split('\n', 2)[0];
        var phan = dauDong.Count(c => c == ';') > dauDong.Count(c => c == ',') ? ';' : ',';
        var rows = new List<List<string>>();
        var dong = new List<string>();
        var o = new StringBuilder();
        var trongNgoac = false;
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (trongNgoac)
            {
                if (ch == '"' && i + 1 < text.Length && text[i + 1] == '"') { o.Append('"'); i++; }
                else if (ch == '"') trongNgoac = false;
                else o.Append(ch);
            }
            else if (ch == '"') trongNgoac = true;
            else if (ch == phan) { dong.Add(o.ToString()); o.Clear(); }
            else if (ch == '\n') { dong.Add(o.ToString().TrimEnd('\r')); o.Clear(); rows.Add(dong); dong = []; }
            else o.Append(ch);
        }
        if (o.Length > 0 || dong.Count > 0) { dong.Add(o.ToString().TrimEnd('\r')); rows.Add(dong); }
        return rows;
    }

    // ───────── Chuyển giá trị ô ─────────

    /// <summary>Ngày từ "dd/mm/yyyy" / "yyyy-mm-dd", hoặc ô số ngày của Excel (chỉ ô số thật); rỗng = null; sai = false.</summary>
    public static bool Ngay(string o, out DateTimeOffset? kq)
    {
        kq = null;
        if (o == "") return true;
        DateTime d;
        if (o.StartsWith(TienToSo))
        {
            var x = o[TienToSo.Length..];
            var lech = x.StartsWith("1904:") ? 1462 : 0;
            if (lech > 0) x = x[5..];
            // Số ngày Excel hợp lý: từ 1910 trở đi (số nhỏ như 2014 là năm gõ nhầm, không phải ngày).
            if (!double.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out var so) || so < 3653 || so > 80000) return false;
            d = DateTime.FromOADate(so + lech);
        }
        else
        {
            string[] dang = ["d/M/yyyy", "dd/MM/yyyy", "d-M-yyyy", "d.M.yyyy", "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss"];
            if (!DateTime.TryParseExact(o, dang, CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return false;
        }
        if (d.Year is < 1900 or > 2100) return false;
        kq = Vn.Date(d.Year, d.Month, d.Day);
        return true;
    }

    /// <summary>Chuẩn hoá SĐT: bỏ khoảng trắng/dấu chấm/gạch; Excel làm mất số 0 đầu (9 chữ số) thì thêm lại.</summary>
    public static string Sdt(string s)
    {
        var x = new string(Chu(s).Where(ch => char.IsDigit(ch) || ch == '+').ToArray());
        if (x.StartsWith("+84")) x = "0" + x[3..];
        else if (x.StartsWith("0084")) x = "0" + x[4..];
        else if (x.StartsWith("84") && x.Length == 11) x = "0" + x[2..];
        if (x.Length == 9 && x[0] is '3' or '5' or '7' or '8' or '9') x = "0" + x;
        return x;
    }
}
