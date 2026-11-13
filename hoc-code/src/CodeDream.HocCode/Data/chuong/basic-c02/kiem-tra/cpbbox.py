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
    n = int(v[0]); a = [int(x) for x in v[1:1 + n]]
    opt = int(rd(3).split()[0])
    L = lines_of(rd(2))
    if not L or len(L[0]) != 1:
        wa('Dòng đầu phải chứa đúng một số D')
    D = I(L[0][0])
    if D != opt:
        wa('Số đống %d khác tối ưu %d' % (D, opt))
    if len(L) - 1 != D:
        wa('Số dòng mô tả đống (%d) khác D' % (len(L) - 1))
    used = bytearray(n + 1)
    for row in L[1:]:
        p = NN(row, 6)
        prev = -1
        for x in p:
            if x < 1 or x > n:
                wa('Số hiệu hộp ngoài phạm vi')
            if used[x]:
                wa('Hộp %d xuất hiện nhiều lần' % x)
            used[x] = 1
            if prev != -1:
                if x <= prev:
                    wa('Trong một đống số hiệu phải tăng dần')
                if a[x - 1] >= a[prev - 1]:
                    wa('Hộp %d không nhỏ hơn hộp %d' % (x, prev))
            prev = x
    if sum(used) != n:
        wa('Chưa xếp hết các hộp')


run(main)
