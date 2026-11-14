import sys
a, k = map(float, sys.stdin.read().split())
rong = a / k
print('{:.2f}'.format(2 * (a + rong)))
print('{:.2f}'.format(2 * ((a - rong) + rong)))
