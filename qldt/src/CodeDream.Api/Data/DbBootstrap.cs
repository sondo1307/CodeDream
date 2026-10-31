using CodeDream.Api.Infrastructure;
using CodeDream.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CodeDream.Api.Data;

/// <summary>Khởi tạo CSDL khi chạy: tạo database, migrate, seed vai trò &amp; admin.</summary>
public static class DbBootstrap
{
    /// <summary>Tên migration đầu tiên — trùng khớp lược đồ mà backend Go đã tạo.</summary>
    private const string BaselineMigration = "20261031042850_KhoiTao";

    /// <summary>Tạo database đích nếu chưa tồn tại (không cần psql/createdb).</summary>
    public static async Task EnsureDatabase(AppConfig cfg)
    {
        await using var conn = new NpgsqlConnection(cfg.ConnectionString("postgres"));
        await conn.OpenAsync();
        await using var check = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM pg_database WHERE datname = @n)", conn);
        check.Parameters.AddWithValue("n", cfg.DbName);
        if (await check.ExecuteScalarAsync() is true) return;
        // Tên database an toàn (chỉ chữ/số/gạch dưới, do cấu hình đặt) nên nối trực tiếp được.
        await using var create = new NpgsqlCommand($"CREATE DATABASE \"{cfg.DbName}\"", conn);
        await create.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Áp dụng migration. CSDL do backend Go tạo trước đó đã có đủ bảng nên được đánh dấu
    /// baseline, không chạy lại migration đầu tiên và không đụng tới dữ liệu.
    /// </summary>
    public static async Task Migrate(AppDb db)
    {
        var conn = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync();
        await using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = """
                SELECT to_regclass('public.nguoi_dung') IS NOT NULL
                   AND to_regclass('public."__EFMigrationsHistory"') IS NULL
                """;
            if (await cmd.ExecuteScalarAsync() is true)
            {
                await using var baseline = conn.CreateCommand();
                baseline.CommandText = $"""
                    CREATE TABLE "__EFMigrationsHistory" (
                        "MigrationId" character varying(150) NOT NULL PRIMARY KEY,
                        "ProductVersion" character varying(32) NOT NULL);
                    INSERT INTO "__EFMigrationsHistory" VALUES ('{BaselineMigration}', '10.0.0');
                    """;
                await baseline.ExecuteNonQueryAsync();
            }
        }
        await db.Database.CloseConnectionAsync();
        await db.Database.MigrateAsync();
    }

    /// <summary>Seed dữ liệu nền: 7 vai trò + admin đầu tiên. Chạy nhiều lần không tạo trùng.</summary>
    public static async Task Seed(AppDb db)
    {
        foreach (var vt in Quyen.DanhSachVaiTroMacDinh())
        {
            var ton = await db.VaiTros.FirstOrDefaultAsync(x => x.Ma == vt.Ma);
            if (ton is null)
            {
                db.VaiTros.Add(vt);
            }
            else
            {
                // Cập nhật lại bộ quyền để đồng bộ khi ma trận thay đổi.
                ton.Ten = vt.Ten;
                ton.MoTa = vt.MoTa;
                ton.Quyen = vt.Quyen;
                ton.HeThong = vt.HeThong;
            }
        }
        await db.SaveChangesAsync();

        var phone = Env("ADMIN_PHONE", "admin");
        if (await db.NguoiDungs.AnyAsync(x => x.SoDienThoai == phone)) return;

        db.NguoiDungs.Add(new NguoiDung
        {
            HoTen = Env("ADMIN_NAME", "Quản trị viên"),
            SoDienThoai = phone,
            Email = Env("ADMIN_EMAIL", "admin@codedream.edu.vn"),
            MatKhau = BCrypt.Net.BCrypt.HashPassword(Env("ADMIN_PASSWORD", "admin123"), 10),
            TrangThai = UserStatus.Active,
            VaiTros = [await db.VaiTros.FirstAsync(x => x.Ma == Roles.Admin)],
        });
        await db.SaveChangesAsync();
    }

    private static string Env(string k, string def)
    {
        var v = Environment.GetEnvironmentVariable(k);
        return string.IsNullOrEmpty(v) ? def : v;
    }
}
