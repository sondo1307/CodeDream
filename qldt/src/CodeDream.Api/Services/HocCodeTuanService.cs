using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Tiến độ làm bài trên web học code theo tuần (hợp đồng hoc-code POST /api/tich-hop/qldt/tien-do-tuan):
/// bảng tóm tắt của lớp (trang chi tiết lớp), biểu đồ cổng phụ huynh / học sinh, câu ngắn trong tin Zalo "tiến độ".
/// Web học code không trả được thì chỉ báo <c>Loi</c>, không ném.
/// </summary>
public class HocCodeTuanService(AppDb db, HocCodeClient hocCode)
{
    /// <summary>Tóm tắt theo tuần của học viên đang học trong lớp (mọi bài trên web học code).</summary>
    public async Task<TienDoTuanLop> CuaLop(Guid lopId, int soTuan, CancellationToken ct = default)
    {
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId, ct)
            ?? throw ApiException.NotFound("Không tìm thấy lớp");
        var hvIds = await db.GhiDanhs.AsNoTracking()
            .Where(g => g.LopHocId == lopId && g.TrangThai == GhiDanhStatus.DangHoc).Select(g => g.HocVienId).Distinct().ToListAsync(ct);
        var hv = await db.HocViens.AsNoTracking().Where(h => hvIds.Contains(h.Id))
            .OrderBy(h => h.HoTen).ThenBy(h => h.Id).Select(h => new { h.Id, h.HoTen, h.UserId }).ToListAsync(ct);
        var userIds = hv.Select(h => h.UserId).OfType<Guid>().ToList();
        var (kq, loi) = userIds.Count == 0 ? (null, null) : await hocCode.TienDoTheoTuan(userIds, null, soTuan, null, ct);
        return GopLop(lop.Id, lop.Ten, hv.Select(h => (h.Id, h.HoTen, h.UserId)).ToList(), kq, loi);
    }

    /// <summary>
    /// Ghép số liệu hoc-code với danh sách học viên của lớp và cộng cả lớp. <paramref name="kq"/> null (lỗi / không ai có tài khoản)
    /// thì không có tuần nào.
    /// </summary>
    public static TienDoTuanLop GopLop(Guid lopId, string tenLop, IReadOnlyList<(Guid Id, string HoTen, Guid? UserId)> hocVien,
        HocCodeClient.TienDoTuan? kq, string? loi)
    {
        var tuan = kq?.Tuan ?? [];
        var kqLop = new TienDoTuanLop
        {
            LopId = lopId, TenLop = tenLop, Tuan = tuan, Loi = loi,
            TongNop = new int[tuan.Count].ToList(), TongDungMoi = new int[tuan.Count].ToList(), SoHocVienCoNop = new int[tuan.Count].ToList(),
        };
        foreach (var h in hocVien)
        {
            var dong = new TienDoTuanHocSinh { HocVienId = h.Id, HoTen = h.HoTen, CoTaiKhoan = h.UserId is not null };
            if (h.UserId is { } u && kq?.HocSinh.TryGetValue(u, out var ds) == true && ds.Count == tuan.Count)
            {
                dong.SoNop = ds.Select(x => Math.Max(0, x.SoNop)).ToList();
                dong.SoDungMoi = ds.Select(x => Math.Max(0, x.SoDungMoi)).ToList();
                for (var i = 0; i < tuan.Count; i++)
                {
                    kqLop.TongNop[i] += dong.SoNop[i];
                    kqLop.TongDungMoi[i] += dong.SoDungMoi[i];
                    if (dong.SoNop[i] > 0) kqLop.SoHocVienCoNop[i]++;
                }
            }
            kqLop.HocVien.Add(dong);
        }
        return kqLop;
    }

    /// <summary>Biểu đồ theo tuần của một học viên (cổng phụ huynh / học sinh; quyền kiểm tra ở <see cref="CongPhService"/>).</summary>
    public async Task<TienDoTuanCon> CuaHocVien(Guid hvId, int soTuan, CancellationToken ct = default)
    {
        var hv = await db.HocViens.AsNoTracking().Where(h => h.Id == hvId).Select(h => new { h.Id, h.HoTen, h.UserId }).FirstOrDefaultAsync(ct)
            ?? throw ApiException.NotFound("Không tìm thấy học viên");
        var dong = new TienDoTuanHocSinh { HocVienId = hv.Id, HoTen = hv.HoTen, CoTaiKhoan = hv.UserId is not null };
        if (hv.UserId is not { } u) return new TienDoTuanCon { HocSinh = dong };
        var (kq, loi) = await hocCode.TienDoTheoTuan([u], null, soTuan, null, ct);
        if (kq is null) return new TienDoTuanCon { HocSinh = dong, Loi = loi };
        if (kq.HocSinh.TryGetValue(u, out var ds))
        {
            dong.SoNop = ds.Select(x => Math.Max(0, x.SoNop)).ToList();
            dong.SoDungMoi = ds.Select(x => Math.Max(0, x.SoDungMoi)).ToList();
        }
        return new TienDoTuanCon { Tuan = kq.Tuan, HocSinh = dong };
    }

    // ---------- Câu ngắn trong tin Zalo "báo cáo tiến độ" ----------

    /// <summary>Biến trong mẫu tin tiến độ; mẫu không có biến này thì câu được nối xuống cuối tin.</summary>
    public const string BienTienDoTuan = "tien_do_tuan";

    /// <summary>Hỏi hoc-code tối đa chừng này khi gửi tin, quá thì gửi tin không kèm câu theo tuần.</summary>
    public static readonly TimeSpan ChoKhiGuiTin = TimeSpan.FromSeconds(5);

    /// <summary>
    /// "Tuần này {ten} làm đúng N bài mới trên web học code (tuần trước M)." từ hai tuần cuối.
    /// Rỗng khi không có số liệu hoặc hai tuần đều không nộp bài nào (học viên không học trên web học code).
    /// </summary>
    public static string CauTuanNay(string ten, IReadOnlyList<HocCodeClient.TienDoMotTuan>? ds)
    {
        if (ds is not { Count: > 0 }) return "";
        var nay = ds[^1];
        var truoc = ds.Count >= 2 ? ds[^2] : null;
        if (nay.SoNop <= 0 && (truoc?.SoNop ?? 0) <= 0) return "";
        var ai = string.IsNullOrWhiteSpace(ten) ? "con" : ten.Trim();
        var cau = nay.SoDungMoi > 0
            ? $"Tuần này {ai} làm đúng {nay.SoDungMoi} bài mới trên web học code"
            : $"Tuần này {ai} chưa làm đúng bài mới nào trên web học code";
        return cau + (truoc is null ? "." : $" (tuần trước {Math.Max(0, truoc.SoDungMoi)}).");
    }

    /// <summary>
    /// Ghép tin tiến độ: mẫu có biến {tien_do_tuan} thì thay tại chỗ (câu rỗng thì bỏ cả dòng của biến);
    /// mẫu không có biến (mẫu cũ) thì nối câu xuống cuối tin.
    /// </summary>
    public static string GhepTin(string mau, IReadOnlyDictionary<string, string> bien, string cau)
    {
        var the = "{" + BienTienDoTuan + "}";
        var b = new Dictionary<string, string>(bien) { [BienTienDoTuan] = cau };
        if (cau == "") return LuatNhac.Ghep(mau.Replace("\n" + the, ""), b);   // biến rỗng: Ghep bỏ luôn dấu cách đứng trước
        return mau.Contains(the) ? LuatNhac.Ghep(mau, b) : (LuatNhac.Ghep(mau, b) + "\n" + cau).Trim();
    }
}
