using System.Text;
using System.Text.Json.Nodes;

namespace CodeDream.HocOnline.Tests;

sealed class GioCoDinh(DateTimeOffset luc) : TimeProvider
{
    public DateTimeOffset Luc { get; set; } = luc;
    public override DateTimeOffset GetUtcNow() => Luc;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}

static class Jwt
{
    public static JsonObject Than(string jwt)
    {
        var s = jwt.Split('.')[1].Replace('-', '+').Replace('_', '/');
        return JsonNode.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '='))))!.AsObject();
    }
}

sealed class ThuMucTam : IDisposable
{
    public string DuongDan { get; } = Directory.CreateTempSubdirectory("hoc-online-test-").FullName;
    public void Dispose() { try { Directory.Delete(DuongDan, true); } catch (IOException) { } }
}
