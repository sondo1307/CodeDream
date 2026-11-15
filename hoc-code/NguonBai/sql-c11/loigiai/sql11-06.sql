CREATE TABLE BanSao (
    MaSach VARCHAR(10),
    SoThuTu INT,
    TinhTrang VARCHAR(50),
    PRIMARY KEY (MaSach, SoThuTu),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach) ON DELETE CASCADE
);
