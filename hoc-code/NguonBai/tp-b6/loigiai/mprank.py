import sys
lines = sys.stdin.read().split('\n')
a = list(map(int, lines[0].split()))
x = int(lines[1])
a.sort()
print(a.index(x) + 1)
