import sys
v = list(map(int, sys.stdin.read().split()))
n, a, b = v[0], v[1], v[2]
hop = (n + a - 1) // a
print((hop + b - 1) // b)
