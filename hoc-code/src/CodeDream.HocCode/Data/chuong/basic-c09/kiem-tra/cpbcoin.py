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
    n = int(rd(1).split()[0])
    da = rd(3).split()
    t = rd(2).split()
    if len(t) < 2 or len(t) % 2:
        wa('Sai định dạng')
    if I(t[0]) != int(da[0]):
        wa('Số cách trả sai')
    k = I(t[1])
    if k != int(da[1]):
        wa('Số đồng xu tối thiểu sai')
    p = NN(t[2:], 4)
    seen = set(); cnt = 0; tot = 0
    for q in range(0, len(p), 2):
        c, b = p[q], p[q + 1]
        if not 1 <= b <= 20 or c < 1:
            wa('Cặp (a, b) không hợp lệ')
        if b in seen:
            wa('Mệnh giá %d lặp lại' % b)
        seen.add(b); cnt += c; tot += c * b * b
    if cnt != k:
        wa('Tổng số đồng xu khác số tối thiểu')
    if tot != n:
        wa('Tổng tiền %d khác %d' % (tot, n))


run(main)
