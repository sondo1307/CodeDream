using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoLaiLop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "dong_lop_luc",
                table: "lop_hoc",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ngay_ket_thuc_truoc_dong",
                table: "lop_hoc",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "dong_lop_luc",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "ngay_ket_thuc_truoc_dong",
                table: "lop_hoc");
        }
    }
}
