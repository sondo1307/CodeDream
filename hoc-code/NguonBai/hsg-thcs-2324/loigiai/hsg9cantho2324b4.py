import sys
from math import isqrt
n, k = map(int, sys.stdin.read().split()[:2])
cnt = 0
for i in range(1, min(n, isqrt(k)) + 1):
    if k % i == 0:
        j = k // i
        if j <= n:
            cnt += 1 if j == i else 2
print(cnt)
