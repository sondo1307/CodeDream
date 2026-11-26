using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class NhacTheoMoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_nhac_tu_dong_duy_nhat",
                table: "nhac_tu_dong");

            migrationBuilder.DropIndex(
                name: "idx_nhac_tu_dong_duy_nhat_gv",
                table: "nhac_tu_dong");

            migrationBuilder.AddColumn<int>(
                name: "moc_phut",
                table: "nhac_tu_dong",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_duy_nhat",
                table: "nhac_tu_dong",
                columns: new[] { "loai", "buoi_hoc_id", "hoc_vien_id", "moc_phut" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_duy_nhat_gv",
                table: "nhac_tu_dong",
                columns: new[] { "loai", "buoi_hoc_id", "nguoi_dung_id", "moc_phut" },
                unique: true,
                filter: "deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_nhac_tu_dong_duy_nhat",
                table: "nhac_tu_dong");

            migrationBuilder.DropIndex(
                name: "idx_nhac_tu_dong_duy_nhat_gv",
                table: "nhac_tu_dong");

            migrationBuilder.DropColumn(
                name: "moc_phut",
                table: "nhac_tu_dong");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_duy_nhat",
                table: "nhac_tu_dong",
                columns: new[] { "loai", "buoi_hoc_id", "hoc_vien_id" },
                unique: true,
                filter: "deleted_at IS NULL");

            migrationBuilder.CreateIndex(
                name: "idx_nhac_tu_dong_duy_nhat_gv",
                table: "nhac_tu_dong",
                columns: new[] { "loai", "buoi_hoc_id", "nguoi_dung_id" },
                unique: true,
                filter: "deleted_at IS NULL");
        }
    }
}
