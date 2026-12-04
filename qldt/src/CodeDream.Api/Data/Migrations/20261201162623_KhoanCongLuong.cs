using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class KhoanCongLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "khoan_cong_luong",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    thang = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "thuong"),
                    ly_do = table.Column<string>(type: "text", nullable: false),
                    so_tien = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    nguoi_tao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_khoan_cong_luong", x => x.id);
                    table.ForeignKey(
                        name: "FK_khoan_cong_luong_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_khoan_cong_luong_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_khoan_cong_luong_deleted_at",
                table: "khoan_cong_luong",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_cong_luong_nguoi_dung_id_thang",
                table: "khoan_cong_luong",
                columns: new[] { "nguoi_dung_id", "thang" });

            migrationBuilder.CreateIndex(
                name: "idx_khoan_cong_luong_nguoi_tao_id",
                table: "khoan_cong_luong",
                column: "nguoi_tao_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_cong_luong_thang",
                table: "khoan_cong_luong",
                column: "thang");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "khoan_cong_luong");
        }
    }
}
