package handlers

import (
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type ThongBaoHandler struct {
	svc *services.ThongBaoService
}

func NewThongBaoHandler(svc *services.ThongBaoService) *ThongBaoHandler {
	return &ThongBaoHandler{svc: svc}
}

// GET /thong-bao
func (h *ThongBaoHandler) DanhSach(c *fiber.Ctx) error {
	var p dto.PhanTrang
	_ = c.QueryParser(&p)
	ds, tong, err := h.svc.DanhSachCuaToi(middleware.LayUserID(c), p)
	if err != nil {
		return utils.ServerError(c, "Không lấy được thông báo")
	}
	trang, kichThuoc, _ := p.Chuan()
	return utils.Page(c, ds, tong, trang, kichThuoc)
}

// GET /thong-bao/chua-doc
func (h *ThongBaoHandler) DemChuaDoc(c *fiber.Ctx) error {
	n := h.svc.DemChuaDoc(middleware.LayUserID(c))
	return utils.OK(c, fiber.Map{"chua_doc": n})
}

// PUT /thong-bao/:id/da-doc
func (h *ThongBaoHandler) DanhDauDaDoc(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	if err := h.svc.DanhDauDaDoc(middleware.LayUserID(c), id); err != nil {
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OKMsg(c, "Đã đánh dấu đã đọc", nil)
}

// PUT /thong-bao/doc-tat-ca
func (h *ThongBaoHandler) DocTatCa(c *fiber.Ctx) error {
	if err := h.svc.DanhDauTatCaDaDoc(middleware.LayUserID(c)); err != nil {
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OKMsg(c, "Đã đánh dấu tất cả đã đọc", nil)
}

// POST /thiet-bi — đăng ký token FCM
func (h *ThongBaoHandler) DangKyThietBi(c *fiber.Ctx) error {
	var body struct {
		FCMToken string `json:"fcm_token"`
		NenTang  string `json:"nen_tang"`
	}
	if err := c.BodyParser(&body); err != nil || body.FCMToken == "" {
		return utils.BadRequest(c, "Thiếu fcm_token")
	}
	if err := h.svc.DangKyThietBi(middleware.LayUserID(c), body.FCMToken, body.NenTang); err != nil {
		return utils.ServerError(c, "Không đăng ký được thiết bị")
	}
	return utils.OKMsg(c, "Đã đăng ký thiết bị", nil)
}
