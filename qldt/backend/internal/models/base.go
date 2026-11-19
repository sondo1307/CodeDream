package models

import (
	"time"

	"github.com/google/uuid"
	"gorm.io/gorm"
)

// Base là model gốc cho mọi bảng: khóa chính UUID + mốc thời gian + xóa mềm.
// Mọi bảng đều có created_at, updated_at theo yêu cầu mục 6 của SRS.
type Base struct {
	ID        uuid.UUID      `gorm:"type:uuid;primaryKey" json:"id"`
	CreatedAt time.Time      `json:"created_at"`
	UpdatedAt time.Time      `json:"updated_at"`
	DeletedAt gorm.DeletedAt `gorm:"index" json:"-"`
}

// BeforeCreate tự sinh UUID v4 nếu chưa có.
func (b *Base) BeforeCreate(tx *gorm.DB) error {
	if b.ID == uuid.Nil {
		b.ID = uuid.New()
	}
	return nil
}
