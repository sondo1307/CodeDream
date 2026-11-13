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
    n = int(v[0]); g = v[1:1 + n]
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if len(t) != 5:
        wa('Cần đúng 3 dòng: số miếng, "R u", "C v"')
    k = I(t[0])
    if k != opt:
        wa('Số sô cô la %d khác tối ưu %d' % (k, opt))
    if t[1] != b'R' or t[3] != b'C':
        wa('Dòng 2 phải dạng "R u", dòng 3 dạng "C v"')
    u = I(t[2]); c = I(t[4])
    if not (1 <= u < n and 1 <= c < n):
        wa('Nhát cắt phải nằm giữa hai dòng/cột (1..N-1)')
    dem = [0, 0, 0, 0]
    for i in range(n):
        row = g[i]
        for j in range(n):
            if row[j] == 35:
                dem[(i >= u) * 2 + (j >= c)] += 1
    if min(dem) != k:
        wa('Cách cắt này cho phần của An %d miếng, không phải %d' % (min(dem), k))


run(main)
