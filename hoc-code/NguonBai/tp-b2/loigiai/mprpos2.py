import sys
r, a, b = map(int, sys.stdin.read().split()[:3])
if 2 * r <= a and 2 * r <= b:
    print("YES")
else:
    print("NO")
