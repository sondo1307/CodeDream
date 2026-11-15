"""Sinh thuvien_an4.sql: ban an thu 4 cua ho thuvien, thiet ke de BAT cac loi giai sai con lot o an1..an3.

Chay: python3 csdl/sinh/thuvien_an4.py   (chi ghi thuvien_an4.sql, KHONG dung toi an1..an3)
Dung lai ham sinh() cua thuvien.py (seed 404) roi bien doi co chu dich:
  - DOI MA THE LOAI (1 Lich su, 2 Tin hoc, 3 Van hoc, 4 Thieu nhi, 5 Khoa hoc, 6 Dia ly (rong), 7 Ngoai ngu, 8 Ky nang song)
    -> bat chep cung MaTL = 2 'Khoa hoc', IN (2,3), MaTL = 1 'Van hoc', MaTL = 8 'Dia ly'.
  - MaPhieu KHONG tang theo NgayMuon (hoan vi ngau nhien) -> bat ORDER BY NgayMuon thay MaPhieu va nguoc lai,
    LEAD/LAG theo MaPhieu.
  - 3 cuon 'Tay Du Ky': 2 cuon trung het (TenSach, TacGia, Gia) o Van hoc, 1 cuon o Thieu nhi
    -> bat DISTINCT thua, '= (SELECT ... LIMIT 1)'; tong luot 3 cuon = dung so luot lon nhat -> bat GROUP BY TenSach.
  - 2 sach dong hang so luot muon lon nhat (khong phai S05) -> bat LIMIT 1, chep cung S05.
  - MOI sach deu da duoc muon -> bat chep cung NhoNhat = 0 (sql11-09).
  - 2 sach TacGia NULL, deu xuat ban >= 2010 -> nhom NULL dat >= 2 (sql07-08 quen loai NULL).
  - Sach MaTL NULL gia > 100000 va duoc muon nhieu -> bat LEFT JOIN o sql04-05, trung binh tinh ca sach NULL (sql13-06).
  - Mot the loai co so luot DUNG BANG trung binh (sql13-06 '>=' thay '>').
  - Mot sach chi duoc muon trong nam 2025 dung ngay 2025-01-01 (sql13-02 bien '> 2025-01-01').
  - Doc gia 'Nguyen Van Anh' co phieu muon (sql04-08 LIKE 'Nguyen Van An%').
"""
import importlib.util, os, random, datetime as dt, collections

GOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
_spec = importlib.util.spec_from_file_location('tv', os.path.join(GOC, 'sinh', 'thuvien.py'))
tv = importlib.util.module_from_spec(_spec); _spec.loader.exec_module(tv)

TEN = 'thuvien_an4'
SEED = 414
# ten the loai -> ma moi
MA_MOI = {'Lich su': 1, 'Tin hoc': 2, 'Van hoc': 3, 'Thieu nhi': 4, 'Khoa hoc': 5, 'Dia ly': 6,
          'Ngoai ngu': 7, 'Ky nang song': 8}


def sinh_an4():
    tl, S, D, P, CT, rong, chua, kmuon = tv.sinh(
        SEED, 50, 40, 150,
        dict(gia_max=280000, ti_le_lop_null=0.12, ma_phieu_dau=401, matl_null=True, phieu_rong=2))
    r = random.Random(SEED + 1)

    # ---- 1. doi ma the loai
    cu_moi = {ma: MA_MOI[ten] for ma, ten in tl}
    tl = sorted([(MA_MOI[ten], ten) for _, ten in tl])
    for s in S:
        if s[6] is not None: s[6] = cu_moi[s[6]]
    VH, TN, KH = MA_MOI['Van hoc'], MA_MOI['Thieu nhi'], MA_MOI['Khoa hoc']

    # ---- 2. Tay Du Ky: dung 3 cuon (S15, S16 trung het; S21 o Thieu nhi)
    for i, s in enumerate(S):
        if s[1] == 'Tay Du Ky' and i not in (14, 15, 20):
            s[1:3] = ['Thuy Hu', 'Thi Nai Am']   # ban goc (neu co) doi ten de chi con dung 3 cuon
    for k in (14, 15):
        S[k][1:4] = ['Tay Du Ky', 'Ngo Thua An', S[k][3]]
        S[k][5] = 89000.0; S[k][6] = VH
    S[14][3], S[15][3] = 1998, 2020
    S[20][1:7] = ['Tay Du Ky', 'Ngo Thua An', 2015, 7, 65000.0, TN]
    # ---- 3. TacGia NULL: S12 (san co) + S20, deu >= 2010
    S[11][3] = 2015
    S[19][2] = None; S[19][3] = 2018
    # ---- 4. sach MaTL NULL (S14) gia > 100000
    S[13][5] = 135000.0
    # ---- 5. doc gia 'Nguyen Van Anh' (MaDG 7)
    D[6][1] = 'Nguyen Van Anh'
    if D[6][3] is not None: D[6][3] = 'anh7@' + D[6][3].split('@')[1]
    ten = [d[1].strip() for d in D]
    assert all(ten.count(t) == 1 for t in ten if t != 'Nguyen Van An') and ten.count('Nguyen Van An') == 2

    pm = {p[0]: p for p in P}
    ct = collections.defaultdict(set)
    for a, b in CT: ct[a].add(b)
    if 7 in kmuon or not any(p[1] == 7 for p in P):
        p = next(p for p in P if p[1] not in (1, 2, 3) and p[0] not in rong and p[2].year == 2025)
        p[1] = 7

    def luot():
        c = collections.Counter()
        for a in ct:
            for b in ct[a]: c[b] += 1
        return c

    def nam(ma): return pm[ma][2].year
    khong_rong = [m for m in sorted(pm) if m not in rong]
    ngay = {m: pm[m][2] for m in pm}

    # ---- 6. sach X chi muon trong 2025 dung ngay 2025-01-01 (sql13-02)
    X = S[30][0]
    p0101 = next(m for m in pm if ngay[m] == dt.date(2025, 1, 1))
    for m in list(ct):
        if X in ct[m] and nam(m) == 2025: ct[m].discard(X)
    ct[p0101].add(X)
    p2024 = [m for m in khong_rong if nam(m) == 2024 and X not in ct[m]]
    ct[r.choice(p2024)].add(X)

    # ---- 7. moi sach deu da duoc muon
    def them(ma_sach, n, chi_nam=None):
        ung = [m for m in khong_rong if ma_sach not in ct[m] and (chi_nam is None or nam(m) == chi_nam)]
        ung.sort(key=lambda m: (len(ct[m]) >= 4, r.random()))
        for m in ung[:n]: ct[m].add(ma_sach)
    c = luot()
    for s in S:
        if c[s[0]] == 0: them(s[0], 1, 2024 if s[0] == X else None)

    # ---- 7b. co doc gia muon du MOI cuon Fujiko F. Fujio (sql06-13 khong rong)
    fuji = [s[0] for s in S if s[2] == 'Fujiko F. Fujio']
    dg_fuji = collections.Counter(pm[m][1] for m in ct for b in ct[m] if b in fuji)
    R = max((d for d in dg_fuji if d not in (1, 7)), key=lambda d: (dg_fuji[d], -d))
    phieu_R = [m for m in khong_rong if pm[m][1] == R]
    for b in fuji:
        if not any(b in ct[m] for m in phieu_R): ct[r.choice(phieu_R)].add(b)

    # ---- 7c. sql13-03: hoa o vi tri dan dau so phieu thang 9/2025
    def thang9(m): return pm[m][2].year == 2025 and pm[m][2].month == 9
    def dem9(): return collections.Counter(pm[m][1] for m in pm if thang9(m))
    tong = collections.Counter(p[1] for p in pm.values())
    c9 = dem9(); R1, R2 = [d for d, _ in c9.most_common(2)]
    for m in sorted(pm, key=lambda m: r.random()):
        if dem9()[R2] >= c9[R1]: break
        o = pm[m][1]
        if thang9(m) and o not in (1, 7, R1, R2) and tong[o] >= 2:
            pm[m][1] = R2; tong[o] -= 1; tong[R2] += 1
    c9 = dem9(); assert c9[R1] == c9[R2] and sorted(c9.values())[-3] < c9[R1], c9

    # ---- 8. sach muon nhieu nhat: 2 sach dong hang M (khong phai S05); 3 cuon Tay Du Ky cong lai = M
    c = luot()
    TOP = [S[22][0], S[25][0]]
    TDK = [S[14][0], S[15][0], S[20][0]]
    M = max(c.values()) + 1
    def dat(ma, muc):
        hien = luot()[ma]
        if hien < muc: them(ma, muc - hien, 2024 if ma == X else None)
        elif hien > muc:
            bo = [m for m in sorted(ct) if ma in ct[m] and len(ct[m]) > 1 and not (ma == X and m == p0101)]
            r.shuffle(bo)
            for m in bo[:hien - muc]: ct[m].discard(ma)
    for ma in TOP: dat(ma, M)
    dat(TDK[0], M // 2); dat(TDK[1], M // 3); dat(TDK[2], M - M // 2 - M // 3)

    # ---- 9. sql13-06: mot the loai DUNG bang trung binh, mot the loai nam giua TB dung va TB tinh ca sach NULL
    matl = {s[0]: s[6] for s in S}
    def theo_tl():
        c = luot(); k = collections.Counter({m: 0 for m, _ in tl})
        for b, n in c.items():
            if matl[b] is not None: k[matl[b]] += n
        return k
    co_dinh = set(TOP + TDK + [X])
    def them_tl(ma_tl, n):
        ung = [s[0] for s in S if s[6] == ma_tl and s[0] not in co_dinh]
        for _ in range(n):
            c = luot()
            b = min(ung, key=lambda b: (c[b], b))
            if c[b] + 1 >= M: raise RuntimeError('vuot M')
            them(b, 1)
    k = theo_tl(); T = sum(k.values())
    ds = sorted(k, key=lambda x: k[x])
    # tim (E: bang TB, G: = TB + 1, F: nhan phan du) bang vet can
    loi = None
    for E in ds:
        for G in ds:
            if G == E or G == MA_MOI['Dia ly'] or E == MA_MOI['Dia ly']: continue
            for F in ds:
                if F in (E, G) or F == MA_MOI['Dia ly']: continue
                for y in range(0, 15):
                    for xe in range(0, 40):
                        for xg in range(0, 40):
                            TT = T + xe + xg + y
                            if TT % 8: continue
                            A = TT // 8
                            if k[E] + xe == A and k[G] + xg == A + 1 and k[F] + y < A and \
                               all(k[o] != A for o in k if o not in (E, G, F)):
                                loi = (E, G, F, xe, xg, y); break
                        if loi: break
                    if loi: break
                if loi: break
            if loi: break
        if loi: break
    assert loi, 'khong giai duoc sql13-06'
    E, G, F, xe, xg, y = loi
    them_tl(E, xe); them_tl(G, xg); them_tl(F, y)
    k = theo_tl(); T = sum(k.values()); A = T / 8
    # sach MaTL NULL (S14) duoc muon du nhieu de TB tinh ca no >= A + 1
    dat(S[13][0], max(luot()[S[13][0]], 8 + 2))

    # ---- 10. MaPhieu khong theo ngay: hoan vi ma phieu
    ma_cu = sorted(pm)
    ma_moi = ma_cu[:]; r.shuffle(ma_moi)
    doi = dict(zip(ma_cu, ma_moi))
    P2 = sorted([[doi[p[0]], p[1], p[2], p[3]] for p in P], key=lambda p: p[0])
    CT2 = sorted([doi[a], b] for a in ct for b in ct[a])
    rong2 = sorted(doi[m] for m in rong)
    return tl, S, D, P2, CT2, rong2, dict(E=E, G=G, F=F, A=A, M=M, TOP=TOP, TDK=TDK, X=X, k=dict(k))


if __name__ == '__main__':
    ddl = tv.lay_ddl()
    tl, s, d, pm, ct, rong, info = sinh_an4()
    noi = (f'-- {TEN}: du lieu AN cua ho thuvien (sinh boi csdl/sinh/thuvien_an4.py, seed {SEED}).\n'
           f'-- DDL giong het thuvien.sql. Xem csdl/README-thuvien.md.\n'
           + ddl +
           tv.insert('TheLoai', ['MaTL', 'TenTL'], tl) +
           tv.insert('DocGia', ['MaDG', 'HoTen', 'Lop', 'Email'], d) +
           tv.insert('Sach', ['MaSach', 'TenSach', 'TacGia', 'NamXuatBan', 'SoLuong', 'Gia', 'MaTL'], s) +
           tv.insert('PhieuMuon', ['MaPhieu', 'MaDG', 'NgayMuon', 'NgayTra'], pm) +
           tv.insert('ChiTietMuon', ['MaPhieu', 'MaSach'], ct))
    open(os.path.join(GOC, TEN + '.sql'), 'w', encoding='utf-8').write(noi)
    print(f'{TEN}: TheLoai={len(tl)} DocGia={len(d)} Sach={len(s)} PhieuMuon={len(pm)} ChiTietMuon={len(ct)} '
          f'| phieu rong={rong} | {info}')
