import sys
v = list(map(float, sys.stdin.read().split()))
d1, d2 = v[0], v[1]
print('{0:.1f}'.format(d1 * d2 / 2))
