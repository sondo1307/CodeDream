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
    m, n = int(v[0]), int(v[1])
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if len(t) != 1 + n:
        wa('Cần đúng 1 + n số')
    S = I(t[0])
    rows = NN(t[1:], 5)
    tot = 0; prev = None
    for j, r in enumerate(rows):
        if not 1 <= r <= m:
            wa('Chỉ số hàng ngoài phạm vi')
        if prev is not None and abs(r - prev) > 1:
            wa('Bước đi không hợp lệ ở cột %d' % (j + 1))
        prev = r
        tot += int(v[2 + (r - 1) * n + j])
    if tot != S:
        wa('Tổng thực tế %d khác số đã in %d' % (tot, S))
    if S != opt:
        wa('Tổng %d khác tối ưu %d' % (S, opt))


run(main)
