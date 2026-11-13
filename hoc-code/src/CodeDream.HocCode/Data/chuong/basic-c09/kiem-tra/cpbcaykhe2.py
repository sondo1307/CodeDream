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
    N, M = int(v[0]), int(v[1])
    a = [int(v[2 + 2 * i]) for i in range(N)]; b = [int(v[3 + 2 * i]) for i in range(N)]
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if len(t) < 2:
        wa('Thiếu dữ liệu')
    V = I(t[0]); K = I(t[1])
    if len(t) != 2 + K:
        wa('Số đồ vật không khớp K')
    idx = NN(t[2:], 5)
    if len(set(idx)) != K:
        wa('Đồ vật bị lặp')
    sa = sb = 0
    for i in idx:
        if not 1 <= i <= N:
            wa('Số hiệu đồ vật ngoài phạm vi')
        sa += a[i - 1]; sb += b[i - 1]
    if sb > M:
        wa('Tổng thể tích %d vượt M = %d' % (sb, M))
    if sa != V:
        wa('Tổng giá trị thực tế %d khác số đã in %d' % (sa, V))
    if V != opt:
        wa('Giá trị %d khác tối ưu %d' % (V, opt))


run(main)
