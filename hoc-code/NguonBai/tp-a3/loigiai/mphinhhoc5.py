import sys
v = list(map(float, sys.stdin.read().split()))
a, b, h = v[0], v[1], v[2]
print('{0:.1f}'.format((a + b) * h / 2))
