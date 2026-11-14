import sys
a, b, c, d = map(float, sys.stdin.read().split()[:4])
tb = (a - 0.5 + b + c + d) / 4
print("%.2f" % tb)
