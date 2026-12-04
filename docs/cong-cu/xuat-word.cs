// Xuất bộ tài liệu Markdown sang Word (.docx). Không sửa file .md nào.
// Chạy từ gốc repo:
//   dotnet run docs/cong-cu/xuat-word.cs              → ghi tai-lieu-word/<cùng đường dẫn>.docx
//   dotnet run docs/cong-cu/xuat-word.cs -- --so-do   → mở http://localhost:5089 để vẽ sơ đồ Mermaid thành ảnh PNG
//                                                      (mở trang đó trong trình duyệt; ảnh lưu ở tai-lieu-word/_so-do/,
//                                                      lần xuất sau dùng ảnh thay cho mã sơ đồ)
//
// Nguồn: mọi .md trong docs/, hoc-online/docs/, qldt/docs/. Liên kết giữa các tài liệu đổi sang .docx (cùng cấu trúc
// thư mục nên vẫn mở được), liên kết #mục trong cùng tài liệu thành liên kết nội bộ, liên kết tới file code thành chữ.
#:package Markdig@0.41.3
#:package DocumentFormat.OpenXml@3.3.0
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using DocumentFormat.OpenXml.Wordprocessing;
using Markdig;
using Markdig.Extensions.TaskLists;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using A = DocumentFormat.OpenXml.Drawing;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using MdBang = Markdig.Extensions.Tables.Table;
using MdDong = Markdig.Extensions.Tables.TableRow;
using MdO = Markdig.Extensions.Tables.TableCell;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;

Console.OutputEncoding = Encoding.UTF8;
var goc = Directory.GetCurrentDirectory();
while (!File.Exists(Path.Combine(goc, "CodeDream.slnx")))
    goc = Directory.GetParent(goc)?.FullName ?? throw new Exception("Chạy lệnh này trong repo CodeDream.");
var ra = Path.Combine(goc, "tai-lieu-word");
var thuMucSoDo = Path.Combine(ra, "_so-do");
var nguon = new[] { "docs", "hoc-online/docs", "qldt/docs" }
    .Select(d => Path.Combine(goc, d)).Where(Directory.Exists)
    .SelectMany(d => Directory.GetFiles(d, "*.md", SearchOption.AllDirectories))
    .Select(Path.GetFullPath).OrderBy(p => p, StringComparer.Ordinal).ToList();
var tapNguon = new HashSet<string>(nguon, StringComparer.OrdinalIgnoreCase);
var pipeline = new MarkdownPipelineBuilder().UsePipeTables().UseTaskLists().UseEmphasisExtras().UseAutoLinks().Build();

if (args.Contains("--so-do")) { await VeSoDo(); return; }

Directory.CreateDirectory(ra);
int loiTong = 0, soDoAnh = 0, soDoMa = 0;
foreach (var f in nguon)
{
    var tuongDoi = Path.GetRelativePath(goc, f);
    var dich = Path.Combine(ra, Path.ChangeExtension(tuongDoi, ".docx"));
    Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
    var xuat = new XuatWord(f, dich, pipeline, tapNguon, thuMucSoDo);
    xuat.Chay();
    soDoAnh += xuat.SoDoAnh; soDoMa += xuat.SoDoMa;
    var loi = new OpenXmlValidator(FileFormatVersions.Office2019);
    using (var d = WordprocessingDocument.Open(dich, false))
    {
        var ds = loi.Validate(d).ToList();
        loiTong += ds.Count;
        foreach (var e in ds.Take(3)) Console.WriteLine($"  [LỖI] {tuongDoi}: {e.Description} ({e.Path?.XPath})");
    }
    Console.WriteLine($"{tuongDoi} → {Path.GetRelativePath(goc, dich)} ({new FileInfo(dich).Length / 1024} KB)");
}
Console.WriteLine($"{nguon.Count} file. Sơ đồ: {soDoAnh} ảnh, {soDoMa} còn là mã (chạy --so-do để vẽ). Lỗi cấu trúc Word: {loiTong}");
return;

// ---------------------------------------------------------------------------------------------------------------
// --so-do: máy chủ nhỏ trên localhost; trang web vẽ từng sơ đồ bằng mermaid.js rồi gửi PNG về để lưu.
async Task VeSoDo()
{
    Directory.CreateDirectory(thuMucSoDo);
    var ds = new Dictionary<string, string>();
    foreach (var f in nguon)
        foreach (var b in Markdown.Parse(File.ReadAllText(f), pipeline).Descendants<FencedCodeBlock>())
            if (XuatWord.LaMermaid(b)) { var m = XuatWord.MaSoDo(b); ds.TryAdd(XuatWord.BamSoDo(m), m); }
    var can = ds.Where(kv => !File.Exists(Path.Combine(thuMucSoDo, kv.Key + ".png")))
        .Select(kv => new { id = kv.Key, code = kv.Value }).ToList();
    Console.WriteLine($"{ds.Count} sơ đồ, cần vẽ {can.Count}.");
    if (can.Count == 0) return;
    using var nghe = new HttpListener();
    nghe.Prefixes.Add("http://localhost:5089/");
    nghe.Start();
    Console.WriteLine("Mở http://localhost:5089/ trong trình duyệt (cần mạng để tải mermaid.js).");
    var xong = false; var soLuu = 0; var soLoi = 0;
    var het = DateTime.UtcNow.AddMinutes(15);
    Task<HttpListenerContext>? tk = null;
    while (!xong && DateTime.UtcNow < het)
    {
        tk ??= nghe.GetContextAsync();   // giữ lời chờ cũ qua các vòng: bỏ nó thì yêu cầu tới sau không ai trả lời
        if (await Task.WhenAny(tk, Task.Delay(TimeSpan.FromSeconds(30))) != tk) continue;
        var c = await tk; tk = null; var duong = c.Request.Url!.AbsolutePath;
        byte[] tra = [];
        if (duong == "/") { c.Response.ContentType = "text/html; charset=utf-8"; tra = Encoding.UTF8.GetBytes(Trang.Ve); }
        else if (duong == "/ds") { c.Response.ContentType = "application/json"; tra = Encoding.UTF8.GetBytes(new System.Text.Json.Nodes.JsonArray(can.Select(x => (System.Text.Json.Nodes.JsonNode)new System.Text.Json.Nodes.JsonObject { ["id"] = x.id, ["code"] = x.code }).ToArray()).ToJsonString()); }
        else if (duong.StartsWith("/luu/") && Regex.IsMatch(duong[5..], "^[0-9a-f]{16}$"))
        {
            using var ms = new MemoryStream(); await c.Request.InputStream.CopyToAsync(ms);
            await File.WriteAllBytesAsync(Path.Combine(thuMucSoDo, duong[5..] + ".png"), ms.ToArray());
            soLuu++; Console.WriteLine($"  vẽ xong {duong[5..]} ({ms.Length / 1024} KB)");
        }
        else if (duong.StartsWith("/loi/"))
        {
            using var r = new StreamReader(c.Request.InputStream); soLoi++;
            Console.WriteLine($"  KHÔNG vẽ được {duong[5..]}: {(await r.ReadToEndAsync()).Split('\n')[0]}");
        }
        else if (duong == "/xong") xong = true;
        else c.Response.StatusCode = 404;
        await c.Response.OutputStream.WriteAsync(tra); c.Response.Close();
    }
    Console.WriteLine($"Đã lưu {soLuu} ảnh, {soLoi} sơ đồ không vẽ được{(xong ? "" : " (hết giờ chờ)")}. Chạy lại lệnh không có --so-do để xuất Word.");
}

static class Trang
{
    public const string Ve = """
<!doctype html><html lang="vi"><meta charset="utf-8"><title>Vẽ sơ đồ cho bản Word</title>
<body style="font-family:Arial,sans-serif;margin:24px"><h1>Đang vẽ sơ đồ…</h1><pre id="log"></pre>
<script type="module">
import mermaid from 'https://cdn.jsdelivr.net/npm/mermaid@11/dist/mermaid.esm.min.mjs';
mermaid.initialize({ startOnLoad: false, securityLevel: 'strict', theme: 'default', fontFamily: 'Arial',
  htmlLabels: false, flowchart: { htmlLabels: false }, class: { htmlLabels: false }, state: { htmlLabels: false } });
const log = (s) => document.getElementById('log').textContent += s + '\n';
async function sangPng(svg) {
  const el = new DOMParser().parseFromString(svg, 'image/svg+xml').documentElement;
  const vb = (el.getAttribute('viewBox') || '').split(/[\s,]+/).map(Number);
  const w = vb[2] || el.getBBox?.().width || 800, h = vb[3] || 600;
  el.setAttribute('width', w); el.setAttribute('height', h); el.removeAttribute('style');
  const img = new Image();
  await new Promise((ok, loi) => { img.onload = ok; img.onerror = () => loi(new Error('không nạp được SVG'));
    img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(new XMLSerializer().serializeToString(el)); });
  const k = 2, c = document.createElement('canvas'); c.width = Math.ceil(w * k); c.height = Math.ceil(h * k);
  const g = c.getContext('2d'); g.fillStyle = '#fff'; g.fillRect(0, 0, c.width, c.height); g.drawImage(img, 0, 0, c.width, c.height);
  return await new Promise((ok, loi) => { try { c.toBlob((b) => b ? ok(b) : loi(new Error('canvas rỗng')), 'image/png'); } catch (e) { loi(e); } });
}
const ds = await (await fetch('/ds')).json();
let i = 0;
for (const d of ds) {
  i++;
  try {
    const { svg } = await mermaid.render('m' + d.id, d.code);
    await fetch('/luu/' + d.id, { method: 'POST', body: await sangPng(svg) });
    log(`${i}/${ds.length} ${d.id}: xong`);
  } catch (e) {
    await fetch('/loi/' + d.id, { method: 'POST', body: String(e?.message || e) });
    log(`${i}/${ds.length} ${d.id}: LỖI ${e?.message || e}`);
  }
}
await fetch('/xong', { method: 'POST' });
document.querySelector('h1').textContent = 'Xong. Có thể đóng trang này.';
</script></body></html>
""";
}

// ---------------------------------------------------------------------------------------------------------------
sealed class XuatWord(string nguon, string dich, MarkdownPipeline pipeline, HashSet<string> tapNguon, string thuMucSoDo)
{
    const string PhongChu = "Calibri", PhongMa = "Consolas";
    const int A4W = 11906, A4H = 16838;
    public int SoDoAnh, SoDoMa;

    MainDocumentPart main = null!;
    Body body = null!;
    int rongChu;                       // bề rộng vùng chữ (DXA)
    readonly List<NumberingInstance> dsNum = [];
    int numTiep = 10;                  // numId 1 = gạch đầu dòng; số thứ tự từ 10
    readonly Dictionary<string, string> moc = [];   // slug tiêu đề → tên bookmark
    readonly List<string> mocTheoThuTu = [];
    int mocDaDung, idMoc, idAnh = 1;
    bool trongBang;
    readonly string thuMuc = Path.GetDirectoryName(nguon)!;

    public static bool LaMermaid(FencedCodeBlock b) => (b.Info ?? "").Trim().Equals("mermaid", StringComparison.OrdinalIgnoreCase);
    public static string MaSoDo(FencedCodeBlock b) => b.Lines.ToString().Replace("\r", "").Trim() + "\n";
    public static string BamSoDo(string ma) => Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(ma)))[..16].ToLowerInvariant();

    public void Chay()
    {
        var md = File.ReadAllText(nguon).Replace("\r\n", "\n");
        var tl = Markdown.Parse(md, pipeline);
        var rong = tl.Descendants<MdBang>().Select(SoCot).DefaultIfEmpty(0).Max() >= 6;
        int trang = rong ? A4H : A4W, cao = rong ? A4W : A4H, le = rong ? 1080 : 1134;
        rongChu = trang - 2 * le;

        // Bookmark cho mọi tiêu đề (slug kiểu GitHub), để liên kết #mục đi tới được.
        var dem = new Dictionary<string, int>();
        foreach (var h in tl.Descendants<HeadingBlock>())
        {
            var s = Slug(ChuTron(h.Inline));
            var n = dem.GetValueOrDefault(s); dem[s] = n + 1;
            if (n > 0) s += "-" + n;
            var ten = "_m" + mocTheoThuTu.Count;
            moc.TryAdd(s, ten); mocTheoThuTu.Add(ten);
        }
        var tieuDe = tl.Descendants<HeadingBlock>().FirstOrDefault(h => h.Level == 1) is { } h1 ? ChuTron(h1.Inline) : Path.GetFileNameWithoutExtension(nguon);

        if (File.Exists(dich)) File.Delete(dich);
        using var doc = WordprocessingDocument.Create(dich, WordprocessingDocumentType.Document);
        doc.PackageProperties.Title = tieuDe;
        main = doc.AddMainDocumentPart();
        main.Document = new Document(body = new Body());
        TaoKieu(main.AddNewPart<StyleDefinitionsPart>());
        var caiDat = main.AddNewPart<DocumentSettingsPart>();
        caiDat.Settings = new Settings(new Compatibility(new CompatibilitySetting
        { Name = CompatSettingNameValues.CompatibilityMode, Uri = "http://schemas.microsoft.com/office/word", Val = "15" }));
        var chan = main.AddNewPart<FooterPart>();
        chan.Footer = new Footer(new Paragraph(
            new ParagraphProperties(new ParagraphStyleId { Val = "ChanTrang" }, new Justification { Val = JustificationValues.Center }),
            Chay(tieuDe + "  ·  Trang "), TruongSo(" PAGE "), Chay(" / "), TruongSo(" NUMPAGES ")));

        foreach (var b in tl) Khoi(b, 0, false);

        var so = main.AddNewPart<NumberingDefinitionsPart>();
        so.Numbering = new Numbering();
        so.Numbering.Append(TaoDanhSo(1, true), TaoDanhSo(2, false));
        so.Numbering.Append(new NumberingInstance(new AbstractNumId { Val = 1 }) { NumberID = 1 });
        foreach (var n in dsNum) so.Numbering.Append(n);

        body.Append(new SectionProperties(
            new FooterReference { Type = HeaderFooterValues.Default, Id = main.GetIdOfPart(chan) },
            new PageSize { Width = (uint)trang, Height = (uint)cao, Orient = rong ? PageOrientationValues.Landscape : PageOrientationValues.Portrait },
            new PageMargin { Top = 1134, Bottom = 1134, Left = (uint)le, Right = (uint)le, Header = 567, Footer = 567, Gutter = 0 }));
        main.Document.Save();
    }

    // ---- khối ------------------------------------------------------------------------------------------------
    void Khoi(Block b, int thut, bool trichDan, int? capDs = null)
    {
        switch (b)
        {
            case HeadingBlock h:
            {
                var p = DoanVan($"Heading{Math.Min(h.Level, 6)}", thut, trichDan);
                var ten = mocDaDung < mocTheoThuTu.Count ? mocTheoThuTu[mocDaDung++] : null;
                if (ten != null) p.Append(new BookmarkStart { Name = ten, Id = (++idMoc).ToString() });
                DongChu(p, h.Inline, default);
                if (ten != null) p.Append(new BookmarkEnd { Id = idMoc.ToString() });
                body.Append(p);
                break;
            }
            case ParagraphBlock pb:
            {
                var p = DoanVan(trichDan ? "TrichDan" : null, thut, trichDan);
                DongChu(p, pb.Inline, default);
                body.Append(p);
                break;
            }
            case MdBang t: Bang(t, thut); break;
            case ListBlock l: DanhSach(l, capDs.HasValue ? capDs.Value + 1 : 0, thut, trichDan); break;
            case QuoteBlock q: foreach (var c in q) Khoi(c, thut + 360, true); break;
            case FencedCodeBlock f when LaMermaid(f): SoDo(f, thut); break;
            case CodeBlock cb: KhoiMa(cb.Lines.ToString().Replace("\r", "").TrimEnd('\n'), thut, trichDan); break;
            case ThematicBreakBlock:
                body.Append(new Paragraph(new ParagraphProperties(
                    new ParagraphBorders(new BottomBorder { Val = BorderValues.Single, Size = 6, Color = "A6A6A6", Space = 1 }))));
                break;
            case HtmlBlock hb: Html(hb.Lines.ToString(), thut, trichDan); break;
            case LinkReferenceDefinitionGroup: break;
            case ContainerBlock cbk: foreach (var c in cbk) Khoi(c, thut, trichDan); break;
            case LeafBlock lb when lb.Inline != null: { var p = DoanVan(null, thut, trichDan); DongChu(p, lb.Inline, default); body.Append(p); break; }
        }
    }

    Paragraph DoanVan(string? kieu, int thut, bool trichDan, NumberingProperties? so = null, JustificationValues? canh = null)
    {
        var pp = new ParagraphProperties();
        if (kieu != null) pp.Append(new ParagraphStyleId { Val = kieu });
        if (so != null) pp.Append(so);
        if (trichDan) pp.Append(new ParagraphBorders(new LeftBorder { Val = BorderValues.Single, Size = 18, Color = "9DB3D6", Space = 8 }));
        if (thut > 0 && so == null) pp.Append(new Indentation { Left = thut.ToString() });
        if (canh != null) pp.Append(new Justification { Val = canh.Value });
        return pp.HasChildren ? new Paragraph(pp) : new Paragraph();
    }

    void DanhSach(ListBlock l, int cap, int thut, bool trichDan)
    {
        cap = Math.Min(cap, 8);
        int numId = 1;
        if (l.IsOrdered)
        {
            numId = numTiep++;
            var batDau = int.TryParse(l.OrderedStart, out var s) ? s : 1;
            dsNum.Add(new NumberingInstance(new AbstractNumId { Val = 2 },
                new LevelOverride(new StartOverrideNumberingValue { Val = batDau }) { LevelIndex = cap }) { NumberID = numId });
        }
        foreach (var muc in l.OfType<ListItemBlock>())
        {
            var dau = true;
            foreach (var c in muc)
            {
                if (dau && c is ParagraphBlock pb)
                {
                    var p = DoanVan("DanhSach", thut, trichDan,
                        new NumberingProperties(new NumberingLevelReference { Val = cap }, new NumberingId { Val = numId }));
                    if (thut > 0) p.ParagraphProperties!.Indentation = new Indentation { Left = (thut + 360 * (cap + 1) + 360).ToString(), Hanging = "360" };
                    DongChu(p, pb.Inline, default);
                    body.Append(p);
                }
                else if (c is ListBlock con) DanhSach(con, cap + 1, thut, trichDan);
                else Khoi(c, thut + 360 * (cap + 2), trichDan);
                dau = false;
            }
            if (dau) body.Append(DoanVan("DanhSach", thut, trichDan,
                new NumberingProperties(new NumberingLevelReference { Val = cap }, new NumberingId { Val = numId })));
        }
    }

    void KhoiMa(string ma, int thut, bool trichDan)
    {
        var dong = ma.Split('\n');
        for (var i = 0; i < dong.Length; i++)
        {
            var p = DoanVan("MaNguon", thut, trichDan);
            if (i < dong.Length - 1) p.ParagraphProperties!.KeepNext = new KeepNext();
            p.Append(Chay(dong[i].Length == 0 ? " " : dong[i]));
            body.Append(p);
        }
        body.Append(new Paragraph(new ParagraphProperties(new ParagraphStyleId { Val = "SauMa" })));
    }

    void SoDo(FencedCodeBlock f, int thut)
    {
        var ma = MaSoDo(f);
        var png = Path.Combine(thuMucSoDo, BamSoDo(ma) + ".png");
        if (!File.Exists(png))
        {
            SoDoMa++;
            var gc = DoanVan("GhiChu", thut, false); gc.Append(Chay("Sơ đồ (Mermaid, chưa vẽ thành ảnh):")); body.Append(gc);
            KhoiMa(ma.TrimEnd('\n'), thut, false);
            return;
        }
        SoDoAnh++;
        var du = File.ReadAllBytes(png);
        long w = (du[16] << 24) | (du[17] << 16) | (du[18] << 8) | du[19], h = (du[20] << 24) | (du[21] << 16) | (du[22] << 8) | du[23];
        // Ảnh vẽ ở tỉ lệ 2: kích thước hiển thị = px / 2 ở 96 dpi; thu nhỏ cho vừa bề rộng chữ, cao tối đa ~ 2/3 trang.
        long cx = w / 2 * 9525, cy = h / 2 * 9525;
        long toiDaX = (long)(rongChu - thut) * 635, toiDaY = 6_000_000;
        var k = Math.Min(1.0, Math.Min((double)toiDaX / cx, (double)toiDaY / cy));
        cx = (long)(cx * k); cy = (long)(cy * k);
        var phan = main.AddImagePart(ImagePartType.Png);
        using (var ms = new MemoryStream(du)) phan.FeedData(ms);
        var rid = main.GetIdOfPart(phan);
        var id = (uint)idAnh++;
        var anh = new Drawing(new DW.Inline(
            new DW.Extent { Cx = cx, Cy = cy },
            new DW.EffectExtent { LeftEdge = 0, TopEdge = 0, RightEdge = 0, BottomEdge = 0 },
            new DW.DocProperties { Id = id, Name = "So do " + id },
            new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
            new A.Graphic(new A.GraphicData(
                new PIC.Picture(
                    new PIC.NonVisualPictureProperties(new PIC.NonVisualDrawingProperties { Id = 0U, Name = $"so-do-{id}.png" },
                        new PIC.NonVisualPictureDrawingProperties()),
                    new PIC.BlipFill(new A.Blip { Embed = rid }, new A.Stretch(new A.FillRectangle())),
                    new PIC.ShapeProperties(new A.Transform2D(new A.Offset { X = 0, Y = 0 }, new A.Extents { Cx = cx, Cy = cy }),
                        new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })))
            { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }))
        { DistanceFromTop = 0U, DistanceFromBottom = 0U, DistanceFromLeft = 0U, DistanceFromRight = 0U });
        var p = DoanVan("SoDo", thut, false, canh: JustificationValues.Center);
        p.Append(new Run(anh));
        body.Append(p);
    }

    void Html(string html, int thut, bool trichDan)
    {
        foreach (var dong in html.Replace("\r", "").Split('\n'))
        {
            var tom = Regex.Match(dong, @"<summary>(.*?)</summary>", RegexOptions.IgnoreCase);
            var chu = tom.Success ? tom.Groups[1].Value : dong;
            chu = WebUtility.HtmlDecode(Regex.Replace(Regex.Replace(chu, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase), "<[^>]+>", "")).Trim();
            if (chu.Length == 0) continue;
            var p = DoanVan(tom.Success ? "TomTat" : null, thut, trichDan);
            p.Append(Chay((tom.Success ? "▸ " : "") + chu));
            body.Append(p);
        }
    }

    // ---- bảng ------------------------------------------------------------------------------------------------
    void Bang(MdBang t, int thut)
    {
        var soCot = SoCot(t);
        var dong = t.OfType<MdDong>().ToList();
        // Bề rộng cột theo độ dài chữ (trung bình + dài nhất), tối thiểu ~1 cm.
        var nang = new double[soCot];
        for (var c = 0; c < soCot; c++)
        {
            var dai = dong.Select(r => r.OfType<MdO>().ElementAtOrDefault(c) is { } o ? ChuOTho(o).Length : 0).ToList();
            double tb = dai.Count == 0 ? 4 : dai.Average(), lon = dai.DefaultIfEmpty(4).Max();
            // Mũ 0,7 cho bớt chênh: cột đường dẫn code dài không lấn hết cột chữ.
            nang[c] = Math.Pow(Math.Max(3, 0.6 * Math.Min(tb, 90) + 0.4 * Math.Min(lon, 120)), 0.7);
        }
        var tong = rongChu - thut;
        var rong = PhanBo(nang, tong, 600);
        var tp = new TableProperties(new TableWidth { Width = tong.ToString(), Type = TableWidthUnitValues.Dxa });
        if (thut > 0) tp.Append(new TableIndentation { Width = thut, Type = TableWidthUnitValues.Dxa });
        tp.Append(
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
                new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
                new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
                new RightBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" }),
            new TableLayout { Type = TableLayoutValues.Fixed },
            new TableCellMarginDefault(
                new TopMargin { Width = "40", Type = TableWidthUnitValues.Dxa },
                new TableCellLeftMargin { Width = 80, Type = TableWidthValues.Dxa },
                new BottomMargin { Width = "40", Type = TableWidthUnitValues.Dxa },
                new TableCellRightMargin { Width = 80, Type = TableWidthValues.Dxa }),
            new TableLook { FirstRow = true, NoHorizontalBand = true, NoVerticalBand = true, Val = "04A0" });
        var bang = new Table(tp);
        var luoi = new TableGrid();
        foreach (var w in rong) luoi.Append(new GridColumn { Width = w.ToString() });
        bang.Append(luoi);
        trongBang = true;
        foreach (var r in dong)
        {
            var tr = new TableRow();
            if (r.IsHeader) tr.Append(new TableRowProperties(new TableHeader(), new CantSplit()));
            var o = r.OfType<MdO>().ToList();
            for (var c = 0; c < soCot; c++)
            {
                var tcp = new TableCellProperties(new TableCellWidth { Width = rong[c].ToString(), Type = TableWidthUnitValues.Dxa });
                if (r.IsHeader) tcp.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "DCE6F2" });
                var tc = new TableCell(tcp);
                var canh = c < t.ColumnDefinitions.Count ? t.ColumnDefinitions[c].Alignment switch
                {
                    Markdig.Extensions.Tables.TableColumnAlign.Center => JustificationValues.Center,
                    Markdig.Extensions.Tables.TableColumnAlign.Right => JustificationValues.Right,
                    _ => (JustificationValues?)null,
                } : null;
                var co = false;
                if (c < o.Count)
                    foreach (var k in o[c])
                    {
                        if (k is not LeafBlock { Inline: not null } lb) continue;
                        var p = new Paragraph(new ParagraphProperties(new ParagraphStyleId { Val = "TrongBang" }));
                        if (canh != null) p.ParagraphProperties!.Justification = new Justification { Val = canh.Value };
                        DongChu(p, lb.Inline, new KieuChu(Dam: r.IsHeader));
                        tc.Append(p); co = true;
                    }
                if (!co) tc.Append(new Paragraph(new ParagraphProperties(new ParagraphStyleId { Val = "TrongBang" })));
                tr.Append(tc);
            }
            bang.Append(tr);
        }
        trongBang = false;
        body.Append(bang);
        body.Append(new Paragraph(new ParagraphProperties(new ParagraphStyleId { Val = "SauMa" })));
    }

    /// <summary>Số cột thật = số ô nhiều nhất của một dòng (Markdig thêm một định nghĩa cột thừa khi dòng kết thúc bằng |).</summary>
    static int SoCot(MdBang t) => Math.Max(1, t.OfType<MdDong>().Select(r => r.Count).DefaultIfEmpty(1).Max());

    static int[] PhanBo(double[] nang, int tong, int toiThieu)
    {
        var n = nang.Length; var w = new double[n]; var codinh = new bool[n];
        for (var lap = 0; lap < n; lap++)
        {
            double conLai = tong - codinh.Select((f, i) => f ? w[i] : 0).Sum();
            double tongNang = nang.Where((_, i) => !codinh[i]).Sum();
            var doi = false;
            for (var i = 0; i < n; i++)
                if (!codinh[i])
                {
                    w[i] = conLai * nang[i] / tongNang;
                    if (w[i] < toiThieu && toiThieu * n <= tong) { w[i] = toiThieu; codinh[i] = true; doi = true; }
                }
            if (!doi) break;
        }
        var kq = w.Select(x => (int)Math.Floor(x)).ToArray();
        kq[^1] += tong - kq.Sum();
        return kq;
    }

    // ---- chữ trong dòng -----------------------------------------------------------------------------------
    readonly record struct KieuChu(bool Dam = false, bool Nghieng = false, bool Gach = false, bool Ma = false, bool LienKet = false);

    void DongChu(OpenXmlElement cha, ContainerInline? dong, KieuChu k)
    {
        if (dong == null) return;
        foreach (var i in dong) Chu(cha, i, k);
    }

    void Chu(OpenXmlElement cha, Inline i, KieuChu k)
    {
        switch (i)
        {
            case LiteralInline l: cha.Append(Chay(l.Content.ToString(), k)); break;
            case CodeInline c: cha.Append(Chay(c.Content, k with { Ma = true })); break;
            case EmphasisInline e:
            {
                var k2 = e.DelimiterChar == '~' ? k with { Gach = true }
                    : e.DelimiterCount >= 2 ? k with { Dam = true } : k with { Nghieng = true };
                foreach (var c in e) Chu(cha, c, k2);
                break;
            }
            case LineBreakInline lb: cha.Append(lb.IsHard ? new Run(new Break()) : Chay(" ", k)); break;
            case HtmlEntityInline he: cha.Append(Chay(he.Transcoded.ToString(), k)); break;
            case HtmlInline h:
                if (Regex.IsMatch(h.Tag, @"^<br\s*/?>$", RegexOptions.IgnoreCase)) cha.Append(new Run(new Break()));
                break;
            case TaskList tl: cha.Append(Chay(tl.Checked ? "☑ " : "☐ ", k)); break;
            case AutolinkInline a: LienKet(cha, a.IsEmail ? "mailto:" + a.Url : a.Url, [new LiteralInline(a.Url)], k); break;
            case LinkInline li when !li.IsImage: LienKet(cha, li.Url ?? "", li.ToList(), k); break;
            case LinkInline li: cha.Append(Chay("[ảnh: " + ChuTron(li) + "]", k)); break;
            case ContainerInline ci: foreach (var c in ci) Chu(cha, c, k); break;
        }
    }

    void LienKet(OpenXmlElement cha, string url, List<Inline> chu, KieuChu k)
    {
        url = url.Trim();
        Hyperlink? h = null;
        if (Regex.IsMatch(url, "^(https?|mailto):", RegexOptions.IgnoreCase))
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var u))
                h = new Hyperlink { Id = main.AddHyperlinkRelationship(u, true).Id };
        }
        else if (url.StartsWith('#'))
        {
            var s = Uri.UnescapeDataString(url[1..]);
            if (moc.TryGetValue(s, out var ten) || moc.TryGetValue(Slug(s), out ten)) h = new Hyperlink { Anchor = ten };
        }
        else
        {
            var duong = Uri.UnescapeDataString(url.Split('#')[0]);
            var day = Path.GetFullPath(Path.Combine(thuMuc, duong));
            if (duong.EndsWith(".md", StringComparison.OrdinalIgnoreCase) && tapNguon.Contains(day))
            {
                var tuongDoi = duong[..^3].Replace('\\', '/') + ".docx";
                h = new Hyperlink { Id = main.AddHyperlinkRelationship(new Uri(tuongDoi, UriKind.Relative), true).Id };
            }
        }
        if (h == null)
        {
            // Không có đích trong bộ Word (file code, thư mục, mục không tìm thấy): giữ chữ, kèm đường dẫn nếu chữ chưa có.
            foreach (var c in chu) Chu(cha, c, k);
            var tron = string.Concat(chu.Select(ChuTron));
            if (!url.StartsWith('#') && url.Length > 0 && !tron.Contains(url.Split('#')[0].TrimStart('.', '/')))
                cha.Append(Chay($" ({url})", k with { Ma = true }));
            return;
        }
        foreach (var c in chu) Chu(h, c, k with { LienKet = true });
        if (!h.HasChildren) h.Append(Chay(url, k with { LienKet = true }));
        cha.Append(h);
    }

    Run Chay(string chu, KieuChu k = default)
    {
        chu = Regex.Replace(chu, "[\u0000-\u0008\u000B\u000C\u000E-\u001F]", "");
        var rp = new RunProperties();
        if (k.LienKet) rp.Append(new RunStyle { Val = "LienKet" });
        if (k.Ma) rp.Append(new RunFonts { Ascii = PhongMa, HighAnsi = PhongMa, ComplexScript = PhongMa });
        if (k.Dam) rp.Append(new Bold());
        if (k.Nghieng) rp.Append(new Italic());
        if (k.Gach) rp.Append(new Strike());
        if (k.Ma && !k.LienKet) rp.Append(new Color { Val = "8B1A3A" });
        if (k.Ma) rp.Append(new FontSize { Val = trongBang ? "16" : "19" });
        var r = rp.HasChildren ? new Run(rp) : new Run();
        var phan = chu.Split('\n');
        for (var i = 0; i < phan.Length; i++)
        {
            if (i > 0) r.Append(new Break());
            r.Append(new Text(phan[i]) { Space = SpaceProcessingModeValues.Preserve });
        }
        return r;
    }

    static SimpleField TruongSo(string lenh) => new(new Run(new Text("1"))) { Instruction = lenh };

    // ---- văn bản thô, slug ----------------------------------------------------------------------------------
    static string ChuTron(Inline? i) => i switch
    {
        null => "",
        LiteralInline l => l.Content.ToString(),
        CodeInline c => c.Content,
        HtmlEntityInline he => he.Transcoded.ToString(),
        LineBreakInline => " ",
        AutolinkInline a => a.Url,
        ContainerInline ci => string.Concat(ci.Select(ChuTron)),
        _ => "",
    };

    static string ChuOTho(MdO o) => string.Concat(o.OfType<LeafBlock>().Select(b => ChuTron(b.Inline)));

    static string Slug(string s)
    {
        s = s.Trim().ToLowerInvariant();
        var sb = new StringBuilder();
        foreach (var ch in s)
        {
            var cat = char.GetUnicodeCategory(ch);
            if (char.IsLetterOrDigit(ch) || ch is '-' or '_' || cat is System.Globalization.UnicodeCategory.NonSpacingMark
                or System.Globalization.UnicodeCategory.SpacingCombiningMark) sb.Append(ch);
            else if (ch == ' ') sb.Append('-');
        }
        return sb.ToString();
    }

    // ---- kiểu chữ, đánh số ---------------------------------------------------------------------------------
    static AbstractNum TaoDanhSo(int id, bool cham)
    {
        var a = new AbstractNum(new MultiLevelType { Val = MultiLevelValues.HybridMultilevel }) { AbstractNumberId = id };
        string[] dau = ["•", "◦", "▪"];
        for (var i = 0; i < 9; i++)
            a.Append(new Level(
                new StartNumberingValue { Val = 1 },
                new NumberingFormat { Val = cham ? NumberFormatValues.Bullet : NumberFormatValues.Decimal },
                new LevelText { Val = cham ? dau[i % 3] : $"%{i + 1}." },
                new LevelJustification { Val = LevelJustificationValues.Left },
                new PreviousParagraphProperties(new Indentation { Left = (360 * (i + 1) + 360).ToString(), Hanging = "360" }),
                cham ? new NumberingSymbolRunProperties(new RunFonts { Ascii = "Arial", HighAnsi = "Arial" }) : new NumberingSymbolRunProperties())
            { LevelIndex = i });
        return a;
    }

    static void TaoKieu(StyleDefinitionsPart phan)
    {
        RunFonts F(string f) => new() { Ascii = f, HighAnsi = f, ComplexScript = f, EastAsia = f };
        var s = new Styles(new DocDefaults(
            new RunPropertiesDefault(new RunPropertiesBaseStyle(F(PhongChu), new FontSize { Val = "22" }, new FontSizeComplexScript { Val = "22" },
                new Languages { Val = "vi-VN" })),
            new ParagraphPropertiesDefault(new ParagraphPropertiesBaseStyle(new SpacingBetweenLines { After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }))));
        Style P(string id, string ten, StyleParagraphProperties? pp = null, StyleRunProperties? rp = null, string? coSo = "Normal")
        {
            var st = new Style(new StyleName { Val = ten }) { Type = StyleValues.Paragraph, StyleId = id };
            if (coSo != null) st.Append(new BasedOn { Val = coSo });
            st.Append(new NextParagraphStyle { Val = "Normal" }, new PrimaryStyle());
            if (pp != null) st.Append(pp);
            if (rp != null) st.Append(rp);
            return st;
        }
        s.Append(new Style(new StyleName { Val = "Normal" }, new PrimaryStyle()) { Type = StyleValues.Paragraph, StyleId = "Normal", Default = true });
        int[] co = [32, 28, 25, 23, 22, 22];
        string[] mau = ["1F3864", "1F3864", "2E5496", "2E5496", "2E5496", "595959"];
        for (var i = 0; i < 6; i++)
        {
            var pp = new StyleParagraphProperties(new KeepNext(), new KeepLines());
            if (i == 0) pp.Append(new ParagraphBorders(new BottomBorder { Val = BorderValues.Single, Size = 8, Color = "9DB3D6", Space = 4 }));
            pp.Append(new SpacingBetweenLines { Before = i == 0 ? "360" : i == 1 ? "300" : "220", After = "120" }, new OutlineLevel { Val = i });
            s.Append(P($"Heading{i + 1}", $"heading {i + 1}", pp,
                new StyleRunProperties(F(PhongChu), new Bold(), new Color { Val = mau[i] }, new FontSize { Val = co[i].ToString() },
                    new FontSizeComplexScript { Val = co[i].ToString() })));
        }
        s.Append(P("MaNguon", "Mã nguồn",
            new StyleParagraphProperties(new KeepLines(), new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "F3F4F6" },
                new SpacingBetweenLines { After = "0", Line = "240", LineRule = LineSpacingRuleValues.Auto }),
            new StyleRunProperties(F(PhongMa), new FontSize { Val = "17" }, new FontSizeComplexScript { Val = "17" })));
        s.Append(P("SauMa", "Cách sau khối", new StyleParagraphProperties(new SpacingBetweenLines { After = "60", Line = "120", LineRule = LineSpacingRuleValues.Auto }),
            new StyleRunProperties(new FontSize { Val = "8" })));
        s.Append(P("TrongBang", "Chữ trong bảng", new StyleParagraphProperties(new SpacingBetweenLines { After = "0", Line = "240", LineRule = LineSpacingRuleValues.Auto }),
            new StyleRunProperties(new FontSize { Val = "18" }, new FontSizeComplexScript { Val = "18" })));
        s.Append(P("DanhSach", "Mục danh sách", new StyleParagraphProperties(new SpacingBetweenLines { After = "60" })));
        s.Append(P("TrichDan", "Trích dẫn", new StyleParagraphProperties(new SpacingBetweenLines { After = "80" }),
            new StyleRunProperties(new Color { Val = "404040" })));
        s.Append(P("GhiChu", "Ghi chú", new StyleParagraphProperties(new KeepNext(), new SpacingBetweenLines { After = "40" }),
            new StyleRunProperties(new Italic(), new Color { Val = "7F7F7F" }, new FontSize { Val = "18" })));
        s.Append(P("TomTat", "Tóm tắt (details)", new StyleParagraphProperties(new KeepNext(), new SpacingBetweenLines { Before = "80", After = "60" }),
            new StyleRunProperties(new Bold(), new Color { Val = "2E5496" })));
        s.Append(P("SoDo", "Sơ đồ", new StyleParagraphProperties(new SpacingBetweenLines { Before = "120", After = "160" })));
        s.Append(P("ChanTrang", "Chân trang", new StyleParagraphProperties(new SpacingBetweenLines { After = "0" }),
            new StyleRunProperties(new Color { Val = "808080" }, new FontSize { Val = "16" })));
        s.Append(new Style(new StyleName { Val = "Liên kết" }, new StyleRunProperties(new Color { Val = "1F5FBF" }, new Underline { Val = UnderlineValues.Single }))
        { Type = StyleValues.Character, StyleId = "LienKet" });
        phan.Styles = s;
    }
}
