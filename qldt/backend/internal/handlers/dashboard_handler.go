package handlers

import (
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
)

type DashboardHandler struct {
	svc *services.DashboardService
}

func NewDashboardHandler(svc *services.DashboardService) *DashboardHandler {
	return &DashboardHandler{svc: svc}
}

// GET /bao-cao/tong-quan
func (h *DashboardHandler) TongQuan(c *fiber.Ctx) error {
	pv := middleware.PhamViLopCuaCtx(c)
	tq, err := h.svc.TongQuan(pv.QuanLyID, pv.GiaoVienID)
	if err != nil {
		return utils.ServerError(c, "Không lấy được dashboard")
	}
	return utils.OK(c, tq)
}

// GET /bao-cao/tuyen-sinh
func (h *DashboardHandler) TuyenSinh(c *fiber.Ctx) error {
	ds, err := h.svc.TuyenSinhTheoNguon()
	if err != nil {
		return utils.ServerError(c, "Không lấy được báo cáo tuyển sinh")
	}
	return utils.OK(c, ds)
}
