"""Sinh cuahang_an4.sql - ban an thu 4 cua ho CuaHang: CUNG DDL voi cuahang.sql (lay tu cuahang.py), du lieu moi,
thiet ke de BAT cac loi giai sai con lot qua an1..an3 (xem ket-qua-duyet.md).

    python3 csdl/sinh/cuahang_an4.py   -> chi ghi csdl/cuahang_an4.sql (seed co dinh, khong dung toi an1..an3)

Bay cua an4:
- DOI MA DONG SAN PHAM: 1 Xe mo hinh, 2 May bay mo hinh (giu de bai sql02-09 dung cau chuyen), 3 Board game,
  4 Tau hoa mo hinh, 5 Do choi go (MoTa NULL, khong SP), 6 Tau thuyen mo hinh, 7 Do choi lap rap.
  -> chep cung MaDong = 5 cho 'Board game' / MaDong <= 5 / MaDong = 1 thay 'Xe%' (co 'Mo to Ducati' o dong 1) bi bat.
- Ten: 'Tau san bay Midway 1:720' (bat '%1:72%'), 'May bay ATR 72' khong co ti le (bat '%72').
- MaDH KHONG tang theo NgayDat (hoan doi ma) -> bat sap theo MaDH thay NgayDat va nguoc lai.
- Cay quan ly sau 6 tang (NVKD 1013 -> 1020 -> 1027 deu la 'Nhan vien kinh doanh').
- 7 khach MaNVPhuTrach NULL (nhom NULL dong hon moi NV: max 5, 2 NV dong hang 5).
- GiaBan dung bang trung binh toan bang (LR005) va dung bang trung binh dong (TT006). Lai dung 60% (BG003).
- Khach tong mua dung 3 000 000 (KH 12) va 10 000 000 (KH 17, han muc 10 000 000 -> DuNo = HanMuc).
- KH 8 va KH 12 cung con no 3 000 000. KH 27 dat coc (tra thua 2 000 000 cho don Tam giu).
- KH 14, 31 cung DonGanNhat 2024-06-15, ten xep nguoc ma. KH 9 (NULL rep, han muc 0) con no -> PhanTram NULL.
- Hoa o vi tri dan dau: dong Xe (XM002 = XM005 tong SL), van phong BK (1018 = 1025 doanh so).
  XM003 / XM007 trung ten 'Xe Vespa 1:24' cung dong.
- Dong 4 'Tau hoa mo hinh': moi SP deu tung ban nhung chi trong don chua giao / huy (TH003 chi trong don huy).
- Don Tam giu khong co dong chi tiet (KH 3, 2025-11-05).
- Thanh toan 2023-12-31, 2024-01-01, 2024-02-29, 2024-12-31, 2025-11-19; 2 khoan cung ngay 2024-05-20 ma
  MaThanhToan xep nguoc MaKH.
- Thang 8/2024 va 4/2025 khong co don.
"""
import datetime as dt
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cuahang as CH  # noqa: E402

R, D, HOM_NAY = CH.R, CH.D, CH.HOM_NAY
lam_tron = CH.lam_tron


def sinh_an4(seed=20251104):
    rd = random.Random(seed)
    d = {b: [] for b in CH.THU_TU}

    d['VanPhong'] = [R('VanPhong', *v) for v in CH.VAN_PHONG]

    # ---------------- NhanVien
    da_dung = set()

    def ten_nguoi():
        while True:
            t = f'{rd.choice(CH.HO)} {rd.choice(CH.DEM)} {rd.choice(CH.TEN)}'
            if t not in da_dung:
                da_dung.add(t)
                return t

    def email(ten, ma):
        p = ten.lower().split()
        return f'{p[-1]}.{p[0][0]}{p[1][0]}{ma % 100:02d}@cuahang.vn'

    nv = []

    def them(ma, cv, vp, ql, ngay, luong, ten=None, em='auto'):
        ten = ten or ten_nguoi()
        nv.append(R('NhanVien', ma, ten, email(ten, ma) if em == 'auto' else em, cv, vp, ql, D(ngay), luong))

    them(1001, 'Giam doc', 'HN', None, '2014-04-01', 64000000)
    them(1002, 'Pho giam doc kinh doanh', 'HN', 1001, '2015-05-11', 41000000)
    them(1003, 'Pho giam doc tai chinh', 'HCM', 1001, '2016-08-22', 41000000)
    tp = {'HN': 1004, 'HCM': 1005, 'DN': 1006, 'SG': 1007, 'TK': 1008, 'BK': 1009}
    luong_tp = {'HN': 28000000, 'HCM': 28000000, 'DN': 26500000, 'SG': 31000000, 'TK': 30000000, 'BK': 24500000}
    for vp, ma in tp.items():
        them(ma, 'Truong phong kinh doanh', vp, 1002,
             CH.ngay_ngau_nhien(rd, D('2016-01-01'), D('2021-12-31')).isoformat(), luong_tp[vp])
    them(1010, 'Ke toan truong', 'HCM', 1003, '2018-03-05', 27000000)
    them(1011, 'Ke toan', 'HCM', 1010, '2024-02-29', 15000000, em=None)
    them(1012, 'Ke toan', 'HN', 1010, '2020-07-01', 14500000)
    # nhan vien kinh doanh: (ma, vp, quan ly, luong, ngay vao lam)
    kd = [
        (1013, 'HN', 1004, 16000000, '2018-04-02'),
        (1014, 'HCM', 1005, 18000000, '2019-01-14'),
        (1015, 'DN', 1006, 11500000, '2020-06-08'),
        (1016, 'SG', 1007, 14000000, '2021-03-15'),
        (1017, 'TK', 1008, 13000000, '2022-09-01'),
        (1018, 'BK', 1009, 10000000, '2023-02-20'),
        (1019, 'HN', 1004, 12000000, '2021-11-29'),   # dung nguong 12 000 000 (sql03-13)
        (1020, 'HN', 1013, 13500000, '2022-05-16'),   # duoi quyen NVKD 1013 (tang 5)
        (1021, 'HCM', 1005, 15000000, '2020-10-05'),
        (1022, 'DN', 1006, 18000000, '2019-08-19'),   # dong luong cao nhat voi 1014
        (1023, 'SG', 1007, 9500000, '2023-07-03'),
        (1024, 'HCM', 1005, 11000000, '2024-12-31'),
        (1025, 'BK', 1009, 9000000, '2025-01-01'),
        (1026, 'HN', 1004, 15000000, '2019-12-09'),   # cung luong 1021, ten xep TRUOC
        (1027, 'HN', 1020, 9000000, '2024-04-22'),    # duoi quyen 1020 (tang 6)
        (1028, 'DN', 1006, 10500000, '2025-03-03'),
        (1029, 'HCM', 1005, 12500000, '2023-10-30'),
        (1030, 'SG', 1007, 9000000, '2025-11-20'),    # vao lam hom nay
    ]
    for ma, vp, ql, luong, ngay in kd:
        ten = {1021: 'Vu Thanh Son', 1026: 'Dang Bao Tram'}.get(ma)  # 'Dang' < 'Vu' nhung 1026 > 1021
        them(ma, 'Nhan vien kinh doanh', vp, ql, ngay, luong, ten=ten)
    nv[[x['MaNV'] for x in nv].index(1024)]['Email'] = None
    d['NhanVien'] = nv

    # ---------------- DongSanPham (DOI MA)
    d['DongSanPham'] = [R('DongSanPham', *v) for v in [
        (1, 'Xe mo hinh', 'Mo hinh o to, xe may, xe buyt ti le 1:12 den 1:64'),
        (2, 'May bay mo hinh', 'May bay dan dung, truc thang, ti le 1:72 den 1:400'),
        (3, 'Board game', 'Tro choi ban co cho nhom ban'),
        (4, 'Tau hoa mo hinh', 'Dau may, toa xe va duong ray'),
        (5, 'Do choi go', None),
        (6, 'Tau thuyen mo hinh', 'Tau thuy, thuyen buom trung bay'),
        (7, 'Do choi lap rap', 'Bo lap rap tu cac manh nho'),
    ]]

    # ---------------- SanPham
    ds = [
        ('XM001', 'Xe Vinfast VF8 1:18', 1), ('XM002', 'Xe Honda Cub 1:12', 1), ('XM003', 'Xe Vespa 1:24', 1),
        ('XM004', 'Xe Toyota Camry 1:43', 1), ('XM005', 'Xe Ferrari F40 1:24', 1), ('XM006', 'Xe buyt hai tang 1:64', 1),
        ('XM007', 'Xe Vespa 1:24', 1), ('XM008', 'Mo to Ducati Monster 1:12', 1), ('XM009', 'Xe Porsche 911 1:18', 1),
        ('XM010', 'Xe Jeep Willys 1:24', 1), ('XM011', 'Xe Mini Cooper 1:43', 1), ('XM012', 'Xe cuu thuong 1:64', 1),
        ('MB001', 'May bay Boeing 787 1:200', 2), ('MB002', 'May bay Airbus A321 1:400', 2),
        ('MB003', 'Truc thang UH-1 1:72', 2), ('MB004', 'May bay ATR 72', 2), ('MB005', 'May bay Spitfire 1:72', 2),
        ('MB006', 'May bay Concorde 1:144', 2), ('MB007', 'Khinh khi cau 1:144', 2), ('MB008', 'May bay Boeing 787 1:400', 2),
        ('BG001', 'Co ty phu ban thuong', 3), ('BG002', 'Ma soi ban du lich', 3), ('BG003', 'Co tuong ban cao cap', 3),
        ('BG004', 'Co vua ban thuong', 3), ('BG005', 'O an quan ban du lich', 3), ('BG006', 'Meo no ban thuong', 3),
        ('BG007', 'Co ca ngua ban cao cap', 3),
        ('TH001', 'Tau hoa Thong Nhat HO', 4), ('TH002', 'Dau may D19E N', 4), ('TH003', 'Bo duong ray N', 4),
        ('TT001', 'Tau Titanic 1:700', 6), ('TT002', 'Thuyen buom Mayflower 1:100', 6), ('TT003', 'Tau Bach Dang 1:350', 6),
        ('TT004', 'Thuyen rong 1:100', 6), ('TT005', 'Tau san bay Midway 1:720', 6), ('TT006', 'Tau ngam U-Boat 1:350', 6),
        ('TT007', 'Tau du lich Ha Long 1:100', 6),
        ('LR001', 'Bo lap rap Chua Mot Cot 500 manh', 7), ('LR002', 'Bo lap rap Robot 250 manh', 7),
        ('LR003', 'Bo lap rap Xe cuu hoa 100 manh', 7), ('LR004', 'Bo lap rap Lau dai 1000 manh', 7),
        ('LR005', 'Bo lap rap Tram vu tru 500 manh', 7), ('LR006', 'Bo lap rap Ben cang 250 manh', 7),
        ('LR007', 'Bo lap rap Vuon thu 100 manh', 7),
    ]
    sp = []
    for ma, ten, md in ds:
        gn = lam_tron(rd.choice([rd.randint(40, 200), rd.randint(150, 600), rd.randint(400, 1400)]) * 1000, 5000)
        gb = lam_tron(gn * rd.uniform(1.25, 1.9), 5000)
        if gb == lam_tron(gn * 1.6, 5000) and gb == gn * 1.6:
            gb += 5000  # tranh lai dung 60% ngoai BG003
        sp.append(R('SanPham', ma, ten, md, rd.choice(CH.NCC), rd.randint(1, 120), gn, gb))
    S = {x['MaSP']: x for x in sp}
    S['XM008']['NhaCungCap'] = None; S['BG007']['NhaCungCap'] = None
    S['LR001']['SoLuongTon'] = 0; S['TH003']['SoLuongTon'] = 0; S['XM004']['SoLuongTon'] = 0
    # sql02-09: dong 1/2 ton dung 20, 19, 1
    S['MB004']['SoLuongTon'] = 20; S['XM006']['SoLuongTon'] = 19; S['MB003']['SoLuongTon'] = 1
    S['XM010']['SoLuongTon'] = 20
    S['BG003'].update(GiaNhap=500000, GiaBan=800000)          # lai dung 60%
    S['BG004'].update(GiaNhap=90000, GiaBan=150000)
    S['BG002'].update(GiaNhap=50000, GiaBan=85000)
    S['MB001'].update(GiaNhap=650000, GiaBan=1000000)
    S['XM002'].update(GiaNhap=180000, GiaBan=290000); S['XM005'].update(GiaNhap=320000, GiaBan=520000)
    S['XM003'].update(GiaNhap=150000, GiaBan=250000); S['XM007'].update(GiaNhap=160000, GiaBan=260000)
    S['TT002']['GiaBan'] = S['TT002']['GiaNhap']               # lai 0
    for x in sp:  # khong co lai dung 60% ngoai BG003
        if x['MaSP'] != 'BG003' and x['GiaBan'] == x['GiaNhap'] * 1.6:
            x['GiaBan'] += 5000
    # sql06-10: TT006 dung bang trung binh dong 6
    tt = [x for x in sp if x['MaDong'] == 6 and x['MaSP'] != 'TT006']
    while sum(x['GiaBan'] for x in tt) % (len(tt) * 5000):
        S['TT003']['GiaBan'] += 5000
    S['TT006']['GiaBan'] = sum(x['GiaBan'] for x in tt) // len(tt)
    S['TT006']['GiaNhap'] = min(S['TT006']['GiaNhap'], lam_tron(S['TT006']['GiaBan'] / 1.45, 5000))
    # sql06-01: LR005 dung bang trung binh ca bang
    khac = [x for x in sp if x['MaSP'] != 'LR005']
    while sum(x['GiaBan'] for x in khac) % (len(khac) * 1000):
        S['LR004']['GiaBan'] += 5000
    S['LR005']['GiaBan'] = sum(x['GiaBan'] for x in khac) // len(khac)
    S['LR005']['GiaNhap'] = lam_tron(S['LR005']['GiaBan'] / 1.5, 5000)
    for x in sp:
        assert x['GiaBan'] >= x['GiaNhap'], x
    d['SanPham'] = sp
    gia = {x['MaSP']: x['GiaBan'] for x in sp}

    # ---------------- KhachHang (56 khach, < 100 vi sql02-03 them MaKH 100)
    so_kh = 56
    null_rep = {9, 23, 50, 51, 54, 55, 56}
    kh = []
    da_ten = set()
    for i in range(1, so_kh + 1):
        qg = rd.choice(CH.QG_TRONG_SO)
        tpho = rd.choice(CH.TP_THEO_QG[qg])
        if qg == 'Viet Nam':
            while True:
                t = f'{rd.choice(CH.TIEN_TO_KH)} {rd.choice(CH.HAU_TO_KH)}'
                if t not in da_ten and t not in ('Shop Sao Mai', 'Cua hang Bon Mua'):
                    break
            lh = ten_nguoi()
            dthoai = '09' + ''.join(str(rd.randint(0, 9)) for _ in range(8))
        else:
            while True:
                t = f'{tpho} {rd.choice(CH.TEN_NN_KH)}'
                if t not in da_ten:
                    break
            lh = rd.choice(CH.TEN_NN[qg])
            dthoai = '+' + str(rd.randint(10, 99)) + ' ' + ''.join(str(rd.randint(0, 9)) for _ in range(8))
        da_ten.add(t)
        han = rd.choice([10, 15, 20, 25, 30, 40, 45, 60, 75, 90]) * 1_000_000
        kh.append(R('KhachHang', i, t, lh, dthoai, tpho, qg, None, han))
    K = {x['MaKH']: x for x in kh}
    K[14].update(TenKH='Shop Sao Mai', ThanhPho='Ha Noi', QuocGia='Viet Nam')
    K[31].update(TenKH='Cua hang Bon Mua', ThanhPho='Hue', QuocGia='Viet Nam')
    K[17]['HanMucTinDung'] = 10_000_000
    K[11]['NguoiLienHe'] = None; K[19]['DienThoai'] = None; K[36]['DienThoai'] = None
    for m in null_rep:
        K[m]['HanMucTinDung'] = 0
    K[23]['HanMucTinDung'] = 20_000_000          # NULL rep nhung co han muc va co don
    # phan cong nhan vien: max 5 (1013, 1021 dong hang), 1018 / 1025 moi nguoi dung 1 khach (40 / 44)
    so_khach = {1013: 5, 1021: 5, 1014: 4, 1015: 4, 1016: 4, 1017: 3, 1019: 4, 1020: 3, 1022: 4, 1023: 3,
                1024: 3, 1026: 3, 1027: 2}
    slot = [m for m, c in so_khach.items() for _ in range(c)]
    rd.shuffle(slot)
    con = [m for m in range(1, so_kh + 1) if m not in null_rep and m not in (40, 44)]
    assert len(con) == len(slot), (len(con), len(slot))
    for m, n in zip(con, slot):
        K[m]['MaNVPhuTrach'] = n
    K[40]['MaNVPhuTrach'] = 1018; K[44]['MaNVPhuTrach'] = 1025
    K[40].update(ThanhPho='Bangkok', QuocGia='Thai Lan'); K[44].update(ThanhPho='Chiang Mai', QuocGia='Thai Lan')
    d['KhachHang'] = kh

    # ---------------- DonHang + ChiTiet
    khong_don = {6, 13, 50, 51, 52, 53, 54, 55, 56}
    kiem_soat = {3, 5, 8, 9, 12, 14, 17, 27, 31, 35, 40, 44}
    pool_kh = [m for m in range(1, so_kh + 1) if m not in khong_don and m not in kiem_soat]
    khong_ban = {'XM011', 'MB007', 'BG007', 'TT007', 'LR001', 'LR007', 'XM004'}
    rieng = {'XM002', 'XM003', 'XM005', 'XM007', 'TH001', 'TH002', 'TH003'}
    pool_sp = [x['MaSP'] for x in sp if x['MaSP'] not in khong_ban | rieng]
    thang_trong = {(2024, 8), (2025, 4)}

    don = []   # dict: NgayDat, NgayCanGiao, NgayGiao, TrangThai, GhiChu, MaKH, ct=[(MaSP, SL, DonGia)]

    def dg_ngau(msp):
        p = gia[msp]
        return p if rd.random() < 0.6 else max(lam_tron(p * rd.uniform(0.85, 0.98), 1000), 1000)

    def them_don(nd, tt, mkh, ct, giao=None, gc=None, cg=None):
        nd = D(nd) if isinstance(nd, str) else nd
        assert (nd.year, nd.month) not in thang_trong, nd
        cg = cg or nd + dt.timedelta(days=rd.randint(5, 10))
        ng = None
        if tt == 'Da giao':
            if giao == 'dung_han':
                ng = cg
            elif giao == 'tre':
                ng = cg + dt.timedelta(days=rd.randint(2, 6)); gc = gc or 'Giao tre do thieu hang'
            elif giao == 'cung_ngay':
                ng = nd
            else:
                ng = nd + dt.timedelta(days=rd.randint(1, 9) + (rd.randint(3, 7) if rd.random() < 0.1 else 0))
                if ng > cg and gc is None and rd.random() < 0.6:
                    gc = rd.choice(['Giao tre do thieu hang', 'Giao tre do thoi tiet'])
            ng = min(ng, HOM_NAY)
        elif tt == 'Da huy':
            gc = gc or rd.choice(['Khach doi y', 'Het hang', 'Khach huy don'])
        elif tt == 'Tam giu':
            gc = gc or rd.choice(['Cho khach chuyen khoan', 'Vuot han muc tin dung'])
        don.append(dict(NgayDat=nd, NgayCanGiao=cg, NgayGiao=ng, TrangThai=tt, GhiChu=gc, MaKH=mkh,
                        ct=[(m, s, g if g is not None else dg_ngau(m)) for m, s, g in ct]))
        return don[-1]

    def ct_ngau(n=None):
        n = n or rd.choice([1, 1, 2, 2, 3])
        out = []
        for msp in rd.sample(pool_sp, n):
            cap = 8 if msp.startswith('XM') else 40
            out.append((msp, rd.randint(1, max(1, min(cap, 15_000_000 // gia[msp]))), None))
        return out

    # -- don ngau nhien
    ngay = []
    while len(ngay) < 78:
        x = CH.ngay_ngau_nhien(rd, D('2023-01-03'), D('2025-11-17'))
        if (x.year, x.month) not in thang_trong:
            ngay.append(x)
    for nd in sorted(ngay):
        tuoi = (HOM_NAY - nd).days
        tt = rd.choice(['Dang xu ly', 'Dang xu ly', 'Tam giu']) if tuoi <= 12 else \
            rd.choices(['Da giao', 'Da huy', 'Tam giu'], [86, 9, 5])[0]
        them_don(nd, tt, rd.choice(pool_kh), ct_ngau())
    # -- ngay bien (khach ngau nhien)
    them_don('2023-01-01', 'Da giao', rd.choice(pool_kh), ct_ngau(2))
    them_don('2023-06-30', 'Da giao', rd.choice(pool_kh), ct_ngau(1))
    them_don('2023-12-31', 'Da giao', rd.choice(pool_kh), ct_ngau(2))
    them_don('2024-01-01', 'Da giao', rd.choice(pool_kh), ct_ngau(1))
    them_don('2024-02-29', 'Da giao', rd.choice(pool_kh), ct_ngau(2))
    them_don('2024-03-01', 'Da huy', rd.choice(pool_kh), ct_ngau(1))
    them_don('2024-12-31', 'Da giao', rd.choice(pool_kh), ct_ngau(2), giao='dung_han')
    them_don('2025-01-01', 'Da giao', rd.choice(pool_kh), [('BG002', 10, 85000), ('MB001', 2, 1000000)],
             giao='dung_han')                                         # sql04-10: SoLuong khac thu tu ThanhTien
    them_don('2025-01-01', 'Da giao', rd.choice(pool_kh), ct_ngau(2), giao='tre')   # sql03-17 bien + tre
    them_don('2025-11-19', 'Dang xu ly', rd.choice(pool_kh), ct_ngau(2))
    them_don('2025-11-20', 'Dang xu ly', rd.choice(pool_kh), ct_ngau(1))
    them_don('2025-05-17', 'Da giao', rd.choice(pool_kh), ct_ngau(1), giao='cung_ngay')
    # -- khach kiem soat
    them_don('2024-05-11', 'Da giao', 12, [('BG004', 20, 150000)])                       # tong mua 3 000 000
    them_don('2024-10-05', 'Da giao', 17, [('MB001', 6, 1000000), ('BG003', 5, 800000)])  # 10 000 000
    them_don('2023-09-14', 'Da giao', 8, [('MB001', 3, 1000000), ('BG003', 2, 750000)])   # 4 500 000, tra 1 500 000
    them_don('2023-11-18', 'Da giao', 27, [('LR002', 4, None), ('BG001', 3, None)])
    coc = them_don('2025-11-08', 'Tam giu', 27, [('TT001', 3, gia['TT001']), ('BG003', 4, 800000)],
                   gc='Cho khach chuyen khoan')
    them_don('2023-03-02', 'Da giao', 14, ct_ngau(2))
    them_don('2024-06-15', 'Da giao', 14, ct_ngau(1))
    them_don('2025-02-10', 'Da huy', 14, ct_ngau(1))
    them_don('2023-10-07', 'Da giao', 31, ct_ngau(1))
    them_don('2024-06-15', 'Da giao', 31, ct_ngau(2))
    ct_bk = [('XM009', 2, gia['XM009']), ('MB006', 3, lam_tron(gia['MB006'] * 0.95, 1000))]
    them_don('2025-06-07', 'Da giao', 40, ct_bk)
    them_don('2025-08-16', 'Da giao', 44, ct_bk)
    them_don('2025-09-12', 'Da giao', 3, ct_ngau(2))
    them_don('2025-11-05', 'Tam giu', 3, [], gc='Het hang')            # don khong co dong chi tiet
    them_don('2024-09-21', 'Da giao', 5, ct_ngau(1))                    # 2 don cung ngay cung khach
    them_don('2024-09-21', 'Da giao', 5, ct_ngau(2))
    them_don('2024-07-03', 'Da huy', 35, ct_ngau(1))                    # chi co don huy
    them_don('2024-11-02', 'Da giao', 9, ct_ngau(1))                    # NULL rep, no
    them_don('2025-03-22', 'Da giao', 9, [('BG002', 10, 85000)])
    them_don('2024-04-20', 'Da giao', 23, ct_ngau(2))
    them_don('2025-11-15', 'Dang xu ly', 23, [('TH001', 2, None)])
    them_don('2025-10-30', 'Tam giu', rd.choice(pool_kh), [('TH002', 1, None), ('BG005', 2, None)])
    them_don('2024-03-15', 'Da huy', rd.choice(pool_kh), [('TH003', 3, None)])
    them_don('2025-11-12', 'Dang xu ly', rd.choice(pool_kh), [('TH001', 1, None), ('XM002', 5, None)])
    # sql14-02: don 8 280 000 nam giua TB dung (bo don rong) va TB sai (tinh don rong Tam giu = 0)
    them_don('2025-07-12', 'Da giao', rd.choice(pool_kh),
             [('MB001', 6, 1000000), ('BG003', 2, 800000), ('BG002', 8, 85000)])
    # -- hoa dan dau dong Xe: XM002 = XM005 = T; XM003 (T-4) + XM007 (6) trung ten 'Xe Vespa 1:24'
    giao_sl = {}
    for x in don:
        if x['TrangThai'] == 'Da giao':
            for m, s, _ in x['ct']:
                giao_sl[m] = giao_sl.get(m, 0) + s
    T = max(v for m, v in giao_sl.items() if m.startswith('XM')) + 8
    T = max(T, 46)
    print('T =', T, sorted((v, m) for m, v in giao_sl.items() if m.startswith('XM')))
    a = T // 2
    pk = [m for m in pool_kh]
    them_don('2023-04-22', 'Da giao', rd.choice(pk), [('XM002', a, None), ('XM005', T - 20, None)])
    them_don('2024-05-25', 'Da giao', rd.choice(pk), [('XM002', T - a, None), ('XM003', (T - 4) // 2, None)])
    them_don('2025-02-15', 'Da giao', rd.choice(pk), [('XM005', 20, None), ('XM007', 6, None),
                                                       ('XM003', T - 4 - (T - 4) // 2, None)])
    them_don('2024-10-19', 'Da huy', rd.choice(pk), [('XM007', 30, None)])

    # -- gan MaDH: theo ngay roi HOAN DOI nhieu cap (ma khong tang theo ngay)
    don.sort(key=lambda x: (x['NgayDat'], x['MaKH']))
    ma = list(range(10001, 10001 + len(don)))
    for _ in range(22):
        i = rd.randrange(len(ma) - 30); j = i + rd.randint(3, 28)
        ma[i], ma[j] = ma[j], ma[i]
    for x, m in zip(don, ma):
        x['MaDH'] = m
    # bao dam: 1 khach co 2 don khong huy ma lon hon nhung ngay som hon (sql14-05)
    d5 = sorted([x for x in don if x['MaKH'] == 5 and x['NgayDat'] == D('2024-09-21')], key=lambda x: x['MaDH'])
    d14 = [x for x in don if x['MaKH'] == 14 and x['TrangThai'] == 'Da giao']
    d14[0]['MaDH'], d14[1]['MaDH'] = max(d14[0]['MaDH'], d14[1]['MaDH']), min(d14[0]['MaDH'], d14[1]['MaDH'])
    assert len(d5) == 2

    d['DonHang'] = [R('DonHang', x['MaDH'], x['NgayDat'], x['NgayCanGiao'], x['NgayGiao'], x['TrangThai'],
                      x['GhiChu'], x['MaKH']) for x in sorted(don, key=lambda x: x['MaDH'])]
    ct = []
    tong = {}
    for x in don:
        for m, s, g in x['ct']:
            ct.append(R('ChiTietDonHang', x['MaDH'], m, s, g))
            tong[x['MaDH']] = tong.get(x['MaDH'], 0) + s * g
    ct.sort(key=lambda r: (r['MaDH'], r['MaSP']))
    d['ChiTietDonHang'] = ct

    # ---------------- ThanhToan
    khong_tra = {9, 12, 17, 20, 33, 35}
    tt_rows = []
    dem = {}

    def them_tt(m, ngay, st, loai=None):
        dem[m] = dem.get(m, 0) + 1
        loai = loai or ('CK' if rd.random() < 0.8 else 'TM')
        tt_rows.append(R('ThanhToan', m, f'{loai}{m:03d}{dem[m]:03d}', ngay, st))
        return tt_rows[-1]

    for x in sorted(don, key=lambda x: (x['NgayGiao'] or HOM_NAY, x['MaDH'])):
        if x['TrangThai'] != 'Da giao' or x['MaKH'] in khong_tra or x['MaDH'] not in tong:
            continue
        if x['MaKH'] == 8:
            them_tt(8, x['NgayGiao'] + dt.timedelta(days=5), 1_500_000); continue
        if rd.random() < 0.1 and x['MaKH'] not in (14, 31, 40, 44, 27):
            continue
        ngay = min(x['NgayGiao'] + dt.timedelta(days=rd.randint(0, 20)), D('2025-11-19'))
        st = tong[x['MaDH']]
        phan = [st]
        if rd.random() < 0.15 and st > 2_000_000:
            a = lam_tron(st * 0.5, 100000); phan = [a, st - a]
        for j, s in enumerate(phan):
            nj = ngay + dt.timedelta(days=15 * j)
            them_tt(x['MaKH'], nj if nj <= D('2025-11-19') else ngay, s)
    them_tt(27, coc['NgayDat'] + dt.timedelta(days=2), 2_000_000, 'CK')        # dat coc -> tra thua

    def gan_ngay(muc, loai=None):
        # chon khoan co ngay gan muc nhat (khong qua 40 ngay sau muc) va doi ngay
        ung = [r for r in tt_rows if r['NgayThanhToan'] <= muc and (muc - r['NgayThanhToan']).days <= 40
               and r['MaKH'] != 27 and r['NgayThanhToan'] not in BIEN]
        r = min(ung, key=lambda r: (muc - r['NgayThanhToan']).days)
        r['NgayThanhToan'] = muc
        return r
    BIEN = {D(s) for s in ('2023-12-31', '2024-01-01', '2024-02-29', '2024-12-31', '2025-11-19', '2024-05-20')}
    for s in ('2023-12-31', '2024-01-01', '2024-02-29', '2024-12-31', '2025-11-19'):
        gan_ngay(D(s))
    # 2 khoan cung ngay 2024-05-20: MaKH nho mang ma 'TM', MaKH lon mang ma 'CK'
    ung = sorted([r for r in tt_rows if D('2024-03-05') <= r['NgayThanhToan'] <= D('2024-05-20')
                  and r['MaKH'] != 27 and r['NgayThanhToan'] not in BIEN], key=lambda r: r['MaKH'])
    r1, r2 = ung[0], ung[-1]
    assert r1['MaKH'] < r2['MaKH']
    r1['MaThanhToan'] = 'TM' + r1['MaThanhToan'][2:]; r2['MaThanhToan'] = 'CK' + r2['MaThanhToan'][2:]
    r1['NgayThanhToan'] = r2['NgayThanhToan'] = D('2024-05-20')
    tt_rows.sort(key=lambda r: (r['MaKH'], r['MaThanhToan']))
    d['ThanhToan'] = tt_rows
    CH.kiem_tra(d)
    return d


if __name__ == '__main__':
    CH.ghi('cuahang_an4', sinh_an4(), 'CSDL CuaHang - bien the an 4 (doi ma dong, ma don khong theo ngay, bien, hoa)')
