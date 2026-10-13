package handlers

import (
	"time"

	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

// CongPHHandler — endpoint cho app phụ huynh/học sinh. Dữ liệu luôn giới hạn
// theo người dùng hiện tại (chỉ con mình / chính mình).
type CongPHHandler struct {
	svc *services.CongPHService
}

func NewCongPHHandler(svc *services.CongPHService) *CongPHHandler {
	return &CongPHHandler{svc: svc}
}

// GET /cong-ph/con
func (h *CongPHHandler) DanhSachCon(c *fiber.Ctx) error {
	ds, err := h.svc.DanhSachCon(middleware.LayUserID(c))
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách")
	}
	return utils.OK(c, ds)
}

// GET /cong-ph/con/:hvId/lich?tu=&den=
func (h *CongPHHandler) LichCon(c *fiber.Ctx) error {
	hvID, err := uuid.Parse(c.Params("hvId"))
	if err != nil {
		return utils.BadRequest(c, "ID học viên không hợp lệ")
	}
	var tu, den *time.Time
	if v := c.Query("tu"); v != "" {
		if t, e := time.Parse(time.RFC3339, v); e == nil {
			tu = &t
		}
	}
	if v := c.Query("den"); v != "" {
		if t, e := time.Parse(time.RFC3339, v); e == nil {
			den = &t
		}
	}
	ds, err := h.svc.LichCon(middleware.LayUserID(c), hvID, tu, den)
	if err != nil {
		return quyenHoacLoi(c, err)
	}
	return utils.OK(c, ds)
}

// GET /cong-ph/con/:hvId/diem-danh
func (h *CongPHHandler) DiemDanhCon(c *fiber.Ctx) error {
	hvID, err := uuid.Parse(c.Params("hvId"))
	if err != nil {
		return utils.BadRequest(c, "ID học viên không hợp lệ")
	}
	ds, tk, err := h.svc.DiemDanhCon(middleware.LayUserID(c), hvID)
	if err != nil {
		return quyenHoacLoi(c, err)
	}
	return utils.OK(c, fiber.Map{"diem_danh": ds, "chuyen_can": tk})
}

// GET /cong-ph/con/:hvId/tien-do
func (h *CongPHHandler) TienDoCon(c *fiber.Ctx) error {
	hvID, err := uuid.Parse(c.Params("hvId"))
	if err != nil {
		return utils.BadRequest(c, "ID học viên không hợp lệ")
	}
	ds, err := h.svc.TienDoCon(middleware.LayUserID(c), hvID)
	if err != nil {
		return quyenHoacLoi(c, err)
	}
	return utils.OK(c, ds)
}

// GET /cong-ph/con/:hvId/hoc-phi
func (h *CongPHHandler) HocPhiCon(c *fiber.Ctx) error {
	hvID, err := uuid.Parse(c.Params("hvId"))
	if err != nil {
		return utils.BadRequest(c, "ID học viên không hợp lệ")
	}
	ds, err := h.svc.HocPhiCon(middleware.LayUserID(c), hvID)
	if err != nil {
		return quyenHoacLoi(c, err)
	}
	return utils.OK(c, ds)
}

// POST /cong-ph/con/:hvId/bao-nghi
func (h *CongPHHandler) BaoNghi(c *fiber.Ctx) error {
	hvID, err := uuid.Parse(c.Params("hvId"))
	if err != nil {
		return utils.BadRequest(c, "ID học viên không hợp lệ")
	}
	var body struct {
		BuoiHocID string `json:"buoi_hoc_id"`
		LyDo      string `json:"ly_do"`
	}
	if err := c.BodyParser(&body); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	buoiID, err := uuid.Parse(body.BuoiHocID)
	if err != nil {
		return utils.BadRequest(c, "buoi_hoc_id không hợp lệ")
	}
	don, err := h.svc.BaoNghi(middleware.LayUserID(c), hvID, buoiID, body.LyDo)
	if err != nil {
		return quyenHoacLoi(c, err)
	}
	return utils.Created(c, don)
}

func quyenHoacLoi(c *fiber.Ctx, err error) error {
	if err == services.ErrKhongCoQuyenXemHV {
		return utils.Forbidden(c, err.Error())
	}
	return utils.ServerError(c, err.Error())
}
