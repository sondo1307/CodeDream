using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class PhieuDanhGia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "phieu_danh_gia",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    noi_dung = table.Column<string>(type: "jsonb", nullable: false),
                    nguoi_ghi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_phieu_danh_gia", x => x.id);
                    table.ForeignKey(
                        name: "FK_phieu_danh_gia_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_phieu_danh_gia_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_phieu_danh_gia_deleted_at",
                table: "phieu_danh_gia",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_phieu_danh_gia_hoc_vien_id",
                table: "phieu_danh_gia",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_phieu_danh_gia_lop_hoc_id_hoc_vien_id_loai",
                table: "phieu_danh_gia",
                columns: new[] { "lop_hoc_id", "hoc_vien_id", "loai" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "phieu_danh_gia");
        }
    }
}
