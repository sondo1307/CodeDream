"""Gộp khoá SQL vào web: Data/chuong/sql-cNN/, Data/sql/csdl/, NguonBai/sql-cNN/loigiai/.
Chạy: venv/bin/python tools/gop_sql.py [--chi id1,id2]  -> in báo cáo, ghi bao-cao-gop.json."""
import glob, gzip, json, os, re, shutil, sys
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import chay_sql  # noqa: E402

SQL = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
REPO = '/Users/codedream/Documents/CodeDream-HocCode'
WEB = REPO + '/src/CodeDream.HocCode'
DATA = WEB + '/Data/chuong'
NGUON = REPO + '/NguonBai'

CHUONG = [
    ('sql-c01', 'Chương 1. Tạo bảng (DDL)'),
    ('sql-c02', 'Chương 2. Thêm, sửa, xoá dữ liệu (DML)'),
    ('sql-c03', 'Chương 3. Truy vấn một bảng (SELECT)'),
    ('sql-c04', 'Chương 4. Nối bảng (JOIN)'),
    ('sql-c05', 'Chương 5. LEFT JOIN và SELF JOIN'),
    ('sql-c06', 'Chương 6. Truy vấn con và phép chia'),
    ('sql-c07', 'Chương 7. GROUP BY và hàm gộp'),
    ('sql-c08', 'Chương 8. Xử lý chuỗi và CASE'),
    ('sql-c09', 'Chương 9. Ngày giờ'),
    ('sql-c10', 'Chương 10. UNION, IN, LIKE, BETWEEN và bảng dẫn xuất'),
    ('sql-c11', 'Chương 11. Thiết kế CSDL: bản số, thực thể yếu, chuyên biệt hoá'),
    ('sql-c12', 'Chương 12. Chuẩn hoá và phụ thuộc hàm'),
    ('sql-c13', 'Chương 13. Ôn tập tổng hợp'),
    ('sql-c14', 'Chương 14. Nâng cao: CTE và hàm cửa sổ'),
    ('sql-c15', 'Chương 15. Thám tử SQL: vụ mất sách quý'),
]
# Khái niệm chương sau (Robo không dùng khi gợi ý cho chương trước).
SAU = ['JOIN', 'LEFT JOIN / SELF JOIN', 'truy vấn con (subquery)', 'GROUP BY và hàm gộp', 'hàm xử lý chuỗi và CASE',
       'hàm ngày giờ', 'UNION và bảng dẫn xuất', 'CTE (WITH) và hàm cửa sổ']
CHUA_DAY = {
    'sql-c01': SAU, 'sql-c02': SAU, 'sql-c03': SAU, 'sql-c04': SAU[1:], 'sql-c05': SAU[2:], 'sql-c06': SAU[3:],
    'sql-c07': SAU[4:], 'sql-c08': SAU[5:], 'sql-c09': SAU[6:], 'sql-c10': SAU[7:], 'sql-c11': SAU[7:], 'sql-c12': SAU[7:],
    'sql-c13': SAU[7:], 'sql-c14': [], 'sql-c15': [],
}
CODE_MAU = '-- Viết câu lệnh MySQL của em ở đây\n'


def ds_an(csdl):
    return sorted(os.path.basename(p)[:-4] for p in glob.glob(f'{SQL}/csdl/{csdl}_an*.sql'))


def dau_vao(csdl, kiem):
    return f'@csdl {csdl}' + (f'\n@kiemtra {kiem.strip()}' if kiem else '')


def mot_bai(f):
    b = json.load(open(f))
    sql = open(f[:-5] + '.sql', encoding='utf-8').read()
    kiem = b.get('kiemTra') or None
    vd, an, loi = [], [], []
    for ds, ten in ((b.get('csdlViDu') or [b['csdl']], 'vd'), (ds_an(b['csdl']), 'an')):
        for c in ds:
            try:
                kq = chay_sql.chay(c, sql, kiem)
            except Exception as e:  # noqa: BLE001
                loi.append(f'{c}: {e}'); continue
            if kq is None: loi.append(f'{c}: không có bảng kết quả'); continue
            (vd if ten == 'vd' else an).append({'dauVao': dau_vao(c, kiem), 'mongDoi': kq})
    return b, sql, vd, an, loi


def main():
    chi = set(sys.argv[sys.argv.index('--chi') + 1].split(',')) if '--chi' in sys.argv else None
    files = sorted(glob.glob(f'{SQL}/bai/*.json'))
    if chi: files = [f for f in files if os.path.basename(f)[:-5] in chi]
    with ThreadPoolExecutor(6) as ex:
        kq = list(ex.map(mot_bai, files))
    # CSDL: chép mọi file .sql (công khai và ẩn) vào web.
    os.makedirs(WEB + '/Data/sql/csdl', exist_ok=True)
    for p in glob.glob(f'{SQL}/csdl/*.sql'):
        shutil.copy(p, WEB + '/Data/sql/csdl/')
    ten = dict(CHUONG)
    for i, (cid, t) in enumerate(CHUONG):
        d = f'{DATA}/{cid}'
        if not glob.glob(f'{SQL}/bai/{cid.replace("sql-c", "sql")}-*.json') and not os.path.isdir(d): continue
        os.makedirs(d + '/bai', exist_ok=True); os.makedirs(d + '/test-an', exist_ok=True)
        gt = f'{SQL}/gioi-thieu/{cid}.md'
        json.dump({'id': cid, 'ten': f'SQL · {t}', 'thuTu': 150 + i, 'nhomTuoi': 'cap3', 'codeMau': {'sql': CODE_MAU},
                   'khaiNiemChuaDay': CHUA_DAY[cid], 'bacGoiYToiDa': 3,
                   'gioiThieu': open(gt, encoding='utf-8').read().strip() if os.path.exists(gt) else None},
                  open(d + '/chuong.json', 'w'), ensure_ascii=False, indent=2)
    bao = []
    for b, sql, vd, an, loi in kq:
        cid = b['chuong']; d = f'{DATA}/{cid}'
        if cid not in ten: bao.append({'id': b['id'], 'loi': ['chương lạ ' + cid]}); continue
        goc = re.sub(r'[#*`|]', '', b['deBai']).strip().split('\n')[0]
        bai = {'id': b['id'], 'tieuDe': b['tieuDe'], 'moTaNgan': (goc[:107] + '…') if len(goc) > 110 else goc,
               'nhomTuoi': '', 'deBai': b['deBai'], 'codeMau': ({'sql': b['codeMau']} if b.get('codeMau') else {}),
               'tests': vd, 'bacGoiYToiDa': 0, 'khaiNiemChuaDay': [], 'thuTu': b['thuTu'], 'doKho': b.get('doKho') or 1,
               'maGoc': b['id'].upper(), 'soSanh': b.get('soSanh', 'bang')}
        json.dump(bai, open(f'{d}/bai/{b["id"]}.json', 'w'), ensure_ascii=False, indent=1)
        with gzip.open(f'{d}/test-an/{b["id"]}.json.gz', 'wt', encoding='utf-8') as g:
            json.dump(an, g, ensure_ascii=False)
        sl_f = f'{d}/test-an/_so-luong.json'
        sl = json.load(open(sl_f)) if os.path.exists(sl_f) else {}
        sl[b['id']] = len(an)
        json.dump(dict(sorted(sl.items())), open(sl_f, 'w'), ensure_ascii=False, indent=0)
        gy = f'{SQL}/goi-y/{b["id"]}.json'
        if os.path.exists(gy):
            os.makedirs(f'{d}/goi-y', exist_ok=True); shutil.copy(gy, f'{d}/goi-y/{b["id"]}.json')
        os.makedirs(f'{NGUON}/{cid}/loigiai', exist_ok=True)
        open(f'{NGUON}/{cid}/loigiai/{b["id"]}.sql', 'w', encoding='utf-8').write(sql)
        # Bản ẩn cho kết quả giống hệt ví dụ ở mọi bản: không bắt được bài chép cứng.
        giong = bool(vd) and all(t['mongDoi'] == vd[0]['mongDoi'] for t in an)
        bao.append({'id': b['id'], 'vd': len(vd), 'an': len(an), 'loi': loi, 'anGiongViDu': giong,
                    'rong': [t['dauVao'].split('\n')[0] for t in vd + an if t['mongDoi'].count('\n') == 0]})
    json.dump(bao, open(f'{SQL}/bao-cao-gop.json', 'w'), ensure_ascii=False, indent=0)
    print('xong', len(bao), 'bài')
    for x in bao:
        if x.get('loi') or x.get('anGiongViDu') or x.get('rong'): print(' ', x)


if __name__ == '__main__':
    main()
