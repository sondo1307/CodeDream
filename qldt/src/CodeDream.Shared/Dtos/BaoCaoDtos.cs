using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeDream.Shared.Dtos;

/// <summary>Ghi mốc giờ offset 0 thành "Z" như time.Time của Go (tham số tu/den dạng ngày là UTC).</summary>
public class GoTimeConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type t, JsonSerializerOptions o) => reader.GetDateTimeOffset();

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions o)
    {
        if (value.Offset == TimeSpan.Zero) writer.WriteStringValue(value.UtcDateTime);
        else writer.WriteStringValue(value);
    }
}

/// <summary>Số liệu dashboard tổng quan (FR-BC-01).</summary>
public class TongQuan
{
    public long HocVienDangHoc { get; set; }
    public long TongHocVien { get; set; }
    public long LopDangHoc { get; set; }
    public double DoanhThuThang { get; set; }
    public double TongCongNo { get; set; }
    public long LeadMoiThang { get; set; }
    public double TyLeChuyenDoi { get; set; }
    public long BuoiHomNay { get; set; }

    /// <summary>Bảo lưu &amp; tái tục (theo phạm vi lớp như các số khác); null khi người xem không có quyền chăm sóc học viên.</summary>
    public ThongKeBaoLuuTaiTuc? BaoLuuTaiTuc { get; set; }
}

/// <summary>Báo cáo tuyển sinh theo nguồn (FR-BC-03).</summary>
public class TuyenSinhNguon
{
    public string? Nguon { get; set; }
    public long SoLead { get; set; }
    public long DaChot { get; set; }
}

/// <summary>Tổng hợp doanh thu theo kỳ (FR-BC-02).</summary>
public class BaoCaoDoanhThu
{
    [JsonConverter(typeof(GoTimeConverter))]
    public DateTimeOffset Tu { get; set; }
    [JsonConverter(typeof(GoTimeConverter))]
    public DateTimeOffset Den { get; set; }
    public double TongDoanhThu { get; set; }
    public double TongHoan { get; set; }
    public double ThucThu { get; set; }
    public long SoGiaoDich { get; set; }
}

/// <summary>Báo cáo tài chính tổng quan của tháng.</summary>
public class TongQuanTaiChinh
{
    public string Thang { get; set; } = "";
    public double TongThu { get; set; }
    public double TongHoan { get; set; }
    public double ThucThu { get; set; }
    public double TongChiLuong { get; set; }
    public double TongChi { get; set; }
    public double LoiNhuan { get; set; }
    public double TongCongNo { get; set; }
    public long SoGiaoDich { get; set; }
    public long SoBuoiDay { get; set; }
    // Thêm (qldt/docs/tru-luong-gv.md §10): lương GV tách thành chi trước trừ và thu từ trừ lương.
    // TongChiLuong / TongChi = thực chi (trước trừ + khoản cộng − trừ):
    // LoiNhuan = ThucThu − TongChi = ThucThu + ThuTruLuong − ChiLuongTruocTru − ChiKhoanCong.
    /// <summary>Lương GV trước khi trừ (Σ LuongTruocTru).</summary>
    public double ChiLuongTruocTru { get; set; }
    /// <summary>Thu từ trừ lương GV: Σ khoản trừ tính vào lương tháng (tinh_vao_luong).</summary>
    public double ThuTruLuong { get; set; }
    /// <summary>
    /// Khoản cộng lương GV (thưởng / phụ cấp / điều chỉnh tăng) của tháng — là chi lương, đã gồm trong TongChiLuong / TongChi:
    /// TongChiLuong = ChiLuongTruocTru + ChiKhoanCong − ThuTruLuong.
    /// </summary>
    public double ChiKhoanCong { get; set; }
    /// <summary>Đã chuyển khoản trả lương tháng này (Σ bản ghi trả lương). Là tiền ra của khoản chi lương ở trên, không cộng thêm vào TongChi.</summary>
    public double DaTraLuong { get; set; }
    /// <summary>Lương GV còn phải trả = Σ lương thực nhận (làm tròn, âm tính 0) của các GV chưa được đánh dấu đã trả tháng này.</summary>
    public double ConPhaiTraLuong { get; set; }
}
