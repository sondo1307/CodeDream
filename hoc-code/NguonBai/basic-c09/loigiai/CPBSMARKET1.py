import sys
import numpy as np
def main():
    d = sys.stdin.buffer.read().split()
    s, n = int(d[0]), int(d[1])
    MOD = 131131
    dp = np.zeros(s + 1, dtype=np.int64); dp[0] = 1
    for i in range(n):
        c, m = int(d[2 + 2*i]), int(d[3 + 2*i])
        if c > s: continue
        L = ((s + 1 + c - 1) // c) * c
        a = np.zeros(L, dtype=np.int64); a[:s+1] = dp
        P = np.cumsum(a.reshape(-1, c), axis=0).reshape(-1)[:s+1]
        new = P.copy()
        k = (m + 1) * c
        if k <= s:
            new[k:] -= P[:s+1-k]
        dp = new % MOD
    print(int(dp[s]))
main()
