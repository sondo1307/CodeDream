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
    s, n = int(v[0]), int(v[1])
    c = [int(v[2 + 2 * i]) for i in range(n)]; m = [int(v[3 + 2 * i]) for i in range(n)]
    da = rd(3).split()
    t = rd(2).split()
    if not t:
        wa('Output rỗng')
    if I(t[0]) != int(da[0]):
        wa('Số cách (mod 131131) sai')
    if len(da) == 1:
        if len(t) != 1:
            wa('Không có cách mua nào, không được in thêm')
        return
    if len(t) != 1 + n:
        wa('Cần in đúng n số mô tả cách mua')
    q = NN(t[1:], 5)
    tot = 0
    for i in range(n):
        if q[i] > m[i]:
            wa('Mặt hàng %d mua quá số lượng cho phép' % (i + 1))
        tot += q[i] * c[i]
    if tot != s:
        wa('Tổng tiền %d khác s = %d' % (tot, s))


run(main)
