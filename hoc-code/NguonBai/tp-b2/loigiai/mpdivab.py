import sys
a, b = map(int, sys.stdin.read().split()[:2])
if a == 0:
    print(1 if b == 0 else 0)
else:
    print(1 if b % a == 0 else 0)
