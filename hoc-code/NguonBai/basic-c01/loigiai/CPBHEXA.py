import sys
D = "0123456789ABCDEF"
def P(n, r):
    v = 1
    for i in range(r): v *= n - i
    return v
F = [0] + [15 * P(15, L - 1) for L in range(1, 9)]  # count of length L (nonzero leading)
def asc_index(x):
    L = len(x); idx = sum(F[1:L])
    used = set()
    for i, ch in enumerate(x):
        v = D.index(ch)
        for d in range(v):
            if d in used or (i == 0 and d == 0): continue
            idx += P(16 - i - 1, L - i - 1)
        used.add(v)
    return idx
def unrank(idx):
    L = 1
    while idx >= F[L]: idx -= F[L]; L += 1
    used = set(); res = []
    for i in range(L):
        for d in range(16):
            if d in used or (i == 0 and d == 0): continue
            c = P(16 - i - 1, L - i - 1)
            if idx < c:
                res.append(D[d]); used.add(d); break
            idx -= c
    return "".join(res)
data = sys.stdin.read().split(); out = []
for i in range(0, len(data) - 1, 2):
    n = int(data[i]); x = data[i+1].upper()
    out.append(unrank(asc_index(x) - n))
print("\n".join(out))
