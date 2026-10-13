package handlers

import (
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type CRMHandler struct {
	svc *services.CRMService
}

func NewCRMHandler(svc *services.CRMService) *CRMHandler {
	return &CRMHandler{svc: svc}
}

func (h *CRMHandler) Tao(c *fiber.Ctx) error {
	var in dto.TaoLeadInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	lead, err := h.svc.Tao(in)
	if err != nil {
		return utils.ServerError(c, "Không tạo được lead")
	}
	return utils.Created(c, lead)
}

func (h *CRMHandler) DanhSach(c *fiber.Ctx) error {
	var q dto.LocLeadQuery
	if err := c.QueryParser(&q); err != nil {
		return utils.BadRequest(c, "Tham số không hợp lệ")
	}
	ds, tong, err := h.svc.DanhSach(q)
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách")
	}
	trang, kichThuoc, _ := q.Chuan()
	return utils.Page(c, ds, tong, trang, kichThuoc)
}

func (h *CRMHandler) ChiTiet(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	lead, err := h.svc.LayTheoID(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy lead")
	}
	return utils.OK(c, lead)
}

func (h *CRMHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatLeadInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	lead, err := h.svc.CapNhat(id, in)
	if err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy lead")
		}
		return utils.BadRequest(c, err.Error())
	}
	return utils.OK(c, lead)
}

func (h *CRMHandler) Xoa(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.Xoa(id); err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy lead")
		}
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa lead", nil)
}

// POST /crm/leads/:id/chot
func (h *CRMHandler) Chot(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.ChotLeadInput
	_ = c.BodyParser(&in)
	hv, err := h.svc.Chot(id, in)
	if err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy lead")
		}
		return utils.ServerError(c, "Không chốt được lead")
	}
	return utils.OKMsg(c, "Đã chốt lead thành học viên", hv)
}

// GET /crm/pheu
func (h *CRMHandler) ThongKePheu(c *fiber.Ctx) error {
	tk, err := h.svc.ThongKePheu()
	if err != nil {
		return utils.ServerError(c, "Không lấy được thống kê phễu")
	}
	return utils.OK(c, tk)
}
