import sys, math
v = list(map(float, sys.stdin.read().split()))
a, b, c = v[0], v[1], v[2]
p = (a + b + c) / 2
s = math.sqrt(p * (p - a) * (p - b) * (p - c))
print('{0:.2f}'.format(2 * p))
print('{0:.2f}'.format(s))
