using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Liên kết Zalo Official Account của trung tâm:
/// <list type="bullet">
/// <item>Admin nhập App ID/Secret của ứng dụng Zalo for Developers rồi bấm Kết nối (OAuth v4 + PKCE) để lấy token OA.</item>
/// <item>Phụ huynh liên kết bằng cách nhắn mã một lần (CD-XXXXXX) vào OA; webhook ghi lại Zalo user id.</item>
/// <item>Thông báo gửi phụ huynh (vắng, nhắc phí, tiến độ…) được gửi kèm qua tin tư vấn OA theo loại đã bật.</item>
/// </list>
/// Tin tư vấn chỉ gửi được khi phụ huynh đã tương tác với OA trong thời hạn Zalo cho phép; ngoài hạn
/// cần chuyển sang ZNS (tin mẫu, tính phí) — lỗi được lưu trong <see cref="ZaloTinNhan"/>.
/// </summary>
public partial class ZaloService(AppDb db, IHttpClientFactory httpFactory, AppConfig cfg, ILogger<ZaloService> log)
{
    private const string OauthUrl = "https://oauth.zaloapp.com/v4/oa";
    /// <summary>Gốc Open API của Zalo; ZALO_OPENAPI_URL chỉ để chạy thử với máy chủ giả (không gửi tin thật).</summary>
    private static readonly string OpenApi =
        Environment.GetEnvironmentVariable("ZALO_OPENAPI_URL") is { Length: > 0 } u ? u.TrimEnd('/') : "https://openapi.zalo.me";
    private const string TienToMa = "CD-";
    private static readonly TimeSpan HanMa = TimeSpan.FromDays(7);
    private static readonly SemaphoreSlim KhoaLamMoi = new(1, 1);
    private static DateTimeOffset _lanThuLayOa = DateTimeOffset.MinValue;

    // ---------- Cấu hình & trạng thái ----------

    public async Task<ZaloTrangThai> TrangThai(HttpContext c)
    {
        var ch = await DocCauHinh();
        // OA kết nối từ bản cũ đọc sai trường getoa nên chưa có OA ID: lấy lại một lần.
        if (!string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloRefreshToken)) && string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloOaId))
            && Vn.Now - _lanThuLayOa > TimeSpan.FromHours(1))
        {
            _lanThuLayOa = Vn.Now; // getoa lỗi thì không gọi lại mỗi lần mở trang
            await CapNhatThongTinOa();
            ch = await DocCauHinh();
        }
        var oaId = ch.GetValueOrDefault(CauHinhMa.ZaloOaId);
        var soLk = await db.PhuHuynhs.CountAsync(p => p.ZaloUserId != null);
        var soPh = await db.PhuHuynhs.CountAsync();
        var soHs = await db.HocViens.CountAsync(h => h.ZaloUserId != null);
        var soGv = await db.NguoiDungs.CountAsync(u => u.ZaloUserId != null);
        return new ZaloTrangThai
        {
            AppId = ch.GetValueOrDefault(CauHinhMa.ZaloAppId),
            CoAppSecret = !string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloAppSecret)),
            CoOaSecret = !string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloOaSecret)),
            DaKetNoi = !string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloRefreshToken)),
            OaId = ch.GetValueOrDefault(CauHinhMa.ZaloOaId),
            OaTen = ch.GetValueOrDefault(CauHinhMa.ZaloOaTen),
            LinkQuanTam = string.IsNullOrEmpty(oaId) ? null : $"https://zalo.me/{oaId}",
            TokenHetHan = DateTimeOffset.TryParse(ch.GetValueOrDefault(CauHinhMa.ZaloHetHan), out var h) ? h.ToOffset(Vn.Offset) : null,
            CallbackUrl = GocApi(c) + "/api/v1/zalo/callback",
            WebhookUrl = GocApi(c) + "/api/v1/zalo/webhook",
            SoPhuHuynhLienKet = soLk,
            SoPhuHuynh = soPh,
            SoHocSinhLienKet = soHs,
            SoGiaoVienLienKet = soGv,
        };
    }

    public async Task LuuCauHinh(ZaloCauHinhInput input)
    {
        if (input.AppId is not null)
        {
            var id = input.AppId.Trim();
            if (id != "" && !id.All(char.IsAsciiDigit)) throw ApiException.BadRequest("App ID chỉ gồm chữ số");
            await DatCauHinh(CauHinhMa.ZaloAppId, id);
        }
        if (!string.IsNullOrWhiteSpace(input.AppSecret)) await DatCauHinh(CauHinhMa.ZaloAppSecret, input.AppSecret.Trim());
        if (!string.IsNullOrWhiteSpace(input.OaSecret)) await DatCauHinh(CauHinhMa.ZaloOaSecret, input.OaSecret.Trim());
        await db.SaveChangesAsync();
    }

    /// <summary>Tạo link cấp quyền OA (PKCE). State và code_verifier lưu tạm trong cấu hình.</summary>
    public async Task<string> TaoLinkKetNoi(HttpContext c, string? quayVe)
    {
        var ch = await DocCauHinh();
        var appId = ch.GetValueOrDefault(CauHinhMa.ZaloAppId);
        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloAppSecret)))
            throw ApiException.BadRequest("Nhập App ID và App Secret trước khi kết nối");
        if (quayVe is not null && !(Uri.TryCreate(quayVe, UriKind.Absolute, out var u) && u.Scheme is "http" or "https"))
            throw ApiException.BadRequest("Trang quay về không hợp lệ");

        var verifier = Base64Url(RandomNumberGenerator.GetBytes(32));
        var challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
        var state = Base64Url(RandomNumberGenerator.GetBytes(16));
        var pkce = new JsonObject { ["state"] = state, ["verifier"] = verifier, ["quay_ve"] = quayVe, ["luc"] = Vn.Now.ToString("O") };
        await DatCauHinh(CauHinhMa.ZaloPkce, pkce.ToJsonString());
        await db.SaveChangesAsync();

        var redirect = GocApi(c) + "/api/v1/zalo/callback";
        return $"{OauthUrl}/permission?app_id={Uri.EscapeDataString(appId)}&redirect_uri={Uri.EscapeDataString(redirect)}" +
               $"&code_challenge={challenge}&state={state}";
    }

    /// <summary>Zalo chuyển trình duyệt về đây kèm code; đổi lấy token rồi trả về trang web cần quay lại.</summary>
    public async Task<string> XuLyCallback(string code, string state)
    {
        var ch = await DocCauHinh();
        var pkce = JsonNode.Parse(ch.GetValueOrDefault(CauHinhMa.ZaloPkce) ?? "{}");
        var quayVe = pkce?["quay_ve"]?.GetValue<string>();
        string Ve(string ketQua, string? msg = null)
        {
            if (string.IsNullOrEmpty(quayVe)) return "";
            var sep = quayVe.Contains('?') ? '&' : '?';
            return $"{quayVe}{sep}zalo={ketQua}" + (msg is null ? "" : "&msg=" + Uri.EscapeDataString(msg));
        }

        if (pkce?["state"]?.GetValue<string>() is not { } st || st != state) return Ve("loi", "Phiên kết nối không hợp lệ hoặc đã hết hạn, thử lại");
        if (string.IsNullOrEmpty(code)) return Ve("loi", "Zalo không trả mã cấp quyền");

        try
        {
            var tk = await GoiToken(ch, new()
            {
                ["code"] = code, ["app_id"] = ch[CauHinhMa.ZaloAppId], ["grant_type"] = "authorization_code",
                ["code_verifier"] = pkce["verifier"]!.GetValue<string>(),
            });
            await LuuToken(tk);
            await DatCauHinh(CauHinhMa.ZaloPkce, "");
            await db.SaveChangesAsync();
            await CapNhatThongTinOa();
            return Ve("ok");
        }
        catch (ApiException e)
        {
            return Ve("loi", e.Message);
        }
    }

    public async Task NgatKetNoi()
    {
        foreach (var ma in new[] { CauHinhMa.ZaloAccessToken, CauHinhMa.ZaloRefreshToken, CauHinhMa.ZaloHetHan, CauHinhMa.ZaloOaId, CauHinhMa.ZaloOaTen })
            await DatCauHinh(ma, "");
        await db.SaveChangesAsync();
    }

    /// <summary>Xóa toàn bộ cấu hình Zalo (app, secret, token); liên kết của phụ huynh vẫn giữ.</summary>
    public async Task XoaCauHinh()
    {
        foreach (var ch in await db.CauHinhs.Where(x => x.Ma.StartsWith("zalo_")).ToListAsync()) db.CauHinhs.Remove(ch);
        await db.SaveChangesAsync();
    }

    // ---------- Liên kết phụ huynh ----------

    public async Task<(List<ZaloPhuHuynh> Ds, long Tong)> DanhSachPhuHuynh(string tim, string lienKet, PhanTrang p)
    {
        var q = db.PhuHuynhs.AsNoTracking();
        if (lienKet == "co") q = q.Where(x => x.ZaloUserId != null);
        else if (lienKet == "chua") q = q.Where(x => x.ZaloUserId == null);
        if (tim != "")
        {
            var mau = "%" + tim.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            q = q.Where(x => EF.Functions.ILike(x.HoTen, mau) || EF.Functions.ILike(x.SoDienThoai ?? "", mau)
                || x.HocViens!.Any(h => EF.Functions.ILike(h.HoTen, mau)));
        }
        var tong = await q.LongCountAsync();
        var ds = await q.OrderByDescending(x => x.ZaloUserId != null).ThenBy(x => x.HoTen).Skip(p.Offset).Take(p.KichThuoc)
            .Select(x => new ZaloPhuHuynh
            {
                Id = x.Id, HoTen = x.HoTen, SoDienThoai = x.SoDienThoai, QuanHe = x.QuanHe,
                HocViens = x.HocViens!.Select(h => h.HoTen).ToList(),
                DaLienKet = x.ZaloUserId != null, LienKetLuc = x.ZaloLienKetLuc,
                MaLienKet = x.ZaloMaHetHan > Vn.Now ? x.ZaloMaLienKet : null,
                MaHetHan = x.ZaloMaHetHan > Vn.Now ? x.ZaloMaHetHan : null,
            }).ToListAsync();
        return (ds, tong);
    }

    public async Task<ZaloMaLienKet> TaoMaLienKet(Guid phuHuynhId)
    {
        var ph = await db.PhuHuynhs.FirstOrDefaultAsync(x => x.Id == phuHuynhId) ?? throw ApiException.NotFound("Không tìm thấy phụ huynh");
        var ma = await MaMoi();
        ph.ZaloMaLienKet = ma;
        ph.ZaloMaHetHan = Vn.Now.Add(HanMa);
        await db.SaveChangesAsync();
        var oa = (await DocCauHinh()).GetValueOrDefault(CauHinhMa.ZaloOaTen);
        var tenOa = string.IsNullOrEmpty(oa) ? "Zalo OA của trung tâm" : $"Zalo OA \"{oa}\"";
        return new ZaloMaLienKet
        {
            Ma = ma, HetHan = ph.ZaloMaHetHan.Value, OaTen = oa,
            HuongDan = $"Để nhận thông báo học tập của con qua Zalo, phụ huynh vui lòng quan tâm {tenOa} và nhắn mã {ma} (hiệu lực 7 ngày).",
        };
    }

    private async Task<bool> MaDaDung(string ma) =>
        await db.PhuHuynhs.AnyAsync(x => x.ZaloMaLienKet == ma) || await db.HocViens.AnyAsync(x => x.ZaloMaLienKet == ma)
        || await db.NguoiDungs.AnyAsync(x => x.ZaloMaLienKet == ma);

    private async Task<string> MaMoi()
    {
        // Bảng chữ không có 0/O/1/I để đọc qua điện thoại không nhầm.
        const string ChuCai = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        string ma;
        do ma = TienToMa + new string(RandomNumberGenerator.GetItems<char>(ChuCai, 6));
        while (await MaDaDung(ma));
        return ma;
    }

    // ---------- Liên kết học sinh (để nhắc lịch học, BTVN thẳng cho em) ----------

    public async Task<(List<ZaloHocSinh> Ds, long Tong)> DanhSachHocSinh(string tim, string lienKet, PhanTrang p)
    {
        var q = db.HocViens.AsNoTracking().Where(x => x.TrangThai == HocVienStatus.DangHoc || x.ZaloUserId != null);
        if (lienKet == "co") q = q.Where(x => x.ZaloUserId != null);
        else if (lienKet == "chua") q = q.Where(x => x.ZaloUserId == null);
        if (tim != "")
        {
            var mau = "%" + tim.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            q = q.Where(x => EF.Functions.ILike(x.HoTen, mau) || EF.Functions.ILike(x.SoDienThoai ?? "", mau)
                || EF.Functions.ILike(x.TaiKhoanHocCode ?? "", mau));
        }
        var tong = await q.LongCountAsync();
        var ds = await q.OrderByDescending(x => x.ZaloUserId != null).ThenBy(x => x.HoTen).Skip(p.Offset).Take(p.KichThuoc)
            .Select(x => new ZaloHocSinh
            {
                Id = x.Id, HoTen = x.HoTen, SoDienThoai = x.SoDienThoai, TaiKhoanHocCode = x.TaiKhoanHocCode,
                PhuHuynhs = x.PhuHuynhs!.Select(p => p.HoTen).ToList(),
                DaLienKet = x.ZaloUserId != null, LienKetLuc = x.ZaloLienKetLuc,
                MaLienKet = x.ZaloMaHetHan > Vn.Now ? x.ZaloMaLienKet : null,
                MaHetHan = x.ZaloMaHetHan > Vn.Now ? x.ZaloMaHetHan : null,
            }).ToListAsync();
        return (ds, tong);
    }

    public async Task<ZaloMaLienKet> TaoMaLienKetHocSinh(Guid hocVienId)
    {
        var hv = await db.HocViens.FirstOrDefaultAsync(x => x.Id == hocVienId) ?? throw ApiException.NotFound("Không tìm thấy học viên");
        hv.ZaloMaLienKet = await MaMoi();
        hv.ZaloMaHetHan = Vn.Now.Add(HanMa);
        await db.SaveChangesAsync();
        var oa = (await DocCauHinh()).GetValueOrDefault(CauHinhMa.ZaloOaTen);
        var tenOa = string.IsNullOrEmpty(oa) ? "Zalo OA của trung tâm" : $"Zalo OA \"{oa}\"";
        return new ZaloMaLienKet
        {
            Ma = hv.ZaloMaLienKet, HetHan = hv.ZaloMaHetHan.Value, OaTen = oa,
            HuongDan = $"Để nhận nhắc lịch học và bài tập về nhà qua Zalo, em {hv.HoTen} vui lòng quan tâm {tenOa} và nhắn mã {hv.ZaloMaLienKet} (hiệu lực 7 ngày).",
        };
    }

    /// <summary>
    /// Bảng liên kết gộp, lấy học sinh làm gốc: mỗi em kèm bố, mẹ (và phụ huynh khác). Học sinh đang học, hoặc đã có ai liên kết.
    /// lienKet: "co" = có ít nhất một người đã liên kết, "chua" = chưa ai, "thieu" = còn người (em / bố / mẹ đã có hồ sơ) chưa liên kết.
    /// </summary>
    public async Task<(List<ZaloLienKetHocSinh> Ds, long Tong)> DanhSachLienKet(string tim, string lienKet, PhanTrang p)
    {
        var q = db.HocViens.AsNoTracking()
            .Where(x => x.TrangThai == HocVienStatus.DangHoc || x.ZaloUserId != null || x.PhuHuynhs!.Any(ph => ph.ZaloUserId != null));
        if (lienKet == "co") q = q.Where(x => x.ZaloUserId != null || x.PhuHuynhs!.Any(ph => ph.ZaloUserId != null));
        else if (lienKet == "chua") q = q.Where(x => x.ZaloUserId == null && x.PhuHuynhs!.All(ph => ph.ZaloUserId == null));
        else if (lienKet == "thieu") q = q.Where(x => x.ZaloUserId == null || x.PhuHuynhs!.Any(ph => ph.ZaloUserId == null));
        if (tim != "")
        {
            var mau = "%" + tim.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            q = q.Where(x => EF.Functions.ILike(x.HoTen, mau) || EF.Functions.ILike(x.SoDienThoai ?? "", mau)
                || EF.Functions.ILike(x.TaiKhoanHocCode ?? "", mau)
                || x.PhuHuynhs!.Any(ph => EF.Functions.ILike(ph.HoTen, mau) || EF.Functions.ILike(ph.SoDienThoai ?? "", mau)));
        }
        var tong = await q.LongCountAsync();
        var bayGio = Vn.Now;
        var rows = await q.OrderBy(x => x.HoTen).Skip(p.Offset).Take(p.KichThuoc)
            .Select(x => new
            {
                x.Id, x.HoTen, x.SoDienThoai, x.TaiKhoanHocCode, x.ZaloUserId, x.ZaloLienKetLuc, x.ZaloMaLienKet, x.ZaloMaHetHan,
                Lop = x.GhiDanhs!.Where(g => g.TrangThai == GhiDanhStatus.DangHoc).Select(g => g.LopHoc!.MaLop ?? g.LopHoc.Ten).ToList(),
                Ph = x.PhuHuynhs!.Select(ph => new ZaloNguoiNhan
                {
                    Id = ph.Id, Loai = "phu_huynh", HoTen = ph.HoTen, SoDienThoai = ph.SoDienThoai, QuanHe = ph.QuanHe,
                    DaLienKet = ph.ZaloUserId != null, LienKetLuc = ph.ZaloLienKetLuc,
                    MaLienKet = ph.ZaloMaHetHan > bayGio ? ph.ZaloMaLienKet : null,
                    MaHetHan = ph.ZaloMaHetHan > bayGio ? ph.ZaloMaHetHan : null,
                }).ToList(),
            }).ToListAsync();
        var ds = rows.Select(r =>
        {
            var bo = r.Ph.FirstOrDefault(x => x.QuanHe == "bo");
            var me = r.Ph.FirstOrDefault(x => x.QuanHe == "me");
            return new ZaloLienKetHocSinh
            {
                HocVienId = r.Id, HoTen = r.HoTen, TaiKhoanHocCode = r.TaiKhoanHocCode, Lop = r.Lop,
                HocSinh = new ZaloNguoiNhan
                {
                    Id = r.Id, Loai = "hoc_sinh", HoTen = r.HoTen, SoDienThoai = r.SoDienThoai,
                    DaLienKet = r.ZaloUserId != null, LienKetLuc = r.ZaloLienKetLuc,
                    MaLienKet = r.ZaloMaHetHan > bayGio ? r.ZaloMaLienKet : null,
                    MaHetHan = r.ZaloMaHetHan > bayGio ? r.ZaloMaHetHan : null,
                },
                Bo = bo, Me = me,
                Khac = r.Ph.Where(x => x != bo && x != me).OrderBy(x => x.HoTen).ToList(),
            };
        }).ToList();
        return (ds, tong);
    }

    public async Task GuiThuHocSinh(Guid hocVienId, string? noiDung)
    {
        if (string.IsNullOrWhiteSpace(noiDung)) throw ApiException.BadRequest("Nhập nội dung tin nhắn");
        if (noiDung.Length > 2000) throw ApiException.BadRequest("Tin nhắn tối đa 2000 ký tự");
        var hv = await db.HocViens.AsNoTracking().FirstOrDefaultAsync(x => x.Id == hocVienId) ?? throw ApiException.NotFound("Không tìm thấy học viên");
        if (hv.ZaloUserId is null) throw ApiException.BadRequest("Học sinh chưa liên kết Zalo");
        if (!await GuiTin(hv.ZaloUserId, noiDung.Trim(), null, LoaiThongBao.Chung, hv.Id))
            throw ApiException.BadRequest("Zalo từ chối tin: " + _loiCuoi);
    }

    // ---------- Liên kết giáo viên / trợ giảng (nhắc lịch dạy, nhắc đánh giá cuối buổi) ----------

    private IQueryable<NguoiDung> NguoiDay() => db.NguoiDungs.AsNoTracking()
        .Where(u => u.TrangThai == UserStatus.Active && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang));

    public async Task<(List<ZaloGiaoVien> Ds, long Tong)> DanhSachGiaoVien(string tim, string lienKet, PhanTrang p)
    {
        var q = NguoiDay();
        if (lienKet == "co") q = q.Where(x => x.ZaloUserId != null);
        else if (lienKet is "chua" or "thieu") q = q.Where(x => x.ZaloUserId == null);
        if (tim != "")
        {
            var mau = "%" + tim.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            q = q.Where(x => EF.Functions.ILike(x.HoTen, mau) || EF.Functions.ILike(x.SoDienThoai ?? "", mau));
        }
        var tong = await q.LongCountAsync();
        var bayGio = Vn.Now;
        var ds = await q.OrderBy(x => x.HoTen).Skip(p.Offset).Take(p.KichThuoc)
            .Select(x => new ZaloGiaoVien
            {
                Id = x.Id, Loai = "giao_vien", HoTen = x.HoTen, SoDienThoai = x.SoDienThoai, QuanHe = x.DanhXung,
                VaiTro = x.VaiTros!.Any(v => v.Ma == Roles.GiaoVien) ? "Giáo viên" : "Trợ giảng",
                DaLienKet = x.ZaloUserId != null, LienKetLuc = x.ZaloLienKetLuc,
                MaLienKet = x.ZaloMaHetHan > bayGio ? x.ZaloMaLienKet : null,
                MaHetHan = x.ZaloMaHetHan > bayGio ? x.ZaloMaHetHan : null,
            }).ToListAsync();
        // Lớp đang dạy (GV chính / trợ giảng) để dễ nhận ra.
        var ids = ds.Select(x => x.Id).ToList();
        var lop = await db.LopHocs.AsNoTracking()
            .Where(l => l.TrangThai == LopStatus.DangHoc && ((l.GiaoVienId != null && ids.Contains(l.GiaoVienId.Value)) || (l.TroGiangId != null && ids.Contains(l.TroGiangId.Value))))
            .Select(l => new { l.GiaoVienId, l.TroGiangId, Ten = l.MaLop ?? l.Ten }).ToListAsync();
        foreach (var g in ds)
            g.Lop = lop.Where(l => l.GiaoVienId == g.Id || l.TroGiangId == g.Id).Select(l => l.Ten).Distinct().Order().ToList();
        return (ds, tong);
    }

    public async Task<ZaloMaLienKet> TaoMaLienKetGiaoVien(Guid nguoiDungId)
    {
        if (!await NguoiDay().AnyAsync(x => x.Id == nguoiDungId)) throw ApiException.NotFound("Không tìm thấy giáo viên / trợ giảng đang làm");
        var u = await db.NguoiDungs.FirstAsync(x => x.Id == nguoiDungId);
        u.ZaloMaLienKet = await MaMoi();
        u.ZaloMaHetHan = Vn.Now.Add(HanMa);
        await db.SaveChangesAsync();
        var oa = (await DocCauHinh()).GetValueOrDefault(CauHinhMa.ZaloOaTen);
        var tenOa = string.IsNullOrEmpty(oa) ? "Zalo OA của trung tâm" : $"Zalo OA \"{oa}\"";
        return new ZaloMaLienKet
        {
            Ma = u.ZaloMaLienKet, HetHan = u.ZaloMaHetHan.Value, OaTen = oa,
            HuongDan = $"Để nhận nhắc lịch dạy và nhắc đánh giá học sinh qua Zalo, {u.DanhXung ?? "thầy/cô"} {u.HoTen} vui lòng quan tâm {tenOa} và nhắn mã {u.ZaloMaLienKet} (hiệu lực 7 ngày).",
        };
    }

    public async Task HuyLienKetGiaoVien(Guid nguoiDungId)
    {
        var u = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == nguoiDungId) ?? throw ApiException.NotFound("Không tìm thấy người dùng");
        u.ZaloUserId = null;
        u.ZaloLienKetLuc = null;
        await db.SaveChangesAsync();
    }

    public async Task GuiThuGiaoVien(Guid nguoiDungId, string? noiDung)
    {
        if (string.IsNullOrWhiteSpace(noiDung)) throw ApiException.BadRequest("Nhập nội dung tin nhắn");
        if (noiDung.Length > 2000) throw ApiException.BadRequest("Tin nhắn tối đa 2000 ký tự");
        var u = await db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == nguoiDungId) ?? throw ApiException.NotFound("Không tìm thấy người dùng");
        if (u.ZaloUserId is null) throw ApiException.BadRequest("Giáo viên chưa liên kết Zalo");
        if (!await GuiTin(u.ZaloUserId, noiDung.Trim(), null, LoaiThongBao.Chung, nguoiDungId: u.Id))
            throw ApiException.BadRequest("Zalo từ chối tin: " + _loiCuoi);
    }

    public async Task HuyLienKetHocSinh(Guid hocVienId)
    {
        var hv = await db.HocViens.FirstOrDefaultAsync(x => x.Id == hocVienId) ?? throw ApiException.NotFound("Không tìm thấy học viên");
        hv.ZaloUserId = null;
        hv.ZaloLienKetLuc = null;
        await db.SaveChangesAsync();
    }

    public async Task HuyLienKet(Guid phuHuynhId)
    {
        var ph = await db.PhuHuynhs.FirstOrDefaultAsync(x => x.Id == phuHuynhId) ?? throw ApiException.NotFound("Không tìm thấy phụ huynh");
        ph.ZaloUserId = null;
        ph.ZaloLienKetLuc = null;
        await db.SaveChangesAsync();
    }

    public async Task<(List<ZaloTinNhanDong> Ds, long Tong)> LichSuTin(PhanTrang p)
    {
        var q = db.ZaloTinNhans.AsNoTracking();
        var tong = await q.LongCountAsync();
        var rows = await q.OrderByDescending(x => x.CreatedAt).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        var phIds = rows.Where(r => r.PhuHuynhId != null).Select(r => r.PhuHuynhId!.Value).Distinct().ToList();
        var ten = await db.PhuHuynhs.IgnoreQueryFilters().AsNoTracking().Where(x => phIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.HoTen);
        var hvIds = rows.Where(r => r.HocVienId != null).Select(r => r.HocVienId!.Value).Distinct().ToList();
        var tenHs = await db.HocViens.IgnoreQueryFilters().AsNoTracking().Where(x => hvIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.HoTen);
        var gvIds = rows.Where(r => r.NguoiDungId != null).Select(r => r.NguoiDungId!.Value).Distinct().ToList();
        var tenGv = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(x => gvIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.HoTen);
        return (rows.Select(r => new ZaloTinNhanDong
        {
            Id = r.Id, CreatedAt = r.CreatedAt, Loai = r.Loai, NoiDung = r.NoiDung, ThanhCong = r.ThanhCong, Loi = r.Loi,
            PhuHuynh = r.PhuHuynhId is { } id ? ten.GetValueOrDefault(id) : null,
            HocSinh = r.HocVienId is { } hid ? tenHs.GetValueOrDefault(hid) : null,
            GiaoVien = r.NguoiDungId is { } gid ? tenGv.GetValueOrDefault(gid) : null,
        }).ToList(), tong);
    }

    // ---------- Gửi tin ----------

    public async Task GuiThu(Guid phuHuynhId, string? noiDung)
    {
        if (string.IsNullOrWhiteSpace(noiDung)) throw ApiException.BadRequest("Nhập nội dung tin nhắn");
        if (noiDung.Length > 2000) throw ApiException.BadRequest("Tin nhắn tối đa 2000 ký tự");
        var ph = await db.PhuHuynhs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == phuHuynhId) ?? throw ApiException.NotFound("Không tìm thấy phụ huynh");
        if (ph.ZaloUserId is null) throw ApiException.BadRequest("Phụ huynh chưa liên kết Zalo");
        if (!await GuiTin(ph.ZaloUserId, noiDung.Trim(), ph.Id, LoaiThongBao.Chung))
            throw ApiException.BadRequest("Zalo từ chối tin: " + (await db.ZaloTinNhans.AsNoTracking().OrderByDescending(x => x.CreatedAt).Select(x => x.Loi).FirstOrDefaultAsync()));
    }

    /// <summary>OA đã kết nối (có refresh token) chưa.</summary>
    public async Task<bool> DaKetNoi() =>
        !string.IsNullOrEmpty((await DocCauHinh()).GetValueOrDefault(CauHinhMa.ZaloRefreshToken));

    /// <summary>Lấy được access token (làm mới nếu cần) không; null = được, ngược lại là lỗi (OA bị thu hồi quyền, Zalo / mạng lỗi).</summary>
    public async Task<string?> KiemTraToken()
    {
        try
        {
            await LayAccessToken();
            return null;
        }
        catch (Exception e) when (e is ApiException or HttpRequestException or TaskCanceledException)
        {
            return e.Message;
        }
    }

    /// <summary>
    /// Gửi một tin tới Zalo user id đã liên kết (của phụ huynh hoặc học sinh), dùng cho nhắc tự động. Không ném lỗi; luôn ghi lịch sử.
    /// TamThoi = lỗi phía token / mạng (không phải Zalo từ chối người nhận), nên thử lại sau.
    /// </summary>
    public async Task<(bool Ok, string? Loi, bool TamThoi)> GuiTinToi(string zaloUserId, string text, Guid? phuHuynhId, Guid? hocVienId, string loai,
        Guid? nguoiDungId = null)
    {
        try
        {
            var ok = await GuiTin(zaloUserId, text, phuHuynhId, loai, hocVienId, nguoiDungId);
            return (ok, ok ? null : _loiCuoi, !ok && _loiTamThoi);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning(e, "Không gửi được Zalo tới {User}", zaloUserId);
            return (false, e.Message, true);
        }
    }

    private string? _loiCuoi;
    private bool _loiTamThoi;

    /// <summary>Tin tư vấn (message/cs) tới một Zalo user id; luôn ghi lịch sử.</summary>
    private async Task<bool> GuiTin(string zaloUserId, string text, Guid? phuHuynhId, string loai, Guid? hocVienId = null, Guid? nguoiDungId = null)
    {
        string? loi = null;
        _loiTamThoi = false;
        try
        {
            var token = await LayAccessToken();
            var body = new JsonObject
            {
                ["recipient"] = new JsonObject { ["user_id"] = zaloUserId },
                ["message"] = new JsonObject { ["text"] = text.Length > 2000 ? text[..2000] : text },
            };
            using var req = new HttpRequestMessage(HttpMethod.Post, $"{OpenApi}/v3.0/oa/message/cs")
            {
                Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
            };
            req.Headers.Add("access_token", token);
            var res = await DocJson(await Http().SendAsync(req));
            loi = LoiZalo(res);
        }
        catch (ApiException e) { loi = e.Message; _loiTamThoi = true; }
        catch (HttpRequestException e) { loi = "Không gọi được Zalo: " + e.Message; _loiTamThoi = true; }
        catch (TaskCanceledException) { loi = "Zalo không phản hồi (hết thời gian chờ)"; _loiTamThoi = true; }

        db.ZaloTinNhans.Add(new ZaloTinNhan
        {
            PhuHuynhId = phuHuynhId, HocVienId = hocVienId, NguoiDungId = nguoiDungId, ZaloUserId = zaloUserId, Loai = loai, NoiDung = text,
            ThanhCong = loi is null, Loi = loi,
        });
        await db.SaveChangesAsync();
        _loiCuoi = loi;
        if (loi is not null) log.LogWarning("Zalo gửi lỗi tới {User}: {Loi}", zaloUserId, loi);
        return loi is null;
    }

    // ---------- Webhook ----------

    [GeneratedRegex(@"CD-?([A-Z0-9]{6})\b", RegexOptions.IgnoreCase)]
    private static partial Regex MaTrongTin();

    /// <summary>
    /// Sự kiện từ OA. Xác thực chữ ký X-ZEvent-Signature: mac = sha256(app_id + body + timestamp + OA secret key).
    /// Trả false nếu chữ ký sai (endpoint trả 401).
    /// </summary>
    public async Task<bool> XuLyWebhook(string raw, string? chuKy)
    {
        var ch = await DocCauHinh();
        var oaSecret = ch.GetValueOrDefault(CauHinhMa.ZaloOaSecret);
        if (string.IsNullOrEmpty(oaSecret)) return false;

        JsonNode? ev;
        try { ev = JsonNode.Parse(raw); }
        catch (JsonException) { return false; }
        var appId = ev?["app_id"]?.ToString() ?? "";
        var ts = ev?["timestamp"]?.ToString() ?? "";
        var mac = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(appId + raw + ts + oaSecret)));
        var gui = (chuKy ?? "").Trim();
        if (gui.StartsWith("mac=", StringComparison.OrdinalIgnoreCase)) gui = gui[4..];
        if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(mac), Encoding.ASCII.GetBytes(gui.ToLowerInvariant())))
            return false;

        var suKien = ev?["event_name"]?.ToString();
        switch (suKien)
        {
            case "user_send_text":
            {
                var uid = ev?["sender"]?["id"]?.ToString();
                var text = ev?["message"]?["text"]?.ToString() ?? "";
                if (string.IsNullOrEmpty(uid)) break;
                var m = MaTrongTin().Match(text);
                if (!m.Success)
                {
                    // Chưa liên kết mà nhắn gì đó: mời chia sẻ số điện thoại (tối đa 1 lần / ngày).
                    await MoiChiaSeThongTin(uid, gioiHanNgay: true);
                    break;
                }
                var ma = TienToMa + m.Groups[1].Value.ToUpperInvariant();
                var hsMa = await db.HocViens.FirstOrDefaultAsync(h => h.ZaloMaLienKet == ma);
                if (hsMa is not null && hsMa.ZaloMaHetHan >= Vn.Now)
                {
                    // Một Zalo chỉ gắn với một hồ sơ học sinh (vẫn có thể đồng thời là Zalo của phụ huynh).
                    await db.HocViens.Where(h => h.ZaloUserId == uid && h.Id != hsMa.Id).ForEachAsync(h => { h.ZaloUserId = null; h.ZaloLienKetLuc = null; });
                    hsMa.ZaloUserId = uid;
                    hsMa.ZaloLienKetLuc = Vn.Now;
                    hsMa.ZaloMaLienKet = null;
                    hsMa.ZaloMaHetHan = null;
                    await db.SaveChangesAsync();
                    await GuiTin(uid, $"Đã liên kết thành công với học sinh {hsMa.HoTen}. Từ nay trung tâm sẽ nhắc lịch học và bài tập về nhà qua Zalo này.",
                        null, "lien_ket", hsMa.Id);
                    break;
                }
                var gvMa = await db.NguoiDungs.FirstOrDefaultAsync(u => u.ZaloMaLienKet == ma);
                if (gvMa is not null && gvMa.ZaloMaHetHan >= Vn.Now)
                {
                    await db.NguoiDungs.Where(u => u.ZaloUserId == uid && u.Id != gvMa.Id).ForEachAsync(u => { u.ZaloUserId = null; u.ZaloLienKetLuc = null; });
                    gvMa.ZaloUserId = uid;
                    gvMa.ZaloLienKetLuc = Vn.Now;
                    gvMa.ZaloMaLienKet = null;
                    gvMa.ZaloMaHetHan = null;
                    await db.SaveChangesAsync();
                    await GuiTin(uid, $"Đã liên kết thành công với {gvMa.DanhXung ?? "thầy/cô"} {gvMa.HoTen}. Từ nay trung tâm sẽ nhắc lịch dạy và đánh giá học sinh qua Zalo này.",
                        null, "lien_ket", nguoiDungId: gvMa.Id);
                    break;
                }
                var ph = await db.PhuHuynhs.Include(p => p.HocViens).FirstOrDefaultAsync(p => p.ZaloMaLienKet == ma);
                if (ph is null || ph.ZaloMaHetHan < Vn.Now)
                {
                    await GuiTin(uid, $"Mã {ma} không đúng hoặc đã hết hạn. Vui lòng liên hệ trung tâm để lấy mã mới.", null, "lien_ket");
                    break;
                }
                // Một Zalo chỉ gắn với một hồ sơ: gỡ khỏi hồ sơ cũ nếu có.
                await db.PhuHuynhs.Where(p => p.ZaloUserId == uid && p.Id != ph.Id).ForEachAsync(p => { p.ZaloUserId = null; p.ZaloLienKetLuc = null; });
                ph.ZaloUserId = uid;
                ph.ZaloLienKetLuc = Vn.Now;
                ph.ZaloMaLienKet = null;
                ph.ZaloMaHetHan = null;
                await db.SaveChangesAsync();
                var con = ph.HocViens is { Count: > 0 } hs ? " của " + string.Join(", ", hs.Select(h => h.HoTen)) : "";
                await GuiTin(uid, $"Đã liên kết thành công với phụ huynh {ph.HoTen}. Từ nay trung tâm sẽ gửi thông báo học tập{con} qua Zalo này.", ph.Id, "lien_ket");
                break;
            }
            case "follow":
            {
                var uid = ev?["follower"]?["id"]?.ToString();
                if (!string.IsNullOrEmpty(uid)) await MoiChiaSeThongTin(uid, gioiHanNgay: false);
                break;
            }
            case "user_submit_info":
            {
                var uid = ev?["sender"]?["id"]?.ToString();
                var sdt = ev?["info"]?["phone"]?.ToString();
                if (!string.IsNullOrEmpty(uid) && !string.IsNullOrWhiteSpace(sdt)) await LienKetTheoSdt(uid, sdt);
                break;
            }
            case "unfollow":
            {
                var uid = ev?["follower"]?["id"]?.ToString();
                if (string.IsNullOrEmpty(uid)) break;
                await db.PhuHuynhs.Where(p => p.ZaloUserId == uid).ForEachAsync(p => { p.ZaloUserId = null; p.ZaloLienKetLuc = null; });
                await db.HocViens.Where(h => h.ZaloUserId == uid).ForEachAsync(h => { h.ZaloUserId = null; h.ZaloLienKetLuc = null; });
                await db.NguoiDungs.Where(u => u.ZaloUserId == uid).ForEachAsync(u => { u.ZaloUserId = null; u.ZaloLienKetLuc = null; });
                await db.SaveChangesAsync();
                break;
            }
        }
        return true;
    }

    // ---------- Liên kết theo số điện thoại (không cần nhắn mã) ----------

    public const string LoaiMoiChiaSe = "moi_chia_se", LoaiLienKet = "lien_ket";

    private async Task<bool> DaLienKet(string uid) =>
        await db.PhuHuynhs.AnyAsync(p => p.ZaloUserId == uid) || await db.HocViens.AnyAsync(h => h.ZaloUserId == uid)
        || await db.NguoiDungs.AnyAsync(u => u.ZaloUserId == uid);

    /// <summary>
    /// Gửi tin "Yêu cầu chia sẻ thông tin" (template request_user_info) tới người chưa liên kết: họ bấm Chia sẻ một lần,
    /// Zalo gửi số điện thoại về webhook (user_submit_info) và <see cref="LienKetTheoSdt"/> tự gắn hồ sơ.
    /// Người vừa quan tâm OA nhận được tin này nhờ hạn mức "welcome_msg" của Zalo.
    /// </summary>
    private async Task MoiChiaSeThongTin(string uid, bool gioiHanNgay)
    {
        if (await DaLienKet(uid)) return;
        if (gioiHanNgay && await db.ZaloTinNhans.AnyAsync(t => t.ZaloUserId == uid && t.Loai == LoaiMoiChiaSe && t.CreatedAt > Vn.Now.AddDays(-1)))
            return;
        var ch = await DocCauHinh();
        var tenOa = ch.GetValueOrDefault(CauHinhMa.ZaloOaTen) is { Length: > 0 } t ? t : "trung tâm";
        var anh = ch.GetValueOrDefault(CauHinhMa.ZaloOaAvatar);
        if (string.IsNullOrEmpty(anh))
        {
            // Mẫu bắt buộc có ảnh; chưa lấy được ảnh OA thì hướng dẫn bằng chữ.
            await GuiTin(uid, $"Chào bạn! Để nhận thông báo học tập từ {tenOa}, vui lòng nhắn mã liên kết trung tâm đã gửi (dạng CD-XXXXXX).", null, LoaiMoiChiaSe);
            return;
        }
        var tieuDe = $"Liên kết Zalo với {tenOa}";
        if (tieuDe.Length > 100) tieuDe = tieuDe[..100];
        const string Phu = "Bấm Chia sẻ để trung tâm nhận ra bạn qua số điện thoại đã đăng ký (phụ huynh hoặc giáo viên) "
            + "và gửi thông báo học tập, nhắc lịch qua Zalo này.";
        var body = new JsonObject
        {
            ["recipient"] = new JsonObject { ["user_id"] = uid },
            ["message"] = new JsonObject
            {
                ["attachment"] = new JsonObject
                {
                    ["type"] = "template",
                    ["payload"] = new JsonObject
                    {
                        ["template_type"] = "request_user_info",
                        ["elements"] = new JsonArray(new JsonObject { ["title"] = tieuDe, ["subtitle"] = Phu, ["image_url"] = anh }),
                    },
                },
            },
        };
        string? loi = null;
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, $"{OpenApi}/v3.0/oa/message/cs")
            {
                Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
            };
            req.Headers.Add("access_token", await LayAccessToken());
            loi = LoiZalo(await DocJson(await Http().SendAsync(req)));
        }
        catch (ApiException e) { loi = e.Message; }
        catch (HttpRequestException e) { loi = "Không gọi được Zalo: " + e.Message; }
        catch (TaskCanceledException) { loi = "Zalo không phản hồi (hết thời gian chờ)"; }
        db.ZaloTinNhans.Add(new ZaloTinNhan
        {
            ZaloUserId = uid, Loai = LoaiMoiChiaSe, NoiDung = $"[Yêu cầu chia sẻ số điện thoại] {tieuDe}", ThanhCong = loi is null, Loi = loi,
        });
        await db.SaveChangesAsync();
        if (loi is not null) log.LogWarning("Không gửi được yêu cầu chia sẻ thông tin tới {User}: {Loi}", uid, loi);
    }

    /// <summary>Mỗi Zalo chỉ được chia sẻ số tối đa ngần này lần / ngày (chặn dò số).</summary>
    public const int SoLanChiaSeToiDa = 3;

    /// <summary>
    /// Người dùng chia sẻ số điện thoại: gắn Zalo này vào hồ sơ phụ huynh và giáo viên / trợ giảng đang làm có đúng số đó.
    /// An toàn:
    /// <list type="bullet">
    /// <item>Không ghi đè hồ sơ đã liên kết với Zalo khác (số Zalo gửi lên có thể bị sửa) — báo liên hệ trung tâm.</item>
    /// <item>Không liên kết học sinh theo số (số của em thường là số bố mẹ) — học sinh dùng mã.</item>
    /// <item>Tin trả lời không nêu tên ai; tối đa <see cref="SoLanChiaSeToiDa"/> lần / ngày.</item>
    /// </list>
    /// Trả danh sách hồ sơ vừa liên kết (để test / nhật ký).
    /// </summary>
    public async Task<List<string>> LienKetTheoSdt(string uid, string sdtZalo)
    {
        var ketQua = new List<string>();
        var soLan = await db.ZaloTinNhans.CountAsync(t => t.ZaloUserId == uid && t.Loai == LoaiLienKet && t.CreatedAt > Vn.Now.AddDays(-1));
        if (soLan >= SoLanChiaSeToiDa)
        {
            log.LogWarning("Zalo {User} chia sẻ số quá {N} lần / ngày, bỏ qua", uid, SoLanChiaSeToiDa);
            return ketQua;
        }
        var sdt = DocBang.Sdt(sdtZalo);
        if (sdt.Length < 10)
        {
            await GuiTin(uid, "Trung tâm chưa đọc được số điện thoại bạn chia sẻ. Vui lòng liên hệ trung tâm để được hỗ trợ.", null, LoaiLienKet);
            return ketQua;
        }
        bool Khop(string? s) => !string.IsNullOrWhiteSpace(s) && DocBang.Sdt(s) == sdt;
        var bayGio = Vn.Now;

        // Danh bạ của trung tâm không lớn: lọc số trong bộ nhớ để khớp cả số lưu kèm dấu cách / chấm / +84.
        var phs = (await db.PhuHuynhs.Where(p => p.SoDienThoai != null).ToListAsync()).Where(p => Khop(p.SoDienThoai)).ToList();
        var gvs = (await db.NguoiDungs.Where(u => u.SoDienThoai != null && u.TrangThai == UserStatus.Active
                && u.VaiTros!.Any(v => v.Ma == Roles.GiaoVien || v.Ma == Roles.TroGiang)).ToListAsync())
            .Where(u => Khop(u.SoDienThoai)).ToList();

        var biChiem = 0;
        foreach (var p in phs)
        {
            if (p.ZaloUserId is { } cu && cu != uid) { biChiem++; continue; }
            (p.ZaloUserId, p.ZaloLienKetLuc, p.ZaloMaLienKet, p.ZaloMaHetHan) = (uid, bayGio, null, null);
            ketQua.Add($"PH {p.Id}");
        }
        foreach (var u in gvs)
        {
            if (u.ZaloUserId is { } cu && cu != uid) { biChiem++; continue; }
            (u.ZaloUserId, u.ZaloLienKetLuc, u.ZaloMaLienKet, u.ZaloMaHetHan) = (uid, bayGio, null, null);
            ketQua.Add($"GV {u.Id}");
        }
        await db.SaveChangesAsync();
        if (ketQua.Count > 0) log.LogInformation("Zalo {User} liên kết theo SĐT: {HoSo}", uid, string.Join(", ", ketQua));

        var traLoi = ketQua.Count > 0
            ? "Đã liên kết Zalo này với hồ sơ của bạn tại trung tâm. Từ nay trung tâm sẽ gửi thông báo học tập, nhắc lịch qua Zalo này."
            : biChiem > 0
                ? "Số điện thoại này đã được liên kết với một tài khoản Zalo khác. Nếu đó không phải bạn, vui lòng liên hệ trung tâm."
                : "Trung tâm chưa tìm thấy số điện thoại này trong hồ sơ. Vui lòng liên hệ trung tâm để cập nhật, "
                  + "hoặc nhắn mã liên kết trung tâm gửi (dạng CD-XXXXXX).";
        await GuiTin(uid, traLoi, phs.FirstOrDefault(p => p.ZaloUserId == uid)?.Id, LoaiLienKet,
            nguoiDungId: gvs.FirstOrDefault(u => u.ZaloUserId == uid)?.Id);
        return ketQua;
    }

    // ---------- Token ----------

    private async Task<string> LayAccessToken()
    {
        var ch = await DocCauHinh();
        if (string.IsNullOrEmpty(ch.GetValueOrDefault(CauHinhMa.ZaloRefreshToken))) throw ApiException.BadRequest("Chưa kết nối Zalo OA");
        if (DateTimeOffset.TryParse(ch.GetValueOrDefault(CauHinhMa.ZaloHetHan), out var het) && het > Vn.Now.AddMinutes(5)
            && ch.GetValueOrDefault(CauHinhMa.ZaloAccessToken) is { Length: > 0 } t)
            return t;

        // Refresh token dùng một lần: khóa để hai request không cùng làm mới.
        await KhoaLamMoi.WaitAsync();
        try
        {
            ch = await DocCauHinh();
            if (DateTimeOffset.TryParse(ch.GetValueOrDefault(CauHinhMa.ZaloHetHan), out het) && het > Vn.Now.AddMinutes(5)
                && ch.GetValueOrDefault(CauHinhMa.ZaloAccessToken) is { Length: > 0 } t2)
                return t2;
            var tk = await GoiToken(ch, new()
            {
                ["refresh_token"] = ch[CauHinhMa.ZaloRefreshToken], ["app_id"] = ch.GetValueOrDefault(CauHinhMa.ZaloAppId) ?? "",
                ["grant_type"] = "refresh_token",
            });
            await LuuToken(tk);
            await db.SaveChangesAsync();
            return tk.Access;
        }
        finally
        {
            KhoaLamMoi.Release();
        }
    }

    private sealed record TokenZalo(string Access, string Refresh, int HetSau);

    private async Task<TokenZalo> GoiToken(Dictionary<string, string> ch, Dictionary<string, string> form)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, $"{OauthUrl}/access_token") { Content = new FormUrlEncodedContent(form) };
        req.Headers.Add("secret_key", ch.GetValueOrDefault(CauHinhMa.ZaloAppSecret) ?? "");
        JsonNode? res;
        try { res = await DocJson(await Http().SendAsync(req)); }
        catch (HttpRequestException e) { throw ApiException.BadRequest("Không gọi được Zalo: " + e.Message); }
        var access = res?["access_token"]?.ToString();
        var refresh = res?["refresh_token"]?.ToString();
        if (string.IsNullOrEmpty(access) || string.IsNullOrEmpty(refresh))
            throw ApiException.BadRequest("Zalo không cấp token: " + (LoiZalo(res) ?? "phản hồi không hợp lệ"));
        var het = int.TryParse(res?["expires_in"]?.ToString(), out var s) ? s : 90000;
        return new TokenZalo(access, refresh, het);
    }

    private async Task LuuToken(TokenZalo tk)
    {
        await DatCauHinh(CauHinhMa.ZaloAccessToken, tk.Access);
        await DatCauHinh(CauHinhMa.ZaloRefreshToken, tk.Refresh);
        await DatCauHinh(CauHinhMa.ZaloHetHan, Vn.Now.AddSeconds(tk.HetSau).ToString("O"));
    }

    private async Task CapNhatThongTinOa()
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"{OpenApi}/v2.0/oa/getoa");
            req.Headers.Add("access_token", await LayAccessToken());
            var res = await DocJson(await Http().SendAsync(req));
            if (res?["data"] is { } d)
            {
                // Tài liệu getoa: ví dụ trả "oaid", bảng mô tả ghi "oa_id": nhận cả hai.
                await DatCauHinh(CauHinhMa.ZaloOaId, (d["oaid"] ?? d["oa_id"])?.ToString() ?? "");
                await DatCauHinh(CauHinhMa.ZaloOaTen, d["name"]?.ToString() ?? "");
                await DatCauHinh(CauHinhMa.ZaloOaAvatar, (d["avatar"] ?? d["cover"])?.ToString() ?? "");
                await db.SaveChangesAsync();
            }
        }
        catch (Exception e) when (e is HttpRequestException or ApiException or TaskCanceledException)
        {
            log.LogWarning(e, "Không lấy được thông tin OA");
        }
    }

    // ---------- Tiện ích ----------

    private HttpClient Http()
    {
        var h = httpFactory.CreateClient("zalo");
        h.Timeout = TimeSpan.FromSeconds(10);
        h.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return h;
    }

    private static async Task<JsonNode?> DocJson(HttpResponseMessage res)
    {
        var s = await res.Content.ReadAsStringAsync();
        try { return JsonNode.Parse(s); }
        catch (JsonException) { throw ApiException.BadRequest($"Zalo trả về không phải JSON (HTTP {(int)res.StatusCode})"); }
    }

    /// <summary>null nếu thành công ("error": 0 hoặc không có trường error).</summary>
    private static string? LoiZalo(JsonNode? res)
    {
        var err = res?["error"]?.ToString();
        if (string.IsNullOrEmpty(err) || err == "0") return null;
        var msg = res?["message"]?.ToString() ?? res?["error_description"]?.ToString() ?? res?["error_name"]?.ToString();
        return $"{msg} (mã {err})";
    }

    private string GocApi(HttpContext c) =>
        cfg.PublicApiUrl != "" ? cfg.PublicApiUrl : $"{c.Request.Scheme}://{c.Request.Host}";

    private async Task<Dictionary<string, string>> DocCauHinh() =>
        await db.CauHinhs.AsNoTracking().Where(x => x.Ma.StartsWith("zalo_")).ToDictionaryAsync(x => x.Ma, x => x.GiaTri);

    private async Task DatCauHinh(string ma, string giaTri)
    {
        var ch = db.CauHinhs.Local.FirstOrDefault(x => x.Ma == ma) ?? await db.CauHinhs.FirstOrDefaultAsync(x => x.Ma == ma);
        if (ch is null) db.CauHinhs.Add(new CauHinh { Ma = ma, GiaTri = giaTri });
        else ch.GiaTri = giaTri;
    }

    private static string Base64Url(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
