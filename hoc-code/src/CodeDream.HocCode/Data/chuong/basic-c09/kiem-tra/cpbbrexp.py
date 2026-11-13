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
    s = b''.join(rd(1).split())
    opt = int(rd(3).split()[0])
    t = rd(2).split()
    if len(t) < 1:
        wa('Output rỗng')
    k = I(t[0])
    if k != opt:
        wa('Số kí tự thêm %d khác tối ưu %d' % (k, opt))
    r = t[1] if len(t) > 1 else b''
    if len(t) > 2:
        wa('Thừa dữ liệu')
    if len(r) != len(s) + k:
        wa('Độ dài biểu thức phải là n + %d' % k)
    cap = {41: 40, 93: 91, 125: 123}
    st = []
    for c in r:
        if c in (40, 91, 123):
            st.append(c)
        elif c in cap:
            if not st or st[-1] != cap[c]:
                wa('Biểu thức không đúng')
            st.pop()
        else:
            wa('Kí tự lạ')
    if st:
        wa('Biểu thức không đúng')
    j = 0
    for c in r:
        if j < len(s) and c == s[j]:
            j += 1
    if j != len(s):
        wa('Không giữ được xâu ban đầu (chỉ được thêm kí tự)')


run(main)
