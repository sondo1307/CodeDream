import sys
v = list(map(float, sys.stdin.read().split()))
n, a = v[0], v[1]
print('{0:.3f}'.format(n * a * a))
