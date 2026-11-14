import sys
a, b, c, d = map(float, sys.stdin.read().split())
xq = 2 * (a + b) * c
print('{:.3f}'.format(2 * (xq - d)))
