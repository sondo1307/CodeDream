using System.Globalization;
using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

/// <summary>
/// Giờ vào lớp của giáo viên do lớp học online báo sang (A6) và các báo cáo giờ vào lớp (qldt/docs/tru-luong-gv.md §4, §8).
/// </summary>
public class GvVaoLopService(AppDb db, TruLuongService truLuong)
{
    public const string DaGhi = "da_ghi";
    public const string GiuNguyen = "giu_nguyen";
    public const string BoQua = "bo_qua";
    public const string SomHonDaCo = "som_hon_da_co";
    public const string KhongCoNguoi = "khong_co_nguoi";
    /// <summary>Admin đã nhập tay giờ vào của người này ở buổi này: lớp học online không ghi đè (như điểm danh học viên).</summary>
    public const string NguoiDaGhi = "nguoi_da_ghi";

    private const string KhongThayBuoi = "Không tìm thấy buổi học";

    // ───────────────────────── A6: lớp học online ghi giờ vào lớp ─────────────────────────

    public async Task<GvVaoLopOnlineOutput> GhiTuLopOnline(Guid buoiId, GvVaoLopOnlineInput input)
    {
        static ApiException Sai(string m) => ApiException.BadRequest("Dữ liệu giờ vào lớp không hợp lệ: " + m);

        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId) ?? throw ApiException.NotFound(KhongThayBuoi);
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == buoi.LopHocId) ?? throw ApiException.NotFound(KhongThayBuoi);
        var batDau = buoi.NgayGio;
        var ketThuc = batDau.AddMinutes(buoi.ThoiLuong ?? 90);
        var bayGio = Vn.Now;

        // 400: kiểm cả yêu cầu trước khi ghi gì.
        var items = input.Items;
        if (items is null || items.Count == 0) throw Sai("thiếu items");
        if (items.Count > 50) throw Sai("tối đa 50 dòng");
        var yeuCau = new List<(Guid NguoiId, DateTimeOffset GioVao)>();
        foreach (var it in items)
        {
            if (!Guid.TryParse(it.NguoiDungId, out var nguoiId)) throw Sai($"nguoi_dung_id \"{it.NguoiDungId}\" sai");
            if (string.IsNullOrWhiteSpace(it.GioVao)) throw Sai("thiếu gio_vao");
            var g = DiemDanhOnline.DocGio(it.GioVao) ?? throw Sai("gio_vao phải là ISO 8601 có độ lệch múi giờ");
            if (g < batDau.AddMinutes(-120) || g > ketThuc.AddMinutes(240)) throw Sai("gio_vao ngoài khoảng giờ của buổi học");
            if (g > bayGio.AddMinutes(5)) throw Sai("gio_vao ở tương lai");
            yeuCau.Add((nguoiId, g));
        }
        // Trùng người: lấy giờ sớm nhất.
        yeuCau = yeuCau.GroupBy(y => y.NguoiId).Select(g => (g.Key, g.Min(x => x.GioVao))).ToList();

        // 409: theo buổi và giờ.
        if (buoi.TrangThai == BuoiStatus.Huy) throw ApiException.Conflict("Buổi học đã hủy");
        if (lop.HinhThuc != HinhThuc.Online) throw ApiException.Conflict("Lớp này không học online");
        if (bayGio < batDau.AddMinutes(-120)) throw ApiException.Conflict("Chưa đến giờ học");
        if (bayGio > ketThuc.AddHours(48)) throw ApiException.Conflict("Đã quá hạn ghi giờ vào lớp (48 giờ sau buổi học)");

        var ketQua = new List<GvVaoLopKetQua>();
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM buoi_hoc WHERE id = {buoiId} FOR UPDATE");
            // Đọc lại buổi sau khi khoá (giờ buổi có thể vừa đổi).
            buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId) ?? throw ApiException.NotFound(KhongThayBuoi);
            var rows = await db.BuoiHocGiaoViens.AsNoTracking().Where(x => x.BuoiHocId == buoiId).ToListAsync();
            var nguoiDay = buoi.NguoiDay(lop, rows);
            var dong = await db.GvVaoLops.Where(x => x.BuoiHocId == buoiId).ToDictionaryAsync(x => x.NguoiDungId);
            var ids = yeuCau.Select(y => y.NguoiId).ToList();
            var coNguoi = (await db.NguoiDungs.AsNoTracking().Where(u => ids.Contains(u.Id)).Select(u => u.Id).ToListAsync()).ToHashSet();

            foreach (var (nguoiId, gio) in yeuCau)
            {
                if (!coNguoi.Contains(nguoiId))
                {
                    ketQua.Add(new GvVaoLopKetQua { NguoiDungId = nguoiId, KetQua = BoQua, LyDo = KhongCoNguoi });
                    continue;
                }
                var vaiTro = nguoiDay.Contains(nguoiId) ? VaiTroVaoLop.NguoiDay : VaiTroVaoLop.Khac;
                string kq;
                string? lyDo = null;
                bool canAp;
                if (!dong.TryGetValue(nguoiId, out var v))
                {
                    v = new GvVaoLop
                    {
                        Id = Guid.NewGuid(), BuoiHocId = buoiId, NguoiDungId = nguoiId, LopHocId = lop.Id, GioVao = gio,
                        PhutMuon = LuatTruLuong.PhutMuon(gio, buoi.NgayGio), VaiTro = vaiTro, Nguon = NguonVaoLop.LopOnline,
                    };
                    db.GvVaoLops.Add(v);
                    dong[nguoiId] = v;
                    (kq, canAp) = (DaGhi, true);
                }
                else
                {
                    var phutCu = v.PhutMuon;
                    var vaiTroCu = v.VaiTro;
                    if (v.Nguon == NguonVaoLop.ThuCong)
                    {
                        // Admin đã nhập / sửa tay: giờ của Admin là chuẩn, không ghi đè dù giờ online sớm hơn.
                        (kq, lyDo) = (GiuNguyen, NguoiDaGhi);
                    }
                    else if (v.GioVao - gio >= TimeSpan.FromSeconds(1))
                    {
                        v.GioVao = gio;
                        kq = DaGhi;
                    }
                    else
                    {
                        (kq, lyDo) = (GiuNguyen, SomHonDaCo);
                    }
                    v.PhutMuon = LuatTruLuong.PhutMuon(v.GioVao, buoi.NgayGio);
                    v.VaiTro = vaiTro;
                    canAp = kq == DaGhi || v.PhutMuon != phutCu || v.VaiTro != vaiTroCu;
                }
                if (canAp) await truLuong.ApVaoLopMuon(v, buoi, lop, rows, tuTinhLai: false);
                ketQua.Add(new GvVaoLopKetQua
                {
                    NguoiDungId = nguoiId, KetQua = kq, LyDo = lyDo, GioVao = v.GioVao.ToOffset(Vn.Offset),
                    PhutMuon = v.PhutMuon, VaiTro = v.VaiTro,
                });
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        await truLuong.GuiThongBaoCho();

        // Khoản trừ tự động hiện có của từng người (kể cả khi giu_nguyen).
        var nguoiIds = ketQua.Where(k => k.KetQua != BoQua).Select(k => k.NguoiDungId).ToList();
        var khoan = await db.KhoanTruLuongs.AsNoTracking()
            .Where(k => k.BuoiHocId == buoiId && nguoiIds.Contains(k.NguoiDungId) && k.MaLoi == MaLoiTruLuong.VaoLopMuon && k.Nguon == NguonKhoanTru.TuDong)
            .ToListAsync();
        foreach (var k in ketQua)
            k.KhoanTru = TruLuongService.TomTat(khoan.FirstOrDefault(x => x.NguoiDungId == k.NguoiDungId), buoi.TrangThai);
        return new GvVaoLopOnlineOutput { BuoiId = buoiId, KetQua = ketQua };
    }

    // ───────────────────────── Điểm danh giáo viên theo buổi (§8b) ─────────────────────────

    /// <summary>
    /// GET /buoi-hoc/{id}/gv-vao-lop: mục "Giáo viên" trong điểm danh của buổi. Mỗi người dạy của buổi (GV / dạy thay / trợ giảng / danh sách
    /// người dạy) và người khác có giờ vào, kèm giờ vào, phút muộn, khoản trừ. Admin và Quản lý của lớp thấy cả buổi; người dạy buổi đó chỉ thấy
    /// dòng của mình. Chỉ Admin sửa được.
    /// </summary>
    public async Task<GvVaoLopBuoiOutput> CuaBuoi(NguoiDung user, Guid buoiId)
    {
        var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId) ?? throw ApiException.NotFound(KhongThayBuoi);
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == buoi.LopHocId)
            ?? throw ApiException.NotFound(KhongThayBuoi);
        var laAdmin = user.CoVaiTro(Roles.Admin);
        var xemCaBuoi = laAdmin || (user.CoVaiTro(Roles.QuanLy) && lop.QuanLyId == user.Id);
        if (!xemCaBuoi) await db.KiemTraBuoi(user, buoi, ghi: false);

        var rows = await db.BuoiHocGiaoViens.AsNoTracking().Where(x => x.BuoiHocId == buoiId).ToListAsync();
        var nguoiDay = buoi.NguoiDay(lop, rows);
        var huong = buoi.NguoiHuongLuong(lop, rows);
        var vao = await db.GvVaoLops.AsNoTracking().Where(v => v.BuoiHocId == buoiId).ToDictionaryAsync(v => v.NguoiDungId);
        var khoan = await db.KhoanTruLuongs.AsNoTracking()
            .Where(k => k.BuoiHocId == buoiId && k.MaLoi == MaLoiTruLuong.VaoLopMuon && k.Nguon == NguonKhoanTru.TuDong)
            .ToListAsync();
        var ids = nguoiDay.Concat(vao.Keys).Distinct().ToList();
        if (!xemCaBuoi) ids = ids.Where(id => id == user.Id).ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => ids.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        var bayGio = Vn.Now;

        string Nhan(Guid id) =>
            !nguoiDay.Contains(id) ? "Không dạy buổi này"
            : id == lop.TroGiangId && !huong.Contains(id) ? "Trợ giảng"
            : rows.Count == 0 && buoi.GiaoVienThayId == id ? "Dạy thay"
            : id == lop.TroGiangId ? "Trợ giảng"
            : "Giáo viên";

        var ds = ids.Select(id =>
        {
            vao.TryGetValue(id, out var v);
            return new GvVaoLopBuoiItem
            {
                NguoiDungId = id, HoTen = ten.GetValueOrDefault(id) ?? "", VaiTroNhan = Nhan(id), HuongLuong = huong.Contains(id),
                GioVao = v?.GioVao.ToOffset(Vn.Offset), PhutMuon = v?.PhutMuon, Nguon = v?.Nguon,
                TinhTrang = v is not null ? (v.PhutMuon >= 1 ? TinhTrangVaoLop.Muon : TinhTrangVaoLop.DungGio)
                    : buoi.NgayGio > bayGio ? TinhTrangVaoLop.ChuaDenGio : TinhTrangVaoLop.ChuaVao,
                KhoanTru = TruLuongService.TomTat(khoan.FirstOrDefault(k => k.NguoiDungId == id), buoi.TrangThai),
            };
        })
            // Người dạy trước (theo thứ tự của buổi), người khác sau.
            .OrderBy(x => nguoiDay.Contains(x.NguoiDungId) ? nguoiDay.IndexOf(x.NguoiDungId) : int.MaxValue)
            .ThenBy(x => x.HoTen, StringComparer.Ordinal)
            .ToList();
        return new GvVaoLopBuoiOutput { Ds = ds, SuaDuoc = laAdmin };
    }

    /// <summary>
    /// PUT /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId} (Admin): nhập / sửa tay giờ vào lớp của một người dạy buổi (lớp offline, hoặc lớp online
    /// bị sót / sai). Lưu thành dòng <c>gv_vao_lop</c> nguồn <c>thu_cong</c>, tính phút muộn và khoản trừ như giờ vào online (§6).
    /// Lớp học online gửi sau đó không ghi đè dòng thủ công.
    /// </summary>
    public async Task<GvVaoLopBuoiItem> GhiThuCong(NguoiDung user, Guid buoiId, Guid nguoiId, GhiGvVaoLopInput input)
    {
        if (string.IsNullOrWhiteSpace(input.GioVao)) throw ApiException.BadRequest("Thiếu giờ vào lớp");
        var gio = DiemDanhOnline.DocGio(input.GioVao) ?? throw ApiException.BadRequest("Giờ vào lớp không hợp lệ");
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            // Cùng thứ tự khoá với A6 (buoi_hoc trước) để không ghi chồng với lớp học online.
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM buoi_hoc WHERE id = {buoiId} FOR UPDATE");
            var buoi = await db.BuoiHocs.AsNoTracking().FirstOrDefaultAsync(b => b.Id == buoiId) ?? throw ApiException.NotFound(KhongThayBuoi);
            var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == buoi.LopHocId) ?? throw ApiException.NotFound(KhongThayBuoi);
            if (buoi.TrangThai == BuoiStatus.Huy) throw ApiException.Conflict("Buổi học đã hủy");
            var rows = await db.BuoiHocGiaoViens.AsNoTracking().Where(x => x.BuoiHocId == buoiId).ToListAsync();
            if (!buoi.NguoiDay(lop, rows).Contains(nguoiId)) throw ApiException.BadRequest("Người này không dạy buổi học này");
            var ketThuc = buoi.NgayGio.AddMinutes(buoi.ThoiLuong ?? 90);
            if (gio < buoi.NgayGio.AddMinutes(-120) || gio > ketThuc.AddMinutes(240))
                throw ApiException.BadRequest("Giờ vào lớp phải từ 2 giờ trước giờ học tới 4 giờ sau giờ kết thúc buổi");
            if (gio > Vn.Now.AddMinutes(5)) throw ApiException.BadRequest("Giờ vào lớp ở tương lai");

            var v = await db.GvVaoLops.FirstOrDefaultAsync(x => x.BuoiHocId == buoiId && x.NguoiDungId == nguoiId);
            if (v is null)
            {
                v = new GvVaoLop { Id = Guid.NewGuid(), BuoiHocId = buoiId, NguoiDungId = nguoiId, LopHocId = lop.Id };
                db.GvVaoLops.Add(v);
            }
            v.GioVao = gio;
            v.Nguon = NguonVaoLop.ThuCong;
            v.PhutMuon = LuatTruLuong.PhutMuon(gio, buoi.NgayGio);
            v.VaiTro = VaiTroVaoLop.NguoiDay;
            await truLuong.ApVaoLopMuon(v, buoi, lop, rows, tuTinhLai: false);
            await db.Luu(ApiException.BadRequest);
            await tx.CommitAsync();
        }
        await truLuong.GuiThongBaoCho();
        return (await CuaBuoi(user, buoiId)).Ds.First(x => x.NguoiDungId == nguoiId);
    }

    /// <summary>
    /// DELETE /buoi-hoc/{id}/gv-vao-lop/{nguoiDungId} (Admin): xoá giờ vào (về "Chưa vào lớp") cùng khoản trừ tự động đang áp dụng của nó
    /// (khoản đã miễn giữ nguyên). Sau đó lớp học online lại ghi được nếu còn trong hạn 48 giờ.
    /// </summary>
    public async Task XoaGioVao(Guid buoiId, Guid nguoiId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT 1 FROM buoi_hoc WHERE id = {buoiId} FOR UPDATE");
        var v = await db.GvVaoLops.FirstOrDefaultAsync(x => x.BuoiHocId == buoiId && x.NguoiDungId == nguoiId)
            ?? throw ApiException.NotFound("Chưa có giờ vào lớp của người này ở buổi học này");
        db.GvVaoLops.Remove(v);
        await truLuong.XoaKhoanApDungCua(v);
        await db.Luu(ApiException.BadRequest);
        await tx.CommitAsync();
    }

    // ───────────────────────── Tính lại khi buổi đổi ─────────────────────────

    /// <summary>
    /// Sau khi đổi giờ / thời lượng / người dạy của buổi (§4): giờ vào theo lịch cũ (trước S mới − 120 phút) bị xoá
    /// cùng khoản tự động đang áp dụng; còn lại tính lại phút muộn, vai trò và khoản trừ. Ngày của mọi khoản gắn buổi (cả thủ công)
    /// theo giờ buổi hiện tại để vào đúng kỳ lương. Buổi hủy: không xoá gì.
    /// </summary>
    public Task TinhLaiBuoi(Guid buoiId) => TinhLaiCacBuoi([buoiId]);

    /// <summary>Tính lại mọi buổi của lớp có giờ vào lớp hoặc khoản trừ (sau khi đổi GV của lớp: người hưởng lương các buổi đổi theo).</summary>
    public async Task TinhLaiLop(Guid lopId)
    {
        var ids = await db.GvVaoLops.Where(v => v.LopHocId == lopId).Select(v => v.BuoiHocId)
            .Union(db.KhoanTruLuongs.Where(k => k.LopHocId == lopId && k.BuoiHocId != null).Select(k => k.BuoiHocId!.Value))
            .ToListAsync();
        await TinhLaiCacBuoi(ids);
    }

    /// <summary>Như <see cref="TinhLaiBuoi"/> cho nhiều buổi, một lần lưu.</summary>
    public async Task TinhLaiCacBuoi(IReadOnlyCollection<Guid> buoiIds)
    {
        if (buoiIds.Count == 0) return;
        var ids = buoiIds.Distinct().ToList();
        var buois = await db.BuoiHocs.AsNoTracking().Where(b => ids.Contains(b.Id)).ToDictionaryAsync(b => b.Id);
        if (buois.Count == 0) return;
        ids = buois.Keys.ToList();

        // Ngày tính kỳ lương của khoản gắn buổi = giờ buổi hiện tại (khoản tự động và thủ công, kể cả đã miễn).
        foreach (var k in await db.KhoanTruLuongs.Where(k => k.BuoiHocId != null && ids.Contains(k.BuoiHocId.Value)).ToListAsync())
        {
            var ngay = buois[k.BuoiHocId!.Value].NgayGio;
            if (k.Ngay != ngay) k.Ngay = ngay;
        }

        var dong = await db.GvVaoLops.Where(x => ids.Contains(x.BuoiHocId)).ToListAsync();
        var lopIds = buois.Values.Select(b => b.LopHocId).Distinct().ToList();
        var lops = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id);
        var rows = (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => ids.Contains(x.BuoiHocId)).ToListAsync()).ToLookup(x => x.BuoiHocId);
        foreach (var v in dong)
        {
            var buoi = buois[v.BuoiHocId];
            if (v.GioVao < buoi.NgayGio.AddMinutes(-120))
            {
                db.GvVaoLops.Remove(v);
                await truLuong.XoaKhoanApDungCua(v);
                continue;
            }
            await TinhLaiDong(v, buoi, lops[buoi.LopHocId], rows[buoi.Id].ToList(), tuTinhLai: false);
        }
        await db.SaveChangesAsync();
        await truLuong.GuiThongBaoCho();
    }

    /// <summary>Buổi có giờ vào lớp của giáo viên (đổi giờ buổi này làm thay đổi khoản trừ lương).</summary>
    public Task<bool> CoGioVao(Guid buoiId) => db.GvVaoLops.AnyAsync(v => v.BuoiHocId == buoiId);

    private async Task<TruLuongService.KetQuaAp> TinhLaiDong(GvVaoLop v, BuoiHoc buoi, LopHoc lop, List<BuoiHocGiaoVien> rows, bool tuTinhLai)
    {
        v.PhutMuon = LuatTruLuong.PhutMuon(v.GioVao, buoi.NgayGio);
        v.VaiTro = buoi.NguoiDay(lop, rows).Contains(v.NguoiDungId) ? VaiTroVaoLop.NguoiDay : VaiTroVaoLop.Khac;
        return await truLuong.ApVaoLopMuon(v, buoi, lop, rows, tuTinhLai);
    }

    /// <summary>"Tính lại khoản trừ" (§5): áp cấu hình hiện tại cho mọi giờ vào lớp có buổi trong [tu, den] (theo ngày buổi).</summary>
    public async Task<TinhLaiTruLuongOutput> TinhLaiKhoang(TinhLaiTruLuongInput input)
    {
        var (tu, den) = KhoangNgay(input.Tu, input.Den);
        var kq = new TinhLaiTruLuongOutput();
        var dong = await db.GvVaoLops
            .Where(v => db.BuoiHocs.Any(b => b.Id == v.BuoiHocId && b.NgayGio >= tu && b.NgayGio < den))
            .OrderBy(v => v.BuoiHocId).ToListAsync();
        var buoiIds = dong.Select(v => v.BuoiHocId).Distinct().ToList();
        var buoi = await db.BuoiHocs.AsNoTracking().Where(b => buoiIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id);
        var lopIds = buoi.Values.Select(b => b.LopHocId).Distinct().ToList();
        var lop = await db.LopHocs.AsNoTracking().IgnoreQueryFilters().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id);
        var rows = (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId)).ToListAsync()).ToLookup(x => x.BuoiHocId);
        foreach (var v in dong)
        {
            var b = buoi[v.BuoiHocId];
            switch (await TinhLaiDong(v, b, lop[b.LopHocId], rows[b.Id].ToList(), tuTinhLai: true))
            {
                case TruLuongService.KetQuaAp.Tao: kq.Tao++; break;
                case TruLuongService.KetQuaAp.Sua: kq.Sua++; break;
                case TruLuongService.KetQuaAp.Xoa: kq.Xoa++; break;
            }
        }
        await db.Luu(ApiException.BadRequest);
        await truLuong.GuiThongBaoCho();
        return kq;
    }

    /// <summary>[tu, den + 1 ngày) theo ngày VN (yyyy-MM-dd); mặc định đầu tháng này → hôm nay; tối đa 62 ngày.</summary>
    private static (DateTimeOffset Tu, DateTimeOffset Den) KhoangNgay(string? tuStr, string? denStr)
    {
        static DateTimeOffset? Doc(string? s) =>
            DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? Vn.Date(d.Year, d.Month, d.Day) : null;
        var homNay = Vn.DauNgay(Vn.Now);
        var tu = Doc(tuStr) ?? (string.IsNullOrEmpty(tuStr) ? Vn.DauThang(Vn.Now) : throw ApiException.BadRequest("Ngày bắt đầu không hợp lệ"));
        var den = Doc(denStr) ?? (string.IsNullOrEmpty(denStr) ? homNay : throw ApiException.BadRequest("Ngày kết thúc không hợp lệ"));
        if (den < tu || (den - tu).TotalDays > 62) throw ApiException.BadRequest("Khoảng thời gian không hợp lệ (tối đa 62 ngày)");
        return (tu, den.AddDays(1));
    }

    // ───────────────────────── Báo cáo ─────────────────────────

    /// <summary>GET /gv-vao-lop (§8): mỗi (buổi online, người hưởng lương) trong khoảng, kèm giờ vào và khoản trừ.</summary>
    public async Task<BaoCaoGvVaoLop> BaoCao(NguoiDung user, string tuStr, string denStr, string giaoVienId, string lopHocId,
        string tinhTrang, bool kemNguoiKhac)
    {
        var (tu, den) = KhoangNgay(tuStr, denStr);
        Guid? gvId = null, lopId = null;
        if (giaoVienId != "") gvId = Guid.TryParse(giaoVienId, out var g) ? g : throw ApiException.BadRequest("giao_vien_id không hợp lệ");
        if (lopHocId != "") lopId = Guid.TryParse(lopHocId, out var l) ? l : throw ApiException.BadRequest("lop_hoc_id không hợp lệ");

        var qLop = db.LopHocs.AsNoTracking().Where(x => x.HinhThuc == HinhThuc.Online);
        if (!user.CoVaiTro(Roles.Admin))
        {
            var uid = user.Id;
            qLop = qLop.Where(x => x.QuanLyId == uid);
        }
        if (lopId is { } li) qLop = qLop.Where(x => x.Id == li);
        var lops = await qLop.ToDictionaryAsync(x => x.Id);
        var lopIds = lops.Keys.ToList();
        var buois = await db.BuoiHocs.AsNoTracking()
            .Where(b => lopIds.Contains(b.LopHocId) && b.TrangThai != BuoiStatus.Huy && b.NgayGio >= tu && b.NgayGio < den)
            .ToListAsync();
        var buoiIds = buois.Select(b => b.Id).ToList();
        var rows = (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId)).ToListAsync()).ToLookup(x => x.BuoiHocId);
        var vao = (await db.GvVaoLops.AsNoTracking().Where(v => buoiIds.Contains(v.BuoiHocId)).ToListAsync())
            .ToDictionary(v => (v.BuoiHocId, v.NguoiDungId));
        var khoan = (await db.KhoanTruLuongs.AsNoTracking()
                .Where(k => k.BuoiHocId != null && buoiIds.Contains(k.BuoiHocId.Value) && k.MaLoi == MaLoiTruLuong.VaoLopMuon && k.Nguon == NguonKhoanTru.TuDong)
                .ToListAsync())
            .ToDictionary(k => (k.BuoiHocId!.Value, k.NguoiDungId));

        var bayGio = Vn.Now;
        var ds = new List<DongGvVaoLop>();
        foreach (var b in buois)
        {
            var lop = lops[b.LopHocId];
            var huong = b.NguoiHuongLuong(lop, rows[b.Id]);
            var nguoi = huong.Select(id => (id, true)).ToList();
            if (kemNguoiKhac)
                nguoi.AddRange(vao.Values.Where(v => v.BuoiHocId == b.Id && !huong.Contains(v.NguoiDungId)).Select(v => (v.NguoiDungId, false)));
            foreach (var (id, laHuong) in nguoi)
            {
                if (gvId is { } gid && id != gid) continue;
                vao.TryGetValue((b.Id, id), out var v);
                khoan.TryGetValue((b.Id, id), out var k);
                ds.Add(new DongGvVaoLop
                {
                    BuoiHocId = b.Id, NgayGio = b.NgayGio.ToOffset(Vn.Offset), ThoiLuong = b.ThoiLuong ?? 90,
                    LopHocId = lop.Id, LopTen = lop.Ten, MaLop = lop.MaLop, NguoiDungId = id,
                    LaDayThay = b.GiaoVienThayId == id,
                    VaiTro = laHuong ? VaiTroVaoLop.NguoiDay : v?.VaiTro ?? VaiTroVaoLop.Khac,
                    GioVao = v?.GioVao.ToOffset(Vn.Offset), PhutMuon = v?.PhutMuon,
                    TinhTrang = v is not null ? (v.PhutMuon >= 1 ? TinhTrangVaoLop.Muon : TinhTrangVaoLop.DungGio)
                        : b.NgayGio > bayGio ? TinhTrangVaoLop.ChuaDenGio : TinhTrangVaoLop.ChuaVao,
                    KhoanTru = TruLuongService.TomTat(k, b.TrangThai),
                });
            }
        }
        var nguoiIds = ds.Select(d => d.NguoiDungId).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => nguoiIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        foreach (var d in ds) d.HoTen = ten.GetValueOrDefault(d.NguoiDungId) ?? "";

        var tomTat = new TomTatGvVaoLop
        {
            SoLuot = ds.Count(d => d.TinhTrang != TinhTrangVaoLop.ChuaDenGio),
            DungGio = ds.Count(d => d.TinhTrang == TinhTrangVaoLop.DungGio),
            Muon = ds.Count(d => d.TinhTrang == TinhTrangVaoLop.Muon),
            ChuaVao = ds.Count(d => d.TinhTrang == TinhTrangVaoLop.ChuaVao),
            TongTru = ds.Where(d => d.KhoanTru is { TinhVaoLuong: true }).Sum(d => d.KhoanTru!.SoTien),
        };
        if (tinhTrang != "") ds = ds.Where(d => d.TinhTrang == tinhTrang).ToList();
        ds = ds.OrderByDescending(d => d.NgayGio).ThenBy(d => d.HoTen, StringComparer.Ordinal).ToList();
        return new BaoCaoGvVaoLop { Ds = ds, TomTat = tomTat };
    }

    /// <summary>GET /lop-hoc/{id}/gv-vao-lop: mọi lượt vào lớp của các buổi lớp. Chỉ Admin / Quản lý của lớp.</summary>
    public async Task<List<GvVaoLopCuaLop>> CuaLop(NguoiDung user, Guid lopId)
    {
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId) ?? throw ApiException.NotFound("Không tìm thấy lớp học");
        if (!user.CoVaiTro(Roles.Admin) && !(user.CoVaiTro(Roles.QuanLy) && lop.QuanLyId == user.Id))
            throw ApiException.Forbidden("Bạn không phụ trách lớp này");
        var ds = await db.GvVaoLops.AsNoTracking()
            .Where(v => v.LopHocId == lopId && db.BuoiHocs.Any(b => b.Id == v.BuoiHocId)).ToListAsync();
        var buoiIds = ds.Select(v => v.BuoiHocId).Distinct().ToList();
        var trangThai = await db.BuoiHocs.AsNoTracking().Where(b => buoiIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, b => b.TrangThai);
        var khoan = await db.KhoanTruLuongs.AsNoTracking()
            .Where(k => k.BuoiHocId != null && buoiIds.Contains(k.BuoiHocId.Value) && k.MaLoi == MaLoiTruLuong.VaoLopMuon && k.Nguon == NguonKhoanTru.TuDong)
            .ToListAsync();
        var nguoiIds = ds.Select(v => v.NguoiDungId).Distinct().ToList();
        var ten = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => nguoiIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.HoTen);
        return ds.OrderBy(v => v.GioVao).Select(v => new GvVaoLopCuaLop
        {
            BuoiHocId = v.BuoiHocId, NguoiDungId = v.NguoiDungId, HoTen = ten.GetValueOrDefault(v.NguoiDungId) ?? "",
            GioVao = v.GioVao.ToOffset(Vn.Offset), PhutMuon = v.PhutMuon, VaiTro = v.VaiTro, Nguon = v.Nguon,
            KhoanTru = TruLuongService.TomTat(khoan.FirstOrDefault(k => k.BuoiHocId == v.BuoiHocId && k.NguoiDungId == v.NguoiDungId),
                trangThai.GetValueOrDefault(v.BuoiHocId)),
        }).ToList();
    }

    /// <summary>
    /// Lương của tôi (§7): các buổi online (và buổi offline có giờ vào Admin nhập), không hủy, trong tháng, đã bắt đầu, mà mình hưởng lương; kèm giờ vào. Không có → null.
    /// </summary>
    public async Task<List<GioVaoLopCuaToi>?> CuaToi(Guid userId, DateTimeOffset tu, DateTimeOffset den)
    {
        var bayGio = Vn.Now;
        var buois = await db.BuoiHocs.AsNoTracking()
            .Where(b => b.NgayGio >= tu && b.NgayGio < den && b.NgayGio <= bayGio && b.TrangThai != BuoiStatus.Huy)
            // Lớp online, hoặc buổi lớp offline mà Admin đã nhập giờ vào của mình.
            .Where(b => db.LopHocs.Any(l => l.Id == b.LopHocId && l.HinhThuc == HinhThuc.Online)
                || db.GvVaoLops.Any(v => v.BuoiHocId == b.Id && v.NguoiDungId == userId))
            .Where(b => b.GiaoVienThayId == userId
                || db.LopHocs.Any(l => l.Id == b.LopHocId && l.GiaoVienId == userId)
                || db.BuoiHocGiaoViens.Any(j => j.BuoiHocId == b.Id && j.NguoiDungId == userId))
            .OrderBy(b => b.NgayGio).ToListAsync();
        if (buois.Count == 0) return null;
        var buoiIds = buois.Select(b => b.Id).ToList();
        var lopIds = buois.Select(b => b.LopHocId).Distinct().ToList();
        var lops = await db.LopHocs.AsNoTracking().Where(l => lopIds.Contains(l.Id)).ToDictionaryAsync(l => l.Id);
        var rows = (await db.BuoiHocGiaoViens.AsNoTracking().Where(x => buoiIds.Contains(x.BuoiHocId)).ToListAsync()).ToLookup(x => x.BuoiHocId);
        var vao = await db.GvVaoLops.AsNoTracking().Where(v => buoiIds.Contains(v.BuoiHocId) && v.NguoiDungId == userId)
            .ToDictionaryAsync(v => v.BuoiHocId);
        var ds = buois.Where(b => lops.ContainsKey(b.LopHocId) && b.NguoiHuongLuong(lops[b.LopHocId], rows[b.Id]).Contains(userId))
            .Select(b =>
            {
                vao.TryGetValue(b.Id, out var v);
                return new GioVaoLopCuaToi
                {
                    BuoiHocId = b.Id.ToString(), NgayGio = b.NgayGio.ToOffset(Vn.Offset), LopTen = lops[b.LopHocId].Ten,
                    GioVao = v?.GioVao.ToOffset(Vn.Offset), PhutMuon = v?.PhutMuon,
                };
            }).ToList();
        return ds.Count == 0 ? null : ds;
    }
}
