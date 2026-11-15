"""So một lời giải khác với lời giải mẫu của bài trên MỌI CSDL (ví dụ + ẩn), đúng luật chấm của web.

  venv/bin/python tools/so_sanh.py <id> <file_loi_giai_khac.sql>
In từng CSDL: DUNG / SAI (kèm vài dòng khác nhau) / LOI. Thoát 0 nếu đúng hết.
Luật: bỏ tên cột; so số cột + giá trị; số so theo giá trị (45000 = 45000.00); "bang" bỏ qua thứ tự dòng, "bang-thu-tu" so cả thứ tự."""
import decimal, glob, json, os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import chay_sql  # noqa: E402

SQL = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def chuan_o(o):
    o = o.rstrip()
    if o and (o[0].isdigit() or o[0] in '-.'):
        try:
            x = decimal.Decimal(o)
            s = format(x.normalize(), 'f')
            return '0' if s in ('-0', '0') else s
        except decimal.InvalidOperation:
            pass
    return o


def doc(t):
    if t is None: return None
    d = t.replace('\r\n', '\n').rstrip('\n').split('\n')
    if not d or not d[0]: return None
    return len(d[0].split('\t')), ['\t'.join(chuan_o(x) for x in r.split('\t')) for r in d[1:]]


def khop(a, b, thu_tu):
    a, b = doc(a), doc(b)
    if a is None or b is None or a[0] != b[0] or len(a[1]) != len(b[1]): return False
    x, y = a[1], b[1]
    if not thu_tu: x, y = sorted(x), sorted(y)
    return x == y


def main():
    bid, khac = sys.argv[1], open(sys.argv[2], encoding='utf-8').read()
    b = json.load(open(f'{SQL}/bai/{bid}.json'))
    mau = open(f'{SQL}/bai/{bid}.sql', encoding='utf-8').read()
    ds = (b.get('csdlViDu') or [b['csdl']]) + sorted(os.path.basename(p)[:-4] for p in glob.glob(f'{SQL}/csdl/{b["csdl"]}_an*.sql'))
    thu_tu = b.get('soSanh', 'bang') == 'bang-thu-tu'
    tat = True
    for c in ds:
        try:
            dap = chay_sql.chay(c, mau, b.get('kiemTra'))
        except Exception as e:  # noqa: BLE001
            print(f'{c}: LỜI GIẢI MẪU LỖI {e}'); tat = False; continue
        try:
            ra = chay_sql.chay(c, khac, b.get('kiemTra'))
        except Exception as e:  # noqa: BLE001
            print(f'{c}: LOI {e}'); tat = False; continue
        if khop(ra, dap, thu_tu):
            print(f'{c}: DUNG')
        else:
            tat = False
            print(f'{c}: SAI\n  mẫu ({(dap or "").count(chr(10))} dòng): {(dap or "")[:400]!r}\n  khác ({(ra or "").count(chr(10))} dòng): {(ra or "")[:400]!r}')
    sys.exit(0 if tat else 1)


if __name__ == '__main__':
    main()
