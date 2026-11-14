import sys
d = sys.stdin.read().split()
a, b, n = float(d[0]), float(d[1]), int(d[2])
print(round(2 * (a + b) / n))
