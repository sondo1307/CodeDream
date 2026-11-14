import sys
a, b = map(float, sys.stdin.read().split())
print('{:.3f}'.format((a / 2 - b) * b))
