namespace CodeDream.Shared;

/// <summary>Một ngày âm lịch. Nhuan = tháng nhuận.</summary>
public readonly record struct NgayAm(int Ngay, int Thang, int Nam, bool Nhuan);

/// <summary>
/// Đổi dương lịch ↔ âm lịch Việt Nam (múi giờ UTC+7), theo thuật toán của Hồ Ngọc Đức
/// (tính điểm sóc và trung khí bằng công thức thiên văn rút gọn).
/// </summary>
public static class LichAm
{
    private const double MuiGioVn = 7.0;
    // JD của 0001-01-01 (lịch Gregory) — DateOnly.DayNumber + hằng này = số ngày Julius.
    private const int JdGoc = 1721426;

    public static int SoNgayJulius(DateOnly d) => d.DayNumber + JdGoc;

    public static DateOnly TuSoNgayJulius(int jd) => DateOnly.FromDayNumber(jd - JdGoc);

    /// <summary>Ngày sóc (trăng mới) thứ k tính từ 1/1/1900, trả về số ngày Julius theo giờ địa phương.</summary>
    private static int NgaySoc(int k, double tz) => (int)Math.Floor(DiemSoc(k) + 0.5 + tz / 24);

    private static double DiemSoc(int k)
    {
        var t = k / 1236.85;
        var t2 = t * t;
        var t3 = t2 * t;
        const double dr = Math.PI / 180;
        var jd1 = 2415020.75933 + 29.53058868 * k + 0.0001178 * t2 - 0.000000155 * t3;
        jd1 += 0.00033 * Math.Sin((166.56 + 132.87 * t - 0.009173 * t2) * dr);
        var m = 359.2242 + 29.10535608 * k - 0.0000333 * t2 - 0.00000347 * t3;
        var mpr = 306.0253 + 385.81691806 * k + 0.0107306 * t2 + 0.00001236 * t3;
        var f = 21.2964 + 390.67050646 * k - 0.0016528 * t2 - 0.00000239 * t3;
        var c1 = (0.1734 - 0.000393 * t) * Math.Sin(m * dr) + 0.0021 * Math.Sin(2 * dr * m);
        c1 = c1 - 0.4068 * Math.Sin(mpr * dr) + 0.0161 * Math.Sin(dr * 2 * mpr);
        c1 -= 0.0004 * Math.Sin(dr * 3 * mpr);
        c1 = c1 + 0.0104 * Math.Sin(dr * 2 * f) - 0.0051 * Math.Sin(dr * (m + mpr));
        c1 = c1 - 0.0074 * Math.Sin(dr * (m - mpr)) + 0.0004 * Math.Sin(dr * (2 * f + m));
        c1 = c1 - 0.0004 * Math.Sin(dr * (2 * f - m)) - 0.0006 * Math.Sin(dr * (2 * f + mpr));
        c1 = c1 + 0.0010 * Math.Sin(dr * (2 * f - mpr)) + 0.0005 * Math.Sin(dr * (2 * mpr + m));
        var deltaT = t < -11
            ? 0.001 + 0.000839 * t + 0.0002261 * t2 - 0.00000845 * t3 - 0.000000081 * t * t3
            : -0.000278 + 0.000265 * t + 0.000262 * t2;
        return jd1 + c1 - deltaT;
    }

    /// <summary>Kinh độ mặt trời (radian, 0..2π) tại thời điểm jdn.</summary>
    private static double KinhDoMatTroi(double jdn)
    {
        var t = (jdn - 2451545.0) / 36525;
        var t2 = t * t;
        const double dr = Math.PI / 180;
        var m = 357.52910 + 35999.05030 * t - 0.0001559 * t2 - 0.00000048 * t * t2;
        var l0 = 280.46645 + 36000.76983 * t + 0.0003032 * t2;
        var dl = (1.914600 - 0.004817 * t - 0.000014 * t2) * Math.Sin(dr * m);
        dl = dl + (0.019993 - 0.000101 * t) * Math.Sin(dr * 2 * m) + 0.000290 * Math.Sin(dr * 3 * m);
        var l = (l0 + dl) * dr;
        return l - Math.PI * 2 * Math.Floor(l / (Math.PI * 2));
    }

    /// <summary>Cung trung khí (0..11) chứa đầu ngày jd theo giờ địa phương.</summary>
    private static int CungMatTroi(int jd, double tz) => (int)Math.Floor(KinhDoMatTroi(jd - 0.5 - tz / 24) / Math.PI * 6);

    /// <summary>Ngày bắt đầu tháng 11 âm (tháng chứa Đông chí) của năm dương nam.</summary>
    private static int ThangMuoiMot(int nam, double tz)
    {
        var off = SoNgayJulius(new DateOnly(nam, 12, 31)) - 2415021;
        var k = (int)Math.Floor(off / 29.530588853);
        var nm = NgaySoc(k, tz);
        return CungMatTroi(nm, tz) >= 9 ? NgaySoc(k - 1, tz) : nm;
    }

    /// <summary>Vị trí tháng nhuận (tính từ tháng 11 âm a11) trong năm có 13 tháng.</summary>
    private static int ViTriThangNhuan(int a11, double tz)
    {
        var k = (int)Math.Floor((a11 - 2415021.076998695) / 29.530588853 + 0.5);
        var i = 1;
        var cung = CungMatTroi(NgaySoc(k + i, tz), tz);
        int truoc;
        do
        {
            truoc = cung;
            i++;
            cung = CungMatTroi(NgaySoc(k + i, tz), tz);
        } while (cung != truoc && i < 14);
        return i - 1;
    }

    /// <summary>Đổi ngày dương sang âm lịch Việt Nam.</summary>
    public static NgayAm TuDuong(DateOnly d, double tz = MuiGioVn)
    {
        var jd = SoNgayJulius(d);
        var k = (int)Math.Floor((jd - 2415021.076998695) / 29.530588853);
        var dauThang = NgaySoc(k + 1, tz);
        if (dauThang > jd) dauThang = NgaySoc(k, tz);
        var a11 = ThangMuoiMot(d.Year, tz);
        var b11 = a11;
        int namAm;
        if (a11 >= dauThang)
        {
            namAm = d.Year;
            a11 = ThangMuoiMot(d.Year - 1, tz);
        }
        else
        {
            namAm = d.Year + 1;
            b11 = ThangMuoiMot(d.Year + 1, tz);
        }
        var ngay = jd - dauThang + 1;
        var lech = (dauThang - a11) / 29;
        var nhuan = false;
        var thang = lech + 11;
        if (b11 - a11 > 365)
        {
            var viTri = ViTriThangNhuan(a11, tz);
            if (lech >= viTri)
            {
                thang = lech + 10;
                nhuan = lech == viTri;
            }
        }
        if (thang > 12) thang -= 12;
        if (thang >= 11 && lech < 4) namAm--;
        return new NgayAm(ngay, thang, namAm, nhuan);
    }

    /// <summary>Đổi ngày âm sang dương. Trả về null nếu ngày âm không tồn tại (vd. tháng nhuận sai).</summary>
    public static DateOnly? TuAm(int ngay, int thang, int nam, bool nhuan = false, double tz = MuiGioVn)
    {
        int a11, b11;
        if (thang < 11)
        {
            a11 = ThangMuoiMot(nam - 1, tz);
            b11 = ThangMuoiMot(nam, tz);
        }
        else
        {
            a11 = ThangMuoiMot(nam, tz);
            b11 = ThangMuoiMot(nam + 1, tz);
        }
        var k = (int)Math.Floor(0.5 + (a11 - 2415021.076998695) / 29.530588853);
        var off = thang - 11;
        if (off < 0) off += 12;
        if (b11 - a11 > 365)
        {
            var viTri = ViTriThangNhuan(a11, tz);
            var thangNhuan = viTri - 2;
            if (thangNhuan < 0) thangNhuan += 12;
            if (nhuan && thang != thangNhuan) return null;
            if (nhuan || off >= viTri) off++;
        }
        else if (nhuan)
        {
            return null;
        }
        var dauThang = NgaySoc(k + off, tz);
        return TuSoNgayJulius(dauThang + ngay - 1);
    }
}

/// <summary>Một ngày lễ/ngày kỷ niệm. NghiLe = ngày nghỉ lễ chính thức (người lao động được nghỉ).</summary>
public sealed record NgayLe(string Ten, bool NghiLe);

/// <summary>Ngày lễ, ngày kỷ niệm ở Việt Nam (cả dương lịch và âm lịch) để hiện trên lịch dạy.</summary>
public static class NgayLeVn
{
    private static readonly Dictionary<(int Thang, int Ngay), NgayLe> Duong = new()
    {
        [(1, 1)] = new("Tết Dương lịch", true),
        [(2, 14)] = new("Valentine", false),
        [(3, 8)] = new("Quốc tế Phụ nữ 8/3", false),
        [(4, 30)] = new("Giải phóng miền Nam 30/4", true),
        [(5, 1)] = new("Quốc tế Lao động 1/5", true),
        [(6, 1)] = new("Quốc tế Thiếu nhi 1/6", false),
        [(9, 2)] = new("Quốc khánh 2/9", true),
        [(10, 20)] = new("Phụ nữ Việt Nam 20/10", false),
        [(11, 20)] = new("Nhà giáo Việt Nam 20/11", false),
        [(12, 24)] = new("Đêm Giáng sinh", false),
        [(12, 25)] = new("Giáng sinh", false),
    };

    // Ngày âm (tháng thường, không tính tháng nhuận).
    private static readonly Dictionary<(int Thang, int Ngay), NgayLe> Am = new()
    {
        [(1, 1)] = new("Tết Nguyên đán (mùng 1)", true),
        [(1, 2)] = new("Tết Nguyên đán (mùng 2)", true),
        [(1, 3)] = new("Tết Nguyên đán (mùng 3)", true),
        [(1, 15)] = new("Rằm tháng Giêng", false),
        [(3, 10)] = new("Giỗ Tổ Hùng Vương", true),
        [(5, 5)] = new("Tết Đoan Ngọ 5/5 âm", false),
        [(7, 15)] = new("Vu Lan 15/7 âm", false),
        [(8, 15)] = new("Trung thu 15/8 âm", false),
        [(12, 23)] = new("Ông Công Ông Táo (23/12 âm)", false),
    };

    private static readonly NgayLe GiaoThua = new("Giao thừa", true);

    /// <summary>Các ngày lễ rơi vào ngày d (ngày nghỉ lễ xếp trước). Rỗng nếu ngày thường.</summary>
    public static IReadOnlyList<NgayLe> Cua(DateOnly d)
    {
        List<NgayLe>? ds = null;
        if (Duong.TryGetValue((d.Month, d.Day), out var le)) (ds ??= []).Add(le);
        var am = LichAm.TuDuong(d);
        if (!am.Nhuan && Am.TryGetValue((am.Thang, am.Ngay), out var leAm)) (ds ??= []).Add(leAm);
        // Giao thừa: ngày cuối tháng Chạp (29 hoặc 30), tức hôm trước mùng 1 Tết.
        if (am.Thang == 12 && !am.Nhuan && am.Ngay >= 29 && LichAm.TuDuong(d.AddDays(1)) is { Ngay: 1, Thang: 1 })
            (ds ??= []).Add(GiaoThua);
        if (ds is null) return [];
        return ds.OrderByDescending(x => x.NghiLe).ToList();
    }

    /// <summary>Ngày lễ của mọi ngày trong [tu, den) — chỉ chứa ngày có lễ.</summary>
    public static Dictionary<DateOnly, IReadOnlyList<NgayLe>> TrongKhoang(DateOnly tu, DateOnly den)
    {
        var kq = new Dictionary<DateOnly, IReadOnlyList<NgayLe>>();
        for (var d = tu; d < den; d = d.AddDays(1))
        {
            var ds = Cua(d);
            if (ds.Count > 0) kq[d] = ds;
        }
        return kq;
    }
}
