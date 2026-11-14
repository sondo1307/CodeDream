import sys
v = sys.stdin.read().split()
a, k, b = float(v[0]), float(v[1]), float(v[2])
x, y = int(v[3]), int(v[4])
s = a * (a * k)
tien = s / (b * b) * x + s * y
print(int(tien + 0.5))
