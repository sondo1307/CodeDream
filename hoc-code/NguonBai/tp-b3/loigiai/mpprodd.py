import sys
n = int(sys.stdin.read().split()[0])
start = n if n % 2 == 1 else n - 1
print(*range(start, 0, -2))
