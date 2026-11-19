using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class PhanBoQuanLy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cau_hinh",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ma = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    gia_tri = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cau_hinh", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "idx_cau_hinh_deleted_at",
                table: "cau_hinh",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_cau_hinh_ma",
                table: "cau_hinh",
                column: "ma",
                unique: true,
                filter: "deleted_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cau_hinh");
        }
    }
}
