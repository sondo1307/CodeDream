using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class DuLieuTrungTam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ten",
                table: "lop_hoc",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "phong",
                table: "lop_hoc",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ghi_chu",
                table: "lop_hoc",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "gv_ra_de_id",
                table: "lop_hoc",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "link_zalo",
                table: "lop_hoc",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ma_lop",
                table: "lop_hoc",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tien_ho_tro",
                table: "lop_hoc",
                type: "numeric(12,2)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "lop_hoc_id",
                table: "loi_giam_sat",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ten_lop",
                table: "loi_giam_sat",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tien_phat",
                table: "loi_giam_sat",
                type: "numeric(12,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "phong",
                table: "buoi_hoc",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ghi_chu",
                table: "buoi_hoc",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "gv_ra_de_id",
                table: "buoi_hoc",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "la_basic_adv",
                table: "buoi_hoc",
                type: "boolean",
                nullable: true,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "link_hoc",
                table: "buoi_hoc",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nguoi_ghi_nhan",
                table: "buoi_hoc",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tien_ho_tro",
                table: "buoi_hoc",
                type: "numeric(12,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tinh_trang",
                table: "buoi_hoc",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "buoi_hoc_giao_vien",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_buoi_hoc_giao_vien", x => x.id);
                    table.ForeignKey(
                        name: "FK_buoi_hoc_giao_vien_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_buoi_hoc_giao_vien_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_gv_ra_de_id",
                table: "lop_hoc",
                column: "gv_ra_de_id");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_ma_lop",
                table: "lop_hoc",
                column: "ma_lop");

            migrationBuilder.CreateIndex(
                name: "idx_loi_giam_sat_lop_hoc_id",
                table: "loi_giam_sat",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_gv_ra_de_id",
                table: "buoi_hoc",
                column: "gv_ra_de_id");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_giao_vien_buoi_hoc_id_nguoi_dung_id",
                table: "buoi_hoc_giao_vien",
                columns: new[] { "buoi_hoc_id", "nguoi_dung_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_giao_vien_deleted_at",
                table: "buoi_hoc_giao_vien",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_giao_vien_nguoi_dung_id",
                table: "buoi_hoc_giao_vien",
                column: "nguoi_dung_id");

            migrationBuilder.AddForeignKey(
                name: "FK_buoi_hoc_nguoi_dung_gv_ra_de_id",
                table: "buoi_hoc",
                column: "gv_ra_de_id",
                principalTable: "nguoi_dung",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_loi_giam_sat_lop_hoc_lop_hoc_id",
                table: "loi_giam_sat",
                column: "lop_hoc_id",
                principalTable: "lop_hoc",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_lop_hoc_nguoi_dung_gv_ra_de_id",
                table: "lop_hoc",
                column: "gv_ra_de_id",
                principalTable: "nguoi_dung",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_buoi_hoc_nguoi_dung_gv_ra_de_id",
                table: "buoi_hoc");

            migrationBuilder.DropForeignKey(
                name: "FK_loi_giam_sat_lop_hoc_lop_hoc_id",
                table: "loi_giam_sat");

            migrationBuilder.DropForeignKey(
                name: "FK_lop_hoc_nguoi_dung_gv_ra_de_id",
                table: "lop_hoc");

            migrationBuilder.DropTable(
                name: "buoi_hoc_giao_vien");

            migrationBuilder.DropIndex(
                name: "idx_lop_hoc_gv_ra_de_id",
                table: "lop_hoc");

            migrationBuilder.DropIndex(
                name: "idx_lop_hoc_ma_lop",
                table: "lop_hoc");

            migrationBuilder.DropIndex(
                name: "idx_loi_giam_sat_lop_hoc_id",
                table: "loi_giam_sat");

            migrationBuilder.DropIndex(
                name: "idx_buoi_hoc_gv_ra_de_id",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "ghi_chu",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "gv_ra_de_id",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "link_zalo",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "ma_lop",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "tien_ho_tro",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "lop_hoc_id",
                table: "loi_giam_sat");

            migrationBuilder.DropColumn(
                name: "ten_lop",
                table: "loi_giam_sat");

            migrationBuilder.DropColumn(
                name: "tien_phat",
                table: "loi_giam_sat");

            migrationBuilder.DropColumn(
                name: "ghi_chu",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "gv_ra_de_id",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "la_basic_adv",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "link_hoc",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "nguoi_ghi_nhan",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "tien_ho_tro",
                table: "buoi_hoc");

            migrationBuilder.DropColumn(
                name: "tinh_trang",
                table: "buoi_hoc");

            migrationBuilder.AlterColumn<string>(
                name: "ten",
                table: "lop_hoc",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "phong",
                table: "lop_hoc",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "phong",
                table: "buoi_hoc",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);
        }
    }
}
