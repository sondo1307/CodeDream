using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class BaoLuuTaiTuc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "hoc_phi_chot",
                table: "ghi_danh",
                type: "numeric(12,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "bao_luu",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ghi_danh_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ngay_bat_dau = table.Column<DateOnly>(type: "date", nullable: false),
                    han_bao_luu = table.Column<DateOnly>(type: "date", nullable: false),
                    ly_do = table.Column<string>(type: "text", nullable: false),
                    tong_so_buoi = table.Column<int>(type: "integer", nullable: false),
                    so_buoi_da_hoc = table.Column<int>(type: "integer", nullable: false),
                    so_buoi_con_lai = table.Column<int>(type: "integer", nullable: false),
                    hoc_phi = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    da_dong_rong = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    so_tien_goi_y = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    so_tien_bao_luu = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "dang_bao_luu"),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    nguoi_tao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nguoi_xu_ly_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ket_thuc_luc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    lop_moi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ghi_danh_moi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    da_nhac_het_han_luc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bao_luu", x => x.id);
                    table.ForeignKey(
                        name: "FK_bao_luu_ghi_danh_ghi_danh_id",
                        column: x => x.ghi_danh_id,
                        principalTable: "ghi_danh",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bao_luu_ghi_danh_ghi_danh_moi_id",
                        column: x => x.ghi_danh_moi_id,
                        principalTable: "ghi_danh",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_bao_luu_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bao_luu_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bao_luu_lop_hoc_lop_moi_id",
                        column: x => x.lop_moi_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_bao_luu_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_bao_luu_nguoi_dung_nguoi_xu_ly_id",
                        column: x => x.nguoi_xu_ly_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "cham_soc_tai_tuc",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ghi_danh_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "chua_lien_he"),
                    ngay_hen = table.Column<DateOnly>(type: "date", nullable: true),
                    ly_do = table.Column<string>(type: "text", nullable: true),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    ghi_danh_moi_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nguoi_cap_nhat_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lien_he_luc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cham_soc_tai_tuc", x => x.id);
                    table.ForeignKey(
                        name: "FK_cham_soc_tai_tuc_ghi_danh_ghi_danh_id",
                        column: x => x.ghi_danh_id,
                        principalTable: "ghi_danh",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cham_soc_tai_tuc_ghi_danh_ghi_danh_moi_id",
                        column: x => x.ghi_danh_moi_id,
                        principalTable: "ghi_danh",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_cham_soc_tai_tuc_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cham_soc_tai_tuc_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cham_soc_tai_tuc_nguoi_dung_nguoi_cap_nhat_id",
                        column: x => x.nguoi_cap_nhat_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_deleted_at",
                table: "bao_luu",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_ghi_danh_id",
                table: "bao_luu",
                column: "ghi_danh_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_ghi_danh_moi_id",
                table: "bao_luu",
                column: "ghi_danh_moi_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_hoc_vien_id",
                table: "bao_luu",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_lop_hoc_id",
                table: "bao_luu",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_lop_moi_id",
                table: "bao_luu",
                column: "lop_moi_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_nguoi_tao_id",
                table: "bao_luu",
                column: "nguoi_tao_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_nguoi_xu_ly_id",
                table: "bao_luu",
                column: "nguoi_xu_ly_id");

            migrationBuilder.CreateIndex(
                name: "idx_bao_luu_trang_thai_han_bao_luu",
                table: "bao_luu",
                columns: new[] { "trang_thai", "han_bao_luu" });

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_deleted_at",
                table: "cham_soc_tai_tuc",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_ghi_danh_id",
                table: "cham_soc_tai_tuc",
                column: "ghi_danh_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_ghi_danh_moi_id",
                table: "cham_soc_tai_tuc",
                column: "ghi_danh_moi_id");

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_hoc_vien_id",
                table: "cham_soc_tai_tuc",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_lop_hoc_id",
                table: "cham_soc_tai_tuc",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_nguoi_cap_nhat_id",
                table: "cham_soc_tai_tuc",
                column: "nguoi_cap_nhat_id");

            migrationBuilder.CreateIndex(
                name: "idx_cham_soc_tai_tuc_trang_thai",
                table: "cham_soc_tai_tuc",
                column: "trang_thai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bao_luu");

            migrationBuilder.DropTable(
                name: "cham_soc_tai_tuc");

            migrationBuilder.DropColumn(
                name: "hoc_phi_chot",
                table: "ghi_danh");
        }
    }
}
