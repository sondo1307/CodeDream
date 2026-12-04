using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CongViec : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cot_cong_viec",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    thu_tu = table.Column<int>(type: "integer", nullable: false),
                    mau = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    la_cot_xong = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cot_cong_viec", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "the_cong_viec",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tieu_de = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    mo_ta = table.Column<string>(type: "text", nullable: true),
                    cot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    thu_tu = table.Column<int>(type: "integer", nullable: false),
                    nguoi_duoc_giao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    han_chot = table.Column<DateOnly>(type: "date", nullable: true),
                    uu_tien = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "trung_binh"),
                    nhan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    mau_nhan = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    nguoi_tao_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_the_cong_viec", x => x.id);
                    table.ForeignKey(
                        name: "FK_the_cong_viec_cot_cong_viec_cot_id",
                        column: x => x.cot_id,
                        principalTable: "cot_cong_viec",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_the_cong_viec_nguoi_dung_nguoi_duoc_giao_id",
                        column: x => x.nguoi_duoc_giao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_the_cong_viec_nguoi_dung_nguoi_tao_id",
                        column: x => x.nguoi_tao_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_cot_cong_viec_deleted_at",
                table: "cot_cong_viec",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_cot_cong_viec_thu_tu",
                table: "cot_cong_viec",
                column: "thu_tu");

            migrationBuilder.CreateIndex(
                name: "idx_the_cong_viec_cot_id_thu_tu",
                table: "the_cong_viec",
                columns: new[] { "cot_id", "thu_tu" });

            migrationBuilder.CreateIndex(
                name: "idx_the_cong_viec_deleted_at",
                table: "the_cong_viec",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_the_cong_viec_nguoi_duoc_giao_id",
                table: "the_cong_viec",
                column: "nguoi_duoc_giao_id");

            migrationBuilder.CreateIndex(
                name: "idx_the_cong_viec_nguoi_tao_id",
                table: "the_cong_viec",
                column: "nguoi_tao_id");

            // Bảng chung của công ty: 4 cột mặc định.
            migrationBuilder.Sql("""
                INSERT INTO cot_cong_viec (id, ten, thu_tu, mau, la_cot_xong, created_at, updated_at) VALUES
                  ('c0f0a000-0000-4000-8000-000000000001', 'Cần làm',    0, '#64748b', false, now(), now()),
                  ('c0f0a000-0000-4000-8000-000000000002', 'Đang làm',   1, '#2563eb', false, now(), now()),
                  ('c0f0a000-0000-4000-8000-000000000003', 'Chờ duyệt',  2, '#d97706', false, now(), now()),
                  ('c0f0a000-0000-4000-8000-000000000004', 'Hoàn thành', 3, '#059669', true,  now(), now());
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "the_cong_viec");

            migrationBuilder.DropTable(
                name: "cot_cong_viec");
        }
    }
}
