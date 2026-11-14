import sys
x, a, b = map(float, sys.stdin.read().split())
dai = x / 2 / (1 + a / b)
rong = dai * a / b
print('{:.3f}'.format(dai * rong))
