using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class KhoaHocService(AppDb db)
{
    public async Task<KhoaHoc> Tao(TaoKhoaHocInput input)
    {
        var kh = new KhoaHoc
        {
            Ten = input.Ten, Mon = input.Mon, CapDo = input.CapDo,
            SoBuoi = input.SoBuoi, HocPhi = input.HocPhi, MoTa = input.MoTa, KichHoat = true, Mau = MauHopLe(input.Mau),
        };
        await GanThongTinTuVan(kh, input.TuoiMin, input.TuoiMax, input.KhoaTienQuyetId, input.DiemTestToiThieu);
        db.KhoaHocs.Add(kh);
        await db.SaveChangesAsync();
        return kh;
    }

    public async Task<KhoaHoc> LayTheoId(Guid id) =>
        (await db.KhoaHocs.AsNoTracking().Include(x => x.LopHocs).FirstOrDefaultAsync(x => x.Id == id)
        ?? throw ApiException.NotFound("Không tìm thấy khóa học")).KemTomTatKhung();

    /// <summary>Khung chương trình của khoá (rỗng = chưa thiết kế).</summary>
    public async Task<List<ModuleKhung>> LayKhung(Guid id) =>
        (await db.KhoaHocs.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.KhungChuongTrinh }).FirstOrDefaultAsync()
        ?? throw ApiException.NotFound("Không tìm thấy khóa học")).KhungChuongTrinh ?? [];

    public async Task<(List<KhoaHoc> Ds, long Tong)> DanhSach(string tuKhoa, PhanTrang p)
    {
        var q = db.KhoaHocs.AsNoTracking();
        if (tuKhoa != "")
        {
            var kw = $"%{tuKhoa}%";
            q = q.Where(x => EF.Functions.ILike(x.Ten, kw) || EF.Functions.ILike(x.Mon!, kw));
        }
        var tong = await q.LongCountAsync();
        var ds = await q.OrderByDescending(x => x.CreatedAt).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        foreach (var k in ds) k.KemTomTatKhung();
        return (ds, tong);
    }

    public async Task<KhoaHoc> CapNhat(Guid id, CapNhatKhoaHocInput input)
    {
        var kh = await db.KhoaHocs.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy khóa học");
        if (input.Ten is not null) kh.Ten = input.Ten;
        if (input.Mon is not null) kh.Mon = input.Mon;
        if (input.CapDo is not null) kh.CapDo = input.CapDo;
        if (input.SoBuoi is not null) kh.SoBuoi = input.SoBuoi.Value;
        if (input.HocPhi is not null) kh.HocPhi = input.HocPhi.Value;
        if (input.MoTa is not null) kh.MoTa = input.MoTa;
        if (input.KichHoat is not null) kh.KichHoat = input.KichHoat;
        if (input.Mau is not null) kh.Mau = MauHopLe(input.Mau);
        if (input.CoThongTinTuVan)
            await GanThongTinTuVan(kh, input.TuoiMin, input.TuoiMax, input.KhoaTienQuyetId, input.DiemTestToiThieu);
        await db.SaveChangesAsync();
        return await LayTheoId(id);
    }

    /// <summary>Lưu cả khung chương trình (thay thế toàn bộ). Danh sách rỗng = chưa thiết kế.</summary>
    public async Task<List<ModuleKhung>> LuuKhungChuongTrinh(Guid id, List<ModuleKhung?>? modules)
    {
        var kh = await db.KhoaHocs.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy khóa học");
        kh.KhungChuongTrinh = ChuanKhung(modules ?? []);
        await db.SaveChangesAsync();
        return kh.KhungChuongTrinh ?? [];
    }

    private const int ModuleToiDa = 30, BuoiToiDa = 300;

    /// <summary>
    /// Cắt khoảng trắng, bỏ dòng trống, kiểm tra độ dài, số giờ và link (chỉ http/https để hiện thành liên kết an toàn).
    /// Lỗi ghi vị trí như trên màn soạn: "Module i" theo thứ tự module, "Buổi n" đánh số liên tục qua mọi module (kể cả dòng trống).
    /// </summary>
    private static List<ModuleKhung>? ChuanKhung(List<ModuleKhung?> modules)
    {
        if (modules.Count > ModuleToiDa) throw ApiException.BadRequest($"Tối đa {ModuleToiDa} module");
        var kq = new List<ModuleKhung>();
        var tongBuoi = 0;
        var stt = 0;
        for (var i = 0; i < modules.Count; i++)
        {
            var m = modules[i];
            if (m is null) continue;
            var buoi = new List<BuoiKhung>();
            foreach (var b in m.Buoi ?? [])
            {
                if (b is null) continue;
                stt++;
                if (string.IsNullOrWhiteSpace(b.Ten)) continue;
                var noi = $"Module {i + 1}, buổi {stt}";
                if (b.SoGio is < 0 or > 24) throw ApiException.BadRequest($"{noi}: số giờ từ 0 đến 24");
                buoi.Add(new BuoiKhung
                {
                    Ten = Chu(b.Ten, 300, noi + ": tên")!, KetQua = Chu(b.KetQua, 1000, noi + ": kết quả"),
                    SoGio = Math.Round(b.SoGio, 2), LoaiBai = Chu(b.LoaiBai, 100, noi + ": loại bài"),
                    TaiLieu = Link(b.TaiLieu, noi),
                });
            }
            if (string.IsNullOrWhiteSpace(m.Ten) && buoi.Count == 0) continue;
            tongBuoi += buoi.Count;
            if (tongBuoi > BuoiToiDa) throw ApiException.BadRequest($"Tối đa {BuoiToiDa} buổi trong khung chương trình");
            kq.Add(new ModuleKhung
            {
                Ten = Chu(m.Ten, 300, $"Module {i + 1}: tên") ?? $"Module {i + 1}",
                KetQua = Chu(m.KetQua, 1000, $"Module {i + 1}: kết quả"),
                TaiLieu = Link(m.TaiLieu, $"Module {i + 1}"),
                Buoi = buoi,
            });
        }
        return kq.Count == 0 ? null : kq;
    }

    private static string? Chu(string? s, int toiDa, string noi)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        s = s.Trim();
        if (s.Length > toiDa) throw ApiException.BadRequest($"{noi} dài quá {toiDa} ký tự");
        return s;
    }

    private static string? Link(string? s, string noi)
    {
        s = Chu(s, 1000, noi + ": link tài liệu");
        if (s is null) return null;
        if (!Uri.TryCreate(s, UriKind.Absolute, out var u) || u.Scheme is not ("http" or "https"))
            throw ApiException.BadRequest($"{noi}: link tài liệu phải bắt đầu bằng http:// hoặc https://");
        return s;
    }

    /// <summary>Gán nhóm trường dùng cho tư vấn tuyển sinh, kiểm tra hợp lệ.</summary>
    private async Task GanThongTinTuVan(KhoaHoc kh, int? tuoiMin, int? tuoiMax, string? tienQuyet, int? diem)
    {
        if (tuoiMin is < 0 or > 100 || tuoiMax is < 0 or > 100) throw ApiException.BadRequest("Tuổi từ 0 đến 100");
        if (tuoiMin is { } a && tuoiMax is { } b && a > b) throw ApiException.BadRequest("Tuổi nhỏ nhất phải ≤ tuổi lớn nhất");
        if (diem is < 0 or > 100) throw ApiException.BadRequest("Điểm test tối thiểu từ 0 đến 100");

        Guid? tq = null;
        if (!string.IsNullOrWhiteSpace(tienQuyet))
        {
            if (!Guid.TryParse(tienQuyet, out var id)) throw ApiException.BadRequest("Khoá tiên quyết không hợp lệ");
            if (id == kh.Id) throw ApiException.BadRequest("Khoá tiên quyết không được là chính khoá này");
            if (await db.KhoaHocs.AnyAsync(x => x.Id == id))
            {
                await KiemTraVongTienQuyet(kh.Id, id);
                tq = id;
            }
            // Giữ nguyên tiên quyết cũ nhưng khoá đó đã bị xoá: bỏ liên kết thay vì chặn lưu.
            else if (id != kh.KhoaTienQuyetId) throw ApiException.BadRequest("Không tìm thấy khoá tiên quyết");
        }

        kh.TuoiMin = tuoiMin;
        kh.TuoiMax = tuoiMax;
        kh.KhoaTienQuyetId = tq;
        kh.DiemTestToiThieu = diem;
    }

    /// <summary>Đi ngược chuỗi tiên quyết từ khoá mới chọn; gặp lại chính khoá đang sửa là vòng lặp (A→B→A).</summary>
    private async Task KiemTraVongTienQuyet(Guid khoaId, Guid tienQuyetId)
    {
        var daQua = new HashSet<Guid> { tienQuyetId };
        Guid? hienTai = tienQuyetId;
        for (var i = 0; i < 100 && hienTai is { } cur; i++)
        {
            hienTai = await db.KhoaHocs.AsNoTracking().Where(x => x.Id == cur).Select(x => x.KhoaTienQuyetId).FirstOrDefaultAsync();
            if (hienTai is not { } tiep) return;
            if (tiep == khoaId) throw ApiException.BadRequest("Khoá tiên quyết tạo vòng lặp (khoá kia đang cần khoá này trước)");
            if (!daQua.Add(tiep)) return; // dữ liệu cũ đã có vòng không chứa khoá này
        }
    }

    private static string? MauHopLe(string? mau)
    {
        if (string.IsNullOrEmpty(mau)) return null;
        return System.Text.RegularExpressions.Regex.IsMatch(mau, "^#[0-9a-fA-F]{6}$")
            ? mau.ToLowerInvariant()
            : throw ApiException.BadRequest("Màu không hợp lệ (dạng #RRGGBB)");
    }

    public async Task Xoa(Guid id)
    {
        var kh = await db.KhoaHocs.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy khóa học");
        db.KhoaHocs.Remove(kh);
        // Xoá mềm nên FK ON DELETE SET NULL không chạy: tự bỏ liên kết tiên quyết ở các khoá đang trỏ tới khoá này.
        var khoaCon = await db.KhoaHocs.Where(x => x.KhoaTienQuyetId == id).ToListAsync();
        foreach (var con in khoaCon) con.KhoaTienQuyetId = null;
        await db.SaveChangesAsync();
    }
}
