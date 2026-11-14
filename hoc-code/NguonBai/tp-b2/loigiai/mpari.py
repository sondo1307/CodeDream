import sys
a, b, c = map(int, sys.stdin.read().split()[:3])
if b - a == c - b:
    print(c + (c - b))
elif b * b == a * c and (c * c) % b == 0:
    print(c * c // b)
else:
    print(-1)
