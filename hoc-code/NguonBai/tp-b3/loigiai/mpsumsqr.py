import sys
m, n = map(int, sys.stdin.read().split()[:2])
s = 0
for i in range(m, n + 1):
    s += i * i
print(s)
