import sys
n = int(sys.stdin.read().split()[0])
print(*range(5, n + 1, 5))
