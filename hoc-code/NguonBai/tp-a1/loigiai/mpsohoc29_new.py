import sys
a, b = map(int, sys.stdin.read().split())
blue = a // (b - 1)
print(blue * b)
print(blue)
