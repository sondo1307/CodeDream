import sys
t = sys.stdin.read().split()
m, n = int(t[0]), int(t[1])
a = [t[2 + i * n: 2 + (i + 1) * n] for i in range(m)]
x = int(t[2 + m * n])
row = a[x - 1]
if x % 2 == 0:
    row = row[::-1]
print(*row)
