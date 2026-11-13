import sys
import numpy as np
def main():
    d = sys.stdin.buffer.read().split()
    s, n = int(d[0]), int(d[1])
    MOD = 131131
    cs = []; ms = []
    dp = np.zeros(s + 1, dtype=np.int64); dp[0] = 1
    rc = np.zeros(s + 1, dtype=np.int64); rc[0] = 1
    reach = [rc.astype(bool)]
    def step(arr, c, m):
        L = ((s + 1 + c - 1) // c) * c
        a = np.zeros(L, dtype=np.int64); a[:s+1] = arr
        P = np.cumsum(a.reshape(-1, c), axis=0).reshape(-1)[:s+1]
        new = P.copy()
        k = (m + 1) * c
        if k <= s:
            new[k:] -= P[:s+1-k]
        return new
    for i in range(n):
        c, m = int(d[2 + 2*i]), int(d[3 + 2*i])
        cs.append(c); ms.append(m)
        if c <= s:
            dp = step(dp, c, m) % MOD
            rc = (step(rc, c, m) > 0).astype(np.int64)
        reach.append(rc.astype(bool))
    out = [str(int(dp[s]))]
    if reach[n][s]:
        res = [0] * n
        j = s
        for i in range(n, 0, -1):
            c, m = cs[i-1], ms[i-1]
            k = 0
            while not reach[i-1][j - k*c]:
                k += 1
            res[i-1] = k; j -= k*c
        out.append(' '.join(map(str, res)))
    print('\n'.join(out))
main()
