// Thư viện Robo phiêu lưu cho C#. Máy chủ tự nối file này vào CUỐI code của em khi biên dịch: em không cần
// using hay thêm file gì, chỉ cần tạo Robo ở dòng đầu rồi dùng:
//     var robo = new Robo();
//     robo.di_phai(2);                   int x = robo.doc_bang();
//     if (robo.co_tuong("phai")) ...     robo.mo_cua(x * 2);
// doc_bang() trả về giá trị của bảng: gán vào biến đúng kiểu (int, long, double, string, char, int[], int[][],
// string[], List<int>...). Gán sai kiểu (ví dụ bảng ghi chữ mà gán vào int) thì chương trình dừng và báo lỗi.
// mo_cua(ma) nhận số, chuỗi, mảng/danh sách số, hoặc thẳng giá trị đọc từ bảng.
// Kiểu chơi mới: robo.to_mau("do");  string m = robo.mau_o();   (vẽ tranh)
//     robo.nhac_hop();  robo.dat_hop();  int x = robo.xem_hop();  int n = robo.so_hop();  int c = robo.dang_cam();   (kho hộp)
//     robo.doi();  if (robo.co_quai("phai")) ...   (quái tuần tra)
//     robo.gieo();  robo.tuoi();  robo.thu_hoach();  int k = robo.xem_dat();   (nông trại)
//
// Cách chạy: mỗi lệnh gửi một dòng JSON {"goi","doi","dong"} cho luật chơi qua ống dẫn ROBO_RA, rồi chờ trả lời một dòng
// JSON từ ống dẫn ROBO_VAO ({"tra": giá trị} hoặc {"dung": true}: Robo đã dừng, chương trình thoát luôn).
// File này nằm sau code của học sinh nên không có using: mọi tên đều viết đầy đủ (System.IO...).
#nullable enable

public sealed class Robo
{
    public void di_len(int so_o = 1, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("di_len", RoboKenh.So(so_o), dong);
    public void di_xuong(int so_o = 1, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("di_xuong", RoboKenh.So(so_o), dong);
    public void di_trai(int so_o = 1, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("di_trai", RoboKenh.So(so_o), dong);
    public void di_phai(int so_o = 1, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("di_phai", RoboKenh.So(so_o), dong);
    public void nhat([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("nhat", "", dong);
    public void nhay(string huong, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("nhay", RoboKenh.Chuoi(huong), dong);
    public bool co_tuong(string huong, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("co_tuong", RoboKenh.Chuoi(huong), dong).LayLogic();
    public bool co_bay(string huong, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("co_bay", RoboKenh.Chuoi(huong), dong).LayLogic();
    public bool thay_da_quy([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("thay_da_quy", "", dong).LayLogic();
    public bool den_dich([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("den_dich", "", dong).LayLogic();
    public GiaTri doc_bang([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("doc_bang", "", dong);

    public void mo_cua(int ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.So(ma), dong);
    public void mo_cua(long ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.So(ma), dong);
    public void mo_cua(double ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.SoThuc(ma), dong);
    public void mo_cua(string ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.Chuoi(ma), dong);
    public void mo_cua(char ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.Chuoi(ma.ToString()), dong);
    public void mo_cua(GiaTri ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", ma.Json(), dong);
    public void mo_cua(System.Collections.Generic.IEnumerable<int> ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.Json(ma, dong), dong);
    public void mo_cua(System.Collections.Generic.IEnumerable<long> ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.Json(ma, dong), dong);
    public void mo_cua(System.Collections.Generic.IEnumerable<string> ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.Json(ma, dong), dong);
    public void mo_cua(System.Collections.IEnumerable ma, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mo_cua", RoboKenh.Json(ma, dong), dong);

    // vẽ tranh, kho hộp, quái tuần tra, nông trại
    public void to_mau(string mau, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("to_mau", RoboKenh.Chuoi(mau), dong);
    public string mau_o([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("mau_o", "", dong);
    public void nhac_hop([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("nhac_hop", "", dong);
    public void dat_hop([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("dat_hop", "", dong);
    public int xem_hop([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("xem_hop", "", dong);
    public int so_hop([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("so_hop", "", dong);
    public int dang_cam([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("dang_cam", "", dong);
    public void doi([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("doi", "", dong);
    public bool co_quai(string huong, [System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("co_quai", RoboKenh.Chuoi(huong), dong).LayLogic();
    public void gieo([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("gieo", "", dong);
    public void tuoi([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("tuoi", "", dong);
    public void thu_hoach([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("thu_hoach", "", dong);
    public int xem_dat([System.Runtime.CompilerServices.CallerLineNumber] int dong = 0) => RoboKenh.Goi("xem_dat", "", dong);
}

/// <summary>Giá trị đọc từ bảng: số, chuỗi, mảng số, mảng 2 chiều, mảng chuỗi. Gán vào biến đúng kiểu để dùng.</summary>
public readonly struct GiaTri : System.Collections.Generic.IEnumerable<GiaTri>
{
    internal enum Kieu { Rong, Logic, So, Thuc, Chu, Day }
    internal readonly Kieu kieu;
    internal readonly bool logic;
    internal readonly long so;
    internal readonly double thuc;
    internal readonly string? chu;
    internal readonly GiaTri[]? day;
    internal readonly int dong;   // dòng gọi doc_bang (dùng khi báo lỗi mà không tìm được dòng)

    internal GiaTri(Kieu kieu, int dong, bool logic = false, long so = 0, double thuc = 0, string? chu = null, GiaTri[]? day = null)
    {
        this.kieu = kieu; this.dong = dong; this.logic = logic; this.so = so; this.thuc = thuc; this.chu = chu; this.day = day;
    }

    // ---- đổi sang kiểu của biến
    public static implicit operator int(GiaTri g) { long x = g.LaySo("số nguyên (int)"); if (x < int.MinValue || x > int.MaxValue) g.Sai("số vừa kiểu int (số này quá lớn, dùng long)"); return (int)x; }
    public static implicit operator long(GiaTri g) => g.LaySo("số nguyên (long)");
    public static implicit operator double(GiaTri g) => g.kieu == Kieu.Thuc ? g.thuc : g.LaySo("số (double)");
    public static implicit operator string(GiaTri g) { if (g.kieu != Kieu.Chu) g.Sai("chuỗi (string)"); return g.chu!; }
    public static implicit operator char(GiaTri g) { if (g.kieu != Kieu.Chu || g.chu!.Length != 1) g.Sai("một ký tự (char)"); return g.chu![0]; }
    public static implicit operator bool(GiaTri g) => g.kieu switch
    {
        Kieu.Logic => g.logic, Kieu.So => g.so != 0, Kieu.Thuc => g.thuc != 0, Kieu.Chu => g.chu!.Length > 0,
        Kieu.Day => g.day!.Length > 0, _ => false,
    };
    public static implicit operator int[](GiaTri g) => g.Mang("mảng số (int[])", x => (int)x);
    public static implicit operator long[](GiaTri g) => g.Mang("mảng số (long[])", x => (long)x);
    public static implicit operator double[](GiaTri g) => g.Mang("mảng số (double[])", x => (double)x);
    public static implicit operator string[](GiaTri g) => g.Mang("mảng chuỗi (string[])", x => (string)x);
    public static implicit operator char[](GiaTri g) => g.kieu == Kieu.Chu ? g.chu!.ToCharArray() : g.Mang("mảng ký tự (char[])", x => (char)x);
    public static implicit operator int[][](GiaTri g) => g.Mang("mảng 2 chiều (int[][])", x => (int[])x);
    public static implicit operator long[][](GiaTri g) => g.Mang("mảng 2 chiều (long[][])", x => (long[])x);
    public static implicit operator int[,](GiaTri g)
    {
        int[][] m = g;
        int cot = m.Length == 0 ? 0 : m[0].Length;
        foreach (var h in m) if (h.Length != cot) g.Sai("mảng 2 chiều có các hàng dài bằng nhau (int[,])");
        var kq = new int[m.Length, cot];
        for (int i = 0; i < m.Length; i++) for (int j = 0; j < cot; j++) kq[i, j] = m[i][j];
        return kq;
    }
    public static implicit operator System.Collections.Generic.List<int>(GiaTri g) => new(g.Mang("danh sách số (List<int>)", x => (int)x));
    public static implicit operator System.Collections.Generic.List<long>(GiaTri g) => new(g.Mang("danh sách số (List<long>)", x => (long)x));
    public static implicit operator System.Collections.Generic.List<string>(GiaTri g) => new(g.Mang("danh sách chuỗi (List<string>)", x => (string)x));
    public static implicit operator System.Collections.Generic.List<System.Collections.Generic.List<int>>(GiaTri g) =>
        new(g.Mang("danh sách 2 chiều (List<List<int>>)", x => (System.Collections.Generic.List<int>)x));

    // ---- dùng thẳng (khi khai báo bằng var)
    public int Length => kieu == Kieu.Day ? day!.Length : kieu == Kieu.Chu ? chu!.Length : 0;
    public int Count => Length;
    public GiaTri this[int i]
    {
        get
        {
            if (kieu == Kieu.Chu && i >= 0 && i < chu!.Length) return new GiaTri(Kieu.Chu, dong, chu: chu[i].ToString());
            if (kieu != Kieu.Day && kieu != Kieu.Chu) Sai("mảng (mới lấy được phần tử [" + i + "])");
            if (i < 0 || i >= Length) Sai("mảng đủ dài: chỉ số [" + i + "] nằm ngoài mảng có " + Length + " phần tử");
            return day![i];
        }
    }
    public void Deconstruct(out GiaTri a, out GiaTri b) { CanDai(2); a = day![0]; b = day[1]; }
    public void Deconstruct(out GiaTri a, out GiaTri b, out GiaTri c) { CanDai(3); a = day![0]; b = day[1]; c = day[2]; }
    public System.Collections.Generic.IEnumerator<GiaTri> GetEnumerator()
    {
        if (kieu == Kieu.Chu) { foreach (char c in chu!) yield return new GiaTri(Kieu.Chu, dong, chu: c.ToString()); yield break; }
        if (kieu != Kieu.Day) Sai("mảng hay chuỗi (mới dùng foreach được)");
        foreach (var x in day!) yield return x;
    }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    public static bool operator ==(GiaTri a, GiaTri b) => a.Json() == b.Json();
    public static bool operator !=(GiaTri a, GiaTri b) => !(a == b);
    public static bool operator ==(GiaTri a, string b) => a.kieu == Kieu.Chu && a.chu == b;
    public static bool operator !=(GiaTri a, string b) => !(a == b);
    public static bool operator ==(string b, GiaTri a) => a == b;
    public static bool operator !=(string b, GiaTri a) => !(a == b);
    public static bool operator ==(GiaTri a, char b) => a.kieu == Kieu.Chu && a.chu == b.ToString();
    public static bool operator !=(GiaTri a, char b) => !(a == b);
    public static bool operator ==(GiaTri a, int b) => a.kieu == Kieu.So ? a.so == b : a.kieu == Kieu.Thuc && a.thuc == b;
    public static bool operator !=(GiaTri a, int b) => !(a == b);
    public static bool operator ==(GiaTri a, long b) => a.kieu == Kieu.So ? a.so == b : a.kieu == Kieu.Thuc && a.thuc == b;
    public static bool operator !=(GiaTri a, long b) => !(a == b);
    // "a = " + x ghép chuỗi; x + y cộng hai số (hoặc ghép hai chuỗi). Phép - * / % dùng cách đổi sang int ở trên.
    public static string operator +(string a, GiaTri b) => a + b.ToString();
    public static string operator +(GiaTri a, string b) => a.ToString() + b;
    public static GiaTri operator +(GiaTri a, GiaTri b)
    {
        if (a.kieu == Kieu.Chu && b.kieu == Kieu.Chu) return new GiaTri(Kieu.Chu, a.dong, chu: a.chu + b.chu);
        if (a.kieu == Kieu.Thuc || b.kieu == Kieu.Thuc) return new GiaTri(Kieu.Thuc, a.dong, thuc: (double)a + (double)b);
        return new GiaTri(Kieu.So, a.dong, so: (long)a + (long)b);
    }
    public override bool Equals(object? o) => o is GiaTri g && this == g;
    public override int GetHashCode() => Json().GetHashCode();

    public override string ToString() => kieu switch
    {
        Kieu.Chu => chu!,
        Kieu.Day => "[" + string.Join(", ", System.Linq.Enumerable.Select(day!, x => x.kieu == Kieu.Chu ? "\"" + x.chu + "\"" : x.ToString())) + "]",
        Kieu.Rong => "null",
        _ => Json(),
    };

    // ---- bên trong
    internal bool LayLogic() => kieu == Kieu.Logic ? logic : (bool)this;

    long LaySo(string can)
    {
        if (kieu == Kieu.So) return so;
        if (kieu == Kieu.Thuc && thuc == System.Math.Floor(thuc) && System.Math.Abs(thuc) < 9e15) return (long)thuc;
        if (kieu == Kieu.Thuc) Sai(can + " (bảng ghi số có phần thập phân, em dùng double)");
        Sai(can);
        return 0;
    }

    T[] Mang<T>(string can, System.Func<GiaTri, T> doi)
    {
        if (kieu != Kieu.Day) Sai(can);
        var kq = new T[day!.Length];
        for (int i = 0; i < kq.Length; i++) kq[i] = doi(day[i]);
        return kq;
    }

    void CanDai(int n)
    {
        if (kieu != Kieu.Day) Sai("mảng " + n + " phần tử");
        if (day!.Length != n) Sai("mảng " + n + " phần tử (bảng có " + day.Length + " phần tử)");
    }

    string MoTa() => kieu switch
    {
        Kieu.Chu => "chuỗi \"" + (chu!.Length > 40 ? chu.Substring(0, 40) + "…" : chu) + "\"",
        Kieu.So or Kieu.Thuc => "số " + Json(),
        Kieu.Logic => "giá trị đúng/sai",
        Kieu.Day => "mảng " + (Length > 0 && day![0].kieu == Kieu.Day ? "2 chiều " : "") + (ToString().Length > 40 ? ToString().Substring(0, 40) + "…" : ToString()),
        _ => "giá trị rỗng",
    };

    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    internal void Sai(string can)
    {
        int d = RoboKenh.DongCuaEm() ?? dong;
        RoboKenh.DungVoiLoi($"Giá trị đọc từ bảng là {MoTa()}, không phải {can}. Em xem lại kiểu của biến nhé.", d, 3);
    }

    internal string Json() => kieu switch
    {
        Kieu.Logic => logic ? "true" : "false",
        Kieu.So => so.ToString(System.Globalization.CultureInfo.InvariantCulture),
        Kieu.Thuc => RoboKenh.SoThuc(thuc),
        Kieu.Chu => RoboKenh.Chuoi(chu!),
        Kieu.Day => "[" + string.Join(",", System.Linq.Enumerable.Select(day!, x => x.Json())) + "]",
        _ => "null",
    };

    internal static GiaTri TuJson(System.Text.Json.JsonElement e, int dong) => e.ValueKind switch
    {
        System.Text.Json.JsonValueKind.True => new GiaTri(Kieu.Logic, dong, logic: true),
        System.Text.Json.JsonValueKind.False => new GiaTri(Kieu.Logic, dong, logic: false),
        System.Text.Json.JsonValueKind.String => new GiaTri(Kieu.Chu, dong, chu: e.GetString()),
        System.Text.Json.JsonValueKind.Number => e.TryGetInt64(out long x) ? new GiaTri(Kieu.So, dong, so: x) : new GiaTri(Kieu.Thuc, dong, thuc: e.GetDouble()),
        System.Text.Json.JsonValueKind.Array => new GiaTri(Kieu.Day, dong, day: System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(e.EnumerateArray(), x => TuJson(x, dong)))),
        _ => new GiaTri(Kieu.Rong, dong),
    };
}

/// <summary>Kênh nói chuyện với luật chơi (em không cần dùng trực tiếp).</summary>
internal static class RoboKenh
{
    static System.IO.Stream? ra;
    static System.IO.StreamReader? vao;

    // Chạy trước code của em: lỗi không bắt (chia cho 0, ngoài mảng...) in ra stderr kèm số dòng rồi thoát mã 1.
    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void KhoiDong()
    {
        System.AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            try { System.Console.Out.Flush(); } catch { }
            var loi = e.ExceptionObject as System.Exception;
            var chu = loi == null ? "Lỗi khi chạy." : loi.GetType().FullName + ": " + GiaiThich(loi) + "(" + loi.Message + ")"
                + "\n" + loi.StackTrace;
            try { System.Console.Error.WriteLine(chu); System.Console.Error.Flush(); } catch { }
            System.Environment.Exit(1);
        };
    }

    static string GiaiThich(System.Exception e) => e switch
    {
        System.IndexOutOfRangeException or System.ArgumentOutOfRangeException => "Truy cập ngoài mảng/danh sách. ",
        System.NullReferenceException => "Dùng biến chưa có giá trị (null). ",
        System.FormatException => "Chuỗi không đổi được thành số. ",
        System.OverflowException => "Số quá lớn. ",
        System.Collections.Generic.KeyNotFoundException => "Không có khoá này trong từ điển. ",
        System.InvalidOperationException => "Thao tác không hợp lệ (ví dụ lấy phần tử của danh sách rỗng). ",
        _ => "",
    };

    static void MoOng()
    {
        if (ra != null) return;
        var r = System.Environment.GetEnvironmentVariable("ROBO_RA");
        var v = System.Environment.GetEnvironmentVariable("ROBO_VAO");
        bool coR = int.TryParse(r, out int fr), coV = int.TryParse(v, out int fv);
        if (!coR || !coV)
        {
            System.Console.Error.WriteLine("Chương trình này phải chạy trong trang Robo phiêu lưu (bấm Chạy hoặc Nộp).");
            System.Environment.Exit(2);
        }
        ra = new System.IO.FileStream(new Microsoft.Win32.SafeHandles.SafeFileHandle((nint)fr, false), System.IO.FileAccess.Write, 1);
        vao = new System.IO.StreamReader(new System.IO.FileStream(new Microsoft.Win32.SafeHandles.SafeFileHandle((nint)fv, false), System.IO.FileAccess.Read, 1),
            new System.Text.UTF8Encoding(false), false, 4096);
    }

    internal static GiaTri Goi(string ten, string doi, int dong)
    {
        MoOng();
        System.Console.Out.Flush();
        var dongGui = System.Text.Encoding.UTF8.GetBytes("{\"goi\":\"" + ten + "\",\"doi\":[" + doi + "],\"dong\":" + dong + "}\n");
        string? tl;
        try
        {
            ra!.Write(dongGui, 0, dongGui.Length);
            ra.Flush();
            tl = vao!.ReadLine();
        }
        catch (System.IO.IOException) { tl = null; }
        if (string.IsNullOrWhiteSpace(tl)) Dung();
        System.Text.Json.JsonElement goc;
        try { goc = System.Text.Json.JsonDocument.Parse(tl).RootElement; }
        catch (System.Text.Json.JsonException) { Dung(); return default; }
        if (goc.ValueKind == System.Text.Json.JsonValueKind.Object && goc.TryGetProperty("tra", out var tra)) return GiaTri.TuJson(tra, dong);
        Dung();
        return default;
    }

    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    internal static void Dung()
    {
        try { System.Console.Out.Flush(); } catch { }
        System.Environment.Exit(0);
    }

    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    internal static void DungVoiLoi(string thongBao, int dong, int ma)
    {
        try { System.Console.Out.Flush(); } catch { }
        System.Console.Error.WriteLine(thongBao);
        if (dong > 0) System.Console.Error.WriteLine("   at main.cs:line " + dong);
        System.Console.Error.Flush();
        System.Environment.Exit(ma);
    }

    /// <summary>Dòng code của em đang chạy (bỏ qua các khung của thư viện), null nếu không biết.</summary>
    internal static int? DongCuaEm()
    {
        try
        {
            foreach (var f in new System.Diagnostics.StackTrace(true).GetFrames())
            {
                var t = f.GetMethod()?.DeclaringType;
                while (t?.DeclaringType != null) t = t.DeclaringType;
                if (t == typeof(GiaTri) || t == typeof(RoboKenh) || t == typeof(Robo)) continue;
                if (f.GetFileLineNumber() > 0) return f.GetFileLineNumber();
            }
        }
        catch { }
        return null;
    }

    internal static string So(long x) => x.ToString(System.Globalization.CultureInfo.InvariantCulture);

    internal static string SoThuc(double x)
    {
        if (x == System.Math.Floor(x) && System.Math.Abs(x) < 1e15) return ((long)x).ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (double.IsNaN(x) || double.IsInfinity(x)) return "null";
        return x.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
    }

    internal static string Chuoi(string? s)
    {
        if (s == null) return "null";
        var b = new System.Text.StringBuilder("\"");
        foreach (char c in s)
        {
            if (c == '"' || c == '\\') b.Append('\\').Append(c);
            else if (c == '\n') b.Append("\\n");
            else if (c == '\t') b.Append("\\t");
            else if (c == '\r') b.Append("\\r");
            else if (c < 0x20 || char.IsSurrogate(c)) b.Append("\\u").Append(((int)c).ToString("x4"));
            else b.Append(c);
        }
        return b.Append('"').ToString();
    }

    /// <summary>Mã cửa dạng mảng/danh sách (kể cả mảng lồng nhau) thành JSON.</summary>
    internal static string Json(object? x, int dong) => x switch
    {
        null => "null",
        GiaTri g => g.Json(),
        string s => Chuoi(s),
        char c => Chuoi(c.ToString()),
        bool => KhongDung(dong),
        int or long or short or byte or sbyte or ushort or uint => System.Convert.ToInt64(x).ToString(System.Globalization.CultureInfo.InvariantCulture),
        ulong u => u.ToString(System.Globalization.CultureInfo.InvariantCulture),
        double or float or decimal => SoThuc(System.Convert.ToDouble(x, System.Globalization.CultureInfo.InvariantCulture)),
        System.Collections.IEnumerable e => "[" + string.Join(",", System.Linq.Enumerable.Select(System.Linq.Enumerable.Cast<object?>(e), y => Json(y, dong))) + "]",
        _ => KhongDung(dong),
    };

    static string KhongDung(int dong)
    {
        DungVoiLoi($"Mã cửa phải là số, chuỗi hoặc mảng số, ví dụ robo.mo_cua(12) hay robo.mo_cua(\"ABC\").", dong, 3);
        return "";
    }
}
