import sys
a, b, t = map(int, sys.stdin.read().split()[:3])
# so thu nhat = t * a / (a + b), so thu hai = t * b / (a + b)
thu_nhat = t * a // (a + b)
thu_hai = t - thu_nhat
print(thu_nhat)
print(thu_hai)
