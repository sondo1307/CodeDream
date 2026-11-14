import sys
n, a, b = map(int, sys.stdin.read().split())
pink = n * a // (a + b)
print(pink)
print(n - pink)
