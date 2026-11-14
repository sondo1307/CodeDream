import sys
t = sys.stdin.read().split()
m, n = int(t[0]), int(t[1])
for i in range(m):
    print(sum(map(int, t[2 + i * n: 2 + (i + 1) * n])))
