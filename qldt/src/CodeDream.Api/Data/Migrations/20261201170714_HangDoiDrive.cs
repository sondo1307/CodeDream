using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class HangDoiDrive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "hang_doi_kho_ngoai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    kho = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    yeu_cau = table.Column<string>(type: "text", nullable: true),
                    loai_danh_gia = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nguon_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ten_file = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    tep_tam = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    kich_thuoc = table.Column<long>(type: "bigint", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "cho"),
                    so_lan_thu = table.Column<int>(type: "integer", nullable: false),
                    lan_thu_tiep = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    loi_cuoi = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hang_doi_kho_ngoai", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_hang_doi_kho_ngoai_deleted_at",
                table: "hang_doi_kho_ngoai",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_hang_doi_kho_ngoai_kho_loai_danh_gia_nguon_id",
                table: "hang_doi_kho_ngoai",
                columns: new[] { "kho", "loai_danh_gia", "nguon_id" });

            migrationBuilder.CreateIndex(
                name: "idx_hang_doi_kho_ngoai_kho_trang_thai_lan_thu_tiep",
                table: "hang_doi_kho_ngoai",
                columns: new[] { "kho", "trang_thai", "lan_thu_tiep" });

            migrationBuilder.CreateIndex(
                name: "idx_hang_doi_kho_ngoai_lop_hoc_id",
                table: "hang_doi_kho_ngoai",
                column: "lop_hoc_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "hang_doi_kho_ngoai");
        }
    }
}
