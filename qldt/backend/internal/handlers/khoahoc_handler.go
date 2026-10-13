package handlers

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type KhoaHocHandler struct {
	svc *services.KhoaHocService
}

func NewKhoaHocHandler(svc *services.KhoaHocService) *KhoaHocHandler {
	return &KhoaHocHandler{svc: svc}
}

func (h *KhoaHocHandler) Tao(c *fiber.Ctx) error {
	var in dto.TaoKhoaHocInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	kh, err := h.svc.Tao(in)
	if err != nil {
		return utils.ServerError(c, "Không tạo được khóa học")
	}
	return utils.Created(c, kh)
}

func (h *KhoaHocHandler) DanhSach(c *fiber.Ctx) error {
	var p dto.PhanTrang
	_ = c.QueryParser(&p)
	ds, tong, err := h.svc.DanhSach(c.Query("tu_khoa"), p)
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách")
	}
	trang, kichThuoc, _ := p.Chuan()
	return utils.Page(c, ds, tong, trang, kichThuoc)
}

func (h *KhoaHocHandler) ChiTiet(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	kh, err := h.svc.LayTheoID(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy khóa học")
	}
	return utils.OK(c, kh)
}

func (h *KhoaHocHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatKhoaHocInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	kh, err := h.svc.CapNhat(id, in)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy khóa học")
		}
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OK(c, kh)
}

func (h *KhoaHocHandler) Xoa(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.Xoa(id); err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy khóa học")
		}
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa khóa học", nil)
}
