import sys
k, n = map(int, sys.stdin.read().split()[:2])
def gt(x):
    p = 1
    for i in range(1, x + 1):
        p *= i
    return p
print(gt(n) // (gt(k) * gt(n - k)))
