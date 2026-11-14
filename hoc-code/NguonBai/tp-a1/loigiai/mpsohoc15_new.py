import sys
v = list(map(int, sys.stdin.read().split()))
x, y = v[0], v[1]
print(x + x // y)
