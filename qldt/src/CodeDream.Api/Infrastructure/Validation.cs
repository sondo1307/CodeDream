using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CodeDream.Api.Infrastructure;

/// <summary>Kiểm tra DataAnnotations trên DTO, gộp lỗi thành một thông báo tiếng Việt gọn.</summary>
public static class Validation
{
    public static void Check(object input)
    {
        var msgs = new List<string>();
        foreach (var prop in input.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var value = prop.GetValue(input);
            foreach (var attr in prop.GetCustomAttributes<ValidationAttribute>())
            {
                if (!attr.IsValid(value)) msgs.Add(MoTa(prop.Name, attr));
            }
        }
        if (msgs.Count > 0) throw ApiException.BadRequest(string.Join("; ", msgs));
    }

    private static string MoTa(string prop, ValidationAttribute attr) => MoTaLoi(prop.EndsWith("Id") ? prop[..^2] + "ID" : prop, attr);

    private static string MoTaLoi(string field, ValidationAttribute attr) => attr switch
    {
        RequiredAttribute => $"{field} là bắt buộc",
        EmailAddressAttribute => $"{field} không đúng định dạng email",
        MinLengthAttribute a => $"{field} phải có tối thiểu {a.Length} ký tự/phần tử",
        MaxLengthAttribute a => $"{field} vượt quá độ dài cho phép {a.Length}",
        _ => $"{field} không hợp lệ",
    };
}

/// <summary>Chuỗi rỗng hoặc UUID hợp lệ (tương đương validate:"omitempty,uuid4").</summary>
public class UuidAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is null || value is string { Length: 0 } || (value is string s && Guid.TryParse(s, out _));
}
