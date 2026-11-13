import sys
import numpy as np
def main():
    d = sys.stdin.buffer.read().split()
    m, n = int(d[0]), int(d[1])
    A = np.array(d[2:2+m*n], dtype=np.int64).reshape(m, n)
    NEG = -10**15
    f = A[:, 0].copy()
    par = np.zeros((n, m), dtype=np.int32)
    idx = np.arange(m)
    for j in range(1, n):
        up = np.full(m, NEG, dtype=np.int64); up[1:] = f[:-1]     # from row i-1
        dn = np.full(m, NEG, dtype=np.int64); dn[:-1] = f[1:]     # from row i+1
        best = f.copy(); p = idx.copy()
        mk = up > best; best = np.where(mk, up, best); p = np.where(mk, idx-1, p)
        mk = dn > best; best = np.where(mk, dn, best); p = np.where(mk, idx+1, p)
        par[j] = p
        f = best + A[:, j]
    r = int(np.argmax(f))
    out = [int(f[r])]
    path = [r]
    for j in range(n-1, 0, -1):
        r = int(par[j][r]); path.append(r)
    path.reverse()
    print('\n'.join(map(str, out + [x+1 for x in path])))
main()
