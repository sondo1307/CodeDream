package handlers

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type PhuHuynhHandler struct {
	svc *services.PhuHuynhService
}

func NewPhuHuynhHandler(svc *services.PhuHuynhService) *PhuHuynhHandler {
	return &PhuHuynhHandler{svc: svc}
}

func (h *PhuHuynhHandler) Tao(c *fiber.Ctx) error {
	var in dto.TaoPhuHuynhInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	ph, err := h.svc.Tao(in)
	if err != nil {
		if errors.Is(err, services.ErrTaiKhoanTonTai) {
			return utils.BadRequest(c, err.Error())
		}
		return utils.ServerError(c, "Không tạo được phụ huynh: "+err.Error())
	}
	return utils.Created(c, ph)
}

func (h *PhuHuynhHandler) DanhSach(c *fiber.Ctx) error {
	var q dto.LocPhuHuynhQuery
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

func (h *PhuHuynhHandler) ChiTiet(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	ph, err := h.svc.LayTheoID(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy phụ huynh")
	}
	return utils.OK(c, ph)
}

func (h *PhuHuynhHandler) CapNhat(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.CapNhatPhuHuynhInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	ph, err := h.svc.CapNhat(id, in)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy phụ huynh")
		}
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OK(c, ph)
}

func (h *PhuHuynhHandler) LienKetCon(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.LienKetInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	ph, err := h.svc.LienKetCon(id, in.HocVienIDs)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy phụ huynh")
		}
		return utils.ServerError(c, "Không liên kết được")
	}
	return utils.OK(c, ph)
}

func (h *PhuHuynhHandler) HuyLienKetCon(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	var in dto.LienKetInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	ph, err := h.svc.HuyLienKetCon(id, in.HocVienIDs)
	if err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy phụ huynh")
		}
		return utils.ServerError(c, "Không hủy liên kết được")
	}
	return utils.OK(c, ph)
}

func (h *PhuHuynhHandler) Xoa(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.Xoa(id); err != nil {
		if errors.Is(err, services.ErrKhongTimThay) {
			return utils.NotFound(c, "Không tìm thấy phụ huynh")
		}
		return utils.ServerError(c, "Không xóa được")
	}
	return utils.OKMsg(c, "Đã xóa phụ huynh", nil)
}
