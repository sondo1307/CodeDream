package handlers

import (
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type DanhGiaHandler struct {
	svc *services.DanhGiaService
}

func NewDanhGiaHandler(svc *services.DanhGiaService) *DanhGiaHandler {
	return &DanhGiaHandler{svc: svc}
}

// POST /danh-gia
func (h *DanhGiaHandler) Tao(c *fiber.Ctx) error {
	var in dto.TaoDanhGiaInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	dg, err := h.svc.Tao(in, middleware.LayUserID(c))
	if err != nil {
		return utils.ServerError(c, "Không tạo được đánh giá")
	}
	return utils.Created(c, dg)
}

// GET /danh-gia?hoc_vien_id=&lop_hoc_id=&loai=
func (h *DanhGiaHandler) DanhSach(c *fiber.Ctx) error {
	ds, err := h.svc.DanhSach(c.Query("hoc_vien_id"), c.Query("lop_hoc_id"), c.Query("loai"))
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách")
	}
	return utils.OK(c, ds)
}

// PUT /danh-gia/:id
func (h *DanhGiaHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatDanhGiaInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	dg, err := h.svc.CapNhat(id, in)
	if err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy đánh giá")
		}
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OK(c, dg)
}

// DELETE /danh-gia/:id
func (h *DanhGiaHandler) Xoa(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.Xoa(id); err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy đánh giá")
		}
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa", nil)
}

// POST /danh-gia/bao-cao-tien-do
func (h *DanhGiaHandler) GuiBaoCaoTienDo(c *fiber.Ctx) error {
	var in dto.BaoCaoTienDoInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	n, err := h.svc.GuiBaoCaoTienDo(in)
	if err != nil {
		if err == services.ErrKhongTimThay {
			return utils.NotFound(c, "Không tìm thấy học viên")
		}
		return utils.ServerError(c, "Không gửi được báo cáo")
	}
	return utils.OKMsg(c, "Đã gửi báo cáo tiến độ", fiber.Map{"so_nguoi_nhan": n})
}
