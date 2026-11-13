import sys
d = list(map(int, sys.stdin.read().split()))
n, k = d[0], d[1]
a = sorted(d[2:2+n], reverse=True)
print(sum(a[:k]))
