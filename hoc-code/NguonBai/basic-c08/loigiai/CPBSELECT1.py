import sys
d = sys.stdin.read().split()
n = int(d[0]); a = [list(map(int, d[1 + i * n:1 + (i + 1) * n])) for i in range(n)]
NEG = None
dp = [NEG] * (1 << n); dp[0] = 0
for mask in range(1 << n):
    if dp[mask] is None: continue
    r = bin(mask).count('1')
    if r == n: continue
    for j in range(n):
        if not mask >> j & 1:
            v = dp[mask] + a[r][j]; m2 = mask | 1 << j
            if dp[m2] is None or v > dp[m2]: dp[m2] = v
print(dp[(1 << n) - 1])
