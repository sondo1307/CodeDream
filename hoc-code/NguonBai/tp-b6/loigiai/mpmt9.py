import sys
t = sys.stdin.read().split()
m, n = int(t[0]), int(t[1])
a = [list(map(int, t[2 + i * n: 2 + (i + 1) * n])) for i in range(m)]
x1, y1, x2, y2 = map(int, t[2 + m * n: 6 + m * n])
s = 0
for i in range(x1 - 1, x2):
    s += sum(a[i][y1 - 1:y2])
print(s)
