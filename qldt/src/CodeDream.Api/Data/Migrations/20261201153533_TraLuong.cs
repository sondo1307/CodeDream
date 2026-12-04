using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class TraLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tra_luong",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    thang = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    so_tien = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    nguoi_tra_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ten_nguoi_tra = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ngay_tra = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    noi_dung = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ngan_hang = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    so_tai_khoan = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    chu_tai_khoan = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tra_luong", x => x.id);
                    table.ForeignKey(
                        name: "FK_tra_luong_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tra_luong_nguoi_dung_nguoi_tra_id",
                        column: x => x.nguoi_tra_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_tra_luong_deleted_at",
                table: "tra_luong",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_tra_luong_nguoi_tra_id",
                table: "tra_luong",
                column: "nguoi_tra_id");

            migrationBuilder.CreateIndex(
                name: "idx_tra_luong_thang",
                table: "tra_luong",
                column: "thang");

            migrationBuilder.CreateIndex(
                name: "idx_traluong_nd_thang",
                table: "tra_luong",
                columns: new[] { "nguoi_dung_id", "thang" },
                unique: true,
                filter: "deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tra_luong");
        }
    }
}
