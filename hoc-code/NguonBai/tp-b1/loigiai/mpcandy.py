import sys
n, x = map(int, sys.stdin.read().split())
k = n // x
print(k + k // 5)
