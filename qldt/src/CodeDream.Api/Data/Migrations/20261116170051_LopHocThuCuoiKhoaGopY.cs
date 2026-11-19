using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class LopHocThuCuoiKhoaGopY : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "la_hoc_thu",
                table: "lop_hoc",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "so_buoi_hoc_thu",
                table: "lop_hoc",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "danh_gia_cuoi_khoa",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ket_qua = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    diem = table.Column<decimal>(type: "numeric(4,2)", nullable: true),
                    nhan_xet = table.Column<string>(type: "text", nullable: true),
                    de_xuat = table.Column<string>(type: "text", nullable: true),
                    nguoi_ghi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_danh_gia_cuoi_khoa", x => x.id);
                    table.ForeignKey(
                        name: "FK_danh_gia_cuoi_khoa_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_danh_gia_cuoi_khoa_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gop_y",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_gui_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten_nguoi_gui = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tieu_de = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    noi_dung = table.Column<string>(type: "text", nullable: false),
                    trang_lien_quan = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    phan_hoi = table.Column<string>(type: "text", nullable: true),
                    nguoi_xu_ly_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ten_nguoi_xu_ly = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    xu_ly_luc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gop_y", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_cuoi_khoa_deleted_at",
                table: "danh_gia_cuoi_khoa",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_cuoi_khoa_hoc_vien_id",
                table: "danh_gia_cuoi_khoa",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_danh_gia_cuoi_khoa_lop_hoc_id_hoc_vien_id",
                table: "danh_gia_cuoi_khoa",
                columns: new[] { "lop_hoc_id", "hoc_vien_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_gop_y_deleted_at",
                table: "gop_y",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_gop_y_nguoi_gui_id",
                table: "gop_y",
                column: "nguoi_gui_id");

            migrationBuilder.CreateIndex(
                name: "idx_gop_y_trang_thai",
                table: "gop_y",
                column: "trang_thai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "danh_gia_cuoi_khoa");

            migrationBuilder.DropTable(
                name: "gop_y");

            migrationBuilder.DropColumn(
                name: "la_hoc_thu",
                table: "lop_hoc");

            migrationBuilder.DropColumn(
                name: "so_buoi_hoc_thu",
                table: "lop_hoc");
        }
    }
}
