import sys
v = list(map(float, sys.stdin.read().split()))
R = v[0]
PI = 3.14
print('{0:.6f}'.format(2 * PI * R))
print('{0:.6f}'.format(PI * R * R))
