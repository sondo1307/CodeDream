import sys
m, n = map(int, sys.stdin.read().split()[:2])
s = 0
for i in range(m, n + 1):
    if i % 2 == 0 and i % 6 != 0:
        s += i
print(s)
