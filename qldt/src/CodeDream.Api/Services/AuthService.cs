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
            MatKhau = DbLoi.BamMatKhau(input.MatKhau, _ => ApiException.ServerError(loi)), MatKhauBanDau = input.MatKhau,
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
        user.MatKhauBanDau = null; // tự đổi rồi: admin không còn biết mật khẩu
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
        var sdt = RongLaNull(input.SoDienThoai);
        if (sdt is null && string.IsNullOrEmpty(input.Email)) throw ApiException.BadRequest("Cần có số điện thoại hoặc email để đăng nhập");
        if (sdt is not null && await db.NguoiDungs.AnyAsync(u => u.SoDienThoai == sdt))
            throw ApiException.BadRequest(TaiKhoanTonTai);
        var loai = string.IsNullOrEmpty(input.Loai) ? Roles.GiaoVien : input.Loai;
        if (loai is not (Roles.GiaoVien or Roles.TroGiang)) throw ApiException.BadRequest("Loại nhân sự không hợp lệ");
        var vt = await db.VaiTros.OrderBy(v => v.Id).FirstOrDefaultAsync(v => v.Ma == loai)
            ?? throw ApiException.ServerError(loi);
        var u = new NguoiDung
        {
            Id = Guid.NewGuid(), HoTen = input.HoTen, SoDienThoai = sdt, Email = input.Email ?? "",
            MatKhau = DbLoi.BamMatKhau(input.MatKhau, _ => ApiException.ServerError(loi)), MatKhauBanDau = input.MatKhau,
            TrangThai = UserStatus.Active, LuongMoiBuoi = input.LuongMoiBuoi, VaiTros = [vt],
            MaNhanVien = RongLaNull(input.MaNhanVien), PhongBan = RongLaNull(input.PhongBan), ChucVu = RongLaNull(input.ChucVu),
            NgaySinh = input.NgaySinh, NoiCongTac = RongLaNull(input.NoiCongTac), BangCap = RongLaNull(input.BangCap),
            DanhXung = RongLaNull(input.DanhXung),
            LopMucTieu = RongLaNull(input.LopMucTieu), TongGioTichLuy = input.TongGioTichLuy,
            BacGiaoVienId = await BacHopLe(input.BacGiaoVienId),
        };
        db.NguoiDungs.Add(u);
        await db.Luu(_ => ApiException.ServerError(loi));
        return u;
    }

    private async Task<Guid?> BacHopLe(string? id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (!Guid.TryParse(id, out var g) || !await db.BacGiaoViens.AnyAsync(b => b.Id == g))
            throw ApiException.BadRequest("Bậc giáo viên không hợp lệ");
        return g;
    }

    private static string? RongLaNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    /// <summary>Cập nhật giáo viên; như Go, id không tồn tại vẫn coi là thành công.</summary>
    public async Task CapNhatGiaoVien(Guid id, CapNhatGiaoVienInput input)
    {
        const string loi = "Không cập nhật được";
        var doiMatKhau = !string.IsNullOrEmpty(input.MatKhauMoi);
        if (input is { HoTen: null, SoDienThoai: null, Email: null, TrangThai: null, LuongMoiBuoi: null, MaNhanVien: null, PhongBan: null, ChucVu: null, NgaySinh: null, NoiCongTac: null, DanhXung: null, BangCap: null, LopMucTieu: null, TongGioTichLuy: null, BacGiaoVienId: null } && !doiMatKhau) return;
        var hash = doiMatKhau ? DbLoi.BamMatKhau(input.MatKhauMoi!, _ => ApiException.ServerError(loi)) : null;

        var u = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == id);
        if (u is null) return;
        if (input.HoTen is not null) u.HoTen = input.HoTen;
        if (input.SoDienThoai is not null) u.SoDienThoai = RongLaNull(input.SoDienThoai);
        if (input.Email is not null) u.Email = input.Email;
        if (input.TrangThai is not null) u.TrangThai = input.TrangThai;
        if (input.LuongMoiBuoi is not null) u.LuongMoiBuoi = input.LuongMoiBuoi;
        if (input.MaNhanVien is not null) u.MaNhanVien = RongLaNull(input.MaNhanVien);
        if (input.PhongBan is not null) u.PhongBan = RongLaNull(input.PhongBan);
        if (input.ChucVu is not null) u.ChucVu = RongLaNull(input.ChucVu);
        if (input.NgaySinh is not null) u.NgaySinh = input.NgaySinh;
        if (input.NoiCongTac is not null) u.NoiCongTac = RongLaNull(input.NoiCongTac);
        if (input.DanhXung is not null) u.DanhXung = RongLaNull(input.DanhXung);
        if (input.BangCap is not null) u.BangCap = RongLaNull(input.BangCap);
        if (input.LopMucTieu is not null) u.LopMucTieu = RongLaNull(input.LopMucTieu);
        if (input.TongGioTichLuy is not null) u.TongGioTichLuy = input.TongGioTichLuy;
        if (input.BacGiaoVienId is not null) u.BacGiaoVienId = await BacHopLe(input.BacGiaoVienId);
        if (hash is not null)
        {
            u.MatKhau = hash;
            // Chỉ lưu MK ban đầu cho nhân sự (phụ huynh/học sinh không hiện ở đâu để xem/xoá).
            u.MatKhauBanDau = (await IdsCoNhieuVaiTro(VaiTroNhanSu)).Contains(id) ? input.MatKhauMoi : null;
        }
        u.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError(loi));
    }

    /// <summary>Vai trò văn phòng admin được gán/bỏ ở popup sửa nhân sự công ty.</summary>
    public static readonly string[] VaiTroVanPhong = [Roles.Admin, Roles.QuanLy, Roles.Sale, Roles.LeTanKeToan];

    /// <summary>Admin sửa nhân sự văn phòng: thông tin chung (như giáo viên) + vai trò văn phòng.</summary>
    public async Task CapNhatNhanSu(Guid id, CapNhatNhanSuInput input, Guid nguoiSua)
    {
        const string loi = "Không cập nhật được";
        var u = await db.NguoiDungs.Include(x => x.VaiTros).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy nhân sự");
        u.VaiTros ??= [];
        if (input.HoTen is not null && input.HoTen.Trim() == "") throw ApiException.BadRequest("Vui lòng nhập họ tên");
        if (RongLaNull(input.SoDienThoai) is { } sdt && sdt != u.SoDienThoai
            && await db.NguoiDungs.AnyAsync(x => x.Id != id && x.SoDienThoai == sdt))
            throw ApiException.BadRequest(TaiKhoanTonTai);
        if (id == nguoiSua && input.TrangThai is { } tt && tt != UserStatus.Active)
            throw ApiException.BadRequest("Không tự khoá tài khoản của chính mình được");

        if (input.VaiTros is { } chon)
        {
            if (chon.Any(m => !VaiTroVanPhong.Contains(m))) throw ApiException.BadRequest("vai trò không hợp lệ");
            if (id == nguoiSua && u.VaiTros.Any(v => v.Ma == Roles.Admin) && !chon.Contains(Roles.Admin))
                throw ApiException.BadRequest("Không tự bỏ quyền Admin của chính mình được");
            var giu = u.VaiTros.Where(v => !VaiTroVanPhong.Contains(v.Ma)).ToList();
            if (giu.Count + chon.Count == 0) throw ApiException.BadRequest("Chọn ít nhất một vai trò");
            var moi = await db.VaiTros.Where(v => chon.Contains(v.Ma)).ToListAsync();
            u.VaiTros.RemoveAll(v => VaiTroVanPhong.Contains(v.Ma) && !chon.Contains(v.Ma));
            foreach (var v in moi) if (!u.VaiTros.Any(x => x.Id == v.Id)) u.VaiTros.Add(v);
            await db.Luu(_ => ApiException.ServerError(loi));
        }
        await CapNhatGiaoVien(id, input);
    }

    /// <summary>Admin xoá (mềm) một nhân sự văn phòng. Không tự xoá mình, không xoá admin cuối cùng.</summary>
    public async Task XoaNhanSu(Guid id, Guid nguoiXoa)
    {
        if (id == nguoiXoa) throw ApiException.BadRequest("Không tự xoá tài khoản của chính mình được");
        var u = await db.NguoiDungs.Include(x => x.VaiTros).FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy nhân sự");
        if (u.CoVaiTro(Roles.Admin))
        {
            var adminKhac = (await IdsCoVaiTro(Roles.Admin)).Where(x => x != id).ToList();
            if (!await db.NguoiDungs.AnyAsync(n => adminKhac.Contains(n.Id) && n.TrangThai == UserStatus.Active))
                throw ApiException.BadRequest("Đây là admin cuối cùng, không xoá được");
        }
        db.NguoiDungs.Remove(u);
        await db.Luu(_ => ApiException.ServerError("Không xóa được"));
    }

    /// <summary>Tài khoản đăng nhập + mật khẩu ban đầu của mọi nhân sự (không gồm phụ huynh/học sinh). Chỉ admin.</summary>
    public async Task<List<TaiKhoanNhanSu>> TaiKhoanNhanSu()
    {
        var nv = (await IdsCoNhieuVaiTro(VaiTroNhanSu)).Distinct().ToList();
        return (await db.NguoiDungs.AsNoTracking().Where(u => nv.Contains(u.Id))
                .Select(u => new { u.Id, u.SoDienThoai, u.Email, u.MatKhauBanDau }).ToListAsync())
            .Select(u => new TaiKhoanNhanSu
            {
                Id = u.Id, TaiKhoan = !string.IsNullOrEmpty(u.SoDienThoai) ? u.SoDienThoai : u.Email ?? "", MatKhauBanDau = u.MatKhauBanDau,
            }).ToList();
    }

    private static readonly string[] VaiTroNhanSu = [Roles.Admin, Roles.QuanLy, Roles.Sale, Roles.LeTanKeToan, Roles.GiaoVien, Roles.TroGiang];

    private async Task<List<Guid>> IdsCoNhieuVaiTro(string[] mas)
    {
        var ds = new List<Guid>();
        foreach (var ma in mas) ds.AddRange(await IdsCoVaiTro(ma));
        return ds;
    }

    /// <summary>Admin cấp lại mật khẩu cho nhân sự: tạo mật khẩu ngẫu nhiên, lưu làm mật khẩu ban đầu và trả về để đưa cho họ.</summary>
    public async Task<string> CapLaiMatKhau(Guid id)
    {
        const string loi = "Không cấp lại được mật khẩu";
        if (!(await IdsCoNhieuVaiTro(VaiTroNhanSu)).Contains(id)) throw ApiException.NotFound("Không tìm thấy nhân sự");
        var u = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.NotFound("Không tìm thấy nhân sự");
        const string kyTu = "abcdefghjkmnpqrstuvwxyz23456789";
        var mk = new string(Enumerable.Range(0, 8).Select(_ => kyTu[System.Security.Cryptography.RandomNumberGenerator.GetInt32(kyTu.Length)]).ToArray());
        u.MatKhau = DbLoi.BamMatKhau(mk, _ => ApiException.ServerError(loi));
        u.MatKhauBanDau = mk;
        u.UpdatedAt = Vn.Now;
        await db.Luu(_ => ApiException.ServerError(loi));
        return mk;
    }

    /// <summary>Xóa mềm tài khoản; handler Go trả 500 cả khi không tìm thấy.</summary>
    public async Task XoaGiaoVien(Guid id)
    {
        const string loi = "Không xóa được";
        var u = await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == id) ?? throw ApiException.ServerError(loi);
        db.NguoiDungs.Remove(u);
        await db.Luu(_ => ApiException.ServerError(loi));
    }

    /// <summary>Thư mục giáo viên &amp; trợ giảng + số lớp đang dạy hoặc trợ giảng.</summary>
    public async Task<List<GiaoVienChiTiet>> DanhSachGiaoVienChiTiet(bool xemNgaySinh)
    {
        var idsGv = (await IdsCoVaiTro(Roles.GiaoVien)).ToHashSet();
        var ids = idsGv.Union(await IdsCoVaiTro(Roles.TroGiang)).ToList();
        var bacs = await db.BacGiaoViens.AsNoTracking().ToDictionaryAsync(b => b.Id);
        var rows = await db.NguoiDungs.AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .OrderBy(u => u.HoTen)
            .Select(u => new
            {
                u.Id, u.HoTen, u.SoDienThoai, u.Email, u.TrangThai, u.LuongMoiBuoi, u.MaNhanVien, u.PhongBan, u.ChucVu,
                u.NgaySinh, u.NoiCongTac, u.DanhXung, u.BangCap, u.LopMucTieu, u.TongGioTichLuy, u.BacGiaoVienId,
                SoLop = db.LopHocs.LongCount(l => (l.GiaoVienId == u.Id || l.TroGiangId == u.Id) && (l.TrangThai == LopStatus.DangHoc || l.TrangThai == LopStatus.SapMo)),
            })
            .ToListAsync();
        return rows.Select(r =>
        {
            var bac = r.BacGiaoVienId is { } b ? bacs.GetValueOrDefault(b) : null;
            return new GiaoVienChiTiet
            {
            BacGiaoVienId = bac?.Id.ToString() ?? "", BacTen = bac?.Ten ?? "", DonGiaBac = (double)(bac?.DonGia ?? 0m), DonViBac = bac?.DonVi ?? "",
            Id = r.Id.ToString(), HoTen = r.HoTen, SoDienThoai = r.SoDienThoai ?? "", Email = r.Email ?? "",
            TrangThai = r.TrangThai, LuongMoiBuoi = (double)(r.LuongMoiBuoi ?? 0m), SoLopDangDay = r.SoLop,
            MaNhanVien = r.MaNhanVien ?? "", PhongBan = r.PhongBan ?? "", ChucVu = r.ChucVu ?? "",
            NgaySinh = xemNgaySinh ? r.NgaySinh : null, NoiCongTac = r.NoiCongTac ?? "", DanhXung = r.DanhXung ?? "", BangCap = r.BangCap ?? "",
            LopMucTieu = r.LopMucTieu ?? "", TongGioTichLuy = (double)(r.TongGioTichLuy ?? 0m),
            VaiTro = idsGv.Contains(r.Id) ? Roles.GiaoVien : Roles.TroGiang,
            };
        }).ToList();
    }
}
