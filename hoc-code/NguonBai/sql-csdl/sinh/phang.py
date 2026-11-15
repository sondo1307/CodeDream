"""Sinh CSDL "phang" cho chuong Chuan hoa (Buoi 16-18): bang chua chuan hoa + phu thuoc ham.

  python3 phang.py   -> ghi ../phang.sql, ../phang_an1.sql, ../phang_an2.sql, ../phang_an3.sql

Bang:
  PhieuMuonPhang(MaPhieu, NgayMuon, MaDG, HoTen, Lop, MaSach, TenSach, TacGia, MaTL, TenTL)  khoa (MaPhieu, MaSach)
     FD mong doi: MaPhieu -> NgayMuon, MaDG ; MaDG -> HoTen, Lop ; MaSach -> TenSach, TacGia, MaTL ; MaTL -> TenTL
  DiemPhang(MaHS, TenHS, MaLop, TenGVCN, MaMon, TenMon, DiemSo)                            khoa (MaHS, MaMon)
     FD mong doi: MaHS -> TenHS, MaLop ; MaLop -> TenGVCN ; MaMon -> TenMon

Ban cong khai (phang.sql) nho, moi FD deu dung. Ban an (_anN) lon hon, co VAI dong vi pham FD (di thuong cap nhat);
moi ban an vi pham nhung FD KHAC NHAU (xem VI_PHAM ben duoi, in ra khi chay).
"""
import os, random, datetime

OUT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

DDL = """CREATE TABLE PhieuMuonPhang (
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
"""

PMP_COLS = ['MaPhieu', 'NgayMuon', 'MaDG', 'HoTen', 'Lop', 'MaSach', 'TenSach', 'TacGia', 'MaTL', 'TenTL']
DP_COLS = ['MaHS', 'TenHS', 'MaLop', 'TenGVCN', 'MaMon', 'TenMon', 'DiemSo']


def q(v):
    if v is None: return 'NULL'
    if isinstance(v, (int, float)): return str(v)
    s = str(v)
    assert "'" not in s and '\\' not in s and '\t' not in s and '\n' not in s, s
    return "'" + s + "'"


def insert(bang, cols, rows):
    out = [f"INSERT INTO {bang} ({', '.join(cols)}) VALUES"]
    out.append(',\n'.join('(' + ', '.join(q(r[c]) for c in cols) + ')' for r in rows) + ';')
    return '\n'.join(out)


def ghi(ten, pmp, dp, ghichu):
    pmp = sorted(pmp, key=lambda r: (r['MaPhieu'], r['MaSach']))
    dp = sorted(dp, key=lambda r: (r['MaHS'], r['MaMon']))
    sql = f"-- CSDL {ten}: bang chua chuan hoa (Buoi 16-18). {ghichu}\n" + DDL + '\n' + \
        insert('PhieuMuonPhang', PMP_COLS, pmp) + '\n\n' + insert('DiemPhang', DP_COLS, dp) + '\n'
    with open(os.path.join(OUT, ten + '.sql'), 'w', encoding='utf-8') as f:
        f.write(sql)
    print(f'da ghi {ten}.sql: PhieuMuonPhang={len(pmp)} DiemPhang={len(dp)} ({len(sql)} byte)')


# ---------------------------------------------------------------- ban cong khai
THE_LOAI = {1: 'Van hoc', 2: 'Khoa hoc', 3: 'Thieu nhi', 4: 'Lich su'}
SACH_CK = {
    'S01': ('De Men phieu luu ky', 'To Hoai', 1),
    'S02': ('Tay Du Ky', 'Ngo Thua An', 1),
    'S03': ('Vu tru trong vo hat de', 'Stephen Hawking', 2),
    'S04': ('Luoc su thoi gian', 'Stephen Hawking', 2),
    'S05': ('Doraemon tap 1', 'Fujiko F. Fujio', 3),
    'S06': ('Dai Viet su ky', 'Le Van Huu', 4),
    'S07': ('Hoang tu be', 'Saint-Exupery', 1),
}
DG_CK = {1: ('Nguyen Van An', '11A1'), 2: ('Tran Thi Binh', '11A2'),
         3: ('Le Hoang Cuong', '12A1'), 4: ('Pham Thu Dung', '12A3')}


def dong_pmp(mp, ngay, madg, dg, mas, sach, tl):
    return dict(MaPhieu=mp, NgayMuon=ngay, MaDG=madg, HoTen=dg[0], Lop=dg[1], MaSach=mas,
                TenSach=sach[0], TacGia=sach[1], MaTL=sach[2], TenTL=tl[sach[2]])


def cong_khai():
    phieu = [(101, '2025-09-01', 1, ['S01', 'S05']), (102, '2025-09-03', 2, ['S03']),
             (103, '2025-09-20', 1, ['S02', 'S04']), (104, '2025-09-22', 3, ['S05', 'S07']),
             (105, '2025-10-02', 4, ['S06', 'S01']), (106, '2025-10-05', 2, ['S07'])]
    pmp = [dong_pmp(mp, ng, dg, DG_CK[dg], s, SACH_CK[s], THE_LOAI) for mp, ng, dg, ds in phieu for s in ds]
    hs = {'HS01': ('Nguyen Van An', '11A1'), 'HS02': ('Tran Thi Binh', '11A1'), 'HS03': ('Le Hoang Cuong', '11A2')}
    gv = {'11A1': 'Do Thi Hoa', '11A2': 'Vu Minh Khang'}
    mon = {'M01': 'Toan', 'M02': 'Ngu van', 'M03': 'Tin hoc'}
    diem = {('HS01', 'M01'): 8.5, ('HS01', 'M02'): 7.0, ('HS01', 'M03'): 9.0, ('HS02', 'M01'): 6.5,
            ('HS02', 'M03'): 8.0, ('HS03', 'M01'): 9.5, ('HS03', 'M02'): 7.5, ('HS03', 'M03'): 7.0}
    dp = [dict(MaHS=h, TenHS=hs[h][0], MaLop=hs[h][1], TenGVCN=gv[hs[h][1]], MaMon=m, TenMon=mon[m], DiemSo=d)
          for (h, m), d in diem.items()]
    ghi('phang', pmp, dp, 'Ban cong khai: moi FD deu dung.')


# ---------------------------------------------------------------- ban an
HO = ['Nguyen', 'Tran', 'Le', 'Pham', 'Hoang', 'Phan', 'Vu', 'Vo', 'Dang', 'Bui', 'Do', 'Ngo', 'Duong', 'Ly']
DEM = ['Van', 'Thi', 'Minh', 'Thu', 'Duc', 'Ngoc', 'Quang', 'Thanh', 'Gia', 'Bao', 'Khanh', 'Hai']
TEN = ['An', 'Binh', 'Cuong', 'Dung', 'Giang', 'Ha', 'Hieu', 'Khoa', 'Lan', 'Long', 'Mai', 'Nam', 'Ngan',
       'Phuc', 'Quan', 'Son', 'Tam', 'Trang', 'Tuan', 'Uyen', 'Vy', 'Yen', 'Linh', 'Dat', 'Huy', 'Nhi']
LOP = ['10A1', '10A2', '11A1', '11A2', '11A3', '12A1', '12A2', '12A3']
TL_AN = {1: 'Van hoc', 2: 'Khoa hoc', 3: 'Thieu nhi', 4: 'Lich su', 5: 'Ngoai ngu', 6: 'Tin hoc', 7: 'Van hoc'}
SACH_TEN = ['De Men phieu luu ky', 'Tay Du Ky', 'Vu tru trong vo hat de', 'Luoc su thoi gian', 'Doraemon tap 1',
            'Dai Viet su ky', 'Hoang tu be', 'Truyen Kieu', 'So do', 'Lao Hac', 'Tat den', 'Nha gia kim',
            'Toan hoc vui', 'Lap trinh Python co ban', 'Co so du lieu nhap mon', 'English Grammar in Use',
            'Doraemon tap 2', 'Conan tap 1', 'Viet Nam su luoc', 'Mat biec', 'Cho toi xin mot ve di tuoi tho',
            'Vat ly vui', 'Hoa hoc quanh ta', 'Tu dien Anh Viet', 'Thuat toan can ban']
TAC_GIA = ['To Hoai', 'Ngo Thua An', 'Stephen Hawking', 'Fujiko F. Fujio', 'Le Van Huu', 'Saint-Exupery',
           'Nguyen Du', 'Vu Trong Phung', 'Nam Cao', 'Ngo Tat To', 'Paulo Coelho', 'Nguyen Nhat Anh',
           'Tran Trong Kim', 'Raymond Murphy', 'Aoyama Gosho', None]
MON = {'M01': 'Toan', 'M02': 'Ngu van', 'M03': 'Tin hoc', 'M04': 'Tieng Anh', 'M05': 'Vat ly', 'M06': 'Hoa hoc'}


def ten_ngau_nhien(r):
    return f'{r.choice(HO)} {r.choice(DEM)} {r.choice(TEN)}'


def ban_an(so, seed, vi_pham_pmp, vi_pham_dp):
    r = random.Random(seed)
    # --- doc gia (co 2 nguoi trung HoTen khac MaDG, 1 nguoi Lop NULL nhat quan)
    ndg = 18
    dg = {}
    for i in range(1, ndg + 1):
        dg[i] = (ten_ngau_nhien(r), r.choice(LOP))
    dg[ndg] = (dg[2][0], LOP[(LOP.index(dg[2][1]) + 1) % len(LOP)])   # trung ten, khac lop, khac MaDG
    dg[7] = (dg[7][0], None)                                           # Lop NULL (nhat quan moi dong)
    # --- sach (co sach trung TacGia, sach TacGia NULL nhat quan, 2 MaSach trung TenSach)
    sach = {}
    for i in range(1, 21):
        ms = f'S{i:02d}'
        tl = r.choice(list(TL_AN))
        sach[ms] = (SACH_TEN[i - 1], r.choice(TAC_GIA[:-1]), tl)
    sach['S05'] = (sach['S05'][0], None, sach['S05'][2])
    sach['S20'] = (sach['S03'][0], sach['S03'][1], sach['S03'][2])     # 2 ma sach, cung ten (2 ban in)
    # --- phieu muon
    pmp = []
    ngay0 = datetime.date(2025, 1, 2)
    for k in range(32):
        mp = 201 + k
        ngay = ngay0 + datetime.timedelta(days=r.randint(0, 315))
        if k == 0: ngay = datetime.date(2024, 2, 29)
        if k == 1: ngay = datetime.date(2024, 12, 31)
        madg = r.randint(1, ndg - 1) if k > 2 else 9              # MaDG 18 (trung ten) cung xuat hien
        if k == 5: madg = ndg
        if k == 3: madg = 7                                       # doc gia Lop NULL luon co mat o moi ban an
        if k == 4: madg = 2                                       # ca hai nguoi trung ten (MaDG 2 va 18) deu co phieu
        if k == 2: ngay = datetime.date(2025, 1, 1)               # sat bien nam (2024-12-31 / 2025-01-01)
        so_sach = r.choice([1, 2, 2, 3, 3, 4])
        for ms in r.sample(sorted(sach), so_sach):
            pmp.append(dong_pmp(mp, ngay.isoformat(), madg, dg[madg], ms, sach[ms], TL_AN))
    # --- diem
    nhs = 16
    hs = {f'HS{i:02d}': (ten_ngau_nhien(r), r.choice(['10A1', '10A2', '11A1', '11A2', '12A1'])) for i in range(1, nhs + 1)}
    hs['HS16'] = (hs['HS04'][0], hs['HS16'][1])                          # trung ten khac MaHS
    gv = {l: ten_ngau_nhien(r) for l in ['10A1', '10A2', '11A1', '11A2', '12A1']}
    gv['12A1'] = gv['10A2']                                            # 1 GV chu nhiem 2 lop (khong vi pham)
    dp = []
    for h in sorted(hs):
        for m in sorted(r.sample(sorted(MON), r.randint(3, 6))):
            d = r.choice([None] + [x / 2 for x in range(0, 21)] + [8.5, 8.5, 10.0, 0.0])
            dp.append(dict(MaHS=h, TenHS=hs[h][0], MaLop=hs[h][1], TenGVCN=gv[hs[h][1]], MaMon=m, TenMon=MON[m], DiemSo=d))

    # ---------------- tiem vi pham
    nhat_ky = []

    def nhom(rows, khoa):
        g = {}
        for x in rows: g.setdefault(x[khoa], []).append(x)
        return {k: v for k, v in g.items() if len(v) >= 2}

    def chon(rows, khoa, n, dieu_kien=lambda v: True):
        g = nhom(rows, khoa)
        ks = sorted(k for k, v in g.items() if dieu_kien(v))
        return [(k, g[k]) for k in r.sample(ks, n)]

    for loai, n in vi_pham_pmp:
        if loai == 'MaDG->HoTen':
            for k, rows in chon(pmp, 'MaDG', n, lambda v: v[0]['Lop'] is not None):
                x = rows[-1]; cu = x['HoTen']; x['HoTen'] = cu.rsplit(' ', 1)[0] + ' ' + r.choice([t for t in TEN if t != cu.split()[-1]])
                nhat_ky.append(f"PhieuMuonPhang: MaDG={k} co 2 HoTen ('{cu}' / '{x['HoTen']}') o phieu {x['MaPhieu']}")
        elif loai == 'MaDG->Lop':
            for k, rows in chon(pmp, 'MaDG', n, lambda v: v[0]['Lop'] is not None):
                x = rows[-1]; cu = x['Lop']; x['Lop'] = r.choice([l for l in LOP if l != cu])
                nhat_ky.append(f"PhieuMuonPhang: MaDG={k} co 2 Lop ('{cu}' / '{x['Lop']}') o phieu {x['MaPhieu']}")
        elif loai == 'MaTL->TenTL':
            for k, rows in chon(pmp, 'MaTL', n):
                x = rows[-1]; cu = x['TenTL']; x['TenTL'] = cu + ' tong hop'
                nhat_ky.append(f"PhieuMuonPhang: MaTL={k} co 2 TenTL ('{cu}' / '{x['TenTL']}') o dong ({x['MaPhieu']},{x['MaSach']})")
        elif loai == 'MaSach->TacGia':
            for k, rows in chon(pmp, 'MaSach', n, lambda v: v[0]['TacGia'] is not None):
                x = rows[-1]; cu = x['TacGia']; x['TacGia'] = r.choice([t for t in TAC_GIA[:-1] if t != cu])
                nhat_ky.append(f"PhieuMuonPhang: MaSach={k} co 2 TacGia ('{cu}' / '{x['TacGia']}') o phieu {x['MaPhieu']}")
        elif loai == 'MaSach->TenSach':
            for k, rows in chon(pmp, 'MaSach', n):
                x = rows[-1]; cu = x['TenSach']; x['TenSach'] = cu + ' (tai ban)'
                nhat_ky.append(f"PhieuMuonPhang: MaSach={k} co 2 TenSach ('{cu}' / '{x['TenSach']}') o phieu {x['MaPhieu']}")
        elif loai == 'MaSach->MaTL':
            for k, rows in chon(pmp, 'MaSach', n):
                x = rows[-1]; cu = x['MaTL']; x['MaTL'] = r.choice([t for t in TL_AN if TL_AN[t] != TL_AN[cu]]); x['TenTL'] = TL_AN[x['MaTL']]
                nhat_ky.append(f"PhieuMuonPhang: MaSach={k} co 2 MaTL ({cu} / {x['MaTL']}, keo theo 2 TenTL) o phieu {x['MaPhieu']}")
        elif loai == 'MaPhieu->NgayMuon':
            for k, rows in chon(pmp, 'MaPhieu', n):
                x = rows[-1]; cu = x['NgayMuon']
                x['NgayMuon'] = (datetime.date.fromisoformat(cu) + datetime.timedelta(days=1)).isoformat()
                nhat_ky.append(f"PhieuMuonPhang: MaPhieu={k} co 2 NgayMuon ({cu} / {x['NgayMuon']}) o sach {x['MaSach']}")
        elif loai == 'MaPhieu->MaDG':
            for k, rows in chon(pmp, 'MaPhieu', n):
                x = rows[-1]; cu = x['MaDG']; moi = r.choice([d for d in range(1, ndg) if d != cu and dg[d][1]])
                x['MaDG'] = moi; x['HoTen'], x['Lop'] = dg[moi]
                nhat_ky.append(f"PhieuMuonPhang: MaPhieu={k} co 2 MaDG ({cu} / {moi}, keo theo 2 HoTen) o sach {x['MaSach']}")
        # ---- cac loai duoi day chi dung cho phang_an4 (bat loi giai sai chi lo ra khi NULL lan gia tri)
        elif loai == 'MaDG->HoTen(LopNULL)':
            # doc gia Lop NULL o MOI dong (MaDG 7) bi go sai HoTen 1 dong -> COUNT(DISTINCT HoTen, Lop) = 0 khong thay
            for k, rows in chon(pmp, 'MaDG', n, lambda v: all(x['Lop'] is None for x in v)):
                x = rows[-1]; cu = x['HoTen']; x['HoTen'] = cu.rsplit(' ', 1)[0] + ' ' + r.choice([t for t in TEN if t != cu.split()[-1]])
                nhat_ky.append(f"PhieuMuonPhang: MaDG={k} (Lop NULL moi dong) co 2 HoTen ('{cu}' / '{x['HoTen']}') o phieu {x['MaPhieu']}")
        elif loai == 'MaDG->HoTen+LopNULL':
            # 1 dong vua sai HoTen vua mat Lop (NULL lan gia tri): MaDG->HoTen vi pham, MaDG->Lop KHONG vi pham (khong tinh NULL)
            for k, rows in chon(pmp, 'MaDG', n, lambda v: v[0]['Lop'] is not None and v[0]['MaDG'] not in (2, 18)
                                and len({x['HoTen'] for x in v}) == 1 and len({x['Lop'] for x in v}) == 1):
                x = rows[-1]; cu = (x['HoTen'], x['Lop'])
                x['HoTen'] = cu[0].rsplit(' ', 1)[0] + ' ' + r.choice([t for t in TEN if t != cu[0].split()[-1]]); x['Lop'] = None
                nhat_ky.append(f"PhieuMuonPhang: MaDG={k} co 2 HoTen ('{cu[0]}' / '{x['HoTen']}') va Lop '{cu[1]}' / NULL o phieu {x['MaPhieu']}")
        elif loai == 'MaSach->TenSach+TacGiaNULL':
            # 1 dong vua sai TenSach vua mat TacGia: MaSach->TenSach vi pham, MaSach->TacGia KHONG (khong tinh NULL)
            for k, rows in chon(pmp, 'MaSach', n, lambda v: v[0]['TacGia'] is not None and v[0]['MaSach'] not in ('S03', 'S20')
                                and len({x['TenSach'] for x in v}) == 1 and len({x['TacGia'] for x in v}) == 1):
                x = rows[-1]; cu = (x['TenSach'], x['TacGia']); x['TenSach'] = cu[0] + ' (tai ban)'; x['TacGia'] = None
                nhat_ky.append(f"PhieuMuonPhang: MaSach={k} co 2 TenSach ('{cu[0]}' / '{x['TenSach']}') va TacGia '{cu[1]}' / NULL o phieu {x['MaPhieu']}")
        else:
            raise ValueError(loai)
    # Moi vi pham tren chi sua 1 dong; dam bao khong 2 vi pham cung sua 1 dong cho cung khoa (r.sample tren khoa khac nhau)
    for loai, n in vi_pham_dp:
        if loai == 'MaHS->TenHS':
            for k, rows in chon(dp, 'MaHS', n):
                x = rows[-1]; cu = x['TenHS']; x['TenHS'] = cu.rsplit(' ', 1)[0] + ' ' + r.choice([t for t in TEN if t != cu.split()[-1]])
                nhat_ky.append(f"DiemPhang: MaHS={k} co 2 TenHS ('{cu}' / '{x['TenHS']}') o mon {x['MaMon']}")
        elif loai == 'MaHS->MaLop':
            for k, rows in chon(dp, 'MaHS', n):
                x = rows[-1]; cu = x['MaLop']; x['MaLop'] = r.choice([l for l in gv if l != cu]); x['TenGVCN'] = gv[x['MaLop']]
                nhat_ky.append(f"DiemPhang: MaHS={k} co 2 MaLop ({cu} / {x['MaLop']}, TenGVCN theo lop moi) o mon {x['MaMon']}")
        elif loai == 'MaLop->TenGVCN':
            for k, rows in chon(dp, 'MaLop', n):
                x = rows[-1]; cu = x['TenGVCN']; x['TenGVCN'] = ten_ngau_nhien(r)
                nhat_ky.append(f"DiemPhang: MaLop={k} co 2 TenGVCN ('{cu}' / '{x['TenGVCN']}') o dong ({x['MaHS']},{x['MaMon']})")
        elif loai == 'MaMon->TenMon':
            for k, rows in chon(dp, 'MaMon', n):
                x = rows[-1]; cu = x['TenMon']; x['TenMon'] = cu + ' nang cao'
                nhat_ky.append(f"DiemPhang: MaMon={k} co 2 TenMon ('{cu}' / '{x['TenMon']}') o dong ({x['MaHS']},{x['MaMon']})")
        # ---- chi dung cho phang_an4
        elif loai == 'MaHS->MaLop(cungGVCN)':
            # HS chuyen giua 12A1 va 10A2 (cung GVCN): MaHS->MaLop sai nhung MaHS->TenGVCN van dung
            for k, rows in chon(dp, 'MaHS', n, lambda v: v[0]['MaLop'] in ('12A1', '10A2') and len({x['MaLop'] for x in v}) == 1):
                x = rows[-1]; cu = x['MaLop']; x['MaLop'] = '10A2' if cu == '12A1' else '12A1'; x['TenGVCN'] = gv[x['MaLop']]
                assert gv['12A1'] == gv['10A2']
                nhat_ky.append(f"DiemPhang: MaHS={k} co 2 MaLop ({cu} / {x['MaLop']}, cung GVCN '{x['TenGVCN']}') o mon {x['MaMon']}")
        elif loai == 'HS1mon->TenGVCN':
            # them HS moi chi co 1 mon, lop co san nhung TenGVCN go sai: MaLop->TenGVCN sai, MaHS->TenGVCN van dung
            for _ in range(n):
                mahs = f"HS{len({x['MaHS'] for x in dp}) + 1:02d}"
                lop = r.choice(sorted(l for l in gv if l not in ('12A1', '10A2')))
                ten = ten_ngau_nhien(r)
                while ten in {x['TenHS'] for x in dp}: ten = ten_ngau_nhien(r)
                gvsai = ten_ngau_nhien(r)
                m = r.choice(sorted(MON))
                dp.append(dict(MaHS=mahs, TenHS=ten, MaLop=lop, TenGVCN=gvsai, MaMon=m, TenMon=MON[m], DiemSo=r.choice([x / 2 for x in range(0, 21)])))
                nhat_ky.append(f"DiemPhang: them {mahs} chi 1 mon ({m}), lop {lop} co 2 TenGVCN ('{gv[lop]}' / '{gvsai}')")
        else:
            raise ValueError(loai)
    ghi(f'phang_an{so}', pmp, dp, 'Ban an: co vi pham FD (xem README-misc.md).')
    for d in nhat_ky: print('   ', d)


if __name__ == '__main__':
    cong_khai()
    ban_an(1, 1601, [('MaDG->HoTen', 2), ('MaTL->TenTL', 1)], [('MaLop->TenGVCN', 1)])
    ban_an(2, 1602, [('MaSach->TacGia', 2), ('MaSach->TenSach', 1), ('MaPhieu->NgayMuon', 1)],
           [('MaHS->MaLop', 1), ('MaMon->TenMon', 1)])
    ban_an(3, 1603, [('MaPhieu->MaDG', 1), ('MaDG->Lop', 1), ('MaSach->MaTL', 1)],
           [('MaHS->TenHS', 1), ('MaLop->TenGVCN', 2)])
    # an4: bat cac loi giai sai chi lo ra khi NULL lan gia tri / HS 1 mon / HS doi lop cung GVCN
    ban_an(4, 1604, [('MaPhieu->MaDG', 1), ('MaDG->HoTen(LopNULL)', 1), ('MaDG->HoTen+LopNULL', 1),
                     ('MaSach->TenSach+TacGiaNULL', 1), ('MaTL->TenTL', 1)],
           [('MaHS->MaLop(cungGVCN)', 1), ('HS1mon->TenGVCN', 1)])
