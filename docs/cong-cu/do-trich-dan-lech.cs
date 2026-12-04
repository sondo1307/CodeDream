// Dò trích dẫn `đường-dẫn:dòng` có thể đã lệch so với code hiện tại. Không sửa file nào.
// Chạy từ gốc repo:   dotnet run docs/cong-cu/do-trich-dan-lech.cs [-- --tat-ca]
//
// Khác kiem-tra-tai-lieu.cs (chỉ kiểm dòng có tồn tại), công cụ này kiểm NỘI DUNG dòng được trích:
//  ROUTE  Dòng tài liệu nêu route (`GET /api/...` hoặc `/api/...` khớp một route trong code) và trích file
//         khai báo route đó, nhưng không đoạn trích nào của file đó chạm câu lệnh Map...(...) của route.
//  TEN    Dòng nêu một tên kiểu code trong backtick (camelCase/PascalCase, hoặc `Ten(`), tên đó có trong
//         ít nhất một file được trích, nhưng không đoạn trích nào trên dòng chứa tên đó.
//  TRONG  (chỉ với --tat-ca) Đoạn trích bắt đầu ở dòng trống hoặc chỉ có dấu đóng ngoặc.
// Cũng giải được trích dẫn chỉ có tên file (`TichHopHocCodeEndpoints.cs:51`) và nhiều khoảng (`:1-2,5-6`).
// Kết quả là danh sách NGHI lệch: phải đối chiếu code rồi mới sửa.
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;
var tatCa = args.Contains("--tat-ca");
var goc = Directory.GetCurrentDirectory();
while (!File.Exists(Path.Combine(goc, "CodeDream.slnx")))
    goc = Directory.GetParent(goc)?.FullName ?? throw new Exception("Chạy lệnh này trong repo CodeDream.");
var docs = Path.Combine(goc, "docs");
string Rel(string p) => Path.GetRelativePath(goc, p).Replace('\\', '/');
bool BoQua(string p) => Rel(p).Split('/').Any(s => s is "bin" or "obj" or "node_modules" or ".git" or ".vs");

const string DUOI = "(?:cs|razor|js|mjs|cjs|ts|json|ps1|py|sh|ya?ml|html|css|md|csproj|slnx|sql|toml|txt|conf)";
var reNguon = new Regex(@"(?<![\w./@-])((?:[\w.@-]+/)*[\w.@-]+\." + DUOI + @"):(\d+)(?:\s*[-–]\s*(\d+))?((?:,\s*\d+(?:\s*[-–]\s*\d+)?)*)");
var reKhoang = new Regex(@"(\d+)(?:\s*[-–]\s*(\d+))?");
var reRoute = new Regex(@"(\w+)\s*\.\s*Map(Get|Post|Put|Delete|Patch|Hub<[^>]*>)\s*\(\s*""([^""]*)""");
var reGroup = new Regex(@"(?:var\s+)?(\w+)\s*=\s*(\w+)\s*\.\s*MapGroup\s*\(\s*""([^""]*)""");

// ---- Tệp trong repo, theo tên ----
var theoTen = new Dictionary<string, List<string>>(StringComparer.Ordinal);
foreach (var d in new[] { "hoc-code", "qldt", "hoc-online", "docs" })
    foreach (var f in Directory.EnumerateFiles(Path.Combine(goc, d), "*", SearchOption.AllDirectories))
        if (!BoQua(f)) { var n = Path.GetFileName(f); if (!theoTen.TryGetValue(n, out var l)) theoTen[n] = l = []; l.Add(f); }
string? GiaiDuong(string d)
{
    var f = Path.GetFullPath(Path.Combine(goc, d));
    if (File.Exists(f)) return f;
    if (!d.Contains('/') && theoTen.TryGetValue(d, out var l) && l.Count == 1) return l[0];
    return null;
}
var cacheDong = new Dictionary<string, string[]>();
string[] Dong(string f) => cacheDong.TryGetValue(f, out var x) ? x : cacheDong[f] = File.ReadAllLines(f);

// ---- Route trong code: (route chuẩn, method, file, dòng đầu, dòng cuối câu lệnh) ----
string Chuan(string r)
{
    r = Regex.Replace(r, @"\{[^}]*\}", "{}");
    r = Regex.Replace(r, "/+", "/").TrimEnd('/');
    return r.Length == 0 ? "/" : r;
}
int CuoiCauLenh(string t, int tu)
{
    int sau = 0; bool chuoi = false;
    for (int i = tu; i < t.Length; i++)
    {
        var c = t[i];
        if (c == '"' && (i == 0 || t[i - 1] != '\\')) chuoi = !chuoi;
        if (chuoi) continue;
        if (c is '(' or '{' or '[') sau++;
        else if (c is ')' or '}' or ']') { sau--; if (sau == 0) return i; }
    }
    return t.Length - 1;
}
var gocApi = new Dictionary<string, string> { ["hoc-code"] = "/api", ["qldt"] = "/api/v1", ["hoc-online"] = "" };
var routes = new List<(string r, string method, string file, int dau, int cuoi)>();
foreach (var (duAn, tienTo) in gocApi)
    foreach (var fp in Directory.EnumerateFiles(Path.Combine(goc, duAn, "src"), "*.cs", SearchOption.AllDirectories))
    {
        if (BoQua(fp) || Rel(fp).Contains("/wwwroot/")) continue;
        var t = File.ReadAllText(fp);
        var nhom = new Dictionary<string, string> { ["app"] = "", ["api"] = tienTo };
        if (duAn == "hoc-code" && Path.GetFileName(fp) == "Program.cs") nhom["api"] = "";
        foreach (Match m in reGroup.Matches(t))
            nhom[m.Groups[1].Value] = (nhom.TryGetValue(m.Groups[2].Value, out var g) ? g : "") + m.Groups[3].Value;
        foreach (Match m in reRoute.Matches(t))
        {
            var lit = m.Groups[3].Value;
            var full = (nhom.TryGetValue(m.Groups[1].Value, out var g) ? g : "") + (lit.Length > 0 && !lit.StartsWith('/') ? "/" : "") + lit;
            var dau = t[..m.Index].Count(c => c == '\n') + 1;
            var mo = t.IndexOf('(', m.Index + m.Groups[1].Length);
            var cuoi = t[..CuoiCauLenh(t, mo)].Count(c => c == '\n') + 1;
            routes.Add((Chuan(full), m.Groups[2].Value.Split('<')[0].ToUpperInvariant().Replace("HUB", "HUB"), fp, dau, cuoi));
        }
    }
var routeTheoDuong = routes.GroupBy(x => x.r).ToDictionary(g => g.Key, g => g.ToList());

// ---- Duyệt tài liệu ----
var files = Directory.EnumerateFiles(docs, "*.md", SearchOption.AllDirectories)
    .Where(f => !Rel(f).Split('/').Any(s => s.StartsWith('.') || s.StartsWith('_')))
    .OrderBy(f => f, StringComparer.Ordinal).ToList();
var reMethodDuong = new Regex(@"(?:\b(GET|POST|PUT|DELETE|PATCH)\b[\s|`]*)?`?(/[\w{}:.*-]+(?:/[\w{}:.*-]*)*)");
var reBacktick = new Regex("`([^`]+)`");
var reTen = new Regex(@"(?<![\w.])([A-Za-z_]\w*)(?=\s*\()|(?<![\w])((?:[a-z]+|[A-Z][a-z0-9]+)(?:[A-Z][a-z0-9]*)+)(?!\w)");
int tongTrich = 0, soNghi = 0;
var ketQua = new List<string>();
var moc = new List<(string file, int cu, int moi, string noi)>();
var khongGiai = new SortedDictionary<string, int>(StringComparer.Ordinal);
foreach (var p in files)
{
    var dongs = File.ReadAllLines(p);
    bool trongCode = false;
    for (int i = 0; i < dongs.Length; i++)
    {
        var dong = dongs[i];
        if (dong.TrimStart().StartsWith("```")) { trongCode = !trongCode; continue; }
        var noi = $"{Rel(p)}:{i + 1}";
        // Trích dẫn trên dòng
        var trich = new List<(string file, string goc, List<(int a, int b)> k)>();
        foreach (Match m in reNguon.Matches(dong))
        {
            var d = m.Groups[1].Value;
            if (d.StartsWith("http") || d.StartsWith("www.")) continue;
            var f = GiaiDuong(d);
            if (f is null) { khongGiai[d] = khongGiai.GetValueOrDefault(d) + 1; continue; }
            var k = new List<(int, int)>();
            var a = int.Parse(m.Groups[2].Value);
            k.Add((a, m.Groups[3].Success ? int.Parse(m.Groups[3].Value) : a));
            foreach (Match x in reKhoang.Matches(m.Groups[4].Value))
            {
                var a2 = int.Parse(x.Groups[1].Value);
                k.Add((a2, x.Groups[2].Success ? int.Parse(x.Groups[2].Value) : a2));
            }
            tongTrich++;
            trich.Add((f, m.Value, k));
        }
        if (trich.Count == 0) continue;
        bool Cham(string f, int dau, int cuoi) =>
            trich.Any(t => t.file == f && t.k.Any(k => k.a <= cuoi && k.b >= dau));
        // Đoạn trích "đúng" cho một câu lệnh [dau, cuoi]: bắt đầu bên trong câu lệnh, hoặc bao trọn nó.
        // Bắt đầu trước rồi kết thúc giữa chừng là dấu hiệu lệch. Dòng chú thích/trống ngay trên tính như dau.
        bool Trung(string f, int dau, int cuoi)
        {
            var ls = Dong(f);
            var dau2 = dau;
            while (dau2 > 1 && (ls[dau2 - 2].Trim().Length == 0 || ls[dau2 - 2].TrimStart().StartsWith("//") || ls[dau2 - 2].TrimStart().StartsWith("[")))
                dau2--;
            return trich.Any(t => t.file == f && t.k.Any(k => (k.a >= dau2 && k.a <= cuoi) || (k.a <= dau && k.b >= cuoi)));
        }

        // ROUTE
        var daBao = new HashSet<string>();
        foreach (Match m in reMethodDuong.Matches(dong))
        {
            var duong = Chuan(m.Groups[2].Value.Split('?')[0].TrimEnd('`', '.', ','));
            if (!routeTheoDuong.TryGetValue(duong, out var ds))
            {
                var hau = routeTheoDuong.Keys.Where(r => duong.Count(c => c == '/') >= 2 && r.EndsWith(duong)).ToList();
                if (hau.Count != 1) continue;
                ds = routeTheoDuong[hau[0]];
            }
            var method = m.Groups[1].Success ? m.Groups[1].Value : null;
            var hop = ds.Where(x => method is null || x.method == method).ToList();
            if (hop.Count == 0) hop = ds;
            if (hop.Count == 1 && trich.Count(t => t.file == hop[0].file) == 1 && trich.First(t => t.file == hop[0].file).k.Count == 1)
                moc.Add((hop[0].file, trich.First(t => t.file == hop[0].file).k[0].a, hop[0].dau, noi));
            foreach (var x in hop)
            {
                if (!trich.Any(t => t.file == x.file)) continue;          // dòng không trích file khai báo route
                if (Trung(x.file, x.dau, x.cuoi)) continue;
                if (method is null && hop.Any(y => y.file == x.file && Trung(y.file, y.dau, y.cuoi))) continue;
                var khoa = $"{x.method} {x.r}";
                if (!daBao.Add(khoa)) continue;
                var daTrich = string.Join(", ", trich.Where(t => t.file == x.file).Select(t => t.goc));
                ketQua.Add($"[ROUTE] {noi}: {khoa} khai báo ở {Rel(x.file)}:{x.dau}-{x.cuoi}, dòng trích {daTrich}");
                soNghi++;
            }
        }

        // TEN
        var tenDaXet = new HashSet<string>();
        foreach (Match bt in reBacktick.Matches(dong))
        {
            if (reNguon.IsMatch(bt.Groups[1].Value)) continue;
            foreach (Match m in reTen.Matches(bt.Groups[1].Value))
            {
                var ten = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                if (ten.Length < 4 || !tenDaXet.Add(ten)) continue;
                var reT = new Regex(@"(?<![\w])" + Regex.Escape(ten) + @"(?![\w])");
                var e = Regex.Escape(ten);
                var reKhai = new Regex(
                    @"\b(?:class|record|struct|interface|enum|function|const|let|var)\s+" + e + @"\b" +           // kiểu, hàm JS, biến
                    @"|^\s*(?:(?:public|private|internal|protected|static|async|override|virtual|sealed|readonly|required|partial|abstract|extern)\s+)*" +
                    @"(?!return\b|await\b|new\b|throw\b|else\b|yield\b)[\w<>\[\],.?]+(?:\s*<[^>]*>)?\s+" + e + @"\s*(?:\(|<|\{|=>|=(?!=)|;)" + // thành viên C#
                    @"|^\s*(?:async\s+)?" + e + @"\s*\([^)]*\)\s*\{" +                                                // phương thức JS
                    @"|^\s*""" + e + @"""\s*:" +                                                                     // khoá JSON
                    @"|\b" + e + @"\s*:\s*(?:async\s+)?(?:function|\()" +                                              // thuộc tính JS là hàm
                    @"|\bnameof\(" + e + @"\)|^\s*" + e + @"\s*[,=]\s*" );                                            // giá trị enum
                var coO = new List<(string f, int l)>();
                var khai = new List<(string f, int l)>();
                foreach (var f in trich.Select(t => t.file).Distinct())
                {
                    var ls = Dong(f);
                    for (int j = 0; j < ls.Length; j++)
                        if (reT.IsMatch(ls[j]))
                        {
                            coO.Add((f, j + 1));
                            if (reKhai.IsMatch(ls[j])) khai.Add((f, j + 1));
                        }
                }
                if (khai.Count == 0) continue;
                if (khai.Count == 1 && trich.Count(t => t.file == khai[0].f) == 1 && trich.First(t => t.file == khai[0].f).k is [var k1])
                {
                    var d = khai[0].l;
                    if (k1.a <= d && d <= k1.b) moc.Add((khai[0].f, k1.a, k1.a, noi + " ~" + ten));
                    else if (Math.Abs(d - k1.a) <= 40) moc.Add((khai[0].f, k1.a, d, noi + " ~" + ten));
                }
                if (coO.Any(o => Cham(o.f, o.l, o.l))) continue;
                coO = khai;
                var goiY = string.Join(", ", coO.GroupBy(o => o.f).Select(g => $"{Rel(g.Key)}:{string.Join(",", g.Select(o => o.l).Take(6))}{(g.Count() > 6 ? ",…" : "")}"));
                ketQua.Add($"[TEN] {noi}: `{ten}` không nằm trong đoạn trích nào; có ở {goiY}");
                soNghi++;
            }
        }

        // TRONG
        if (tatCa)
            foreach (var t in trich)
                foreach (var k in t.k)
                {
                    var ls = Dong(t.file);
                    if (k.a < 1 || k.a > ls.Length) continue;
                    var s = ls[k.a - 1].Trim();
                    if (s.Length == 0 || Regex.IsMatch(s, @"^[)}\];,]+$"))
                    { ketQua.Add($"[TRONG] {noi}: {t.goc} bắt đầu ở dòng '{s}'"); soNghi++; }
                }
    }
}
if (args.Contains("--moc"))
{
    // Mốc: dòng tài liệu chỉ nêu một route và trích đúng một dòng/khoảng của file khai báo route đó.
    // In (dòng trích → dòng route hiện tại, độ lệch) theo file để thấy lệch theo vùng.
    foreach (var g in moc.GroupBy(x => x.file).OrderBy(g => Rel(g.Key)))
    {
        Console.WriteLine($"== {Rel(g.Key)}");
        foreach (var x in g.OrderBy(x => x.cu).ThenBy(x => x.moi))
            Console.WriteLine($"  {x.cu,5} -> {x.moi,5}  {x.moi - x.cu,+5}  {x.noi}");
    }
    return 0;
}
foreach (var x in ketQua) Console.WriteLine(x);
if (khongGiai.Count > 0)
    Console.WriteLine("\nKhông giải được đường dẫn: " + string.Join(", ", khongGiai.Select(x => $"{x.Key} ({x.Value})")));
Console.WriteLine($"\n{files.Count} file, {tongTrich} trích dẫn có dòng, {routes.Count} route trong code. Nghi lệch: {soNghi}");
foreach (var g in ketQua.GroupBy(x => x[..(x.IndexOf(']') + 1)]).OrderBy(g => g.Key)) Console.WriteLine($"  {g.Key} {g.Count()}");
return 0;
