import sys
a = sorted(map(int, sys.stdin.read().split()), reverse=True)
print(a[0], a[1], a[2])
