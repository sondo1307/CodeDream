using System.Globalization;
using System.Text;
using QRCoder;

namespace CodeDream.Api.Services;

/// <summary>
/// Mã VietQR chuyển khoản (chuẩn EMVCo / NAPAS 247) dựng tại chỗ — không gọi dịch vụ ngoài, số tài khoản không rời máy chủ.
/// Cấu trúc TLV (mã 2 số, độ dài 2 số, giá trị):
/// 00 "01" · 01 "12" (QR động, có số tiền) · 38 {00 A000000727 · 01 {00 BIN, 01 số TK} · 02 QRIBFTTA} · 53 "704" · 54 số tiền ·
/// 58 "VN" · 62 {08 nội dung} · 63 CRC16-CCITT-FALSE (tính trên cả chuỗi kể cả "6304").
/// </summary>
public static class VietQr
{
    public const string GuidNapas = "A000000727";
    public const string DichVuChuyenKhoanTk = "QRIBFTTA";

    /// <summary>Độ dài tối đa nội dung chuyển khoản đưa vào mã (phần còn lại bị cắt).</summary>
    public const int NoiDungToiDa = 50;

    public sealed record NganHang(string Bin, string Ten, string[] BiDanh);

    /// <summary>
    /// Ngân hàng Việt Nam phổ biến → mã BIN NAPAS. BiDanh đã chuẩn hoá (thường, không dấu, chỉ chữ số),
    /// gồm tên trong danh sách chọn ở Hồ sơ (HoSoPage.NganHangs) và tên viết tắt hay gặp.
    /// </summary>
    public static readonly IReadOnlyList<NganHang> DanhSach =
    [
        new("970436", "Vietcombank", ["vietcombank", "vcb", "ngoaithuong", "ngoaithuongvietnam"]),
        new("970415", "VietinBank", ["vietinbank", "ctg", "icb", "congthuong", "congthuongvietnam"]),
        new("970418", "BIDV", ["bidv", "dautuvaphattrien", "dautuphattrien"]),
        new("970405", "Agribank", ["agribank", "vba", "nongnghiep", "nongnghiepvaphattriennongthon"]),
        new("970422", "MBBank", ["mbbank", "mb", "quandoi", "militarybank"]),
        new("970407", "Techcombank", ["techcombank", "tcb", "kythuong"]),
        new("970416", "ACB", ["acb", "achau"]),
        new("970432", "VPBank", ["vpbank", "vpb", "vietnamthinhvuong"]),
        new("970423", "TPBank", ["tpbank", "tpb", "tienphong"]),
        new("970403", "Sacombank", ["sacombank", "stb", "saigonthuongtin"]),
        new("970437", "HDBank", ["hdbank", "hdb", "phattrienthanhphohochiminh"]),
        new("970441", "VIB", ["vib", "quoctevietnam", "quocte"]),
        new("970443", "SHB", ["shb", "saigonhanoi"]),
        new("970426", "MSB", ["msb", "maritimebank", "hanghai"]),
        new("970440", "SeABank", ["seabank", "dongnama"]),
        new("970448", "OCB", ["ocb", "phuongdong"]),
        new("970431", "Eximbank", ["eximbank", "eib", "xuatnhapkhau"]),
        new("970449", "LPBank", ["lpbank", "lpb", "lienvietpostbank", "lienviet", "locphat"]),
        new("970428", "Nam A Bank", ["namabank", "nama", "nab"]),
        new("970409", "Bac A Bank", ["bacabank", "baca", "bab"]),
        new("970425", "ABBANK", ["abbank", "anbinh"]),
        new("970412", "PVcomBank", ["pvcombank", "pvcb", "daichungvietnam", "daichung"]),
        new("970452", "Kienlongbank", ["kienlongbank", "kienlong", "klb"]),
        new("970433", "VietBank", ["vietbank", "vietnamthuongtin"]),
        new("970427", "VietABank", ["vietabank", "vieta", "vab"]),
        new("970438", "BaoViet Bank", ["baovietbank", "baoviet", "bvb"]),
        new("970419", "NCB", ["ncb", "quocdan"]),
        new("970400", "Saigonbank", ["saigonbank", "sgb", "saigoncongthuong"]),
        new("970429", "SCB", ["scb", "saigon"]),
        new("970454", "Viet Capital Bank", ["vietcapitalbank", "bvbank", "banviet", "vccb"]),
        new("970430", "PGBank", ["pgbank", "pgb", "thinhvuongvaphattrien"]),
        new("970408", "GPBank", ["gpbank", "gpb", "daukhitoancau"]),
        new("970414", "MBV", ["mbv", "oceanbank", "daiduong"]),
        new("970406", "Vikki Bank", ["vikkibank", "vikki", "dongabank", "donga", "dab"]),
        new("970421", "VRB", ["vrb", "vietnga"]),
        new("970446", "Co-opBank", ["coopbank", "hoptac"]),
        new("970424", "Shinhan Bank", ["shinhanbank", "shinhan"]),
        new("970457", "Woori Bank", ["wooribank", "woori", "wvn"]),
        new("970458", "UOB", ["uob", "unitedoverseas"]),
        new("970410", "Standard Chartered", ["standardchartered", "scvn"]),
        new("970439", "Public Bank", ["publicbank", "pbvn"]),
        new("970442", "Hong Leong Bank", ["hongleongbank", "hongleong", "hlbvn"]),
        new("970434", "Indovina Bank", ["indovinabank", "indovina", "ivb"]),
        new("458761", "HSBC", ["hsbc"]),
        new("422589", "CIMB", ["cimb"]),
        new("546034", "Cake by VPBank", ["cakebyvpbank", "cake"]),
        new("546035", "Ubank by VPBank", ["ubankbyvpbank", "ubank"]),
        new("963388", "Timo", ["timo", "timobybanviet", "timodigitalbank"]),
    ];

    /// <summary>Thường hoá, bỏ dấu, chỉ giữ chữ số; bỏ chữ "ngân hàng", "TMCP" và "thương mại cổ phần".</summary>
    public static string ChuanHoa(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var sb = new StringBuilder();
        foreach (var c in BoDau(s).ToLowerInvariant())
            if (c is >= 'a' and <= 'z' or >= '0' and <= '9') sb.Append(c);
        return sb.ToString().Replace("nganhang", "").Replace("thuongmaicophan", "").Replace("tmcp", "");
    }

    /// <summary>
    /// Nhận ra ngân hàng từ tên người dùng tự gõ: khớp đúng bí danh → bắt đầu bằng bí danh (≥ 3 ký tự) → chứa bí danh (≥ 5 ký tự);
    /// trong mỗi bước bí danh dài hơn thắng (vd "Cake by VPBank" là Cake chứ không phải VPBank). Không nhận ra → null.
    /// </summary>
    public static NganHang? TimNganHang(string? ten)
    {
        var s = ChuanHoa(ten);
        if (s == "") return null;
        if (s.All(char.IsDigit)) return DanhSach.FirstOrDefault(n => n.Bin == s);
        var cap = DanhSach.SelectMany(n => n.BiDanh.Select(b => (N: n, B: b))).OrderByDescending(x => x.B.Length).ToList();
        foreach (var (n, b) in cap) if (s == b) return n;
        foreach (var (n, b) in cap) if (b.Length >= 3 && s.StartsWith(b, StringComparison.Ordinal)) return n;
        foreach (var (n, b) in cap) if (b.Length >= 5 && s.Contains(b, StringComparison.Ordinal)) return n;
        return null;
    }

    /// <summary>Bỏ dấu tiếng Việt (đ → d), giữ nguyên các ký tự khác.</summary>
    public static string BoDau(string s)
    {
        var tach = s.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(tach.Length);
        foreach (var c in tach)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Nội dung chuyển khoản an toàn cho ngân hàng: không dấu, chỉ chữ số, khoảng trắng và . , - /; gộp khoảng trắng; cắt ≤ 50.</summary>
    public static string NoiDungAnToan(string? s)
    {
        var sb = new StringBuilder();
        foreach (var c in BoDau(s ?? ""))
        {
            if (c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '.' or ',' or '-' or '/') sb.Append(c);
            else if (sb.Length > 0 && sb[^1] != ' ') sb.Append(' ');
        }
        var kq = sb.ToString().Trim();
        return kq.Length > NoiDungToiDa ? kq[..NoiDungToiDa].TrimEnd() : kq;
    }

    /// <summary>Một trường TLV; giá trị quá 99 ký tự là lỗi lập trình.</summary>
    public static string Tlv(string ma, string giaTri)
    {
        if (giaTri.Length > 99) throw new ArgumentException($"Trường {ma} dài quá 99 ký tự", nameof(giaTri));
        return ma + giaTri.Length.ToString("00", CultureInfo.InvariantCulture) + giaTri;
    }

    /// <summary>CRC16-CCITT-FALSE (đa thức 0x1021, khởi tạo 0xFFFF, không đảo, không XOR cuối) trên các byte ASCII.</summary>
    public static ushort Crc16(string s)
    {
        ushort crc = 0xFFFF;
        foreach (var b in Encoding.ASCII.GetBytes(s))
        {
            crc ^= (ushort)(b << 8);
            for (var i = 0; i < 8; i++)
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
        }
        return crc;
    }

    /// <summary>
    /// Chuỗi VietQR chuyển khoản tới tài khoản <paramref name="soTaiKhoan"/> của ngân hàng <paramref name="bin"/>,
    /// số tiền (đồng, &gt; 0, làm tròn) và nội dung điền sẵn. Người quét bằng app ngân hàng không phải nhập gì.
    /// </summary>
    public static string TaoChuoi(string bin, string soTaiKhoan, decimal soTien, string? noiDung)
    {
        if (string.IsNullOrWhiteSpace(bin) || !bin.All(char.IsDigit)) throw new ArgumentException("Mã BIN không hợp lệ", nameof(bin));
        if (string.IsNullOrWhiteSpace(soTaiKhoan) || soTaiKhoan.Length > 19 || !soTaiKhoan.All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("Số tài khoản không hợp lệ", nameof(soTaiKhoan));
        var tien = Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
        if (tien <= 0) throw new ArgumentException("Số tiền phải lớn hơn 0", nameof(soTien));
        var tienStr = tien.ToString("0", CultureInfo.InvariantCulture);
        if (tienStr.Length > 13) throw new ArgumentException("Số tiền quá lớn", nameof(soTien));

        var nguoiNhan = Tlv("00", GuidNapas)
            + Tlv("01", Tlv("00", bin) + Tlv("01", soTaiKhoan))
            + Tlv("02", DichVuChuyenKhoanTk);
        var sb = new StringBuilder()
            .Append(Tlv("00", "01"))
            .Append(Tlv("01", "12"))
            .Append(Tlv("38", nguoiNhan))
            .Append(Tlv("53", "704"))
            .Append(Tlv("54", tienStr))
            .Append(Tlv("58", "VN"));
        var nd = NoiDungAnToan(noiDung);
        if (nd != "") sb.Append(Tlv("62", Tlv("08", nd)));
        sb.Append("6304");
        var s = sb.ToString();
        return s + Crc16(s).ToString("X4", CultureInfo.InvariantCulture);
    }

    /// <summary>Tách chuỗi TLV thành (mã, giá trị) theo thứ tự — dùng để kiểm tra / đối chiếu.</summary>
    public static List<(string Ma, string GiaTri)> TachTlv(string s)
    {
        var kq = new List<(string, string)>();
        var i = 0;
        while (i < s.Length)
        {
            if (i + 4 > s.Length) throw new FormatException("TLV cụt");
            var ma = s.Substring(i, 2);
            var dai = int.Parse(s.AsSpan(i + 2, 2), CultureInfo.InvariantCulture);
            if (i + 4 + dai > s.Length) throw new FormatException($"Trường {ma} vượt quá độ dài chuỗi");
            kq.Add((ma, s.Substring(i + 4, dai)));
            i += 4 + dai;
        }
        return kq;
    }

    /// <summary>Ảnh PNG (data URL) của mã QR, mức sửa lỗi M, có viền trắng.</summary>
    public static string AnhPng(string chuoi, int pixelMoiO = 8)
    {
        using var gen = new QRCodeGenerator();
        using var data = gen.CreateQrCode(chuoi, QRCodeGenerator.ECCLevel.M);
        var png = new PngByteQRCode(data).GetGraphic(pixelMoiO);
        return "data:image/png;base64," + Convert.ToBase64String(png);
    }
}
