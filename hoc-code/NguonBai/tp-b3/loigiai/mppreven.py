import sys
n = int(sys.stdin.read().split()[0])
print(*range(2, n + 1, 2))
