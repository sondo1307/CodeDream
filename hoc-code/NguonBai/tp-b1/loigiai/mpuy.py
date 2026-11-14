import sys
d = sys.stdin.read().split()
x = round(float(d[0]) * 100)
n = int(d[1])
print(x * 252 * n)
