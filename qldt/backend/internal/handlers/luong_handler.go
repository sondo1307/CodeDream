package handlers

import (
	"time"

	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
)

type LuongHandler struct {
	svc *services.LuongService
}

func NewLuongHandler(svc *services.LuongService) *LuongHandler {
	return &LuongHandler{svc: svc}
}

// GET /bao-cao/luong-gv?thang=YYYY-MM&giao_vien_id=
func (h *LuongHandler) BaoCaoThang(c *fiber.Ctx) error {
	thang := c.Query("thang") // YYYY-MM
	tu, den := khoangThang(thang)
	ds, err := h.svc.BaoCaoThang(tu, den, c.Query("giao_vien_id"))
	if err != nil {
		return utils.ServerError(c, "Không lấy được báo cáo lương")
	}
	return utils.OK(c, fiber.Map{
		"thang": tu.Format("2006-01"),
		"tu":    tu,
		"den":   den,
		"ds":    ds,
	})
}

// GET /bao-cao/luong-nhan-vien?thang=YYYY-MM&vai_tro=  (giao_vien|sale|rỗng=cả hai)
func (h *LuongHandler) LuongNhanVien(c *fiber.Ctx) error {
	tu, den := khoangThang(c.Query("thang"))
	ds, err := h.svc.LuongNhanVienThang(tu, den, c.Query("vai_tro"))
	if err != nil {
		return utils.ServerError(c, "Không lấy được bảng lương nhân viên")
	}
	return utils.OK(c, fiber.Map{"thang": tu.Format("2006-01"), "ds": ds})
}

// PUT /bao-cao/luong-gv/:id/don-gia  { "luong_moi_buoi": 200000 }
func (h *LuongHandler) CapNhatDonGia(c *fiber.Ctx) error {
	id := c.Params("id")
	var body struct {
		LuongMoiBuoi float64 `json:"luong_moi_buoi"`
	}
	if err := c.BodyParser(&body); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if body.LuongMoiBuoi < 0 {
		return utils.BadRequest(c, "Đơn giá không hợp lệ")
	}
	if err := h.svc.CapNhatDonGia(id, body.LuongMoiBuoi); err != nil {
		return utils.ServerError(c, "Không cập nhật được đơn giá")
	}
	return utils.OKMsg(c, "Đã cập nhật đơn giá", nil)
}

// khoangThang trả về [đầu tháng, đầu tháng sau) cho chuỗi YYYY-MM (mặc định tháng này).
func khoangThang(s string) (time.Time, time.Time) {
	loc := time.Now().Location()
	now := time.Now()
	y, m := now.Year(), now.Month()
	if t, err := time.Parse("2006-01", s); err == nil {
		y, m = t.Year(), t.Month()
	}
	tu := time.Date(y, m, 1, 0, 0, 0, 0, loc)
	den := tu.AddDate(0, 1, 0)
	return tu, den
}
