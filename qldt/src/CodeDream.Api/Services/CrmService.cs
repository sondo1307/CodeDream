using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Dtos;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeDream.Api.Services;

public class CrmService(AppDb db)
{
    public async Task<Lead> Tao(TaoLeadInput input)
    {
        var lead = new Lead
        {
            Ten = input.Ten!, SoDienThoai = input.SoDienThoai, Email = input.Email ?? "",
            Nguon = string.IsNullOrEmpty(input.Nguon) ? NguonLead.ThuCong : input.Nguon,
            QuanTam = input.QuanTam ?? "", GhiChu = input.GhiChu ?? "",
            TrangThai = LeadStatus.Moi, LichGoiKe = input.LichGoiKe,
        };
        if (!string.IsNullOrEmpty(input.SaleId)) lead.SaleId = Guid.Parse(input.SaleId);
        db.Leads.Add(lead);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            db.Entry(lead).State = EntityState.Detached;
            throw ApiException.ServerError("Không tạo được lead");
        }
        return lead;
    }

    public async Task<Lead> LayTheoId(Guid id) =>
        await db.Leads.AsNoTracking().Include(x => x.Sale).FirstOrDefaultAsync(x => x.Id == id)
        ?? throw ApiException.NotFound("Không tìm thấy lead");

    public async Task<(List<Lead> Ds, long Tong)> DanhSach(string tuKhoa, string trangThai, string nguon, string saleId, PhanTrang p)
    {
        var q = db.Leads.AsNoTracking();
        if (tuKhoa != "")
        {
            var kw = $"%{tuKhoa}%";
            q = q.Where(x => EF.Functions.ILike(x.Ten, kw) || EF.Functions.ILike(x.SoDienThoai!, kw));
        }
        if (trangThai != "") q = q.Where(x => x.TrangThai == trangThai);
        if (nguon != "") q = q.Where(x => x.Nguon == nguon);
        if (saleId != "")
        {
            // Go so sánh chuỗi với cột uuid: chuỗi sai làm Postgres báo lỗi → 500.
            if (!Guid.TryParse(saleId, out var sid)) throw ApiException.ServerError("Không lấy được danh sách");
            q = q.Where(x => x.SaleId == sid);
        }
        var tong = await q.LongCountAsync();
        var ds = await q.Include(x => x.Sale).OrderByDescending(x => x.CreatedAt).Skip(p.Offset).Take(p.KichThuoc).ToListAsync();
        return (ds, tong);
    }

    public async Task<Lead> CapNhat(Guid id, CapNhatLeadInput input)
    {
        var lead = await db.Leads.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy lead");
        var co = false;
        if (input.Ten is not null) { lead.Ten = input.Ten; co = true; }
        if (input.SoDienThoai is not null) { lead.SoDienThoai = input.SoDienThoai; co = true; }
        if (input.Email is not null) { lead.Email = input.Email; co = true; }
        if (input.Nguon is not null) { lead.Nguon = input.Nguon; co = true; }
        if (input.QuanTam is not null) { lead.QuanTam = input.QuanTam; co = true; }
        if (input.GhiChu is not null) { lead.GhiChu = input.GhiChu; co = true; }
        if (input.TrangThai is not null) { lead.TrangThai = input.TrangThai; co = true; }
        if (input.LichGoiKe is not null) { lead.LichGoiKe = input.LichGoiKe; co = true; }
        if (input.SaleId is not null)
        {
            if (input.SaleId == "") lead.SaleId = null;
            else if (Guid.TryParse(input.SaleId, out var sid)) lead.SaleId = sid;
            else throw ApiException.BadRequest("sale_id không hợp lệ");
            co = true;
        }
        if (co) lead.UpdatedAt = Vn.Now; // GORM luôn đổi updated_at khi có Updates
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e)
        {
            throw ApiException.BadRequest(DbLoi.Msg(e));
        }
        return await LayTheoId(id);
    }

    public async Task Xoa(Guid id)
    {
        var lead = await db.Leads.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy lead");
        db.Leads.Remove(lead);
        await db.SaveChangesAsync();
    }

    /// <summary>Chuyển lead thành hồ sơ học viên (FR-CRM-01, FR-CRM-04). Một SaveChanges = một transaction.</summary>
    public async Task<HocVien> Chot(Guid id, ChotLeadInput input)
    {
        var lead = await db.Leads.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw ApiException.NotFound("Không tìm thấy lead");
        var hv = new HocVien
        {
            HoTen = lead.Ten, SoDienThoai = lead.SoDienThoai ?? "", NgaySinh = input.NgaySinh,
            GioiTinh = "", Truong = input.Truong ?? "", Email = "", TaiKhoanOj = "",
            GhiChu = input.GhiChu ?? "", TrangThai = HocVienStatus.TiemNang,
        };
        db.HocViens.Add(hv);
        lead.TrangThai = LeadStatus.Chot;
        lead.NgayChot = Vn.Now;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw ApiException.ServerError("Không chốt được lead");
        }
        // Vào trung tâm là có tài khoản web học code ngay.
        await TaiKhoanHocSinh.Cap(db, hv);
        return hv;
    }

    /// <summary>Thống kê phễu chuyển đổi (FR-CRM-04).</summary>
    public async Task<ThongKePheu> ThongKePheu()
    {
        var rows = await db.Leads.AsNoTracking().GroupBy(x => x.TrangThai)
            .Select(g => new PhanLoaiPheu { TrangThai = g.Key, SoLuong = g.LongCount() }).ToListAsync();
        var tk = new ThongKePheu { Pheu = rows };
        foreach (var r in rows)
        {
            tk.Tong += r.SoLuong;
            if (r.TrangThai == LeadStatus.Chot) tk.DaChot = r.SoLuong;
        }
        if (tk.Tong > 0) tk.TyLeChuyenDoi = (double)tk.DaChot / tk.Tong * 100;
        return tk;
    }
}
