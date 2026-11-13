import sys
from itertools import permutations
def isprime(n):
    if n < 2: return False
    for p in (2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37):
        if n % p == 0: return n == p
    d = n - 1; s = 0
    while d % 2 == 0: d //= 2; s += 1
    for a in (2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37):
        x = pow(a, d, n)
        if x == 1 or x == n - 1: continue
        for _ in range(s - 1):
            x = x * x % n
            if x == n - 1: break
        else: return False
    return True
def ok(x):
    s = str(x)
    for p in set(permutations(s)):
        if p[0] == '0': continue
        y = int(''.join(p))
        if y != x and isprime(y): return True
    return False
def main():
    n = int(sys.stdin.read().split()[0])
    res = []
    a, b = 1, 2
    while b <= n:
        if b >= 10 and isprime(b) and ok(b): res.append(b)
        a, b = b, a + b
    print("\n".join(map(str, res)) if res else 0)
main()
