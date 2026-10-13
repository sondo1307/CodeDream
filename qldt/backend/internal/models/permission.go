package models

import (
	"database/sql/driver"
	"encoding/json"
	"errors"
)

// Các module trong hệ thống (SRS mục 7 — ma trận phân quyền).
const (
	ModuleHocVien  = "hoc_vien"  // Học viên & PH
	ModuleLopLich  = "lop_lich"  // Lớp & lịch
	ModuleDiemDanh = "diem_danh" // Điểm danh
	ModuleLoTrinh  = "lo_trinh"  // Lộ trình & đánh giá
	ModuleHocPhi   = "hoc_phi"   // Học phí & công nợ
	ModuleCRM      = "crm"       // CRM & Sale
	ModuleBaoCao   = "bao_cao"   // Báo cáo & Dashboard
	ModuleCauHinh  = "cau_hinh"  // Cấu hình hệ thống
)

// Hành động trên module.
const (
	ActionView   = "view"   // X — chỉ xem
	ActionCreate = "create" // tạo
	ActionUpdate = "update" // S — sửa
	ActionDelete = "delete" // xóa
	ActionManage = "manage" // T — toàn quyền (bao gồm tất cả)
)

// QuyenList là danh sách quyền "module:action" lưu trong cột jsonb.
type QuyenList []string

func (q QuyenList) Value() (driver.Value, error) {
	return json.Marshal(q)
}

func (q *QuyenList) Scan(value interface{}) error {
	if value == nil {
		*q = QuyenList{}
		return nil
	}
	var b []byte
	switch v := value.(type) {
	case []byte:
		b = v
	case string:
		b = []byte(v)
	default:
		return errors.New("không đọc được QuyenList: kiểu dữ liệu không hợp lệ")
	}
	return json.Unmarshal(b, q)
}

// Cho phép kiểm tra quyền trên 1 module/action, có xét "manage" là bao trùm.
func (q QuyenList) ChoPhep(module, action string) bool {
	for _, p := range q {
		if p == module+":"+ActionManage {
			return true // toàn quyền module
		}
		if p == module+":"+action {
			return true
		}
		if p == "*" { // siêu quyền (admin)
			return true
		}
	}
	return false
}

// quyenToanBo trả về quyền "manage" cho một module.
func quyenToanBo(modules ...string) QuyenList {
	q := QuyenList{}
	for _, m := range modules {
		q = append(q, m+":"+ActionManage)
	}
	return q
}

// quyenXem trả về quyền "view" cho một module.
func quyenXem(modules ...string) QuyenList {
	q := QuyenList{}
	for _, m := range modules {
		q = append(q, m+":"+ActionView)
	}
	return q
}

// quyenSua trả về quyền view+create+update cho một module (mức "S").
func quyenSua(modules ...string) QuyenList {
	q := QuyenList{}
	for _, m := range modules {
		q = append(q, m+":"+ActionView, m+":"+ActionCreate, m+":"+ActionUpdate)
	}
	return q
}

// DanhSachVaiTroMacDinh trả về bộ vai trò + quyền mặc định đúng theo ma trận
// phân quyền ở SRS mục 7. Dùng cho seed dữ liệu ban đầu.
//
// Ma trận (T=toàn quyền, S=sửa, X=xem, –=không):
//
//	Module               Admin QuanLy Sale  LT/KT  GV   PH/HS
//	Học viên & PH          T     S     X     S     X     –
//	Lớp & lịch             T     T     X     X     X     X(mình)
//	Điểm danh              T     X     –     –     S     X(mình)
//	Lộ trình & đánh giá    T     S     –     –     S     X(mình)
//	Học phí & công nợ      T     X     –     T     –     X(mình)
//	CRM & Sale             T     S     S     –     –     –
//	Báo cáo & Dashboard    T     S     X     X     –     –
//	Cấu hình hệ thống      T     –     –     –     –     –
func DanhSachVaiTroMacDinh() []VaiTro {
	gop := func(parts ...QuyenList) QuyenList {
		out := QuyenList{}
		for _, p := range parts {
			out = append(out, p...)
		}
		return out
	}

	return []VaiTro{
		{
			Ma: RoleAdmin, Ten: "Admin / Chủ trung tâm", HeThong: true,
			MoTa:  "Toàn quyền; cấu hình hệ thống, phân quyền, xem mọi báo cáo",
			Quyen: QuyenList{"*"},
		},
		{
			Ma: RoleQuanLy, Ten: "Quản lý / Vận hành", HeThong: true,
			MoTa: "Quản lý lớp, lịch, nhân sự, duyệt, theo dõi KPI",
			Quyen: gop(
				quyenSua(ModuleHocVien),
				quyenToanBo(ModuleLopLich),
				quyenXem(ModuleDiemDanh),
				quyenSua(ModuleLoTrinh),
				quyenXem(ModuleHocPhi),
				quyenSua(ModuleCRM),
				quyenSua(ModuleBaoCao),
			),
		},
		{
			Ma: RoleSale, Ten: "Sale / Tư vấn", HeThong: true,
			MoTa: "Quản lý lead, tư vấn, chốt, đặt lịch học thử",
			Quyen: gop(
				quyenXem(ModuleHocVien),
				quyenXem(ModuleLopLich),
				quyenSua(ModuleCRM),
				quyenXem(ModuleBaoCao),
			),
		},
		{
			Ma: RoleLeTanKeToan, Ten: "Lễ tân / Kế toán", HeThong: true,
			MoTa: "Ghi danh, thu phí, công nợ, hợp đồng",
			Quyen: gop(
				quyenSua(ModuleHocVien),
				quyenXem(ModuleLopLich),
				quyenToanBo(ModuleHocPhi),
				quyenXem(ModuleBaoCao),
			),
		},
		{
			Ma: RoleGiaoVien, Ten: "Giáo viên", HeThong: true,
			MoTa: "Xem lớp, điểm danh, nhập nhận xét/điểm, giao bài",
			Quyen: gop(
				quyenXem(ModuleHocVien),
				quyenXem(ModuleLopLich),
				quyenSua(ModuleDiemDanh),
				quyenSua(ModuleLoTrinh),
			),
		},
		{
			Ma: RolePhuHuynh, Ten: "Phụ huynh", HeThong: true,
			MoTa:  "Theo dõi tiến độ con, lịch, học phí, nhận thông báo, báo nghỉ (chỉ dữ liệu của con mình)",
			Quyen: QuyenList{}, // quyền của PH/HS xử lý bằng lọc dữ liệu theo quan hệ, không qua ma trận
		},
		{
			Ma: RoleHocSinh, Ten: "Học sinh", HeThong: true,
			MoTa:  "Xem lịch, bài tập, sản phẩm, tiến độ của mình",
			Quyen: QuyenList{},
		},
	}
}
