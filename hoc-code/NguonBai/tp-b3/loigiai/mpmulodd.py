import sys
m, n = map(int, sys.stdin.read().split()[:2])
p = 1
for i in range(m, n + 1):
    if i % 2 == 1:
        p *= i
print(p)
