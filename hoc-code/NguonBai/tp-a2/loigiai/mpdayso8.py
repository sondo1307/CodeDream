import sys
n, s, h = map(int, sys.stdin.read().split())
d = h // (n - 1)
dau = (2 * s - n * h) // (2 * n)
print(d)
print(dau)
print(dau + h)
