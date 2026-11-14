import sys
n = int(sys.stdin.read().split()[0])
M = 10**9 + 7
s = 0
for i in range(1, n - 1):
    s = (s + i * (i + 2)) % M
print(s)
