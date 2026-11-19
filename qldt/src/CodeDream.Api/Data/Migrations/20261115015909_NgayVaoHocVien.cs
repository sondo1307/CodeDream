using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class NgayVaoHocVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ngay_vao",
                table: "hoc_vien",
                type: "timestamp with time zone",
                nullable: true);

            // Học viên cũ: lấy ngày ghi danh sớm nhất, chưa ghi danh lớp nào thì lấy ngày tạo hồ sơ.
            migrationBuilder.Sql("""
                UPDATE hoc_vien h SET ngay_vao = COALESCE(
                    (SELECT MIN(g.ngay_ghi_danh) FROM ghi_danh g WHERE g.hoc_vien_id = h.id AND g.deleted_at IS NULL),
                    h.created_at)
                WHERE h.ngay_vao IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ngay_vao",
                table: "hoc_vien");
        }
    }
}
