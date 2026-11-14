import sys

n, a, b, x, y, z = map(float, sys.stdin.read().split())
r = a * x - b * y
if r == int(r):
    print(int(r))
else:
    print(r)
