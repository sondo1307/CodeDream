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
    n, m, x, y = map(int, v[:4])
    a = v[4:4 + n]; b = v[4 + n:4 + n + m]
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if not t:
        wa('Output rỗng')
    k = I(t[0])
    if k != opt:
        wa('Số lính %d khác tối ưu %d' % (k, opt))
    if len(t) != 1 + 2 * k:
        wa('Số lượng cặp không khớp k')
    p = NN(t[1:], 7)
    us = bytearray(n + 1); vs = bytearray(m + 1)
    for q in range(k):
        u = p[2 * q]; w = p[2 * q + 1]
        if not (1 <= u <= n and 1 <= w <= m):
            wa('Chỉ số ngoài phạm vi')
        if us[u] or vs[w]:
            wa('Lính hoặc áo bị dùng lại')
        us[u] = 1; vs[w] = 1
        au = int(a[u - 1]); bw = int(b[w - 1])
        if not (au - x <= bw <= au + y):
            wa('Áo %d không vừa lính %d' % (w, u))


run(main)
