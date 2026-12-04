namespace CodeDream.Shared.Dtos;

/// <summary>Cấu hình bảo lưu &amp; tái tục (lưu JSON trong cau_hinh, mã bao_luu_tai_tuc). Admin sửa.</summary>
public class CauHinhBaoLuuTaiTuc
{
    /// <summary>Hạn bảo lưu mặc định (ngày) khi không nhập hạn.</summary>
    public int HanMacDinhNgay { get; set; } = 90;

    /// <summary>Bảo lưu còn ≤ số ngày này là "sắp hết hạn" (và nhắc quản lý trong app).</summary>
    public int NhacTruocNgay { get; set; } = 7;

    /// <summary>Lớp đang học còn ≤ số buổi chưa học này thì học viên vào danh sách cần tái tục.</summary>
    public int NguongBuoi { get; set; } = 4;

    /// <summary>Lớp đã hoàn thành trong số ngày này vẫn tính là "vừa kết thúc" (cần tái tục).</summary>
    public int SoNgaySauKetThuc { get; set; } = 60;

    /// <summary>Kỳ tính tỉ lệ tái tục: các lớp kết thúc trong số ngày gần nhất này.</summary>
    public int KyTyLeNgay { get; set; } = 90;

    /// <summary>Đưa về khoảng hợp lệ (giá trị sai → mặc định).</summary>
    public CauHinhBaoLuuTaiTuc Chuan()
    {
        var md = new CauHinhBaoLuuTaiTuc();
        return new CauHinhBaoLuuTaiTuc
        {
            HanMacDinhNgay = HanMacDinhNgay is >= 1 and <= 730 ? HanMacDinhNgay : md.HanMacDinhNgay,
            NhacTruocNgay = NhacTruocNgay is >= 0 and <= 90 ? NhacTruocNgay : md.NhacTruocNgay,
            NguongBuoi = NguongBuoi is >= 0 and <= 50 ? NguongBuoi : md.NguongBuoi,
            SoNgaySauKetThuc = SoNgaySauKetThuc is >= 0 and <= 365 ? SoNgaySauKetThuc : md.SoNgaySauKetThuc,
            KyTyLeNgay = KyTyLeNgay is >= 1 and <= 730 ? KyTyLeNgay : md.KyTyLeNgay,
        };
    }
}

/// <summary>Số liệu gợi ý trước khi bảo lưu một ghi danh (số buổi, tiền còn dư).</summary>
public class GoiYBaoLuu
{
    public Guid GhiDanhId { get; set; }
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public DateOnly NgayBatDau { get; set; }
    public DateOnly HanBaoLuu { get; set; }
    public int TongSoBuoi { get; set; }
    public int SoBuoiDaHoc { get; set; }
    public int SoBuoiConLai { get; set; }
    public decimal HocPhi { get; set; }

    /// <summary>Đã đóng ròng = đã thu − đã hoàn + chuyển đến − chuyển đi.</summary>
    public decimal DaDongRong { get; set; }

    /// <summary>Giá trị các buổi đã học = học phí ÷ tổng số buổi × số buổi đã học (làm tròn nghìn đồng).</summary>
    public decimal GiaTriDaHoc { get; set; }

    public decimal SoTienGoiY { get; set; }

    /// <summary>Người xem được sửa số tiền bảo lưu (quyền học phí: sửa).</summary>
    public bool SuaDuocSoTien { get; set; }
}

public class TaoBaoLuuInput
{
    public string? GhiDanhId { get; set; }
    public DateOnly? NgayBatDau { get; set; }

    /// <summary>Hạn bảo lưu; trống thì = ngày bắt đầu + hạn mặc định (90 ngày).</summary>
    public DateOnly? HanBaoLuu { get; set; }

    public string? LyDo { get; set; }

    /// <summary>Số tiền bảo lưu; trống = theo gợi ý. Chỉ người có quyền học phí: sửa mới đặt khác gợi ý được.</summary>
    public decimal? SoTienBaoLuu { get; set; }

    public string? GhiChu { get; set; }
}

public class SuaBaoLuuInput
{
    public DateOnly? HanBaoLuu { get; set; }
    public string? LyDo { get; set; }
    public decimal? SoTienBaoLuu { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Học lại từ bảo lưu: chọn lớp (chính lớp cũ = quay lại lớp cũ).</summary>
public class HocLaiInput
{
    public string? LopHocId { get; set; }
    public DateTimeOffset? NgayGhiDanh { get; set; }
    public string? GhiChu { get; set; }
}

public class HuyBaoLuuInput
{
    public string? LyDo { get; set; }
}

/// <summary>Một dòng bảo lưu kèm tên học viên, lớp, khoá để hiện danh sách.</summary>
public class BaoLuuDong
{
    public Guid Id { get; set; }
    public Guid GhiDanhId { get; set; }
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public Guid? KhoaHocId { get; set; }
    public string TenKhoa { get; set; } = "";
    public DateOnly NgayBatDau { get; set; }
    public DateOnly HanBaoLuu { get; set; }

    /// <summary>Số ngày tới hạn (âm = đã quá hạn).</summary>
    public int SoNgayConLai { get; set; }

    public string LyDo { get; set; } = "";
    public int TongSoBuoi { get; set; }
    public int SoBuoiDaHoc { get; set; }
    public int SoBuoiConLai { get; set; }
    public decimal HocPhi { get; set; }
    public decimal DaDongRong { get; set; }
    public decimal SoTienGoiY { get; set; }
    public decimal SoTienBaoLuu { get; set; }
    public string TrangThai { get; set; } = "";

    /// <summary>Trạng thái hiệu lực: dang_bao_luu / sap_het_han / het_han / da_hoc_lai / da_huy.</summary>
    public string TrangThaiHieuLuc { get; set; } = "";

    public string? GhiChu { get; set; }
    public Guid? LopMoiId { get; set; }
    public string? TenLopMoi { get; set; }
    public Guid? GhiDanhMoiId { get; set; }
    public DateTimeOffset? KetThucLuc { get; set; }
    public string? TenNguoiTao { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Học viên cần tái tục: lớp sắp kết thúc hoặc vừa kết thúc, chưa có lớp tiếp theo.</summary>
public class TaiTucDong
{
    public Guid GhiDanhId { get; set; }
    public Guid HocVienId { get; set; }
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public Guid LopHocId { get; set; }
    public string TenLop { get; set; } = "";
    public Guid KhoaHocId { get; set; }
    public string TenKhoa { get; set; } = "";
    public string TrangThaiLop { get; set; } = "";

    /// <summary>sap_ket_thuc (còn ≤ ngưỡng buổi) hoặc vua_ket_thuc (lớp đã hoàn thành trong N ngày).</summary>
    public string LyDo { get; set; } = "";

    public int SoBuoiConLai { get; set; }
    public DateTimeOffset? NgayKetThuc { get; set; }

    public string TrangThaiChamSoc { get; set; } = "";
    public DateOnly? NgayHen { get; set; }
    public string? LyDoKhongTaiTuc { get; set; }
    public string? GhiChuChamSoc { get; set; }
    public DateTimeOffset? LienHeLuc { get; set; }
}

public static class LyDoTaiTuc
{
    public const string SapKetThuc = "sap_ket_thuc";
    public const string VuaKetThuc = "vua_ket_thuc";
}

public class KhoaGoiY
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";

    /// <summary>Khoá học tiếp theo theo khoá tiên quyết (khoá này lấy khoá hiện tại làm tiên quyết).</summary>
    public bool LaTiepTheo { get; set; }
}

public class LopDangTuyen
{
    public Guid Id { get; set; }
    public string Ten { get; set; } = "";
    public Guid KhoaHocId { get; set; }
    public string TenKhoa { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public DateTimeOffset? NgayBatDau { get; set; }
    public int SiSo { get; set; }
    public int? SiSoToiDa { get; set; }
}

/// <summary>Gợi ý khoá tiếp theo và lớp đang tuyển cho một ghi danh cần tái tục (hoặc học lại từ bảo lưu).</summary>
public class GoiYTaiTuc
{
    public Guid GhiDanhId { get; set; }
    public Guid KhoaHienTaiId { get; set; }
    public string TenKhoaHienTai { get; set; } = "";
    public List<KhoaGoiY> KhoaGoiY { get; set; } = [];

    /// <summary>Lớp sắp mở / đang học còn chỗ của các khoá gợi ý (không có khoá gợi ý → mọi khoá).</summary>
    public List<LopDangTuyen> Lop { get; set; } = [];
}

public class TaiTucInput
{
    public string? GhiDanhId { get; set; }
    public string? LopHocId { get; set; }
    public DateTimeOffset? NgayGhiDanh { get; set; }
    public string? GhiChu { get; set; }
}

public class ChamSocInput
{
    public string? TrangThai { get; set; }
    public DateOnly? NgayHen { get; set; }
    public string? LyDo { get; set; }
    public string? GhiChu { get; set; }
}

/// <summary>Số liệu bảo lưu &amp; tái tục (thẻ Dashboard, đầu trang Bảo lưu &amp; tái tục).</summary>
public class ThongKeBaoLuuTaiTuc
{
    public int CanTaiTuc { get; set; }
    public int ChuaLienHe { get; set; }
    public int DaLienHe { get; set; }
    public int Hen { get; set; }
    public int KhongTaiTuc { get; set; }

    /// <summary>Số học viên có lớp kết thúc trong kỳ và số đã ghi danh lớp khác sau đó.</summary>
    public int SoKetThucKy { get; set; }
    public int SoDaTaiTucKy { get; set; }

    /// <summary>Tỉ lệ tái tục (%) trong kỳ; null khi kỳ không có lớp nào kết thúc.</summary>
    public double? TyLeTaiTuc { get; set; }

    public int KyNgay { get; set; }
    public int DangBaoLuu { get; set; }
    public int BaoLuuSapHetHan { get; set; }
    public int BaoLuuHetHan { get; set; }
}
