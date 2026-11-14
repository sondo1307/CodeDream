import sys
v = list(map(int, sys.stdin.read().split()))
x, y, k = v[0], v[1], v[2]
print(x + y * k)
