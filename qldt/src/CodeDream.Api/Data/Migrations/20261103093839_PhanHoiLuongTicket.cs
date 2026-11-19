using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class PhanHoiLuongTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "phan_hoi_luong_lich_su",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    xac_nhan_luong_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten_nguoi = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    hanh_dong = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    noi_dung = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_phan_hoi_luong_lich_su", x => x.id);
                    table.ForeignKey(
                        name: "FK_phan_hoi_luong_lich_su_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_phan_hoi_luong_lich_su_xac_nhan_luong_xac_nhan_luong_id",
                        column: x => x.xac_nhan_luong_id,
                        principalTable: "xac_nhan_luong",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_phan_hoi_luong_lich_su_deleted_at",
                table: "phan_hoi_luong_lich_su",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_phan_hoi_luong_lich_su_nguoi_dung_id",
                table: "phan_hoi_luong_lich_su",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_phan_hoi_luong_lich_su_xac_nhan_luong_id",
                table: "phan_hoi_luong_lich_su",
                column: "xac_nhan_luong_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "phan_hoi_luong_lich_su");
        }
    }
}
