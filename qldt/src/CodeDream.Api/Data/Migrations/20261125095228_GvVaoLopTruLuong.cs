using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class GvVaoLopTruLuong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "gv_vao_lop",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gio_vao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    phut_muon = table.Column<int>(type: "integer", nullable: false),
                    vai_tro = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "nguoi_day"),
                    nguon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "lop_online"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gv_vao_lop", x => x.id);
                    table.ForeignKey(
                        name: "FK_gv_vao_lop_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gv_vao_lop_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gv_vao_lop_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "loi_tru_luong",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ma = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bat = table.Column<bool>(type: "boolean", nullable: false),
                    muc = table.Column<string>(type: "jsonb", nullable: false),
                    nguoi_sua_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loi_tru_luong", x => x.id);
                    table.ForeignKey(
                        name: "FK_loi_tru_luong_nguoi_dung_nguoi_sua_id",
                        column: x => x.nguoi_sua_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "khoan_tru_luong",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ten_lop = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ngay = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ma_loi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ly_do = table.Column<string>(type: "text", nullable: false),
                    so_phut = table.Column<int>(type: "integer", nullable: true),
                    so_tien = table.Column<decimal>(type: "numeric(12,2)", nullable: false, defaultValue: 0m),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "ap_dung"),
                    nguon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "tu_dong"),
                    gv_vao_lop_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nguoi_tao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nguoi_mien_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ngay_mien = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ly_do_mien = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_khoan_tru_luong", x => x.id);
                    table.ForeignKey(
                        name: "FK_khoan_tru_luong_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_khoan_tru_luong_gv_vao_lop_gv_vao_lop_id",
                        column: x => x.gv_vao_lop_id,
                        principalTable: "gv_vao_lop",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_khoan_tru_luong_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_khoan_tru_luong_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_khoan_tru_luong_nguoi_dung_nguoi_mien_id",
                        column: x => x.nguoi_mien_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_khoan_tru_luong_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_gv_vao_lop_buoi_hoc_id_nguoi_dung_id",
                table: "gv_vao_lop",
                columns: new[] { "buoi_hoc_id", "nguoi_dung_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_gv_vao_lop_deleted_at",
                table: "gv_vao_lop",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_gv_vao_lop_gio_vao",
                table: "gv_vao_lop",
                column: "gio_vao");

            migrationBuilder.CreateIndex(
                name: "idx_gv_vao_lop_lop_hoc_id",
                table: "gv_vao_lop",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_gv_vao_lop_nguoi_dung_id",
                table: "gv_vao_lop",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_deleted_at",
                table: "khoan_tru_luong",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_gv_vao_lop_id",
                table: "khoan_tru_luong",
                column: "gv_vao_lop_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_lop_hoc_id",
                table: "khoan_tru_luong",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_ngay",
                table: "khoan_tru_luong",
                column: "ngay");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_nguoi_dung_id_ngay",
                table: "khoan_tru_luong",
                columns: new[] { "nguoi_dung_id", "ngay" });

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_nguoi_mien_id",
                table: "khoan_tru_luong",
                column: "nguoi_mien_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_nguoi_tao_id",
                table: "khoan_tru_luong",
                column: "nguoi_tao_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoan_tru_luong_trang_thai",
                table: "khoan_tru_luong",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_khoantru_tudong",
                table: "khoan_tru_luong",
                columns: new[] { "buoi_hoc_id", "nguoi_dung_id", "ma_loi" },
                unique: true,
                filter: "deleted_at IS NULL AND nguon = 'tu_dong'");

            migrationBuilder.CreateIndex(
                name: "idx_loi_tru_luong_deleted_at",
                table: "loi_tru_luong",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_loi_tru_luong_ma",
                table: "loi_tru_luong",
                column: "ma",
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_loi_tru_luong_nguoi_sua_id",
                table: "loi_tru_luong",
                column: "nguoi_sua_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "khoan_tru_luong");

            migrationBuilder.DropTable(
                name: "loi_tru_luong");

            migrationBuilder.DropTable(
                name: "gv_vao_lop");
        }
    }
}
