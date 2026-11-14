import sys
n, x = map(int, sys.stdin.read().split())
print((n - x) // 2 // 4)
print((n + x) // 2 // 4)
