import sys
v = list(map(float, sys.stdin.read().split()))
a, b = v[0], v[1]
d1 = (a + b) / 2
d2 = (a - b) / 2
print('{0:.3f}'.format(d1 * d2 / 2))
