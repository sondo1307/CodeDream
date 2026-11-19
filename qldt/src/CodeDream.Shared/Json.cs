using System.Text.Json;
using System.Text.Json.Serialization;

namespace CodeDream.Shared;

/// <summary>Cấu hình JSON dùng chung API và client: snake_case, chịu vòng tham chiếu của EF.</summary>
public static class Json
{
    public static void Apply(JsonSerializerOptions o)
    {
        o.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        o.PropertyNameCaseInsensitive = true;
        o.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        o.Converters.Add(new DecimalConverter());
        o.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    }

    /// <summary>Bỏ số 0 thừa: numeric(12,2) đọc ra 200000.00 vẫn ghi thành 200000.</summary>
    private sealed class DecimalConverter : JsonConverter<decimal>
    {
        public override decimal Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o) => r.GetDecimal();

        public override void Write(Utf8JsonWriter w, decimal v, JsonSerializerOptions o) =>
            w.WriteNumberValue(v / 1.000000000000000000000000000000000m);
    }

    public static readonly JsonSerializerOptions Options = Create();

    private static JsonSerializerOptions Create()
    {
        var o = new JsonSerializerOptions();
        Apply(o);
        return o;
    }
}
