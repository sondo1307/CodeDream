using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Trạng thái học viên: chỉ 3 trạng thái (bỏ "tiềm năng" — học viên vào trung tâm là đang học).</summary>
public static class HocVienStatus
{
    public const string DangHoc = "dang_hoc";
    public const string BaoLuu = "bao_luu";
    /// <summary>Nghỉ hẳn.</summary>
    public const string Nghi = "nghi";

    public static readonly string[] TatCa = [DangHoc, BaoLuu, Nghi];
    public static bool HopLe(string? s) => s is DangHoc or BaoLuu or Nghi;
}

/// <summary>Hồ sơ học viên (SRS mục 6). Học sinh có sđt sẽ được cấp tài khoản riêng (Phụ lục B).</summary>
public class HocVien : Base
{
    public string HoTen { get; set; } = "";
    public DateTimeOffset? NgaySinh { get; set; }

    /// <summary>Ngày học viên vào trung tâm.</summary>
    public DateTimeOffset? NgayVao { get; set; }

    public string? GioiTinh { get; set; }
    public string? Truong { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }

    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = HocVienStatus.DangHoc;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? UserId { get; set; }

    /// <summary>Tên đăng nhập web học code, tự cấp khi học viên vào trung tâm.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TaiKhoanHocCode { get; set; }

    /// <summary>Mật khẩu ban đầu (hoặc mật khẩu cấp lại gần nhất) để thầy cô đưa cho học sinh.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MatKhauHocCode { get; set; }

    /// <summary>
    /// Nhóm bài web học code mở thêm riêng cho học viên này (cộng thêm vào quyền theo khoá, không bớt).
    /// null = không mở thêm. Chỉ đọc/ghi qua API /khoa-hoc/muc-hoc-code/hoc-vien/{id}, không trả ra API khác.
    /// </summary>
    [JsonIgnore]
    public List<string>? MucHocCodeThem { get; set; }

    /// <summary>Ngày cuối (tính cả ngày đó, giờ Việt Nam) còn được mở thêm; null = không hết hạn.</summary>
    [JsonIgnore]
    public DateOnly? HanMucHocCodeThem { get; set; }

    /// <summary>Lý do mở thêm (vd "Học vượt, thi HSG").</summary>
    [JsonIgnore]
    public string? GhiChuMucHocCodeThem { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? User { get; set; }

    /// <summary>Id người theo dõi Zalo OA của chính học sinh, sau khi em nhắn mã liên kết (như phụ huynh).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ZaloUserId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTimeOffset? ZaloLienKetLuc { get; set; }

    [JsonIgnore]
    public string? ZaloMaLienKet { get; set; }

    [JsonIgnore]
    public DateTimeOffset? ZaloMaHetHan { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<PhuHuynh>? PhuHuynhs { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<GhiDanh>? GhiDanhs { get; set; }
}

/// <summary>Phụ huynh. Một PH có thể theo dõi nhiều con (SRS mục 5 &amp; 6).</summary>
public class PhuHuynh : Base
{
    public string HoTen { get; set; } = "";
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }

    /// <summary>bố, mẹ, người giám hộ...</summary>
    public string? QuanHe { get; set; }

    /// <summary>Id người theo dõi Zalo OA (do Zalo cấp riêng cho OA) sau khi phụ huynh nhắn mã liên kết.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ZaloUserId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTimeOffset? ZaloLienKetLuc { get; set; }

    /// <summary>Mã một lần để phụ huynh nhắn vào OA; không trả ra API danh sách.</summary>
    [JsonIgnore]
    public string? ZaloMaLienKet { get; set; }

    [JsonIgnore]
    public DateTimeOffset? ZaloMaHetHan { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? UserId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NguoiDung? User { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<HocVien>? HocViens { get; set; }
}
