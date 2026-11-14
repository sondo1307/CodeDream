import sys
n, x = map(int, sys.stdin.read().split()[:2])
print(n // x, n % x)
