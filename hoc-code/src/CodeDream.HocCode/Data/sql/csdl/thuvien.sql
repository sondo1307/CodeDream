-- CSDL ThuVien đúng như giáo trình (00_Gioi_thieu_CSDL_ThuVien)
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
INSERT INTO TheLoai (MaTL, TenTL) VALUES
(1, 'Van hoc'), (2, 'Khoa hoc'), (3, 'Thieu nhi'), (4, 'Lich su');
 
INSERT INTO DocGia (MaDG, HoTen, Lop, Email) VALUES
(1, 'Nguyen Van An',  '11A1', 'an@email.com'),
(2, 'Tran Thi Binh',  '11A2', 'binh@email.com'),
(3, 'Le Hoang Cuong', '12A1', 'cuong@email.com'),
(4, 'Pham Thu Dung',  '12A3', 'dung@email.com');
 
INSERT INTO Sach (MaSach, TenSach, TacGia, NamXuatBan, SoLuong, Gia, MaTL) VALUES
('S01', 'De Men phieu luu ky',    'To Hoai',         2005, 10,  45000, 1),
('S02', 'Tay Du Ky',              'Ngo Thua An',     2010,  5, 120000, 1),
('S03', 'Vu tru trong vo hat de', 'Stephen Hawking', 2018,  3, 150000, 2),
('S04', 'Luoc su thoi gian',      'Stephen Hawking', 2015,  4, 135000, 2),
('S05', 'Doraemon tap 1',         'Fujiko F. Fujio', 2008, 20,  18000, 3),
('S06', 'Dai Viet su ky',         'Le Van Huu',      2012,  2,  90000, 4),
('S07', 'Hoang tu be',            'Saint-Exupery',   2016,  8,  55000, 1);
 
INSERT INTO PhieuMuon (MaPhieu, MaDG, NgayMuon, NgayTra) VALUES
(101, 1, '2025-09-01', '2025-09-10'),
(102, 2, '2025-09-03', '2025-09-15'),
(103, 1, '2025-09-20', NULL),
(104, 3, '2025-09-22', '2025-09-29');
 
INSERT INTO ChiTietMuon (MaPhieu, MaSach) VALUES
(101, 'S01'), (101, 'S05'),
(102, 'S03'),
(103, 'S02'), (103, 'S04'),
(104, 'S05'), (104, 'S07');
