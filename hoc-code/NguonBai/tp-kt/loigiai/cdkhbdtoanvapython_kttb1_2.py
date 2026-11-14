import sys
n, a, b = map(int, sys.stdin.read().split()[:3])
print(n * a + n // 2 * b)
