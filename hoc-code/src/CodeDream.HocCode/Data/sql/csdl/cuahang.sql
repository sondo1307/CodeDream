-- CSDL CuaHang (cong khai) - cua hang do choi mo hinh, giong tinh than classicmodels
-- Sinh boi csdl/sinh/cuahang.py - KHONG sua tay.
CREATE TABLE VanPhong (
    MaVP VARCHAR(5) PRIMARY KEY,
    ThanhPho VARCHAR(50) NOT NULL,
    QuocGia VARCHAR(50) NOT NULL,
    DienThoai VARCHAR(20)
);

CREATE TABLE NhanVien (
    MaNV INT PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    ChucVu VARCHAR(50) NOT NULL,
    MaVP VARCHAR(5) NOT NULL,
    MaQuanLy INT,
    NgayVaoLam DATE NOT NULL,
    Luong INT NOT NULL,
    FOREIGN KEY (MaVP) REFERENCES VanPhong(MaVP),
    FOREIGN KEY (MaQuanLy) REFERENCES NhanVien(MaNV)
);

CREATE TABLE KhachHang (
    MaKH INT PRIMARY KEY,
    TenKH VARCHAR(100) NOT NULL,
    NguoiLienHe VARCHAR(100),
    DienThoai VARCHAR(20),
    ThanhPho VARCHAR(50) NOT NULL,
    QuocGia VARCHAR(50) NOT NULL,
    MaNVPhuTrach INT,
    HanMucTinDung DECIMAL(10,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (MaNVPhuTrach) REFERENCES NhanVien(MaNV)
);

CREATE TABLE DongSanPham (
    MaDong INT PRIMARY KEY,
    TenDong VARCHAR(50) NOT NULL,
    MoTa VARCHAR(255)
);

CREATE TABLE SanPham (
    MaSP VARCHAR(10) PRIMARY KEY,
    TenSP VARCHAR(100) NOT NULL,
    MaDong INT NOT NULL,
    NhaCungCap VARCHAR(100),
    SoLuongTon INT NOT NULL,
    GiaNhap DECIMAL(10,2) NOT NULL,
    GiaBan DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (MaDong) REFERENCES DongSanPham(MaDong)
);

CREATE TABLE DonHang (
    MaDH INT PRIMARY KEY,
    NgayDat DATE NOT NULL,
    NgayCanGiao DATE NOT NULL,
    NgayGiao DATE,
    TrangThai VARCHAR(20) NOT NULL,
    GhiChu VARCHAR(255),
    MaKH INT NOT NULL,
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

CREATE TABLE ChiTietDonHang (
    MaDH INT,
    MaSP VARCHAR(10),
    SoLuong INT NOT NULL,
    DonGia DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (MaDH, MaSP),
    FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

CREATE TABLE ThanhToan (
    MaKH INT,
    MaThanhToan VARCHAR(20),
    NgayThanhToan DATE NOT NULL,
    SoTien DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (MaKH, MaThanhToan),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

INSERT INTO VanPhong (MaVP, ThanhPho, QuocGia, DienThoai) VALUES
('HN', 'Ha Noi', 'Viet Nam', '024 3826 1111'),
('HCM', 'TP Ho Chi Minh', 'Viet Nam', '028 3822 2222'),
('DN', 'Da Nang', 'Viet Nam', '0236 382 3333'),
('SG', 'Singapore', 'Singapore', '+65 6123 4444'),
('TK', 'Tokyo', 'Nhat Ban', NULL);

INSERT INTO NhanVien (MaNV, HoTen, Email, ChucVu, MaVP, MaQuanLy, NgayVaoLam, Luong) VALUES
(1001, 'Nguyen Van Hung', 'hung.nv@cuahang.vn', 'Giam doc', 'HN', NULL, '2015-03-01', 60000000),
(1002, 'Tran Thi Lan', 'lan.tt@cuahang.vn', 'Pho giam doc kinh doanh', 'HN', 1001, '2016-07-15', 40000000),
(1003, 'Le Van Minh', 'minh.lv@cuahang.vn', 'Pho giam doc tai chinh', 'HCM', 1001, '2017-01-10', 38000000),
(1004, 'Pham Quoc Bao', 'bao.pq@cuahang.vn', 'Truong phong kinh doanh', 'HN', 1002, '2018-05-20', 25000000),
(1005, 'Hoang Thi Mai', 'mai.ht@cuahang.vn', 'Truong phong kinh doanh', 'HCM', 1002, '2019-02-11', 25000000),
(1006, 'Vu Duc Anh', 'anh.vd@cuahang.vn', 'Nhan vien kinh doanh', 'HN', 1004, '2021-09-01', 12000000),
(1007, 'Do Thi Thu', 'thu.dt@cuahang.vn', 'Nhan vien kinh doanh', 'HN', 1004, '2022-03-14', 11000000),
(1008, 'Bui Van Long', 'long.bv@cuahang.vn', 'Nhan vien kinh doanh', 'HCM', 1005, '2020-11-23', 13500000),
(1009, 'Ngo Thi Hoa', 'hoa.nt@cuahang.vn', 'Nhan vien kinh doanh', 'DN', 1005, '2023-06-05', 10000000),
(1010, 'Dang Minh Tuan', 'tuan.dm@cuahang.vn', 'Nhan vien kinh doanh', 'SG', 1002, '2024-08-19', 13500000),
(1011, 'Ly Thi Kim', NULL, 'Ke toan', 'HCM', 1003, '2024-02-29', 15000000);

INSERT INTO KhachHang (MaKH, TenKH, NguoiLienHe, DienThoai, ThanhPho, QuocGia, MaNVPhuTrach, HanMucTinDung) VALUES
(1, 'Do choi Tuoi Tho', 'Nguyen Thi Hanh', '0912345678', 'Ha Noi', 'Viet Nam', 1006, 50000000.00),
(2, 'Shop Mo Hinh 3D', 'Tran Van Khoa', '0987654321', 'Ha Noi', 'Viet Nam', 1006, 30000000.00),
(3, 'Sieu thi Be Ngoan', 'Le Thi Ngoc', '0903111222', 'TP Ho Chi Minh', 'Viet Nam', 1008, 80000000.00),
(4, 'Nha sach Phuong Nam', 'Pham Van Duc', '0283899888', 'TP Ho Chi Minh', 'Viet Nam', 1008, 45000000.00),
(5, 'Cua hang Dong Xanh', 'Vo Thi Thao', NULL, 'Da Nang', 'Viet Nam', 1009, 20000000.00),
(6, 'Hobby Corner', 'Lim Wei Ming', '+65 9123 4567', 'Singapore', 'Singapore', 1010, 60000000.00),
(7, 'Kids Planet', 'Tan Mei Ling', '+65 8234 5678', 'Singapore', 'Singapore', 1010, 35000000.00),
(8, 'Mo hinh Hai Phong', 'Bui Quang Huy', '0225 3888 999', 'Hai Phong', 'Viet Nam', 1007, 25000000.00),
(9, 'Tokyo Toy Box', 'Sato Kenji', '+81 90 1234 5678', 'Tokyo', 'Nhat Ban', NULL, 0.00),
(10, 'Do choi Go Viet', NULL, '0934567890', 'Hue', 'Viet Nam', 1009, 15000000.00),
(11, 'Board Game Cafe', 'Dang Thu Trang', '0977888999', 'Ha Noi', 'Viet Nam', 1007, 50000000.00),
(12, 'Cua hang Ban Mai', 'Ho Van Tam', '0911222333', 'Can Tho', 'Viet Nam', NULL, 0.00);

INSERT INTO DongSanPham (MaDong, TenDong, MoTa) VALUES
(1, 'Xe mo hinh', 'Mo hinh o to, xe may, xe buyt ti le 1:12 den 1:64'),
(2, 'May bay mo hinh', 'May bay dan dung, truc thang, ti le 1:72 den 1:400'),
(3, 'Tau thuyen mo hinh', 'Tau thuy, thuyen buom trung bay'),
(4, 'Do choi lap rap', 'Bo lap rap tu cac manh nho'),
(5, 'Board game', 'Tro choi ban co cho nhom ban'),
(6, 'Do choi go', NULL);

INSERT INTO SanPham (MaSP, TenSP, MaDong, NhaCungCap, SoLuongTon, GiaNhap, GiaBan) VALUES
('XM01', 'Xe Vinfast Lux A 1:18', 1, 'Mo Hinh Viet', 35, 450000.00, 690000.00),
('XM02', 'Xe Honda Cub 1:12', 1, 'Mo Hinh Viet', 50, 180000.00, 290000.00),
('XM03', 'Xe Ferrari F40 1:24', 1, 'Bburago', 12, 320000.00, 520000.00),
('XM04', 'Xe buyt Hai Phong 1:43', 1, NULL, 0, 150000.00, 250000.00),
('MB01', 'May bay Boeing 787 1:200', 2, 'Sky Model', 20, 600000.00, 950000.00),
('MB02', 'May bay Airbus A321 1:400', 2, 'Sky Model', 40, 220000.00, 350000.00),
('MB03', 'Truc thang UH-1 1:72', 2, 'Sky Model', 8, 400000.00, 520000.00),
('TT01', 'Tau Titanic 1:700', 3, 'Hai Au', 15, 280000.00, 450000.00),
('TT02', 'Thuyen buom Mayflower 1:100', 3, 'Hai Au', 6, 750000.00, 1200000.00),
('LR01', 'Bo lap rap Chua Mot Cot', 4, 'Tre Sang Tao', 60, 90000.00, 150000.00),
('LR02', 'Bo lap rap Robot Bien Hinh', 4, 'Tre Sang Tao', 25, 210000.00, 350000.00),
('LR03', 'Bo lap rap Xe cuu hoa', 4, 'Tre Sang Tao', 30, 120000.00, 190000.00),
('BG01', 'Co ty phu Viet Nam', 5, 'Board Game VN', 45, 85000.00, 150000.00),
('BG02', 'Ma soi phien ban Viet', 5, 'Board Game VN', 70, 45000.00, 85000.00),
('BG03', 'Co tuong go cao cap', 5, NULL, 10, 300000.00, 450000.00);

INSERT INTO DonHang (MaDH, NgayDat, NgayCanGiao, NgayGiao, TrangThai, GhiChu, MaKH) VALUES
(101, '2023-02-14', '2023-02-21', '2023-02-18', 'Da giao', NULL, 1),
(102, '2023-05-03', '2023-05-10', '2023-05-12', 'Da giao', 'Giao tre do thieu hang', 3),
(103, '2023-08-21', '2023-08-28', '2023-08-25', 'Da giao', NULL, 6),
(104, '2023-12-30', '2024-01-06', '2024-01-05', 'Da giao', NULL, 2),
(105, '2024-02-29', '2024-03-07', '2024-03-04', 'Da giao', NULL, 1),
(106, '2024-06-10', '2024-06-17', NULL, 'Da huy', 'Khach doi y', 5),
(107, '2024-09-02', '2024-09-09', '2024-09-09', 'Da giao', NULL, 4),
(108, '2024-12-15', '2024-12-22', '2024-12-20', 'Da giao', NULL, 7),
(109, '2025-03-08', '2025-03-15', '2025-03-14', 'Da giao', NULL, 8),
(110, '2025-07-19', '2025-07-26', '2025-07-30', 'Da giao', 'Giao tre do mua bao', 3),
(111, '2025-10-28', '2025-11-04', NULL, 'Tam giu', 'Cho khach chuyen khoan', 11),
(112, '2025-11-15', '2025-11-22', NULL, 'Dang xu ly', NULL, 6),
(113, '2025-11-18', '2025-11-25', NULL, 'Dang xu ly', NULL, 1);

INSERT INTO ChiTietDonHang (MaDH, MaSP, SoLuong, DonGia) VALUES
(101, 'XM01', 2, 690000.00),
(101, 'BG01', 5, 150000.00),
(102, 'MB01', 3, 950000.00),
(102, 'MB02', 10, 340000.00),
(102, 'TT01', 4, 450000.00),
(103, 'LR02', 6, 350000.00),
(103, 'XM03', 2, 500000.00),
(104, 'BG02', 20, 85000.00),
(104, 'BG01', 10, 145000.00),
(105, 'XM02', 4, 290000.00),
(106, 'TT02', 1, 1200000.00),
(107, 'LR01', 15, 150000.00),
(107, 'LR03', 10, 190000.00),
(108, 'XM01', 3, 680000.00),
(108, 'MB01', 1, 950000.00),
(109, 'BG01', 8, 150000.00),
(109, 'BG02', 8, 85000.00),
(110, 'TT01', 5, 440000.00),
(110, 'XM02', 10, 290000.00),
(111, 'LR02', 12, 350000.00),
(112, 'MB02', 6, 350000.00),
(112, 'XM03', 1, 520000.00),
(113, 'BG02', 2, 85000.00);

INSERT INTO ThanhToan (MaKH, MaThanhToan, NgayThanhToan, SoTien) VALUES
(1, 'CK100101', '2023-02-25', 2130000.00),
(1, 'CK100102', '2024-03-10', 1160000.00),
(3, 'CK300101', '2023-05-20', 8050000.00),
(3, 'TM300102', '2025-08-05', 3000000.00),
(6, 'CK600101', '2023-09-01', 3100000.00),
(2, 'CK200101', '2024-01-01', 3150000.00),
(4, 'CK400101', '2024-09-15', 4150000.00),
(7, 'CK700101', '2024-12-31', 2990000.00),
(11, 'CK110001', '2025-10-30', 2000000.00);
