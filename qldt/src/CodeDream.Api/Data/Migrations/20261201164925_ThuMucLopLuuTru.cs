using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThuMucLopLuuTru : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tep_danh_gia_kho",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    kho = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    loai_danh_gia = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nguon_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ma_tep = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tep_danh_gia_kho", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "thu_muc_lop_kho",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    kho = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ma_thu_muc = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ten_nguon = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_thu_muc_lop_kho", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_tep_danh_gia_kho_deleted_at",
                table: "tep_danh_gia_kho",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_tep_danh_gia_kho_kho_loai_danh_gia_nguon_id",
                table: "tep_danh_gia_kho",
                columns: new[] { "kho", "loai_danh_gia", "nguon_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_tep_danh_gia_kho_lop_hoc_id",
                table: "tep_danh_gia_kho",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_thu_muc_lop_kho_deleted_at",
                table: "thu_muc_lop_kho",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_thu_muc_lop_kho_kho_lop_hoc_id_loai",
                table: "thu_muc_lop_kho",
                columns: new[] { "kho", "lop_hoc_id", "loai" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_thu_muc_lop_kho_kho_ma_thu_muc",
                table: "thu_muc_lop_kho",
                columns: new[] { "kho", "ma_thu_muc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tep_danh_gia_kho");

            migrationBuilder.DropTable(
                name: "thu_muc_lop_kho");
        }
    }
}
