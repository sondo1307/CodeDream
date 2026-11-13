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
    n = int(v[0])
    tt = [0] + [int(z) for z in v[1:1 + n]]
    r = [0] + [int(z) for z in v[1 + n:1 + n + n - 1]]
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if len(t) < 2:
        wa('Thiếu dòng thứ hai')
    T = I(t[0])
    rest = NN(t[1:], 6)
    if rest == [0]:
        rest = []
    lv = bytearray(n + 2)
    for i in rest:
        if not 2 <= i <= n:
            wa('Chỉ số người rời hàng không hợp lệ: %d' % i)
        if lv[i]:
            wa('Chỉ số lặp lại')
        lv[i] = 1
    cost = 0
    for i in range(1, n + 1):
        if lv[i]:
            continue
        if lv[i + 1]:
            cost += r[i]
        else:
            cost += tt[i]
    for i in range(2, n + 1):
        if lv[i] and lv[i - 1]:
            wa('Người %d đã rời hàng nên không mua hộ được' % (i - 1))
    if cost != T:
        wa('Tổng thời gian thực tế %d khác số đã in %d' % (cost, T))
    if T != opt:
        wa('Thời gian %d khác tối ưu %d' % (T, opt))


run(main)
