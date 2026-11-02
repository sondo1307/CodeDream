using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class HoSoGiaoVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "bang_cap",
                table: "nguoi_dung",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "lop_muc_tieu",
                table: "nguoi_dung",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ngay_sinh",
                table: "nguoi_dung",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "noi_cong_tac",
                table: "nguoi_dung",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tong_gio_tich_luy",
                table: "nguoi_dung",
                type: "numeric(10,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bang_cap",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "lop_muc_tieu",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "ngay_sinh",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "noi_cong_tac",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "tong_gio_tich_luy",
                table: "nguoi_dung");
        }
    }
}
