import sys
m, n = map(int, sys.stdin.read().split()[:2])
res = [str(i) for i in range(n, m - 1, -1) if i % 2 == 0 and i % 6 != 0]
print(" ".join(res))
