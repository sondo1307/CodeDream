import sys
d = list(map(int, sys.stdin.read().split()))
m, n = d[0], d[1]
a = [d[2 + i * n: 2 + (i + 1) * n] for i in range(m)]
x, y = d[2 + m * n], d[3 + m * n]
print(' '.join(map(str, a[x - 1])))
print(' '.join(str(a[i][y - 1]) for i in range(m)))
