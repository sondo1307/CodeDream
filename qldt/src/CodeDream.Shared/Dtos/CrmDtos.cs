using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

/// <summary>Thu lead (FR-CRM-01).</summary>
public class TaoLeadInput
{
    private string? _email;

    [Required(AllowEmptyStrings = false)]
    public string? Ten { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string? SoDienThoai { get; set; }
    /// <summary>omitempty: chuỗi rỗng coi như không nhập.</summary>
    [EmailAddress]
    public string? Email { get => _email; set => _email = value == "" ? null : value; }
    public string? Nguon { get; set; }
    public string? QuanTam { get; set; }
    public string? GhiChu { get; set; }
    [Uuid]
    public string? SaleId { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? LichGoiKe { get; set; }
}

public class CapNhatLeadInput
{
    public string? Ten { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? Nguon { get; set; }
    public string? QuanTam { get; set; }
    public string? GhiChu { get; set; }
    public string? TrangThai { get; set; }
    public string? SaleId { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? LichGoiKe { get; set; }
}

/// <summary>Chốt lead thành học viên (FR-CRM-01).</summary>
public class ChotLeadInput
{
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? NgaySinh { get; set; }
    public string? Truong { get; set; }
    public string? GhiChu { get; set; }
}

public class PhanLoaiPheu
{
    public string TrangThai { get; set; } = "";
    public long SoLuong { get; set; }
}

/// <summary>Thống kê phễu chuyển đổi (FR-CRM-04).</summary>
public class ThongKePheu
{
    public List<PhanLoaiPheu> Pheu { get; set; } = [];
    public long Tong { get; set; }
    public long DaChot { get; set; }
    public double TyLeChuyenDoi { get; set; }
}
