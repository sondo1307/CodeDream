using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Trạng thái điểm danh (SRS FR-DD-01).</summary>
public static class DiemDanhStatus
{
    public const string CoMat = "co_mat";
    public const string Vang = "vang";
    public const string Tre = "tre";
    public const string CoPhep = "co_phep"; // vắng có phép (báo nghỉ)
}

/// <summary>Điểm danh một học viên trong một buổi (SRS mục 6).</summary>
public class DiemDanh : Base
{
    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public string TrangThai { get; set; } = DiemDanhStatus.CoMat;
    public string? GhiChu { get; set; }
    public DateTimeOffset? GioVao { get; set; }
}

/// <summary>Phương thức thanh toán (SRS FR-TC-03).</summary>
public static class PhuongThucTT
{
    public const string TienMat = "tien_mat";
    public const string ChuyenKhoan = "chuyen_khoan";
    public const string Online = "online";
}

/// <summary>Trạng thái thanh toán (SRS FR-TC-03).</summary>
public static class ThanhToanStatus
{
    public const string DaThanhToan = "da_thanh_toan";
    public const string ChoXuLy = "cho_xu_ly";
    public const string Hoan = "hoan";
}

/// <summary>Ghi nhận thu học phí theo ghi danh (SRS mục 6).</summary>
public class ThanhToan : Base
{
    public Guid GhiDanhId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public GhiDanh? GhiDanh { get; set; }

    public decimal SoTien { get; set; }
    public DateTimeOffset Ngay { get; set; }
    public string PhuongThuc { get; set; } = "";
    public string TrangThai { get; set; } = ThanhToanStatus.DaThanhToan;

    /// <summary>Mã CK/online để đối soát.</summary>
    public string? MaGiaoDich { get; set; }

    public string? GhiChu { get; set; }

    /// <summary>Nhân viên thu.</summary>
    public Guid? NguoiThuId { get; set; }
}

/// <summary>Loại mục đánh giá.</summary>
public static class LoaiDanhGia
{
    public const string BaiTap = "bai_tap";
    public const string DuAn = "du_an";
    public const string NhanXet = "nhan_xet";
    public const string SanPham = "san_pham";
}

/// <summary>Bài tập, dự án, nhận xét, điểm, sản phẩm học viên (SRS FR-DG-02/03/04, mục 6).</summary>
public class BaiTapDanhGia : Base
{
    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public Guid LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? BuoiHocId { get; set; }

    public string Loai { get; set; } = "";
    public string? TieuDe { get; set; }
    public string? NoiDung { get; set; }
    public decimal? Diem { get; set; }

    /// <summary>Link/ảnh sản phẩm.</summary>
    public string? Link { get; set; }

    public DateTimeOffset? HanNop { get; set; }
    public bool? DaNop { get; set; }
    public DateTimeOffset? NgayNop { get; set; }
    public Guid? GiaoVienId { get; set; }
}

/// <summary>Trạng thái đơn báo nghỉ (SRS FR-PH-06).</summary>
public static class BaoNghiStatus
{
    public const string ChoDuyet = "cho_duyet";
    public const string DaDuyet = "da_duyet";
    public const string TuChoi = "tu_choi";
}

/// <summary>Phụ huynh báo nghỉ/xin phép cho một buổi học của con.</summary>
public class DonBaoNghi : Base
{
    public Guid HocVienId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public HocVien? HocVien { get; set; }

    public Guid BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public string? LyDo { get; set; }
    public string TrangThai { get; set; } = BaoNghiStatus.ChoDuyet;

    /// <summary>PH gửi.</summary>
    public Guid NguoiGuiId { get; set; }

    public Guid? NguoiDuyetId { get; set; }
    public DateTimeOffset? NgayDuyet { get; set; }
}

/// <summary>Trạng thái xác nhận lương của nhân viên theo tháng.</summary>
public static class XacNhanStatus
{
    public const string Chua = "chua";
    public const string DaXacNhan = "da_xac_nhan";
    public const string PhanHoi = "phan_hoi";
}

/// <summary>Nhân viên (GV/sale) xác nhận hoặc phản hồi bảng lương tháng. Mỗi (nguoi_dung_id, thang) chỉ có 1 bản ghi.</summary>
public class XacNhanLuong : Base
{
    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    /// <summary>YYYY-MM.</summary>
    public string Thang { get; set; } = "";

    public string TrangThai { get; set; } = XacNhanStatus.DaXacNhan;

    /// <summary>Lương tại thời điểm xác nhận.</summary>
    public decimal? LuongTinh { get; set; }

    /// <summary>Số buổi/lead.</summary>
    public int? SoLuong { get; set; }

    /// <summary>Nội dung phản hồi gửi admin.</summary>
    public string? NoiDung { get; set; }

    /// <summary>Admin đã xem phản hồi.</summary>
    public bool? DaXem { get; set; }
}

/// <summary>Một lỗi giám sát của giáo viên/trợ giảng. Không ảnh hưởng tới lương.</summary>
public class LoiGiamSat : Base
{
    public Guid NguoiDungId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiDung { get; set; }

    public Guid? BuoiHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BuoiHoc? BuoiHoc { get; set; }

    public DateTimeOffset Ngay { get; set; }
    public string NoiDung { get; set; } = "";
    public decimal TruGioDay { get; set; }
    public decimal TruGioTichLuy { get; set; }
    public decimal TienPhat { get; set; }
    public Guid? LopHocId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LopHoc? LopHoc { get; set; }

    /// <summary>Tên lớp đúng như đã ghi, kể cả khi không khớp được lớp nào.</summary>
    public string? TenLop { get; set; }
    public Guid? NguoiGhiId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? NguoiGhi { get; set; }
}
