package handlers

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type HocVienHandler struct {
	svc *services.HocVienService
}

func NewHocVienHandler(svc *services.HocVienService) *HocVienHandler {
	return &HocVienHandler{svc: svc}
}

// POST /api/v1/hoc-vien
func (h *HocVienHandler) Tao(c *fiber.Ctx) error {
	var in dto.TaoHocVienInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	hv, err := h.svc.Tao(in)
	if err != nil {
		return utils.ServerError(c, "Không tạo được hồ sơ học viên")
	}
	return utils.Created(c, hv)
}

// GET /api/v1/hoc-vien
func (h *HocVienHandler) DanhSach(c *fiber.Ctx) error {
	var q dto.LocHocVienQuery
	if err := c.QueryParser(&q); err != nil {
		return utils.BadRequest(c, "Tham số không hợp lệ")
	}
	// Scope theo vai trò: GV/quản lý chỉ thấy học viên trong lớp của mình.
	pv := middleware.PhamViLopCuaCtx(c)
	if pv.TuChoi {
		return utils.Page(c, []interface{}{}, 0, 1, 20)
	}
	q.ScopeGiaoVienID = pv.GiaoVienID
	q.ScopeQuanLyID = pv.QuanLyID
	ds, tong, err := h.svc.DanhSach(q)
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách")
	}
	if q.Trang < 1 {
		q.Trang = 1
	}
	if q.KichThuoc < 1 {
		q.KichThuoc = 20
	}
	return utils.Page(c, ds, tong, q.Trang, q.KichThuoc)
}

// GET /api/v1/hoc-vien/:id
func (h *HocVienHandler) ChiTiet(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	hv, err := h.svc.LayTheoID(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy học viên")
	}
	return utils.OK(c, hv)
}

// PUT /api/v1/hoc-vien/:id
func (h *HocVienHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatHocVienInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	hv, err := h.svc.CapNhat(id, in)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy học viên")
		}
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OK(c, hv)
}

// DELETE /api/v1/hoc-vien/:id
func (h *HocVienHandler) Xoa(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.Xoa(id); err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy học viên")
		}
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa học viên", nil)
}
