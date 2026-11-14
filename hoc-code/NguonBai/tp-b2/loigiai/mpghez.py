import sys
a1, b1, a2, b2 = map(int, sys.stdin.read().split()[:4])
if a1 == a2 or a1 == b2 or b1 == a2 or b1 == b2:
    print(1)
else:
    print(0)
