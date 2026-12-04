using System.Globalization;
using CodeDream.Shared.Models;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace CodeDream.Api.Services;

/// <summary>
/// Dựng file PDF của phiếu đánh giá (cuối khoá / học thử) phía máy chủ, cùng bố cục với bản "Xuất PDF" trên trình duyệt
/// (bản đó mở hộp in nên không có file để lưu). Dùng PDFsharp/MigraDoc (MIT) với font hệ thống có đủ tiếng Việt.
/// </summary>
public static class PhieuDanhGiaPdf
{
    private const string Font = "PhieuSans";
    private static readonly Color Tim = Color.FromRgb(0x5b, 0x3a, 0x9b);
    private static readonly Color TimNhat = Color.FromRgb(0xef, 0xe9, 0xf8);
    private static readonly Color TimDam = Color.FromRgb(0x4a, 0x2f, 0x80);
    private static readonly Color Vien = Color.FromRgb(0xcf, 0xcf, 0xd6);
    private static readonly Color NenNhan = Color.FromRgb(0xfa, 0xfa, 0xfc);
    private static readonly Lazy<bool> DaCaiFont = new(() =>
    {
        GlobalFontSettings.FontResolver ??= new FontHeThong();
        return true;
    });

    /// <param name="giaTri">Giá trị in của một ô (đã đổi id cơ sở → tên, ngày → dd/MM/yyyy).</param>
    public static byte[] Tao(string thuongHieu, string tenLop, string loai, Func<OPhieu, string> giaTri, DateTimeOffset ngay)
    {
        _ = DaCaiFont.Value;
        var doc = new Document();
        doc.Info.Title = LoaiPhieuDanhGia.Ten(loai);
        var st = doc.Styles[StyleNames.Normal]!;
        st.Font.Name = Font;
        st.Font.Size = 10.5;
        st.Font.Color = Color.FromRgb(0x1b, 0x1b, 0x1f);

        var sec = doc.AddSection();
        sec.PageSetup.PageFormat = PageFormat.A4;
        sec.PageSetup.TopMargin = Unit.FromMillimeter(14);
        sec.PageSetup.BottomMargin = Unit.FromMillimeter(16);
        sec.PageSetup.LeftMargin = Unit.FromMillimeter(14);
        sec.PageSetup.RightMargin = Unit.FromMillimeter(14);
        var rong = 210 - 28.0;   // mm

        // Đầu trang: thương hiệu bên trái, lớp + ngày bên phải, gạch tím bên dưới.
        var dau = sec.AddTable();
        dau.AddColumn(Unit.FromMillimeter(rong / 2));
        dau.AddColumn(Unit.FromMillimeter(rong / 2));
        var d = dau.AddRow();
        d.Borders.Bottom.Width = 1.5;
        d.Borders.Bottom.Color = Tim;
        d.BottomPadding = Unit.FromMillimeter(1.5);
        var th = d.Cells[0].AddParagraph();
        th.AddFormattedText(thuongHieu, TextFormat.Bold).Font.Color = Tim;
        th.Format.Font.Size = 13;
        var ng = d.Cells[1].AddParagraph($"Lớp: {tenLop} · Ngày {ngay.ToOffset(TimeSpan.FromHours(7)).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        ng.Format.Alignment = ParagraphAlignment.Right;
        ng.Format.Font.Size = 9.5;
        ng.Format.Font.Color = Color.FromRgb(0x55, 0x55, 0x55);
        d.Cells[1].VerticalAlignment = VerticalAlignment.Bottom;

        var h1 = sec.AddParagraph(LoaiPhieuDanhGia.Ten(loai).ToUpperInvariant());
        h1.Format.Alignment = ParagraphAlignment.Center;
        h1.Format.Font.Size = 17;
        h1.Format.Font.Bold = true;
        h1.Format.SpaceBefore = Unit.FromMillimeter(3);
        h1.Format.SpaceAfter = Unit.FromMillimeter(4);

        foreach (var nhom in MauPhieuDanhGia.Theo(loai))
        {
            var h2 = sec.AddParagraph(nhom.Ten);
            h2.Format.Font.Bold = true;
            h2.Format.Font.Color = TimDam;
            h2.Format.Shading.Color = TimNhat;
            h2.Format.SpaceBefore = Unit.FromMillimeter(4);
            h2.Format.SpaceAfter = Unit.FromMillimeter(2);
            h2.Format.LeftIndent = Unit.FromMillimeter(1);
            h2.Format.KeepWithNext = true;

            if (nhom.O.All(o => o.Kieu == "muc"))
            {
                var muc = MauPhieuDanhGia.MucRenLuyen;
                var t = Bang(sec, [rong * 0.4, .. muc.Select(_ => rong * 0.6 / muc.Length)]);
                var r = t.AddRow();
                O(r.Cells[0], "Tiêu chí", true);
                for (var i = 0; i < muc.Length; i++) O(r.Cells[i + 1], muc[i], true, ParagraphAlignment.Center);
                foreach (var o in nhom.O)
                {
                    r = t.AddRow();
                    O(r.Cells[0], o.Nhan, true);
                    var v = giaTri(o);
                    for (var i = 0; i < muc.Length; i++)
                    {
                        var p = O(r.Cells[i + 1], v == muc[i] ? "X" : "", false, ParagraphAlignment.Center);
                        p.Format.Font.Bold = true;
                        p.Format.Font.Color = Tim;
                    }
                }
            }
            else if (nhom.O.Any(o => o.Kieu is "textarea" or "combo"))
            {
                var t = Bang(sec, [rong * 0.34, rong * 0.66]);
                foreach (var o in nhom.O)
                {
                    var r = t.AddRow();
                    O(r.Cells[0], o.Nhan, true);
                    O(r.Cells[1], giaTri(o), false);
                }
            }
            else
            {
                // Ô ngắn: hai cặp nhãn / giá trị mỗi dòng.
                var t = Bang(sec, [rong * 0.22, rong * 0.28, rong * 0.22, rong * 0.28]);
                for (var i = 0; i < nhom.O.Length; i += 2)
                {
                    var r = t.AddRow();
                    var j = 0;
                    foreach (var o in nhom.O.Skip(i).Take(2))
                    {
                        O(r.Cells[j++], o.Nhan, true);
                        O(r.Cells[j++], giaTri(o), false);
                    }
                    if (j == 2) r.Cells[2].Shading.Color = NenNhan;
                }
            }
        }

        // Chữ ký.
        var gv = $"{GiaTriTheoMa(loai, "danh_xung", giaTri)} {GiaTriTheoMa(loai, "giao_vien", giaTri)}".Trim();
        var ky = sec.AddTable();
        ky.AddColumn(Unit.FromMillimeter(rong / 2));
        ky.AddColumn(Unit.FromMillimeter(rong / 2));
        var kr = ky.AddRow();
        kr.TopPadding = Unit.FromMillimeter(8);
        kr.KeepWith = 0;
        foreach (var (cell, nhan, ten) in new[] { (kr.Cells[0], "Phụ huynh", GiaTriTheoMa(loai, "phu_huynh", giaTri)), (kr.Cells[1], "Giáo viên", gv) })
        {
            var p = cell.AddParagraph();
            p.AddFormattedText(nhan, TextFormat.Bold);
            p.Format.Alignment = ParagraphAlignment.Center;
            var ten2 = cell.AddParagraph(ten);
            ten2.Format.Alignment = ParagraphAlignment.Center;
            ten2.Format.SpaceBefore = Unit.FromMillimeter(18);
        }

        var renderer = new PdfDocumentRenderer { Document = doc };
        renderer.RenderDocument();
        using var ms = new MemoryStream();
        renderer.PdfDocument.Save(ms, false);
        return ms.ToArray();
    }

    private static string GiaTriTheoMa(string loai, string ma, Func<OPhieu, string> giaTri) =>
        MauPhieuDanhGia.TatCaO(loai).FirstOrDefault(o => o.Ma == ma) is { } o ? giaTri(o) : "";

    private static Table Bang(Section sec, double[] cotMm)
    {
        var t = sec.AddTable();
        t.Borders.Width = 0.5;
        t.Borders.Color = Vien;
        t.LeftPadding = t.RightPadding = Unit.FromMillimeter(1.8);
        t.TopPadding = t.BottomPadding = Unit.FromMillimeter(1.2);
        foreach (var c in cotMm) t.AddColumn(Unit.FromMillimeter(c));
        return t;
    }

    /// <summary>Ghi chữ vào ô (giữ xuống dòng); ô nhãn tô nền và in đậm.</summary>
    private static Paragraph O(Cell cell, string text, bool nhan, ParagraphAlignment canh = ParagraphAlignment.Left)
    {
        if (nhan) cell.Shading.Color = NenNhan;
        var p = cell.AddParagraph();
        p.Format.Alignment = canh;
        if (nhan) p.Format.Font.Bold = true;
        var dong = (text ?? "").Replace("\r\n", "\n").Split('\n');
        for (var i = 0; i < dong.Length; i++)
        {
            if (i > 0) p.AddLineBreak();
            if (dong[i] != "") p.AddText(dong[i]);
        }
        return p;
    }

    /// <summary>
    /// Font cho PDF: Arial (Windows) hoặc DejaVu Sans / Liberation Sans (Linux) — đều có đủ dấu tiếng Việt.
    /// Đặt PHIEU_FONT_DIR để chỉ thư mục chứa các file .ttf khác (thường, đậm, nghiêng, đậm nghiêng theo tên bên dưới).
    /// </summary>
    private sealed class FontHeThong : IFontResolver
    {
        private static readonly (string Thuong, string Dam, string Nghieng, string DamNghieng)[] Bo =
        [
            ("arial.ttf", "arialbd.ttf", "ariali.ttf", "arialbi.ttf"),
            ("DejaVuSans.ttf", "DejaVuSans-Bold.ttf", "DejaVuSans-Oblique.ttf", "DejaVuSans-BoldOblique.ttf"),
            ("LiberationSans-Regular.ttf", "LiberationSans-Bold.ttf", "LiberationSans-Italic.ttf", "LiberationSans-BoldItalic.ttf"),
        ];

        private static readonly Lazy<Dictionary<string, string>> Tep = new(TimFont);

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            var ma = (isBold, isItalic) switch { (true, true) => "bi", (true, false) => "b", (false, true) => "i", _ => "r" };
            if (Tep.Value.ContainsKey(ma)) return new FontResolverInfo(ma);
            // Thiếu bản đậm / nghiêng: dùng bản thường và để PDFsharp giả lập.
            return Tep.Value.ContainsKey("r") ? new FontResolverInfo("r", isBold, isItalic) : null;
        }

        public byte[]? GetFont(string faceName) =>
            Tep.Value.TryGetValue(faceName, out var duong) ? File.ReadAllBytes(duong)
                : throw new InvalidOperationException("Máy chủ không có font Arial / DejaVu Sans để tạo PDF (đặt PHIEU_FONT_DIR)");

        private static Dictionary<string, string> TimFont()
        {
            var thuMuc = new List<string>();
            if (Environment.GetEnvironmentVariable("PHIEU_FONT_DIR") is { Length: > 0 } rieng) thuMuc.Add(rieng);
            thuMuc.Add(Environment.GetFolderPath(Environment.SpecialFolder.Fonts));
            thuMuc.AddRange(["/usr/share/fonts/truetype/dejavu", "/usr/share/fonts/dejavu", "/usr/share/fonts/truetype/liberation",
                "/usr/share/fonts/liberation", "/usr/share/fonts/TTF"]);
            foreach (var bo in Bo)
            foreach (var tm in thuMuc.Where(t => t != "" && Directory.Exists(t)))
            {
                var r = Path.Combine(tm, bo.Thuong);
                if (!File.Exists(r)) continue;
                var kq = new Dictionary<string, string> { ["r"] = r };
                foreach (var (ma, ten) in new[] { ("b", bo.Dam), ("i", bo.Nghieng), ("bi", bo.DamNghieng) })
                    if (File.Exists(Path.Combine(tm, ten))) kq[ma] = Path.Combine(tm, ten);
                return kq;
            }
            return [];
        }
    }
}
