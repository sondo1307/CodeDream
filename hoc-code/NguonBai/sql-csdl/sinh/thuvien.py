"""Sinh du lieu an cho ho CSDL thuvien: thuvien_an1.sql, thuvien_an2.sql, thuvien_an3.sql.

Chay: python3 sinh/thuvien.py   (tu bat ky thu muc nao)
DDL duoc chep NGUYEN VAN tu csdl/thuvien.sql (phan truoc lenh INSERT dau tien). Khong sua thuvien.sql.
Ngau nhien co dinh (seed) -> chay lai cho ket qua giong het.
"""
import os, random, datetime as dt

GOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))   # .../csdl
HOM_NAY = dt.date(2025, 11, 20)


def lay_ddl():
    s = open(os.path.join(GOC, 'thuvien.sql'), encoding='utf-8').read()
    i = s.index('CREATE TABLE TheLoai')
    j = s.index('INSERT INTO')
    return s[i:j].rstrip() + '\n'


def q(v):
    if v is None: return 'NULL'
    if isinstance(v, (int,)): return str(v)
    if isinstance(v, float): return f'{v:.2f}'
    if isinstance(v, dt.date): return f"'{v.isoformat()}'"
    v = str(v)
    assert '\\' not in v and '\t' not in v and '\n' not in v
    return "'" + v.replace("'", "''") + "'"


def insert(bang, cot, dong, moi=25):
    out = []
    for k in range(0, len(dong), moi):
        khoi = dong[k:k + moi]
        out.append(f"INSERT INTO {bang} ({', '.join(cot)}) VALUES\n" +
                   ',\n'.join('(' + ', '.join(q(v) for v in r) + ')' for r in khoi) + ';')
    return '\n'.join(out) + '\n'


# ---------------------------------------------------------------- kho du lieu
THE_LOAI = [(1, 'Van hoc'), (2, 'Khoa hoc'), (3, 'Thieu nhi'), (4, 'Lich su'),
            (5, 'Tin hoc'), (6, 'Ngoai ngu'), (7, 'Ky nang song'), (8, 'Dia ly')]
# Dia ly (8) KHONG co sach nao -> the loai rong (NOT EXISTS / LEFT JOIN)

# (TenSach, TacGia, MaTL)
SACH_GOC = [
    ('De Men phieu luu ky', 'To Hoai', 1), ('Vo chong A Phu', 'To Hoai', 1), ('O chuot', 'To Hoai', 3),
    ('Tay Du Ky', 'Ngo Thua An', 1), ('Hoang tu be', 'Saint-Exupery', 1),
    ('Truyen Kieu', 'Nguyen Du', 1), ('So do', 'Vu Trong Phung', 1), ('Chi Pheo', 'Nam Cao', 1),
    ('Lao Hac', 'Nam Cao', 1), ('Doi thua', 'Nam Cao', 1), ('Tat den', 'Ngo Tat To', 1),
    ('Mat biec', 'Nguyen Nhat Anh', 1), ('Cho toi xin mot ve di tuoi tho', 'Nguyen Nhat Anh', 3),
    ('Toi thay hoa vang tren co xanh', 'Nguyen Nhat Anh', 1), ('Kinh van hoa', 'Nguyen Nhat Anh', 3),
    ('Nha gia kim', 'Paulo Coelho', 1), ('Ong gia va bien ca', 'Ernest Hemingway', 1),
    ('Vu tru trong vo hat de', 'Stephen Hawking', 2), ('Luoc su thoi gian', 'Stephen Hawking', 2),
    ('Ban thiet ke vi dai', 'Stephen Hawking', 2), ('Nguon goc cac loai', 'Charles Darwin', 2),
    ('Gen ich ky', 'Richard Dawkins', 2), ('Sapiens luoc su loai nguoi', 'Yuval Noah Harari', 4),
    ('Homo Deus', 'Yuval Noah Harari', 2), ('Vat ly vui', 'Yakov Perelman', 2), ('Toan hoc vui', 'Yakov Perelman', 2),
    ('Doraemon tap 1', 'Fujiko F. Fujio', 3), ('Doraemon tap 2', 'Fujiko F. Fujio', 3),
    ('Doraemon tap 3', 'Fujiko F. Fujio', 3), ('Tham tu lung danh Conan tap 1', 'Aoyama Gosho', 3),
    ('Tham tu lung danh Conan tap 2', 'Aoyama Gosho', 3), ('Dat rung phuong Nam', 'Doan Gioi', 3),
    ('Dai Viet su ky', 'Le Van Huu', 4), ('Dai Viet su ky toan thu', 'Ngo Si Lien', 4),
    ('Viet Nam su luoc', 'Tran Trong Kim', 4), ('Lich su the gioi co dai', 'Luong Ninh', 4),
    ('Chien tranh va hoa binh', 'Lev Tolstoy', 1),
    ('Lap trinh Python co ban', 'Nguyen Minh Tuan', 5), ('Hoc SQL trong 21 ngay', 'Ryan Stephens', 5),
    ('Cau truc du lieu va giai thuat', 'Nguyen Minh Tuan', 5), ('Clean Code', 'Robert C. Martin', 5),
    ('Tin hoc 11', 'Bo Giao duc', 5), ('Tin hoc 12', 'Bo Giao duc', 5), ('Thiet ke co so du lieu', 'Le Thi Hoa', 5),
    ('Tieng Anh giao tiep', 'Le Thi Hoa', 6), ('Ngu phap tieng Anh', 'Mai Lan Huong', 6),
    ('Tu vung IELTS', 'Mai Lan Huong', 6), ('Tieng Nhat so cap', 'Tran Viet Thanh', 6),
    ('Dac nhan tam', 'Dale Carnegie', 7), ('Quang ganh lo di ma vui song', 'Dale Carnegie', 7),
    ('Tuoi tre dang gia bao nhieu', 'Rosie Nguyen', 7), ('Nghi giau lam giau', 'Napoleon Hill', 7),
    ('7 thoi quen hieu qua', 'Stephen Covey', 7), ('Tu duy nhanh va cham', 'Daniel Kahneman', 7),
]
TACGIA_THEM = ['Nguyen Huy Thiep', 'Bao Ninh', 'Ma Van Khang', 'Kim Lan', 'Thach Lam', 'Xuan Dieu',
               'Huy Can', 'Pham Tien Duat', 'To Hoai', 'Nguyen Nhat Anh', 'Le Thi Hoa', 'Nguyen Minh Tuan']
CHU_DE = {1: ['Truyen ngan', 'Tuyen tap tho', 'Tieu thuyet', 'Tap but ky'],
          2: ['Kham pha', 'Bi an', 'Hanh trinh', 'Co so'],
          3: ['Truyen co tich', 'Chuyen ke', 'Phieu luu', 'Truyen tranh'],
          4: ['Bien nien', 'Chuyen ke', 'Tu lieu', 'Lich su'],
          5: ['Nhap mon', 'Thuc hanh', 'Giao trinh', 'Bai tap'],
          6: ['Luyen nghe', 'Luyen viet', 'Tu dien', 'Bai tap'],
          7: ['Bi quyet', 'Bai hoc', 'Hanh trang', 'Nghe thuat']}
CHU_DE2 = {1: ['que huong', 'mua thu', 'tuoi tre', 'thanh pho', 'dong song'],
           2: ['vu tru', 'sinh hoc', 'hoa hoc', 'trai dat', 'nao bo'],
           3: ['rung xanh', 'bien ca', 'chu meo', 'ngoi sao', 'cau be'],
           4: ['Thang Long', 'nha Tran', 'nha Nguyen', 'Dong Duong', 'Chau Au'],
           5: ['Python', 'Java', 'SQL', 'Web', 'mang may tinh'],
           6: ['tieng Anh', 'tieng Phap', 'tieng Han', 'tieng Trung', 'tieng Nhat'],
           7: ['giao tiep', 'quan ly thoi gian', 'lam viec nhom', 'tu hoc', 'lanh dao']}

GIA = [15000, 18000, 25000, 32000, 45000, 49999, 50000, 55000, 65000, 75000, 89000, 90000,
       99000, 100000, 120000, 135000, 150000, 185000, 210000]

HO = ['Nguyen', 'Tran', 'Le', 'Pham', 'Hoang', 'Vu', 'Vo', 'Dang', 'Bui', 'Do', 'Ngo', 'Duong', 'Ly']
DEM = ['Van', 'Thi', 'Minh', 'Hoang', 'Thu', 'Ngoc', 'Duc', 'Thanh', 'Quoc', 'Gia', 'Bao']
TEN = ['An', 'Binh', 'Cuong', 'Dung', 'Giang', 'Ha', 'Hai', 'Hieu', 'Hoa', 'Hung', 'Khoa', 'Lan', 'Linh',
       'Long', 'Mai', 'Nam', 'Nga', 'Phuc', 'Quan', 'Son', 'Tam', 'Thao', 'Trang', 'Tuan', 'Vy', 'Yen']
LOP = [f'{k}A{i}' for k in (10, 11, 12) for i in range(1, 6)]
KHONG_DAU = str.maketrans('', '')


def ma_sach(i, ba_so):
    return f'S{i:02d}' if (not ba_so or i < 100) else f'S{i}'


# ---------------------------------------------------------------- sinh 1 bien the
def sinh(seed, n_sach, n_dg, n_pm, opt):
    r = random.Random(seed)
    # ---- TheLoai
    the_loai = list(THE_LOAI)

    # ---- Sach
    sach = []
    goc = list(SACH_GOC)
    r.shuffle(goc)
    ten_da = set()
    def them_sach(ten, tg, tl, nam=None, sl=None, gia=None):
        i = len(sach) + 1
        if nam is None: nam = r.randint(1990, 2025)
        if sl is None: sl = r.choice([0, 1, 2, 3, 4, 5, 5, 6, 8, 9, 10, 10, 12, 15, 20])
        if gia is None: gia = r.choice(GIA)
        sach.append([ma_sach(i, opt.get('ba_so')), ten, tg, nam, sl, gia, tl])
    for ten, tg, tl in goc[:min(len(goc), n_sach)]:
        them_sach(ten, tg, tl); ten_da.add(ten)
    while len(sach) < n_sach:
        tl = r.randint(1, 7)
        ten = f'{r.choice(CHU_DE[tl])} {r.choice(CHU_DE2[tl])}'
        if ten in ten_da: ten = f'{ten} tap {r.randint(2, 5)}'
        if ten in ten_da: continue
        ten_da.add(ten)
        them_sach(ten, r.choice(TACGIA_THEM), tl)

    # ---- canh bien co chu dich tren Sach (ghi de mot so dong)
    S = sach
    S[0][3:6] = [2009, 0, 50000]          # het hang, gia dung moc 50000, nam ngay duoi moc 2010
    S[1][3:6] = [2010, 5, 100000]         # nam dung moc 2010, SoLuong dung moc 5, gia dung moc 100000
    S[2][3:6] = [1990, 10, 49999]         # nam nho nhat, SoLuong dung moc 10, gia sat duoi 50000
    S[3][3:6] = [2025, 0, 99999.5]        # nam lon nhat, het hang, gia le .50
    top = opt['gia_max']
    S[4][5] = top; S[5][5] = top          # 2 sach dong hang gia CAO NHAT
    S[6][5] = 12000; S[7][5] = 12000      # 2 sach dong hang gia THAP NHAT
    S[8][4] = 0                           # them 1 sach het hang
    S[9][4] = None                        # SoLuong NULL
    S[10][3] = None                       # NamXuatBan NULL
    S[11][2] = None                       # TacGia NULL
    if opt.get('gia_null'): S[12][5] = None
    if opt.get('matl_null'): S[13][6] = None   # sach chua phan loai -> mat khi INNER JOIN TheLoai
    if opt.get('trung_ten'):              # trung TenSach (2 lan tai ban) -> bay DISTINCT TenSach
        S[14][1] = S[15][1] = 'Tay Du Ky'
        S[14][2] = S[15][2] = 'Ngo Thua An'; S[14][6] = S[15][6] = 1
        S[14][3], S[15][3] = 1998, 2020
    if opt.get('chu_hoa'):                # chu hoa/thuong lan lon (collation khong phan biet hoa thuong)
        S[16][1] = 'HARRY POTTER va hon da phu thuy'
        S[17][1] = 'harry potter va phong chua bi mat'
        S[16][2] = S[17][2] = 'J.K. Rowling'; S[16][6] = S[17][6] = 3
    # dam bao gia moc khong vo tinh bang top/12000 o cho khac
    for row in S[18:]:
        if row[5] is not None and (row[5] >= top or row[5] == 12000): row[5] = 89000

    # ---- DocGia
    doc_gia = []
    ten_dung = set()
    for i in range(1, n_dg + 1):
        while True:
            hoten = f'{r.choice(HO)} {r.choice(DEM)} {r.choice(TEN)}'
            if hoten not in ten_dung: break
        ten_dung.add(hoten)
        lop = None if r.random() < opt['ti_le_lop_null'] else r.choice(LOP)
        # chi chon ten mien o day (giu nguyen thu tu goi random); email ghep SAU khi sua ten
        mien = None if r.random() < 0.2 else r.choice(["email.com", "gmail.com", "school.edu.vn"])
        doc_gia.append([i, hoten, lop, mien])
    D = doc_gia
    D[1][1] = 'Nguyen Van An'; D[2][1] = 'Nguyen Van An'     # trung HoTen, khac MaDG
    D[1][2] = '11A1'; D[2][2] = '12A2'
    D[3][2] = None; D[3][3] = None                            # thieu ca Lop va Email
    D[4][1] = 'Tran Thi Hoa'                                  # email chu hoa (dat ben duoi)
    if opt.get('khoang_trang'):
        D[5][1] = '  Tran Minh Khoa '                         # khoang trang thua (bai TRIM)
    for d in D:                                               # email khop ten: <ten><MaDG>@<mien>
        if d[3] is not None: d[3] = f'{d[1].split()[-1].lower()}{d[0]}@{d[3]}'
    D[4][3] = 'Hoa.Tran@Email.com'
    ten_dg = [d[1].strip() for d in D]                      # chi 'Nguyen Van An' duoc trung
    assert all(ten_dg.count(t) == 1 for t in ten_dg if t != 'Nguyen Van An'), 'trung HoTen ngoai y muon'
    assert ten_dg.count('Nguyen Van An') == 2

    # ---- PhieuMuon
    phieu = []
    ma0 = opt['ma_phieu_dau']
    nguoi_khong_muon = set(r.sample(range(1, n_dg + 1), max(3, n_dg // 6))) - {1, 2, 3}
    ban_doc = [d[0] for d in D if d[0] not in nguoi_khong_muon]
    nang = ban_doc[:3]                         # vai doc gia muon rat nhieu
    def ngay_ngau_nhien():
        a = dt.date(2024, 1, 1)
        return a + dt.timedelta(days=r.randint(0, (HOM_NAY - a).days))
    # cac phieu canh bien viet tay: (NgayMuon, so ngay tra hoac None)
    bien = [(dt.date(2024, 2, 29), 7), (dt.date(2024, 12, 31), 1), (dt.date(2025, 1, 1), 14),
            (dt.date(2025, 9, 1), 14), (dt.date(2025, 9, 30), 15), (dt.date(2025, 10, 31), None),
            (dt.date(2025, 11, 13), None),           # dang muon dung 7 ngay
            (dt.date(2025, 11, 12), None),           # dang muon 8 ngay
            (dt.date(2025, 11, 6), None),            # dang muon dung 14 ngay
            (dt.date(2025, 11, 20), None),           # muon hom nay
            (dt.date(2025, 6, 15), 0),               # tra trong ngay
            (dt.date(2024, 8, 1), 60),               # tra rat tre
            (dt.date(2024, 3, 10), None)]            # muon tu 2024 chua tra
    for k in range(n_pm):
        if k < len(bien):
            nm, so = bien[k]
        else:
            nm = ngay_ngau_nhien()
            if r.random() < 0.35: nm = dt.date(2025, r.choice([9, 9, 10, 11]), r.randint(1, 19))
            if nm > HOM_NAY: nm = HOM_NAY
            con = (HOM_NAY - nm).days
            if con < 25 and r.random() < 0.6: so = None
            elif r.random() < 0.12: so = None
            else: so = r.choice([1, 3, 5, 7, 7, 10, 12, 14, 14, 15, 16, 20, 21, 30, 45])
        nt = None if so is None else nm + dt.timedelta(days=so)
        if nt is not None and nt > HOM_NAY: nt = None
        madg = r.choice(nang) if r.random() < 0.25 else r.choice(ban_doc)
        phieu.append([ma0 + k, madg, nm, nt])
    phieu_bien = phieu[:len(bien)]          # giu tham chieu de kiem tra sau khi danh so lai
    phieu.sort(key=lambda p: (p[2], p[0]))
    for k, p in enumerate(phieu): p[0] = ma0 + k   # ma phieu tang theo ngay muon
    # dam bao doc gia so 1 co dung 1 phieu (doc gia 0/1/nhieu phieu)
    for p in phieu:
        if p[1] == 1: p[1] = nang[0] if nang[0] != 1 else nang[1]
    phieu[len(phieu) // 2][1] = 1

    # ---- ChiTietMuon
    ma_sach_list = [s[0] for s in S]
    chua_bao_gio = set(r.sample(ma_sach_list[18:], max(3, len(S) // 8)))
    chua_bao_gio.add(S[3][0])             # sach 2025 het hang chua ai muon
    co_the = [m for m in ma_sach_list if m not in chua_bao_gio]
    hot = co_the[:4]
    ct = []
    phieu_rong = set(p[0] for p in r.sample(phieu[len(bien):], opt.get('phieu_rong', 0)))
    assert not any(p[0] in phieu_rong for p in phieu_bien), 'phieu canh bien bi rong'
    for p in phieu:
        if p[0] in phieu_rong: continue
        k = r.choice([1, 1, 1, 2, 2, 3, 4])
        chon = set()
        while len(chon) < k:
            chon.add(r.choice(hot) if r.random() < 0.3 else r.choice(co_the))
        for m in sorted(chon): ct.append([p[0], m])
    return the_loai, S, D, phieu, ct, phieu_rong, chua_bao_gio, nguoi_khong_muon


BIEN_THE = {
    'thuvien_an1': dict(seed=101, n_sach=40, n_dg=30, n_pm=70,
                        opt=dict(gia_max=250000, ti_le_lop_null=0.1, ma_phieu_dau=101)),
    'thuvien_an2': dict(seed=202, n_sach=60, n_dg=45, n_pm=110,
                        opt=dict(gia_max=250000, ti_le_lop_null=0.15, ma_phieu_dau=201, gia_null=True,
                                 matl_null=True, trung_ten=True, chu_hoa=True, khoang_trang=True, phieu_rong=3)),
    'thuvien_an3': dict(seed=303, n_sach=150, n_dg=80, n_pm=180,
                        opt=dict(gia_max=320000, ti_le_lop_null=0.12, ma_phieu_dau=1001, ba_so=True,
                                 matl_null=True, trung_ten=True, chu_hoa=True, phieu_rong=5)),
}

if __name__ == '__main__':
    ddl = lay_ddl()
    for ten, cfg in BIEN_THE.items():
        tl, s, d, pm, ct, rong, chua, kmuon = sinh(cfg['seed'], cfg['n_sach'], cfg['n_dg'], cfg['n_pm'], cfg['opt'])
        noi = (f'-- {ten}: du lieu AN cua ho thuvien (sinh boi csdl/sinh/thuvien.py, seed {cfg["seed"]}).\n'
               f'-- DDL giong het thuvien.sql. Xem csdl/README-thuvien.md.\n'
               + ddl +
               insert('TheLoai', ['MaTL', 'TenTL'], tl) +
               insert('DocGia', ['MaDG', 'HoTen', 'Lop', 'Email'], d) +
               insert('Sach', ['MaSach', 'TenSach', 'TacGia', 'NamXuatBan', 'SoLuong', 'Gia', 'MaTL'], s) +
               insert('PhieuMuon', ['MaPhieu', 'MaDG', 'NgayMuon', 'NgayTra'], pm) +
               insert('ChiTietMuon', ['MaPhieu', 'MaSach'], ct))
        p = os.path.join(GOC, ten + '.sql')
        open(p, 'w', encoding='utf-8').write(noi)
        print(f'{ten}: TheLoai={len(tl)} DocGia={len(d)} Sach={len(s)} PhieuMuon={len(pm)} '
              f'ChiTietMuon={len(ct)} | phieu rong={sorted(rong)} sach chua muon={len(chua)} '
              f'DG khong muon={len(kmuon)} | {len(noi.encode())} byte')
