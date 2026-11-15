-- CSDL phang: bang chua chuan hoa (Buoi 16-18). Ban cong khai: moi FD deu dung.
CREATE TABLE PhieuMuonPhang (
    MaPhieu  INT          NOT NULL,
    NgayMuon DATE         NOT NULL,
    MaDG     INT          NOT NULL,
    HoTen    VARCHAR(100) NOT NULL,
    Lop      VARCHAR(20),
    MaSach   VARCHAR(10)  NOT NULL,
    TenSach  VARCHAR(200) NOT NULL,
    TacGia   VARCHAR(100),
    MaTL     INT          NOT NULL,
    TenTL    VARCHAR(50)  NOT NULL,
    PRIMARY KEY (MaPhieu, MaSach)
);

CREATE TABLE DiemPhang (
    MaHS    VARCHAR(10)  NOT NULL,
    TenHS   VARCHAR(100) NOT NULL,
    MaLop   VARCHAR(10)  NOT NULL,
    TenGVCN VARCHAR(100) NOT NULL,
    MaMon   VARCHAR(10)  NOT NULL,
    TenMon  VARCHAR(50)  NOT NULL,
    DiemSo  DECIMAL(4,2),
    PRIMARY KEY (MaHS, MaMon)
);

INSERT INTO PhieuMuonPhang (MaPhieu, NgayMuon, MaDG, HoTen, Lop, MaSach, TenSach, TacGia, MaTL, TenTL) VALUES
(101, '2025-09-01', 1, 'Nguyen Van An', '11A1', 'S01', 'De Men phieu luu ky', 'To Hoai', 1, 'Van hoc'),
(101, '2025-09-01', 1, 'Nguyen Van An', '11A1', 'S05', 'Doraemon tap 1', 'Fujiko F. Fujio', 3, 'Thieu nhi'),
(102, '2025-09-03', 2, 'Tran Thi Binh', '11A2', 'S03', 'Vu tru trong vo hat de', 'Stephen Hawking', 2, 'Khoa hoc'),
(103, '2025-09-20', 1, 'Nguyen Van An', '11A1', 'S02', 'Tay Du Ky', 'Ngo Thua An', 1, 'Van hoc'),
(103, '2025-09-20', 1, 'Nguyen Van An', '11A1', 'S04', 'Luoc su thoi gian', 'Stephen Hawking', 2, 'Khoa hoc'),
(104, '2025-09-22', 3, 'Le Hoang Cuong', '12A1', 'S05', 'Doraemon tap 1', 'Fujiko F. Fujio', 3, 'Thieu nhi'),
(104, '2025-09-22', 3, 'Le Hoang Cuong', '12A1', 'S07', 'Hoang tu be', 'Saint-Exupery', 1, 'Van hoc'),
(105, '2025-10-02', 4, 'Pham Thu Dung', '12A3', 'S01', 'De Men phieu luu ky', 'To Hoai', 1, 'Van hoc'),
(105, '2025-10-02', 4, 'Pham Thu Dung', '12A3', 'S06', 'Dai Viet su ky', 'Le Van Huu', 4, 'Lich su'),
(106, '2025-10-05', 2, 'Tran Thi Binh', '11A2', 'S07', 'Hoang tu be', 'Saint-Exupery', 1, 'Van hoc');

INSERT INTO DiemPhang (MaHS, TenHS, MaLop, TenGVCN, MaMon, TenMon, DiemSo) VALUES
('HS01', 'Nguyen Van An', '11A1', 'Do Thi Hoa', 'M01', 'Toan', 8.5),
('HS01', 'Nguyen Van An', '11A1', 'Do Thi Hoa', 'M02', 'Ngu van', 7.0),
('HS01', 'Nguyen Van An', '11A1', 'Do Thi Hoa', 'M03', 'Tin hoc', 9.0),
('HS02', 'Tran Thi Binh', '11A1', 'Do Thi Hoa', 'M01', 'Toan', 6.5),
('HS02', 'Tran Thi Binh', '11A1', 'Do Thi Hoa', 'M03', 'Tin hoc', 8.0),
('HS03', 'Le Hoang Cuong', '11A2', 'Vu Minh Khang', 'M01', 'Toan', 9.5),
('HS03', 'Le Hoang Cuong', '11A2', 'Vu Minh Khang', 'M02', 'Ngu van', 7.5),
('HS03', 'Le Hoang Cuong', '11A2', 'Vu Minh Khang', 'M03', 'Tin hoc', 7.0);
