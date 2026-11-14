import sys

a, b, x, c, y = map(int, sys.stdin.read().split())
print(a - b * y + (y // x) * c)
