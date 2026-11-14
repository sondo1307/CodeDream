import sys
n, x, y, z = map(int, sys.stdin.read().split())
d = x + y + z
print((n - d) // 2)
print((n + d) // 2)
