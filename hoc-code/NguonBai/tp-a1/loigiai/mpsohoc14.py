import sys
v = list(map(int, sys.stdin.read().split()))
x, a, b, c = v[0], v[1], v[2], v[3]
print(x - a + b - c)
