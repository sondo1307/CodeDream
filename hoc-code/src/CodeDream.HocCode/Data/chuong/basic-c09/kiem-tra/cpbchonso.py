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
    n = int(v[0]); a = [int(z) for z in v[1:1 + n]]
    opt = int(rd(3).split()[1])
    t = rd(2).split()
    if len(t) < 2:
        wa('Dòng đầu cần hai số')
    k = I(t[0]); s = I(t[1])
    if len(t) != 2 + k:
        wa('Số chỉ số không khớp M')
    idx = NN(t[2:], 5)
    ch = bytearray(n + 1); tot = 0
    for i in idx:
        if not 1 <= i <= n:
            wa('Chỉ số ngoài phạm vi')
        if ch[i]:
            wa('Chỉ số %d bị lặp' % i)
        ch[i] = 1; tot += a[i - 1]
    for i in range(1, n - 1):
        c3 = ch[i] + ch[i + 1] + ch[i + 2]
        if c3 == 3:
            wa('Có 3 số liên tiếp %d..%d được chọn' % (i, i + 2))
        if c3 == 0:
            wa('Có 3 số liên tiếp %d..%d không được chọn' % (i, i + 2))
    if tot != s:
        wa('Tổng thực tế %d khác số đã in %d' % (tot, s))
    if s != opt:
        wa('Tổng %d khác tối ưu %d' % (s, opt))


run(main)
