-- CSDL TruongHoc (công khai)
-- Sinh tự động bởi csdl/sinh/truonghoc.py, đừng sửa tay.
CREATE TABLE GiaoVien (
    MaGV VARCHAR(10) PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    GioiTinh VARCHAR(3) NOT NULL,
    NgaySinh DATE NOT NULL,
    Email VARCHAR(100),
    SoDienThoai VARCHAR(20),
    MaToTruong VARCHAR(10),
    CHECK (GioiTinh IN ('Nam', 'Nu')),
    FOREIGN KEY (MaToTruong) REFERENCES GiaoVien(MaGV)
);

CREATE TABLE Lop (
    MaLop VARCHAR(10) PRIMARY KEY,
    Khoi INT NOT NULL,
    MaGVCN VARCHAR(10),
    CHECK (Khoi BETWEEN 10 AND 12),
    FOREIGN KEY (MaGVCN) REFERENCES GiaoVien(MaGV)
);

CREATE TABLE HocSinh (
    MaHS VARCHAR(10) PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    GioiTinh VARCHAR(3) NOT NULL,
    NgaySinh DATE NOT NULL,
    MaLop VARCHAR(10) NOT NULL,
    Email VARCHAR(100),
    SoDienThoai VARCHAR(20),
    DiaChi VARCHAR(200) NOT NULL,
    CHECK (GioiTinh IN ('Nam', 'Nu')),
    FOREIGN KEY (MaLop) REFERENCES Lop(MaLop)
);

CREATE TABLE MonHoc (
    MaMon VARCHAR(10) PRIMARY KEY,
    TenMon VARCHAR(50) NOT NULL,
    SoTiet INT NOT NULL
);

CREATE TABLE Diem (
    MaHS VARCHAR(10),
    MaMon VARCHAR(10),
    HocKy INT,
    DiemSo DECIMAL(4,2) NOT NULL,
    PRIMARY KEY (MaHS, MaMon, HocKy),
    CHECK (HocKy IN (1, 2)),
    CHECK (DiemSo BETWEEN 0 AND 10),
    FOREIGN KEY (MaHS) REFERENCES HocSinh(MaHS),
    FOREIGN KEY (MaMon) REFERENCES MonHoc(MaMon)
);

CREATE TABLE CLB (
    MaCLB VARCHAR(10) PRIMARY KEY,
    TenCLB VARCHAR(100) NOT NULL
);

CREATE TABLE ThanhVienCLB (
    MaHS VARCHAR(10),
    MaCLB VARCHAR(10),
    NgayThamGia DATE NOT NULL,
    PRIMARY KEY (MaHS, MaCLB),
    FOREIGN KEY (MaHS) REFERENCES HocSinh(MaHS),
    FOREIGN KEY (MaCLB) REFERENCES CLB(MaCLB)
);

INSERT INTO GiaoVien (MaGV, HoTen, GioiTinh, NgaySinh, Email, SoDienThoai, MaToTruong) VALUES
('GV01', 'Nguyen Thi Lan', 'Nu', '1975-03-12', 'lan.nguyen@truong.edu.vn', '0912345678', NULL),
('GV02', 'Tran Van Hung', 'Nam', '1980-02-29', 'hungtv@truong.edu.vn', '0987 654 321', NULL),
('GV03', 'Le Thi Mai', 'Nu', '1988-11-20', 'mai.le@gmail.com', '0905111222', 'GV01'),
('GV04', 'Pham Minh Tuan', 'Nam', '1990-07-01', 'PhamMinhTuan@Yahoo.com', '0934 222 333', 'GV02'),
('GV05', 'Ton That Minh Khoa', 'Nam', '1985-12-31', 'khoa.ttm@truong.edu.vn', '0978123456', 'GV02'),
('GV06', 'Vu Ha', 'Nu', '1995-01-01', NULL, '0911000111', 'GV01'),
('GV07', 'Do Thi Thu Ha', 'Nu', '1992-05-15', 'thuha92@outlook.com', NULL, 'GV01'),
('GV08', 'HOANG VAN NAM', 'Nam', '1979-09-09', 'nam.hoang@truong.edu.vn', '0966 777 888', 'GV02');

INSERT INTO Lop (MaLop, Khoi, MaGVCN) VALUES
('10A1', 10, 'GV03'),
('10A2', 10, 'GV06'),
('11A1', 11, 'GV04'),
('11A2', 11, NULL),
('12A1', 12, 'GV05'),
('12A2', 12, 'GV08');

INSERT INTO HocSinh (MaHS, HoTen, GioiTinh, NgaySinh, MaLop, Email, SoDienThoai, DiaChi) VALUES
('HS01', 'Nguyen Van An', 'Nam', '2010-04-12', '10A1', 'an.nguyen@gmail.com', '0912000001', 'So 12 Tran Phu, Ha Dong, Ha Noi'),
('HS02', 'Tran Thi Binh', 'Nu', '2010-11-20', '10A1', 'BinhTran@Yahoo.com', '0987 000 002', 'So 5 Le Loi, Ngo Quyen, Hai Phong'),
('HS03', 'Le Hoang Cuong', 'Nam', '2010-01-01', '10A1', NULL, '0905000003', 'So 7 Quang Trung, Ha Dong, Ha Noi'),
('HS04', 'Pham Thu Dung', 'Nu', '2010-07-30', '10A2', 'dung.pham@gmail.com', NULL, 'So 21 Hai Ba Trung, Hoan Kiem, Ha Noi'),
('HS05', 'Ly Na', 'Nu', '2010-12-31', '10A2', 'lyna10@outlook.com', '0934 000 005', 'So 3 Ly Thuong Kiet, Tu Son, Bac Ninh'),
('HS06', 'Hoang Minh Duc', 'Nam', '2009-05-20', '11A1', 'hs06@truong.edu.vn', '0978000006', 'So 18 Nguyen Trai, Thanh Xuan, Ha Noi'),
('HS07', 'Nguyen Thi Ngoc Anh', 'Nu', '2009-11-21', '11A1', 'NgocAnh.Nguyen@GMAIL.com', '0911000007', 'So 9 Tran Phu, Ngo Quyen, Hai Phong'),
('HS08', 'Vu Quoc Viet', 'Nam', '2009-03-08', '11A1', NULL, NULL, 'So 44 Le Loi, Ha Dong, Ha Noi'),
('HS09', 'DANG THI HOA', 'Nu', '2009-09-02', '11A2', 'hoa.dang@gmail.com', '0966 000 009', 'So 2 Nguyen Trai, Tu Son, Bac Ninh'),
('HS10', 'Bui Gia Huy', 'Nam', '2008-02-29', '12A1', 'huybui08@outlook.com', '0912000010', 'So 15 Hai Ba Trung, Hoan Kiem, Ha Noi'),
('HS11', 'Do Khanh Linh', 'Nu', '2008-06-15', '12A1', 'linh.do@gmail.com', '0987000011', 'So 30 Quang Trung, Ngo Quyen, Hai Phong'),
('HS12', 'Ngo Van Son', 'Nam', '2007-10-10', '12A1', NULL, '0905 000 012', 'So 6 Ly Thuong Kiet, Thanh Xuan, Ha Noi');

INSERT INTO MonHoc (MaMon, TenMon, SoTiet) VALUES
('TOAN', 'Toan', 105),
('VAN', 'Ngu van', 105),
('ANH', 'Tieng Anh', 105),
('LY', 'Vat ly', 70),
('TIN', 'Tin hoc', 35);

INSERT INTO Diem (MaHS, MaMon, HocKy, DiemSo) VALUES
('HS01', 'TOAN', 1, 8.00),
('HS01', 'TOAN', 2, 9.50),
('HS01', 'VAN', 1, 6.50),
('HS01', 'ANH', 1, 7.25),
('HS02', 'TOAN', 1, 5.00),
('HS02', 'TOAN', 2, 4.75),
('HS02', 'VAN', 1, 8.00),
('HS03', 'TOAN', 1, 9.50),
('HS03', 'LY', 1, 6.50),
('HS04', 'TOAN', 1, 3.50),
('HS04', 'VAN', 1, 6.25),
('HS04', 'VAN', 2, 7.00),
('HS06', 'TOAN', 1, 10.00),
('HS06', 'LY', 1, 8.00),
('HS06', 'ANH', 1, 4.99),
('HS07', 'VAN', 1, 9.00),
('HS07', 'ANH', 1, 8.00),
('HS07', 'ANH', 2, 8.50),
('HS09', 'TOAN', 1, 6.50),
('HS09', 'LY', 2, 0.00),
('HS10', 'TOAN', 1, 7.75),
('HS10', 'VAN', 1, 5.00),
('HS11', 'TOAN', 1, 8.00),
('HS11', 'ANH', 1, 9.25),
('HS12', 'LY', 1, 5.50);

INSERT INTO CLB (MaCLB, TenCLB) VALUES
('CLB1', 'Bong da'),
('CLB2', 'Tieng Anh'),
('CLB3', 'Lap trinh'),
('CLB4', 'Co vua');

INSERT INTO ThanhVienCLB (MaHS, MaCLB, NgayThamGia) VALUES
('HS01', 'CLB1', '2025-09-05'),
('HS01', 'CLB3', '2025-11-01'),
('HS03', 'CLB1', '2025-09-05'),
('HS04', 'CLB2', '2025-10-31'),
('HS06', 'CLB1', '2024-11-20'),
('HS06', 'CLB3', '2024-12-31'),
('HS07', 'CLB2', '2025-01-01'),
('HS09', 'CLB2', '2025-11-20'),
('HS10', 'CLB3', '2024-02-29'),
('HS11', 'CLB2', '2023-10-01'),
('HS11', 'CLB3', '2025-09-01');
