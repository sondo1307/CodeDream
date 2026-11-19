using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class TuVanTuyenSinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "dia_chi",
                table: "lead",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "diem_test",
                table: "lead",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ket_qua_test",
                table: "lead",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "khoa_goi_y_id",
                table: "lead",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ma_phien_test",
                table: "lead",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ten_phu_huynh",
                table: "lead",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trinh_do",
                table: "lead",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tuoi",
                table: "lead",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "diem_test_toi_thieu",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "khoa_tien_quyet_id",
                table: "khoa_hoc",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "phut_moi_buoi",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "so_buoi_moi_tuan",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tuoi_max",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tuoi_min",
                table: "khoa_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "idx_lead_khoa_goi_y_id",
                table: "lead",
                column: "khoa_goi_y_id");

            migrationBuilder.CreateIndex(
                name: "idx_lead_ma_phien_test",
                table: "lead",
                column: "ma_phien_test",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_khoa_hoc_khoa_tien_quyet_id",
                table: "khoa_hoc",
                column: "khoa_tien_quyet_id");

            migrationBuilder.AddForeignKey(
                name: "FK_khoa_hoc_khoa_hoc_khoa_tien_quyet_id",
                table: "khoa_hoc",
                column: "khoa_tien_quyet_id",
                principalTable: "khoa_hoc",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_lead_khoa_hoc_khoa_goi_y_id",
                table: "lead",
                column: "khoa_goi_y_id",
                principalTable: "khoa_hoc",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_khoa_hoc_khoa_hoc_khoa_tien_quyet_id",
                table: "khoa_hoc");

            migrationBuilder.DropForeignKey(
                name: "FK_lead_khoa_hoc_khoa_goi_y_id",
                table: "lead");

            migrationBuilder.DropIndex(
                name: "idx_lead_khoa_goi_y_id",
                table: "lead");

            migrationBuilder.DropIndex(
                name: "idx_lead_ma_phien_test",
                table: "lead");

            migrationBuilder.DropIndex(
                name: "idx_khoa_hoc_khoa_tien_quyet_id",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "dia_chi",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "diem_test",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "ket_qua_test",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "khoa_goi_y_id",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "ma_phien_test",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "ten_phu_huynh",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "trinh_do",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "tuoi",
                table: "lead");

            migrationBuilder.DropColumn(
                name: "diem_test_toi_thieu",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "khoa_tien_quyet_id",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "phut_moi_buoi",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "so_buoi_moi_tuan",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "tuoi_max",
                table: "khoa_hoc");

            migrationBuilder.DropColumn(
                name: "tuoi_min",
                table: "khoa_hoc");
        }
    }
}
