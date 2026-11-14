import sys
n = int(sys.stdin.read().split()[0])
res = []
s = 0
for i in range(1, n + 1):
    s += i
    res.append(s)
print(*res)
