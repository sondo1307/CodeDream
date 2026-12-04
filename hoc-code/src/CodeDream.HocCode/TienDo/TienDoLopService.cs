using CodeDream.HocCode.HoiDap;
using CodeDream.HocCode.LienKet;
using CodeDream.HocCode.Services;
using CodeDream.HocCode.TroGiang;

namespace CodeDream.HocCode.TienDo;

/// <summary>Tiến độ của một học viên trong lớp: tổng hợp + trạng thái từng bài đã nộp (không kèm code).</summary>
public sealed record TienDoHocVien(
    Guid HocVienId, string HoTen, Guid? UserId,
    int SoDung, int SoSai, int SoLanNop, DateTimeOffset? LanCuoi,
    IReadOnlyDictionary<string, TrangThaiBai> Bai,
    int SoLanPhanTich,                              // tổng số lần bấm "Phân tích lỗi sai" (AI) ở mọi bài
    IReadOnlyDictionary<string, int> PhanTich);     // số lần theo từng bài (bài chưa nộp cũng có thể có)

public sealed record TienDoLop(Guid LopId, string Ten, List<TienDoHocVien> HocVien);

/// <summary>
/// Thầy cô xem quá trình làm bài của học viên lớp mình. Quyền giống phần hỏi đáp:
/// thầy cô chỉ xem lớp đang phụ trách còn mở trên QLĐT; quản trị (admin QLĐT) xem mọi lớp, kể cả lớp đã kết thúc
/// (hỏi QLĐT với ?ca_ket_thuc=1); chỉ học viên QLĐT trả về trong lớp đó.
/// Chỉ tính bài thuộc các chương khoá học của lớp mở cho (<see cref="LopQldt.MucHocCode"/>): học viên học cùng lúc
/// lớp Python và lớp SQL thì tiến độ lớp SQL không cộng bài Python.
/// </summary>
public sealed class TienDoLopService(IQldtClient qldt, BaiNopStore nop, PhienStore phien, BaiHocStore? baiHoc = null)
{
    async Task<LopQldt> LopDuocXemAsync(NguoiDungHienTai nd, Guid lopId, CancellationToken ct)
    {
        if (!nd.LaNguoiDay) throw new LoiHoiDap("Chỉ thầy cô mới dùng được trang này.", 403);
        var ds = await qldt.LopXemDuocAsync(nd, caKetThuc: true, ct: ct);
        return ds.FirstOrDefault(l => l.Id == lopId)
            ?? throw (nd.VaiTro == VaiTroHocCode.QuanTri
                ? new LoiHoiDap("Không tìm thấy lớp này trên QLĐT.", 404)
                : new LoiHoiDap("Bạn không phụ trách lớp này (hoặc lớp đã kết thúc).", 403));
    }

    public async Task<TienDoLop> LopAsync(NguoiDungHienTai nd, Guid lopId, CancellationToken ct = default)
    {
        var lop = await LopDuocXemAsync(nd, lopId, ct);
        var muc = baiHoc is null ? null : QuyenMuc.MoRongNhom(lop.MucHocCode, baiHoc);
        bool CuaLop(string baiId) => muc is null || QuyenMuc.DuocHoc(muc, baiHoc!.Lay(baiId)?.Chuong);
        var hv = (lop.HocVien ?? []).Select(h =>
        {
            IReadOnlyDictionary<string, TrangThaiBai> bai = h.UserId is { } uid
                ? nop.TrangThai(uid).Where(x => CuaLop(x.Key)).ToDictionary() : new Dictionary<string, TrangThaiBai>();
            IReadOnlyDictionary<string, int> pt = h.UserId is { } u2
                ? phien.DemPhanTich(u2.ToString()).Where(x => CuaLop(x.Key)).ToDictionary() : new Dictionary<string, int>();
            return new TienDoHocVien(h.Id, h.HoTen, h.UserId,
                bai.Values.Count(b => b.TrangThai == "dung"),
                bai.Values.Count(b => b.TrangThai == "sai"),
                bai.Values.Sum(b => b.SoLanNop),
                bai.Count == 0 ? null : bai.Values.Max(b => b.LanCuoi),
                bai, pt.Values.Sum(), pt);
        }).OrderBy(h => h.HoTen, StringComparer.Create(new System.Globalization.CultureInfo("vi-VN"), false)).ToList();
        return new TienDoLop(lop.Id, lop.Ten, hv);
    }

    /// <summary>Các lần nộp một bài của một học viên trong lớp (mới nhất trước), có kèm code.</summary>
    public async Task<IReadOnlyList<BaiNop>> LichSuAsync(NguoiDungHienTai nd, Guid lopId, Guid userId, string baiId, CancellationToken ct = default)
    {
        var lop = await LopDuocXemAsync(nd, lopId, ct);
        if (!(lop.HocVien ?? []).Any(h => h.UserId == userId))
            throw new LoiHoiDap("Học viên này không ở trong lớp.", 403);
        return nop.LichSu(userId, baiId);
    }
}
