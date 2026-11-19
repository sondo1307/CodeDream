using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BoKhungGioChuan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "phut_moi_buoi",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "so_buoi_moi_tuan",
                table: "khoa_hoc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "phut_moi_buoi",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "so_buoi_moi_tuan",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);
        }
    }
}
