import sys
n, k, a, d = map(int, sys.stdin.read().split())
dau = a - (k - 1) * d
cuoi = dau + (n - 1) * d
print(dau)
print(cuoi)
print((dau + cuoi) * n // 2)
