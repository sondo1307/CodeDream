import sys
from functools import lru_cache
sys.setrecursionlimit(10000)
n, k = map(int, sys.stdin.read().split()[:2])
@lru_cache(maxsize=None)
def f(x):
    if x - k >= 2 and (x - k) % 2 == 0:
        return f((x - k) // 2) + f((x + k) // 2)
    return 1
print(f(n))
