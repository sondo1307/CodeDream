package models

import (
	"database/sql/driver"
	"encoding/json"
	"errors"
)

// KhungLich — một khung giờ lặp theo tuần của lớp (SRS FR-LH-02).
// Thu = 1 (Thứ 2) ... 7 (Chủ nhật), theo quy ước ISO (Mon=1).
type KhungLich struct {
	Thu        int    `json:"thu"`          // 1..7 (2=Thứ Hai ... 8? ) dùng 1=Mon..7=Sun
	GioBatDau  string `json:"gio_bat_dau"`  // "18:00"
	GioKetThuc string `json:"gio_ket_thuc"` // "19:30"
}

// LichLopList — danh sách khung giờ lặp, lưu jsonb.
type LichLopList []KhungLich

func (l LichLopList) Value() (driver.Value, error) {
	return json.Marshal(l)
}

func (l *LichLopList) Scan(value interface{}) error {
	if value == nil {
		*l = LichLopList{}
		return nil
	}
	var b []byte
	switch v := value.(type) {
	case []byte:
		b = v
	case string:
		b = []byte(v)
	default:
		return errors.New("không đọc được LichLopList: kiểu dữ liệu không hợp lệ")
	}
	return json.Unmarshal(b, l)
}
