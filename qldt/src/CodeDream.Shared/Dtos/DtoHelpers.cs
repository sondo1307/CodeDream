using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

// Namespace riêng để không đụng tên khi nhóm khác định nghĩa attribute trong CodeDream.Shared.Dtos.
namespace CodeDream.Shared.Validation;

/// <summary>Rỗng hoặc đúng UUID v4 chữ thường (validate:"uuid4"); kết hợp [Required] nếu bắt buộc.</summary>
[AttributeUsage(AttributeTargets.Property)]
public partial class UuidAttribute : ValidationAttribute
{
    [GeneratedRegex("^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$")]
    private static partial Regex Uuid4();

    public override bool IsValid(object? value) =>
        value is null or "" || (value is string s && Uuid4().IsMatch(s));
}

/// <summary>
/// validate:"min=n" của Go: chuỗi (bỏ qua rỗng/null, đếm theo rune), số, hoặc danh sách.
/// Kế thừa MinLengthAttribute để Validation.Check sinh đúng câu "phải có tối thiểu n ký tự/phần tử".
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class MinAttribute(int n) : MinLengthAttribute(n)
{
    public override bool IsValid(object? value) => value switch
    {
        null or "" => true,
        string s => s.EnumerateRunes().Count() >= Length,
        ICollection c => c.Count >= Length,
        _ => Convert.ToDouble(value, CultureInfo.InvariantCulture) >= Length,
    };
}

/// <summary>Chỉ nhận thời gian RFC3339 như time.Time của Go (ngày trơn hoặc thiếu múi giờ → lỗi).</summary>
public partial class Rfc3339Converter : JsonConverter<DateTimeOffset?>
{
    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?(Z|[+-]\d{2}:\d{2})$")]
    private static partial Regex Dinhdang();

    public static bool TryParse(string? s, out DateTimeOffset t)
    {
        t = default;
        return s is not null && Dinhdang().IsMatch(s)
            && DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out t);
    }

    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        if (reader.TokenType == JsonTokenType.String && TryParse(reader.GetString(), out var t)) return t;
        throw new JsonException("Thời gian không đúng RFC3339");
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteStringValue(value.Value);
    }
}
