import sys
d = list(map(int, sys.stdin.read().split()))
n = d[0]
a = [d[1 + i * n:1 + (i + 1) * n] for i in range(n)]
x, y = d[1 + n * n], d[2 + n * n]
dem = 0
for i in range(x - 1, x + 2):
    for j in range(y - 1, y + 2):
        if 1 <= i <= n and 1 <= j <= n and a[i - 1][j - 1] == 1:
            dem += 1
print(dem)
best = None
for i in range(1, n + 1):
    for j in range(1, n + 1):
        if a[i - 1][j - 1] == 1:
            k = (i - x) ** 2 + (j - y) ** 2  # binh phuong khoang cach Euclid
            if best is None or k < best[0]:
                best = (k, i, j)
print(best[1], best[2])
