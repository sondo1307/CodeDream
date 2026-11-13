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
    n, S = int(v[0]), int(v[1]); a = [int(z) for z in v[2:2 + n]]
    best = int(rd(3).split()[0])
    t = rd(2).split()
    if not t:
        wa('Output rỗng')
    C = I(t[0])
    if (len(t) - 1) % 2:
        wa('Các dòng sau phải là cặp (chỉ số, số lượng)')
    p = NN(t[1:], 10)
    seen = set(); tot = 0; cnt = 0
    for q in range(0, len(p), 2):
        i, c = p[q], p[q + 1]
        if not 1 <= i <= n:
            wa('Chỉ số mệnh giá ngoài phạm vi')
        if i in seen:
            wa('Chỉ số mệnh giá lặp lại')
        seen.add(i)
        tot += a[i - 1] * c; cnt += c
    if tot != S:
        wa('Tổng tiền %d khác S = %d' % (tot, S))
    if cnt != C:
        wa('Tổng số đồng %d khác số đã in %d' % (cnt, C))
    if C > best:
        wa('Số đồng %d nhiều hơn đáp án %d' % (C, best))


run(main)
