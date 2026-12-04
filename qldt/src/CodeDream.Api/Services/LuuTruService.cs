using System.Globalization;
using System.Text;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Kho lưu trữ file kiểu Google Drive: metadata trong bảng tep_luu_tru, nội dung file nằm trên đĩa ở
/// <see cref="AppConfig.LuuTruDir"/> với tên sinh từ id (không bao giờ ghép tên người dùng vào đường dẫn).
/// Xóa = đưa vào thùng rác (khôi phục được); xóa vĩnh viễn mới xóa file trên đĩa.
/// </summary>
public class LuuTruService(AppDb db, AppConfig cfg, ILogger<LuuTruService> log)
{
    private const string KhongThay = "Không tìm thấy file hoặc thư mục";
    private const string KhongThayThuMuc = "Không tìm thấy thư mục";
    private static readonly char[] KyTuCam = ['/', '\\', ':', '*', '?', '"', '<', '>', '|'];
    private static readonly FileExtensionContentTypeProvider LoaiTheoDuoi = new();
    private static readonly StringComparer SoSanhTen = StringComparer.Create(new CultureInfo("vi-VN"), true);

    public long ToiDaMoiFile => cfg.LuuTruToiDaByte;

    /// <summary>Nội dung thư mục (null = gốc), hoặc tìm theo tên trong toàn kho nếu có từ khóa.</summary>
    public async Task<ThuMucLuuTru> DanhSach(Guid? thuMucId, string tim)
    {
        var thuMucs = await CacThuMuc();
        var kq = new ThuMucLuuTru { ToiDaMoiFile = cfg.LuuTruToiDaByte };
        var q = db.TepLuuTrus.AsNoTracking().Where(x => x.VaoThungRacLuc == null);

        if (tim != "")
        {
            var mau = "%" + KhongDau(tim).Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            q = q.Where(x => EF.Functions.ILike(x.TenKhongDau, mau));
        }
        else
        {
            if (thuMucId is { } id)
            {
                if (!thuMucs.ContainsKey(id)) throw ApiException.NotFound(KhongThayThuMuc);
                kq.DuongDan = DuongDan(id, thuMucs);
            }
            q = q.Where(x => x.ThuMucChaId == thuMucId);
        }

        // Xếp lại theo tiếng Việt (collation của DB đẩy "Ảnh" xuống sau "z").
        var ds = (await q.OrderByDescending(x => x.LaThuMuc).ThenBy(x => x.Ten).Take(500).ToListAsync())
            .OrderByDescending(x => x.LaThuMuc).ThenBy(x => x.Ten, SoSanhTen).ToList();
        kq.Muc = await SangDto(ds, thuMucs, tim != "");
        return kq;
    }

    /// <summary>Mọi thư mục còn dùng, kèm đường dẫn, để chọn nơi chuyển tới.</summary>
    public async Task<List<ThuMucChon>> DanhSachThuMuc()
    {
        var thuMucs = await CacThuMuc();
        return thuMucs.Keys
            .Select(id => new ThuMucChon { Id = id, DuongDan = string.Join(" / ", DuongDan(id, thuMucs).Select(d => d.Ten)) })
            .OrderBy(t => t.DuongDan, SoSanhTen)
            .ToList();
    }

    public async Task<List<MucLuuTru>> ThungRac()
    {
        var ds = await db.TepLuuTrus.AsNoTracking()
            .Where(x => x.VaoThungRacLuc != null && x.XoaTheoId == x.Id)
            .OrderByDescending(x => x.VaoThungRacLuc).ToListAsync();
        var thuMucs = await db.TepLuuTrus.AsNoTracking().Where(x => x.LaThuMuc)
            .ToDictionaryAsync(x => x.Id, x => (x.Ten, x.ThuMucChaId));
        return await SangDto(ds, thuMucs, true);
    }

    public async Task<MucLuuTru> TaoThuMuc(TaoThuMucInput input, Guid nguoiId)
    {
        var ten = TenHopLe(input.Ten);
        await KiemTraThuMucCha(input.ThuMucChaId);
        await KiemTraTrungTen(ten, input.ThuMucChaId, null);
        var tm = new TepLuuTru { Ten = ten, TenKhongDau = KhongDau(ten), LaThuMuc = true, ThuMucChaId = input.ThuMucChaId, NguoiTaoId = nguoiId };
        db.TepLuuTrus.Add(tm);
        await db.SaveChangesAsync();
        return (await SangDto([tm], [], false))[0];
    }

    /// <summary>Lưu một file tải lên. Trùng tên trong thư mục thì tự thêm " (1)", " (2)"…</summary>
    public async Task<MucLuuTru> TaiLen(IFormFile file, Guid? thuMucId, Guid nguoiId)
    {
        if (file.Length == 0) throw ApiException.BadRequest($"File \"{file.FileName}\" rỗng");
        if (file.Length > cfg.LuuTruToiDaByte)
            throw ApiException.BadRequest($"File \"{file.FileName}\" vượt quá {cfg.LuuTruToiDaByte / 1024 / 1024} MB");
        // Trình duyệt chỉ gửi tên file, nhưng vẫn cắt phần thư mục phòng client gửi kèm đường dẫn.
        var ten = TenHopLe(Path.GetFileName(file.FileName.Replace('\\', '/')));
        await KiemTraThuMucCha(thuMucId);
        ten = await TenChuaDung(ten, thuMucId);

        var muc = new TepLuuTru
        {
            Ten = ten, TenKhongDau = KhongDau(ten), ThuMucChaId = thuMucId, KichThuoc = file.Length,
            LoaiNoiDung = LoaiNoiDung(ten), NguoiTaoId = nguoiId,
        };
        muc.KhoaLuu = muc.Id.ToString("N");
        var dich = DuongDanTrenDia(muc.KhoaLuu);
        Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
        var tam = dich + ".tai";
        try
        {
            await using (var ra = File.Create(tam))
                await file.CopyToAsync(ra);
            File.Move(tam, dich);
            db.TepLuuTrus.Add(muc);
            await db.SaveChangesAsync();
        }
        catch
        {
            XoaFileTrenDia(tam);
            XoaFileTrenDia(dich);
            throw;
        }
        return (await SangDto([muc], [], false))[0];
    }

    /// <summary>
    /// Mở nội dung file để tải xuống. File trong thùng rác chỉ Admin mở được (<paramref name="choThungRac"/>),
    /// để xem lại trước khi khôi phục; nhân sự khác không tải được file admin đã gỡ.
    /// </summary>
    public async Task<(Stream Noi, TepLuuTru Muc)> MoFile(Guid id, bool choThungRac)
    {
        var muc = await db.TepLuuTrus.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.LaThuMuc && (choThungRac || x.VaoThungRacLuc == null))
            ?? throw ApiException.NotFound("Không tìm thấy file");
        var duong = DuongDanTrenDia(muc.KhoaLuu ?? "");
        if (!File.Exists(duong)) throw ApiException.NotFound("Nội dung file không còn trên máy chủ");
        return (File.OpenRead(duong), muc);
    }

    public async Task<MucLuuTru> DoiTen(Guid id, DoiTenInput input)
    {
        var muc = await DangDung(id);
        var ten = TenHopLe(input.Ten);
        if (ten == muc.Ten) return (await SangDto([muc], [], false))[0];
        await KiemTraTrungTen(ten, muc.ThuMucChaId, id);
        muc.Ten = ten;
        muc.TenKhongDau = KhongDau(ten);
        if (!muc.LaThuMuc) muc.LoaiNoiDung = LoaiNoiDung(ten);
        await db.SaveChangesAsync();
        return (await SangDto([muc], [], false))[0];
    }

    public async Task<MucLuuTru> DiChuyen(Guid id, DiChuyenInput input)
    {
        var muc = await DangDung(id);
        var dich = input.ThuMucChaId;
        if (dich == muc.ThuMucChaId) return (await SangDto([muc], [], false))[0];
        await KiemTraThuMucCha(dich);
        if (muc.LaThuMuc && dich is { } d)
        {
            // Không cho chuyển thư mục vào chính nó hoặc thư mục con của nó.
            var thuMucs = await CacThuMuc();
            if (DuongDan(d, thuMucs).Any(x => x.Id == id))
                throw ApiException.BadRequest("Không thể chuyển thư mục vào chính nó hoặc thư mục con của nó");
        }
        await KiemTraTrungTen(muc.Ten, dich, id);
        muc.ThuMucChaId = dich;
        await db.SaveChangesAsync();
        return (await SangDto([muc], [], false))[0];
    }

    /// <summary>Đưa vào thùng rác; thư mục thì kéo theo mọi mục con.</summary>
    public async Task VaoThungRac(Guid id)
    {
        var muc = await DangDung(id);
        var luc = Vn.Now;
        foreach (var x in await CaNhanh(muc))
        {
            x.VaoThungRacLuc = luc;
            x.XoaTheoId = id;
        }
        await db.SaveChangesAsync();
    }

    /// <summary>Khôi phục cả nhóm đã xóa cùng lúc. Thư mục cũ không còn thì về thư mục gốc; trùng tên thì tự đổi tên.</summary>
    public async Task<MucLuuTru> KhoiPhuc(Guid id)
    {
        var goc = await TrongThungRac(id);
        if (goc.ThuMucChaId is { } cha && !await db.TepLuuTrus.AnyAsync(x => x.Id == cha && x.VaoThungRacLuc == null))
            goc.ThuMucChaId = null;
        goc.Ten = await TenChuaDung(goc.Ten, goc.ThuMucChaId);
        goc.TenKhongDau = KhongDau(goc.Ten);
        foreach (var x in await db.TepLuuTrus.Where(x => x.XoaTheoId == id).ToListAsync())
        {
            x.VaoThungRacLuc = null;
            x.XoaTheoId = null;
        }
        await db.SaveChangesAsync();
        return (await SangDto([goc], [], false))[0];
    }

    /// <summary>Xóa vĩnh viễn một mục trong thùng rác (kèm các mục con đã xóa cùng): bỏ bản ghi và xóa file trên đĩa.</summary>
    public async Task XoaVinhVien(Guid id)
    {
        await TrongThungRac(id);
        var nhom = await db.TepLuuTrus.Where(x => x.XoaTheoId == id).ToListAsync();
        db.TepLuuTrus.RemoveRange(nhom);
        await db.SaveChangesAsync();
        foreach (var x in nhom.Where(x => x.KhoaLuu is not null)) XoaFileTrenDia(DuongDanTrenDia(x.KhoaLuu!));
    }

    // ===== Thao tác của hệ thống (cây thư mục lớp, tự lưu file đánh giá) — xem KhoMayChu =====

    /// <summary>Thư mục còn dùng (không trong thùng rác); null nếu không có.</summary>
    public Task<TepLuuTru?> ThuMucDangDung(Guid id) =>
        db.TepLuuTrus.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.LaThuMuc && x.VaoThungRacLuc == null);

    /// <summary>Các thư mục còn dùng trùng tên (không phân biệt hoa thường) trong một thư mục cha.</summary>
    public async Task<List<TepLuuTru>> ThuMucTheoTen(Guid? chaId, string ten)
    {
        var thap = ChuanHoaTen(ten).ToLower();
        return await db.TepLuuTrus.AsNoTracking()
            .Where(x => x.LaThuMuc && x.VaoThungRacLuc == null && x.ThuMucChaId == chaId && x.Ten.ToLower() == thap)
            .OrderBy(x => x.CreatedAt).ToListAsync();
    }

    /// <summary>Tạo thư mục do hệ thống đặt tên; trùng tên thì tự thêm " (1)", " (2)"…</summary>
    public async Task<TepLuuTru> TaoThuMucHeThong(Guid? chaId, string ten)
    {
        await KiemTraThuMucCha(chaId);
        ten = await TenChuaDung(ChuanHoaTen(ten), chaId, null);
        var tm = new TepLuuTru { Ten = ten, TenKhongDau = KhongDau(ten), LaThuMuc = true, ThuMucChaId = chaId };
        db.TepLuuTrus.Add(tm);
        await db.SaveChangesAsync();
        return tm;
    }

    /// <summary>Đổi tên mục do hệ thống đặt (vd đổi tên lớp); trùng tên trong thư mục thì tự thêm " (1)"…</summary>
    public async Task<TepLuuTru> DoiTenHeThong(Guid id, string ten)
    {
        var muc = await DangDung(id);
        ten = ChuanHoaTen(ten);
        if (ten == muc.Ten) return muc;
        muc.Ten = await TenChuaDung(ten, muc.ThuMucChaId, id);
        muc.TenKhongDau = KhongDau(muc.Ten);
        if (!muc.LaThuMuc) muc.LoaiNoiDung = LoaiNoiDung(muc.Ten);
        await db.SaveChangesAsync();
        return muc;
    }

    /// <summary>
    /// Ghi một file do hệ thống tạo vào thư mục. <paramref name="idCu"/> là file đã ghi lần trước cho cùng nguồn
    /// (vd cùng một đánh giá): còn dùng thì thay nội dung, đặt lại tên và đưa về đúng thư mục; không còn (đã xoá,
    /// trong thùng rác) thì tạo file mới. Trùng tên với file khác thì tự thêm " (1)"…
    /// </summary>
    public async Task<TepLuuTru> GhiFileHeThong(Guid thuMucId, string ten, string? loaiNoiDung, Stream noiDung, Guid? idCu, Guid? nguoiId)
    {
        ten = ChuanHoaTen(ten);
        await KiemTraThuMucCha(thuMucId);
        var muc = idCu is { } c
            ? await db.TepLuuTrus.FirstOrDefaultAsync(x => x.Id == c && !x.LaThuMuc && x.VaoThungRacLuc == null && x.KhoaLuu != null)
            : null;
        var moi = muc is null;
        muc ??= new TepLuuTru { NguoiTaoId = nguoiId };
        muc.KhoaLuu ??= muc.Id.ToString("N");
        muc.Ten = await TenChuaDung(ten, thuMucId, moi ? null : muc.Id);
        muc.TenKhongDau = KhongDau(muc.Ten);
        muc.ThuMucChaId = thuMucId;
        muc.LoaiNoiDung = string.IsNullOrEmpty(loaiNoiDung) ? LoaiNoiDung(muc.Ten) : loaiNoiDung;
        muc.KichThuoc = await GhiNoiDung(muc.KhoaLuu, noiDung, ten);
        if (moi) db.TepLuuTrus.Add(muc);
        try
        {
            await db.SaveChangesAsync();
        }
        catch
        {
            if (moi) XoaFileTrenDia(DuongDanTrenDia(muc.KhoaLuu));
            throw;
        }
        return muc;
    }

    /// <summary>Tên do hệ thống ghép (tên lớp, tên học viên…): thay ký tự cấm bằng "-", bỏ ký tự điều khiển, cắt còn 255 ký tự (giữ đuôi file).</summary>
    public static string ChuanHoaTen(string? ten)
    {
        var sb = new StringBuilder();
        foreach (var ch in (ten ?? "").Normalize(NormalizationForm.FormC))
        {
            if (char.IsControl(ch)) sb.Append(' ');
            else sb.Append(Array.IndexOf(KyTuCam, ch) >= 0 ? '-' : ch);
        }
        var s = string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries)).Trim().TrimEnd('.');
        if (s is "" or "." or "..") s = "Không tên";
        if (s.Length > 200)
        {
            var duoi = Path.GetExtension(s);
            if (duoi.Length > 10) duoi = "";
            s = s[..(200 - duoi.Length)].TrimEnd() + duoi;
        }
        return s;
    }

    /// <summary>Ghi nội dung vào file trên đĩa theo khoá (ghi ra file tạm rồi thay, nên bản cũ còn nguyên nếu ghi lỗi). Trả về số byte.</summary>
    private async Task<long> GhiNoiDung(string khoa, Stream noiDung, string ten)
    {
        var dich = DuongDanTrenDia(khoa);
        Directory.CreateDirectory(Path.GetDirectoryName(dich)!);
        var tam = dich + "." + Guid.NewGuid().ToString("N")[..8] + ".tai";
        try
        {
            long dai;
            await using (var ra = File.Create(tam))
            {
                await noiDung.CopyToAsync(ra);
                dai = ra.Length;
            }
            if (dai == 0) throw ApiException.BadRequest($"File \"{ten}\" rỗng");
            if (dai > cfg.LuuTruToiDaByte) throw ApiException.BadRequest($"File \"{ten}\" vượt quá {cfg.LuuTruToiDaByte / 1024 / 1024} MB");
            File.Move(tam, dich, overwrite: true);
            return dai;
        }
        finally
        {
            XoaFileTrenDia(tam);
        }
    }

    // ===== Hỗ trợ =====

    private async Task<TepLuuTru> DangDung(Guid id) =>
        await db.TepLuuTrus.FirstOrDefaultAsync(x => x.Id == id && x.VaoThungRacLuc == null) ?? throw ApiException.NotFound(KhongThay);

    private async Task<TepLuuTru> TrongThungRac(Guid id) =>
        await db.TepLuuTrus.FirstOrDefaultAsync(x => x.Id == id && x.VaoThungRacLuc != null && x.XoaTheoId == id)
        ?? throw ApiException.NotFound("Không tìm thấy trong thùng rác");

    /// <summary>Mục đó và mọi mục con cháu còn dùng.</summary>
    private async Task<List<TepLuuTru>> CaNhanh(TepLuuTru goc)
    {
        var ds = new List<TepLuuTru> { goc };
        var tang = new List<Guid> { goc.Id };
        while (goc.LaThuMuc && tang.Count > 0)
        {
            var con = await db.TepLuuTrus.Where(x => x.ThuMucChaId != null && tang.Contains(x.ThuMucChaId.Value) && x.VaoThungRacLuc == null).ToListAsync();
            ds.AddRange(con);
            tang = con.Where(x => x.LaThuMuc).Select(x => x.Id).ToList();
        }
        return ds;
    }

    private Task<Dictionary<Guid, (string Ten, Guid? ThuMucChaId)>> CacThuMuc() =>
        db.TepLuuTrus.AsNoTracking().Where(x => x.LaThuMuc && x.VaoThungRacLuc == null)
            .ToDictionaryAsync(x => x.Id, x => (x.Ten, x.ThuMucChaId));

    /// <summary>Chuỗi thư mục từ gốc tới thư mục id (gồm cả nó).</summary>
    private static List<MucDuongDan> DuongDan(Guid id, Dictionary<Guid, (string Ten, Guid? ThuMucChaId)> thuMucs)
    {
        var ds = new List<MucDuongDan>();
        Guid? hienTai = id;
        while (hienTai is { } h && thuMucs.TryGetValue(h, out var tm) && ds.Count < 100)
        {
            ds.Insert(0, new MucDuongDan { Id = h, Ten = tm.Ten });
            hienTai = tm.ThuMucChaId;
        }
        return ds;
    }

    private async Task<List<MucLuuTru>> SangDto(List<TepLuuTru> ds, Dictionary<Guid, (string Ten, Guid? ThuMucChaId)> thuMucs, bool kemNoiChua)
    {
        var nguoiIds = ds.Where(x => x.NguoiTaoId != null).Select(x => x.NguoiTaoId!.Value).Distinct().ToList();
        var tenNguoi = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => nguoiIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.HoTen);
        return ds.Select(x => new MucLuuTru
        {
            Id = x.Id, Ten = x.Ten, LaThuMuc = x.LaThuMuc, ThuMucChaId = x.ThuMucChaId, KichThuoc = x.KichThuoc,
            LoaiNoiDung = x.LoaiNoiDung, CreatedAt = x.CreatedAt, UpdatedAt = x.UpdatedAt, VaoThungRacLuc = x.VaoThungRacLuc,
            TenNguoiTao = x.NguoiTaoId is { } n ? tenNguoi.GetValueOrDefault(n) : null,
            NoiChua = !kemNoiChua ? null
                : x.ThuMucChaId is { } cha ? string.Join(" / ", DuongDan(cha, thuMucs).Select(d => d.Ten)) is { Length: > 0 } s ? s : "(thư mục đã xóa)"
                : "Thư mục gốc",
        }).ToList();
    }

    private async Task KiemTraThuMucCha(Guid? id)
    {
        if (id is { } i && !await db.TepLuuTrus.AnyAsync(x => x.Id == i && x.LaThuMuc && x.VaoThungRacLuc == null))
            throw ApiException.BadRequest(KhongThayThuMuc);
    }

    private async Task KiemTraTrungTen(string ten, Guid? thuMucId, Guid? boQua)
    {
        var thap = ten.ToLower();
        if (await db.TepLuuTrus.AnyAsync(x => x.ThuMucChaId == thuMucId && x.VaoThungRacLuc == null && x.Id != boQua && x.Ten.ToLower() == thap))
            throw ApiException.BadRequest($"Thư mục này đã có mục tên \"{ten}\"");
    }

    /// <summary>"a.pdf" → "a (1).pdf", "a (2).pdf"… nếu tên đã có trong thư mục (không tính mục <paramref name="boQua"/>).</summary>
    private async Task<string> TenChuaDung(string ten, Guid? thuMucId, Guid? boQua = null)
    {
        var daCo = (await db.TepLuuTrus.Where(x => x.ThuMucChaId == thuMucId && x.VaoThungRacLuc == null && x.Id != boQua)
            .Select(x => x.Ten).ToListAsync()).Select(t => t.ToLower()).ToHashSet();
        if (!daCo.Contains(ten.ToLower())) return ten;
        var duoi = Path.GetExtension(ten);
        var than = ten[..^duoi.Length];
        for (var i = 1; ; i++)
        {
            var moi = $"{than} ({i}){duoi}";
            if (!daCo.Contains(moi.ToLower())) return moi.Length <= 255 ? moi : throw ApiException.BadRequest("Tên file quá dài");
        }
    }

    /// <summary>Tên hợp lệ: không rỗng, không chứa / \ : * ? " &lt; &gt; | hoặc ký tự điều khiển, không phải "." hay "..".</summary>
    public static string TenHopLe(string? ten)
    {
        ten = (ten ?? "").Trim();
        if (ten == "") throw ApiException.BadRequest("Tên không được để trống");
        if (ten.Length > 255) throw ApiException.BadRequest("Tên tối đa 255 ký tự");
        if (ten is "." or ".." || ten.IndexOfAny(KyTuCam) >= 0 || ten.Any(char.IsControl))
            throw ApiException.BadRequest("Tên không được chứa các ký tự / \\ : * ? \" < > |");
        return ten.Normalize(NormalizationForm.FormC);
    }

    /// <summary>Viết thường, bỏ dấu tiếng Việt (cả đ) để tìm không cần gõ dấu.</summary>
    public static string KhongDau(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s.ToLowerInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(ch == 'đ' ? 'd' : ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).Trim();
    }

    public static string LoaiTheoTen(string ten) => LoaiNoiDung(ten);

    private static string LoaiNoiDung(string ten) =>
        LoaiTheoDuoi.TryGetContentType(ten, out var loai) ? loai : "application/octet-stream";

    /// <summary>Đường dẫn trên đĩa từ khóa lưu; chặn mọi khóa đi ra ngoài thư mục lưu trữ.</summary>
    private string DuongDanTrenDia(string khoa)
    {
        if (khoa.Length != 32 || !khoa.All(Uri.IsHexDigit)) throw ApiException.NotFound("Không tìm thấy file");
        var goc = Path.GetFullPath(cfg.LuuTruDir);
        var duong = Path.GetFullPath(Path.Combine(goc, khoa[..2], khoa));
        if (!duong.StartsWith(goc + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw ApiException.BadRequest("Đường dẫn không hợp lệ");
        return duong;
    }

    private void XoaFileTrenDia(string duong)
    {
        try
        {
            if (File.Exists(duong)) File.Delete(duong);
        }
        catch (IOException e)
        {
            log.LogWarning(e, "Không xóa được file lưu trữ {Duong}", duong);
        }
    }
}
