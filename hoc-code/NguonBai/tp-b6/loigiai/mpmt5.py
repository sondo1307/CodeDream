import sys
t = sys.stdin.read().split()
m, n = int(t[0]), int(t[1])
a = [t[2 + i * n: 2 + (i + 1) * n] for i in range(m)]
kq = []
if m == 1:
    kq = a[0][:]
elif n == 1:
    kq = [a[i][0] for i in range(m)]
else:
    kq += [a[0][j] for j in range(n)]
    kq += [a[i][n - 1] for i in range(1, m)]
    kq += [a[m - 1][j] for j in range(n - 2, -1, -1)]
    kq += [a[i][0] for i in range(m - 2, 0, -1)]
print(*kq)
