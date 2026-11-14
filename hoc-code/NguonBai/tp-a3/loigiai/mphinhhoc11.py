import sys
v = list(map(float, sys.stdin.read().split()))
a, b = v[0], v[1]
r = a - b
print('{0:.3f}'.format(2 * (a + r)))
print('{0:.3f}'.format(a * r))
