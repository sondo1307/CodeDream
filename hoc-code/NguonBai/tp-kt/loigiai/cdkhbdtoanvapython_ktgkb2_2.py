import sys
a, b, c = map(int, sys.stdin.read().split()[:3])
if a < b and b < c:
    print("YES")
else:
    print("NO")
