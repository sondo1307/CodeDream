import sys, math
a, b = map(float, sys.stdin.read().split())
print('{:.5f}'.format(math.sqrt(a * a + b * b)))
