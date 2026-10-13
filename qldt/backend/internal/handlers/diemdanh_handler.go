package handlers

import (
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type DiemDanhHandler struct {
	svc *services.DiemDanhService
}

func NewDiemDanhHandler(svc *services.DiemDanhService) *DiemDanhHandler {
	return &DiemDanhHandler{svc: svc}
}

// POST /buoi-hoc/:id/diem-danh
func (h *DiemDanhHandler) DiemDanhBuoi(c *fiber.Ctx) error {
	buoiID, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID buổi học không hợp lệ")
	}
	var in dto.DiemDanhBuoiInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	ds, err := h.svc.DiemDanhBuoi(buoiID, in)
	if err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy buổi học")
		}
		return utils.ServerError(c, "Không điểm danh được: "+err.Error())
	}
	return utils.OKMsg(c, "Đã điểm danh", ds)
}

// GET /buoi-hoc/:id/diem-danh
func (h *DiemDanhHandler) DanhSachTheoBuoi(c *fiber.Ctx) error {
	buoiID, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	ds, err := h.svc.DanhSachTheoBuoi(buoiID)
	if err != nil {
		return utils.ServerError(c, "Không lấy được điểm danh")
	}
	return utils.OK(c, ds)
}

// GET /hoc-vien/:id/chuyen-can?lop_hoc_id=
func (h *DiemDanhHandler) ChuyenCanHocVien(c *fiber.Ctx) error {
	hvID, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var lopID *uuid.UUID
	if v := c.Query("lop_hoc_id"); v != "" {
		if id, e := uuid.Parse(v); e == nil {
			lopID = &id
		}
	}
	tk, err := h.svc.ThongKeTheoHocVien(hvID, lopID)
	if err != nil {
		return utils.ServerError(c, "Không tính được chuyên cần")
	}
	return utils.OK(c, tk)
}

// GET /lop-hoc/:id/chuyen-can
func (h *DiemDanhHandler) ChuyenCanLop(c *fiber.Ctx) error {
	lopID, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	tk, err := h.svc.ThongKeTheoLop(lopID)
	if err != nil {
		return utils.ServerError(c, "Không tính được chuyên cần")
	}
	return utils.OK(c, tk)
}
