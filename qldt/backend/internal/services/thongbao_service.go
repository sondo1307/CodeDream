package services

import (
	"encoding/json"
	"log"
	"time"

	"github.com/codedream/qldt-backend/internal/dto"
	"github.com/codedream/qldt-backend/internal/models"
	"github.com/google/uuid"
	"gorm.io/gorm"
)

type ThongBaoService struct {
	db *gorm.DB
}

func NewThongBaoService(db *gorm.DB) *ThongBaoService {
	return &ThongBaoService{db: db}
}

// Gui tạo thông báo cho một người dùng và đẩy push FCM (giai đoạn đầu: stub log).
func (s *ThongBaoService) Gui(nguoiNhanID uuid.UUID, loai, tieuDe, noiDung string, duLieu map[string]interface{}) (*models.ThongBao, error) {
	payload := "{}"
	if duLieu != nil {
		if b, err := json.Marshal(duLieu); err == nil {
			payload = string(b)
		}
	}
	tb := models.ThongBao{
		NguoiNhanID: nguoiNhanID,
		Loai:        loai,
		TieuDe:      tieuDe,
		NoiDung:     noiDung,
		TrangThai:   models.TBChuaDoc,
		DuLieu:      payload,
	}
	if err := s.db.Create(&tb).Error; err != nil {
		return nil, err
	}
	s.pushFCM(nguoiNhanID, tieuDe, noiDung, payload)
	return &tb, nil
}

// GuiChoPhuHuynhCuaHocVien gửi thông báo tới mọi tài khoản phụ huynh của học viên.
// Dùng cho tự động báo PH khi học sinh vắng (FR-DD-03) và nhắc phí (FR-TC-04).
func (s *ThongBaoService) GuiChoPhuHuynhCuaHocVien(hocVienID uuid.UUID, loai, tieuDe, noiDung string, duLieu map[string]interface{}) int {
	var userIDs []uuid.UUID
	s.db.Table("phu_huynh ph").
		Select("ph.user_id").
		Joins("JOIN hocvien_phuhuynh hp ON hp.phu_huynh_id = ph.id").
		Where("hp.hoc_vien_id = ? AND ph.user_id IS NOT NULL AND ph.deleted_at IS NULL", hocVienID).
		Scan(&userIDs)

	// Nếu học viên có tài khoản riêng, gửi luôn cho em.
	var hv models.HocVien
	if err := s.db.Select("user_id").First(&hv, "id = ?", hocVienID).Error; err == nil && hv.UserID != nil {
		userIDs = append(userIDs, *hv.UserID)
	}

	dem := 0
	for _, uid := range userIDs {
		if _, err := s.Gui(uid, loai, tieuDe, noiDung, duLieu); err == nil {
			dem++
		}
	}
	return dem
}

// DanhSachCuaToi liệt kê thông báo của người dùng hiện tại.
func (s *ThongBaoService) DanhSachCuaToi(userID uuid.UUID, p dto.PhanTrang) ([]models.ThongBao, int64, error) {
	_, kichThuoc, offset := p.Chuan()
	tx := s.db.Model(&models.ThongBao{}).Where("nguoi_nhan_id = ?", userID)
	var tong int64
	tx.Count(&tong)
	var ds []models.ThongBao
	err := tx.Order("created_at DESC").Limit(kichThuoc).Offset(offset).Find(&ds).Error
	return ds, tong, err
}

// DemChuaDoc đếm số thông báo chưa đọc.
func (s *ThongBaoService) DemChuaDoc(userID uuid.UUID) int64 {
	var n int64
	s.db.Model(&models.ThongBao{}).
		Where("nguoi_nhan_id = ? AND trang_thai = ?", userID, models.TBChuaDoc).Count(&n)
	return n
}

// DanhDauDaDoc đánh dấu một thông báo đã đọc.
func (s *ThongBaoService) DanhDauDaDoc(userID, tbID uuid.UUID) error {
	now := time.Now()
	return s.db.Model(&models.ThongBao{}).
		Where("id = ? AND nguoi_nhan_id = ?", tbID, userID).
		Updates(map[string]interface{}{"trang_thai": models.TBDaDoc, "ngay_doc": now}).Error
}

// DanhDauTatCaDaDoc đánh dấu tất cả đã đọc.
func (s *ThongBaoService) DanhDauTatCaDaDoc(userID uuid.UUID) error {
	return s.db.Model(&models.ThongBao{}).
		Where("nguoi_nhan_id = ? AND trang_thai = ?", userID, models.TBChuaDoc).
		Updates(map[string]interface{}{"trang_thai": models.TBDaDoc, "ngay_doc": time.Now()}).Error
}

// DangKyThietBi lưu/cập nhật token FCM của thiết bị người dùng.
func (s *ThongBaoService) DangKyThietBi(userID uuid.UUID, token, nenTang string) error {
	tb := models.ThietBi{NguoiDungID: userID, FCMToken: token, NenTang: nenTang}
	// Upsert theo fcm_token.
	return s.db.Where("fcm_token = ?", token).
		Assign(models.ThietBi{NguoiDungID: userID, NenTang: nenTang}).
		FirstOrCreate(&tb).Error
}

// pushFCM — stub đẩy push qua Firebase Cloud Messaging.
// Giai đoạn đầu chỉ ghi log; sẽ thay bằng FCM Admin SDK khi có service account.
func (s *ThongBaoService) pushFCM(userID uuid.UUID, tieuDe, noiDung, payload string) {
	var tokens []string
	s.db.Model(&models.ThietBi{}).Where("nguoi_dung_id = ?", userID).Pluck("fcm_token", &tokens)
	if len(tokens) == 0 {
		return
	}
	// TODO(Giai đoạn 1): gọi FCM Admin SDK gửi tới tokens.
	log.Printf("[FCM stub] -> user=%s | %s: %s | tokens=%d", userID, tieuDe, noiDung, len(tokens))
}
