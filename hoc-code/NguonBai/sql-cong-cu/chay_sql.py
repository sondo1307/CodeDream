"""Chạy SQL trên MySQL soạn bài (127.0.0.1:3399, root không mật khẩu) giống hệt máy chấm của web.

  venv/bin/python tools/chay_sql.py --csdl thuvien --sql "SELECT * FROM Sach"
  venv/bin/python tools/chay_sql.py --csdl thuvien --file loigiai/x.sql [--kiemtra "SELECT ..."]
  venv/bin/python tools/chay_sql.py --csdl thuvien --schema        # in cấu trúc + dữ liệu các bảng

Mỗi lần chạy: tạo CSDL tạm, nạp csdl/<ten>.sql, đặt "hôm nay" = 2025-11-20 09:00:00, chạy câu lệnh của em,
in KẾT QUẢ CUỐI CÙNG (hoặc kết quả của --kiemtra nếu có) dạng: dòng tiêu đề cột, rồi mỗi dòng 1 bản ghi, ngăn bằng TAB.
NULL in là NULL. Lỗi: in "LOI <mã>: <thông báo>" ra stderr, thoát mã 2 (1064 = lỗi cú pháp).
"""
import argparse, datetime, decimal, os, sys, uuid, json
import pymysql
from pymysql.constants import CLIENT

GOC = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HOM_NAY = '2025-11-20 09:00:00'


def ket_noi(db=None):
    return pymysql.connect(host='127.0.0.1', port=3399, user='root', password='', database=db,
                           charset='utf8mb4', client_flag=CLIENT.MULTI_STATEMENTS, autocommit=True)


def o(v):
    if v is None: return 'NULL'
    if isinstance(v, bool): return '1' if v else '0'
    if isinstance(v, decimal.Decimal): return str(v)
    if isinstance(v, datetime.datetime): return v.strftime('%Y-%m-%d %H:%M:%S')
    if isinstance(v, datetime.date): return v.isoformat()
    if isinstance(v, datetime.timedelta):
        s = int(v.total_seconds()); dau = '-' if s < 0 else ''; s = abs(s)
        return f'{dau}{s // 3600:02d}:{s % 3600 // 60:02d}:{s % 60:02d}'
    if isinstance(v, float): return repr(v)
    if isinstance(v, (bytes, bytearray)): return v.decode('utf-8', 'replace')
    return str(v)


def bang(cur):
    cot = [d[0] for d in cur.description]
    dong = ['\t'.join(o(v) for v in r) for r in cur.fetchall()]
    return '\n'.join(['\t'.join(cot)] + dong)


def chay_script(cur, sql):
    """Chạy nhiều câu lệnh, trả kết quả (bảng) cuối cùng có cột, hoặc None."""
    cuoi = None
    cur.execute(sql)
    while True:
        if cur.description: cuoi = bang(cur)
        if not cur.nextset(): break
    return cuoi


def doc_csdl(ten):
    p = ten if ten.endswith('.sql') else os.path.join(GOC, 'csdl', ten + '.sql')
    return open(p, encoding='utf-8').read()


def chay(csdl, sql, kiemtra=None):
    db = 't_' + uuid.uuid4().hex[:12]
    c = ket_noi(); c.cursor().execute(f'CREATE DATABASE `{db}`'); c.close()
    try:
        c = ket_noi(db); cur = c.cursor()
        chay_script(cur, doc_csdl(csdl))
        cur.execute(f"SET TIMESTAMP = UNIX_TIMESTAMP('{HOM_NAY}')")
        cur.execute('SET SESSION max_execution_time = 5000')
        kq = chay_script(cur, sql)
        if kiemtra: kq = chay_script(cur, kiemtra)
        c.close()
        return kq
    finally:
        c = ket_noi(); c.cursor().execute(f'DROP DATABASE IF EXISTS `{db}`'); c.close()


def schema(csdl):
    db = 't_' + uuid.uuid4().hex[:12]
    c = ket_noi(); c.cursor().execute(f'CREATE DATABASE `{db}`'); c.close()
    try:
        c = ket_noi(db); cur = c.cursor(); chay_script(cur, doc_csdl(csdl))
        cur.execute('SHOW TABLES'); ds = [r[0] for r in cur.fetchall()]
        for t in ds:
            cur.execute(f'SHOW CREATE TABLE `{t}`'); print(cur.fetchone()[1] + ';')
            cur.execute(f'SELECT * FROM `{t}`'); print(bang(cur)); print()
    finally:
        c = ket_noi(); c.cursor().execute(f'DROP DATABASE IF EXISTS `{db}`'); c.close()


if __name__ == '__main__':
    ap = argparse.ArgumentParser()
    ap.add_argument('--csdl', required=True)
    ap.add_argument('--sql'); ap.add_argument('--file'); ap.add_argument('--kiemtra')
    ap.add_argument('--schema', action='store_true')
    a = ap.parse_args()
    if a.schema: schema(a.csdl); sys.exit(0)
    sql = a.sql if a.sql is not None else open(a.file, encoding='utf-8').read()
    try:
        kq = chay(a.csdl, sql, a.kiemtra)
    except pymysql.err.MySQLError as e:
        ma = e.args[0] if e.args else 0
        print(f'LOI {ma}: {e.args[1] if len(e.args) > 1 else e}', file=sys.stderr); sys.exit(2)
    print(kq if kq is not None else '(không có kết quả)')
