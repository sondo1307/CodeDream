using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class DonTu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "don_tu",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    nguoi_tao_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "cho_duyet"),
                    tieu_de = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ly_do = table.Column<string>(type: "text", nullable: false),
                    tu_ngay = table.Column<DateOnly>(type: "date", nullable: true),
                    den_ngay = table.Column<DateOnly>(type: "date", nullable: true),
                    nua_ngay = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    loai_nghi = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    kieu_gio = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    gio = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    so_tien = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    thang = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    nguoi_ban_giao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    nguoi_duyet_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ngay_duyet = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ghi_chu_duyet = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_don_tu", x => x.id);
                    table.ForeignKey(
                        name: "FK_don_tu_nguoi_dung_nguoi_ban_giao_id",
                        column: x => x.nguoi_ban_giao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_don_tu_nguoi_dung_nguoi_duyet_id",
                        column: x => x.nguoi_duyet_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_don_tu_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_don_tu_deleted_at",
                table: "don_tu",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_don_tu_nguoi_ban_giao_id",
                table: "don_tu",
                column: "nguoi_ban_giao_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_tu_nguoi_duyet_id",
                table: "don_tu",
                column: "nguoi_duyet_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_tu_nguoi_tao_id",
                table: "don_tu",
                column: "nguoi_tao_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_tu_trang_thai_loai",
                table: "don_tu",
                columns: new[] { "trang_thai", "loai" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "don_tu");
        }
    }
}
