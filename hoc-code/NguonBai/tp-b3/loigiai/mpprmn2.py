import sys
m, n = map(int, sys.stdin.read().split()[:2])
print(*range(m, n - 1, -1))
