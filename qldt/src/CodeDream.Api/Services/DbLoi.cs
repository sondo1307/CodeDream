using CodeDream.Api.Data;
using CodeDream.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CodeDream.Api.Services;

/// <summary>Tiện ích dùng chung của nhóm dịch vụ: đổi lỗi DB thành thông báo như Go, băm mật khẩu.</summary>
internal static class DbLoi
{
    /// <summary>Văn bản lỗi giống err.Error() của pgx.</summary>
    public static string Msg(Exception e)
    {
        var pg = e as PostgresException ?? e.InnerException as PostgresException;
        return pg is not null ? $"{pg.Severity}: {pg.MessageText} (SQLSTATE {pg.SqlState})" : e.Message;
    }

    public static bool LaLoiDb(Exception e) => e is DbUpdateException or PostgresException;

    /// <summary>SaveChanges; lỗi DB đổi thành ApiException do handler Go quy định.</summary>
    public static async Task Luu(this AppDb db, Func<string, ApiException> loi)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e)
        {
            throw loi(Msg(e));
        }
    }

    public static string BamMatKhau(string matKhau, Func<string, ApiException> loi)
    {
        // bcrypt của Go từ chối mật khẩu quá 72 byte thay vì cắt bớt.
        if (System.Text.Encoding.UTF8.GetByteCount(matKhau) > 72) throw loi("bcrypt: password length exceeds 72 bytes");
        return BCrypt.Net.BCrypt.HashPassword(matKhau, 10);
    }

    public static bool KiemTraMatKhau(string hash, string matKhau)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(matKhau, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }

    /// <summary>Tương đương parseUUIDs: bỏ qua phần tử sai định dạng.</summary>
    public static List<Guid> ParseUuids(IEnumerable<string>? ss) =>
        (ss ?? []).Select(s => Guid.TryParse(s, out var id) ? id : (Guid?)null).Where(g => g is not null).Select(g => g!.Value).ToList();

    /// <summary>Tham số lọc dạng chuỗi: sai UUID thì PostgreSQL báo lỗi → 500 với thông báo của handler.</summary>
    public static Guid IdLoc(string s, string loi500) =>
        Guid.TryParse(s, out var id) ? id : throw ApiException.ServerError(loi500);

    /// <summary>Go `omitempty`: collection rỗng thì bỏ khỏi JSON.</summary>
    public static List<T>? Gon<T>(this List<T>? ds) => ds is { Count: > 0 } ? ds : null;
}
