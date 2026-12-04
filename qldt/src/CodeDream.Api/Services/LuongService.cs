using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using static CodeDream.Api.Services.GoCompat;

namespace CodeDream.Api.Services;

/// <summary>Dòng phẳng đọc từ truy vấn lương (tên thuộc tính khớp alias cột).</summary>
public class RowLuong
{
    public Guid GvId { get; set; }
    public string? GvTen { get; set; }
    public decimal? GvRate { get; set; }
    public string? BacTen { get; set; }
    public string? BacDonVi { get; set; }
    public decimal? BacDonGia { get; set; }
    public Guid BuoiId { get; set; }
    public DateTimeOffset NgayGio { get; set; }
    public int? ThoiLuong { get; set; }
    public string? Phong { get; set; }
    public string? TrangThai { get; set; }
    public bool LaDayThay { get; set; }
    public Guid LopId { get; set; }
    public string? LopTen { get; set; }
    public string? KhoaTen { get; set; }
    public string? Mon { get; set; }
    public string? CapDo { get; set; }
}

public class RowSale
{
    public Guid Id { get; set; }
    public string? HoTen { get; set; }
    public decimal? Rate { get; set; }
}

public class RowLeadChot
{
    public string? Ten { get; set; }
    public string? Nguon { get; set; }
    public DateTimeOffset NgayChot { get; set; }
}

public class LuongService(AppDb db)
{
    /// <summary>
    /// Tổng hợp lương GV trong tháng; giaoVienId rỗng = mọi GV. Chỉ tính buổi đã dạy / dạy bù;
    /// người dạy = danh sách giáo viên của buổi nếu có, else GV dạy thay, else GV lớp. Đơn giá theo bậc của từng người. Không có dòng → null (slice nil của Go).
    /// Lương thực nhận = lương theo buổi (trước trừ) + khoản cộng của tháng − khoản trừ.
    /// </summary>
    public async Task<List<LuongGiaoVien>?> BaoCaoThang(DateTimeOffset tu, DateTimeOffset den, string giaoVienId)
    {
        Guid? motNguoi = null;
        if (giaoVienId != "")
        {
            // Go so sánh chuỗi với cột uuid: chuỗi sai làm Postgres báo lỗi → 500.
            if (!Guid.TryParse(giaoVienId, out var gv)) throw ApiException.ServerError("Không lấy được báo cáo lương");
            motNguoi = gv;
        }
        var rows = await DocBuoiDay(tu, den, motNguoi);

        // Gom theo giáo viên, giữ thứ tự xuất hiện.
        var idx = new Dictionary<Guid, LuongGiaoVien>();
        List<LuongGiaoVien>? ketQua = null;
        foreach (var r in rows)
        {
            if (!idx.TryGetValue(r.GvId, out var g))
            {
                g = new LuongGiaoVien
                {
                    GiaoVienId = r.GvId.ToString(), GiaoVienTen = r.GvTen ?? "", BacTen = r.BacTen ?? "",
                    LuongMoiBuoi = r.BacTen is null ? F(r.GvRate) : F(r.BacDonGia),
                    DonViLuong = r.BacTen is null ? CodeDream.Shared.Models.DonViLuong.Buoi : r.BacDonVi ?? CodeDream.Shared.Models.DonViLuong.Gio,
                    ChiTiet = [],
                };
                idx[r.GvId] = g;
                (ketQua ??= []).Add(g);
            }
            g.SoBuoiDay++;
            g.TongPhut += r.ThoiLuong ?? 0;
            if (r.LaDayThay) g.SoBuoiDayThay++;
            g.ChiTiet!.Add(new BuoiDayItem
            {
                BuoiId = r.BuoiId.ToString(), NgayGio = r.NgayGio.ToOffset(Vn.Offset), LopId = r.LopId.ToString(),
                LopTen = r.LopTen ?? "", KhoaTen = r.KhoaTen ?? "", Mon = r.Mon ?? "", CapDo = r.CapDo ?? "", Phong = r.Phong ?? "",
                ThoiLuong = r.ThoiLuong ?? 0, TrangThai = r.TrangThai ?? "", LaDayThay = r.LaDayThay,
            });
        }
        await GanKhoanTruVaCong(idx, () => ketQua ??= [], tu, den, motNguoi);
        foreach (var g in ketQua ?? [])
        {
            g.LuongTruocTru = SoLuongTinh(g) * g.LuongMoiBuoi;
            g.LuongThucNhan = g.LuongTruocTru + g.TongCong - g.TongTru;
        }
        return ketQua;
    }

    /// <summary>Buổi đã dạy / dạy bù trong [tu, den), mỗi (buổi, người dạy) một dòng; sắp theo tên GV rồi giờ. Virtual để thử không cần Postgres.</summary>
    protected virtual async Task<List<RowLuong>> DocBuoiDay(DateTimeOffset tu, DateTimeOffset den, Guid? giaoVienId)
    {
        var sql = """
            SELECT nd.id AS "GvId", nd.ho_ten AS "GvTen", nd.luong_moi_buoi AS "GvRate",
                bh.id AS "BuoiId", bh.ngay_gio AS "NgayGio", bh.thoi_luong AS "ThoiLuong", bh.phong AS "Phong", bh.trang_thai AS "TrangThai",
                (bh.giao_vien_thay_id IS NOT DISTINCT FROM nd.id) AS "LaDayThay",
                bg.ten AS "BacTen", bg.don_vi AS "BacDonVi", bg.don_gia AS "BacDonGia",
                lh.id AS "LopId", lh.ten AS "LopTen",
                kh.ten AS "KhoaTen", kh.mon AS "Mon", kh.cap_do AS "CapDo"
            FROM buoi_hoc bh
            JOIN lop_hoc lh ON lh.id = bh.lop_hoc_id
            JOIN khoa_hoc kh ON kh.id = lh.khoa_hoc_id
            CROSS JOIN LATERAL (
                SELECT j.nguoi_dung_id AS gv FROM buoi_hoc_giao_vien j WHERE j.buoi_hoc_id = bh.id AND j.deleted_at IS NULL
                UNION ALL
                SELECT COALESCE(bh.giao_vien_thay_id, lh.giao_vien_id)
                WHERE NOT EXISTS (SELECT 1 FROM buoi_hoc_giao_vien j2 WHERE j2.buoi_hoc_id = bh.id AND j2.deleted_at IS NULL)
            ) d
            JOIN nguoi_dung nd ON nd.id = d.gv
            LEFT JOIN bac_giao_vien bg ON bg.id = nd.bac_giao_vien_id AND bg.deleted_at IS NULL
            WHERE bh.deleted_at IS NULL AND bh.ngay_gio >= {0} AND bh.ngay_gio < {1}
              AND bh.trang_thai IN ({2}, {3})
            """;
        object[] args = [Utc(tu), Utc(den), BuoiStatus.DaDay, BuoiStatus.DayBu];
        if (giaoVienId is { } gv)
        {
            sql += " AND d.gv = {4}";
            args = [.. args, gv];
        }
        sql += " ORDER BY nd.ho_ten ASC, bh.ngay_gio ASC";
        return await db.Database.SqlQueryRaw<RowLuong>(sql, args).ToListAsync();
    }

    /// <summary>
    /// Khoản trừ lương trong [tu, den) (qldt/docs/tru-luong-gv.md §7) và khoản cộng lương của tháng: gắn vào từng giáo viên; người có
    /// khoản trừ / cộng mà không có buổi dạy trong tháng vẫn có dòng (0 buổi) để tổng chi trả đúng. TongTru chỉ gồm khoản áp dụng không
    /// gắn buổi, hoặc gắn buổi được trả lương trong báo cáo này (chưa xoá, <c>da_day</c> / <c>day_bu</c>) — xem
    /// <see cref="TruLuongService.TinhTrangBuoi"/>.
    /// </summary>
    private async Task GanKhoanTruVaCong(Dictionary<Guid, LuongGiaoVien> idx, Func<List<LuongGiaoVien>> ds, DateTimeOffset tu, DateTimeOffset den, Guid? nguoiDungId)
    {
        var khoan = await KhoanTruThang(tu, den, nguoiDungId);
        var cong = await KhoanCongThang(ThangStr(tu), nguoiDungId);
        if (khoan.Count == 0 && cong.Count == 0) return;
        var thieu = khoan.Select(k => k.NguoiDungId).Concat(cong.Select(k => k.NguoiDungId)).Distinct().Where(id => !idx.ContainsKey(id)).ToList();
        if (thieu.Count > 0)
        {
            var nguoi = await db.NguoiDungs.IgnoreQueryFilters().AsNoTracking().Where(u => thieu.Contains(u.Id))
                .Select(u => new { u.Id, u.HoTen, u.LuongMoiBuoi, u.BacGiaoVienId }).ToListAsync();
            var bacIds = nguoi.Select(n => n.BacGiaoVienId).OfType<Guid>().Distinct().ToList();
            var bac = await db.BacGiaoViens.AsNoTracking().Where(b => bacIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id);
            foreach (var n in nguoi.OrderBy(n => n.HoTen, StringComparer.Ordinal))
            {
                var b = n.BacGiaoVienId is { } bid ? bac.GetValueOrDefault(bid) : null;
                var g = new LuongGiaoVien
                {
                    GiaoVienId = n.Id.ToString(), GiaoVienTen = n.HoTen, BacTen = b?.Ten ?? "",
                    LuongMoiBuoi = b is null ? F(n.LuongMoiBuoi) : F(b.DonGia),
                    DonViLuong = b is null ? CodeDream.Shared.Models.DonViLuong.Buoi : b.DonVi,
                    ChiTiet = [],
                };
                idx[n.Id] = g;
                ds().Add(g);
            }
        }
        foreach (var nhom in khoan.GroupBy(k => k.NguoiDungId))
        {
            if (!idx.TryGetValue(nhom.Key, out var g)) continue;
            g.KhoanTru = nhom.ToList();
            g.TongTru = F(nhom.Where(k => k.TinhVaoLuong).Sum(k => k.SoTien));
        }
        foreach (var nhom in cong.GroupBy(k => k.NguoiDungId))
        {
            if (!idx.TryGetValue(nhom.Key, out var g)) continue;
            g.KhoanCong = nhom.ToList();
            g.TongCong = F(nhom.Sum(k => k.SoTien));
        }
    }

    /// <summary>
    /// Mọi khoản trừ (chưa xoá mềm) có ngày trong [tu, den), của mọi người hoặc một người; cũ trước mới sau.
    /// Bỏ qua khoản số tiền ≤ 0 (dữ liệu cũ, vd "trừ âm" nhập thẳng vào DB để cộng lương — cộng lương dùng khoản cộng).
    /// </summary>
    public async Task<List<KhoanTruItem>> KhoanTruThang(DateTimeOffset tu, DateTimeOffset den, Guid? nguoiDungId)
    {
        var q = db.KhoanTruLuongs.AsNoTracking().Where(k => k.Ngay >= tu && k.Ngay < den && k.SoTien > 0);
        if (nguoiDungId is { } id) q = q.Where(k => k.NguoiDungId == id);
        return await TruLuongService.Xuat(db, await q.OrderBy(k => k.Ngay).ThenBy(k => k.CreatedAt).ToListAsync());
    }

    /// <summary>Khoản cộng lương (chưa xoá mềm, số tiền &gt; 0) của tháng yyyy-MM, của mọi người hoặc một người; cũ trước mới sau.</summary>
    public async Task<List<KhoanCongItem>> KhoanCongThang(string thang, Guid? nguoiDungId)
    {
        var q = db.KhoanCongLuongs.AsNoTracking().Where(k => k.Thang == thang && k.SoTien > 0);
        if (nguoiDungId is { } id) q = q.Where(k => k.NguoiDungId == id);
        return await CongLuongService.Xuat(db, await q.OrderBy(k => k.CreatedAt).ToListAsync());
    }

    private static double SoLuongTinh(LuongGiaoVien g) =>
        g.DonViLuong == CodeDream.Shared.Models.DonViLuong.Gio ? g.TongPhut / 60.0 : g.SoBuoiDay;

    /// <summary>Đặt đơn giá cho một nhân viên (buổi/lead). Không có dòng nào khớp vẫn là thành công, như Go.</summary>
    public async Task CapNhatDonGia(string giaoVienId, decimal donGia)
    {
        if (!Guid.TryParse(giaoVienId, out var id)) throw ApiException.ServerError("Không cập nhật được đơn giá");
        if (await db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == id) is not { } u) return;
        u.LuongMoiBuoi = donGia;
        await db.SaveChangesAsync();
    }

    /// <summary>Lương tháng của giáo viên + sale; vaiTro rỗng = cả hai. Không có ai → null.</summary>
    public async Task<List<LuongNhanVien>?> LuongNhanVienThang(DateTimeOffset tu, DateTimeOffset den, string vaiTro)
    {
        List<LuongNhanVien>? ketQua = null;

        if (vaiTro is "" or Roles.GiaoVien)
        {
            foreach (var g in await BaoCaoThang(tu, den, "") ?? [])
            {
                var ct = new List<ChiTietLuong>(g.ChiTiet!.Count);
                foreach (var b in g.ChiTiet)
                {
                    var mo = $"{b.LopTen} · {(b.Mon != "" ? b.Mon : b.KhoaTen)} · {(b.Phong == "" ? "Online" : "P." + b.Phong)}";
                    if (b.LaDayThay) mo += " · (dạy thay)";
                    ct.Add(new ChiTietLuong { Ngay = b.NgayGio, MoTa = mo });
                }
                (ketQua ??= []).Add(new LuongNhanVien
                {
                    NguoiDungId = g.GiaoVienId, HoTen = g.GiaoVienTen, VaiTro = Roles.GiaoVien,
                    DonVi = CodeDream.Shared.Models.DonViLuong.Nhan(g.DonViLuong), SoLuong = SoLuongTinh(g), DonGia = g.LuongMoiBuoi,
                    Luong = g.LuongThucNhan, ChiTiet = ct,
                    LuongTruocTru = g.LuongTruocTru, TongTru = g.TongTru, KhoanTru = g.KhoanTru,
                    TongCong = g.TongCong, KhoanCong = g.KhoanCong,
                });
            }
        }

        if (CodeDream.Shared.TinhNang.Sale && vaiTro is "" or Roles.Sale)
        {
            foreach (var s in await LuongSale(tu, den)) (ketQua ??= []).Add(s);
        }
        return ketQua;
    }

    /// <summary>Lương sale = số lead chốt trong tháng × hoa hồng/lead (luong_moi_buoi).</summary>
    private async Task<List<LuongNhanVien>> LuongSale(DateTimeOffset tu, DateTimeOffset den)
    {
        var sales = await db.Database.SqlQuery<RowSale>($"""
            SELECT nd.id AS "Id", nd.ho_ten AS "HoTen", nd.luong_moi_buoi AS "Rate"
            FROM nguoi_dung nd
            JOIN nguoidung_vaitro nv ON nv.nguoi_dung_id = nd.id
            JOIN vai_tro vt ON vt.id = nv.vai_tro_id
            WHERE vt.ma = {Roles.Sale} AND nd.deleted_at IS NULL
            ORDER BY nd.ho_ten ASC
            """).ToListAsync();

        var ketQua = new List<LuongNhanVien>();
        foreach (var sl in sales)
        {
            var leads = await db.Database.SqlQuery<RowLeadChot>($"""
                SELECT ten AS "Ten", nguon AS "Nguon", ngay_chot AS "NgayChot"
                FROM lead
                WHERE sale_id = {sl.Id} AND trang_thai = {LeadStatus.Chot} AND deleted_at IS NULL
                  AND ngay_chot >= {Utc(tu)} AND ngay_chot < {Utc(den)}
                ORDER BY ngay_chot ASC
                """).ToListAsync();
            var ct = leads.Select(l => new ChiTietLuong
            {
                Ngay = l.NgayChot.ToOffset(Vn.Offset), MoTa = $"Chốt lead: {l.Ten} ({l.Nguon})",
            }).ToList();
            var rate = F(sl.Rate);
            ketQua.Add(new LuongNhanVien
            {
                NguoiDungId = sl.Id.ToString(), HoTen = sl.HoTen ?? "", VaiTro = Roles.Sale,
                DonVi = "lead chốt", SoLuong = leads.Count, DonGia = rate,
                Luong = leads.Count * rate, ChiTiet = ct, LuongTruocTru = leads.Count * rate,
            });
        }
        return ketQua;
    }

    /// <summary>Lương biến động của một nhân viên trong tháng (hoặc null).</summary>
    public virtual async Task<LuongNhanVien?> LuongMotNguoi(Guid userId, DateTimeOffset tu, DateTimeOffset den)
    {
        var id = userId.ToString();
        return (await LuongNhanVienThang(tu, den, ""))?.FirstOrDefault(x => x.NguoiDungId == id);
    }

    /// <summary>Bản ghi xác nhận lương của 1 nhân viên theo tháng (null nếu chưa có).</summary>
    public async Task<XacNhanLuong?> LayXacNhan(Guid userId, string thang)
    {
        var x = await db.XacNhanLuongs.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.Thang == thang);
        if (x is not null) await NapLichSu([x]);
        return x;
    }

    /// <summary>Gắn lịch sử ticket phản hồi (cũ trước mới sau); không có thì để null cho gọn JSON.</summary>
    private async Task NapLichSu(List<XacNhanLuong> ds)
    {
        var ids = ds.Select(x => x.Id).ToList();
        var ls = (await db.PhanHoiLuongLichSus.AsNoTracking().Where(h => ids.Contains(h.XacNhanLuongId))
            .OrderBy(h => h.CreatedAt).ToListAsync()).ToLookup(h => h.XacNhanLuongId);
        foreach (var x in ds) x.LichSu = ls.Contains(x.Id) ? ls[x.Id].ToList() : null;
    }

    /// <summary>Tạo/cập nhật xác nhận hoặc phản hồi lương.</summary>
    public async Task GhiXacNhan(Guid userId, string thang, string trangThai, string noiDung, double luong, int soLuong)
    {
        var x = await db.XacNhanLuongs.OrderBy(v => v.Id).FirstOrDefaultAsync(v => v.NguoiDungId == userId && v.Thang == thang);
        if (x is null)
        {
            db.XacNhanLuongs.Add(new XacNhanLuong
            {
                NguoiDungId = userId, Thang = thang, TrangThai = trangThai,
                LuongTinh = (decimal)luong, SoLuong = soLuong, NoiDung = noiDung, DaXem = false,
            });
        }
        else
        {
            x.TrangThai = trangThai;
            x.LuongTinh = (decimal)luong;
            x.SoLuong = soLuong;
            x.NoiDung = noiDung;
            x.DaXem = false;
            x.UpdatedAt = Vn.Now; // GORM luôn đổi updated_at khi có Updates
        }
        await db.SaveChangesAsync();
    }

    /// <summary>Hộp thư xác nhận/phản hồi lương cho admin (mới nhất trước).</summary>
    public async Task<List<XacNhanLuong>> DanhSachPhanHoi(string thang)
    {
        var q = db.XacNhanLuongs.AsNoTracking();
        if (thang != "") q = q.Where(x => x.Thang == thang);
        var ds = await q.OrderByDescending(x => x.CreatedAt).ToListAsync();
        await db.Preload<XacNhanLuong, NguoiDung>(ds, x => x.NguoiDungId, (x, p) => x.NguoiDung = p, n => n.Include(u => u.VaiTros));
        // Go: vai_tros omitempty — danh sách rỗng không xuất hiện trong JSON.
        foreach (var x in ds)
            if (x.NguoiDung is { VaiTros.Count: 0 } nd) nd.VaiTros = null;
        await NapLichSu(ds);
        return ds;
    }

    /// <summary>Đếm số phản hồi lương đang chờ nhân sự/quản lý xử lý (chờ sửa hoặc chờ đóng).</summary>
    public Task<long> DemPhanHoiChuaXem() =>
        db.XacNhanLuongs.LongCountAsync(x => x.TrangThai == XacNhanStatus.PhanHoi || x.TrangThai == XacNhanStatus.GvDongY);

    /// <summary>Đánh dấu một phản hồi đã xem. Không có dòng nào khớp vẫn là thành công, như Go.</summary>
    public async Task DanhDauDaXem(string id)
    {
        if (!Guid.TryParse(id, out var gid)) throw ApiException.ServerError("Không cập nhật được");
        if (await db.XacNhanLuongs.FirstOrDefaultAsync(x => x.Id == gid) is not { } x) return;
        x.DaXem = true;
        await db.SaveChangesAsync();
    }
}
