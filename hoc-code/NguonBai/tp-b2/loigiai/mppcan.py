import sys
m, n = map(int, sys.stdin.read().split()[:2])
print((n - m % n) % n)
