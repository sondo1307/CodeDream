import sys
d = list(map(int, sys.stdin.read().split()[:6]))
r = (d[0] + d[3]) // 2
g = (d[1] + d[4]) // 2
b = (d[2] + d[5]) // 2
print("(%d, %d, %d)" % (r, g, b))
print("Mau sang" if r + g + b > 382 else "Mau toi")
