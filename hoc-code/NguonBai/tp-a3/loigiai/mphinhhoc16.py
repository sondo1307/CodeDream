import sys
a, k, d = map(float, sys.stdin.read().split())
print('{:.2f}'.format(2 * (a + a * k) - 2 * d))
