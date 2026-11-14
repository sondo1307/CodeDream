import sys
a, b, c, d = map(int, sys.stdin.read().split()[:4])
if (c <= a and d <= b) or (c <= b and d <= a):
    print("YES")
else:
    print("NO")
