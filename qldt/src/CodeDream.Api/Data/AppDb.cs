using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CodeDream.Api.Data;

/// <summary>
/// EF Core ánh xạ đúng lược đồ PostgreSQL sẵn có (bảng/cột snake_case, xóa mềm qua deleted_at,
/// timestamptz đọc ra theo giờ Việt Nam).
/// </summary>
public class AppDb(DbContextOptions<AppDb> options, IHttpContextAccessor? http = null) : DbContext(options)
{
    public DbSet<VaiTro> VaiTros => Set<VaiTro>();
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<AnhQrNganHang> AnhQrNganHangs => Set<AnhQrNganHang>();
    public DbSet<HocVien> HocViens => Set<HocVien>();
    public DbSet<PhuHuynh> PhuHuynhs => Set<PhuHuynh>();
    public DbSet<KhoaHoc> KhoaHocs => Set<KhoaHoc>();
    public DbSet<LopHoc> LopHocs => Set<LopHoc>();
    public DbSet<BuoiHoc> BuoiHocs => Set<BuoiHoc>();
    public DbSet<BuoiHocGiaoVien> BuoiHocGiaoViens => Set<BuoiHocGiaoVien>();
    public DbSet<GhiDanh> GhiDanhs => Set<GhiDanh>();
    public DbSet<DiemDanh> DiemDanhs => Set<DiemDanh>();
    public DbSet<ThanhToan> ThanhToans => Set<ThanhToan>();
    public DbSet<BaiTapDanhGia> BaiTapDanhGias => Set<BaiTapDanhGia>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<ThongBao> ThongBaos => Set<ThongBao>();
    public DbSet<ThietBi> ThietBis => Set<ThietBi>();
    public DbSet<DonBaoNghi> DonBaoNghis => Set<DonBaoNghi>();
    public DbSet<XacNhanLuong> XacNhanLuongs => Set<XacNhanLuong>();
    public DbSet<CoSo> CoSos => Set<CoSo>();
    public DbSet<BacGiaoVien> BacGiaoViens => Set<BacGiaoVien>();
    public DbSet<LoiGiamSat> LoiGiamSats => Set<LoiGiamSat>();
    public DbSet<DonXinNghiGv> DonXinNghiGvs => Set<DonXinNghiGv>();
    public DbSet<DanhGiaBuoi> DanhGiaBuois => Set<DanhGiaBuoi>();
    public DbSet<DanhGiaCuoiKhoa> DanhGiaCuoiKhoas => Set<DanhGiaCuoiKhoa>();
    public DbSet<PhieuDanhGia> PhieuDanhGias => Set<PhieuDanhGia>();
    public DbSet<GopY> GopYs => Set<GopY>();
    public DbSet<CauHinh> CauHinhs => Set<CauHinh>();
    public DbSet<PhanHoiLuongLichSu> PhanHoiLuongLichSus => Set<PhanHoiLuongLichSu>();
    public DbSet<DonXinNghiGvBuoi> DonXinNghiGvBuois => Set<DonXinNghiGvBuoi>();
    public DbSet<NhatKyThaoTac> NhatKyThaoTacs => Set<NhatKyThaoTac>();
    public DbSet<ZaloTinNhan> ZaloTinNhans => Set<ZaloTinNhan>();
    public DbSet<NhacTuDong> NhacTuDongs => Set<NhacTuDong>();
    public DbSet<TepLuuTru> TepLuuTrus => Set<TepLuuTru>();
    public DbSet<ThuMucLopKho> ThuMucLopKhos => Set<ThuMucLopKho>();
    public DbSet<TepDanhGiaKho> TepDanhGiaKhos => Set<TepDanhGiaKho>();
    public DbSet<HangDoiKhoNgoai> HangDoiKhoNgoais => Set<HangDoiKhoNgoai>();
    public DbSet<GvVaoLop> GvVaoLops => Set<GvVaoLop>();
    public DbSet<LoiTruLuong> LoiTruLuongs => Set<LoiTruLuong>();
    public DbSet<KhoanTruLuong> KhoanTruLuongs => Set<KhoanTruLuong>();
    public DbSet<TraLuong> TraLuongs => Set<TraLuong>();
    public DbSet<KhoanCongLuong> KhoanCongLuongs => Set<KhoanCongLuong>();
    public DbSet<DonTu> DonTus => Set<DonTu>();
    public DbSet<CotCongViec> CotCongViecs => Set<CotCongViec>();
    public DbSet<TheCongViec> TheCongViecs => Set<TheCongViec>();
    public DbSet<BaoLuu> BaoLuus => Set<BaoLuu>();
    public DbSet<ChamSocTaiTuc> ChamSocTaiTucs => Set<ChamSocTaiTuc>();

    protected override void ConfigureConventions(ModelConfigurationBuilder b)
    {
        b.Properties<DateTimeOffset>().HaveConversion<VnTimeConverter>();
    }

    private class VnTimeConverter() : ValueConverter<DateTimeOffset, DateTimeOffset>(
        v => v.ToUniversalTime(), v => v.ToOffset(TimeSpan.FromHours(7)));

    protected override void OnModelCreating(ModelBuilder m)
    {
        Entity<VaiTro>(m, "vai_tro", e =>
        {
            e.Property(x => x.Ma).HasMaxLength(50);
            e.Property(x => x.Ten).HasMaxLength(100);
            e.Property(x => x.MoTa).HasMaxLength(255);
            e.Property(x => x.Quyen).HasColumnType("jsonb").HasConversion(JsonConverter<List<string>>(), JsonComparer<List<string>>());
            e.Property(x => x.HeThong).HasDefaultValue(false);
            e.HasIndex(x => x.Ma).IsUnique();
        });

        Entity<NguoiDung>(m, "nguoi_dung", e =>
        {
            e.Property(x => x.HoTen).HasMaxLength(150);
            e.Property(x => x.SoDienThoai).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.MatKhau).HasMaxLength(255);
            e.Property(x => x.MatKhauBanDau).HasMaxLength(100);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(UserStatus.Active);
            e.Property(x => x.LuongMoiBuoi).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
            e.Property(x => x.MaNhanVien).HasMaxLength(20);
            e.Property(x => x.PhongBan).HasMaxLength(100);
            e.Property(x => x.ChucVu).HasMaxLength(100);
            e.Property(x => x.NoiCongTac).HasMaxLength(255);
            e.Property(x => x.DanhXung).HasMaxLength(20);
            e.Property(x => x.ZaloUserId).HasMaxLength(50);
            e.Property(x => x.ZaloMaLienKet).HasMaxLength(20);
            e.HasIndex(x => x.ZaloUserId);
            e.HasIndex(x => x.ZaloMaLienKet);
            e.Property(x => x.BangCap).HasColumnType("text");
            e.Property(x => x.GioiTinh).HasMaxLength(10);
            e.Property(x => x.DiaChi).HasMaxLength(255);
            e.Property(x => x.NganHang).HasMaxLength(100);
            e.Property(x => x.SoTaiKhoan).HasMaxLength(30);
            e.Property(x => x.ChuTaiKhoan).HasMaxLength(100);
            e.Property(x => x.LopMucTieu).HasMaxLength(255);
            e.Property(x => x.TongGioTichLuy).HasColumnType("numeric(10,2)");
            e.HasIndex(x => x.MaNhanVien);
            e.HasIndex(x => x.SoDienThoai).IsUnique();
            e.HasIndex(x => x.Email);
            e.HasIndex(x => x.TrangThai);
            e.HasMany(x => x.VaiTros).WithMany(x => x.NguoiDungs).UsingEntity("nguoidung_vaitro",
                l => l.HasOne(typeof(VaiTro)).WithMany().HasForeignKey("vai_tro_id"),
                r => r.HasOne(typeof(NguoiDung)).WithMany().HasForeignKey("nguoi_dung_id"),
                j => j.HasKey("nguoi_dung_id", "vai_tro_id"));
        });

        Entity<HocVien>(m, "hoc_vien", e =>
        {
            e.Property(x => x.HoTen).HasMaxLength(150);
            e.Property(x => x.GioiTinh).HasMaxLength(10);
            e.Property(x => x.Truong).HasMaxLength(200);
            e.Property(x => x.SoDienThoai).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.TaiKhoanHocCode).HasMaxLength(150);
            e.Property(x => x.MatKhauHocCode).HasMaxLength(20);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(HocVienStatus.DangHoc);
            e.Property(x => x.MucHocCodeThem).HasColumnType("jsonb").HasConversion(JsonConverter<List<string>>(), JsonComparer<List<string>>());
            e.Property(x => x.GhiChuMucHocCodeThem).HasMaxLength(500);
            e.Property(x => x.ZaloUserId).HasMaxLength(50);
            e.Property(x => x.ZaloMaLienKet).HasMaxLength(20);
            e.HasIndex(x => x.ZaloUserId);
            e.HasIndex(x => x.ZaloMaLienKet);
            e.HasIndex(x => x.HoTen);
            e.HasIndex(x => x.SoDienThoai);
            e.HasIndex(x => x.Email);
            e.HasIndex(x => x.TrangThai);
            e.HasIndex(x => x.UserId);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            e.HasMany(x => x.PhuHuynhs).WithMany(x => x.HocViens).UsingEntity("hocvien_phuhuynh",
                l => l.HasOne(typeof(PhuHuynh)).WithMany().HasForeignKey("phu_huynh_id"),
                r => r.HasOne(typeof(HocVien)).WithMany().HasForeignKey("hoc_vien_id"),
                j => j.HasKey("hoc_vien_id", "phu_huynh_id"));
        });

        Entity<PhuHuynh>(m, "phu_huynh", e =>
        {
            e.Property(x => x.HoTen).HasMaxLength(150);
            e.Property(x => x.SoDienThoai).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.QuanHe).HasMaxLength(50);
            e.Property(x => x.ZaloUserId).HasMaxLength(50);
            e.Property(x => x.ZaloMaLienKet).HasMaxLength(20);
            e.HasIndex(x => x.SoDienThoai);
            e.HasIndex(x => x.ZaloUserId);
            e.HasIndex(x => x.ZaloMaLienKet);
            e.HasIndex(x => x.UserId);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });

        Entity<KhoaHoc>(m, "khoa_hoc", e =>
        {
            e.Property(x => x.Ten).HasMaxLength(200);
            e.Property(x => x.Mon).HasMaxLength(100);
            e.Property(x => x.Mau).HasMaxLength(7);
            e.Property(x => x.CapDo).HasMaxLength(50);
            e.Property(x => x.SoBuoi).HasDefaultValue(0);
            e.Property(x => x.HocPhi).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
            e.Property(x => x.MoTa).HasColumnType("text");
            e.Property(x => x.KichHoat).HasDefaultValue(true);
            e.Property(x => x.KhungChuongTrinh).HasColumnType("jsonb")
                .HasConversion(JsonConverter<List<ModuleKhung>>(), JsonComparer<List<ModuleKhung>>());
            e.Property(x => x.MucHocCode).HasColumnType("jsonb").HasConversion(JsonConverter<List<string>>(), JsonComparer<List<string>>());
            e.HasIndex(x => x.Ten);
            e.HasOne<KhoaHoc>().WithMany().HasForeignKey(x => x.KhoaTienQuyetId).OnDelete(DeleteBehavior.SetNull);
        });

        Entity<LopHoc>(m, "lop_hoc", e =>
        {
            e.Property(x => x.Ten).HasMaxLength(255);
            e.Property(x => x.HinhThuc).HasMaxLength(20).HasDefaultValue(HinhThuc.Offline);
            e.Property(x => x.Phong).HasMaxLength(255);
            e.Property(x => x.MaLop).HasMaxLength(100);
            e.Property(x => x.LinkZalo).HasMaxLength(500);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.TienHoTro).HasColumnType("numeric(12,2)");
            e.HasIndex(x => x.MaLop);
            e.HasIndex(x => x.GvRaDeId);
            e.HasOne(x => x.GvRaDe).WithMany().HasForeignKey(x => x.GvRaDeId);
            e.Property(x => x.LinkHoc).HasMaxLength(500);
            e.Property(x => x.SiSoToiDa).HasDefaultValue(0);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(LopStatus.SapMo);
            e.Property(x => x.Lich).HasColumnType("jsonb").HasConversion(JsonConverter<List<KhungLich>>(), JsonComparer<List<KhungLich>>());
            e.Property(x => x.LoaiGio).HasMaxLength(20);
            e.HasIndex(x => x.TroGiangId);
            e.HasIndex(x => x.CoSoId);
            e.HasOne(x => x.TroGiang).WithMany().HasForeignKey(x => x.TroGiangId);
            e.HasOne(x => x.CoSo).WithMany().HasForeignKey(x => x.CoSoId);
            e.HasIndex(x => x.KhoaHocId);
            e.HasIndex(x => x.GiaoVienId);
            e.HasIndex(x => x.QuanLyId);
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.KhoaHoc).WithMany(x => x.LopHocs).HasForeignKey(x => x.KhoaHocId);
            e.HasOne(x => x.GiaoVien).WithMany().HasForeignKey(x => x.GiaoVienId);
            e.HasOne(x => x.QuanLy).WithMany().HasForeignKey(x => x.QuanLyId);
        });

        Entity<BuoiHoc>(m, "buoi_hoc", e =>
        {
            e.Property(x => x.ThoiLuong).HasDefaultValue(90);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.Phong).HasMaxLength(255);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(BuoiStatus.TheoKeHoach);
            e.Property(x => x.LyDoNghi).HasMaxLength(20);
            e.Property(x => x.LinkHoc).HasMaxLength(500);
            e.Property(x => x.TinhTrang).HasMaxLength(30);
            e.Property(x => x.LaBasicAdv).HasDefaultValue(false);
            e.Property(x => x.TienHoTro).HasColumnType("numeric(12,2)");
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.NguoiGhiNhan).HasMaxLength(100);
            e.Property(x => x.BtvnHocCode).HasColumnType("jsonb").HasConversion(JsonConverter<List<string>>(), JsonComparer<List<string>>());
            e.HasIndex(x => x.GvRaDeId);
            e.HasOne(x => x.GvRaDe).WithMany().HasForeignKey(x => x.GvRaDeId);
            e.HasIndex(x => x.LopHocId);
            e.HasIndex(x => x.NgayGio);
            e.HasIndex(x => x.TrangThai);
            e.HasIndex(x => x.GiaoVienThayId);
            e.HasOne(x => x.LopHoc).WithMany(x => x.BuoiHocs).HasForeignKey(x => x.LopHocId);
            e.HasOne(x => x.GiaoVienThay).WithMany().HasForeignKey(x => x.GiaoVienThayId);
        });

        Entity<BuoiHocGiaoVien>(m, "buoi_hoc_giao_vien", e =>
        {
            // Chỉ tính bản ghi còn sống: gỡ một người rồi thêm lại không vướng dòng đã xóa mềm.
            e.HasIndex(x => new { x.BuoiHocId, x.NguoiDungId }).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasIndex(x => x.NguoiDungId);
            e.HasOne(x => x.BuoiHoc).WithMany(x => x.GiaoViens).HasForeignKey(x => x.BuoiHocId);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
        });

        Entity<GhiDanh>(m, "ghi_danh", e =>
        {
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(GhiDanhStatus.DangHoc);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.HocPhiChot).HasColumnType("numeric(12,2)");
            e.HasIndex(x => new { x.HocVienId, x.LopHocId }).IsUnique().HasDatabaseName("idx_ghidanh_hv_lop");
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.HocVien).WithMany(x => x.GhiDanhs).HasForeignKey(x => x.HocVienId);
            e.HasOne(x => x.LopHoc).WithMany(x => x.GhiDanhs).HasForeignKey(x => x.LopHocId);
        });

        Entity<DiemDanh>(m, "diem_danh", e =>
        {
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(DiemDanhStatus.CoMat);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.HasIndex(x => new { x.BuoiHocId, x.HocVienId }).IsUnique().HasDatabaseName("idx_diemdanh_buoi_hv");
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.BuoiHoc).WithMany(x => x.DiemDanhs).HasForeignKey(x => x.BuoiHocId);
            e.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.HocVienId);
        });

        Entity<ThanhToan>(m, "thanh_toan", e =>
        {
            e.Property(x => x.SoTien).HasColumnType("numeric(12,2)");
            e.Property(x => x.PhuongThuc).HasMaxLength(20);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(ThanhToanStatus.DaThanhToan);
            e.Property(x => x.MaGiaoDich).HasMaxLength(100);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.HasIndex(x => x.GhiDanhId);
            e.HasIndex(x => x.Ngay);
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.GhiDanh).WithMany(x => x.ThanhToans).HasForeignKey(x => x.GhiDanhId);
        });

        Entity<BaiTapDanhGia>(m, "bai_tap_danh_gia", e =>
        {
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.TieuDe).HasMaxLength(200);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.Diem).HasColumnType("numeric(5,2)");
            e.Property(x => x.Link).HasMaxLength(500);
            e.Property(x => x.DaNop).HasDefaultValue(false);
            e.HasIndex(x => x.HocVienId);
            e.HasIndex(x => x.LopHocId);
            e.HasIndex(x => x.BuoiHocId);
            e.HasIndex(x => x.Loai);
            e.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.HocVienId);
            e.HasOne(x => x.LopHoc).WithMany().HasForeignKey(x => x.LopHocId);
        });

        Entity<Lead>(m, "lead", e =>
        {
            e.Property(x => x.Ten).HasMaxLength(150);
            e.Property(x => x.SoDienThoai).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.Nguon).HasMaxLength(30);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(LeadStatus.Moi);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.QuanTam).HasMaxLength(200);
            e.Property(x => x.TenPhuHuynh).HasMaxLength(150);
            e.Property(x => x.DiaChi).HasMaxLength(300);
            e.Property(x => x.TrinhDo).HasColumnType("text");
            e.Property(x => x.KetQuaTest).HasColumnType("jsonb");
            e.Property(x => x.MaPhienTest).HasMaxLength(64);
            e.HasIndex(x => x.MaPhienTest).IsUnique();
            e.HasOne<KhoaHoc>().WithMany().HasForeignKey(x => x.KhoaGoiYId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => x.Ten);
            e.HasIndex(x => x.SoDienThoai);
            e.HasIndex(x => x.Nguon);
            e.HasIndex(x => x.TrangThai);
            e.HasIndex(x => x.SaleId);
            e.HasOne(x => x.Sale).WithMany().HasForeignKey(x => x.SaleId);
        });

        Entity<ThongBao>(m, "thong_bao", e =>
        {
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.TieuDe).HasMaxLength(200);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.TrangThai).HasMaxLength(10).HasDefaultValue(LoaiThongBao.ChuaDoc);
            e.Property(x => x.DuLieu).HasColumnType("jsonb");
            e.HasIndex(x => x.NguoiNhanId);
            e.HasIndex(x => x.Loai);
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.NguoiNhan).WithMany().HasForeignKey(x => x.NguoiNhanId);
        });

        Entity<AnhQrNganHang>(m, "anh_qr_ngan_hang", e =>
        {
            e.Property(x => x.DuLieu).HasColumnType("text");
            e.HasIndex(x => x.NguoiDungId).IsUnique();
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId).OnDelete(DeleteBehavior.Cascade);
        });

        Entity<ThietBi>(m, "thiet_bi", e =>
        {
            e.Property(x => x.FcmToken).HasMaxLength(500);
            e.Property(x => x.NenTang).HasMaxLength(20);
            e.HasIndex(x => x.NguoiDungId);
            e.HasIndex(x => x.FcmToken).IsUnique();
        });

        Entity<DonBaoNghi>(m, "don_bao_nghi", e =>
        {
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(BaoNghiStatus.ChoDuyet);
            e.HasIndex(x => x.HocVienId);
            e.HasIndex(x => x.BuoiHocId);
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.HocVienId);
            e.HasOne(x => x.BuoiHoc).WithMany().HasForeignKey(x => x.BuoiHocId);
        });

        Entity<XacNhanLuong>(m, "xac_nhan_luong", e =>
        {
            e.Property(x => x.Thang).HasMaxLength(7);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(XacNhanStatus.DaXacNhan);
            e.Property(x => x.LuongTinh).HasColumnType("numeric(12,2)");
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.DaXem).HasDefaultValue(false);
            e.HasIndex(x => new { x.NguoiDungId, x.Thang }).IsUnique().HasDatabaseName("idx_xacnhan_nd_thang");
            e.HasIndex(x => x.TrangThai);
            e.HasIndex(x => x.DaXem);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
        });

        Entity<BacGiaoVien>(m, "bac_giao_vien", e =>
        {
            e.Property(x => x.Ten).HasMaxLength(100);
            e.Property(x => x.DonGia).HasColumnType("numeric(12,2)");
            e.Property(x => x.DonVi).HasMaxLength(10).HasDefaultValue(DonViLuong.Gio);
            e.HasIndex(x => x.Ten).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasMany<NguoiDung>().WithOne().HasForeignKey(x => x.BacGiaoVienId);
        });

        Entity<CoSo>(m, "co_so", e =>
        {
            e.Property(x => x.Ma).HasMaxLength(20);
            e.Property(x => x.Ten).HasMaxLength(150);
            e.Property(x => x.KichHoat).HasDefaultValue(true);
            // Chỉ tính bản ghi còn sống: xóa mềm xong vẫn dùng lại được mã.
            e.HasIndex(x => x.Ma).IsUnique().HasFilter("deleted_at IS NULL");
        });

        Entity<NhatKyThaoTac>(m, "nhat_ky_thao_tac", e =>
        {
            e.Property(x => x.TenNguoi).HasMaxLength(150);
            e.Property(x => x.HanhDong).HasMaxLength(10);
            e.Property(x => x.TenThaoTac).HasMaxLength(150);
            e.Property(x => x.Stt).UseIdentityByDefaultColumn();
            e.HasIndex(x => x.MaThaoTac);
            e.HasIndex(x => x.Stt);
            e.Property(x => x.Bang).HasMaxLength(60);
            e.Property(x => x.TenDoiTuong).HasMaxLength(255);
            e.Property(x => x.ThayDoi).HasColumnType("jsonb");
            e.Property(x => x.DuongDan).HasMaxLength(300);
            e.Property(x => x.Ip).HasMaxLength(60);
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.NguoiDungId);
            e.HasIndex(x => new { x.Bang, x.DoiTuongId });
        });

        Entity<ZaloTinNhan>(m, "zalo_tin_nhan", e =>
        {
            e.Property(x => x.ZaloUserId).HasMaxLength(50);
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.Loi).HasColumnType("text");
            e.HasIndex(x => x.PhuHuynhId);
            e.HasIndex(x => x.HocVienId);
            e.HasIndex(x => x.NguoiDungId);
            e.HasIndex(x => x.CreatedAt);
        });

        // Nhắc tự động qua Zalo OA (qldt/docs/nhac-tu-dong.md).
        Entity<NhacTuDong>(m, "nhac_tu_dong", e =>
        {
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(TrangThaiNhac.DangGui);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.GhiChu).HasColumnType("text");
            // Giữ chỗ trước khi gửi: mỗi (loại, buổi, học viên) chỉ một lần nhắc.
            e.HasIndex(x => new { x.Loai, x.BuoiHocId, x.HocVienId, x.MocPhut }).IsUnique().HasFilter("deleted_at IS NULL")
                .HasDatabaseName("idx_nhac_tu_dong_duy_nhat");
            // Nhắc giáo viên: mỗi (loại, buổi, người dạy) một lần. (NULL khác nhau nên hai chỉ mục không chặn nhau.)
            e.HasIndex(x => new { x.Loai, x.BuoiHocId, x.NguoiDungId, x.MocPhut }).IsUnique().HasFilter("deleted_at IS NULL")
                .HasDatabaseName("idx_nhac_tu_dong_duy_nhat_gv");
            e.HasIndex(x => x.NguoiDungId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.HocVienId);
            e.HasOne<BuoiHoc>().WithMany().HasForeignKey(x => x.BuoiHocId);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
            e.HasOne<HocVien>().WithMany().HasForeignKey(x => x.HocVienId);
        });

        Entity<LoiGiamSat>(m, "loi_giam_sat", e =>
        {
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.TruGioDay).HasColumnType("numeric(6,2)").HasDefaultValue(0m);
            e.Property(x => x.TruGioTichLuy).HasColumnType("numeric(6,2)").HasDefaultValue(0m);
            e.Property(x => x.TienPhat).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
            e.Property(x => x.TenLop).HasMaxLength(255);
            e.HasIndex(x => x.LopHocId);
            e.HasOne(x => x.LopHoc).WithMany().HasForeignKey(x => x.LopHocId);
            e.HasIndex(x => x.NguoiDungId);
            e.HasIndex(x => x.BuoiHocId);
            e.HasIndex(x => x.Ngay);
            e.HasIndex(x => x.NguoiGhiId);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne(x => x.BuoiHoc).WithMany().HasForeignKey(x => x.BuoiHocId);
            e.HasOne(x => x.NguoiGhi).WithMany().HasForeignKey(x => x.NguoiGhiId);
        });

        Entity<DonXinNghiGv>(m, "don_xin_nghi_gv", e =>
        {
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(DonNghiGvStatus.ChoDuyet);
            e.Property(x => x.GhiChuDuyet).HasColumnType("text");
            e.Property(x => x.TienPhat).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
            e.HasIndex(x => x.NguoiDungId);
            e.HasIndex(x => x.LopHocId);
            e.HasIndex(x => x.TrangThai);
            e.HasIndex(x => x.NguoiDuyetId);
            e.HasIndex(x => x.GiaoVienThayId);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne(x => x.LopHoc).WithMany().HasForeignKey(x => x.LopHocId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.GiaoVienThayId);
        });

        Entity<DonXinNghiGvBuoi>(m, "don_xin_nghi_gv_buoi", e =>
        {
            e.HasIndex(x => x.DonId);
            e.HasIndex(x => x.BuoiHocId);
            e.HasOne(x => x.Don).WithMany(x => x.Buois).HasForeignKey(x => x.DonId);
            e.HasOne(x => x.BuoiHoc).WithMany().HasForeignKey(x => x.BuoiHocId);
        });

        Entity<PhanHoiLuongLichSu>(m, "phan_hoi_luong_lich_su", e =>
        {
            e.Property(x => x.TenNguoi).HasMaxLength(255);
            e.Property(x => x.HanhDong).HasMaxLength(20);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.HasIndex(x => x.XacNhanLuongId);
            e.HasOne<XacNhanLuong>().WithMany(x => x.LichSu).HasForeignKey(x => x.XacNhanLuongId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
        });

        Entity<DanhGiaCuoiKhoa>(m, "danh_gia_cuoi_khoa", e =>
        {
            e.Property(x => x.KetQua).HasMaxLength(20);
            e.Property(x => x.Diem).HasColumnType("numeric(4,2)");
            e.Property(x => x.NhanXet).HasColumnType("text");
            e.Property(x => x.DeXuat).HasColumnType("text");
            e.HasIndex(x => new { x.LopHocId, x.HocVienId }).IsUnique();
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<HocVien>().WithMany().HasForeignKey(x => x.HocVienId).OnDelete(DeleteBehavior.Cascade);
        });

        Entity<PhieuDanhGia>(m, "phieu_danh_gia", e =>
        {
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.NoiDung).HasColumnType("jsonb");
            e.HasIndex(x => new { x.LopHocId, x.HocVienId, x.Loai }).IsUnique();
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<HocVien>().WithMany().HasForeignKey(x => x.HocVienId).OnDelete(DeleteBehavior.Cascade);
        });

        Entity<GopY>(m, "gop_y", e =>
        {
            e.Property(x => x.TenNguoiGui).HasMaxLength(150);
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.TieuDe).HasMaxLength(200);
            e.Property(x => x.NoiDung).HasColumnType("text");
            e.Property(x => x.TrangLienQuan).HasMaxLength(300);
            e.Property(x => x.TrangThai).HasMaxLength(20);
            e.Property(x => x.PhanHoi).HasColumnType("text");
            e.Property(x => x.TenNguoiXuLy).HasMaxLength(150);
            e.HasIndex(x => x.NguoiGuiId);
            e.HasIndex(x => x.TrangThai);
        });

        Entity<DanhGiaBuoi>(m, "danh_gia_buoi", e =>
        {
            e.Property(x => x.GioVao).HasMaxLength(5);
            foreach (var p in new[] { "BtvnBuoiTruoc", "DanhGiaBuoiHoc", "NoiDungBuoiHoc", "Btvn", "NoiDungBuoiToi", "GhiChuCskh" })
                e.Property(p).HasColumnType("text");
            // Mỗi học viên một đánh giá cho mỗi buổi; bản đã xóa mềm không tính.
            e.HasIndex(x => new { x.BuoiHocId, x.HocVienId }).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasIndex(x => x.HocVienId);
            e.HasOne(x => x.BuoiHoc).WithMany().HasForeignKey(x => x.BuoiHocId);
            e.HasOne(x => x.HocVien).WithMany().HasForeignKey(x => x.HocVienId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiGhiId);
        });

        Entity<CauHinh>(m, "cau_hinh", e =>
        {
            e.Property(x => x.Ma).HasMaxLength(100);
            e.Property(x => x.GiaTri).HasColumnType("text");
            e.HasIndex(x => x.Ma).IsUnique().HasFilter("deleted_at IS NULL");
        });

        Entity<TepLuuTru>(m, "tep_luu_tru", e =>
        {
            e.Property(x => x.Ten).HasMaxLength(255);
            e.Property(x => x.TenKhongDau).HasMaxLength(255);
            e.Property(x => x.LoaiNoiDung).HasMaxLength(150);
            e.Property(x => x.KhoaLuu).HasMaxLength(100);
            e.HasIndex(x => x.ThuMucChaId);
            e.HasIndex(x => x.XoaTheoId);
            e.HasOne<TepLuuTru>().WithMany().HasForeignKey(x => x.ThuMucChaId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
        });

        // Cây thư mục lớp và file đánh giá tự lưu, theo từng kho (máy chủ / Google Drive). Id trong kho là chuỗi
        // (Guid của tep_luu_tru hoặc file id Drive) nên không có khoá ngoại.
        Entity<ThuMucLopKho>(m, "thu_muc_lop_kho", e =>
        {
            e.Property(x => x.Kho).HasMaxLength(20);
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.MaThuMuc).HasMaxLength(200);
            e.Property(x => x.TenNguon).HasMaxLength(255);
            e.HasIndex(x => new { x.Kho, x.LopHocId, x.Loai }).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasIndex(x => new { x.Kho, x.MaThuMuc });
        });

        Entity<TepDanhGiaKho>(m, "tep_danh_gia_kho", e =>
        {
            e.Property(x => x.Kho).HasMaxLength(20);
            e.Property(x => x.LoaiDanhGia).HasMaxLength(20);
            e.Property(x => x.MaTep).HasMaxLength(200);
            e.HasIndex(x => new { x.Kho, x.LoaiDanhGia, x.NguonId }).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasIndex(x => x.LopHocId);
        });

        // Hàng đợi gửi Google Drive (nội dung file giữ tạm trên đĩa tới khi gửi xong).
        Entity<HangDoiKhoNgoai>(m, "hang_doi_kho_ngoai", e =>
        {
            e.Property(x => x.Kho).HasMaxLength(20);
            e.Property(x => x.Loai).HasMaxLength(20);
            e.Property(x => x.YeuCau).HasColumnType("text");
            e.Property(x => x.LoaiDanhGia).HasMaxLength(20);
            e.Property(x => x.TenFile).HasMaxLength(255);
            e.Property(x => x.TepTam).HasMaxLength(100);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(TrangThaiHangDoi.Cho);
            e.Property(x => x.LoiCuoi).HasColumnType("text");
            e.HasIndex(x => new { x.Kho, x.TrangThai, x.LanThuTiep });
            e.HasIndex(x => new { x.Kho, x.LoaiDanhGia, x.NguonId });
            e.HasIndex(x => x.LopHocId);
        });

        // Giờ vào lớp của giáo viên và trừ lương (qldt/docs/tru-luong-gv.md §2).
        Entity<GvVaoLop>(m, "gv_vao_lop", e =>
        {
            e.Property(x => x.VaiTro).HasMaxLength(20).HasDefaultValue(VaiTroVaoLop.NguoiDay);
            e.Property(x => x.Nguon).HasMaxLength(20).HasDefaultValue("lop_online");
            e.HasIndex(x => new { x.BuoiHocId, x.NguoiDungId }).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasIndex(x => x.NguoiDungId);
            e.HasIndex(x => x.LopHocId);
            e.HasIndex(x => x.GioVao);
            e.HasOne(x => x.BuoiHoc).WithMany().HasForeignKey(x => x.BuoiHocId);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
        });

        Entity<LoiTruLuong>(m, "loi_tru_luong", e =>
        {
            e.Property(x => x.Ma).HasMaxLength(50);
            e.Property(x => x.Muc).HasColumnType("jsonb").HasConversion(JsonConverter<List<MucTruLuong>>(), JsonComparer<List<MucTruLuong>>());
            e.HasIndex(x => x.Ma).IsUnique().HasFilter("deleted_at IS NULL");
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiSuaId);
        });

        Entity<KhoanTruLuong>(m, "khoan_tru_luong", e =>
        {
            e.Property(x => x.TenLop).HasMaxLength(255);
            e.Property(x => x.MaLoi).HasMaxLength(50);
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.SoTien).HasColumnType("numeric(12,2)").HasDefaultValue(0m);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(TrangThaiKhoanTru.ApDung);
            e.Property(x => x.Nguon).HasMaxLength(20).HasDefaultValue(NguonKhoanTru.TuDong);
            e.Property(x => x.LyDoMien).HasColumnType("text");
            // Mỗi (buổi, người, lỗi) chỉ một khoản tự động còn sống.
            e.HasIndex(x => new { x.BuoiHocId, x.NguoiDungId, x.MaLoi }).IsUnique()
                .HasFilter("deleted_at IS NULL AND nguon = 'tu_dong'").HasDatabaseName("idx_khoantru_tudong");
            e.HasIndex(x => new { x.NguoiDungId, x.Ngay });
            e.HasIndex(x => x.Ngay);
            e.HasIndex(x => x.LopHocId);
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne<BuoiHoc>().WithMany().HasForeignKey(x => x.BuoiHocId);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
            e.HasOne<GvVaoLop>().WithMany().HasForeignKey(x => x.GvVaoLopId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiMienId);
        });

        Entity<TraLuong>(m, "tra_luong", e =>
        {
            e.Property(x => x.Thang).HasMaxLength(7);
            e.Property(x => x.SoTien).HasColumnType("numeric(12,2)");
            e.Property(x => x.TenNguoiTra).HasMaxLength(255);
            e.Property(x => x.NoiDung).HasMaxLength(100);
            e.Property(x => x.NganHang).HasMaxLength(100);
            e.Property(x => x.SoTaiKhoan).HasMaxLength(30);
            e.Property(x => x.ChuTaiKhoan).HasMaxLength(100);
            // Mỗi (người, tháng) chỉ một lần trả còn sống: chặn trả hai lần; huỷ (xoá mềm) rồi trả lại được.
            e.HasIndex(x => new { x.NguoiDungId, x.Thang }).IsUnique()
                .HasFilter("deleted_at IS NULL").HasDatabaseName("idx_traluong_nd_thang");
            e.HasIndex(x => x.Thang);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTraId);
        });

        // Khoản cộng lương (thưởng / phụ cấp / điều chỉnh tăng) theo tháng: cộng vào lương thực nhận.
        Entity<KhoanCongLuong>(m, "khoan_cong_luong", e =>
        {
            e.Property(x => x.Thang).HasMaxLength(7);
            e.Property(x => x.Loai).HasMaxLength(20).HasDefaultValue(LoaiKhoanCong.Thuong);
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.SoTien).HasColumnType("numeric(12,2)");
            e.HasIndex(x => new { x.NguoiDungId, x.Thang });
            e.HasIndex(x => x.Thang);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDungId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
        });

        Entity<DonTu>(m, "don_tu", e =>
        {
            e.Property(x => x.Loai).HasMaxLength(30);
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(DonNghiGvStatus.ChoDuyet);
            e.Property(x => x.TieuDe).HasMaxLength(255);
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.NuaNgay).HasMaxLength(20);
            e.Property(x => x.LoaiNghi).HasMaxLength(20);
            e.Property(x => x.KieuGio).HasMaxLength(20);
            e.Property(x => x.Gio).HasMaxLength(5);
            e.Property(x => x.SoTien).HasColumnType("numeric(12,2)");
            e.Property(x => x.Thang).HasMaxLength(7);
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.GhiChuDuyet).HasColumnType("text");
            e.HasIndex(x => x.NguoiTaoId);
            e.HasIndex(x => new { x.TrangThai, x.Loai });
            e.HasOne(x => x.NguoiTao).WithMany().HasForeignKey(x => x.NguoiTaoId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuyetId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiBanGiaoId);
        });

        Entity<CotCongViec>(m, "cot_cong_viec", e =>
        {
            e.Property(x => x.Ten).HasMaxLength(100);
            e.Property(x => x.Mau).HasMaxLength(7);
            e.HasIndex(x => x.ThuTu);
        });

        Entity<TheCongViec>(m, "the_cong_viec", e =>
        {
            e.Property(x => x.TieuDe).HasMaxLength(255);
            e.Property(x => x.MoTa).HasColumnType("text");
            e.Property(x => x.UuTien).HasMaxLength(20).HasDefaultValue(UuTienCongViec.TrungBinh);
            e.Property(x => x.Nhan).HasMaxLength(50);
            e.Property(x => x.MauNhan).HasMaxLength(7);
            e.HasIndex(x => new { x.CotId, x.ThuTu });
            e.HasIndex(x => x.NguoiDuocGiaoId);
            e.HasOne<CotCongViec>().WithMany().HasForeignKey(x => x.CotId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDuocGiaoId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
        });

        Entity<BaoLuu>(m, "bao_luu", e =>
        {
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(BaoLuuStatus.DangBaoLuu);
            foreach (var p in new[] { nameof(BaoLuu.HocPhi), nameof(BaoLuu.DaDongRong), nameof(BaoLuu.SoTienGoiY), nameof(BaoLuu.SoTienBaoLuu) })
                e.Property(p).HasColumnType("numeric(12,2)");
            e.HasIndex(x => x.GhiDanhId);
            e.HasIndex(x => x.HocVienId);
            e.HasIndex(x => new { x.TrangThai, x.HanBaoLuu });
            e.HasOne<GhiDanh>().WithMany().HasForeignKey(x => x.GhiDanhId);
            e.HasOne<HocVien>().WithMany().HasForeignKey(x => x.HocVienId);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopMoiId);
            e.HasOne<GhiDanh>().WithMany().HasForeignKey(x => x.GhiDanhMoiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiTaoId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiXuLyId);
        });

        Entity<ChamSocTaiTuc>(m, "cham_soc_tai_tuc", e =>
        {
            e.Property(x => x.TrangThai).HasMaxLength(20).HasDefaultValue(ChamSocStatus.ChuaLienHe);
            e.Property(x => x.LyDo).HasColumnType("text");
            e.Property(x => x.GhiChu).HasColumnType("text");
            e.HasIndex(x => x.GhiDanhId).IsUnique();
            e.HasIndex(x => x.HocVienId);
            e.HasIndex(x => x.TrangThai);
            e.HasOne<GhiDanh>().WithMany().HasForeignKey(x => x.GhiDanhId);
            e.HasOne<HocVien>().WithMany().HasForeignKey(x => x.HocVienId);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId);
            e.HasOne<GhiDanh>().WithMany().HasForeignKey(x => x.GhiDanhMoiId);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiCapNhatId);
        });

        // Tên cột & chỉ mục snake_case theo quy ước lược đồ sẵn có.
        foreach (var entity in m.Model.GetEntityTypes())
        {
            foreach (var p in entity.GetProperties()) p.SetColumnName(SnakeCase(p.Name));
            foreach (var ix in entity.GetIndexes().Where(i => i.GetDatabaseName()?.StartsWith("idx_") != true))
                ix.SetDatabaseName($"idx_{entity.GetTableName()}_{string.Join("_", ix.Properties.Select(p => SnakeCase(p.Name)))}");
        }
    }

    private static void Entity<T>(ModelBuilder m, string table, Action<EntityTypeBuilder<T>> config) where T : Base
    {
        var e = m.Entity<T>();
        e.ToTable(table);
        e.Property(x => x.Id).ValueGeneratedNever();
        e.HasIndex(x => x.DeletedAt);
        e.HasQueryFilter(x => x.DeletedAt == null);
        config(e);
    }

    private static ValueConverter<TList?, string?> JsonConverter<TList>() where TList : class => new(
        v => JsonSerializer.Serialize(v, CodeDream.Shared.Json.Options),
        v => JsonSerializer.Deserialize<TList>(v!, CodeDream.Shared.Json.Options));

    private static ValueComparer<TList?> JsonComparer<TList>() where TList : class => new(
        (a, b) => JsonSerializer.Serialize(a, CodeDream.Shared.Json.Options) == JsonSerializer.Serialize(b, CodeDream.Shared.Json.Options),
        v => JsonSerializer.Serialize(v, CodeDream.Shared.Json.Options).GetHashCode(),
        v => JsonSerializer.Deserialize<TList>(JsonSerializer.Serialize(v, CodeDream.Shared.Json.Options), CodeDream.Shared.Json.Options));

    private static string SnakeCase(string name)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            if (char.IsUpper(name[i]) && i > 0 && name[i - 1] != '_') sb.Append('_');
            sb.Append(char.ToLowerInvariant(name[i]));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Thêm một dòng nhật ký tự tay (cùng mã thao tác của request) cho thay đổi không đi qua change tracker
    /// (SQL thô, cập nhật có điều kiện) hoặc sự kiện như đăng nhập. Lưu cùng lần SaveChanges kế tiếp.
    /// </summary>
    public void ThemNhatKy(string hanhDong, string bang, Guid doiTuongId, string? tenDoiTuong,
        System.Text.Json.Nodes.JsonObject? thayDoi = null, NguoiDung? nguoi = null)
    {
        if (NhatKy.TaoDong(http?.HttpContext, nguoi, hanhDong, bang, doiTuongId, tenDoiTuong, thayDoi) is { } dong) NhatKyThaoTacs.Add(dong);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        var nhatKy = NhatKy.Ghi(this, http?.HttpContext);
        DanhDauThayDoi();
        NhatKy.Them(this, nhatKy);
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        // Ghi nhật ký trước khi Remove bị đổi thành xóa mềm, để còn phân biệt được hành động xóa.
        var nhatKy = NhatKy.Ghi(this, http?.HttpContext);
        DanhDauThayDoi();
        NhatKy.Them(this, nhatKy);
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
    }

    /// <summary>Tự sinh UUID, cập nhật mốc thời gian, và đổi Remove thành xóa mềm.</summary>
    private void DanhDauThayDoi()
    {
        var now = Vn.Now;
        foreach (var entry in ChangeTracker.Entries<Base>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.Id == Guid.Empty) entry.Entity.Id = Guid.NewGuid();
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.DeletedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}

public static class DbExtensions
{
    /// <summary>Id người dùng còn tồn tại; sai định dạng hoặc không có thì 400.</summary>
    public static async Task<Guid> NguoiHopLe(this AppDb db, string s, string tenTruong)
    {
        if (!Guid.TryParse(s, out var id)) throw ApiException.BadRequest($"{tenTruong} không hợp lệ");
        if (!await db.NguoiDungs.AnyAsync(u => u.Id == id)) throw ApiException.BadRequest("Người dùng không tồn tại");
        return id;
    }

    /// <summary>Số tiền vừa cột numeric(12,2) và không âm.</summary>
    public static void KiemTraTien(decimal? v)
    {
        if (v < 0) throw ApiException.BadRequest("Số tiền không được âm");
        if (v > 9999999999.99m) throw ApiException.BadRequest("Số tiền quá lớn");
    }

    /// <summary>
    /// Nạp quan hệ cha bằng truy vấn riêng (như GORM Preload). Dùng thay Include cho khóa ngoại BẮT BUỘC:
    /// Include sinh INNER JOIN nên bản ghi con bị loại khỏi kết quả nếu cha đã xóa mềm;
    /// ở đây bản ghi con vẫn còn, chỉ nav = null.
    /// </summary>
    public static async Task Preload<T, TParent>(this AppDb db, IEnumerable<T> items, Func<T, Guid> key, Action<T, TParent?> set,
        Func<IQueryable<TParent>, IQueryable<TParent>>? query = null) where TParent : Base
    {
        var list = items as IReadOnlyCollection<T> ?? items.ToList();
        var ids = list.Select(key).Distinct().ToList();
        IQueryable<TParent> q = db.Set<TParent>().AsNoTracking();
        if (query is not null) q = query(q);
        var map = await q.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
        foreach (var item in list) set(item, map.GetValueOrDefault(key(item)));
    }
}
