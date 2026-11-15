CREATE TABLE LoaiPhong (
    MaLoai INT PRIMARY KEY,
    TenLoai VARCHAR(50) NOT NULL
);

CREATE TABLE Phong (
    MaPhong VARCHAR(10) PRIMARY KEY,
    Tang INT,
    MaLoai INT NOT NULL,
    FOREIGN KEY (MaLoai) REFERENCES LoaiPhong(MaLoai)
);
