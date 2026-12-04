namespace CodeDream.Shared.Dtos;

/// <summary>Nhân sự gửi một đơn từ; trường nào dùng tùy loại đơn.</summary>
public class TaoDonTuInput
{
    public string? Loai { get; set; }
    public string? TieuDe { get; set; }
    public string? LyDo { get; set; }
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? NuaNgay { get; set; }
    public string? LoaiNghi { get; set; }
    public string? KieuGio { get; set; }
    public string? Gio { get; set; }
    public decimal? SoTien { get; set; }
    public string? Thang { get; set; }
    public string? NguoiBanGiaoId { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Admin/Quản lý duyệt hoặc từ chối đơn từ.</summary>
public class DuyetDonTuInput
{
    public bool? DongY { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Đơn từ kèm tên người tạo, người duyệt, người nhận bàn giao.</summary>
public class DonTuItem
{
    public Guid Id { get; set; }
    public string Loai { get; set; } = "";
    public string TenLoai { get; set; } = "";
    public Guid NguoiTaoId { get; set; }
    public string TenNguoiTao { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string? TieuDe { get; set; }
    public string LyDo { get; set; } = "";
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? NuaNgay { get; set; }
    public string? LoaiNghi { get; set; }
    public string? KieuGio { get; set; }
    public string? Gio { get; set; }
    public decimal? SoTien { get; set; }
    public string? Thang { get; set; }
    public Guid? NguoiBanGiaoId { get; set; }
    public string? TenNguoiBanGiao { get; set; }
    public string? GhiChu { get; set; }
    public Guid? NguoiDuyetId { get; set; }
    public string? TenNguoiDuyet { get; set; }
    public DateTimeOffset? NgayDuyet { get; set; }
    public string? GhiChuDuyet { get; set; }

    /// <summary>Tóm tắt một dòng (ngày nghỉ, giờ, số tiền…).</summary>
    public string MoTa { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Nhân sự rút gọn để chọn người (bàn giao, giao việc).</summary>
public class NhanSuNgan
{
    public Guid Id { get; set; }
    public string HoTen { get; set; } = "";
}

/// <summary>Toàn bộ bảng công việc: cột theo thứ tự, thẻ theo (cột, thứ tự).</summary>
public class BangCongViec
{
    public List<CotCongViecDto> Cots { get; set; } = [];
    public List<TheCongViecDto> Thes { get; set; } = [];

    /// <summary>Admin / Quản lý: sửa cột, thẻ, giao việc, kéo mọi thẻ.</summary>
    public bool DuocQuanLy { get; set; }
}

public class CotCongViecDto
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public int ThuTu { get; set; }
    public string? Mau { get; set; }
    public bool LaCotXong { get; set; }
}

public class TheCongViecDto
{
    public Guid Id { get; set; }
    public string TieuDe { get; set; } = "";
    public string? MoTa { get; set; }
    public Guid CotId { get; set; }
    public int ThuTu { get; set; }
    public Guid? NguoiDuocGiaoId { get; set; }
    public string? TenNguoiDuocGiao { get; set; }
    public DateOnly? HanChot { get; set; }
    public string UuTien { get; set; } = "";
    public string? Nhan { get; set; }
    public string? MauNhan { get; set; }
    public Guid NguoiTaoId { get; set; }
    public string? TenNguoiTao { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class LuuCotCongViecInput
{
    public string? Ten { get; set; }
    public string? Mau { get; set; }
    public bool LaCotXong { get; set; }
}

public class LuuTheCongViecInput
{
    public string? TieuDe { get; set; }
    public string? MoTa { get; set; }
    public string? CotId { get; set; }
    public string? NguoiDuocGiaoId { get; set; }
    public DateOnly? HanChot { get; set; }
    public string? UuTien { get; set; }
    public string? Nhan { get; set; }
    public string? MauNhan { get; set; }
}

/// <summary>Kéo thẻ sang cột <see cref="CotId"/>, đứng ở vị trí <see cref="ViTri"/> (0 = đầu cột).</summary>
public class DiChuyenTheInput
{
    public string? CotId { get; set; }
    public int ViTri { get; set; }
}

public class DiChuyenCotInput
{
    public int ViTri { get; set; }
}
