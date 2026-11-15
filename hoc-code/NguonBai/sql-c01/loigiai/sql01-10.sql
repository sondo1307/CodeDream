CREATE TABLE TheLoai (
    MaTL INT PRIMARY KEY,
    TenTL VARCHAR(50) NOT NULL
);

CREATE TABLE DocGia (
    MaDG INT PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    Lop VARCHAR(20),
    Email VARCHAR(100)
);

CREATE TABLE Sach (
    MaSach VARCHAR(10) PRIMARY KEY,
    TenSach VARCHAR(200) NOT NULL,
    TacGia VARCHAR(100),
    NamXuatBan INT,
    SoLuong INT,
    Gia DECIMAL(10,2),
    MaTL INT,
    FOREIGN KEY (MaTL) REFERENCES TheLoai(MaTL)
);

CREATE TABLE PhieuMuon (
    MaPhieu INT PRIMARY KEY,
    MaDG INT,
    NgayMuon DATE,
    NgayTra DATE,
    FOREIGN KEY (MaDG) REFERENCES DocGia(MaDG)
);

CREATE TABLE ChiTietMuon (
    MaPhieu INT,
    MaSach VARCHAR(10),
    PRIMARY KEY (MaPhieu, MaSach),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuMuon(MaPhieu),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);
