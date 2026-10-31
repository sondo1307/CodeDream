using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class AuthService(AppDb db, AppConfig cfg, TokenService tokens)
{
    private const string SaiThongTin = "số điện thoại/email hoặc mật khẩu không đúng";
    private const string TaiKhoanTonTai = "số điện thoại đã được sử dụng";

    /// <summary>Xác thực theo sđt/email + mật khẩu, trả JWT. Mọi lỗi → 401.</summary>
    public async Task<TokenOutput> DangNhap(DangNhapInput input)
    {
        var user = await db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros)
            .Where(u => u.SoDienThoai == input.TaiKhoan || u.Email == input.TaiKhoan)
            .OrderBy(u => u.Id).FirstOrDefaultAsync()
            ?? throw ApiException.Unauthorized(SaiThongTin);
        if (!DbLoi.KiemTraMatKhau(user.MatKhau, input.MatKhau)) throw ApiException.Unauthorized(SaiThongTin);
        if (user.TrangThai != UserStatus.Active) throw ApiException.Unauthorized("tài khoản đã bị khóa hoặc chưa kích hoạt");

        user.VaiTros = user.VaiTros.Gon();
        return new TokenOutput
        {
            AccessToken = tokens.TaoToken(user.Id, (user.VaiTros ?? []).Select(v => v.Ma)),
            TokenType = "Bearer",
            ExpiresIn = cfg.JwtExpireHours * 3600L,
            User = user,
        };
    }

    /// <summary>Tạo tài khoản nhân viên với các vai trò chỉ định.</summary>
    public async Task<NguoiDung> TaoNhanVien(TaoNhanVienInput input)
    {
        const string loi = "Không tạo được tài khoản";
        if (await db.NguoiDungs.AnyAsync(u => u.SoDienThoai == input.SoDienThoai))
            throw ApiException.BadRequest(TaiKhoanTonTai);

        var ma = input.VaiTros!;
        var vaiTros = await db.VaiTros.Where(v => ma.Contains(v.Ma)).ToListAsync();
        if (vaiTros.Count != ma.Count) throw ApiException.BadRequest("vai trò không hợp lệ");

        var user = new NguoiDung
        {
            Id = Guid.NewGuid(), HoTen = input.HoTen, SoDienThoai = input.SoDienThoai, Email = input.Email ?? "",
            MatKhau = DbLoi.BamMatKhau(input.MatKhau, _ => ApiException.ServerError(loi)),
            TrangThai = UserStatus.Active, LuongMoiBuoi = 0m, VaiTros = vaiTros,
        };
        db.NguoiDungs.Add(user);
        await db.Luu(_ => ApiException.ServerError(loi));
        return user;
    }

    /// <summary>Người dùng tự đổi mật khẩu.</summary>
    public async Task DoiMatKhau(Guid userId, DoiMatKhauInput input)
    {
        const string loi = "Không đổi được mật khẩu";
        var user = await db.NguoiDungs.FirstOrDefaultAsync(u => u.Id == userId) ?? throw ApiException.ServerError(loi);
        if (!DbLoi.KiemTraMatKhau(user.MatKhau, input.MatKhauCu)) throw ApiException.BadRequest("mật khẩu cũ không đúng");
        user.MatKhau = DbLoi.BamMatKhau(input.MatKhauMoi, _ => ApiException.ServerError(loi));
        await db.Luu(_ => ApiException.ServerError(loi));
    }

    /// <summary>Id người dùng có vai trò (join thô như Go: không xét xóa mềm của vai trò).</summary>
    private Task<List<Guid>> IdsCoVaiTro(string ma) =>
        db.Set<Dictionary<string, object>>("nguoidung_vaitro").IgnoreQueryFilters()
            .Join(db.VaiTros.IgnoreQueryFilters(), nv => EF.Property<Guid>(nv, "vai_tro_id"), vt => vt.Id,
                (nv, vt) => new { Id = EF.Property<Guid>(nv, "nguoi_dung_id"), vt.Ma })
            .Where(x => x.Ma == ma).Select(x => x.Id).ToListAsync();

    /// <summary>Liệt kê người dùng nội bộ, tùy chọn lọc theo mã vai trò.</summary>
    public async Task<List<NguoiDung>> DanhSachNhanVien(string vaiTro)
    {
        var q = db.NguoiDungs.AsNoTracking().Include(u => u.VaiTros).Where(u => u.TrangThai == UserStatus.Active);
        if (vaiTro != "")
        {
            var ids = await IdsCoVaiTro(vaiTro);
            q = q.Where(u => ids.Contains(u.Id));
        }
        var ds = await q.OrderBy(u => u.HoTen).ToListAsync();
        foreach (var u in ds) u.VaiTros = u.VaiTros.Gon();
        return ds;
    }

    /// <summary>Tạo tài khoản giáo viên + đơn giá/buổi.</summary>
    public async Task<NguoiDung> TaoGiaoVien(TaoGiaoVienInput input)
    {
        const string loi = "Không tạo được giáo viên";
        if (await db.NguoiDungs.AnyAsync(u => u.SoDienThoai == input.SoDienThoai))
            throw ApiException.BadRequest(TaiKhoanTonTai);
        var vt = await db.VaiTros.OrderBy(v => v.Id).FirstOrDefaultAsync(v => v.Ma == Roles.GiaoVien)
            ?? throw ApiException.ServerError(loi);
        var u = new NguoiDung
        {
            Id = Guid.NewGuid(), HoTen = input.HoTen, SoDienThoai = input.SoDienThoai, Email = input.Email ?? "",
            MatKhau = DbLoi.BamMatKhau(input.MatKhau, _ => ApiException.ServerError(loi)),
            TrangThai = UserStatus.Active, LuongMoiBuoi = input.LuongMoiBuoi, VaiTros = [vt],
        };
        db.NguoiDungs.Add(u);
        await db.Luu(_ => ApiException.ServerError(loi));
        return u;
    }

    /// <summary>Cập nhật giáo viên; như Go, id không tồn tại vẫn coi là thành công.</summary>
    public async Task CapNhatGiaoVien(Guid id, CapNhatGiaoVienInput input)
    {
        const string loi = "Không cập nhật được";
        var doiMatKhau = !string.IsNullOrEmpty(input.MatKhauMoi);
        if (input is { HoTen: null, SoDienThoai: null, Email: null, TrangThai: null, LuongMoiBuoi: null } && !doiMatKhau) return;
        var hash = doiMatKhau ? DbLoi.BamMatKhau(input.MatKhauMoi!, _ => ApiException.ServerError(loi)) : null;

        var u = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == id);
        if (u is null) return;
        if (input.HoTen is not null) u.HoTen = input.HoTen;
        if (input.SoDienThoai is not null) u.SoDienThoai = input.SoDienThoai;
        if (input.Email is not null) u.Email = input.Email;
        if (input.TrangThai is not null) u.TrangThai = input.TrangThai;
        if (input.LuongMoiBuoi is not null) u.LuongMoiBuoi = input.LuongMoiBuoi;
        if (hash is not null) u.MatKhau = hash;
        u.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError(loi));
    }

    /// <summary>Xóa mềm tài khoản; handler Go trả 500 cả khi không tìm thấy.</summary>
    public async Task XoaGiaoVien(Guid id)
    {
        const string loi = "Không xóa được";
        var u = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.ServerError(loi);
        db.NguoiDungs.Remove(u);
        await db.Luu(_ => ApiException.ServerError(loi));
    }

    /// <summary>Thư mục giáo viên + số lớp đang dạy.</summary>
    public async Task<List<GiaoVienChiTiet>> DanhSachGiaoVienChiTiet()
    {
        var ids = await IdsCoVaiTro(Roles.GiaoVien);
        var rows = await db.NguoiDungs.AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .OrderBy(u => u.HoTen)
            .Select(u => new
            {
                u.Id, u.HoTen, u.SoDienThoai, u.Email, u.TrangThai, u.LuongMoiBuoi,
                SoLop = db.LopHocs.LongCount(l => l.GiaoVienId == u.Id && (l.TrangThai == LopStatus.DangHoc || l.TrangThai == LopStatus.SapMo)),
            })
            .ToListAsync();
        return rows.Select(r => new GiaoVienChiTiet
        {
            Id = r.Id.ToString(), HoTen = r.HoTen, SoDienThoai = r.SoDienThoai ?? "", Email = r.Email ?? "",
            TrangThai = r.TrangThai, LuongMoiBuoi = (double)(r.LuongMoiBuoi ?? 0m), SoLopDangDay = r.SoLop,
        }).ToList();
    }
}
