"""Sinh CSDL CuaHang (cua hang do choi mo hinh) - tinh than giong classicmodels nhung du lieu tu nghi ra.

    python3 sinh/cuahang.py      -> ghi csdl/cuahang.sql, cuahang_an1.sql, cuahang_an2.sql, cuahang_an3.sql

cuahang.sql      : cong khai, viet tay, nho, de doc.
cuahang_anN.sql  : an, cung DDL, du lieu lon hon + bay du lieu (xem README-cuahang.md).
"""
import datetime as dt
import os
import random

THU_MUC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HOM_NAY = dt.date(2025, 11, 20)

DDL = """CREATE TABLE VanPhong (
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
"""

COT = {
    'VanPhong': ['MaVP', 'ThanhPho', 'QuocGia', 'DienThoai'],
    'NhanVien': ['MaNV', 'HoTen', 'Email', 'ChucVu', 'MaVP', 'MaQuanLy', 'NgayVaoLam', 'Luong'],
    'KhachHang': ['MaKH', 'TenKH', 'NguoiLienHe', 'DienThoai', 'ThanhPho', 'QuocGia', 'MaNVPhuTrach', 'HanMucTinDung'],
    'DongSanPham': ['MaDong', 'TenDong', 'MoTa'],
    'SanPham': ['MaSP', 'TenSP', 'MaDong', 'NhaCungCap', 'SoLuongTon', 'GiaNhap', 'GiaBan'],
    'DonHang': ['MaDH', 'NgayDat', 'NgayCanGiao', 'NgayGiao', 'TrangThai', 'GhiChu', 'MaKH'],
    'ChiTietDonHang': ['MaDH', 'MaSP', 'SoLuong', 'DonGia'],
    'ThanhToan': ['MaKH', 'MaThanhToan', 'NgayThanhToan', 'SoTien'],
}
THU_TU = list(COT)
GIA_COT = {'HanMucTinDung', 'GiaNhap', 'GiaBan', 'DonGia', 'SoTien'}


def lit(v, cot=None):
    if v is None:
        return 'NULL'
    if isinstance(v, dt.date):
        return f"'{v.isoformat()}'"
    if isinstance(v, (int, float)) and not isinstance(v, bool):
        if cot in GIA_COT:
            return f'{int(round(v))}.00' if float(v).is_integer() else f'{v:.2f}'
        return str(int(v))
    s = str(v)
    assert '\t' not in s and '\n' not in s and '\\' not in s, s
    return "'" + s.replace("'", "''") + "'"


def ghi(ten, data, tieu_de):
    out = [f'-- {tieu_de}', '-- Sinh boi csdl/sinh/cuahang.py - KHONG sua tay.', DDL]
    for bang in THU_TU:
        rows = data[bang]
        if not rows:
            continue
        cot = COT[bang]
        out.append(f"INSERT INTO {bang} ({', '.join(cot)}) VALUES")
        dong = ['(' + ', '.join(lit(r[c], c) for c in cot) + ')' for r in rows]
        out.append(',\n'.join(dong) + ';\n')
    p = os.path.join(THU_MUC, ten + '.sql')
    with open(p, 'w', encoding='utf-8') as f:
        f.write('\n'.join(out))
    kt = os.path.getsize(p)
    assert kt < 300_000, (p, kt)
    print(f'{ten}.sql  {kt} bytes  ' + '  '.join(f'{b}={len(data[b])}' for b in THU_TU))


def D(s):
    return dt.date.fromisoformat(s)


def kiem_tra(data):
    """Kiem tra rang buoc logic truoc khi ghi."""
    vp = {r['MaVP'] for r in data['VanPhong']}
    nv = {r['MaNV'] for r in data['NhanVien']}
    kh = {r['MaKH'] for r in data['KhachHang']}
    dsp = {r['MaDong'] for r in data['DongSanPham']}
    sp = {r['MaSP'] for r in data['SanPham']}
    dh = {r['MaDH'] for r in data['DonHang']}
    for r in data['NhanVien']:
        assert r['MaVP'] in vp and (r['MaQuanLy'] is None or r['MaQuanLy'] in nv)
    for r in data['KhachHang']:
        assert r['MaNVPhuTrach'] is None or r['MaNVPhuTrach'] in nv
    for r in data['SanPham']:
        assert r['MaDong'] in dsp
    for r in data['DonHang']:
        assert r['MaKH'] in kh
        assert r['TrangThai'] in ('Da giao', 'Dang xu ly', 'Da huy', 'Tam giu')
        assert (r['NgayGiao'] is not None) == (r['TrangThai'] == 'Da giao'), r
        assert r['NgayDat'] <= HOM_NAY and r['NgayCanGiao'] >= r['NgayDat']
        if r['NgayGiao']:
            assert r['NgayDat'] <= r['NgayGiao'] <= HOM_NAY, r
    k = set()
    for r in data['ChiTietDonHang']:
        assert r['MaDH'] in dh and r['MaSP'] in sp and (r['MaDH'], r['MaSP']) not in k
        k.add((r['MaDH'], r['MaSP']))
    no_giao = {}
    for r in data['ChiTietDonHang']:
        x = next(y for y in data['DonHang'] if y['MaDH'] == r['MaDH'])
        if x['TrangThai'] == 'Da giao':
            no_giao[x['MaKH']] = no_giao.get(x['MaKH'], 0) + r['SoLuong'] * r['DonGia']
    tra = {}
    for r in data['ThanhToan']:
        tra[r['MaKH']] = tra.get(r['MaKH'], 0) + r['SoTien']
    for m, t in tra.items():
        tong_dat = sum(c['SoLuong'] * c['DonGia'] for c in data['ChiTietDonHang']
                       if next(y for y in data['DonHang'] if y['MaDH'] == c['MaDH'])['MaKH'] == m
                       and next(y for y in data['DonHang'] if y['MaDH'] == c['MaDH'])['TrangThai'] != 'Da huy')
        assert t <= max(no_giao.get(m, 0), tong_dat) + 0.001, ('tra thua', m, t, no_giao.get(m), tong_dat)
    k = set()
    for r in data['ThanhToan']:
        assert r['MaKH'] in kh and (r['MaKH'], r['MaThanhToan']) not in k and r['NgayThanhToan'] <= HOM_NAY
        assert 0 < r['SoTien'] < 100_000_000
        k.add((r['MaKH'], r['MaThanhToan']))


def R(bang, *vals):
    return dict(zip(COT[bang], vals))


# ---------------------------------------------------------------- cong khai (viet tay)
def cong_khai():
    d = {b: [] for b in THU_TU}
    d['VanPhong'] = [R('VanPhong', *v) for v in [
        ('HN', 'Ha Noi', 'Viet Nam', '024 3826 1111'),
        ('HCM', 'TP Ho Chi Minh', 'Viet Nam', '028 3822 2222'),
        ('DN', 'Da Nang', 'Viet Nam', '0236 382 3333'),
        ('SG', 'Singapore', 'Singapore', '+65 6123 4444'),
        ('TK', 'Tokyo', 'Nhat Ban', None),
    ]]
    d['NhanVien'] = [R('NhanVien', *v[:6], D(v[6]), v[7]) for v in [
        (1001, 'Nguyen Van Hung', 'hung.nv@cuahang.vn', 'Giam doc', 'HN', None, '2015-03-01', 60000000),
        (1002, 'Tran Thi Lan', 'lan.tt@cuahang.vn', 'Pho giam doc kinh doanh', 'HN', 1001, '2016-07-15', 40000000),
        (1003, 'Le Van Minh', 'minh.lv@cuahang.vn', 'Pho giam doc tai chinh', 'HCM', 1001, '2017-01-10', 38000000),
        (1004, 'Pham Quoc Bao', 'bao.pq@cuahang.vn', 'Truong phong kinh doanh', 'HN', 1002, '2018-05-20', 25000000),
        (1005, 'Hoang Thi Mai', 'mai.ht@cuahang.vn', 'Truong phong kinh doanh', 'HCM', 1002, '2019-02-11', 25000000),
        (1006, 'Vu Duc Anh', 'anh.vd@cuahang.vn', 'Nhan vien kinh doanh', 'HN', 1004, '2021-09-01', 12000000),
        (1007, 'Do Thi Thu', 'thu.dt@cuahang.vn', 'Nhan vien kinh doanh', 'HN', 1004, '2022-03-14', 11000000),
        (1008, 'Bui Van Long', 'long.bv@cuahang.vn', 'Nhan vien kinh doanh', 'HCM', 1005, '2020-11-23', 13500000),
        (1009, 'Ngo Thi Hoa', 'hoa.nt@cuahang.vn', 'Nhan vien kinh doanh', 'DN', 1005, '2023-06-05', 10000000),
        (1010, 'Dang Minh Tuan', 'tuan.dm@cuahang.vn', 'Nhan vien kinh doanh', 'SG', 1002, '2024-08-19', 13500000),
        (1011, 'Ly Thi Kim', None, 'Ke toan', 'HCM', 1003, '2024-02-29', 15000000),
    ]]
    d['KhachHang'] = [R('KhachHang', *v) for v in [
        (1, 'Do choi Tuoi Tho', 'Nguyen Thi Hanh', '0912345678', 'Ha Noi', 'Viet Nam', 1006, 50000000),
        (2, 'Shop Mo Hinh 3D', 'Tran Van Khoa', '0987654321', 'Ha Noi', 'Viet Nam', 1006, 30000000),
        (3, 'Sieu thi Be Ngoan', 'Le Thi Ngoc', '0903111222', 'TP Ho Chi Minh', 'Viet Nam', 1008, 80000000),
        (4, 'Nha sach Phuong Nam', 'Pham Van Duc', '0283899888', 'TP Ho Chi Minh', 'Viet Nam', 1008, 45000000),
        (5, 'Cua hang Dong Xanh', 'Vo Thi Thao', None, 'Da Nang', 'Viet Nam', 1009, 20000000),
        (6, 'Hobby Corner', 'Lim Wei Ming', '+65 9123 4567', 'Singapore', 'Singapore', 1010, 60000000),
        (7, 'Kids Planet', 'Tan Mei Ling', '+65 8234 5678', 'Singapore', 'Singapore', 1010, 35000000),
        (8, 'Mo hinh Hai Phong', 'Bui Quang Huy', '0225 3888 999', 'Hai Phong', 'Viet Nam', 1007, 25000000),
        (9, 'Tokyo Toy Box', 'Sato Kenji', '+81 90 1234 5678', 'Tokyo', 'Nhat Ban', None, 0),
        (10, 'Do choi Go Viet', None, '0934567890', 'Hue', 'Viet Nam', 1009, 15000000),
        (11, 'Board Game Cafe', 'Dang Thu Trang', '0977888999', 'Ha Noi', 'Viet Nam', 1007, 50000000),
        (12, 'Cua hang Ban Mai', 'Ho Van Tam', '0911222333', 'Can Tho', 'Viet Nam', None, 0),
    ]]
    d['DongSanPham'] = [R('DongSanPham', *v) for v in [
        (1, 'Xe mo hinh', 'Mo hinh o to, xe may, xe buyt ti le 1:12 den 1:64'),
        (2, 'May bay mo hinh', 'May bay dan dung, truc thang, ti le 1:72 den 1:400'),
        (3, 'Tau thuyen mo hinh', 'Tau thuy, thuyen buom trung bay'),
        (4, 'Do choi lap rap', 'Bo lap rap tu cac manh nho'),
        (5, 'Board game', 'Tro choi ban co cho nhom ban'),
        (6, 'Do choi go', None),
    ]]
    d['SanPham'] = [R('SanPham', *v) for v in [
        ('XM01', 'Xe Vinfast Lux A 1:18', 1, 'Mo Hinh Viet', 35, 450000, 690000),
        ('XM02', 'Xe Honda Cub 1:12', 1, 'Mo Hinh Viet', 50, 180000, 290000),
        ('XM03', 'Xe Ferrari F40 1:24', 1, 'Bburago', 12, 320000, 520000),
        ('XM04', 'Xe buyt Hai Phong 1:43', 1, None, 0, 150000, 250000),
        ('MB01', 'May bay Boeing 787 1:200', 2, 'Sky Model', 20, 600000, 950000),
        ('MB02', 'May bay Airbus A321 1:400', 2, 'Sky Model', 40, 220000, 350000),
        ('MB03', 'Truc thang UH-1 1:72', 2, 'Sky Model', 8, 400000, 520000),
        ('TT01', 'Tau Titanic 1:700', 3, 'Hai Au', 15, 280000, 450000),
        ('TT02', 'Thuyen buom Mayflower 1:100', 3, 'Hai Au', 6, 750000, 1200000),
        ('LR01', 'Bo lap rap Chua Mot Cot', 4, 'Tre Sang Tao', 60, 90000, 150000),
        ('LR02', 'Bo lap rap Robot Bien Hinh', 4, 'Tre Sang Tao', 25, 210000, 350000),
        ('LR03', 'Bo lap rap Xe cuu hoa', 4, 'Tre Sang Tao', 30, 120000, 190000),
        ('BG01', 'Co ty phu Viet Nam', 5, 'Board Game VN', 45, 85000, 150000),
        ('BG02', 'Ma soi phien ban Viet', 5, 'Board Game VN', 70, 45000, 85000),
        ('BG03', 'Co tuong go cao cap', 5, None, 10, 300000, 450000),
    ]]
    don = [
        (101, '2023-02-14', '2023-02-21', '2023-02-18', 'Da giao', None, 1),
        (102, '2023-05-03', '2023-05-10', '2023-05-12', 'Da giao', 'Giao tre do thieu hang', 3),
        (103, '2023-08-21', '2023-08-28', '2023-08-25', 'Da giao', None, 6),
        (104, '2023-12-30', '2024-01-06', '2024-01-05', 'Da giao', None, 2),
        (105, '2024-02-29', '2024-03-07', '2024-03-04', 'Da giao', None, 1),
        (106, '2024-06-10', '2024-06-17', None, 'Da huy', 'Khach doi y', 5),
        (107, '2024-09-02', '2024-09-09', '2024-09-09', 'Da giao', None, 4),
        (108, '2024-12-15', '2024-12-22', '2024-12-20', 'Da giao', None, 7),
        (109, '2025-03-08', '2025-03-15', '2025-03-14', 'Da giao', None, 8),
        (110, '2025-07-19', '2025-07-26', '2025-07-30', 'Da giao', 'Giao tre do mua bao', 3),
        (111, '2025-10-28', '2025-11-04', None, 'Tam giu', 'Cho khach chuyen khoan', 11),
        (112, '2025-11-15', '2025-11-22', None, 'Dang xu ly', None, 6),
        (113, '2025-11-18', '2025-11-25', None, 'Dang xu ly', None, 1),
    ]
    d['DonHang'] = [R('DonHang', v[0], D(v[1]), D(v[2]), D(v[3]) if v[3] else None, *v[4:]) for v in don]
    d['ChiTietDonHang'] = [R('ChiTietDonHang', *v) for v in [
        (101, 'XM01', 2, 690000), (101, 'BG01', 5, 150000),
        (102, 'MB01', 3, 950000), (102, 'MB02', 10, 340000), (102, 'TT01', 4, 450000),
        (103, 'LR02', 6, 350000), (103, 'XM03', 2, 500000),
        (104, 'BG02', 20, 85000), (104, 'BG01', 10, 145000),
        (105, 'XM02', 4, 290000),
        (106, 'TT02', 1, 1200000),
        (107, 'LR01', 15, 150000), (107, 'LR03', 10, 190000),
        (108, 'XM01', 3, 680000), (108, 'MB01', 1, 950000),
        (109, 'BG01', 8, 150000), (109, 'BG02', 8, 85000),
        (110, 'TT01', 5, 440000), (110, 'XM02', 10, 290000),
        (111, 'LR02', 12, 350000),
        (112, 'MB02', 6, 350000), (112, 'XM03', 1, 520000),
        (113, 'BG02', 2, 85000),
    ]]
    tong = {}
    for r in d['ChiTietDonHang']:
        tong[r['MaDH']] = tong.get(r['MaDH'], 0) + r['SoLuong'] * r['DonGia']
    d['ThanhToan'] = [R('ThanhToan', v[0], v[1], D(v[2]), v[3]) for v in [
        (1, 'CK100101', '2023-02-25', tong[101]),
        (1, 'CK100102', '2024-03-10', tong[105]),
        (3, 'CK300101', '2023-05-20', tong[102]),
        (3, 'TM300102', '2025-08-05', 3000000),  # tra 1 phan don 110 (5 100 000)
        (6, 'CK600101', '2023-09-01', tong[103]),
        (2, 'CK200101', '2024-01-01', tong[104]),
        (4, 'CK400101', '2024-09-15', tong[107]),
        (7, 'CK700101', '2024-12-31', tong[108]),
        (11, 'CK110001', '2025-10-30', 2000000),  # dat coc don 111 (4 200 000)
    ]]
    return d


# ---------------------------------------------------------------- an (sinh ngau nhien co kiem soat)
VAN_PHONG = [
    ('HN', 'Ha Noi', 'Viet Nam', '024 3826 1111'),
    ('HCM', 'TP Ho Chi Minh', 'Viet Nam', '028 3822 2222'),
    ('DN', 'Da Nang', 'Viet Nam', '0236 382 3333'),
    ('SG', 'Singapore', 'Singapore', '+65 6123 4444'),
    ('TK', 'Tokyo', 'Nhat Ban', '+81 3 1234 5555'),
    ('BK', 'Bangkok', 'Thai Lan', '+66 2 123 6666'),
    ('CT', 'Can Tho', 'Viet Nam', None),
]
TP_THEO_QG = {
    'Viet Nam': ['Ha Noi', 'TP Ho Chi Minh', 'Da Nang', 'Hai Phong', 'Can Tho', 'Hue', 'Nha Trang', 'Vinh'],
    'Singapore': ['Singapore'],
    'Nhat Ban': ['Tokyo', 'Osaka'],
    'Thai Lan': ['Bangkok', 'Chiang Mai'],
    'Han Quoc': ['Seoul', 'Busan'],
    'Phap': ['Paris', 'Lyon'],
}
QG_TRONG_SO = ['Viet Nam'] * 9 + ['Singapore', 'Nhat Ban', 'Thai Lan', 'Han Quoc', 'Phap']
HO = ['Nguyen', 'Tran', 'Le', 'Pham', 'Hoang', 'Vu', 'Vo', 'Dang', 'Bui', 'Do', 'Ho', 'Ngo', 'Duong', 'Ly', 'Phan', 'Trinh']
DEM = ['Van', 'Thi', 'Minh', 'Duc', 'Thu', 'Quoc', 'Hong', 'Thanh', 'Ngoc', 'Gia', 'Bao', 'Kim']
TEN = ['An', 'Binh', 'Chi', 'Dung', 'Giang', 'Ha', 'Hai', 'Hanh', 'Hieu', 'Hoa', 'Hung', 'Huong', 'Khanh', 'Lam',
       'Linh', 'Long', 'Mai', 'Nam', 'Nga', 'Phuc', 'Phuong', 'Quan', 'Son', 'Tam', 'Thao', 'Trang', 'Tu', 'Viet', 'Yen']
TEN_NN = {'Singapore': ['Lim Wei Ming', 'Tan Mei Ling', 'Goh Kai Wen', 'Ong Li Hua'],
          'Nhat Ban': ['Sato Kenji', 'Suzuki Aiko', 'Tanaka Hiro', 'Yamada Yui'],
          'Thai Lan': ['Somchai Ruang', 'Malee Sukjai', 'Niran Boon'],
          'Han Quoc': ['Kim Min Jun', 'Park Ji Woo', 'Lee Seo Yeon'],
          'Phap': ['Pierre Martin', 'Claire Dubois', 'Louis Bernard']}
TIEN_TO_KH = ['Do choi', 'Shop', 'Cua hang', 'Sieu thi', 'Nha sach', 'Mo hinh', 'The gioi', 'Kho', 'Hobby']
HAU_TO_KH = ['Tuoi Tho', 'Be Ngoan', 'Mat Troi', 'Hoa Sen', 'Sao Mai', 'Ban Mai', 'Dong Xanh', 'Viet Kids', 'Hanh Phuc',
             'Tre Tho', 'Thien Than', 'Minh Chau', 'Phuong Dong', 'Hai Au', 'Bon Mua', 'Cau Vong', 'Ky Lan', 'Nam Phong',
             'Ngoi Sao', 'Hoang Gia', 'Lac Hong', 'An Khang', 'Thang Long', 'Song Han', 'Truong Son']
TEN_NN_KH = ['Toy Box', 'Kids Planet', 'Hobby Corner', 'Model House', 'Play World', 'Fun Town', 'Mini Garage', 'Wing Shop']
DONG = [
    (1, 'Xe mo hinh', 'Mo hinh o to, xe may, xe buyt ti le 1:12 den 1:64', 'XM'),
    (2, 'May bay mo hinh', 'May bay dan dung, truc thang, ti le 1:72 den 1:400', 'MB'),
    (3, 'Tau thuyen mo hinh', 'Tau thuy, thuyen buom trung bay', 'TT'),
    (4, 'Do choi lap rap', 'Bo lap rap tu cac manh nho', 'LR'),
    (5, 'Board game', 'Tro choi ban co cho nhom ban', 'BG'),
    (6, 'Tau hoa mo hinh', 'Dau may, toa xe va duong ray', 'TH'),
    (7, 'Do choi go', None, 'DG'),
]
MAU_SP = {
    1: (['Xe Vinfast VF8', 'Xe Honda Cub', 'Xe Ferrari F40', 'Xe Toyota Camry', 'Xe Vespa', 'Xe buyt hai tang', 'Xe tai Hino',
         'Xe Porsche 911', 'Xe Jeep Willys', 'Xe cuu thuong', 'Xe Mini Cooper', 'Xe Lamborghini'], ['1:12', '1:18', '1:24', '1:43', '1:64']),
    2: (['May bay Boeing 787', 'May bay Airbus A321', 'Truc thang UH-1', 'May bay ATR 72', 'May bay Concorde',
         'May bay Spitfire', 'Khinh khi cau'], ['1:72', '1:144', '1:200', '1:400']),
    3: (['Tau Titanic', 'Thuyen buom Mayflower', 'Tau Bach Dang', 'Thuyen rong', 'Tau ngam U-Boat', 'Tau du lich Ha Long'],
        ['1:100', '1:350', '1:700']),
    4: (['Bo lap rap Chua Mot Cot', 'Bo lap rap Robot', 'Bo lap rap Xe cuu hoa', 'Bo lap rap Lau dai', 'Bo lap rap Tram vu tru',
         'Bo lap rap Ben cang', 'Bo lap rap Vuon thu'], ['100 manh', '250 manh', '500 manh', '1000 manh']),
    5: (['Co ty phu', 'Ma soi', 'Co tuong', 'Co vua', 'O an quan', 'Meo no', 'Co ca ngua'], ['ban thuong', 'ban cao cap', 'ban du lich']),
    6: (['Tau hoa Thong Nhat', 'Dau may D19E', 'Tau cao toc Shinkansen', 'Bo duong ray'], ['HO', 'N']),
    7: (['Ngua go', 'Xep hinh go', 'Xe go keo day'], ['nho', 'lon']),
}
NCC = ['Mo Hinh Viet', 'Sky Model', 'Hai Au', 'Tre Sang Tao', 'Board Game VN', 'Bburago', 'Kyosho', 'Tamiya', 'Go Viet']


def lam_tron(x, buoc=1000):
    return int(round(x / buoc)) * buoc


def ngay_ngau_nhien(rd, a, b):
    return a + dt.timedelta(days=rd.randint(0, (b - a).days))


def sinh_an(so, seed):
    rd = random.Random(seed)
    d = {b: [] for b in THU_TU}
    ghi_chu = []  # mo ta cac bay de in ra (chi de doc khi chay)

    # ---- VanPhong: 6..7 van phong; van phong cuoi (CT) KHONG co nhan vien
    vps = VAN_PHONG[:] if so != 2 else VAN_PHONG[:6] + [VAN_PHONG[6]]
    d['VanPhong'] = [R('VanPhong', *v) for v in vps]
    vp_co_nv = [v[0] for v in vps if v[0] != 'CT']

    # ---- NhanVien: cay 4 tang (GD -> PGD -> TP -> NV)
    nv = []
    da_dung_ten = set()

    def ten_nguoi(cho_trung=False):
        while True:
            t = f'{rd.choice(HO)} {rd.choice(DEM)} {rd.choice(TEN)}'
            if t not in da_dung_ten or cho_trung:
                da_dung_ten.add(t)
                return t

    def email(ten, ma):
        p = ten.lower().split()
        return f'{p[-1]}.{p[0][0]}{p[1][0]}{ma % 100:02d}@cuahang.vn'

    def them_nv(ma, ten, cv, vp, ql, ngay, luong, em='auto'):
        nv.append(R('NhanVien', ma, ten, email(ten, ma) if em == 'auto' else em, cv, vp, ql, ngay, luong))

    them_nv(1001, ten_nguoi(), 'Giam doc', 'HN', None, D('2014-06-02'), 65000000)
    them_nv(1002, ten_nguoi(), 'Pho giam doc kinh doanh', 'HN', 1001, D('2015-09-14'), 42000000)
    them_nv(1003, ten_nguoi(), 'Pho giam doc tai chinh', 'HCM', 1001, D('2016-03-21'), 42000000)  # trung luong PGD
    ma = 1004
    tp_cua_vp = {}
    for vp in vp_co_nv:
        tp_cua_vp[vp] = ma
        them_nv(ma, ten_nguoi(), 'Truong phong kinh doanh', vp, 1002,
                ngay_ngau_nhien(rd, D('2016-01-01'), D('2021-12-31')), lam_tron(rd.randint(24, 32) * 1_000_000, 500000))
        ma += 1
    them_nv(ma, ten_nguoi(), 'Ke toan truong', 'HCM', 1003, D('2018-01-02'), 28000000); ke_toan_truong = ma; ma += 1
    them_nv(ma, ten_nguoi(), 'Ke toan', 'HCM', ke_toan_truong, D('2024-02-29'), 15000000); ma += 1
    them_nv(ma, ten_nguoi(), 'Ke toan', 'HN', ke_toan_truong, ngay_ngau_nhien(rd, D('2019-01-01'), D('2023-12-31')), 15000000); ma += 1
    so_nv_kd = {1: 14, 2: 16, 3: 15}[so]
    nv_kd = []
    for i in range(so_nv_kd):
        vp = vp_co_nv[i % len(vp_co_nv)]
        ngay = ngay_ngau_nhien(rd, D('2018-01-01'), D('2025-10-31'))
        luong = lam_tron(rd.randint(9000, 18000) * 1000, 500000)
        them_nv(ma, ten_nguoi(), 'Nhan vien kinh doanh', vp, tp_cua_vp[vp], ngay, luong)
        nv_kd.append(ma); ma += 1
    # bay chung: nhan vien vao lam dung ngay dau nam / cuoi nam
    nv[-1]['NgayVaoLam'] = D('2025-01-01')
    nv[-2]['NgayVaoLam'] = D('2024-12-31')
    # bay theo bien the
    if so == 1:
        nv[-3]['Email'] = None
        nv[-4]['Email'] = None
        ghi_chu.append('2 NV kinh doanh Email NULL')
    if so == 2:
        # trung luong cao nhat trong nhan vien kinh doanh
        for k in (0, 5, 9):
            nv[[x['MaNV'] for x in nv].index(nv_kd[k])]['Luong'] = 18000000
        nv[[x['MaNV'] for x in nv].index(nv_kd[3])]['Luong'] = 9000000
        nv[[x['MaNV'] for x in nv].index(nv_kd[7])]['Luong'] = 9000000
        nv[[x['MaNV'] for x in nv].index(nv_kd[11])]['NgayVaoLam'] = D('2025-11-20')
    if so == 3:
        # trung ho ten (2 nguoi khac van phong), email viet hoa lan lon
        i1 = [x['MaNV'] for x in nv].index(nv_kd[1]); i2 = [x['MaNV'] for x in nv].index(nv_kd[8])
        nv[i2]['HoTen'] = nv[i1]['HoTen']; nv[i2]['Email'] = email(nv[i2]['HoTen'], nv[i2]['MaNV'])
        i3 = [x['MaNV'] for x in nv].index(nv_kd[4])
        nv[i3]['Email'] = nv[i3]['Email'].upper()
        i4 = [x['MaNV'] for x in nv].index(nv_kd[6])
        nv[i4]['HoTen'] = nv[i4]['HoTen'].upper()
    d['NhanVien'] = nv
    # nhan vien kinh doanh KHONG phu trach khach nao
    nv_ranh = nv_kd[-2:]
    nv_phu_trach = [m for m in nv_kd if m not in nv_ranh]

    # ---- DongSanPham
    dong = DONG if so != 2 else DONG[:6] + [(7, 'Do choi go', 'Do choi bang go tu nhien', 'DG')]
    d['DongSanPham'] = [R('DongSanPham', m, t, mt) for m, t, mt, _ in dong]
    dong_co_sp = [1, 2, 3, 4, 5, 6]  # dong 7 KHONG co san pham

    # ---- SanPham
    so_sp = {1: 50, 2: 55, 3: 48}[so]
    sp = []
    dem_dong = {}
    da_ten = set()
    for i in range(so_sp):
        md = dong_co_sp[i % len(dong_co_sp)] if i < 30 else rd.choice([1, 1, 2, 3, 4, 5])
        dem_dong[md] = dem_dong.get(md, 0) + 1
        tien = DONG[md - 1][3]
        ten_goc, quy = MAU_SP[md]
        while True:
            t = f'{rd.choice(ten_goc)} {rd.choice(quy)}'
            if t not in da_ten:
                da_ten.add(t); break
        gn = lam_tron(rd.choice([rd.randint(30, 200), rd.randint(150, 600), rd.randint(400, 1500)]) * 1000, 5000)
        gb = lam_tron(gn * rd.uniform(1.25, 1.9), 5000)
        ncc = rd.choice(NCC)
        sp.append(R('SanPham', f'{tien}{dem_dong[md]:03d}', t, md, ncc, rd.randint(1, 120), gn, gb))
    # bay chung: ton kho 0, gia ban = gia nhap (lai 0)
    sp[3]['SoLuongTon'] = 0
    sp[17]['SoLuongTon'] = 0
    sp[8]['GiaBan'] = sp[8]['GiaNhap']
    if so == 1:
        for k in (2, 11, 25, 33):
            sp[k]['NhaCungCap'] = None
    if so == 2:
        # trung gia ban cao nhat & thap nhat, gia dung nguong 50000 / 100000 / 1000000
        mx = max(x['GiaBan'] for x in sp)
        sp[20]['GiaBan'] = mx; sp[20]['GiaNhap'] = min(sp[20]['GiaNhap'], mx - 100000)
        mn = 50000
        for k in (6, 13):
            sp[k]['GiaNhap'] = 30000; sp[k]['GiaBan'] = mn
        sp[14]['GiaBan'] = 100000; sp[14]['GiaNhap'] = 70000
        sp[22]['GiaBan'] = 1000000; sp[22]['GiaNhap'] = 650000
        sp[30]['SoLuongTon'] = 100; sp[31]['SoLuongTon'] = 100
        sp[32]['SoLuongTon'] = 1
        for x in sp:
            x['GiaBan'] = max(x['GiaBan'], x['GiaNhap']) if x is not sp[8] else x['GiaBan']
        assert min(x['GiaBan'] for x in sp) == 50000, min(x['GiaBan'] for x in sp)
    if so == 3:
        sp[5]['TenSP'] = sp[5]['TenSP'].lower()
        sp[12]['TenSP'] = sp[12]['TenSP'].upper()
        sp[19]['TenSP'] = sp[19]['TenSP'].replace('Xe', 'XE', 1) if sp[19]['TenSP'].startswith('Xe') else sp[19]['TenSP'].upper()
        # trung ten san pham o 2 dong khac nhau (ten giong, ma khac)
        j = next(j for j in range(24) if sp[j]['MaDong'] == sp[24]['MaDong'] and j not in (5, 12, 19))
        sp[24]['TenSP'] = sp[j]['TenSP']  # cung dong, cung ten, khac ma
        for x in sp[:12]:
            x['NhaCungCap'] = 'Mo Hinh Viet'
    d['SanPham'] = sp
    gia = {x['MaSP']: x['GiaBan'] for x in sp}
    # san pham KHONG bao gio duoc dat
    sp_khong_ban = [x['MaSP'] for x in sp[-6:]] + [sp[3]['MaSP']]
    sp_ban = [x['MaSP'] for x in sp if x['MaSP'] not in sp_khong_ban]

    # ---- KhachHang
    so_kh = {1: 45, 2: 50, 3: 46}[so]
    kh = []
    da_ten_kh = set()
    for i in range(so_kh):
        qg = rd.choice(QG_TRONG_SO)
        tp = rd.choice(TP_THEO_QG[qg])
        if qg == 'Viet Nam':
            while True:
                t = f'{rd.choice(TIEN_TO_KH)} {rd.choice(HAU_TO_KH)}'
                if t not in da_ten_kh: break
            lh = ten_nguoi(cho_trung=True)
            dthoai = '09' + ''.join(str(rd.randint(0, 9)) for _ in range(8))
        else:
            while True:
                t = f'{tp} {rd.choice(TEN_NN_KH)}'
                if t not in da_ten_kh: break
            lh = rd.choice(TEN_NN[qg])
            dthoai = '+' + str(rd.randint(10, 99)) + ' ' + ''.join(str(rd.randint(0, 9)) for _ in range(8))
        da_ten_kh.add(t)
        han = rd.choice([10, 15, 20, 25, 30, 40, 45, 60, 75, 90]) * 1_000_000
        kh.append(R('KhachHang', i + 1, t, lh, dthoai, tp, qg, rd.choice(nv_phu_trach), han))
    # bay chung: khach KHONG co nhan vien phu trach (han muc 0) va KHONG dat don
    kh_khong_rep = [kh[-1], kh[-2], kh[-3]]
    for x in kh_khong_rep:
        x['MaNVPhuTrach'] = None; x['HanMucTinDung'] = 0
    # khach co nhan vien phu trach nhung KHONG dat don
    kh_khong_don = {x['MaKH'] for x in kh_khong_rep} | {kh[5]['MaKH'], kh[12]['MaKH']}
    if so == 1:
        kh_khong_don |= {kh[20]['MaKH'], kh[21]['MaKH']}
        kh[7]['NguoiLienHe'] = None; kh[15]['NguoiLienHe'] = None
        kh[9]['DienThoai'] = None; kh[12]['DienThoai'] = None; kh[30]['DienThoai'] = None
    if so == 2:
        kh[0]['HanMucTinDung'] = 50_000_000; kh[1]['HanMucTinDung'] = 50_000_000
        kh[2]['HanMucTinDung'] = 49_999_999.99; kh[3]['HanMucTinDung'] = 50_000_000.01
        kh[4]['HanMucTinDung'] = 90_000_000; kh[6]['HanMucTinDung'] = 90_000_000
        kh[11]['HanMucTinDung'] = 0  # co rep, han muc 0, van dat don
        # khach mat nhan vien phu trach nhung VAN co don hang
        kh[8]['MaNVPhuTrach'] = None
    if so == 3:
        # trung ten khach hang o 2 thanh pho khac nhau
        kh[4]['TenKH'] = 'Do choi Tuoi Tho'; kh[4]['ThanhPho'] = 'Ha Noi'; kh[4]['QuocGia'] = 'Viet Nam'
        kh[17]['TenKH'] = 'Do choi Tuoi Tho'; kh[17]['ThanhPho'] = 'Da Nang'; kh[17]['QuocGia'] = 'Viet Nam'
        kh[9]['TenKH'] = kh[9]['TenKH'].upper()
        kh[14]['TenKH'] = kh[14]['TenKH'].lower()
        kh[11]['NguoiLienHe'] = '  ' + kh[11]['NguoiLienHe'] + ' '
        kh[19]['NguoiLienHe'] = kh[19]['NguoiLienHe'] + '  '
        kh[22]['DienThoai'] = '090 123 4567'
        kh[23]['DienThoai'] = '(+84) 912345678'
    d['KhachHang'] = kh

    # ---- DonHang + ChiTiet
    so_dh = {1: 95, 2: 100, 3: 90}[so]
    kh_dat = [x['MaKH'] for x in kh if x['MaKH'] not in kh_khong_don]
    kh_no_thanh_toan = set(kh_dat[-3:])  # co don nhung khong thanh toan
    ngay_dat = sorted(ngay_ngau_nhien(rd, D('2023-01-03'), D('2025-11-19')) for _ in range(so_dh))
    dac_biet = [D('2023-01-01'), D('2023-12-31'), D('2024-01-01'), D('2024-02-29'), D('2024-03-01'),
                D('2024-12-31'), D('2025-01-01'), D('2025-11-19'), D('2025-11-20'), D('2023-06-30')]
    for k, nd in enumerate(dac_biet):
        ngay_dat[k * 9 + 4] = nd
    ngay_dat.sort()
    dh = []
    ct = []
    ma_dh = 10001
    tong = {}
    gioi_han_ct = 150
    for i, nd in enumerate(ngay_dat):
        con_lai = so_dh - i - 1
        cg = nd + dt.timedelta(days=rd.randint(5, 10))
        tuoi = (HOM_NAY - nd).days
        if tuoi <= 12:
            tt = rd.choice(['Dang xu ly', 'Dang xu ly', 'Tam giu'])
        else:
            tt = rd.choices(['Da giao', 'Da huy', 'Tam giu'], [86, 9, 5])[0]
        ng = None
        gc = None
        if tt == 'Da giao':
            ng = nd + dt.timedelta(days=rd.randint(1, 9) + (rd.randint(3, 7) if rd.random() < 0.1 else 0))
            if ng > HOM_NAY: ng = HOM_NAY
            if ng > cg and rd.random() < 0.6: gc = rd.choice(['Giao tre do thieu hang', 'Giao tre do thoi tiet'])
            elif rd.random() < 0.1: gc = 'Giao gio hanh chinh'
        elif tt == 'Da huy':
            gc = rd.choice(['Khach doi y', 'Het hang', 'Khach huy don'])
        elif tt == 'Tam giu':
            gc = rd.choice(['Cho khach chuyen khoan', 'Vuot han muc tin dung'])
        else:
            gc = None if rd.random() < 0.7 else 'Khach can gap'
        mkh = rd.choice(kh_dat)
        dh.append(R('DonHang', ma_dh, nd, cg, ng, tt, gc, mkh))
        # chi tiet: 1..3 dong; giu tong <= 150
        toi_da = max(1, min(3, gioi_han_ct - len(ct) - con_lai))
        n = rd.randint(1, toi_da) if toi_da > 1 else 1
        for msp in rd.sample(sp_ban, n):
            p = gia[msp]
            sl = rd.randint(1, max(1, min(50, 20_000_000 // p)))
            dg = p if rd.random() < 0.6 else max(lam_tron(p * rd.uniform(0.85, 0.98), 1000), 1000)
            ct.append(R('ChiTietDonHang', ma_dh, msp, sl, dg))
            tong[ma_dh] = tong.get(ma_dh, 0) + sl * dg
        ma_dh += 1
    # bay: don giao dung ngay can giao; don giao cung ngay dat
    giao = [x for x in dh if x['TrangThai'] == 'Da giao']
    giao[2]['NgayGiao'] = giao[2]['NgayCanGiao']; giao[2]['GhiChu'] = None
    giao[6]['NgayGiao'] = giao[6]['NgayDat']; giao[6]['GhiChu'] = None
    if so == 1:
        # don bi huy KHONG co dong chi tiet nao
        huy = [x for x in dh if x['TrangThai'] == 'Da huy'][0]
        ct = [r for r in ct if r['MaDH'] != huy['MaDH']]
        tong.pop(huy['MaDH'], None)
    if so == 2:
        # khach khong co nhan vien phu trach van dat 2 don
        for x in giao[10:12]:
            x['MaKH'] = kh[8]['MaKH']
        # mot san pham trong mot don: dung SoLuong=50, mot don co 2 dong cung thanh tien
    d['DonHang'] = dh
    d['ChiTietDonHang'] = ct

    # ---- ThanhToan: moi don 'Da giao' (tru khach no) tra 1 lan (doi khi 2 lan), sau ngay giao 0..20 ngay
    tt_rows = []
    dem_tt = {}
    for x in dh:
        if x['TrangThai'] != 'Da giao' or x['MaKH'] in kh_no_thanh_toan or x['MaDH'] not in tong:
            continue
        if rd.random() < 0.12:
            continue  # chua tra (cong no)
        ngay = min(x['NgayGiao'] + dt.timedelta(days=rd.randint(0, 20)), D('2025-11-19'))
        so_tien = tong[x['MaDH']]
        phan = [so_tien]
        if rd.random() < 0.15 and so_tien > 2_000_000:
            a = lam_tron(so_tien * 0.5, 100000); phan = [a, so_tien - a]
        for j, st in enumerate(phan):
            m = x['MaKH']
            dem_tt[m] = dem_tt.get(m, 0) + 1
            loai = 'CK' if rd.random() < 0.8 else 'TM'
            tt_rows.append(R('ThanhToan', m, f'{loai}{m:03d}{dem_tt[m]:03d}', ngay + dt.timedelta(days=j * 15) if ngay + dt.timedelta(days=j * 15) <= D('2025-11-19') else ngay, st))
    # bay: thanh toan dung ngay nhuan / giao thua nam; 2 khoan bang nhau cao nhat
    tt_rows[1]['NgayThanhToan'] = D('2024-02-29') if tt_rows[1]['NgayThanhToan'] < D('2024-02-29') else tt_rows[1]['NgayThanhToan']
    if so == 2:
        # 3 khoan bang nhau cao nhat (3 khach khac nhau): HA 2 khoan lon nhat xuong bang khoan thu 3
        # -> khach chi tra it hon (con no them), khong bao gio tra thua
        top = []
        for r in sorted(tt_rows, key=lambda r: -r['SoTien']):
            if r['MaKH'] not in {x['MaKH'] for x in top}:
                top.append(r)
            if len(top) == 3:
                break
        for r in top[:2]:
            r['SoTien'] = top[2]['SoTien']
        # 3 khoan cung ngay 2023-12-31 / 2024-01-01
        tt_rows[8]['NgayThanhToan'] = D('2023-12-31')
        tt_rows[9]['NgayThanhToan'] = D('2024-01-01')
        tt_rows[10]['NgayThanhToan'] = D('2025-11-19')
    d['ThanhToan'] = tt_rows
    kiem_tra(d)
    return d


if __name__ == '__main__':
    pk = cong_khai(); kiem_tra(pk)
    ghi('cuahang', pk, 'CSDL CuaHang (cong khai) - cua hang do choi mo hinh, giong tinh than classicmodels')
    for so, seed in ((1, 20251101), (2, 20251102), (3, 20251103)):
        ghi(f'cuahang_an{so}', sinh_an(so, seed), f'CSDL CuaHang - bien the an {so}')
