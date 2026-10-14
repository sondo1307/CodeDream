package handlers

import (
	"time"

	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/models"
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

// GET /luong-cua-toi?thang=YYYY-MM — nhân viên tự xem lương + trạng thái xác nhận.
func (h *LuongHandler) LuongCuaToi(c *fiber.Ctx) error {
	thang := c.Query("thang")
	tu, den := khoangThang(thang)
	thangStr := tu.Format("2006-01")
	userID := middleware.LayUserID(c).String()
	luong := h.svc.LuongMotNguoi(userID, tu, den)
	xn := h.svc.LayXacNhan(userID, thangStr)
	return utils.OK(c, fiber.Map{"thang": thangStr, "luong": luong, "xac_nhan": xn})
}

// POST /luong-cua-toi/xac-nhan  { thang }
func (h *LuongHandler) XacNhan(c *fiber.Ctx) error {
	var body struct {
		Thang string `json:"thang"`
	}
	_ = c.BodyParser(&body)
	tu, _ := khoangThang(body.Thang)
	thangStr := tu.Format("2006-01")
	userID := middleware.LayUserID(c).String()
	l := h.svc.LuongMotNguoi(userID, tu, tu.AddDate(0, 1, 0))
	var luong float64
	var soLuong int
	if l != nil {
		luong, soLuong = l.Luong, l.SoLuong
	}
	if err := h.svc.GhiXacNhan(userID, thangStr, models.XacNhanDong, "", luong, soLuong); err != nil {
		return utils.ServerError(c, "Không xác nhận được")
	}
	return utils.OKMsg(c, "Đã xác nhận lương", nil)
}

// POST /luong-cua-toi/phan-hoi  { thang, noi_dung }
func (h *LuongHandler) PhanHoi(c *fiber.Ctx) error {
	var body struct {
		Thang   string `json:"thang"`
		NoiDung string `json:"noi_dung"`
	}
	if err := c.BodyParser(&body); err != nil || body.NoiDung == "" {
		return utils.BadRequest(c, "Vui lòng nhập nội dung phản hồi")
	}
	tu, _ := khoangThang(body.Thang)
	thangStr := tu.Format("2006-01")
	userID := middleware.LayUserID(c).String()
	l := h.svc.LuongMotNguoi(userID, tu, tu.AddDate(0, 1, 0))
	var luong float64
	var soLuong int
	if l != nil {
		luong, soLuong = l.Luong, l.SoLuong
	}
	if err := h.svc.GhiXacNhan(userID, thangStr, models.XacNhanPhanHoi, body.NoiDung, luong, soLuong); err != nil {
		return utils.ServerError(c, "Không gửi được phản hồi")
	}
	return utils.OKMsg(c, "Đã gửi phản hồi tới admin", nil)
}

// GET /bao-cao/phan-hoi-luong?thang= — hộp thư xác nhận/phản hồi lương (admin/lễ tân).
func (h *LuongHandler) HopThuPhanHoi(c *fiber.Ctx) error {
	ds, err := h.svc.DanhSachPhanHoi(c.Query("thang"))
	if err != nil {
		return utils.ServerError(c, "Không lấy được hộp thư")
	}
	return utils.OK(c, fiber.Map{"ds": ds, "chua_xem": h.svc.DemPhanHoiChuaXem()})
}

// PUT /bao-cao/phan-hoi-luong/:id/da-xem
func (h *LuongHandler) DanhDauDaXem(c *fiber.Ctx) error {
	if err := h.svc.DanhDauDaXem(c.Params("id")); err != nil {
		return utils.ServerError(c, "Không cập nhật được")
	}
	return utils.OKMsg(c, "Đã đánh dấu đã xem", nil)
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
