using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class HoSoNganHangVaKhungChuongTrinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "chu_tai_khoan",
                table: "nguoi_dung",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "dia_chi",
                table: "nguoi_dung",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gioi_tinh",
                table: "nguoi_dung",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ngan_hang",
                table: "nguoi_dung",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "so_tai_khoan",
                table: "nguoi_dung",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "khung_chuong_trinh",
                table: "khoa_hoc",
                type: "jsonb",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "anh_qr_ngan_hang",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    du_lieu = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anh_qr_ngan_hang", x => x.id);
                    table.ForeignKey(
                        name: "FK_anh_qr_ngan_hang_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_anh_qr_ngan_hang_deleted_at",
                table: "anh_qr_ngan_hang",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_anh_qr_ngan_hang_nguoi_dung_id",
                table: "anh_qr_ngan_hang",
                column: "nguoi_dung_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "anh_qr_ngan_hang");

            migrationBuilder.DropColumn(
                name: "chu_tai_khoan",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "dia_chi",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "gioi_tinh",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "ngan_hang",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "so_tai_khoan",
                table: "nguoi_dung");

            migrationBuilder.DropColumn(
                name: "khung_chuong_trinh",
                table: "khoa_hoc");
        }
    }
}
