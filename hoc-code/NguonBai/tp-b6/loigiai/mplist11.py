import sys
lines = sys.stdin.read().split('\n')
a = list(map(int, lines[0].split()))
k = int(lines[1])
print(a[k - 1])
