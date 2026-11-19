using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BacGiaoVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "bac_giao_vien_id",
                table: "nguoi_dung",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "bac_giao_vien",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    don_gia = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    don_vi = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "gio"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bac_giao_vien", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_bac_giao_vien_id",
                table: "nguoi_dung",
                column: "bac_giao_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_bac_giao_vien_deleted_at",
                table: "bac_giao_vien",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_bac_giao_vien_ten",
                table: "bac_giao_vien",
                column: "ten",
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_nguoi_dung_bac_giao_vien_bac_giao_vien_id",
                table: "nguoi_dung",
                column: "bac_giao_vien_id",
                principalTable: "bac_giao_vien",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_nguoi_dung_bac_giao_vien_bac_giao_vien_id",
                table: "nguoi_dung");

            migrationBuilder.DropTable(
                name: "bac_giao_vien");

            migrationBuilder.DropIndex(
                name: "idx_nguoi_dung_bac_giao_vien_id",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "bac_giao_vien_id",
                table: "nguoi_dung");
        }
    }
}
