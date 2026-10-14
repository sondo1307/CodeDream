package handlers

import (
	"errors"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type LopHocHandler struct {
	svc        *services.LopHocService
	buoiSvc    *services.BuoiHocService
	ghiDanhSvc *services.GhiDanhService
}

func NewLopHocHandler(svc *services.LopHocService, buoiSvc *services.BuoiHocService, gd *services.GhiDanhService) *LopHocHandler {
	return &LopHocHandler{svc: svc, buoiSvc: buoiSvc, ghiDanhSvc: gd}
}

func (h *LopHocHandler) Tao(c *fiber.Ctx) error {
	var in dto.TaoLopHocInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	lop, err := h.svc.Tao(in)
	if err != nil {
		return utils.BadRequest(c, err.Error())
	}
	return utils.Created(c, lop)
}

func (h *LopHocHandler) DanhSach(c *fiber.Ctx) error {
	var q dto.LocLopHocQuery
	if err := c.QueryParser(&q); err != nil {
		return utils.BadRequest(c, "Tham số không hợp lệ")
	}
	// Scope theo vai trò: quản lý chỉ thấy lớp mình quản lý, GV lớp mình dạy.
	pv := middleware.PhamViLopCuaCtx(c)
	if pv.TuChoi {
		return utils.Page(c, []interface{}{}, 0, 1, 20)
	}
	if pv.QuanLyID != "" {
		q.QuanLyID = pv.QuanLyID // ép theo quản lý, bỏ qua filter client
	}
	if pv.GiaoVienID != "" {
		q.GiaoVienID = pv.GiaoVienID
	}
	ds, tong, err := h.svc.DanhSach(q)
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách")
	}
	trang, kichThuoc, _ := q.Chuan()
	return utils.Page(c, ds, tong, trang, kichThuoc)
}

func (h *LopHocHandler) ChiTiet(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	lop, err := h.svc.LayTheoID(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy lớp học")
	}
	return utils.OK(c, lop)
}

func (h *LopHocHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatLopHocInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	lop, err := h.svc.CapNhat(id, in)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy lớp học")
		}
		return utils.BadRequest(c, err.Error())
	}
	return utils.OK(c, lop)
}

func (h *LopHocHandler) Xoa(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.Xoa(id); err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy lớp học")
		}
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa lớp học", nil)
}

// POST /lop-hoc/:id/sinh-lich
func (h *LopHocHandler) SinhLich(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.SinhLichInput
	_ = c.BodyParser(&in)
	kq, err := h.svc.SinhLich(id, in)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy lớp học")
		}
		return utils.BadRequest(c, err.Error())
	}
	return utils.OKMsg(c, "Đã sinh lịch buổi học", kq)
}

// GET /lop-hoc/:id/ghi-danh — danh sách học viên trong lớp
func (h *LopHocHandler) DanhSachGhiDanh(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	ds, err := h.ghiDanhSvc.DanhSachTheoLop(id)
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách ghi danh")
	}
	return utils.OK(c, ds)
}

// GET /lop-hoc/:id/buoi-hoc — các buổi của lớp
func (h *LopHocHandler) DanhSachBuoi(c *fiber.Ctx) error {
	id := c.Params("id")
	ds, err := h.buoiSvc.DanhSach(services.LichQuery{LopHocID: id})
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách buổi học")
	}
	return utils.OK(c, ds)
}

// --- Buổi học (lịch tổng + đổi lịch) ---

type BuoiHocHandler struct {
	svc *services.BuoiHocService
}

func NewBuoiHocHandler(svc *services.BuoiHocService) *BuoiHocHandler {
	return &BuoiHocHandler{svc: svc}
}

// GET /buoi-hoc?giao_vien_id=&phong=&lop_hoc_id=&tu=&den=  (FR-LH-04)
func (h *BuoiHocHandler) DanhSach(c *fiber.Ctx) error {
	q := services.LichQuery{
		LopHocID:   c.Query("lop_hoc_id"),
		GiaoVienID: c.Query("giao_vien_id"),
		QuanLyID:   c.Query("quan_ly_id"),
		Phong:      c.Query("phong"),
	}
	if v := c.Query("tu"); v != "" {
		if t, err := time.Parse(time.RFC3339, v); err == nil {
			q.Tu = &t
		}
	}
	if v := c.Query("den"); v != "" {
		if t, err := time.Parse(time.RFC3339, v); err == nil {
			q.Den = &t
		}
	}
	// Scope theo vai trò: quản lý/GV mặc định chỉ thấy lớp của mình.
	pv := middleware.PhamViLopCuaCtx(c)
	if pv.TuChoi {
		return utils.OK(c, []interface{}{})
	}
	if pv.QuanLyID != "" {
		q.QuanLyID = pv.QuanLyID
		q.GiaoVienID = ""
	}
	if pv.GiaoVienID != "" {
		q.GiaoVienID = pv.GiaoVienID
		q.QuanLyID = ""
	}
	ds, err := h.svc.DanhSach(q)
	if err != nil {
		return utils.ServerError(c, "Không lấy được lịch")
	}
	return utils.OK(c, ds)
}

func (h *BuoiHocHandler) ChiTiet(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	b, err := h.svc.LayTheoID(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy buổi học")
	}
	return utils.OK(c, b)
}

func (h *BuoiHocHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.DoiLichBuoiInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	b, err := h.svc.CapNhat(id, in)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy buổi học")
		}
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OK(c, b)
}

// --- Ghi danh ---

type GhiDanhHandler struct {
	svc *services.GhiDanhService
}

func NewGhiDanhHandler(svc *services.GhiDanhService) *GhiDanhHandler {
	return &GhiDanhHandler{svc: svc}
}

func (h *GhiDanhHandler) Tao(c *fiber.Ctx) error {
	var in dto.GhiDanhInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	gd, err := h.svc.Tao(in)
	if err != nil {
		if errors.Is(err, services.ErrDaGhiDanh) || errors.Is(err, services.ErrLopDayToiDa) {
			return utils.BadRequest(c, err.Error())
		}
		return utils.BadRequest(c, err.Error())
	}
	return utils.Created(c, gd)
}

func (h *GhiDanhHandler) ChuyenLop(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.ChuyenLopInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	gd, err := h.svc.ChuyenLop(id, uuid.MustParse(in.LopMoiID))
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy ghi danh")
		}
		return utils.BadRequest(c, err.Error())
	}
	return utils.OK(c, gd)
}

func (h *GhiDanhHandler) CapNhatTrangThai(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var body struct {
		TrangThai string `json:"trang_thai"`
	}
	if err := c.BodyParser(&body); err != nil || body.TrangThai == "" {
		return utils.BadRequest(c, "Thiếu trạng thái")
	}
	gd, err := h.svc.CapNhatTrangThai(id, body.TrangThai)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy ghi danh")
		}
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OK(c, gd)
}
