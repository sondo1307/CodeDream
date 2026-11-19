using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BaoCaoVanHanhDayDu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "chuc_vu",
                table: "nguoi_dung",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ma_nhan_vien",
                table: "nguoi_dung",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phong_ban",
                table: "nguoi_dung",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "co_so_id",
                table: "lop_hoc",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "loai_gio",
                table: "lop_hoc",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "tro_giang_id",
                table: "lop_hoc",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ly_do_nghi",
                table: "buoi_hoc",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ngay_gio_goc",
                table: "buoi_hoc",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "co_so",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ten = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    kich_hoat = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_co_so", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "loi_giam_sat",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ngay = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    noi_dung = table.Column<string>(type: "text", nullable: false),
                    tru_gio_day = table.Column<decimal>(type: "numeric(6,2)", nullable: false, defaultValue: 0m),
                    tru_gio_tich_luy = table.Column<decimal>(type: "numeric(6,2)", nullable: false, defaultValue: 0m),
                    nguoi_ghi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loi_giam_sat", x => x.id);
                    table.ForeignKey(
                        name: "FK_loi_giam_sat_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_loi_giam_sat_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_loi_giam_sat_nguoi_dung_nguoi_ghi_id",
                        column: x => x.nguoi_ghi_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_ma_nhan_vien",
                table: "nguoi_dung",
                column: "ma_nhan_vien");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_co_so_id",
                table: "lop_hoc",
                column: "co_so_id");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_tro_giang_id",
                table: "lop_hoc",
                column: "tro_giang_id");

            migrationBuilder.CreateIndex(
                name: "idx_co_so_deleted_at",
                table: "co_so",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_co_so_ma",
                table: "co_so",
                column: "ma",
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_loi_giam_sat_buoi_hoc_id",
                table: "loi_giam_sat",
                column: "buoi_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_loi_giam_sat_deleted_at",
                table: "loi_giam_sat",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_loi_giam_sat_ngay",
                table: "loi_giam_sat",
                column: "ngay");

            migrationBuilder.CreateIndex(
                name: "idx_loi_giam_sat_nguoi_dung_id",
                table: "loi_giam_sat",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_loi_giam_sat_nguoi_ghi_id",
                table: "loi_giam_sat",
                column: "nguoi_ghi_id");

            migrationBuilder.AddForeignKey(
                name: "FK_lop_hoc_co_so_co_so_id",
                table: "lop_hoc",
                column: "co_so_id",
                principalTable: "co_so",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_lop_hoc_nguoi_dung_tro_giang_id",
                table: "lop_hoc",
                column: "tro_giang_id",
                principalTable: "nguoi_dung",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_lop_hoc_co_so_co_so_id",
                table: "lop_hoc");

            migrationBuilder.DropForeignKey(
                name: "FK_lop_hoc_nguoi_dung_tro_giang_id",
                table: "lop_hoc");

            migrationBuilder.DropTable(
                name: "co_so");

            migrationBuilder.DropTable(
                name: "loi_giam_sat");

            migrationBuilder.DropIndex(
                name: "idx_nguoi_dung_ma_nhan_vien",
                table: "nguoi_dung");

            migrationBuilder.DropIndex(
                name: "idx_lop_hoc_co_so_id",
                table: "lop_hoc");

            migrationBuilder.DropIndex(
                name: "idx_lop_hoc_tro_giang_id",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "chuc_vu",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "ma_nhan_vien",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "phong_ban",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "co_so_id",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "loai_gio",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "tro_giang_id",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "ly_do_nghi",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "ngay_gio_goc",
                table: "buoi_hoc");
        }
    }
}
