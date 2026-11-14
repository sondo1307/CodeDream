import sys
d = list(map(int, sys.stdin.read().split()))
m, n = d[0], d[1]
a = [d[2 + i * n: 2 + (i + 1) * n] for i in range(m)]
x, y = d[2 + m * n], d[3 + m * n]
print(a[x - 1][y - 1])
