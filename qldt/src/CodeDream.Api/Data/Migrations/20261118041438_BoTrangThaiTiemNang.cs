using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BoTrangThaiTiemNang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "trang_thai",
                table: "hoc_vien",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "dang_hoc",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldDefaultValue: "tiem_nang");

            // Bỏ trạng thái "tiềm năng": học viên đã có hồ sơ coi là đang học.
            migrationBuilder.Sql("UPDATE hoc_vien SET trang_thai = 'dang_hoc' WHERE trang_thai = 'tiem_nang';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "trang_thai",
                table: "hoc_vien",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "tiem_nang",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldDefaultValue: "dang_hoc");
        }
    }
}
