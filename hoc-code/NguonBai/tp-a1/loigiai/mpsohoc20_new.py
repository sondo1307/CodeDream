import sys

a, b = map(int, sys.stdin.read().split())
s = a + b
if s % 2 == 0:
    print(s // 2)
else:
    print(s / 2)
