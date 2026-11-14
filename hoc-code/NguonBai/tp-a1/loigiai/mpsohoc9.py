import sys
v = list(map(int, sys.stdin.read().split()))
n = v[0]
print((9 * 60 - (6 * 60 + 42)) // n + 1)
