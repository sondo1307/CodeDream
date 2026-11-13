import sys
a, b, c, M = map(int, sys.stdin.read().split()[:4])
print(max(a*b, b*c, c*a) % M)
