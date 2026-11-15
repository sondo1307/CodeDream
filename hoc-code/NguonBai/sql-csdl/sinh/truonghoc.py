#!/usr/bin/env python3
"""Sinh CSDL TruongHoc: truonghoc.sql (công khai, nhỏ) + truonghoc_an1..3.sql (ẩn, lớn, nhiều bẫy).
Chạy: python3 csdl/sinh/truonghoc.py   (ghi file vào thư mục csdl/)
Tất cả đều tất định (random.Random với hạt cố định)."""
import os, random
from decimal import Decimal

RA = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

DDL = """CREATE TABLE GiaoVien (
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
"""

COT = {
    'GiaoVien': ['MaGV', 'HoTen', 'GioiTinh', 'NgaySinh', 'Email', 'SoDienThoai', 'MaToTruong'],
    'Lop': ['MaLop', 'Khoi', 'MaGVCN'],
    'HocSinh': ['MaHS', 'HoTen', 'GioiTinh', 'NgaySinh', 'MaLop', 'Email', 'SoDienThoai', 'DiaChi'],
    'MonHoc': ['MaMon', 'TenMon', 'SoTiet'],
    'Diem': ['MaHS', 'MaMon', 'HocKy', 'DiemSo'],
    'CLB': ['MaCLB', 'TenCLB'],
    'ThanhVienCLB': ['MaHS', 'MaCLB', 'NgayThamGia'],
}
THU_TU = ['GiaoVien', 'Lop', 'HocSinh', 'MonHoc', 'Diem', 'CLB', 'ThanhVienCLB']


def lit(v):
    if v is None: return 'NULL'
    if isinstance(v, (int, Decimal)): return str(v)
    if isinstance(v, float): return f'{v:.2f}'
    s = str(v)
    assert "'" not in s and '\\' not in s and '\t' not in s and '\n' not in s, s
    assert all(ord(ch) < 128 for ch in s), s  # không dấu
    return "'" + s + "'"


def ghi(ten, data, tieu_de):
    out = [f'-- {tieu_de}', '-- Sinh tự động bởi csdl/sinh/truonghoc.py, đừng sửa tay.', DDL]
    for t in THU_TU:
        rows = data[t]
        if not rows: continue
        out.append(f"INSERT INTO {t} ({', '.join(COT[t])}) VALUES")
        out.append(',\n'.join('(' + ', '.join(lit(v) for v in r) + ')' for r in rows) + ';\n')
    p = os.path.join(RA, ten + '.sql')
    s = '\n'.join(out)
    assert len(s.encode()) < 300_000
    open(p, 'w', encoding='utf-8').write(s)
    return p


# ---------------------------------------------------------------- công khai
def cong_khai():
    gv = [
        ('GV01', 'Nguyen Thi Lan', 'Nu', '1975-03-12', 'lan.nguyen@truong.edu.vn', '0912345678', None),
        ('GV02', 'Tran Van Hung', 'Nam', '1980-02-29', 'hungtv@truong.edu.vn', '0987 654 321', None),
        ('GV03', 'Le Thi Mai', 'Nu', '1988-11-20', 'mai.le@gmail.com', '0905111222', 'GV01'),
        ('GV04', 'Pham Minh Tuan', 'Nam', '1990-07-01', 'PhamMinhTuan@Yahoo.com', '0934 222 333', 'GV02'),
        ('GV05', 'Ton That Minh Khoa', 'Nam', '1985-12-31', 'khoa.ttm@truong.edu.vn', '0978123456', 'GV02'),
        ('GV06', 'Vu Ha', 'Nu', '1995-01-01', None, '0911000111', 'GV01'),
        ('GV07', 'Do Thi Thu Ha', 'Nu', '1992-05-15', 'thuha92@outlook.com', None, 'GV01'),
        ('GV08', 'HOANG VAN NAM', 'Nam', '1979-09-09', 'nam.hoang@truong.edu.vn', '0966 777 888', 'GV02'),
    ]
    lop = [('10A1', 10, 'GV03'), ('10A2', 10, 'GV06'), ('11A1', 11, 'GV04'),
           ('11A2', 11, None), ('12A1', 12, 'GV05'), ('12A2', 12, 'GV08')]
    hs = [
        ('HS01', 'Nguyen Van An', 'Nam', '2010-04-12', '10A1', 'an.nguyen@gmail.com', '0912000001', 'So 12 Tran Phu, Ha Dong, Ha Noi'),
        ('HS02', 'Tran Thi Binh', 'Nu', '2010-11-20', '10A1', 'BinhTran@Yahoo.com', '0987 000 002', 'So 5 Le Loi, Ngo Quyen, Hai Phong'),
        ('HS03', 'Le Hoang Cuong', 'Nam', '2010-01-01', '10A1', None, '0905000003', 'So 7 Quang Trung, Ha Dong, Ha Noi'),
        ('HS04', 'Pham Thu Dung', 'Nu', '2010-07-30', '10A2', 'dung.pham@gmail.com', None, 'So 21 Hai Ba Trung, Hoan Kiem, Ha Noi'),
        ('HS05', 'Ly Na', 'Nu', '2010-12-31', '10A2', 'lyna10@outlook.com', '0934 000 005', 'So 3 Ly Thuong Kiet, Tu Son, Bac Ninh'),
        ('HS06', 'Hoang Minh Duc', 'Nam', '2009-05-20', '11A1', 'hs06@truong.edu.vn', '0978000006', 'So 18 Nguyen Trai, Thanh Xuan, Ha Noi'),
        ('HS07', 'Nguyen Thi Ngoc Anh', 'Nu', '2009-11-21', '11A1', 'NgocAnh.Nguyen@GMAIL.com', '0911000007', 'So 9 Tran Phu, Ngo Quyen, Hai Phong'),
        ('HS08', 'Vu Quoc Viet', 'Nam', '2009-03-08', '11A1', None, None, 'So 44 Le Loi, Ha Dong, Ha Noi'),
        ('HS09', 'DANG THI HOA', 'Nu', '2009-09-02', '11A2', 'hoa.dang@gmail.com', '0966 000 009', 'So 2 Nguyen Trai, Tu Son, Bac Ninh'),
        ('HS10', 'Bui Gia Huy', 'Nam', '2008-02-29', '12A1', 'huybui08@outlook.com', '0912000010', 'So 15 Hai Ba Trung, Hoan Kiem, Ha Noi'),
        ('HS11', 'Do Khanh Linh', 'Nu', '2008-06-15', '12A1', 'linh.do@gmail.com', '0987000011', 'So 30 Quang Trung, Ngo Quyen, Hai Phong'),
        ('HS12', 'Ngo Van Son', 'Nam', '2007-10-10', '12A1', None, '0905 000 012', 'So 6 Ly Thuong Kiet, Thanh Xuan, Ha Noi'),
    ]
    mon = [('TOAN', 'Toan', 105), ('VAN', 'Ngu van', 105), ('ANH', 'Tieng Anh', 105),
           ('LY', 'Vat ly', 70), ('TIN', 'Tin hoc', 35)]
    d = [
        ('HS01', 'TOAN', 1, '8.00'), ('HS01', 'TOAN', 2, '9.50'), ('HS01', 'VAN', 1, '6.50'), ('HS01', 'ANH', 1, '7.25'),
        ('HS02', 'TOAN', 1, '5.00'), ('HS02', 'TOAN', 2, '4.75'), ('HS02', 'VAN', 1, '8.00'),
        ('HS03', 'TOAN', 1, '9.50'), ('HS03', 'LY', 1, '6.50'),
        ('HS04', 'TOAN', 1, '3.50'), ('HS04', 'VAN', 1, '6.25'), ('HS04', 'VAN', 2, '7.00'),
        ('HS06', 'TOAN', 1, '10.00'), ('HS06', 'LY', 1, '8.00'), ('HS06', 'ANH', 1, '4.99'),
        ('HS07', 'VAN', 1, '9.00'), ('HS07', 'ANH', 1, '8.00'), ('HS07', 'ANH', 2, '8.50'),
        ('HS09', 'TOAN', 1, '6.50'), ('HS09', 'LY', 2, '0.00'),
        ('HS10', 'TOAN', 1, '7.75'), ('HS10', 'VAN', 1, '5.00'),
        ('HS11', 'TOAN', 1, '8.00'), ('HS11', 'ANH', 1, '9.25'),
        ('HS12', 'LY', 1, '5.50'),
    ]
    clb = [('CLB1', 'Bong da'), ('CLB2', 'Tieng Anh'), ('CLB3', 'Lap trinh'), ('CLB4', 'Co vua')]
    tv = [
        ('HS01', 'CLB1', '2025-09-05'), ('HS01', 'CLB3', '2025-11-01'), ('HS03', 'CLB1', '2025-09-05'),
        ('HS04', 'CLB2', '2025-10-31'), ('HS06', 'CLB1', '2024-11-20'), ('HS06', 'CLB3', '2024-12-31'),
        ('HS07', 'CLB2', '2025-01-01'), ('HS09', 'CLB2', '2025-11-20'), ('HS10', 'CLB3', '2024-02-29'),
        ('HS11', 'CLB2', '2023-10-01'), ('HS11', 'CLB3', '2025-09-01'),
    ]
    d = [(a, b, c, Decimal(x)) for a, b, c, x in d]
    return dict(GiaoVien=gv, Lop=lop, HocSinh=hs, MonHoc=mon, Diem=d, CLB=clb, ThanhVienCLB=tv)


# ---------------------------------------------------------------- ẩn
HO = ['Nguyen', 'Tran', 'Le', 'Pham', 'Hoang', 'Vu', 'Vo', 'Dang', 'Bui', 'Do', 'Ho', 'Ngo', 'Duong', 'Ly', 'Phan', 'Trinh']
DEM_NAM = ['Van', 'Minh', 'Duc', 'Quoc', 'Gia', 'Hoang', 'Thanh', 'Huu', 'Tuan']
DEM_NU = ['Thi', 'Ngoc', 'Thu', 'Khanh', 'Bao', 'Mai', 'Phuong', 'Thanh']
TEN_NAM = ['An', 'Binh', 'Cuong', 'Dung', 'Hai', 'Hung', 'Khoa', 'Long', 'Nam', 'Phuc', 'Quan', 'Son', 'Tuan', 'Viet', 'Huy', 'Duc']
TEN_NU = ['Anh', 'Chi', 'Ha', 'Hoa', 'Lan', 'Linh', 'My', 'Ngoc', 'Nhung', 'Phuong', 'Trang', 'Vy', 'Yen', 'Na', 'Thao']
DUONG = ['Tran Phu', 'Le Loi', 'Quang Trung', 'Hai Ba Trung', 'Nguyen Trai', 'Ly Thuong Kiet', 'Tran Hung Dao', 'Le Duan']
NOI = [('Ha Dong', 'Ha Noi'), ('Hoan Kiem', 'Ha Noi'), ('Thanh Xuan', 'Ha Noi'), ('Cau Giay', 'Ha Noi'),
       ('Ngo Quyen', 'Hai Phong'), ('Le Chan', 'Hai Phong'), ('Tu Son', 'Bac Ninh'), ('Hai Chau', 'Da Nang')]
MON_DU = [('TOAN', 'Toan', 105), ('VAN', 'Ngu van', 105), ('ANH', 'Tieng Anh', 105), ('LY', 'Vat ly', 70),
          ('HOA', 'Hoa hoc', 70), ('SINH', 'Sinh hoc', 52), ('SU', 'Lich su', 52), ('DIA', 'Dia ly', 52),
          ('TIN', 'Tin hoc', 35), ('GDTC', 'The duc', 70)]
CLB_DU = ['Bong da', 'Tieng Anh', 'Lap trinh', 'Co vua', 'Bong ro', 'Am nhac', 'Mua', 'Nhiep anh',
          'Robotics', 'Tranh bien', 'Doc sach', 'Cau long']


class Sinh:
    def __init__(self, seed):
        self.r = random.Random(seed)
        self.r2 = random.Random(seed * 7 + 1)  # riêng cho ngày tham gia CLB (không làm lệch luồng ngẫu nhiên chính)
        self.email_da = set()

    def ten(self, gt, kieu=None):
        r = self.r
        ho = r.choice(HO)
        dem = DEM_NAM if gt == 'Nam' else DEM_NU
        ten = r.choice(TEN_NAM if gt == 'Nam' else TEN_NU)
        if kieu is None:
            x = r.random()
            kieu = 2 if x < 0.08 else 4 if x < 0.22 else 3
        if kieu == 2: p = [ho, ten]
        elif kieu == 4:
            d1, d2 = r.sample(dem, 2); p = [ho, d1, d2, ten]
            if r.random() < 0.3 and ho in ('Nguyen', 'Ton'): p = ['Ton', 'That', d1, ten]
        else: p = [ho, r.choice(dem), ten]
        return ' '.join(p)

    def email(self, hoten, nam, ma):
        r = self.r
        p = hoten.lower().split()
        kieu = r.randrange(6)
        if kieu == 0: e = f'{p[-1]}.{p[0]}@gmail.com'
        elif kieu == 1: e = ''.join(w.capitalize() for w in p) + '@Yahoo.com'
        elif kieu == 2: e = f'{ma.lower()}@truong.edu.vn'
        elif kieu == 3: e = f'{p[-1]}{nam % 100:02d}@outlook.com'
        elif kieu == 4: e = f'{p[-1].capitalize()}.{p[0].capitalize()}@GMAIL.com'
        else: e = f'{p[0]}_{p[-1]}{r.randrange(1, 99)}@gmail.com'
        while e.lower() in self.email_da:
            a, b = e.split('@'); e = f'{a}{r.randrange(2, 9)}@{b}'
        self.email_da.add(e.lower())
        return e

    def sdt(self, co_cach=0.25):
        r = self.r
        so = r.choice(['091', '098', '090', '093', '097', '096', '086', '070', '035', '038']) + ''.join(str(r.randrange(10)) for _ in range(7))
        if r.random() < co_cach: so = f'{so[:4]} {so[4:7]} {so[7:]}'
        return so

    def dia_chi(self):
        r = self.r
        q, tp = r.choice(NOI)
        return f'So {r.randrange(1, 200)} {r.choice(DUONG)}, {q}, {tp}'

    def ngay(self, nam, bat_dau=(1, 1), ket_thuc=(12, 31)):
        import datetime as dt
        a = dt.date(nam, *bat_dau); b = dt.date(nam, *ket_thuc)
        return (a + dt.timedelta(days=self.r.randrange((b - a).days + 1))).isoformat()

    def diem(self):
        r = self.r
        x = r.random()
        if x < 0.18: return Decimal(r.choice(['5.00', '6.50', '8.00']))          # đúng ngưỡng
        if x < 0.26: return Decimal(r.choice(['4.75', '4.99', '6.25', '6.49', '7.75', '7.99']))  # sát dưới ngưỡng
        if x < 0.29: return Decimal(r.choice(['0.00', '10.00']))
        v = min(10.0, max(0.0, r.gauss(6.6, 1.8)))
        return Decimal(str(round(v * 4) / 4)).quantize(Decimal('0.01'))


def an(seed, so_gv, lops, so_hs, so_mon, so_clb, extra):
    """lops: list of (MaLop, Khoi); extra: tên biến thể để thêm bẫy riêng."""
    g = Sinh(seed); r = g.r
    # --- Giáo viên: 3-4 tổ trưởng (MaToTruong NULL) + 1 hiệu trưởng NULL, còn lại có tổ trưởng
    gv = []
    so_tt = 4 if so_gv >= 20 else 3
    for i in range(1, so_gv + 1):
        ma = f'GV{i:02d}'
        gt = r.choice(['Nam', 'Nu'])
        ht = g.ten(gt)
        if r.random() < 0.1: ht = ht.upper()
        ns = g.ngay(r.randrange(1966, 1999))
        em = None if r.random() < 0.12 else g.email(ht, int(ns[:4]), ma)
        sd = None if r.random() < 0.1 else g.sdt(0.35)
        tt = None if i <= so_tt + 1 else f'GV{r.randrange(1, so_tt + 1):02d}'
        gv.append([ma, ht, gt, ns, em, sd, tt])
    gv[1][3] = '1980-02-29'; gv[-1][3] = '1999-11-20'; gv[-2][3] = '1985-12-31'; gv[-3][3] = '1990-01-01'
    gv[2][1] = 'Ton That Minh Khoa'; gv[2][2] = 'Nam'
    gv[-4][1] = 'Vu Ha'; gv[-4][2] = 'Nu'
    # --- Lớp: GVCN ngẫu nhiên không trùng, 1 lớp không GVCN
    ung = [x[0] for x in gv[so_tt + 1:]]; r.shuffle(ung)
    lop = []
    for k, (ml, kh) in enumerate(lops):
        lop.append([ml, kh, ung[k % len(ung)]])
    lop_rong = {lops[-1][0], lops[len(lops) // 2][0]}  # lớp không có học sinh
    k = r.randrange(len(lop))
    while lop[k][0] in lop_rong: k = (k + 1) % len(lop)   # lớp không GVCN phải có học sinh (bẫy JOIN mất học sinh)
    lop[k][2] = None
    if extra == 'an3':  # 1 GV chủ nhiệm 2 lớp, cả 2 lớp đều có học sinh
        j = len(lop) - 2
        assert lop[j][0] not in lop_rong and j != k and lop[0][2] is not None
        lop[j][2] = lop[0][2]
    lop_co = [x for x in lops if x[0] not in lop_rong]
    # --- Học sinh
    hs = []
    nam_khoi = {10: 2010, 11: 2009, 12: 2008}
    for i in range(1, so_hs + 1):
        ma = f'HS{i:03d}'
        ml, kh = lop_co[(i - 1) % len(lop_co)] if i <= len(lop_co) else r.choice(lop_co)
        gt = r.choice(['Nam', 'Nu'])
        ht = g.ten(gt)
        if r.random() < 0.06: ht = ht.upper()
        nam = nam_khoi[kh] - (1 if r.random() < 0.08 else 0)
        ns = g.ngay(nam)
        em = None if r.random() < 0.2 else g.email(ht, nam, ma)
        sd = None if r.random() < 0.15 else g.sdt()
        hs.append([ma, ht, gt, ns, ml, em, sd, g.dia_chi()])
    # bẫy chung về ngày sinh
    da_dat = set()
    def dat(idx, khoi_muon, ngay):
        # chọn hs đầu tiên ở khối mong muốn kể từ idx (mỗi hs chỉ đặt 1 lần)
        for h in hs[idx:] + hs[:idx]:
            if dict(lops)[h[4]] == khoi_muon and h[0] not in da_dat:
                h[3] = ngay; da_dat.add(h[0]); return h
    dat(3, 12, '2008-02-29')
    dat(6, 10, '2010-11-20')   # sinh nhật đúng hôm nay
    dat(9, 11, '2009-11-21')   # ngày mai
    dat(12, 12, '2008-11-19')  # hôm qua
    dat(15, 10, '2010-12-31')
    dat(18, 11, '2009-01-01')
    dat(21, 10, '2010-11-30')
    # tên đặc biệt
    hs[4][1] = 'Ly Na'; hs[4][2] = 'Nu'
    hs[7][1] = 'Nguyen Thi Ngoc Anh'; hs[7][2] = 'Nu'
    hs[10][1] = 'tran van binh'; hs[10][2] = 'Nam'
    hs[13][1] = 'DANG THI HOA'; hs[13][2] = 'Nu'
    # trùng họ tên (2 hs khác lớp cùng tên) -> bẫy GROUP BY HoTen
    hs[20][1] = hs[2][1]; hs[20][2] = hs[2][2]
    if hs[20][4] == hs[2][4]:
        hs[20][4] = next(x[0] for x in lop_co if x[0] != hs[2][4])
    if extra == 'an2':
        hs[2][1] = hs[20][1] = 'Vu Duc Long'; hs[2][2] = hs[20][2] = 'Nam'
        hs[25][1] = hs[2][1]; hs[25][2] = hs[2][2]       # 3 người cùng tên
        hs[26][1] = gv[5][1]; hs[26][2] = gv[5][2]       # hs trùng tên giáo viên
        hs[27][1] = hs[27][1].lower()
    an4 = {}
    if extra == 'an4':
        # tròn 17 tuổi đúng hôm nay: FLOOR(DATEDIFF/365.25) ra 16 (bẫy sql09-07)
        an4['tron17'] = dat(24, 12, '2008-11-20')[0]
        # 2 học sinh khác lớp trùng CẢ họ tên lẫn ngày sinh (bẫy UNION (Thang, HoTen, NgaySinh) ở sql10-11)
        khoi = dict(lops)
        cap = next((i, j) for i in range(28, so_hs) for j in range(i + 1, so_hs)
                   if hs[i][0] not in da_dat and hs[j][0] not in da_dat
                   and khoi[hs[i][4]] == khoi[hs[j][4]] and hs[i][4] != hs[j][4])
        i, j = cap
        hs[j][1], hs[j][2], hs[j][3] = hs[i][1], hs[i][2], hs[i][3]
        da_dat.update({hs[i][0], hs[j][0]})
        an4['trung_ten_ngay'] = (hs[i][0], hs[j][0])
    # --- Môn học
    mon = [list(m) for m in MON_DU[:so_mon]]
    mon_khong_diem = mon[-1][0]
    # --- Điểm
    diem = {}
    ma_mon = [m[0] for m in mon[:-1]]
    khong_diem = set(h[0] for h in r.sample(hs, max(3, so_hs // 10)))
    for h in hs:
        if h[0] in khong_diem: continue
        for mm in r.sample(ma_mon, r.randrange(2, 5)):
            diem[(h[0], mm, 1)] = g.diem()
            if r.random() < 0.7: diem[(h[0], mm, 2)] = g.diem()
    # hs chỉ có điểm HK2 (không có HK1)
    co = [h[0] for h in hs if h[0] not in khong_diem]
    a = co[1]
    for k in [k for k in diem if k[0] == a]: del diem[k]
    diem[(a, 'TOAN', 2)] = Decimal('6.50')
    # 2 hs có bộ điểm giống hệt -> hòa điểm trung bình
    b, c = co[2], co[3]
    for k in [k for k in diem if k[0] in (b, c)]: del diem[k]
    for x in (b, c):
        diem[(x, 'TOAN', 1)] = Decimal('8.00'); diem[(x, 'VAN', 1)] = Decimal('7.00'); diem[(x, 'ANH', 1)] = Decimal('9.00')
    # hs có tất cả điểm = 5.00 (đúng ngưỡng đạt)
    e = co[4]
    for k in [k for k in diem if k[0] == e]: diem[k] = Decimal('5.00')
    # hs đạt 10 ở 2 môn (hòa điểm cao nhất)
    diem[(co[5], 'TOAN', 1)] = Decimal('10.00'); diem[(co[6], 'TOAN', 1)] = Decimal('10.00')
    if extra == 'an2':  # ranh giới dày đặc
        for i, x in enumerate(co[7:19]):
            diem[(x, 'LY', 1)] = Decimal(['4.99', '5.00', '5.01', '6.49', '6.50', '6.51', '7.99', '8.00', '8.01', '0.00', '10.00', '5.00'][i])
    if extra == 'an4':
        an4_diem(hs, diem, co, khong_diem, mon, an4, r)
    diem_rows = [(k[0], k[1], k[2], v) for k, v in sorted(diem.items())]
    # --- CLB
    clb = [[f'CLB{i:02d}', CLB_DU[i - 1]] for i in range(1, so_clb + 1)]
    clb_rong = clb[-1][0]
    khoi_hs = {h[0]: dict(lops)[h[4]] for h in hs}
    def bat_dau(ma):  # ngày sớm nhất có thể tham gia CLB: tháng 9 năm vào lớp 10
        import datetime as dt
        return dt.date(2025 - (khoi_hs[ma] - 10), 9, 1)
    def ngay_tg(ma):
        import datetime as dt
        a = bat_dau(ma); b = dt.date(2025, 11, 20)
        return (a + dt.timedelta(days=g.r2.randrange((b - a).days + 1))).isoformat()
    tv = {}
    for h in hs:
        x = r.random()
        n = 0 if x < 0.3 else 1 if x < 0.7 else 2 if x < 0.92 else 3
        for cl in r.sample([c_[0] for c_ in clb[:-1]], n):
            y = r.choice([2023, 2024, 2025]); r.random()  # giữ nguyên luồng ngẫu nhiên chính
            tv[(h[0], cl)] = ngay_tg(h[0])
    # ngày biên (chọn học sinh đã vào trường trước ngày đó)
    for i, nd in enumerate(['2024-02-29', '2024-12-31', '2025-01-01', '2025-11-20', '2025-10-31', '2025-11-01', '2024-11-20']):
        h = next(x for x in hs[i * 3:] + hs if bat_dau(x[0]).isoformat() <= nd and x[0] != hs[-1][0])
        tv[(h[0], clb[i % (so_clb - 1)][0])] = nd
    # hs tham gia mọi CLB (trừ CLB rỗng)
    for cl in clb[:-1]:
        tv.setdefault((hs[-1][0], cl[0]), (bat_dau(hs[-1][0]) + __import__('datetime').timedelta(days=4)).isoformat())
    tv_rows = [(k[0], k[1], v) for k, v in sorted(tv.items())]
    for x in tv_rows: assert bat_dau(x[0]).isoformat() <= x[2] <= '2025-11-20', x
    # email khớp với họ tên sau khi đã đặt tên đặc biệt (giữ NULL nếu đang NULL)
    for row, i_ten, i_ns, i_em in [(x, 1, 3, 4) for x in gv] + [(x, 1, 3, 5) for x in hs]:
        if row[i_em] is None: continue
        dau = row[i_em].split('@')[0].lower().replace('.', ' ').replace('_', ' ')
        w = row[i_ten].lower().split()
        if row[0].lower() in dau or (w[-1] in dau and w[0] in dau) or dau.startswith(''.join(w)): continue
        g.email_da.discard(row[i_em].lower()); row[i_em] = g.email(row[i_ten], int(row[i_ns][:4]), row[0])
    # kiểm tra các bẫy đã hứa
    assert co[1] == 'HS002' and not any(k[0] == 'HS002' and k[2] == 1 for k in diem)
    nul = [x for x in lop if x[2] is None]; assert len(nul) == 1 and nul[0][0] not in lop_rong
    for x in tv_rows: assert x[1] != clb_rong
    return dict(GiaoVien=[tuple(x) for x in gv], Lop=[tuple(x) for x in lop], HocSinh=[tuple(x) for x in hs],
                MonHoc=[tuple(m) for m in mon], Diem=diem_rows, CLB=[tuple(x) for x in clb], ThanhVienCLB=tv_rows), \
        dict(lop_rong=sorted(lop_rong), mon_khong_diem=mon_khong_diem, clb_rong=clb_rong, khong_diem=sorted(khong_diem), **an4)


def an4_diem(hs, diem, co, khong_diem, mon, an4, r):
    """Bẫy riêng của an4 (thêm sau khi duyệt): môn chỉ có điểm HK2, hoà đầu lớp, hoà ở ranh giới hạng 2,
    trùng tên cùng lớp, đổi mã môn Vat ly."""
    D = Decimal
    # 1. Môn SINH chỉ có điểm học kỳ 2 (bẫy `WHERE HocKy = 1 OR HocKy IS NULL` ở sql07-12)
    for k in [k for k in diem if k[1] == 'SINH' and k[2] == 1]: del diem[k]
    assert len([k for k in diem if k[1] == 'SINH']) >= 3
    # 2. Chọn 3 lớp đông học sinh có điểm HK1 (bỏ qua các học sinh bẫy khác)
    dac_biet = set(co[1:7]) | set(an4['trung_ten_ngay']) | {an4['tron17']}
    def co_hk1(m): return any(k[0] == m and k[2] == 1 for k in diem)
    theo_lop = {}
    for h in hs:
        if h[0] in khong_diem or h[0] in dac_biet or not co_hk1(h[0]): continue
        theo_lop.setdefault(h[4], []).append(h[0])
    lops = sorted([l for l in theo_lop if len(theo_lop[l]) >= 4], key=lambda l: (-len(theo_lop[l]), l))
    X, Y, Z = lops[:3]
    def dat_diem(m, ds):
        for k in [k for k in diem if k[0] == m]: del diem[k]
        for mm, v in ds: diem[(m, mm, 1)] = D(v)
    # lớp X: hạng 1 duy nhất, HAI bạn đồng hạng 2 (bẫy COUNT(>=) <= 2 ở sql13-16)
    a, b, c = theo_lop[X][:3]
    dat_diem(a, [('TOAN', '9.90'), ('VAN', '9.90')])
    dat_diem(b, [('TOAN', '9.80'), ('ANH', '9.80')])
    dat_diem(c, [('TOAN', '9.80'), ('ANH', '9.80')])
    # lớp Y: HAI bạn đồng hạng 1 (bẫy LIMIT 1 ở sql13-09, đếm DISTINCT ở sql13-16)
    a, b, c = theo_lop[Y][:3]
    dat_diem(a, [('VAN', '9.90'), ('ANH', '9.90')])
    dat_diem(b, [('VAN', '9.90'), ('ANH', '9.90')])
    dat_diem(c, [('VAN', '9.80'), ('HOA', '9.80')])
    # lớp Z: hạng 1 duy nhất, có một bạn CÙNG LỚP trùng họ tên (bẫy GROUP BY MaLop, HoTen ở sql13-09)
    t, u = theo_lop[Z][:2]
    dat_diem(t, [('TOAN', '9.70'), ('LY', '9.70'), ('VAN', '9.70')])
    ht = {h[0]: h for h in hs}
    ht[u][1], ht[u][2] = ht[t][1], ht[t][2]
    # kiểm tra: các bạn khác trong 3 lớp đều thấp hơn hẳn
    def tb(m, chi_hk1):
        v = [x for k, x in diem.items() if k[0] == m and (k[2] == 1 or not chi_hk1)]
        return sum(v) / len(v) if v else None
    for L, nguong, top in [(X, D('9.80'), theo_lop[X][:3]), (Y, D('9.80'), theo_lop[Y][:3]), (Z, D('9.70'), [t])]:
        for h in hs:
            if h[4] != L or h[0] in top: continue
            for f in (True, False):
                x = tb(h[0], f)
                assert x is None or round(x, 2) < nguong - D('0.1'), (L, h[0], x)
    # 3. Đổi mã môn Vat ly: LY -> VLY (bẫy chép cứng MaMon = 'LY' ở sql04-11, đề lọc theo TenMon)
    for m in mon:
        if m[0] == 'LY': m[0] = 'VLY'
    for k in [k for k in diem if k[1] == 'LY']: diem[(k[0], 'VLY', k[2])] = diem.pop(k)
    an4.update(lopX=X, lopY=Y, lopZ=Z, trung_ten_cung_lop=(t, u))


def lop_ds(spec):
    out = []
    for kh, ten in spec:
        for t in ten: out.append((f'{kh}{t}', kh))
    return out


if __name__ == '__main__':
    print(ghi('truonghoc', cong_khai(), 'CSDL TruongHoc (công khai)'))
    cfg = {
        'truonghoc_an1': (101, 16, lop_ds([(10, ['A1', 'A2', 'A3', 'D1']), (11, ['A1', 'A2', 'A3']), (12, ['A1', 'A2', 'A3'])]), 40, 7, 6, 'an1'),
        'truonghoc_an2': (202, 20, lop_ds([(10, ['A1', 'A2', 'A3']), (11, ['A1', 'A2', 'D1']), (12, ['A1', 'A2'])]), 50, 8, 8, 'an2'),
        'truonghoc_an3': (303, 25, lop_ds([(10, ['A1', 'A2', 'A3', 'A4']), (11, ['A1', 'A2', 'A3', 'A4']), (12, ['A1', 'A2', 'A3', 'A4', 'D1'])]), 65, 10, 10, 'an3'),
        'truonghoc_an4': (404, 18, lop_ds([(10, ['A1', 'A2', 'A3']), (11, ['A1', 'A2', 'A3']), (12, ['A1', 'A2', 'A3', 'D1'])]), 48, 9, 7, 'an4'),
    }
    for ten, (seed, ngv, lops, nhs, nmon, nclb, ex) in cfg.items():
        data, info = an(seed, ngv, lops, nhs, nmon, nclb, ex)
        print(ghi(ten, data, f'CSDL TruongHoc - biến thể ẩn {ten[-1]}'), {t: len(data[t]) for t in THU_TU}, info)
