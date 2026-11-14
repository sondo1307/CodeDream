import sys
a, b, c = map(int, sys.stdin.read().split()[:3])
if a == b and b == c:
    print(1)
elif a == b or b == c or a == c:
    print(2)
else:
    print(3)
