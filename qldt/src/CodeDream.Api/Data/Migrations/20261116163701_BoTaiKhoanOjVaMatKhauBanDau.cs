using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BoTaiKhoanOjVaMatKhauBanDau : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tai_khoan_oj",
                table: "hoc_vien");

            migrationBuilder.AddColumn<string>(
                name: "mat_khau_ban_dau",
                table: "nguoi_dung",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "mat_khau_ban_dau",
                table: "nguoi_dung");

            migrationBuilder.AddColumn<string>(
                name: "tai_khoan_oj",
                table: "hoc_vien",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
