import sys
v = list(map(int, sys.stdin.read().split()))
n, m, a, b = v[0], v[1], v[2], v[3]
print((n + a - 1) // a + (m + b - 1) // b)
