import sys
v = list(map(int, sys.stdin.read().split()))
n, a, b = v[0], v[1], v[2]
if a >= n:
    print(1)
else:
    print((n - a + (a - b) - 1) // (a - b) + 1)
