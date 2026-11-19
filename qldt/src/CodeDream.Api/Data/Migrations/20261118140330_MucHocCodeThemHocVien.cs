using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class MucHocCodeThemHocVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ghi_chu_muc_hoc_code_them",
                table: "hoc_vien",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "han_muc_hoc_code_them",
                table: "hoc_vien",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "muc_hoc_code_them",
                table: "hoc_vien",
                type: "jsonb",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ghi_chu_muc_hoc_code_them",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "han_muc_hoc_code_them",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "muc_hoc_code_them",
                table: "hoc_vien");
        }
    }
}
