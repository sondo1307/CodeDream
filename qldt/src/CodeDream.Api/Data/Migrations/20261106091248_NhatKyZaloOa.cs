using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class NhatKyZaloOa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "zalo_lien_ket_luc",
                table: "phu_huynh",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "zalo_ma_het_han",
                table: "phu_huynh",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "zalo_ma_lien_ket",
                table: "phu_huynh",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "zalo_user_id",
                table: "phu_huynh",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "nhat_ky_thao_tac",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ten_nguoi = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    hanh_dong = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    bang = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    doi_tuong_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten_doi_tuong = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    thay_doi = table.Column<string>(type: "jsonb", nullable: true),
                    duong_dan = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ip = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nhat_ky_thao_tac", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "zalo_tin_nhan",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    phu_huynh_id = table.Column<Guid>(type: "uuid", nullable: true),
                    zalo_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    noi_dung = table.Column<string>(type: "text", nullable: false),
                    thanh_cong = table.Column<bool>(type: "boolean", nullable: false),
                    loi = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_zalo_tin_nhan", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_phu_huynh_zalo_ma_lien_ket",
                table: "phu_huynh",
                column: "zalo_ma_lien_ket");

            migrationBuilder.CreateIndex(
                name: "idx_phu_huynh_zalo_user_id",
                table: "phu_huynh",
                column: "zalo_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_nhat_ky_thao_tac_bang_doi_tuong_id",
                table: "nhat_ky_thao_tac",
                columns: new[] { "bang", "doi_tuong_id" });

            migrationBuilder.CreateIndex(
                name: "idx_nhat_ky_thao_tac_created_at",
                table: "nhat_ky_thao_tac",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "idx_nhat_ky_thao_tac_deleted_at",
                table: "nhat_ky_thao_tac",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_nhat_ky_thao_tac_nguoi_dung_id",
                table: "nhat_ky_thao_tac",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_zalo_tin_nhan_created_at",
                table: "zalo_tin_nhan",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "idx_zalo_tin_nhan_deleted_at",
                table: "zalo_tin_nhan",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_zalo_tin_nhan_phu_huynh_id",
                table: "zalo_tin_nhan",
                column: "phu_huynh_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "nhat_ky_thao_tac");

            migrationBuilder.DropTable(
                name: "zalo_tin_nhan");

            migrationBuilder.DropIndex(
                name: "idx_phu_huynh_zalo_ma_lien_ket",
                table: "phu_huynh");

            migrationBuilder.DropIndex(
                name: "idx_phu_huynh_zalo_user_id",
                table: "phu_huynh");

            migrationBuilder.DropColumn(
                name: "zalo_lien_ket_luc",
                table: "phu_huynh");

            migrationBuilder.DropColumn(
                name: "zalo_ma_het_han",
                table: "phu_huynh");

            migrationBuilder.DropColumn(
                name: "zalo_ma_lien_ket",
                table: "phu_huynh");

            migrationBuilder.DropColumn(
                name: "zalo_user_id",
                table: "phu_huynh");
        }
    }
}
