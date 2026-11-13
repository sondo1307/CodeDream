import sys
d = sys.stdin.buffer.read().split()
n, M = int(d[0]), int(d[1])
a = [int(d[2+2*i]) for i in range(n)]; b = [int(d[3+2*i]) for i in range(n)]
f = [[0]*(M+1) for _ in range(n+1)]
for i in range(1, n+1):
    ai, bi = a[i-1], b[i-1]; p = f[i-1]; c = f[i]
    for j in range(M+1):
        c[j] = p[j]
        if bi <= j and p[j-bi] + ai > c[j]: c[j] = p[j-bi] + ai
res = []; j = M
for i in range(n, 0, -1):
    if f[i][j] != f[i-1][j]:
        res.append(i); j -= b[i-1]
res.reverse()
print(f[n][M]); print(' '.join(map(str, [len(res)] + res)))
