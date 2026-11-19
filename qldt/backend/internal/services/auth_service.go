package services

import (
	"errors"

	"github.com/codedream/qldt-backend/internal/config"
	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/codedream/qldt-backend/internal/utils"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

var (
	ErrSaiThongTin      = errors.New("số điện thoại/email hoặc mật khẩu không đúng")
	ErrTaiKhoanTonTai   = errors.New("số điện thoại đã được sử dụng")
	ErrVaiTroKhongHopLe = errors.New("vai trò không hợp lệ")
	ErrSaiMatKhauCu     = errors.New("mật khẩu cũ không đúng")
)

type AuthService struct {
	db  *gorm.DB
	cfg *config.Config
}

func NewAuthService(db *gorm.DB, cfg *config.Config) *AuthService {
	return &AuthService{db: db, cfg: cfg}
}

// DangNhap xác thực theo sđt/email + mật khẩu, trả JWT.
func (s *AuthService) DangNhap(in dto.DangNhapInput) (*dto.TokenOutput, error) {
	var user models.NguoiDung
	err := s.db.Preload("VaiTros").
		Where("so_dien_thoai = ? OR email = ?", in.TaiKhoan, in.TaiKhoan).
		First(&user).Error
	if err != nil {
		return nil, ErrSaiThongTin
	}
	if !utils.KiemTraMatKhau(user.MatKhau, in.MatKhau) {
		return nil, ErrSaiThongTin
	}
	if user.TrangThai != models.UserStatusActive {
		return nil, errors.New("tài khoản đã bị khóa hoặc chưa kích hoạt")
	}
	return s.phatToken(&user)
}

// TaoNhanVien tạo tài khoản nhân viên với các vai trò chỉ định.
func (s *AuthService) TaoNhanVien(in dto.TaoNhanVienInput) (*models.NguoiDung, error) {
	var dem int64
	s.db.Model(&models.NguoiDung{}).Where("so_dien_thoai = ?", in.SoDienThoai).Count(&dem)
	if dem > 0 {
		return nil, ErrTaiKhoanTonTai
	}

	var vaiTros []models.VaiTro
	if err := s.db.Where("ma IN ?", in.VaiTros).Find(&vaiTros).Error; err != nil {
		return nil, err
	}
	if len(vaiTros) != len(in.VaiTros) {
		return nil, ErrVaiTroKhongHopLe
	}

	hash, err := utils.HashMatKhau(in.MatKhau)
	if err != nil {
		return nil, err
	}

	user := models.NguoiDung{
		HoTen:       in.HoTen,
		SoDienThoai: in.SoDienThoai,
		Email:       in.Email,
		MatKhau:     hash,
		TrangThai:   models.UserStatusActive,
		VaiTros:     vaiTros,
	}
	if err := s.db.Create(&user).Error; err != nil {
		return nil, err
	}
	return &user, nil
}

// DoiMatKhau cho người dùng tự đổi mật khẩu.
func (s *AuthService) DoiMatKhau(userID uuid.UUID, in dto.DoiMatKhauInput) error {
	var user models.NguoiDung
	if err := s.db.First(&user, "id = ?", userID).Error; err != nil {
		return err
	}
	if !utils.KiemTraMatKhau(user.MatKhau, in.MatKhauCu) {
		return ErrSaiMatKhauCu
	}
	hash, err := utils.HashMatKhau(in.MatKhauMoi)
	if err != nil {
		return err
	}
	return s.db.Model(&user).Update("mat_khau", hash).Error
}

// DanhSachNhanVien liệt kê người dùng nội bộ, tùy chọn lọc theo mã vai trò.
func (s *AuthService) DanhSachNhanVien(vaiTro string) ([]models.NguoiDung, error) {
	tx := s.db.Preload("VaiTros").
		Where("trang_thai = ?", models.UserStatusActive)
	if vaiTro != "" {
		tx = tx.Where("id IN (?)",
			s.db.Table("nguoidung_vaitro nv").
				Select("nv.nguoi_dung_id").
				Joins("JOIN vai_tro vt ON vt.id = nv.vai_tro_id").
				Where("vt.ma = ?", vaiTro),
		)
	}
	var ds []models.NguoiDung
	err := tx.Order("ho_ten ASC").Find(&ds).Error
	return ds, err
}

// GiaoVienChiTiet — thông tin giáo viên kèm số lớp đang phụ trách.
type GiaoVienChiTiet struct {
	ID           string  `json:"id"`
	HoTen        string  `json:"ho_ten"`
	SoDienThoai  string  `json:"so_dien_thoai"`
	Email        string  `json:"email"`
	TrangThai    string  `json:"trang_thai"`
	LuongMoiBuoi float64 `json:"luong_moi_buoi"`
	SoLopDangDay int64   `json:"so_lop_dang_day"`
}

// TaoGiaoVien tạo tài khoản giáo viên (vai trò giao_vien) + đơn giá/buổi.
func (s *AuthService) TaoGiaoVien(in dto.TaoGiaoVienInput) (*models.NguoiDung, error) {
	var dem int64
	s.db.Model(&models.NguoiDung{}).Where("so_dien_thoai = ?", in.SoDienThoai).Count(&dem)
	if dem > 0 {
		return nil, ErrTaiKhoanTonTai
	}
	var vt models.VaiTro
	if err := s.db.Where("ma = ?", models.RoleGiaoVien).First(&vt).Error; err != nil {
		return nil, err
	}
	hash, err := utils.HashMatKhau(in.MatKhau)
	if err != nil {
		return nil, err
	}
	u := models.NguoiDung{
		HoTen: in.HoTen, SoDienThoai: in.SoDienThoai, Email: in.Email,
		MatKhau: hash, TrangThai: models.UserStatusActive,
		LuongMoiBuoi: in.LuongMoiBuoi,
		VaiTros:      []models.VaiTro{vt},
	}
	if err := s.db.Create(&u).Error; err != nil {
		return nil, err
	}
	return &u, nil
}

// CapNhatGiaoVien cập nhật thông tin giáo viên.
func (s *AuthService) CapNhatGiaoVien(id uuid.UUID, in dto.CapNhatGiaoVienInput) error {
	updates := map[string]interface{}{}
	if in.HoTen != nil {
		updates["ho_ten"] = *in.HoTen
	}
	if in.SoDienThoai != nil {
		updates["so_dien_thoai"] = *in.SoDienThoai
	}
	if in.Email != nil {
		updates["email"] = *in.Email
	}
	if in.TrangThai != nil {
		updates["trang_thai"] = *in.TrangThai
	}
	if in.LuongMoiBuoi != nil {
		updates["luong_moi_buoi"] = *in.LuongMoiBuoi
	}
	if in.MatKhauMoi != nil && *in.MatKhauMoi != "" {
		hash, err := utils.HashMatKhau(*in.MatKhauMoi)
		if err != nil {
			return err
		}
		updates["mat_khau"] = hash
	}
	if len(updates) == 0 {
		return nil
	}
	return s.db.Model(&models.NguoiDung{}).Where("id = ?", id).Updates(updates).Error
}

// XoaGiaoVien xóa mềm tài khoản giáo viên.
func (s *AuthService) XoaGiaoVien(id uuid.UUID) error {
	res := s.db.Delete(&models.NguoiDung{}, "id = ?", id)
	if res.Error != nil {
		return res.Error
	}
	if res.RowsAffected == 0 {
		return ErrKhongTimThay
	}
	return nil
}

// DanhSachGiaoVienChiTiet trả về thư mục giáo viên + số lớp đang dạy.
func (s *AuthService) DanhSachGiaoVienChiTiet() ([]GiaoVienChiTiet, error) {
	var ds []GiaoVienChiTiet
	err := s.db.Raw(`
		SELECT nd.id, nd.ho_ten, nd.so_dien_thoai, nd.email, nd.trang_thai, nd.luong_moi_buoi,
			(SELECT COUNT(*) FROM lop_hoc lh
			 WHERE lh.giao_vien_id = nd.id AND lh.deleted_at IS NULL
			   AND lh.trang_thai IN ('dang_hoc','sap_mo')) AS so_lop_dang_day
		FROM nguoi_dung nd
		JOIN nguoidung_vaitro nv ON nv.nguoi_dung_id = nd.id
		JOIN vai_tro vt ON vt.id = nv.vai_tro_id
		WHERE vt.ma = ? AND nd.deleted_at IS NULL
		ORDER BY nd.ho_ten ASC`, models.RoleGiaoVien).Scan(&ds).Error
	return ds, err
}

func (s *AuthService) phatToken(user *models.NguoiDung) (*dto.TokenOutput, error) {
	vaiTros := make([]string, 0, len(user.VaiTros))
	for _, vt := range user.VaiTros {
		vaiTros = append(vaiTros, vt.Ma)
	}
	token, err := utils.TaoToken(s.cfg.JWTSecret, user.ID, vaiTros, s.cfg.JWTExpire())
	if err != nil {
		return nil, err
	}
	return &dto.TokenOutput{
		AccessToken: token,
		TokenType:   "Bearer",
		ExpiresIn:   int64(s.cfg.JWTExpire().Seconds()),
		User:        user,
	}, nil
}
