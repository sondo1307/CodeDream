import sys
n, m = map(int, sys.stdin.read().split()[:2])
s = [1]
for _ in range(n):
    s = [2 * x + 1 for x in s] + [3 * x + 1 for x in s]
s.sort()
print(s[m - 1])
