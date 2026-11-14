import sys
v = list(map(float, sys.stdin.read().split()))
a, b = v[0], v[1]
print('{0:.2f}'.format(2 * (a + b)))
print('{0:.2f}'.format(a * b))
