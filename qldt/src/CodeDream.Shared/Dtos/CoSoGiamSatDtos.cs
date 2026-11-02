using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CodeDream.Shared.Validation;

namespace CodeDream.Shared.Dtos;

public class TaoCoSoInput
{
    [Required(AllowEmptyStrings = false), MaxLength(20)]
    public string Ma { get; set; } = "";
    [Required(AllowEmptyStrings = false), MaxLength(150)]
    public string Ten { get; set; } = "";
    public bool? KichHoat { get; set; }
}

/// <summary>Cập nhật cơ sở (null = không đổi).</summary>
public class CapNhatCoSoInput
{
    [MaxLength(20)]
    public string? Ma { get; set; }
    [MaxLength(150)]
    public string? Ten { get; set; }
    public bool? KichHoat { get; set; }
}

public class TaoLoiGiamSatInput
{
    [Required(AllowEmptyStrings = false), Uuid]
    public string NguoiDungId { get; set; } = "";
    [Uuid]
    public string? BuoiHocId { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? Ngay { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string NoiDung { get; set; } = "";
    public decimal TruGioDay { get; set; }
    public decimal TruGioTichLuy { get; set; }
    public decimal TienPhat { get; set; }
    [Uuid]
    public string? LopHocId { get; set; }
}

/// <summary>Cập nhật lỗi giám sát (null = không đổi; BuoiHocId "" = bỏ gắn buổi). Không đổi được người bị ghi lỗi.</summary>
public class CapNhatLoiGiamSatInput
{
    public string? BuoiHocId { get; set; }
    [JsonConverter(typeof(Rfc3339Converter))]
    public DateTimeOffset? Ngay { get; set; }
    public string? NoiDung { get; set; }
    public decimal? TruGioDay { get; set; }
    public decimal? TruGioTichLuy { get; set; }
    public decimal? TienPhat { get; set; }
    /// <summary>"" = bỏ gắn lớp.</summary>
    public string? LopHocId { get; set; }
}

public class LoiGiamSatOutput
{
    public string Id { get; set; } = "";
    public string NguoiDungId { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string? BuoiHocId { get; set; }
    public string? LopHocId { get; set; }
    /// <summary>Tên lớp của buổi gắn với lỗi; không gắn buổi thì lấy lớp được gắn hoặc tên lớp đã ghi.</summary>
    public string TenLop { get; set; } = "";
    public DateTimeOffset? NgayGioBuoi { get; set; }
    public DateTimeOffset Ngay { get; set; }
    public string NoiDung { get; set; } = "";
    public decimal TruGioDay { get; set; }
    public decimal TruGioTichLuy { get; set; }
    public decimal TienPhat { get; set; }
    public string NguoiGhi { get; set; } = "";
}
