import sys
n, a, d, k, k1, k2 = map(int, sys.stdin.read().split())
print(a + (k - 1) * d)
u = a + (k1 - 1) * d
v = a + (k2 - 1) * d
print((u + v) * (k2 - k1 + 1) // 2)
