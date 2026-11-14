import sys

x, n, a, b, c = map(int, sys.stdin.read().split())
print(x + n * (a - b) - c)
