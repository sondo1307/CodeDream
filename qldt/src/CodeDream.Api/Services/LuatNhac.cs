using System.Globalization;
using System.Text.RegularExpressions;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;

namespace CodeDream.Api.Services;

/// <summary>
/// Luật thuần của nhắc tự động (không chạm DB / mạng): khi nào tới lượt nhắc, kiểm cấu hình, ghép mẫu tin.
/// Xem qldt/docs/nhac-tu-dong.md.
/// </summary>
public static partial class LuatNhac
{
    public const int DoDaiMauToiDa = 1500, SoBaiToiDa = 50;

    /// <summary>
    /// Buổi bắt đầu lúc <paramref name="ngayGio"/> đã tới lượt nhắc chưa: còn chưa bắt đầu, và còn không quá
    /// <paramref name="truocPhut"/> phút. Lượt quét bị lỡ (máy tắt) vẫn nhắc bù miễn buổi chưa bắt đầu.
    /// </summary>
    public static bool ToiLuot(DateTimeOffset ngayGio, DateTimeOffset bayGio, int truocPhut) =>
        ngayGio > bayGio && ngayGio <= bayGio.AddMinutes(truocPhut);

    /// <summary>
    /// Nhiều giờ gửi trước buổi: mốc đang tới lượt là mốc NHỎ NHẤT còn chứa buổi (buổi bắt đầu ≤ bây giờ + mốc); null = chưa mốc nào
    /// hoặc buổi đã bắt đầu. Nhờ vậy mỗi mốc gửi đúng một lần lúc tới lượt, còn buổi tạo sát giờ chỉ nhận tin của mốc gần nhất
    /// (không dồn tin của các mốc xa đã lỡ).
    /// </summary>
    public static int? MocTruocToiLuot(DateTimeOffset ngayGio, DateTimeOffset bayGio, IEnumerable<int> mocs) =>
        ngayGio <= bayGio ? null : mocs.Where(m => ToiLuot(ngayGio, bayGio, m)).Select(m => (int?)m).Min();

    /// <summary>Nhiều giờ gửi sau buổi: mốc LỚN NHẤT đã qua (bây giờ ≥ kết thúc + mốc), trước hạn; null = chưa tới / quá hạn.</summary>
    public static int? MocSauToiLuot(DateTimeOffset ketThuc, DateTimeOffset bayGio, IEnumerable<int> mocs, DateTimeOffset hanGui) =>
        bayGio >= hanGui ? null : mocs.Where(m => ToiLuotSau(ketThuc, bayGio, m, hanGui)).Select(m => (int?)m).Max();

    /// <summary>Nhắc "sau buổi" đã tới lượt: buổi đã kết thúc ít nhất <paramref name="sauPhut"/> phút và chưa quá hạn <paramref name="hanGui"/>.</summary>
    public static bool ToiLuotSau(DateTimeOffset ketThuc, DateTimeOffset bayGio, int sauPhut, DateTimeOffset hanGui) =>
        bayGio >= ketThuc.AddMinutes(sauPhut) && bayGio < hanGui;

    /// <summary>Chuẩn hoá & kiểm cấu hình admin gửi lên (mọi hành động trong <see cref="HanhDongZalo.DanhSach"/>); trả bản sạch hoặc ném 400.</summary>
    public static CauHinhNhacTuDong KiemTra(CauHinhNhacTuDong? vao)
    {
        if (vao is null) throw ApiException.BadRequest("Thiếu cấu hình nhắc tự động");
        var kq = new CauHinhNhacTuDong();
        foreach (var hd in HanhDongZalo.DanhSach)
        {
            CauHinhNhac? c;
            try { c = vao.Lay(hd.Ma); }
            catch (ArgumentOutOfRangeException) { c = null; }
            kq.Dat(hd.Ma, KiemTraMot(c, hd));
        }
        return kq;
    }

    private static CauHinhNhac KiemTraMot(CauHinhNhac? c, MoTaHanhDong hd)
    {
        var macDinh = HanhDongZalo.MacDinh(hd.Ma);
        c ??= macDinh;
        var ten = hd.Ten;
        if (hd.KieuThoiGian == KieuThoiGian.TruocBuoi && (c.TruocPhut < 1 || c.TruocPhut > CauHinhNhac.TruocPhutToiDa))
            throw ApiException.BadRequest($"{ten}: thời gian gửi trước phải từ 1 phút tới {CauHinhNhac.TruocPhutToiDa / 60 / 24} ngày");
        if (hd.KieuThoiGian == KieuThoiGian.SauBuoi && (c.SauPhut < 0 || c.SauPhut >= CauHinhNhac.SauPhutToiDa))
            throw ApiException.BadRequest($"{ten}: thời gian gửi sau buổi phải từ 0 tới dưới {CauHinhNhac.SauPhutToiDa / 60} giờ (hạn gửi đánh giá)");

        // Giờ gửi thêm: cùng giới hạn với giờ chính, bỏ trùng, tối đa SoMocToiDa mốc tính cả giờ chính.
        var mocThem = new List<int>();
        if (hd.KieuThoiGian != KieuThoiGian.NgayLapTuc)
        {
            var chinh = hd.KieuThoiGian == KieuThoiGian.TruocBuoi ? c.TruocPhut : c.SauPhut;
            foreach (var m in c.MocThem ?? [])
            {
                if (hd.KieuThoiGian == KieuThoiGian.TruocBuoi && (m < 1 || m > CauHinhNhac.TruocPhutToiDa))
                    throw ApiException.BadRequest($"{ten}: giờ gửi thêm phải từ 1 phút tới {CauHinhNhac.TruocPhutToiDa / 60 / 24} ngày trước buổi");
                if (hd.KieuThoiGian == KieuThoiGian.SauBuoi && (m < 0 || m >= CauHinhNhac.SauPhutToiDa))
                    throw ApiException.BadRequest($"{ten}: giờ gửi thêm phải từ 0 tới dưới {CauHinhNhac.SauPhutToiDa / 60} giờ sau buổi");
                if (m != chinh && !mocThem.Contains(m)) mocThem.Add(m);
            }
            if (mocThem.Count + 1 > CauHinhNhac.SoMocToiDa)
                throw ApiException.BadRequest($"{ten}: tối đa {CauHinhNhac.SoMocToiDa} giờ gửi");
            mocThem.Sort();
        }

        var guiPh = hd.ChoPhuHuynh && c.GuiPhuHuynh;
        var guiHs = hd.ChoHocSinh && c.GuiHocSinh;
        var mauPh = (c.MauPhuHuynh ?? "").Trim();
        var mauHs = (c.MauHocSinh ?? "").Trim();
        var mauGv = (c.MauGiaoVien ?? "").Trim();
        if (c.Bat && !hd.ChoGiaoVien && !guiPh && !guiHs) throw ApiException.BadRequest($"{ten}: chọn ít nhất một người nhận (phụ huynh / học sinh)");
        // Mẫu trống khi đang tắt thì lấy mẫu mặc định, khỏi bắt admin điền thứ chưa dùng.
        if (c.Bat && guiPh && mauPh == "") throw ApiException.BadRequest($"{ten}: nhập mẫu tin gửi phụ huynh");
        if (c.Bat && guiHs && mauHs == "") throw ApiException.BadRequest($"{ten}: nhập mẫu tin gửi học sinh");
        if (c.Bat && hd.ChoGiaoVien && mauGv == "") throw ApiException.BadRequest($"{ten}: nhập mẫu tin gửi giáo viên");
        if (mauPh.Length > DoDaiMauToiDa || mauHs.Length > DoDaiMauToiDa || mauGv.Length > DoDaiMauToiDa)
            throw ApiException.BadRequest($"{ten}: mẫu tin tối đa {DoDaiMauToiDa} ký tự");
        return new CauHinhNhac
        {
            Bat = c.Bat,
            TruocPhut = hd.KieuThoiGian == KieuThoiGian.TruocBuoi ? c.TruocPhut : macDinh.TruocPhut,
            SauPhut = hd.KieuThoiGian == KieuThoiGian.SauBuoi ? c.SauPhut : macDinh.SauPhut,
            MocThem = mocThem,
            GuiPhuHuynh = hd.ChoPhuHuynh && c.GuiPhuHuynh,
            GuiHocSinh = hd.ChoHocSinh && c.GuiHocSinh,
            MauPhuHuynh = mauPh == "" ? macDinh.MauPhuHuynh : mauPh,
            MauHocSinh = mauHs == "" ? macDinh.MauHocSinh : mauHs,
            MauGiaoVien = mauGv == "" ? macDinh.MauGiaoVien : mauGv,
            BoQuaKhiXong = c.BoQuaKhiXong,
        };
    }

    [GeneratedRegex(@"^[A-Za-z0-9._\-]{1,100}$")]
    private static partial Regex MaBaiHopLe();

    /// <summary>Mã bài web học code: cắt khoảng trắng, bỏ trùng, giữ thứ tự; sai dạng → 400.</summary>
    public static List<string> ChuanHoaMaBai(IEnumerable<string?> ds)
    {
        var kq = new List<string>();
        foreach (var raw in ds)
        {
            var ma = raw?.Trim() ?? "";
            if (ma == "" || kq.Contains(ma)) continue;
            if (!MaBaiHopLe().IsMatch(ma)) throw ApiException.BadRequest($"Mã bài \"{ma}\" không hợp lệ (chỉ chữ, số, dấu . _ -)");
            kq.Add(ma);
        }
        if (kq.Count > SoBaiToiDa) throw ApiException.BadRequest($"Giao tối đa {SoBaiToiDa} bài mỗi buổi");
        return kq;
    }

    [GeneratedRegex(@"\{([a-z_]+)\}")]
    private static partial Regex BienTrongMau();

    /// <summary>Thay {bien} bằng giá trị; biến không biết giữ nguyên để admin thấy mình gõ sai.</summary>
    /// <remarks>
    /// Biến rỗng (vd {danh_xung} khi họ tên đã kèm "Thầy") nuốt luôn một dấu cách đứng trước để không ra "Nhắc:  An".
    /// Giá trị chèn vào (vd nội dung báo cáo GV gõ) giữ nguyên khoảng trắng / tab.
    /// </remarks>
    public static string Ghep(string mau, IReadOnlyDictionary<string, string> bien) =>
        BienTrongMauCoCach().Replace(mau, m => bien.TryGetValue(m.Groups[2].Value, out var v)
            ? (v == "" ? "" : m.Groups[1].Value + v)
            : m.Value).Trim();

    private static readonly string[] TenThu = ["Chủ nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy"];

    /// <summary>Thông tin một buổi học dùng chung cho mọi mẫu tin.</summary>
    public sealed record ThongTinBuoi(
        string HoTenHocSinh, string TenLop, string? MaLop, DateTimeOffset NgayGio, string HinhThuc,
        string? Phong, string? LinkHoc, string? GiaoVien);

    public static Dictionary<string, string> BienBuoi(ThongTinBuoi t)
    {
        var gio = t.NgayGio.ToOffset(Vn.Offset);
        var diaDiem = t.HinhThuc == CodeDream.Shared.Models.HinhThuc.Online
            ? (string.IsNullOrWhiteSpace(t.LinkHoc) ? "" : $" Link học: {t.LinkHoc.Trim()}")
            : (string.IsNullOrWhiteSpace(t.Phong) ? "" : $" Phòng: {t.Phong.Trim()}");
        var hoTen = t.HoTenHocSinh.Trim();
        return new Dictionary<string, string>
        {
            ["hoc_sinh"] = hoTen,
            ["ten"] = hoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? hoTen,
            ["lop"] = t.TenLop,
            ["ma_lop"] = string.IsNullOrWhiteSpace(t.MaLop) ? t.TenLop : t.MaLop,
            ["gio"] = gio.ToString("HH:mm", CultureInfo.InvariantCulture),
            ["ngay"] = gio.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            ["thu"] = TenThu[(int)gio.DayOfWeek],
            ["dia_diem"] = diaDiem,
            ["giao_vien"] = t.GiaoVien ?? "",
        };
    }

    private static readonly string[] TienToXung = ["Thầy", "Cô", "GV", "TG"];

    [GeneratedRegex(@"( ?)\{([a-z_]+)\}")]
    private static partial Regex BienTrongMauCoCach();

    /// <summary>Biến riêng tin gửi giáo viên: {nguoi_nhan}, {danh_xung}, {si_so}.</summary>
    public static void ThemBienGv(Dictionary<string, string> bien, string hoTen, string? danhXung, int siSo)
    {
        bien["nguoi_nhan"] = hoTen;
        // Họ tên đã kèm danh xưng ("Thầy An", "GV Bình") thì không thêm nữa, tránh "Thầy/Cô Thầy An".
        var coSan = TienToXung.Any(t => hoTen.StartsWith(t + " ", StringComparison.OrdinalIgnoreCase));
        bien["danh_xung"] = coSan ? "" : string.IsNullOrWhiteSpace(danhXung) ? "Thầy/Cô" : danhXung.Trim();
        bien["si_so"] = siSo.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Một bài BTVN và trạng thái của học sinh: dung | sai | chua.</summary>
    public sealed record BaiBtvn(string Ma, string? TieuDe, string TrangThai);

    /// <summary>Thêm biến BTVN vào <paramref name="bien"/>. <paramref name="lienKet"/>(mã bài | null) dựng link web học code.</summary>
    public static void ThemBienBtvn(Dictionary<string, string> bien, IReadOnlyList<BaiBtvn> bai, Func<string?, string> lienKet)
    {
        var xong = bai.Count(b => b.TrangThai == "dung");
        var chua = bai.Where(b => b.TrangThai != "dung").ToList();
        bien["da_lam"] = xong.ToString(CultureInfo.InvariantCulture);
        bien["tong_bai"] = bai.Count.ToString(CultureInfo.InvariantCulture);
        bien["con_lai"] = chua.Count.ToString(CultureInfo.InvariantCulture);
        bien["tinh_trang"] = TinhTrangBtvn(xong, bai.Count);
        bien["bai_chua_xong"] = string.Join(", ", chua.Select(b => b.TieuDe ?? b.Ma));
        bien["link_btvn"] = lienKet(chua.FirstOrDefault()?.Ma);
    }

    public static string TinhTrangBtvn(int xong, int tong) =>
        xong <= 0 ? $"chưa làm bài nào ({xong}/{tong})"
        : xong >= tong ? $"đã làm đủ {tong}/{tong} bài"
        : $"đã làm {xong}/{tong} bài";
}
