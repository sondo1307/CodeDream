package handlers

import (
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/middleware"
	"github.com/codedream/qldt-backend/internal/services"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/gofiber/fiber/v2"
	"github.com/google/uuid"
)

type TaiChinhHandler struct {
	svc *services.TaiChinhService
}

func NewTaiChinhHandler(svc *services.TaiChinhService) *TaiChinhHandler {
	return &TaiChinhHandler{svc: svc}
}

// POST /thanh-toan
func (h *TaiChinhHandler) GhiNhanThanhToan(c *fiber.Ctx) error {
	var in dto.GhiNhanThanhToanInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	tt, err := h.svc.GhiNhanThanhToan(in, middleware.LayUserID(c))
	if err != nil {
		return utils.BadRequest(c, err.Error())
	}
	return utils.Created(c, tt)
}

// POST /thanh-toan/hoan
func (h *TaiChinhHandler) HoanPhi(c *fiber.Ctx) error {
	var in dto.HoanPhiInput
	if err := c.BodyParser(&in); err != nil {
		return utils.BadRequest(c, "Dữ liệu không hợp lệ")
	}
	if err := utils.Validate(in); err != nil {
		return utils.BadRequest(c, err.Error())
	}
	tt, err := h.svc.HoanPhi(in)
	if err != nil {
		return utils.BadRequest(c, err.Error())
	}
	return utils.Created(c, tt)
}

// GET /ghi-danh/:id/thanh-toan
func (h *TaiChinhHandler) LichSuThanhToan(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	ds, err := h.svc.DanhSachThanhToan(id)
	if err != nil {
		return utils.ServerError(c, "Không lấy được lịch sử")
	}
	return utils.OK(c, ds)
}

// GET /ghi-danh/:id/cong-no
func (h *TaiChinhHandler) CongNoGhiDanh(c *fiber.Ctx) error {
	id, err := uuid.Parse(c.Params("id"))
	if err != nil {
		return utils.BadRequest(c, "ID không hợp lệ")
	}
	cn, err := h.svc.CongNoTheoGhiDanh(id)
	if err != nil {
		return utils.NotFound(c, "Không tìm thấy ghi danh")
	}
	return utils.OK(c, cn)
}

// GET /cong-no?chi_con_no=true
func (h *TaiChinhHandler) DanhSachCongNo(c *fiber.Ctx) error {
	chiConNo := c.Query("chi_con_no") == "true"
	pv := middleware.PhamViLopCuaCtx(c)
	ds, err := h.svc.DanhSachCongNo(chiConNo, pv.QuanLyID, pv.GiaoVienID)
	if err != nil {
		return utils.ServerError(c, "Không lấy được công nợ")
	}
	return utils.OK(c, ds)
}

// POST /cong-no/nhac-phi
func (h *TaiChinhHandler) NhacPhi(c *fiber.Ctx) error {
	n, err := h.svc.NhacPhiTuDong()
	if err != nil {
		return utils.ServerError(c, "Không gửi được nhắc phí")
	}
	return utils.OKMsg(c, "Đã gửi nhắc phí", fiber.Map{"so_ph_nhan": n})
}

// GET /bao-cao/doanh-thu?tu=&den=
func (h *TaiChinhHandler) DoanhThu(c *fiber.Ctx) error {
	tu, den := khoangNgay(c)
	bc, err := h.svc.DoanhThuTheoKy(tu, den)
	if err != nil {
		return utils.ServerError(c, "Không lấy được báo cáo")
	}
	return utils.OK(c, bc)
}

// GET /bao-cao/tai-chinh?thang=YYYY-MM — tổng quan tài chính tháng.
func (h *TaiChinhHandler) TongQuanThang(c *fiber.Ctx) error {
	tu, den := khoangThang(c.Query("thang"))
	tq, err := h.svc.TongQuanThang(tu, den)
	if err != nil {
		return utils.ServerError(c, "Không lấy được báo cáo tài chính")
	}
	return utils.OK(c, tq)
}

// GET /bao-cao/thu?thang=YYYY-MM — danh sách giao dịch thu trong tháng.
func (h *TaiChinhHandler) DanhSachThu(c *fiber.Ctx) error {
	tu, den := khoangThang(c.Query("thang"))
	ds, err := h.svc.DanhSachThanhToanThang(tu, den)
	if err != nil {
		return utils.ServerError(c, "Không lấy được danh sách thu")
	}
	return utils.OK(c, ds)
}

// khoangNgay đọc tu/den từ query (RFC3339 hoặc YYYY-MM-DD); mặc định 30 ngày gần nhất.
func khoangNgay(c *fiber.Ctx) (time.Time, time.Time) {
	den := time.Now()
	tu := den.AddDate(0, 0, -30)
	parse := func(s string) (time.Time, bool) {
		if t, err := time.Parse(time.RFC3339, s); err == nil {
			return t, true
		}
		if t, err := time.Parse("2006-01-02", s); err == nil {
			return t, true
		}
		return time.Time{}, false
	}
	if v := c.Query("tu"); v != "" {
		if t, ok := parse(v); ok {
			tu = t
		}
	}
	if v := c.Query("den"); v != "" {
		if t, ok := parse(v); ok {
			den = t
		}
	}
	return tu, den
}
