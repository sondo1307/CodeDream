import sys
v = list(map(float, sys.stdin.read().split()))
a, h = v[0], v[1]
print('{0:.3f}'.format(a * h))
