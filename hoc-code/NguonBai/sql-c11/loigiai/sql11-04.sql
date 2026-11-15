CREATE TABLE Phong (
    MaPhong VARCHAR(10) PRIMARY KEY,
    Tang INT
);

CREATE TABLE DonDatPhong (
    MaDon INT PRIMARY KEY,
    NgayDat DATE NOT NULL
);

CREATE TABLE ChiTietDat (
    MaDon INT,
    MaPhong VARCHAR(10),
    SoDem INT NOT NULL,
    PRIMARY KEY (MaDon, MaPhong),
    FOREIGN KEY (MaDon) REFERENCES DonDatPhong(MaDon),
    FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong)
);
