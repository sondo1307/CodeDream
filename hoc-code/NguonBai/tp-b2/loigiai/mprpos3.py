import sys
a, b, r = map(int, sys.stdin.read().split()[:3])
if a * a + b * b <= 4 * r * r:
    print("YES")
else:
    print("NO")
