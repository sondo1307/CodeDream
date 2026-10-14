package routes

import (
	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/handlers"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/gofiber/fiber/v2"
	"gorm.io/gorm"
)

// Setup đăng ký toàn bộ route của API theo 7 module (SRS mục 4-5) và ma trận
// phân quyền (mục 7). Quy ước action: view / create / update / delete / manage.
func Setup(app *fiber.App, db *gorm.DB, cfg *config.Config) {
	app.Get("/health", func(c *fiber.Ctx) error {
		return c.JSON(fiber.Map{"status": "ok", "service": "codedream-qldt-api"})
	})

	api := app.Group("/api/v1")

	// --- Services ---
	authSvc := services.NewAuthService(db, cfg)
	thongBaoSvc := services.NewThongBaoService(db)
	hocVienSvc := services.NewHocVienService(db)
	phuHuynhSvc := services.NewPhuHuynhService(db)
	khoaHocSvc := services.NewKhoaHocService(db)
	lopHocSvc := services.NewLopHocService(db)
	buoiHocSvc := services.NewBuoiHocService(db)
	ghiDanhSvc := services.NewGhiDanhService(db)
	diemDanhSvc := services.NewDiemDanhService(db, thongBaoSvc)
	danhGiaSvc := services.NewDanhGiaService(db, thongBaoSvc)
	taiChinhSvc := services.NewTaiChinhService(db, thongBaoSvc)
	crmSvc := services.NewCRMService(db)
	dashboardSvc := services.NewDashboardService(db)
	luongSvc := services.NewLuongService(db)
	congPHSvc := services.NewCongPHService(db, diemDanhSvc, taiChinhSvc)

	// --- Handlers ---
	authH := handlers.NewAuthHandler(authSvc)
	hocVienH := handlers.NewHocVienHandler(hocVienSvc)
	phuHuynhH := handlers.NewPhuHuynhHandler(phuHuynhSvc)
	khoaHocH := handlers.NewKhoaHocHandler(khoaHocSvc)
	lopHocH := handlers.NewLopHocHandler(lopHocSvc, buoiHocSvc, ghiDanhSvc)
	buoiHocH := handlers.NewBuoiHocHandler(buoiHocSvc)
	ghiDanhH := handlers.NewGhiDanhHandler(ghiDanhSvc)
	diemDanhH := handlers.NewDiemDanhHandler(diemDanhSvc)
	danhGiaH := handlers.NewDanhGiaHandler(danhGiaSvc)
	taiChinhH := handlers.NewTaiChinhHandler(taiChinhSvc)
	crmH := handlers.NewCRMHandler(crmSvc)
	dashboardH := handlers.NewDashboardHandler(dashboardSvc)
	luongH := handlers.NewLuongHandler(luongSvc)
	thongBaoH := handlers.NewThongBaoHandler(thongBaoSvc)
	congPHH := handlers.NewCongPHHandler(congPHSvc)

	auth := middleware.BatBuocDangNhap(cfg, db)
	can := middleware.CoQuyen

	// === Xác thực ===
	ag := api.Group("/auth")
	ag.Post("/login", authH.DangNhap)
	ag.Get("/me", auth, authH.ThongTinCuaToi)
	ag.Post("/doi-mat-khau", auth, authH.DoiMatKhau)
	ag.Post("/nhan-vien", auth, can(models.ModuleCauHinh, models.ActionManage), authH.TaoNhanVien)
	// Liệt kê nhân viên (chọn GV cho lớp, chọn sale cho lead) — cần quyền xem lớp hoặc CRM.
	ag.Get("/nhan-vien", auth, authH.DanhSachNhanVien)
	// Thư mục giáo viên (chỉ nhân viên).
	api.Get("/giao-vien", auth, middleware.LaNhanVien(), authH.DanhSachGiaoVien)
	// CRUD giáo viên — tạm thời chỉ Admin.
	gvCRUD := api.Group("/giao-vien", auth, middleware.CoVaiTro(models.RoleAdmin))
	gvCRUD.Post("/", authH.TaoGiaoVien)
	gvCRUD.Put("/:id", authH.CapNhatGiaoVien)
	gvCRUD.Delete("/:id", authH.XoaGiaoVien)

	// === 4.1 Học viên & phụ huynh (module hoc_vien) ===
	hv := api.Group("/hoc-vien", auth)
	hv.Get("/", can(models.ModuleHocVien, models.ActionView), hocVienH.DanhSach)
	hv.Post("/", can(models.ModuleHocVien, models.ActionCreate), hocVienH.Tao)
	hv.Get("/:id", can(models.ModuleHocVien, models.ActionView), hocVienH.ChiTiet)
	hv.Put("/:id", can(models.ModuleHocVien, models.ActionUpdate), hocVienH.CapNhat)
	hv.Delete("/:id", can(models.ModuleHocVien, models.ActionDelete), hocVienH.Xoa)
	hv.Get("/:id/chuyen-can", can(models.ModuleDiemDanh, models.ActionView), diemDanhH.ChuyenCanHocVien)

	ph := api.Group("/phu-huynh", auth)
	ph.Get("/", can(models.ModuleHocVien, models.ActionView), phuHuynhH.DanhSach)
	ph.Post("/", can(models.ModuleHocVien, models.ActionCreate), phuHuynhH.Tao)
	ph.Get("/:id", can(models.ModuleHocVien, models.ActionView), phuHuynhH.ChiTiet)
	ph.Put("/:id", can(models.ModuleHocVien, models.ActionUpdate), phuHuynhH.CapNhat)
	ph.Delete("/:id", can(models.ModuleHocVien, models.ActionDelete), phuHuynhH.Xoa)
	ph.Post("/:id/lien-ket-con", can(models.ModuleHocVien, models.ActionUpdate), phuHuynhH.LienKetCon)
	ph.Post("/:id/huy-lien-ket-con", can(models.ModuleHocVien, models.ActionUpdate), phuHuynhH.HuyLienKetCon)

	// === 4.2 Lớp học & lịch (module lop_lich) ===
	kh := api.Group("/khoa-hoc", auth)
	kh.Get("/", can(models.ModuleLopLich, models.ActionView), khoaHocH.DanhSach)
	kh.Post("/", can(models.ModuleLopLich, models.ActionCreate), khoaHocH.Tao)
	kh.Get("/:id", can(models.ModuleLopLich, models.ActionView), khoaHocH.ChiTiet)
	kh.Put("/:id", can(models.ModuleLopLich, models.ActionUpdate), khoaHocH.CapNhat)
	kh.Delete("/:id", can(models.ModuleLopLich, models.ActionDelete), khoaHocH.Xoa)

	lh := api.Group("/lop-hoc", auth)
	lh.Get("/", can(models.ModuleLopLich, models.ActionView), lopHocH.DanhSach)
	lh.Post("/", can(models.ModuleLopLich, models.ActionCreate), lopHocH.Tao)
	lh.Get("/:id", can(models.ModuleLopLich, models.ActionView), lopHocH.ChiTiet)
	lh.Put("/:id", can(models.ModuleLopLich, models.ActionUpdate), lopHocH.CapNhat)
	lh.Delete("/:id", can(models.ModuleLopLich, models.ActionDelete), lopHocH.Xoa)
	lh.Post("/:id/sinh-lich", can(models.ModuleLopLich, models.ActionUpdate), lopHocH.SinhLich)
	lh.Get("/:id/buoi-hoc", can(models.ModuleLopLich, models.ActionView), lopHocH.DanhSachBuoi)
	lh.Get("/:id/ghi-danh", can(models.ModuleLopLich, models.ActionView), lopHocH.DanhSachGhiDanh)
	lh.Get("/:id/chuyen-can", can(models.ModuleDiemDanh, models.ActionView), diemDanhH.ChuyenCanLop)

	bh := api.Group("/buoi-hoc", auth)
	bh.Get("/", can(models.ModuleLopLich, models.ActionView), buoiHocH.DanhSach)
	bh.Get("/:id", can(models.ModuleLopLich, models.ActionView), buoiHocH.ChiTiet)
	bh.Put("/:id", can(models.ModuleLopLich, models.ActionUpdate), buoiHocH.CapNhat)
	// Điểm danh gắn với buổi học (module diem_danh).
	bh.Post("/:id/diem-danh", can(models.ModuleDiemDanh, models.ActionUpdate), diemDanhH.DiemDanhBuoi)
	bh.Get("/:id/diem-danh", can(models.ModuleDiemDanh, models.ActionView), diemDanhH.DanhSachTheoBuoi)

	gd := api.Group("/ghi-danh", auth)
	gd.Post("/", can(models.ModuleLopLich, models.ActionCreate), ghiDanhH.Tao)
	gd.Post("/:id/chuyen-lop", can(models.ModuleLopLich, models.ActionUpdate), ghiDanhH.ChuyenLop)
	gd.Put("/:id/trang-thai", can(models.ModuleLopLich, models.ActionUpdate), ghiDanhH.CapNhatTrangThai)
	// Học phí theo ghi danh (module hoc_phi).
	gd.Get("/:id/thanh-toan", can(models.ModuleHocPhi, models.ActionView), taiChinhH.LichSuThanhToan)
	gd.Get("/:id/cong-no", can(models.ModuleHocPhi, models.ActionView), taiChinhH.CongNoGhiDanh)

	// === 4.4 Lộ trình, bài tập & đánh giá (module lo_trinh) ===
	dgr := api.Group("/danh-gia", auth)
	dgr.Get("/", can(models.ModuleLoTrinh, models.ActionView), danhGiaH.DanhSach)
	dgr.Post("/", can(models.ModuleLoTrinh, models.ActionCreate), danhGiaH.Tao)
	dgr.Put("/:id", can(models.ModuleLoTrinh, models.ActionUpdate), danhGiaH.CapNhat)
	dgr.Delete("/:id", can(models.ModuleLoTrinh, models.ActionUpdate), danhGiaH.Xoa)
	dgr.Post("/bao-cao-tien-do", can(models.ModuleLoTrinh, models.ActionUpdate), danhGiaH.GuiBaoCaoTienDo)

	// === 4.5 Học phí & công nợ (module hoc_phi) ===
	tc := api.Group("", auth)
	tc.Post("/thanh-toan", can(models.ModuleHocPhi, models.ActionCreate), taiChinhH.GhiNhanThanhToan)
	tc.Post("/thanh-toan/hoan", can(models.ModuleHocPhi, models.ActionUpdate), taiChinhH.HoanPhi)
	tc.Get("/cong-no", can(models.ModuleHocPhi, models.ActionView), taiChinhH.DanhSachCongNo)
	tc.Post("/cong-no/nhac-phi", can(models.ModuleHocPhi, models.ActionUpdate), taiChinhH.NhacPhi)

	// === 4.6 CRM & Sale (module crm) ===
	crm := api.Group("/crm", auth)
	crm.Get("/leads", can(models.ModuleCRM, models.ActionView), crmH.DanhSach)
	crm.Post("/leads", can(models.ModuleCRM, models.ActionCreate), crmH.Tao)
	crm.Get("/leads/:id", can(models.ModuleCRM, models.ActionView), crmH.ChiTiet)
	crm.Put("/leads/:id", can(models.ModuleCRM, models.ActionUpdate), crmH.CapNhat)
	crm.Delete("/leads/:id", can(models.ModuleCRM, models.ActionUpdate), crmH.Xoa)
	crm.Post("/leads/:id/chot", can(models.ModuleCRM, models.ActionUpdate), crmH.Chot)
	crm.Get("/pheu", can(models.ModuleCRM, models.ActionView), crmH.ThongKePheu)

	// === 4.7 Báo cáo & Dashboard (module bao_cao) ===
	bc := api.Group("/bao-cao", auth)
	bc.Get("/tong-quan", can(models.ModuleBaoCao, models.ActionView), dashboardH.TongQuan)
	bc.Get("/tuyen-sinh", can(models.ModuleBaoCao, models.ActionView), dashboardH.TuyenSinh)
	bc.Get("/doanh-thu", can(models.ModuleHocPhi, models.ActionView), taiChinhH.DoanhThu)
	// Báo cáo tài chính (lương, thu, tổng quan) — tạm thời chỉ Admin.
	taiChinhGac := middleware.CoVaiTro(models.RoleAdmin)
	bc.Get("/luong-gv", taiChinhGac, luongH.BaoCaoThang)
	bc.Get("/luong-nhan-vien", taiChinhGac, luongH.LuongNhanVien)
	bc.Put("/luong-gv/:id/don-gia", taiChinhGac, luongH.CapNhatDonGia)
	// Hộp thư xác nhận/phản hồi lương — Admin & Quản lý lớp.
	phanHoiGac := middleware.CoVaiTro(models.RoleAdmin, models.RoleQuanLy)
	bc.Get("/phan-hoi-luong", phanHoiGac, luongH.HopThuPhanHoi)
	bc.Put("/phan-hoi-luong/:id/da-xem", phanHoiGac, luongH.DanhDauDaXem)

	// Lương của tôi (giáo viên & sale tự xem + xác nhận/phản hồi).
	luongToi := api.Group("/luong-cua-toi", auth, middleware.CoVaiTro(models.RoleGiaoVien, models.RoleSale, models.RoleAdmin))
	luongToi.Get("/", luongH.LuongCuaToi)
	luongToi.Post("/xac-nhan", luongH.XacNhan)
	luongToi.Post("/phan-hoi", luongH.PhanHoi)
	bc.Get("/tai-chinh", taiChinhGac, taiChinhH.TongQuanThang)
	bc.Get("/thu", taiChinhGac, taiChinhH.DanhSachThu)

	// === Thông báo (mọi người dùng — dữ liệu của chính mình) ===
	tb := api.Group("/thong-bao", auth)
	tb.Get("/", thongBaoH.DanhSach)
	tb.Get("/chua-doc", thongBaoH.DemChuaDoc)
	tb.Put("/doc-tat-ca", thongBaoH.DocTatCa)
	tb.Put("/:id/da-doc", thongBaoH.DanhDauDaDoc)
	api.Post("/thiet-bi", auth, thongBaoH.DangKyThietBi)

	// === 5. Cổng phụ huynh & học sinh (dữ liệu giới hạn theo quan hệ) ===
	cp := api.Group("/cong-ph", auth)
	cp.Get("/con", congPHH.DanhSachCon)
	cp.Get("/con/:hvId/lich", congPHH.LichCon)
	cp.Get("/con/:hvId/diem-danh", congPHH.DiemDanhCon)
	cp.Get("/con/:hvId/tien-do", congPHH.TienDoCon)
	cp.Get("/con/:hvId/hoc-phi", congPHH.HocPhiCon)
	cp.Post("/con/:hvId/bao-nghi", congPHH.BaoNghi)
}
