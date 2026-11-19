using System.Text.Json.Serialization;

namespace CodeDream.Shared.Models;

/// <summary>Model gốc cho mọi bảng: khóa chính UUID + mốc thời gian + xóa mềm (SRS mục 6).</summary>
public abstract class Base
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    [JsonIgnore]
    public DateTimeOffset? DeletedAt { get; set; }
}
