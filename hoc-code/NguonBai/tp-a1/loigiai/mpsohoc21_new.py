import sys

s, x, y, n = map(int, sys.stdin.read().split())
print(s - n * x - (n // 2) * y)
