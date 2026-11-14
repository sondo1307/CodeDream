import sys
t = sys.stdin.read().split()
n = int(t[0])
# Dong dau co the chua "n" hoac "n n" (nhu vi du)
d = t[1:] if len(t) == 1 + n * n else t[2:]
a = [list(map(int, d[i * n:(i + 1) * n])) for i in range(n)]
s = 0
for i in range(n):
    s += a[i][i]
    if n - 1 - i != i:
        s += a[i][n - 1 - i]
print(s)
