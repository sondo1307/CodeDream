using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class LuuTruFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tep_luu_tru",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ten_khong_dau = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    la_thu_muc = table.Column<bool>(type: "boolean", nullable: false),
                    thu_muc_cha_id = table.Column<Guid>(type: "uuid", nullable: true),
                    kich_thuoc = table.Column<long>(type: "bigint", nullable: false),
                    loai_noi_dung = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    khoa_luu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    nguoi_tao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vao_thung_rac_luc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xoa_theo_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tep_luu_tru", x => x.id);
                    table.ForeignKey(
                        name: "FK_tep_luu_tru_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_tep_luu_tru_tep_luu_tru_thu_muc_cha_id",
                        column: x => x.thu_muc_cha_id,
                        principalTable: "tep_luu_tru",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_tep_luu_tru_deleted_at",
                table: "tep_luu_tru",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_tep_luu_tru_nguoi_tao_id",
                table: "tep_luu_tru",
                column: "nguoi_tao_id");

            migrationBuilder.CreateIndex(
                name: "idx_tep_luu_tru_thu_muc_cha_id",
                table: "tep_luu_tru",
                column: "thu_muc_cha_id");

            migrationBuilder.CreateIndex(
                name: "idx_tep_luu_tru_xoa_theo_id",
                table: "tep_luu_tru",
                column: "xoa_theo_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tep_luu_tru");
        }
    }
}
