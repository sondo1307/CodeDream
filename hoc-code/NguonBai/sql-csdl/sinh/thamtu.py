"""Sinh CSDL "thamtu": Vu mat sach quy o thu vien truong (cot truyen: ../thamtu-cot-truyen.md).

  python3 thamtu.py  -> ghi ../thamtu.sql (cong khai), ../thamtu_an1.sql, ../thamtu_an2.sql

Moi ban cung luoc do, cung cau truc chuoi manh moi, nhung ten / gio / sach / the / thu pham khac nhau.
CO DINH o moi ban (de bai co the neu): ngay vu an 2025-11-12, ViTri bao cao 'Phong sach quy',
camera 'Hanh lang tang 3', dong ho camera va may quet the lech nhau toi da 60 giay,
nguoi bi mat the quay lai sau 15 phut.
"""
import os, random, datetime as dt

OUT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
NGAY = dt.date(2025, 11, 12)

DDL = """CREATE TABLE HocSinh (
    MaHS     INT          PRIMARY KEY,
    HoTen    VARCHAR(100) NOT NULL,
    Lop      VARCHAR(10)  NOT NULL,
    CauLacBo VARCHAR(50)
);

CREATE TABLE TheThuVien (
    MaThe      VARCHAR(10) PRIMARY KEY,
    MaHS       INT         NOT NULL,
    NgayCap    DATE        NOT NULL,
    TrangThai  VARCHAR(20) NOT NULL,
    NgayBaoMat DATE,
    FOREIGN KEY (MaHS) REFERENCES HocSinh(MaHS)
);

CREATE TABLE Sach (
    MaSach   VARCHAR(10)  PRIMARY KEY,
    TenSach  VARCHAR(200) NOT NULL,
    LoaiSach VARCHAR(10)  NOT NULL,
    ViTriKe  VARCHAR(50)  NOT NULL
);

CREATE TABLE MuonSach (
    MaMuon       INT         PRIMARY KEY,
    MaThe        VARCHAR(10) NOT NULL,
    MaSach       VARCHAR(10) NOT NULL,
    ThoiGianMuon DATETIME    NOT NULL,
    NgayTra      DATE,
    FOREIGN KEY (MaThe) REFERENCES TheThuVien(MaThe),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

CREATE TABLE NhatKyRaVao (
    MaLuot      INT         PRIMARY KEY,
    MaThe       VARCHAR(10) NOT NULL,
    Cong        VARCHAR(30) NOT NULL,
    ThoiGianVao DATETIME    NOT NULL,
    ThoiGianRa  DATETIME,
    FOREIGN KEY (MaThe) REFERENCES TheThuVien(MaThe)
);

CREATE TABLE CameraGhiNhan (
    MaGhi       INT          PRIMARY KEY,
    ViTri       VARCHAR(50)  NOT NULL,
    ThoiGian    DATETIME     NOT NULL,
    DoiTuong    VARCHAR(20)  NOT NULL,
    DongPhucCLB VARCHAR(50),
    HanhDong    VARCHAR(60)  NOT NULL,
    MoTa        VARCHAR(255)
);

CREATE TABLE BaoCaoSuCo (
    MaBC           INT          PRIMARY KEY,
    NgayBC         DATE         NOT NULL,
    ViTri          VARCHAR(50)  NOT NULL,
    MaSach         VARCHAR(10),
    GioKiemTraCuoi TIME,
    GioPhatHien    TIME,
    MoTa           VARCHAR(500) NOT NULL,
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

CREATE TABLE LoiKhai (
    MaLK     INT  PRIMARY KEY,
    MaHS     INT  NOT NULL,
    NgayKhai DATE NOT NULL,
    NoiDung  TEXT NOT NULL,
    FOREIGN KEY (MaHS) REFERENCES HocSinh(MaHS)
);
"""

HO = ['Nguyen', 'Tran', 'Le', 'Pham', 'Hoang', 'Huynh', 'Phan', 'Vu', 'Vo', 'Dang', 'Bui', 'Do', 'Ho', 'Ngo', 'Duong', 'Ly', 'Trinh', 'Mai']
DEM = ['Van', 'Thi', 'Minh', 'Thu', 'Duc', 'Ngoc', 'Quang', 'Thanh', 'Hoang', 'Gia', 'Bao', 'Khanh', 'Hai', 'Anh', 'Tuan', 'Phuong']
TEN = ['An', 'Binh', 'Cuong', 'Dung', 'Giang', 'Ha', 'Hieu', 'Khoa', 'Lan', 'Long', 'Mai', 'Minh', 'Nam', 'Ngan', 'Phuc',
       'Quan', 'Son', 'Tam', 'Trang', 'Tuan', 'Uyen', 'Vy', 'Yen', 'Linh', 'Dat', 'Huy', 'Nhi', 'Phong', 'Thao', 'Vinh', 'Kiet', 'Chau']
LOP = ['10A1', '10A2', '10A3', '11A1', '11A2', '11A3', '12A1', '12A2', '12A3']
CLB = ['Co vua', 'Bong ro', 'Tieng Anh', 'Robotics', 'Am nhac']
SACH_QUY = [('Truyen Kieu ban in 1902', 'Tu kinh A1'), ('Dai Nam nhat thong chi', 'Tu kinh A1'),
            ('Ban do Viet Nam 1890', 'Tu kinh A2'), ('Nam quoc son ha ban chep tay', 'Tu kinh A2'),
            ('Luc Van Tien ban khac go', 'Tu kinh B1'), ('Tu dien Viet Bo La 1651', 'Tu kinh B1')]
SACH_THUONG = ['De Men phieu luu ky', 'Tay Du Ky', 'Vu tru trong vo hat de', 'Luoc su thoi gian', 'Doraemon tap 1',
               'Dai Viet su ky', 'Hoang tu be', 'Nha gia kim', 'Toan hoc vui', 'Lap trinh Python co ban',
               'Co so du lieu nhap mon', 'English Grammar in Use', 'Conan tap 1', 'Mat biec', 'So do', 'Lao Hac',
               'Tat den', 'Vat ly vui', 'Hoa hoc quanh ta', 'Thuat toan can ban', 'Cho toi xin mot ve di tuoi tho',
               'Tu dien Anh Viet', 'Viet Nam su luoc', 'Khoa hoc vui moi ngay']
CONG = ['Cong chinh', 'Cong sau', 'Phong doc', 'Phong sach quy']


def q(v):
    if v is None: return 'NULL'
    if isinstance(v, int): return str(v)
    if isinstance(v, dt.datetime): return "'" + v.strftime('%Y-%m-%d %H:%M:%S') + "'"
    if isinstance(v, dt.date): return "'" + v.isoformat() + "'"
    if isinstance(v, dt.time): return "'" + v.strftime('%H:%M:%S') + "'"
    s = str(v)
    assert "'" not in s and '\\' not in s and '\t' not in s and '\n' not in s, s
    return "'" + s + "'"


def insert(bang, cols, rows):
    return f"INSERT INTO {bang} ({', '.join(cols)}) VALUES\n" + \
        ',\n'.join('(' + ', '.join(q(x) for x in r) + ')' for r in rows) + ';'


def gio(d, h, m, s=0):
    return dt.datetime(d.year, d.month, d.day, h, m, s)


def hhmm(t):
    return t.strftime('%H:%M')


def ngay_vn(d):
    return f'{d.day}/{d.month}'


def tao(seed):
    r = random.Random(seed)
    # ------------------------------------------------------------ hoc sinh
    ten_dung = set()

    def ten_moi():
        while True:
            ho, dem, ten_ = r.choice(HO), r.choice(DEM), r.choice(TEN)
            if dem == ho: dem = 'Huu'          # tranh ten lap ho ('Hoang Hoang ...') ma khong doi chuoi ngau nhien
            t = f'{ho} {dem} {ten_}'
            if t not in ten_dung:
                ten_dung.add(t); return t
    nhs = 60
    hs = {}
    for i in range(nhs):
        ma = 1001 + i
        clb = r.choice(CLB + CLB + [None])
        hs[ma] = [ten_moi(), r.choice(LOP), clb]
    ds_hs = sorted(hs)
    # vai tro
    clb_tp = r.choice(CLB)
    thu_pham = r.choice(ds_hs)
    hs[thu_pham][2] = clb_tp
    chu_the = r.choice([h for h in ds_hs if h != thu_pham])
    hs[chu_the][2] = r.choice([c for c in CLB if c != clb_tp] + [None])
    # dam bao CLB cua thu pham co it nhat 5 thanh vien khac (lam nhieu)
    con_lai = [h for h in ds_hs if h not in (thu_pham, chu_the) and hs[h][2] != clb_tp]
    while sum(1 for h in ds_hs if hs[h][2] == clb_tp) < 7:
        h = con_lai.pop(r.randrange(len(con_lai))); hs[h][2] = clb_tp
    cung_clb = [h for h in ds_hs if hs[h][2] == clb_tp and h != thu_pham]
    khac_clb = [h for h in ds_hs if hs[h][2] != clb_tp and h not in (thu_pham, chu_the)]
    # 1 cap trung ten (nguoi trung ten voi mot nguoi lam nhieu, KHONG trung ten thu pham)
    a, b = r.sample([h for h in ds_hs if h not in (thu_pham, chu_the)], 2)
    hs[b][0] = hs[a][0]

    # ------------------------------------------------------------ the thu vien
    ma_dung = set()

    def ma_the():
        while True:
            m = f'TV{r.randint(1000, 9999)}'
            if m not in ma_dung:
                ma_dung.add(m); return m
    the = {}            # MaThe -> [MaHS, NgayCap, TrangThai, NgayBaoMat]
    the_chinh = {}      # MaHS -> the dang dung (de sinh hoat dong)
    for h in ds_hs:
        m = ma_the(); the[m] = [h, dt.date(2025, 9, r.randint(5, 20)), 'Hoat dong', None]; the_chinh[h] = m
    ngay_mat = dt.date(2025, 11, r.randint(5, 10))
    while ngay_mat.weekday() >= 5: ngay_mat -= dt.timedelta(days=1)
    the_mat = the_chinh[chu_the]
    the[the_mat][2] = 'Bao mat'; the[the_mat][3] = ngay_mat
    the_moi = ma_the(); the[the_moi] = [chu_the, ngay_mat + dt.timedelta(days=1), 'Hoat dong', None]
    the_chinh[chu_the] = the_moi
    # vai the bao mat / het han khac (lam nhieu), khong duoc dung sau ngay mat/het han
    the_ngung = {the_mat: gio(ngay_mat, 23, 59)}
    for h in r.sample(khac_clb, 3):
        cu = the_chinh[h]; d = dt.date(2025, 10, r.randint(1, 28))
        the[cu][2] = r.choice(['Bao mat', 'Het han']); the[cu][3] = d if the[cu][2] == 'Bao mat' else None
        if the[cu][2] == 'Het han': the[cu][1] = dt.date(2024, 9, r.randint(5, 20))
        moi = ma_the(); the[moi] = [h, d + dt.timedelta(days=1), 'Hoat dong', None]; the_chinh[h] = moi
        the_ngung[cu] = gio(d, 0, 0)

    def the_hieu_luc(h, t):
        """the ma hoc sinh h dung vao thoi diem t"""
        ung = [m for m, v in the.items() if v[0] == h and gio(v[1], 0, 0) <= t and (m not in the_ngung or t < the_ngung[m])]
        return ung[-1] if ung else None

    # ------------------------------------------------------------ sach
    sach = []
    quy = r.sample(SACH_QUY, len(SACH_QUY))
    for i, (ten, ke) in enumerate(quy):
        sach.append((f'SQ{i + 1:02d}', ten, 'Quy', ke))
    for i, ten in enumerate(SACH_THUONG):
        sach.append((f'S{i + 1:03d}', ten, 'Thuong', r.choice(['Ke A', 'Ke B', 'Ke C', 'Ke D']) + f' tang {r.randint(1, 2)}'))
    sach_mat = r.choice(sach[:6])
    sach_thuong = [s[0] for s in sach if s[2] == 'Thuong']

    # ------------------------------------------------------------ moc thoi gian chinh
    C = gio(NGAY, 15, r.randint(15, 40))                  # thu thu kiem tra lan cuoi
    D = gio(NGAY, 17, r.randint(0, 20))                   # phat hien mat
    T = gio(NGAY, 16, 5) + dt.timedelta(seconds=r.randint(0, 45 * 60))   # thu pham ra khoi phong sach quy (camera)
    T_vao = T - dt.timedelta(minutes=r.randint(6, 12), seconds=r.randint(0, 59))
    T_ra_the = T + dt.timedelta(seconds=r.choice([-1, 1]) * r.randint(5, 40))
    T0 = gio(ngay_mat, r.randint(8, 15), r.randint(0, 59), r.randint(0, 59))   # chu the muon sach lan cuoi
    T_tp_muon = T0 + dt.timedelta(minutes=r.randint(3, 12), seconds=r.randint(0, 59))
    vung_cam_muon = (T0 - dt.timedelta(minutes=40), T0 + dt.timedelta(minutes=40))

    # ------------------------------------------------------------ MuonSach
    muon = []

    def them_muon(mt, ms, t, tra=None, chua_tra=False):
        if t.weekday() >= 5:                # thu vien chi mo ngay thuong: doi ve thu Sau (khong doi chuoi ngau nhien)
            t -= dt.timedelta(days=t.weekday() - 4)
        if tra is None and not chua_tra:
            tra = (t + dt.timedelta(days=r.randint(1, 14))).date()
        muon.append([mt, ms, t, tra])
    # ke hoach (manh moi)
    T0_sach = r.choice(sach_thuong)
    for k in range(3):   # chu the muon truoc do bang the cu
        t = gio(dt.date(2025, 10, r.randint(1, 30)), r.randint(8, 16), r.randint(0, 59), r.randint(0, 59))
        if t.date() < ngay_mat and t >= gio(the[the_mat][1], 0, 0): them_muon(the_mat, r.choice(sach_thuong), t)
    them_muon(the_mat, T0_sach, T0, ngay_mat + dt.timedelta(days=6))
    them_muon(the_chinh[thu_pham], r.choice(sach_thuong), T_tp_muon, chua_tra=True)
    nhieu_trong = r.choice(khac_clb)                                    # muon trong 15 phut nhung khac CLB
    them_muon(the_hieu_luc(nhieu_trong, T0), r.choice(sach_thuong), T0 + dt.timedelta(minutes=r.randint(1, 14), seconds=r.randint(0, 59)))
    nhieu_sau, nhieu_truoc = r.sample(cung_clb, 2)                     # cung CLB nhung ngoai 15 phut
    them_muon(the_chinh[nhieu_sau], r.choice(sach_thuong), T0 + dt.timedelta(minutes=r.randint(16, 25), seconds=r.randint(0, 59)))
    them_muon(the_chinh[nhieu_truoc], r.choice(sach_thuong), T0 - dt.timedelta(minutes=r.randint(2, 9), seconds=r.randint(0, 59)))
    # cung CLB, dung khoang gio do nhung ngay hom truoc
    them_muon(the_chinh[r.choice(cung_clb)], r.choice(sach_thuong), T0 - dt.timedelta(days=1) + dt.timedelta(minutes=5))
    # ngau nhien
    while len(muon) < 150:
        h = r.choice(ds_hs)
        d = dt.date(2025, 10, 1) + dt.timedelta(days=r.randint(0, 44))
        if d.weekday() >= 5: continue
        t = gio(d, r.randint(7, 16), r.randint(0, 59), r.randint(0, 59))
        if vung_cam_muon[0] <= t <= vung_cam_muon[1]: continue
        mt = the_hieu_luc(h, t)
        if mt is None or mt == the_mat and t >= T0: continue
        chua = t.date() >= dt.date(2025, 11, 5) and r.random() < 0.5
        them_muon(mt, r.choice(sach_thuong), t, chua_tra=chua)
    for m in muon:
        if m[3] is not None and m[3] > dt.date(2025, 11, 19): m[3] = None
    muon.sort(key=lambda m: m[2])

    # ------------------------------------------------------------ NhatKyRaVao
    nk = []
    them = lambda mt, cong, v, ra: nk.append([mt, cong, v, ra])
    # manh moi: the bi mat dung vao phong sach quy
    them(the_mat, 'Phong sach quy', T_vao, T_ra_the)
    # thu pham vao truong bang the cua minh ngay vu an (mau thuan voi loi khai)
    tp_vao = gio(NGAY, 13, r.randint(0, 40), r.randint(0, 59))
    them(the_chinh[thu_pham], 'Cong chinh', tp_vao, T + dt.timedelta(minutes=r.randint(4, 12), seconds=r.randint(0, 59)))
    # chu the (the moi) ngay vu an: chi buoi sang
    them(the_moi, 'Cong chinh', gio(NGAY, 7, r.randint(0, 20)), gio(NGAY, 11, r.randint(30, 50)))
    # lam nhieu quanh phong sach quy ngay vu an, nhung NGOAI khung [C, D]
    tinh_nguyen = r.sample([h for h in ds_hs if h not in (thu_pham, chu_the)], 4)
    them(the_chinh[tinh_nguyen[0]], 'Phong sach quy', C - dt.timedelta(minutes=35), C - dt.timedelta(minutes=12))
    them(the_chinh[tinh_nguyen[1]], 'Phong sach quy', C - dt.timedelta(minutes=50), None)        # quen quet the khi ra
    them(the_chinh[tinh_nguyen[2]], 'Phong sach quy', D + dt.timedelta(minutes=8), D + dt.timedelta(minutes=30))
    them(the_chinh[tinh_nguyen[3]], 'Phong sach quy', gio(NGAY, 9, 10), gio(NGAY, 9, 45))
    # lam nhieu: ra luc ~T o cong khac, hoac o phong sach quy nhung ngay khac
    for h, cong in zip(r.sample(ds_hs, 3), ['Phong doc', 'Cong sau', 'Cong chinh']):
        if h in (thu_pham, chu_the): continue
        them(the_chinh[h], cong, T - dt.timedelta(minutes=r.randint(20, 60)), T + dt.timedelta(seconds=r.randint(-30, 30)))
    for k in (1, 2, 7):
        h = r.choice([x for x in ds_hs if x not in (thu_pham, chu_the)])
        d = NGAY - dt.timedelta(days=k)
        them(the_chinh[h], 'Phong sach quy', T_vao - dt.timedelta(days=k), T_ra_the - dt.timedelta(days=k) + dt.timedelta(seconds=7))
    # ngau nhien cac ngay
    ngay_ds = [dt.date(2025, 11, 3) + dt.timedelta(days=i) for i in range(12)]
    ngay_ds = [d for d in ngay_ds if d.weekday() < 5]
    while len(nk) < 260:
        d = r.choice(ngay_ds); h = r.choice(ds_hs)
        cong = r.choices(CONG, [5, 2, 4, 1])[0]
        v = gio(d, r.randint(7, 16), r.randint(0, 59), r.randint(0, 59))
        ra = v + dt.timedelta(minutes=r.randint(10, 150), seconds=r.randint(0, 59))
        if ra.date() != d or ra.hour >= 18: ra = gio(d, 17, 55)
        if r.random() < 0.06: ra = None
        if d == NGAY:
            if h in (thu_pham, chu_the): continue
            if cong == 'Phong sach quy': continue
        if cong == 'Phong sach quy':   # tranh trung khung vu an o cac ngay khac de khong nhieu qua
            pass
        mt = the_hieu_luc(h, v)
        if mt is None or mt == the_mat: continue
        them(mt, cong, v, ra)
    nk.sort(key=lambda x: x[2])

    # ------------------------------------------------------------ Camera
    cam = []
    clb_hs = lambda h: hs[h][2]
    # manh moi
    cam.append(['Hanh lang tang 3', T_vao - dt.timedelta(seconds=r.randint(5, 30)), 'Hoc sinh', clb_tp, 'Vao phong sach quy',
                'Hoc sinh doi mu luoi trai, cui mat khi quet the'])
    cam.append(['Hanh lang tang 3', T, 'Hoc sinh', clb_tp, 'Ra khoi phong sach quy',
                'Hoc sinh doi mu luoi trai, om mot goi boc vai, di nhanh ve phia cau thang'])
    # lam nhieu trong khung
    gv_t = C + dt.timedelta(minutes=r.randint(5, 15))
    cam.append(['Hanh lang tang 3', gv_t - dt.timedelta(minutes=6), 'Giao vien', None, 'Vao phong sach quy', 'Giao vien mo cua bang chia khoa'])
    cam.append(['Hanh lang tang 3', gv_t, 'Giao vien', None, 'Ra khoi phong sach quy', 'Giao vien cam mot tap tai lieu'])
    cam.append(['Hanh lang tang 3', C - dt.timedelta(minutes=2), 'Thu thu', None, 'Ra khoi phong sach quy', 'Thu thu kiem tra ke xong, khoa cua'])
    cam.append(['Hanh lang tang 3', D - dt.timedelta(minutes=1), 'Thu thu', None, 'Vao phong sach quy', 'Thu thu mo cua kiem tra cuoi ngay'])
    cam.append(['Hanh lang tang 3', T + dt.timedelta(minutes=r.randint(2, 6)), 'Lao cong', None, 'Di ngang qua', 'Lao cong day xe don ve sinh'])
    cam.append(['Hanh lang tang 3', T - dt.timedelta(minutes=r.randint(3, 9)), 'Hoc sinh', r.choice(CLB), 'Ra khoi phong doc tang 3', 'Hai hoc sinh vua di vua noi chuyen'])
    cam.append(['Hanh lang tang 2', T + dt.timedelta(seconds=r.randint(5, 50)), 'Hoc sinh', clb_tp, 'Di ngang qua', 'Hoc sinh deo tai nghe'])
    for k in (1, 3):
        cam.append(['Hanh lang tang 3', T - dt.timedelta(days=k, minutes=r.randint(0, 20)), 'Hoc sinh', r.choice(CLB), 'Ra khoi phong sach quy', 'Hoc sinh tinh nguyen sap xep ke'])
    cam.append(['Hanh lang tang 3', D + dt.timedelta(minutes=30), 'Hoc sinh', r.choice(CLB), 'Ra khoi phong sach quy', 'Hoc sinh tinh nguyen ra ve'])
    cam.append(['Hanh lang tang 3', gio(NGAY, 9, 45, 20), 'Hoc sinh', None, 'Ra khoi phong sach quy', 'Hoc sinh tinh nguyen buoi sang'])
    vt = ['Hanh lang tang 1', 'Hanh lang tang 2', 'Hanh lang tang 3', 'Sanh chinh', 'Cong sau']
    hd = {'Hanh lang tang 1': ['Di ngang qua', 'Vao phong doc', 'Ra khoi phong doc', 'Dung lai noi chuyen'],
          'Hanh lang tang 2': ['Di ngang qua', 'Vao phong may tinh', 'Ra khoi phong may tinh'],
          'Hanh lang tang 3': ['Di ngang qua', 'Vao phong doc tang 3', 'Ra khoi phong doc tang 3', 'Vao phong sach quy', 'Ra khoi phong sach quy'],
          'Sanh chinh': ['Di vao', 'Di ra', 'Dung cho'], 'Cong sau': ['Di vao', 'Di ra']}
    mota = ['Hoc sinh deo ba lo xanh', 'Hoc sinh cam dien thoai', 'Nhom ba hoc sinh', 'Hoc sinh mac ao khoac den',
            'Hoc sinh om chong sach', 'Hoc sinh chay vo cho kip gio', None, None]
    while len(cam) < 140:
        d = r.choice(ngay_ds); v = r.choice(vt); h = r.choice(hd[v])
        t = gio(d, r.randint(7, 17), r.randint(0, 59), r.randint(0, 59))
        if d == NGAY and v == 'Hanh lang tang 3' and gio(NGAY, 13, 0) <= t <= D + dt.timedelta(minutes=40): continue
        if 'sach quy' in h and r.random() < 0.6: continue
        doi = r.choices(['Hoc sinh', 'Giao vien', 'Bao ve', 'Lao cong'], [8, 2, 1, 1])[0]
        if 'sach quy' in h and doi in ('Bao ve', 'Lao cong'): doi = 'Hoc sinh'
        cam.append([v, t, doi, r.choice(CLB + [None, None]) if doi == 'Hoc sinh' else None, h,
                    r.choice(mota) if doi == 'Hoc sinh' else {'Giao vien': 'Giao vien di kiem tra lop', 'Bao ve': 'Bao ve di tuan', 'Lao cong': 'Lao cong lau san'}[doi]])
    cam.sort(key=lambda x: x[1])

    # ------------------------------------------------------------ BaoCaoSuCo
    bc = [[NGAY, 'Phong sach quy', sach_mat[0], C.time(), D.time(),
           f"Thu thu kiem tra luc {hhmm(C)} van thay cuon \"{sach_mat[1]}\" (ma {sach_mat[0]}) o {sach_mat[3]}; luc {hhmm(D)} phat hien cuon sach da bien mat. "
           f"Cua phong sach quy chi mo duoc bang quet the thu vien (giao vien dung chia khoa). "
           f"Camera hanh lang tang 3 hoat dong binh thuong; dong ho camera va may quet the co the lech nhau toi da 1 phut."]]
    loai_bc = [('Phong doc', 'Mat tai nghe de quen tren ban', None), ('Phong may tinh', 'May so 12 khong khoi dong duoc', None),
               ('Phong sach quy', 'Cua phong bi ket khoa, da goi tho sua', None), ('Cong sau', 'May quet the bi loi 10 phut', None),
               ('Phong doc', 'Mot cuon sach bi rach bia', 'Thuong'), ('Hanh lang tang 3', 'Den hanh lang bi chap chon', None),
               ('Phong sach quy', 'Do am cao, da bat may hut am', None), ('Phong doc', 'Hoc sinh lam on, da nhac nho', None)]
    ngay_bc = [dt.date(2025, 10, 1) + dt.timedelta(days=i) for i in range(45)]
    bc.append([NGAY, 'Phong doc', None, None, gio(NGAY, 10, r.randint(0, 59)).time(), 'Mat tai nghe de quen tren ban o hang ghe cuoi'])
    bc.append([NGAY - dt.timedelta(days=1), 'Phong sach quy', None, None, gio(NGAY, 16, 20).time(), 'Cua phong bi ket khoa, da goi tho sua'])
    while len(bc) < 32:
        d = r.choice(ngay_bc)
        if d == NGAY: continue
        vt_, mt_, loai = r.choice(loai_bc)
        ms = r.choice(sach_thuong) if loai == 'Thuong' else None
        bc.append([d, vt_, ms, None, gio(d, r.randint(7, 17), r.randint(0, 59)).time() if r.random() < 0.8 else None, mt_])
    bc.sort(key=lambda x: (x[0], x[4] or dt.time(0, 0)))

    # ------------------------------------------------------------ LoiKhai
    lk = []
    ngay_khai = NGAY + dt.timedelta(days=1)
    lk.append([chu_the, ngay_khai,
               f"The thu vien cu cua em bi that lac ngay {ngay_vn(ngay_mat)}. Lan cuoi em dung the do la luc muon sach o quay thu vien, "
               f"sau do em de quen the tren quay. Khoang 15 phut sau em quay lai thi the da bien mat. Em da bao mat va duoc cap the moi."])
    lk.append([thu_pham, ngay_khai, f"Chieu ngay {ngay_vn(NGAY)} em nghi hoc o nha de on thi, em khong den truong. Em cung khong biet phong sach quy o dau."])
    mau = ["Chieu {d} em o phong may tinh tang 2 den gan 5 gio.", "Em ve nha luc 11 gio 30 ngay {d} vi bi sot.",
           "Chieu {d} em tap o CLB, khong len tang 3.", "Em chi den phong doc tang 1 muon sach roi ve.",
           "Em co thay mot ban doi mu luoi trai o cau thang nhung khong nhin ro mat.",
           "Em lam tinh nguyen sap xep ke sach quy buoi sang ngay {d}, buoi chieu em khong quay lai.",
           "Em nghe noi cuon sach quy rat co gia tri nhung em chua bao gio vao phong do.",
           "Em lam roi the thu vien hoi thang 10 va da duoc cap the moi.",
           "Chieu {d} em hoc them o ngoai truong tu 14 gio.", "Em o san bong ro tu 15 gio den 17 gio 30 ngay {d}."]
    khai = r.sample([h for h in ds_hs if h not in (thu_pham, chu_the)], 30)
    for h in khai:
        lk.append([h, ngay_khai + dt.timedelta(days=r.choice([0, 0, 1])), r.choice(mau).format(d=ngay_vn(NGAY))])
    lk.sort(key=lambda x: (x[1], x[0]))

    # ------------------------------------------------------------ SQL
    sql = [DDL,
           insert('HocSinh', ['MaHS', 'HoTen', 'Lop', 'CauLacBo'], [[h] + hs[h] for h in ds_hs]),
           insert('TheThuVien', ['MaThe', 'MaHS', 'NgayCap', 'TrangThai', 'NgayBaoMat'], [[m] + v for m, v in sorted(the.items())]),
           insert('Sach', ['MaSach', 'TenSach', 'LoaiSach', 'ViTriKe'], [list(s) for s in sach]),
           insert('MuonSach', ['MaMuon', 'MaThe', 'MaSach', 'ThoiGianMuon', 'NgayTra'], [[i + 1] + m for i, m in enumerate(muon)]),
           insert('NhatKyRaVao', ['MaLuot', 'MaThe', 'Cong', 'ThoiGianVao', 'ThoiGianRa'], [[i + 1] + x for i, x in enumerate(nk)]),
           insert('CameraGhiNhan', ['MaGhi', 'ViTri', 'ThoiGian', 'DoiTuong', 'DongPhucCLB', 'HanhDong', 'MoTa'], [[i + 1] + x for i, x in enumerate(cam)]),
           insert('BaoCaoSuCo', ['MaBC', 'NgayBC', 'ViTri', 'MaSach', 'GioKiemTraCuoi', 'GioPhatHien', 'MoTa'], [[i + 1] + x for i, x in enumerate(bc)]),
           insert('LoiKhai', ['MaLK', 'MaHS', 'NgayKhai', 'NoiDung'], [[i + 1] + x for i, x in enumerate(lk)])]
    dap_an = dict(
        sach=f"{sach_mat[0]} '{sach_mat[1]}'", C=hhmm(C), D=hhmm(D), camera_T=T.strftime('%H:%M:%S'), clb=clb_tp,
        the_mat=the_mat, the_vao=T_vao.strftime('%H:%M:%S'), the_ra=T_ra_the.strftime('%H:%M:%S'),
        chu_the=f"{chu_the} {hs[chu_the][0]} ({hs[chu_the][1]})", ngay_mat=ngay_mat.isoformat(), the_moi=the_moi,
        T0=T0.strftime('%Y-%m-%d %H:%M:%S'), thu_pham_muon=T_tp_muon.strftime('%H:%M:%S'),
        thu_pham=f"{thu_pham} {hs[thu_pham][0]} ({hs[thu_pham][1]})", the_thu_pham=the_chinh[thu_pham],
        thu_pham_vao=tp_vao.strftime('%H:%M:%S'), so_dong=dict(HocSinh=len(hs), TheThuVien=len(the), Sach=len(sach), MuonSach=len(muon),
                                                              NhatKyRaVao=len(nk), CameraGhiNhan=len(cam), BaoCaoSuCo=len(bc), LoiKhai=len(lk)))
    return '\n\n'.join(sql) + '\n', dap_an


if __name__ == '__main__':
    for ten, seed in [('thamtu', 1211), ('thamtu_an1', 2), ('thamtu_an2', 4)]:
        sql, da = tao(seed)
        with open(os.path.join(OUT, ten + '.sql'), 'w', encoding='utf-8') as f:
            f.write(f'-- CSDL {ten}: Vu mat sach quy o thu vien truong (xem thamtu-cot-truyen.md)\n' + sql)
        print(ten, len(sql), 'byte')
        for k, v in da.items(): print('   ', k, '=', v)
