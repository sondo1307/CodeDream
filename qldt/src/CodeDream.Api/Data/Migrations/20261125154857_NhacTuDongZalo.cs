using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class NhacTuDongZalo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "hoc_vien_id",
                table: "zalo_tin_nhan",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "zalo_lien_ket_luc",
                table: "hoc_vien",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "zalo_ma_het_han",
                table: "hoc_vien",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "zalo_ma_lien_ket",
                table: "hoc_vien",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "zalo_user_id",
                table: "hoc_vien",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "btvn_hoc_code",
                table: "buoi_hoc",
                type: "jsonb",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "nhac_tu_dong",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "dang_gui"),
                    so_tin_phu_huynh = table.Column<int>(type: "integer", nullable: false),
                    so_tin_hoc_sinh = table.Column<int>(type: "integer", nullable: false),
                    btvn_xong = table.Column<int>(type: "integer", nullable: true),
                    btvn_tong = table.Column<int>(type: "integer", nullable: true),
                    noi_dung = table.Column<string>(type: "text", nullable: true),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nhac_tu_dong", x => x.id);
                    table.ForeignKey(
                        name: "FK_nhac_tu_dong_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_nhac_tu_dong_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_nhac_tu_dong_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_zalo_tin_nhan_hoc_vien_id",
                table: "zalo_tin_nhan",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_zalo_ma_lien_ket",
                table: "hoc_vien",
                column: "zalo_ma_lien_ket");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_zalo_user_id",
                table: "hoc_vien",
                column: "zalo_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_buoi_hoc_id",
                table: "nhac_tu_dong",
                column: "buoi_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_created_at",
                table: "nhac_tu_dong",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_deleted_at",
                table: "nhac_tu_dong",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_duy_nhat",
                table: "nhac_tu_dong",
                columns: new[] { "loai", "buoi_hoc_id", "hoc_vien_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_hoc_vien_id",
                table: "nhac_tu_dong",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_lop_hoc_id",
                table: "nhac_tu_dong",
                column: "lop_hoc_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "nhac_tu_dong");

            migrationBuilder.DropIndex(
                name: "idx_zalo_tin_nhan_hoc_vien_id",
                table: "zalo_tin_nhan");

            migrationBuilder.DropIndex(
                name: "idx_hoc_vien_zalo_ma_lien_ket",
                table: "hoc_vien");

            migrationBuilder.DropIndex(
                name: "idx_hoc_vien_zalo_user_id",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "hoc_vien_id",
                table: "zalo_tin_nhan");

            migrationBuilder.DropColumn(
                name: "zalo_lien_ket_luc",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "zalo_ma_het_han",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "zalo_ma_lien_ket",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "zalo_user_id",
                table: "hoc_vien");

            migrationBuilder.DropColumn(
                name: "btvn_hoc_code",
                table: "buoi_hoc");
        }
    }
}
