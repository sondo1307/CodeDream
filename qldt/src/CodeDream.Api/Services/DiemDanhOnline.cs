using System.Globalization;
using System.Text.RegularExpressions;
using CodeDream.Shared.Models;

namespace CodeDream.Api.Services;

/// <summary>
/// Luật ghi điểm danh từ lớp học online (hoc-online/docs/thiet-ke.md mục 13, A3). Hàm thuần: không đụng DB,
/// để giữ giống hệt bản Python trong QLĐT giả của hoc-online.
/// </summary>
public static class DiemDanhOnline
{
    /// <summary>Yêu cầu hoc-online được gửi (vang chỉ do QLĐT tự tính khi chốt).</summary>
    public const string BoCoPhep = "bo_co_phep";

    public static readonly IReadOnlyList<string> YeuCauHopLe = [DiemDanhStatus.CoMat, DiemDanhStatus.Tre, DiemDanhStatus.CoPhep, BoCoPhep];

    public const string DaGhi = "da_ghi";
    public const string DaXoa = "da_xoa";
    public const string GiuNguyen = "giu_nguyen";
    public const string BoQua = "bo_qua";

    public const string NguoiDaGhi = "nguoi_da_ghi";
    public const string DaVaoLop = "da_vao_lop";
    public const string SomHonDaCo = "som_hon_da_co";
    public const string KhongThuocLop = "khong_thuoc_lop";

    /// <summary>Dòng có ghi chú khớp đúng mẫu của chính trạng thái của nó.</summary>
    public static bool LaCuaLopOnline(string? trangThai, string? ghiChu) => GhiChuLopOnline.La(trangThai, ghiChu);

    /// <summary>Số phút muộn = ⌊(giờ vào − giờ học) / 1 phút⌋ (âm khi vào sớm).</summary>
    public static int PhutMuon(DateTimeOffset gioVao, DateTimeOffset ngayGio) =>
        (int)Math.Floor((gioVao - ngayGio).TotalMinutes);

    /// <summary>Ghi chú chuẩn của trạng thái (tre cần giờ vào để tính phút).</summary>
    public static string GhiChuChuan(string trangThai, DateTimeOffset? gioVao, DateTimeOffset ngayGio) => trangThai switch
    {
        DiemDanhStatus.CoMat => GhiChuLopOnline.CoMat,
        DiemDanhStatus.Tre => GhiChuLopOnline.Muon(PhutMuon(gioVao!.Value, ngayGio)),
        DiemDanhStatus.Vang => GhiChuLopOnline.Vang,
        DiemDanhStatus.CoPhep => GhiChuLopOnline.CoPhep,
        _ => throw new ArgumentException("Trạng thái lạ: " + trangThai),
    };

    /// <summary>Dòng điểm danh đang có (chưa xoá mềm); null = chưa có.</summary>
    public sealed record Dong(string TrangThai, string? GhiChu, DateTimeOffset? GioVao);

    /// <summary>
    /// Kết quả cho một dòng. KetQua = da_ghi thì ghi (TrangThai, GhiChu, GioVao); da_xoa thì xoá hẳn dòng;
    /// giu_nguyen thì không đổi gì.
    /// </summary>
    public sealed record QuyetDinhKq(string KetQua, string? LyDo, string? TrangThai = null, string? GhiChu = null, DateTimeOffset? GioVao = null);

    /// <summary>
    /// Luật ghi từng dòng (bảng ở A3). <paramref name="yeuCau"/> ∈ co_mat|tre|co_phep|bo_co_phep (đã kiểm),
    /// <paramref name="gioVao"/> có với co_mat/tre, <paramref name="h"/> = dòng đang có (null nếu chưa có hoặc đã xoá mềm).
    /// </summary>
    public static QuyetDinhKq QuyetDinh(string yeuCau, DateTimeOffset? gioVao, DateTimeOffset ngayGio, Dong? h)
    {
        var cuaOnline = h is not null && LaCuaLopOnline(h.TrangThai, h.GhiChu);
        if (h is not null && !cuaOnline) return new(GiuNguyen, NguoiDaGhi);

        QuyetDinhKq Ghi(string tt) => tt is DiemDanhStatus.CoMat or DiemDanhStatus.Tre
            ? new(DaGhi, null, tt, GhiChuChuan(tt, gioVao, ngayGio), gioVao)
            : new(DaGhi, null, tt, GhiChuChuan(tt, null, ngayGio), null);

        switch (yeuCau)
        {
            case DiemDanhStatus.CoMat:
            case DiemDanhStatus.Tre:
                if (h is null) return Ghi(yeuCau);
                if (h.TrangThai is DiemDanhStatus.Vang or DiemDanhStatus.CoPhep) return Ghi(yeuCau);
                // h là co_mat/tre của lớp online: chỉ ghi khi giờ vào mới sớm hơn ít nhất 1 giây (giữ giờ vào sớm nhất).
                if (h.GioVao is null || (h.GioVao.Value - gioVao!.Value) >= TimeSpan.FromSeconds(1)) return Ghi(yeuCau);
                return new(GiuNguyen, SomHonDaCo);

            case DiemDanhStatus.CoPhep:
                if (h is null) return Ghi(DiemDanhStatus.CoPhep);
                return h.TrangThai switch
                {
                    DiemDanhStatus.Vang => Ghi(DiemDanhStatus.CoPhep),
                    DiemDanhStatus.CoPhep => new(GiuNguyen, null),
                    _ => new(GiuNguyen, DaVaoLop),
                };

            case BoCoPhep:
                return h?.TrangThai == DiemDanhStatus.CoPhep ? new(DaXoa, null) : new(GiuNguyen, null);

            default:
                throw new ArgumentException("Yêu cầu lạ: " + yeuCau);
        }
    }

    private static readonly Regex MauGio = new(
        @"^[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}(:[0-9]{2}(\.[0-9]+)?)?(Z|[+-][0-9]{2}:[0-9]{2})$");

    /// <summary>Mốc giờ ISO 8601 bắt buộc có độ lệch ("…Z" hoặc "…+07:00"); sai → null.</summary>
    public static DateTimeOffset? DocGio(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim();
        // "+" trong query string bị giải mã thành dấu cách: "2026-11-22T19:30:00 07:00".
        if (s.Length > 6 && s[^6] == ' ') s = s[..^6] + "+" + s[^5..];
        if (!MauGio.IsMatch(s)) return null;
        return DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t) ? t : null;
    }
}
