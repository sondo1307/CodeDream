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
    M, N = int(v[0]), int(v[1])
    a = [int(z) for z in v[2:2 + M]]; b = [int(z) for z in v[2 + M:2 + M + N]]
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if not t:
        wa('Output rỗng')
    K = I(t[0])
    if K != opt:
        wa('Độ dài %d khác tối ưu %d' % (K, opt))
    if len(t) != 1 + 3 * K:
        wa('Cần đúng 3K số sau K')
    c = [I(z) for z in t[1:1 + K]]
    ia = NN(t[1 + K:1 + 2 * K], 5); ib = NN(t[1 + 2 * K:], 5)
    pa = pb = 0
    for q in range(K):
        if not (pa < ia[q] <= M and pb < ib[q] <= N):
            wa('Chỉ số phải tăng dần và trong phạm vi')
        pa, pb = ia[q], ib[q]
        if a[pa - 1] != c[q] or b[pb - 1] != c[q]:
            wa('Số hạng thứ %d không khớp với chỉ số' % (q + 1))


run(main)
