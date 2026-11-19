using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class DanhGiaBuoi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "danh_gia_buoi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    btvn_buoi_truoc = table.Column<string>(type: "text", nullable: true),
                    danh_gia_buoi_hoc = table.Column<string>(type: "text", nullable: true),
                    noi_dung_buoi_hoc = table.Column<string>(type: "text", nullable: true),
                    btvn = table.Column<string>(type: "text", nullable: true),
                    noi_dung_buoi_toi = table.Column<string>(type: "text", nullable: true),
                    ghi_chu_cskh = table.Column<string>(type: "text", nullable: true),
                    nguoi_ghi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_danh_gia_buoi", x => x.id);
                    table.ForeignKey(
                        name: "FK_danh_gia_buoi_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_danh_gia_buoi_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_danh_gia_buoi_nguoi_dung_nguoi_ghi_id",
                        column: x => x.nguoi_ghi_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_buoi_buoi_hoc_id_hoc_vien_id",
                table: "danh_gia_buoi",
                columns: new[] { "buoi_hoc_id", "hoc_vien_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_buoi_deleted_at",
                table: "danh_gia_buoi",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_buoi_hoc_vien_id",
                table: "danh_gia_buoi",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_buoi_nguoi_ghi_id",
                table: "danh_gia_buoi",
                column: "nguoi_ghi_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "danh_gia_buoi");
        }
    }
}
