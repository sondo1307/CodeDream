import sys
n, x, y = map(int, sys.stdin.read().split())
if n == 1:
    print(0)
else:
    print((y - x) // (n - 1))
print((x + y) * n // 2)
