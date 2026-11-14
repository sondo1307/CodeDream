import sys
t = sys.stdin.read().split()
m, n = int(t[0]), int(t[1])
a = [t[2 + i * n: 2 + (i + 1) * n] for i in range(m)]
x, y = int(t[2 + m * n]) - 1, int(t[3 + m * n]) - 1
tren = [a[i][y] for i in range(x - 1, -1, -1)]
duoi = [a[i][y] for i in range(x + 1, m)]
trai = [a[x][j] for j in range(y - 1, -1, -1)]
phai = [a[x][j] for j in range(y + 1, n)]
print(*tren)
print(*duoi)
print(*trai)
print(*phai)
