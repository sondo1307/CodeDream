using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class DonXinNghiGv : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "don_xin_nghi_gv",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tu_ngay = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ly_do = table.Column<string>(type: "text", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "cho_duyet"),
                    nguoi_duyet_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ngay_duyet = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ghi_chu_duyet = table.Column<string>(type: "text", nullable: true),
                    giao_vien_thay_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_don_xin_nghi_gv", x => x.id);
                    table.ForeignKey(
                        name: "FK_don_xin_nghi_gv_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_don_xin_nghi_gv_nguoi_dung_giao_vien_thay_id",
                        column: x => x.giao_vien_thay_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_don_xin_nghi_gv_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_don_xin_nghi_gv_nguoi_dung_nguoi_duyet_id",
                        column: x => x.nguoi_duyet_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "don_xin_nghi_gv_buoi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    don_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_don_xin_nghi_gv_buoi", x => x.id);
                    table.ForeignKey(
                        name: "FK_don_xin_nghi_gv_buoi_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_don_xin_nghi_gv_buoi_don_xin_nghi_gv_don_id",
                        column: x => x.don_id,
                        principalTable: "don_xin_nghi_gv",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_deleted_at",
                table: "don_xin_nghi_gv",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_giao_vien_thay_id",
                table: "don_xin_nghi_gv",
                column: "giao_vien_thay_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_lop_hoc_id",
                table: "don_xin_nghi_gv",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_nguoi_dung_id",
                table: "don_xin_nghi_gv",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_nguoi_duyet_id",
                table: "don_xin_nghi_gv",
                column: "nguoi_duyet_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_trang_thai",
                table: "don_xin_nghi_gv",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_buoi_buoi_hoc_id",
                table: "don_xin_nghi_gv_buoi",
                column: "buoi_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_buoi_deleted_at",
                table: "don_xin_nghi_gv_buoi",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_don_xin_nghi_gv_buoi_don_id",
                table: "don_xin_nghi_gv_buoi",
                column: "don_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "don_xin_nghi_gv_buoi");

            migrationBuilder.DropTable(
                name: "don_xin_nghi_gv");
        }
    }
}
