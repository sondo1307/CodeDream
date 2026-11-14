import sys
a, b, c = map(int, sys.stdin.read().split()[:3])
if a + b > c and a + c > b and b + c > a:
    print("YES")
else:
    print("NO")
