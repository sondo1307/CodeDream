CREATE TABLE KhachHang (
    MaKH INT PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    DienThoai VARCHAR(20)
);

CREATE TABLE LoaiPhong (
    MaLoai INT PRIMARY KEY,
    TenLoai VARCHAR(50) NOT NULL,
    GiaMotDem DECIMAL(10,2) NOT NULL
);

CREATE TABLE Phong (
    MaPhong VARCHAR(10) PRIMARY KEY,
    Tang INT,
    MaLoai INT NOT NULL,
    FOREIGN KEY (MaLoai) REFERENCES LoaiPhong(MaLoai)
);

CREATE TABLE DonDatPhong (
    MaDon INT PRIMARY KEY,
    MaKH INT NOT NULL,
    NgayDen DATE NOT NULL,
    NgayDi DATE NOT NULL,
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

CREATE TABLE ChiTietDat (
    MaDon INT,
    MaPhong VARCHAR(10),
    PRIMARY KEY (MaDon, MaPhong),
    FOREIGN KEY (MaDon) REFERENCES DonDatPhong(MaDon) ON DELETE CASCADE,
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);

CREATE TABLE ThanhToan (
    MaDon INT,
    LanThu INT,
    SoTien DECIMAL(12,2) NOT NULL,
    NgayTT DATE,
    PRIMARY KEY (MaDon, LanThu),
    FOREIGN KEY (MaDon) REFERENCES DonDatPhong(MaDon) ON DELETE CASCADE
);
