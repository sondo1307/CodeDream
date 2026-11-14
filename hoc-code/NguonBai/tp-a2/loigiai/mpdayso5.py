import sys
n, k = map(int, sys.stdin.read().split())
print(13 + (n - 1) * 7)
print(k * 13 + 7 * k * (k - 1) // 2)
