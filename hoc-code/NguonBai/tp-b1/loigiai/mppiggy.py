import sys
a, b, n = map(int, sys.stdin.read().split())
print((n + 1) // 2 * a + n // 2 * b)
