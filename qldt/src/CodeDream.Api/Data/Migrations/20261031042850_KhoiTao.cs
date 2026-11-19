using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDream.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "khoa_hoc",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    mon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    cap_do = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    so_buoi = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    hoc_phi = table.Column<decimal>(type: "numeric(12,2)", nullable: false, defaultValue: 0m),
                    mo_ta = table.Column<string>(type: "text", nullable: true),
                    kich_hoat = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_khoa_hoc", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "nguoi_dung",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ho_ten = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    so_dien_thoai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    mat_khau = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "active"),
                    luong_moi_buoi = table.Column<decimal>(type: "numeric(12,2)", nullable: true, defaultValue: 0m),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nguoi_dung", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "thiet_bi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fcm_token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    nen_tang = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_thiet_bi", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "vai_tro",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ma = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ten = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    mo_ta = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    quyen = table.Column<string>(type: "jsonb", nullable: true),
                    he_thong = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vai_tro", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hoc_vien",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ho_ten = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ngay_sinh = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    gioi_tinh = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    truong = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    so_dien_thoai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    tai_khoan_oj = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "tiem_nang"),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hoc_vien", x => x.id);
                    table.ForeignKey(
                        name: "FK_hoc_vien_nguoi_dung_user_id",
                        column: x => x.user_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lead",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    so_dien_thoai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    nguon = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "moi"),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    quan_tam = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    sale_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lich_goi_ke = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ngay_chot = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    nguoi_gioi_thieu_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lead", x => x.id);
                    table.ForeignKey(
                        name: "FK_lead_nguoi_dung_sale_id",
                        column: x => x.sale_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lop_hoc",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    khoa_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ten = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    giao_vien_id = table.Column<Guid>(type: "uuid", nullable: true),
                    quan_ly_id = table.Column<Guid>(type: "uuid", nullable: true),
                    hinh_thuc = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "offline"),
                    phong = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    link_hoc = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    si_so_toi_da = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    ngay_bat_dau = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ngay_ket_thuc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "sap_mo"),
                    lich = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lop_hoc", x => x.id);
                    table.ForeignKey(
                        name: "FK_lop_hoc_khoa_hoc_khoa_hoc_id",
                        column: x => x.khoa_hoc_id,
                        principalTable: "khoa_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lop_hoc_nguoi_dung_giao_vien_id",
                        column: x => x.giao_vien_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_lop_hoc_nguoi_dung_quan_ly_id",
                        column: x => x.quan_ly_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "phu_huynh",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ho_ten = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    so_dien_thoai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    quan_he = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_phu_huynh", x => x.id);
                    table.ForeignKey(
                        name: "FK_phu_huynh_nguoi_dung_user_id",
                        column: x => x.user_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "thong_bao",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_nhan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tieu_de = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    noi_dung = table.Column<string>(type: "text", nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "chua_doc"),
                    du_lieu = table.Column<string>(type: "jsonb", nullable: true),
                    ngay_doc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_thong_bao", x => x.id);
                    table.ForeignKey(
                        name: "FK_thong_bao_nguoi_dung_nguoi_nhan_id",
                        column: x => x.nguoi_nhan_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "xac_nhan_luong",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    thang = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "da_xac_nhan"),
                    luong_tinh = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    so_luong = table.Column<int>(type: "integer", nullable: true),
                    noi_dung = table.Column<string>(type: "text", nullable: true),
                    da_xem = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_xac_nhan_luong", x => x.id);
                    table.ForeignKey(
                        name: "FK_xac_nhan_luong_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "nguoidung_vaitro",
                columns: table => new
                {
                    nguoi_dung_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vai_tro_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nguoidung_vaitro", x => new { x.nguoi_dung_id, x.vai_tro_id });
                    table.ForeignKey(
                        name: "FK_nguoidung_vaitro_nguoi_dung_nguoi_dung_id",
                        column: x => x.nguoi_dung_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_nguoidung_vaitro_vai_tro_vai_tro_id",
                        column: x => x.vai_tro_id,
                        principalTable: "vai_tro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bai_tap_danh_gia",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: true),
                    loai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tieu_de = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    noi_dung = table.Column<string>(type: "text", nullable: true),
                    diem = table.Column<decimal>(type: "numeric(5,2)", nullable: true),
                    link = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    han_nop = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    da_nop = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false),
                    ngay_nop = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    giao_vien_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bai_tap_danh_gia", x => x.id);
                    table.ForeignKey(
                        name: "FK_bai_tap_danh_gia_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bai_tap_danh_gia_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "buoi_hoc",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ngay_gio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    thoi_luong = table.Column<int>(type: "integer", nullable: true, defaultValue: 90),
                    noi_dung = table.Column<string>(type: "text", nullable: true),
                    phong = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "theo_ke_hoach"),
                    buoi_bu_cho_id = table.Column<Guid>(type: "uuid", nullable: true),
                    giao_vien_thay_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_buoi_hoc", x => x.id);
                    table.ForeignKey(
                        name: "FK_buoi_hoc_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_buoi_hoc_nguoi_dung_giao_vien_thay_id",
                        column: x => x.giao_vien_thay_id,
                        principalTable: "nguoi_dung",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ghi_danh",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ngay_ghi_danh = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "dang_hoc"),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ghi_danh", x => x.id);
                    table.ForeignKey(
                        name: "FK_ghi_danh_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ghi_danh_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "lop_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hocvien_phuhuynh",
                columns: table => new
                {
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    phu_huynh_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hocvien_phuhuynh", x => new { x.hoc_vien_id, x.phu_huynh_id });
                    table.ForeignKey(
                        name: "FK_hocvien_phuhuynh_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_hocvien_phuhuynh_phu_huynh_phu_huynh_id",
                        column: x => x.phu_huynh_id,
                        principalTable: "phu_huynh",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "diem_danh",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "co_mat"),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    gio_vao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diem_danh", x => x.id);
                    table.ForeignKey(
                        name: "FK_diem_danh_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_diem_danh_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "don_bao_nghi",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buoi_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ly_do = table.Column<string>(type: "text", nullable: true),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "cho_duyet"),
                    nguoi_gui_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nguoi_duyet_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ngay_duyet = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_don_bao_nghi", x => x.id);
                    table.ForeignKey(
                        name: "FK_don_bao_nghi_buoi_hoc_buoi_hoc_id",
                        column: x => x.buoi_hoc_id,
                        principalTable: "buoi_hoc",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_don_bao_nghi_hoc_vien_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "hoc_vien",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "thanh_toan",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ghi_danh_id = table.Column<Guid>(type: "uuid", nullable: false),
                    so_tien = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    ngay = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    phuong_thuc = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    trang_thai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "da_thanh_toan"),
                    ma_giao_dich = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ghi_chu = table.Column<string>(type: "text", nullable: true),
                    nguoi_thu_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_thanh_toan", x => x.id);
                    table.ForeignKey(
                        name: "FK_thanh_toan_ghi_danh_ghi_danh_id",
                        column: x => x.ghi_danh_id,
                        principalTable: "ghi_danh",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_bai_tap_danh_gia_buoi_hoc_id",
                table: "bai_tap_danh_gia",
                column: "buoi_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_bai_tap_danh_gia_deleted_at",
                table: "bai_tap_danh_gia",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_bai_tap_danh_gia_hoc_vien_id",
                table: "bai_tap_danh_gia",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_bai_tap_danh_gia_loai",
                table: "bai_tap_danh_gia",
                column: "loai");

            migrationBuilder.CreateIndex(
                name: "idx_bai_tap_danh_gia_lop_hoc_id",
                table: "bai_tap_danh_gia",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_deleted_at",
                table: "buoi_hoc",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_giao_vien_thay_id",
                table: "buoi_hoc",
                column: "giao_vien_thay_id");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_lop_hoc_id",
                table: "buoi_hoc",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_ngay_gio",
                table: "buoi_hoc",
                column: "ngay_gio");

            migrationBuilder.CreateIndex(
                name: "idx_buoi_hoc_trang_thai",
                table: "buoi_hoc",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_diem_danh_deleted_at",
                table: "diem_danh",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_diem_danh_hoc_vien_id",
                table: "diem_danh",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_diem_danh_trang_thai",
                table: "diem_danh",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_diemdanh_buoi_hv",
                table: "diem_danh",
                columns: new[] { "buoi_hoc_id", "hoc_vien_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_don_bao_nghi_buoi_hoc_id",
                table: "don_bao_nghi",
                column: "buoi_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_bao_nghi_deleted_at",
                table: "don_bao_nghi",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_don_bao_nghi_hoc_vien_id",
                table: "don_bao_nghi",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_don_bao_nghi_trang_thai",
                table: "don_bao_nghi",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_ghi_danh_deleted_at",
                table: "ghi_danh",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_ghi_danh_lop_hoc_id",
                table: "ghi_danh",
                column: "lop_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_ghi_danh_trang_thai",
                table: "ghi_danh",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_ghidanh_hv_lop",
                table: "ghi_danh",
                columns: new[] { "hoc_vien_id", "lop_hoc_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_deleted_at",
                table: "hoc_vien",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_email",
                table: "hoc_vien",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_ho_ten",
                table: "hoc_vien",
                column: "ho_ten");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_so_dien_thoai",
                table: "hoc_vien",
                column: "so_dien_thoai");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_trang_thai",
                table: "hoc_vien",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_hoc_vien_user_id",
                table: "hoc_vien",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_hocvien_phuhuynh_phu_huynh_id",
                table: "hocvien_phuhuynh",
                column: "phu_huynh_id");

            migrationBuilder.CreateIndex(
                name: "idx_khoa_hoc_deleted_at",
                table: "khoa_hoc",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_khoa_hoc_ten",
                table: "khoa_hoc",
                column: "ten");

            migrationBuilder.CreateIndex(
                name: "idx_lead_deleted_at",
                table: "lead",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_lead_nguon",
                table: "lead",
                column: "nguon");

            migrationBuilder.CreateIndex(
                name: "idx_lead_sale_id",
                table: "lead",
                column: "sale_id");

            migrationBuilder.CreateIndex(
                name: "idx_lead_so_dien_thoai",
                table: "lead",
                column: "so_dien_thoai");

            migrationBuilder.CreateIndex(
                name: "idx_lead_ten",
                table: "lead",
                column: "ten");

            migrationBuilder.CreateIndex(
                name: "idx_lead_trang_thai",
                table: "lead",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_deleted_at",
                table: "lop_hoc",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_giao_vien_id",
                table: "lop_hoc",
                column: "giao_vien_id");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_khoa_hoc_id",
                table: "lop_hoc",
                column: "khoa_hoc_id");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_quan_ly_id",
                table: "lop_hoc",
                column: "quan_ly_id");

            migrationBuilder.CreateIndex(
                name: "idx_lop_hoc_trang_thai",
                table: "lop_hoc",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_deleted_at",
                table: "nguoi_dung",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_email",
                table: "nguoi_dung",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_so_dien_thoai",
                table: "nguoi_dung",
                column: "so_dien_thoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_nguoi_dung_trang_thai",
                table: "nguoi_dung",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_nguoidung_vaitro_vai_tro_id",
                table: "nguoidung_vaitro",
                column: "vai_tro_id");

            migrationBuilder.CreateIndex(
                name: "idx_phu_huynh_deleted_at",
                table: "phu_huynh",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_phu_huynh_so_dien_thoai",
                table: "phu_huynh",
                column: "so_dien_thoai");

            migrationBuilder.CreateIndex(
                name: "idx_phu_huynh_user_id",
                table: "phu_huynh",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_thanh_toan_deleted_at",
                table: "thanh_toan",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_thanh_toan_ghi_danh_id",
                table: "thanh_toan",
                column: "ghi_danh_id");

            migrationBuilder.CreateIndex(
                name: "idx_thanh_toan_ngay",
                table: "thanh_toan",
                column: "ngay");

            migrationBuilder.CreateIndex(
                name: "idx_thanh_toan_trang_thai",
                table: "thanh_toan",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_thiet_bi_deleted_at",
                table: "thiet_bi",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_thiet_bi_fcm_token",
                table: "thiet_bi",
                column: "fcm_token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_thiet_bi_nguoi_dung_id",
                table: "thiet_bi",
                column: "nguoi_dung_id");

            migrationBuilder.CreateIndex(
                name: "idx_thong_bao_deleted_at",
                table: "thong_bao",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_thong_bao_loai",
                table: "thong_bao",
                column: "loai");

            migrationBuilder.CreateIndex(
                name: "idx_thong_bao_nguoi_nhan_id",
                table: "thong_bao",
                column: "nguoi_nhan_id");

            migrationBuilder.CreateIndex(
                name: "idx_thong_bao_trang_thai",
                table: "thong_bao",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_vai_tro_deleted_at",
                table: "vai_tro",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_vai_tro_ma",
                table: "vai_tro",
                column: "ma",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_xac_nhan_luong_da_xem",
                table: "xac_nhan_luong",
                column: "da_xem");

            migrationBuilder.CreateIndex(
                name: "idx_xac_nhan_luong_deleted_at",
                table: "xac_nhan_luong",
                column: "deleted_at");

            migrationBuilder.CreateIndex(
                name: "idx_xac_nhan_luong_trang_thai",
                table: "xac_nhan_luong",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "idx_xacnhan_nd_thang",
                table: "xac_nhan_luong",
                columns: new[] { "nguoi_dung_id", "thang" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bai_tap_danh_gia");

            migrationBuilder.DropTable(
                name: "diem_danh");

            migrationBuilder.DropTable(
                name: "don_bao_nghi");

            migrationBuilder.DropTable(
                name: "hocvien_phuhuynh");

            migrationBuilder.DropTable(
                name: "lead");

            migrationBuilder.DropTable(
                name: "nguoidung_vaitro");

            migrationBuilder.DropTable(
                name: "thanh_toan");

            migrationBuilder.DropTable(
                name: "thiet_bi");

            migrationBuilder.DropTable(
                name: "thong_bao");

            migrationBuilder.DropTable(
                name: "xac_nhan_luong");

            migrationBuilder.DropTable(
                name: "buoi_hoc");

            migrationBuilder.DropTable(
                name: "phu_huynh");

            migrationBuilder.DropTable(
                name: "vai_tro");

            migrationBuilder.DropTable(
                name: "ghi_danh");

            migrationBuilder.DropTable(
                name: "hoc_vien");

            migrationBuilder.DropTable(
                name: "lop_hoc");

            migrationBuilder.DropTable(
                name: "khoa_hoc");

            migrationBuilder.DropTable(
                name: "nguoi_dung");
        }
    }
}
