import sys
t = sys.stdin.read().split()
m, n = int(t[0]), int(t[1])
print(sum(v for v in map(int, t[2:2 + m * n]) if v < 0))
