using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class TaiKhoanHocCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "mat_khau_hoc_code",
                table: "hoc_vien",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tai_khoan_hoc_code",
                table: "hoc_vien",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "mat_khau_hoc_code",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "tai_khoan_hoc_code",
                table: "hoc_vien");
        }
    }
}
