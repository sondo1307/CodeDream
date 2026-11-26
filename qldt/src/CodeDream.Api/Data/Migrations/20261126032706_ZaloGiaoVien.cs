using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class ZaloGiaoVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_nhac_tu_dong_hoc_vien_hoc_vien_id",
                table: "nhac_tu_dong");

            migrationBuilder.AddColumn<Guid>(
                name: "nguoi_dung_id",
                table: "zalo_tin_nhan",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "hoc_vien_id",
                table: "nhac_tu_dong",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "nguoi_dung_id",
                table: "nhac_tu_dong",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "so_tin_giao_vien",
                table: "nhac_tu_dong",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "zalo_lien_ket_luc",
                table: "nguoi_dung",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "zalo_ma_het_han",
                table: "nguoi_dung",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "zalo_ma_lien_ket",
                table: "nguoi_dung",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "zalo_user_id",
                table: "nguoi_dung",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "idx_zalo_tin_nhan_nguoi_dung_id",
                table: "zalo_tin_nhan",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_duy_nhat_gv",
                table: "nhac_tu_dong",
                columns: new[] { "loai", "buoi_hoc_id", "nguoi_dung_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_nguoi_dung_id",
                table: "nhac_tu_dong",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_zalo_ma_lien_ket",
                table: "nguoi_dung",
                column: "zalo_ma_lien_ket");

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_zalo_user_id",
                table: "nguoi_dung",
                column: "zalo_user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_nhac_tu_dong_hoc_vien_hoc_vien_id",
                table: "nhac_tu_dong",
                column: "hoc_vien_id",
                principalTable: "hoc_vien",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_nhac_tu_dong_nguoi_dung_nguoi_dung_id",
                table: "nhac_tu_dong",
                column: "nguoi_dung_id",
                principalTable: "nguoi_dung",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_nhac_tu_dong_hoc_vien_hoc_vien_id",
                table: "nhac_tu_dong");

            migrationBuilder.DropForeignKey(
                name: "FK_nhac_tu_dong_nguoi_dung_nguoi_dung_id",
                table: "nhac_tu_dong");

            migrationBuilder.DropIndex(
                name: "idx_zalo_tin_nhan_nguoi_dung_id",
                table: "zalo_tin_nhan");

            migrationBuilder.DropIndex(
                name: "idx_nhac_tu_dong_duy_nhat_gv",
                table: "nhac_tu_dong");

            migrationBuilder.DropIndex(
                name: "idx_nhac_tu_dong_nguoi_dung_id",
                table: "nhac_tu_dong");

            migrationBuilder.DropIndex(
                name: "idx_nguoi_dung_zalo_ma_lien_ket",
                table: "nguoi_dung");

            migrationBuilder.DropIndex(
                name: "idx_nguoi_dung_zalo_user_id",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "nguoi_dung_id",
                table: "zalo_tin_nhan");

            migrationBuilder.DropColumn(
                name: "nguoi_dung_id",
                table: "nhac_tu_dong");

            migrationBuilder.DropColumn(
                name: "so_tin_giao_vien",
                table: "nhac_tu_dong");

            migrationBuilder.DropColumn(
                name: "zalo_lien_ket_luc",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "zalo_ma_het_han",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "zalo_ma_lien_ket",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "zalo_user_id",
                table: "nguoi_dung");

            migrationBuilder.AlterColumn<Guid>(
                name: "hoc_vien_id",
                table: "nhac_tu_dong",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_nhac_tu_dong_hoc_vien_hoc_vien_id",
                table: "nhac_tu_dong",
                column: "hoc_vien_id",
                principalTable: "hoc_vien",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
