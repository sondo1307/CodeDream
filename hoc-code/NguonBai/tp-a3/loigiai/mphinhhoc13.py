import sys
a, b = map(float, sys.stdin.read().split())
w = a / 4
print('{:.3f}'.format((b / 2 - w) * w))
