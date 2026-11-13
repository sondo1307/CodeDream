import sys
a, b = map(int, sys.stdin.read().split()[:2])
print(min(a // 3, b // 2))
