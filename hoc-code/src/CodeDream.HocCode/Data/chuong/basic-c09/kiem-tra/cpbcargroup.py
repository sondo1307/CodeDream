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
_REAL = re.compile(rb'-?[0-9]{1,12}(\.[0-9]{1,12})?\Z')


def main():
    from fractions import Fraction
    v = rd(1).split()
    n, P, L = int(v[0]), int(v[1]), int(v[2])
    w = [int(v[3 + 2 * i]) for i in range(n)]; sp = [int(v[4 + 2 * i]) for i in range(n)]
    D = 1
    from math import gcd
    for k in range(1, 101):
        D = D * k // gcd(D, k)
    T = [0] + [D // k for k in range(1, 101)]
    INF = 1 << 400
    dp = [INF] * (n + 1); dp[0] = 0
    for i in range(1, n + 1):
        s = 0; mv = 1000; j = i; best = INF
        while j >= 1:
            s += w[j - 1]
            if s > P:
                break
            if sp[j - 1] < mv:
                mv = sp[j - 1]
            c = dp[j - 1] + T[mv]
            if c < best:
                best = c
            j -= 1
        dp[i] = best
    opt = dp[n]
    t = rd(2).split()
    if len(t) < 2:
        wa('Thiếu dữ liệu')
    if not _REAL.match(t[0]):
        wa('Dòng đầu phải là số thực')
    pv = Fraction(t[0].decode())
    st = NN(t[1:], 5)
    if st[0] != 1:
        wa('Nhóm đầu tiên phải bắt đầu từ xe 1')
    st.append(n + 1)
    tot = 0
    for g in range(len(st) - 1):
        l, r = st[g], st[g + 1]
        if not l < r <= n + 1:
            wa('Chỉ số xe đầu nhóm phải tăng dần và trong [1, n]')
        if sum(w[l - 1:r - 1]) > P:
            wa('Nhóm bắt đầu từ xe %d quá tải' % l)
        tot += T[min(sp[l - 1:r - 1])]
    if tot != opt:
        wa('Thời gian của cách chia không phải nhỏ nhất')
    real = Fraction(L * tot, D)
    if abs(pv - real) > Fraction(51, 10000):
        wa('Thời gian in ra không khớp với cách chia')
    da = Fraction(rd(3).split()[0].decode())
    if abs(pv - da) > Fraction(101, 10000):
        wa('Thời gian khác đáp án')


run(main)
