import sys
d = sys.stdin.read().split()
n = int(d[0])
a = [int(x) for x in d[1:1 + n]]
b = [int(x) for x in d[1 + n:1 + 2 * n]]
best = -1
k = 0
for i in range(n):
    c = abs(a[i] - b[i])
    if c > best:
        best = c
        k = i + 1
print(f"Thang {k}: {best}")
