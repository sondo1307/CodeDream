import sys

n, a, b = map(int, sys.stdin.read().split())
print(n + n * a + 2 * b)
