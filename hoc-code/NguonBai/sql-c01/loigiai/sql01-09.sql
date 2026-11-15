DROP TABLE ChiTietMuon;
DROP TABLE PhieuMuon;

CREATE TABLE PhieuMuon (
    MaPhieu INT PRIMARY KEY,
    MaDG INT NOT NULL,
    NgayMuon DATE NOT NULL,
    NgayHenTra DATE NOT NULL,
    NgayTra DATE,
    FOREIGN KEY (MaDG) REFERENCES DocGia(MaDG)
);

CREATE TABLE ChiTietMuon (
    MaPhieu INT,
    MaSach VARCHAR(10),
    SoLuong INT NOT NULL DEFAULT 1,
    PRIMARY KEY (MaPhieu, MaSach),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuMuon(MaPhieu),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);
