import sys, re


def _out(m):
    try:
        sys.stdout.buffer.write((m + '\n').encode('utf-8'))
        sys.stdout.flush()
    except Exception:
        pass


class _Ket(Exception):
    def __init__(self, ma, m):
        self.ma = ma
        self.m = m


def wa(m='Sai'):
    raise _Ket(1, m)


def ok(m='Đúng'):
    raise _Ket(0, m)


_INT = re.compile(rb'-?[0-9]{1,20}\Z')
_NN = re.compile(rb'[0-9 ]*\Z')


def I(t):
    if not _INT.match(t):
        wa('Không phải số nguyên: %r' % t[:20])
    return int(t)


def NN(toks, maxlen=19):
    """Danh sách số nguyên không âm (nhanh)."""
    if not toks:
        return []
    if not _NN.match(b' '.join(toks)) or max(map(len, toks)) > maxlen:
        wa('Có token không phải số nguyên không âm hợp lệ')
    return list(map(int, toks))


def rd(i):
    with open(sys.argv[i], 'rb') as f:
        return f.read()


def lines_of(b):
    return [l.split() for l in b.split(b'\n') if l.strip()]


def run(main):
    try:
        main()
        ok()
    except _Ket as k:
        _out(k.m)
        sys.exit(k.ma)
    except Exception as e:
        _out('Lỗi khi đọc output: %s' % type(e).__name__)
        sys.exit(1)

# ---------------------------------------------------------------
def main():
    v = rd(1).split()
    n, K = int(v[0]), int(v[1]); a = [int(z) for z in v[2:2 + n]]
    da = b''.join(rd(3).split())
    s = b''.join(rd(2).split()).decode('utf-8').replace('−', '-')
    if not s:
        wa('Output rỗng')
    if s[0] != chr(da[0]):
        wa('Kết luận có/không sai')
    if s[0] == '0':
        if s != '0':
            wa('Thừa ký tự sau 0')
        return
    if s[0] != '1' or len(s) != n:
        wa('Cần đúng n - 1 dấu sau ký tự 1')
    val = a[0]
    for i, ch in enumerate(s[1:]):
        if ch == '+':
            val += a[i + 1]
        elif ch == '-':
            val -= a[i + 1]
        else:
            wa('Ký tự không hợp lệ')
    if val != K:
        wa('Giá trị biểu thức %d khác K = %d' % (val, K))


run(main)
